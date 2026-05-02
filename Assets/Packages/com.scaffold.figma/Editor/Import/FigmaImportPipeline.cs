using Scaffold.Figma;
using Scaffold.Figma.Schema;
using UnityEngine;

namespace Scaffold.Figma.Editor.Import
{
    internal static class FigmaImportPipeline
    {
        internal static GameObject BuildImportRoot(FigmaDocument doc)
        {
            var name = string.IsNullOrEmpty(doc.DocumentName) ? "FigmaDocument" : doc.DocumentName;
            var root = new GameObject(name);
            var rootRt = root.AddComponent<RectTransform>();
            var bbox = BuildUnionBBox(doc.Nodes);
            rootRt.anchorMin = rootRt.anchorMax = new Vector2(0.5f, 0.5f);
            rootRt.pivot = new Vector2(0.5f, 0.5f);
            rootRt.sizeDelta = new Vector2(bbox.Width, bbox.Height);
            rootRt.anchoredPosition = Vector2.zero;
            root.AddComponent<FigmaNodeRectSource>().Init(bbox);
            return root;
        }

        internal static void AttachImportedNodes(FigmaDocument doc, GameObject root)
        {
            var rootRt = root.GetComponent<RectTransform>();
            if (doc.Nodes == null)
            {
                return;
            }
            for (var i = 0; i < doc.Nodes.Length; i++)
            {
                var n = doc.Nodes[i];
                if (n != null)
                {
                    NodeMapper.CreateNode(n, rootRt);
                }
            }
        }

        internal static FigmaRect BuildUnionBBox(FigmaNode[] nodes)
        {
            if (nodes == null || nodes.Length == 0)
            {
                return new FigmaRect { X = 0, Y = 0, Width = 100f, Height = 100f };
            }
            if (!TryAccumulateBounds(nodes, out var minX, out var minY, out var maxX, out var maxY))
            {
                return new FigmaRect { X = 0, Y = 0, Width = 100f, Height = 100f };
            }
            return new FigmaRect
            {
                X = minX,
                Y = minY,
                Width = maxX - minX,
                Height = maxY - minY
            };
        }

        static bool TryAccumulateBounds(FigmaNode[] nodes, out float minX, out float minY, out float maxX, out float maxY)
        {
            minX = minY = maxX = maxY = 0f;
            var start = IndexFirstNonNullNode(nodes);
            if (start < 0)
            {
                return false;
            }
            FromRect(nodes[start].Rect, out minX, out minY, out maxX, out maxY);
            for (var i = start + 1; i < nodes.Length; i++)
            {
                ExpandBoundsWithNode(nodes[i], ref minX, ref minY, ref maxX, ref maxY);
            }
            return true;
        }

        static void FromRect(FigmaRect r, out float minX, out float minY, out float maxX, out float maxY)
        {
            minX = r.X;
            minY = r.Y;
            maxX = r.X + r.Width;
            maxY = r.Y + r.Height;
        }

        static int IndexFirstNonNullNode(FigmaNode[] nodes)
        {
            for (var i = 0; i < nodes.Length; i++)
            {
                if (nodes[i] != null)
                {
                    return i;
                }
            }
            return -1;
        }

        static void ExpandBoundsWithNode(FigmaNode n, ref float minX, ref float minY, ref float maxX, ref float maxY)
        {
            if (n == null)
            {
                return;
            }
            var r = n.Rect;
            minX = Mathf.Min(minX, r.X);
            minY = Mathf.Min(minY, r.Y);
            maxX = Mathf.Max(maxX, r.X + r.Width);
            maxY = Mathf.Max(maxY, r.Y + r.Height);
        }
    }
}
