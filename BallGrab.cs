using Il2Cpp;
using MelonLoader;
using UnityEngine;
using GorillaLib;

[assembly: MelonInfo(typeof(BallGrab.Core), "BallGrab", "0.4.0", "you")]

namespace BallGrab
{
    public class Core : MelonMod
    {
        const float GrabRange = 1.0f;       // metres from your hand to the ball

        PenaltyBallControl _ball;
        float _next;
        bool _holding;
        bool _rightHeld;
        Vector3 _lastR, _lastL, _velR, _velL;

        public override void OnInitializeMelon()
        {
            MelonLogger.Msg("BallGrab loaded (penalty mode)");
        }

        static void Track(Transform hand, ref Vector3 last, ref Vector3 vel, float dt)
        {
            if (hand == null) return;
            Vector3 p = hand.position;
            vel = Vector3.Lerp(vel, (p - last) / dt, 0.5f);
            last = p;
        }

        static bool Gripping(ControllerHandle c)
        {
            return c != null && c.IsValid && c.GripPressed;
        }

        public override void OnLateUpdate()
        {
            // Look for the penalty ball only every 2 seconds
            if (_ball == null)
            {
                _holding = false;
                if (Time.unscaledTime < _next) return;
                _next = Time.unscaledTime + 2f;
                _ball = UnityEngine.Object.FindObjectOfType<PenaltyBallControl>();
                if (_ball == null) return;
                MelonLogger.Msg("BallGrab: found penalty ball");
            }

            float dt = Mathf.Max(Time.deltaTime, 0.0001f);
            Transform rh = Player.RightHand;
            Transform lh = Player.LeftHand;
            Track(rh, ref _lastR, ref _velR, dt);
            Track(lh, ref _lastL, ref _velL, dt);

            bool gripR = Gripping(Controllers.Right);
            bool gripL = Gripping(Controllers.Left);
            var rb = _ball.m_rigidbody;

            if (!_holding)
            {
                Vector3 bp = _ball.transform.position;
                float r2 = GrabRange * GrabRange;
                bool useRight = gripR && rh != null && (bp - rh.position).sqrMagnitude < r2;
                bool useLeft = !useRight && gripL && lh != null && (bp - lh.position).sqrMagnitude < r2;
                if (useRight || useLeft)
                {
                    _holding = true;
                    _rightHeld = useRight;
                    if (rb != null) { rb.velocity = Vector3.zero; rb.isKinematic = true; }
                    MelonLogger.Msg("BallGrab: grabbed with " + (useRight ? "right" : "left") + " hand");
                }
                return;
            }

            Transform h = _rightHeld ? rh : lh;
            bool grip = _rightHeld ? gripR : gripL;

            if (h != null && grip)
            {
                _ball.transform.position = h.position;
            }
            else
            {
                _holding = false;
                Vector3 vel = _rightHeld ? _velR : _velL;
                if (rb != null) { rb.isKinematic = false; rb.velocity = vel; }
                MelonLogger.Msg("BallGrab: thrown, speed = " + vel.magnitude);
            }
        }
    }
}
