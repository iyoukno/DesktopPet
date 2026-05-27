using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Speech.Recognition;
using System.Windows;

namespace DesktopPet;

public class SpeechService : IDisposable
{
    private SpeechRecognitionEngine? _engine;
    private bool _isListening;
    private readonly IReadOnlyDictionary<string, string> _commands;

    public event Action<string>? CommandRecognized;
    public event Action<string>? StatusChanged;
    public bool IsAvailable { get; private set; }
    public bool IsListening => _isListening;

    public SpeechService(IReadOnlyDictionary<string, string> commands)
    {
        _commands = commands;
        try
        {
            _engine = new SpeechRecognitionEngine(new CultureInfo("zh-CN"));
            IsAvailable = true;
        }
        catch
        {
            try
            {
                _engine = new SpeechRecognitionEngine(new CultureInfo("en-US"));
                IsAvailable = true;
            }
            catch
            {
                IsAvailable = false;
                StatusChanged?.Invoke("语音识别不可用");
            }
        }
    }

    public void Start()
    {
        if (_engine == null || _isListening) return;

        try
        {
            // Build grammar from commands
            var choices = new Choices();
            foreach (var key in _commands.Keys)
                choices.Add(key);

            var gb = new GrammarBuilder(choices);
            gb.Culture = _engine.RecognizerInfo.Culture;
            var grammar = new Grammar(gb);
            _engine.LoadGrammar(grammar);

            // Also load dictation for free text
            try { _engine.LoadGrammar(new DictationGrammar()); } catch { }

            _engine.SetInputToDefaultAudioDevice();
            _engine.SpeechRecognized += OnSpeechRecognized;
            _engine.RecognizeAsync(RecognizeMode.Multiple);

            _isListening = true;
            StatusChanged?.Invoke($"🎤 语音已启动 ({_engine.RecognizerInfo.Culture.Name})");
        }
        catch (Exception ex)
        {
            StatusChanged?.Invoke($"语音启动失败: {ex.Message}");
            IsAvailable = false;
        }
    }

    public void Stop()
    {
        if (_engine == null || !_isListening) return;
        try
        {
            _engine.RecognizeAsyncStop();
            _isListening = false;
            StatusChanged?.Invoke("语音已停止");
        }
        catch { }
    }

    private void OnSpeechRecognized(object? sender, SpeechRecognizedEventArgs e)
    {
        var text = e.Result.Text;
        var confidence = e.Result.Confidence;
        if (confidence < 0.3) return;

        Application.Current.Dispatcher.Invoke(() =>
        {
            CommandRecognized?.Invoke(text);
        });
    }

    public void Dispose()
    {
        Stop();
        _engine?.Dispose();
        _engine = null;
    }
}
