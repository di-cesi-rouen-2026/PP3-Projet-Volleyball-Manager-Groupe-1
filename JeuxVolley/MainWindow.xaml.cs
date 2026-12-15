using System.Windows;
using System.Windows.Input;

namespace JeuxVolley
{
    public partial class MainWindow : Window
    {
        private bool _estPleinEcran = false;
        private double _ancienneLargeur;
        private double _ancienneHauteur;
        private double _ancienneGauche;
        private double _ancienHaut;

        public MainWindow()
        {
            InitializeComponent();
        }

        private void Barre_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            if (e.ChangedButton == MouseButton.Left)
            {
                if (e.ClickCount == 2)
                    Agrandir_Click(sender, e);
                else if (!_estPleinEcran)
                    DragMove();
            }
        }

        private void Agrandir_Click(object sender, RoutedEventArgs e)
        {
            if (!_estPleinEcran)
            {
                // Sauvegarder la position et la taille normales
                _ancienneLargeur = Width;
                _ancienneHauteur = Height;
                _ancienneGauche = Left;
                _ancienHaut = Top;

                // Couvrir tout l'écran, y compris au-dessus de la barre des tâches
                Topmost = true;
                WindowState = WindowState.Normal;
                Left = 0;
                Top = 0;
                Width = SystemParameters.PrimaryScreenWidth;
                Height = SystemParameters.PrimaryScreenHeight;

                _estPleinEcran = true;
            }
            else
            {
                // Revenir à la taille normale
                Topmost = false;
                Width = _ancienneLargeur;
                Height = _ancienneHauteur;
                Left = _ancienneGauche;
                Top = _ancienHaut;

                _estPleinEcran = false;
            }
        }

        private void Reduire_Click(object sender, RoutedEventArgs e)
        {
            Topmost = false;
            WindowState = WindowState.Minimized;
        }

        private void Fermer_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }
    }
}