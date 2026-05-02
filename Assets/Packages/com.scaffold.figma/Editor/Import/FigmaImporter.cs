using System.IO;
using Scaffold.Figma.Schema;
using UnityEditor.AssetImporters;
using UnityEngine;

namespace Scaffold.Figma.Editor.Import
{
    [ScriptedImporter(1, "figma.json")]
    public sealed class FigmaImporter : ScriptedImporter
    {
        public override void OnImportAsset(AssetImportContext ctx)
        {
            var json = File.ReadAllText(ctx.assetPath);
            var doc = JsonUtility.FromJson<FigmaDocument>(json);
            if (doc == null)
            {
                ctx.LogImportError("Figma import failed: JSON deserialized to null.");
                return;
            }
            var root = FigmaImportPipeline.BuildImportRoot(doc);
            FigmaImportPipeline.AttachImportedNodes(doc, root);
            ctx.AddObjectToAsset("root", root);
            ctx.SetMainObject(root);
            if (!string.IsNullOrEmpty(doc.DocumentName))
            {
                root.name = doc.DocumentName;
            }
        }
    }
}
