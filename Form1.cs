namespace EmptySweeper
{
    public partial class Form1 : Form
    {
        private enum Phase
        { Idle, Scanning, PreviewReady, Deleting }

        private Phase _phase = Phase.Idle;
        private CancellationTokenSource? _cts;
        private IReadOnlyList<string>? _scanResults;
        private int _foundCount;
        private int _lastStatusUpdateCount;
        private DateTime _lastStatusUpdateTime = DateTime.MinValue;
        private readonly object _logBufferLock = new();
        private readonly List<string> _logBuffer = new();
        private readonly System.Windows.Forms.Timer _logFlushTimer;
        private bool _suppressDriveChange;

        public Form1()
        {
            InitializeComponent();
            PopulateDrives();

            // 日志刷新定时器：每 150ms 将缓冲的消息批量写入 TextBox，
            // 避免高频 BeginInvoke 淹没 UI 消息泵导致"未响应"。
            _logFlushTimer = new System.Windows.Forms.Timer
            {
                Interval = 150,
                Enabled = false,
            };
            _logFlushTimer.Tick += OnLogFlushTimerTick;
        }

        private void PopulateDrives()
        {
            driveComboBox.Items.Clear();
            driveComboBox.Items.Add("(选择驱动器)");

            foreach (var drive in DriveInfo.GetDrives())
            {
                if (drive.IsReady)
                    driveComboBox.Items.Add($"{drive.Name.TrimEnd('\\')}  ({drive.VolumeLabel})");
                else
                    driveComboBox.Items.Add(drive.Name.TrimEnd('\\'));
            }

            driveComboBox.SelectedIndex = 0;
        }

        private void driveComboBox_SelectedIndexChanged(object? sender, EventArgs e)
        {
            if (_suppressDriveChange)
                return;

            if (driveComboBox.SelectedIndex <= 0)
                return; // 占位项

            var text = driveComboBox.SelectedItem!.ToString()!;
            var rootEnd = text.IndexOf(' ');
            var root = rootEnd > 0 ? text[..rootEnd] : text;
            pathTextBox.Text = root + Path.DirectorySeparatorChar;
        }

        private void browseButton_Click(object? sender, EventArgs e)
        {
            // 用当前路径初始化对话框（如果路径存在）
            if (!string.IsNullOrWhiteSpace(pathTextBox.Text) && Directory.Exists(pathTextBox.Text))
                folderBrowserDialog.SelectedPath = pathTextBox.Text;

            if (folderBrowserDialog.ShowDialog(this) == DialogResult.OK)
            {
                pathTextBox.Text = folderBrowserDialog.SelectedPath;

                // 同步 ComboBox 显示对应的驱动器（阻止事件覆盖路径）
                _suppressDriveChange = true;
                try
                {
                    var selectedRoot = Path.GetPathRoot(folderBrowserDialog.SelectedPath)?.TrimEnd('\\');
                    bool matched = false;
                    for (int i = 1; i < driveComboBox.Items.Count; i++)
                    {
                        var item = driveComboBox.Items[i]?.ToString() ?? "";
                        if (item.StartsWith(selectedRoot!, StringComparison.OrdinalIgnoreCase))
                        {
                            driveComboBox.SelectedIndex = i;
                            matched = true;
                            break;
                        }
                    }
                    if (!matched)
                        driveComboBox.SelectedIndex = 0; // 无匹配驱动器，回到占位项
                }
                finally
                {
                    _suppressDriveChange = false;
                }
            }
        }

        private async void scanDeleteButton_Click(object? sender, EventArgs e)
        {
            switch (_phase)
            {
                case Phase.Idle:
                    await StartScanAsync();
                    break;

                case Phase.PreviewReady:
                    await StartDeleteAsync();
                    break;
            }
        }

        private async Task StartScanAsync()
        {
            var path = pathTextBox.Text.Trim();
            if (string.IsNullOrWhiteSpace(path) || !Directory.Exists(path))
            {
                AppendLog("路径不存在，请重新选择。");
                return;
            }

            _phase = Phase.Scanning;
            SetButtonStates();
            logTextBox.Clear();
            _foundCount = 0;
            _lastStatusUpdateCount = 0;
            _lastStatusUpdateTime = DateTime.MinValue;
            progressBar.Visible = true;
            statusLabel.Text = "正在扫描…";

            _cts = new CancellationTokenSource();
            var progress = new Progress<string>(OnProgress);

            try
            {
                _scanResults = await EmptyFolderService.ScanAsync(path, progress, _cts.Token);
                AppendLog($"发现 {_scanResults.Count} 个空文件夹。");
                _phase = Phase.PreviewReady;
            }
            catch (OperationCanceledException)
            {
                AppendLog("操作已取消。");
                _phase = Phase.Idle;
            }
            catch (Exception ex)
            {
                AppendLog($"扫描出错：{ex.Message}");
                _phase = Phase.Idle;
            }
            finally
            {
                FlushLogBufferNow();
                _cts.Dispose();
                _cts = null;
                progressBar.Visible = false;
                statusLabel.Text = "";
                SetButtonStates();
            }
        }

        private async Task StartDeleteAsync()
        {
            if (_scanResults is null || _scanResults.Count == 0)
            {
                AppendLog("没有可删除的空文件夹。");
                _phase = Phase.Idle;
                SetButtonStates();
                return;
            }

            var rootPath = pathTextBox.Text.Trim();

            _phase = Phase.Deleting;
            SetButtonStates();
            progressBar.Visible = true;
            statusLabel.Text = "正在删除…";

            _cts = new CancellationTokenSource();
            var progress = new Progress<string>(OnProgress);

            try
            {
                var result = await EmptyFolderService.DeleteAsync(_scanResults, rootPath, progress, _cts.Token);
                AppendLog($"已删除 {result.DeletedCount} 个空文件夹，跳过 {result.Skipped.Count} 个。");
            }
            catch (OperationCanceledException)
            {
                AppendLog("操作已取消。");
            }
            catch (Exception ex)
            {
                AppendLog($"删除出错：{ex.Message}");
            }
            finally
            {
                FlushLogBufferNow();
                _cts.Dispose();
                _cts = null;
                _scanResults = null;
                progressBar.Visible = false;
                statusLabel.Text = "";
                _phase = Phase.Idle;
                SetButtonStates();
            }
        }

        private void cancelButton_Click(object? sender, EventArgs e)
        {
            _cts?.Cancel();
        }

        private void OnProgress(string message)
        {
            if (message.StartsWith("FOUND:"))
            {
                var path = message[6..];
                _foundCount++;
                AppendLog(path);
                UpdateStatusWithThrottle();
            }
            else if (message.StartsWith("DELETED:"))
            {
                AppendLog($"已删除: {message[8..]}");
            }
            else if (message.StartsWith("SKIP:"))
            {
                var parts = message[5..].Split('|', 2);
                AppendLog($"[跳过] {parts[0]} — {(parts.Length > 1 ? parts[1] : "未知错误")}");
            }
        }

        /// <summary>
        /// 限制状态标签的更新频率，避免 UI 线程被高频刷新拖垮。
        /// 至少间隔 200ms 或计数变化超过 50 才更新一次。
        /// </summary>
        private void UpdateStatusWithThrottle()
        {
            var now = DateTime.UtcNow;
            var countDelta = _foundCount - _lastStatusUpdateCount;
            var timeDelta = (now - _lastStatusUpdateTime).TotalMilliseconds;

            if (timeDelta < 200 && countDelta < 50)
                return;

            _lastStatusUpdateCount = _foundCount;
            _lastStatusUpdateTime = now;
            statusLabel.Text = $"正在扫描… 发现 {_foundCount} 个空文件夹";
        }

        private void AppendLog(string text)
        {
            // 所有日志先写入缓冲区，由定时器批量刷新到 UI，
            // 避免高频调用 AppendText 阻塞 UI 线程。
            lock (_logBufferLock)
            {
                _logBuffer.Add(text);
                if (!_logFlushTimer.Enabled)
                    _logFlushTimer.Enabled = true;
            }
        }

        private void OnLogFlushTimerTick(object? sender, EventArgs e)
        {
            string[] batch;
            lock (_logBufferLock)
            {
                if (_logBuffer.Count == 0)
                {
                    _logFlushTimer.Enabled = false;
                    return;
                }
                batch = _logBuffer.ToArray();
                _logBuffer.Clear();
            }

            if (logTextBox.InvokeRequired)
            {
                logTextBox.BeginInvoke(() => FlushLogBatch(batch));
            }
            else
            {
                FlushLogBatch(batch);
            }
        }

        /// <summary>
        /// 将一批日志行一次性追加到 TextBox（必须在 UI 线程上调用）。
        /// </summary>
        private void FlushLogBatch(string[] batch)
        {
            var sb = new System.Text.StringBuilder();
            foreach (var line in batch)
                sb.AppendLine(line);
            logTextBox.AppendText(sb.ToString());
        }

        /// <summary>
        /// 强制将缓冲区中剩余的日志刷新到 UI。
        /// 在扫描/删除操作结束时调用，确保所有日志都显示出来。
        /// </summary>
        private void FlushLogBufferNow()
        {
            string[] batch;
            lock (_logBufferLock)
            {
                if (_logBuffer.Count == 0)
                    return;
                batch = _logBuffer.ToArray();
                _logBuffer.Clear();
                _logFlushTimer.Enabled = false;
            }

            if (logTextBox.InvokeRequired)
            {
                logTextBox.Invoke(() => FlushLogBatch(batch));
            }
            else
            {
                FlushLogBatch(batch);
            }
        }

        private void SetButtonStates()
        {
            switch (_phase)
            {
                case Phase.Idle:
                    scanDeleteButton.Text = "开始扫描";
                    scanDeleteButton.Enabled = true;
                    cancelButton.Enabled = false;
                    break;

                case Phase.Scanning:
                    scanDeleteButton.Enabled = false;
                    cancelButton.Enabled = true;
                    break;

                case Phase.PreviewReady:
                    scanDeleteButton.Text = "确认删除";
                    scanDeleteButton.Enabled = true;
                    cancelButton.Enabled = false;
                    break;

                case Phase.Deleting:
                    scanDeleteButton.Enabled = false;
                    cancelButton.Enabled = true;
                    break;
            }
        }

        private void actionPanel_Paint(object sender, PaintEventArgs e)
        {
        }

        private void progressPanel_Paint(object sender, PaintEventArgs e)
        {
        }

        private void logTextBox_TextChanged(object sender, EventArgs e)
        {
        }

        private void selectionPanel_Paint(object sender, PaintEventArgs e)
        {
        }
    }
}