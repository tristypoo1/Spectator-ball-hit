using HarmonyLib;
using Il2Cpp;
using MelonLoader;
using UnityEngine;

[assembly: MelonInfo(typeof(HitBallFix.Core), "HitBallFix", "0.3.0", "you")]

namespace HitBallFix
{
    public class Core : MelonMod
    {
        public static bool LastResult = true;

        public override void OnInitializeMelon()
        {
            MelonLogger.Msg("HitBallFix v0.3 loaded");
        }
    }

    // Forces "can hit ball" to true for your own player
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

            if (!__result) __result = true;
        }
    }

    [HarmonyPatch(typeof(Match3V3PlayerControl), nameof(Match3V3PlayerControl.CmdClientHitBall))]
    static class SendHitPatch
    {
        static void Prefix()
        {
            MelonLogger.Msg("CmdClientHitBall SENT to server");
        }
    }
}
