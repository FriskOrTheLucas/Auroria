using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using AuroriaResources;

namespace Auroria.NT
{
    class hostsfile
    {
        public static string HostFile = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.System), @"drivers\etc\hosts");

        public static void WriteHosts()
        {
            string[] entries =
            {
                ""
            };

            foreach (string domain in Certificates.domains)
            {
                try
                {
                    string entry = $"127.0.0.1\t{domain}";
                    entries[0] += entry + Environment.NewLine;
                    File.AppendAllLines(HostFile, entries);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error writing hosts: {ex.Message}");
                }
            }
        }

        public static void RemoveHosts()
        {
            try
            {
                if (!File.Exists(HostFile)) return;

                string[] lines = File.ReadAllLines(HostFile);

                var newLines = lines
                    .Where(line => line.IndexOf("roblox.com", StringComparison.OrdinalIgnoreCase) < 0)
                    .ToList();

                File.WriteAllLines(HostFile, newLines);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"An error occured with the remove hosts: {ex.Message}");
            }
        }

        public static void RemoveDebugHosts()
        {
            try
            {
                if (!File.Exists(HostFile)) return;

                string[] lines = File.ReadAllLines(HostFile);

                var newLines = lines
                    .Where(line => line.IndexOf("rbxdbg.com", StringComparison.OrdinalIgnoreCase) < 0)
                    .ToList();

                File.WriteAllLines(HostFile, newLines);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"An error occured with the remove hosts: {ex.Message}");
            }
        }
    }
}
