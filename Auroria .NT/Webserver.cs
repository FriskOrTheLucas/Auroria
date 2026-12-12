using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.IO;
using Newtonsoft.Json;
using System.Diagnostics;
using AuroriaResources;
using System.Windows.Forms;

namespace Auroria.NT
{
    public static class Webserver
    {
        static Process WebserverProcess;

        public static void StartWebserver()
        {
            bool showWebserver = PlayerSettings.ShowWebserver;
            ProcessStartInfo StartInfo = new ProcessStartInfo();

            StartInfo.FileName = Path.Combine("AuroriaWebserver.exe");
            StartInfo.UseShellExecute = true;
            if (showWebserver == true)
            {
                StartInfo.WindowStyle = ProcessWindowStyle.Normal;
            }
            else
            {
                StartInfo.WindowStyle = ProcessWindowStyle.Hidden;
            }
            WebserverProcess = Process.Start(StartInfo);
        }

        public static void StopWebserver()
        {
            if (WebserverProcess != null && !WebserverProcess.HasExited)
            {
                WebserverProcess.Kill();
                WebserverProcess = null;
            }
        }

        public static void CheckWebserver()
        {
            if (WebserverProcess == null || WebserverProcess.HasExited)
            {
                MessageBox.Show("Error: The webserver process was not detected. We will attempt to restart it, but before you click OK, open task manager to make sure the webserver stays open. If it closes, please contact a developer.", "Auroria", MessageBoxButtons.OK, MessageBoxIcon.Error);
                StartWebserver();
                return;
            }
        }
    }
}
