using System.Runtime.InteropServices;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Input;
using System.Windows.Interop;

namespace PepeWapOSx10.Shell.Widgets;

/// <summary>
/// Los íconos del área de notificación de Windows dentro de un contenedor
/// propio. Click y click derecho se reenvían al ícono real
/// (<see cref="BandejaDelSistema"/>).
/// </summary>
internal sealed class BandejaPopover : PopoverBase
{
    private const int Columnas = 5;
    private static readonly TimeSpan IntervaloDeVigilancia = TimeSpan.FromMilliseconds(25);
    private static readonly TimeSpan IntervaloEnReposo = TimeSpan.FromMilliseconds(50);

    private int _turno;

    public BandejaPopover() : base("bandeja", new ContentControl { Focusable = false })
    {
        // El contenido se arma acá y no en la llamada a la base porque los
        // botones necesitan esta instancia.
        ((ContentControl)((Border)Content).Child).Content = Armar();
    }

    private UIElement Armar()
    {
        var iconos = BandejaDelSistema.Leer();
        if (iconos.Count == 0)
        {
            return new TextBlock
            {
                Text = "No se pudo leer la bandeja",
                Foreground = Paleta.TextoApagado,
                FontSize = 12,
                Margin = new Thickness(8),
            };
        }

        var grilla = new UniformGrid { Columns = Math.Min(Columnas, iconos.Count) };
        foreach (var icono in iconos)
        {
            var boton = new Button
            {
                Content = new Image { Source = icono.Icono, Width = 20, Height = 20 },
                Style = Paleta.Estilo("PopoverItemStyle"),
                HorizontalContentAlignment = HorizontalAlignment.Center,
                Padding = new Thickness(9),
                ToolTip = icono.Texto,
            };

            boton.Click += (_, _) => Reenviar(icono, derecho: false);
            boton.MouseRightButtonUp += (_, e) =>
            {
                e.Handled = true;
                Reenviar(icono, derecho: true);
            };
            grilla.Children.Add(boton);
        }

        return grilla;
    }

    /// <summary>
    /// Reenvía el click y deja la bandeja abierta hasta que se elija algo en el
    /// menú de la app (<see cref="VigiaDeMenu"/>).
    /// </summary>
    private async void Reenviar(IconoDeBandeja icono, bool derecho)
    {
        // Otro click reemplaza al que se estaba siguiendo.
        var turno = ++_turno;

        // El click real y el menú de la app le sacan el foco al popover.
        RetenerAbierto = true;

        var ventana = new WindowInteropHelper(this).Handle;
        var vigia = new VigiaDeMenu(ventana);
        await BandejaDelSistema.Click(icono, derecho, ventana);
        vigia.Empezar();

        var intervalo = IntervaloDeVigilancia;
        while (turno == _turno && !Cerrado)
        {
            var estado = vigia.Mirar();
            if (estado == EstadoDelMenu.Cerrar)
            {
                Cerrar();
                return;
            }

            if (estado == EstadoDelMenu.SinMenu)
            {
                // Con el foco de vuelta, alcanza con el cierre de siempre.
                if (RecuperarFoco(ventana, vigia.HuboMenu))
                {
                    RetenerAbierto = false;
                    return;
                }

                vigia.Reposar();
                intervalo = IntervaloEnReposo;
            }

            await Task.Delay(intervalo);
        }
    }

    /// <remarks>
    /// Si no apareció ningún menú y el foco se fue, no se lo pide: puede haberse
    /// abierto un panel del sistema (no se detectan como ventanas nuevas) y
    /// pedirlo lo cerraría.
    /// </remarks>
    private bool RecuperarFoco(IntPtr ventana, bool huboMenu)
    {
        if (GetForegroundWindow() == ventana)
            return true;

        if (!huboMenu)
            return false;

        Activate();
        return GetForegroundWindow() == ventana;
    }

    [DllImport("user32.dll")]
    private static extern IntPtr GetForegroundWindow();
}
