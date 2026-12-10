using SalonBellaza.App.ViewModels;

namespace SalonBellaza.App.View;

public partial class PagoFormPage : PaginaBase
{
    private readonly PagoFormViewModel _viewModel;
    private bool _cargado;

    public PagoFormPage(PagoFormViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = _viewModel = viewModel;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        if (_cargado)
            return;

        _cargado = true;
        await _viewModel.InicializarAsync();
    }
}
