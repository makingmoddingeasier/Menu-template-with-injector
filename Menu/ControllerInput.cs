using UnityEngine.XR;

namespace FMenuTemplate.Menu
{
    internal static class ControllerInput
    {
        // The game's poller includes SteamVR actions, which do not require a valid Unity XR device.
        public static bool Read(bool left, out bool grip, out bool trigger)
        {
            var input = ControllerInputPoller.instance;
            grip = input != null && (left ? input.leftGrab || input.leftControllerGripFloat > 0.55f
                : input.rightGrab || input.rightControllerGripFloat > 0.55f);
            trigger = input != null && (left ? input.leftIndexPressed || input.leftControllerTriggerButton
                || input.leftControllerIndexFloat > 0.75f : input.rightIndexPressed || input.rightControllerTriggerButton
                || input.rightControllerIndexFloat > 0.75f);
            var device = InputDevices.GetDeviceAtXRNode(left ? XRNode.LeftHand : XRNode.RightHand);
            if (device.isValid)
            {
                device.TryGetFeatureValue(CommonUsages.gripButton, out bool gripButton);
                device.TryGetFeatureValue(CommonUsages.grip, out float gripAmount);
                device.TryGetFeatureValue(CommonUsages.triggerButton, out bool triggerButton);
                device.TryGetFeatureValue(CommonUsages.trigger, out float triggerAmount);
                grip |= gripButton || gripAmount > 0.55f;
                trigger |= triggerButton || triggerAmount > 0.75f;
            }
            return input != null || device.isValid;
        }
    }
}
