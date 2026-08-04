using System;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Markup.Xaml;
using Avalonia.Threading;

namespace RocksmithToTabGUI;

public partial class CallProgramWindow : Window
{
    public string RocksmithPath { get; set; } = string.Empty;
    public string OutputPath { get; set; } = string.Empty;
    public string FileNameTemplate { get; set; } = string.Empty;
    public string FileFormat { get; set; } = "gp5";
    public bool OnlyNewFiles { get; set; }

    private ProgressBar totalProgress;
    private ProgressBar fileProgress;
    private TextBlock currentFileLabel;
    private Button cancelProcess;
    private TextBox consoleOutput;
    private Process process;
    private bool cancellationRequested;
    private readonly StringBuilder outputBuffer = new StringBuilder();
    private readonly object outputBufferLock = new object();
    private readonly DispatcherTimer outputFlushTimer;

    public CallProgramWindow()
    {
        InitializeComponent();

        totalProgress = this.FindControl<ProgressBar>("TotalProgress");
        fileProgress = this.FindControl<ProgressBar>("FileProgress");
        currentFileLabel = this.FindControl<TextBlock>("CurrentFileLabel");
        cancelProcess = this.FindControl<Button>("CancelProcess");
        consoleOutput = this.FindControl<TextBox>("ConsoleOutput");

        outputFlushTimer = new DispatcherTimer
        {
            Interval = TimeSpan.FromMilliseconds(100)
        };
        outputFlushTimer.Tick += OutputFlushTimer_Tick;
        outputFlushTimer.Start();

        Opened += OnOpened;
        Closing += OnClosing;
    }

    private void InitializeComponent()
    {
        AvaloniaXamlLoader.Load(this);
    }

    private void OnOpened(object sender, EventArgs e)
    {
        StartProcess();
    }

    private void OnClosing(object sender, WindowClosingEventArgs e)
    {
        outputFlushTimer.Stop();
        TerminateProcess();
    }

    private void StartProcess()
    {
        var officialSongs = Path.Combine(RocksmithPath, "songs.psarc");
        var dlcPath = Path.Combine(RocksmithPath, "dlc");
        var filesToProcess = $"\"{officialSongs}\" \"{dlcPath}\"";
        var incremental = OnlyNewFiles ? "-i" : string.Empty;

        var startInfo = new ProcessStartInfo
        {
            UseShellExecute = false,
            CreateNoWindow = true,
            RedirectStandardError = true,
            RedirectStandardOutput = true,
            Arguments = $"-f {FileFormat} -o \"{OutputPath}\" -n \"{FileNameTemplate}\" -r {incremental} {filesToProcess}"
        };

        if (RuntimeInformation.IsOSPlatform(OSPlatform.Windows))
        {
            startInfo.FileName = Path.Combine(AppContext.BaseDirectory, "RocksmithToTab.exe");
        }
        else
        {
            var dllPath = Path.Combine(AppContext.BaseDirectory, "RocksmithToTab.dll");
            startInfo.FileName = "dotnet";
            startInfo.Arguments = $"\"{dllPath}\" {startInfo.Arguments}";
        }

        process = new Process
        {
            StartInfo = startInfo,
            EnableRaisingEvents = true
        };

        process.OutputDataReceived += Process_OutputDataReceived;
        process.ErrorDataReceived += Process_OutputDataReceived;
        process.Exited += Process_Exited;

        process.Start();
        process.BeginOutputReadLine();
        process.BeginErrorReadLine();
    }

    private void Process_Exited(object sender, EventArgs e)
    {
        if (cancellationRequested)
        {
            Dispatcher.UIThread.Post(() =>
            {
                cancelProcess.IsEnabled = true;
                cancelProcess.Content = "Close";
                currentFileLabel.Text = "Canceled.";
                Title = "Converting tabs... Canceled.";
            });
            return;
        }

        Dispatcher.UIThread.Post(() =>
        {
            cancelProcess.IsEnabled = true;
            cancelProcess.Content = "Close";
            currentFileLabel.Text = "All done :)";
            Title = "Converting tabs... Done.";
        });

        try
        {
            Process.Start(new ProcessStartInfo
            {
                FileName = OutputPath,
                UseShellExecute = true
            });
        }
        catch (Exception)
        {
            // Ignore folder-open errors.
        }
    }

    private void Process_OutputDataReceived(object sender, DataReceivedEventArgs e)
    {
        if (e.Data == null)
        {
            return;
        }

        lock (outputBufferLock)
        {
            outputBuffer.AppendLine(e.Data);
        }
    }

    private void OutputFlushTimer_Tick(object sender, EventArgs e)
    {
        if (cancellationRequested)
        {
            return;
        }

        string bufferedOutput;
        lock (outputBufferLock)
        {
            if (outputBuffer.Length == 0)
            {
                return;
            }

            bufferedOutput = outputBuffer.ToString();
            outputBuffer.Clear();
        }

        foreach (var line in bufferedOutput.Split(new[] { Environment.NewLine }, StringSplitOptions.RemoveEmptyEntries))
        {
            AddOutput(line);
        }
    }

    private void AddOutput(string output)
    {
        var currentText = consoleOutput.Text ?? string.Empty;
        var nextText = currentText + output + Environment.NewLine;
        if (nextText.Length > 20000)
        {
            nextText = nextText.Substring(nextText.Length - 20000);
        }

        consoleOutput.Text = nextText;
        consoleOutput.CaretIndex = consoleOutput.Text?.Length ?? 0;

        if (output.Length == 0 || (output[0] != '[' && output[0] != '('))
        {
            return;
        }

        var words = output.Split(' ');
        if (words.Length == 0)
        {
            return;
        }

        var progress = words[0].Substring(1, words[0].Length - 2);
        var progressParts = progress.Split('/');
        if (progressParts.Length != 2)
        {
            return;
        }

        if (!int.TryParse(progressParts[0], out var progressNom) || !int.TryParse(progressParts[1], out var progressDenom))
        {
            return;
        }

        if (output[0] == '[')
        {
            totalProgress.Maximum = progressDenom;
            totalProgress.Value = progressNom;

            if (words.Length >= 4)
            {
                var name = string.Join(" ", words.Skip(3).Take(words.Length - 4));
                currentFileLabel.Text = "Converting " + name;
            }
        }
        else
        {
            fileProgress.Maximum = progressDenom;
            fileProgress.Value = progressNom;
        }
    }

    private void CancelProcess_Click(object sender, RoutedEventArgs e)
    {
        if (cancellationRequested)
        {
            Close();
            return;
        }

        if (process == null)
        {
            Close();
            return;
        }

        cancellationRequested = true;
        FlushBufferedOutput();
        cancelProcess.IsEnabled = false;
        cancelProcess.Content = "Canceling...";
        currentFileLabel.Text = "Canceling...";
        Title = "Converting tabs... Canceling.";

        TerminateProcess();

        // Ensure the dialog can always be closed even if Exited was not raised.
        cancelProcess.IsEnabled = true;
        cancelProcess.Content = "Close";
        currentFileLabel.Text = "Canceled.";
        Title = "Converting tabs... Canceled.";
    }

    private void FlushBufferedOutput()
    {
        string bufferedOutput;
        lock (outputBufferLock)
        {
            if (outputBuffer.Length == 0)
            {
                return;
            }

            bufferedOutput = outputBuffer.ToString();
            outputBuffer.Clear();
        }

        foreach (var line in bufferedOutput.Split(new[] { Environment.NewLine }, StringSplitOptions.RemoveEmptyEntries))
        {
            AddOutput(line);
        }
    }

    private void TerminateProcess()
    {
        if (process == null)
        {
            return;
        }

        try
        {
            if (!process.HasExited)
            {
                process.Kill(entireProcessTree: true);
            }
        }
        catch (InvalidOperationException)
        {
            // Process already exited.
        }
        catch (Exception)
        {
            // Ignore termination errors while closing/canceling.
        }
        finally
        {
            process.Dispose();
            process = null;
        }
    }
}
