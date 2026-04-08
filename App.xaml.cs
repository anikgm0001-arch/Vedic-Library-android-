using Microsoft.Extensions.DependencyInjection;
using Syncfusion.Licensing;
namespace vedic_hbr
{
    public partial class App : Application
    {
      
public App()
    {
        InitializeComponent();

        SyncfusionLicenseProvider.RegisterLicense("Ix0oFS8QJAw9HSQvXkVjQlBacltJXGFWfVJpTGpQdk5xdV9DaVZUTWY/P1ZhSXxVdkZhXX5edHxVR2ZbUEV9XEE=");

        MainPage = new AppShell();
    }
}
}