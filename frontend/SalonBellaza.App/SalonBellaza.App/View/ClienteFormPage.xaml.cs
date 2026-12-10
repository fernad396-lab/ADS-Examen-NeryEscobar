using SalonBellaza.App.ViewModels;

namespace SalonBellaza.App.View;

public partial class ClienteFormPage : ContentPage
{
    public ClienteFormPage(ClienteFormViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }
}