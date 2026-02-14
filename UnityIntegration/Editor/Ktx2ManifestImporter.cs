#if UNITY_EDITOR
using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEngine;

namespace UnityKtx2Integration.Editor
{
    public static class Ktx2ManifestImporter
    {
        [MenuItem("Tools/KTX2/Import ktx2_manifest.json")]
        private static void ImportManifest()
        {
            var selectedPath = EditorUtility.OpenFilePanel("Select ktx2_manifest.json", Application.dataPath, "json");
            if (string.IsNullOrEmpty(selectedPath))
            {
                return;
            }

            if (!File.Exists(selectedPath))
            {
                EditorUtility.DisplayDialog("KTX2 Import", "Manifest file does not exist.", "OK");
                return;
            }

            ManifestFile parsed;
            try
            {
                var json = File.ReadAllText(selectedPath);
                parsed = JsonUtility.FromJson<ManifestFile>(json);
            }
            catch (System.Exception ex)
            {
                EditorUtility.DisplayDialog("KTX2 Import", "Failed to read manifest: " + ex.Message, "OK");
                return;
            }

            if (parsed == null || parsed.entries == null)
            {
                EditorUtility.DisplayDialog("KTX2 Import", "Invalid manifest format.", "OK");
                return;
            }

            var saveAssetPath = EditorUtility.SaveFilePanelInProject(
                "Save manifest asset",
                "Ktx2ManifestAsset",
                "asset",
                "Choose where to create the manifest asset.");
            if (string.IsNullOrEmpty(saveAssetPath))
            {
                return;
            }

            var asset = ScriptableObject.CreateInstance<Ktx2ManifestAsset>();
            asset.generatedAtUtc = parsed.generatedAtUtc;
            asset.entries = new List<Ktx2ManifestEntry>(parsed.entries.Count);
            foreach (var item in parsed.entries)
            {
                asset.entries.Add(new Ktx2ManifestEntry
                {
                    input = item.input,
                    output = item.output
                });
            }

            AssetDatabase.CreateAsset(asset, saveAssetPath);
            EditorUtility.SetDirty(asset);
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            EditorUtility.DisplayDialog("KTX2 Import", "Manifest imported successfully.", "OK");
        }

        [System.Serializable]
        private sealed class ManifestFile
        {
            public string generatedAtUtc;
            public int count;
            public List<ManifestFileEntry> entries;
        }

        [System.Serializable]
        private sealed class ManifestFileEntry
        {
            public string input;
            public string output;
        }
    }
}
#endif
