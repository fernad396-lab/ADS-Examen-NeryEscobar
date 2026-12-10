using SalonBellaza.App.ViewModels;

namespace SalonBellaza.App.View;

public partial class CitaFormPage : PaginaBase
{
    private readonly CitaFormViewModel _viewModel;
    private bool _cargado;

    public CitaFormPage(CitaFormViewModel viewModel)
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

    // Tocar la tarjeta del servicio también lo marca/desmarca (más cómodo en pantallas táctiles)
    private void OnServicioTapped(object? sender, TappedEventArgs e)
    {
        if (sender is BindableObject { BindingContext: ServicioSeleccionable item })
            item.Seleccionado = !item.Seleccionado;
    }
}
