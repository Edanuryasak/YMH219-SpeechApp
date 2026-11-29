using System.Globalization;
using System.Speech.Recognition;

namespace SpeechApp.Services;

public record RecognitionResult(DateTime Time, string Text, float Confidence);

/// <summary>
/// System.Speech SpeechRecognitionEngine sarmalayıcısı. Windows'ta yüklü konuşma tanıma
/// dillerini kullanır (genellikle en-US). Dikte grameri ile serbest konuşma tanınır.
/// </summary>
public sealed class SpeechToTextService : IDisposable
{
    private SpeechRecognitionEngine? _engine;

    public bool IsListening { get; private set; }

    public event EventHandler<RecognitionResult>? Recognized;
    public event EventHandler<string>? Hypothesis;
    public event EventHandler<string>? Error;
    public event EventHandler? StateChanged;

    public static IReadOnlyList<CultureInfo> InstalledCultures =>
        SpeechRecognitionEngine.InstalledRecognizers().Select(r => r.Culture).ToList();

    public void Start(CultureInfo culture)
    {
        if (IsListening) return;
        try
        {
            _engine?.Dispose();
            _engine = new SpeechRecognitionEngine(culture);
            _engine.LoadGrammar(new DictationGrammar());
            _engine.SpeechRecognized += (_, e) =>
                Recognized?.Invoke(this, new RecognitionResult(DateTime.Now, e.Result.Text, e.Result.Confidence));
            _engine.SpeechHypothesized += (_, e) => Hypothesis?.Invoke(this, e.Result.Text);
            _engine.SetInputToDefaultAudioDevice(); // Mikrofon yoksa InvalidOperationException
            _engine.RecognizeAsync(RecognizeMode.Multiple);
            IsListening = true;
            StateChanged?.Invoke(this, EventArgs.Empty);
        }
        catch (InvalidOperationException ex)
        {
            Cleanup();
            Error?.Invoke(this, "Mikrofon bulunamadı veya kullanılamıyor.\n" + ex.Message);
        }
        catch (ArgumentException ex)
        {
            Cleanup();
            Error?.Invoke(this, $"'{culture.Name}' dili için konuşma tanıyıcı yüklü değil.\n" + ex.Message);
        }
        catch (Exception ex)
        {
            Cleanup();
            Error?.Invoke(this, "Konuşma tanıma servisi başlatılamadı.\n" + ex.Message);
        }
    }

    public void Stop()
    {
        if (!IsListening || _engine == null) return;
        _engine.RecognizeAsyncCancel();
        Cleanup();
    }

    private void Cleanup()
    {
        IsListening = false;
        StateChanged?.Invoke(this, EventArgs.Empty);
    }

    public void Dispose() => _engine?.Dispose();
}
