using System;
using UnityEngine;
using UnityEngine.InputSystem;

namespace FMenuTemplate.Menu
{
    // Local aiming/input helper. Consumers may subscribe to Fired; the template has no gameplay action.
    [DefaultExecutionOrder(1200)]
    public sealed class GunPointer : MonoBehaviour
    {
        public static GunPointer? Instance { get; private set; }
        public static event Action<RaycastHit>? Fired;
        public static bool IsAiming { get; private set; }
        public static bool HasHit { get; private set; }
        public static RaycastHit CurrentHit { get; private set; }
        public static Vector3 EndPoint { get; private set; }
        public LayerMask HitLayers = Physics.DefaultRaycastLayers;
        public Predicate<Collider>? HitFilter;
        private readonly RaycastHit[] hits = new RaycastHit[128];
        private readonly Vector3[] curve = new Vector3[GunLineVisual.Segments];
        private GameObject? visuals;
        private GameObject? marker;
        private LineRenderer? line;
        private bool triggerWasHeld;
        private float flashedAt = -10;

        private void Awake() => Instance = this;

        private void LateUpdate()
        {
            bool inputReady = ReadInput(out var ray, out bool grip, out bool trigger);
            bool pressed = trigger && !triggerWasHeld;
            triggerWasHeld = trigger;
            if (!inputReady || !grip || !GunPointerSettings.Enabled || Main.PCMenuOpen || MenuState.menuObj != null)
            {
                Hide();
                return;
            }
            EnsureVisuals();
            visuals!.SetActive(true);
            IsAiming = true;
            HasHit = Raycast(ray, out var hit);
            CurrentHit = HasHit ? hit : default;
            EndPoint = HasHit ? hit.point : ray.GetPoint(GunPointerSettings.Range);
            GunLineVisual.Draw(line!, ray.origin, EndPoint,
                Vector3.down * Mathf.Min(1.25f, Vector3.Distance(ray.origin, EndPoint) * 0.15f),
                GunPointerSettings.Width, GunPointerSettings.Color, curve);
            marker!.SetActive(HasHit);
            if (HasHit) marker.transform.position = hit.point + hit.normal * 0.005f;
            if (pressed && HasHit)
            {
                flashedAt = Time.unscaledTime;
                var callbacks = Fired;
                if (callbacks != null)
                    foreach (Action<RaycastHit> callback in callbacks.GetInvocationList())
                        try { callback(hit); } catch (Exception exception) { Debug.LogException(exception); }
            }
            float flash = MenuState.AnimationsEnabled ? 1f - Mathf.Clamp01((Time.unscaledTime - flashedAt) / 0.14f) : 0;
            MenuResources.SetMarkerColor(Color.Lerp(MenuPointerSettings.Color, Color.white, flash * 0.65f));
        }

        private bool Raycast(Ray ray, out RaycastHit nearest)
        {
            int count = Physics.RaycastNonAlloc(ray, hits, GunPointerSettings.Range, HitLayers, QueryTriggerInteraction.Collide);
            float distance = float.PositiveInfinity;
            nearest = default;
            bool found = false;
            var player = Main.playerInstance;
            var localRig = GorillaTagger.Instance != null ? GorillaTagger.Instance.offlineVRRig : null;
            for (int i = 0; i < count; i++)
            {
                var candidate = hits[i];
                var collider = candidate.collider;
                if (collider == null || candidate.distance >= distance || collider.gameObject.name == "F.Pointer") continue;
                if (player != null && (collider.transform.IsChildOf(player.transform)
                    || collider == player.headCollider || collider == player.bodyCollider)) continue;
                if (localRig != null && collider.transform.IsChildOf(localRig.transform)) continue;
                if (HitFilter != null && !HitFilter(collider)) continue;
                nearest = candidate;
                distance = candidate.distance;
                found = true;
            }
            return found;
        }

        private static bool ReadInput(out Ray ray, out bool grip, out bool trigger)
        {
            ray = default; grip = trigger = false;
            var mouse = Mouse.current;
            if (mouse != null && mouse.rightButton.isPressed)
            {
                var camera = Main.thirdPersonCamera != null ? Main.thirdPersonCamera.GetComponent<Camera>() : Camera.main;
                if (camera != null && !camera.stereoEnabled)
                {
                    ray = camera.ScreenPointToRay(mouse.position.ReadValue());
                    grip = true;
                    trigger = mouse.leftButton.isPressed;
                    return true;
                }
            }
            var player = Main.playerInstance;
            if (player == null) return false;
            var hand = player.RightHand.controllerTransform;
            if (hand == null || !ControllerInput.Read(false, out grip, out trigger)) return false;
            var direction = -hand.up;
            ray = new Ray(hand.position + direction * 0.025f, direction);
            return true;
        }

        private void EnsureVisuals()
        {
            if (visuals != null) return;
            visuals = new GameObject("F.GunPointer");
            visuals.transform.SetParent(transform, false);
            visuals.layer = 0;
            line = GunLineVisual.Create(visuals.transform, true);
            marker = new GameObject("Hit marker");
            marker.transform.SetParent(visuals.transform, false);
            marker.layer = 0;
            marker.AddComponent<MenuPointerVisual>().Initialize(false, true);
        }

        private void Hide()
        {
            IsAiming = HasHit = false;
            CurrentHit = default;
            if (visuals != null) visuals.SetActive(false);
        }

        public void Shutdown()
        {
            GunPointerSettings.Enabled = false;
            Hide();
            if (visuals != null) Destroy(visuals);
            visuals = marker = null;
            line = null;
            triggerWasHeld = false;
            Fired = null;
        }

        private void OnDisable() { Hide(); triggerWasHeld = false; }
        private void OnDestroy() { Shutdown(); if (Instance == this) Instance = null; }
    }
}
