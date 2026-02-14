using System;
using System.Collections.Generic;
using UnityEngine;

namespace UnityKtx2Integration
{
    [CreateAssetMenu(fileName = "Ktx2ManifestAsset", menuName = "KTX2/Manifest Asset")]
    public sealed class Ktx2ManifestAsset : ScriptableObject
    {
        public string generatedAtUtc;
        public List<Ktx2ManifestEntry> entries = new List<Ktx2ManifestEntry>();

        public bool TryGetOutputPath(string inputPath, out string outputPath)
        {
            if (string.IsNullOrEmpty(inputPath))
            {
                outputPath = string.Empty;
                return false;
            }

            foreach (var entry in entries)
            {
                if (string.Equals(entry.input, inputPath, StringComparison.OrdinalIgnoreCase))
                {
                    outputPath = entry.output;
                    return true;
                }
            }

            outputPath = string.Empty;
            return false;
        }
    }

    [Serializable]
    public sealed class Ktx2ManifestEntry
    {
        public string input;
        public string output;
    }
}
