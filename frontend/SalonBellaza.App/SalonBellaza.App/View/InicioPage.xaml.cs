using SalonBellaza.App.ViewModels;

namespace SalonBellaza.App.View;

public partial class InicioPage : PaginaBase
{
    private readonly InicioViewModel _viewModel;

    public InicioPage(InicioViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = _viewModel = viewModel;
    }

    // Se recarga cada vez que se vuelve al dashboard
    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await _viewModel.CargarCommand.ExecuteAsync(null);
    }
}
