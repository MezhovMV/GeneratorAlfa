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
using System.Windows.Shapes;
using UniverseGenerator.Modal;
using UniverseGenerator.MVVM;

namespace UniverseGenerator.View
{
    /// <summary>
    /// Логика взаимодействия для ArmyMultiplier.xaml
    /// </summary>
    public partial class ArmyMultiplier : Window
    {
        private readonly Template template;
        public ArmyMultiplier(Template template)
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
