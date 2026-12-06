using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using AuroriaResources;
using System.IO;

namespace AuroriaWebserver
{
    internal static class flags
    {
        static string ClientAppSettingsFlag = Path.Combine(Directory.GetCurrentDirectory(), "Clients", ClientSettings.Client, "Flags", "ClientAppSettings.json");
        static string ClientSharedSettingsFlag = Path.Combine(Directory.GetCurrentDirectory(), "Clients", ClientSettings.Client, "Flags", "ClientSharedSettings.json");
        public static void SetFlags(HttpListenerContext context, string Setting)
        {
            Console.WriteLine("Received request for Setting: " + Setting);
            Console.WriteLine("Fast Flags Path: " + ClientAppSettingsFlag);
            Console.WriteLine("Fast Flags Path (again): " + ClientSharedSettingsFlag);
            if (!File.Exists(ClientAppSettingsFlag) || !File.Exists(ClientSharedSettingsFlag))
            {
                Console.WriteLine("Flags files not found. or client does not support fflags");
                context.Response.StatusCode = 404;
                context.Response.Close();
                return;
            }

            string set;
            if (Setting == "ClientAppSettings")
            {
                set = File.ReadAllText(ClientAppSettingsFlag);
            }
            else if (Setting == "ClientSharedSettings")
            {
                set = File.ReadAllText(ClientSharedSettingsFlag);
            }
            else
            {
                throw new Exception("Invalid Setting");
            }

            if (PlayerSettings.New2014Screen == true && ClientSettings.Ability.SupportsLoadingScreen == true)
            {
                set = set.Replace("{NewLoadingScreen}", "True");
                Console.WriteLine("New Loading Screen is enabled"); 
            }
            else
            {
               set = set.Replace("{NewLoadingScreen}", "False");
               Console.WriteLine("New Loading Screen is disabled");
            }

            byte[] buffer = Encoding.UTF8.GetBytes(set);
            context.Response.ContentType = "application/json";
            context.Response.ContentLength64 = buffer.Length;
            context.Response.OutputStream.Write(buffer, 0, buffer.Length);
            context.Response.OutputStream.Close();
            Console.WriteLine("Responded with Setting: " + Setting);
        }
    }
}
