using Auroria.NT.ClientStuff;
using Auroria.NT.Resources;
using AuroriaResources;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using System.Windows.Forms;

namespace Auroria.NT
{
    public partial class AurNTBase : Form
    {
        public string InfoFilePath = "PlayerSettings.json";
        public string SelectedClient = "";
        public string CookieDir = @"data\cookie.txt";

        public AurNTBase()
        {   

            InitializeComponent();

            if (!File.Exists(CookieDir))
            {
                MessageBox.Show("The roblosecurity token directory does not exist. Go to YourAuroriaFolder/Data and make a txt file in the folder called 'cookie.txt'", "Auroria", MessageBoxButtons.OK, MessageBoxIcon.Error);
                Environment.Exit(0);
                return;
            }

            if (CheckPorts.IsTcpPortInUse(80))
            {
                MessageBox.Show("Port 80 is being used by another program. Check taskmanager for things like httpd or webservers and close them.", "Auroria Webserver", MessageBoxButtons.OK, MessageBoxIcon.Error);
                Environment.Exit(0);
                return;
            }

            if (CheckPorts.IsTcpPortInUse(443))
            {
                MessageBox.Show("Port 443 is being used by another program. Check taskmanager for things like httpd or webservers and close them.", "Auroria Webserver", MessageBoxButtons.OK, MessageBoxIcon.Error);
                Environment.Exit(0);
                return;
            }

            Certificates.GenerateCertificates();
            hostsfile.RemoveHosts();
            hostsfile.RemoveDebugHosts();
            hostsfile.WriteHosts();

            Webserver.StartWebserver();
            Webserver.CheckWebserver();

            AddMemberships();
        }

        private void MainForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            try
            {
                // do the thing
                hostsfile.RemoveHosts();
                hostsfile.RemoveDebugHosts();
                Webserver.StopWebserver();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Failed to run FormClosing event: {ex.Message}");
            }
        }

        private void AddMemberships()
        {
            foreach (var membership in Enum.GetValues(typeof(Memberships)))
            {
                MemberShipsBox.Items.Add(membership);
            }
        }
        private void AddFolder(TreeNode parentNode, string folderPath) // Populates the Map Tree view.
        {
            foreach (string folder in Directory.GetDirectories(folderPath))
            {
                TreeNode folderNode =
                    parentNode.Nodes.Add(Path.GetFileName(folder));

                AddFolder(folderNode, folder);
            }

            foreach (string file in Directory.GetFiles(folderPath, "*.rbxl"))
            {
                TreeNode node = parentNode.Nodes.Add(Path.GetFileName(file));
                node.Tag = Path.GetFullPath(file);
            }

            foreach (string file in Directory.GetFiles(folderPath, "*.gz"))
            {
                TreeNode node = parentNode.Nodes.Add(Path.GetFileName(file));
                node.Tag = Path.GetFullPath(file);
            }
        }

        // massive credits to ReBlox for this code, i could NOT figure this out.
        private void AddClient(ListBox clientbox)
        {
            string[] clientdirectories;

            if (Directory.Exists("Clients"))
            {
                clientdirectories = Directory.GetDirectories("Clients");

                for (int thing = 0; thing < clientdirectories.Length; thing++)
                {
                    if (clientdirectories[thing].EndsWith("L") && (thing + 1) < clientdirectories.Length)
                    {
                        if (clientdirectories[thing + 1].EndsWith("M"))
                        {
                            clientbox.Items.Add(Path.GetFileName(clientdirectories[thing + 1]));
                            clientbox.Items.Add(Path.GetFileName(clientdirectories[thing]));
                            thing++;
                        }
                        else
                        {
                            clientbox.Items.Add(Path.GetFileName(clientdirectories[thing]));
                        }
                    }
                    else
                    {
                        clientbox.Items.Add(Path.GetFileName(clientdirectories[thing]));
                    }
                }
            }
        }

        private void PlayPage_Click(object sender, EventArgs e)
        {

        }

        private void AurNTBase_Load(object sender, EventArgs e)
        {
            string errThumbnail = "Data\\ClientThmbnl\\ErrOrCstm\\ClientErCstm.png";
            ClientPictureBox.ImageLocation = errThumbnail;

            string mapsFolder = "Maps";

            BackgroundBox.Image = Properties.Resources.BannerFull;
            CookieBox.Text = File.ReadAllText(CookieDir);

            LoadPlayerInfo();
            LoadCatalogListView(@"Data/Catalog/charhats", HatsListView, HatsImgList);
            LoadCatalogListView(@"Data/Catalog/charshirts", ShirtsListView, ShrtsImgList);
            LoadCatalogListView(@"Data/Catalog/chartshirt", TshrtListView, TshrtImgList);
            LoadCatalogListView(@"Data/Catalog/charpants", PantsListView, PntsImgList);
            LoadCatalogListView(@"Data/Catalog/charface", FaceListView, FaceImgList);
            LoadCatalogListView(@"Data/Catalog/charhead", HeadsListView, HeadsImgList);

            //populate the maps tree view with the map stuff.
            if (!Directory.Exists(mapsFolder))
            {
                MessageBox.Show("Either the Maps folder doesn't exist or Auroria cannot find it!", "Auroria .NT", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return; 
            }

            foreach (string folder in Directory.GetDirectories(mapsFolder))
            {
                TreeNode folderNode =
                    MapsTree.Nodes.Add(Path.GetFileName(folder));

                AddFolder(folderNode, folder);
            }

            foreach (string folder in Directory.GetDirectories(PathHelper.AssetPacksDir))
            {
                string AssetPackName = Path.GetFileName(folder);

                AssetPackBox.Items.Add(AssetPackName);
            }

            foreach (var item in MemberShipsBox.Items)
            {
                if (item.ToString() == PlayerSettings.MemberShip)
                {
                    MemberShipsBox.SelectedItem = item;
                }
            }

            AddClient(ClientList);
            documentationbox.Text = File.ReadAllText(PathHelper.DocumentationTxt);
            OSverText.Text = $"OS: {System.Environment.OSVersion}";
            Webserver.CheckWebserver(); // some people may find it stupid that we do this so much. If only the webserver wasnt held up by my hopes and dreams.
        }

        public void LoadCatalogListView(string directoryPath, ListView listview, ImageList imglist)
        {
            foreach (var file in Directory.GetFiles(directoryPath))
            {
                if (file.EndsWith(".json"))
                {
                    string json = File.ReadAllText(file);
                    JObject obj = JObject.Parse(json);

                    string ShirtName = (string)obj["Name"];
                    string id = (string)obj["AssetID"];
                    string imgPath = Path.Combine(directoryPath, id + ".png");

                    if (File.Exists(imgPath))
                    {
                        imglist.Images.Add(imgPath, Image.FromFile(imgPath));

                        ListViewItem item = new ListViewItem(ShirtName);
                        item.ImageKey = imgPath;

                        listview.Items.Add(item);
                        item.Tag = id;
                    }
                }
            }
        }

        public void UpdateBtn(ListView listview, Button button)
        {
            if (listview.SelectedItems.Count > 0)
            {
                ListViewItem selectedItem = listview.SelectedItems[0];

                if (!string.IsNullOrEmpty(selectedItem.ImageKey))
                {
                    Image img = listview.LargeImageList.Images[selectedItem.ImageKey];
                    button.Image = new Bitmap(img, button.ClientSize);
                }
            }

            else
            {
                button.Image = null;
            }
        }

        public void SelectedItemUpd(RichTextBox txtbox, ListView listview, string directoryPath)
        {
            if (listview.SelectedItems.Count == 0)
            {
                txtbox.Text = "No items selected!";
                return;
            }

            string selectedItem = listview.SelectedItems[0].Text;

            foreach (var file in Directory.GetFiles(directoryPath))
            {
                if (file.EndsWith(".json"))
                {
                    string json = File.ReadAllText(file);
                    JObject obj = JObject.Parse(json);


                    string itemName = (string)obj["Name"];
                    string Description = (string)obj["Desc"];

                    if (itemName == selectedItem)
                    {
                        txtbox.Text = Description;
                        return;
                    }
                }
            }
        }

        private void HatsListView_SelectedIndexChanged(object sender, EventArgs e)
        {
            SelectedItemUpd(HatsInfoTxt, HatsListView, @"Data/Catalog/charhats");
        }

        private void FaceListView_SelectedIndexChanged(object sender, EventArgs e)
        {
            SelectedItemUpd(FaceInfoText, FaceListView, @"Data/Catalog/charface");
        }

        private void ShirtsListView_SelectedIndexChanged(object sender, EventArgs e)
        {
            SelectedItemUpd(ShrtInfoTxt, ShirtsListView, @"Data/Catalog/charshirts");
        }

        private void TshrtListView_SelectedIndexChanged(object sender, EventArgs e)
        {
            SelectedItemUpd(TshrtInfoText, TshrtListView, @"Data/Catalog/chartshirt");
        }

        private void PantsListView_SelectedIndexChanged(object sender, EventArgs e)
        {
            SelectedItemUpd(PntsInfoTxt, PantsListView, @"Data/Catalog/charpants");
        }

        private void HeadsListView_SelectedIndexChanged(object sender, EventArgs e)
        {
            SelectedItemUpd(HeadsInfoText, HeadsListView, @"Data/Catalog/charhead");
        }

        public void LoadPlayerInfo()
        {
            if (!File.Exists(InfoFilePath))
            {
                MessageBox.Show("PlayerSettings.json file not found! Auroria will generate one for you.", "Auroria .NT", MessageBoxButtons.OK, MessageBoxIcon.Error);

                JObject objnw = new JObject
                {
                    { "ShowWebserver", "false" },
                    { "CacheAssets", "false" },
                    { "PlayerName", "Username" },
                    { "UserID", "123456789" },
                    { "Membership", "None" },
                    { "AssetURL", "https://assetdelivery.roblox.com/v1/asset/?" },
                    { "ServerIP", "" },
                    { "Client", "" },
                    { "CurrentMap", "" },
                    { "HatSlot1", "" },
                    { "HatSlot2", "" },
                    { "HatSlot3", "" },
                    { "Head", "" },
                    { "Face", "" },
                    { "Shirt", "" },
                    { "TShirt", "" },
                    { "Pants", "" },
                    { "Package", "" },
                    { "Headcolor", "24" },
                    { "LeftArmcolor", "24" },
                    { "LeftLegcolor", "119" },
                    { "RightArmcolor", "24" },
                    { "RightLegcolor", "119" },
                    { "Torsocolor", "23" },
                    { "New2014Screen", "false" }
                };

                File.WriteAllText("PlayerSettings.json", objnw.ToString());
            }

            string json = File.ReadAllText(InfoFilePath);
            JObject obj = JObject.Parse(json);

            string PlyrName = (string)obj["PlayerName"];
            string id = (string)obj["UserID"];
            string AsstUrl = (string)obj["AssetURL"];

            obj["ServerIP"] = SrvrIPbox.Text;
            obj["Client"] = "";
            File.WriteAllText(InfoFilePath, obj.ToString());

            PlayerNameBox.Text = PlyrName;
            PlayerIDBox.Text = id;
            AssetURLBox.Text = AsstUrl;

            if (AssetURLBox.Text == "")
            {
                string RevertToDefault = "https://assetdelivery.roblox.com/v1/asset/?";
                AssetURLBox.Text = RevertToDefault;
            }

            LoadAvatarItm(HatsSlot1, "HatSlot1", "charhats");
            LoadAvatarItm(HatsSlot2, "HatSlot2", "charhats");
            LoadAvatarItm(HatsSlot3, "HatSlot3", "charhats");
            LoadAvatarItm(TshrtSlot1, "TShirt", "chartshirt");
            LoadAvatarItm(ShrtSlot1, "Shirt", "charshirts");
            LoadAvatarItm(PntsSlot1, "Pants", "charpants");
            LoadAvatarItm(FaceSlot1, "Face", "charface");
            LoadAvatarItm(HeadSlot1, "Head", "charhead");

            ShowWebserverBool.Checked = PlayerSettings.ShowWebserver;
            NewLoadingScreen2014.Checked = PlayerSettings.New2014Screen;
        }

        public void SaveLoadedItm(string itemname, string id)
        {
            if (!File.Exists(InfoFilePath))
            {
                // What??? HOW??? WHEN?? WHY????
                MessageBox.Show("PlayerSettings.json file not found! Try to reload Auroria as that should fix it.", "Auroria .NT", MessageBoxButtons.OK, MessageBoxIcon.Error);
                Close();
                return;
            }

            string json = File.ReadAllText(InfoFilePath);
            JObject obj = JObject.Parse(json);

            obj[itemname] = id;

            File.WriteAllText(InfoFilePath, obj.ToString());
        }

        public void LoadAvatarItm(Button avtrbtn, string itemtyp, string charfolder)
        {
            if (!File.Exists(InfoFilePath))
            {
                // AGAIN??? HOW????
                MessageBox.Show("PlayerSettings.json file not found! Try to reload Auroria as that should fix it.", "Auroria .NT", MessageBoxButtons.OK, MessageBoxIcon.Error);
                Close();
                return;
            }

            string json = File.ReadAllText(InfoFilePath);
            JObject obj = JObject.Parse(json);

            string ItemID = (string)obj[itemtyp];
            string ImagePath = Path.Combine("Data/Catalog/" + charfolder, ItemID + ".png");

            if (!File.Exists(ImagePath))
            {
                return;
            }

            Image img = Image.FromFile(ImagePath);
            avtrbtn.Image = new Bitmap(img, avtrbtn.ClientSize);
            img.Dispose();
        }

        private void SaveBtn_Click(object sender, EventArgs e)
        {
            if (!File.Exists(InfoFilePath))
            {
                // it literally comes with the launcher?????
                MessageBox.Show("PlayerSettings.json file not found! Auroria will generate one for you.", "Auroria .NT", MessageBoxButtons.OK, MessageBoxIcon.Error); // error but not error because im goated

                JObject objnw = new JObject
                {
                    { "ShowWebserver", "false" },
                    { "CacheAssets", "false" },
                    { "PlayerName", "Username" },
                    { "UserID", "123456789" },
                    { "Membership", "None" },
                    { "AssetURL", "https://assetdelivery.roblox.com/v1/asset/?" },
                    { "ServerIP", "" },
                    { "Client", "" },
                    { "CurrentMap", "" },
                    { "HatSlot1", "" },
                    { "HatSlot2", "" },
                    { "HatSlot3", "" },
                    { "Head", "" },
                    { "Face", "" },
                    { "Shirt", "" },
                    { "TShirt", "" },
                    { "Pants", "" },
                    { "Package", "" },
                    { "Headcolor", "24" },
                    { "LeftArmcolor", "24" },
                    { "LeftLegcolor", "119" },
                    { "RightArmcolor", "24" },
                    { "RightLegcolor", "119" },
                    { "Torsocolor", "23" },
                    { "New2014Screen", "false" }
                };

                File.WriteAllText("PlayerSettings.json", objnw.ToString());
            }

            string json = File.ReadAllText(InfoFilePath);
            JObject obj = JObject.Parse(json);

            obj["PlayerName"] = PlayerNameBox.Text;
            obj["UserID"] = PlayerIDBox.Text;

            if (PlayerNameBox.Text == "W.D Gaster")
            {
                // oh hell no
                MessageBox.Show("What have you done", "friskorthelucas", MessageBoxButtons.OK, MessageBoxIcon.Hand);
            }

            File.WriteAllText(InfoFilePath, obj.ToString());
        }

        private void BodyColorBtn_Click(object sender, EventArgs e)
        {
            BodyColorsWindow bodclrwin = new BodyColorsWindow();
            bodclrwin.Show();
        }

        private void PlayerNameBox_TextChanged(object sender, EventArgs e)
        {

        }

        private void MapsTree_AfterSelect(object sender, TreeViewEventArgs e)
        {
            string json = File.ReadAllText(InfoFilePath);
            JObject obj = JObject.Parse(json);

            if (e.Node.Tag == null)
            {
                obj["CurrentMap"] = "";
                return; // I selected a folder and then the entire thing went kaboom. 
            }

            string selectedMapPath = e.Node.Tag.ToString();

            obj["CurrentMap"] = selectedMapPath;
            File.WriteAllText(InfoFilePath, obj.ToString());
        }

        private void SaveAsstUrl_Click(object sender, EventArgs e)
        {
            string json = File.ReadAllText(InfoFilePath);
            JObject obj = JObject.Parse(json);

            obj["AssetURL"] = AssetURLBox.Text;
            File.WriteAllText(InfoFilePath, obj.ToString());
        }

        private void PlayButtonC_Click(object sender, EventArgs e)
        {
            Webserver.CheckWebserver();
            if (string.IsNullOrWhiteSpace(SelectedClient))
            {
                MessageBox.Show("Please select a client before joining.", "Auroria", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                return;
            }

            if (!File.Exists(ClientSettings.config))
            {
                MessageBox.Show("ClientInfo.json file not found! Please make sure the client you selected has a ClientInfo.json file in its folder.", "Auroria", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            ProcessLauncher.LaunchClient(ProcessTypes.Play);
        }


        private void HostButtonC_Click(object sender, EventArgs e)
        {
            Webserver.CheckWebserver();
            // this code is buns but i have no other solution yet

            if (MapsTree.SelectedNode == null)
            {
                MessageBox.Show("Please select a map before hosting.", "Auroria", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                return;
            }

            if (MapsTree.SelectedNode.Tag == null)
            {
                MessageBox.Show("Please select a map before hosting.", "Auroria", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                return;
            }

            if (string.IsNullOrWhiteSpace(SelectedClient))
            {
                MessageBox.Show("Please select a client before hosting.", "Auroria", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                return;
            }

            if (!File.Exists(ClientSettings.config))
            {
                MessageBox.Show("ClientInfo.json file not found! Please make sure the client you selected has a ClientInfo.json file in its folder.", "Auroria", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (HostingTypeBox.SelectedItem.ToString() == "3D Host (default)")
            {
                ProcessLauncher.LaunchClient(ProcessTypes.Host, false);
                return;
            }
            else if (HostingTypeBox.SelectedItem.ToString() == "No 3D")
            {
                ProcessLauncher.LaunchClient(ProcessTypes.Host, true);
                return;
            }
            else if (HostingTypeBox.SelectedItem.ToString() == "Player Host")
            {
                ProcessLauncher.LaunchClient(ProcessTypes.PlayerHost, true);
                return;
            }
            else if (HostingTypeBox.SelectedItem.ToString() == "RCC Service")
            {
                ProcessLauncher.LaunchClient(ProcessTypes.RCCService, true);
                return;
            }
        }

        // Idk why all of this useless stuff is here, it was auto generated by VS but im not gonna
        // remove it because itll cause errors. Besides if it aint broke dont fix it. -Lucas
        private void MapsLbl_Click(object sender, EventArgs e)
        {

        }

        private void MapsList_SelectedIndexChanged(object sender, EventArgs e)
        {

        }


        private void MOTDLabel(object sender, EventArgs e)
        {

        }

        private void ClientList_SelectedIndexChanged(object sender, EventArgs e)
        {
            HostingTypeBox.Items.Clear();

            if (ClientList.SelectedItems.Count == 0)
            {
                return;
            }
            string clientSelectedlst = ClientList.SelectedItem.ToString();
            SelectedClient = clientSelectedlst;

            string json = File.ReadAllText(InfoFilePath);
            JObject obj = JObject.Parse(json);
            obj["Client"] = ClientList.SelectedItem.ToString();
            File.WriteAllText(InfoFilePath, obj.ToString());

            string errThumbnail = "Data\\ClientThmbnl\\ErrOrCstm\\ClientErCstm.png";

            if (!File.Exists(ClientSettings.thumbnail))
            {
                ClientPictureBox.ImageLocation = errThumbnail; //the crap works
            }
            else
            {
                ClientPictureBox.ImageLocation = ClientSettings.thumbnail;
            }

            if (!File.Exists(ClientSettings.config))
            {
                ClientInfoBox.Text = "Error, ClientInfo.Json doesn't exist! Which is needed in order for Auroria to launch the client properly, and to display client info! This can be caused by the Client folder itself being missing!"; // or maybe you forgot to add ClientInfo.json. ez fix!
            }
            else
            {
                ClientInfoBox.Text = ClientSettings.Description;
            }

            if (ClientSettings.Ability.threedHosting == true)
            {
                HostingTypeBox.Items.Add("3D Host (default)");
                HostingTypeBox.Items.Add("No 3D");
                HostingTypeBox.SelectedIndex = 0;
            }

            if (ClientSettings.Ability.PlayerHosting == true)
            {
                HostingTypeBox.Items.Add("Player Host");
                HostingTypeBox.SelectedIndex = 0;
            }

            if (ClientSettings.Ability.RCCHosting == true)
            {
                HostingTypeBox.Items.Add("RCC Service");
                HostingTypeBox.SelectedIndex = 0;
            }

        }

        private void ItemChanged(ListView listview, Button slot, string slotvar)
        {
            if (listview.SelectedItems.Count == 0)
            {
                UpdateBtn(listview, slot);
                SaveLoadedItm(slotvar, "");
                return;
            }

            ListViewItem selectedItem = listview.SelectedItems[0];
            string id = selectedItem.Tag.ToString();

            UpdateBtn(listview, slot);
            SaveLoadedItm(slotvar, id);
        }

        private void ClientInfoBox_TextChanged(object sender, EventArgs e)
        {

        }

        private void ClientPictureBox_Click(object sender, EventArgs e)
        {

        }

        private void DCButton_Click(object sender, EventArgs e)
        {
            // theres probably WAY better ways to do this but this is just how i did it because uh yeah
            string url = "https://discord.gg/vrwTt9A6zF";
            try
            {
                Process.Start(new ProcessStartInfo
                {
                    FileName = url,
                    UseShellExecute = true
                });
            }
            catch (Exception ex)
            {
                MessageBox.Show("Unable to open Discord URL: " + ex.Message);
            }
        }

        private void HatsSlot1_Click(object sender, EventArgs e)
        {
            ItemChanged(HatsListView, HatsSlot1, "HatSlot1");
        }

        private void HatsSlot2_Click(object sender, EventArgs e)
        {
            ItemChanged(HatsListView, HatsSlot2, "HatSlot2");
        }

        private void HatsSlot3_Click(object sender, EventArgs e)
        {
            ItemChanged(HatsListView, HatsSlot3, "HatSlot3");
        }

        private void HeadSlot1_Click(object sender, EventArgs e)
        {
            ItemChanged(HeadsListView, HeadSlot1, "Head");
        }

        private void FaceSlot1_Click(object sender, EventArgs e)
        {
            ItemChanged(FaceListView, FaceSlot1, "Face");
        }

        private void TShrtSlot1_Click(object sender, EventArgs e)
        {
            ItemChanged(TshrtListView, TshrtSlot1, "TShirt");
        }

        private void ShrtSlot1_Click(object sender, EventArgs e)
        {
            ItemChanged(ShirtsListView, ShrtSlot1, "Shirt");
        }

        private void PntsSlot1_Click(object sender, EventArgs e)
        {
            ItemChanged(PantsListView, PntsSlot1, "Pants");
        }

        private void CookieIMPRT_Click(object sender, EventArgs e)
        {
            string ROBLOCOOKIE = CookieBox.Text;
            File.ReadAllText(CookieDir);
            File.WriteAllText(CookieDir, ROBLOCOOKIE);

            MessageBox.Show("Cookie Imported Successfully.", "Auroria", MessageBoxButtons.OK, MessageBoxIcon.None);

        }

        private void AstURLRevert_Click(object sender, EventArgs e)
        {
            AssetURLBox.Text = "https://assetdelivery.roblox.com/v1/asset/?";
        }

        private void ShowWebserv_CheckedChanged(object sender, EventArgs e)
        {
            if (ShowWebserverBool.Checked == true)
            {
                string json = File.ReadAllText(InfoFilePath);
                JObject obj = JObject.Parse(json);

                obj["ShowWebserver"] = ShowWebserverBool.Checked;
                File.WriteAllText(InfoFilePath, obj.ToString());
            }
            else
            {
                string json = File.ReadAllText(InfoFilePath);
                JObject obj = JObject.Parse(json);

                obj["ShowWebserver"] = ShowWebserverBool.Checked; 
                File.WriteAllText(InfoFilePath, obj.ToString());
            }
        }

        private void SrvrIPbox_TextChanged(object sender, EventArgs e)
        {
            string json = File.ReadAllText(InfoFilePath);
            JObject obj = JObject.Parse(json);

            obj["ServerIP"] = SrvrIPbox.Text;
            File.WriteAllText(InfoFilePath, obj.ToString());
        }

        private void CreateAssetMetadata_Click(object sender, EventArgs e)
        {
            ItemMetadataCreator Window = new ItemMetadataCreator();
            Window.Show();
        }

        private void StudioButton_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(SelectedClient))
            {
                MessageBox.Show("Please select a client before opening studio.", "Auroria", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                return;
            }

            if (!File.Exists(ClientSettings.config))
            {
                MessageBox.Show("ClientInfo.json file not found! Please make sure the client you selected has a ClientInfo.json file in its folder.", "Auroria", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            ProcessLauncher.LaunchClient(ProcessTypes.Studio, false);
        }

        private void NewLoadingScreen2014_CheckedChanged(object sender, EventArgs e)
        {
            if (NewLoadingScreen2014.Checked == true)
            {
                string json = File.ReadAllText(InfoFilePath);
                JObject obj = JObject.Parse(json);

                obj["New2014Screen"] = NewLoadingScreen2014.Checked;
                File.WriteAllText(InfoFilePath, obj.ToString());
            }
            else
            {
                string json = File.ReadAllText(InfoFilePath);
                JObject obj = JObject.Parse(json);

                obj["New2014Screen"] = NewLoadingScreen2014.Checked;
                File.WriteAllText(InfoFilePath, obj.ToString());
            }
        }

        private void DisableAssetPack_Click(object sender, EventArgs e)
        {
            if (AssetPackBox.SelectedItem == null)
            {
                MessageBox.Show("Please select an asset pack to disable.", "Auroria", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                return;
            }
            string selectedAssetPack = AssetPackBox.SelectedItem.ToString();

            if (!selectedAssetPack.Contains("(disabled)"))
            {
                Directory.Move(Path.Combine(PathHelper.AssetPacksDir, selectedAssetPack), Path.Combine(PathHelper.AssetPacksDir, selectedAssetPack + " (disabled)"));
            }
            else
            {
                string selectedAssetPackWithoutDisabled = selectedAssetPack.Replace(" (disabled)", "");
                Directory.Move(Path.Combine(PathHelper.AssetPacksDir, selectedAssetPack), Path.Combine(PathHelper.AssetPacksDir, selectedAssetPackWithoutDisabled));
            }

            AssetPackBox.Items.Clear();
            foreach (string folder in Directory.GetDirectories(PathHelper.AssetPacksDir))
            {
                string AssetPackName = Path.GetFileName(folder);
                AssetPackBox.Items.Add(AssetPackName);
            }
        }

        private void MemberShipsBox_SelectedIndexChanged(object sender, EventArgs e)
        {
            string json = File.ReadAllText(InfoFilePath);
            JObject obj = JObject.Parse(json);

            obj["Membership"] = MemberShipsBox.SelectedItem.ToString();
            File.WriteAllText(InfoFilePath, obj.ToString());
        }
    }
}
