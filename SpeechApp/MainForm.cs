using System.Globalization;
using SpeechApp.Services;

namespace SpeechApp;

public class MainForm : Form
{
    private readonly TextToSpeechService _tts = new();
    private readonly SpeechToTextService _stt = new();

    // TTS
    private readonly RichTextBox _txtTts = new() { Dock = DockStyle.Fill, Font = new Font("Segoe UI", 11) };
    private readonly Button _btnSpeak = new() { Text = "▶ Oku", AutoSize = true };
    private readonly Button _btnPause = new() { Text = "⏸ Duraklat", AutoSize = true };
    private readonly Button _btnStopTts = new() { Text = "■ Durdur", AutoSize = true };
    private readonly Button _btnClearTts = new() { Text = "Temizle", AutoSize = true };
    private readonly ComboBox _cmbVoice = new() { DropDownStyle = ComboBoxStyle.DropDownList, Width = 230 };
    private readonly TrackBar _trkRate = new() { Minimum = -10, Maximum = 10, Value = 0, Width = 140, TickFrequency = 5 };

    // STT
    private readonly RichTextBox _txtStt = new() { Dock = DockStyle.Fill, Font = new Font("Segoe UI", 11), ReadOnly = true };
    private readonly ListBox _lstResults = new() { Dock = DockStyle.Right, Width = 330 };
    private readonly Button _btnListen = new() { Text = "🎤 Dinlemeye Başla", AutoSize = true };
    private readonly Button _btnStopStt = new() { Text = "■ Durdur", AutoSize = true };
    private readonly Button _btnClearStt = new() { Text = "Temizle", AutoSize = true };
    private readonly Button _btnSaveStt = new() { Text = "Kaydet (.txt)", AutoSize = true };
    private readonly ComboBox _cmbCulture = new() { DropDownStyle = ComboBoxStyle.DropDownList, Width = 110 };
    private readonly Label _lblHypothesis = new() { Dock = DockStyle.Bottom, Height = 24, ForeColor = Color.Gray };

    private readonly ToolStripStatusLabel _status = new() { Font = new Font("Segoe UI", 10, FontStyle.Bold) };

    public MainForm()
    {
        Text = "YMH219 - Speech-to-Text & Text-to-Speech";
        ClientSize = new Size(900, 640);
        StartPosition = FormStartPosition.CenterScreen;
        Font = new Font("Segoe UI", 10);

        var split = new SplitContainer { Dock = DockStyle.Fill, Orientation = Orientation.Horizontal };
        split.Panel1.Controls.Add(BuildTtsPanel());
        split.Panel2.Controls.Add(BuildSttPanel());
        var strip = new StatusStrip();
        strip.Items.Add(_status);
        Controls.Add(split);
        Controls.Add(strip);

        Load += (_, _) => split.SplitterDistance = 290;
        WireEvents();
        LoadVoicesAndCultures();
        UpdateStatus();
    }

    private Control BuildTtsPanel()
    {
        var box = new GroupBox { Text = "Text-to-Speech (Metni Sesli Oku)", Dock = DockStyle.Fill, Padding = new Padding(8) };
        var bar = new FlowLayoutPanel { Dock = DockStyle.Bottom, Height = 52 };
        bar.Controls.AddRange(new Control[]
        {
            _btnSpeak, _btnPause, _btnStopTts, _btnClearTts,
            new Label { Text = "Ses:", AutoSize = true, Margin = new Padding(10, 8, 0, 0) }, _cmbVoice,
            new Label { Text = "Hız:", AutoSize = true, Margin = new Padding(10, 8, 0, 0) }, _trkRate
        });
        _txtTts.Text = "Merhaba! Bu metin Nesne Tabanlı Programlama dersi için sesli okunuyor.";
        box.Controls.Add(_txtTts);
        box.Controls.Add(bar);
        return box;
    }

    private Control BuildSttPanel()
    {
        var box = new GroupBox { Text = "Speech-to-Text (Konuşmayı Metne Çevir)", Dock = DockStyle.Fill, Padding = new Padding(8) };
        var bar = new FlowLayoutPanel { Dock = DockStyle.Bottom, Height = 44 };
        bar.Controls.AddRange(new Control[]
        {
            new Label { Text = "Dil:", AutoSize = true, Margin = new Padding(0, 8, 0, 0) }, _cmbCulture,
            _btnListen, _btnStopStt, _btnClearStt, _btnSaveStt
        });
        box.Controls.Add(_txtStt);
        box.Controls.Add(_lstResults);
        box.Controls.Add(_lblHypothesis);
        box.Controls.Add(bar);
        return box;
    }

    private void WireEvents()
    {
        _btnSpeak.Click += (_, _) =>
        {
            try { _tts.Speak(_txtTts.Text); }
            catch (Exception ex) { ShowError("Metin okunamadı", ex.Message); }
        };
        _btnPause.Click += (_, _) => _tts.TogglePause();
        _btnStopTts.Click += (_, _) => _tts.Stop();
        _btnClearTts.Click += (_, _) => { _tts.Stop(); _txtTts.Clear(); };
        _cmbVoice.SelectedIndexChanged += (_, _) =>
        {
            try { if (_cmbVoice.SelectedItem is string v) _tts.SelectVoice(v); }
            catch (Exception ex) { ShowError("Ses seçilemedi", ex.Message); }
        };
        _trkRate.ValueChanged += (_, _) => _tts.Rate = _trkRate.Value;
        _tts.StateChanged += (_, _) => UI(UpdateStatus);

        _btnListen.Click += (_, _) =>
        {
            if (_cmbCulture.SelectedItem is CultureInfo c) _stt.Start(c);
            else ShowError("Konuşma tanıma", "Bilgisayarda yüklü konuşma tanıma dili bulunamadı.\n" +
                "Ayarlar > Saat ve Dil > Konuşma bölümünden bir konuşma tanıma dili (ör. English US) yükleyin.");
        };
        _btnStopStt.Click += (_, _) => _stt.Stop();
        _btnClearStt.Click += (_, _) => { _txtStt.Clear(); _lstResults.Items.Clear(); };
        _btnSaveStt.Click += (_, _) => SaveStt();
        _stt.Recognized += (_, r) => UI(() =>
        {
            _txtStt.AppendText(r.Text + " ");
            _lstResults.Items.Add($"[{r.Time:HH:mm:ss}] ({r.Confidence:P0}) {r.Text}");
            _lstResults.TopIndex = _lstResults.Items.Count - 1;
            _lblHypothesis.Text = "";
        });
        _stt.Hypothesis += (_, h) => UI(() => _lblHypothesis.Text = "Algılanıyor: " + h);
        _stt.Error += (_, msg) => UI(() => ShowError("Konuşma tanıma hatası", msg));
        _stt.StateChanged += (_, _) => UI(UpdateStatus);

        FormClosing += (_, _) => { _stt.Stop(); _tts.Stop(); _stt.Dispose(); _tts.Dispose(); };
    }

    private void LoadVoicesAndCultures()
    {
        try
        {
            foreach (var v in _tts.Voices) _cmbVoice.Items.Add(v);
            if (_cmbVoice.Items.Count > 0) _cmbVoice.SelectedIndex = 0;
        }
        catch (Exception ex) { ShowError("Ses motoru", ex.Message); }

        try
        {
            foreach (var c in SpeechToTextService.InstalledCultures) _cmbCulture.Items.Add(c);
            _cmbCulture.DisplayMember = nameof(CultureInfo.Name);
            if (_cmbCulture.Items.Count > 0) _cmbCulture.SelectedIndex = 0;
        }
        catch (Exception ex) { ShowError("Konuşma tanıma", ex.Message); }
    }

    private void UpdateStatus()
    {
        string tts = _tts.State switch
        {
            TtsState.Speaking => "🔊 Okunuyor",
            TtsState.Paused => "⏸ Duraklatıldı",
            _ => "TTS: Beklemede"
        };
        string stt = _stt.IsListening ? "🎤 DİNLENİYOR" : "STT: Beklemede";
        _status.Text = $"{tts}   |   {stt}";
        _status.ForeColor = _stt.IsListening ? Color.Firebrick : _tts.State != TtsState.Idle ? Color.SeaGreen : Color.DimGray;

        _btnPause.Text = _tts.State == TtsState.Paused ? "▶ Devam" : "⏸ Duraklat";
        _btnPause.Enabled = _btnStopTts.Enabled = _tts.State != TtsState.Idle;
        _btnListen.Enabled = !_stt.IsListening;
        _btnStopStt.Enabled = _stt.IsListening;
        _btnListen.BackColor = _stt.IsListening ? Color.MistyRose : SystemColors.Control;
    }

    private void SaveStt()
    {
        if (_lstResults.Items.Count == 0) { MessageBox.Show("Kaydedilecek metin yok."); return; }
        using var dlg = new SaveFileDialog { Filter = "Metin dosyası|*.txt", FileName = $"konusma_{DateTime.Now:yyyyMMdd_HHmm}.txt" };
        if (dlg.ShowDialog(this) != DialogResult.OK) return;
        try { File.WriteAllLines(dlg.FileName, _lstResults.Items.Cast<object>().Select(o => o.ToString()!)); }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException) { ShowError("Kaydetme hatası", ex.Message); }
    }

    private void ShowError(string title, string msg) =>
        MessageBox.Show(this, msg, title, MessageBoxButtons.OK, MessageBoxIcon.Error);

    private void UI(Action a)
    {
        if (IsDisposed) return;
        if (InvokeRequired) BeginInvoke(a); else a();
    }
}
