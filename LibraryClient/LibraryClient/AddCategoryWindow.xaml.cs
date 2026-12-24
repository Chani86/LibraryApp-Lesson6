using System.Net.Http;
using System.Net.Http.Json;
using System.Windows;

namespace LibraryClient
{
    public partial class AddCategoryWindow : Window
    {
        public AddCategoryWindow()
        {
            InitializeComponent();
        }

        private async void BtnSave_Click(object sender, RoutedEventArgs e)
        {
            string name = txtName.Text.Trim();

            if (string.IsNullOrEmpty(name))
            {
                MessageBox.Show("יש להזין שם קטגוריה");
                return;
            }

            try
            {
                using HttpClient client = new HttpClient(
                    new HttpClientHandler
                    {
                        ServerCertificateCustomValidationCallback =
                            (message, cert, chain, errors) => true
                    });

                var category = new { Name = name, Books = Array.Empty<object>() };

                var response = await client.PostAsJsonAsync(
                    "https://localhost:7105/api/Category", category);

                if (response.IsSuccessStatusCode)
                {
                    MessageBox.Show("הקטגוריה נוספה בהצלחה!");
                    Close();
                }
                else
                {
                    string error = await response.Content.ReadAsStringAsync();

                    MessageBox.Show(
                        $"שגיאה: {(int)response.StatusCode}\n{error}");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
    }
}