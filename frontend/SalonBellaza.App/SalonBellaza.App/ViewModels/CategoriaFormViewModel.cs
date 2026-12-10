using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using SalonBellaza.App.Helpers;
using SalonBellaza.App.Models.Requests;
using SalonBellaza.App.Services.Interface;

namespace SalonBellaza.App.ViewModels;

public partial class CategoriaFormViewModel : BaseViewModel, IQueryAttributable
{
    private readonly ICategoriaServicioService _categoriaService;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(EsEdicion))]
    private int id;

    [ObservableProperty] private string nombre = string.Empty;
    [ObservableProperty] private bool isActive = true;

    public bool EsEdicion => Id > 0;

    public CategoriaFormViewModel(ICategoriaServicioService categoriaService)
    {
        _categoriaService = categoriaService;
        Title = "Nueva categoría";
    }

    public void ApplyQueryAttributes(IDictionary<string, object> query)
    {
        var idRecibido = LeerId(query);
        if (idRecibido <= 0)
            return;

        Title = "Editar categoría";
        _ = EjecutarAsync(async () =>
        {
            var categoria = await _categoriaService.GetByIdAsync(idRecibido);
            Id = categoria.Id;
            Nombre = categoria.Nombre;
            IsActive = categoria.IsActive;
        });
    }

    [RelayCommand]
    private async Task GuardarAsync()
    {
        var errores = new List<string>();
        if (Validacion.Vacio(Nombre)) errores.Add("El nombre es obligatorio.");
        else if (Nombre.Trim().Length > 60) errores.Add("El nombre no puede superar 60 caracteres.");

        if (!await ValidarAsync(errores))
            return;

        var request = new CategoriaServicioRequest { Nombre = Nombre.Trim(), IsActive = IsActive };

        await EjecutarAsync(async () =>
        {
            if (EsEdicion)
                await _categoriaService.UpdateAsync(Id, request);
            else
                await _categoriaService.CreateAsync(request);

            await MostrarExitoAsync(EsEdicion ? "Categoría actualizada." : "Categoría registrada.");
            await Shell.Current.GoToAsync("..");
        });
    }

    [RelayCommand]
    private async Task CancelarAsync() => await Shell.Current.GoToAsync("..");
}
