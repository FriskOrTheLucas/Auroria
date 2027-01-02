using AuroriaWebserver.Asset;
using AuroriaWebserver.Game;
using AuroriaWebserver.IDE;
using AuroriaWebserver.staticHTML;
using AuroriaWebserver.Get;
using AuroriaWebserver.API;
using System;
using System.Net;
using System.Text;
using System.IO;
using AuroriaResources;
using System.Diagnostics;


namespace AuroriaWebserver
{
    internal class Route
    {
        public static void HandleRequest(HttpListenerContext context)
        {
            string AbsolutePath = context.Request.Url.AbsolutePath.ToLower();
            // I know thats kinda useless right now but that make the code looks more clean
            // -creds to rickkkkk for making this -Lucas
            Console.WriteLine($"Request: {context.Request.RawUrl}");

            if (AbsolutePath.Equals("/game/join.ashx"))
            {
                ScriptsHandler.HandleJoin(context);
            }

            if (AbsolutePath.Equals("/ide/clienttoolbox.aspx"))
            {
                Console.WriteLine("Toolbox request sent");
                Toolbox.HandleToolbox(context);
            }

            if (AbsolutePath.Equals("/ide/landing.aspx") || AbsolutePath.Equals("/ide/start.aspx"))
            {
                Console.WriteLine("Landing Request sent");
                Landing.HandleLanding(context);
            }

            if (AbsolutePath.Equals("/ide/style.css"))
            {
                Console.WriteLine("Style Request sent");
                HttpListenerResponse response = context.Response;

                byte[] buffer = File.ReadAllBytes(@"Data\Static\Landing\style.css");
                response.ContentLength64 = buffer.Length;
                response.OutputStream.Write(buffer, 0, buffer.Length);
                response.OutputStream.Close();
            }

            if (AbsolutePath.Equals("/ide/css/toolbox.css"))
            {
                Console.WriteLine("Toolbox CSS Request sent");
                HttpListenerResponse response = context.Response;
                byte[] buffer = File.ReadAllBytes(@"Toolbox\toolbox.css");
                response.ContentLength64 = buffer.Length;
                response.OutputStream.Write(buffer, 0, buffer.Length);
                response.OutputStream.Close();
            }

            if (AbsolutePath.Equals("/staticassets/"))
            {
                Console.WriteLine("Logo request Sent");
                StaticAssetsHandler.HandleStatic(context);
            }

            if (AbsolutePath.Equals("/getallowedsecurityversions/"))
            {
                Console.WriteLine("SecurityVersions request sent.");
                GetAllowed.SecurityVersions(context);
            }

            if (AbsolutePath.Equals("/getallowedmd5hashes/"))
            {
                Console.WriteLine("MD5Hashes request sent.");
                GetAllowed.MD5Hashes(context);
            }

            if (AbsolutePath.Equals("/game/gameserver.ashx"))
            {
                ScriptsHandler.HandleGameserver(context);
            }

            if (AbsolutePath.Equals("/game/visit.ashx"))
            {
                ScriptsHandler.HandleVisit(context);
            }

            if (AbsolutePath.Equals("/game/studio.ashx"))
            {
                ScriptsHandler.HandleStudio(context);
            }

            if (AbsolutePath.Equals("/asset/bodycolors.ashx"))
            {
                BodyColor.HandleBodyColor(context);
            }

            if (AbsolutePath.Equals("/asset/characterfetch.ashx"))
            {
                Console.WriteLine("Character Fetch recieved.");
                CharacterFetch.HandleFetch(context);
            }

            if (AbsolutePath.Equals("/v1.1/avatar-fetch/") || AbsolutePath.Equals("/v1.1/avatar-fetch"))
            {
                AvatarFetch.HandleFetch(context);
            }

            if (AbsolutePath.Equals("/asset/getscriptstate.ashx"))
            {
                GetScriptState.DoThing(context);
            }

            if (AbsolutePath.Equals("/error/reportdialog.aspx"))
            {
                Console.WriteLine("report dialog recieved.");
                HttpListenerResponse response = context.Response;

                string responseString = "just close out of this lol";

                byte[] buffer = Encoding.UTF8.GetBytes(responseString);

                response.ContentLength64 = buffer.Length;
                response.OutputStream.Write(buffer, 0, buffer.Length);
                response.OutputStream.Close();
            }

            if (AbsolutePath.Equals("/latency-measurements/get-servers-to-ping"))
            {
                Console.WriteLine("Get Servers to Ping request recieved.");
                HttpListenerResponse response = context.Response;
                string responseString = "";
                byte[] buffer = Encoding.UTF8.GetBytes(responseString);
                response.ContentLength64 = buffer.Length;
                response.OutputStream.Write(buffer, 0, buffer.Length);
                response.OutputStream.Close();
            }

            if (AbsolutePath.Equals("/asset/") || AbsolutePath.Equals("/asset"))
            {
                AssetDelivery.HandleDelivery(context);
            }

            if (AbsolutePath.Equals("/game/machineconfiguration.ashx"))
            {
                context.Response.StatusCode = 200;
                context.Response.ContentLength64 = 0;
                context.Response.OutputStream.Close();
            }

            if (AbsolutePath.Equals("/game/keepalivepinger.ashx"))
            {
                context.Response.StatusCode = 200;
                context.Response.ContentLength64 = 0;
                context.Response.OutputStream.Close();
            }

            if (AbsolutePath.Equals("/error/dmp.ashx"))
            {
                context.Response.StatusCode = 200;
                context.Response.ContentLength64 = 0;
                context.Response.OutputStream.Close();
            }

            if (AbsolutePath.Equals("/error/lua.ashx"))
            {
                context.Response.StatusCode = 200;
                context.Response.ContentLength64 = 0;
                context.Response.OutputStream.Close();
            }

            if (AbsolutePath.Equals("/game/logout.ashx"))
            {
                context.Response.StatusCode = 200;
                context.Response.ContentLength64 = 0;
                context.Response.OutputStream.Close();
            }

            if (AbsolutePath.Equals("/users/get-studio-experiment-enrollments"))
            {
                Console.WriteLine("Returning OK");
                context.Response.StatusCode = 200;
                context.Response.ContentLength64 = 0;
                context.Response.OutputStream.Close();
            }

            if (AbsolutePath.Equals("/users/get-experiment-enrollments"))
            {
                Console.WriteLine("Returning OK");
                context.Response.StatusCode = 200;
                context.Response.ContentLength64 = 0;
                context.Response.OutputStream.Close();
            }

            if (AbsolutePath.Equals("/game/getcurrentuser.ashx"))
            {
                Console.WriteLine("Get Current User Request");
                context.Response.StatusCode = 200;
                string ResponseUserId = PlayerSettings.ID;
                byte[] buffer = Encoding.UTF8.GetBytes(ResponseUserId);
                context.Response.ContentLength64 = buffer.Length;
                context.Response.OutputStream.Write(buffer, 0, buffer.Length);
                context.Response.OutputStream.Close();
                Console.WriteLine("Responded with UserID: " + ResponseUserId);
            }

            if (AbsolutePath.Equals("/setting/quietget/clientappsettings/"))
            {
                Console.WriteLine("fflags requested");
                flags.SetFlags(context, "ClientAppSettings");
            }

            if (AbsolutePath.Equals("/setting/quietget/clientsharedsettings/"))
            {
                Console.WriteLine("fflags requested");
                flags.SetFlags(context, "ClientSharedSettings");
            }


            if (AbsolutePath.Equals("/analytics/measurement.ashx"))
            {
                context.Response.StatusCode = 200;
                context.Response.ContentLength64 = 0;
                context.Response.OutputStream.Close();
                Console.WriteLine("Responded /analytics/measurement.ashx correctly");
            }

            if (AbsolutePath.Equals("/login/negotiate.ashx"))
            {
                context.Response.StatusCode = 200;
                context.Response.ContentLength64 = 0;
                context.Response.OutputStream.Close();
            }

            if (AbsolutePath.Equals("/game/luawebservice/handlesocialrequest.ashx"))
            {
                Console.WriteLine("Handle Social Request recieved");
                context.Response.StatusCode = 200;
                context.Response.ContentLength64 = 0;
                context.Response.OutputStream.Close();
                // note that this is temporary.
            }

            if (AbsolutePath.Equals("/v1.1/counters/increment/") ||AbsolutePath.Equals("/v1.1/multiincrement/"))
            {
                Console.WriteLine("increment request");
                context.Response.StatusCode = 200;
                context.Response.ContentLength64 = 0;
                context.Response.OutputStream.Close();
            }

            if (AbsolutePath.Equals("/v1.1/game-start-info/"))
            {
                string jsonResponse = "{\"gameAvatarType\":\"MorphR6\"}";
                Console.WriteLine("game start info request");
                byte[] buffer = Encoding.UTF8.GetBytes(jsonResponse);
                context.Response.ContentType = "application/json";
                context.Response.ContentLength64 = buffer.Length;
                context.Response.OutputStream.Write(buffer, 0, buffer.Length);
                context.Response.OutputStream.Close();
            }

            if (AbsolutePath.Equals("/universes/validate-place-join"))
            {
                string jsonResponse = "{\"true\"}";
                Console.WriteLine("validate place join request");
                byte[] buffer = Encoding.UTF8.GetBytes(jsonResponse);
                context.Response.ContentType = "application/json";
                context.Response.ContentLength64 = buffer.Length;
                context.Response.OutputStream.Write(buffer, 0, buffer.Length);
                context.Response.OutputStream.Close();
            }

            if (AbsolutePath.Equals("/user/multi-following-exists"))
            {
                string jsonResponse = "{\"followings\":}";
                Console.WriteLine("multi following request");
                byte[] buffer = Encoding.UTF8.GetBytes(jsonResponse);
                context.Response.ContentType = "application/json";
                context.Response.ContentLength64 = buffer.Length;
                context.Response.OutputStream.Write(buffer, 0, buffer.Length);
                context.Response.OutputStream.Close();
            }

            if (AbsolutePath.Equals("/marketplace/productinfo") || AbsolutePath.Equals("userblock/getblockedusers"))
            {
                // i give up
                string jsonResponse = "{\"no\"}";
                Console.WriteLine("Marketplace Product Info Request");
                byte[] buffer = Encoding.UTF8.GetBytes(jsonResponse);
                context.Response.ContentType = "application/json";
                context.Response.ContentLength64 = buffer.Length;
                context.Response.OutputStream.Write(buffer, 0, buffer.Length);
                context.Response.OutputStream.Close();
            }

            if (AbsolutePath.Equals("/game/validate-machine"))
            {
                string jsonResponse = "{\"success\":true}";
                Console.WriteLine("Validate Machine Request");
                byte[] buffer = Encoding.UTF8.GetBytes(jsonResponse);
                context.Response.ContentType = "application/json";
                context.Response.ContentLength64 = buffer.Length;
                context.Response.OutputStream.Write(buffer, 0, buffer.Length);
                context.Response.OutputStream.Close();
            }

            if (AbsolutePath.Equals("/game/report-stats"))
            {
                string jsonResponse = "{\"success\":true}";
                Console.WriteLine("Report Stats request");
                byte[] buffer = Encoding.UTF8.GetBytes(jsonResponse);
                context.Response.ContentType = "application/json";
                context.Response.ContentLength64 = buffer.Length;
                context.Response.OutputStream.Write(buffer, 0, buffer.Length);
                context.Response.OutputStream.Close();
            }

            if (AbsolutePath.Equals("/asset/toolboxitem.ashx"))
            {
                Console.WriteLine("Toolbox Item Requested");
                ToolboxGet.GetToolboxItem(context);
            }
        }
    }
}