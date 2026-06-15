using System.Windows;
using FinansApp.Repositories;
using FinansApp.ViewModels;

namespace FinansApp.Views;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
    }

    private async void Window_Loaded(object sender, RoutedEventArgs e)
    {
        var viewModel = new MainViewModel(
            new TransactionRepository(),
            new CategoryRepository());

        DataContext = viewModel;
        await viewModel.InitializeAsync();
    }
}
