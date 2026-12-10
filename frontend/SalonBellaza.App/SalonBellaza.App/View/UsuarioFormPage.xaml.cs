using SalonBellaza.App.ViewModels;

namespace SalonBellaza.App.View;

public partial class UsuarioFormPage : PaginaBase
{
    public UsuarioFormPage(UsuarioFormViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }
}
