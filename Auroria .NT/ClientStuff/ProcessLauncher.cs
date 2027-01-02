using Auroria.NT.Resources;
using AuroriaResources;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.NetworkInformation;
using System.Runtime.Remoting.Contexts;
using System.Text;
using System.Windows.Forms;
using System.Threading;

namespace Auroria.NT.ClientStuff
{
    internal static class ProcessLauncher
    {
        public static void LaunchClient(ProcessTypes LaunchType, bool Is3dhosting = false)
        {
            // wakeyj was here
            string IpAndPort = PlayerSettings.ServerAddress;
            string[] parts = IpAndPort.Split(':');
            string serverip = parts[0];
            string serverport = parts[1];

            if (string.IsNullOrWhiteSpace(ClientSettings.Client))
            {
                MessageBox.Show("Error: No Client Selected.");
                return;
            }

            if (LaunchType == ProcessTypes.Play)
            {
                if (string.IsNullOrEmpty(ClientSettings.Player.Client))
                {
                    MessageBox.Show("The selected client does not have a player.");
                    return;
                }

                string text1 = Path.Combine(Directory.GetCurrentDirectory(), "Clients", ClientSettings.Client);
                string text2 = Path.Combine(text1, ClientSettings.Player.Directory);
                if (!Directory.Exists(text2))
                {
                    MessageBox.Show($"Failed to get client player folder {text2}, Directory does not exist.");
                }
                string fullclientdir = Path.Combine(text2, ClientSettings.Player.Client);
                if (!File.Exists(fullclientdir))
                {
                    MessageBox.Show($"Failed to get client executable {fullclientdir}, Directory does not exist.");
                }

                string args = CreateURL.CreateJoinUrl(serverip, serverport, PlayerSettings.Name, PlayerSettings.ID);

                try
                {
                    Process LaunchedProcess = new Process();
                    LaunchedProcess.StartInfo.FileName = fullclientdir;
                    LaunchedProcess.StartInfo.WorkingDirectory = text2;
                    LaunchedProcess.StartInfo.Arguments = string.Format(ClientSettings.Player.Arguments, args);
                    LaunchedProcess.Start();
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Failed to launch client, error: {ex}");
                }
            }

            if (LaunchType == ProcessTypes.Host)
            {
                if (string.IsNullOrEmpty(ClientSettings.Host.Client))
                {
                    MessageBox.Show("The selected client does not have a player.");
                    return;
                }

                string text1 = Path.Combine(Directory.GetCurrentDirectory(), "Clients", ClientSettings.Client);
                string text2 = Path.Combine(text1, ClientSettings.Host.Directory);
                if (!Directory.Exists(text2))
                {
                    MessageBox.Show($"Failed to get client host folder {text2}, Directory does not exist.");
                }
                string fullclientdir = Path.Combine(text2, ClientSettings.Host.Client);
                if (!File.Exists(fullclientdir))
                {
                    MessageBox.Show($"Failed to get client executable {fullclientdir}, Directory does not exist.");
                }

                string args = CreateURL.CreateGameServURL(ushort.Parse(serverport));

                try
                {
                    Process LaunchedProcess = new Process();
                    LaunchedProcess.StartInfo.FileName = fullclientdir;
                    LaunchedProcess.StartInfo.WorkingDirectory = text2;
                    if (Is3dhosting)
                    {
                        LaunchedProcess.StartInfo.Arguments = string.Format("-no3d " + ClientSettings.Host.Arguments, args);
                    }
                    else
                    {
                        LaunchedProcess.StartInfo.Arguments = string.Format(ClientSettings.Host.Arguments, args);
                    }
                    LaunchedProcess.Start();
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Failed to launch client, error: {ex}");
                }
            }

            if (LaunchType == ProcessTypes.RCCService)
            {
                string Job = Guid.NewGuid().ToString();
                if (string.IsNullOrEmpty(ClientSettings.RCCHost.Client))
                {
                    MessageBox.Show("The selected client does not have a RCCService.");
                    return;
                }

                string text1 = Path.Combine(Directory.GetCurrentDirectory(), "Clients", ClientSettings.Client);
                string text2 = Path.Combine(text1, ClientSettings.RCCHost.Directory);
                string rccpath = Path.Combine(text2, ClientSettings.RCCHost.Client);
                string gameservertxtpath = Path.Combine(rccpath, "gameserver.txt");

                string scriptpath = Path.Combine(text1, "Scripts");
                string TextPath = Path.Combine(scriptpath, ClientSettings.RCCHost.TextFile);

                string Contents = File.ReadAllText(TextPath);
                Contents = Contents.Replace("{guid}", Job);
                Contents = Contents.Replace("{port}", serverport);

                int port = Enumerable.Range(65535, 6000).First(p => !IPGlobalProperties.GetIPGlobalProperties().GetActiveTcpListeners().Any(g => g.Port == p)); // took me forever to figure ts out
                if (port == int.Parse(serverport))
                {
                    MessageBox.Show($"Failed to launch RCC service because the port is the same as the server port");
                }

                try
                {
                    Process LaunchedProcess = new Process();
                    LaunchedProcess.StartInfo.FileName = rccpath;
                    LaunchedProcess.StartInfo.WorkingDirectory = text2;
                    LaunchedProcess.StartInfo.Arguments = string.Format(ClientSettings.RCCHost.Arguments, port);
                    LaunchedProcess.Start();

                    if (ClientSettings.RCCHost.SOAP == true)
                    {
                        if (LaunchedProcess != null)
                        {
                            // TOOK ME 427845285462854262 YEARS TO FIGURE OUT.
                            // Basically what it does is if the port isnt being used then it does nothing
                            while (!IPGlobalProperties.GetIPGlobalProperties().GetActiveTcpListeners().Any(g => g.Port == port)) { }
                            // but then when the port is actually being used it continues
                            // this stops the stupid error i was having
                            Thread.Sleep(350); 
                            HttpWebRequest request = (HttpWebRequest)WebRequest.Create("http://127.0.0.1:" + port);

                            request.Method = "POST";
                            request.ContentType = "text/plain; charset=us-ascii";
                            request.Headers.Add("SOAPAction", "http://roblox.com/OpenJob");

                            byte[] data = Encoding.ASCII.GetBytes(Contents);
                            request.ContentLength = data.Length;

                            using (Stream stream = request.GetRequestStream())
                            {
                                stream.Write(data, 0, data.Length);
                            }

                            using (HttpWebResponse response = (HttpWebResponse)request.GetResponse())
                            {
                                if (response.StatusCode != HttpStatusCode.OK)
                                {
                                    MessageBox.Show($"Failed to launch send soap request because the status code is {response.StatusCode} instead of OK: {response.StatusDescription}");
                                    return;
                                }
                            }
                        }
                    }
                    else
                    {
                        File.WriteAllText(gameservertxtpath, Contents);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Failed to launch rcc service, error: {ex}");
                }

            }

            if (LaunchType == ProcessTypes.PlayerHost)
            {
                if (string.IsNullOrEmpty(ClientSettings.Host2.Client))
                {
                    MessageBox.Show("The selected client does not have a player.");
                    return;
                }

                string text1 = Path.Combine(Directory.GetCurrentDirectory(), "Clients", ClientSettings.Client);
                string text2 = Path.Combine(text1, ClientSettings.Host2.Directory);
                if (!Directory.Exists(text2))
                {
                    MessageBox.Show($"Failed to get client host folder {text2}, Directory does not exist.");
                }
                string fullclientdir = Path.Combine(text2, ClientSettings.Host2.Client);
                if (!File.Exists(fullclientdir))
                {
                    MessageBox.Show($"Failed to get client executable {fullclientdir}, Directory does not exist.");
                }

                string args = CreateURL.CreateGameServURL(ushort.Parse(serverport));

                try
                {
                    Process LaunchedProcess = new Process();
                    LaunchedProcess.StartInfo.FileName = fullclientdir;
                    LaunchedProcess.StartInfo.WorkingDirectory = text2;
                    LaunchedProcess.StartInfo.Arguments = string.Format(ClientSettings.Host2.Arguments, args);
                    LaunchedProcess.Start();
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Failed to launch client, error: {ex}");
                }
            }

            if (LaunchType == ProcessTypes.Studio)
            {
                if (string.IsNullOrEmpty(ClientSettings.Studio.Client))
                {
                    MessageBox.Show("The selected client does not have a studio client.");
                    return;
                }

                string text1 = Path.Combine(Directory.GetCurrentDirectory(), "Clients", ClientSettings.Client);
                string text2 = Path.Combine(text1, ClientSettings.Studio.Directory);
                if (!Directory.Exists(text2))
                {
                    MessageBox.Show($"Failed to get client studio folder {text2}, Directory does not exist.");
                }
                string fullclientdir = Path.Combine(text2, ClientSettings.Studio.Client);
                if (!File.Exists(fullclientdir))
                {
                    MessageBox.Show($"Failed to get client executable {fullclientdir}, Directory does not exist.");
                }
                try
                {
                    Process LaunchedProcess = new Process();
                    LaunchedProcess.StartInfo.FileName = fullclientdir;
                    LaunchedProcess.StartInfo.WorkingDirectory = text2;
                    LaunchedProcess.Start();
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Failed to launch client, error: {ex}");
                }
            }
        }
    }
}
