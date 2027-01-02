using System;
using System.Net;
using AuroriaResources;

namespace AuroriaWebserver
{
    internal class Program
    {
        static void Main()
        {
            HttpListener Server = new HttpListener();

            AddDomains(Server, "http");
            Console.WriteLine("Successfully added HTTP Domains to the server");
            AddDomains(Server, "https");
            Console.WriteLine("Successfully added HTTPS Domains to the server");

            Server.Start();

            Console.WriteLine("Server started. Listening on Auroria Webserver Domains");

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

        static void AddDomains(HttpListener Server, string Protocol)
        {
            foreach(string Domain in Certificates.domains)
            {
                Server.Prefixes.Add($"{Protocol}://{Domain}/");
            }
        }
    }
}
