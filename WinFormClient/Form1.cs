using System.Text.Json;
using System.Diagnostics;

namespace WinFormClient;

public partial class Form1 : Form
{
    private readonly HttpClient _httpClient = new();
    private const string API_URL = "http://localhost:8000";
    private Process? _serverProcess;
    private bool _isServerRunning = false;

    public Form1()
    {
        InitializeComponent();
        _httpClient.Timeout = TimeSpan.FromSeconds(10);
        CheckServerStatusAsync();

        // 프로그램 종료 시 서버 정지
        this.FormClosing += (s, e) => StopServerIfRunning();
    }

    private void StopServerIfRunning()
    {
        if (_isServerRunning && _serverProcess != null && !_serverProcess.HasExited)
        {
            try
            {
                _serverProcess.Kill();
                _serverProcess.WaitForExit(2000);
            }
            catch { }
        }
    }

    private async void CheckServerStatusAsync()
    {
        try
        {
            var response = await _httpClient.GetAsync($"{API_URL}/health");
            if (response.IsSuccessStatusCode)
            {
                lblServerStatus.Text = "✅ 연결됨";
                lblServerStatus.ForeColor = System.Drawing.Color.Green;
            }
            else
            {
                lblServerStatus.Text = "❌ 오류";
                lblServerStatus.ForeColor = System.Drawing.Color.Red;
            }
        }
        catch
        {
            lblServerStatus.Text = "❌ 연결 안 됨";
            lblServerStatus.ForeColor = System.Drawing.Color.Red;
        }
    }

    private async void BtnSearch_Click(object? sender, EventArgs e)
    {
        string searchText = textSearchInput.Text?.Trim() ?? "";
        if (string.IsNullOrEmpty(searchText))
        {
            MessageBox.Show("검색할 문장을 입력하세요.", "경고");
            return;
        }

        dataGridResults.Rows.Clear();

        if (listBoxSentences.Items.Count == 0)
        {
            MessageBox.Show("비교할 문장이 없습니다.", "경고");
            return;
        }

        var results = new List<(string text, double similarity)>();

        foreach (var item in listBoxSentences.Items)
        {
            string compareText = item?.ToString() ?? "";
            double similarity = await GetSimilarityAsync(searchText, compareText);
            results.Add((compareText, similarity));
        }

        results = results.OrderByDescending(r => r.similarity).ToList();

        foreach (var (text, similarity) in results)
        {
            string barVisualization = CreateProgressBar(similarity);
            dataGridResults.Rows.Add(text, similarity.ToString("F4"), barVisualization);
        }
    }

    private async Task<double> GetSimilarityAsync(string text1, string text2)
    {
        try
        {
            var payload = new { text1, text2 };
            var jsonContent = new StringContent(
                JsonSerializer.Serialize(payload),
                System.Text.Encoding.UTF8,
                "application/json");

            var response = await _httpClient.PostAsync($"{API_URL}/similarity", jsonContent);

            if (response.IsSuccessStatusCode)
            {
                var content = await response.Content.ReadAsStringAsync();
                using (JsonDocument doc = JsonDocument.Parse(content))
                {
                    if (doc.RootElement.TryGetProperty("similarity", out var simValue))
                    {
                        return simValue.GetDouble();
                    }
                }
            }
        }
        catch (Exception ex)
        {
            MessageBox.Show($"API 오류: {ex.Message}", "오류");
        }

        return 0.0;
    }

    private string CreateProgressBar(double similarity)
    {
        int filledLength = (int)(similarity * 20);
        string filled = new string('█', filledLength);
        string empty = new string('░', 20 - filledLength);
        return $"{filled}{empty} {similarity:F2}";
    }

    private void BtnAddSentence_Click(object? sender, EventArgs e)
    {
        using (var form = new InputForm())
        {
            if (form.ShowDialog() == DialogResult.OK)
            {
                if (!string.IsNullOrWhiteSpace(form.InputText))
                {
                    listBoxSentences.Items.Add(form.InputText);
                }
            }
        }
    }

    private void BtnRemoveSentence_Click(object? sender, EventArgs e)
    {
        if (listBoxSentences.SelectedIndex >= 0)
        {
            listBoxSentences.Items.RemoveAt(listBoxSentences.SelectedIndex);
        }
        else
        {
            MessageBox.Show("삭제할 문장을 선택하세요.", "경고");
        }
    }

    private void BtnStartServer_Click(object? sender, EventArgs e)
    {
        if (_isServerRunning)
        {
            MessageBox.Show("서버가 이미 실행 중입니다.", "정보");
            return;
        }

        try
        {
            // main.py의 절대 경로 (d:\work_web\SMHUGF1\main.py)
            string scriptPath = @"d:\work_web\SMHUGF1\main.py";
            string workingDir = @"d:\work_web\SMHUGF1";

            if (!File.Exists(scriptPath))
            {
                MessageBox.Show($"main.py를 찾을 수 없습니다:\n{scriptPath}", "오류");
                return;
            }

            _serverProcess = new Process
            {
                StartInfo = new ProcessStartInfo
                {
                    FileName = "python",
                    Arguments = scriptPath,
                    UseShellExecute = false,
                    RedirectStandardOutput = true,
                    RedirectStandardError = true,
                    CreateNoWindow = true,
                    WorkingDirectory = workingDir
                }
            };

            if (!_serverProcess.Start())
            {
                MessageBox.Show("서버 프로세스를 시작할 수 없습니다.", "오류");
                return;
            }

            _isServerRunning = true;
            lblServerStatus.Text = "✅ 서버 실행 중...";
            lblServerStatus.ForeColor = System.Drawing.Color.Green;

            // 서버 오류 확인 (2초 대기)
            System.Threading.Thread.Sleep(2000);

            if (_serverProcess.HasExited)
            {
                string errorOutput = _serverProcess.StandardError.ReadToEnd();
                string output = _serverProcess.StandardOutput.ReadToEnd();
                MessageBox.Show($"서버가 실행되지 못했습니다.\n\n오류:\n{errorOutput}\n\n출력:\n{output}", "오류");
                _isServerRunning = false;
                lblServerStatus.Text = "❌ 시작 실패";
                lblServerStatus.ForeColor = System.Drawing.Color.Red;
                return;
            }

            System.Threading.Thread.Sleep(2000);
            CheckServerStatusAsync();
        }
        catch (Exception ex)
        {
            MessageBox.Show($"서버 시작 실패:\n{ex.Message}", "오류");
            _isServerRunning = false;
            lblServerStatus.Text = "❌ 시작 실패";
            lblServerStatus.ForeColor = System.Drawing.Color.Red;
        }
    }

    private void BtnStopServer_Click(object? sender, EventArgs e)
    {
        if (!_isServerRunning || _serverProcess == null)
        {
            MessageBox.Show("실행 중인 서버가 없습니다.", "정보");
            return;
        }

        try
        {
            _serverProcess.Kill();
            _serverProcess.WaitForExit();
            _isServerRunning = false;
            lblServerStatus.Text = "❌ 서버 중지됨";
            lblServerStatus.ForeColor = System.Drawing.Color.Red;
            MessageBox.Show("서버가 중지되었습니다.", "정보");
        }
        catch (Exception ex)
        {
            MessageBox.Show($"서버 중지 실패: {ex.Message}", "오류");
        }
    }
}
