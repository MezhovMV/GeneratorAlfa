using System.Collections.ObjectModel;
using System.Windows;
using UniverseGenerator.Modal;
using UniverseGenerator.MVVM;

namespace UniverseGenerator.View
{
    public partial class Zones : Window
    {
        private readonly Template template;
        public Zones(Template template)
        {

            this.template = template;
            List<Zone?> zones = template.Zones;
            zonesData = new ObservableCollection<Zone>();
            if (zones != null)
            {
                foreach (var item in zones)
                {
                    zonesData.Add(item);
                }
            }

            DataContext = this;
            InitializeComponent();
        }

        private ObservableCollection<Zone>? zonesData;

        public ObservableCollection<Zone>? ZonesData
        {
            get { return zonesData; }
            set { zonesData = value; }
        }

        private Zone? selectedZone;
        public Zone? SelectedZone
        {
            get { return selectedZone; }
            set { selectedZone = value; }
        }



        public RelayCommand AddCommand => new RelayCommand(execute => AddItem());
        public RelayCommand DeleteCommand => new RelayCommand(execute => DeleteItem(), canExecute => SelectedZone != null);

        public RelayCommand OpenCommand => new RelayCommand(execute => OpenItem(), canExecute => SelectedZone != null);

        private void AddItem()
        {
            ZonesData?.Add(new Zone
            {
                ZoneId = 0
            });
        }



        private void DeleteItem()
        {
            ZonesData?.Remove(SelectedZone);
        }
        private void OpenItem()
        {
            ZoneWindow zoneWindow = new ZoneWindow (template, SelectedZone);
            zoneWindow.ShowDialog();
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            this.Hide();
        }
    }
}
