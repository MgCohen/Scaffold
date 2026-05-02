using System.IO;
using NUnit.Framework;
using Scaffold.Figma.Schema;
using UnityEngine;

namespace Scaffold.Figma.Tests.Editor
{
    public sealed class SchemaTests
    {
        static string FixturePath => Path.Combine(Application.dataPath, "Packages/com.scaffold.figma/Tests/Fixtures/sample.figma.json");

        [Test]
        public void SampleJson_Deserializes_WithExpectedShape()
        {
            var json = File.ReadAllText(FixturePath);
            var doc = JsonUtility.FromJson<FigmaDocument>(json);
            Assert.NotNull(doc);
            Assert.AreEqual("Fixture Screen", doc.DocumentName);
            Assert.AreEqual(1, doc.Nodes.Length);
            Assert.AreEqual(5, CountNodes(doc.Nodes[0]));

            var screen = doc.Nodes[0];
            Assert.AreEqual("Screen", screen.Name);
            Assert.AreEqual("FRAME", screen.NodeKind);

            var header = screen.Children[0];
            Assert.AreEqual("HeaderRow", header.Name);
            Assert.NotNull(header.Constraints);
            Assert.AreEqual("LEFT_RIGHT", header.Constraints.Horizontal);
            Assert.AreEqual("TOP", header.Constraints.Vertical);

            var title = header.Children[0];
            Assert.AreEqual("TEXT", title.NodeKind);
            Assert.AreEqual("Hello Figma", title.Text);
            Assert.NotNull(title.Style);
            Assert.AreEqual(18f, title.Style.FontSize, 0.001f);
            Assert.NotNull(title.Style.TextColor);
            Assert.AreEqual(0.1f, title.Style.TextColor.R, 0.001f);
        }

        static int CountNodes(FigmaNode n)
        {
            if (n == null)
            {
                return 0;
            }
            var c = 1;
            if (n.Children == null)
            {
                return c;
            }
            for (var i = 0; i < n.Children.Length; i++)
            {
                c += CountNodes(n.Children[i]);
            }
            return c;
        }
    }
}
