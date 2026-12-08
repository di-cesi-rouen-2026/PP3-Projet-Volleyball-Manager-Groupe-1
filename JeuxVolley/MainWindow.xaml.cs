using System.Windows;

namespace MatchWpf
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            MainFrame.Navigate(new Accueil());
        }

        // Déplacer la fenêtre
        private void Barre_MouseLeftButtonDown(
            object sender, MouseButtonEventArgs e)
        {
            if (e.ButtonState == MouseButtonState.Pressed)
                DragMove();
        }

        // Réduire
        private void Reduire_Click(object sender, RoutedEventArgs e)
        {
            WindowState = WindowState.Minimized;
        }

        // Fermer
        private void Fermer_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }
    }
}