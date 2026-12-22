using UnityEngine;

namespace FMenuTemplate.Menu
{
    [DefaultExecutionOrder(1250)]
    internal sealed class GunPointerPreview : MonoBehaviour
    {
        private LineRenderer line = null!;
        private float width;
        private readonly Vector3[] points = new Vector3[GunLineVisual.Segments];

        public void Initialize(float contentWidth)
        {
            width = contentWidth;
            line = GunLineVisual.Create(transform, true);
            var marker = new GameObject("Marker preview");
            marker.transform.SetParent(transform, false);
            marker.transform.localPosition = new Vector3(width - 42, -66, -60);
            marker.AddComponent<MenuPointerVisual>().Initialize(true, true);
            LateUpdate();
        }

        private void LateUpdate()
        {
            MenuResources.SetMarkerColor(MenuPointerSettings.Color);
            // Line widths use world units, so scale the preview explicitly with its canvas.
            GunLineVisual.Draw(line, transform.TransformPoint(new Vector3(24, -66, -60)),
                transform.TransformPoint(new Vector3(width - 42, -66, -60)), transform.TransformVector(Vector3.down * 28),
                GunPointerSettings.Width * 1000 * Mathf.Abs(transform.lossyScale.x), GunPointerSettings.Color, points);
        }
    }
}
