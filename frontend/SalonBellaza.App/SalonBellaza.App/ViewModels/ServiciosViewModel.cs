using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using SalonBellaza.App.Models;
using SalonBellaza.App.Services.Interface;
using System.Collections.ObjectModel;

namespace SalonBellaza.App.ViewModels;

public partial class ServiciosViewModel : BaseViewModel, IQueryAttributable
{
    private readonly IServicioService _servicioService;
    private readonly ICategoriaServicioService _categoriaService;
    private List<Servicio> _todos = new List<Servicio>();
    private bool _actualizandoFiltros;
    private int _categoriaInicial;
    private static readonly CategoriaServicio Todas = new CategoriaServicio { Id = 0, Nombre = "Todas las categorías" };

    public ObservableCollection<Servicio> Servicios { get; } = new ObservableCollection<Servicio>();
    public ObservableCollection<CategoriaServicio> Categorias { get; } = new ObservableCollection<CategoriaServicio>();

    [ObservableProperty] private string textoBusqueda = string.Empty;
    [ObservableProperty] private CategoriaServicio? categoriaFiltro;
    [ObservableProperty] private string resumen = string.Empty;

    public ServiciosViewModel(IServicioService servicioService, ICategoriaServicioService categoriaService)
    {
        _servicioService = servicioService;
        _categoriaService = categoriaService;
        Title = "Servicios";
    }

    // Permite llegar filtrado desde Categorías: //servicios?categoriaId=2
    public void ApplyQueryAttributes(IDictionary<string, object> query)
    {
        var categoriaId = LeerId(query, "categoriaId");
        if (categoriaId > 0)
            _categoriaInicial = categoriaId;
    }

    partial void OnTextoBusquedaChanged(string value) => AplicarBusqueda();

    // Al cambiar la categoría se vuelve a consultar la API con ?categoriaId=
    partial void OnCategoriaFiltroChanged(CategoriaServicio? value)
    {
        if (!_actualizandoFiltros)
            CargarCommand.Execute(null);
    }

    [RelayCommand]
    private async Task CargarAsync()
    {
        ActualizarRol();
        await EjecutarAsync(async () =>
        {
            var categorias = await _categoriaService.GetAllAsync();

            var seleccion = _categoriaInicial > 0 ? _categoriaInicial : CategoriaFiltro?.Id ?? 0;
            _categoriaInicial = 0;

            _actualizandoFiltros = true;
            Categorias.Clear();
            Categorias.Add(Todas);
            foreach (var cat in categorias)
                Categorias.Add(cat);
            CategoriaFiltro = Categorias.FirstOrDefault(c => c.Id == seleccion) ?? Todas;
            _actualizandoFiltros = false;

            // GET api/servicio?categoriaId=
            _todos = await _servicioService.GetAllAsync(seleccion > 0 ? seleccion : null);
        });

        _actualizandoFiltros = false;
        AplicarBusqueda();
    }

    private void AplicarBusqueda()
    {
        var texto = TextoBusqueda?.Trim() ?? string.Empty;
        var filtrados = _todos.Where(s => texto.Length == 0
            || s.Nombre.Contains(texto, StringComparison.OrdinalIgnoreCase)
            || s.Codigo.Contains(texto, StringComparison.OrdinalIgnoreCase)).ToList();

        Servicios.Clear();
        foreach (var servicio in filtrados)
            Servicios.Add(servicio);

        Resumen = $"{filtrados.Count} servicios · precio promedio L {(filtrados.Count == 0 ? 0 : filtrados.Average(s => s.Precio)):N2}";
    }

    [RelayCommand]
    private async Task NuevoAsync() => await Shell.Current.GoToAsync("servicioform");

    [RelayCommand]
    private async Task EditarAsync(Servicio servicio) => await Shell.Current.GoToAsync($"servicioform?id={servicio.Id}");

    [RelayCommand]
    private async Task DesactivarAsync(Servicio servicio)
    {
        if (!servicio.IsActive)
        {
            await MostrarAlertaAsync("Aviso", "Este servicio ya está inactivo.");
            return;
        }

        if (!await ConfirmarAsync("Desactivar servicio", $"¿Desactivar \"{servicio.Nombre}\"? Ya no se podrá agendar.", "Sí, desactivar"))
            return;

        if (await EjecutarAsync(() => _servicioService.DeleteAsync(servicio.Id)))
        {
            await MostrarExitoAsync($"\"{servicio.Nombre}\" fue desactivado.");
            await CargarAsync();
        }
    }

    // Eliminación definitiva (solo Admin). La API la rechaza si tiene registros relacionados.
    [RelayCommand]
    private async Task EliminarAsync(Servicio servicio)
    {
        if (!await ConfirmarAsync("Eliminar definitivamente",
                $"¿Eliminar \"{servicio.Nombre}\"? Esta acción no se puede deshacer. Si tiene registros relacionados no se podrá eliminar; en ese caso desactívalo.",
                "Sí, eliminar"))
            return;

        if (await EjecutarAsync(() => _servicioService.EliminarAsync(servicio.Id)))
        {
            await MostrarExitoAsync("Registro eliminado definitivamente.");
            await CargarAsync();
        }
    }
}
