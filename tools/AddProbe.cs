// Writes a COPY of Assembly-CSharp with a call to DescProbe.Tick() at the start of the game's InputManager.Update.
// Usage: AddProbe.exe <input Assembly-CSharp.dll> <DescProbe.dll> <output dll>
using System;
using System.IO;
using System.Linq;
using Mono.Cecil;
using Mono.Cecil.Cil;

static class AddProbe
{
    static void Main(string[] a)
    {
        var resolver = new DefaultAssemblyResolver();
        resolver.AddSearchDirectory(Path.GetDirectoryName(Path.GetFullPath(a[0])));
        var asm = AssemblyDefinition.ReadAssembly(a[0], new ReaderParameters { AssemblyResolver = resolver });
        var probe = AssemblyDefinition.ReadAssembly(a[1]);
        var tick = probe.MainModule.Types.First(t => t.Name == "DescProbe").Methods.First(m => m.Name == "Tick");

        var type = asm.MainModule.Types.First(t => t.FullName == "InputManager");
        var update = type.Methods.First(m => m.Name == "Update" && !m.HasParameters);
        var il = update.Body.GetILProcessor();
        il.InsertBefore(update.Body.Instructions[0], il.Create(OpCodes.Call, asm.MainModule.Import(tick)));
        asm.Write(a[2]);

        var check = AssemblyDefinition.ReadAssembly(a[2], new ReaderParameters { AssemblyResolver = resolver });
        var u = check.MainModule.Types.First(t => t.FullName == "InputManager").Methods.First(m => m.Name == "Update" && !m.HasParameters);
        Console.WriteLine("Output OK: " + a[2] + "  first IL: " + u.Body.Instructions[0]);
        Console.WriteLine("Types in/out: " + asm.MainModule.Types.Count + "/" + check.MainModule.Types.Count);
    }
}
