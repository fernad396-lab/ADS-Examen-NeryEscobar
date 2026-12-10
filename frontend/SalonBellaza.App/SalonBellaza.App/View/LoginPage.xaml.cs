using SalonBellaza.App.ViewModels;

namespace SalonBellaza.App.View;

public partial class LoginPage : ContentPage
{
    // El ViewModel llega por inyección de dependencias
    public LoginPage(LoginViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }
}
