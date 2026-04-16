using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace ModulationTransferFunction.ViewModels
{
    public class Window_MainWindowViewModel : BaseViewModel
    {
        #region Fields
        private Page _selectedPage;
        #endregion

        #region Properties
        public Page SelectedPage { get => _selectedPage; set { _selectedPage = value; OnPropertyChanged(); } }
        #endregion

        public ICommand LoadedWindowCommand { get; set; }

        public Window_MainWindowViewModel()
        {
            LoadedWindowCommand = new RelayCommand<Window>((p) => { return true; }, (p) =>
            {
                //Page_ActuatorSetting.Instance.GetMainWindow(p as MainWindow);
                //Page_Home.Instance.GetMainWindow(p as MainWindow);

                //SelectedPage = HomePage;
            });
        }

    }
}
