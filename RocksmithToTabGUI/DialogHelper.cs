using System.Threading.Tasks;
using Avalonia.Controls;

namespace RocksmithToTabGUI;

internal static class DialogHelper
{
    public static Task ShowMessageAsync(Window owner, string title, string message)
    {
        var okButton = new Button
        {
            Content = "OK",
            Width = 90,
            HorizontalAlignment = Avalonia.Layout.HorizontalAlignment.Center
        };

        var dialog = new Window
        {
            Title = title,
            Width = 560,
            MinWidth = 460,
            Height = 190,
            MinHeight = 160,
            CanResize = false,
            WindowStartupLocation = WindowStartupLocation.CenterOwner,
            Content = new StackPanel
            {
                Margin = new Avalonia.Thickness(16),
                Spacing = 14,
                Children =
                {
                    new TextBlock
                    {
                        Text = message,
                        TextWrapping = Avalonia.Media.TextWrapping.Wrap
                    },
                    okButton
                }
            }
        };

        okButton.Click += (_, _) => dialog.Close();
        return dialog.ShowDialog(owner);
    }
}
