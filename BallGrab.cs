using Il2Cpp;
using MelonLoader;
using UnityEngine;
using GorillaLib;

[assembly: MelonInfo(typeof(BallGrab.Core), "BallGrab", "0.3.0", "you")]

namespace BallGrab
{
    public class Core : MelonMod
    {
        Match3V3SoccerBall _ball;
        Match3V3PlayerControl _me;
        float _next;
        float _diagNext;
        string _lastDiag = "";
        bool _holding;
        Vector3 _lastHand;
        Vector3 _handVel;

        public override void OnInitializeMelon()
        {
            MelonLogger.Msg("BallGrab loaded");
        }

        public override void OnLateUpdate()
        {
            // Find the ball and your player only every 2 seconds
            if ((_ball == null || _me == null) && Time.unscaledTime >= _next)
            {
                _next = Time.unscaledTime + 2f;
                if (_ball == null) _ball = UnityEngine.Object.FindObjectOfType<Match3V3SoccerBall>();
                if (_me == null)
                {
                    foreach (var p in UnityEngine.Object.FindObjectsOfType<Match3V3PlayerControl>())
                    {
                        if (p.isLocalPlayer) { _me = p; break; }
                    }
                }
            }

            // Diagnostics for the owner: logs one line each time something changes
            if (_ball != null && _me != null && Time.unscaledTime >= _diagNext)
            {
                _diagNext = Time.unscaledTime + 1f;
                string diag = "team=" + _me.team
                    + " goalkeeperSetting=" + GlobalConfig.s_isGoalkeeperOn
                    + " ballHeldByGoalkeeper=" + _ball.holdByGoalKeeper
                    + " lastTouchTeam=" + _ball.NetworklastTouchTeam;
                if (diag != _lastDiag)
                {
                    _lastDiag = diag;
                    MelonLogger.Msg("BallGrab diag: " + diag);
                }
            }

            var ctrl = Controllers.Right;
            var hand = Player.RightHand;
            if (ctrl == null || !ctrl.IsValid || hand == null) return;
            if (_ball == null || _me == null) return;

            Vector3 handPos = hand.position;
            float dt = Mathf.Max(Time.deltaTime, 0.0001f);
            _handVel = Vector3.Lerp(_handVel, (handPos - _lastHand) / dt, 0.5f);
            _lastHand = handPos;

            bool grip = ctrl.GripPressed;

            if (grip && !_holding)
            {
                if ((_ball.transform.position - handPos).sqrMagnitude < 1.2f * 1.2f)
                {
                    _holding = true;
                    var rb = _ball.m_rigidbody;
                    if (rb != null) rb.isKinematic = true;
                    MelonLogger.Msg("BallGrab: grabbed");
                }
            }

            if (_holding)
            {
                if (grip)
                {
                    _ball.transform.position = handPos;
                }
                else
                {
                    _holding = false;
                    var rb = _ball.m_rigidbody;
                    if (rb != null) { rb.isKinematic = false; rb.velocity = _handVel; }
                    _ball.ClientHitBall(_ball.transform.position, handPos, _handVel, _me, true);
                    MelonLogger.Msg("BallGrab: thrown, speed = " + _handVel.magnitude);
                }
            }
        }
    }
}
