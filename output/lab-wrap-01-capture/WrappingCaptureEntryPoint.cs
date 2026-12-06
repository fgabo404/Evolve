// Diagnoses actual cylindrical Laboratory rendering on one hidden OpenGL context, without synthetic geography.
// Captures all views and records frame equivalence, pixel gaps and GPU buffer identities across navigation.
using System.Buffers.Binary;
using System.IO.Compression;
using System.Reflection;
using System.Text;
using System.Diagnostics;
using System.Security.Cryptography;
using Evolve.Definitions.WorldGeneration;
using Evolve.Engine.WorldGeneration;
using Evolve.Engine.WorldGeneration.Layers.Grid;
using OpenTK.Graphics.OpenGL4;
using OpenTK.Mathematics;
using OpenTK.Windowing.Common;
using OpenTK.Windowing.Desktop;
internal static class WrappingCaptureEntryPoint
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
        string directory=Path.GetFullPath(args.Single());Require(!Directory.Exists(directory),"Use a new destination.");Directory.CreateDirectory(directory);
        using var window=new NativeWindow(new NativeWindowSettings{ClientSize=new Vector2i(1280,720),StartVisible=false,StartFocused=false,
            API=ContextAPI.OpenGL,APIVersion=new Version(3,3),Profile=ContextProfile.Core,Flags=ContextFlags.ForwardCompatible});
        window.Context.MakeCurrent();
        object renderer=New("PixelMenuRenderer"),map=New("HexGridRenderer"),session=New("LaboratorySession",new object?[]{null}),camera=New("GridCamera"),ui=New("LaboratoryUiState");
        int framebuffer=GL.GenFramebuffer(),texture=GL.GenTexture(),width=1280,height=720;double dpi=1;
        var checks=new StringBuilder("Size,View,Instances,CompleteTurnFramesEqual,EmptyFillPixels,BufferNamesSizesStable\n");
        var memory=new StringBuilder("Size,Batch,Frames,RetainedManagedBytes,PrivateProcessBytes,BufferNamesSizesStable\n");
        var timings=new StringBuilder("Size,Case,Instances,DrawAndFinishMs\n");
        Console.WriteLine($"GPU={GL.GetString(StringName.Renderer)}; GL={GL.GetString(StringName.Version)}");
        try
        {
            Call(session,"Open");Call(session,"SetWorldType",WorldType.Pangea);
            foreach(var size in Enum.GetValues<MapSize>())
            {
                Resize(1280,720,1);Call(ui,"Reset");Call(session,"SetSize",size);Call(session,"SetSeedText","0");
                Require((bool)Call(session,"CreateSession")!&&(bool)Call(session,"RunNextStage")!&&(bool)Call(session,"RunNextStage")!&&(bool)Call(session,"RunNextStage")!,"Real world failed.");
                var grid=(HexGridData)Property(session,"Grid")!;var context=(GenerationContext)Property(session,"Context")!;
                var publications=Enum.GetValues<GenerationStage>().Select(context.GetLayerData).ToArray();
                double period=Evolve.Engine.WorldGeneration.Layers.Grid.Geometry.FlatHexGeometry.PeriodWidth(grid.Columns);
                Call(camera,"SetViewport",Property(Layout(),"Viewport")!);
                Call(camera,"SetBounds",Type("GridVisualGeometry").GetMethod("Bounds",All)!.Invoke(null,[grid])!,period);
                Call(session,"Select",grid.GetCellId(new(0,grid.Rows/2)));Draw(true);
                int[] names=Handles();string geometryHash=GeometryHash();
                Resize(3072,900,1);Call(camera,"SetViewport",Property(Layout(),"Viewport")!);SetScale(2);Center(0);
                for(int option=0;option<12;option++)
                {
                    Require((bool)Call(session,"SelectViewOption",option)!,"Existing view unavailable.");Draw(false);
                    int[] sizes=Sizes();byte[] reference=Pixels();bool equal=true;
                    foreach(double turns in new[]{-1d,1d,-1000000d,1000000d})
                    {
                        Call(camera,"Pan",period*(double)Property(camera,"Scale")!*turns,0d);Draw(false);
                        equal &= reference.SequenceEqual(Pixels());
                    }
                    Require(equal,"Complete-turn framebuffer changed.");
                    int gaps=option==0?0:EmptyPixels();Require(gaps==0,$"Empty cylindrical fill pixels: {size}/{option}/{gaps}");
                    Require(names.SequenceEqual(Handles())&&sizes.SequenceEqual(Sizes()),"Navigation changed GPU storage.");
                    Draw(true);Capture($"{size}-View-{option:D2}-Repeated.png");
                    checks.AppendLine($"{size},{option},{Instances()},true,{gaps},true");
                }
                Call(session,"SelectViewOption",9);Draw(true);Capture($"{size}-Land-Seam.png");
                Center(period-.15);Draw(true);Capture($"{size}-West-Before.png");Call(camera,"Pan",-.30*(double)Property(camera,"Scale")!,0d);Draw(true);Capture($"{size}-West-After.png");
                Center(.15);Draw(true);Capture($"{size}-East-Before.png");Call(camera,"Pan",.30*(double)Property(camera,"Scale")!,0d);Draw(true);Capture($"{size}-East-After.png");
                Resize(1280,720,1);Call(camera,"SetViewport",Property(Layout(),"Viewport")!);Center(0);
                SetScale(.01);Draw(false);var watch=Stopwatch.StartNew();Draw(false);watch.Stop();
                timings.AppendLine(FormattableString.Invariant($"{size},MinimumZoom,{Instances()},{watch.Elapsed.TotalMilliseconds:F3}"));Draw(true);Capture($"{size}-Minimum-Zoom.png");
                SetScale(500);Draw(false);watch.Restart();Draw(false);watch.Stop();
                timings.AppendLine(FormattableString.Invariant($"{size},MaximumZoom,{Instances()},{watch.Elapsed.TotalMilliseconds:F3}"));Draw(true);Capture($"{size}-Maximum-Zoom.png");
                SetScale(2);Center(0);Draw(false);watch.Restart();Draw(false);watch.Stop();
                timings.AppendLine(FormattableString.Invariant($"{size},NormalZoom,{Instances()},{watch.Elapsed.TotalMilliseconds:F3}"));
                var beforeResize=((double)Property(camera,"CenterX")!,(double)Property(camera,"CenterY")!,(double)Property(camera,"Scale")!);
                Resize(1920,1080,1.5);Call(camera,"SetViewport",Property(Layout(),"Viewport")!);Draw(true);Capture($"{size}-DPI-150.png");
                Require(beforeResize==((double)Property(camera,"CenterX")!,(double)Property(camera,"CenterY")!,(double)Property(camera,"Scale")!),"DPI framebuffer resize reset navigation.");
                Resize(1280,720,1);Call(camera,"SetViewport",Property(Layout(),"Viewport")!);SetScale(1);
                for(int warm=0;warm<20;warm++)Draw(false);
                int[] stableSizes=Sizes();
                for(int batch=0;batch<3;batch++)
                {
                    for(int frame=0;frame<200;frame++)
                    {
                        Call(camera,"Pan",period*(double)Property(camera,"Scale")!*1.618,0d);Draw(false);
                    }
                    long retained=GC.GetTotalMemory(true);using var process=Process.GetCurrentProcess();process.Refresh();
                    Require(stableSizes.SequenceEqual(Sizes())&&names.SequenceEqual(Handles()),"Turns grew/replaced GPU buffers.");
                    memory.AppendLine($"{size},{batch},200,{retained},{process.PrivateMemorySize64},true");
                }
                for(int stage=0;stage<publications.Length;stage++)Require(ReferenceEquals(publications[stage],context.GetLayerData((GenerationStage)stage)),"Navigation regenerated geography.");
                Require(geometryHash==GeometryHash(),"Navigation changed static mesh bytes.");
                Require(GL.GetError()==ErrorCode.NoError,"OpenGL error.");
                Console.WriteLine($"PASS GPU {size}: 12 views; whole-turn pixel equality; no seam gaps; all overlays; stable buffers/geometry/publications; 600 navigation frames.");
            }
            File.WriteAllText(Path.Combine(directory,"checks.csv"),checks.ToString());File.WriteAllText(Path.Combine(directory,"memory.csv"),memory.ToString());File.WriteAllText(Path.Combine(directory,"timings.csv"),timings.ToString());
            File.WriteAllText(Path.Combine(directory,"environment.txt"),$"Version={Game.GetCustomAttribute<AssemblyInformationalVersionAttribute>()!.InformationalVersion}\nGPU={GL.GetString(StringName.Renderer)}\nGL={GL.GetString(StringName.Version)}\nRuntime={System.Runtime.InteropServices.RuntimeInformation.FrameworkDescription}\nNativeInputVerified=false\nDPI=offscreen framebuffer simulation\nMemory=whole diagnostic host after forced GC, includes reflection/report/runtime caches; not physical GPU release\nTimings=one warm draw then one CPU wall-clock Draw+glFinish, includes read-only Synchronize; not statistical performance acceptance\n");
            File.WriteAllLines(Path.Combine(directory,"sha256.txt"),Directory.GetFiles(directory,"*.png").Order().Select(file=>$"{Convert.ToHexString(SHA256.HashData(File.ReadAllBytes(file)))}  {Path.GetFileName(file)}"));
        }
        finally{((IDisposable)map).Dispose();((IDisposable)renderer).Dispose();GL.BindFramebuffer(FramebufferTarget.Framebuffer,0);GL.DeleteTexture(texture);GL.DeleteFramebuffer(framebuffer);}
        object Layout()=>New("LaboratoryLayout",width,height,(double)Property(ui,"Scroll")!,dpi,Property(session,"SelectedView")?.ToString()=="Tectonics",Property(session,"SelectedView")?.ToString()=="Landmasses",Property(session,"Landmass") is not null);
        void Draw(bool uiVisible){Call(camera,"SetViewport",Property(Layout(),"Viewport")!);Call(map,"Synchronize",session);if(uiVisible)GL.ClearColor(.075f,.09f,.10f,1f);else GL.ClearColor(1f,0f,1f,1f);GL.Clear(ClearBufferMask.ColorBufferBit);Call(map,"Draw",renderer,camera,width,height,session);if(uiVisible)Type("LaboratoryPresentation").GetMethod("Draw",All)!.Invoke(null,[renderer,session,Layout(),width,height,ui]);GL.Finish();}
        void SetScale(double target){double x=width/2d+140,y=height/2d;for(int step=0;step<40;step++){double wheel=Math.Log(target/(double)Property(camera,"Scale")!)/Math.Log(1.2);if(Math.Abs(wheel)<1e-12)break;Call(camera,"Zoom",Math.Clamp(wheel,-10,10),x,y);}}
        void Center(double target){double center=(double)Property(camera,"CenterX")!,scale=(double)Property(camera,"Scale")!;Call(camera,"Pan",(center-target)*scale,0d);}
        int Instances(){object bounds=Type("GridVisualGeometry").GetMethod("Bounds",All)!.Invoke(null,[Property(session,"Grid")])!;double x=(double)Property(bounds,"X")!,w=(double)Property(bounds,"Width")!;return ((ValueTuple<int,int>)Call(camera,"VisibleCopies",x,x+w)!).Item2;}
        int[] Handles()=>new[]{"vertexBuffer","fillBuffer","boundaryBuffer","arrowBuffer","overlayBuffer","colorBuffer"}.Select(name=>Buffer(map,name)).ToArray();
        int[] Sizes()=>Handles().Select(Size).ToArray();
        int Size(int buffer){GL.BindBuffer(BufferTarget.ArrayBuffer,buffer);GL.GetBufferParameter(BufferTarget.ArrayBuffer,BufferParameterName.BufferSize,out int result);return result;}
        string GeometryHash(){using var hash=IncrementalHash.CreateHash(HashAlgorithmName.SHA256);foreach(string name in new[]{"vertexBuffer","fillBuffer"}){int buffer=Buffer(map,name);byte[] bytes=new byte[Size(buffer)];GL.BindBuffer(BufferTarget.ArrayBuffer,buffer);GL.GetBufferSubData(BufferTarget.ArrayBuffer,IntPtr.Zero,bytes.Length,bytes);hash.AppendData(bytes);}return Convert.ToHexString(hash.GetHashAndReset());}
        byte[] Pixels(){byte[] rgba=new byte[width*height*4];GL.ReadPixels(0,0,width,height,PixelFormat.Rgba,PixelType.UnsignedByte,rgba);return rgba;}
        int EmptyPixels(){object view=Property(camera,"Viewport")!;int left=(int)(double)Property(view,"X")!+2,right=(int)((double)Property(view,"X")!+(double)Property(view,"Width")!)-2;int y=height/2;byte[] pixels=Pixels();int count=0;for(int x=left;x<right;x++){int index=(y*width+x)*4;if(pixels[index]==255&&pixels[index+1]==0&&pixels[index+2]==255)count++;}return count;}
        void Resize(int w,int h,double scale){width=w;height=h;dpi=scale;GL.BindTexture(TextureTarget.Texture2D,texture);GL.TexImage2D(TextureTarget.Texture2D,0,PixelInternalFormat.Rgba8,w,h,0,PixelFormat.Rgba,PixelType.UnsignedByte,IntPtr.Zero);GL.BindFramebuffer(FramebufferTarget.Framebuffer,framebuffer);GL.FramebufferTexture2D(FramebufferTarget.Framebuffer,FramebufferAttachment.ColorAttachment0,TextureTarget.Texture2D,texture,0);Require(GL.CheckFramebufferStatus(FramebufferTarget.Framebuffer)==FramebufferErrorCode.FramebufferComplete,"FBO incomplete.");GL.ReadBuffer(ReadBufferMode.ColorAttachment0);}
        void Capture(string file)=>Png(Path.Combine(directory,file),width,height,Pixels());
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
