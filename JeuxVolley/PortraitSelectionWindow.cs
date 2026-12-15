using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace JeuxVolley
{
    internal sealed class PortraitSelectionWindow : Window
    {
        private static readonly Regex PortraitFilePattern = new(
            @"^Perso_(H|F) \((\d+)\)\.png$",
            RegexOptions.IgnoreCase | RegexOptions.CultureInvariant);

        public string? SelectedPortraitPath { get; private set; }

        private PortraitSelectionWindow(IReadOnlyList<string> portraitPaths)
        {
            Title = "Choisir un visage";
            Width = 820;
            Height = 620;
            MinWidth = 600;
            MinHeight = 400;
            WindowStartupLocation = WindowStartupLocation.CenterOwner;
            ResizeMode = ResizeMode.CanResize;
            Background = new SolidColorBrush(Color.FromRgb(24, 27, 34));
            Foreground = Brushes.White;

            var layout = new DockPanel { Margin = new Thickness(18) };
            var title = new TextBlock
            {
                Text = "CHOISISSEZ UN VISAGE",
                FontSize = 22,
                FontWeight = FontWeights.Bold,
                Margin = new Thickness(0, 0, 0, 14),
                HorizontalAlignment = HorizontalAlignment.Center
            };
            DockPanel.SetDock(title, Dock.Top);
            layout.Children.Add(title);

            var gallery = new WrapPanel { Margin = new Thickness(4) };
            foreach (var portraitPath in portraitPaths)
            {
                gallery.Children.Add(CreatePortraitButton(portraitPath));
            }

            layout.Children.Add(new ScrollViewer
            {
                Content = gallery,
                VerticalScrollBarVisibility = ScrollBarVisibility.Auto,
                HorizontalScrollBarVisibility = ScrollBarVisibility.Disabled
            });

            Content = layout;
        }

        public static string? SelectPortrait(Window? owner)
        {
            var portraitDirectory = Path.Combine(AppContext.BaseDirectory, "Personnages");
            if (!Directory.Exists(portraitDirectory))
            {
                MessageBox.Show(
                    $"Le dossier des portraits est introuvable :{Environment.NewLine}{portraitDirectory}",
                    "Portraits indisponibles",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);
                return null;
            }

            var portraitPaths = Directory.EnumerateFiles(portraitDirectory, "*.png")
                .Select(path => new
                {
                    Path = path,
                    Match = PortraitFilePattern.Match(Path.GetFileName(path))
                })
                .Where(portrait => portrait.Match.Success)
                .Select(portrait => new
                {
                    portrait.Path,
                    Gender = portrait.Match.Groups[1].Value,
                    Number = int.Parse(portrait.Match.Groups[2].Value, CultureInfo.InvariantCulture)
                })
                .Where(portrait =>
                    portrait.Gender.Equals("F", StringComparison.OrdinalIgnoreCase)
                        || portrait.Number <= 52)
                .OrderBy(portrait => portrait.Gender.Equals("H", StringComparison.OrdinalIgnoreCase) ? 0 : 1)
                .ThenBy(portrait => portrait.Number)
                .Select(portrait => portrait.Path)
                .ToList();

            if (portraitPaths.Count == 0)
            {
                MessageBox.Show(
                    $"Aucun portrait Perso_H (1..52).png ou Perso_F disponible dans :{Environment.NewLine}{portraitDirectory}",
                    "Portraits indisponibles",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);
                return null;
            }

            var dialog = new PortraitSelectionWindow(portraitPaths) { Owner = owner };
            return dialog.ShowDialog() == true ? dialog.SelectedPortraitPath : null;
        }

        private Button CreatePortraitButton(string portraitPath)
        {
            var fileName = Path.GetFileNameWithoutExtension(portraitPath);
            var image = new BitmapImage();
            image.BeginInit();
            image.UriSource = new Uri(portraitPath, UriKind.Absolute);
            image.CacheOption = BitmapCacheOption.OnLoad;
            image.DecodePixelWidth = 100;
            image.EndInit();
            image.Freeze();

            var button = new Button
            {
                Width = 112,
                Height = 132,
                Margin = new Thickness(5),
                Padding = new Thickness(5),
                Background = new SolidColorBrush(Color.FromRgb(44, 49, 60)),
                Foreground = Brushes.White,
                BorderBrush = new SolidColorBrush(Color.FromRgb(74, 80, 96)),
                BorderThickness = new Thickness(1),
                Cursor = System.Windows.Input.Cursors.Hand,
                ToolTip = fileName,
                Content = new StackPanel
                {
                    Children =
                    {
                        new Image
                        {
                            Source = image,
                            Width = 92,
                            Height = 98,
                            Stretch = Stretch.Uniform
                        },
                        new TextBlock
                        {
                            Text = fileName,
                            FontSize = 10,
                            TextAlignment = TextAlignment.Center,
                            Margin = new Thickness(0, 4, 0, 0)
                        }
                    }
                }
            };

            button.Click += (_, _) =>
            {
                SelectedPortraitPath = portraitPath;
                DialogResult = true;
            };

            return button;
        }
    }
}
