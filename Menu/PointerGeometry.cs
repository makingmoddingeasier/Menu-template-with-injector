using System.Collections.Generic;
using UnityEngine;

namespace FMenuTemplate.Menu
{
    internal static class PointerGeometry
    {
        private static readonly Dictionary<PointerStyle, Mesh> Meshes = new Dictionary<PointerStyle, Mesh>();

        public static Mesh Get(PointerStyle style)
        {
            if (Meshes.TryGetValue(style, out var cached)) return cached;
            var vertices = new List<Vector3>();
            var triangles = new List<int>();
            switch (style)
            {
                case PointerStyle.Sphere: Sphere(vertices, triangles); break;
                case PointerStyle.Cube: Box(vertices, triangles, Vector3.one); break;
                case PointerStyle.Diamond: Diamond(vertices, triangles); break;
                case PointerStyle.Ring: Ring(vertices, triangles); break;
                case PointerStyle.Cross:
                    Box(vertices, triangles, new Vector3(1, 0.18f, 0.18f));
                    Box(vertices, triangles, new Vector3(0.18f, 1, 0.18f));
                    break;
            }
            var mesh = new Mesh { name = "F.Pointer." + style };
            mesh.SetVertices(vertices);
            mesh.SetTriangles(triangles, 0);
            mesh.RecalculateNormals();
            mesh.RecalculateBounds();
            Shade(mesh);
            Meshes.Add(style, mesh);
            return mesh;
        }

        private static void Shade(Mesh mesh)
        {
            var normals = mesh.normals;
            var colors = new Color[normals.Length];
            var light = new Vector3(-0.3f, 0.5f, -0.8f).normalized;
            for (int i = 0; i < colors.Length; i++)
            {
                float shade = 0.68f + 0.32f * Mathf.Max(0, Vector3.Dot(normals[i], light));
                colors[i] = new Color(shade, shade, shade, 1);
            }
            mesh.colors = colors;
        }

        private static void Triangle(List<Vector3> v, List<int> t, Vector3 a, Vector3 b, Vector3 c)
        {
            int start = v.Count;
            v.Add(a); v.Add(b); v.Add(c);
            t.Add(start); t.Add(start + 1); t.Add(start + 2);
        }

        private static void Quad(List<Vector3> v, List<int> t, Vector3 a, Vector3 b, Vector3 c, Vector3 d)
        {
            int start = v.Count;
            v.Add(a); v.Add(b); v.Add(c); v.Add(d);
            t.Add(start); t.Add(start + 1); t.Add(start + 2);
            t.Add(start); t.Add(start + 2); t.Add(start + 3);
        }

        private static void Box(List<Vector3> v, List<int> t, Vector3 size)
        {
            float x = size.x * 0.5f, y = size.y * 0.5f, z = size.z * 0.5f;
            Quad(v,t,new Vector3(-x,-y,z),new Vector3(x,-y,z),new Vector3(x,y,z),new Vector3(-x,y,z));
            Quad(v,t,new Vector3(x,-y,-z),new Vector3(-x,-y,-z),new Vector3(-x,y,-z),new Vector3(x,y,-z));
            Quad(v,t,new Vector3(x,-y,z),new Vector3(x,-y,-z),new Vector3(x,y,-z),new Vector3(x,y,z));
            Quad(v,t,new Vector3(-x,-y,-z),new Vector3(-x,-y,z),new Vector3(-x,y,z),new Vector3(-x,y,-z));
            Quad(v,t,new Vector3(-x,y,z),new Vector3(x,y,z),new Vector3(x,y,-z),new Vector3(-x,y,-z));
            Quad(v,t,new Vector3(-x,-y,-z),new Vector3(x,-y,-z),new Vector3(x,-y,z),new Vector3(-x,-y,z));
        }

        private static void Diamond(List<Vector3> v, List<int> t)
        {
            var top = Vector3.up * 0.5f;
            var bottom = Vector3.down * 0.5f;
            var ring = new[] { Vector3.forward * 0.5f, Vector3.right * 0.5f, Vector3.back * 0.5f, Vector3.left * 0.5f };
            for (int i = 0; i < 4; i++)
            {
                Triangle(v, t, top, ring[i], ring[(i + 1) % 4]);
                Triangle(v, t, bottom, ring[(i + 1) % 4], ring[i]);
            }
        }

        private static void Sphere(List<Vector3> v, List<int> t)
        {
            const int rings = 12, segments = 20;
            for (int y = 0; y <= rings; y++)
            {
                float latitude = y * Mathf.PI / rings;
                for (int x = 0; x <= segments; x++)
                {
                    float angle = x * Mathf.PI * 2 / segments;
                    v.Add(new Vector3(Mathf.Sin(latitude) * Mathf.Cos(angle), Mathf.Cos(latitude), Mathf.Sin(latitude) * Mathf.Sin(angle)) * 0.5f);
                }
            }
            GridTriangles(t, rings, segments, true);
        }

        private static void Ring(List<Vector3> v, List<int> t)
        {
            const int rings = 32, segments = 8;
            for (int y = 0; y <= rings; y++)
            {
                float angle = y * Mathf.PI * 2 / rings;
                for (int x = 0; x <= segments; x++)
                {
                    float tube = x * Mathf.PI * 2 / segments;
                    float radius = 0.36f + 0.09f * Mathf.Cos(tube);
                    v.Add(new Vector3(radius * Mathf.Cos(angle), radius * Mathf.Sin(angle), 0.09f * Mathf.Sin(tube)));
                }
            }
            GridTriangles(t, rings, segments);
        }

        private static void GridTriangles(List<int> t, int rows, int columns, bool reverse = false)
        {
            for (int y = 0; y < rows; y++)
            for (int x = 0; x < columns; x++)
            {
                int a = y * (columns + 1) + x, b = a + columns + 1;
                t.Add(a); t.Add(reverse ? a + 1 : b); t.Add(reverse ? b : a + 1);
                t.Add(a + 1); t.Add(reverse ? b + 1 : b); t.Add(reverse ? b : b + 1);
            }
        }

        public static void Release()
        {
            foreach (var mesh in Meshes.Values) Object.Destroy(mesh);
            Meshes.Clear();
        }
    }
}
