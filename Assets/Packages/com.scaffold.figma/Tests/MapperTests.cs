using NUnit.Framework;
using Scaffold.Figma;
using Scaffold.Figma.Editor.Import;
using Scaffold.Figma.Schema;
using UnityEngine;

namespace Scaffold.Figma.Tests.Editor
{
    public sealed class MapperTests
    {
        [Test]
        public void ConstraintMapper_LeftTop_Pin_MatchesExpectedAnchoredPosition()
        {
            var parentGo = new GameObject("Parent", typeof(RectTransform));
            var parentRt = parentGo.GetComponent<RectTransform>();
            Assert.IsNotNull(parentRt);
            parentGo.AddComponent<FigmaNodeRectSource>().Init(
                new FigmaRect { X = 0, Y = 0, Width = 400, Height = 600 });

            parentRt.anchorMin = new Vector2(0f, 1f);
            parentRt.anchorMax = new Vector2(0f, 1f);
            parentRt.pivot = new Vector2(0f, 1f);
            parentRt.anchoredPosition = Vector2.zero;
            parentRt.sizeDelta = new Vector2(400, 600);

            var node = new FigmaNode
            {
                Rect = new FigmaRect { X = 16, Y = 8, Width = 200, Height = 32 },
                Constraints = new FigmaConstraints { Horizontal = "LEFT", Vertical = "TOP" }
            };

            var childGo = new GameObject("Child", typeof(RectTransform));
            var childRt = childGo.GetComponent<RectTransform>();
            Assert.IsNotNull(childRt);
            childRt.SetParent(parentRt, false);

            ConstraintMapper.Apply(node, childRt, parentRt);

            Assert.AreEqual(new Vector2(0f, 1f), childRt.anchorMin);
            Assert.AreEqual(new Vector2(0f, 1f), childRt.anchorMax);
            Assert.That(childRt.anchoredPosition.x, Is.EqualTo(16f).Within(0.05f));
            Assert.That(childRt.anchoredPosition.y, Is.EqualTo(-8f).Within(0.05f));
            Assert.AreEqual(new Vector2(200f, 32f), childRt.sizeDelta);

            Object.DestroyImmediate(parentGo);
        }
    }
}
