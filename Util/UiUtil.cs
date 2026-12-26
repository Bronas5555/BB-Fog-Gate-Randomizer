using System;
using System.Threading.Tasks;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Layout;
using Avalonia.Media;
using BB_Fog_Gate_Randomizer.Localization;

namespace BB_Fog_Gate_Randomizer.Util;

public class UiUtil
{
    public static async Task ShowMessageBoxAsync(Window owner, string message)
    {
        var dialog = new Window
        {
            Title = "Error",
            ShowInTaskbar = false,
            Width = 400,
            Height = 200,
            WindowStartupLocation = WindowStartupLocation.CenterOwner,
            Content = new Grid
            {
                HorizontalAlignment = HorizontalAlignment.Stretch,
                RowDefinitions = new RowDefinitions("*, Auto"),
                Margin = new Thickness(20),
                Children =
                {
                    new TextBlock
                    {
                        Text = message,
                        TextWrapping = TextWrapping.Wrap,
                        VerticalAlignment = VerticalAlignment.Top,
                        HorizontalAlignment = HorizontalAlignment.Center
                    },
                    new Button
                    {
                        Content = "OK",
                        HorizontalAlignment = HorizontalAlignment.Center,
                        VerticalAlignment = VerticalAlignment.Bottom
                    }
                }
            }
        };
        if (dialog.Content is Grid panel &&
            panel.Children[1] is Button button)
        {
            Console.WriteLine("Ok");
            button.Click += (_, _) => dialog.Close();
        }

        await dialog.ShowDialog(owner);
    }

    public static async Task<bool> ShowQuestionBox(string question)
    {
        Window dialog = new Window
        {
            Title = question,
            Width = 400,
            Height = 200,
            CanResize = false,
            WindowStartupLocation = WindowStartupLocation.CenterOwner,
            ShowInTaskbar = false,
        };

        TextBlock textBlock = new TextBlock
        {
            Text = question,
            TextWrapping = TextWrapping.Wrap,
            VerticalAlignment = VerticalAlignment.Center,
            HorizontalAlignment = HorizontalAlignment.Center
        };

        Button okButton = new Button
        {
            Content = StringProvider.Strings.Ok,
        };
        Button cancelButton = new Button
        {
            Content = StringProvider.Strings.Cancel,
        };

        okButton.Click += (_, _) => dialog.Close(true);
        cancelButton.Click += (_, _) => dialog.Close(false);

        Grid grid = new Grid
        {
            Margin = new Thickness(5),
            RowDefinitions = new RowDefinitions("*, Auto")
        };

        Grid buttonGrid = new Grid
        {
            VerticalAlignment = VerticalAlignment.Center,
            HorizontalAlignment = HorizontalAlignment.Center,
            Margin =  new Thickness(5),
            ColumnDefinitions = new ColumnDefinitions("Auto, Auto")
        };

        dialog.Content = grid;
        grid.Children.Add(textBlock);
        grid.Children.Add(buttonGrid);
        buttonGrid.Children.Add(okButton);
        buttonGrid.Children.Add(cancelButton);
        
        Grid.SetRow(textBlock, 0);
        Grid.SetRow(buttonGrid, 1);
        
        Grid.SetColumn(okButton, 0);
        Grid.SetColumn(cancelButton,1);

        bool? result = await dialog.ShowDialog<bool?>(MainWindow.Instance);

        return result == true;
    }
}