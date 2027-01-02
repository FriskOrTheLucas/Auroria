using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using AuroriaResources.Signing;

namespace AuroriaResources
{
    public static class ClientSettings
    {
        public static string Client
        {
            get
            {
                string json = File.ReadAllText("PlayerSettings.json");
                JObject obj = JObject.Parse(json);
                string client = (string)obj["Client"];

                if (string.IsNullOrWhiteSpace(client))
                {
                    throw new Exception("client is null or empty.");
                }

                return client;
            }
        }

        public static string thumbnail => Path.Combine("Clients", Client, "thumbnail.png");
        public static string config => Path.Combine("Clients", Client, "ClientInfo.json");
        public static string scripts => Path.Combine("Clients", Client, "Scripts");
        public static string JoinScript => Path.Combine("Clients", Client, "Scripts", "join.lua");
        public static string JoinScriptAlt => Path.Combine("Clients", Client, "Scripts", "join.json");
        public static string GameserverScript => Path.Combine("Clients", Client, "Scripts", "gameserver.lua");
        public static string VisitScript => Path.Combine("Clients", Client, "Scripts", "visit.lua");
        public static string StudioScript => Path.Combine("Clients", Client, "Scripts", "studio.lua");
        public static string StudioScriptAlt => Path.Combine("Clients", Client, "Scripts", "studio.lua");
        public static string CoreScriptDirectory => Path.Combine("Clients", Client, "Assets");

        public static string GetInfo(string info)
        {
            if (!File.Exists(config))
            {
                return null;
            }

            string settingsjson = File.ReadAllText(config);
            JObject obj = JObject.Parse(settingsjson);
            string response = (string)obj[info];
            return response;
        }

        public static string GetNestedInfo(string parent, string child)
        {
            if (!File.Exists(config))
            {
                return null;
            }

            string settingsjson = File.ReadAllText(config);
            JObject obj = JObject.Parse(settingsjson);
            string response = (string)obj[parent]?[child];
            return response;
        }

        public static bool GetNestedBool(string parent, string child)
        {
            if (!File.Exists(config))
            {
                return false;
            }

            string settingsjson = File.ReadAllText(config);
            JObject obj = JObject.Parse(settingsjson);
            bool response = (bool)obj[parent]?[child];
            return response;
        }

        public static bool GetClientAbility(string value)
        {
            if (!File.Exists(config))
            {
                return false;
            }

            string settingsjson = File.ReadAllText(config);
            JObject obj = JObject.Parse(settingsjson);

            string[] ability = obj["ClientAbilities"].ToObject<string[]>();
            return ability.Contains(value);
        }

        public static string Description => GetInfo("Description");

        // made code like a million times more readable 
        public class Player
        {
            public static string Directory => GetNestedInfo("Player", "Directory");
            public static string Client => GetNestedInfo("Player", "Name");
            public static string Arguments => GetNestedInfo("Player", "Arguments");
        }

        public class Host
        {
            public static string Directory => GetNestedInfo("Host", "Directory");
            public static string Client => GetNestedInfo("Host", "Name");
            public static string Arguments => GetNestedInfo("Host", "Arguments");
        }

        public class Host2
        {
            public static string Directory => GetNestedInfo("Host2", "Directory");
            public static string Client => GetNestedInfo("Host2", "Name");
            public static string Arguments => GetNestedInfo("Host2", "Arguments");
        }

        public class RCCHost
        {
            public static string Directory => GetNestedInfo("RCCHost", "Directory");
            public static string Client => GetNestedInfo("RCCHost", "Name");
            public static string Arguments => GetNestedInfo("RCCHost", "Arguments");
            public static bool SOAP => GetNestedBool("RCCHost", "SOAP");
            public static string TextFile => GetNestedInfo("RCCHost", "TextFile");
        }

        public class Studio
        {
            public static string Directory => GetNestedInfo("Studio", "Directory");
            public static string Client => GetNestedInfo("Studio", "Name");
            public static string Arguments => GetNestedInfo("Studio", "Arguments");
        }

        public class Ability
        {
            public static bool WillDieOnRedirect => GetClientAbility("WillDieOnRedirect");
            public static bool threedHosting => GetClientAbility("3DNo3D");
            public static bool PlayerHosting => GetClientAbility("PlayerHost");
            public static bool RCCHosting => GetClientAbility("RCCHost");
            public static bool SupportsLoadingScreen => GetClientAbility("NewLoadingScreen");
            public static bool CharV2 => GetClientAbility("AssetCharFetch");
            public static bool ApiChar => GetClientAbility("ApiCharFetch");
        }

        public static SignatureType ClientSignature()
        {
            if (!GetClientAbility("LegacySig") && !GetClientAbility("rbxSig"))
            {
                return SignatureType.None;
            }

            if (GetClientAbility("LegacySig"))
            {
                return SignatureType.Legacy;
            }

            if (GetClientAbility("rbxSig"))
            {
                return SignatureType.Rbxsig;
            }
            return SignatureType.None;
        }

        public class Appearance
        {
            public static bool SupportsAccessory => GetNestedBool("Appearance", "Accessory");
            public static bool SupportsFace => GetNestedBool("Appearance", "Face");
            public static bool SupportsHeads => GetNestedBool("Appearance", "Heads");
            public static bool SupportsTShirts => GetNestedBool("Appearance", "Tshirts"); // have to add this BS just for 2007E.
            public static bool SupportsShirts => GetNestedBool("Appearance", "Shirts");
            public static bool SupportsPants => GetNestedBool("Appearance", "Pants");
            public static bool SupportsPackages => GetNestedBool("Appearance", "Packages");
        }
    }
}
