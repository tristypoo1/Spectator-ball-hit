using Il2Cpp;
using MelonLoader;
using UnityEngine;
using GorillaLib;

[assembly: MelonInfo(typeof(SizeMod.Core), "SizeMod", "0.1.0", "you")]

namespace SizeMod
{
    public class Core : MelonMod
    {
        ModPage _page;
        float _factor = 1f;     // 1.0 = your normal size
        float _base;            // your real height, read from the game
        float _lastSent = -1f;
        float _next;
        Match3V3PlayerControl _me;

        public override void OnInitializeMelon()
        {
            MelonLogger.Msg("SizeMod loaded");
        }

        public override void OnUpdate()
        {
            // Make the menu page once the GorillaLib menu is ready
            if (_page == null && GorillaLib.Menu.Page.Root != null)
            {
                _page = ModPage.Create("Size", Color.cyan);
                _page.Slider("Size", 1f, 0.1f, 0.5f, 2f, v => { _factor = v; _lastSent = -1f; }, null);
                MelonLogger.Msg("SizeMod menu page created");
            }

            // Check twice a second, not every frame (no lag)
            if (Time.unscaledTime < _next) return;
            _next = Time.unscaledTime + 0.5f;

            if (_me == null)
            {
                _next = Time.unscaledTime + 2f;   // look for your player less often
                foreach (var p in Object.FindObjectsOfType<Match3V3PlayerControl>())
                {
                    if (p.isLocalPlayer)
                    {
                        _me = p;
                        _base = p.height;
                        _lastSent = -1f;
                        MelonLogger.Msg("SizeMod found you, base height = " + _base);
                        break;
                    }
                }
                if (_me == null) return;
            }

            float target = _base * _factor;
            if (Mathf.Abs(target - _lastSent) < 0.001f) return;

            _me.height = target;
            _me.CmdHeightUpload(target);        // tells the server so others see it
            _lastSent = target;
            MelonLogger.Msg("SizeMod set height = " + target);
        }
    }
}
