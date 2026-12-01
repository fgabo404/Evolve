// Owns Laboratory-only navigation and real generation-session inspection.
// Advances only registered production capabilities through the existing orchestrator, without finalization or State integration.
using Evolve.Definitions.WorldGeneration;
using Evolve.Engine.WorldGeneration;
using Evolve.Engine.WorldGeneration.Layers.Grid;
using Evolve.Engine.WorldGeneration.Layers.Tectonics;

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
    public TectonicView TectonicView { get; private set; } = TectonicView.Plates;
    private LayerData? tectonicPublication;
    private LayerData? gridPublication;
    public string ViewName => SelectedView == GenerationStage.Tectonics ? TectonicDisplay.Name(TectonicView) : SelectedView?.ToString() ?? "SIN DATOS";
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
        available = (availableLayers ?? new IWorldGenerationLayer[] { new HexGridLayer(), new TectonicPlatesLayer() }).ToDictionary(layer => layer.Stage);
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
    public bool IsImplemented(GenerationStage stage) => available.ContainsKey(stage);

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
        Grid = null;
        Tectonics = null;
        Display = null; tectonicPublication = gridPublication = null; TectonicView = TectonicView.Plates;
        SelectedCell = null;
        SelectedView = null;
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
        Grid = null;
        Tectonics = null;
        Display = null; tectonicPublication = gridPublication = null; TectonicView = TectonicView.Plates;
        SelectedCell = null;
        SelectedView = null;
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
        if (stage is GenerationStage.Grid or GenerationStage.Tectonics) SelectView(stage);
        Notice = $"{stage}: COMPLETADA. LAS CAPAS RESTANTES PUEDEN NO ESTAR DISPONIBLES.";
        return true;
    }

    // Retain the existing manual Grid action while enforcing its identity.
    public bool RunGrid() => CanRunGrid && RunNextStage();

    // Only completed data with a real visualization may be selected, never a placeholder image.
    public bool SelectView(GenerationStage stage)
    {
        if (stage is not (GenerationStage.Grid or GenerationStage.Tectonics) || !IsCompleted(stage)) return false;
        var data = Context!.GetLayerData(GenerationStage.Grid) as LayerData<HexGridDescriptor>;
        if (data is null || data.Count != 1 || data[0].Size != Context.Request.Settings.MapSize)
            throw new InvalidOperationException("Published Grid does not match the immutable request.");
        if (!ReferenceEquals(gridPublication, data))
        {
            Grid = data[0].ToGridData(); gridPublication = data;
            Tectonics = null; Display = null; tectonicPublication = null; SelectedCell = null;
        }
        if (stage == GenerationStage.Tectonics)
        {
            var activeGrid = Grid ?? throw new InvalidOperationException("Published Grid view is unavailable.");
            var published = Context.GetLayerData(stage)!;
            if (!ReferenceEquals(tectonicPublication, published))
            {
                Tectonics = TectonicData.FromLayerData(published, activeGrid);
                Display = new TectonicDisplay(Tectonics); tectonicPublication = published;
            }
            if (!Display!.IsAvailable(TectonicView)) TectonicView = TectonicView.Plates;
        }
        SelectedView = stage;
        return true;
    }

    public bool CanSelectViewOption(int option) => option == 0 ? IsCompleted(GenerationStage.Grid) :
        option > 0 && option < TectonicDisplay.OptionCount && IsCompleted(GenerationStage.Tectonics) &&
        Display?.IsAvailable((TectonicView)(option - 1)) == true;
    public bool SelectViewOption(int option) => option == 0 ? SelectView(GenerationStage.Grid) :
        option > 0 && option < TectonicDisplay.OptionCount && SelectTectonicView((TectonicView)(option - 1));
    public bool SelectTectonicView(TectonicView view)
    {
        if (!Enum.IsDefined(view)) throw new ArgumentOutOfRangeException(nameof(view));
        RefreshPublishedData();
        if (!IsCompleted(GenerationStage.Tectonics) || Display?.IsAvailable(view) != true) return false;
        TectonicView = view; SelectedView = GenerationStage.Tectonics; return true;
    }

    // Rebuild/invalidation belongs to CORE. Project it into cached display references before rendering,
    // so externally rebuilt or failed contexts never keep a stale geographic image on screen.
    public void RefreshPublishedData()
    {
        if (Grid is not null && (!IsCompleted(GenerationStage.Grid) || !ReferenceEquals(gridPublication, Context!.GetLayerData(GenerationStage.Grid))))
        {
            Grid = null; Tectonics = null; Display = null; tectonicPublication = gridPublication = null; SelectedCell = null; SelectedView = null;
            if (IsCompleted(GenerationStage.Grid)) SelectView(GenerationStage.Grid);
        }
        else if (Tectonics is not null && (!IsCompleted(GenerationStage.Tectonics) ||
            !ReferenceEquals(tectonicPublication, Context!.GetLayerData(GenerationStage.Tectonics))))
        {
            Tectonics = null; Display = null; tectonicPublication = null;
            if (SelectedView == GenerationStage.Tectonics) SelectedView = Grid is not null ? GenerationStage.Grid : null;
        }
    }

    public void ToggleBoundaries() => ShowBoundaries = !ShowBoundaries;
    public void ToggleMotion() => ShowMotion = !ShowMotion;

    // Presentation reads the already validated result; it never regenerates or guesses plate metadata.
    public string DescribeSelection()
    {
        if (SelectedCell is not int id || Grid is not { } grid) return "SELECCIONE UN HEXAGONO EN EL MAPA.";
        var offset = grid.GetOffset(id); var geo = grid.GetGeographicCenter(id);
        string text = FormattableString.Invariant($"CELLID: {id}\nCOLUMNA: {offset.Column}  FILA: {offset.Row}\nLONGITUD: {geo.Longitude:F3}\nLATITUD: {geo.Latitude:F3}");
        if (SelectedView == GenerationStage.Tectonics && Tectonics is { } tectonics)
        {
            byte owner = tectonics.GetPlateId(id);
            var plate = tectonics.GetPlate(owner);
            text += FormattableString.Invariant($"\nPLATEID: {owner}\nCELDAS: {plate.CellCount} ({100d * plate.CellCount / grid.CellCount:F2}%)");
            if (tectonics.HasMotion)
            {
                var motion = tectonics.GetMotion(owner);
                text += FormattableString.Invariant($"\nDIRECCION: {motion.DirectionDegrees:G17} GRADOS\nVELOCIDAD: {motion.SpeedCmPerYear:G17} CM/ANO");
            }
            else text += "\nMOVIMIENTO: NO DISPONIBLE";
            if (tectonics.HasInfluence)
            {
                var value = tectonics.GetInfluence(id);
                text += FormattableString.Invariant($"\nDIST. LIMITE: {value.DistanceToBoundary} PASOS\nC: {value.Compression:G9}\nE: {value.Extension:G9}\nCIZALLA: {value.Shear:G9}\nC/E/S: CM/ANO EQUIVALENTES");
            }
            else text += "\nINFLUENCIAS: NO DISPONIBLES";
            if (tectonics.HasMantle)
            {
                var value = tectonics.GetMantle(id);
                text += FormattableString.Invariant($"\nPOTENCIAL: {value.Potential:G9}\nFLUJO X: {value.FlowX:G9}\nFLUJO Y: {value.FlowY:G9}\nMAGNITUD: {value.Magnitude:G17}\nVERTICAL: {value.SignedVertical:G9}\nASCENSO: {value.Upwelling:G9}\nDESCENSO: {value.Downwelling:G9}\nMANTLE: ADIMENSIONAL");
            }
            else text += "\nMANTLE: NO DISPONIBLE";
        }
        return text;
    }

    public void Select(int? cellId)
    {
        if (cellId is not null) _ = Grid?.GetOffset(cellId.Value) ?? throw new InvalidOperationException("No Grid to select.");
        SelectedCell = cellId;
    }

    private sealed class UnavailableLayer(GenerationStage stage) : IWorldGenerationLayer
    {
        public GenerationStage Stage => stage;
        public LayerExecutionResult Execute(GenerationLayerInputs inputs) =>
            throw new NotSupportedException($"Generation stage {Stage} is not implemented.");
    }
}
