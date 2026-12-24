using System.Windows;
using LibraryBL;

namespace LibraryUI
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            LoadCategories();
        }

        private void LoadCategories()
        {
            dgAllCategories.ItemsSource = new CategoryBL().GetAll();
        }

        private void BtnOpenAdd_Click(object sender, RoutedEventArgs e)
        {
            AddCategoryWindow addWin = new AddCategoryWindow();
            addWin.ShowDialog();
            LoadCategories();
        }
    }
}