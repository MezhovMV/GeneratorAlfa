using System.Collections.ObjectModel;
using System.Windows;
using UniverseGenerator.Modal;
using UniverseGenerator.MVVM;

namespace UniverseGenerator.View
{

    public partial class Connections : Window
    {
        private readonly Template template;
        public Connections(Template template)
        {
            this.template = template;
            ViewModelBase vm = new ViewModelBase();
            vm.SelectedTemplate = template;
            DataContext = this;
            List<Connection>? connections = template.Connections;
            connectionsData = new ObservableCollection<Connection>();
            if (connections != null)
            {
                foreach (var item in connections)
                {
                    connectionsData.Add(item);
                }
            }
            InitializeComponent();

        }

        private ObservableCollection<Connection>? connectionsData;

        public ObservableCollection<Connection>? ConnectionsData
        {
            get { return connectionsData; }
            set { connectionsData = value; }
        }

        private Connection? selectedConnection;
        public Connection? SelectedConnection
        {
            get { return selectedConnection; }
            set { selectedConnection = value; }
        }



        public RelayCommand AddCommand => new RelayCommand(execute => AddItem());
        public RelayCommand DeleteCommand => new RelayCommand(execute => DeleteItem(), canExecute => SelectedConnection != null);

        public RelayCommand OpenCommand => new RelayCommand(execute => OpenItem(), canExecute => SelectedConnection != null);

        private void AddItem()
        {
            ConnectionsData?.Add(new Connection
            {
                SourceZoneIndex = 0
            });
        }



        private void DeleteItem()
        {
            ConnectionsData?.Remove(SelectedConnection);
        }
        private void OpenItem()
        {
            ConnectionWindow connectionWindow = new ConnectionWindow(template, selectedConnection);
            connectionWindow.Show();
        }
        private void Button_Click(object sender, RoutedEventArgs e)
        {

            this.Hide();
        }
        private void Button_Click2(object sender, RoutedEventArgs e)
        {
            List<Connection?> listToSave = new List<Connection?>();
            foreach (var item in ConnectionsData)
            {
                listToSave.Add(item);
            }
            template.Connections = listToSave;
        }
    }
}
