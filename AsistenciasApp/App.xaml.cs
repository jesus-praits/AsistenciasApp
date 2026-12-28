using System.Globalization;

namespace AsistenciasApp
{
    public partial class App : Application
    {
        public App()
        {
            CultureInfo.CurrentCulture = new CultureInfo("es-MX");
            CultureInfo.DefaultThreadCurrentCulture = CultureInfo.CurrentCulture;

            InitializeComponent();
        }
    }
}