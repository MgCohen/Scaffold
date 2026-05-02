using Scaffold.Figma.Schema;
using UnityEngine;

namespace Scaffold.Figma
{
    public sealed class FigmaNodeRectSource : MonoBehaviour
    {
        public FigmaRect CachedRect;

        public void Init(FigmaRect r)
        {
            CachedRect = r;
        }
    }
}
