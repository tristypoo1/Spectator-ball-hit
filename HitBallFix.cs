// HitBallFix - UNTESTED (written without a compiler).
// If the game wrongly treats you as a spectator, canHitSoccer() returns false for your player.
// This forces it to true for YOUR player only, and logs what the game thought (useful for the owner).
// Adds a "Hit Ball Fix" toggle in the GorillaLib menu.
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
        public static bool LastResult = true;     // used to log only when the answer changes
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
            if (!__instance.isLocalPlayer) return;           // only ever touches your own player

            if (__result != Core.LastResult)                 // log only when the game's answer changes
            {
                Core.LastResult = __result;
                MelonLogger.Msg($"canHitSoccer (game said) = {__result}, team = {__instance.team}");
            }

            if (Core.On && !__result) __result = true;
        }
    }
}
