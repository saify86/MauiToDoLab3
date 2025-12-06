using MauiToDoLab3.ViewModels;

namespace MauiToDoLab3;
// Назначение ViewModel как источник данных для страницы
public partial class MainPage : ContentPage
{
    public MainPage(TodoListViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }
}

