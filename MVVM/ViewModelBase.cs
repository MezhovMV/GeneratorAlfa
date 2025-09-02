using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using UniverseGenerator.Modal;
using UniverseGenerator.View;

namespace UniverseGenerator.MVVM 
{
    
    internal class ViewModelBase() : INotifyPropertyChanged
    {

        public event PropertyChangedEventHandler? PropertyChanged;
        
        private Template selectedTemplate;

        public Template SelectedTemplate
        {
            get { return selectedTemplate; }
            set
            {
                selectedTemplate = value;
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof (SelectedTemplate)));
            }
        }




    }
}
