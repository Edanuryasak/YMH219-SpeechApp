using System.Speech.Synthesis;

namespace SpeechApp.Services;

public enum TtsState { Idle, Speaking, Paused }

/// <summary>System.Speech SpeechSynthesizer sarmalayıcısı.</summary>
public sealed class TextToSpeechService : IDisposable
{
    private readonly SpeechSynthesizer _synth = new();

    public TtsState State { get; private set; } = TtsState.Idle;
    public event EventHandler? StateChanged;

    public TextToSpeechService()
    {
        try
        {
            _synth.SetOutputToDefaultAudioDevice();
        }
        catch (Exception)
        {
            // Ses çıkış cihazı yoksa uygulama yine de açılabilsin.
        }
        _synth.SpeakCompleted += (_, _) => SetState(TtsState.Idle);
    }

    public IReadOnlyList<string> Voices =>
        _synth.GetInstalledVoices().Where(v => v.Enabled).Select(v => v.VoiceInfo.Name).ToList();

    /// <summary>-10 ile 10 arası.</summary>
    public int Rate { get => _synth.Rate; set => _synth.Rate = Math.Clamp(value, -10, 10); }

    public int Volume { get => _synth.Volume; set => _synth.Volume = Math.Clamp(value, 0, 100); }

    public void SelectVoice(string name) => _synth.SelectVoice(name);

    public void Speak(string text)
    {
        if (string.IsNullOrWhiteSpace(text)) throw new ArgumentException("Okunacak metin boş.");
        Stop();
        _synth.SpeakAsync(text);
        SetState(TtsState.Speaking);
    }

    public void TogglePause()
    {
        if (State == TtsState.Speaking) { _synth.Pause(); SetState(TtsState.Paused); }
        else if (State == TtsState.Paused) { _synth.Resume(); SetState(TtsState.Speaking); }
    }

    public void Stop()
    {
        if (State == TtsState.Idle) return;
        if (State == TtsState.Paused) _synth.Resume();
        _synth.SpeakAsyncCancelAll();
        SetState(TtsState.Idle);
    }

    private void SetState(TtsState s)
    {
        State = s;
        StateChanged?.Invoke(this, EventArgs.Empty);
    }

    public void Dispose() => _synth.Dispose();
}
