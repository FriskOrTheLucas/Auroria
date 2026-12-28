using System;
using System.Text;
using System.Net;
using System.IO;
using AuroriaResources;
using AuroriaResources.Signing;

namespace AuroriaWebserver.Game
{
    public static class ScriptsHandler
    {
        public static void HandleJoin(HttpListenerContext context)
        {
            try
            {
                HttpListenerRequest request = context.Request;
                HttpListenerResponse response = context.Response;

                string ip = request.QueryString["serverIP"] ?? "localhost";
                string port = request.QueryString["serverPort"] ?? "53640";
                string playername = request.QueryString["userName"] ?? "Player";
                string playerid = request.QueryString["userID"] ?? "1";

                Console.WriteLine("Join URL was called!");
                Console.WriteLine("Getting Client Script: " + ReturnJoinStudioScript("join"));
                string ReadWriteJoinscript = File.ReadAllText(ReturnJoinStudioScript("join"));
                ReadWriteJoinscript = ReadWriteJoinscript.Replace("{userid}", playerid);
                ReadWriteJoinscript = ReadWriteJoinscript.Replace("{username}", playername);
                ReadWriteJoinscript = ReadWriteJoinscript.Replace("{charapp}", PathHelper.GenerateCharacterAppearance);
                Console.WriteLine("Recevied Charapp URL: " + PathHelper.GenerateCharacterAppearance);
                ReadWriteJoinscript = ReadWriteJoinscript.Replace("{ip}", ip);
                ReadWriteJoinscript = ReadWriteJoinscript.Replace("{port}", port);
                ReadWriteJoinscript = ReadWriteJoinscript.Replace("{MemberShip}", PlayerSettings.MemberShip);
                if (PlayerSettings.New2014Screen == true)
                {
                    ReadWriteJoinscript = ReadWriteJoinscript.Replace("{NewLoadingScreen}", "True");
                    Console.WriteLine("New Loading Screen is enabled");
                }
                else
                {
                    ReadWriteJoinscript = ReadWriteJoinscript.Replace("{NewLoadingScreen}", "False");
                    Console.WriteLine("New Loading Screen is disabled");
                }
                Console.WriteLine("Rewriting script values..");

                string responseString = ScriptSign.SignScript(ReadWriteJoinscript, "");

                byte[] buffer = Encoding.UTF8.GetBytes(responseString);

                response.ContentLength64 = buffer.Length;
                response.OutputStream.Write(buffer, 0, buffer.Length);
                response.OutputStream.Close();
                response.Close();
                Console.WriteLine("Done!");
            }
            catch (Exception ex)
            {
                HttpListenerResponse response = context.Response;
                Console.WriteLine("Error in HandleJoin: " + ex.Message);
                byte[] buffer = Encoding.UTF8.GetBytes("An unexpected error occured when getting the join script: " + ex.Message);
                response.ContentLength64 = buffer.Length;
                response.OutputStream.Write(buffer, 0, buffer.Length);
                response.OutputStream.Close();
                response.Close();
            }
        }

        public static void HandleVisit(HttpListenerContext context)
        {
            try
            {
                HttpListenerRequest request = context.Request;
                HttpListenerResponse response = context.Response;

                string playername = request.QueryString["userName"] ?? "Player";
                string playerid = request.QueryString["userID"] ?? "1";

                Console.WriteLine("Join URL was called!");
                Console.WriteLine("Getting Client Script: " + ClientSettings.VisitScript);
                string ReadWriteVisitscript = File.ReadAllText(ClientSettings.VisitScript);
                ReadWriteVisitscript = ReadWriteVisitscript.Replace("{userid}", playerid);
                ReadWriteVisitscript = ReadWriteVisitscript.Replace("{username}", playername);
                ReadWriteVisitscript = ReadWriteVisitscript.Replace("{charapp}", PathHelper.GenerateCharacterAppearance);
                Console.WriteLine("Recevied Charapp URL: " + PathHelper.GenerateCharacterAppearance);

                string responseString = ScriptSign.SignScript(ReadWriteVisitscript, "");

                byte[] buffer = Encoding.UTF8.GetBytes(responseString);

                response.ContentLength64 = buffer.Length;
                response.OutputStream.Write(buffer, 0, buffer.Length);
                response.OutputStream.Close();
                response.Close();
                Console.WriteLine("Done!");
            }
            catch (Exception ex)
            {
                HttpListenerResponse response = context.Response;
                Console.WriteLine("Error in HandleJoin: " + ex.Message);
                byte[] buffer = Encoding.UTF8.GetBytes("An unexpected error occured when getting the visit script: " + ex.Message);
                response.ContentLength64 = buffer.Length;
                response.OutputStream.Write(buffer, 0, buffer.Length);
                response.OutputStream.Close();
                response.Close();
            }
        }

        public static string ReturnJoinStudioScript(string Script) // terrible thing method but it works for now
        {
            if (Script == "join")
            {
                if (File.Exists(ClientSettings.JoinScript))
                    return ClientSettings.JoinScript;
                else
                    return ClientSettings.JoinScriptAlt;
            }
            if (Script == "studio")
            {
                if (File.Exists(ClientSettings.StudioScript))
                    return ClientSettings.StudioScript;
                else
                    return ClientSettings.StudioScriptAlt;
            }
            else
            {
                return "Script not supported.";
            }
        }

        public static void HandleStudio(HttpListenerContext context)
        {
            try
            {
                HttpListenerRequest request = context.Request;
                HttpListenerResponse response = context.Response;

                Console.WriteLine("Studio.ashx URL was called!");
                Console.WriteLine("Getting Client Script: " + ReturnJoinStudioScript("studio"));
                string ReadStudio = File.ReadAllText(ReturnJoinStudioScript("studio"));
                string script = ScriptSign.SignScript(ReadStudio, "");

                byte[] buffer = Encoding.UTF8.GetBytes(script);
                response.ContentLength64 = buffer.Length;
                response.OutputStream.Write(buffer, 0, buffer.Length);
                response.OutputStream.Close();
                response.Close();
                Console.WriteLine("Done!");
            }
            catch (Exception ex)
            {
                HttpListenerResponse response = context.Response;
                Console.WriteLine("Error in HandleStudio: " + ex.Message);
                byte[] buffer = Encoding.UTF8.GetBytes("An unexpected error occured when getting the studio script: " + ex.Message);
                response.ContentLength64 = buffer.Length;
                response.OutputStream.Write(buffer, 0, buffer.Length);
                response.OutputStream.Close();
                response.Close();
            }
        }

        public static void HandleGameserver(HttpListenerContext context)
        {
            try
            {
                HttpListenerRequest request = context.Request;
                HttpListenerResponse response = context.Response;

                string port = request.QueryString["port"] ?? "53640";

                Console.WriteLine("Host URL was called!");
                Console.WriteLine("Getting Client Script: " + ClientSettings.GameserverScript);
                string ReadWriteGameServscript = File.ReadAllText(ClientSettings.GameserverScript);
                ReadWriteGameServscript = ReadWriteGameServscript.Replace("{port}", port);
                Console.WriteLine("Rewriting script port..");
                Console.WriteLine("Script port rewritten to: " + port);

                string responseString = ScriptSign.SignScript(ReadWriteGameServscript, "");

                byte[] buffer = Encoding.UTF8.GetBytes(responseString);

                response.ContentLength64 = buffer.Length;
                response.OutputStream.Write(buffer, 0, buffer.Length);
                response.OutputStream.Close();
                response.Close();
                Console.WriteLine("Done!");
            }
            catch (Exception ex)
            {
                HttpListenerResponse response = context.Response;
                Console.WriteLine("Error in HandleHost: " + ex.Message);
                byte[] buffer = Encoding.UTF8.GetBytes("An unexpected error occured when getting the gameserver script: " + ex.Message);
                response.ContentLength64 = buffer.Length;
                response.OutputStream.Write(buffer, 0, buffer.Length);
                response.OutputStream.Close();
                response.Close();
            }
        }
    }
}
