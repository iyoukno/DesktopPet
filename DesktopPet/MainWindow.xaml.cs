using System;
using System.Windows;
using System.Windows.Input;
using System.Windows.Media;

namespace DesktopPet;

public partial class MainWindow : Window
{
    private readonly PetRenderer _pet;
    private readonly AnimationController _anim;
    private readonly CommandHandler _commands;
    private readonly SpeechService _speech;
    public MainWindow()
    {
        InitializeComponent();

        // Pet renderer
        _pet = new PetRenderer(PetCanvas, 0.95);
        _pet.AddToCanvas();

        // Animation controller
        _anim = new AnimationController(_pet);
        _anim.StateChanged += OnPetStateChanged;
        _anim.Start();

        // Command handler
        _commands = new CommandHandler();
        _commands.CommandExecuted += msg => UpdateStatus(msg);
        _commands.CommandFailed += msg => UpdateStatus(msg);

        // Speech service
        _speech = new SpeechService(_commands.AppMap);
        _speech.CommandRecognized += OnSpeechCommand;
        _speech.StatusChanged += UpdateStatus;

        if (_speech.IsAvailable)
            _speech.Start();

        // Position: bottom-right of screen
        var screenW = SystemParameters.PrimaryScreenWidth;
        var screenH = SystemParameters.PrimaryScreenHeight;
        Left = screenW - Width - 20;
        Top = screenH - Height - 60;
    }

    private void OnPetStateChanged(PetState state)
    {
        var emoji = state switch
        {
            PetState.Idle => "😺",
            PetState.Walking => "🚶",
            PetState.Sitting => "😽",
            PetState.Waving => "👋",
            PetState.Happy => "😸",
            _ => "😺"
        };
        UpdateStatus($"{emoji} {state}");
    }

    private void OnSpeechCommand(string command)
    {
        UpdateStatus($"🎤 听到: {command}");
        var result = _commands.Execute(command);
        if (result != null && result.StartsWith("已打开"))
            _anim.SetState(PetState.Happy);
        else if (result != null)
            _anim.SetState(PetState.Waving);
    }

    private void ProcessInput(string text)
    {
        if (string.IsNullOrWhiteSpace(text)) return;
        InputBox.Clear();
        UpdateStatus($"💬 {text}");

        var result = _commands.Execute(text);
        if (result == null)
        {
            // Try as direct app launch
            result = _commands.Execute($"打开{text}");
        }

        if (result != null && result.StartsWith("已打开"))
            _anim.SetState(PetState.Happy);
        else if (result != null)
            _anim.SetState(PetState.Waving);
    }

    private void UpdateStatus(string msg)
    {
        if (!Dispatcher.CheckAccess())
        {
            Dispatcher.Invoke(() => UpdateStatus(msg));
            return;
        }
        StatusText.Text = msg;
    }

    // --- Event handlers ---

    private void Window_MouseDown(object sender, MouseButtonEventArgs e)
    {
        if (e.ChangedButton == MouseButton.Left)
            DragMove();
    }

    private void InputBox_KeyDown(object sender, KeyEventArgs e)
    {
        if (e.Key == Key.Enter)
        {
            ProcessInput(InputBox.Text);
            e.Handled = true;
        }
    }

    private void InputBox_TextChanged(object sender, System.Windows.Controls.TextChangedEventArgs e)
    {
        // Keep focus
    }

    private void SendBtn_Click(object sender, RoutedEventArgs e)
    {
        ProcessInput(InputBox.Text);
    }

    private void Window_KeyDown(object sender, KeyEventArgs e)
    {
        if (e.Key == Key.F5)
        {
            if (_speech.IsListening)
            {
                _speech.Stop();
                UpdateStatus("🔇 语音已关闭");
            }
            else
            {
                _speech.Start();
            }
            e.Handled = true;
        }
        if (e.Key == Key.Escape)
        {
            Close();
        }
    }

    // --- Context menu ---

    private void ToggleSpeech_Click(object sender, RoutedEventArgs e)
    {
        if (_speech.IsListening) _speech.Stop();
        else _speech.Start();
    }

    private void ResetPosition_Click(object sender, RoutedEventArgs e)
    {
        var screenW = SystemParameters.PrimaryScreenWidth;
        var screenH = SystemParameters.PrimaryScreenHeight;
        Left = screenW - Width - 20;
        Top = screenH - Height - 60;
    }

    private void About_Click(object sender, RoutedEventArgs e)
    {
        MessageBox.Show("桌面小助手 v1.0\n\n" +
            "一只会走路、坐下、眨眼的桌面小猫咪 🐱\n\n" +
            "💬 输入命令打开程序\n" +
            "🎤 F5 切换语音识别\n" +
            "🖱 拖拽移动位置\n" +
            "📋 右键显示菜单\n\n" +
            "支持: 计算器, 记事本, 画图, 浏览器, CMD等",
            "关于", MessageBoxButton.OK, MessageBoxImage.Information);
    }

    private void Exit_Click(object sender, RoutedEventArgs e)
    {
        _speech.Dispose();
        _anim.Stop();
        Close();
    }

    protected override void OnClosed(EventArgs e)
    {
        _speech.Dispose();
        _anim.Stop();
        base.OnClosed(e);
    }
}
