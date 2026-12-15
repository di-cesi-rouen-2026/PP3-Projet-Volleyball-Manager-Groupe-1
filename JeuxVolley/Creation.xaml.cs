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
    /// Logique d'interaction pour Creation.xaml
    /// </summary>
    public partial class Creation : Page
    {
        public Creation()
        {
            InitializeComponent();
        }

        private void BT_new_coach_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new CreationCoach());
        }

        private void BT_new_player_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new CreationJoueur());
        }

        private void BT_back_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new Accueil());
        }

        private void BT_continue_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new NouvellePartie());
        }
    }
}

