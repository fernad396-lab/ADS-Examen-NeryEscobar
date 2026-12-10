using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using SalonBellaza.App.Models;
using SalonBellaza.App.Services.Interface;
using System.Collections.ObjectModel;

namespace SalonBellaza.App.ViewModels;

public partial class CategoriasViewModel : BaseViewModel
{
    private readonly ICategoriaServicioService _categoriaService;
    private List<CategoriaServicio> _todas = new List<CategoriaServicio>();

    public ObservableCollection<CategoriaServicio> Categorias { get; } = new ObservableCollection<CategoriaServicio>();

    [ObservableProperty] private string textoBusqueda = string.Empty;
    [ObservableProperty] private string resumen = string.Empty;

    public CategoriasViewModel(ICategoriaServicioService categoriaService)
    {
        _categoriaService = categoriaService;
        Title = "Categorías";
    }

    partial void OnTextoBusquedaChanged(string value) => AplicarFiltro();

    [RelayCommand]
    private async Task CargarAsync()
    {
        ActualizarRol();
        await EjecutarAsync(async () => _todas = await _categoriaService.GetAllAsync());
        AplicarFiltro();
    }

    private void AplicarFiltro()
    {
        var texto = TextoBusqueda?.Trim() ?? string.Empty;
        var filtradas = _todas.Where(c => texto.Length == 0 || c.Nombre.Contains(texto, StringComparison.OrdinalIgnoreCase)).ToList();

        Categorias.Clear();
        foreach (var cat in filtradas)
            Categorias.Add(cat);

        Resumen = $"{filtradas.Count} categorías · {_todas.Count(c => c.IsActive)} activas";
    }

    [RelayCommand]
    private async Task NuevoAsync() => await Shell.Current.GoToAsync("categoriaform");

    [RelayCommand]
    private async Task EditarAsync(CategoriaServicio categoria) => await Shell.Current.GoToAsync($"categoriaform?id={categoria.Id}");

    [RelayCommand]
    private async Task VerServiciosAsync(CategoriaServicio categoria) => await Shell.Current.GoToAsync($"//servicios?categoriaId={categoria.Id}");

    [RelayCommand]
    private async Task DesactivarAsync(CategoriaServicio categoria)
    {
        if (!categoria.IsActive)
        {
            await MostrarAlertaAsync("Aviso", "Esta categoría ya está inactiva.");
            return;
        }

        if (!await ConfirmarAsync("Desactivar categoría", $"¿Desactivar la categoría \"{categoria.Nombre}\"?", "Sí, desactivar"))
            return;

        if (await EjecutarAsync(() => _categoriaService.DeleteAsync(categoria.Id)))
        {
            await MostrarExitoAsync($"La categoría \"{categoria.Nombre}\" fue desactivada.");
            await CargarAsync();
        }
    }

    // Eliminación definitiva (solo Admin). La API la rechaza si tiene registros relacionados.
    [RelayCommand]
    private async Task EliminarAsync(CategoriaServicio categoria)
    {
        if (!await ConfirmarAsync("Eliminar definitivamente",
                $"¿Eliminar la categoría \"{categoria.Nombre}\"? Esta acción no se puede deshacer. Si tiene registros relacionados no se podrá eliminar; en ese caso desactívalo.",
                "Sí, eliminar"))
            return;

        if (await EjecutarAsync(() => _categoriaService.EliminarAsync(categoria.Id)))
        {
            await MostrarExitoAsync("Registro eliminado definitivamente.");
            await CargarAsync();
        }
    }
}
