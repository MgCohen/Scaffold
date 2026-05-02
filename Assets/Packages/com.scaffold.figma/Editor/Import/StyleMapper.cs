using Scaffold.Figma.Schema;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Scaffold.Figma.Editor.Import
{
    internal static class StyleMapper
    {
        const string whiteSpriteResource = "Scaffold.Figma.WhitePixel";

        internal static void Apply(FigmaNode node, GameObject go)
        {
            TrySolidFill(node, go);
            TryText(node, go);
        }

        static void TrySolidFill(FigmaNode node, GameObject go)
        {
            if (node.Fills == null || node.Fills.Length == 0)
            {
                return;
            }
            for (var i = 0; i < node.Fills.Length; i++)
            {
                var f = node.Fills[i];
                if (f == null || f.Type != "SOLID")
                {
                    continue;
                }
                AttachSolidImage(f, go);
                return;
            }
        }

        static void AttachSolidImage(FigmaFill f, GameObject go)
        {
            var sprite = Resources.Load<Sprite>(whiteSpriteResource);
            if (sprite == null)
            {
                return;
            }
            var img = go.GetComponent<Image>();
            if (img == null)
            {
                img = go.AddComponent<Image>();
            }
            img.sprite = sprite;
            img.color = new Color(f.R, f.G, f.B, f.A);
            img.type = Image.Type.Simple;
            img.raycastTarget = false;
        }

        static void TryText(FigmaNode node, GameObject go)
        {
            if (string.IsNullOrEmpty(node.Text) || node.Style == null)
            {
                return;
            }
            if (TMP_Settings.defaultFontAsset == null)
            {
                return;
            }
            var tmp = GetOrAddTmp(go);
            ConfigureTmp(node, tmp);
        }

        static TextMeshProUGUI GetOrAddTmp(GameObject go)
        {
            var tmp = go.GetComponent<TextMeshProUGUI>();
            if (tmp == null)
            {
                tmp = go.AddComponent<TextMeshProUGUI>();
            }
            return tmp;
        }

        static void ConfigureTmp(FigmaNode node, TextMeshProUGUI tmp)
        {
            tmp.text = node.Text;
            tmp.fontSize = node.Style.FontSize;
            tmp.raycastTarget = false;
            if (TMP_Settings.defaultFontAsset != null)
            {
                tmp.font = TMP_Settings.defaultFontAsset;
            }
            if (node.Style.TextColor != null)
            {
                var c = node.Style.TextColor;
                tmp.color = new Color(c.R, c.G, c.B, c.A);
            }
            tmp.alignment = MapAlignment(node.Style.AlignH, node.Style.AlignV);
        }

        static TextAlignmentOptions MapAlignment(string alignH, string alignV)
        {
            var h = string.IsNullOrEmpty(alignH) ? "LEFT" : alignH;
            var v = string.IsNullOrEmpty(alignV) ? "TOP" : alignV;
            return (h, v) switch
            {
                ("CENTER", "CENTER") => TextAlignmentOptions.Center,
                ("CENTER", "TOP") => TextAlignmentOptions.Top,
                ("CENTER", "BOTTOM") => TextAlignmentOptions.Bottom,
                ("RIGHT", "TOP") => TextAlignmentOptions.TopRight,
                ("RIGHT", "CENTER") => TextAlignmentOptions.Right,
                ("RIGHT", "BOTTOM") => TextAlignmentOptions.BottomRight,
                ("LEFT", "BOTTOM") => TextAlignmentOptions.BottomLeft,
                ("LEFT", "CENTER") => TextAlignmentOptions.Left,
                _ => TextAlignmentOptions.TopLeft,
            };
        }
    }
}
