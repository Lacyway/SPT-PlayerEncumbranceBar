using System.Reflection;
using EFT.HealthSystem;
using EFT.UI.Health;
using HarmonyLib;
using SPTushonka.Reflection.Patching;

namespace PlayerEncumbranceBar.Patches;

internal class HealthParametersShowPatch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return AccessTools.Method(typeof(HealthParametersPanel),
            nameof(HealthParametersPanel.Show));
    }

    [PatchPostfix]
    public static void PatchPostfix(HealthParametersPanel __instance)
    {
        if (__instance._health is PlayerHealthController or OfflineHealthController)
        {
            Plugin.Instance.OnHealthParametersPanelShow(__instance);
        }
    }
}
