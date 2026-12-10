using SalonBellaza.App.ViewModels;

namespace SalonBellaza.App.View;

public partial class EmpleadoFormPage : PaginaBase
{
    private readonly EmpleadoFormViewModel _viewModel;
    private bool _cargado;

    public EmpleadoFormPage(EmpleadoFormViewModel viewModel)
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
