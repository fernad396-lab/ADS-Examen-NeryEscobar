using SalonBellaza.App.ViewModels;

namespace SalonBellaza.App.View;

public partial class RegistroPage : PaginaBase
{
    public RegistroPage(RegistroViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }
}
