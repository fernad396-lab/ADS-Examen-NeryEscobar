using SalonBellaza.App.ViewModels;

namespace SalonBellaza.App.View;

public partial class HorarioFormPage : PaginaBase
{
    private readonly HorarioFormViewModel _viewModel;
    private bool _cargado;

    public HorarioFormPage(HorarioFormViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = _viewModel = viewModel;
    }

    // Carga los catálogos (y el registro a editar) solo la primera vez que aparece
    protected override async void OnAppearing()
    {
        base.OnAppearing();
        if (_cargado)
            return;

        _cargado = true;
        await _viewModel.InicializarAsync();
    }
}
