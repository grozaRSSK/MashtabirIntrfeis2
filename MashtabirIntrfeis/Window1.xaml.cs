using System.Windows;
using System.Windows.Input;

namespace MashtabirIntrfeis
{
    public partial class Window1 : Window
    {
        public Window1()
        {
            InitializeComponent();
            Loaded += (s, e) => txtPas.Focus();
        }

        private void btEnter_Click(object sender, RoutedEventArgs e)
        {
            if (txtPas.Password == "123") Close();

            else
            {
                MessageBox.Show("Пароль неверен. Повторите ввод.","Ошибка");
                txtPas.Focus();
            }
        }

        private void btEsc_Click(object sender, RoutedEventArgs e)
        {
            Application.Current.Shutdown(); 
        }
    }
}