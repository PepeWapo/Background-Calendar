# Graph Report - AgendaDinamica  (2026-12-01)

## Corpus Check
- 82 files · ~37,356 words
- Verdict: corpus is large enough that graph structure adds value.

## Summary
- 1086 nodes · 2161 edges · 52 communities (39 shown, 13 thin omitted)
- Extraction: 98% EXTRACTED · 2% INFERRED · 0% AMBIGUOUS · INFERRED: 50 edges (avg confidence: 0.8)
- Token cost: 0 input · 0 output

## Graph Freshness
- Built from commit: `a81c04bc`
- Run `git rev-parse HEAD` and compare to check if the graph is stale.
- Run `graphify update .` after code changes (no API cost).

## Community Hubs (Navigation)
- Window
- FormatoEspanol
- IconRailWindow
- VistaMes
- PanelGuia
- .Empaquetar
- PepeWapOSx10.Shell.Widgets
- AnclajeEscritorio
- EspejoWallpaperWindow
- VideoWallpaperWindow
- Window
- Window
- Correr Agenda Dinámica
- BarraDeWindows
- BandejaDelSistema
- ProgramasAbiertos
- TaskbarWindow
- PepeWapOSx10.Dominio.csproj
- Background Calendar (PepeWapOSx10)
- LineaDeTiempo
- AppsDeInicio
- OrdenDeRieles
- ResourceDictionary
- PepeWapOSx10.Shell.Taskbar/Class1.cs
- PepeWapOSx10.Shell.Iconos/Class1.cs
- CLAUDE.md
- AccesosDirectos
- Window
- PopoverBase
- Esqueleto
- MenuInicioPopover
- DetectorDobleClick
- .ObtenerDiasAsync
- UIElement
- Window
- IconRailItem
- AccionesDeSistema
- bool
- DateTime
- .MigrarYCargar
- EnumWindowsProc
- HashSet
- VigiaDeMenu
- VistaDia
- VistaSemana
- List
- long
- Punto
- StringBuilder
- uint

## God Nodes (most connected - your core abstractions)
1. `AnclajeEscritorio` - 49 edges
2. `PepeWapOSx10.Shell.Widgets` - 39 edges
3. `BandejaDelSistema` - 39 edges
4. `Window` - 37 edges
5. `ProgramasAbiertos` - 36 edges
6. `MainWindow` - 31 edges
7. `VigiaDeMenu` - 28 edges
8. `TaskbarWindow` - 26 edges
9. `AppsDeInicio` - 25 edges
10. `VistaMes` - 25 edges

## Surprising Connections (you probably didn't know these)
- `MainWindow` --references--> `MiniCalendario`  [EXTRACTED]
  src/PepeWapOSx10.Shell.Widgets/MainWindow.xaml.cs → src/PepeWapOSx10.Shell.Widgets/Agenda/MiniCalendario.cs
- `MainWindow` --references--> `PanelGuia`  [EXTRACTED]
  src/PepeWapOSx10.Shell.Widgets/MainWindow.xaml.cs → src/PepeWapOSx10.Shell.Widgets/Agenda/PanelGuia.cs
- `MainWindow` --references--> `RelojDigital`  [EXTRACTED]
  src/PepeWapOSx10.Shell.Widgets/MainWindow.xaml.cs → src/PepeWapOSx10.Shell.Widgets/Agenda/RelojDigital.cs
- `MainWindow` --references--> `VistaDia`  [EXTRACTED]
  src/PepeWapOSx10.Shell.Widgets/MainWindow.xaml.cs → src/PepeWapOSx10.Shell.Widgets/Agenda/VistaDia.cs
- `MainWindow` --references--> `VistaMes`  [EXTRACTED]
  src/PepeWapOSx10.Shell.Widgets/MainWindow.xaml.cs → src/PepeWapOSx10.Shell.Widgets/Agenda/VistaMes.cs

## Import Cycles
- None detected.

## Communities (52 total, 13 thin omitted)

### Community 0 - "Window"
Cohesion: 0.05
Nodes (48): AgendaCanvas, AgendaHeaderGenerico, AgendaNavRow, AgendaSubtitleText, CalendarDaysGrid, CalendarMonthText, CalendarYearText, DiaFooterText (+40 more)

### Community 1 - "FormatoEspanol"
Cohesion: 0.26
Nodes (5): CultureInfo, DateOnly, DayOfWeek, string, FormatoEspanol

### Community 2 - "IconRailWindow"
Cohesion: 0.18
Nodes (9): DragEventArgs, MouseEventArgs, Point, IconosControl, bool, double, MouseButtonEventArgs, IconRailWindow (+1 more)

### Community 3 - "VistaMes"
Cohesion: 0.15
Nodes (15): DateTime, ScheduledBlock, Action, Border, DateOnly, double, FrameworkElement, Grid (+7 more)

### Community 4 - "PanelGuia"
Cohesion: 0.06
Nodes (34): SqliteCommand, SqliteConnection, string, AgendaDbContext, DateOnly, DayOfWeek, IReadOnlyList, IReadOnlySet (+26 more)

### Community 5 - ".Empaquetar"
Cohesion: 0.07
Nodes (40): End, Fin, HttpClient, Inicio, DateOnly, IReadOnlyList, string, Task (+32 more)

### Community 6 - "PepeWapOSx10.Shell.Widgets"
Cohesion: 0.06
Nodes (21): PepeWapOSx10.Dominio, PepeWapOSx10.Shell.Widgets, PepeWapOSx10.Calendario, PepeWapOSx10.Datos, PepeWapOSx10.Dominio.Interfaces, PepeWapOSx10.Dominio.Modelos, DateOnly, SemanaIso (+13 more)

### Community 7 - "AnclajeEscritorio"
Cohesion: 0.11
Nodes (13): bool, DispatcherTimer, DllImport, EnumWindowsProc, int, IntPtr, List, StringBuilder (+5 more)

### Community 8 - "EspejoWallpaperWindow"
Cohesion: 0.11
Nodes (19): DWM_THUMBNAIL_PROPERTIES, MonitorEnumProc, MONITORINFO, SIZE, bool, byte, DispatcherTimer, DllImport (+11 more)

### Community 9 - "VideoWallpaperWindow"
Cohesion: 0.08
Nodes (18): LibVLC, MediaPlayer, Random, Reproductor, Velo, Window, bool, DispatcherTimer (+10 more)

### Community 10 - "Window"
Cohesion: 0.08
Nodes (25): ActualWidth, IsDropDownOpen, Bg, CategoriaBox, ContentSite, ErrorText, PART_ContentHost, PART_EditableTextBox (+17 more)

### Community 11 - "Window"
Cohesion: 0.29
Nodes (4): PepeWapOSx10.App, Window, MainWindow, Window

### Community 12 - "Correr Agenda Dinámica"
Cohesion: 0.25
Nodes (7): 1. Matar cualquier instancia previa, 2. Build, 3. Lanzar, 4. Verla / interactuar con ella (importante, no es un top-level normal), 5. Cerrar, Correr Agenda Dinámica, Notas / trampas conocidas

### Community 13 - "BarraDeWindows"
Cohesion: 0.06
Nodes (32): APPBARDATA, Dispatcher, IDisposable, LowLevelKeyboardProc, PowerModeChangedEventArgs, DispatcherTimer, EventArgs, TextBlock (+24 more)

### Community 14 - "BandejaDelSistema"
Cohesion: 0.10
Nodes (24): Bottom, EnLaBarra, Left, Rectangulo, Right, byte, DllImport, IEnumerable (+16 more)

### Community 15 - "ProgramasAbiertos"
Cohesion: 0.11
Nodes (19): Icono, Nombre, StackPanel, byte, Dictionary, DllImport, EnumWindowsProc, ImageSource (+11 more)

### Community 16 - "TaskbarWindow"
Cohesion: 0.17
Nodes (8): bool, Dictionary, DispatcherTimer, FrameworkElement, string, TimeSpan, UIElement, TaskbarWindow

### Community 17 - "PepeWapOSx10.Dominio.csproj"
Cohesion: 0.10
Nodes (21): Ical.Net (5.2.3), LibVLCSharp (3.9.1), LibVLCSharp.WPF (3.9.1), Microsoft.Data.Sqlite (10.0.11), VideoLAN.LibVLC.Windows (3.0.21), net10.0-windows, Microsoft.NET.Sdk, net10.0 (+13 more)

### Community 18 - "Background Calendar (PepeWapOSx10)"
Cohesion: 0.29
Nodes (6): Background Calendar (PepeWapOSx10), Configuración, Correrlo, Estado actual, Estructura de la solución, Requisitos

### Community 19 - "LineaDeTiempo"
Cohesion: 0.14
Nodes (13): DiaCargado, Ellipse, Rectangle, BlockKind, Border, Brush, Canvas, DateTime (+5 more)

### Community 20 - "AppsDeInicio"
Cohesion: 0.09
Nodes (25): CabeceraDeMapa, GeneratedRegex, Guid, IShellItemImageFactory, MapaDeBits, PreserveSig, Regex, BitmapSource (+17 more)

### Community 21 - "OrdenDeRieles"
Cohesion: 0.23
Nodes (8): JsonDocument, JsonSerializerOptions, Reparto, IReadOnlySet, List, string, OrdenDeRieles, Reparto

### Community 22 - "ResourceDictionary"
Cohesion: 0.33
Nodes (5): Bg, PART_Track, ResourceDictionary, Border, Track

### Community 28 - "AccesosDirectos"
Cohesion: 0.21
Nodes (10): ShFileInfo, SpecialFolder, BitmapSource, DllImport, int, IntPtr, string, uint (+2 more)

### Community 29 - "Window"
Cohesion: 0.11
Nodes (16): Stroke, AppsEnEjecucion, Bg, BotonBandeja, BotonExplorador, BotonMenuWindows, BotonModoJuego, IconoModoJuego (+8 more)

### Community 30 - "PopoverBase"
Cohesion: 0.18
Nodes (8): object, ListaVentanasPopover, bool, Border, double, FrameworkElement, Func, PopoverBase

### Community 31 - "Esqueleto"
Cohesion: 0.23
Nodes (8): Border, Canvas, double, Grid, Panel, TimeSpan, UIElement, Esqueleto

### Community 32 - "MenuInicioPopover"
Cohesion: 0.07
Nodes (22): Application, Boton, Application, App, Application, App, ImageSource, AppDeInicio (+14 more)

### Community 33 - "DetectorDobleClick"
Cohesion: 0.13
Nodes (12): Action, Button, DateTime, DllImport, FrameworkElement, Func, MouseButtonEventArgs, string (+4 more)

### Community 34 - ".ObtenerDiasAsync"
Cohesion: 0.43
Nodes (4): DateOnly, IReadOnlyList, Task, IAgendaService

### Community 36 - "Window"
Cohesion: 0.21
Nodes (6): Icono, Label, Slot, Window, RoutedEventArgs, Border

### Community 37 - "IconRailItem"
Cohesion: 0.32
Nodes (6): ObservableCollection, ImageSource, IconRailItem, IEnumerable, LadoEscritorio, RielesDeIconos

### Community 38 - "AccionesDeSistema"
Cohesion: 0.19
Nodes (7): byte, DllImport, int, IntPtr, uint, UIntPtr, AccionesDeSistema

### Community 41 - ".MigrarYCargar"
Cohesion: 0.29
Nodes (3): HashSet, IEnumerable, IEnumerable

### Community 44 - "VigiaDeMenu"
Cohesion: 0.08
Nodes (24): bool, DateTime, EnumWindowsProc, HashSet, IconoDeBandeja, List, long, PopoverBase (+16 more)

### Community 45 - "VistaDia"
Cohesion: 0.13
Nodes (14): MouseWheelEventArgs, Action, bool, Canvas, DateOnly, double, int, IReadOnlyList (+6 more)

### Community 46 - "VistaSemana"
Cohesion: 0.20
Nodes (11): Action, Border, Canvas, DateOnly, double, Grid, IReadOnlyList, ScrollViewer (+3 more)

## Knowledge Gaps
- **57 isolated node(s):** `Vista`, `Class1`, `Class1`, `ActualWidth`, `Border` (+52 more)
  These have ≤1 connection - possible missing edges or undocumented components.
- **13 thin communities (<3 nodes) omitted from report** — run `graphify query` to explore isolated nodes.

## Suggested Questions
_Questions this graph is uniquely positioned to answer:_

- **Why does `PepeWapOSx10.Shell.Widgets` connect `PepeWapOSx10.Shell.Widgets` to `Window`, `FormatoEspanol`, `IconRailWindow`, `EspejoWallpaperWindow`, `VideoWallpaperWindow`, `Window`, `BarraDeWindows`, `BandejaDelSistema`, `ProgramasAbiertos`, `OrdenDeRieles`, `AccesosDirectos`, `PopoverBase`, `Esqueleto`, `MenuInicioPopover`, `DetectorDobleClick`, `.ObtenerDiasAsync`, `IconRailItem`, `AccionesDeSistema`, `VigiaDeMenu`, `VistaDia`?**
  _High betweenness centrality (0.411) - this node is a cross-community bridge._
- **Why does `MainWindow` connect `Window` to `VistaMes`, `PanelGuia`, `PepeWapOSx10.Shell.Widgets`, `Window`, `VistaDia`, `BarraDeWindows`, `VistaSemana`?**
  _High betweenness centrality (0.229) - this node is a cross-community bridge._
- **Why does `EscritorioShell` connect `BarraDeWindows` to `Window`, `IconRailWindow`, `AnclajeEscritorio`, `EspejoWallpaperWindow`, `VideoWallpaperWindow`, `TaskbarWindow`?**
  _High betweenness centrality (0.120) - this node is a cross-community bridge._
- **What connects `Vista`, `Class1`, `Class1` to the rest of the system?**
  _57 weakly-connected nodes found - possible documentation gaps or missing edges._
- **Should `Window` be split into smaller, more focused modules?**
  _Cohesion score 0.05432692307692308 - nodes in this community are weakly interconnected._
- **Should `PanelGuia` be split into smaller, more focused modules?**
  _Cohesion score 0.0554954954954955 - nodes in this community are weakly interconnected._
- **Should `.Empaquetar` be split into smaller, more focused modules?**
  _Cohesion score 0.06775956284153005 - nodes in this community are weakly interconnected._