#if SUBNAUTICA
using System.Reflection.Emit;
using JetBrains.Annotations;

namespace ECCLibrary.Patches;

[HarmonyPatch(typeof(Locomotion), nameof(Locomotion.ManagedFixedUpdate))]
file static class AllowTurningInPlacePatch
{
    [UsedImplicitly]
    private static IEnumerable<CodeInstruction> Transpiler(IEnumerable<CodeInstruction> instructions)
    {
        LocalBuilder builder = null;
        return new CodeMatcher(instructions)
            .MatchEndForward([
                new(instr =>
                    instr.Calls(AccessTools.PropertyGetter(typeof(Rigidbody), nameof(Rigidbody.velocity)))),
                new(instr =>
                {
                    if (!instr.IsStloc()) return false;
                    builder = (LocalBuilder)instr.operand;
                    return true;
                }),
                new(instr => instr.Is(OpCodes.Ldloca_S, builder)),
                new(instr => instr.Calls(
                    AccessTools.PropertyGetter(typeof(Vector3), nameof(Vector3.sqrMagnitude)))),
                new(OpCodes.Ldc_R4, 0.01f),
                new(OpCodes.Cgt),
            ])
            .Repeat(matcher => matcher
                .Advance(1)
                .InsertAndAdvance(new(OpCodes.Ldarg_0), CodeInstruction.CallClosure((bool b, Locomotion instance) =>
                {
                    if (!ECCPlugin.Config.EnableCreatureRotationFix) return b;
                    
                    if (instance.onSurfaceTracker != null && instance.onSurfaceTracker.onSurface &&
                        instance.canWalkOnSurface)
                    {
                        return b;
                    }

                    return true;
                })),
                s => ECCPlugin.Logger.LogWarning("Did not find any matches for the turning in place transpiler " + s))
            .InstructionEnumeration();
    }
}
#endif