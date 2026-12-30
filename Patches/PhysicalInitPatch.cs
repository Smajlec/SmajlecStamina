using System.Reflection;
using SPTushonka.Reflection.Patching;

namespace SmajlecStamina.Patches;

internal class PhysicalInitPatch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return typeof(Physical).GetMethod(nameof(Physical.Init), BindingFlags.Instance | BindingFlags.Public);
    }

    [PatchPostfix]
    private static void PatchPostfix(ref Physical __instance)
    {
        __instance.Consumptions[Physical.EConsumptionType.Sprint].Requires = Physical.EConsumptionTarget.None;
        __instance.Consumptions[Physical.EConsumptionType.Sprint].Downtime = Plugin.SprintDowntime.Value;

        if (!Plugin.JumpRequireStamina.Value)
        {
            __instance.Consumptions[Physical.EConsumptionType.Jump].StartThreshold = 0f;
        }

        if (!Plugin.VaultRequireStamina.Value)
        {
            __instance.Consumptions[Physical.EConsumptionType.VaultLegs].StartThreshold = 0f;
            __instance.Consumptions[Physical.EConsumptionType.ClimbLegs].StartThreshold = 0f;
            __instance.Consumptions[Physical.EConsumptionType.VaultHands].StartThreshold = 0f;
            __instance.Consumptions[Physical.EConsumptionType.ClimbHands].StartThreshold = 0f;
        }
    }
}