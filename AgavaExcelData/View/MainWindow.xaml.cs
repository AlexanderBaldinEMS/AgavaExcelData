using System.Windows;
using System.Windows.Controls;
using AgavaExcelData.ViewModel;

namespace AgavaExcelData.View
{
    /// <summary>
    /// Логика взаимодействия для MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {

        public MainWindow()
        {
            InitializeComponent();
            DataContext = new MainViewModel();
        }

        #region Прокрутка текста вниз

        private void TextBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            (sender as TextBox).ScrollToEnd();
        }

        #endregion

    }
}