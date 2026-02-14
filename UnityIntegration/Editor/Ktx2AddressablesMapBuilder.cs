#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using UnityEditor;
using UnityEngine;

namespace UnityKtx2Integration.Editor
{
    public static class Ktx2AddressablesMapBuilder
    {
        [MenuItem("Tools/KTX2/Build Addressables map from ktx2_manifest.json")]
        private static void BuildMap()
        {
            var manifestPath = EditorUtility.OpenFilePanel("Select ktx2_manifest.json", Application.dataPath, "json");
            if (string.IsNullOrEmpty(manifestPath))
            {
                return;
            }

            if (!File.Exists(manifestPath))
            {
                EditorUtility.DisplayDialog("KTX2 Addressables", "Manifest file does not exist.", "OK");
                return;
            }

            ManifestFile manifest;
            try
            {
                manifest = JsonUtility.FromJson<ManifestFile>(File.ReadAllText(manifestPath));
            }
            catch (Exception ex)
            {
                EditorUtility.DisplayDialog("KTX2 Addressables", "Failed to read manifest: " + ex.Message, "OK");
                return;
            }

            if (manifest == null || manifest.entries == null || manifest.entries.Count == 0)
            {
                EditorUtility.DisplayDialog("KTX2 Addressables", "Manifest has no entries.", "OK");
                return;
            }

            var outputRootAbsolute = EditorUtility.OpenFolderPanel(
                "Select Unity folder containing generated .ktx2 files",
                Application.dataPath,
                string.Empty);
            if (string.IsNullOrEmpty(outputRootAbsolute))
            {
                return;
            }

            string outputRootAssetPath;
            if (!TryConvertAbsoluteToAssetPath(outputRootAbsolute, out outputRootAssetPath))
            {
                EditorUtility.DisplayDialog("KTX2 Addressables", "Selected output root must be inside this Unity project (Assets/... ).", "OK");
                return;
            }

            var saveAssetPath = EditorUtility.SaveFilePanelInProject(
                "Save Addressables map asset",
                "Ktx2AddressablesMap",
                "asset",
                "Choose where to create the addressables map asset.");
            if (string.IsNullOrEmpty(saveAssetPath))
            {
                return;
            }

            object settings;
            string settingsError;
            var hasAddressables = TryGetAddressablesSettings(out settings, out settingsError);

            var mapAsset = ScriptableObject.CreateInstance<Ktx2AddressablesMap>();
            mapAsset.generatedAtUtc = manifest.generatedAtUtc;
            mapAsset.entries = new List<Ktx2AddressablesMapEntry>(manifest.entries.Count);

            var added = 0;
            var missingFile = 0;
            var registered = 0;
            var registerFailed = 0;

            foreach (var manifestEntry in manifest.entries)
            {
                if (manifestEntry == null || string.IsNullOrWhiteSpace(manifestEntry.input) || string.IsNullOrWhiteSpace(manifestEntry.output))
                {
                    continue;
                }

                var normalizedOutput = NormalizePath(manifestEntry.output);
                var assetPath = CombineAssetPath(outputRootAssetPath, normalizedOutput);
                var fullAssetPath = ToAbsolutePath(assetPath);
                var exists = File.Exists(fullAssetPath);
                var address = "ktx2/" + normalizedOutput;
                var isRegistered = false;

                if (exists)
                {
                    added++;
                    AssetDatabase.ImportAsset(assetPath, ImportAssetOptions.ForceUpdate);
                    if (hasAddressables)
                    {
                        string registerError;
                        if (TryRegisterAddressable(settings, assetPath, address, out registerError))
                        {
                            isRegistered = true;
                            registered++;
                        }
                        else
                        {
                            registerFailed++;
                            Debug.LogWarning("KTX2 Addressables register failed: " + assetPath + " | " + registerError);
                        }
                    }
                }
                else
                {
                    missingFile++;
                }

                mapAsset.entries.Add(new Ktx2AddressablesMapEntry
                {
                    input = manifestEntry.input,
                    output = normalizedOutput,
                    assetPath = assetPath,
                    address = address,
                    addressableRegistered = isRegistered
                });
            }

            AssetDatabase.CreateAsset(mapAsset, saveAssetPath);
            EditorUtility.SetDirty(mapAsset);
            if (settings is UnityEngine.Object unitySettings)
            {
                EditorUtility.SetDirty(unitySettings);
            }

            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();

            var message = string.Format(
                "Map saved: {0}\nEntries in map: {1}\nFiles found: {2}\nFiles missing: {3}\nAddressables registered: {4}\nAddressables failed: {5}",
                saveAssetPath,
                mapAsset.entries.Count,
                added,
                missingFile,
                registered,
                registerFailed);

            if (!hasAddressables)
            {
                message = message + "\n\nAddressables registration skipped: " + settingsError;
            }

            EditorUtility.DisplayDialog("KTX2 Addressables", message, "OK");
        }

        private static bool TryConvertAbsoluteToAssetPath(string absolutePath, out string assetPath)
        {
            assetPath = string.Empty;
            if (string.IsNullOrWhiteSpace(absolutePath))
            {
                return false;
            }

            var full = NormalizePath(Path.GetFullPath(absolutePath));
            var assetsRoot = NormalizePath(Path.GetFullPath(Application.dataPath));

            if (string.Equals(full, assetsRoot, StringComparison.OrdinalIgnoreCase))
            {
                assetPath = "Assets";
                return true;
            }

            if (!full.StartsWith(assetsRoot + "/", StringComparison.OrdinalIgnoreCase))
            {
                return false;
            }

            assetPath = "Assets/" + full.Substring(assetsRoot.Length + 1);
            return true;
        }

        private static string ToAbsolutePath(string assetPath)
        {
            var projectRoot = Path.GetDirectoryName(Application.dataPath) ?? string.Empty;
            var relative = (assetPath ?? string.Empty).Replace('/', Path.DirectorySeparatorChar);
            return Path.GetFullPath(Path.Combine(projectRoot, relative));
        }

        private static string CombineAssetPath(string rootAssetPath, string relativePath)
        {
            var left = NormalizePath(rootAssetPath).TrimEnd('/');
            var right = NormalizePath(relativePath).TrimStart('/');
            if (string.IsNullOrEmpty(left))
            {
                return right;
            }

            if (string.IsNullOrEmpty(right))
            {
                return left;
            }

            return left + "/" + right;
        }

        private static string NormalizePath(string path)
        {
            return (path ?? string.Empty).Replace('\\', '/');
        }

        private static bool TryGetAddressablesSettings(out object settings, out string error)
        {
            settings = null;
            error = string.Empty;

            var defaultObjectType = Type.GetType("UnityEditor.AddressableAssets.Settings.AddressableAssetSettingsDefaultObject, Unity.Addressables.Editor");
            if (defaultObjectType == null)
            {
                error = "Addressables package is not installed.";
                return false;
            }

            var settingsProperty = defaultObjectType.GetProperty("Settings", BindingFlags.Public | BindingFlags.Static);
            if (settingsProperty == null)
            {
                error = "Addressables Settings property is unavailable.";
                return false;
            }

            settings = settingsProperty.GetValue(null, null);
            if (settings == null)
            {
                error = "Addressables settings asset not found. Open Addressables Groups once to create it.";
                return false;
            }

            return true;
        }

        private static bool TryRegisterAddressable(object settings, string assetPath, string address, out string error)
        {
            error = string.Empty;

            var guid = AssetDatabase.AssetPathToGUID(assetPath);
            if (string.IsNullOrWhiteSpace(guid))
            {
                error = "Cannot resolve asset GUID.";
                return false;
            }

            var settingsType = settings.GetType();
            var findMethod = settingsType.GetMethod("FindAssetEntry", new[] { typeof(string) });
            var entry = findMethod != null ? findMethod.Invoke(settings, new object[] { guid }) : null;

            if (entry == null)
            {
                var defaultGroupProperty = settingsType.GetProperty("DefaultGroup", BindingFlags.Public | BindingFlags.Instance);
                var defaultGroup = defaultGroupProperty != null ? defaultGroupProperty.GetValue(settings, null) : null;
                if (defaultGroup == null)
                {
                    error = "Default Addressables group not found.";
                    return false;
                }

                var createMethod = settingsType
                    .GetMethods(BindingFlags.Public | BindingFlags.Instance)
                    .FirstOrDefault(method => string.Equals(method.Name, "CreateOrMoveEntry", StringComparison.Ordinal) && method.GetParameters().Length >= 2);

                if (createMethod == null)
                {
                    error = "CreateOrMoveEntry API not found.";
                    return false;
                }

                var parameters = createMethod.GetParameters();
                var args = new object[parameters.Length];
                args[0] = guid;
                args[1] = defaultGroup;

                for (var i = 2; i < parameters.Length; i++)
                {
                    args[i] = parameters[i].HasDefaultValue
                        ? parameters[i].DefaultValue
                        : GetDefaultValue(parameters[i].ParameterType);
                }

                entry = createMethod.Invoke(settings, args);
            }

            if (entry == null)
            {
                error = "Failed to create/find Addressables entry.";
                return false;
            }

            if (!TrySetEntryAddress(entry, address))
            {
                error = "Failed to set address value.";
                return false;
            }

            return true;
        }

        private static bool TrySetEntryAddress(object entry, string address)
        {
            var entryType = entry.GetType();
            var property = entryType.GetProperty("address", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
                ?? entryType.GetProperty("Address", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);

            if (property != null && property.CanWrite)
            {
                property.SetValue(entry, address, null);
                return true;
            }

            var field = entryType.GetField("address", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
                ?? entryType.GetField("Address", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);

            if (field != null)
            {
                field.SetValue(entry, address);
                return true;
            }

            return false;
        }

        private static object GetDefaultValue(Type type)
        {
            if (type == null)
            {
                return null;
            }

            if (!type.IsValueType)
            {
                return null;
            }

            return Activator.CreateInstance(type);
        }

        [Serializable]
        private sealed class ManifestFile
        {
            public string generatedAtUtc;
            public int count;
            public List<ManifestFileEntry> entries;
        }

        [Serializable]
        private sealed class ManifestFileEntry
        {
            public string input;
            public string output;
        }
    }
}
#endif
