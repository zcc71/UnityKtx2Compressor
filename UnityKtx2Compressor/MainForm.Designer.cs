namespace UnityKtx2Compressor
{
    partial class MainForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null)
            {
                components.Dispose();
            }

            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.rootLayout = new System.Windows.Forms.TableLayoutPanel();
            this._pathPanel = new System.Windows.Forms.TableLayoutPanel();
            this.toktxLabel = new System.Windows.Forms.Label();
            this._toktxPathTextBox = new System.Windows.Forms.TextBox();
            this.browseToktxButton = new System.Windows.Forms.Button();
            this.sourceLabel = new System.Windows.Forms.Label();
            this._sourceDirTextBox = new System.Windows.Forms.TextBox();
            this.browseSourceButton = new System.Windows.Forms.Button();
            this.outputLabel = new System.Windows.Forms.Label();
            this._outputDirTextBox = new System.Windows.Forms.TextBox();
            this.browseOutputButton = new System.Windows.Forms.Button();
            this._optionsGroupBox = new System.Windows.Forms.GroupBox();
            this.optionsGrid = new System.Windows.Forms.TableLayoutPanel();
            this.modeLabel = new System.Windows.Forms.Label();
            this._encodeModeComboBox = new System.Windows.Forms.ComboBox();
            this.etc1sQualityLabel = new System.Windows.Forms.Label();
            this._etc1sQualityNumeric = new System.Windows.Forms.NumericUpDown();
            this.uastcRdoLabel = new System.Windows.Forms.Label();
            this._uastcRdoNumeric = new System.Windows.Forms.NumericUpDown();
            this.uastcRangeHintLabel = new System.Windows.Forms.Label();
            this.etc1sRangeHintLabel = new System.Windows.Forms.Label();
            this.parallelismLabel = new System.Windows.Forms.Label();
            this._parallelismNumeric = new System.Windows.Forms.NumericUpDown();
            this.retryCountLabel = new System.Windows.Forms.Label();
            this._retryCountNumeric = new System.Windows.Forms.NumericUpDown();
            this.checkBoxRow = new System.Windows.Forms.FlowLayoutPanel();
            this._genMipmapsCheckBox = new System.Windows.Forms.CheckBox();
            this._forceRebuildCheckBox = new System.Windows.Forms.CheckBox();
            this._writeManifestCheckBox = new System.Windows.Forms.CheckBox();
            this._writeFailureListCheckBox = new System.Windows.Forms.CheckBox();
            this.actionPanel = new System.Windows.Forms.FlowLayoutPanel();
            this._startButton = new System.Windows.Forms.Button();
            this._cancelButton = new System.Windows.Forms.Button();
            this.progressPanel = new System.Windows.Forms.TableLayoutPanel();
            this._progressBar = new System.Windows.Forms.ProgressBar();
            this._statusLabel = new System.Windows.Forms.Label();
            this._logTextBox = new System.Windows.Forms.RichTextBox();
            this._menuStrip = new System.Windows.Forms.MenuStrip();
            this._languageMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this._languageSelectMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this._languageMenuSeparator = new System.Windows.Forms.ToolStripSeparator();
            this._reloadLanguagesMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this._openLanguageFileMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.rootLayout.SuspendLayout();
            this._pathPanel.SuspendLayout();
            this._optionsGroupBox.SuspendLayout();
            this.optionsGrid.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this._etc1sQualityNumeric)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this._uastcRdoNumeric)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this._parallelismNumeric)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this._retryCountNumeric)).BeginInit();
            this.checkBoxRow.SuspendLayout();
            this.actionPanel.SuspendLayout();
            this.progressPanel.SuspendLayout();
            this._menuStrip.SuspendLayout();
            this.SuspendLayout();
            // 
            // rootLayout
            // 
            this.rootLayout.ColumnCount = 1;
            this.rootLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.rootLayout.Controls.Add(this._pathPanel, 0, 0);
            this.rootLayout.Controls.Add(this._optionsGroupBox, 0, 1);
            this.rootLayout.Controls.Add(this.actionPanel, 0, 2);
            this.rootLayout.Controls.Add(this.progressPanel, 0, 3);
            this.rootLayout.Controls.Add(this._logTextBox, 0, 4);
            this.rootLayout.Dock = System.Windows.Forms.DockStyle.Fill;
            this.rootLayout.Location = new System.Drawing.Point(0, 25);
            this.rootLayout.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.rootLayout.Name = "rootLayout";
            this.rootLayout.RowCount = 5;
            this.rootLayout.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.rootLayout.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.rootLayout.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.rootLayout.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.rootLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.rootLayout.Size = new System.Drawing.Size(861, 504);
            this.rootLayout.TabIndex = 0;
            // 
            // _pathPanel
            // 
            this._pathPanel.AutoSize = true;
            this._pathPanel.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this._pathPanel.ColumnCount = 3;
            this._pathPanel.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 129F));
            this._pathPanel.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this._pathPanel.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 82F));
            this._pathPanel.Controls.Add(this.toktxLabel, 0, 0);
            this._pathPanel.Controls.Add(this._toktxPathTextBox, 1, 0);
            this._pathPanel.Controls.Add(this.browseToktxButton, 2, 0);
            this._pathPanel.Controls.Add(this.sourceLabel, 0, 1);
            this._pathPanel.Controls.Add(this._sourceDirTextBox, 1, 1);
            this._pathPanel.Controls.Add(this.browseSourceButton, 2, 1);
            this._pathPanel.Controls.Add(this.outputLabel, 0, 2);
            this._pathPanel.Controls.Add(this._outputDirTextBox, 1, 2);
            this._pathPanel.Controls.Add(this.browseOutputButton, 2, 2);
            this._pathPanel.Dock = System.Windows.Forms.DockStyle.Top;
            this._pathPanel.Location = new System.Drawing.Point(9, 8);
            this._pathPanel.Margin = new System.Windows.Forms.Padding(9, 8, 9, 0);
            this._pathPanel.Name = "_pathPanel";
            this._pathPanel.RowCount = 3;
            this._pathPanel.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 27F));
            this._pathPanel.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 27F));
            this._pathPanel.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 27F));
            this._pathPanel.Size = new System.Drawing.Size(843, 81);
            this._pathPanel.TabIndex = 0;
            // 
            // toktxLabel
            // 
            this.toktxLabel.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.toktxLabel.AutoSize = true;
            this.toktxLabel.Location = new System.Drawing.Point(0, 7);
            this.toktxLabel.Margin = new System.Windows.Forms.Padding(0);
            this.toktxLabel.Name = "toktxLabel";
            this.toktxLabel.Size = new System.Drawing.Size(59, 12);
            this.toktxLabel.TabIndex = 0;
            this.toktxLabel.Tag = "loc:label.toktx";
            this.toktxLabel.Text = "toktx.exe";
            // 
            // _toktxPathTextBox
            // 
            this._toktxPathTextBox.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this._toktxPathTextBox.Location = new System.Drawing.Point(132, 3);
            this._toktxPathTextBox.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this._toktxPathTextBox.Name = "_toktxPathTextBox";
            this._toktxPathTextBox.Size = new System.Drawing.Size(626, 21);
            this._toktxPathTextBox.TabIndex = 1;
            // 
            // browseToktxButton
            // 
            this.browseToktxButton.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.browseToktxButton.Location = new System.Drawing.Point(764, 3);
            this.browseToktxButton.Margin = new System.Windows.Forms.Padding(3, 2, 0, 2);
            this.browseToktxButton.Name = "browseToktxButton";
            this.browseToktxButton.Size = new System.Drawing.Size(79, 21);
            this.browseToktxButton.TabIndex = 2;
            this.browseToktxButton.Tag = "loc:button.browse";
            this.browseToktxButton.Text = "Browse";
            this.browseToktxButton.UseVisualStyleBackColor = true;
            this.browseToktxButton.Click += new System.EventHandler(this.BrowseToktxExecutable);
            // 
            // sourceLabel
            // 
            this.sourceLabel.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.sourceLabel.AutoSize = true;
            this.sourceLabel.Location = new System.Drawing.Point(0, 34);
            this.sourceLabel.Margin = new System.Windows.Forms.Padding(0);
            this.sourceLabel.Name = "sourceLabel";
            this.sourceLabel.Size = new System.Drawing.Size(119, 12);
            this.sourceLabel.TabIndex = 3;
            this.sourceLabel.Tag = "loc:label.source";
            this.sourceLabel.Text = "Unity Assets folder";
            // 
            // _sourceDirTextBox
            // 
            this._sourceDirTextBox.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this._sourceDirTextBox.Location = new System.Drawing.Point(132, 30);
            this._sourceDirTextBox.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this._sourceDirTextBox.Name = "_sourceDirTextBox";
            this._sourceDirTextBox.Size = new System.Drawing.Size(626, 21);
            this._sourceDirTextBox.TabIndex = 4;
            // 
            // browseSourceButton
            // 
            this.browseSourceButton.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.browseSourceButton.Location = new System.Drawing.Point(764, 30);
            this.browseSourceButton.Margin = new System.Windows.Forms.Padding(3, 2, 0, 2);
            this.browseSourceButton.Name = "browseSourceButton";
            this.browseSourceButton.Size = new System.Drawing.Size(79, 21);
            this.browseSourceButton.TabIndex = 5;
            this.browseSourceButton.Tag = "loc:button.browse";
            this.browseSourceButton.Text = "Browse";
            this.browseSourceButton.UseVisualStyleBackColor = true;
            this.browseSourceButton.Click += new System.EventHandler(this.BrowseSourceFolder);
            // 
            // outputLabel
            // 
            this.outputLabel.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.outputLabel.AutoSize = true;
            this.outputLabel.Location = new System.Drawing.Point(0, 61);
            this.outputLabel.Margin = new System.Windows.Forms.Padding(0);
            this.outputLabel.Name = "outputLabel";
            this.outputLabel.Size = new System.Drawing.Size(83, 12);
            this.outputLabel.TabIndex = 6;
            this.outputLabel.Tag = "loc:label.output";
            this.outputLabel.Text = "Output folder";
            // 
            // _outputDirTextBox
            // 
            this._outputDirTextBox.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this._outputDirTextBox.Location = new System.Drawing.Point(132, 57);
            this._outputDirTextBox.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this._outputDirTextBox.Name = "_outputDirTextBox";
            this._outputDirTextBox.Size = new System.Drawing.Size(626, 21);
            this._outputDirTextBox.TabIndex = 7;
            // 
            // browseOutputButton
            // 
            this.browseOutputButton.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.browseOutputButton.Location = new System.Drawing.Point(764, 57);
            this.browseOutputButton.Margin = new System.Windows.Forms.Padding(3, 2, 0, 2);
            this.browseOutputButton.Name = "browseOutputButton";
            this.browseOutputButton.Size = new System.Drawing.Size(79, 21);
            this.browseOutputButton.TabIndex = 8;
            this.browseOutputButton.Tag = "loc:button.browse";
            this.browseOutputButton.Text = "Browse";
            this.browseOutputButton.UseVisualStyleBackColor = true;
            this.browseOutputButton.Click += new System.EventHandler(this.BrowseOutputFolder);
            // 
            // _optionsGroupBox
            // 
            this._optionsGroupBox.AutoSize = true;
            this._optionsGroupBox.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this._optionsGroupBox.Controls.Add(this.optionsGrid);
            this._optionsGroupBox.Dock = System.Windows.Forms.DockStyle.Top;
            this._optionsGroupBox.Location = new System.Drawing.Point(9, 95);
            this._optionsGroupBox.Margin = new System.Windows.Forms.Padding(9, 6, 9, 0);
            this._optionsGroupBox.Name = "_optionsGroupBox";
            this._optionsGroupBox.Padding = new System.Windows.Forms.Padding(9, 8, 9, 8);
            this._optionsGroupBox.Size = new System.Drawing.Size(843, 126);
            this._optionsGroupBox.TabIndex = 1;
            this._optionsGroupBox.TabStop = false;
            this._optionsGroupBox.Tag = "loc:group.options";
            this._optionsGroupBox.Text = "Compression options";
            // 
            // optionsGrid
            // 
            this.optionsGrid.AutoSize = true;
            this.optionsGrid.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.optionsGrid.ColumnCount = 4;
            this.optionsGrid.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
            this.optionsGrid.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.optionsGrid.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
            this.optionsGrid.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.optionsGrid.Controls.Add(this.modeLabel, 0, 0);
            this.optionsGrid.Controls.Add(this._encodeModeComboBox, 1, 0);
            this.optionsGrid.Controls.Add(this.etc1sQualityLabel, 2, 0);
            this.optionsGrid.Controls.Add(this._etc1sQualityNumeric, 3, 0);
            this.optionsGrid.Controls.Add(this.uastcRdoLabel, 0, 1);
            this.optionsGrid.Controls.Add(this._uastcRdoNumeric, 1, 1);
            this.optionsGrid.Controls.Add(this.uastcRangeHintLabel, 2, 1);
            this.optionsGrid.Controls.Add(this.etc1sRangeHintLabel, 3, 1);
            this.optionsGrid.Controls.Add(this.parallelismLabel, 0, 2);
            this.optionsGrid.Controls.Add(this._parallelismNumeric, 1, 2);
            this.optionsGrid.Controls.Add(this.retryCountLabel, 2, 2);
            this.optionsGrid.Controls.Add(this._retryCountNumeric, 3, 2);
            this.optionsGrid.Controls.Add(this.checkBoxRow, 0, 3);
            this.optionsGrid.Dock = System.Windows.Forms.DockStyle.Fill;
            this.optionsGrid.Location = new System.Drawing.Point(9, 22);
            this.optionsGrid.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.optionsGrid.Name = "optionsGrid";
            this.optionsGrid.RowCount = 4;
            this.optionsGrid.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.optionsGrid.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.optionsGrid.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.optionsGrid.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.optionsGrid.Size = new System.Drawing.Size(825, 96);
            this.optionsGrid.TabIndex = 0;
            // 
            // modeLabel
            // 
            this.modeLabel.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.modeLabel.AutoSize = true;
            this.modeLabel.Location = new System.Drawing.Point(0, 6);
            this.modeLabel.Margin = new System.Windows.Forms.Padding(0, 5, 7, 5);
            this.modeLabel.Name = "modeLabel";
            this.modeLabel.Size = new System.Drawing.Size(53, 12);
            this.modeLabel.TabIndex = 0;
            this.modeLabel.Tag = "loc:label.encoding";
            this.modeLabel.Text = "Encoding";
            // 
            // _encodeModeComboBox
            // 
            this._encodeModeComboBox.Dock = System.Windows.Forms.DockStyle.Fill;
            this._encodeModeComboBox.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this._encodeModeComboBox.FormattingEnabled = true;
            this._encodeModeComboBox.Items.AddRange(new object[] {
            "ETC1S (small size)",
            "UASTC (higher quality)"});
            this._encodeModeComboBox.Location = new System.Drawing.Point(105, 2);
            this._encodeModeComboBox.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this._encodeModeComboBox.Name = "_encodeModeComboBox";
            this._encodeModeComboBox.Size = new System.Drawing.Size(304, 20);
            this._encodeModeComboBox.TabIndex = 1;
            this._encodeModeComboBox.SelectedIndexChanged += new System.EventHandler(this.EncodeModeChanged);
            // 
            // etc1sQualityLabel
            // 
            this.etc1sQualityLabel.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.etc1sQualityLabel.AutoSize = true;
            this.etc1sQualityLabel.Location = new System.Drawing.Point(412, 6);
            this.etc1sQualityLabel.Margin = new System.Windows.Forms.Padding(0, 5, 7, 5);
            this.etc1sQualityLabel.Name = "etc1sQualityLabel";
            this.etc1sQualityLabel.Size = new System.Drawing.Size(77, 12);
            this.etc1sQualityLabel.TabIndex = 2;
            this.etc1sQualityLabel.Tag = "loc:label.etc1sQlevel";
            this.etc1sQualityLabel.Text = "ETC1S qlevel";
            // 
            // _etc1sQualityNumeric
            // 
            this._etc1sQualityNumeric.Location = new System.Drawing.Point(517, 2);
            this._etc1sQualityNumeric.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this._etc1sQualityNumeric.Maximum = new decimal(new int[] {
            255,
            0,
            0,
            0});
            this._etc1sQualityNumeric.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this._etc1sQualityNumeric.Name = "_etc1sQualityNumeric";
            this._etc1sQualityNumeric.Size = new System.Drawing.Size(103, 21);
            this._etc1sQualityNumeric.TabIndex = 3;
            this._etc1sQualityNumeric.Value = new decimal(new int[] {
            128,
            0,
            0,
            0});
            // 
            // uastcRdoLabel
            // 
            this.uastcRdoLabel.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.uastcRdoLabel.AutoSize = true;
            this.uastcRdoLabel.Location = new System.Drawing.Point(0, 31);
            this.uastcRdoLabel.Margin = new System.Windows.Forms.Padding(0, 5, 7, 5);
            this.uastcRdoLabel.Name = "uastcRdoLabel";
            this.uastcRdoLabel.Size = new System.Drawing.Size(95, 12);
            this.uastcRdoLabel.TabIndex = 4;
            this.uastcRdoLabel.Tag = "loc:label.uastcRdo";
            this.uastcRdoLabel.Text = "UASTC RDO level";
            // 
            // _uastcRdoNumeric
            // 
            this._uastcRdoNumeric.DecimalPlaces = 2;
            this._uastcRdoNumeric.Enabled = false;
            this._uastcRdoNumeric.Increment = new decimal(new int[] {
            25,
            0,
            0,
            131072});
            this._uastcRdoNumeric.Location = new System.Drawing.Point(105, 27);
            this._uastcRdoNumeric.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this._uastcRdoNumeric.Maximum = new decimal(new int[] {
            5,
            0,
            0,
            0});
            this._uastcRdoNumeric.Name = "_uastcRdoNumeric";
            this._uastcRdoNumeric.Size = new System.Drawing.Size(103, 21);
            this._uastcRdoNumeric.TabIndex = 5;
            this._uastcRdoNumeric.Value = new decimal(new int[] {
            150,
            0,
            0,
            131072});
            // 
            // uastcRangeHintLabel
            // 
            this.uastcRangeHintLabel.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.uastcRangeHintLabel.AutoSize = true;
            this.uastcRangeHintLabel.ForeColor = System.Drawing.SystemColors.GrayText;
            this.uastcRangeHintLabel.Location = new System.Drawing.Point(412, 31);
            this.uastcRangeHintLabel.Margin = new System.Windows.Forms.Padding(0, 5, 7, 5);
            this.uastcRangeHintLabel.Name = "uastcRangeHintLabel";
            this.uastcRangeHintLabel.Size = new System.Drawing.Size(95, 12);
            this.uastcRangeHintLabel.TabIndex = 12;
            this.uastcRangeHintLabel.Tag = "loc:hint.uastcRange";
            this.uastcRangeHintLabel.Text = "范围/Range: 0-5";
            // 
            // etc1sRangeHintLabel
            // 
            this.etc1sRangeHintLabel.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.etc1sRangeHintLabel.AutoSize = true;
            this.etc1sRangeHintLabel.ForeColor = System.Drawing.SystemColors.GrayText;
            this.etc1sRangeHintLabel.Location = new System.Drawing.Point(517, 31);
            this.etc1sRangeHintLabel.Margin = new System.Windows.Forms.Padding(3, 5, 3, 5);
            this.etc1sRangeHintLabel.Name = "etc1sRangeHintLabel";
            this.etc1sRangeHintLabel.Size = new System.Drawing.Size(107, 12);
            this.etc1sRangeHintLabel.TabIndex = 11;
            this.etc1sRangeHintLabel.Tag = "loc:hint.etc1sRange";
            this.etc1sRangeHintLabel.Text = "范围/Range: 1-255";
            // 
            // parallelismLabel
            // 
            this.parallelismLabel.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.parallelismLabel.AutoSize = true;
            this.parallelismLabel.Location = new System.Drawing.Point(0, 56);
            this.parallelismLabel.Margin = new System.Windows.Forms.Padding(0, 5, 7, 5);
            this.parallelismLabel.Name = "parallelismLabel";
            this.parallelismLabel.Size = new System.Drawing.Size(83, 12);
            this.parallelismLabel.TabIndex = 6;
            this.parallelismLabel.Tag = "loc:label.parallel";
            this.parallelismLabel.Text = "Parallel jobs";
            // 
            // _parallelismNumeric
            // 
            this._parallelismNumeric.Location = new System.Drawing.Point(105, 52);
            this._parallelismNumeric.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this._parallelismNumeric.Maximum = new decimal(new int[] {
            32,
            0,
            0,
            0});
            this._parallelismNumeric.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this._parallelismNumeric.Name = "_parallelismNumeric";
            this._parallelismNumeric.Size = new System.Drawing.Size(103, 21);
            this._parallelismNumeric.TabIndex = 7;
            this._parallelismNumeric.Value = new decimal(new int[] {
            4,
            0,
            0,
            0});
            // 
            // retryCountLabel
            // 
            this.retryCountLabel.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.retryCountLabel.AutoSize = true;
            this.retryCountLabel.Location = new System.Drawing.Point(412, 56);
            this.retryCountLabel.Margin = new System.Windows.Forms.Padding(0, 5, 7, 5);
            this.retryCountLabel.Name = "retryCountLabel";
            this.retryCountLabel.Size = new System.Drawing.Size(83, 12);
            this.retryCountLabel.TabIndex = 8;
            this.retryCountLabel.Tag = "loc:label.retry";
            this.retryCountLabel.Text = "Retry on fail";
            // 
            // _retryCountNumeric
            // 
            this._retryCountNumeric.Location = new System.Drawing.Point(517, 52);
            this._retryCountNumeric.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this._retryCountNumeric.Maximum = new decimal(new int[] {
            10,
            0,
            0,
            0});
            this._retryCountNumeric.Name = "_retryCountNumeric";
            this._retryCountNumeric.Size = new System.Drawing.Size(103, 21);
            this._retryCountNumeric.TabIndex = 9;
            this._retryCountNumeric.Value = new decimal(new int[] {
            1,
            0,
            0,
            0});
            // 
            // checkBoxRow
            // 
            this.checkBoxRow.AutoSize = true;
            this.checkBoxRow.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.optionsGrid.SetColumnSpan(this.checkBoxRow, 4);
            this.checkBoxRow.Controls.Add(this._genMipmapsCheckBox);
            this.checkBoxRow.Controls.Add(this._forceRebuildCheckBox);
            this.checkBoxRow.Controls.Add(this._writeManifestCheckBox);
            this.checkBoxRow.Controls.Add(this._writeFailureListCheckBox);
            this.checkBoxRow.Dock = System.Windows.Forms.DockStyle.Fill;
            this.checkBoxRow.Location = new System.Drawing.Point(0, 80);
            this.checkBoxRow.Margin = new System.Windows.Forms.Padding(0, 5, 0, 0);
            this.checkBoxRow.Name = "checkBoxRow";
            this.checkBoxRow.Size = new System.Drawing.Size(825, 16);
            this.checkBoxRow.TabIndex = 10;
            // 
            // _genMipmapsCheckBox
            // 
            this._genMipmapsCheckBox.AutoSize = true;
            this._genMipmapsCheckBox.Checked = true;
            this._genMipmapsCheckBox.CheckState = System.Windows.Forms.CheckState.Checked;
            this._genMipmapsCheckBox.Location = new System.Drawing.Point(0, 0);
            this._genMipmapsCheckBox.Margin = new System.Windows.Forms.Padding(0, 0, 14, 0);
            this._genMipmapsCheckBox.Name = "_genMipmapsCheckBox";
            this._genMipmapsCheckBox.Size = new System.Drawing.Size(120, 16);
            this._genMipmapsCheckBox.TabIndex = 0;
            this._genMipmapsCheckBox.Tag = "loc:checkbox.mipmap";
            this._genMipmapsCheckBox.Text = "Generate mipmaps";
            this._genMipmapsCheckBox.UseVisualStyleBackColor = true;
            // 
            // _forceRebuildCheckBox
            // 
            this._forceRebuildCheckBox.AutoSize = true;
            this._forceRebuildCheckBox.Location = new System.Drawing.Point(134, 0);
            this._forceRebuildCheckBox.Margin = new System.Windows.Forms.Padding(0, 0, 14, 0);
            this._forceRebuildCheckBox.Name = "_forceRebuildCheckBox";
            this._forceRebuildCheckBox.Size = new System.Drawing.Size(102, 16);
            this._forceRebuildCheckBox.TabIndex = 1;
            this._forceRebuildCheckBox.Tag = "loc:checkbox.force";
            this._forceRebuildCheckBox.Text = "Force rebuild";
            this._forceRebuildCheckBox.UseVisualStyleBackColor = true;
            // 
            // _writeManifestCheckBox
            // 
            this._writeManifestCheckBox.AutoSize = true;
            this._writeManifestCheckBox.Checked = true;
            this._writeManifestCheckBox.CheckState = System.Windows.Forms.CheckState.Checked;
            this._writeManifestCheckBox.Location = new System.Drawing.Point(250, 0);
            this._writeManifestCheckBox.Margin = new System.Windows.Forms.Padding(0, 0, 14, 0);
            this._writeManifestCheckBox.Name = "_writeManifestCheckBox";
            this._writeManifestCheckBox.Size = new System.Drawing.Size(138, 16);
            this._writeManifestCheckBox.TabIndex = 2;
            this._writeManifestCheckBox.Tag = "loc:checkbox.manifest";
            this._writeManifestCheckBox.Text = "Write JSON manifest";
            this._writeManifestCheckBox.UseVisualStyleBackColor = true;
            // 
            // _writeFailureListCheckBox
            // 
            this._writeFailureListCheckBox.AutoSize = true;
            this._writeFailureListCheckBox.Checked = true;
            this._writeFailureListCheckBox.CheckState = System.Windows.Forms.CheckState.Checked;
            this._writeFailureListCheckBox.Location = new System.Drawing.Point(402, 0);
            this._writeFailureListCheckBox.Margin = new System.Windows.Forms.Padding(0);
            this._writeFailureListCheckBox.Name = "_writeFailureListCheckBox";
            this._writeFailureListCheckBox.Size = new System.Drawing.Size(132, 16);
            this._writeFailureListCheckBox.TabIndex = 3;
            this._writeFailureListCheckBox.Tag = "loc:checkbox.failedList";
            this._writeFailureListCheckBox.Text = "Export failed list";
            this._writeFailureListCheckBox.UseVisualStyleBackColor = true;
            // 
            // actionPanel
            // 
            this.actionPanel.AutoSize = true;
            this.actionPanel.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.actionPanel.Controls.Add(this._startButton);
            this.actionPanel.Controls.Add(this._cancelButton);
            this.actionPanel.Dock = System.Windows.Forms.DockStyle.Top;
            this.actionPanel.Location = new System.Drawing.Point(9, 227);
            this.actionPanel.Margin = new System.Windows.Forms.Padding(9, 6, 9, 0);
            this.actionPanel.Name = "actionPanel";
            this.actionPanel.Size = new System.Drawing.Size(843, 26);
            this.actionPanel.TabIndex = 2;
            // 
            // _startButton
            // 
            this._startButton.Location = new System.Drawing.Point(0, 0);
            this._startButton.Margin = new System.Windows.Forms.Padding(0, 0, 7, 0);
            this._startButton.Name = "_startButton";
            this._startButton.Size = new System.Drawing.Size(129, 26);
            this._startButton.TabIndex = 0;
            this._startButton.Tag = "loc:button.start";
            this._startButton.Text = "Start Compression";
            this._startButton.UseVisualStyleBackColor = true;
            this._startButton.Click += new System.EventHandler(this.StartButtonClick);
            // 
            // _cancelButton
            // 
            this._cancelButton.Enabled = false;
            this._cancelButton.Location = new System.Drawing.Point(136, 0);
            this._cancelButton.Margin = new System.Windows.Forms.Padding(0);
            this._cancelButton.Name = "_cancelButton";
            this._cancelButton.Size = new System.Drawing.Size(86, 26);
            this._cancelButton.TabIndex = 1;
            this._cancelButton.Tag = "loc:button.cancel";
            this._cancelButton.Text = "Cancel";
            this._cancelButton.UseVisualStyleBackColor = true;
            this._cancelButton.Click += new System.EventHandler(this.CancelButtonClick);
            // 
            // progressPanel
            // 
            this.progressPanel.AutoSize = true;
            this.progressPanel.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.progressPanel.ColumnCount = 1;
            this.progressPanel.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.progressPanel.Controls.Add(this._progressBar, 0, 0);
            this.progressPanel.Controls.Add(this._statusLabel, 0, 1);
            this.progressPanel.Dock = System.Windows.Forms.DockStyle.Top;
            this.progressPanel.Location = new System.Drawing.Point(9, 259);
            this.progressPanel.Margin = new System.Windows.Forms.Padding(9, 6, 9, 0);
            this.progressPanel.Name = "progressPanel";
            this.progressPanel.RowCount = 2;
            this.progressPanel.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.progressPanel.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.progressPanel.Size = new System.Drawing.Size(843, 33);
            this.progressPanel.TabIndex = 3;
            // 
            // _progressBar
            // 
            this._progressBar.Dock = System.Windows.Forms.DockStyle.Fill;
            this._progressBar.Location = new System.Drawing.Point(0, 0);
            this._progressBar.Margin = new System.Windows.Forms.Padding(0);
            this._progressBar.Maximum = 1;
            this._progressBar.Name = "_progressBar";
            this._progressBar.Size = new System.Drawing.Size(843, 16);
            this._progressBar.TabIndex = 0;
            // 
            // _statusLabel
            // 
            this._statusLabel.AutoSize = true;
            this._statusLabel.Location = new System.Drawing.Point(0, 21);
            this._statusLabel.Margin = new System.Windows.Forms.Padding(0, 5, 0, 0);
            this._statusLabel.Name = "_statusLabel";
            this._statusLabel.Size = new System.Drawing.Size(35, 12);
            this._statusLabel.TabIndex = 1;
            this._statusLabel.Tag = "loc:status.ready";
            this._statusLabel.Text = "Ready";
            // 
            // _logTextBox
            // 
            this._logTextBox.Dock = System.Windows.Forms.DockStyle.Fill;
            this._logTextBox.Font = new System.Drawing.Font("Consolas", 9F);
            this._logTextBox.Location = new System.Drawing.Point(9, 298);
            this._logTextBox.Margin = new System.Windows.Forms.Padding(9, 6, 9, 8);
            this._logTextBox.Name = "_logTextBox";
            this._logTextBox.ReadOnly = true;
            this._logTextBox.Size = new System.Drawing.Size(843, 198);
            this._logTextBox.TabIndex = 4;
            this._logTextBox.Text = "";
            this._logTextBox.WordWrap = false;
            // 
            // _menuStrip
            // 
            this._menuStrip.ImageScalingSize = new System.Drawing.Size(20, 20);
            this._menuStrip.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this._languageMenuItem});
            this._menuStrip.Location = new System.Drawing.Point(0, 0);
            this._menuStrip.Name = "_menuStrip";
            this._menuStrip.Padding = new System.Windows.Forms.Padding(5, 2, 0, 2);
            this._menuStrip.Size = new System.Drawing.Size(861, 25);
            this._menuStrip.TabIndex = 1;
            this._menuStrip.Text = "menuStrip1";
            // 
            // _languageMenuItem
            // 
            this._languageMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this._languageSelectMenuItem,
            this._languageMenuSeparator,
            this._reloadLanguagesMenuItem,
            this._openLanguageFileMenuItem});
            this._languageMenuItem.Name = "_languageMenuItem";
            this._languageMenuItem.Size = new System.Drawing.Size(77, 21);
            this._languageMenuItem.Tag = "loc:menu.language";
            this._languageMenuItem.Text = "Language";
            // 
            // _languageSelectMenuItem
            // 
            this._languageSelectMenuItem.Name = "_languageSelectMenuItem";
            this._languageSelectMenuItem.Size = new System.Drawing.Size(196, 22);
            this._languageSelectMenuItem.Tag = "loc:menu.language.select";
            this._languageSelectMenuItem.Text = "Select Language";
            // 
            // _languageMenuSeparator
            // 
            this._languageMenuSeparator.Name = "_languageMenuSeparator";
            this._languageMenuSeparator.Size = new System.Drawing.Size(193, 6);
            // 
            // _reloadLanguagesMenuItem
            // 
            this._reloadLanguagesMenuItem.Name = "_reloadLanguagesMenuItem";
            this._reloadLanguagesMenuItem.Size = new System.Drawing.Size(196, 22);
            this._reloadLanguagesMenuItem.Tag = "loc:menu.language.reload";
            this._reloadLanguagesMenuItem.Text = "Reload language file";
            this._reloadLanguagesMenuItem.Click += new System.EventHandler(this.ReloadLanguagesMenuClick);
            // 
            // _openLanguageFileMenuItem
            // 
            this._openLanguageFileMenuItem.Name = "_openLanguageFileMenuItem";
            this._openLanguageFileMenuItem.Size = new System.Drawing.Size(196, 22);
            this._openLanguageFileMenuItem.Tag = "loc:menu.language.openFile";
            this._openLanguageFileMenuItem.Text = "Open language file";
            this._openLanguageFileMenuItem.Click += new System.EventHandler(this.OpenLanguageFileMenuClick);
            // 
            // MainForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(861, 529);
            this.Controls.Add(this.rootLayout);
            this.Controls.Add(this._menuStrip);
            this.MainMenuStrip = this._menuStrip;
            this.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.MinimumSize = new System.Drawing.Size(791, 504);
            this.Name = "MainForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Tag = "loc:form.title";
            this.Text = "Unity KTX2 Compressor";
            this.rootLayout.ResumeLayout(false);
            this.rootLayout.PerformLayout();
            this._pathPanel.ResumeLayout(false);
            this._pathPanel.PerformLayout();
            this._optionsGroupBox.ResumeLayout(false);
            this._optionsGroupBox.PerformLayout();
            this.optionsGrid.ResumeLayout(false);
            this.optionsGrid.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this._etc1sQualityNumeric)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this._uastcRdoNumeric)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this._parallelismNumeric)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this._retryCountNumeric)).EndInit();
            this.checkBoxRow.ResumeLayout(false);
            this.checkBoxRow.PerformLayout();
            this.actionPanel.ResumeLayout(false);
            this.progressPanel.ResumeLayout(false);
            this.progressPanel.PerformLayout();
            this._menuStrip.ResumeLayout(false);
            this._menuStrip.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        private System.Windows.Forms.MenuStrip _menuStrip;
        private System.Windows.Forms.ToolStripMenuItem _languageMenuItem;
        private System.Windows.Forms.ToolStripMenuItem _languageSelectMenuItem;
        private System.Windows.Forms.ToolStripSeparator _languageMenuSeparator;
        private System.Windows.Forms.ToolStripMenuItem _reloadLanguagesMenuItem;
        private System.Windows.Forms.ToolStripMenuItem _openLanguageFileMenuItem;

        private System.Windows.Forms.TableLayoutPanel _pathPanel;
        private System.Windows.Forms.TextBox _toktxPathTextBox;
        private System.Windows.Forms.TextBox _sourceDirTextBox;
        private System.Windows.Forms.TextBox _outputDirTextBox;
        private System.Windows.Forms.GroupBox _optionsGroupBox;
        private System.Windows.Forms.ComboBox _encodeModeComboBox;
        private System.Windows.Forms.NumericUpDown _etc1sQualityNumeric;
        private System.Windows.Forms.NumericUpDown _uastcRdoNumeric;
        private System.Windows.Forms.NumericUpDown _parallelismNumeric;
        private System.Windows.Forms.NumericUpDown _retryCountNumeric;
        private System.Windows.Forms.CheckBox _genMipmapsCheckBox;
        private System.Windows.Forms.CheckBox _forceRebuildCheckBox;
        private System.Windows.Forms.CheckBox _writeManifestCheckBox;
        private System.Windows.Forms.CheckBox _writeFailureListCheckBox;
        private System.Windows.Forms.Button _startButton;
        private System.Windows.Forms.Button _cancelButton;
        private System.Windows.Forms.ProgressBar _progressBar;
        private System.Windows.Forms.Label _statusLabel;
        private System.Windows.Forms.RichTextBox _logTextBox;
        private System.Windows.Forms.TableLayoutPanel rootLayout;
        private System.Windows.Forms.Label toktxLabel;
        private System.Windows.Forms.Button browseToktxButton;
        private System.Windows.Forms.Label sourceLabel;
        private System.Windows.Forms.Button browseSourceButton;
        private System.Windows.Forms.Label outputLabel;
        private System.Windows.Forms.Button browseOutputButton;
        private System.Windows.Forms.TableLayoutPanel optionsGrid;
        private System.Windows.Forms.Label modeLabel;
        private System.Windows.Forms.Label etc1sQualityLabel;
        private System.Windows.Forms.Label uastcRdoLabel;
        private System.Windows.Forms.Label etc1sRangeHintLabel;
        private System.Windows.Forms.Label uastcRangeHintLabel;
        private System.Windows.Forms.Label parallelismLabel;
        private System.Windows.Forms.Label retryCountLabel;
        private System.Windows.Forms.FlowLayoutPanel checkBoxRow;
        private System.Windows.Forms.FlowLayoutPanel actionPanel;
        private System.Windows.Forms.TableLayoutPanel progressPanel;
    }
}
