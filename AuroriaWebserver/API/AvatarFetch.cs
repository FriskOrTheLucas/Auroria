using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Net;
using AuroriaResources;

namespace AuroriaWebserver.API
{
    public static class AvatarFetch
    {
        public static void HandleFetch(HttpListenerContext context)
        {
            Console.WriteLine("Recieved AvatarFetch request");
            List<string> avatarAssets = new List<string>();
            avatarAssets.Add(CustomizationHelper.AvatarHat1 + ", ");
            avatarAssets.Add(CustomizationHelper.AvatarHat2 + ", ");
            avatarAssets.Add(CustomizationHelper.AvatarHat3 + ", ");
            avatarAssets.Add(CustomizationHelper.Face + ", ");
            avatarAssets.Add(CustomizationHelper.Head + ", ");
            avatarAssets.Add(CustomizationHelper.Shirt + ", ");
            avatarAssets.Add(CustomizationHelper.Tshirt + ", ");
            avatarAssets.Add(CustomizationHelper.Pants);

            // OH. MY. GOD. BRO
            string ResponseJson = "{\r\n" + $"\"resolvedAvatarType\": \"R6\",\r\n  " +
                $"\"equippedGearVersionIds\": [],\r\n  " +
                $"\"backpackGearVersionIds\": [],\r\n  " +
                $"\"accessoryVersionIds\": [\r\n {avatarAssets} \r\n  ],\r\n  " +
                $"\"bodyColorsUrl\": \"{PathHelper.BodyColorsNoUrl}\",\r\n  " +
                $"\"bodyColors\":" + "{\r\n" + $"\"HeadColor\": {PathHelper.HeadColor},\r\n    \"LeftArmColor\": {PathHelper.LeftArmcolor},\r\n    \"LeftLegColor\": {PathHelper.LeftLegcolor},\r\n    \"RightArmColor\": {PathHelper.RightArmcolor},\r\n    \"RightLegColor\": {PathHelper.RightLegcolor},\r\n    \"TorsoColor\": {PathHelper.TorsoColor}\r\n" + "}," +
                "\r\n  \"animations\": {},\r\n  \"scales\": {\r\n    \"Width\": 1,\r\n    \"Height\": 1,\r\n    \"Head\": 1,\r\n    \"Depth\": 1,\r\n    \"Proportion\": 0,\r\n    \"BodyType\": 0\r\n  }\r\n}"; // NEVER DO TS AGAIN

            Console.WriteLine("Getting response");
            byte[] buffer = Encoding.UTF8.GetBytes(ResponseJson);
            context.Response.ContentType = "application/json";
            context.Response.ContentLength64 = buffer.Length;
            Console.WriteLine("Writing Response");
            context.Response.OutputStream.Write(buffer, 0, buffer.Length);
            context.Response.OutputStream.Close();
            Console.WriteLine("Done!");
        }
    }
}
