using System;
using System.Windows;
using System.Windows.Data;
using UniverseGenerator.Modal;
using UniverseGenerator.MVVM;

namespace UniverseGenerator.View
{

    public partial class CustomBuildingConfigClass : Window
    {
        private readonly Template template;
        private CustomBuildingConfig customBuildingConfig;
        
        public CustomBuildingConfigClass(Template template, CustomBuildingConfig customBuildingConfig)
        {
            this.template = template;
            this.customBuildingConfig = customBuildingConfig;
            ViewModelBase vm = new ViewModelBase();
            vm.SelectedTemplate = template;
            obgectId = customBuildingConfig.Id;
            oblectValue = customBuildingConfig.Value;
            xbdRef = customBuildingConfig.XdbRef;
            objectGuardStrenght = customBuildingConfig.GuardStrenght;
            DataContext = this;
            
            
            InitializeComponent();

        }

        private int? obgectId;

        public int? ObjectId
        {
            get { return obgectId; }
            set { obgectId = value; }
        }

        private int? objectGuardStrenght;

        public int? OblectGuardStrenght
        {
            get { return objectGuardStrenght; }
            set { objectGuardStrenght = value; }
        }
        
        private int? oblectValue;

        public int? ObjectValue
        {
            get { return oblectValue; }
            set { oblectValue = value; }
        }

        private string? xbdRef;

        public string? XbdRef
        {
            get { return xbdRef; }
            set { xbdRef = value; }
        }




        private void Button_Click(object sender, RoutedEventArgs e)
        {
            this.Hide();
        }

        private void Button_Click2(object sender, RoutedEventArgs e)
        {

            int x = template.CustomBuildingConfigs.IndexOf(customBuildingConfig);
            
            template.CustomBuildingConfigs[x].Id = ObjectId;
            template.CustomBuildingConfigs[x].Value = ObjectValue;
            template.CustomBuildingConfigs[x].GuardStrenght = OblectGuardStrenght;
            template.CustomBuildingConfigs[x].XdbRef = XbdRef;

        }
    }
}
