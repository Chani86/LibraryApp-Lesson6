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
            MessageBox.Show("חלון ההוספה מוכן!");
        }
    }
}