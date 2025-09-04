using System.Windows;

namespace supermarketWPF
{
    public partial class CashierWindow : Window
    {
        public CashierWindow()
        {
            InitializeComponent();
        }



        private void ProductsButton_Click(object sender, RoutedEventArgs e)
        {
            ShowProduseWindowCasier();
        }

        private void BonuriButton_Click(object sender, RoutedEventArgs e)
        {
            ShowBonuriWindow();
        }



        private void ShowProduseWindowCasier()
        {
            Window produseWindow = new ProduseWindowCasier();

            // Clear existing content of the CashierWindow
            Content = produseWindow.Content;
        }

        private void ShowBonuriWindow()
        {
            // Create an instance of BonuriWindow
            Window bonuriWindow = new BonDeCasa();

            // Clear existing content of the CashierWindow
            Content = bonuriWindow.Content;
        }

    }
}
