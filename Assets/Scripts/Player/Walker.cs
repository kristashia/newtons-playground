using System.Collections.Generic;
using NewtonsPlayground.Core;
using NewtonsPlayground.UI;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;

namespace NewtonsPlayground.Player
{
    /// <summary>
    /// Walks the player around the park and handles pressing things.
    /// Desktop: WASD/arrows + click. Handheld: joystick + tap. Cardboard: gaze + tap. Tapping the ground walks there.
    /// </summary>
    public sealed class Walker : MonoBehaviour
    {
        const float Speed = 4.5f;
        public static Walker Instance { get; private set; }
        public PlayerRig Rig { get; private set; }
        public float Limit = 50f;

        Vector3? goal;
        Interactable hovered;
        Vector2 touchStart;
        float touchTime;
        bool touchTracking;
        GameObject marker;

        public void Init(PlayerRig rig)
        {
            Instance = this;
            Rig = rig;
            marker = Fx.Disc(null, Pal.Yellow * 1.5f, 1.3f, 1, 0.22f);
            marker.SetActive(false);
        }

        public void Teleport(Vector3 pos, float yaw, float pitch = 8f)
        {
            transform.position = new Vector3(pos.x, 0, pos.z);
            goal = null;
            marker.SetActive(false);
            Rig.SetLook(yaw, pitch);
        }

        public void WalkTo(Vector3 p)
        {
            goal = new Vector3(p.x, 0, p.z);
            marker.SetActive(true);
            marker.transform.position = goal.Value + Vector3.up * 0.05f;
        }

        void Update()
        {
            var head = Rig.Head.transform;
            Vector2 s = GameInput.Mode == ControlMode.Cardboard ? Vector2.zero : GameInput.Steer.ReadValue<Vector2>();
            if (s.sqrMagnitude > 0.02f)
            {
                goal = null;
                marker.SetActive(false);
                Rig.AddYaw(s.x * 100f * Time.deltaTime);
                var fwd = Vector3.ProjectOnPlane(head.forward, Vector3.up).normalized;
                transform.position += fwd * (s.y * Speed * Time.deltaTime);
            }
            else if (goal.HasValue)
            {
                var d = goal.Value - transform.position;
                d.y = 0;
                if (d.magnitude < 0.15f) { goal = null; marker.SetActive(false); }
                else transform.position += d.normalized * Mathf.Min(d.magnitude, Speed * Time.deltaTime);
            }
            var p = transform.position;
            p.y = 0;
            if (p.magnitude > Limit) p = p.normalized * Limit;
            transform.position = p;
            if (marker.activeSelf) marker.transform.localScale = Vector3.one * (1.3f + Mathf.Sin(Time.time * 6f) * 0.15f);
            Interact(head);
        }

        void Interact(Transform head)
        {
            var cam = Rig.Head;
            var center = new Ray(head.position, head.forward);
            Ray hoverRay = center;
            Ray? press = null;
            var mouse = Mouse.current;

            if (GameInput.Mode == ControlMode.Desktop)
            {
                if (mouse != null) hoverRay = cam.ScreenPointToRay(mouse.position.ReadValue());
                if (GameInput.ActionPressed) press = hoverRay;
            }
            else if (GameInput.Mode == ControlMode.Handheld)
            {
                var ts = Touchscreen.current;
                if (ts != null)
                {
                    var t = ts.primaryTouch;
                    if (t.press.wasPressedThisFrame)
                    {
                        touchStart = t.position.ReadValue();
                        touchTime = Time.time;
                        touchTracking = !OverUI(touchStart);
                    }
                    if (t.press.wasReleasedThisFrame && touchTracking)
                    {
                        var end = t.position.ReadValue();
                        if ((end - touchStart).magnitude < 30f && Time.time - touchTime < 0.6f) press = cam.ScreenPointToRay(end);
                        touchTracking = false;
                    }
                }
                if (GameInput.Action.WasPressedThisFrame()) press = center;
            }
            else if (GameInput.ActionPressed) press = center;

            var h = Physics.Raycast(hoverRay, out var hh, 45f) ? hh.collider.GetComponentInParent<Interactable>() : null;
            if (h != hovered)
            {
                if (hovered) hovered.SetHover(false);
                hovered = h;
                if (h) h.SetHover(true);
            }

            if (!press.HasValue || (Hud.Instance && Hud.Instance.BookOpen)) return;
            if (!Physics.Raycast(press.Value, out var hit, 70f)) return;
            var it = hit.collider.GetComponentInParent<Interactable>();
            if (it) it.Press();
            else if (hit.normal.y > 0.6f) WalkTo(hit.point);
        }

        static readonly List<RaycastResult> hits = new();

        static bool OverUI(Vector2 screenPos)
        {
            if (EventSystem.current == null) return false;
            hits.Clear();
            EventSystem.current.RaycastAll(new PointerEventData(EventSystem.current) { position = screenPos }, hits);
            return hits.Count > 0;
        }
    }
}
