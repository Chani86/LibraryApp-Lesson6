using System.Windows;

namespace LibraryClient
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        private void BtnAdd_Click(object sender, RoutedEventArgs e)
        {
            AddCategoryWindow win = new AddCategoryWindow();
            win.ShowDialog();
        }

        private void BtnList_Click(object sender, RoutedEventArgs e)
        {
            CategoriesListWindow win = new CategoriesListWindow();
            win.ShowDialog();
        }
    }
}