using Avalonia.Controls;
using Avalonia.Interactivity;
using ShopClassLibrary.Context;
using ShopClassLibrary.Models;
using ShopClassLibrary.Repositories;
using System;
using System.Threading.Tasks;

namespace ShopForTest
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        private async void Login_Click(object? sender, RoutedEventArgs e)
        {
            try
            {
                var context = new InternetShopContext();
                var repo = new UserRepository(context);

                var email = LoginEmail.Text;
                var password = LoginPassword.Text;

                var user = await repo.GetByEmailAsync(email);

                if (user == null)
                {
                    txtt.Text = "Пользователь не найден";
                    return;
                }

                if (user.PasswordHash != password)
                {
                    txtt.Text = "Неверный пароль";
                    return;
                }

                txtt.Text = $"Добро пожаловать, {user.FullName}";
                Window menu = new Menu(user);
                menu.Show();
                this.Close();
            }
            catch (Exception ex)
            {
                txtt.Text = ex.Message;
            }
        }

        private async void Register_Click(object? sender, RoutedEventArgs e)
        {
            try
            {
                var context = new InternetShopContext();
                var repo = new UserRepository(context);

                var email = RegEmail.Text;
                var password = RegPassword.Text;
                var name = RegName.Text;

                if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(password))
                {
                    txtt.Text = "Заполни все поля";
                    return;
                }

                var existingUser = await repo.GetByEmailAsync(email);

                if (existingUser != null)
                {
                    txtt.Text = "Пользователь уже существует";
                    return;
                }

                var user = new User
                {
                    Email = email,
                    PasswordHash = password,
                    FullName = name,
                    RoleId = 1,
                    CreatedAt = DateTime.Now
                };

                await repo.AddAsync(user);

                txtt.Text = "Регистрация успешна";
                ShowLogin(null, null);
            }
            catch (Exception ex)
            {
                txtt.Text = ex.Message;
            }
        }

        private void ShowRegister(object? sender, RoutedEventArgs e)
        {
            LoginGrid.IsVisible = false;
            RegisterGrid.IsVisible = true;
        }

        private void ShowLogin(object? sender, RoutedEventArgs e)
        {
            LoginGrid.IsVisible = true;
            RegisterGrid.IsVisible = false;
        }

        private void ShowPassBtn_Click(object? sender, RoutedEventArgs e)
        {
            if (LoginPassword.RevealPassword == true)
            {
                LoginPassword.RevealPassword = false;
            }
            else
            {
                LoginPassword.RevealPassword = true;
            }
        }
    }
}