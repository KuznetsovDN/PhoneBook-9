using System.Windows;
using PhoneBook.ViewModels;

namespace PhoneBook
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            // Устанавливаем ViewModel как контекст данных всего окна
            DataContext = new MainViewModel();
        }
    }
}