using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using NewtonsPlayground.Player;
using NewtonsPlayground.UI;
using UnityEngine;
using UnityEngine.UI;

namespace NewtonsPlayground.Core
{
    public static class Pal
    {
        public static Color H(string hex) => ColorUtility.TryParseHtmlString(hex, out var c) ? c : Color.magenta;
        public static readonly Color Yellow = H("#FFD23F"), Coral = H("#FF6B6B"), Mint = H("#3DDC97"), Sky = H("#4CC9F0"),
            Purple = H("#9B5DE5"), Pink = H("#F15BB5"), Navy = H("#2B2D42"), Orange = H("#FF9F1C"), Cream = H("#FFF6E5"), White = Color.white;
    }

    public static class View
    {
        public static Transform Head => PlayerRig.Instance && PlayerRig.Instance.Head ? PlayerRig.Instance.Head.transform : (Camera.main ? Camera.main.transform : null);
    }

    /// <summary>Anything the player can click, tap or gaze-tap.</summary>
    public abstract class Interactable : MonoBehaviour
    {
        public virtual void SetHover(bool on) { }
        public abstract void Press();
    }

    public sealed class ClickTarget : Interactable
    {
        public Action OnPress;
        public override void Press() => OnPress?.Invoke();
    }

    /// <summary>A big chunky arcade button on a pedestal.</summary>
    public sealed class Button3D : Interactable
    {
        public Action OnPress;
        Transform cap; Material capMat; Color color; float push; bool hover; Label3D label;

        public static Button3D Create(Transform parent, Vector3 localPos, string text, Color color, float size = 0.5f, Action onPress = null)
        {
            var go = new GameObject("Button " + text);
            go.transform.SetParent(parent, false);
            go.transform.localPosition = localPos;
            var b = go.AddComponent<Button3D>();
            b.color = color; b.OnPress = onPress;
            Mat.Prim(PrimitiveType.Cylinder, go.transform, new Vector3(0, 0.3f, 0), new Vector3(size * 0.7f, 0.3f, size * 0.7f), Mat.Lit(Pal.Navy, 0.4f));
            Mat.Prim(PrimitiveType.Cylinder, go.transform, new Vector3(0, 0.62f, 0), new Vector3(size * 1.15f, 0.05f, size * 1.15f), Mat.Lit(Pal.Cream, 0.5f));
            b.capMat = new Material(Mat.Lit(color, 0.8f));
            b.cap = Mat.Prim(PrimitiveType.Sphere, go.transform, new Vector3(0, 0.68f, 0), new Vector3(size, size * 0.5f, size), b.capMat).transform;
            var col = go.AddComponent<BoxCollider>();
            col.center = new Vector3(0, 0.45f, 0); col.size = new Vector3(size * 1.5f, 1.1f, size * 1.5f);
            b.label = Label3D.Create(go.transform, text, new Vector3(0, 1.0f + size * 0.15f, 0), 0.17f, color, Color.white);
            return b;
        }

        public void SetText(string t) => label.Set(t);
        public override void SetHover(bool on) => hover = on;

        public override void Press()
        {
            push = 1f;
            SoundFx.Play(SoundFx.Click, 0.8f, UnityEngine.Random.Range(0.95f, 1.1f));
            OnPress?.Invoke();
        }

        void Update()
        {
            push = Mathf.MoveTowards(push, 0, Time.deltaTime * 4f);
            cap.localPosition = new Vector3(0, 0.68f - push * 0.07f, 0);
            float glow = (hover ? 0.4f : 0.1f) + push * 0.7f + (Mathf.Sin(Time.time * 3f) * 0.5f + 0.5f) * 0.1f;
            capMat.SetColor("_EmissionColor", color * glow);
            transform.localScale = Vector3.Lerp(transform.localScale, Vector3.one * (hover ? 1.07f : 1f), Time.deltaTime * 10f);
        }
    }

    /// <summary>World-space text sign; optionally always faces the player.</summary>
    public sealed class Label3D : MonoBehaviour
    {
        static readonly Regex Tags = new Regex("<.*?>");
        Text text; RectTransform rt; int fontPx; float fixedWidth; string current;
        public bool Billboard;

        public static Label3D Create(Transform parent, string s, Vector3 localPos, float lineHeight, Color bg, Color fg,
            bool billboard = true, int fontPx = 48, float fixedWidthPx = 0)
        {
            var go = new GameObject("Label", typeof(RectTransform));
            var l = go.AddComponent<Label3D>();
            l.rt = (RectTransform)go.transform;
            l.rt.SetParent(parent, false);
            l.rt.localPosition = localPos;
            go.AddComponent<Canvas>().renderMode = RenderMode.WorldSpace;
            Vector3 ps = parent ? parent.lossyScale : Vector3.one;
            l.rt.localScale = new Vector3(1f / ps.x, 1f / ps.y, 1f / ps.z) * (lineHeight / (fontPx * 1.5f));
            l.fontPx = fontPx; l.fixedWidth = fixedWidthPx; l.Billboard = billboard;
            if (bg.a > 0)
            {
                var img = WorldUI.Panel("Bg", go.transform, Vector2.zero, Vector2.zero, Vector2.zero, Vector2.zero, bg, 1.2f);
                WorldUI.Stretch(img.rectTransform);
            }
            l.text = WorldUI.Text(l.rt, fontPx, TextAnchor.MiddleCenter, Vector2.zero, Vector2.one, FontStyle.Bold);
            l.text.color = fg;
            if (bg.a <= 0 && fg.grayscale < 0.5f) l.text.GetComponent<Shadow>().enabled = false;
            l.Set(s);
            return l;
        }

        public void Set(string s)
        {
            if (s == current) return;
            current = s;
            text.text = s;
            var lines = s.Split('\n');
            int longest = 0;
            foreach (var line in lines) longest = Mathf.Max(longest, Tags.Replace(line, "").Length);
            float w = fixedWidth > 0 ? fixedWidth : longest * fontPx * 0.68f + 100;
            text.horizontalOverflow = fixedWidth > 0 ? HorizontalWrapMode.Wrap : HorizontalWrapMode.Overflow;
            rt.sizeDelta = new Vector2(w, lines.Length * fontPx * 1.25f + fontPx * 0.7f);
        }

        void LateUpdate()
        {
            if (!Billboard) return;
            var head = View.Head;
            if (!head) return;
            var d = transform.position - head.position;
            d.y *= 0.4f;
            if (d.sqrMagnitude > 0.001f) transform.rotation = Quaternion.LookRotation(d);
        }
    }

    /// <summary>A glowing force arrow with an optional label.</summary>
    public sealed class Arrow : MonoBehaviour
    {
        Transform shaft, head; Label3D label;

        public static Arrow Create(Transform parent, Color c, string text = null)
        {
            var go = new GameObject("Arrow");
            go.transform.SetParent(parent, false);
            var a = go.AddComponent<Arrow>();
            var mat = Mat.Glow(c, 0.9f);
            mat.SetFloat("_Cull", 0);
            a.shaft = Mat.Prim(PrimitiveType.Cylinder, go.transform, Vector3.zero, Vector3.one, mat).transform;
            a.head = Mat.MeshObject("Head", go.transform, Shapes.Cone, mat).transform;
            if (text != null) a.label = Label3D.Create(go.transform, text, Vector3.zero, 0.16f, c, Color.white);
            go.SetActive(false);
            return a;
        }

        public void Show(Vector3 from, Vector3 dir, float length, float thickness = 0.09f)
        {
            if (length < 0.05f || dir.sqrMagnitude < 1e-6f) { Hide(); return; }
            gameObject.SetActive(true);
            transform.SetPositionAndRotation(from, Quaternion.LookRotation(dir.normalized));
            float headLen = Mathf.Min(thickness * 3.5f, length * 0.5f), sl = length - headLen;
            shaft.localRotation = Quaternion.Euler(90, 0, 0);
            shaft.localPosition = new Vector3(0, 0, sl / 2f);
            shaft.localScale = new Vector3(thickness, sl / 2f, thickness);
            head.localPosition = new Vector3(0, 0, sl);
            head.localScale = new Vector3(thickness * 2.8f, thickness * 2.8f, headLen);
            if (label) label.transform.localPosition = new Vector3(0, thickness * 2f + 0.25f, length / 2f);
        }

        public void Hide() { if (gameObject.activeSelf) gameObject.SetActive(false); }
    }

    public sealed class Bob : MonoBehaviour
    {
        public float Amp = 0.2f, Speed = 1.2f;
        Vector3 basePos; float phase;
        void Start() { basePos = transform.localPosition; phase = UnityEngine.Random.value * 10f; }
        void Update() => transform.localPosition = basePos + Vector3.up * (Mathf.Sin(Time.time * Speed + phase) * Amp);
    }

    public sealed class Drift : MonoBehaviour
    {
        public float DegPerSec = 0.6f;
        void Update() => transform.RotateAround(Vector3.zero, Vector3.up, DegPerSec * Time.deltaTime);
    }

    public static class Shapes
    {
        static Mesh cone, cube;

        public static Mesh Cube
        {
            get
            {
                if (cube) return cube;
                var go = GameObject.CreatePrimitive(PrimitiveType.Cube);
                cube = go.GetComponent<MeshFilter>().sharedMesh;
                UnityEngine.Object.Destroy(go);
                return cube;
            }
        }

        /// <summary>Unit cone along +Z (base radius 0.5 at z=0, tip at z=1).</summary>
        public static Mesh Cone
        {
            get
            {
                if (cone) return cone;
                const int n = 18;
                var v = new List<Vector3> { new Vector3(0, 0, 1) };
                for (int i = 0; i < n; i++) { float a = i * Mathf.PI * 2 / n; v.Add(new Vector3(Mathf.Cos(a) * 0.5f, Mathf.Sin(a) * 0.5f, 0)); }
                v.Add(Vector3.zero);
                for (int i = 0; i < n; i++) v.Add(v[1 + i]);
                var t = new List<int>();
                for (int i = 0; i < n; i++)
                {
                    int a = 1 + i, b = 1 + (i + 1) % n;
                    t.AddRange(new[] { 0, a, b });
                    t.AddRange(new[] { n + 1, n + 2 + (i + 1) % n, n + 2 + i });
                }
                cone = new Mesh { name = "Cone" };
                cone.SetVertices(v); cone.SetTriangles(t, 0); cone.RecalculateNormals(); cone.RecalculateBounds();
                return cone;
            }
        }

        public static Mesh Tube(Func<float, Vector3> path, float radius, int segs, int sides, Color color)
        {
            var v = new List<Vector3>(); var nrm = new List<Vector3>(); var c = new List<Color>(); var t = new List<int>();
            for (int i = 0; i <= segs; i++)
            {
                float u = i / (float)segs;
                Vector3 p = path(u);
                Vector3 fwd = (path(Mathf.Min(1, u + 0.001f)) - path(Mathf.Max(0, u - 0.001f))).normalized;
                Vector3 side = Vector3.Cross(fwd, Vector3.forward);
                if (side.sqrMagnitude < 1e-4f) side = Vector3.Cross(fwd, Vector3.up);
                side.Normalize();
                Vector3 up = Vector3.Cross(side, fwd);
                for (int j = 0; j < sides; j++)
                {
                    float a = j * Mathf.PI * 2 / sides;
                    var dir = side * Mathf.Cos(a) + up * Mathf.Sin(a);
                    v.Add(p + dir * radius); nrm.Add(dir); c.Add(color);
                }
            }
            for (int i = 0; i < segs; i++)
            for (int j = 0; j < sides; j++)
            {
                int a = i * sides + j, b = i * sides + (j + 1) % sides;
                t.AddRange(new[] { a, a + sides, b, b, a + sides, b + sides });
            }
            var m = new Mesh();
            m.SetVertices(v); m.SetNormals(nrm); m.SetColors(c); m.SetTriangles(t, 0); m.RecalculateBounds();
            return m;
        }

        /// <summary>A cute round blob character with big eyes.</summary>
        public static Transform Buddy(Transform parent, Vector3 localPos, Color color, float s)
        {
            var root = new GameObject("Buddy").transform;
            root.SetParent(parent, false);
            root.localPosition = localPos;
            var body = new GameObject("Body").transform;
            body.SetParent(root, false);
            Mat.Prim(PrimitiveType.Sphere, body, new Vector3(0, 0.45f * s, 0), new Vector3(s, 0.9f * s, s), Mat.Lit(color, 0.55f));
            foreach (int side in new[] { -1, 1 })
            {
                Mat.Prim(PrimitiveType.Sphere, body, new Vector3(side * 0.17f * s, 0.6f * s, 0.36f * s), Vector3.one * 0.27f * s, Mat.Lit(Color.white, 0.7f));
                Mat.Prim(PrimitiveType.Sphere, body, new Vector3(side * 0.17f * s, 0.61f * s, 0.47f * s), Vector3.one * 0.13f * s, Mat.Lit(Pal.Navy, 0.9f));
                Mat.Prim(PrimitiveType.Sphere, body, new Vector3(side * 0.31f * s, 0.43f * s, 0.36f * s), new Vector3(0.14f, 0.08f, 0.06f) * s, Mat.Lit(Pal.Pink, 0.2f));
            }
            Mat.Prim(PrimitiveType.Sphere, body, new Vector3(0, 0.4f * s, 0.44f * s), new Vector3(0.17f, 0.08f, 0.07f) * s, Mat.Lit(Pal.Navy, 0.3f));
            return root;
        }

        public static void Confetti(Vector3 pos, int count = 140)
        {
            var go = new GameObject("Confetti");
            go.transform.position = pos;
            var ps = go.AddComponent<ParticleSystem>();
            ps.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
            var main = ps.main;
            main.loop = false; main.playOnAwake = false; main.maxParticles = count;
            main.duration = 1f;
            main.startLifetime = new ParticleSystem.MinMaxCurve(2f, 3.2f);
            main.startSpeed = new ParticleSystem.MinMaxCurve(3f, 7f);
            main.startSize3D = true;
            main.startSizeX = new ParticleSystem.MinMaxCurve(0.07f, 0.13f);
            main.startSizeY = new ParticleSystem.MinMaxCurve(0.015f, 0.02f);
            main.startSizeZ = new ParticleSystem.MinMaxCurve(0.05f, 0.09f);
            main.startRotation3D = true;
            main.startRotationX = main.startRotationY = main.startRotationZ = new ParticleSystem.MinMaxCurve(0, Mathf.PI * 2);
            main.gravityModifier = 0.5f;
            main.simulationSpace = ParticleSystemSimulationSpace.World;
            main.stopAction = ParticleSystemStopAction.Destroy;
            var g = new Gradient { mode = GradientMode.Fixed };
            g.colorKeys = new[]
            {
                new GradientColorKey(Pal.Yellow, 0.16f), new GradientColorKey(Pal.Coral, 0.33f), new GradientColorKey(Pal.Mint, 0.5f),
                new GradientColorKey(Pal.Sky, 0.66f), new GradientColorKey(Pal.Purple, 0.83f), new GradientColorKey(Pal.Pink, 1f),
            };
            var sc = new ParticleSystem.MinMaxGradient(g) { mode = ParticleSystemGradientMode.RandomColor };
            main.startColor = sc;
            var shape = ps.shape; shape.shapeType = ParticleSystemShapeType.Cone; shape.angle = 40f; shape.radius = 0.2f; shape.rotation = new Vector3(-90, 0, 0);
            var rot = ps.rotationOverLifetime; rot.enabled = true; rot.separateAxes = true;
            rot.x = new ParticleSystem.MinMaxCurve(-8f, 8f); rot.y = new ParticleSystem.MinMaxCurve(-8f, 8f); rot.z = new ParticleSystem.MinMaxCurve(-8f, 8f);
            var lv = ps.limitVelocityOverLifetime; lv.enabled = true; lv.limit = 100f; lv.drag = 1.4f;
            var r = go.GetComponent<ParticleSystemRenderer>();
            r.renderMode = ParticleSystemRenderMode.Mesh;
            r.mesh = Cube;
            var m = Mat.VertexLit(0.4f);
            m.SetFloat("_Cull", 0);
            r.sharedMaterial = m;
            ps.Emit(count);
            ps.Play();
        }
    }
}
