using Scaffold.Figma;
using Scaffold.Figma.Schema;
using UnityEngine;
using UnityEngine.UI;

namespace Scaffold.Figma.Editor.Import
{
    internal static class NodeMapper
    {
        internal static GameObject CreateNode(FigmaNode node, RectTransform parentRt)
        {
            var go = new GameObject(string.IsNullOrEmpty(node.Name) ? node.NodeKind ?? "Node" : node.Name);
            var rt = go.AddComponent<RectTransform>();
            go.transform.SetParent(parentRt, worldPositionStays: false);
            go.AddComponent<FigmaNodeRectSource>().Init(node.Rect);
            ConstraintMapper.Apply(node, rt, parentRt);
            ApplyLayoutElement(node, parentRt, go);
            AutoLayoutMapper.Apply(node, go);
            StyleMapper.Apply(node, go);
            RecurseChildren(node, rt);
            return go;
        }

        static void ApplyLayoutElement(FigmaNode node, RectTransform parentRt, GameObject go)
        {
            if (parentRt == null || !ParentHasLayoutGroup(parentRt))
            {
                return;
            }
            var le = GetOrCreateLayoutElement(go);
            le.flexibleWidth = 0f;
            le.flexibleHeight = 0f;
            if (TryConfigureFullStretchLayoutElement(parentRt, node.Constraints, le))
            {
                return;
            }
            ApplyFixedLayoutSizesFromRect(node, le);
            ApplyFlex(node, parentRt, le);
        }

        static LayoutElement GetOrCreateLayoutElement(GameObject go)
        {
            var le = go.GetComponent<LayoutElement>();
            if (le != null)
            {
                return le;
            }
            return go.AddComponent<LayoutElement>();
        }

        static void ApplyFixedLayoutSizesFromRect(FigmaNode node, LayoutElement le)
        {
            le.preferredWidth = node.Rect.Width;
            le.preferredHeight = node.Rect.Height;
            le.minWidth = node.Rect.Width;
            le.minHeight = node.Rect.Height;
        }

        static bool TryConfigureFullStretchLayoutElement(RectTransform parentRt, FigmaConstraints c, LayoutElement le)
        {
            if (!IsFullStretchInAxisGroupParent(parentRt, c))
            {
                return false;
            }
            SetLayoutElementFullFlex(le);
            return true;
        }

        static bool IsFullStretchInAxisGroupParent(RectTransform parentRt, FigmaConstraints c)
        {
            if (c == null || c.Horizontal != "LEFT_RIGHT" || c.Vertical != "TOP_BOTTOM")
            {
                return false;
            }
            return parentRt.GetComponent<HorizontalOrVerticalLayoutGroup>() != null;
        }

        static void SetLayoutElementFullFlex(LayoutElement le)
        {
            le.minWidth = 0f;
            le.preferredWidth = 0f;
            le.minHeight = 0f;
            le.preferredHeight = 0f;
            le.flexibleWidth = 1f;
            le.flexibleHeight = 1f;
        }

        static void ApplyFlex(FigmaNode node, RectTransform parentRt, LayoutElement le)
        {
            var c = node.Constraints;
            if (c == null)
            {
                return;
            }
            ApplyFlexInVerticalParent(parentRt, le, c);
            ApplyFlexInHorizontalParent(parentRt, le, c);
        }

        static void ApplyFlexInVerticalParent(RectTransform parentRt, LayoutElement le, FigmaConstraints c)
        {
            if (parentRt.GetComponent<VerticalLayoutGroup>() == null)
            {
                return;
            }
            if (c.Vertical == "TOP_BOTTOM")
            {
                le.flexibleHeight = 1f;
            }
            if (c.Horizontal == "LEFT_RIGHT")
            {
                le.flexibleWidth = 1f;
            }
        }

        static void ApplyFlexInHorizontalParent(RectTransform parentRt, LayoutElement le, FigmaConstraints c)
        {
            if (parentRt.GetComponent<HorizontalLayoutGroup>() == null)
            {
                return;
            }
            if (c.Horizontal == "LEFT_RIGHT")
            {
                le.flexibleWidth = 1f;
            }
        }

        static void RecurseChildren(FigmaNode node, RectTransform rt)
        {
            if (node.Children == null)
            {
                return;
            }
            for (var i = 0; i < node.Children.Length; i++)
            {
                var ch = node.Children[i];
                if (ch != null)
                {
                    CreateNode(ch, rt);
                }
            }
        }

        static bool ParentHasLayoutGroup(RectTransform parentRt)
        {
            return parentRt != null &&
                   (parentRt.GetComponent<HorizontalLayoutGroup>() != null ||
                    parentRt.GetComponent<VerticalLayoutGroup>() != null);
        }
    }
}
