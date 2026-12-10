using SalonBellaza.App.ViewModels;

namespace SalonBellaza.App.View;

public partial class EspecialidadFormPage : PaginaBase
{
    public EspecialidadFormPage(EspecialidadFormViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }
}
