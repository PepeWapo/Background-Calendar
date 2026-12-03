using System.Diagnostics;
using System.Runtime.InteropServices;
using System.Text;
using System.Windows;
using System.Windows.Interop;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace PepeWapOSx10.Shell.Widgets;

/// <summary>Un ícono del área de notificación de Windows.</summary>
/// <param name="Toolbar">El ToolbarWindow32 de Explorer donde vive el ícono.</param>
/// <param name="Indice">Posición del botón dentro de esa barra.</param>
internal sealed record IconoDeBandeja(string Texto, ImageSource? Icono, IntPtr Toolbar, int Indice, bool EnLaBarra);

/// <summary>
/// Lee los íconos del área de notificación que Explorer mantiene y les
/// reenvía los clicks, para mostrarlos en un contenedor propio.
/// </summary>
/// <remarks>
/// Windows no tiene API pública para esto: los íconos viven como botones de
/// dos <c>ToolbarWindow32</c> dentro de Explorer (los visibles en la barra y los
/// del desborde), y cada botón guarda un puntero a una estructura interna
/// (<c>TRAYDATA</c>: ventana dueña, id, mensaje, <c>HICON</c>). Se leen con
/// <c>TB_GETBUTTON</c> sobre memoria reservada dentro del proceso de Explorer —
/// el truco clásico de las réplicas de bandeja.
///
/// Los clicks <b>no</b> se mandan a la ventana dueña con el mensaje de
/// callback: según la versión del protocolo (<c>NOTIFYICON_VERSION_4</c> o no)
/// cambia el formato de wParam/lParam, y Explorer es el único que la sabe. En
/// cambio se le simula el click al botón de la barra de Explorer y es él quien
/// arma la notificación correcta — por eso la barra real tiene que seguir viva
/// (escondida, pero viva).
///
/// Es frágil por construcción: depende de la estructura interna de Windows 10.
/// Si no encuentra algo, devuelve una lista vacía en vez de fallar.
/// </remarks>
internal static class BandejaDelSistema
{
    public static IReadOnlyList<IconoDeBandeja> Leer()
    {
        var iconos = new List<IconoDeBandeja>();
        foreach (var (toolbar, enLaBarra) in BuscarBarras())
        {
            try
            {
                LeerBarra(toolbar, enLaBarra, iconos);
            }
            catch (Exception ex) when (ex is InvalidOperationException or ArgumentException)
            {
                // una barra ilegible no tiene que tirar abajo a la otra.
            }
        }

        return iconos;
    }

    /// <summary>
    /// Hace un click de verdad sobre el ícono de la bandeja real y devuelve el
    /// cursor a su lugar (salvo con el click derecho).
    /// </summary>
    /// <remarks>
    /// Se probó antes mandarle el click al <c>ToolbarWindow32</c> con
    /// <c>WM_LBUTTONDOWN/UP</c> (con y sin <c>WM_MOUSEMOVE</c>, con
    /// <c>PostMessage</c> y <c>SendMessage</c>): los mensajes llegan pero
    /// Explorer no dispara nada, porque el control espera input real. Y mandar
    /// el mensaje de callback directo a la ventana dueña obliga a conocer la
    /// versión del protocolo del ícono (<c>NOTIFYICON_VERSION_4</c> o no), que
    /// solo Explorer sabe. Un click físico lo resuelve él.
    ///
    /// Con la barra de Windows escondida (<see cref="BarraDeWindows"/>) el
    /// desborde se muestra corrido de forma que el ícono quede bajo el cursor:
    /// así el menú de la app se abre donde se hizo el click. Para que no se vea
    /// se lo deja casi transparente (con alfa cero dejaría pasar el click). Los
    /// íconos que están en la barra misma siguen sin poder clickearse.
    ///
    /// La bandeja propia (<paramref name="encima"/>) sigue abierta y queda por
    /// encima del desborde, así que mientras dura el click deja pasar el mouse.
    ///
    /// Si en el punto no está la barra del ícono no se clickea: el click caería
    /// sobre otra aplicación.
    /// </remarks>
    public static async Task Click(IconoDeBandeja icono, bool derecho, IntPtr encima)
    {
        if (!GetCursorPos(out var anterior))
            return;

        // La ventana que contiene la barra del ícono: el desborde o la barra de
        // Windows misma. Las dos están escondidas y se las muestra un instante.
        var desborde = FindWindow(icono.EnLaBarra ? "Shell_TrayWnd" : "NotifyIconOverflowWindow", null);
        if (desborde == IntPtr.Zero)
            return;

        if (!icono.EnLaBarra)
            DarleTamanio(desborde, icono.Toolbar);

        var rect = RectDelBoton(icono);
        if (rect is null)
            return;

        var centro = new Punto { X = (rect.Value.Left + rect.Value.Right) / 2, Y = (rect.Value.Top + rect.Value.Bottom) / 2 };

        var estiloOriginal = GetWindowLongPtr(desborde, GWL_EXSTYLE);
        GetWindowRect(desborde, out var posicionOriginal);
        var estiloDeEncima = GetWindowLongPtr(encima, GWL_EXSTYLE);

        try
        {
            BarraDeWindows.Prestada = true;
            SetWindowLongPtr(encima, GWL_EXSTYLE, (IntPtr)((long)estiloDeEncima | WS_EX_TRANSPARENT));

            Transparentar(desborde, estiloOriginal);
            MostrarBajoElCursor(desborde, icono.Toolbar, centro, anterior);

            await Task.Delay(60);

            // El topmost no se aplica en el primer SetWindowPos sobre un desborde
            // recién mostrado: sin él queda detrás de las ventanas normales y el
            // click cae sobre lo que haya debajo.
            SetWindowPos(desborde, HWND_TOP, 0, 0, 0, 0, SWP_NOMOVE | SWP_NOSIZE | SWP_NOACTIVATE);
            SetWindowPos(desborde, HWND_TOPMOST, 0, 0, 0, 0, SWP_NOMOVE | SWP_NOSIZE | SWP_NOACTIVATE);

            var punto = centro;
            var okc = ClientToScreen(icono.Toolbar, ref punto);
            var enPunto = WindowFromPoint(punto);
            if (!okc || enPunto != icono.Toolbar)
                return;

            SetCursorPos(punto.X, punto.Y);
            await Task.Delay(60);

            mouse_event(derecho ? MOUSEEVENTF_RIGHTDOWN : MOUSEEVENTF_LEFTDOWN, 0, 0, 0, UIntPtr.Zero);
            mouse_event(derecho ? MOUSEEVENTF_RIGHTUP : MOUSEEVENTF_LEFTUP, 0, 0, 0, UIntPtr.Zero);

            // El cursor vuelve a donde estaba, salvo que sea un click derecho: el
            // menú que abre la app se posiciona donde esté el cursor al soltar.
            await Task.Delay(120);
            if (!derecho)
                SetCursorPos(anterior.X, anterior.Y);
        }
        finally
        {
            SetWindowLongPtr(encima, GWL_EXSTYLE, estiloDeEncima);

            // El estilo se restaura ya escondido: si no, el panel de
            // Windows quedaría invisible también fuera de la agenda.
            ShowWindow(desborde, SW_HIDE);
            SetWindowLongPtr(desborde, GWL_EXSTYLE, estiloOriginal);
            SetWindowPos(desborde, IntPtr.Zero, posicionOriginal.Left, posicionOriginal.Top, 0, 0,
                SWP_NOSIZE | SWP_NOZORDER | SWP_NOACTIVATE);
            BarraDeWindows.Prestada = false;
        }
    }

    /// <summary>
    /// Windows recién le da tamaño al desborde cuando alguien lo abre. Con la
    /// barra escondida eso no pasa (por ejemplo tras reiniciar Explorer) y queda
    /// de 0x0: ningún punto cae sobre su barra y el click se descartaba sin avisar.
    /// </summary>
    private static void DarleTamanio(IntPtr desborde, IntPtr toolbar)
    {
        // Sin WS_VISIBLE en la barra, el desborde visible deja pasar los clicks.
        ShowWindow(toolbar, SW_SHOWNA);

        if (!GetWindowRect(desborde, out var ventana) || ventana.Right - ventana.Left >= TamanioMinimoDelDesborde)
            return;

        SetWindowPos(desborde, IntPtr.Zero, 0, 0, TamanioMinimoDelDesborde, TamanioMinimoDelDesborde,
            SWP_NOMOVE | SWP_NOZORDER | SWP_NOACTIVATE);
        SetWindowPos(toolbar, IntPtr.Zero, 0, 0, TamanioMinimoDelDesborde, TamanioMinimoDelDesborde,
            SWP_NOMOVE | SWP_NOZORDER | SWP_NOACTIVATE);
    }

    private static void Transparentar(IntPtr ventana, IntPtr estilo)
    {
        SetWindowLongPtr(ventana, GWL_EXSTYLE, (IntPtr)((long)estilo | WS_EX_LAYERED));
        SetLayeredWindowAttributes(ventana, 0, AlfaCasiInvisible, LWA_ALPHA);
    }

    private static void MostrarBajoElCursor(IntPtr desborde, IntPtr toolbar, Punto centro, Punto cursor)
    {
        if (!ClientToScreen(toolbar, ref centro) || !GetWindowRect(desborde, out var ventana))
            return;

        SetWindowPos(desborde, HWND_TOPMOST, ventana.Left + cursor.X - centro.X, ventana.Top + cursor.Y - centro.Y,
            0, 0, SWP_NOSIZE | SWP_NOACTIVATE | SWP_SHOWWINDOW);
    }

    // ===================== lectura =====================

    private static IEnumerable<(IntPtr Toolbar, bool EnLaBarra)> BuscarBarras()
    {
        var barra = FindWindow("Shell_TrayWnd", null);
        if (barra != IntPtr.Zero)
        {
            var notificacion = FindWindowEx(barra, IntPtr.Zero, "TrayNotifyWnd", null);
            var paginador = FindWindowEx(notificacion, IntPtr.Zero, "SysPager", null);
            var visibles = FindWindowEx(paginador != IntPtr.Zero ? paginador : notificacion, IntPtr.Zero, "ToolbarWindow32", null);
            if (visibles != IntPtr.Zero)
                yield return (visibles, true);
        }

        var desborde = FindWindow("NotifyIconOverflowWindow", null);
        var oculta = FindWindowEx(desborde, IntPtr.Zero, "ToolbarWindow32", null);
        if (oculta != IntPtr.Zero)
            yield return (oculta, false);
    }

    private static void LeerBarra(IntPtr toolbar, bool enLaBarra, List<IconoDeBandeja> destino)
    {
        GetWindowThreadProcessId(toolbar, out var proceso);
        var explorer = OpenProcess(PROCESS_VM_OPERATION | PROCESS_VM_READ | PROCESS_QUERY_INFORMATION, false, proceso);
        if (explorer == IntPtr.Zero)
            return;

        // Memoria remota para que Explorer escriba la respuesta de cada mensaje.
        var remoto = VirtualAllocEx(explorer, IntPtr.Zero, 4096, MEM_COMMIT | MEM_RESERVE, PAGE_READWRITE);
        if (remoto == IntPtr.Zero)
        {
            CloseHandle(explorer);
            return;
        }

        try
        {
            var cantidad = (int)SendMessage(toolbar, TB_BUTTONCOUNT, IntPtr.Zero, IntPtr.Zero);
            for (var i = 0; i < cantidad; i++)
            {
                if (SendMessage(toolbar, TB_GETBUTTON, i, remoto) == IntPtr.Zero)
                    continue;

                var boton = Leer(explorer, remoto, 32);
                if (boton is null)
                    continue;

                var idComando = BitConverter.ToInt32(boton, 4);
                var estado = boton[8];
                if ((estado & TBSTATE_HIDDEN) != 0)
                    continue;

                var datos = Leer(explorer, (IntPtr)BitConverter.ToInt64(boton, 16), 40);
                if (datos is null)
                    continue;

                var ventanaDuenia = (IntPtr)BitConverter.ToInt64(datos, 0);
                var hIcono = (IntPtr)BitConverter.ToInt64(datos, 24);

                // Ícono fantasma: la app murió sin sacarlo. Explorer recién lo
                // borra cuando el mouse le pasa por encima, y con la barra
                // escondida eso no pasa nunca.
                if (!IsWindow(ventanaDuenia))
                    continue;

                var texto = TextoDelBoton(toolbar, explorer, remoto, idComando);
                if (string.IsNullOrWhiteSpace(texto))
                    texto = NombreDelProceso(ventanaDuenia);

                destino.Add(new IconoDeBandeja(texto, Convertir(hIcono), toolbar, i, enLaBarra));
            }
        }
        finally
        {
            VirtualFreeEx(explorer, remoto, 0, MEM_RELEASE);
            CloseHandle(explorer);
        }
    }

    private static string TextoDelBoton(IntPtr toolbar, IntPtr explorer, IntPtr remoto, int idComando)
    {
        var largo = (int)SendMessage(toolbar, TB_GETBUTTONTEXTW, idComando, remoto);
        if (largo <= 0)
            return "";

        var bytes = Leer(explorer, remoto, Math.Min(largo * 2, 1024));
        return bytes is null ? "" : Encoding.Unicode.GetString(bytes).TrimEnd('\0');
    }

    private static string NombreDelProceso(IntPtr ventana)
    {
        if (ventana == IntPtr.Zero)
            return "";

        GetWindowThreadProcessId(ventana, out var proceso);
        try
        {
            return Process.GetProcessById((int)proceso).ProcessName;
        }
        catch (ArgumentException)
        {
            return "";
        }
    }

    /// <summary>
    /// Los HICON son handles globales de la sesión: el de Explorer sirve tal
    /// cual en este proceso, no hace falta copiarlo.
    /// </summary>
    private static ImageSource? Convertir(IntPtr hIcono)
    {
        if (hIcono == IntPtr.Zero)
            return null;

        try
        {
            var imagen = Imaging.CreateBitmapSourceFromHIcon(hIcono, Int32Rect.Empty, BitmapSizeOptions.FromEmptyOptions());
            imagen.Freeze();
            return imagen;
        }
        catch (Exception ex) when (ex is ArgumentException or InvalidOperationException or COMException)
        {
            // el ícono puede haberse destruido entre la lectura y acá.
            return null;
        }
    }

    private static (int Left, int Top, int Right, int Bottom)? RectDelBoton(IconoDeBandeja icono)
    {
        GetWindowThreadProcessId(icono.Toolbar, out var proceso);
        var explorer = OpenProcess(PROCESS_VM_OPERATION | PROCESS_VM_READ | PROCESS_QUERY_INFORMATION, false, proceso);
        if (explorer == IntPtr.Zero)
            return null;

        var remoto = VirtualAllocEx(explorer, IntPtr.Zero, 4096, MEM_COMMIT | MEM_RESERVE, PAGE_READWRITE);
        try
        {
            if (remoto == IntPtr.Zero || SendMessage(icono.Toolbar, TB_GETITEMRECT, icono.Indice, remoto) == IntPtr.Zero)
                return null;

            var bytes = Leer(explorer, remoto, 16);
            return bytes is null
                ? null
                : (BitConverter.ToInt32(bytes, 0), BitConverter.ToInt32(bytes, 4), BitConverter.ToInt32(bytes, 8), BitConverter.ToInt32(bytes, 12));
        }
        finally
        {
            if (remoto != IntPtr.Zero)
                VirtualFreeEx(explorer, remoto, 0, MEM_RELEASE);
            CloseHandle(explorer);
        }
    }

    private static byte[]? Leer(IntPtr proceso, IntPtr direccion, int cantidad)
    {
        var bytes = new byte[cantidad];
        return ReadProcessMemory(proceso, direccion, bytes, cantidad, out var leidos) && leidos == cantidad ? bytes : null;
    }

    // ===================== interop =====================

    [DllImport("user32.dll", CharSet = CharSet.Unicode)]
    private static extern IntPtr FindWindow(string lpClassName, string? lpWindowName);

    [DllImport("user32.dll", CharSet = CharSet.Unicode)]
    private static extern IntPtr FindWindowEx(IntPtr hwndParent, IntPtr hwndChildAfter, string lpszClass, string? lpszWindow);

    [DllImport("user32.dll")]
    private static extern IntPtr SendMessage(IntPtr hWnd, uint msg, IntPtr wParam, IntPtr lParam);

    [DllImport("user32.dll")]
    private static extern IntPtr SendMessage(IntPtr hWnd, uint msg, int wParam, IntPtr lParam);

    [DllImport("user32.dll")]
    private static extern bool IsWindow(IntPtr hWnd);

    [DllImport("user32.dll")]
    private static extern IntPtr WindowFromPoint(Punto point);

    [DllImport("user32.dll")]
    private static extern bool GetWindowRect(IntPtr hWnd, out Rectangulo lpRect);

    [DllImport("user32.dll")]
    private static extern bool SetWindowPos(IntPtr hWnd, IntPtr hWndInsertAfter, int x, int y, int cx, int cy, uint uFlags);

    [DllImport("user32.dll")]
    private static extern bool ShowWindow(IntPtr hWnd, int nCmdShow);

    [DllImport("user32.dll", EntryPoint = "GetWindowLongPtrW")]
    private static extern IntPtr GetWindowLongPtr(IntPtr hWnd, int nIndex);

    [DllImport("user32.dll", EntryPoint = "SetWindowLongPtrW")]
    private static extern IntPtr SetWindowLongPtr(IntPtr hWnd, int nIndex, IntPtr dwNewLong);

    [DllImport("user32.dll")]
    private static extern bool SetLayeredWindowAttributes(IntPtr hWnd, uint crKey, byte bAlpha, uint dwFlags);

    [DllImport("user32.dll")]
    private static extern bool ClientToScreen(IntPtr hWnd, ref Punto lpPoint);

    [DllImport("user32.dll")]
    private static extern bool GetCursorPos(out Punto lpPoint);

    [DllImport("user32.dll")]
    private static extern bool SetCursorPos(int x, int y);

    [DllImport("user32.dll")]
    private static extern void mouse_event(uint dwFlags, uint dx, uint dy, uint dwData, UIntPtr dwExtraInfo);

    [StructLayout(LayoutKind.Sequential)]
    private struct Punto
    {
        public int X;
        public int Y;
    }

    [StructLayout(LayoutKind.Sequential)]
    private struct Rectangulo
    {
        public int Left, Top, Right, Bottom;
    }

    [DllImport("user32.dll")]
    private static extern uint GetWindowThreadProcessId(IntPtr hWnd, out uint lpdwProcessId);

    [DllImport("kernel32.dll")]
    private static extern IntPtr OpenProcess(uint dwDesiredAccess, bool bInheritHandle, uint dwProcessId);

    [DllImport("kernel32.dll")]
    private static extern bool CloseHandle(IntPtr hObject);

    [DllImport("kernel32.dll")]
    private static extern IntPtr VirtualAllocEx(IntPtr hProcess, IntPtr lpAddress, uint dwSize, uint flAllocationType, uint flProtect);

    [DllImport("kernel32.dll")]
    private static extern bool VirtualFreeEx(IntPtr hProcess, IntPtr lpAddress, uint dwSize, uint dwFreeType);

    [DllImport("kernel32.dll")]
    private static extern bool ReadProcessMemory(IntPtr hProcess, IntPtr lpBaseAddress, byte[] lpBuffer, int nSize, out int lpNumberOfBytesRead);

    private const uint TB_GETBUTTON = 0x0417;
    private const uint TB_BUTTONCOUNT = 0x0418;
    private const uint TB_GETITEMRECT = 0x041D;
    private const uint TB_GETBUTTONTEXTW = 0x044B;
    private const byte TBSTATE_HIDDEN = 0x08;

    private static readonly IntPtr HWND_TOPMOST = -1;
    private static readonly IntPtr HWND_TOP = IntPtr.Zero;
    private const uint SWP_NOSIZE = 0x0001;
    private const uint SWP_NOMOVE = 0x0002;
    private const uint SWP_NOZORDER = 0x0004;
    private const int TamanioMinimoDelDesborde = 400;
    private const uint SWP_NOACTIVATE = 0x0010;
    private const uint SWP_SHOWWINDOW = 0x0040;
    private const int SW_HIDE = 0;
    private const int SW_SHOWNA = 8;
    private const int GWL_EXSTYLE = -20;
    private const long WS_EX_LAYERED = 0x00080000;
    private const long WS_EX_TRANSPARENT = 0x00000020;
    private const uint LWA_ALPHA = 0x2;
    private const byte AlfaCasiInvisible = 1;
    private const uint MOUSEEVENTF_LEFTDOWN = 0x0002;
    private const uint MOUSEEVENTF_LEFTUP = 0x0004;
    private const uint MOUSEEVENTF_RIGHTDOWN = 0x0008;
    private const uint MOUSEEVENTF_RIGHTUP = 0x0010;

    private const uint PROCESS_VM_OPERATION = 0x0008;
    private const uint PROCESS_VM_READ = 0x0010;
    private const uint PROCESS_QUERY_INFORMATION = 0x0400;
    private const uint MEM_COMMIT = 0x1000;
    private const uint MEM_RESERVE = 0x2000;
    private const uint MEM_RELEASE = 0x8000;
    private const uint PAGE_READWRITE = 0x04;
}
