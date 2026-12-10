using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using SalonBellaza.App.Helpers;
using SalonBellaza.App.Models.Requests;
using SalonBellaza.App.Services.Interface;

namespace SalonBellaza.App.ViewModels;

public partial class EspecialidadFormViewModel : BaseViewModel, IQueryAttributable
{
    private readonly IEspecialidadService _especialidadService;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(EsEdicion))]
    private int id;

    [ObservableProperty] private string nombre = string.Empty;
    [ObservableProperty] private string? descripcion;
    [ObservableProperty] private bool isActive = true;

    public bool EsEdicion => Id > 0;

    public EspecialidadFormViewModel(IEspecialidadService especialidadService)
    {
        _especialidadService = especialidadService;
        Title = "Nueva especialidad";
    }

    public void ApplyQueryAttributes(IDictionary<string, object> query)
    {
        var idRecibido = LeerId(query);
        if (idRecibido <= 0)
            return;

        Title = "Editar especialidad";
        _ = EjecutarAsync(async () =>
        {
            var esp = await _especialidadService.GetByIdAsync(idRecibido);
            Id = esp.Id;
            Nombre = esp.Nombre;
            Descripcion = esp.Descripcion;
            IsActive = esp.IsActive;
        });
    }

    [RelayCommand]
    private async Task GuardarAsync()
    {
        var errores = new List<string>();
        if (Validacion.Vacio(Nombre)) errores.Add("El nombre es obligatorio.");
        else if (Nombre.Trim().Length > 60) errores.Add("El nombre no puede superar 60 caracteres.");
        if ((Descripcion?.Trim().Length ?? 0) > 200) errores.Add("La descripción no puede superar 200 caracteres.");

        if (!await ValidarAsync(errores))
            return;

        var request = new EspecialidadRequest
        {
            Nombre = Nombre.Trim(),
            Descripcion = Validacion.NuloSiVacio(Descripcion),
            IsActive = IsActive
        };

        await EjecutarAsync(async () =>
        {
            if (EsEdicion)
                await _especialidadService.UpdateAsync(Id, request);
            else
                await _especialidadService.CreateAsync(request);

            await MostrarExitoAsync(EsEdicion ? "Especialidad actualizada." : "Especialidad registrada.");
            await Shell.Current.GoToAsync("..");
        });
    }

    [RelayCommand]
    private async Task CancelarAsync() => await Shell.Current.GoToAsync("..");
}
