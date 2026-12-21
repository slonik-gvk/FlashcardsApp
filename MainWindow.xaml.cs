using System.Windows;
using FlashcardsApp.ViewModels;

namespace FlashcardsApp
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            DataContext = new MainViewModel();
        }
    }
}
