// Captures the actual Laboratory renderer/presentation on one hidden OpenGL context for E4-02 evidence.
// Uses reflection only in this isolated harness; it does not simulate native input or approve GPU lifecycle.
using System.Buffers.Binary;
using System.IO.Compression;
using System.Reflection;
using System.Text;
using Evolve.Definitions.WorldGeneration;
using Evolve.Engine.WorldGeneration;
using Evolve.Engine.WorldGeneration.Layers.Grid;
using OpenTK.Graphics.OpenGL4;
using OpenTK.Mathematics;
using OpenTK.Windowing.Common;
using OpenTK.Windowing.Desktop;

internal static class FieldCaptureEntryPoint
{
    private const BindingFlags All=BindingFlags.Instance|BindingFlags.Static|BindingFlags.Public|BindingFlags.NonPublic;
    private static readonly Assembly Game=Assembly.Load("Evolve.Game");
    private static Type Type(string name)=>Game.GetType("Evolve.Game."+name,true)!;
    private static object New(string name,params object?[] args)=>Activator.CreateInstance(Type(name),All,null,args,null)!;
    private static object? Call(object target,string name,params object[] args)=>target.GetType().GetMethod(name,All)!.Invoke(target,args);
    private static object? Property(object target,string name)=>target.GetType().GetProperty(name,All)!.GetValue(target);
    private static int Buffer(object target,string name)=>(int)target.GetType().GetField(name,All)!.GetValue(target)!;
    private static void Require(bool value,string message){if(!value)throw new InvalidOperationException(message);}

    [STAThread]
    private static void Main(string[] args)
    {
        string directory=Path.GetFullPath(args.Single());Directory.CreateDirectory(directory);
        var checks=Assembly.LoadFrom(Path.Combine("tests", "laboratory", "bin", "Release", "net10.0", "Evolve.Laboratory.Checks.dll"));
        var fixture=(IWorldGenerationLayer)checks.GetType("LaboratoryLandmassChecks",true)!.GetMethod("CreateLayer")!.Invoke(null,null)!;
        IWorldGenerationLayer[] layers=[new Evolve.Engine.WorldGeneration.Layers.Grid.HexGridLayer(),new Evolve.Engine.WorldGeneration.Layers.Tectonics.TectonicPlatesLayer(),fixture];
        using var window=new NativeWindow(new NativeWindowSettings{ClientSize=new Vector2i(1280,720),StartVisible=false,StartFocused=false,
            API=ContextAPI.OpenGL,APIVersion=new Version(3,3),Profile=ContextProfile.Core,Flags=ContextFlags.ForwardCompatible});
        window.Context.MakeCurrent();
        object renderer=New("PixelMenuRenderer"),map=New("HexGridRenderer"),session=New("LaboratorySession",new object?[]{layers}),camera=New("GridCamera"),ui=New("LaboratoryUiState");
        int framebuffer=GL.GenFramebuffer(),texture=GL.GenTexture(),width=1280,height=720;
        var csv=new StringBuilder("Fixture,Size,View,GridBytes,FillBytes,ColorBytes,PublicationStable\n");
        Console.WriteLine("SYNTHETIC TEST EVIDENCE ONLY: real production renderer; Grid/Tectonics real; Landmass four-band executor loaded exclusively from tests.");
        Console.WriteLine($"GPU={GL.GetString(StringName.Renderer)}; GL={GL.GetString(StringName.Version)}");
        try
        {
            Call(session,"Open");Resize(width,height);
            foreach(var size in Enum.GetValues<MapSize>())
            {
                Call(ui,"Reset");Call(session,"SetSize",size);Call(session,"CreateSession");
                Require((bool)Call(session,"RunNextStage")!&&(bool)Call(session,"RunNextStage")!&&(bool)Call(session,"RunNextStage")!,"Test setup failed.");
                var grid=(HexGridData)Property(session,"Grid")!;var context=(GenerationContext)Property(session,"Context")!;
                var published=context.GetLayerData(GenerationStage.Landmasses);var data=(Evolve.Engine.WorldGeneration.Layers.Landmass.LandmassData)Property(session,"Landmass")!;
                Call(camera,"SetViewport",Property(Layout(1),"Viewport")!);
                Call(camera,"SetBounds",Type("GridVisualGeometry").GetMethod("Bounds",All)!.Invoke(null,[grid])!);
                Draw(1);int[] names=Handles();
                for(int option=9;option<12;option++)
                {
                    Require((bool)Call(session,"SelectViewOption",option)!,"Synthetic view unavailable.");Draw(1);Draw(1);
                    Require(names.SequenceEqual(Handles())&&ReferenceEquals(published,context.GetLayerData(GenerationStage.Landmasses)),"View switch replaced buffers/publication.");
                    string name=Property(session,"LandmassView")!.ToString()!;
                    // Probe actual filled centers, including both coastal sides. Thin Grid lines stay visible.
                    foreach(int row in new[]{grid.Rows/8,grid.Rows/4,grid.Rows/2,grid.Rows*3/4})
                    {
                        int cell=grid.GetCellId(new(grid.Columns/2,row));
                        var center=Evolve.Engine.WorldGeneration.Layers.Grid.Geometry.FlatHexGeometry.Center(grid.GetOffset(cell));
                        var screen=((double X,double Y))Call(camera,"ToScreen",(double)center.X,(double)center.Y)!;
                        byte[] rgba=new byte[4];int x=(int)Math.Floor(screen.X),y=height-1-(int)Math.Floor(screen.Y);
                        GL.ReadPixels(x,y,1,1,PixelFormat.Rgba,PixelType.UnsignedByte,rgba);
                        var color=(System.Numerics.Vector3)Type("LandmassVisualGeometry").GetMethod("Color",All)!.Invoke(null,[data,Property(session,"LandmassView"),cell])!;
                        Require(Math.Abs(rgba[0]-(int)(color.X*255))<=2&&Math.Abs(rgba[1]-(int)(color.Y*255))<=2&&Math.Abs(rgba[2]-(int)(color.Z*255))<=2,
                            $"GPU color differs at {size}/{name}/{cell}: {string.Join(",",rgba)}");
                    }
                    Capture($"SYNTHETIC-{size}-{name}.png");
                    csv.AppendLine($"four-band-test-only,{size},{name},{Size(Buffer(map,"vertexBuffer"))},{Size(Buffer(map,"fillBuffer"))},{Size(Buffer(map,"colorBuffer"))},true");
                }
                Call(session,"Select",grid.GetCellId(new(grid.Columns/2,grid.Rows/2)));Call(ui,"ScrollBy",100000d,Layout(1));Draw(1);
                Capture($"SYNTHETIC-{size}-Statistics-Selection.png");Call(ui,"Reset");
                Require((bool)Call(session,"SelectViewOption",1)!,"Tectonics lost.");Draw(1);
                Require((bool)Call(session,"SelectViewOption",9)!,"Landmass did not restore.");Draw(1);
                if(size==MapSize.Small)
                {
                    Resize(400,300);Call(ui,"ScrollBy",100000d,Layout(1));Draw(1);Capture("SYNTHETIC-Compact-Statistics.png");Call(ui,"Reset");
                    Call(ui,"Toggle",Enum.Parse(Type("LaboratoryAction"),"View"));
                    for(int i=0;i<11;i++)Call(ui,"MoveOption",1,Layout(1));
                    Draw(1);Capture("SYNTHETIC-Compact-Selector.png");Call(ui,"Reset");Resize(1280,720);
                }
                Require(GL.GetError()==ErrorCode.NoError,"GL diagnostic error.");
                Console.WriteLine($"PASS SYNTHETIC GPU {size}: three views, actual center colors, shared buffers, stats/selection and tectonic return.");
            }
            File.WriteAllText(Path.Combine(directory,"buffers.csv"),csv.ToString());
            File.WriteAllText(Path.Combine(directory,"environment.txt"),$"SYNTHETIC=true\nVersion=v0.0.58\nGPU={GL.GetString(StringName.Renderer)}\nGL={GL.GetString(StringName.Version)}\nNativeInputVerified=false\nGeographicGeneratorsImplemented=false\n");
        }
        finally { ((IDisposable)map).Dispose();((IDisposable)renderer).Dispose();GL.BindFramebuffer(FramebufferTarget.Framebuffer,0);GL.DeleteTexture(texture);GL.DeleteFramebuffer(framebuffer); }
        object Layout(double scale)=>New("LaboratoryLayout",width,height,(double)Property(ui,"Scroll")!,scale,
            Property(session,"SelectedView")?.ToString()=="Tectonics",Property(session,"SelectedView")?.ToString()=="Landmasses",Property(session,"Landmass") is not null);
        void Draw(double scale)
        {
            object layout=Layout(scale);Call(camera,"SetViewport",Property(layout,"Viewport")!);Call(map,"Synchronize",session);
            GL.ClearColor(.075f,.09f,.10f,1);GL.Clear(ClearBufferMask.ColorBufferBit);Call(map,"Draw",renderer,camera,width,height,session);
            Type("LaboratoryPresentation").GetMethod("Draw",All)!.Invoke(null,[renderer,session,layout,width,height,ui]);GL.Finish();
        }
        int[] Handles()=>new[]{"vertexBuffer","fillBuffer","boundaryBuffer","arrowBuffer","overlayBuffer","colorBuffer"}.Select(name=>Buffer(map,name)).ToArray();
        int Size(int buffer){GL.BindBuffer(BufferTarget.ArrayBuffer,buffer);GL.GetBufferParameter(BufferTarget.ArrayBuffer,BufferParameterName.BufferSize,out int result);return result;}
        void Resize(int w,int h)
        {
            width=w;height=h;GL.BindTexture(TextureTarget.Texture2D,texture);GL.TexImage2D(TextureTarget.Texture2D,0,PixelInternalFormat.Rgba8,w,h,0,PixelFormat.Rgba,PixelType.UnsignedByte,IntPtr.Zero);
            GL.BindFramebuffer(FramebufferTarget.Framebuffer,framebuffer);GL.FramebufferTexture2D(FramebufferTarget.Framebuffer,FramebufferAttachment.ColorAttachment0,TextureTarget.Texture2D,texture,0);
            Require(GL.CheckFramebufferStatus(FramebufferTarget.Framebuffer)==FramebufferErrorCode.FramebufferComplete,"FBO incomplete.");GL.ReadBuffer(ReadBufferMode.ColorAttachment0);
        }
        void Capture(string name){byte[] rgba=new byte[width*height*4];GL.ReadPixels(0,0,width,height,PixelFormat.Rgba,PixelType.UnsignedByte,rgba);Png(Path.Combine(directory,name),width,height,rgba);}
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
