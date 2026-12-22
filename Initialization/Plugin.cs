using BepInEx;
using FMenuTemplate.Menu;
using UnityEngine;

namespace FMenuTemplate.Initialization
{
    [BepInPlugin(PluginInfo.Guid, PluginInfo.Name, PluginInfo.Version)]
    public sealed class Plugin : BaseUnityPlugin
    {
        private void Awake()
        {
            DontDestroyOnLoad(gameObject);
            gameObject.AddComponent<Main>();
            Logger.LogInfo("F menu template loaded.");
        }
    }
}
