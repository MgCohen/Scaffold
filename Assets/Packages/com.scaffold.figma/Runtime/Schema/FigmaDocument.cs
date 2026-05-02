using System;

namespace Scaffold.Figma.Schema
{
    [Serializable]
    public class FigmaDocument
    {
        public string DocumentName;
        public FigmaNode[] Nodes;
    }
}
