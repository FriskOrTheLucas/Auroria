using System;
using System.Net;

namespace AuroriaWebserver
{
    internal class Program
    {
        static void Main()
        {
            HttpListener Server = new HttpListener();

            Server.Prefixes.Add("http://roblox.com/");
            Server.Prefixes.Add("http://www.roblox.com/");
            Server.Prefixes.Add("http://api.roblox.com/");
            Server.Prefixes.Add("http://versioncompatibility.api.roblox.com/");
            Server.Prefixes.Add("http://clientsettings.api.roblox.com/");
            Server.Prefixes.Add("http://wiki.roblox.com/");
            Server.Prefixes.Add("http://data.roblox.com/");
            Server.Prefixes.Add("http://rbxdbg.com/");
            Server.Prefixes.Add("http://www.rbxdbg.com/");
            Server.Prefixes.Add("https://roblox.com/");
            Server.Prefixes.Add("https://www.roblox.com/");
            Server.Prefixes.Add("https://api.roblox.com/");
            Server.Prefixes.Add("https://versioncompatibility.api.roblox.com/");
            Server.Prefixes.Add("https://clientsettings.api.roblox.com/");
            Server.Prefixes.Add("https://wiki.roblox.com/");
            Server.Prefixes.Add("https://data.roblox.com/");
            Server.Prefixes.Add("https://rbxdbg.com/");
            Server.Prefixes.Add("https://www.rbxdbg.com/");

            Server.Start();

            Console.WriteLine("Server started. Listening on Auroria Webserver Domain");

            var os = Environment.OSVersion;
            bool isXp = (os.Platform == PlatformID.Win32NT) && (os.Version.Major == 5) && (os.Version.Minor == 1);

            if (isXp != true)
            {
                Console.WriteLine("OS is NOT Windows XP");
                ServicePointManager.SecurityProtocol = (SecurityProtocolType)3072;
            }

            while (true)
            {
                try
                {
                    HttpListenerContext Context = Server.GetContext();
                    Route.HandleRequest(Context);
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Exception: {ex.Message} (If you closed out of the roblox window too quickly this can happen. If not, please report this issue.)");
                }
            }
        }
    }
}
