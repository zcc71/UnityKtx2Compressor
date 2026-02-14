using System;
using System.Collections.Generic;
using UnityEngine;

namespace UnityKtx2Integration
{
    [CreateAssetMenu(fileName = "Ktx2AddressablesMap", menuName = "KTX2/Addressables Map")]
    public sealed class Ktx2AddressablesMap : ScriptableObject
    {
        public string generatedAtUtc;
        public List<Ktx2AddressablesMapEntry> entries = new List<Ktx2AddressablesMapEntry>();

        public bool TryGetAddress(string inputPath, out string address)
        {
            if (string.IsNullOrEmpty(inputPath))
            {
                address = string.Empty;
                return false;
            }

            foreach (var entry in entries)
            {
                if (string.Equals(entry.input, inputPath, StringComparison.OrdinalIgnoreCase))
                {
                    address = entry.address;
                    return true;
                }
            }

            address = string.Empty;
            return false;
        }

        public bool TryGetAssetPath(string inputPath, out string assetPath)
        {
            if (string.IsNullOrEmpty(inputPath))
            {
                assetPath = string.Empty;
                return false;
            }

            foreach (var entry in entries)
            {
                if (string.Equals(entry.input, inputPath, StringComparison.OrdinalIgnoreCase))
                {
                    assetPath = entry.assetPath;
                    return true;
                }
            }

            assetPath = string.Empty;
            return false;
        }
    }

    [Serializable]
    public sealed class Ktx2AddressablesMapEntry
    {
        public string input;
        public string output;
        public string assetPath;
        public string address;
        public bool addressableRegistered;
    }
}
