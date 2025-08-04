#region

using System;
using BepInEx;
using BepInEx.Logging;
using HarmonyLib;
using MorePlayers.Patch;

#endregion

namespace MorePlayers
{
    [BepInPlugin(Id, Name, Version)]
    public class MorePlayersMod : BaseUnityPlugin
    {
        private const string Id = "com.laymain.childrenofmorta.mods.moreplayers";
        public const string Name = "MorePlayers";
        public const string Version = "0.0.3";
        public const string Author = "Laymain";

        public const int MAX_PLAYERS = 4;

        public static ManualLogSource PublicLogger;

        private void Awake()
        {
            PublicLogger = Logger;
            try
            {
                new Harmony(Id).PatchAll();
                StaticPatch.Apply();
                PublicLogger.LogInfo($"{Name} by {Author} (version {Version}) loaded.");
            }
            catch (Exception ex)
            {
                PublicLogger.LogError(ex);
            }
        }
    }
}
