using SalonBellaza.App.ViewModels;

namespace SalonBellaza.App.View;

public partial class CategoriasPage : PaginaBase
{
    private readonly CategoriasViewModel _viewModel;

    public CategoriasPage(CategoriasViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = _viewModel = viewModel;
    }

    // Cada vez que la página aparece (también al volver del formulario) se recarga la lista
    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await _viewModel.CargarCommand.ExecuteAsync(null);
    }
}
