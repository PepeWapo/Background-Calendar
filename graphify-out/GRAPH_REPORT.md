# Graph Report - AgendaDinamica  (2026-12-01)

## Corpus Check
- 81 files · ~36,013 words
- Verdict: corpus is large enough that graph structure adds value.

## Summary
- 1040 nodes · 2056 edges · 55 communities (40 shown, 15 thin omitted)
- Extraction: 98% EXTRACTED · 2% INFERRED · 0% AMBIGUOUS · INFERRED: 47 edges (avg confidence: 0.8)
- Token cost: 0 input · 0 output

## Graph Freshness
- Built from commit: `e4a058c6`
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
- IntPtr
- Correr Agenda Dinámica
- BarraDeWindows
- BandejaDelSistema
- ProgramasAbiertos
- TaskbarWindow
- PepeWapOSx10.Dominio.csproj
- Background Calendar (PepeWapOSx10)
- ScheduledBlock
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
- App
- DetectorDobleClick
- MenuInicioPopover
- RoutedEventArgs
- Window
- IconRailItem
- AccionesDeSistema
- .Armar
- AppDeInicio
- .MigrarYCargar
- .GetImage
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
5. `BandejaDelSistema` - 34 edges
6. `MainWindow` - 31 edges
7. `TaskbarWindow` - 26 edges
8. `AppsDeInicio` - 25 edges
9. `VistaMes` - 25 edges
10. `VideoWallpaperWindow` - 24 edges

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

## Communities (55 total, 15 thin omitted)

### Community 0 - "Window"
Cohesion: 0.05
Nodes (49): AgendaCanvas, AgendaHeaderGenerico, AgendaNavRow, AgendaSubtitleText, CalendarDaysGrid, CalendarMonthText, CalendarYearText, DiaFooterText (+41 more)

### Community 1 - "FormatoEspanol"
Cohesion: 0.26
Nodes (5): CultureInfo, DateOnly, DayOfWeek, string, FormatoEspanol

### Community 2 - "IconRailWindow"
Cohesion: 0.18
Nodes (9): DragEventArgs, MouseEventArgs, Point, IconosControl, bool, double, MouseButtonEventArgs, IconRailWindow (+1 more)

### Community 3 - "VistaMes"
Cohesion: 0.16
Nodes (13): Action, Border, DateOnly, double, FrameworkElement, Grid, int, IReadOnlyList (+5 more)

### Community 4 - "PanelGuia"
Cohesion: 0.05
Nodes (34): SqliteCommand, SqliteConnection, string, AgendaDbContext, DateOnly, DayOfWeek, IReadOnlyList, IReadOnlySet (+26 more)

### Community 5 - ".Empaquetar"
Cohesion: 0.07
Nodes (40): End, Fin, HttpClient, Inicio, DateOnly, IReadOnlyList, string, Task (+32 more)

### Community 6 - "PepeWapOSx10.Shell.Widgets"
Cohesion: 0.07
Nodes (21): PepeWapOSx10.Dominio, PepeWapOSx10.Shell.Widgets, PepeWapOSx10.Calendario, PepeWapOSx10.Datos, PepeWapOSx10.Dominio.Interfaces, PepeWapOSx10.Dominio.Modelos, DateOnly, SemanaIso (+13 more)

### Community 7 - "AnclajeEscritorio"
Cohesion: 0.11
Nodes (13): bool, DispatcherTimer, DllImport, EnumWindowsProc, int, IntPtr, List, StringBuilder (+5 more)

### Community 8 - "EspejoWallpaperWindow"
Cohesion: 0.11
Nodes (19): DWM_THUMBNAIL_PROPERTIES, MonitorEnumProc, MONITORINFO, SIZE, bool, byte, DispatcherTimer, DllImport (+11 more)

### Community 9 - "VideoWallpaperWindow"
Cohesion: 0.05
Nodes (25): Application, PepeWapOSx10.App, LibVLC, MediaPlayer, Random, Application, App, Window (+17 more)

### Community 10 - "Window"
Cohesion: 0.08
Nodes (25): ActualWidth, IsDropDownOpen, Bg, CategoriaBox, ContentSite, ErrorText, PART_ContentHost, PART_EditableTextBox (+17 more)

### Community 11 - "IntPtr"
Cohesion: 0.25
Nodes (7): CabeceraDeMapa, Guid, IShellItemImageFactory, MapaDeBits, BitmapSource, DllImport, IntPtr

### Community 12 - "Correr Agenda Dinámica"
Cohesion: 0.25
Nodes (7): 1. Matar cualquier instancia previa, 2. Build, 3. Lanzar, 4. Verla / interactuar con ella (importante, no es un top-level normal), 5. Cerrar, Correr Agenda Dinámica, Notas / trampas conocidas

### Community 13 - "BarraDeWindows"
Cohesion: 0.06
Nodes (31): APPBARDATA, Dispatcher, IDisposable, LowLevelKeyboardProc, PowerModeChangedEventArgs, DispatcherTimer, EventArgs, TextBlock (+23 more)

### Community 14 - "BandejaDelSistema"
Cohesion: 0.09
Nodes (26): Bottom, byte, DllImport, EnLaBarra, IEnumerable, ImageSource, int, IntPtr (+18 more)

### Community 15 - "ProgramasAbiertos"
Cohesion: 0.12
Nodes (18): Icono, long, Nombre, byte, Dictionary, DllImport, EnumWindowsProc, ImageSource (+10 more)

### Community 16 - "TaskbarWindow"
Cohesion: 0.18
Nodes (8): bool, Dictionary, DispatcherTimer, FrameworkElement, string, TimeSpan, UIElement, TaskbarWindow

### Community 17 - "PepeWapOSx10.Dominio.csproj"
Cohesion: 0.10
Nodes (21): Ical.Net (5.2.3), LibVLCSharp (3.9.1), LibVLCSharp.WPF (3.9.1), Microsoft.Data.Sqlite (10.0.11), VideoLAN.LibVLC.Windows (3.0.21), net10.0-windows, Microsoft.NET.Sdk, net10.0 (+13 more)

### Community 18 - "Background Calendar (PepeWapOSx10)"
Cohesion: 0.29
Nodes (6): Background Calendar (PepeWapOSx10), Configuración, Correrlo, Estado actual, Estructura de la solución, Requisitos

### Community 19 - "ScheduledBlock"
Cohesion: 0.05
Nodes (44): DiaCargado, Ellipse, MouseWheelEventArgs, Rectangle, DateTime, BlockKind, ScheduledBlock, DateOnly (+36 more)

### Community 20 - "AppsDeInicio"
Cohesion: 0.15
Nodes (15): GeneratedRegex, Regex, DateTime, Func, int, IReadOnlyList, string, Task (+7 more)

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
Cohesion: 0.18
Nodes (10): Stroke, AppsEnEjecucion, Bg, IconoModoJuego, SeparadorDeApps, Window, Border, Rectangle (+2 more)

### Community 30 - "PopoverBase"
Cohesion: 0.21
Nodes (7): object, bool, Border, double, FrameworkElement, Func, PopoverBase

### Community 31 - "Esqueleto"
Cohesion: 0.23
Nodes (8): Border, Canvas, double, Grid, Panel, TimeSpan, UIElement, Esqueleto

### Community 32 - "App"
Cohesion: 0.33
Nodes (3): Application, App, StartupEventArgs

### Community 33 - "DetectorDobleClick"
Cohesion: 0.13
Nodes (12): Action, Button, DateTime, DllImport, FrameworkElement, Func, MouseButtonEventArgs, string (+4 more)

### Community 34 - "MenuInicioPopover"
Cohesion: 0.19
Nodes (9): Boton, int, List, ScrollViewer, StackPanel, TextBlock, UIElement, MenuInicioPopover (+1 more)

### Community 35 - "RoutedEventArgs"
Cohesion: 0.27
Nodes (6): BotonBandeja, BotonExplorador, BotonMenuWindows, BotonModoJuego, RoutedEventArgs, Button

### Community 36 - "Window"
Cohesion: 0.21
Nodes (6): Icono, Label, Slot, Window, RoutedEventArgs, Border

### Community 37 - "IconRailItem"
Cohesion: 0.32
Nodes (6): ObservableCollection, ImageSource, IconRailItem, IEnumerable, LadoEscritorio, RielesDeIconos

### Community 38 - "AccionesDeSistema"
Cohesion: 0.16
Nodes (6): byte, DllImport, int, IntPtr, uint, AccionesDeSistema

### Community 39 - ".Armar"
Cohesion: 0.22
Nodes (3): UIntPtr, StackPanel, ListaVentanasPopover

### Community 40 - "AppDeInicio"
Cohesion: 0.21
Nodes (5): ImageSource, AppDeInicio, Action, Button, Style

### Community 41 - ".MigrarYCargar"
Cohesion: 0.29
Nodes (3): HashSet, IEnumerable, IEnumerable

### Community 42 - ".GetImage"
Cohesion: 0.50
Nodes (3): PreserveSig, IShellItemImageFactory, Tamano

## Knowledge Gaps
- **57 isolated node(s):** `Vista`, `Class1`, `Class1`, `ActualWidth`, `Border` (+52 more)
  These have ≤1 connection - possible missing edges or undocumented components.
- **15 thin communities (<3 nodes) omitted from report** — run `graphify query` to explore isolated nodes.

## Suggested Questions
_Questions this graph is uniquely positioned to answer:_

- **Why does `PepeWapOSx10.Shell.Widgets` connect `PepeWapOSx10.Shell.Widgets` to `Window`, `FormatoEspanol`, `IconRailWindow`, `EspejoWallpaperWindow`, `VideoWallpaperWindow`, `Window`, `BarraDeWindows`, `BandejaDelSistema`, `ProgramasAbiertos`, `TaskbarWindow`, `ScheduledBlock`, `OrdenDeRieles`, `AccesosDirectos`, `PopoverBase`, `Esqueleto`, `App`, `DetectorDobleClick`, `MenuInicioPopover`, `IconRailItem`, `AccionesDeSistema`, `.Armar`, `AppDeInicio`, `Paleta`?**
  _High betweenness centrality (0.337) - this node is a cross-community bridge._
- **Why does `MainWindow` connect `Window` to `VistaMes`, `PanelGuia`, `PepeWapOSx10.Shell.Widgets`, `VideoWallpaperWindow`, `BarraDeWindows`, `ScheduledBlock`?**
  _High betweenness centrality (0.238) - this node is a cross-community bridge._
- **Why does `EscritorioShell` connect `BarraDeWindows` to `Window`, `IconRailWindow`, `AnclajeEscritorio`, `EspejoWallpaperWindow`, `VideoWallpaperWindow`, `TaskbarWindow`?**
  _High betweenness centrality (0.182) - this node is a cross-community bridge._
- **What connects `Vista`, `Class1`, `Class1` to the rest of the system?**
  _57 weakly-connected nodes found - possible documentation gaps or missing edges._
- **Should `Window` be split into smaller, more focused modules?**
  _Cohesion score 0.0504828797190518 - nodes in this community are weakly interconnected._
- **Should `PanelGuia` be split into smaller, more focused modules?**
  _Cohesion score 0.054385964912280704 - nodes in this community are weakly interconnected._
- **Should `.Empaquetar` be split into smaller, more focused modules?**
  _Cohesion score 0.06610259122157588 - nodes in this community are weakly interconnected._