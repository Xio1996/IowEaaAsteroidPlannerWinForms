using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace IowEaaAsteroidPlannerWinForms
{
    public partial class Form1 : Form
    {
        private static readonly string[] MpcOrbGzUrls = new string[]
        {
            "https://data.minorplanetcenter.net/data/MPCORB.DAT.gz",
            "https://www.minorplanetcenter.net/iau/MPCORB/MPCORB.DAT.gz",
            "http://mpcweb1.cfa.harvard.edu/data/MPCORB.DAT.gz"
        };

        private CancellationTokenSource? _cts;
        private string? _lastWorkDir;
        private string? _lastMpcPath;
        private string? _lastCsvPath;

        public Form1()
        {
            InitializeComponent();
            ApplyUserSettings(LoadUserSettings());

            FormClosing += OnFormClosing;
            _txtOutputDir.TextChanged += (_, _) => SaveUserSettings();
            _numYear.ValueChanged += (_, _) => SaveUserSettings();
            _numLat.ValueChanged += (_, _) => SaveUserSettings();
            _numMagLimit.ValueChanged += (_, _) => SaveUserSettings();
            _numMinAlt.ValueChanged += (_, _) => SaveUserSettings();
            _numPerBucket.ValueChanged += (_, _) => SaveUserSettings();
            _numSampleLines.ValueChanged += (_, _) => SaveUserSettings();
            _chkSample.CheckedChanged += (_, _) =>
            {
                _numSampleLines.Enabled = _chkSample.Checked;
                SaveUserSettings();
            };
            _chkRefresh.CheckedChanged += (_, _) => SaveUserSettings();
            _chkCsvBom.CheckedChanged += (_, _) => SaveUserSettings();
            _btnBrowse.Click += OnBrowseClick;
            _btnRun.Click += OnRunClick;
            _btnCancel.Click += (_, _) => _cts?.Cancel();
            _btnOpenFolder.Click += (_, _) => OpenPath(_lastWorkDir);
            _btnOpenMpc.Click += (_, _) => OpenPath(_lastMpcPath);
            _btnOpenCsv.Click += (_, _) => OpenPath(_lastCsvPath);

            SetOutputActionButtonsEnabled(false);
        }

        private void OnFormClosing(object? sender, FormClosingEventArgs e) => SaveUserSettings();

        private static UserSettings LoadUserSettings()
        {
            string settingsPath = GetSettingsPath();
            if (!File.Exists(settingsPath))
            {
                return new UserSettings();
            }

            try
            {
                string json = File.ReadAllText(settingsPath);
                return JsonSerializer.Deserialize<UserSettings>(json) ?? new UserSettings();
            }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or JsonException)
            {
                MessageBox.Show($"Could not load application settings: {ex.Message}",
                    "Settings Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return new UserSettings();
            }
        }

        private void ApplyUserSettings(UserSettings settings)
        {
            _txtOutputDir.Text = string.IsNullOrWhiteSpace(settings.OutputDirectory)
                ? GetDefaultOutputDirectory()
                : settings.OutputDirectory;
            SetNumericValue(_numYear, settings.TargetYear);
            SetNumericValue(_numLat, settings.ObserverLatDeg);
            SetNumericValue(_numMagLimit, settings.EaaMagLimit);
            SetNumericValue(_numMinAlt, settings.MinAltitudeDeg);
            SetNumericValue(_numPerBucket, settings.PerBucketLimit);
            SetNumericValue(_numSampleLines, settings.SampleLineLimit);
            _chkSample.Checked = settings.SampleMode ?? _chkSample.Checked;
            _chkRefresh.Checked = settings.ForceRefresh ?? _chkRefresh.Checked;
            _chkCsvBom.Checked = settings.WriteCsvBom ?? _chkCsvBom.Checked;
            _numSampleLines.Enabled = _chkSample.Checked;
        }

        private static void SetNumericValue(NumericUpDown control, decimal? value)
        {
            if (value.HasValue)
            {
                control.Value = Math.Clamp(value.Value, control.Minimum, control.Maximum);
            }
        }

        private void SaveUserSettings()
        {
            try
            {
                string settingsPath = GetSettingsPath();
                Directory.CreateDirectory(Path.GetDirectoryName(settingsPath)!);
                string json = JsonSerializer.Serialize(new UserSettings
                {
                    OutputDirectory = _txtOutputDir.Text.Trim(),
                    TargetYear = _numYear.Value,
                    ObserverLatDeg = _numLat.Value,
                    EaaMagLimit = _numMagLimit.Value,
                    MinAltitudeDeg = _numMinAlt.Value,
                    PerBucketLimit = _numPerBucket.Value,
                    SampleMode = _chkSample.Checked,
                    SampleLineLimit = _numSampleLines.Value,
                    ForceRefresh = _chkRefresh.Checked,
                    WriteCsvBom = _chkCsvBom.Checked
                }, new JsonSerializerOptions { WriteIndented = true });
                File.WriteAllText(settingsPath, json);
            }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or JsonException)
            {
                MessageBox.Show(this, $"Could not save application settings: {ex.Message}",
                    "Settings Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private static string GetSettingsPath() => Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            "IowEaaAsteroidPlannerWinForms",
            "settings.json");

        private void OnBrowseClick(object? sender, EventArgs e)
        {
            using var dlg = new FolderBrowserDialog
            {
                SelectedPath = Directory.Exists(_txtOutputDir.Text) ? _txtOutputDir.Text : GetDefaultOutputDirectory()
            };
            if (dlg.ShowDialog(this) == DialogResult.OK)
            {
                _txtOutputDir.Text = dlg.SelectedPath;
            }
        }

        private async void OnRunClick(object? sender, EventArgs e)
        {
            var options = new PlannerOptions(
                TargetYear: (int)_numYear.Value,
                ObserverLatDeg: (double)_numLat.Value,
                EaaMagLimit: (double)_numMagLimit.Value,
                MinAltitudeDeg: (double)_numMinAlt.Value,
                PerBucketLimit: (int)_numPerBucket.Value,
                SampleMode: _chkSample.Checked,
                SampleLineLimit: (int)_numSampleLines.Value,
                ForceRefresh: _chkRefresh.Checked,
                WriteCsvBom: _chkCsvBom.Checked,
                OutputRoot: _txtOutputDir.Text.Trim()
            );

            _cts = new CancellationTokenSource();
            SetRunningState(true);
            _txtLog.Clear();
            _grid.DataSource = null;

            var progress = new Progress<PlannerProgress>(p =>
            {
                _lblStatus.Text = p.Status;
                if (!string.IsNullOrEmpty(p.EpochText))
                {
                    _lblEpoch.Text = $"MPC Epoch: {p.EpochText}";
                }
                if (!string.IsNullOrEmpty(p.LogLine))
                {
                    _txtLog.AppendText(p.LogLine + Environment.NewLine);
                }
            });

            try
            {
                PlannerResult result = await RunPlannerAsync(options, progress, _cts.Token);

                _lastWorkDir = result.WorkDir;
                _lastMpcPath = result.MpcPath;
                _lastCsvPath = result.CsvPath;
                SetOutputActionButtonsEnabled(true);

                _grid.DataSource = new SortableBindingList<PlannerRow>(result.Rows);
                _lblStatus.Text = $"Done. Lines: {result.LinesRead:N0}, Curated: {result.Rows.Count}";
                _lblEpoch.Text = $"MPC Epoch: {result.EpochText}";
                _txtLog.AppendText($"MPC import file : {result.MpcPath}{Environment.NewLine}");
                _txtLog.AppendText($"Planner CSV file: {result.CsvPath}{Environment.NewLine}");
            }
            catch (OperationCanceledException)
            {
                _lblStatus.Text = "Cancelled.";
                _txtLog.AppendText($"Run cancelled by user.{Environment.NewLine}");
            }
            catch (Exception ex)
            {
                _lblStatus.Text = "Error.";
                _txtLog.AppendText($"ERROR: {ex.Message}{Environment.NewLine}");
                MessageBox.Show(this, ex.Message, "Planner Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                _cts.Dispose();
                _cts = null;
                SetRunningState(false);
            }
        }

        private void SetRunningState(bool running)
        {
            _btnRun.Enabled = !running;
            _btnCancel.Enabled = running;
            _progress.MarqueeAnimationSpeed = running ? 30 : 0;
        }

        private void SetOutputActionButtonsEnabled(bool enabled)
        {
            _btnOpenFolder.Enabled = enabled;
            _btnOpenMpc.Enabled = enabled;
            _btnOpenCsv.Enabled = enabled;
        }

        private static void OpenPath(string? path)
        {
            if (string.IsNullOrWhiteSpace(path) || (!File.Exists(path) && !Directory.Exists(path)))
            {
                return;
            }
            Process.Start(new ProcessStartInfo { FileName = path, UseShellExecute = true });
        }

        private static string GetDefaultOutputDirectory()
        {
            string desktopPath = Environment.GetFolderPath(Environment.SpecialFolder.DesktopDirectory);
            return string.IsNullOrWhiteSpace(desktopPath) ? AppContext.BaseDirectory : desktopPath;
        }

        private static async Task<PlannerResult> RunPlannerAsync(
            PlannerOptions opt,
            IProgress<PlannerProgress> progress,
            CancellationToken ct)
        {
            string root = string.IsNullOrWhiteSpace(opt.OutputRoot)
                ? GetDefaultOutputDirectory()
                : opt.OutputRoot;

            string workDir = Path.Combine(root, opt.TargetYear.ToString(CultureInfo.InvariantCulture));
            Directory.CreateDirectory(workDir);

            string cachePath = Path.Combine(workDir, "MPCORB.DAT.gz");
            await EnsureCatalogCachedAsync(cachePath, opt.ForceRefresh, progress, ct);

            progress.Report(new PlannerProgress(
                opt.SampleMode
                    ? $"Running --sample ({opt.SampleLineLimit:N0} lines) for {opt.TargetYear}..."
                    : $"Evaluating {opt.TargetYear} observability...",
                null,
                opt.SampleMode
                    ? $"Running in --sample mode (first {opt.SampleLineLimit:N0} lines) for {opt.TargetYear}..."
                    : $"Parsing MPCORB and sampling annual observability for {opt.TargetYear}..."));

            var parseOutput = await Task.Run(() =>
            {
                var candidates = new List<AsteroidCandidate>();
                var epochCounts = new Dictionary<double, int>();
                int linesRead = 0;

                using FileStream fileStream = File.OpenRead(cachePath);
                using GZipStream gzipStream = new GZipStream(fileStream, CompressionMode.Decompress);
                using StreamReader reader = new StreamReader(gzipStream, Encoding.ASCII);

                string? line;
                while ((line = reader.ReadLine()) != null)
                {
                    ct.ThrowIfCancellationRequested();
                    linesRead++;
                    if (opt.SampleMode && linesRead > opt.SampleLineLimit)
                    {
                        break;
                    }

                    if (!MpcOrbParser.TryParse(line, out MpcElements elements))
                    {
                        continue;
                    }

                    epochCounts[elements.EpochJd] = epochCounts.TryGetValue(elements.EpochJd, out int count)
                        ? count + 1
                        : 1;

                    double roughQ = elements.SemiMajorAxisAu * (1.0 - elements.Eccentricity);
                    if (roughQ <= 0.05 || elements.SemiMajorAxisAu > 120.0)
                    {
                        continue;
                    }

                    AnnualSummary summary = EphemerisEvaluator.EvaluateYear(elements, opt.TargetYear, opt.ObserverLatDeg);

                    if (summary.BestApparentMag <= opt.EaaMagLimit && summary.MaxAltitudeDeg >= opt.MinAltitudeDeg)
                    {
                        string category = Classify(elements);
                        double score = Score(elements, summary, category);
                        string reason = BuildReason(elements, summary, category);
                        candidates.Add(new AsteroidCandidate(elements, summary, category, score, reason));
                    }

                    if (linesRead % 250000 == 0)
                    {
                        progress.Report(new PlannerProgress(
                            $"Processed {linesRead:N0} lines ({candidates.Count:N0} candidates)...",
                            null,
                            $"  Processed {linesRead:N0} lines | {candidates.Count:N0} candidates..."));
                    }
                }

                return (Candidates: candidates, EpochCounts: epochCounts, LinesRead: linesRead);
            }, ct);

            List<AsteroidCandidate> curated = parseOutput.Candidates
                .GroupBy(c => c.Category)
                .SelectMany(g => g.OrderBy(c => c.Score).Take(opt.PerBucketLimit))
                .GroupBy(c => c.Elements.Designation)
                .Select(g => g.First())
                .OrderBy(x => x.Category)
                .ThenBy(x => x.Summary.BestApparentMag)
                .ToList();

            string suffix = opt.SampleMode ? "_sample" : string.Empty;
            string mpcOutPath = Path.Combine(workDir, $"stellarium_mpc_{opt.TargetYear}{suffix}.txt");
            string csvOutPath = Path.Combine(workDir, $"eaa_asteroids_{opt.TargetYear}{suffix}.csv");

            await WriteMpcImportFileAsync(mpcOutPath, curated, ct);
            await WriteCsvReportAsync(csvOutPath, curated, opt.WriteCsvBom, ct);

            double catalogEpochJd = parseOutput.EpochCounts.Count > 0
                ? parseOutput.EpochCounts.OrderByDescending(kv => kv.Value).First().Key
                : 0.0;

            string epochText = catalogEpochJd > 0.0
                ? string.Format(
                    CultureInfo.InvariantCulture,
                    "{0:yyyy-MM-dd} (JD {1:F1})",
                    DateTime.FromOADate(catalogEpochJd - 2415018.5),
                    catalogEpochJd)
                : "unknown";

            List<PlannerRow> rows = curated.Select(c => new PlannerRow
            {
                Category = c.Category,
                Name = c.Elements.Name,
                Designation = c.Elements.Designation,
                H = Math.Round(c.Elements.AbsoluteMagnitudeH, 2),
                SemiMajorAxisAu = Math.Round(c.Elements.SemiMajorAxisAu, 4),
                Eccentricity = Math.Round(c.Elements.Eccentricity, 4),
                InclinationDeg = Math.Round(c.Elements.InclinationDeg, 2),
                BestMag = Math.Round(c.Summary.BestApparentMag, 2),
                BestDateUtc = c.Summary.BestDateUtc.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture),
                DistanceAu = Math.Round(c.Summary.BestDistanceAu, 3),
                MaxAltDeg = Math.Round(c.Summary.MaxAltitudeDeg, 1),
                Reason = c.Reason
            }).ToList();

            return new PlannerResult(workDir, mpcOutPath, csvOutPath, epochText, parseOutput.LinesRead, rows);
        }

        private static async Task EnsureCatalogCachedAsync(
            string cachePath,
            bool forceRefresh,
            IProgress<PlannerProgress> progress,
            CancellationToken ct)
        {
            if (!forceRefresh && File.Exists(cachePath) && new FileInfo(cachePath).Length > 10000000)
            {
                progress.Report(new PlannerProgress("Using cached MPCORB...", null, $"Using cached catalog: {cachePath}"));
                return;
            }

            if (File.Exists(cachePath))
            {
                File.Delete(cachePath);
            }

            using var http = new HttpClient { Timeout = TimeSpan.FromMinutes(10) };
            http.DefaultRequestHeaders.UserAgent.ParseAdd("IoW-EAA-AsteroidPlanner-WinForms/1.0");

            string tempPath = cachePath + ".part";
            Exception? lastError = null;

            foreach (string url in MpcOrbGzUrls)
            {
                try
                {
                    progress.Report(new PlannerProgress($"Downloading {url}...", null, $"Downloading {url} ..."));
                    using HttpResponseMessage response = await http.GetAsync(url, HttpCompletionOption.ResponseHeadersRead, ct);
                    response.EnsureSuccessStatusCode();

                    using Stream remoteStream = await response.Content.ReadAsStreamAsync(ct);
                    using (FileStream localStream = File.Create(tempPath))
                    {
                        await remoteStream.CopyToAsync(localStream, ct);
                    }

                    File.Move(tempPath, cachePath, overwrite: true);
                    return;
                }
                catch (OperationCanceledException)
                {
                    if (File.Exists(tempPath)) File.Delete(tempPath);
                    throw;
                }
                catch (Exception ex) when (ex is HttpRequestException or IOException)
                {
                    lastError = ex;
                    if (File.Exists(tempPath)) File.Delete(tempPath);
                    progress.Report(new PlannerProgress("Mirror failed, retrying...", null, $"  Failed ({ex.Message}), trying next source..."));
                }
            }

            throw new InvalidOperationException("Could not download MPCORB.DAT.gz from any configured MPC URL.", lastError);
        }

        private static string Classify(MpcElements el)
        {
            if (el.SemiMajorAxisAu >= 4.2) return "Distant";
            if (el.Eccentricity >= 0.35 || el.InclinationDeg >= 25.0 || el.SemiMajorAxisAu < 1.75) return "Interesting";
            return "Brightest";
        }

        private static double Score(MpcElements el, AnnualSummary s, string category)
        {
            if (category == "Brightest") return s.BestApparentMag;
            if (category == "Distant") return -el.SemiMajorAxisAu + (s.BestApparentMag * 0.25);
            return -(el.Eccentricity * 12.0 + el.InclinationDeg * 0.08) + (s.BestApparentMag * 0.25);
        }

        private static string BuildReason(MpcElements el, AnnualSummary s, string category)
        {
            var notes = new List<string>();
            if (category == "Distant")
                notes.Add(string.Format(CultureInfo.InvariantCulture, "Very distant (a = {0:F2} AU)", el.SemiMajorAxisAu));
            if (el.Eccentricity >= 0.35)
                notes.Add(string.Format(CultureInfo.InvariantCulture, "Highly eccentric orbit (e = {0:F2})", el.Eccentricity));
            if (el.InclinationDeg >= 25.0)
                notes.Add(string.Format(CultureInfo.InvariantCulture, "Steeply inclined (i = {0:F1} deg)", el.InclinationDeg));
            if (el.SemiMajorAxisAu < 1.75)
                notes.Add(string.Format(CultureInfo.InvariantCulture, "Inner solar system / NEA-like (a = {0:F2} AU)", el.SemiMajorAxisAu));

            if (category == "Brightest" && notes.Count == 0)
                notes.Add(string.Format(CultureInfo.InvariantCulture, "Bright EAA target (best mag {0:F1})", s.BestApparentMag));
            else if (s.BestApparentMag <= 14.0)
                notes.Add(string.Format(CultureInfo.InvariantCulture, "Unusually bright (mag {0:F1})", s.BestApparentMag));

            if (notes.Count == 0)
                notes.Add(string.Format(CultureInfo.InvariantCulture, "Favourable 8in EAA target (best mag {0:F1})", s.BestApparentMag));

            return string.Join("; ", notes);
        }

        private static async Task WriteMpcImportFileAsync(string path, IReadOnlyList<AsteroidCandidate> curated, CancellationToken ct)
        {
            var lines = curated
                .Select(c => c.Elements.RawLine.Replace("\r", string.Empty).Replace("\n", string.Empty).TrimEnd())
                .Where(l => !string.IsNullOrWhiteSpace(l) && l.Length >= 160)
                .ToList();

            string content = "Des'n     H     G   Epoch     M        Peri.      Node       Incl.       e            n           a        Reference #Obs #Opp    Arc    rms  Perts   Computer\n"
                + "----------------------------------------------------------------------------------------------------------------------------------------------------------------\n"
                + string.Join("\n", lines)
                + (lines.Count > 0 ? "\n" : string.Empty);
            await File.WriteAllTextAsync(path, content, Encoding.ASCII, ct);
        }

        private static async Task WriteCsvReportAsync(string path, IReadOnlyList<AsteroidCandidate> curated, bool writeBom, CancellationToken ct)
        {
            var sb = new StringBuilder();
            sb.AppendLine("Category,Name,Designation,H,a_AU,e,i_deg,BestMag,BestDateUtc,MaxAlt_deg,Reason");

            foreach (AsteroidCandidate c in curated)
            {
                MpcElements e = c.Elements;
                AnnualSummary s = c.Summary;

                sb.Append(EscapeCsv(c.Category)).Append(',');
                sb.Append(EscapeCsv(e.Name)).Append(',');
                sb.Append(EscapeCsv(e.Designation)).Append(',');
                sb.Append(e.AbsoluteMagnitudeH.ToString("F2", CultureInfo.InvariantCulture)).Append(',');
                sb.Append(e.SemiMajorAxisAu.ToString("F4", CultureInfo.InvariantCulture)).Append(',');
                sb.Append(e.Eccentricity.ToString("F4", CultureInfo.InvariantCulture)).Append(',');
                sb.Append(e.InclinationDeg.ToString("F2", CultureInfo.InvariantCulture)).Append(',');
                sb.Append(s.BestApparentMag.ToString("F2", CultureInfo.InvariantCulture)).Append(',');
                sb.Append(s.BestDateUtc.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture)).Append(',');
                sb.Append(s.MaxAltitudeDeg.ToString("F1", CultureInfo.InvariantCulture)).Append(',');
                sb.Append(EscapeCsv(c.Reason));
                sb.AppendLine();
            }

            var encoding = new UTF8Encoding(encoderShouldEmitUTF8Identifier: writeBom);
            await File.WriteAllTextAsync(path, sb.ToString(), encoding, ct);
        }

        private static string EscapeCsv(string value) =>
            value.Contains(',') || value.Contains('"')
                ? "\"" + value.Replace("\"", "\"\"") + "\""
                : value;

        private sealed record PlannerOptions(
            int TargetYear, double ObserverLatDeg, double EaaMagLimit, double MinAltitudeDeg,
            int PerBucketLimit, bool SampleMode, int SampleLineLimit, bool ForceRefresh,
            bool WriteCsvBom, string OutputRoot);

        private sealed record PlannerProgress(string Status, string? EpochText, string? LogLine);

        private sealed class UserSettings
        {
            public string? OutputDirectory { get; set; }
            public decimal? TargetYear { get; set; }
            public decimal? ObserverLatDeg { get; set; }
            public decimal? EaaMagLimit { get; set; }
            public decimal? MinAltitudeDeg { get; set; }
            public decimal? PerBucketLimit { get; set; }
            public bool? SampleMode { get; set; }
            public decimal? SampleLineLimit { get; set; }
            public bool? ForceRefresh { get; set; }
            public bool? WriteCsvBom { get; set; }
        }

        private sealed record PlannerResult(
            string WorkDir, string MpcPath, string CsvPath, string EpochText, int LinesRead, List<PlannerRow> Rows);

        private sealed class SortableBindingList<T> : BindingList<T>
        {
            private List<T>? _unsortedItems;
            private PropertyDescriptor? _sortProperty;
            private ListSortDirection _sortDirection;

            public SortableBindingList(IList<T> items) : base(items)
            {
            }

            protected override bool SupportsSortingCore => true;
            protected override bool IsSortedCore => _sortProperty != null;
            protected override PropertyDescriptor? SortPropertyCore => _sortProperty;
            protected override ListSortDirection SortDirectionCore => _sortDirection;

            protected override void ApplySortCore(PropertyDescriptor property, ListSortDirection direction)
            {
                List<T> sortedItems = this.ToList();
                _unsortedItems ??= sortedItems.ToList();
                sortedItems.Sort((left, right) =>
                {
                    int comparison = System.Collections.Comparer.Default.Compare(
                        property.GetValue(left), property.GetValue(right));
                    return direction == ListSortDirection.Ascending ? comparison : -comparison;
                });

                ReplaceItems(sortedItems);
                _sortProperty = property;
                _sortDirection = direction;
            }

            protected override void RemoveSortCore()
            {
                if (_unsortedItems != null)
                {
                    ReplaceItems(_unsortedItems);
                    _unsortedItems = null;
                }

                _sortProperty = null;
            }

            private void ReplaceItems(IList<T> items)
            {
                RaiseListChangedEvents = false;
                try
                {
                    ClearItems();
                    foreach (T item in items)
                    {
                        Add(item);
                    }
                }
                finally
                {
                    RaiseListChangedEvents = true;
                }

                OnListChanged(new ListChangedEventArgs(ListChangedType.Reset, -1));
            }
        }

        private sealed class PlannerRow
        {
            public string Category { get; set; } = string.Empty;
            public string Name { get; set; } = string.Empty;
            public string Designation { get; set; } = string.Empty;
            public double H { get; set; }
            public double SemiMajorAxisAu { get; set; }
            public double Eccentricity { get; set; }
            public double InclinationDeg { get; set; }
            public double BestMag { get; set; }
            public string BestDateUtc { get; set; } = string.Empty;
            [DisplayName("Distance (AU)")]
            public double DistanceAu { get; set; }
            public double MaxAltDeg { get; set; }
            public string Reason { get; set; } = string.Empty;
        }

        private sealed class MpcElements
        {
            public MpcElements(string rawLine, string designation, string name, double absoluteMagnitudeH, double slopeG,
                double epochJd, double meanAnomalyDeg, double argPerihelionDeg, double ascNodeDeg, double inclinationDeg,
                double eccentricity, double meanMotionDegPerDay, double semiMajorAxisAu)
            {
                RawLine = rawLine; Designation = designation; Name = name; AbsoluteMagnitudeH = absoluteMagnitudeH;
                SlopeG = slopeG; EpochJd = epochJd; MeanAnomalyDeg = meanAnomalyDeg; ArgPerihelionDeg = argPerihelionDeg;
                AscNodeDeg = ascNodeDeg; InclinationDeg = inclinationDeg; Eccentricity = eccentricity;
                MeanMotionDegPerDay = meanMotionDegPerDay; SemiMajorAxisAu = semiMajorAxisAu;
            }
            public string RawLine { get; }
            public string Designation { get; }
            public string Name { get; }
            public double AbsoluteMagnitudeH { get; }
            public double SlopeG { get; }
            public double EpochJd { get; }
            public double MeanAnomalyDeg { get; }
            public double ArgPerihelionDeg { get; }
            public double AscNodeDeg { get; }
            public double InclinationDeg { get; }
            public double Eccentricity { get; }
            public double MeanMotionDegPerDay { get; }
            public double SemiMajorAxisAu { get; }
        }

        private sealed record AnnualSummary(double BestApparentMag, DateTime BestDateUtc, double BestDistanceAu, double MaxAltitudeDeg);
        private sealed record AsteroidCandidate(MpcElements Elements, AnnualSummary Summary, string Category, double Score, string Reason);

        private static class MpcOrbParser
        {
            public static bool TryParse(string line, out MpcElements elements)
            {
                elements = null!;
                if (string.IsNullOrWhiteSpace(line) || line.Length < 160) return false;
                if (line.StartsWith("Des'n", StringComparison.Ordinal) || line.StartsWith("---", StringComparison.Ordinal)) return false;
                if (!TryDouble(line, 8, 5, out double h)) return false;
                if (!TryDouble(line, 14, 5, out double g)) g = 0.15;
                if (!TryDouble(line, 26, 9, out double meanAnomalyDeg)) return false;
                if (!TryDouble(line, 37, 9, out double argPeriDeg)) return false;
                if (!TryDouble(line, 48, 9, out double ascNodeDeg)) return false;
                if (!TryDouble(line, 59, 9, out double inclDeg)) return false;
                if (!TryDouble(line, 70, 9, out double ecc)) return false;
                if (!TryDouble(line, 80, 11, out double meanMotionDegDay)) return false;
                if (!TryDouble(line, 92, 11, out double smaAu)) return false;

                double epochJd = MpcPackedDate.TryParseEpochToJd(line.AsSpan(20, 5), out double jd) ? jd : 2460000.5;
                string packedDes = line.Substring(0, 7).Trim();
                string name = line.Length >= 194 ? line.Substring(166, 28).Trim() : string.Empty;
                if (string.IsNullOrWhiteSpace(name)) name = packedDes;

                elements = new MpcElements(line, packedDes, name, h, g, epochJd, meanAnomalyDeg, argPeriDeg, ascNodeDeg, inclDeg, ecc, meanMotionDegDay, smaAu);
                return true;
            }

            private static bool TryDouble(string s, int start, int len, out double value) =>
                double.TryParse(s.AsSpan(start, len), NumberStyles.Float, CultureInfo.InvariantCulture, out value);
        }

        private static class MpcPackedDate
        {
            private static readonly Dictionary<char, int> CenturyMap = new Dictionary<char, int>
            {
                { 'I', 1800 }, { 'J', 1900 }, { 'K', 2000 }, { 'L', 2100 }
            };

            public static bool TryParseEpochToJd(ReadOnlySpan<char> packed, out double jd)
            {
                jd = 0;
                if (packed.Length < 5 || !CenturyMap.TryGetValue(packed[0], out int century)) return false;
                if (!int.TryParse(packed.Slice(1, 2), NumberStyles.Integer, CultureInfo.InvariantCulture, out int yy)) return false;
                int year = century + yy;
                int month = DecodeBase36(packed[3]);
                int day = DecodeBase36(packed[4]);
                if (month < 1 || month > 12 || day < 1 || day > 31) return false;
                var dt = new DateTime(year, month, day, 0, 0, 0, DateTimeKind.Utc);
                jd = dt.ToOADate() + 2415018.5;
                return true;
            }

            private static int DecodeBase36(char c)
            {
                if (c >= '0' && c <= '9') return c - '0';
                if (c >= 'A' && c <= 'Z') return c - 'A' + 10;
                if (c >= 'a' && c <= 'z') return c - 'a' + 10;
                return -1;
            }
        }

        private static class EphemerisEvaluator
        {
            private const double Deg2Rad = Math.PI / 180.0;
            private const double Rad2Deg = 180.0 / Math.PI;

            public static AnnualSummary EvaluateYear(MpcElements el, int year, double latDeg)
            {
                double bestMag = 99.0;
                double bestDistanceAu = 0.0;
                double maxAlt = -90.0;
                DateTime bestDate = new DateTime(year, 1, 1, 0, 0, 0, DateTimeKind.Utc);
                int daysInYear = DateTime.IsLeapYear(year) ? 366 : 365;

                for (int dayOfYear = 1; dayOfYear <= daysInYear; dayOfYear += 15)
                {
                    DateTime utc = new DateTime(year, 1, 1, 0, 0, 0, DateTimeKind.Utc).AddDays(dayOfYear - 1);
                    double jd = utc.ToOADate() + 2415018.5;

                    Vec3 sun = SunPositionAu(jd);
                    Vec3 body = HeliocentricPositionAu(el, jd);

                    double r = body.Length;
                    double gx = body.X - sun.X;
                    double gy = body.Y - sun.Y;
                    double gz = body.Z - sun.Z;
                    double delta = Math.Sqrt(gx * gx + gy * gy + gz * gz);

                    double sunDist = sun.Length;
                    double cosBeta = Math.Clamp((r * r + delta * delta - sunDist * sunDist) / (2.0 * r * delta), -1.0, 1.0);
                    double phaseRad = Math.Acos(cosBeta);

                    double mag = el.AbsoluteMagnitudeH + 5.0 * Math.Log10(r * delta) + ReducedPhaseTerm(el.SlopeG, phaseRad);

                    double eps = 23.43929 * Deg2Rad;
                    double zEq = gy * Math.Sin(eps) + gz * Math.Cos(eps);
                    double decRad = Math.Asin(Math.Clamp(zEq / delta, -1.0, 1.0));
                    double latRad = latDeg * Deg2Rad;
                    double transitAltDeg = (Math.PI / 2.0 - Math.Abs(latRad - decRad)) * Rad2Deg;

                    if (transitAltDeg > maxAlt) maxAlt = transitAltDeg;
                    if (mag < bestMag)
                    {
                        bestMag = mag;
                        bestDate = utc;
                        bestDistanceAu = delta;
                    }
                }

                return new AnnualSummary(bestMag, bestDate, bestDistanceAu, maxAlt);
            }

            private static double ReducedPhaseTerm(double g, double phaseRad)
            {
                double half = Math.Tan(phaseRad * 0.5);
                double w1 = Math.Exp(-3.332 * Math.Pow(half, 0.631));
                double w2 = Math.Exp(-1.862 * Math.Pow(half, 1.218));
                double term = (1.0 - g) * w1 + g * w2;
                return term > 1e-6 ? -2.5 * Math.Log10(term) : 0.0;
            }

            private static Vec3 HeliocentricPositionAu(MpcElements el, double jd)
            {
                double dt = jd - el.EpochJd;
                double mDeg = (el.MeanAnomalyDeg + el.MeanMotionDegPerDay * dt) % 360.0;
                if (mDeg < 0) mDeg += 360.0;
                double mRad = mDeg * Deg2Rad;

                double e = Math.Clamp(el.Eccentricity, 0.0, 0.99);
                double eccAnom = mRad;
                for (int i = 0; i < 12; i++)
                {
                    double f = eccAnom - e * Math.Sin(eccAnom) - mRad;
                    double fPrime = 1.0 - e * Math.Cos(eccAnom);
                    eccAnom -= f / fPrime;
                }

                double cosE = Math.Cos(eccAnom);
                double sinE = Math.Sin(eccAnom);
                double sqrtOneMinusE2 = Math.Sqrt(1.0 - e * e);

                double xOrb = el.SemiMajorAxisAu * (cosE - e);
                double yOrb = el.SemiMajorAxisAu * sqrtOneMinusE2 * sinE;

                double omega = el.ArgPerihelionDeg * Deg2Rad;
                double node = el.AscNodeDeg * Deg2Rad;
                double inc = el.InclinationDeg * Deg2Rad;

                double cosO = Math.Cos(node), sinO = Math.Sin(node);
                double cosW = Math.Cos(omega), sinW = Math.Sin(omega);
                double cosI = Math.Cos(inc), sinI = Math.Sin(inc);

                double px = cosO * cosW - sinO * sinW * cosI;
                double py = sinO * cosW + cosO * sinW * cosI;
                double pz = sinW * sinI;

                double qx = -cosO * sinW - sinO * cosW * cosI;
                double qy = -sinO * sinW + cosO * cosW * cosI;
                double qz = cosW * sinI;

                double x = xOrb * px + yOrb * qx;
                double y = xOrb * py + yOrb * qy;
                double z = xOrb * pz + yOrb * qz;
                double r = Math.Sqrt(x * x + y * y + z * z);

                return new Vec3(x, y, z, r);
            }

            private static Vec3 SunPositionAu(double jd)
            {
                double n = jd - 2451545.0;
                double lDeg = (280.460 + 0.9856474 * n) % 360.0;
                double gDeg = (357.528 + 0.9856003 * n) % 360.0;
                double gRad = gDeg * Deg2Rad;
                double lambdaRad = (lDeg + 1.915 * Math.Sin(gRad) + 0.020 * Math.Sin(2.0 * gRad)) * Deg2Rad;
                double rAu = 1.00014 - 0.01671 * Math.Cos(gRad) - 0.00014 * Math.Cos(2.0 * gRad);
                return new Vec3(rAu * Math.Cos(lambdaRad), rAu * Math.Sin(lambdaRad), 0.0, rAu);
            }

            private sealed record Vec3(double X, double Y, double Z, double Length);
        }
    }
}