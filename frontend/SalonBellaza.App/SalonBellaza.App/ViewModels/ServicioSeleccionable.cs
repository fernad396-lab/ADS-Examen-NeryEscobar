using CommunityToolkit.Mvvm.ComponentModel;
using SalonBellaza.App.Models;

namespace SalonBellaza.App.ViewModels;

// Envoltorio para elegir varios servicios con CheckBox en el formulario de cita (detalle de la cita)
public partial class ServicioSeleccionable : ObservableObject
{
    private readonly Action _alCambiar;

    public Servicio Servicio { get; }

    [ObservableProperty]
    private bool seleccionado;

    public ServicioSeleccionable(Servicio servicio, bool seleccionado, Action alCambiar)
    {
        Servicio = servicio;
        this.seleccionado = seleccionado;
        _alCambiar = alCambiar;
    }

    partial void OnSeleccionadoChanged(bool value) => _alCambiar();
}
