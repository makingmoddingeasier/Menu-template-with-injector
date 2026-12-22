using System;
using System.Collections.Generic;
using BepInEx;
using FMenuTemplate.Mods;
using UnityEngine;
using static FMenuTemplate.Menu.MenuState;

namespace FMenuTemplate.Menu
{
    // The game-specific adapter: wrist transforms, desktop camera, and pointer input.
    public sealed class Main : MonoBehaviour
    {
        public static GorillaLocomotion.GTPlayer? playerInstance;
        public static GameObject? thirdPersonCamera;
        public static bool PCMenuOpen;
        public static bool InPcCondition;
        public static bool InMenuCondition;
        public static KeyCode PCMenuKey = KeyCode.LeftAlt;
        private static readonly List<GameObject> ClosingMenus = new List<GameObject>();
        private float nextLookup;
        private bool initializedButtons;

        private void Awake()
        {
            MenuSounds.Initialize(gameObject);
            gameObject.AddComponent<GunPointer>();
            gameObject.AddComponent<Autobranch>();
            gameObject.AddComponent<DesktopMenu>();
        }

        private bool BindPlayer()
        {
            if (playerInstance == null) playerInstance = GorillaLocomotion.GTPlayer.Instance;
            if (playerInstance == null || GorillaTagger.Instance == null) return false;
            if (Time.unscaledTime >= nextLookup)
            {
                nextLookup = Time.unscaledTime + 0.5f;
                if (thirdPersonCamera == null) thirdPersonCamera = GameObject.Find("Player Objects/Third Person Camera/Shoulder Camera");
            }
            return true;
        }

        private void LateUpdate()
        {
            try
            {
                if (UnityInput.Current.GetKeyDown(PCMenuKey)) DesktopMenu.SetOpen(!PCMenuOpen);
                InPcCondition = PCMenuOpen;
                if (Time.unscaledTime - lastFPSTime >= 0.5f || fps == 0)
                {
                    fps = Mathf.CeilToInt(1f / Mathf.Max(Time.smoothDeltaTime, 0.001f));
                    lastFPSTime = Time.unscaledTime;
                }
                if (!BindPlayer())
                {
                    InMenuCondition = false;
                    CloseMenu(false);
                    return;
                }
                if (!initializedButtons) { ButtonHandler.InitializeEnabled(); initializedButtons = true; }
                ButtonHandler.RunEnabled();
                var input = ControllerInputPoller.instance;
                bool handOpen = input != null && (rightHandedMenu ? input.rightControllerSecondaryButton : input.leftControllerSecondaryButton);
                if (PCMenuOpen)
                {
                    InMenuCondition = false;
                    CloseMenu(false);
                    return;
                }
                else if (handOpen)
                {
                    InMenuCondition = true;
                    if (menuObj == null) Draw();
                    PositionWrist();
                    AddPointer();
                }
                else if (InMenuCondition)
                {
                    InMenuCondition = false;
                    CloseMenu(true);
                }
                if (menuObj != null)
                {
                    MenuView.UpdateStatus();
                }
            }
            catch (Exception exception) { Debug.LogError("[F Menu] " + exception); }
        }

        private static void Draw(bool opening = true)
        {
            if (menuObj != null || playerInstance == null) return;
            menuObj = new GameObject("F.Menu");
            menuObj.transform.localScale = Vector3.one * playerInstance.scale;
            currentMenuRigidbody = menuObj.AddComponent<Rigidbody>();
            currentMenuRigidbody.useGravity = false;
            currentMenuRigidbody.isKinematic = true;
            MenuView.Build(opening);
        }

        private static void PositionWrist()
        {
            if (menuObj == null || playerInstance == null) return;
            var hand = rightHandedMenu ? playerInstance.RightHand.controllerTransform : playerInstance.LeftHand.controllerTransform;
            if (hand == null) return;
            menuObj.transform.SetPositionAndRotation(hand.position, rightHandedMenu
                ? hand.rotation * Quaternion.Euler(0, 0, 180f) : hand.rotation);
        }

        private static void AddPointer()
        {
            if (playerInstance == null) return;
            var hand = rightHandedMenu ? playerInstance.LeftHand.controllerTransform : playerInstance.RightHand.controllerTransform;
            if (hand == null) return;
            if (clickerObj == null)
            {
                clickerObj = new GameObject("F.Pointer");
                clickerObj.AddComponent<SphereCollider>().isTrigger = true;
                clickerObj.AddComponent<MenuPointerVisual>().Initialize(false);
            }
            clickerObj.transform.SetParent(hand, false);
            clickerObj.transform.localScale = Vector3.one * 0.008f;
            clickerObj.transform.localPosition = new Vector3(0, -0.1f, 0) * playerInstance.scale;
        }

        private static void CloseMenu(bool animated)
        {
            if (menuObj != null)
            {
                foreach (var collider in menuObj.GetComponentsInChildren<Collider>()) collider.enabled = false;
                var motion = menuObj.GetComponentInChildren<MenuMotion>();
                bool fade = animated && AnimationsEnabled && motion != null;
                if (fade)
                {
                    motion!.Close();
                    ClosingMenus.RemoveAll(root => root == null);
                    ClosingMenus.Add(menuObj);
                }
                else menuObj.SetActive(false);
                Destroy(menuObj, fade ? MenuTheme.ClosingDuration : 0f);
            }
            if (clickerObj != null) Destroy(clickerObj);
            menuObj = canvasObj = background = clickerObj = null;
            currentMenuRigidbody = null;
            title = categorytitle = null;
        }

        public static void RefreshMenu()
        {
            if (menuObj == null) return;
            var position = menuObj.transform.position;
            var rotation = menuObj.transform.rotation;
            // A redraw keeps the pointer so holding a hand against a row does not create repeat presses.
            var pointer = clickerObj;
            clickerObj = null;
            CloseMenu(false);
            clickerObj = pointer;
            Draw(false);
            if (menuObj != null) menuObj.transform.SetPositionAndRotation(position, rotation);
        }

        private void OnDestroy()
        {
            ButtonHandler.DisableAll();
            Autobranch.Instance?.Suspend();
            GunPointer.Instance?.Shutdown();
            DesktopMenu.SetOpen(false);
            InPcCondition = false;
            InMenuCondition = false;
            CloseMenu(false);
            foreach (var root in ClosingMenus) if (root != null) Destroy(root);
            ClosingMenus.Clear();
            MenuResources.Release();
            thirdPersonCamera = null;
            playerInstance = null;
        }
    }
}
