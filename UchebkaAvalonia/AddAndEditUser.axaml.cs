using Avalonia;
using Avalonia.Controls;
using Avalonia.Markup.Xaml;
using Tmds.DBus.Protocol;
using UchebkaAvalonia.Data;

namespace UchebkaAvalonia;

public partial class AddAndEditUser : Window
{
    User currentUser = new User();
    public AddAndEditUser()
    {
        InitializeComponent();
    }

    public AddAndEditUser(User user)
    {
        InitializeComponent();
        this.currentUser = user;
        DataContext = this.currentUser;
    }

    private void btnClose_Click(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        Close();
    }

    private void btnSave_Click(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        currentUser.Name = nameUser.Text;
        App.dbContext.Users.Add(currentUser);
        App.dbContext.SaveChanges();
        Close();
    }

}