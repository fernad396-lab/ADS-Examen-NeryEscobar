using SalonBellaza.App.ViewModels;

namespace SalonBellaza.App.View;

public partial class CategoriaFormPage : PaginaBase
{
    public CategoriaFormPage(CategoriaFormViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }
}
