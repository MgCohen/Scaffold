using System;

namespace Scaffold.Figma.Schema
{
    [Serializable]
    public class FigmaTextStyle
    {
        public float FontSize;
        public string FontFamily;
        public FigmaColor TextColor;
        public string AlignH;
        public string AlignV;
    }
}
