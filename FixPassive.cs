// Fix for Descenders: on Bluetooth, Xbox pads appear twice, as XInput and as an unknown Unity joystick.
// When the unknown one becomes InControl's ActiveDevice, the game stops seeing the pad's input.
// This sets Passive = true at the end of UnityInputDevice(int, string), the constructor used only for
// joysticks with no profile, so such a device can never become ActiveDevice.
// Usage: FixPassive.exe <input dll> <output dll> <game Managed dir>
// Exit codes: 0 patched, 2 already patched, 1 error.
using System;
using System.Linq;
using Mono.Cecil;
using Mono.Cecil.Cil;

static class FixPassive
{
    static int Main(string[] a)
    {
        try
        {
            var resolver = new DefaultAssemblyResolver();
            resolver.AddSearchDirectory(a[2]);
            var asm = AssemblyDefinition.ReadAssembly(a[0], new ReaderParameters { AssemblyResolver = resolver });

            var unityDevice = asm.MainModule.Types.First(t => t.FullName == "InControl.UnityInputDevice");
            var ctor = unityDevice.Methods.Single(m => m.IsConstructor && !m.IsStatic && m.Parameters.Count == 2
                && m.Parameters[0].ParameterType.FullName == "System.Int32"
                && m.Parameters[1].ParameterType.FullName == "System.String");
            var passive = asm.MainModule.Types.First(t => t.FullName == "InControl.InputDevice").Fields.Single(f => f.Name == "Passive");

            if (ctor.Body.Instructions.Any(i => i.OpCode == OpCodes.Stfld && ((FieldReference)i.Operand).Name == "Passive"))
            {
                Console.WriteLine("Already patched.");
                return 2;
            }

            var il = ctor.Body.GetILProcessor();
            foreach (var ret in ctor.Body.Instructions.Where(i => i.OpCode == OpCodes.Ret).ToList())
            {
                // Keep branches to the ret valid: turn it into the first new instruction and re-append ret.
                ret.OpCode = OpCodes.Ldarg_0;
                ret.Operand = null;
                var one = il.Create(OpCodes.Ldc_I4_1);
                var store = il.Create(OpCodes.Stfld, passive);
                var newRet = il.Create(OpCodes.Ret);
                il.InsertAfter(ret, one);
                il.InsertAfter(one, store);
                il.InsertAfter(store, newRet);
            }

            asm.Write(a[1]);
            Console.WriteLine("Patched.");
            return 0;
        }
        catch (Exception e)
        {
            Console.WriteLine("Error: " + e.Message);
            return 1;
        }
    }
}
