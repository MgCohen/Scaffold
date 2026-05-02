using Scaffold.Figma.Schema;
using UnityEngine;
using UnityEngine.UI;

namespace Scaffold.Figma.Editor.Import
{
    internal static class AutoLayoutMapper
    {
        internal static void Apply(FigmaNode node, GameObject go)
        {
            if (!TryGetAxisLayout(node, go, out var axis))
            {
                return;
            }
            ConfigureAxis(axis, node);
        }

        static bool TryGetAxisLayout(FigmaNode node, GameObject go, out HorizontalOrVerticalLayoutGroup axis)
        {
            axis = null;
            var mode = node.LayoutMode;
            if (string.IsNullOrEmpty(mode) || mode == "NONE")
            {
                return false;
            }
            return TryAxisForMode(mode, go, out axis);
        }

        static bool TryAxisForMode(string mode, GameObject go, out HorizontalOrVerticalLayoutGroup axis)
        {
            axis = null;
            if (mode == "HORIZONTAL")
            {
                axis = GetOrAdd<HorizontalLayoutGroup>(go);
                return true;
            }
            if (mode == "VERTICAL")
            {
                axis = GetOrAdd<VerticalLayoutGroup>(go);
                return true;
            }
            return false;
        }

        static T GetOrAdd<T>(GameObject go) where T : Component
        {
            var c = go.GetComponent<T>();
            if (c != null)
            {
                return c;
            }
            return go.AddComponent<T>();
        }

        static void ConfigureAxis(HorizontalOrVerticalLayoutGroup lg, FigmaNode node)
        {
            lg.spacing = node.LayoutSpacing;
            var pad = node.LayoutPadding;
            if (pad != null)
            {
                lg.padding.left = Mathf.RoundToInt(pad.Left);
                lg.padding.right = Mathf.RoundToInt(pad.Right);
                lg.padding.top = Mathf.RoundToInt(pad.Top);
                lg.padding.bottom = Mathf.RoundToInt(pad.Bottom);
            }
            lg.childAlignment = TextAnchor.UpperLeft;
            lg.childForceExpandWidth = lg is VerticalLayoutGroup;
            lg.childForceExpandHeight = lg is HorizontalLayoutGroup;
        }
    }
}
