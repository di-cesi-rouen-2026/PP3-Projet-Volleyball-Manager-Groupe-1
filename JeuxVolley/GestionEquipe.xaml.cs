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
    /// Logique d'interaction pour GestionEquipe.xaml
    /// </summary>
    public partial class GestionEquipe : Page
    {
        public GestionEquipe()
        {
            InitializeComponent();
        }

        private void BT_back_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new NouvellePartie());
        }

        private void BT_continuer_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new Accueil());
        }
    }
}
