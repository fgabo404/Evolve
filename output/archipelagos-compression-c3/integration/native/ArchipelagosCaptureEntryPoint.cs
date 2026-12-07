// Captures the actual production EvolveWindow event loop and Laboratory pipeline without injecting geography.
// Uses one native OpenGL window and an FBO for reproducible images; does not claim manual OS input verification.
using System.Buffers.Binary;
using System.IO.Compression;
using System.Reflection;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using Evolve.Definitions.WorldGeneration;
using Evolve.Engine.WorldGeneration;
using Evolve.Engine.WorldGeneration.Layers.Grid;
using Evolve.Engine.WorldGeneration.Layers.Grid.Geometry;
using Evolve.Engine.WorldGeneration.Layers.Landmass;
using OpenTK.Graphics.OpenGL4;
using OpenTK.Windowing.Desktop;

internal static class ArchipelagosCaptureEntryPoint
{
    private const BindingFlags All = BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Static;
    private static object? Call(object target, string name, params object[] args) => target.GetType().GetMethod(name, All)!.Invoke(target, args);
    private static object Get(object target, string name) => target.GetType().GetProperty(name, All)!.GetValue(target)!;
    private static object Field(object target, string name) => target.GetType().GetField(name, All)!.GetValue(target)!;
    private static void Require(bool value, string why) { if (!value) throw new InvalidOperationException(why); }
    [STAThread]
    private static void Main(string[] args)
    {
        string destination = Path.GetFullPath(args.Single()); Require(!Directory.Exists(destination), "Use a new capture destination."); Directory.CreateDirectory(destination);
        using var window = (GameWindow)Activator.CreateInstance(Assembly.Load("Evolve.Game").GetType("Evolve.Game.EvolveWindow", true)!, true)!;
        window.IsVisible = false;
        object session = Field(window, "laboratory"), camera = Field(window, "gridCamera"), ui = Field(window, "laboratoryUi");
        var cases = File.ReadLines("tests/worldgen/landmass/archipelagos-c3.csv").Skip(1).Select(line => line.Split(','))
            .Where(row => row[1] == "-1560842622393740912").Select(row => (Size: Enum.Parse<MapSize>(row[0]), Seed: long.Parse(row[1], System.Globalization.CultureInfo.InvariantCulture), Hash: row[^1])).ToArray();
        string[] views = ["LandAndOcean", "Components", "Coasts", "TectonicPlates", "StatisticsSelection"];
        var evidence = new List<object>(); int index = 0, frames = 0, fbo = 0, texture = 0, width = 0, height = 0; GenerationContext? context = null; LayerData? publication = null; int[]? handles = null;
        window.Load += () =>
        {
            width = window.FramebufferSize.X; height = window.FramebufferSize.Y;
            fbo = GL.GenFramebuffer(); texture = GL.GenTexture();
            GL.BindTexture(TextureTarget.Texture2D, texture); GL.TexImage2D(TextureTarget.Texture2D, 0, PixelInternalFormat.Rgba8, width, height, 0, PixelFormat.Rgba, PixelType.UnsignedByte, IntPtr.Zero);
            GL.BindFramebuffer(FramebufferTarget.Framebuffer, fbo); GL.FramebufferTexture2D(FramebufferTarget.Framebuffer, FramebufferAttachment.ColorAttachment0, TextureTarget.Texture2D, texture, 0);
            Require(GL.CheckFramebufferStatus(FramebufferTarget.Framebuffer) == FramebufferErrorCode.FramebufferComplete, "Incomplete capture framebuffer."); GL.ReadBuffer(ReadBufferMode.ColorAttachment0);
            Console.WriteLine($"GPU={GL.GetString(StringName.Renderer)}; GL={GL.GetString(StringName.Version)}; actual EvolveWindow.Run event loop");
            File.WriteAllText(Path.Combine(destination, "environment.txt"), $"GPU={GL.GetString(StringName.Renderer)}\nGL={GL.GetString(StringName.Version)}\nEvolveWindowEventLoop=true\nNativeOpenGL=true\nOffscreenFramebuffer=true\nManualInputOrDpiAcceptance=false\n");
            Configure();
        };
        window.RenderFrame += _ =>
        {
            GL.BindFramebuffer(FramebufferTarget.Framebuffer, fbo);
            if (frames++ == 0) return;
            GL.Finish(); Require(GL.GetError() == ErrorCode.NoError, "OpenGL rendering error.");
            Require(ReferenceEquals(publication, context!.GetLayerData(GenerationStage.Landmasses)), "View change regenerated data.");
            var names = new[] { "vertexBuffer", "fillBuffer", "boundaryBuffer", "arrowBuffer", "overlayBuffer", "colorBuffer" }
                .Select(name => (int)Field(Field(window, "gridRenderer"), name)).ToArray();
            handles ??= names; Require(handles.SequenceEqual(names), "View change replaced buffer identities.");
            var item = cases[index / 5]; string view = views[index % 5], file = $"{item.Size}-{item.Seed}-{view}.png";
            byte[] rgba = new byte[width * height * 4]; GL.ReadPixels(0, 0, width, height, PixelFormat.Rgba, PixelType.UnsignedByte, rgba); Png(Path.Combine(destination, file), width, height, rgba);
            evidence.Add(new { Size = item.Size.ToString(), Seed = item.Seed.ToString(), View = view, File = file, ImmutablePublicationStable = true, BufferNamesStable = true, FramebufferSHA256 = Convert.ToHexString(SHA256.HashData(rgba)) });
            Console.WriteLine($"PASS NATIVE {item.Size}/{item.Seed}/{view}");
            index++; if (index == cases.Length * 5)
            {
                Call(window, "ReturnToMenu"); Require(!(bool)Get(session, "IsOpen"), "Return to menu failed.");
                window.Close(); return;
            }
            Configure();
        };
        window.Unload += () =>
        {
            // Production OnUnload disposes its graphics before this base event is raised.
            Require(window.GetType().GetField("gridRenderer", All)!.GetValue(window) is null && window.GetType().GetField("renderer", All)!.GetValue(window) is null, "Production graphics were not disposed.");
            GL.BindFramebuffer(FramebufferTarget.Framebuffer, 0); GL.DeleteTexture(texture); GL.DeleteFramebuffer(fbo);
        };
        window.Run();
        Require(index == cases.Length * 5, "Incomplete native capture matrix.");
        File.WriteAllText(Path.Combine(destination, "checks.json"), JsonSerializer.Serialize(evidence, new JsonSerializerOptions { WriteIndented = true }));
        File.WriteAllLines(Path.Combine(destination, "sha256.txt"), Directory.GetFiles(destination, "*.png").Order().Select(path => $"{Convert.ToHexString(SHA256.HashData(File.ReadAllBytes(path)))}  {Path.GetFileName(path)}"));
        Console.WriteLine("PASS 15/15 native OpenGL captures, real EvolveWindow event loop, canonical picking, view switching, menu return and graphics disposal.");
        void Configure()
        {
            var item = cases[index / 5]; int mode = index % 5; Call(ui, "Reset");
            if (mode == 0)
            {
                Call(session, "Open"); Call(session, "SetWorldType", WorldType.Archipelagos); Call(session, "SetSize", item.Size); Call(session, "SetSeedText", item.Seed.ToString(System.Globalization.CultureInfo.InvariantCulture));
                Require((bool)Call(session, "CreateSession")! && (bool)Call(session, "RunNextStage")! && (bool)Call(session, "RunNextStage")! && (bool)Call(session, "RunNextStage")!, "Manual real generation failed.");
                context = (GenerationContext)Get(session, "Context"); publication = context.GetLayerData(GenerationStage.Landmasses);
                var expected = item.Hash;
                byte[] bytes = System.Runtime.InteropServices.MemoryMarshal.AsBytes(((LayerData<int>)publication!).ToArray().AsSpan()).ToArray();
                Require(Convert.ToHexString(SHA256.HashData(bytes)) == expected, "Laboratory result differs from the approved Archipelagos matrix.");
                handles = null;
            }
            Require((bool)Call(session, "SelectViewOption", mode == 1 ? 10 : mode == 2 ? 11 : mode == 3 ? 1 : 9)!, "Landmass view unavailable.");
            var layout = Call(window, "CurrentLaboratoryLayout")!; Call(camera, "Fit");
            if (mode == 4)
            {
                var grid = (HexGridData)Get(session, "Grid");
                var data = (LandmassData)Get(session, "Landmass");
                int[] land = Enumerable.Range(0, grid.CellCount).Where(data.IsLand).ToArray(); int cell = land[land.Length / 2];
                Call(session, "Select", cell);
                var center = FlatHexGeometry.Center(grid.GetOffset(cell));
                double scale = (double)Get(camera, "Scale"), cx = (double)Get(camera, "CenterX"), cy = (double)Get(camera, "CenterY");
                Call(camera, "Pan", (cx - center.X) * scale, (cy - center.Y) * scale);
                var viewport = Get(camera, "Viewport"); double x = (double)Get(viewport, "X") + (double)Get(viewport, "Width") / 2, y = (double)Get(viewport, "Y") + (double)Get(viewport, "Height") / 2;
                Call(camera, "Zoom", 2d, x, y);
                Call(ui, "ScrollBy", 100000d, layout);
                double period = FlatHexGeometry.PeriodWidth(grid.Columns);
                Call(camera, "Pan", period * (double)Get(camera, "Scale") * 5.25, 0d);
                var repeatedPick = Assembly.Load("Evolve.Game").GetType("Evolve.Game.GridVisualGeometry")!.GetMethod("Pick", All)!.Invoke(null, [grid, (double)center.X + 3 * period, (double)center.Y]);
                Require((int)repeatedPick! == cell, "Repeated-world picking changed identity.");
                var pick = Assembly.Load("Evolve.Game").GetType("Evolve.Game.GridVisualGeometry")!.GetMethod("Pick", All)!.Invoke(null, [grid, (double)center.X, (double)center.Y]);
                Require((int)pick! == cell, "Canonical native selection failed.");
                Require(Get(session, "SelectedCell").Equals(cell), "Selection not retained.");
            }
        }
    }
    private static void Png(string path,int width,int height,byte[] pixels)
    {
        using var output=File.Create(path);output.Write(new byte[]{137,80,78,71,13,10,26,10});byte[] header=new byte[13];
        BinaryPrimitives.WriteInt32BigEndian(header,width);BinaryPrimitives.WriteInt32BigEndian(header.AsSpan(4),height);header[8]=8;header[9]=6;Chunk("IHDR",header);
        using var data=new MemoryStream();using(var zip=new ZLibStream(data,CompressionLevel.Optimal,true))
            for(int row=height-1;row>=0;row--){zip.WriteByte(0);zip.Write(pixels,row*width*4,width*4);}
        Chunk("IDAT",data.ToArray());Chunk("IEND",[]);
        void Chunk(string type,byte[] bytes)
        {
            Span<byte> integer=stackalloc byte[4];BinaryPrimitives.WriteInt32BigEndian(integer,bytes.Length);output.Write(integer);
            byte[] label=Encoding.ASCII.GetBytes(type);output.Write(label);output.Write(bytes);uint crc=uint.MaxValue;
            foreach(byte value in label.Concat(bytes)){crc^=value;for(int bit=0;bit<8;bit++)crc=(crc&1)!=0?0xEDB88320^(crc>>1):crc>>1;}
            BinaryPrimitives.WriteUInt32BigEndian(integer,~crc);output.Write(integer);
        }
    }
}
