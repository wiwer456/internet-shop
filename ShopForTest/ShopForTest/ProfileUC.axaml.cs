using Avalonia.Controls;
using Avalonia.Interactivity;
using ShopClassLibrary.Context;
using ShopClassLibrary.Models;
using ShopClassLibrary.Repositories;
using System;

namespace ShopForTest;

public partial class ProfileUC : UserControl
{
    private User _currentUser;

    public ProfileUC()
    {
        InitializeComponent();
    }

    public ProfileUC(User user)
    {
        InitializeComponent();

        _currentUser = user;

        LoadUserData();
    }

    private void LoadUserData()
    {
        NameBox.Text = _currentUser.FullName;
        EmailBox.Text = _currentUser.Email;
        PasswordBox.Text = _currentUser.PasswordHash;
    }

    private async void Save_Click(object? sender, RoutedEventArgs e)
    {
        try
        {
            using var context = new InternetShopContext();
            var repo = new UserRepository(context);

            var user = await repo.GetByIdAsync(_currentUser.UserId);

            if (user == null)
                return;

            user.FullName = NameBox.Text;
            user.Email = EmailBox.Text;
            user.PasswordHash = PasswordBox.Text;

            await repo.UpdateAsync(user);

            _currentUser = user;

            await ShowMessage("Данные сохранены");
        }
        catch (Exception ex)
        {
            await ShowMessage(ex.Message);
        }
    }

    private void Reload_Click(object? sender, RoutedEventArgs e)
    {
        LoadUserData();
    }

    private async System.Threading.Tasks.Task ShowMessage(string text)
    {
        var win = new Window
        {
            Width = 300,
            Height = 150,
            RequestedThemeVariant = Avalonia.Styling.ThemeVariant.Light,
            Content = new TextBlock
            {
                Text = text
            }
        };

        await win.ShowDialog((Window)this.VisualRoot);
    }
}