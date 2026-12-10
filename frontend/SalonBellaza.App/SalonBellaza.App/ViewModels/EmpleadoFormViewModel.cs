using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using SalonBellaza.App.Helpers;
using SalonBellaza.App.Models;
using SalonBellaza.App.Models.Requests;
using SalonBellaza.App.Services.Interface;
using System.Collections.ObjectModel;

namespace SalonBellaza.App.ViewModels;

public partial class EmpleadoFormViewModel : BaseViewModel, IQueryAttributable
{
    private readonly IEmpleadoService _empleadoService;
    private readonly IEspecialidadService _especialidadService;
    private bool _inicializado;
    private int _idPendiente;

    public ObservableCollection<Especialidad> Especialidades { get; } = new ObservableCollection<Especialidad>();

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(EsEdicion))]
    private int id;

    [ObservableProperty] private string codigo = string.Empty;
    [ObservableProperty] private string nombre = string.Empty;
    [ObservableProperty] private string? telefono;
    [ObservableProperty] private Especialidad? especialidadSeleccionada;
    [ObservableProperty] private bool isActive = true;

    public bool EsEdicion => Id > 0;

    public EmpleadoFormViewModel(IEmpleadoService empleadoService, IEspecialidadService especialidadService)
    {
        _empleadoService = empleadoService;
        _especialidadService = especialidadService;
        Title = "Nuevo empleado";
    }

    public void ApplyQueryAttributes(IDictionary<string, object> query)
    {
        _idPendiente = LeerId(query);
        if (_idPendiente > 0)
            Title = "Editar empleado";

        if (_inicializado && _idPendiente > 0)
            _ = InicializarAsync();
    }

    // Se llama desde OnAppearing de la página
    public async Task InicializarAsync()
    {
        _inicializado = true;

        await EjecutarAsync(async () =>
        {
            var especialidades = await _especialidadService.GetAllAsync();
            Empleado? empleado = _idPendiente > 0 ? await _empleadoService.GetByIdAsync(_idPendiente) : null;

            // Solo especialidades activas (más la actual del empleado, aunque esté inactiva)
            Especialidades.Clear();
            foreach (var esp in especialidades.Where(e => e.IsActive || e.Id == empleado?.EspecialidadId))
                Especialidades.Add(esp);

            if (empleado is not null)
            {
                Id = empleado.Id;
                Codigo = empleado.Codigo;
                Nombre = empleado.Nombre;
                Telefono = empleado.Telefono;
                IsActive = empleado.IsActive;
                EspecialidadSeleccionada = Especialidades.FirstOrDefault(e => e.Id == empleado.EspecialidadId);
            }
        });
    }

    [RelayCommand]
    private async Task GuardarAsync()
    {
        var errores = new List<string>();
        if (Validacion.Vacio(Codigo)) errores.Add("El código es obligatorio.");
        else if (Codigo.Trim().Length > 20) errores.Add("El código no puede superar 20 caracteres.");
        if (Validacion.Vacio(Nombre)) errores.Add("El nombre es obligatorio.");
        else if (Nombre.Trim().Length > 100) errores.Add("El nombre no puede superar 100 caracteres.");
        if (!Validacion.Vacio(Telefono) && !Validacion.EsTelefono(Telefono)) errores.Add("El teléfono no tiene un formato válido.");
        if (EspecialidadSeleccionada is null) errores.Add("Selecciona una especialidad.");

        if (!await ValidarAsync(errores))
            return;

        var request = new EmpleadoRequest
        {
            Codigo = Codigo.Trim(),
            Nombre = Nombre.Trim(),
            Telefono = Validacion.NuloSiVacio(Telefono),
            EspecialidadId = EspecialidadSeleccionada!.Id,
            IsActive = IsActive
        };

        await EjecutarAsync(async () =>
        {
            if (EsEdicion)
                await _empleadoService.UpdateAsync(Id, request);
            else
                await _empleadoService.CreateAsync(request);

            await MostrarExitoAsync(EsEdicion ? "Empleado actualizado correctamente." : "Empleado registrado correctamente.");
            await Shell.Current.GoToAsync("..");
        });
    }

    [RelayCommand]
    private async Task CancelarAsync() => await Shell.Current.GoToAsync("..");
}
