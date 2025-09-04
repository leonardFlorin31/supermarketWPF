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

namespace supermarketWPF
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private object _dynamicContent;
        public object DynamicContent
        {
            get { return _dynamicContent; }
            set
            {
                _dynamicContent = value;
                OnPropertyChanged(nameof(DynamicContent));
            }
        }

        private DependencyPropertyChangedEventArgs nameof(object dynamicContent)
        {
            throw new NotImplementedException();
        }

        public MainWindow()
        {
            InitializeComponent();

        }
    }
}
