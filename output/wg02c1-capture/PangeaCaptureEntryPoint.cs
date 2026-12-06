// Captures every declared real Pangea case using the unmodified production Laboratory renderer.
// A hidden OpenGL context provides visual evidence, not native input or owner acceptance.
using System.Buffers.Binary;
using System.IO.Compression;
using System.Reflection;
using System.Text;
using System.Security.Cryptography;
using Evolve.Definitions.WorldGeneration;
using Evolve.Engine.WorldGeneration;
using Evolve.Engine.WorldGeneration.Layers.Grid;
using Evolve.Engine.WorldGeneration.Layers.Landmass;
using OpenTK.Graphics.OpenGL4;
using OpenTK.Mathematics;
using OpenTK.Windowing.Common;
using OpenTK.Windowing.Desktop;
internal static class PangeaCaptureEntryPoint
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
        string directory=Path.GetFullPath(args.Single());Require(!Directory.Exists(directory),"Use a new evidence directory.");Directory.CreateDirectory(directory);
        using var window=new NativeWindow(new NativeWindowSettings{ClientSize=new Vector2i(1280,720),StartVisible=false,StartFocused=false,
            API=ContextAPI.OpenGL,APIVersion=new Version(3,3),Profile=ContextProfile.Core,Flags=ContextFlags.ForwardCompatible});
        window.Context.MakeCurrent();
        object renderer=New("PixelMenuRenderer"),map=New("HexGridRenderer"),session=New("LaboratorySession",new object?[]{null}),camera=New("GridCamera"),ui=New("LaboratoryUiState");
        int framebuffer=GL.GenFramebuffer(),texture=GL.GenTexture();const int width=1280,height=720;
        var csv=new StringBuilder("Size,Seed,View,LandPercent,LandComponents,OceanComponents,GridBytes,FillBytes,ColorBytes,PublicationStable,File\n");
        Console.WriteLine($"REAL PANGEA GPU={GL.GetString(StringName.Renderer)}; GL={GL.GetString(StringName.Version)}");
        try
        {
            GL.BindTexture(TextureTarget.Texture2D,texture);GL.TexImage2D(TextureTarget.Texture2D,0,PixelInternalFormat.Rgba8,width,height,0,PixelFormat.Rgba,PixelType.UnsignedByte,IntPtr.Zero);
            GL.BindFramebuffer(FramebufferTarget.Framebuffer,framebuffer);GL.FramebufferTexture2D(FramebufferTarget.Framebuffer,FramebufferAttachment.ColorAttachment0,TextureTarget.Texture2D,texture,0);
            Require(GL.CheckFramebufferStatus(FramebufferTarget.Framebuffer)==FramebufferErrorCode.FramebufferComplete,"FBO incomplete.");GL.ReadBuffer(ReadBufferMode.ColorAttachment0);
            Call(session,"Open");Call(session,"SetWorldType",WorldType.Pangea);
            foreach(var size in Enum.GetValues<MapSize>())
            foreach(long seed in new long[]{0,-1,long.MinValue,long.MaxValue,1})
            {
                Call(ui,"Reset");Call(session,"SetSize",size);Call(session,"SetSeedText",seed.ToString(System.Globalization.CultureInfo.InvariantCulture));
                Require((bool)Call(session,"CreateSession")!&&(bool)Call(session,"RunNextStage")!&&(bool)Call(session,"RunNextStage")!&&(bool)Call(session,"RunNextStage")!,"Real Pangea setup failed.");
                var grid=(HexGridData)Property(session,"Grid")!;var context=(GenerationContext)Property(session,"Context")!;
                var published=context.GetLayerData(GenerationStage.Landmasses);var data=(LandmassData)Property(session,"Landmass")!;
                Call(camera,"SetViewport",Property(Layout(),"Viewport")!);Call(camera,"SetBounds",Type("GridVisualGeometry").GetMethod("Bounds",All)!.Invoke(null,[grid])!);
                Draw();int[] handles=Handles();
                foreach(int option in new[]{9,10,11,1})
                {
                    Call(ui,"Reset");Require((bool)Call(session,"SelectViewOption",option)!,"Real view unavailable.");Draw();
                    string view=option==1?"TectonicPlates":Property(session,"LandmassView")!.ToString()!;
                    string file=$"{size}-{seed}-{view}.png";Capture(file);
                    Require(handles.SequenceEqual(Handles())&&ReferenceEquals(published,context.GetLayerData(GenerationStage.Landmasses)),"View change regenerated publication or buffers.");
                    csv.AppendLine(FormattableString.Invariant($"{size},{seed},{view},{data.LandCoveragePercentage:F6},{data.LandmassCount},{data.OceanCount},{Size(Buffer(map,"vertexBuffer"))},{Size(Buffer(map,"fillBuffer"))},{Size(Buffer(map,"colorBuffer"))},true,{file}"));
                }
                Call(session,"SelectViewOption",9);int selected=Enumerable.Range(0,grid.CellCount).First(data.IsLand);Call(session,"Select",selected);
                Call(ui,"ScrollBy",100000d,Layout());Draw();Capture($"{size}-{seed}-Statistics-Selection.png");
                Require(GL.GetError()==ErrorCode.NoError,"OpenGL error.");Console.WriteLine($"PASS REAL PANGEA {size}/{seed}: four views plus statistics/selection; stable buffers/publication.");
            }
            File.WriteAllText(Path.Combine(directory,"cases.csv"),csv.ToString());
            File.WriteAllText(Path.Combine(directory,"environment.txt"),$"Synthetic=false\nGPU={GL.GetString(StringName.Renderer)}\nGL={GL.GetString(StringName.Version)}\nNativeInputVerified=false\nAllDeclaredCasesCaptured=true\n");
            File.WriteAllLines(Path.Combine(directory,"sha256.txt"),Directory.GetFiles(directory,"*.png").Order().Select(file=>$"{Convert.ToHexString(SHA256.HashData(File.ReadAllBytes(file)))}  {Path.GetFileName(file)}"));
        }
        finally{((IDisposable)map).Dispose();((IDisposable)renderer).Dispose();GL.BindFramebuffer(FramebufferTarget.Framebuffer,0);GL.DeleteTexture(texture);GL.DeleteFramebuffer(framebuffer);}
        object Layout()=>New("LaboratoryLayout",width,height,(double)Property(ui,"Scroll")!,1d,Property(session,"SelectedView")?.ToString()=="Tectonics",Property(session,"SelectedView")?.ToString()=="Landmasses",Property(session,"Landmass") is not null);
        void Draw(){object layout=Layout();Call(camera,"SetViewport",Property(layout,"Viewport")!);Call(map,"Synchronize",session);GL.ClearColor(.075f,.09f,.10f,1);GL.Clear(ClearBufferMask.ColorBufferBit);Call(map,"Draw",renderer,camera,width,height,session);Type("LaboratoryPresentation").GetMethod("Draw",All)!.Invoke(null,[renderer,session,layout,width,height,ui]);GL.Finish();}
        int[] Handles()=>new[]{"vertexBuffer","fillBuffer","boundaryBuffer","arrowBuffer","overlayBuffer","colorBuffer"}.Select(name=>Buffer(map,name)).ToArray();
        int Size(int buffer){GL.BindBuffer(BufferTarget.ArrayBuffer,buffer);GL.GetBufferParameter(BufferTarget.ArrayBuffer,BufferParameterName.BufferSize,out int result);return result;}
        void Capture(string file){byte[] rgba=new byte[width*height*4];GL.ReadPixels(0,0,width,height,PixelFormat.Rgba,PixelType.UnsignedByte,rgba);Png(Path.Combine(directory,file),width,height,rgba);}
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
