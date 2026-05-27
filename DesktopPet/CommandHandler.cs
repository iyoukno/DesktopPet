using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Windows;

namespace DesktopPet;

public class CommandHandler
{
    private readonly Dictionary<string, string> _appMap;

    public IReadOnlyDictionary<string, string> AppMap => _appMap;

    public event Action<string>? CommandExecuted;
    public event Action<string>? CommandFailed;

    public CommandHandler()
    {
        _appMap = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
        {
            // Chinese -> English launch commands
            ["计算器"] = "calc.exe",
            ["打开计算器"] = "calc.exe",
            ["计算机"] = "calc.exe",
            ["记事本"] = "notepad.exe",
            ["打开记事本"] = "notepad.exe",
            ["画图"] = "mspaint.exe",
            ["打开画图"] = "mspaint.exe",
            ["浏览器"] = "start http",
            ["打开浏览器"] = "start http",
            ["命令提示符"] = "cmd.exe",
            ["打开命令提示符"] = "cmd.exe",
            ["终端"] = "wt.exe",
            ["打开终端"] = "wt.exe",
            ["控制面板"] = "control",
            ["打开控制面板"] = "control",
            ["任务管理器"] = "taskmgr.exe",
            ["打开任务管理器"] = "taskmgr.exe",
            ["设置"] = "ms-settings:",
            ["打开设置"] = "ms-settings:",
            ["关机"] = "shutdown /s /t 5",
            ["重启"] = "shutdown /r /t 5",
            ["音乐"] = "start wmplayer.exe",
            ["播放音乐"] = "start wmplayer.exe",
            ["截图"] = "SnippingTool.exe",
            ["打开截图"] = "SnippingTool.exe",
            ["帮助"] = "help_cmd",
            ["你好"] = "greeting",
            ["你是谁"] = "whoami",

            // English commands
            ["calculator"] = "calc.exe",
            ["notepad"] = "notepad.exe",
            ["paint"] = "mspaint.exe",
            ["browser"] = "start http",
            ["chrome"] = "start chrome",
            ["cmd"] = "cmd.exe",
            ["terminal"] = "wt.exe",
            ["task manager"] = "taskmgr.exe",
            ["settings"] = "ms-settings:",
            ["shutdown"] = "shutdown /s /t 5",
            ["restart"] = "shutdown /r /t 5",
            ["help"] = "help_cmd",
            ["hello"] = "greeting",
        };
    }

    public string? Execute(string command)
    {
        command = command.Trim().ToLowerInvariant();

        // Exact match first
        if (_appMap.TryGetValue(command, out var action))
        {
            return ExecuteAction(command, action);
        }

        // Partial match
        foreach (var (key, value) in _appMap)
        {
            if (command.Contains(key.ToLowerInvariant()) || key.ToLowerInvariant().Contains(command))
            {
                return ExecuteAction(key, value);
            }
        }

        // Try shell execute
        try
        {
            Process.Start(new ProcessStartInfo(command) { UseShellExecute = true });
            CommandExecuted?.Invoke($"🗔 尝试打开: {command}");
            return $"尝试打开: {command}";
        }
        catch (Exception)
        {
            CommandFailed?.Invoke($"❌ 未识别命令: {command}");
            return null;
        }
    }

    private string ExecuteAction(string originalCmd, string action)
    {
        switch (action)
        {
            case "help_cmd":
                var help = "可用命令:\n" + string.Join("\n", _appMap.Keys.OrderBy(k => k)
                    .Where(k => !k.Any(char.IsUpper) || k == k.ToLower())
                    .Distinct());
                return help;

            case "greeting":
                return "你好呀！我是你的桌面小助手 🐱 我可以帮你打开各种程序哦！";

            case "whoami":
                return "我是你的桌面小猫咪助手！我可以走路、坐下、眨眼，还能帮你打开程序~";

            default:
                try
                {
                    if (action.StartsWith("start "))
                    {
                        var url = action.Substring(6);
                        Process.Start(new ProcessStartInfo(url) { UseShellExecute = true });
                    }
                    else if (action.StartsWith("ms-settings:"))
                    {
                        Process.Start(new ProcessStartInfo(action) { UseShellExecute = true });
                    }
                    else if (action.StartsWith("shutdown") || action.StartsWith("restart"))
                    {
                        Process.Start(new ProcessStartInfo("shutdown", action.Contains("/s") ? "/s /t 5" : "/r /t 5")
                        { CreateNoWindow = true, UseShellExecute = false });
                    }
                    else
                    {
                        Process.Start(new ProcessStartInfo(action) { UseShellExecute = true });
                    }
                    CommandExecuted?.Invoke($"✅ 已打开: {originalCmd}");
                    return $"已打开 {originalCmd}!";
                }
                catch (Exception ex)
                {
                    CommandFailed?.Invoke($"❌ 打开失败: {originalCmd} - {ex.Message}");
                    return $"打开失败: {ex.Message}";
                }
        }
    }
}
