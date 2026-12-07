using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Text;

namespace AuroriaWebserver.Asset
{
    public static class ToolboxGet
    {
        public static void GetToolboxItem(HttpListenerContext context)
        {
            string ID = context.Request.QueryString["id"] ?? "Bunk Bed";

            if (Directory.Exists("Toolbox"))
            {
                if (File.Exists($"Toolbox/{ID}.rbxm"))
                {
                    Console.WriteLine($"Toolbox item {ID} requested.");
                    byte[] buffer = File.ReadAllBytes($"Toolbox/{ID}.rbxm");
                    context.Response.ContentLength64 = buffer.Length;
                    context.Response.OutputStream.Write(buffer, 0, buffer.Length);
                    context.Response.OutputStream.Close();
                    Console.WriteLine("Returned item: " + ID + ".rbxm");
                }
            }
        }
    }
}
