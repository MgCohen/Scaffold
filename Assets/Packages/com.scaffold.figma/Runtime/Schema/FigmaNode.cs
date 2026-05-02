using System;

namespace Scaffold.Figma.Schema
{
    [Serializable]
    public class FigmaNode
    {
        public string Id;
        public string Name;
        public string NodeKind;
        public FigmaRect Rect;
        public FigmaConstraints Constraints;
        public string LayoutMode;
        public float LayoutSpacing;
        public FigmaPadding LayoutPadding;
        public FigmaFill[] Fills;
        public string Text;
        public FigmaTextStyle Style;
        public FigmaNode[] Children;
    }
}
