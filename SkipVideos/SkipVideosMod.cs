using System;
using BepInEx;
using BepInEx.Logging;
using HarmonyLib;

namespace SkipVideos
{
    [BepInPlugin(Id, Name, Version)]
    public class SkipVideosMod : BaseUnityPlugin
    {
        private const string Id = "com.laymain.childrenofmorta.mods.skipvideos";
        public const string Name = "SkipVideos";
        public const string Version = "0.0.1";
        public const string Author = "Laymain";

        public static ManualLogSource PublicLogger;

        private void Awake()
        {
            PublicLogger = Logger;
            try
            {
                new Harmony(Id).PatchAll();
                PublicLogger.LogInfo($"{Name} by {Author} (version {Version}) loaded.");
            }
            catch (Exception ex)
            {
                PublicLogger.LogError(ex);
            }
        }
    }
}
