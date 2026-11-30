using HarmonyLib;
using Il2Cpp;
using MelonLoader;
using UnityEngine;
using GorillaLib;

[assembly: MelonInfo(typeof(HitBallFix.Core), "HitBallFix", "0.1.0", "you")]
[assembly: MelonAdditionalDependencies("GorillaLib")]

namespace HitBallFix
{
    public class Core : MelonMod
    {
        public static bool On = true;
        public static bool LastResult = true;
        ModPage _page;

        public override void OnUpdate()
        {
            if (_page != null || GorillaLib.Menu.Page.Root == null) return;
            _page = ModPage.Create("Hit Ball Fix", Color.green);
            _page.Toggle("Force Hit Ball", true, v => On = v, null);
        }
    }

    [HarmonyPatch(typeof(Match3V3PlayerControl), nameof(Match3V3PlayerControl.canHitSoccer))]
    static class CanHitSoccerPatch
    {
        static void Postfix(Match3V3PlayerControl __instance, ref bool __result)
        {
            if (!__instance.isLocalPlayer) return;

            if (__result != Core.LastResult)
            {
                Core.LastResult = __result;
                MelonLogger.Msg($"canHitSoccer (game said) = {__result}, team = {__instance.team}");
            }

            if (Core.On && !__result) __result = true;
        }
    }
}
