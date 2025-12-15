using System;
using System.Windows;

namespace MashtabirIntrfeis
{
    public partial class App : Application
    {
        private void Application_Startup(object sender, StartupEventArgs e)
        {
            // Создаем окно авторизации
            var loginWindow = new Window1();

            // Показываем как диалоговое окно
            var result = loginWindow.ShowDialog();

            if (result == true)
            {
                // Если пароль верный, создаем главное окно
                var mainWindow = new MainWindow();
                mainWindow.Show();
            }
            else
            {
                // Если отмена или неверный пароль, закрываем приложение
                Current.Shutdown();
            }
        }
    }
}