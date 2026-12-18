using System;
using System.Drawing;
using System.Windows.Forms;

namespace IowEaaAsteroidPlannerWinForms
{
    partial class Form1
    {
        private System.ComponentModel.IContainer? components = null;

        private GroupBox _grpOptions = null!;
        private TableLayoutPanel _tblOptions = null!;
        private NumericUpDown _numYear = null!;
        private NumericUpDown _numLat = null!;
        private NumericUpDown _numMagLimit = null!;
        private NumericUpDown _numMinAlt = null!;
        private NumericUpDown _numPerBucket = null!;
        private CheckBox _chkSample = null!;
        private NumericUpDown _numSampleLines = null!;
        private CheckBox _chkRefresh = null!;
        private CheckBox _chkCsvBom = null!;
        private TextBox _txtOutputDir = null!;
        private Button _btnBrowse = null!;

        private FlowLayoutPanel _pnlActions = null!;
        private Button _btnRun = null!;
        private Button _btnCancel = null!;
        private Button _btnOpenFolder = null!;
        private Button _btnOpenMpc = null!;
        private Button _btnOpenCsv = null!;
        private ProgressBar _progress = null!;

        private Panel _pnlStatus = null!;
        private Label _lblStatus = null!;
        private Label _lblEpoch = null!;

        private DataGridView _grid = null!;
        private TextBox _txtLog = null!;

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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            _grpOptions = new GroupBox();
            _tblOptions = new TableLayoutPanel();
            _numYear = new NumericUpDown();
            _numLat = new NumericUpDown();
            _numMagLimit = new NumericUpDown();
            _numMinAlt = new NumericUpDown();
            _numPerBucket = new NumericUpDown();
            _chkSample = new CheckBox();
            _numSampleLines = new NumericUpDown();
            _chkRefresh = new CheckBox();
            _chkCsvBom = new CheckBox();
            _txtOutputDir = new TextBox();
            _btnBrowse = new Button();
            _pnlActions = new FlowLayoutPanel();
            _btnRun = new Button();
            _btnCancel = new Button();
            _btnOpenFolder = new Button();
            _btnOpenMpc = new Button();
            _btnOpenCsv = new Button();
            _progress = new ProgressBar();
            _pnlStatus = new Panel();
            _lblEpoch = new Label();
            _lblStatus = new Label();
            _grid = new DataGridView();
            _txtLog = new TextBox();
            _grpOptions.SuspendLayout();
            _tblOptions.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)_numYear).BeginInit();
            ((System.ComponentModel.ISupportInitialize)_numLat).BeginInit();
            ((System.ComponentModel.ISupportInitialize)_numMagLimit).BeginInit();
            ((System.ComponentModel.ISupportInitialize)_numMinAlt).BeginInit();
            ((System.ComponentModel.ISupportInitialize)_numPerBucket).BeginInit();
            ((System.ComponentModel.ISupportInitialize)_numSampleLines).BeginInit();
            _pnlActions.SuspendLayout();
            _pnlStatus.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)_grid).BeginInit();
            SuspendLayout();
            // 
            // _grpOptions
            // 
            _grpOptions.Controls.Add(_tblOptions);
            _grpOptions.Dock = DockStyle.Top;
            _grpOptions.Location = new Point(0, 0);
            _grpOptions.Name = "_grpOptions";
            _grpOptions.Padding = new Padding(10);
            _grpOptions.Size = new Size(1164, 148);
            _grpOptions.TabIndex = 4;
            _grpOptions.TabStop = false;
            _grpOptions.Text = "Observing & Pipeline Options";
            // 
            // _tblOptions
            // 
            _tblOptions.ColumnCount = 8;
            _tblOptions.ColumnStyles.Add(new ColumnStyle());
            _tblOptions.ColumnStyles.Add(new ColumnStyle());
            _tblOptions.ColumnStyles.Add(new ColumnStyle());
            _tblOptions.ColumnStyles.Add(new ColumnStyle());
            _tblOptions.ColumnStyles.Add(new ColumnStyle());
            _tblOptions.ColumnStyles.Add(new ColumnStyle());
            _tblOptions.ColumnStyles.Add(new ColumnStyle());
            _tblOptions.ColumnStyles.Add(new ColumnStyle());
            _tblOptions.Controls.Add(_numYear, 1, 0);
            _tblOptions.Controls.Add(_numLat, 3, 0);
            _tblOptions.Controls.Add(_numMagLimit, 5, 0);
            _tblOptions.Controls.Add(_numMinAlt, 7, 0);
            _tblOptions.Controls.Add(_numPerBucket, 1, 1);
            _tblOptions.Controls.Add(_chkSample, 2, 1);
            _tblOptions.Controls.Add(_numSampleLines, 3, 1);
            _tblOptions.Controls.Add(_chkRefresh, 4, 1);
            _tblOptions.Controls.Add(_chkCsvBom, 6, 1);
            _tblOptions.Controls.Add(_txtOutputDir, 1, 2);
            _tblOptions.Controls.Add(_btnBrowse, 7, 2);
            _tblOptions.Dock = DockStyle.Fill;
            _tblOptions.Location = new Point(10, 26);
            _tblOptions.Name = "_tblOptions";
            _tblOptions.RowCount = 3;
            _tblOptions.RowStyles.Add(new RowStyle(SizeType.Absolute, 33F));
            _tblOptions.RowStyles.Add(new RowStyle(SizeType.Absolute, 28F));
            _tblOptions.RowStyles.Add(new RowStyle(SizeType.Absolute, 8F));
            _tblOptions.Size = new Size(1144, 112);
            _tblOptions.TabIndex = 0;
            // 
            // _numYear
            // 
            _numYear.Location = new Point(3, 3);
            _numYear.Maximum = new decimal(new int[] { 2100, 0, 0, 0 });
            _numYear.Minimum = new decimal(new int[] { 2000, 0, 0, 0 });
            _numYear.Name = "_numYear";
            _numYear.Size = new Size(75, 23);
            _numYear.TabIndex = 0;
            _numYear.Value = new decimal(new int[] { 2027, 0, 0, 0 });
            // 
            // _numLat
            // 
            _numLat.DecimalPlaces = 2;
            _numLat.Increment = new decimal(new int[] { 5, 0, 0, 131072 });
            _numLat.Location = new Point(194, 3);
            _numLat.Maximum = new decimal(new int[] { 90, 0, 0, 0 });
            _numLat.Minimum = new decimal(new int[] { 90, 0, 0, int.MinValue });
            _numLat.Name = "_numLat";
            _numLat.Size = new Size(75, 23);
            _numLat.TabIndex = 1;
            _numLat.Value = new decimal(new int[] { 5073, 0, 0, 131072 });
            // 
            // _numMagLimit
            // 
            _numMagLimit.DecimalPlaces = 1;
            _numMagLimit.Increment = new decimal(new int[] { 5, 0, 0, 65536 });
            _numMagLimit.Location = new Point(361, 3);
            _numMagLimit.Maximum = new decimal(new int[] { 240, 0, 0, 65536 });
            _numMagLimit.Minimum = new decimal(new int[] { 50, 0, 0, 65536 });
            _numMagLimit.Name = "_numMagLimit";
            _numMagLimit.Size = new Size(70, 23);
            _numMagLimit.TabIndex = 2;
            _numMagLimit.Value = new decimal(new int[] { 175, 0, 0, 65536 });
            // 
            // _numMinAlt
            // 
            _numMinAlt.DecimalPlaces = 1;
            _numMinAlt.Increment = new decimal(new int[] { 50, 0, 0, 65536 });
            _numMinAlt.Location = new Point(629, 3);
            _numMinAlt.Maximum = new decimal(new int[] { 890, 0, 0, 65536 });
            _numMinAlt.Name = "_numMinAlt";
            _numMinAlt.Size = new Size(70, 23);
            _numMinAlt.TabIndex = 3;
            _numMinAlt.Value = new decimal(new int[] { 250, 0, 0, 65536 });
            // 
            // _numPerBucket
            // 
            _numPerBucket.Location = new Point(3, 36);
            _numPerBucket.Maximum = new decimal(new int[] { 2000, 0, 0, 0 });
            _numPerBucket.Minimum = new decimal(new int[] { 10, 0, 0, 0 });
            _numPerBucket.Name = "_numPerBucket";
            _numPerBucket.Size = new Size(75, 23);
            _numPerBucket.TabIndex = 4;
            _numPerBucket.Value = new decimal(new int[] { 120, 0, 0, 0 });
            // 
            // _chkSample
            // 
            _chkSample.AutoSize = true;
            _chkSample.Location = new Point(84, 36);
            _chkSample.Name = "_chkSample";
            _chkSample.Size = new Size(104, 19);
            _chkSample.TabIndex = 5;
            _chkSample.Text = "--sample limit:";
            // 
            // _numSampleLines
            // 
            _numSampleLines.Enabled = false;
            _numSampleLines.Increment = new decimal(new int[] { 1000, 0, 0, 0 });
            _numSampleLines.Location = new Point(194, 36);
            _numSampleLines.Maximum = new decimal(new int[] { 5000000, 0, 0, 0 });
            _numSampleLines.Minimum = new decimal(new int[] { 100, 0, 0, 0 });
            _numSampleLines.Name = "_numSampleLines";
            _numSampleLines.Size = new Size(85, 23);
            _numSampleLines.TabIndex = 6;
            _numSampleLines.Value = new decimal(new int[] { 5000, 0, 0, 0 });
            // 
            // _chkRefresh
            // 
            _chkRefresh.AutoSize = true;
            _tblOptions.SetColumnSpan(_chkRefresh, 2);
            _chkRefresh.Location = new Point(285, 36);
            _chkRefresh.Name = "_chkRefresh";
            _chkRefresh.Size = new Size(146, 19);
            _chkRefresh.TabIndex = 7;
            _chkRefresh.Text = "--refresh (redownload)";
            // 
            // _chkCsvBom
            // 
            _chkCsvBom.AutoSize = true;
            _tblOptions.SetColumnSpan(_chkCsvBom, 2);
            _chkCsvBom.Location = new Point(437, 36);
            _chkCsvBom.Name = "_chkCsvBom";
            _chkCsvBom.Size = new Size(112, 19);
            _chkCsvBom.TabIndex = 8;
            _chkCsvBom.Text = "CSV UTF-8 BOM";
            // 
            // _txtOutputDir
            // 
            _tblOptions.SetColumnSpan(_txtOutputDir, 6);
            _txtOutputDir.Location = new Point(3, 64);
            _txtOutputDir.Name = "_txtOutputDir";
            _txtOutputDir.Size = new Size(620, 23);
            _txtOutputDir.TabIndex = 9;
            // 
            // _btnBrowse
            // 
            _btnBrowse.Location = new Point(629, 64);
            _btnBrowse.Name = "_btnBrowse";
            _btnBrowse.Size = new Size(95, 23);
            _btnBrowse.TabIndex = 10;
            _btnBrowse.Text = "Browse...";
            // 
            // _pnlActions
            // 
            _pnlActions.Controls.Add(_btnRun);
            _pnlActions.Controls.Add(_btnCancel);
            _pnlActions.Controls.Add(_btnOpenFolder);
            _pnlActions.Controls.Add(_btnOpenMpc);
            _pnlActions.Controls.Add(_btnOpenCsv);
            _pnlActions.Controls.Add(_progress);
            _pnlActions.Dock = DockStyle.Top;
            _pnlActions.Location = new Point(0, 148);
            _pnlActions.Name = "_pnlActions";
            _pnlActions.Padding = new Padding(8, 6, 8, 6);
            _pnlActions.Size = new Size(1164, 44);
            _pnlActions.TabIndex = 3;
            // 
            // _btnRun
            // 
            _btnRun.Location = new Point(11, 9);
            _btnRun.Name = "_btnRun";
            _btnRun.Size = new Size(115, 23);
            _btnRun.TabIndex = 0;
            _btnRun.Text = "Run Planner";
            // 
            // _btnCancel
            // 
            _btnCancel.Enabled = false;
            _btnCancel.Location = new Point(132, 9);
            _btnCancel.Name = "_btnCancel";
            _btnCancel.Size = new Size(80, 23);
            _btnCancel.TabIndex = 1;
            _btnCancel.Text = "Cancel";
            // 
            // _btnOpenFolder
            // 
            _btnOpenFolder.Location = new Point(218, 9);
            _btnOpenFolder.Name = "_btnOpenFolder";
            _btnOpenFolder.Size = new Size(105, 23);
            _btnOpenFolder.TabIndex = 2;
            _btnOpenFolder.Text = "Open Folder";
            // 
            // _btnOpenMpc
            // 
            _btnOpenMpc.Location = new Point(329, 9);
            _btnOpenMpc.Name = "_btnOpenMpc";
            _btnOpenMpc.Size = new Size(115, 23);
            _btnOpenMpc.TabIndex = 3;
            _btnOpenMpc.Text = "Open MPC .txt";
            // 
            // _btnOpenCsv
            // 
            _btnOpenCsv.Location = new Point(450, 9);
            _btnOpenCsv.Name = "_btnOpenCsv";
            _btnOpenCsv.Size = new Size(95, 23);
            _btnOpenCsv.TabIndex = 4;
            _btnOpenCsv.Text = "Open CSV";
            // 
            // _progress
            // 
            _progress.Location = new Point(551, 9);
            _progress.MarqueeAnimationSpeed = 0;
            _progress.Name = "_progress";
            _progress.Size = new Size(220, 22);
            _progress.Style = ProgressBarStyle.Marquee;
            _progress.TabIndex = 5;
            // 
            // _pnlStatus
            // 
            _pnlStatus.Controls.Add(_lblEpoch);
            _pnlStatus.Controls.Add(_lblStatus);
            _pnlStatus.Dock = DockStyle.Top;
            _pnlStatus.Location = new Point(0, 192);
            _pnlStatus.Name = "_pnlStatus";
            _pnlStatus.Padding = new Padding(10, 4, 10, 4);
            _pnlStatus.Size = new Size(1164, 28);
            _pnlStatus.TabIndex = 2;
            // 
            // _lblEpoch
            // 
            _lblEpoch.Dock = DockStyle.Right;
            _lblEpoch.Location = new Point(704, 4);
            _lblEpoch.Name = "_lblEpoch";
            _lblEpoch.Size = new Size(450, 20);
            _lblEpoch.TabIndex = 0;
            _lblEpoch.Text = "MPC Epoch: -";
            _lblEpoch.TextAlign = ContentAlignment.MiddleRight;
            // 
            // _lblStatus
            // 
            _lblStatus.Dock = DockStyle.Left;
            _lblStatus.Location = new Point(10, 4);
            _lblStatus.Name = "_lblStatus";
            _lblStatus.Size = new Size(650, 20);
            _lblStatus.TabIndex = 1;
            _lblStatus.Text = "Ready.";
            // 
            // _grid
            // 
            _grid.AllowUserToAddRows = false;
            _grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.DisplayedCells;
            _grid.Dock = DockStyle.Fill;
            _grid.Location = new Point(0, 220);
            _grid.Name = "_grid";
            _grid.ReadOnly = true;
            _grid.Size = new Size(1164, 361);
            _grid.TabIndex = 0;
            // 
            // _txtLog
            // 
            _txtLog.Dock = DockStyle.Bottom;
            _txtLog.Font = new Font("Consolas", 9F);
            _txtLog.Location = new Point(0, 581);
            _txtLog.Multiline = true;
            _txtLog.Name = "_txtLog";
            _txtLog.ReadOnly = true;
            _txtLog.ScrollBars = ScrollBars.Vertical;
            _txtLog.Size = new Size(1164, 140);
            _txtLog.TabIndex = 1;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1164, 721);
            Controls.Add(_grid);
            Controls.Add(_txtLog);
            Controls.Add(_pnlStatus);
            Controls.Add(_pnlActions);
            Controls.Add(_grpOptions);
            Icon = (Icon)resources.GetObject("$this.Icon");
            MinimumSize = new Size(960, 600);
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "EAA Asteroid Planner";
            _grpOptions.ResumeLayout(false);
            _tblOptions.ResumeLayout(false);
            _tblOptions.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)_numYear).EndInit();
            ((System.ComponentModel.ISupportInitialize)_numLat).EndInit();
            ((System.ComponentModel.ISupportInitialize)_numMagLimit).EndInit();
            ((System.ComponentModel.ISupportInitialize)_numMinAlt).EndInit();
            ((System.ComponentModel.ISupportInitialize)_numPerBucket).EndInit();
            ((System.ComponentModel.ISupportInitialize)_numSampleLines).EndInit();
            _pnlActions.ResumeLayout(false);
            _pnlStatus.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)_grid).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        private static Label CreateOptionLabel(string text) => new Label
        {
            Text = text,
            AutoSize = true,
            TextAlign = ContentAlignment.MiddleLeft,
            Padding = new Padding(0, 6, 4, 0)
        };
    }
}