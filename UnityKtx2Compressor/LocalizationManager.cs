using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Web.Script.Serialization;

namespace UnityKtx2Compressor
{
    internal sealed class LocalizationLanguage
    {
        public string Code { get; set; }

        public string Name { get; set; }

        public Dictionary<string, string> Strings { get; set; }
    }

    internal sealed class LanguageOption
    {
        public string Code { get; set; }

        public string Name { get; set; }
    }

    internal sealed class LocalizationManager
    {
        private readonly Dictionary<string, LocalizationLanguage> _languages = new Dictionary<string, LocalizationLanguage>(StringComparer.OrdinalIgnoreCase);
        private readonly JavaScriptSerializer _jsonSerializer = new JavaScriptSerializer();
        private readonly string _filePath;

        public LocalizationManager()
        {
            _filePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "languages.json");
            LoadBuiltInLanguages();
        }

        public string CurrentLanguageCode { get; private set; }

        public string DefaultLanguageCode { get; private set; }

        public string LanguageFilePath => _filePath;

        public bool LoadOrCreate(out string error)
        {
            error = null;
            try
            {
                if (!File.Exists(_filePath))
                {
                    var builtIn = BuildDefaultLocalizationModel();
                    WriteLocalizationTemplateFile(_filePath, builtIn);
                }

                return LoadFromFile(out error);
            }
            catch (Exception ex)
            {
                error = ex.Message;
                return false;
            }
        }

        public bool Reload(out string error)
        {
            if (!File.Exists(_filePath))
            {
                return LoadOrCreate(out error);
            }

            return LoadFromFile(out error);
        }

        public IReadOnlyList<LanguageOption> GetLanguages()
        {
            return _languages
                .Values
                .Select(language => new LanguageOption
                {
                    Code = language.Code,
                    Name = string.IsNullOrWhiteSpace(language.Name) ? language.Code : language.Name
                })
                .OrderBy(language => language.Name, StringComparer.CurrentCultureIgnoreCase)
                .ToList();
        }

        public bool SetLanguage(string code)
        {
            if (string.IsNullOrWhiteSpace(code))
            {
                return false;
            }

            if (!_languages.ContainsKey(code))
            {
                return false;
            }

            CurrentLanguageCode = code;
            return true;
        }

        public string GetLanguageDisplayName(string code)
        {
            if (string.IsNullOrWhiteSpace(code))
            {
                return string.Empty;
            }

            if (!_languages.TryGetValue(code, out var language))
            {
                return code;
            }

            return string.IsNullOrWhiteSpace(language.Name) ? code : language.Name;
        }

        public string Translate(string key, string fallback)
        {
            if (string.IsNullOrWhiteSpace(key))
            {
                return fallback;
            }

            if (!string.IsNullOrWhiteSpace(CurrentLanguageCode)
                && _languages.TryGetValue(CurrentLanguageCode, out var current)
                && current.Strings != null
                && current.Strings.TryGetValue(key, out var translated)
                && !string.IsNullOrWhiteSpace(translated))
            {
                return translated;
            }

            if (!string.IsNullOrWhiteSpace(DefaultLanguageCode)
                && _languages.TryGetValue(DefaultLanguageCode, out var defaultLanguage)
                && defaultLanguage.Strings != null
                && defaultLanguage.Strings.TryGetValue(key, out translated)
                && !string.IsNullOrWhiteSpace(translated))
            {
                return translated;
            }

            return fallback;
        }

        public void OpenLanguageFile()
        {
            if (!File.Exists(_filePath))
            {
                var builtIn = BuildDefaultLocalizationModel();
                WriteLocalizationTemplateFile(_filePath, builtIn);
            }

            Process.Start(new ProcessStartInfo
            {
                FileName = _filePath,
                UseShellExecute = true
            });
        }

        private bool LoadFromFile(out string error)
        {
            error = null;
            try
            {
                var json = File.ReadAllText(_filePath, Encoding.UTF8);
                var rootObject = _jsonSerializer.DeserializeObject(json);
                var root = rootObject as IDictionary<string, object>;
                if (root == null)
                {
                    error = "Language file format is invalid.";
                    return false;
                }

                var parsed = new Dictionary<string, LocalizationLanguage>(StringComparer.OrdinalIgnoreCase);
                var languagesValue = GetValue(root, "languages");
                var languageItems = AsObjectArray(languagesValue);
                if (languageItems == null || languageItems.Length == 0)
                {
                    error = "Language file format is invalid or empty.";
                    return false;
                }

                for (var i = 0; i < languageItems.Length; i++)
                {
                    if (!TryParseLanguage(languageItems[i], out var language))
                    {
                        continue;
                    }

                    parsed[language.Code] = language;
                }

                if (parsed.Count == 0)
                {
                    error = "No valid language entries found.";
                    return false;
                }

                var previousLanguage = CurrentLanguageCode;
                _languages.Clear();
                foreach (var pair in parsed)
                {
                    _languages[pair.Key] = pair.Value;
                }

                var defaultCode = GetString(root, "defaultLanguage");
                if (!string.IsNullOrWhiteSpace(defaultCode) && _languages.ContainsKey(defaultCode))
                {
                    DefaultLanguageCode = defaultCode;
                }
                else
                {
                    DefaultLanguageCode = _languages.Keys.First();
                }

                if (!string.IsNullOrWhiteSpace(previousLanguage) && _languages.ContainsKey(previousLanguage))
                {
                    CurrentLanguageCode = previousLanguage;
                }
                else
                {
                    CurrentLanguageCode = DefaultLanguageCode;
                }

                return true;
            }
            catch (Exception ex)
            {
                error = ex.Message;
                return false;
            }
        }

        private static bool TryParseLanguage(object rawLanguage, out LocalizationLanguage language)
        {
            language = null;
            var languageObject = rawLanguage as IDictionary<string, object>;
            if (languageObject == null)
            {
                return false;
            }

            var code = GetString(languageObject, "code");
            if (string.IsNullOrWhiteSpace(code))
            {
                return false;
            }

            var strings = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);

            var flatStrings = GetValue(languageObject, "strings");
            CollectFlatStrings(flatStrings, strings);

            var sections = GetValue(languageObject, "sections");
            CollectSectionStrings(sections, null, strings);

            if (strings.Count == 0)
            {
                return false;
            }

            var name = GetString(languageObject, "name");
            var trimmedCode = code.Trim();
            language = new LocalizationLanguage
            {
                Code = trimmedCode,
                Name = string.IsNullOrWhiteSpace(name) ? trimmedCode : name,
                Strings = strings
            };

            return true;
        }

        private static void CollectFlatStrings(object rawValue, IDictionary<string, string> output)
        {
            var rawObject = rawValue as IDictionary<string, object>;
            if (rawObject == null)
            {
                return;
            }

            foreach (var pair in rawObject)
            {
                if (string.IsNullOrWhiteSpace(pair.Key) || IsMetaKey(pair.Key))
                {
                    continue;
                }

                var text = ConvertToText(pair.Value);
                if (text == null)
                {
                    continue;
                }

                output[pair.Key] = text;
            }
        }

        private static void CollectSectionStrings(object rawValue, string prefix, IDictionary<string, string> output)
        {
            var rawObject = rawValue as IDictionary<string, object>;
            if (rawObject == null)
            {
                var text = ConvertToText(rawValue);
                if (text != null && !string.IsNullOrWhiteSpace(prefix))
                {
                    output[prefix] = text;
                }

                return;
            }

            foreach (var pair in rawObject)
            {
                if (string.IsNullOrWhiteSpace(pair.Key) || IsMetaKey(pair.Key))
                {
                    continue;
                }

                var currentKey = string.IsNullOrWhiteSpace(prefix)
                    ? pair.Key
                    : prefix + "." + pair.Key;

                if (pair.Value is IDictionary<string, object>)
                {
                    CollectSectionStrings(pair.Value, currentKey, output);
                }
                else
                {
                    var text = ConvertToText(pair.Value);
                    if (text != null)
                    {
                        output[currentKey] = text;
                    }
                }
            }
        }

        private static object GetValue(IDictionary<string, object> source, string key)
        {
            if (source == null || string.IsNullOrWhiteSpace(key))
            {
                return null;
            }

            source.TryGetValue(key, out var value);
            return value;
        }

        private static string GetString(IDictionary<string, object> source, string key)
        {
            var value = GetValue(source, key);
            return ConvertToText(value);
        }

        private static object[] AsObjectArray(object value)
        {
            if (value == null)
            {
                return null;
            }

            if (value is object[] array)
            {
                return array;
            }

            if (value is ArrayList list)
            {
                return list.Cast<object>().ToArray();
            }

            return null;
        }

        private static bool IsMetaKey(string key)
        {
            return key.StartsWith("_", StringComparison.Ordinal);
        }

        private static string ConvertToText(object value)
        {
            if (value == null)
            {
                return null;
            }

            if (value is string text)
            {
                return text;
            }

            if (value is bool boolValue)
            {
                return boolValue ? "true" : "false";
            }

            if (value is IConvertible)
            {
                return Convert.ToString(value, CultureInfo.InvariantCulture);
            }

            return null;
        }

        private void LoadBuiltInLanguages()
        {
            var builtIn = BuildDefaultLocalizationModel();
            _languages.Clear();
            foreach (var language in builtIn.Languages)
            {
                _languages[language.Code] = language;
            }

            DefaultLanguageCode = builtIn.DefaultLanguageCode;
            CurrentLanguageCode = builtIn.DefaultLanguageCode;
        }

        private static LocalizationModel BuildDefaultLocalizationModel()
        {
            return new LocalizationModel
            {
                DefaultLanguageCode = "zh-CN",
                Languages = new List<LocalizationLanguage>
                {
                    new LocalizationLanguage
                    {
                        Code = "zh-CN",
                        Name = "简体中文",
                        Strings = BuildZhCnStrings()
                    },
                    new LocalizationLanguage
                    {
                        Code = "en-US",
                        Name = "English",
                        Strings = BuildEnUsStrings()
                    }
                }
            };
        }

        private static Dictionary<string, string> BuildZhCnStrings()
        {
            return new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
            {
                ["form.title"] = "Unity KTX2 压缩工具",
                ["label.toktx"] = "toktx.exe",
                ["label.source"] = "Unity Assets 目录",
                ["label.output"] = "输出目录",
                ["group.options"] = "压缩选项",
                ["label.encoding"] = "编码模式",
                ["label.etc1sQlevel"] = "ETC1S 质量",
                ["label.uastcRdo"] = "UASTC RDO 级别",
                ["hint.etc1sRange"] = "范围：1-255",
                ["hint.uastcRange"] = "范围：0-5（可小数）",
                ["label.parallel"] = "并行任务",
                ["label.retry"] = "失败重试",
                ["button.browse"] = "浏览",
                ["button.start"] = "开始压缩",
                ["button.cancel"] = "取消",
                ["checkbox.mipmap"] = "生成 mipmap",
                ["checkbox.force"] = "强制重建",
                ["checkbox.manifest"] = "导出 JSON manifest",
                ["checkbox.failedList"] = "导出失败清单",
                ["status.ready"] = "就绪",
                ["status.queued"] = "已排队 {0} 个文件",
                ["status.processed"] = "已处理 {0}/{1} | 成功 {2} | 失败 {3} | 跳过 {4}",
                ["status.canceled"] = "已取消",
                ["status.cancelRequested"] = "已请求取消，等待任务收尾...",
                ["menu.language"] = "语言",
                ["menu.language.select"] = "选择语言",
                ["menu.language.reload"] = "重新加载语言文件",
                ["menu.language.openFile"] = "打开语言文件",
                ["combo.etc1s"] = "ETC1S（体积更小）",
                ["combo.uastc"] = "UASTC（质量更高）",
                ["dialog.fileFilter.exe"] = "可执行文件 (*.exe)|*.exe|所有文件 (*.*)|*.*",
                ["dialog.selectToktx.title"] = "选择 toktx 可执行文件",
                ["dialog.selectSource.description"] = "选择 Unity Assets 目录",
                ["dialog.selectOutput.description"] = "选择输出目录",
                ["dialog.scanFailed.title"] = "扫描失败",
                ["dialog.scanFailed.message"] = "扫描源目录失败：{0}",
                ["dialog.noFiles.title"] = "无可压缩文件",
                ["dialog.noFiles.message"] = "未找到支持的图片文件。",
                ["dialog.fatal.title"] = "错误",
                ["dialog.fatal.message"] = "压缩失败：{0}",
                ["dialog.invalidToktx.title"] = "toktx 路径无效",
                ["dialog.invalidToktx.message"] = "请选择有效的 toktx.exe。",
                ["dialog.invalidSource.title"] = "源目录无效",
                ["dialog.invalidSource.message"] = "请选择有效的源目录。",
                ["dialog.invalidOutput.title"] = "输出目录无效",
                ["dialog.invalidOutput.message"] = "创建输出目录失败：{0}",
                ["dialog.languageReloadFailed.title"] = "语言",
                ["dialog.languageReloadFailed.message"] = "重新加载语言文件失败：{0}{1}",
                ["dialog.languageOpenFailed.title"] = "语言",
                ["dialog.languageOpenFailed.message"] = "打开语言文件失败：{0}{1}",
                ["log.batchStarted"] = "批处理开始，共 {0} 个文件，模式={1}，并行={2}，重试={3}。",
                ["log.manifestWritten"] = "Manifest 已写入：{0}",
                ["log.failedListWritten"] = "失败清单已写入：{0}",
                ["log.completed"] = "完成，用时 {0:mm\\:ss}。成功={1}，失败={2}，跳过={3}",
                ["log.canceled"] = "用户取消了压缩任务。",
                ["log.fatal"] = "致命错误：{0}",
                ["log.language.changed"] = "语言已切换：{0}",
                ["log.language.reloaded"] = "语言文件已重新加载。"
            };
        }

        private static Dictionary<string, string> BuildEnUsStrings()
        {
            return new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
            {
                ["form.title"] = "Unity KTX2 Compressor",
                ["label.toktx"] = "toktx.exe",
                ["label.source"] = "Unity Assets folder",
                ["label.output"] = "Output folder",
                ["group.options"] = "Compression options",
                ["label.encoding"] = "Encoding",
                ["label.etc1sQlevel"] = "ETC1S qlevel",
                ["label.uastcRdo"] = "UASTC RDO level",
                ["hint.etc1sRange"] = "Range: 1-255",
                ["hint.uastcRange"] = "Range: 0-5 (decimal allowed)",
                ["label.parallel"] = "Parallel jobs",
                ["label.retry"] = "Retry on fail",
                ["button.browse"] = "Browse",
                ["button.start"] = "Start Compression",
                ["button.cancel"] = "Cancel",
                ["checkbox.mipmap"] = "Generate mipmaps",
                ["checkbox.force"] = "Force rebuild",
                ["checkbox.manifest"] = "Write JSON manifest",
                ["checkbox.failedList"] = "Export failed list",
                ["status.ready"] = "Ready",
                ["status.queued"] = "Queued {0} files",
                ["status.processed"] = "Processed {0}/{1} | OK {2} | Failed {3} | Skipped {4}",
                ["status.canceled"] = "Canceled",
                ["status.cancelRequested"] = "Cancel requested, waiting for workers...",
                ["menu.language"] = "Language",
                ["menu.language.select"] = "Select Language",
                ["menu.language.reload"] = "Reload language file",
                ["menu.language.openFile"] = "Open language file",
                ["combo.etc1s"] = "ETC1S (small size)",
                ["combo.uastc"] = "UASTC (higher quality)",
                ["dialog.fileFilter.exe"] = "Executable (*.exe)|*.exe|All files (*.*)|*.*",
                ["dialog.selectToktx.title"] = "Select toktx executable",
                ["dialog.selectSource.description"] = "Select Unity Assets folder",
                ["dialog.selectOutput.description"] = "Select output folder",
                ["dialog.scanFailed.title"] = "Scan failed",
                ["dialog.scanFailed.message"] = "Failed to scan source folder: {0}",
                ["dialog.noFiles.title"] = "Nothing to compress",
                ["dialog.noFiles.message"] = "No supported image files were found.",
                ["dialog.fatal.title"] = "Error",
                ["dialog.fatal.message"] = "Compression failed: {0}",
                ["dialog.invalidToktx.title"] = "Invalid toktx path",
                ["dialog.invalidToktx.message"] = "Please select a valid toktx.exe file.",
                ["dialog.invalidSource.title"] = "Invalid source path",
                ["dialog.invalidSource.message"] = "Please select a valid source folder.",
                ["dialog.invalidOutput.title"] = "Invalid output path",
                ["dialog.invalidOutput.message"] = "Failed to create output folder: {0}",
                ["dialog.languageReloadFailed.title"] = "Language",
                ["dialog.languageReloadFailed.message"] = "Failed to reload language file:{0}{1}",
                ["dialog.languageOpenFailed.title"] = "Language",
                ["dialog.languageOpenFailed.message"] = "Failed to open language file:{0}{1}",
                ["log.batchStarted"] = "Batch started with {0} files, mode={1}, parallel={2}, retry={3}.",
                ["log.manifestWritten"] = "Manifest written: {0}",
                ["log.failedListWritten"] = "Failed list written: {0}",
                ["log.completed"] = "Completed in {0:mm\\:ss}. OK={1}, Failed={2}, Skipped={3}",
                ["log.canceled"] = "Compression canceled by user.",
                ["log.fatal"] = "Fatal error: {0}",
                ["log.language.changed"] = "Language switched: {0}",
                ["log.language.reloaded"] = "Language file reloaded."
            };
        }

        private static void WriteLocalizationTemplateFile(string filePath, LocalizationModel model)
        {
            var directory = Path.GetDirectoryName(filePath);
            if (!string.IsNullOrWhiteSpace(directory))
            {
                Directory.CreateDirectory(directory);
            }

            var sb = new StringBuilder(32 * 1024);
            sb.AppendLine("{");
            WriteIndent(sb, 1);
            sb.Append("\"_comment\": ");
            WriteJsonString(sb, "Edit text values only. Keep key paths unchanged. Add new language by copying one language object.");
            sb.AppendLine(",");

            WriteIndent(sb, 1);
            sb.Append("\"defaultLanguage\": ");
            WriteJsonString(sb, model.DefaultLanguageCode);
            sb.AppendLine(",");

            WriteIndent(sb, 1);
            sb.AppendLine("\"languages\": [");

            for (var i = 0; i < model.Languages.Count; i++)
            {
                var language = model.Languages[i];
                var sections = BuildSectionTree(language.Strings);

                WriteIndent(sb, 2);
                sb.AppendLine("{");

                WriteIndent(sb, 3);
                sb.Append("\"code\": ");
                WriteJsonString(sb, language.Code);
                sb.AppendLine(",");

                WriteIndent(sb, 3);
                sb.Append("\"name\": ");
                WriteJsonString(sb, language.Name);
                sb.AppendLine(",");

                WriteIndent(sb, 3);
                sb.Append("\"_comment\": ");
                WriteJsonString(sb, "Grouped by module under sections. You can add keys inside existing groups or create new groups.");
                sb.AppendLine(",");

                WriteIndent(sb, 3);
                sb.AppendLine("\"sections\": ");
                WriteNestedObject(sb, sections, 3);
                sb.AppendLine();

                WriteIndent(sb, 2);
                sb.Append("}");
                if (i < model.Languages.Count - 1)
                {
                    sb.Append(',');
                }

                sb.AppendLine();
            }

            WriteIndent(sb, 1);
            sb.AppendLine("]");
            sb.AppendLine("}");

            File.WriteAllText(filePath, sb.ToString(), new UTF8Encoding(false));
        }

        private static IDictionary<string, object> BuildSectionTree(IDictionary<string, string> flatStrings)
        {
            var root = new SortedDictionary<string, object>(StringComparer.OrdinalIgnoreCase);
            foreach (var pair in flatStrings.OrderBy(item => item.Key, StringComparer.OrdinalIgnoreCase))
            {
                var pathParts = pair.Key.Split(new[] { '.' }, StringSplitOptions.RemoveEmptyEntries);
                if (pathParts.Length == 0)
                {
                    continue;
                }

                IDictionary<string, object> cursor = root;
                for (var i = 0; i < pathParts.Length; i++)
                {
                    var part = pathParts[i];
                    var isLeaf = i == pathParts.Length - 1;
                    if (isLeaf)
                    {
                        cursor[part] = pair.Value;
                        continue;
                    }

                    if (!cursor.TryGetValue(part, out var next) || next is not IDictionary<string, object> nextObject)
                    {
                        nextObject = new SortedDictionary<string, object>(StringComparer.OrdinalIgnoreCase);
                        cursor[part] = nextObject;
                    }

                    cursor = nextObject;
                }
            }

            return root;
        }

        private static void WriteNestedObject(StringBuilder sb, IDictionary<string, object> source, int indent)
        {
            sb.AppendLine("{");
            var pairs = source.ToList();
            for (var i = 0; i < pairs.Count; i++)
            {
                var pair = pairs[i];
                WriteIndent(sb, indent + 1);
                WriteJsonString(sb, pair.Key);
                sb.Append(": ");

                if (pair.Value is IDictionary<string, object> nested)
                {
                    WriteNestedObject(sb, nested, indent + 1);
                }
                else
                {
                    WriteJsonString(sb, ConvertToText(pair.Value) ?? string.Empty);
                }

                if (i < pairs.Count - 1)
                {
                    sb.Append(',');
                }

                sb.AppendLine();
            }

            WriteIndent(sb, indent);
            sb.Append('}');
        }

        private static void WriteIndent(StringBuilder sb, int count)
        {
            for (var i = 0; i < count; i++)
            {
                sb.Append("  ");
            }
        }

        private static void WriteJsonString(StringBuilder sb, string value)
        {
            sb.Append('"');
            if (!string.IsNullOrEmpty(value))
            {
                for (var i = 0; i < value.Length; i++)
                {
                    var ch = value[i];
                    switch (ch)
                    {
                        case '\\':
                            sb.Append("\\\\");
                            break;
                        case '"':
                            sb.Append("\\\"");
                            break;
                        case '\r':
                            sb.Append("\\r");
                            break;
                        case '\n':
                            sb.Append("\\n");
                            break;
                        case '\t':
                            sb.Append("\\t");
                            break;
                        default:
                            if (ch < 32)
                            {
                                sb.Append("\\u");
                                sb.Append(((int)ch).ToString("x4", CultureInfo.InvariantCulture));
                            }
                            else
                            {
                                sb.Append(ch);
                            }

                            break;
                    }
                }
            }

            sb.Append('"');
        }

        private sealed class LocalizationModel
        {
            public string DefaultLanguageCode { get; set; }

            public List<LocalizationLanguage> Languages { get; set; }
        }
    }
}
