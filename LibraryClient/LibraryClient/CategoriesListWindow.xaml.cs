using System.Net.Http;
using System.Net.Http.Json;
using System.Windows;

namespace LibraryClient
{
    public partial class CategoriesListWindow : Window
    {
        public CategoriesListWindow()
        {
            InitializeComponent();
            Loaded += CategoriesListWindow_Loaded;
        }

        private async void CategoriesListWindow_Loaded(
            object sender, RoutedEventArgs e)
        {
            try
            {
                using HttpClient client = new HttpClient(
                    new HttpClientHandler
                    {
                        ServerCertificateCustomValidationCallback =
                            (message, cert, chain, errors) => true
                    });

                var categories = await client.GetFromJsonAsync<List<CategoryData>>(
                    "https://localhost:7105/api/Category");

                dgCategories.ItemsSource = categories;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
    }

    public class CategoryData
    {
        public int CategoryId { get; set; }
        public string Name { get; set; } = "";
    }
}