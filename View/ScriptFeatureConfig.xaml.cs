using System.Windows;
using UniverseGenerator.Modal;
using UniverseGenerator.MVVM;

namespace UniverseGenerator.View
{
    public partial class ScriptFeatureConfig : Window
    {
        private readonly Template template;
        public ScriptFeatureConfig(Template template)
        {
            this.template = template;
            InitializeComponent();
            ViewModelBase vm = new ViewModelBase();
            vm.SelectedTemplate = template;
            DataContext = vm;
        }
        private void Button_Click(object sender, RoutedEventArgs e)
        {
            this.Hide();
        }
    }
}
