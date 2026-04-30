using System.Windows;
using DirectPoint.DataAccess.Persistence;
using Microsoft.Extensions.DependencyInjection;

namespace DirectPoint.UI;
/// <summary>
/// Interaction logic for App.xaml
/// </summary>
public partial class App : Application
{
    private readonly IServiceProvider serviceProvider;
    public App()
    {
        // Create
        var services = new ServiceCollection();

        //Add
        services.AddSingleton<MainWindow>();
        services.AddTransient<AppDbContext>();

        //I doubt those 
        services.AddTransient<IUnitOfWork, UnitOfWork>();
        services.AddTransient(typeof(IGenericRepository<>), typeof(GenericRepository<>));

        //Build 
        serviceProvider = services.BuildServiceProvider();
    }
    protected override void OnStartup(StartupEventArgs e)
    {
        base.OnStartup(e);

        try
        {
            var mainWindow = serviceProvider.GetRequiredService<MainWindow>();
            this.MainWindow = mainWindow;
            mainWindow.Show();
        }
        catch (Exception ex)
        {
            MessageBox.Show($"DI Error: {ex.Message}");
        }
    }
}

