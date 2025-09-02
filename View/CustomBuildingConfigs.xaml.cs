using System.Collections.ObjectModel;
using System.Windows;
using UniverseGenerator.Modal;
using UniverseGenerator.MVVM;


namespace UniverseGenerator.View
{
    
    public partial class CustomBuildingConfigs : Window
    {
        private readonly Template template;

        public CustomBuildingConfigs(Template template)
        {
            this.template = template;
            DataContext = this;
            List<CustomBuildingConfig>? customBuildings = template.CustomBuildingConfigs;
            ids = new ObservableCollection<CustomBuildingConfig>();
            if (customBuildings != null )
            {
                foreach (var item in customBuildings)
                {
                    ids.Add(item);
                }
            }

            InitializeComponent();
            

        }

        private ObservableCollection<CustomBuildingConfig>? ids;

        public ObservableCollection<CustomBuildingConfig>? Ids
        {
            get { return ids; }
            set { ids = value; }
        }

        private CustomBuildingConfig? selectedConfig;
        public CustomBuildingConfig? SelectedConfig
        {
            get { return selectedConfig; }
            set { selectedConfig = value; }
        }



        public RelayCommand AddCommand => new RelayCommand(execute =>  AddItem());
        public RelayCommand DeleteCommand => new RelayCommand(execute => DeleteItem(), canExecute => SelectedConfig != null);

        public RelayCommand OpenCommand => new RelayCommand(execute => OpenItem(), canExecute => SelectedConfig != null);

        private void AddItem ()
        {
            Ids?.Add(new CustomBuildingConfig
            {
                XdbRef = "new"
            });
        }



        private void DeleteItem()
        {
            Ids?.Remove(SelectedConfig);
        }
         private void OpenItem()
        {
            CustomBuildingConfigClass customBuildingConfigClass = new CustomBuildingConfigClass(template, selectedConfig);
            customBuildingConfigClass.ShowDialog();
        }
        private void Button_Click(object sender, RoutedEventArgs e)
        {

            this.Hide();
        }

        private void Button_Click2(object sender, RoutedEventArgs e)
        {
            List<CustomBuildingConfig?> listToSave= new List<CustomBuildingConfig?>();
            foreach (var item in Ids)
            {
                listToSave.Add(item);
            }
            template.CustomBuildingConfigs = listToSave;
        }
    }
}
