using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Net;
using AuroriaResources;
using System.IO;

namespace AuroriaWebserver.Get
{
    public static class GetAllowed
    {
        public static string HashPath = Path.Combine(Directory.GetCurrentDirectory(), "Clients", ClientSettings.Client, "Hashes");
        public static void MD5Hashes(HttpListenerContext context)
        {
            string MD5Dir = Path.Combine(HashPath, "MD5.json");
            if (!File.Exists(MD5Dir))
            {
                Console.WriteLine("MD5 Not found.");
                context.Response.StatusCode = 404;
                context.Response.Close();
                return;
            }
            string Hash = File.ReadAllText(MD5Dir);

            byte[] buffer = Encoding.UTF8.GetBytes(Hash);
            context.Response.ContentType = "application/json";
            context.Response.ContentLength64 = buffer.Length;
            context.Response.OutputStream.Write(buffer, 0, buffer.Length);
            context.Response.OutputStream.Close();
            Console.WriteLine("Responded: " + Hash);
        }

        public static void SecurityVersions(HttpListenerContext context)
        {
            string SecurityDir = Path.Combine(HashPath, "SecurityVersions.json");
            if (!File.Exists(SecurityDir))
            {
                Console.WriteLine("SecurityVersions Not found.");
                context.Response.StatusCode = 404;
                context.Response.Close();
                return;
            }
            string Hash = File.ReadAllText(SecurityDir);

            byte[] buffer = Encoding.UTF8.GetBytes(Hash);
            context.Response.ContentType = "application/json";
            context.Response.ContentLength64 = buffer.Length;
            context.Response.OutputStream.Write(buffer, 0, buffer.Length);
            context.Response.OutputStream.Close();
            Console.WriteLine("Responded: " + Hash);
        }
    }
}
