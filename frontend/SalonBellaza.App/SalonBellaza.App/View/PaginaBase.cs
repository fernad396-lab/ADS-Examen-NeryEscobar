namespace SalonBellaza.App.View;

// Página base responsiva: en pantallas anchas (Windows/tablet) centra el contenido
// limitando su ancho a AnchoMaximo; en teléfonos usa todo el ancho disponible.
public class PaginaBase : ContentPage
{
    public static readonly BindableProperty AnchoMaximoProperty =
        BindableProperty.Create(nameof(AnchoMaximo), typeof(double), typeof(PaginaBase), 1100d);

    public double AnchoMaximo
    {
        get => (double)GetValue(AnchoMaximoProperty);
        set => SetValue(AnchoMaximoProperty, value);
    }

    protected override void OnSizeAllocated(double width, double height)
    {
        base.OnSizeAllocated(width, height);

        var lateral = width > AnchoMaximo ? Math.Floor((width - AnchoMaximo) / 2) : 0;
        if (Math.Abs(Padding.Left - lateral) > 0.5)
            Padding = new Thickness(lateral, 0, lateral, 0);
    }
}
