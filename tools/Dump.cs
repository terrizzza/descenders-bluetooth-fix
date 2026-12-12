// Read-only IL inspector built on the game's own Mono.Cecil.
// Usage: Dump.exe <assembly> type <typeRegex>      -> IL of every method on matching types
//        Dump.exe <assembly> xref <memberRegex>    -> methods whose IL references a matching member
//        Dump.exe <assembly> list <typeRegex>      -> type names, base type, field and method signatures
using System;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using Mono.Cecil;
using Mono.Cecil.Cil;

static class Dump
{
    static void Main(string[] a)
    {
        var resolver = new DefaultAssemblyResolver();
        resolver.AddSearchDirectory(Path.GetDirectoryName(Path.GetFullPath(a[0])));
        var asm = AssemblyDefinition.ReadAssembly(a[0], new ReaderParameters { AssemblyResolver = resolver });
        var rx = new Regex(a[2]);
        var types = asm.MainModule.Types.SelectMany(All).ToList();

        if (a[1] == "list")
        {
            foreach (var t in types.Where(t => rx.IsMatch(t.FullName)))
            {
                Console.WriteLine("TYPE " + t.FullName + " : " + (t.BaseType == null ? "-" : t.BaseType.FullName));
                foreach (var f in t.Fields) Console.WriteLine("  F " + (f.IsStatic ? "static " : "") + f.FieldType.Name + " " + f.Name);
                foreach (var m in t.Methods) Console.WriteLine("  M " + m.ReturnType.Name + " " + m.Name + "(" + string.Join(", ", m.Parameters.Select(p => p.ParameterType.Name).ToArray()) + ")");
            }
        }
        else if (a[1] == "type")
        {
            foreach (var t in types.Where(t => rx.IsMatch(t.FullName)))
            {
                Console.WriteLine("=== " + t.FullName + " : " + (t.BaseType == null ? "-" : t.BaseType.FullName));
                foreach (var f in t.Fields) Console.WriteLine("  F " + (f.IsStatic ? "static " : "") + f.FieldType.Name + " " + f.Name);
                foreach (var m in t.Methods.Where(m => m.HasBody))
                {
                    Console.WriteLine("--- " + m.FullName);
                    foreach (var i in m.Body.Instructions) Console.WriteLine("  " + Show(i));
                }
            }
        }
        else if (a[1] == "xref")
        {
            foreach (var t in types)
                foreach (var m in t.Methods.Where(m => m.HasBody))
                    foreach (var i in m.Body.Instructions)
                    {
                        var r = i.Operand as MemberReference;
                        if (r != null && rx.IsMatch(r.FullName))
                            Console.WriteLine(m.FullName + "  ->  " + i.OpCode + " " + r.FullName);
                    }
        }
    }

    static string Show(Instruction i)
    {
        var target = i.Operand as Instruction;
        if (target != null) return "IL_" + i.Offset.ToString("x4") + " " + i.OpCode + " IL_" + target.Offset.ToString("x4");
        return "IL_" + i.Offset.ToString("x4") + " " + i.OpCode + " " + i.Operand;
    }

    static System.Collections.Generic.IEnumerable<TypeDefinition> All(TypeDefinition t)
    {
        yield return t;
        foreach (var n in t.NestedTypes)
            foreach (var x in All(n)) yield return x;
    }
}
