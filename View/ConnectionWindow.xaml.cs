using System.Windows;
using UniverseGenerator.Modal;
using UniverseGenerator.MVVM;

namespace UniverseGenerator.View
{

    public partial class ConnectionWindow : Window
    {
        private readonly Template template;
        private Connection connection;
        public ConnectionWindow(Template template, Connection connection)
        {
            this.template = template;
            this.connection = connection;
            ViewModelBase vm = new ViewModelBase();
            vm.SelectedTemplate = template;          
            DataContext = this;
            objectSourceZoneIndex = connection.SourceZoneIndex;
            objectDestZoneIndex = connection.DestZoneIndex;
            objectIsMain = connection.IsMain;
            objectGuardStrenght = connection.GuardStrenght;

            InitializeComponent();
        }

        private int objectSourceZoneIndex;

        public int ObjectSourceZoneIndex
        {
            get { return objectSourceZoneIndex; }
            set { objectSourceZoneIndex = value; }
        }

        private int objectDestZoneIndex;

        public int ObjectDestZoneIndex
        {
            get { return objectDestZoneIndex; }
            set { objectDestZoneIndex = value; }
        }

        private bool? objectIsMain;

        public bool? ObjectIsMain
        {
            get { return objectIsMain; }
            set { objectIsMain = value; }
        }

        private int objectGuardStrenght;

        public int ObjectGuardStrenght
        {
            get { return objectGuardStrenght; }
            set { objectGuardStrenght = value; }
        }





        private void Button_Click(object sender, RoutedEventArgs e)
        {
            this.Hide();
        }

        private void Button_Click2(object sender, RoutedEventArgs e)
        {
            int x = template.Connections.IndexOf(connection);
            template.Connections[x].SourceZoneIndex = objectSourceZoneIndex;
            template.Connections[x].DestZoneIndex = objectDestZoneIndex;
            template.Connections[x].IsMain = objectIsMain;
            template.Connections[x].GuardStrenght = objectGuardStrenght;       
        }
    }
}
