using Scaffold.Figma;
using Scaffold.Figma.Schema;
using UnityEngine;

namespace Scaffold.Figma.Editor.Import
{
    internal static class ConstraintMapper
    {
        internal static void Apply(FigmaNode node, RectTransform rt, RectTransform parentRt)
        {
            var c = node.Constraints;
            var hz = AxisOrDefault(c?.Horizontal, "CENTER");
            var vt = AxisOrDefault(c?.Vertical, "CENTER");
            GetAnchorsPivots(hz, vt, out var amin, out var amax, out var pivot);
            ApplyAnchoring(node, rt, parentRt, amin, amax, pivot);
        }

        static void ApplyAnchoring(FigmaNode node, RectTransform rt, RectTransform parentRt, Vector2 amin, Vector2 amax, Vector2 pivot)
        {
            var local = RectInParentUnitySpace(node, parentRt);
            var w = node.Rect.Width;
            var h = node.Rect.Height;
            rt.anchorMin = amin;
            rt.anchorMax = amax;
            rt.pivot = pivot;
            if (amin == amax)
            {
                var bottomLeft = PinnedBottomLeftInParentSpace(node, parentRt);
                ApplyPinned(rt, parentRt, amin, pivot, bottomLeft, w, h);
                return;
            }
            ApplyStretched(rt, parentRt, pivot, local, w, h);
        }

        static Vector2 PinnedBottomLeftInParentSpace(FigmaNode node, RectTransform parentRt)
        {
            float lx = node.Rect.X;
            float lyFromParentTop = node.Rect.Y;
            if (parentRt != null)
            {
                var p = parentRt.GetComponent<FigmaNodeRectSource>();
                if (p != null)
                {
                    lx -= p.CachedRect.X;
                    lyFromParentTop -= p.CachedRect.Y;
                }
            }
            return new Vector2(lx, -lyFromParentTop - node.Rect.Height);
        }

        static void ApplyPinned(RectTransform rt, RectTransform parentRt, Vector2 anchorMin, Vector2 pivot, Vector2 local, float w, float h)
        {
            var pRect = parentRt != null ? parentRt.rect : new Rect(0, 0, 0, 0);
            var ax = Mathf.Lerp(pRect.xMin, pRect.xMax, anchorMin.x);
            var ay = Mathf.Lerp(pRect.yMin, pRect.yMax, anchorMin.y);
            var anchorWorld = new Vector2(ax, ay);
            var pivotParent = new Vector2(local.x + pivot.x * w, local.y + pivot.y * h);
            rt.anchoredPosition = pivotParent - anchorWorld;
            rt.sizeDelta = new Vector2(w, h);
        }

        static void ApplyStretched(RectTransform rt, RectTransform parentRt, Vector2 pivot, Vector2 local, float w, float h)
        {
            var parentW = ParentWidthLocal(parentRt);
            var parentH = ParentHeightLocal(parentRt);
            var left = local.x;
            var bottom = local.y;
            var right = parentW - (left + w);
            var top = parentH - (bottom + h);
            var cx = left + w * 0.5f + (right - left) * (pivot.x - 0.5f);
            var cy = bottom + h * 0.5f + (top - bottom) * (pivot.y - 0.5f);
            rt.anchoredPosition = new Vector2(cx, cy);
            rt.sizeDelta = new Vector2(-(left + right), -(top + bottom));
        }

        static float ParentWidthLocal(RectTransform parentRt)
        {
            if (parentRt != null)
            {
                var rw = parentRt.rect.width;
                if (rw > 0.01f)
                {
                    return rw;
                }
            }
            var src = parentRt != null ? parentRt.GetComponent<FigmaNodeRectSource>() : null;
            if (src != null)
            {
                return src.CachedRect.Width;
            }
            return parentRt != null ? parentRt.rect.width : 0f;
        }

        static float ParentHeightLocal(RectTransform parentRt)
        {
            if (parentRt != null)
            {
                var rh = parentRt.rect.height;
                if (rh > 0.01f)
                {
                    return rh;
                }
            }
            var src = parentRt != null ? parentRt.GetComponent<FigmaNodeRectSource>() : null;
            if (src != null)
            {
                return src.CachedRect.Height;
            }
            return parentRt != null ? parentRt.rect.height : 0f;
        }

        static Vector2 RectInParentUnitySpace(FigmaNode node, RectTransform parentRt)
        {
            float lx = node.Rect.X;
            float lyFromParentTop = node.Rect.Y;
            if (parentRt != null)
            {
                var p = parentRt.GetComponent<FigmaNodeRectSource>();
                if (p != null)
                {
                    lx -= p.CachedRect.X;
                    lyFromParentTop -= p.CachedRect.Y;
                }
            }
            var src = parentRt != null ? parentRt.GetComponent<FigmaNodeRectSource>() : null;
            var ph = src != null ? src.CachedRect.Height : 0f;
            var unityY = ph - lyFromParentTop - node.Rect.Height;
            return new Vector2(lx, unityY);
        }

        static string AxisOrDefault(string value, string fallback)
        {
            return string.IsNullOrEmpty(value) ? fallback : value;
        }

        static void GetAnchorsPivots(string hz, string vt, out Vector2 anchorMin, out Vector2 anchorMax, out Vector2 pivot)
        {
            MapHorizontal(hz, out var ax0, out var ax1, out var px);
            MapVertical(vt, out var ay0, out var ay1, out var py);
            anchorMin = new Vector2(ax0, ay0);
            anchorMax = new Vector2(ax1, ay1);
            if (hz == "LEFT_RIGHT" || hz == "SCALE")
            {
                px = 0.5f;
            }
            if (vt == "TOP_BOTTOM" || vt == "SCALE")
            {
                py = 0.5f;
            }
            pivot = new Vector2(px, py);
        }

        static void MapHorizontal(string hz, out float min, out float max, out float pivot)
        {
            var t = HorizontalAxis(hz);
            min = t.Min;
            max = t.Max;
            pivot = t.Pivot;
        }

        static (float Min, float Max, float Pivot) HorizontalAxis(string hz)
        {
            return hz switch
            {
                "LEFT" => (0f, 0f, 0f),
                "RIGHT" => (1f, 1f, 1f),
                "LEFT_RIGHT" or "SCALE" => (0f, 1f, 0.5f),
                _ => (0.5f, 0.5f, 0.5f),
            };
        }

        static void MapVertical(string vt, out float min, out float max, out float pivot)
        {
            var t = VerticalAxis(vt);
            min = t.Min;
            max = t.Max;
            pivot = t.Pivot;
        }

        static (float Min, float Max, float Pivot) VerticalAxis(string vt)
        {
            return vt switch
            {
                "TOP" => (1f, 1f, 1f),
                "BOTTOM" => (0f, 0f, 0f),
                "TOP_BOTTOM" or "SCALE" => (0f, 1f, 0.5f),
                _ => (0.5f, 0.5f, 0.5f),
            };
        }
    }
}
