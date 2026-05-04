using Avalonia.Controls;
using Kavorking.Models;
using MsBox.Avalonia;
using System.Linq;

namespace Kavorking
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        private async void Auth_Click(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
        {
            try
            {
                using var context = new DemoContext();
                var login = LoginBox.Text;
                var password = PasswordBox.Text;
                var user = context.Users.FirstOrDefault(x => x.Email == login && x.Password == password);
                if (user != null) 
                {
                    var catalog = new Catalog(user);
                    catalog.Show();
                    this.Close();
                }
                else
                {
                    var error = MessageBoxManager.GetMessageBoxStandard("Ошибка", "Введите корректный логин или пароль", MsBox.Avalonia.Enums.ButtonEnum.Ok, MsBox.Avalonia.Enums.Icon.Error);
                    await error.ShowAsync();
                }
            }
            catch { }

        }

        private void NoAuth_Click(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
        {
            var catalog = new Catalog();
            catalog.Show();
            this.Close();
        }
    }
}