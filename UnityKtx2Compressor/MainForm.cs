using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Runtime.Serialization;
using System.Runtime.Serialization.Json;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace UnityKtx2Compressor
{
    public partial class MainForm : Form
    {
        private static readonly string SettingsFilePath = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            "UnityKtx2Compressor",
            "settings.json");

        private static readonly HashSet<string> SupportedExtensions = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
        {
            ".png",
            ".jpg",
            ".jpeg",
            ".tga",
            ".bmp",
            ".psd",
            ".tif",
            ".tiff",
            ".gif",
            ".hdr",
            ".exr"
        };

        private CancellationTokenSource _cts;
        private bool _closeAfterCancel;
        private LocalizationManager _localization;
        private bool _runtimeInitialized;

        public MainForm()
        {
            InitializeComponent();

            if (IsInDesignerHost())
            {
                return;
            }

            Load += MainFormLoad;
            FormClosing += OnFormClosing;
        }

        private static bool IsInDesignerHost()
        {
            if (LicenseManager.UsageMode == LicenseUsageMode.Designtime)
            {
                return true;
            }

            var processName = Process.GetCurrentProcess().ProcessName;
            return string.Equals(processName, "devenv", StringComparison.OrdinalIgnoreCase)
                || string.Equals(processName, "xdesproc", StringComparison.OrdinalIgnoreCase)
                || string.Equals(processName, "blend", StringComparison.OrdinalIgnoreCase);
        }

        private void MainFormLoad(object sender, EventArgs e)
        {
            if (_runtimeInitialized)
            {
                return;
            }

            _runtimeInitialized = true;
            InitializeLocalization();
            LoadUserSettings();
            EncodeModeChanged(this, EventArgs.Empty);
        }

        private void InitializeLocalization()
        {
            _localization = new LocalizationManager();

            string error;
            if (!_localization.LoadOrCreate(out error) && !string.IsNullOrWhiteSpace(error))
            {
                MessageBox.Show(
                    this,
                    string.Format(CultureInfo.InvariantCulture, "Failed to load language file:{0}{1}", Environment.NewLine, error),
                    "Language",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
            }

            RebuildLanguageMenuItems();
            ApplyLocalization();
        }

        private string T(string key, string fallback)
        {
            if (_localization == null)
            {
                return fallback;
            }

            return _localization.Translate(key, fallback);
        }

        private void ApplyLocalization()
        {
            ApplyLocalizationToControlTree(this);
            ApplyLocalizationToToolStripItems(_menuStrip.Items);

            var selectedIndex = _encodeModeComboBox.SelectedIndex;
            _encodeModeComboBox.Items.Clear();
            _encodeModeComboBox.Items.Add(T("combo.etc1s", "ETC1S (small size)"));
            _encodeModeComboBox.Items.Add(T("combo.uastc", "UASTC (higher quality)"));

            if (selectedIndex < 0 || selectedIndex >= _encodeModeComboBox.Items.Count)
            {
                selectedIndex = 0;
            }

            _encodeModeComboBox.SelectedIndex = selectedIndex;

            if (_cts == null)
            {
                _statusLabel.Text = T("status.ready", "Ready");
            }
        }

        private void ApplyLocalizationToControlTree(Control control)
        {
            if (control == null)
            {
                return;
            }

            if (control.Tag is string keyTag && keyTag.StartsWith("loc:", StringComparison.Ordinal))
            {
                var key = keyTag.Substring(4);
                control.Text = T(key, control.Text);
            }

            foreach (Control child in control.Controls)
            {
                ApplyLocalizationToControlTree(child);
            }
        }

        private void ApplyLocalizationToToolStripItems(ToolStripItemCollection items)
        {
            foreach (ToolStripItem item in items)
            {
                if (item.Tag is string keyTag && keyTag.StartsWith("loc:", StringComparison.Ordinal))
                {
                    var key = keyTag.Substring(4);
                    item.Text = T(key, item.Text);
                }

                if (item is ToolStripDropDownItem dropDownItem)
                {
                    ApplyLocalizationToToolStripItems(dropDownItem.DropDownItems);
                }
            }
        }

        private void RebuildLanguageMenuItems()
        {
            _languageSelectMenuItem.DropDownItems.Clear();

            var languages = _localization.GetLanguages();
            foreach (var option in languages)
            {
                var languageItem = new ToolStripMenuItem(option.Name)
                {
                    Tag = option.Code,
                    Checked = string.Equals(option.Code, _localization.CurrentLanguageCode, StringComparison.OrdinalIgnoreCase)
                };
                languageItem.Click += LanguageMenuItemClick;
                _languageSelectMenuItem.DropDownItems.Add(languageItem);
            }

            if (_languageSelectMenuItem.DropDownItems.Count == 0)
            {
                var noneItem = new ToolStripMenuItem("(none)")
                {
                    Enabled = false
                };
                _languageSelectMenuItem.DropDownItems.Add(noneItem);
            }
        }

        private void RefreshLanguageMenuChecks()
        {
            foreach (ToolStripItem item in _languageSelectMenuItem.DropDownItems)
            {
                if (item is ToolStripMenuItem menuItem && menuItem.Tag is string code)
                {
                    menuItem.Checked = string.Equals(code, _localization.CurrentLanguageCode, StringComparison.OrdinalIgnoreCase);
                }
            }
        }

        private void LanguageMenuItemClick(object sender, EventArgs e)
        {
            var item = sender as ToolStripMenuItem;
            if (item == null)
            {
                return;
            }

            var code = item.Tag as string;
            if (string.IsNullOrWhiteSpace(code))
            {
                return;
            }

            if (!_localization.SetLanguage(code))
            {
                return;
            }

            ApplyLocalization();
            RefreshLanguageMenuChecks();
            TrySaveUserSettings();
            AppendLog(string.Format(CultureInfo.InvariantCulture, T("log.language.changed", "Language switched: {0}"), _localization.GetLanguageDisplayName(code)));
        }

        private void ReloadLanguagesMenuClick(object sender, EventArgs e)
        {
            string error;
            if (!_localization.Reload(out error) && !string.IsNullOrWhiteSpace(error))
            {
                MessageBox.Show(
                    this,
                    string.Format(CultureInfo.InvariantCulture, T("dialog.languageReloadFailed.message", "Failed to reload language file:{0}{1}"), Environment.NewLine, error),
                    T("dialog.languageReloadFailed.title", "Language"),
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            RebuildLanguageMenuItems();
            ApplyLocalization();
            RefreshLanguageMenuChecks();
            TrySaveUserSettings();
            AppendLog(T("log.language.reloaded", "Language file reloaded."));
        }

        private void OpenLanguageFileMenuClick(object sender, EventArgs e)
        {
            try
            {
                _localization.OpenLanguageFile();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    this,
                    string.Format(CultureInfo.InvariantCulture, T("dialog.languageOpenFailed.message", "Failed to open language file:{0}{1}"), Environment.NewLine, ex.Message),
                    T("dialog.languageOpenFailed.title", "Language"),
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
            }
        }

        private void EncodeModeChanged(object sender, EventArgs e)
        {
            var etcMode = _encodeModeComboBox.SelectedIndex == 0;
            _etc1sQualityNumeric.Enabled = etcMode;
            _uastcRdoNumeric.Enabled = !etcMode;
        }

        private void BrowseToktxExecutable(object sender, EventArgs e)
        {
            using (var dialog = new OpenFileDialog())
            {
                dialog.Filter = T("dialog.fileFilter.exe", "Executable (*.exe)|*.exe|All files (*.*)|*.*");
                dialog.Title = T("dialog.selectToktx.title", "Select toktx executable");
                if (dialog.ShowDialog(this) == DialogResult.OK)
                {
                    _toktxPathTextBox.Text = dialog.FileName;
                }
            }
        }

        private void BrowseSourceFolder(object sender, EventArgs e)
        {
            using (var dialog = new FolderBrowserDialog())
            {
                dialog.Description = T("dialog.selectSource.description", "Select Unity Assets folder");
                dialog.ShowNewFolderButton = false;
                if (dialog.ShowDialog(this) == DialogResult.OK)
                {
                    _sourceDirTextBox.Text = dialog.SelectedPath;
                    if (string.IsNullOrWhiteSpace(_outputDirTextBox.Text))
                    {
                        _outputDirTextBox.Text = Path.Combine(dialog.SelectedPath, "KTX2Output");
                    }
                }
            }
        }

        private void BrowseOutputFolder(object sender, EventArgs e)
        {
            using (var dialog = new FolderBrowserDialog())
            {
                dialog.Description = T("dialog.selectOutput.description", "Select output folder");
                dialog.ShowNewFolderButton = true;
                if (dialog.ShowDialog(this) == DialogResult.OK)
                {
                    _outputDirTextBox.Text = dialog.SelectedPath;
                }
            }
        }

        private async void StartButtonClick(object sender, EventArgs e)
        {
            CompressionOptions options;
            if (!TryBuildOptions(out options))
            {
                return;
            }

            TrySaveUserSettings();

            List<string> inputFiles;
            try
            {
                inputFiles = EnumerateInputFiles(options.SourceDirectory);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    this,
                    string.Format(CultureInfo.InvariantCulture, T("dialog.scanFailed.message", "Failed to scan source folder: {0}"), ex.Message),
                    T("dialog.scanFailed.title", "Scan failed"),
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
                return;
            }

            if (inputFiles.Count == 0)
            {
                MessageBox.Show(
                    this,
                    T("dialog.noFiles.message", "No supported image files were found."),
                    T("dialog.noFiles.title", "Nothing to compress"),
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
                return;
            }

            SetUiBusy(true);
            _logTextBox.Clear();
            _progressBar.Minimum = 0;
            _progressBar.Maximum = inputFiles.Count;
            _progressBar.Value = 0;
            _statusLabel.Text = string.Format(CultureInfo.InvariantCulture, T("status.queued", "Queued {0} files"), inputFiles.Count);
            AppendLog(string.Format(
                CultureInfo.InvariantCulture,
                T("log.batchStarted", "Batch started with {0} files, mode={1}, parallel={2}, retry={3}."),
                inputFiles.Count,
                options.Mode,
                options.MaxParallelism,
                options.RetryCount));

            _closeAfterCancel = false;
            _cts = new CancellationTokenSource();
            var progress = new Progress<CompressionUpdate>(HandleCompressionProgress);

            try
            {
                var summary = await Task.Run(() => CompressFiles(inputFiles, options, progress, _cts.Token));

                if (options.WriteManifest)
                {
                    var manifestPath = WriteManifestFile(options.OutputDirectory, summary.ManifestEntries);
                    AppendLog(string.Format(CultureInfo.InvariantCulture, T("log.manifestWritten", "Manifest written: {0}"), manifestPath));
                }

                if (options.WriteFailureList && summary.FailedEntries.Count > 0)
                {
                    var failedListPath = WriteFailureListFile(options.OutputDirectory, summary.FailedEntries);
                    AppendLog(string.Format(CultureInfo.InvariantCulture, T("log.failedListWritten", "Failed list written: {0}"), failedListPath));
                }

                var doneMessage = string.Format(
                    CultureInfo.InvariantCulture,
                    T("log.completed", "Completed in {0:mm\\:ss}. OK={1}, Failed={2}, Skipped={3}"),
                    summary.Duration,
                    summary.SuccessCount,
                    summary.FailedCount,
                    summary.SkippedCount);
                AppendLog(doneMessage);
                _statusLabel.Text = doneMessage;
            }
            catch (OperationCanceledException)
            {
                AppendLog(T("log.canceled", "Compression canceled by user."));
                _statusLabel.Text = T("status.canceled", "Canceled");
            }
            catch (Exception ex)
            {
                AppendLog(string.Format(CultureInfo.InvariantCulture, T("log.fatal", "Fatal error: {0}"), ex.Message));
                MessageBox.Show(
                    this,
                    string.Format(CultureInfo.InvariantCulture, T("dialog.fatal.message", "Compression failed: {0}"), ex.Message),
                    T("dialog.fatal.title", "Error"),
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
            finally
            {
                if (_cts != null)
                {
                    _cts.Dispose();
                    _cts = null;
                }

                SetUiBusy(false);

                if (_closeAfterCancel)
                {
                    _closeAfterCancel = false;
                    Close();
                }
            }
        }

        private void CancelButtonClick(object sender, EventArgs e)
        {
            if (_cts != null)
            {
                _cts.Cancel();
            }
        }

        private void HandleCompressionProgress(CompressionUpdate update)
        {
            if (update.Total > 0)
            {
                _progressBar.Maximum = update.Total;
            }

            var progressValue = Math.Max(0, Math.Min(update.Completed, _progressBar.Maximum));
            _progressBar.Value = progressValue;

            _statusLabel.Text = string.Format(
                CultureInfo.InvariantCulture,
                T("status.processed", "Processed {0}/{1} | OK {2} | Failed {3} | Skipped {4}"),
                update.Completed,
                update.Total,
                update.SuccessCount,
                update.FailedCount,
                update.SkippedCount);

            if (!string.IsNullOrWhiteSpace(update.Message))
            {
                AppendLog(update.Message);
            }
        }

        private void SetUiBusy(bool busy)
        {
            _pathPanel.Enabled = !busy;
            _optionsGroupBox.Enabled = !busy;
            _startButton.Enabled = !busy;
            _cancelButton.Enabled = busy;
        }

        private void LoadUserSettings()
        {
            try
            {
                var settings = ReadUserSettings();
                if (settings == null)
                {
                    return;
                }

                if (!string.IsNullOrWhiteSpace(settings.ToktxExecutablePath))
                {
                    _toktxPathTextBox.Text = settings.ToktxExecutablePath;
                }

                if (!string.IsNullOrWhiteSpace(settings.SourceDirectory))
                {
                    _sourceDirTextBox.Text = settings.SourceDirectory;
                }

                if (!string.IsNullOrWhiteSpace(settings.OutputDirectory))
                {
                    _outputDirTextBox.Text = settings.OutputDirectory;
                }

                _encodeModeComboBox.SelectedIndex = settings.EncodeModeIndex == 1 ? 1 : 0;
                _etc1sQualityNumeric.Value = ClampNumericValue(_etc1sQualityNumeric, settings.Etc1sQualityLevel);
                _uastcRdoNumeric.Value = ClampNumericValue(_uastcRdoNumeric, settings.UastcRdoLevel);
                _parallelismNumeric.Value = ClampNumericValue(_parallelismNumeric, settings.MaxParallelism);
                _retryCountNumeric.Value = ClampNumericValue(_retryCountNumeric, settings.RetryCount);
                _genMipmapsCheckBox.Checked = settings.GenerateMipmaps;
                _forceRebuildCheckBox.Checked = settings.ForceRebuild;
                _writeManifestCheckBox.Checked = settings.WriteManifest;
                _writeFailureListCheckBox.Checked = settings.WriteFailureList;

                if (!string.IsNullOrWhiteSpace(settings.LanguageCode))
                {
                    _localization.SetLanguage(settings.LanguageCode);
                }

                RebuildLanguageMenuItems();
                RefreshLanguageMenuChecks();
                ApplyLocalization();
                EncodeModeChanged(this, EventArgs.Empty);
            }
            catch
            {
                // Ignore local settings parse errors and keep defaults.
            }
        }

        private void TrySaveUserSettings()
        {
            try
            {
                SaveUserSettings(new UserSettings
                {
                    ToktxExecutablePath = (_toktxPathTextBox.Text ?? string.Empty).Trim(),
                    SourceDirectory = (_sourceDirTextBox.Text ?? string.Empty).Trim(),
                    OutputDirectory = (_outputDirTextBox.Text ?? string.Empty).Trim(),
                    EncodeModeIndex = _encodeModeComboBox.SelectedIndex,
                    Etc1sQualityLevel = Decimal.ToInt32(_etc1sQualityNumeric.Value),
                    UastcRdoLevel = _uastcRdoNumeric.Value,
                    GenerateMipmaps = _genMipmapsCheckBox.Checked,
                    ForceRebuild = _forceRebuildCheckBox.Checked,
                    WriteManifest = _writeManifestCheckBox.Checked,
                    MaxParallelism = Decimal.ToInt32(_parallelismNumeric.Value),
                    RetryCount = Decimal.ToInt32(_retryCountNumeric.Value),
                    WriteFailureList = _writeFailureListCheckBox.Checked,
                    LanguageCode = _localization != null ? _localization.CurrentLanguageCode : "zh-CN"
                });
            }
            catch
            {
                // Keep compression flow running even if settings cannot be written.
            }
        }

        private static UserSettings ReadUserSettings()
        {
            if (!File.Exists(SettingsFilePath))
            {
                return null;
            }

            using (var stream = File.OpenRead(SettingsFilePath))
            {
                var serializer = new DataContractJsonSerializer(typeof(UserSettings));
                return serializer.ReadObject(stream) as UserSettings;
            }
        }

        private static void SaveUserSettings(UserSettings settings)
        {
            var parent = Path.GetDirectoryName(SettingsFilePath);
            if (string.IsNullOrWhiteSpace(parent))
            {
                return;
            }

            Directory.CreateDirectory(parent);
            using (var stream = new FileStream(SettingsFilePath, FileMode.Create, FileAccess.Write, FileShare.None))
            {
                var serializer = new DataContractJsonSerializer(typeof(UserSettings));
                serializer.WriteObject(stream, settings);
            }
        }

        private static decimal ClampNumericValue(NumericUpDown control, decimal value)
        {
            if (value < control.Minimum)
            {
                return control.Minimum;
            }

            if (value > control.Maximum)
            {
                return control.Maximum;
            }

            return value;
        }

        private void OnFormClosing(object sender, FormClosingEventArgs e)
        {
            TrySaveUserSettings();

            if (_cts == null)
            {
                return;
            }

            _closeAfterCancel = true;
            _cts.Cancel();
            e.Cancel = true;
            _statusLabel.Text = T("status.cancelRequested", "Cancel requested, waiting for workers...");
        }

        private bool TryBuildOptions(out CompressionOptions options)
        {
            options = null;

            var toktxPath = (_toktxPathTextBox.Text ?? string.Empty).Trim();
            var sourceDir = (_sourceDirTextBox.Text ?? string.Empty).Trim();
            var outputDir = (_outputDirTextBox.Text ?? string.Empty).Trim();

            if (!File.Exists(toktxPath))
            {
                MessageBox.Show(
                    this,
                    T("dialog.invalidToktx.message", "Please select a valid toktx.exe file."),
                    T("dialog.invalidToktx.title", "Invalid toktx path"),
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return false;
            }

            if (!Directory.Exists(sourceDir))
            {
                MessageBox.Show(
                    this,
                    T("dialog.invalidSource.message", "Please select a valid source folder."),
                    T("dialog.invalidSource.title", "Invalid source path"),
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return false;
            }

            if (string.IsNullOrWhiteSpace(outputDir))
            {
                outputDir = Path.Combine(sourceDir, "KTX2Output");
                _outputDirTextBox.Text = outputDir;
            }

            try
            {
                Directory.CreateDirectory(outputDir);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    this,
                    string.Format(CultureInfo.InvariantCulture, T("dialog.invalidOutput.message", "Failed to create output folder: {0}"), ex.Message),
                    T("dialog.invalidOutput.title", "Invalid output path"),
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return false;
            }

            options = new CompressionOptions
            {
                ToktxExecutablePath = Path.GetFullPath(toktxPath),
                SourceDirectory = Path.GetFullPath(sourceDir),
                OutputDirectory = Path.GetFullPath(outputDir),
                Mode = _encodeModeComboBox.SelectedIndex == 0 ? EncodeMode.Etc1s : EncodeMode.Uastc,
                Etc1sQualityLevel = Decimal.ToInt32(_etc1sQualityNumeric.Value),
                UastcRdoLevel = _uastcRdoNumeric.Value,
                GenerateMipmaps = _genMipmapsCheckBox.Checked,
                ForceRebuild = _forceRebuildCheckBox.Checked,
                WriteManifest = _writeManifestCheckBox.Checked,
                MaxParallelism = Decimal.ToInt32(_parallelismNumeric.Value),
                RetryCount = Decimal.ToInt32(_retryCountNumeric.Value),
                WriteFailureList = _writeFailureListCheckBox.Checked
            };

            return true;
        }

        internal static List<string> EnumerateInputFiles(string sourceDirectory)
        {
            var files = new List<string>();
            foreach (var file in Directory.EnumerateFiles(sourceDirectory, "*.*", SearchOption.AllDirectories))
            {
                if (!SupportedExtensions.Contains(Path.GetExtension(file)))
                {
                    continue;
                }

                files.Add(file);
            }

            return files;
        }

        internal static CompressionSummary CompressFiles(
            List<string> inputFiles,
            CompressionOptions options,
            IProgress<CompressionUpdate> progress,
            CancellationToken token)
        {
            var manifestEntries = new ConcurrentBag<ManifestEntry>();
            var failedEntries = new ConcurrentBag<FailedCompressionEntry>();
            var startedAt = DateTime.UtcNow;

            var completed = 0;
            var success = 0;
            var failed = 0;
            var skipped = 0;

            var parallelOptions = new ParallelOptions
            {
                CancellationToken = token,
                MaxDegreeOfParallelism = Math.Max(1, options.MaxParallelism)
            };

            Parallel.ForEach(inputFiles, parallelOptions, inputFile =>
            {
                var result = CompressSingleFile(inputFile, options, token);
                if (result.ManifestEntry != null)
                {
                    manifestEntries.Add(result.ManifestEntry);
                }

                if (result.FailedEntry != null)
                {
                    failedEntries.Add(result.FailedEntry);
                }

                switch (result.Status)
                {
                    case FileCompressionStatus.Success:
                        Interlocked.Increment(ref success);
                        break;
                    case FileCompressionStatus.Skipped:
                        Interlocked.Increment(ref skipped);
                        break;
                    default:
                        Interlocked.Increment(ref failed);
                        break;
                }

                var currentCompleted = Interlocked.Increment(ref completed);
                progress.Report(new CompressionUpdate
                {
                    Completed = currentCompleted,
                    Total = inputFiles.Count,
                    SuccessCount = Volatile.Read(ref success),
                    FailedCount = Volatile.Read(ref failed),
                    SkippedCount = Volatile.Read(ref skipped),
                    Message = result.Message
                });
            });

            return new CompressionSummary
            {
                Total = inputFiles.Count,
                SuccessCount = success,
                FailedCount = failed,
                SkippedCount = skipped,
                Duration = DateTime.UtcNow - startedAt,
                ManifestEntries = manifestEntries
                    .OrderBy(entry => entry.InputRelativePath, StringComparer.OrdinalIgnoreCase)
                    .ToList(),
                FailedEntries = failedEntries
                    .OrderBy(entry => entry.InputRelativePath, StringComparer.OrdinalIgnoreCase)
                    .ToList()
            };
        }

        private static FileCompressionResult CompressSingleFile(string inputFile, CompressionOptions options, CancellationToken token)
        {
            token.ThrowIfCancellationRequested();

            var inputRelativePath = MakeRelativePath(options.SourceDirectory, inputFile);
            var outputRelativePath = Path.ChangeExtension(inputRelativePath, ".ktx2");
            var outputFile = Path.Combine(options.OutputDirectory, outputRelativePath);

            try
            {
                var outputFolder = Path.GetDirectoryName(outputFile);
                if (!string.IsNullOrEmpty(outputFolder))
                {
                    Directory.CreateDirectory(outputFolder);
                }

                if (!options.ForceRebuild && File.Exists(outputFile))
                {
                    var inputTime = File.GetLastWriteTimeUtc(inputFile);
                    var outputTime = File.GetLastWriteTimeUtc(outputFile);
                    if (outputTime >= inputTime)
                    {
                        return new FileCompressionResult
                        {
                            Status = FileCompressionStatus.Skipped,
                            ManifestEntry = CreateManifestEntry(inputRelativePath, outputRelativePath),
                            Message = "[SKIP] " + inputRelativePath
                        };
                    }
                }

                var arguments = BuildToktxArguments(options, outputFile, inputFile);
                var maxAttempts = Math.Max(0, options.RetryCount) + 1;
                ProcessRunResult lastResult = null;

                for (var attempt = 1; attempt <= maxAttempts; attempt++)
                {
                    var processResult = RunProcess(options.ToktxExecutablePath, arguments, token);
                    if (processResult.ExitCode == 0)
                    {
                        return new FileCompressionResult
                        {
                            Status = FileCompressionStatus.Success,
                            ManifestEntry = CreateManifestEntry(inputRelativePath, outputRelativePath),
                            Message = attempt > 1
                                ? string.Format(CultureInfo.InvariantCulture, "[OK]   {0} (retry {1}/{2})", inputRelativePath, attempt - 1, options.RetryCount)
                                : "[OK]   " + inputRelativePath
                        };
                    }

                    lastResult = processResult;
                    if (attempt < maxAttempts)
                    {
                        if (token.WaitHandle.WaitOne(120))
                        {
                            token.ThrowIfCancellationRequested();
                        }
                    }
                }

                var finalExitCode = lastResult == null ? -1 : lastResult.ExitCode;
                var errorMessage = string.Format(CultureInfo.InvariantCulture, "[FAIL] {0} (exit {1}, attempts {2})", inputRelativePath, finalExitCode, maxAttempts);
                if (lastResult != null && !string.IsNullOrWhiteSpace(lastResult.Output))
                {
                    errorMessage = errorMessage + Environment.NewLine + ClipText(lastResult.Output, 1400);
                }

                return new FileCompressionResult
                {
                    Status = FileCompressionStatus.Failed,
                    FailedEntry = CreateFailedEntry(inputRelativePath, outputRelativePath, errorMessage),
                    Message = errorMessage
                };
            }
            catch (OperationCanceledException)
            {
                throw;
            }
            catch (Exception ex)
            {
                return new FileCompressionResult
                {
                    Status = FileCompressionStatus.Failed,
                    FailedEntry = CreateFailedEntry(inputRelativePath, outputRelativePath, "Exception: " + ex.Message),
                    Message = string.Format(CultureInfo.InvariantCulture, "[FAIL] {0} ({1})", inputRelativePath, ex.Message)
                };
            }
        }

        private static ManifestEntry CreateManifestEntry(string inputRelativePath, string outputRelativePath)
        {
            return new ManifestEntry
            {
                InputRelativePath = NormalizePathForManifest(inputRelativePath),
                OutputRelativePath = NormalizePathForManifest(outputRelativePath)
            };
        }

        private static FailedCompressionEntry CreateFailedEntry(string inputRelativePath, string outputRelativePath, string errorMessage)
        {
            return new FailedCompressionEntry
            {
                InputRelativePath = NormalizePathForManifest(inputRelativePath),
                OutputRelativePath = NormalizePathForManifest(outputRelativePath),
                ErrorMessage = errorMessage ?? string.Empty
            };
        }

        private static string BuildToktxArguments(CompressionOptions options, string outputFile, string inputFile)
        {
            var builder = new StringBuilder();
            builder.Append("--t2 ");

            if (options.GenerateMipmaps)
            {
                builder.Append("--genmipmap ");
            }

            builder.Append("--encode ");
            builder.Append(options.Mode == EncodeMode.Etc1s ? "etc1s " : "uastc ");

            if (options.Mode == EncodeMode.Etc1s)
            {
                builder.Append("--qlevel ");
                builder.Append(options.Etc1sQualityLevel.ToString(CultureInfo.InvariantCulture));
                builder.Append(' ');
            }
            else
            {
                builder.Append("--uastc_rdo_l ");
                builder.Append(options.UastcRdoLevel.ToString(CultureInfo.InvariantCulture));
                builder.Append(' ');
            }

            builder.Append(QuoteArg(outputFile));
            builder.Append(' ');
            builder.Append(QuoteArg(inputFile));
            return builder.ToString();
        }

        private static ProcessRunResult RunProcess(string fileName, string arguments, CancellationToken token)
        {
            using (var process = new Process())
            {
                var outputBuilder = new StringBuilder();
                var outputLock = new object();

                process.StartInfo = new ProcessStartInfo
                {
                    FileName = fileName,
                    Arguments = arguments,
                    UseShellExecute = false,
                    CreateNoWindow = true,
                    RedirectStandardError = true,
                    RedirectStandardOutput = true,
                    WorkingDirectory = Path.GetDirectoryName(fileName) ?? string.Empty
                };

                process.OutputDataReceived += (sender, eventArgs) =>
                {
                    if (eventArgs.Data == null)
                    {
                        return;
                    }

                    lock (outputLock)
                    {
                        outputBuilder.AppendLine(eventArgs.Data);
                    }
                };

                process.ErrorDataReceived += (sender, eventArgs) =>
                {
                    if (eventArgs.Data == null)
                    {
                        return;
                    }

                    lock (outputLock)
                    {
                        outputBuilder.AppendLine(eventArgs.Data);
                    }
                };

                process.Start();
                process.BeginOutputReadLine();
                process.BeginErrorReadLine();

                while (!process.WaitForExit(150))
                {
                    if (!token.IsCancellationRequested)
                    {
                        continue;
                    }

                    TryKillProcess(process);
                    token.ThrowIfCancellationRequested();
                }

                process.WaitForExit();
                token.ThrowIfCancellationRequested();

                lock (outputLock)
                {
                    return new ProcessRunResult
                    {
                        ExitCode = process.ExitCode,
                        Output = outputBuilder.ToString().Trim()
                    };
                }
            }
        }

        private static void TryKillProcess(Process process)
        {
            try
            {
                if (!process.HasExited)
                {
                    process.Kill();
                }
            }
            catch
            {
                // Ignore cleanup failures when canceling.
            }
        }

        internal static string WriteManifestFile(string outputDirectory, List<ManifestEntry> entries)
        {
            var manifestPath = Path.Combine(outputDirectory, "ktx2_manifest.json");
            var sb = new StringBuilder();
            sb.AppendLine("{");
            sb.Append("  \"generatedAtUtc\": \"");
            sb.Append(DateTime.UtcNow.ToString("o", CultureInfo.InvariantCulture));
            sb.AppendLine("\",");
            sb.Append("  \"count\": ");
            sb.Append(entries.Count.ToString(CultureInfo.InvariantCulture));
            sb.AppendLine(",");
            sb.AppendLine("  \"entries\": [");

            for (var i = 0; i < entries.Count; i++)
            {
                var entry = entries[i];
                sb.Append("    { \"input\": \"");
                sb.Append(EscapeJson(entry.InputRelativePath));
                sb.Append("\", \"output\": \"");
                sb.Append(EscapeJson(entry.OutputRelativePath));
                sb.Append("\" }");
                if (i < entries.Count - 1)
                {
                    sb.Append(',');
                }

                sb.AppendLine();
            }

            sb.AppendLine("  ]");
            sb.AppendLine("}");

            File.WriteAllText(manifestPath, sb.ToString(), new UTF8Encoding(false));
            return manifestPath;
        }

        internal static string WriteFailureListFile(string outputDirectory, List<FailedCompressionEntry> entries)
        {
            var failedPath = Path.Combine(outputDirectory, "ktx2_failed_list.json");
            var sb = new StringBuilder();
            sb.AppendLine("{");
            sb.Append("  \"generatedAtUtc\": \"");
            sb.Append(DateTime.UtcNow.ToString("o", CultureInfo.InvariantCulture));
            sb.AppendLine("\",");
            sb.Append("  \"count\": ");
            sb.Append(entries.Count.ToString(CultureInfo.InvariantCulture));
            sb.AppendLine(",");
            sb.AppendLine("  \"entries\": [");

            for (var i = 0; i < entries.Count; i++)
            {
                var entry = entries[i];
                sb.Append("    { \"input\": \"");
                sb.Append(EscapeJson(entry.InputRelativePath));
                sb.Append("\", \"output\": \"");
                sb.Append(EscapeJson(entry.OutputRelativePath));
                sb.Append("\", \"error\": \"");
                sb.Append(EscapeJson(entry.ErrorMessage));
                sb.Append("\" }");
                if (i < entries.Count - 1)
                {
                    sb.Append(',');
                }

                sb.AppendLine();
            }

            sb.AppendLine("  ]");
            sb.AppendLine("}");

            File.WriteAllText(failedPath, sb.ToString(), new UTF8Encoding(false));
            return failedPath;
        }

        private static string EscapeJson(string text)
        {
            if (string.IsNullOrEmpty(text))
            {
                return string.Empty;
            }

            var sb = new StringBuilder(text.Length + 16);
            foreach (var ch in text)
            {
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

            return sb.ToString();
        }

        private static string ClipText(string text, int maxChars)
        {
            if (string.IsNullOrEmpty(text) || text.Length <= maxChars)
            {
                return text;
            }

            return text.Substring(0, maxChars) + Environment.NewLine + "... (trimmed)";
        }

        private static string QuoteArg(string text)
        {
            return '"' + text.Replace("\"", "\\\"") + '"';
        }

        private static string MakeRelativePath(string baseDirectory, string fullPath)
        {
            var baseUri = new Uri(AppendDirectorySeparator(baseDirectory));
            var fullUri = new Uri(fullPath);
            var relative = baseUri.MakeRelativeUri(fullUri);
            return Uri.UnescapeDataString(relative.ToString()).Replace('/', Path.DirectorySeparatorChar);
        }

        private static string AppendDirectorySeparator(string path)
        {
            if (path.EndsWith(Path.DirectorySeparatorChar.ToString(), StringComparison.Ordinal))
            {
                return path;
            }

            return path + Path.DirectorySeparatorChar;
        }

        private static string NormalizePathForManifest(string path)
        {
            return (path ?? string.Empty).Replace('\\', '/');
        }

        private void AppendLog(string message)
        {
            if (string.IsNullOrWhiteSpace(message))
            {
                return;
            }

            _logTextBox.AppendText("[");
            _logTextBox.AppendText(DateTime.Now.ToString("HH:mm:ss", CultureInfo.InvariantCulture));
            _logTextBox.AppendText("] ");
            _logTextBox.AppendText(message);
            _logTextBox.AppendText(Environment.NewLine);
            _logTextBox.SelectionStart = _logTextBox.TextLength;
            _logTextBox.ScrollToCaret();
        }
    }
}
