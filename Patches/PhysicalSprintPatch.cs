using System.Reflection;
using SPTushonka.Reflection.Patching;

namespace SmajlecStamina.Patches;

internal class PhysicalSprintPatch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return typeof(Physical).GetMethod(nameof(Physical.Sprint), BindingFlags.Public | BindingFlags.Instance);
    }

    // Override the method, CanSprint might be inlined and the result cannot be patched (or I don't know how to do it)
    [PatchPrefix]
    private static bool PatchPrefix(ref Physical __instance, bool target)
    {
        __instance.Consumptions[Physical.EConsumptionType.Sprint].SetActive(__instance, target);
        
        if (!target) return false;
        
        __instance.Stamina.Consume(__instance._sprintSpam);
        
        return false;
    }
}