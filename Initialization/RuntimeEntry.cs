using System;
using System.Diagnostics;
using BepInEx;
using BepInEx.Bootstrap;
using UnityEngine;
using Object = UnityEngine.Object;

namespace FMenuTemplate.Initialization
{
    public static class RuntimeEntry
    {
        private const string RootName = "F.External.Runtime";
        private static readonly int Pid = Process.GetCurrentProcess().Id;
        private static string lastState = "Unloaded";

        // Called from Mono's attached worker thread; all Unity calls are posted to its main thread.
        public static void Load() => Queue(() =>
        {
            if (FindOwnedRoot() != null) { Report("Loaded", "F is already loaded. Press Left Alt."); return; }
            if (Chainloader.PluginInfos.TryGetValue(PluginInfo.Guid, out var startup) && startup.Instance != null)
                throw new InvalidOperationException("F is already loaded by the startup plugin. Remove that copy before using external injection.");
            var root = new GameObject(RootName);
            Object.DontDestroyOnLoad(root);
            try
            {
                root.AddComponent<Plugin>();
                if (root.GetComponent<Menu.Main>() == null) throw new InvalidOperationException("F did not create its menu component.");
                root.AddComponent<RuntimeHeartbeat>();
                Report("Loaded", "F loaded. Press Left Alt for the desktop menu.");
            }
            catch { Object.Destroy(root); throw; }
        });
        public static void Unload() => Queue(() =>
        {
            var root = FindOwnedRoot();
            if (root != null) Object.Destroy(root);
            ThreadingHelper.Instance.StartSyncInvoke(() => Report("Unloaded", "F unloaded."));
        });
        private static void Queue(Action action)
        {
            try
            {
                var helper = ThreadingHelper.Instance;
                if (ReferenceEquals(helper, null)) throw new InvalidOperationException("This F build requires BepInEx to be already running. The injector does not install it.");
                Report("Pending", "Waiting for the Unity main thread.");
                helper.StartSyncInvoke(() => { try { action(); } catch (Exception exception) { Report("Error", exception.GetBaseException().Message); } });
            }
            catch (Exception exception) { Report("Error", exception.GetBaseException().Message); }
        }
        private static GameObject? FindOwnedRoot()
        {
            var root = GameObject.Find(RootName);
            if (root == null) return null;
            foreach (var component in root.GetComponents<MonoBehaviour>())
                if (component != null && component.GetType().FullName == "FMenuTemplate.Initialization.Plugin" && component.GetType().Assembly.GetName().Name == "F") return root;
            throw new InvalidOperationException("The runtime object name is already in use by another component.");
        }
        internal static void Heartbeat() { if (lastState == "Loaded") Report("Loaded", "F loaded. Press Left Alt for the desktop menu."); }
        internal static void Destroyed() { if (lastState != "Error") Report("Unloaded", "F unloaded."); }
        private static void Report(string state, string message)
        {
            lastState = state;
            try { RuntimeStatusStore.Write(Pid, state, message); } catch (Exception exception) { UnityEngine.Debug.LogWarning("[F runtime] " + exception.Message); }
        }
    }
    [DefaultExecutionOrder(1900)]
    internal sealed class RuntimeHeartbeat : MonoBehaviour
    {
        private float next;
        private void Update() { if (Time.unscaledTime < next) return; next = Time.unscaledTime + 0.75f; RuntimeEntry.Heartbeat(); }
        private void OnDestroy() => RuntimeEntry.Destroyed();
    }
}
