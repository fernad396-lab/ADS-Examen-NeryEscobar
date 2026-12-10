using SalonBellaza.App.ViewModels;

namespace SalonBellaza.App.View;

public partial class CitaDetallePage : PaginaBase
{
    private readonly CitaDetalleViewModel _viewModel;

    public CitaDetallePage(CitaDetalleViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = _viewModel = viewModel;
    }

    // Se recarga al volver de "Reprogramar" o "Registrar pago"
    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await _viewModel.CargarCommand.ExecuteAsync(null);
    }
}
