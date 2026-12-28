using AuroriaResources;
using AuroriaResources.Signing;
using System;
using System.IO;
using System.Net;
using System.Text;
using System.Net.Http;

namespace AuroriaWebserver.Asset
{
    public static class AssetDelivery
    {
        static readonly string cookie = @"data\cookie.txt";

        public static void HandleDelivery(HttpListenerContext context)
        {
            string cookiecheck = File.ReadAllText(cookie);
            HttpListenerResponse response = context.Response;
            HttpListenerRequest request = context.Request;

            string id = request.QueryString["id"] ?? "1818";
            string version = request.QueryString["version"] ?? "1";

            if (Directory.Exists(PathHelper.AssetPacksDir))
            {
                foreach (var Directories in Directory.GetDirectories(PathHelper.AssetPacksDir))
                {
                    if (!Directories.Contains("(disabled)")) //this is hella jank but it works for now
                    {
                        foreach (var file in Directory.GetFiles(Directories))
                        {
                            if (file.Contains(id + ".png") || file.Contains(id + ".rbxm") || file.Contains(id + ".mesh"))
                            {
                                try
                                {
                                    Console.WriteLine("Local Assetpack Asset Found: " + id);
                                    byte[] buffer = File.ReadAllBytes(file);
                                    response.ContentType = "application/octet-stream";
                                    response.ContentLength64 = buffer.Length;
                                    response.OutputStream.Write(buffer, 0, buffer.Length);
                                    response.OutputStream.Close();
                                    return;
                                }
                                catch (Exception ex)
                                {
                                    Console.WriteLine("Error occurred while getting Assetpack Asset: " + ex.Message);
                                    context.Response.StatusCode = (int)HttpStatusCode.InternalServerError;
                                    string jsonResponse = "{\"message\": \"An error has occurred while getting the asset. We are sorry.\"}";
                                    Console.WriteLine("Sent error code and message.");
                                    byte[] buffer = Encoding.UTF8.GetBytes(jsonResponse);
                                    response.ContentLength64 = buffer.Length;
                                    response.OutputStream.Write(buffer, 0, buffer.Length);
                                    response.OutputStream.Close();
                                    return;
                                }
                            }
                        }
                    }
                }
            }

            if (Directory.Exists(PathHelper.LocalGameAssetHelper))
            {
                foreach (var file in Directory.GetFiles(PathHelper.LocalGameAssetHelper))
                {
                    if (file.Contains(id + ".png") || file.Contains(id + ".rbxm") || file.Contains(id + ".mesh"))
                    {
                        try
                        {
                            Console.WriteLine("Local Game Asset Found: " + id);
                            byte[] buffer = File.ReadAllBytes(file);
                            response.ContentType = "application/octet-stream";
                            response.ContentLength64 = buffer.Length;
                            response.OutputStream.Write(buffer, 0, buffer.Length);
                            Console.WriteLine("Finished Game Asset Request");
                            response.OutputStream.Close();
                            return;
                        }
                        catch (Exception ex)
                        {
                            Console.WriteLine("Error occurred while getting Local Asset: " + ex.Message);
                            context.Response.StatusCode = (int)HttpStatusCode.InternalServerError;
                            string jsonResponse = "{\"message\": \"An error has occurred while getting the asset. We are sorry.\"}";
                            Console.WriteLine("Sent error code and message.");
                            byte[] buffer = Encoding.UTF8.GetBytes(jsonResponse);
                            response.ContentLength64 = buffer.Length;
                            response.OutputStream.Write(buffer, 0, buffer.Length);
                            response.OutputStream.Close();
                            return;
                        }
                    }
                }
            }

            if (Directory.Exists(PathHelper.CoreScriptPath))
            {
                foreach (var file in Directory.GetFiles(PathHelper.CoreScriptPath))
                {
                    if (file.Contains(id + ".rbxm"))
                    {
                        try
                        {
                            Console.WriteLine("Local Asset Found: " + id);
                            byte[] buffer = File.ReadAllBytes(file);
                            response.ContentType = "application/octet-stream";
                            response.ContentLength64 = buffer.Length;
                            response.OutputStream.Write(buffer, 0, buffer.Length);
                            Console.WriteLine("Finished Local Asset Request");
                            response.OutputStream.Close();
                            return;
                        }
                        catch (Exception ex)
                        {
                            Console.WriteLine("Error occurred while getting Local Asset: " + ex.Message);
                            context.Response.StatusCode = (int)HttpStatusCode.InternalServerError;
                            string jsonResponse = "{\"message\": \"An error has occurred while getting the asset. We are sorry.\"}";
                            Console.WriteLine("Sent error code and message.");
                            byte[] buffer = Encoding.UTF8.GetBytes(jsonResponse);
                            response.ContentLength64 = buffer.Length;
                            response.OutputStream.Write(buffer, 0, buffer.Length);
                            response.OutputStream.Close();
                            return;
                        }
                    }
                    else if (file.Contains(id + ".lua"))
                    {
                        try
                        {
                            Console.WriteLine("Local corescript Found: " + id);
                            string readcorescript = File.ReadAllText(file);
                            string script = ScriptSign.SignScript(readcorescript, id);
                            byte[] buffer = Encoding.UTF8.GetBytes(script);
                            response.ContentType = "application/octet-stream";
                            response.ContentLength64 = buffer.Length;
                            response.OutputStream.Write(buffer, 0, buffer.Length);
                            Console.WriteLine("Finished Corescript Request");
                            response.OutputStream.Close();
                            return;
                        }
                        catch (Exception ex)
                        {
                            Console.WriteLine("Error occurred while getting Local corescript: " + ex);
                            context.Response.StatusCode = (int)HttpStatusCode.InternalServerError;
                            string jsonResponse = "{\"message\": \"An error has occurred while getting the asset. We are sorry.\"}";
                            Console.WriteLine("Sent error code and message.");
                            byte[] buffer = Encoding.UTF8.GetBytes(jsonResponse);
                            response.ContentLength64 = buffer.Length;
                            response.OutputStream.Write(buffer, 0, buffer.Length);
                            response.OutputStream.Close();
                            return;
                        }
                    }
                }
            }

            if (id == "1818")
            {
                Console.WriteLine("Map Asset 1818 has been called!");
                try
                {
                    byte[] buffer = File.ReadAllBytes(PlayerSettings.GetMap); // i think this is the way to do it?
                    response.ContentType = "application/octet-stream";
                    response.ContentLength64 = buffer.Length;
                    response.OutputStream.Write(buffer, 0, buffer.Length);
                    response.OutputStream.Close();
                    return;
                }
                catch (Exception ex)
                {
                    Console.WriteLine("Error occurred while getting map: " + ex.Message);
                    context.Response.StatusCode = (int)HttpStatusCode.InternalServerError;

                    string jsonResponse = "{\"message\": \"An error has occurred while getting the map. We are sorry.\"}"; // fug
                    Console.WriteLine("Sent error code and message.");
                    byte[] buffer = Encoding.UTF8.GetBytes(jsonResponse);
                    response.ContentLength64 = buffer.Length;
                    response.OutputStream.Write(buffer, 0, buffer.Length);
                    response.OutputStream.Close();
                }
            }

            if (string.IsNullOrWhiteSpace(cookiecheck))
            {
                Console.WriteLine("No .ROBLOSECURITY token found in cookie.txt");
                context.Response.StatusCode = (int)HttpStatusCode.NotFound;
                response.ContentType = "application/json";

                string jsonResponse = "{\"message\": \"IDIOT!!! NO ROBLOSECURITY TOKEN MY SONION!!\"}";
                Console.WriteLine("Sent error code and message.");
                byte[] buffer = Encoding.UTF8.GetBytes(jsonResponse);
                response.ContentLength64 = buffer.Length;
                response.OutputStream.Write(buffer, 0, buffer.Length);
                response.OutputStream.Close();
                Console.WriteLine("Output has been closed.");
            }

            else
            {
                try
                {
                    string url = PlayerSettings.AssetURL + "id=" + id;
                    Console.WriteLine("Requesting asset from: " + url);

                    CookieContainer Cookie = new CookieContainer();
                    var Request = new HttpClient(new HttpClientHandler
                    {
                        AutomaticDecompression = DecompressionMethods.GZip | DecompressionMethods.Deflate,
                        CookieContainer = Cookie,
                        AllowAutoRedirect = true
                    });
                    Cookie.Add(new Cookie(".ROBLOSECURITY", cookiecheck, "/", ".roblox.com"));
                    HttpResponseMessage Response = Request.GetAsync(url).Result;
                    response.StatusCode = 200;
                    response.ContentType = "application/octet-stream";
                    byte[] buffer = Response.Content.ReadAsByteArrayAsync().Result;
                    response.ContentLength64 = buffer.Length;
                    response.OutputStream.Write(buffer, 0, buffer.Length);
                    response.OutputStream.Close();
                }
                catch (Exception ex)
                {
                    Console.WriteLine("Error occurred while handling asset delivery: " + ex.Message); 
                    context.Response.StatusCode = (int)HttpStatusCode.InternalServerError; 

                    string jsonResponse = "{\"message\": \"An error has occurred and Auroria cannot deliver the asset. We are sorry.\"}"; 
                    Console.WriteLine("Sent error code and message.");
                    byte[] buffer = Encoding.UTF8.GetBytes(jsonResponse);
                    response.ContentLength64 = buffer.Length;
                    response.OutputStream.Write(buffer, 0, buffer.Length);
                    response.OutputStream.Close();
                }
            }
        }
    }
}
