using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using SalonBellaza.App.Helpers;
using SalonBellaza.App.Models;
using SalonBellaza.App.Models.Requests;
using SalonBellaza.App.Services.Interface;
using System.Collections.ObjectModel;
using System.Globalization;

namespace SalonBellaza.App.ViewModels;

public partial class ServicioFormViewModel : BaseViewModel, IQueryAttributable
{
    private readonly IServicioService _servicioService;
    private readonly ICategoriaServicioService _categoriaService;
    private bool _inicializado;
    private int _idPendiente;

    public ObservableCollection<CategoriaServicio> Categorias { get; } = new ObservableCollection<CategoriaServicio>();

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(EsEdicion))]
    private int id;

    [ObservableProperty] private string codigo = string.Empty;
    [ObservableProperty] private string nombre = string.Empty;
    [ObservableProperty] private string? descripcion;
    [ObservableProperty] private string precio = string.Empty;
    [ObservableProperty] private string duracion = string.Empty;
    [ObservableProperty] private CategoriaServicio? categoriaSeleccionada;
    [ObservableProperty] private bool isActive = true;

    public bool EsEdicion => Id > 0;

    public ServicioFormViewModel(IServicioService servicioService, ICategoriaServicioService categoriaService)
    {
        _servicioService = servicioService;
        _categoriaService = categoriaService;
        Title = "Nuevo servicio";
    }

    public void ApplyQueryAttributes(IDictionary<string, object> query)
    {
        _idPendiente = LeerId(query);
        if (_idPendiente > 0)
            Title = "Editar servicio";

        if (_inicializado && _idPendiente > 0)
            _ = InicializarAsync();
    }

    public async Task InicializarAsync()
    {
        _inicializado = true;

        await EjecutarAsync(async () =>
        {
            var categorias = await _categoriaService.GetAllAsync();
            Servicio? servicio = _idPendiente > 0 ? await _servicioService.GetByIdAsync(_idPendiente) : null;

            Categorias.Clear();
            foreach (var cat in categorias.Where(c => c.IsActive || c.Id == servicio?.CategoriaId))
                Categorias.Add(cat);

            if (servicio is not null)
            {
                Id = servicio.Id;
                Codigo = servicio.Codigo;
                Nombre = servicio.Nombre;
                Descripcion = servicio.Descripcion;
                Precio = servicio.Precio.ToString("0.00", CultureInfo.InvariantCulture);
                Duracion = servicio.DuracionMinutos.ToString(CultureInfo.InvariantCulture);
                IsActive = servicio.IsActive;
                CategoriaSeleccionada = Categorias.FirstOrDefault(c => c.Id == servicio.CategoriaId);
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
        else if (Nombre.Trim().Length > 75) errores.Add("El nombre no puede superar 75 caracteres.");
        if ((Descripcion?.Trim().Length ?? 0) > 500) errores.Add("La descripción no puede superar 500 caracteres.");

        if (!Validacion.TryDecimal(Precio, out var precioValor))
            errores.Add("El precio debe ser un número (ej. 250.00).");
        else if (precioValor <= 0 || precioValor > 999999)
            errores.Add("El precio debe ser mayor a 0 y menor a 999,999.");

        if (!Validacion.TryEntero(Duracion, out var duracionValor))
            errores.Add("La duración debe ser un número entero de minutos.");
        else if (duracionValor < 5 || duracionValor > 600)
            errores.Add("La duración debe estar entre 5 y 600 minutos.");

        if (CategoriaSeleccionada is null) errores.Add("Selecciona una categoría.");

        if (!await ValidarAsync(errores))
            return;

        var request = new ServicioRequest
        {
            Codigo = Codigo.Trim(),
            Nombre = Nombre.Trim(),
            Descripcion = Validacion.NuloSiVacio(Descripcion),
            Precio = precioValor,
            DuracionMinutos = duracionValor,
            CategoriaId = CategoriaSeleccionada!.Id,
            IsActive = IsActive
        };

        await EjecutarAsync(async () =>
        {
            if (EsEdicion)
                await _servicioService.UpdateAsync(Id, request);
            else
                await _servicioService.CreateAsync(request);

            await MostrarExitoAsync(EsEdicion ? "Servicio actualizado." : "Servicio registrado.");
            await Shell.Current.GoToAsync("..");
        });
    }

    [RelayCommand]
    private async Task CancelarAsync() => await Shell.Current.GoToAsync("..");
}
