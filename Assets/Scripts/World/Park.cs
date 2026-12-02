using System.Collections.Generic;
using NewtonsPlayground.Core;
using NewtonsPlayground.Zones;
using UnityEngine;

namespace NewtonsPlayground.World
{
    /// <summary>Builds the cartoon park: rolling grass, plaza, rainbow gate, candy trees, clouds, balloons and the apple tree.</summary>
    public static class Park
    {
        static readonly Color[] Candy = { Pal.Coral, Pal.Orange, Pal.Yellow, Pal.Mint, Pal.Sky, Pal.Purple, Pal.Pink };

        public static void Build(IList<Zone> zones)
        {
            var root = new GameObject("Park").transform;
            Ground(root);
            Plaza(root, zones);
            Rainbow(root);
            AppleTree(root, new Vector3(6.5f, 0, 0.5f));
            var rng = new System.Random(7);
            Trees(root, zones, rng);
            Flowers(root, zones, rng);
            Clouds(root, rng);
            Mountains(root, rng);
            Balloons(root, new Vector3(-7.5f, 0, -11.5f), rng);
            Balloons(root, new Vector3(7.5f, 0, -11.5f), rng);
            Fx.Birds(null, 3);
        }

        static float R(System.Random rng, float a, float b) => a + (float)rng.NextDouble() * (b - a);

        static void Ground(Transform root)
        {
            const int n = 100;
            const float size = 260f;
            var v = new List<Vector3>(); var c = new List<Color>(); var t = new List<int>();
            Color g1 = Pal.H("#6FD63F"), g2 = Pal.H("#3DB23D"), g3 = Pal.H("#B4E836");
            for (int z = 0; z <= n; z++)
            for (int x = 0; x <= n; x++)
            {
                float px = (x / (float)n - 0.5f) * size, pz = (z / (float)n - 0.5f) * size;
                float r = Mathf.Sqrt(px * px + pz * pz);
                float h = r > 60f ? Mathf.Pow((r - 60f) / 40f, 1.6f) * (5f + 7f * Mathf.PerlinNoise(px * 0.03f + 5, pz * 0.03f + 9)) : 0f;
                v.Add(new Vector3(px, h, pz));
                float k = Mathf.PerlinNoise(px * 0.07f + 100, pz * 0.07f + 100);
                float k2 = Mathf.PerlinNoise(px * 0.02f + 30, pz * 0.02f + 30);
                c.Add(Color.Lerp(Color.Lerp(g2, g1, k), g3, Mathf.Clamp01(k2 * 1.6f - 0.7f)));
            }
            for (int z = 0; z < n; z++)
            for (int x = 0; x < n; x++)
            {
                int i = z * (n + 1) + x;
                t.AddRange(new[] { i, i + n + 1, i + 1, i + 1, i + n + 1, i + n + 2 });
            }
            var mesh = new Mesh { name = "Ground", indexFormat = UnityEngine.Rendering.IndexFormat.UInt32 };
            mesh.SetVertices(v); mesh.SetColors(c); mesh.SetTriangles(t, 0);
            mesh.RecalculateNormals(); mesh.RecalculateBounds();
            var go = Mat.MeshObject("Ground", root, mesh, Mat.VertexLit(0.08f));
            go.AddComponent<MeshCollider>().sharedMesh = mesh;
        }

        static void Plaza(Transform root, IList<Zone> zones)
        {
            var plaza = new GameObject("Plaza").transform;
            plaza.SetParent(root, false);
            Mat.Prim(PrimitiveType.Cylinder, plaza, new Vector3(0, 0.02f, 0), new Vector3(19, 0.02f, 19), Mat.Lit(Pal.H("#FFE9C7"), 0.3f));
            Mat.Prim(PrimitiveType.Cylinder, plaza, new Vector3(0, 0.03f, 0), new Vector3(15.5f, 0.02f, 15.5f), Mat.Lit(Pal.H("#FFD29A"), 0.3f));
            Mat.Prim(PrimitiveType.Cylinder, plaza, new Vector3(0, 0.04f, 0), new Vector3(5f, 0.02f, 5f), Mat.Lit(Pal.H("#FFC9DE"), 0.3f));
            for (int i = 0; i < 24; i++)
            {
                float a = i * Mathf.PI * 2 / 24;
                Mat.Prim(PrimitiveType.Cylinder, plaza, new Vector3(Mathf.Sin(a) * 8.6f, 0.045f, Mathf.Cos(a) * 8.6f), new Vector3(1.1f, 0.02f, 1.1f), Mat.Lit(Candy[i % Candy.Length], 0.4f));
            }
            // Fountain-like Newton's cradle statue in the middle
            Mat.Prim(PrimitiveType.Cylinder, plaza, new Vector3(0, 0.3f, 0), new Vector3(2.2f, 0.3f, 2.2f), Mat.Lit(Pal.White, 0.5f));
            var cradle = new GameObject("Cradle").transform;
            cradle.SetParent(plaza, false);
            cradle.localPosition = new Vector3(0, 0.6f, 0);
            cradle.gameObject.AddComponent<NewtonCradle>().Build();

            foreach (var z in zones)
            {
                var dir = z.transform.forward;
                var path = Mat.Prim(PrimitiveType.Cube, root, dir * 13f + Vector3.up * 0.025f, new Vector3(2.6f, 0.04f, 9f), Mat.Lit(Color.Lerp(z.Color, Color.white, 0.6f), 0.3f), z.transform.rotation);
                path.name = "Path";
                for (int k = 0; k < 2; k++)
                {
                    var side = z.transform.right * (k % 2 == 0 ? 1.7f : -1.7f);
                    Mat.Prim(PrimitiveType.Sphere, root, dir * (9.5f + k * 1.4f) + side + Vector3.up * 0.15f, new Vector3(0.35f, 0.3f, 0.35f), Mat.Lit(Candy[(k + z.Index) % Candy.Length], 0.5f));
                }
            }
        }

        static void Rainbow(Transform root)
        {
            var arch = new GameObject("Rainbow").transform;
            arch.SetParent(root, false);
            arch.localPosition = new Vector3(0, 0, -11f);
            Color[] bands = { Pal.H("#FF5C5C"), Pal.H("#FF9F1C"), Pal.H("#FFD23F"), Pal.H("#3DDC97"), Pal.H("#4CC9F0"), Pal.H("#9B5DE5") };
            var mat = Mat.VertexLit(0.4f);
            mat.SetFloat("_Cull", 0);
            mat.SetColor("_EmissionColor", new Color(0.12f, 0.12f, 0.12f));
            for (int i = 0; i < bands.Length; i++)
            {
                float r = 6.2f - i * 0.42f;
                var mesh = Shapes.Tube(u => new Vector3(Mathf.Cos(Mathf.PI * u) * r, Mathf.Sin(Mathf.PI * u) * r, 0), 0.22f, 40, 10, bands[i]);
                Mat.MeshObject("Band", arch, mesh, mat);
            }
            foreach (int side in new[] { -1, 1 })
            for (int k = 0; k < 5; k++)
                Mat.Prim(PrimitiveType.Sphere, arch, new Vector3(side * (5.1f + k * 0.35f) + Random.Range(-0.2f, 0.2f), 0.4f + (k % 2) * 0.3f, Random.Range(-0.4f, 0.4f)),
                    Vector3.one * Random.Range(0.9f, 1.4f), Mat.Lit(Color.white, 0.2f));
            Label3D.Create(arch, "NEWTON'S PLAYGROUND", new Vector3(0, 6.9f, 0), 0.75f, Pal.Coral, Color.white, false);
        }

        static void AppleTree(Transform root, Vector3 pos)
        {
            var tree = new GameObject("AppleTree").transform;
            tree.SetParent(root, false);
            tree.localPosition = pos;
            Mat.Prim(PrimitiveType.Cylinder, tree, new Vector3(0, 1.5f, 0), new Vector3(0.45f, 1.5f, 0.45f), Mat.Lit(Pal.H("#A0693F"), 0.2f));
            Vector3[] puffs = { new(0, 4.2f, 0), new(1.4f, 3.7f, 0.3f), new(-1.3f, 3.8f, -0.2f), new(0.2f, 3.6f, 1.3f), new(-0.2f, 3.7f, -1.3f), new(0, 5.2f, 0) };
            foreach (var p in puffs) Mat.Prim(PrimitiveType.Sphere, tree, p, Vector3.one * 2.6f, Mat.Lit(Pal.H("#3FBF5A"), 0.25f));
            for (int i = 0; i < 12; i++)
            {
                float a = i * 2.4f;
                var p = new Vector3(Mathf.Cos(a) * 2.0f, 3.1f + (i % 3) * 0.5f, Mathf.Sin(a) * 2.0f);
                var apple = Mat.Prim(PrimitiveType.Sphere, tree, p, Vector3.one * 0.34f, Mat.Lit(Pal.H("#FF3B3B"), 0.8f));
                Mat.Prim(PrimitiveType.Sphere, apple.transform, new Vector3(0.15f, 0.5f, 0), new Vector3(0.5f, 0.15f, 0.3f), Mat.Lit(Pal.Mint, 0.3f));
                apple.AddComponent<Apple>().Init();
            }
            Label3D.Create(tree, "Click an apple!", new Vector3(0, 1.9f, 0), 0.22f, Pal.Coral, Color.white);
        }

        static bool Blocked(IList<Zone> zones, Vector3 p)
        {
            if (p.magnitude < 12f) return true;
            if (Mathf.Abs(p.x) < 9f && p.z < -9f && p.z > -22f) return true;
            foreach (var z in zones)
            {
                var l = z.transform.InverseTransformPoint(p);
                if (Mathf.Abs(l.x) < 10.5f && l.z > -18f && l.z < 36f) return true;
            }
            return false;
        }

        static void Trees(Transform root, IList<Zone> zones, System.Random rng)
        {
            Color[] canopy = { Pal.H("#5BD16B"), Pal.H("#3CB371"), Pal.H("#9BE15D"), Pal.H("#FF9EC7"), Pal.H("#2FAE60") };
            int placed = 0;
            for (int tries = 0; tries < 900 && placed < 70; tries++)
            {
                float a = R(rng, 0, Mathf.PI * 2), r = R(rng, 12f, 58f);
                var p = new Vector3(Mathf.Cos(a) * r, 0, Mathf.Sin(a) * r);
                if (Blocked(zones, p)) continue;
                placed++;
                var tree = new GameObject("Tree").transform;
                tree.SetParent(root, false);
                tree.localPosition = p;
                float s = R(rng, 0.8f, 1.4f);
                tree.localScale = Vector3.one * s;
                var col = canopy[rng.Next(canopy.Length)];
                int kind = rng.Next(3);
                Mat.Prim(PrimitiveType.Cylinder, tree, new Vector3(0, 0.9f, 0), new Vector3(0.28f, 0.9f, 0.28f), Mat.Lit(Pal.H("#A0693F"), 0.2f));
                if (kind == 0) Mat.Prim(PrimitiveType.Sphere, tree, new Vector3(0, 2.4f, 0), Vector3.one * 2.2f, Mat.Lit(col, 0.35f));
                else if (kind == 1)
                    for (int k = 0; k < 3; k++)
                        Mat.MeshObject("Cone", tree, Shapes.Cone, Mat.Lit(Pal.H("#2E9E5B"), 0.2f)).transform.SetLocalPositionAndRotation(new Vector3(0, 1.2f + k * 0.8f, 0), Quaternion.Euler(-90, 0, 0));
                else
                {
                    Mat.Prim(PrimitiveType.Sphere, tree, new Vector3(0, 2.3f, 0), Vector3.one * 1.8f, Mat.Lit(col, 0.35f));
                    Mat.Prim(PrimitiveType.Sphere, tree, new Vector3(0.7f, 2.0f, 0.2f), Vector3.one * 1.3f, Mat.Lit(col, 0.35f));
                    Mat.Prim(PrimitiveType.Sphere, tree, new Vector3(-0.6f, 2.1f, -0.3f), Vector3.one * 1.4f, Mat.Lit(col, 0.35f));
                }
                if (kind == 1)
                    foreach (Transform ch in tree)
                        if (ch.name == "Cone") ch.localScale = new Vector3(2.2f - ch.localPosition.y * 0.35f, 2.2f - ch.localPosition.y * 0.35f, 1.6f);
            }
        }

        static void Flowers(Transform root, IList<Zone> zones, System.Random rng)
        {
            Color[] petals = { Pal.Pink, Pal.Yellow, Color.white, Pal.Coral, Pal.Purple };
            for (int i = 0; i < 160; i++)
            {
                float a = R(rng, 0, Mathf.PI * 2), r = R(rng, 9.5f, 50f);
                var p = new Vector3(Mathf.Cos(a) * r, 0.12f, Mathf.Sin(a) * r);
                if (Blocked(zones, p) && r > 12f) continue;
                if (r < 10f) continue;
                Mat.Prim(PrimitiveType.Sphere, root, p, new Vector3(0.22f, 0.12f, 0.22f), Mat.Lit(petals[rng.Next(petals.Length)], 0.3f));
            }
        }

        static void Clouds(Transform root, System.Random rng)
        {
            var mat = Mat.Lit(Color.white, 0.05f);
            for (int i = 0; i < 16; i++)
            {
                float a = R(rng, 0, Mathf.PI * 2), r = R(rng, 50f, 120f);
                var cloud = new GameObject("Cloud").transform;
                cloud.SetParent(root, false);
                cloud.localPosition = new Vector3(Mathf.Cos(a) * r, R(rng, 26f, 42f), Mathf.Sin(a) * r);
                int puffs = rng.Next(4, 7);
                for (int k = 0; k < puffs; k++)
                    Mat.Prim(PrimitiveType.Sphere, cloud, new Vector3(R(rng, -6f, 6f), R(rng, -0.8f, 1.5f), R(rng, -2.5f, 2.5f)), Vector3.one * R(rng, 4f, 8f), mat);
                cloud.gameObject.AddComponent<Drift>().DegPerSec = R(rng, 0.3f, 0.8f);
            }
        }

        static void Mountains(Transform root, System.Random rng)
        {
            for (int i = 0; i < 14; i++)
            {
                float a = i * Mathf.PI * 2 / 14 + R(rng, -0.1f, 0.1f), r = R(rng, 125f, 150f);
                var mesh = MeshKit.Mound(i * 13 + 5, 14, 6, R(rng, 25f, 40f), R(rng, 18f, 34f),
                    (h, _) => Color.Lerp(Pal.H("#8FB8F2"), Pal.H("#E6F0FF"), h), 0.2f);
                Mat.MeshObject("Mountain", root, mesh, Mat.VertexLit(0.05f)).transform.localPosition = new Vector3(Mathf.Cos(a) * r, -1f, Mathf.Sin(a) * r);
            }
        }

        static void Balloons(Transform root, Vector3 pos, System.Random rng)
        {
            var bunch = new GameObject("Balloons").transform;
            bunch.SetParent(root, false);
            bunch.localPosition = pos;
            Mat.Prim(PrimitiveType.Cube, bunch, new Vector3(0, 0.2f, 0), Vector3.one * 0.4f, Mat.Lit(Pal.Navy, 0.4f));
            for (int i = 0; i < 6; i++)
            {
                var top = new Vector3(R(rng, -0.9f, 0.9f), R(rng, 2.6f, 3.8f), R(rng, -0.9f, 0.9f));
                var b = new GameObject("Balloon").transform;
                b.SetParent(bunch, false);
                b.localPosition = top;
                Mat.Prim(PrimitiveType.Sphere, b, Vector3.zero, new Vector3(0.6f, 0.72f, 0.6f), Mat.Lit(Candy[(i + rng.Next(7)) % Candy.Length], 0.9f));
                var mid = (Vector3.up * 0.4f - top) * 0.5f;
                Mat.Prim(PrimitiveType.Cylinder, b, mid + Vector3.down * 0.18f, new Vector3(0.015f, mid.magnitude, 0.015f), Mat.Lit(Color.white, 0.2f), Quaternion.FromToRotation(Vector3.up, -top + Vector3.up * 0.4f));
                var bob = b.gameObject.AddComponent<Bob>();
                bob.Amp = 0.12f; bob.Speed = R(rng, 1f, 1.8f);
            }
        }
    }

    /// <summary>A clickable apple that falls with gravity.</summary>
    public sealed class Apple : MonoBehaviour
    {
        static float lastTalk = -100f;
        Vector3 home;
        float vy, wait;
        int state;

        public void Init()
        {
            home = transform.position;
            gameObject.AddComponent<SphereCollider>().radius = 1f;
            gameObject.AddComponent<ClickTarget>().OnPress = Drop;
        }

        void Drop()
        {
            if (state != 0) return;
            state = 1; vy = 0;
            SoundFx.Play(SoundFx.Pop, 0.6f, 1.3f);
            if (Time.time - lastTalk > 12f)
            {
                lastTalk = Time.time;
                Robot.Instance?.Say("Bonk! Gravity is a force that pulls things down. Newton wondered why apples fall, and it helped him discover his laws!");
            }
        }

        void Update()
        {
            if (state == 1)
            {
                vy -= 9.81f * Time.deltaTime;
                var p = transform.position;
                p.y += vy * Time.deltaTime;
                if (p.y < 0.17f)
                {
                    p.y = 0.17f;
                    if (vy < -1.5f) { vy = -vy * 0.45f; SoundFx.Play(SoundFx.Boing, 0.35f, 1.7f); }
                    else { state = 2; wait = Time.time + 6f; }
                }
                transform.position = p;
            }
            else if (state == 2 && Time.time > wait)
            {
                transform.position = home;
                transform.localScale = Vector3.one * 0.05f;
                state = 0;
            }
            if (state == 0 && transform.localScale.x < 0.34f)
                transform.localScale = Vector3.one * Mathf.MoveTowards(transform.localScale.x, 0.34f, Time.deltaTime * 0.5f);
        }
    }

    /// <summary>A giant Newton's cradle statue that swings forever in the plaza.</summary>
    public sealed class NewtonCradle : MonoBehaviour
    {
        Transform left, right;

        public void Build()
        {
            var frame = Mat.Lit(Pal.Purple, 0.6f);
            foreach (int side in new[] { -1, 1 })
            foreach (int end in new[] { -1, 1 })
                Mat.Prim(PrimitiveType.Cylinder, transform, new Vector3(side * 1.5f, 1.3f, end * 0.6f), new Vector3(0.1f, 1.3f, 0.1f), frame);
            foreach (int end in new[] { -1, 1 })
                Mat.Prim(PrimitiveType.Cylinder, transform, new Vector3(0, 2.6f, end * 0.6f), new Vector3(0.1f, 1.55f, 0.1f), frame, Quaternion.Euler(0, 0, 90));
            Color[] cols = { Pal.Coral, Pal.Orange, Pal.Yellow, Pal.Mint, Pal.Sky };
            for (int i = 0; i < 5; i++)
            {
                var pivot = new GameObject("Ball").transform;
                pivot.SetParent(transform, false);
                pivot.localPosition = new Vector3((i - 2) * 0.5f, 2.6f, 0);
                foreach (int end in new[] { -1, 1 })
                    Mat.Prim(PrimitiveType.Cylinder, pivot, new Vector3(0, -0.7f, end * 0.3f), new Vector3(0.02f, 0.72f, 0.02f), Mat.Lit(Color.white, 0.3f), Quaternion.Euler(end * 23f, 0, 0));
                Mat.Prim(PrimitiveType.Sphere, pivot, new Vector3(0, -1.4f, 0), Vector3.one * 0.5f, Mat.Lit(cols[i], 0.9f));
                if (i == 0) left = pivot;
                if (i == 4) right = pivot;
            }
        }

        void Update()
        {
            float s = Mathf.Sin(Time.time * 3.2f);
            left.localRotation = Quaternion.Euler(0, 0, -Mathf.Max(0, -s) * 35f);
            right.localRotation = Quaternion.Euler(0, 0, Mathf.Max(0, s) * 35f);
        }
    }
}
