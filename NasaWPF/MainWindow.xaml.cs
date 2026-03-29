using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using NASACLI;

namespace NasaWPF
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private List<Kuldetes> _missions = new List<Kuldetes>();
        private bool _isStatisticsMode = false;

        public MainWindow()
        {
            InitializeComponent();
        }

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            try
            {
                LoadMissions();
                // bind missions to the missions DataGrid defined in NasaWPF\MainWindow.xaml
                dgMissions.ItemsSource = _missions;

                // ensure statistics grid is cleared
                dgStatistics.ItemsSource = null;
                lblRotated.Content = string.Empty;
                pbPayload.Value = 0;
            }
            catch (FileNotFoundException)
            {
                MessageBox.Show("NASAmissions.txt not found. Place the file next to the executable or in the project folder.", "Fájl hiányzik", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
            catch (System.Exception ex)
            {
                MessageBox.Show(ex.Message, "Hiba", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void BtnMindenAdat_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                LoadMissions();
                dgMissions.ItemsSource = _missions;
                dgStatistics.ItemsSource = null;
                _isStatisticsMode = false;
                lblRotated.Content = string.Empty;
                pbPayload.Value = 0;
            }
            catch (FileNotFoundException)
            {
                MessageBox.Show("NASAmissions.txt not found. Place the file next to the executable or in the project folder.", "Fájl hiányzik", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
            catch (System.Exception ex)
            {
                MessageBox.Show(ex.Message, "Hiba", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void BtnStatisztika_Click(object sender, RoutedEventArgs e)
        {
            if (_missions == null || !_missions.Any())
            {
                MessageBox.Show("Előbb töltsd be az adatokat a 'Minden adat' gombbal.", "Nincs adat", MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }

            _isStatisticsMode = true;
            lblRotated.Content = "Statisztika";

            var human = _missions.Where(m => m.Legenyseg > 0).ToList();
            var nonHuman = _missions.Where(m => m.Legenyseg == 0).ToList();

            var stats = new List<object>
            {
                new
                {
                    Kategoria = "Emberes küldetések",
                    Db = human.Count,
                    AtlagHasznosTeher = human.Any() ? $"{System.Math.Round(human.Average(x => x.HasznosTeher),2):N2} kg" : "-",
                    AtlagKolcseg = human.Any() ? $"{System.Math.Round(human.Average(x => x.Koltseg),2):N2} mrd USD$" : "-"
                },
                new
                {
                    Kategoria = "Nem emberes küldetések",
                    Db = nonHuman.Count,
                    AtlagHasznosTeher = nonHuman.Any() ? $"{System.Math.Round(nonHuman.Average(x => x.HasznosTeher),2):N2} kg" : "-",
                    AtlagKolcseg = nonHuman.Any() ? $"{System.Math.Round(nonHuman.Average(x => x.Koltseg),2):N2} mrd USD$" : "-"
                }
            };

            dgStatistics.ItemsSource = stats;
            // clear selection and set progressbar to 0 when showing statistics
            dgMissions.SelectedItem = null;
            pbPayload.Value = 0;
        }

        private void dgMissions_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (_isStatisticsMode)
            {
                lblRotated.Content = "Statisztika";
                return;
            }

            if (dgMissions.SelectedItem is Kuldetes k)
            {
                lblRotated.Content = k.Nev;
                // ensure value within progressbar max
                double val = System.Math.Min(k.HasznosTeher, pbPayload.Maximum);
                pbPayload.Value = val;
            }
            else
            {
                lblRotated.Content = string.Empty;
                pbPayload.Value = 0;
            }
        }

        private void LoadMissions()
        {
            _missions.Clear();

            string[] candidate = new[]
            {
                "NASAmissions.txt",
                Path.Combine("..", "..", "..", "NASACLI", "NASAmissions.txt")
            };

            string path = candidate.FirstOrDefault(File.Exists);
            if (path == null)
                throw new FileNotFoundException("NASAmissions.txt not found in expected locations.");

            using var sr = new StreamReader(path);
            // skip header if present
            if (!sr.EndOfStream)
                sr.ReadLine();

            while (!sr.EndOfStream)
            {
                var line = sr.ReadLine();
                if (string.IsNullOrWhiteSpace(line))
                    continue;

                try
                {
                    var k = new Kuldetes(line);
                    _missions.Add(k);
                }
                catch
                {
                    // ignore malformed lines
                }
            }
        }
    }
}