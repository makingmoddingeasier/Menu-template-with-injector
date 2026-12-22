using UnityEngine;

namespace FMenuTemplate.Menu
{
    [DefaultExecutionOrder(1300)]
    internal sealed class MenuPointerVisual : MonoBehaviour
    {
        private Transform visual = null!;
        private MeshFilter filter = null!;
        private bool preview;
        private bool gunMarker;
        private int revision = -1;

        public void Initialize(bool isPreview, bool isGunMarker = false)
        {
            preview = isPreview;
            gunMarker = isGunMarker;
            var child = new GameObject("Pointer mesh", typeof(MeshFilter), typeof(MeshRenderer));
            visual = child.transform;
            visual.SetParent(transform, false);
            filter = child.GetComponent<MeshFilter>();
            var renderer = child.GetComponent<MeshRenderer>();
            renderer.sharedMaterial = gunMarker ? MenuResources.GunMarker : MenuResources.Pointer;
            renderer.sortingOrder = 110;
            renderer.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            renderer.receiveShadows = false;
            LateUpdate();
        }

        private void LateUpdate()
        {
            if (revision != (gunMarker ? MenuPointerSettings.Revision : 0))
            {
                revision = gunMarker ? MenuPointerSettings.Revision : 0;
                filter.sharedMesh = PointerGeometry.Get(gunMarker ? MenuPointerSettings.Style : PointerStyle.Sphere);
                if (preview) transform.localScale = Vector3.one * (28f * MenuPointerSettings.Diameter / 0.07f);
                else if (gunMarker) transform.localScale = Vector3.one * MenuPointerSettings.Diameter;
            }
            bool threeDimensional = gunMarker && (MenuPointerSettings.Style == PointerStyle.Cube || MenuPointerSettings.Style == PointerStyle.Diamond);
            float spin = preview && threeDimensional && MenuState.AnimationsEnabled ? Time.unscaledTime * 18f : 0;
            var angle = threeDimensional ? Quaternion.Euler(18, 30f + spin, 0) : Quaternion.identity;
            if (preview) visual.localRotation = angle;
            else if (gunMarker && Camera.main != null)
                visual.rotation = Quaternion.LookRotation(transform.position - Camera.main.transform.position, Camera.main.transform.up) * angle;
            else if (MenuState.canvasObj != null) visual.rotation = MenuState.canvasObj.transform.rotation * angle;
        }
    }
}
