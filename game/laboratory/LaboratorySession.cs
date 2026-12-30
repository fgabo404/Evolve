// Owns Laboratory-only navigation and real generation-session inspection.
// Advances only registered production capabilities through the existing orchestrator, without finalization or State integration.
using Evolve.Engine.WorldGeneration.Layers.Elevation;
using Evolve.Definitions.WorldGeneration;
using Evolve.Engine.WorldGeneration;
using Evolve.Engine.WorldGeneration.Layers.Grid;
using Evolve.Engine.WorldGeneration.Layers.Tectonics;
using Evolve.Engine.WorldGeneration.Layers.Landmass;

namespace Evolve.Game;

internal sealed class LaboratorySession
{
    private readonly WorldConfiguration configuration = new();
    private readonly Dictionary<GenerationStage, IWorldGenerationLayer> available;
    private readonly WorldGenerationOrchestrator orchestrator;
    public bool IsOpen { get; private set; }
    public MapSize Size => configuration.Size;
    public WorldType WorldType => configuration.WorldType;
    public string SeedText => configuration.SeedText;
    public GenerationContext? Context { get; private set; }
    public HexGridData? Grid { get; private set; }
    public TectonicData? Tectonics { get; private set; }
    public TectonicDisplay? Display { get; private set; }
    public LandmassData? Landmass { get; private set; }
    public LandmassView LandmassView { get; private set; } = LandmassView.LandAndOcean;
    private LayerData? landmassPublication;
    public const int DiagnosticOptionStart = TectonicDisplay.OptionCount + 3;
    public const int FinalElevationOption = DiagnosticOptionStart + 1 + (int)TectonicReliefView.Elevation;
    public const int ExceptionalMountainsOption = DiagnosticOptionStart + 1 + (int)TectonicReliefView.ExceptionalMountains;
    public const int CoastalTransitionOption = DiagnosticOptionStart + 1 + (int)TectonicReliefView.CoastalTransition;
    public const int ViewOptionCount = DiagnosticOptionStart + 13;
    public TectonicReliefDiagnostics? Relief { get; private set; }
    public TerrainDetailDiagnostics? Terrain { get; private set; }
    public ElevationData? Elevation { get; private set; }
    private LayerData? elevationPublication;
    public bool ShowingRelief { get; private set; }
    public TectonicReliefView ReliefView { get; private set; }
    private TectonicReliefDiagnostics? describedRelief;
    private int? describedReliefCell;
    private string reliefSelectionText = "";
    public ContinentalBaseDiagnostics? ContinentalBase { get; private set; }
    public bool ShowingContinentalBase { get; private set; }
    private ContinentalBaseDiagnostics? describedBase;
    private int? describedBaseCell;
    private string baseSelectionText = "";
    public string BaseLegend => "CONTINENTAL BASE: BALANCED\nBASE: 1 - 40 | AZUL: OCEANO";
    public static string ViewOptionName(int option) => option > DiagnosticOptionStart ? TectonicReliefDisplay.Name((TectonicReliefView)(option - DiagnosticOptionStart - 1)) : option == DiagnosticOptionStart
        ? ContinentalBaseDisplay.Name(ContinentalBaseView.Base) : option < TectonicDisplay.OptionCount
        ? TectonicDisplay.OptionName(option) : LandmassVisualGeometry.Name((LandmassView)(option - TectonicDisplay.OptionCount));
    public TectonicView TectonicView { get; private set; } = TectonicView.Plates;
    private LayerData? tectonicPublication;
    private LayerData? gridPublication;
    public string ViewName => ShowingRelief ? TectonicReliefDisplay.Name(ReliefView) : ShowingContinentalBase ? ContinentalBaseDisplay.Name(ContinentalBaseView.Base) : SelectedView == GenerationStage.Landmasses ? LandmassVisualGeometry.Name(LandmassView) :
        SelectedView == GenerationStage.Tectonics ? TectonicDisplay.Name(TectonicView) : SelectedView?.ToString() ?? "SIN DATOS";
    public bool ShowBoundaries { get; private set; } = true;
    public bool ShowMotion { get; private set; } = true;
    public int? SelectedCell { get; private set; }
    public GenerationStage? SelectedView { get; private set; }
    public string Notice { get; private set; } = "CONFIGURE EL MUNDO PARA COMENZAR.";
    public GenerationStageStatus? GridStatus => Context?.GetProgress().GetStatus(GenerationStage.Grid);
    public bool CanRunGrid => Context?.GetProgress().NextStage == GenerationStage.Grid && CanAdvance;
    public bool CanAdvance => Context?.GetProgress().NextStage is GenerationStage stage && IsImplemented(stage);

    // This inventory is the single extension point for future real executors; missing stages are capability guards.
    public LaboratorySession(IEnumerable<IWorldGenerationLayer>? availableLayers = null)
    {
        available = (availableLayers ?? new IWorldGenerationLayer[] { new HexGridLayer(), new TectonicPlatesLayer(), new LandmassLayer(), new ElevationLayer() }).ToDictionary(layer => layer.Stage);
        if (available.Keys.Any(stage => !Enum.IsDefined(stage)))
            throw new ArgumentException("Unknown generation capability.", nameof(availableLayers));
        var layers = Enum.GetValues<GenerationStage>().Select(stage =>
            available.TryGetValue(stage, out var layer) ? layer : new UnavailableLayer(stage));
        orchestrator = new WorldGenerationOrchestrator(new WorldGenerationLayerRegistry(layers));
    }

    public void Open() => IsOpen = true;
    public void ReturnToMenu() => IsOpen = false;
    public bool OpenFromMenu(MainMenuButton? button)
    {
        if (button != MainMenuButton.Laboratory) return false;
        Open();
        return true;
    }
    // Production Landmass/Elevation capabilities follow the selected WorldType; injected executors remain test-owned.
    public bool IsImplemented(GenerationStage stage) => available.TryGetValue(stage, out var layer) &&
        (layer is not (LandmassLayer or ElevationLayer) || WorldType is WorldType.Pangea or WorldType.Continents or WorldType.Archipelagos);

    // Availability is a display projection; the context remains the sole writable source of stage progress.
    public string StageStatus(GenerationStage stage) => !IsImplemented(stage) ? "NO DISPONIBLE"
        : (Context?.GetProgress().GetStatus(stage) ?? GenerationStageStatus.Pending) switch
        {
            GenerationStageStatus.Pending => "PENDIENTE",
            GenerationStageStatus.Running => "EN CURSO",
            GenerationStageStatus.Completed => "COMPLETADA",
            GenerationStageStatus.Failed => "FALLIDA",
            _ => "INVALIDADA"
        };

    public bool IsCompleted(GenerationStage stage) =>
        Context?.GetProgress().GetStatus(stage) == GenerationStageStatus.Completed;

    public void SetSize(MapSize value) { configuration.SetSize(value); ClearSession(); }
    public void SetWorldType(WorldType value) { configuration.SetWorldType(value); ClearSession(); }
    public void SetSeedText(string value) { configuration.SetSeedText(value); ClearSession(); }
    public void RandomizeSeed() { configuration.RandomizeSeed(); ClearSession(); }

    public void CycleSize()
    {
        var values = Enum.GetValues<MapSize>();
        SetSize(values[(Array.IndexOf(values, Size) + 1) % values.Length]);
    }
    public void CycleWorldType()
    {
        var values = Enum.GetValues<WorldType>();
        SetWorldType(values[(Array.IndexOf(values, WorldType) + 1) % values.Length]);
    }

    public void ClearSession()
    {
        Context = null;
        ClearPublishedViews();
        Notice = "CONFIGURE Y CREE UNA NUEVA SESION.";
    }

    public bool CreateSession()
    {
        if (!configuration.TryCreateRequest(out var request))
        {
            Notice = "SEMILLA INVALIDA: ENTERO DE 64 BITS.";
            return false;
        }
        Context = orchestrator.CreateGeneration(request!);
        ClearPublishedViews();
        Notice = "SESION CREADA. GRID PENDIENTE.";
        return true;
    }

    // Advance exactly one eligible Laboratory stage; unavailable capabilities never execute.
    public bool RunNextStage()
    {
        RefreshPublishedData();
        if (!CanAdvance)
        {
            Notice = Context is null ? "PRIMERO CREE UNA SESION." : "LA SIGUIENTE ETAPA NO ESTA DISPONIBLE.";
            return false;
        }
        GenerationStage stage = Context!.GetProgress().NextStage!.Value;
        var progress = orchestrator.RunNext(Context);
        if (progress.GetStatus(stage) != GenerationStageStatus.Completed)
        {
            Notice = progress.GetFailure(stage) ?? "LA ETAPA NO SE COMPLETO.";
            return false;
        }
        // A completed CORE stage can still fail checked presentation; preserve its specific diagnostic and state.
        if ((stage is GenerationStage.Grid or GenerationStage.Tectonics or GenerationStage.Landmasses or GenerationStage.Elevation) && !SelectView(stage))
            return false;
        Notice = $"{stage}: COMPLETADA. LAS CAPAS RESTANTES PUEDEN NO ESTAR DISPONIBLES.";
        return true;
    }

    // Retain the existing manual Grid action while enforcing its identity.
    public bool RunGrid() => CanRunGrid && RunNextStage();

    // Only completed data with a real visualization may be selected, never a placeholder image.
    public bool SelectView(GenerationStage stage)
    {
        if (stage is not (GenerationStage.Grid or GenerationStage.Tectonics or GenerationStage.Landmasses or GenerationStage.Elevation) || !IsCompleted(stage)) return false;
        var data = Context!.GetLayerData(GenerationStage.Grid) as LayerData<HexGridDescriptor>;
        if (data is null || data.Count != 1 || data[0].Size != Context.Request.Settings.MapSize)
            throw new InvalidOperationException("Published Grid does not match the immutable request.");
        if (!ReferenceEquals(gridPublication, data))
        {
            Grid = data[0].ToGridData(); gridPublication = data;
            ClearTectonicView(); SelectedCell = null;
        }
        if (stage is GenerationStage.Tectonics or GenerationStage.Landmasses or GenerationStage.Elevation)
        {
            var activeGrid = Grid ?? throw new InvalidOperationException("Published Grid view is unavailable.");
            var published = Context.GetLayerData(GenerationStage.Tectonics)!;
            if (!ReferenceEquals(tectonicPublication, published))
            {
                Tectonics = TectonicData.FromLayerData(published, activeGrid);
                Display = new TectonicDisplay(Tectonics); tectonicPublication = published;
            }
            if (!Display!.IsAvailable(TectonicView)) TectonicView = TectonicView.Plates;
        }
        if (stage is GenerationStage.Landmasses or GenerationStage.Elevation && !ReadLandmassPublication()) return false;
        ShowingContinentalBase = false; ShowingRelief = false;
        SelectedView = stage;
        if(stage == GenerationStage.Elevation)
        {
            if(!ReadElevationPublication())return false;
            EnsureContinentalBase();
            Relief ??= TectonicReliefDiagnostics.Create(Context!.Request,Grid!,Tectonics!,Landmass!,ContinentalBase!);
            Terrain ??= Relief.CreateTerrainDetail();
            ReliefView=TectonicReliefView.Elevation;ShowingRelief=true;describedRelief=null;
        }
        return true;
    }

    public bool CanSelectViewOption(int option) => option == CoastalTransitionOption ? Elevation?.GenerationRevision >= 3 && IsCompleted(GenerationStage.Elevation) : option == ExceptionalMountainsOption ? Elevation?.GenerationRevision >= 2 && IsCompleted(GenerationStage.Elevation) : option == FinalElevationOption ? Elevation is not null && IsCompleted(GenerationStage.Elevation) : option >= DiagnosticOptionStart && option < ViewOptionCount
        ? Landmass is not null && IsCompleted(GenerationStage.Landmasses) : option == 0 ? IsCompleted(GenerationStage.Grid) :
        option >= TectonicDisplay.OptionCount && option < DiagnosticOptionStart ? IsCompleted(GenerationStage.Landmasses) && Landmass is not null :
        option > 0 && option < TectonicDisplay.OptionCount && IsCompleted(GenerationStage.Tectonics) && Display?.IsAvailable((TectonicView)(option - 1)) == true;
    public bool SelectViewOption(int option)
    {
        RefreshPublishedData();
        if(option == FinalElevationOption)return SelectView(GenerationStage.Elevation);
        if (option >= DiagnosticOptionStart && option < ViewOptionCount && CanSelectViewOption(option))
        {
            EnsureContinentalBase();
            if (option == DiagnosticOptionStart) { ShowingContinentalBase = true; ShowingRelief = false; }
            else
            {
                Relief ??= TectonicReliefDiagnostics.Create(Context!.Request, Grid!, Tectonics!, Landmass!, ContinentalBase!);
                describedRelief = null;
                ReliefView = (TectonicReliefView)(option - DiagnosticOptionStart - 1);
                if(TectonicReliefDisplay.UsesTerrain(ReliefView)) Terrain ??= Relief.CreateTerrainDetail();
                ShowingRelief = true; ShowingContinentalBase = false;
            }
            return true;
        }
        if (option >= TectonicDisplay.OptionCount && option < DiagnosticOptionStart && CanSelectViewOption(option))
        {
            LandmassView = (LandmassView)(option - TectonicDisplay.OptionCount);
            return SelectView(GenerationStage.Landmasses);
        }
        return option == 0 ? SelectView(GenerationStage.Grid) : option > 0 && option < TectonicDisplay.OptionCount && SelectTectonicView((TectonicView)(option - 1));
    }
    public bool SelectTectonicView(TectonicView view)
    {
        if (!Enum.IsDefined(view)) throw new ArgumentOutOfRangeException(nameof(view));
        RefreshPublishedData();
        if (!IsCompleted(GenerationStage.Tectonics) || Display?.IsAvailable(view) != true) return false;
        ShowingContinentalBase = false; ShowingRelief = false; TectonicView = view; SelectedView = GenerationStage.Tectonics; return true;
    }

    // Rebuild/invalidation belongs to CORE. Project it into cached display references before rendering,
    // so externally rebuilt or failed contexts never keep a stale geographic image on screen.
    public void RefreshPublishedData()
    {
        // Published slots are already completion-gated by CORE; stable rendering needs no allocated progress snapshots.
        if (Grid is not null && !ReferenceEquals(gridPublication, Context!.GetLayerData(GenerationStage.Grid)))
        {
            Grid = null; ClearTectonicView(); gridPublication = null; SelectedCell = null; SelectedView = null;
            if (IsCompleted(GenerationStage.Grid)) SelectView(GenerationStage.Grid);
        }
        else if (Tectonics is not null &&
            !ReferenceEquals(tectonicPublication, Context!.GetLayerData(GenerationStage.Tectonics)))
        {
            ClearTectonicView();
            if (SelectedView is GenerationStage.Tectonics or GenerationStage.Landmasses or GenerationStage.Elevation) SelectedView = Grid is not null ? GenerationStage.Grid : null;
        }
        if (Context?.GetLayerData(GenerationStage.Landmasses) is null)
        {
            ClearLandmassView();
            if (SelectedView is GenerationStage.Landmasses or GenerationStage.Elevation) SelectedView = Tectonics is not null ? GenerationStage.Tectonics : Grid is not null ? GenerationStage.Grid : null;
        }
        else if (Grid is not null && Tectonics is not null && !ReadLandmassPublication() && SelectedView == GenerationStage.Landmasses)
            SelectedView = GenerationStage.Tectonics;
        if(Grid is not null && Landmass is not null) ReadElevationPublication();
    }

    // Decode only a changed publication; an invalid result never becomes an available visual capability.
    private bool ReadLandmassPublication()
    {
        var published = Context!.GetLayerData(GenerationStage.Landmasses);
        if (!ReferenceEquals(landmassPublication, published))
        {
            ClearContinentalBase();
            Landmass = null; landmassPublication = published;
            try { Landmass = LandmassData.FromLayerData(published!, Grid!); }
            catch (ArgumentException) { Notice = "RESULTADO LANDMASS INVALIDO."; }
        }
        return Landmass is not null;
    }

    // Decode only a changed completed byte publication; no diagnostic value can stand in for final Elevation.
    private bool ReadElevationPublication()
    {
        var published=Context!.GetLayerData(GenerationStage.Elevation);
        if(!ReferenceEquals(elevationPublication,published))
        {
            Elevation=null;elevationPublication=published;describedRelief=null;
            if(published is not null)
            {
                try { Elevation=ElevationData.FromLayerData(published,Context.Request,Grid!,Landmass!); }
                catch(ArgumentException) { Notice="RESULTADO ELEVATION INVALIDO."; }
            }
            if(ShowingRelief && (Elevation is null && ReliefView == TectonicReliefView.Elevation ||
                (Elevation is null || Elevation.GenerationRevision < 2) && ReliefView == TectonicReliefView.ExceptionalMountains))
            { ShowingRelief=false;SelectedView=GenerationStage.Landmasses; }
        }
        return Elevation is not null;
    }

    private void EnsureContinentalBase()
    {
        if (ContinentalBase is null)
            ContinentalBase = ContinentalBaseDiagnostics.Create(Context!.Request, Grid!, Landmass!);
    }

    private void ClearContinentalBase()
    {
        Terrain=null;Elevation=null;elevationPublication=null;
        Relief = null; describedRelief = null; describedReliefCell = null; reliefSelectionText = "";
        ContinentalBase = null; ShowingContinentalBase = false; ShowingRelief = false;
        describedBase = null; describedBaseCell = null; baseSelectionText = "";
    }

    public void ToggleBoundaries() => ShowBoundaries = !ShowBoundaries;
    public void ToggleMotion() => ShowMotion = !ShowMotion;

    // Presentation reads the already validated result; it never regenerates or guesses plate metadata.
    public string DescribeSelection()
    {
        if (ShowingRelief && Relief is not null && SelectedCell is int reliefCell)
        {
            if (!ReferenceEquals(describedRelief, Relief) || describedReliefCell != reliefCell)
            {
                var sample = Relief.GetSample(reliefCell);
                reliefSelectionText = ReliefView == TectonicReliefView.CoastalTransition
                    ? TerrainDetailDisplay.DescribeCoast(sample, Terrain!.CoastalTransition, Elevation!.GetElevation(reliefCell))
                    : TectonicReliefDisplay.UsesTerrain(ReliefView)
                    ? TerrainDetailDisplay.Describe(sample,Relief,Terrain!,reliefCell,Elevation?.GetElevation(reliefCell), Elevation?.GenerationRevision >= 2 ? Terrain!.ExceptionalMountains : null,
                        Elevation?.GenerationRevision >= 3 && ReliefView is TectonicReliefView.Elevation or TectonicReliefView.CoastalTransition ? Terrain!.CoastalTransition : null)
                    : TectonicReliefDisplay.UsesMantle(ReliefView)
                    ? TectonicReliefDisplay.DescribeMantle(sample, Relief, reliefCell)
                    : TectonicReliefDisplay.Describe(sample);
                describedRelief = Relief; describedReliefCell = reliefCell;
            }
            return reliefSelectionText;
        }
        if (!ShowingContinentalBase || ContinentalBase is null || SelectedCell is not int cell)
            return LaboratorySelectionText.Format(SelectedCell, Grid, SelectedView, Tectonics, Landmass);
        // Stable frames reuse inspection text instead of resampling and formatting unchanged diagnostics.
        if (!ReferenceEquals(describedBase, ContinentalBase) || describedBaseCell != cell)
        {
            baseSelectionText = ContinentalBaseDisplay.Describe(ContinentalBase.GetSample(cell));
            describedBase = ContinentalBase; describedBaseCell = cell;
        }
        return baseSelectionText;
    }

    public void Select(int? cellId)
    {
        if (cellId is not null) _ = Grid?.GetOffset(cellId.Value) ?? throw new InvalidOperationException("No Grid to select.");
        SelectedCell = cellId;
    }

    // A new or cleared session drops every published view while preserving configuration and overlay choices.
    private void ClearPublishedViews()
    {
        Grid = null;
        ClearTectonicView();
        gridPublication = null;
        TectonicView = TectonicView.Plates;
        LandmassView = LandmassView.LandAndOcean;
        SelectedCell = null;
        SelectedView = null;
    }

    // Tectonics invalidation preserves the Grid, selection and chosen field until the caller applies its policy.
    private void ClearTectonicView()
    {
        ClearLandmassView();
        Tectonics = null;
        Display = null;
        tectonicPublication = null;
    }

    private void ClearLandmassView() { ClearContinentalBase(); Landmass = null; landmassPublication = null; }

    private sealed class UnavailableLayer(GenerationStage stage) : IWorldGenerationLayer
    {
        public GenerationStage Stage => stage;
        public LayerExecutionResult Execute(GenerationLayerInputs inputs) =>
            throw new NotSupportedException($"Generation stage {Stage} is not implemented.");
    }
}
