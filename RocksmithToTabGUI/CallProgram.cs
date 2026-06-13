using System;
using System.Diagnostics;
using System.IO;
using System.Linq;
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

    public CallProgramWindow()
    {
        InitializeComponent();

        totalProgress = this.FindControl<ProgressBar>("TotalProgress");
        fileProgress = this.FindControl<ProgressBar>("FileProgress");
        currentFileLabel = this.FindControl<TextBlock>("CurrentFileLabel");
        cancelProcess = this.FindControl<Button>("CancelProcess");
        consoleOutput = this.FindControl<TextBox>("ConsoleOutput");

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
        if (process != null)
        {
            try
            {
                if (!process.HasExited)
                {
                    process.Kill();
                }
            }
            catch (InvalidOperationException)
            {
                // Process already exited.
            }

            process.Dispose();
            process = null;
        }
    }

    private void StartProcess()
    {
        var officialSongs = Path.Combine(RocksmithPath, "songs.psarc");
        var dlcPath = Path.Combine(RocksmithPath, "dlc");
        var programPath = Path.Combine(AppContext.BaseDirectory, "RocksmithToTab.exe");
        var filesToProcess = $"\"{officialSongs}\" \"{dlcPath}\"";
        var incremental = OnlyNewFiles ? "-i" : string.Empty;

        process = new Process
        {
            StartInfo = new ProcessStartInfo
            {
                UseShellExecute = false,
                CreateNoWindow = true,
                RedirectStandardError = true,
                RedirectStandardOutput = true,
                FileName = programPath,
                Arguments = $"-f {FileFormat} -o \"{OutputPath}\" -n \"{FileNameTemplate}\" -r {incremental} {filesToProcess}"
            },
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
        Dispatcher.UIThread.Post(() =>
        {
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

        Dispatcher.UIThread.Post(() => AddOutput(e.Data));
    }

    private void AddOutput(string output)
    {
        consoleOutput.Text = (consoleOutput.Text ?? string.Empty) + output + Environment.NewLine;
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
        Close();
    }
}
