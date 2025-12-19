using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace WPF_First_Design_Bacanau
{
    /// <summary>
    /// Interaktionslogik für MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {

        public List<Eintrag> Eintraege { get; set; }

        public List<Aktion> Aktionen { get; set; }

        private int _windowCount = 1;
        public MainWindow()
        {
            InitializeComponent();

            Eintraege = new List<Eintrag>
            {
            new Eintrag { Name = "Eintrag 1" },
            new Eintrag { Name = "Eintrag 2" },
            new Eintrag { Name = "Eintrag 3" }
             };



            Aktionen = new List<Aktion>
            {
            new Aktion { Text = "Datei erstellen" },
            new Aktion { Text = "Datei speichern" },
            new Aktion { Text = "Datei löschen" },
             };

            DataContext = this;
        }

            private void Beenden_Click(object sender, RoutedEventArgs e)
        {
            // App schließen
            Application.Current.Shutdown();
            // alternativ: this.Close(); (schließt nur dieses Fenster)
        }

        private void Neu_Click(object sender, RoutedEventArgs e)
        {
            // Neues Fenster öffnen (zweite Instanz von MainWindow)
            var window = new MainWindow
            {
                Title = $"MainWindow {_windowCount++}"
            };
            window.Show();

            //Ein komplett neues Fenster

            //var w = new NewWindow();
            //w.Show();


            // wenn es modal ist:
            // w.ShowDialog();
        }

        private void Hilfe_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("Hilfe: Demo-Menüaktionen", "Hilfe",
                MessageBoxButton.OK, MessageBoxImage.Information);
        }
    

    }
}
