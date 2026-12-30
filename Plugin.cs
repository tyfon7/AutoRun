using System.Collections.Generic;
using BepInEx;
using BepInEx.Unity.IL2CPP;
using UnityEngine;

namespace AutoRun
{
    [BepInPlugin("com.tyfon.autorun", PluginInfo.PLUGIN_NAME, PluginInfo.PLUGIN_VERSION)]
    public class Plugin : BasePlugin
    {
        public static List<KeyCode> ForwardKeys = [];
        public static List<KeyCode> BackwardKeys = [];

        public override void Load()
        {
            Settings.Init(Config);

            new KeyBindsPatch().Enable();
            new AutoRunPatch().Enable();
        }
    }
}
