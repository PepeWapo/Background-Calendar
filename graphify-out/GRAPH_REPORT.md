# Graph Report - AgendaDinamica  (2026-12-01)

## Corpus Check
- 81 files · ~35,908 words
- Verdict: corpus is large enough that graph structure adds value.

## Summary
- 1035 nodes · 2037 edges · 55 communities (38 shown, 17 thin omitted)
- Extraction: 98% EXTRACTED · 2% INFERRED · 0% AMBIGUOUS · INFERRED: 47 edges (avg confidence: 0.8)
- Token cost: 0 input · 0 output

## Graph Freshness
- Built from commit: `61ff47f2`
- Run `git rev-parse HEAD` and compare to check if the graph is stale.
- Run `graphify update .` after code changes (no API cost).

## Community Hubs (Navigation)
- MainWindow
- MiniCalendario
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
- VistaDia
- PepeWapOSx10.Dominio.csproj
- Background Calendar (PepeWapOSx10)
- LineaDeTiempo
- AppsDeInicio
- OrdenDeRieles
- ResourceDictionary
- PepeWapOSx10.Shell.Taskbar/Class1.cs
- PepeWapOSx10.Shell.Iconos/Class1.cs
- CLAUDE.md
- VistaSemana
- .Window_Closed
- PopoverBase
- Esqueleto
- Window
- DetectorDobleClick
- MenuInicioPopover
- .TabVista_Click
- .Visibles
- DockPanel
- TaskbarWindow
- .ObtenerDiasAsync
- AppDeInicio
- AgendaCanvas
- App
- Paleta
- byte
- DllImport
- IEnumerable
- ImageSource
- int
- IntPtr
- IReadOnlyList
- List
- Task
- uint
- UIntPtr

## God Nodes (most connected - your core abstractions)
1. `AnclajeEscritorio` - 49 edges
2. `PepeWapOSx10.Shell.Widgets` - 38 edges
3. `Window` - 37 edges
4. `ProgramasAbiertos` - 36 edges
5. `MainWindow` - 31 edges
6. `BandejaDelSistema` - 28 edges
7. `TaskbarWindow` - 26 edges
8. `AppsDeInicio` - 25 edges
9. `VistaMes` - 25 edges
10. `VideoWallpaperWindow` - 24 edges

## Surprising Connections (you probably didn't know these)
- `Window` --references--> `MainWindow`  [EXTRACTED]
  src/PepeWapOSx10.Shell.Widgets/MainWindow.xaml → src/PepeWapOSx10.Shell.Widgets/MainWindow.xaml.cs
- `MainWindow` --references--> `MiniCalendario`  [EXTRACTED]
  src/PepeWapOSx10.Shell.Widgets/MainWindow.xaml.cs → src/PepeWapOSx10.Shell.Widgets/Agenda/MiniCalendario.cs
- `MainWindow` --references--> `PanelGuia`  [EXTRACTED]
  src/PepeWapOSx10.Shell.Widgets/MainWindow.xaml.cs → src/PepeWapOSx10.Shell.Widgets/Agenda/PanelGuia.cs
- `MainWindow` --references--> `RelojDigital`  [EXTRACTED]
  src/PepeWapOSx10.Shell.Widgets/MainWindow.xaml.cs → src/PepeWapOSx10.Shell.Widgets/Agenda/RelojDigital.cs
- `MainWindow` --references--> `VistaDia`  [EXTRACTED]
  src/PepeWapOSx10.Shell.Widgets/MainWindow.xaml.cs → src/PepeWapOSx10.Shell.Widgets/Agenda/VistaDia.cs

## Import Cycles
- None detected.

## Communities (55 total, 17 thin omitted)

### Community 0 - "MainWindow"
Cohesion: 0.14
Nodes (11): bool, DateOnly, DispatcherTimer, MouseButtonEventArgs, RoutedEventArgs, Task, TimeSpan, MainWindow (+3 more)

### Community 1 - "MiniCalendario"
Cohesion: 0.09
Nodes (16): CultureInfo, DateOnly, SemanaIso, Action, bool, Border, DateOnly, double (+8 more)

### Community 2 - "IconRailWindow"
Cohesion: 0.06
Nodes (34): Icono, Label, DragEventArgs, HashSet, MouseEventArgs, ObservableCollection, Point, ShFileInfo (+26 more)

### Community 3 - "VistaMes"
Cohesion: 0.15
Nodes (15): DateTime, ScheduledBlock, Action, Border, DateOnly, double, FrameworkElement, Grid (+7 more)

### Community 4 - "PanelGuia"
Cohesion: 0.07
Nodes (28): SqliteCommand, SqliteConnection, string, AgendaDbContext, DateOnly, IReadOnlyList, Task, SqliteTareaGuiaRepository (+20 more)

### Community 5 - ".Empaquetar"
Cohesion: 0.07
Nodes (40): End, Fin, HttpClient, Inicio, DateOnly, IReadOnlyList, string, Task (+32 more)

### Community 6 - "PepeWapOSx10.Shell.Widgets"
Cohesion: 0.07
Nodes (16): PepeWapOSx10.Dominio, PepeWapOSx10.Shell.Widgets, PepeWapOSx10.Calendario, PepeWapOSx10.Datos, PepeWapOSx10.Dominio.Interfaces, PepeWapOSx10.Dominio.Modelos, DateOnly, DayOfWeek (+8 more)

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
Cohesion: 0.12
Nodes (26): AgendaHeaderGenerico, AgendaNavRow, AgendaSubtitleText, CalendarDaysGrid, CalendarMonthText, CalendarYearText, DiaFooterText, DiaHeaderAnioText (+18 more)

### Community 12 - "Correr Agenda Dinámica"
Cohesion: 0.25
Nodes (7): 1. Matar cualquier instancia previa, 2. Build, 3. Lanzar, 4. Verla / interactuar con ella (importante, no es un top-level normal), 5. Cerrar, Correr Agenda Dinámica, Notas / trampas conocidas

### Community 13 - "BarraDeWindows"
Cohesion: 0.06
Nodes (31): APPBARDATA, Dispatcher, IDisposable, LowLevelKeyboardProc, PowerModeChangedEventArgs, DispatcherTimer, EventArgs, TextBlock (+23 more)

### Community 14 - "BandejaDelSistema"
Cohesion: 0.10
Nodes (24): Bottom, byte, DllImport, EnLaBarra, IEnumerable, ImageSource, int, IntPtr (+16 more)

### Community 15 - "ProgramasAbiertos"
Cohesion: 0.12
Nodes (18): Icono, long, Nombre, byte, Dictionary, DllImport, EnumWindowsProc, ImageSource (+10 more)

### Community 16 - "VistaDia"
Cohesion: 0.14
Nodes (14): MouseWheelEventArgs, Action, bool, Canvas, DateOnly, double, int, IReadOnlyList (+6 more)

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

### Community 28 - "VistaSemana"
Cohesion: 0.20
Nodes (11): Action, Border, Canvas, DateOnly, double, Grid, IReadOnlyList, ScrollViewer (+3 more)

### Community 30 - "PopoverBase"
Cohesion: 0.18
Nodes (8): object, StackPanel, ListaVentanasPopover, bool, Border, double, FrameworkElement, PopoverBase

### Community 31 - "Esqueleto"
Cohesion: 0.23
Nodes (8): Border, Canvas, double, Grid, Panel, TimeSpan, UIElement, Esqueleto

### Community 32 - "Window"
Cohesion: 0.18
Nodes (7): Application, PepeWapOSx10.App, Application, App, Window, MainWindow, Window

### Community 33 - "DetectorDobleClick"
Cohesion: 0.13
Nodes (12): Action, Button, DateTime, DllImport, FrameworkElement, Func, MouseButtonEventArgs, string (+4 more)

### Community 34 - "MenuInicioPopover"
Cohesion: 0.24
Nodes (7): int, ScrollViewer, StackPanel, TextBlock, UIElement, MenuInicioPopover, TextBox

### Community 35 - ".TabVista_Click"
Cohesion: 0.60
Nodes (4): TabDia, TabMes, TabSemana, ToggleButton

### Community 37 - "DockPanel"
Cohesion: 0.50
Nodes (4): DiaPanel, MesPanel, SemanaPanel, DockPanel

### Community 38 - "TaskbarWindow"
Cohesion: 0.06
Nodes (32): Stroke, byte, DllImport, int, IntPtr, uint, UIntPtr, AccionesDeSistema (+24 more)

### Community 39 - ".ObtenerDiasAsync"
Cohesion: 0.43
Nodes (4): DateOnly, IReadOnlyList, Task, IAgendaService

### Community 40 - "AppDeInicio"
Cohesion: 0.23
Nodes (5): ImageSource, AppDeInicio, Action, Button, Style

### Community 41 - "AgendaCanvas"
Cohesion: 0.67
Nodes (3): AgendaCanvas, SemanaCanvas, Canvas

### Community 42 - "App"
Cohesion: 0.40
Nodes (3): Application, App, StartupEventArgs

## Knowledge Gaps
- **57 isolated node(s):** `Vista`, `Class1`, `Class1`, `ActualWidth`, `Border` (+52 more)
  These have ≤1 connection - possible missing edges or undocumented components.
- **17 thin communities (<3 nodes) omitted from report** — run `graphify query` to explore isolated nodes.

## Suggested Questions
_Questions this graph is uniquely positioned to answer:_

- **Why does `PepeWapOSx10.Shell.Widgets` connect `PepeWapOSx10.Shell.Widgets` to `MiniCalendario`, `IconRailWindow`, `DetectorDobleClick`, `TaskbarWindow`, `.ObtenerDiasAsync`, `EspejoWallpaperWindow`, `VideoWallpaperWindow`, `Window`, `Paleta`, `BarraDeWindows`, `BandejaDelSistema`, `ProgramasAbiertos`, `VistaDia`, `AppsDeInicio`, `OrdenDeRieles`, `PopoverBase`?**
  _High betweenness centrality (0.336) - this node is a cross-community bridge._
- **Why does `MainWindow` connect `MainWindow` to `Window`, `MiniCalendario`, `VistaMes`, `PanelGuia`, `.TabVista_Click`, `PepeWapOSx10.Shell.Widgets`, `Window`, `BarraDeWindows`, `VistaDia`, `VistaSemana`, `.Window_Closed`?**
  _High betweenness centrality (0.273) - this node is a cross-community bridge._
- **Why does `EscritorioShell` connect `BarraDeWindows` to `MainWindow`, `IconRailWindow`, `TaskbarWindow`, `AnclajeEscritorio`, `EspejoWallpaperWindow`, `VideoWallpaperWindow`?**
  _High betweenness centrality (0.144) - this node is a cross-community bridge._
- **What connects `Vista`, `Class1`, `Class1` to the rest of the system?**
  _57 weakly-connected nodes found - possible documentation gaps or missing edges._
- **Should `MainWindow` be split into smaller, more focused modules?**
  _Cohesion score 0.14492753623188406 - nodes in this community are weakly interconnected._
- **Should `MiniCalendario` be split into smaller, more focused modules?**
  _Cohesion score 0.09475806451612903 - nodes in this community are weakly interconnected._
- **Should `IconRailWindow` be split into smaller, more focused modules?**
  _Cohesion score 0.05547785547785548 - nodes in this community are weakly interconnected._