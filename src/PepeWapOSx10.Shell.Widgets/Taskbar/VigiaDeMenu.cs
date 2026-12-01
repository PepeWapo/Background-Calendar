using System.Runtime.InteropServices;
using System.Text;

namespace PepeWapOSx10.Shell.Widgets;

/// <summary>Qué tiene que hacer la bandeja después de reenviar un click.</summary>
internal enum EstadoDelMenu
{
    /// <summary>Seguir abierta.</summary>
    Esperar,

    /// <summary>Se eligió algo, se clickeó afuera o se abrió una ventana.</summary>
    Cerrar,
}

/// <summary>
/// Sigue el menú que una app abre en respuesta a un click en su ícono, para
/// saber cuándo cerrar la bandeja.
/// </summary>
/// <remarks>
/// No hay una señal común: solo algunos menús son los de Windows (Vanguard,
/// Steam o Chrome dibujan los suyos, y el de Steam ni siquiera es del proceso
/// del ícono). Se comparan las ventanas visibles de antes y después del click:
/// las que aparecen enseguida son el menú, y las que sume después el mismo
/// proceso, sus submenús.
///
/// Que el menú se cierre no dice si se eligió algo, así que se mira dónde fue
/// el último botón apretado: sobre el menú cuenta como elección; sobre la
/// bandeja o sin ningún click (Escape) la deja abierta.
/// </remarks>
internal sealed class VigiaDeMenu
{
    private static readonly TimeSpan PlazoDeAparicion = TimeSpan.FromMilliseconds(1500);
    private static readonly TimeSpan GraciaDeCierre = TimeSpan.FromMilliseconds(200);

    private readonly IntPtr _bandeja;
    private readonly HashSet<IntPtr> _previas;
    private readonly HashSet<IntPtr> _menu = [];
    private readonly HashSet<uint> _procesosDelMenu = [];
    private DateTime _inicio;
    private DateTime? _sinMenuDesde;
    private bool _habiaBoton = true;
    private bool _ultimoClickEnElMenu;
    private bool _clickAfuera;
    private DateTime? _soltadoAfueraDesde;

    /// <summary>Se crea antes del click: toma las ventanas que ya estaban.</summary>
    public VigiaDeMenu(IntPtr bandeja)
    {
        _bandeja = bandeja;
        _previas = [.. Visibles()];
    }

    /// <summary>Se llama apenas enviado el click, antes del primer <see cref="Mirar"/>.</summary>
    public void Empezar() => _inicio = DateTime.UtcNow;

    public EstadoDelMenu Mirar()
    {
        var ahora = DateTime.UtcNow;
        var visibles = Visibles();

        foreach (var ventana in visibles)
        {
            if (_previas.Contains(ventana) || _menu.Contains(ventana) || !EsAjena(ventana, out var proceso))
                continue;

            if (ahora - _inicio > PlazoDeAparicion && !_procesosDelMenu.Contains(proceso))
                continue;

            // Una ventana común no es un menú: la app se abrió y la bandeja ya
            // no hace falta.
            if (EsVentanaComun(ventana))
                return EstadoDelMenu.Cerrar;

            _menu.Add(ventana);
            _procesosDelMenu.Add(proceso);
        }

        var hayBoton = BotonApretado(VK_LBUTTON) || BotonApretado(VK_RBUTTON);
        if (hayBoton && !_habiaBoton && GetCursorPos(out var cursor))
        {
            var debajo = GetAncestor(WindowFromPoint(cursor), GA_ROOT);
            _ultimoClickEnElMenu = _menu.Contains(debajo);
            _clickAfuera |= !_ultimoClickEnElMenu && debajo != _bandeja;
        }

        _habiaBoton = hayBoton;

        // El click afuera cierra recién un momento después de soltar: si fue en
        // el botón de la bandeja, es ese botón el que la cierra; cerrándola al
        // apretar, él mismo la volvería a abrir.
        if (_clickAfuera)
        {
            if (hayBoton)
                return EstadoDelMenu.Esperar;

            _soltadoAfueraDesde ??= ahora;
            return ahora - _soltadoAfueraDesde < GraciaDeCierre ? EstadoDelMenu.Esperar : EstadoDelMenu.Cerrar;
        }

        if (_menu.Count == 0 || _menu.Any(visibles.Contains))
        {
            _sinMenuDesde = null;
            return EstadoDelMenu.Esperar;
        }

        // Un instante de gracia: al pasar de un menú a su submenú puede no
        // haber ninguno visible.
        _sinMenuDesde ??= ahora;
        if (ahora - _sinMenuDesde < GraciaDeCierre)
            return EstadoDelMenu.Esperar;

        if (_ultimoClickEnElMenu)
            return EstadoDelMenu.Cerrar;

        _menu.Clear();
        return EstadoDelMenu.Esperar;
    }

    private static List<IntPtr> Visibles()
    {
        var ventanas = new List<IntPtr>();
        EnumWindows((ventana, _) =>
        {
            if (IsWindowVisible(ventana))
                ventanas.Add(ventana);
            return true;
        }, IntPtr.Zero);
        return ventanas;
    }

    /// <summary>Descarta las propias, los tooltips y el desborde de Windows.</summary>
    private static bool EsAjena(IntPtr ventana, out uint proceso)
    {
        GetWindowThreadProcessId(ventana, out proceso);
        if (proceso == (uint)Environment.ProcessId)
            return false;

        var clase = new StringBuilder(128);
        GetClassName(ventana, clase, clase.Capacity);
        return clase.ToString() is not ("tooltips_class32" or "NotifyIconOverflowWindow");
    }

    /// <summary>
    /// Con barra de título y sin quedar siempre encima. La barra sola no
    /// alcanza: el menú de Steam la declara, pero es <c>topmost</c>.
    /// </summary>
    private static bool EsVentanaComun(IntPtr ventana) =>
        ((long)GetWindowLongPtr(ventana, GWL_STYLE) & WS_CAPTION) == WS_CAPTION
        && ((long)GetWindowLongPtr(ventana, GWL_EXSTYLE) & WS_EX_TOPMOST) == 0;

    private static bool BotonApretado(int tecla) => (GetAsyncKeyState(tecla) & 0x8000) != 0;

    // ===================== interop =====================

    private delegate bool EnumWindowsProc(IntPtr hWnd, IntPtr lParam);

    [DllImport("user32.dll")]
    private static extern bool EnumWindows(EnumWindowsProc lpEnumFunc, IntPtr lParam);

    [DllImport("user32.dll")]
    private static extern bool IsWindowVisible(IntPtr hWnd);

    [DllImport("user32.dll")]
    private static extern uint GetWindowThreadProcessId(IntPtr hWnd, out uint lpdwProcessId);

    [DllImport("user32.dll", CharSet = CharSet.Unicode)]
    private static extern int GetClassName(IntPtr hWnd, StringBuilder lpClassName, int nMaxCount);

    [DllImport("user32.dll", EntryPoint = "GetWindowLongPtrW")]
    private static extern IntPtr GetWindowLongPtr(IntPtr hWnd, int nIndex);

    [DllImport("user32.dll")]
    private static extern short GetAsyncKeyState(int vKey);

    [DllImport("user32.dll")]
    private static extern bool GetCursorPos(out Punto lpPoint);

    [DllImport("user32.dll")]
    private static extern IntPtr WindowFromPoint(Punto point);

    [DllImport("user32.dll")]
    private static extern IntPtr GetAncestor(IntPtr hWnd, uint gaFlags);

    [StructLayout(LayoutKind.Sequential)]
    private struct Punto
    {
        public int X;
        public int Y;
    }

    private const int GWL_STYLE = -16;
    private const long WS_CAPTION = 0x00C00000;
    private const int GWL_EXSTYLE = -20;
    private const long WS_EX_TOPMOST = 0x00000008;
    private const uint GA_ROOT = 2;
    private const int VK_LBUTTON = 0x01;
    private const int VK_RBUTTON = 0x02;
}
