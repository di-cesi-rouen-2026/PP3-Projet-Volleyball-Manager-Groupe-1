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
    /// Logique d'interaction pour CreationCoach.xaml
    /// </summary>
    public partial class CreationCoach : Page
    {
        public CreationCoach()
        {
            InitializeComponent();
        }
        private void BT_back_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new Accueil());
        }

        private void BT_continuer_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new Creation());
        }

        private void BT_selection_photo_Click(object sender, RoutedEventArgs e)
        {
            var selectedPortrait = PortraitSelectionWindow.SelectPortrait(Window.GetWindow(this));
            if (selectedPortrait is not null)
            {
                IMG_creationcoach_photo_coach.Source = new System.Windows.Media.Imaging.BitmapImage(
                    new Uri(selectedPortrait, UriKind.Absolute));
            }
        }


    }
}
