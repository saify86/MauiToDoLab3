using MauiToDoLab3;
using Microsoft.Maui.Controls.Hosting;
using Microsoft.Maui.Hosting;
using MauiToDoLab3.ViewModels;

namespace MauiToDoLab3;
// Класс для сборки приложения
public static class MauiProgram
{
    public static MauiApp CreateMauiApp()
    {
        var builder = MauiApp.CreateBuilder();
        builder
            .UseMauiApp<App>()
            .ConfigureFonts(fonts =>
            {
                fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
            });

        // Регистрация ViewModel и страницы
        builder.Services.AddSingleton<TodoListViewModel>();
        builder.Services.AddSingleton<MainPage>();

        return builder.Build();
    }
}
