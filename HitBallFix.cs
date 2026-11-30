using HarmonyLib;
using Il2Cpp;
using MelonLoader;
using UnityEngine;
using GorillaLib;

[assembly: MelonInfo(typeof(HitBallFix.Core), "HitBallFix", "0.2.0", "you")]
[assembly: MelonAdditionalDependencies("GorillaLib")]

namespace HitBallFix
{
    public class Core : MelonMod
    {
        public static bool On = true;
        public static bool LastResult = true;
        public static float NextLog;
        ModPage _page;

        public override void OnInitializeMelon()
        {
            MelonLogger.Msg("HitBallFix v0.2 loaded");
        }

        public override void OnUpdate()
        {
            if (_page != null || GorillaLib.Menu.Page.Root == null) return;
            _page = ModPage.Create("Hit Ball Fix", Color.green);
            _page.Toggle("Force Hit Ball", true, v => On = v, null);
            MelonLogger.Msg("HitBallFix menu page created");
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

    // Logs whenever the game checks for a ball hit (at most every 2 seconds)
    [HarmonyPatch(typeof(Match3V3PlayerControl), nameof(Match3V3PlayerControl.CheckIfHitTheBall))]
    static class CheckHitPatch
    {
        static void Prefix(Match3V3PlayerControl __instance)
        {
            if (!__instance.isLocalPlayer || Time.time < Core.NextLog) return;
            Core.NextLog = Time.time + 2f;
            MelonLogger.Msg($"CheckIfHitTheBall called, team = {__instance.team}");
        }
    }

    // Logs when your hit is sent to the server
    [HarmonyPatch(typeof(Match3V3PlayerControl), nameof(Match3V3PlayerControl.CmdClientHitBall))]
    static class SendHitPatch
    {
        static void Prefix(Match3V3PlayerControl __instance)
        {
            MelonLogger.Msg("CmdClientHitBall SENT to server");
        }
    }
}
