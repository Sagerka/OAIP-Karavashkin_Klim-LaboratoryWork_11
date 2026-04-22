using System;
using System.Windows;

namespace lab11
{
    public partial class App : Application
    {
        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);

            
            ShutdownMode = ShutdownMode.OnExplicitShutdown;

            try
            {
                var loginWindow = new LoginWindow();
                bool? dialogResult = loginWindow.ShowDialog();

                if (dialogResult == true)
                {
                    
                    MainWindow = new MainWindow(loginWindow.SelectedRole);
                    MainWindow.Show();

                   
                    ShutdownMode = ShutdownMode.OnMainWindowClose;
                }
                else
                {
                    Shutdown(0);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка запуска:\n{ex.Message}\n\n{ex.InnerException?.Message}",
                                "Критическая ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                Shutdown(1);
            }
        }
    }
}