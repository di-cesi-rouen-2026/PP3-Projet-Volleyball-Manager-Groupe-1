using System;
using System.Collections.Generic;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace JeuxVolley
{
    /// <summary>
    /// Logique d'interaction pour Accueil.xaml
    /// </summary>
    public partial class Accueil : Page
    {
        public Accueil()
        {
            InitializeComponent();

        }

        private void BT_new_game_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new Creation());
        }

        private void BT_start_game_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new JouerMatch());
        }

        private void BT_resume_Click(object sender, RoutedEventArgs e)
        {
            // a faire
        }

        private void BT_exit_Click(object sender, RoutedEventArgs e)
        {
            Application.Current.Shutdown();
        }
    }
}
