using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using System.Xml.Serialization;
using ShoesShop.Services;
using ShoesShop.Models;

namespace ShoesShop
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>

    public partial class MainWindow : Window
    {
        private DatabaseService _dbService;
        public MainWindow()
        {
            InitializeComponent();
            _dbService = new DatabaseService();
            LoadProducts();
        }

        private async void LoadProducts()
        {
            try
            {
                User? CurrentUser = App.CurrentUser;
                if (CurrentUser != null)
                {
                    txtUserFIO.Text += CurrentUser.Fio.ToString();
                    txtUserFIO.FontWeight = FontWeights.Normal;
                    txtRole.Text += CurrentUser.Role.NameRole.ToString();
                    txtRole.FontWeight = FontWeights.Normal;
                    InfoUser.Visibility = Visibility.Visible;
                }

                var products = await _dbService.GetAllProducts();
                cardsControl.ItemsSource = products;

            }
            catch (Exception ex) 
            {
                MessageBox.Show($"Ошибка загрузки: {ex.Message}", "Ошибка!", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void BtnLogout_Click(object sender, RoutedEventArgs e)
        {
            App.CurrentUser = null;
            var LoginWindow = new LoginWindow();
            LoginWindow.Show();
            this.Close();
        }
    }
}