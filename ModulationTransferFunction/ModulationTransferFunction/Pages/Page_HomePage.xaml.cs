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
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace ModulationTransferFunction.Pages
{
    /// <summary>
    /// Interaction logic for Page_HomePage.xaml
    /// </summary>
    public partial class Page_HomePage : Page
    {
        private static Page_HomePage instance;

        private static readonly object _lock = new object();
        public static Page_HomePage Instance
        {
            get
            {
                if (instance == null)
                {
                    lock (_lock)
                    {
                        instance = new Page_HomePage();
                    }
                }
                return instance;
            }
        }
        public Page_HomePage()
        {
            InitializeComponent();
        }


    }
}
