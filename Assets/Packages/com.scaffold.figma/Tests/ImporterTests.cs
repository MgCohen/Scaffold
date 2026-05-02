using System.IO;
using NUnit.Framework;
using Scaffold.Figma.Editor.Import;
using Scaffold.Figma.Schema;
using TMPro;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.TestTools;

namespace Scaffold.Figma.Tests.Editor
{
    public sealed class ImporterTests
    {
        const string FixtureRelative = "Packages/com.scaffold.figma/Tests/Fixtures/sample.figma.json";

        static string FixtureAssetPath => "Assets/" + FixtureRelative;

        [Test]
        public void ImportPipeline_FromFixtureJson_DoesNotThrow()
        {
            var jsonPath = Path.Combine(Application.dataPath, FixtureRelative.Replace('/', Path.DirectorySeparatorChar));
            var json = File.ReadAllText(jsonPath);
            var doc = JsonUtility.FromJson<FigmaDocument>(json);
            Assert.NotNull(doc);
            var root = FigmaImportPipeline.BuildImportRoot(doc);
            Assert.NotNull(root);
            FigmaImportPipeline.AttachImportedNodes(doc, root);
            var screen = root.transform.Find("Screen");
            Assert.NotNull(screen);
            Object.DestroyImmediate(root);
        }

        [SetUp]
        public void SetUp()
        {
            if (!AssetDatabase.IsValidFolder("Assets/_FigmaImportTests"))
            {
                AssetDatabase.CreateFolder("Assets", "_FigmaImportTests");
            }
        }

        [TearDown]
        public void TearDown()
        {
            AssetDatabase.DeleteAsset("Assets/_FigmaImportTests");
            AssetDatabase.Refresh();
        }

        [UnityTest]
        public System.Collections.IEnumerator ImportSample_ProducesHierarchyWithTextMeshPro()
        {
            var destDir = "Assets/_FigmaImportTests";
            var destPath = destDir + "/sample_copy.figma.json";
            var copied = AssetDatabase.CopyAsset(FixtureAssetPath, destPath);
            Assert.IsTrue(copied, "CopyAsset failed.");
            AssetDatabase.ImportAsset(destPath, ImportAssetOptions.ForceUpdate);
            yield return null;
            Assert.IsNotNull(AssetDatabase.LoadMainAssetAtPath(destPath));

            var root = AssetDatabase.LoadMainAssetAtPath(destPath) as GameObject;
            Assert.NotNull(root);
            Assert.IsTrue(root.transform.childCount >= 1);
            Assert.AreEqual("Screen", root.transform.GetChild(0).name);

            var screen = root.transform.Find("Screen");
            Assert.NotNull(screen);
            var title = screen.GetComponentsInChildren<TextMeshProUGUI>(true);
            Assert.AreEqual(1, title.Length);
            Assert.AreEqual("Hello Figma", title[0].text);

            var panelTr = screen.Find("StretchedPanel");
            Assert.NotNull(panelTr);
            var img = panelTr.GetComponent<Image>();
            Assert.NotNull(img);
            Assert.That(img.color.b, Is.GreaterThan(0.9f));
        }

        [UnityTest]
        public System.Collections.IEnumerator StretchedPanel_AtDesignSize_MatchesFixtureWidth()
        {
            var destPath = "Assets/_FigmaImportTests/sample_stretch.figma.json";
            var copied = AssetDatabase.CopyAsset(FixtureAssetPath, destPath);
            Assert.IsTrue(copied, "CopyAsset failed.");
            AssetDatabase.ImportAsset(destPath, ImportAssetOptions.ForceUpdate);
            yield return null;

            var prefabRoot = AssetDatabase.LoadMainAssetAtPath(destPath) as GameObject;
            Assert.NotNull(prefabRoot);

            var screen = prefabRoot.transform.Find("Screen")?.GetComponent<RectTransform>();
            Assert.NotNull(screen);
            var panel = prefabRoot.transform.Find("Screen/StretchedPanel")?.GetComponent<RectTransform>();
            Assert.NotNull(panel);

            Assert.That(panel.rect.width, Is.EqualTo(400f).Within(1f),
                "At import-time design size, StretchedPanel should span the Screen (400) horizontally.");
            Assert.That(panel.rect.height, Is.EqualTo(544f).Within(2f),
                "At import-time design size, StretchedPanel height should match fixture minus header and spacing.");
        }
    }
}
