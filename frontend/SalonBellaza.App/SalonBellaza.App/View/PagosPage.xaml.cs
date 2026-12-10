using SalonBellaza.App.ViewModels;

namespace SalonBellaza.App.View;

public partial class PagosPage : PaginaBase
{
    private readonly PagosViewModel _viewModel;

    public PagosPage(PagosViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = _viewModel = viewModel;
    }

    // Recarga al aparecer (también al volver de un formulario o del detalle)
    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await _viewModel.CargarCommand.ExecuteAsync(null);
    }
}
