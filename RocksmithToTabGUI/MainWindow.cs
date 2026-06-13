using System;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Markup.Xaml;
using Avalonia.Platform.Storage;

namespace RocksmithToTabGUI;

public partial class MainWindow : Window
{
    private TextBox rocksmithFolder;
    private TextBox outputFolder;
    private ComboBox outputFormat;
    private TextBox fileNameTemplate;
    private ComboBox incrementalGeneration;

    public MainWindow()
    {
        InitializeComponent();

        rocksmithFolder = this.FindControl<TextBox>("RocksmithFolder");
        outputFolder = this.FindControl<TextBox>("OutputFolder");
        outputFormat = this.FindControl<ComboBox>("OutputFormat");
        fileNameTemplate = this.FindControl<TextBox>("FileNameTemplate");
        incrementalGeneration = this.FindControl<ComboBox>("IncrementalGeneration");

        Opened += MainWindow_Opened;
        Closing += MainWindow_Closing;
    }

    private void InitializeComponent()
    {
        AvaloniaXamlLoader.Load(this);
    }

    private async void MainWindow_Opened(object sender, EventArgs e)
    {
        var settings = Properties.Settings.Default;

        rocksmithFolder.Text = settings.RocksmithFolder;
        outputFolder.Text = settings.OutputFolder;
        fileNameTemplate.Text = settings.FileNameTemplate;
        outputFormat.SelectedIndex = Math.Clamp(settings.OutputFormat, 0, 2);
        incrementalGeneration.SelectedIndex = Math.Clamp(settings.IncrementalGeneration, 0, 1);

        if (string.IsNullOrWhiteSpace(rocksmithFolder.Text))
        {
            var rocksmithPath = RocksmithLocator.Rocksmith2014Folder();
            if (!string.IsNullOrWhiteSpace(rocksmithPath))
            {
                rocksmithFolder.Text = rocksmithPath;
            }
            else
            {
                await DialogHelper.ShowMessageAsync(
                    this,
                    "Rocksmith 2014 not found",
                    "I could not determine your Rocksmith 2014 installation directory. Please enter the location manually.");
            }
        }

        if (string.IsNullOrWhiteSpace(outputFolder.Text))
        {
            var myDocuments = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments);
            outputFolder.Text = Path.Combine(myDocuments, "RocksmithTabs");
        }
    }

    private void MainWindow_Closing(object sender, WindowClosingEventArgs e)
    {
        var settings = Properties.Settings.Default;

        settings.RocksmithFolder = rocksmithFolder.Text ?? string.Empty;
        settings.OutputFolder = outputFolder.Text ?? string.Empty;
        settings.FileNameTemplate = fileNameTemplate.Text ?? "{artist} - {title}";
        settings.OutputFormat = Math.Max(outputFormat.SelectedIndex, 0);
        settings.IncrementalGeneration = Math.Max(incrementalGeneration.SelectedIndex, 0);
        settings.Save();
    }

    private async void RocksmithFolderSelect_Click(object sender, RoutedEventArgs e)
    {
        var folders = await StorageProvider.OpenFolderPickerAsync(new FolderPickerOpenOptions
        {
            Title = "Select the folder where Rocksmith 2014 is installed",
            AllowMultiple = false
        });

        var selected = folders.FirstOrDefault();
        if (selected != null)
        {
            rocksmithFolder.Text = selected.TryGetLocalPath() ?? selected.Path.LocalPath;
        }
    }

    private async void OutputFolderSelect_Click(object sender, RoutedEventArgs e)
    {
        var folders = await StorageProvider.OpenFolderPickerAsync(new FolderPickerOpenOptions
        {
            Title = "Select the folder where the generated tabs should be saved",
            AllowMultiple = false
        });

        var selected = folders.FirstOrDefault();
        if (selected != null)
        {
            outputFolder.Text = selected.TryGetLocalPath() ?? selected.Path.LocalPath;
        }
    }

    private async void CreateTabs_Click(object sender, RoutedEventArgs e)
    {
        var songsPsarc = Path.Combine(rocksmithFolder.Text ?? string.Empty, "songs.psarc");
        if (!File.Exists(songsPsarc))
        {
            await DialogHelper.ShowMessageAsync(
                this,
                "Rocksmith 2014 path invalid",
                "Could not find songs.psarc file in the Rocksmith folder. Are you sure you provided the correct path to your Rocksmith 2014 installation directory?");
            return;
        }

        var fileFormats = new[] { "gp5", "gpx", "gpif" };
        var selectedFormatIndex = Math.Clamp(outputFormat.SelectedIndex, 0, fileFormats.Length - 1);

        var callProgram = new CallProgramWindow
        {
            RocksmithPath = rocksmithFolder.Text ?? string.Empty,
            OutputPath = outputFolder.Text ?? string.Empty,
            FileNameTemplate = fileNameTemplate.Text ?? "{artist} - {title}",
            FileFormat = fileFormats[selectedFormatIndex],
            OnlyNewFiles = incrementalGeneration.SelectedIndex == 1
        };

        await callProgram.ShowDialog(this);
    }
}
