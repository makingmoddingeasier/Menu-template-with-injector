using UnityEngine;

namespace FMenuTemplate.Menu
{
    internal static class GunLineVisual
    {
        public const int Segments = 24;

        public static LineRenderer Create(Transform parent, bool worldSpace)
        {
            var renderer = new GameObject("Aim line").AddComponent<LineRenderer>();
            renderer.gameObject.layer = parent.gameObject.layer;
            renderer.transform.SetParent(parent, false);
            renderer.useWorldSpace = worldSpace;
            renderer.sharedMaterial = MenuResources.GunLine;
            renderer.alignment = LineAlignment.View;
            renderer.numCapVertices = 6;
            renderer.numCornerVertices = 4;
            renderer.sortingOrder = 110;
            renderer.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            renderer.receiveShadows = false;
            return renderer;
        }

        public static void Draw(LineRenderer renderer, Vector3 start, Vector3 end, Vector3 bend,
            float width, Color color, Vector3[] points)
        {
            renderer.startWidth = renderer.endWidth = width;
            renderer.startColor = renderer.endColor = color;
            if (GunPointerSettings.Style == GunLineStyle.Straight)
            {
                renderer.positionCount = 2;
                renderer.SetPosition(0, start);
                renderer.SetPosition(1, end);
                return;
            }
            var control = (start + end) * 0.5f + bend;
            for (int i = 0; i < Segments; i++)
            {
                float t = i / (float)(Segments - 1);
                points[i] = (1 - t) * (1 - t) * start + 2 * (1 - t) * t * control + t * t * end;
            }
            renderer.positionCount = Segments;
            renderer.SetPositions(points);
        }
    }
}
