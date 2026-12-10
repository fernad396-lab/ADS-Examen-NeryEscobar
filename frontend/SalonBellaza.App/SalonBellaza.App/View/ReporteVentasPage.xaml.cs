using SalonBellaza.App.ViewModels;

namespace SalonBellaza.App.View;

public partial class ReporteVentasPage : PaginaBase
{
    private readonly ReporteVentasViewModel _viewModel;
    private bool _generado;

    public ReporteVentasPage(ReporteVentasViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = _viewModel = viewModel;
    }

    // La primera vez se genera automáticamente el reporte del mes en curso
    protected override async void OnAppearing()
    {
        base.OnAppearing();
        if (_generado)
            return;

        _generado = true;
        await _viewModel.GenerarCommand.ExecuteAsync(null);
    }
}
