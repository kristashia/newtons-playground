using System.Collections.Generic;
using NewtonsPlayground.Core;
using UnityEngine;

namespace NewtonsPlayground.Zones
{
    /// <summary>Law 2: pick rockets (force) and boxes (mass), then race Newt's car. a = F / m.</summary>
    public sealed class ForceZone : Zone
    {
        const float Len = 24f, RivalF = 4f, RivalM = 2f, ForcePerRocket = 2f;
        int rockets = 2, boxes = 1, phase, lastStep = -1;
        float countStart, t0, pz, pv, rz, rv, pFinish = -1, rFinish = -1, pBrake, rBrake;
        Car player, rival;
        Material[] lamps;
        Color[] lampCols;
        Label3D rocketLabel, boxLabel, formula, playerTag, rivalTag;
        Arrow pArrow, rArrow;
        readonly List<Transform> fans = new();

        float F => rockets * ForcePerRocket;
        float Mass => 1f + boxes;
        float A => F / Mass;
        float RivalA => RivalF / RivalM;

        public override void Build()
        {
            Index = 1;
            Color = Pal.Coral;
            Title = "LAW 2 · ROCKET RACERS";
            Subtitle = "Force = mass × acceleration";
            Intro = "Vroom! Newton's 2nd law: a bigger force makes things speed up faster, but more mass makes them speed up slower. Pick your rockets and boxes, then press GO to race me!";
            Gate("LAW 2 · ROCKET RACERS");

            Mat.Prim(PrimitiveType.Cube, Root, new Vector3(0, 0.03f, Len / 2 + 3f), new Vector3(6.6f, 0.06f, Len + 12f), M(Pal.H("#3A3F55"), 0.25f));
            for (float zz = 0.5f; zz < Len; zz += 2f)
                Mat.Prim(PrimitiveType.Cube, Root, new Vector3(0, 0.065f, zz + 0.5f), new Vector3(0.12f, 0.01f, 1f), M(Color.white, 0.3f));
            foreach (int side in new[] { -1, 1 })
            {
                Mat.Prim(PrimitiveType.Cube, Root, new Vector3(side * 3.0f, 0.065f, Len / 2 + 3f), new Vector3(0.12f, 0.01f, Len + 12f), M(Color.white, 0.3f));
                for (int k = 0; k < Len + 9; k++)
                    Mat.Prim(PrimitiveType.Cube, Root, new Vector3(side * 3.45f, 0.1f, k - 2.5f), new Vector3(0.3f, 0.14f, 1f), M(k % 2 == 0 ? Pal.Coral : Color.white, 0.5f));
            }
            Mat.Prim(PrimitiveType.Cube, Root, new Vector3(0, 0.066f, 0), new Vector3(6.2f, 0.01f, 0.25f), M(Color.white, 0.3f));
            for (int x = 0; x < 12; x++)
            for (int k = 0; k < 2; k++)
                Mat.Prim(PrimitiveType.Cube, Root, new Vector3(-2.75f + x * 0.5f, 0.067f, Len + k * 0.5f), new Vector3(0.5f, 0.01f, 0.5f), M((x + k) % 2 == 0 ? Pal.Navy : Color.white, 0.3f));
            foreach (int side in new[] { -1, 1 })
            {
                Mat.Prim(PrimitiveType.Cylinder, Root, new Vector3(side * 3.6f, 2f, Len + 0.25f), new Vector3(0.22f, 2f, 0.22f), M(Pal.Yellow, 0.6f));
                Mat.Prim(PrimitiveType.Cube, Root, new Vector3(side * 3.6f, 4.3f, Len + 0.25f), new Vector3(0.05f, 0.5f, 0.8f), M(Pal.Mint, 0.3f));
            }
            Label3D.Create(Root, "FINISH", new Vector3(0, 4.1f, Len + 0.25f), 0.6f, Pal.Navy, Color.white, false, 48, 900);
            for (int k = 0; k < 6; k++)
                Mat.Prim(PrimitiveType.Cylinder, Root, new Vector3(-2.5f + k, 0.45f, Len + 9.3f), new Vector3(0.9f, 0.45f, 0.9f), M(k % 2 == 0 ? Pal.Navy : Pal.Coral, 0.3f));

            // traffic light
            Mat.Prim(PrimitiveType.Cylinder, Root, new Vector3(4.2f, 1.3f, 0.6f), new Vector3(0.12f, 1.3f, 0.12f), M(Pal.Navy, 0.4f));
            Mat.Prim(PrimitiveType.Cube, Root, new Vector3(4.2f, 2.85f, 0.6f), new Vector3(0.55f, 1.4f, 0.4f), M(Pal.Navy, 0.5f));
            lampCols = new[] { Pal.H("#FF4040"), Pal.Yellow, Pal.H("#40FF70") };
            lamps = new Material[3];
            for (int i = 0; i < 3; i++)
            {
                lamps[i] = new Material(M(lampCols[i] * 0.35f, 0.9f));
                Mat.Prim(PrimitiveType.Sphere, Root, new Vector3(4.2f, 3.3f - i * 0.43f, 0.38f), Vector3.one * 0.32f, lamps[i]);
            }

            // cheering fans
            Color[] fanCols = { Pal.Pink, Pal.Yellow, Pal.Sky, Pal.Mint, Pal.Purple, Pal.Orange };
            Mat.Prim(PrimitiveType.Cube, Root, new Vector3(-5.2f, 0.3f, 12f), new Vector3(1.4f, 0.6f, 14f), M(Pal.Cream, 0.3f));
            for (int k = 0; k < 6; k++)
            {
                var fan = Shapes.Buddy(Root, new Vector3(-5.2f, 0.6f, 6.5f + k * 2.2f), fanCols[k], 0.7f);
                fan.localRotation = Quaternion.Euler(0, 90, 0);
                fans.Add(fan);
            }

            player = new Car(Root, new Vector3(-1.5f, 0, 0), Pal.H("#FF4D5E"));
            rival = new Car(Root, new Vector3(1.5f, 0, 0), Pal.Sky);
            rival.Set(2, 1);
            playerTag = Label3D.Create(Root, "YOU", Vector3.zero, 0.22f, Pal.H("#FF4D5E"), Color.white);
            rivalTag = Label3D.Create(Root, "NEWT", Vector3.zero, 0.22f, Pal.Sky, Color.white);
            pArrow = Arrow.Create(Root, Pal.Yellow, "force");
            rArrow = Arrow.Create(Root, Pal.Yellow);

            Button3D.Create(Root, new Vector3(-2.9f, 0, -3.4f), "-", Pal.Orange, 0.4f, () => Set(rockets - 1, boxes));
            Button3D.Create(Root, new Vector3(-1.8f, 0, -3.4f), "+", Pal.Orange, 0.4f, () => Set(rockets + 1, boxes));
            Button3D.Create(Root, new Vector3(0, 0, -3.4f), "GO!", Pal.Mint, 0.7f, Go);
            Button3D.Create(Root, new Vector3(1.8f, 0, -3.4f), "-", Pal.H("#C98B4B"), 0.4f, () => Set(rockets, boxes - 1));
            Button3D.Create(Root, new Vector3(2.9f, 0, -3.4f), "+", Pal.H("#C98B4B"), 0.4f, () => Set(rockets, boxes + 1));
            rocketLabel = Label3D.Create(Root, "", new Vector3(-2.35f, 2.05f, -3.4f), 0.2f, Pal.Orange, Color.white);
            boxLabel = Label3D.Create(Root, "", new Vector3(2.35f, 2.05f, -3.4f), 0.2f, Pal.H("#C98B4B"), Color.white);

            // formula board
            var bp = new Vector3(-5.8f, 0, 0.5f);
            var board = new GameObject("FormulaBoard").transform;
            board.SetParent(Root, false);
            board.SetLocalPositionAndRotation(bp, Quaternion.Euler(0, YawToward(new Vector3(0, 0, Station), bp), 0));
            Mat.Prim(PrimitiveType.Cube, board, new Vector3(0, 2f, 0), new Vector3(3.3f, 2.3f, 0.14f), M(Pal.Purple, 0.5f));
            Mat.Prim(PrimitiveType.Cube, board, new Vector3(0, 2f, -0.06f), new Vector3(3.0f, 2.0f, 0.06f), M(Pal.Navy, 0.3f));
            foreach (int side in new[] { -1, 1 })
                Mat.Prim(PrimitiveType.Cylinder, board, new Vector3(side * 1.3f, 0.45f, 0), new Vector3(0.12f, 0.45f, 0.12f), M(Pal.Navy, 0.4f));
            Label3D.Create(board, "F = m × a", new Vector3(0, 3.4f, -0.12f), 0.36f, Pal.Yellow, Pal.Navy, false);
            formula = Label3D.Create(board, "", new Vector3(0, 2f, -0.11f), 0.2f, Color.clear, Color.white, false, 48, 1250);

            MakeQuiz(new Vector3(6.6f, 0, -1.6f), "law2.quiz", new[]
            {
                new QuizBoard.Q("Same rockets, but you add more boxes. Your car speeds up...", 1,
                    "More mass means less acceleration, so it speeds up slower.", "Faster", "Slower", "The same"),
                new QuizBoard.Q("How can you make your car speed up faster?", 0,
                    "More force means more acceleration!", "Add more force", "Add more boxes", "Paint it red"),
                new QuizBoard.Q("Force = mass × ...?", 1,
                    "F = m × a. Force equals mass times acceleration!", "Color", "Acceleration", "Wheels"),
            });
            Set(rockets, boxes);
        }

        public void Set(int r, int b)
        {
            if (phase == 1 || phase == 2) return;
            rockets = Mathf.Clamp(r, 1, 5);
            boxes = Mathf.Clamp(b, 0, 4);
            player.Set(rockets, boxes);
            rocketLabel.Set($"Rockets: {rockets}");
            boxLabel.Set($"Boxes: {boxes}");
        }

        public void Go()
        {
            if (phase == 1 || phase == 2) return;
            pz = rz = pv = rv = 0;
            pFinish = rFinish = -1;
            phase = 1;
            lastStep = -1;
            countStart = Time.time;
        }

        void Update()
        {
            float dt = Time.deltaTime;
            for (int i = 0; i < 3; i++) lamps[i].SetColor("_EmissionColor", Color.black);
            if (phase == 1)
            {
                float k = Time.time - countStart;
                int step = Mathf.Min(2, (int)k);
                lamps[step].SetColor("_EmissionColor", lampCols[step] * 2.5f);
                if (step != lastStep) { lastStep = step; SoundFx.Play(SoundFx.Tick, 1f, step == 2 ? 2f : 1f); SoundFx.Play(SoundFx.Plink, 0.5f, step == 2 ? 1.5f : 1f); }
                if (k >= 2f)
                {
                    phase = 2;
                    t0 = Time.time;
                    SoundFx.Play(SoundFx.Rocket, 0.8f);
                    player.Flames(true, rockets);
                    rival.Flames(true, 2);
                }
            }
            else if (phase == 2)
            {
                lamps[2].SetColor("_EmissionColor", lampCols[2] * 2.5f);
                float t = Time.time - t0;
                Advance(ref pz, ref pv, ref pFinish, ref pBrake, A, t, dt, player);
                Advance(ref rz, ref rv, ref rFinish, ref rBrake, RivalA, t, dt, rival);
                if (pFinish >= 0 && rFinish >= 0 && pv <= 0.01f && rv <= 0.01f) { phase = 3; Finished(); }
            }

            player.Root.localPosition = new Vector3(-1.5f, 0, pz);
            rival.Root.localPosition = new Vector3(1.5f, 0, rz);
            bool pPush = phase == 2 && pFinish < 0, rPush = phase == 2 && rFinish < 0;
            player.Root.localRotation = Quaternion.Euler(pPush ? -Mathf.Min(A, 8f) * 0.6f : 0, 0, 0);
            rival.Root.localRotation = Quaternion.Euler(rPush ? -RivalA * 0.6f : 0, 0, 0);
            player.Spin(pv * dt); rival.Spin(rv * dt);
            playerTag.transform.position = player.Root.position + Vector3.up * 2.4f;
            rivalTag.transform.position = rival.Root.position + Vector3.up * 2.4f;
            playerTag.Set(phase >= 2 ? $"YOU  {pv:0.0} m/s" : "YOU");
            rivalTag.Set(phase >= 2 ? $"NEWT  {rv:0.0} m/s" : "NEWT");
            if (pPush) pArrow.Show(player.Root.position + Vector3.up * 1.7f - Root.forward * 0.6f, Root.forward, 0.3f + F * 0.16f); else pArrow.Hide();
            if (rPush) rArrow.Show(rival.Root.position + Vector3.up * 1.7f - Root.forward * 0.6f, Root.forward, 0.3f + RivalF * 0.16f); else rArrow.Hide();
            formula.Set($"a = F ÷ m\n<color=#FFD23F>{F:0} N</color> ÷ <color=#FFB27A>{Mass:0} kg</color> = <color=#7CF0B8>{A:0.0} m/s²</color>\n<size=34>Newt: 4 N ÷ 2 kg = 2.0 m/s²</size>");
            for (int i = 0; i < fans.Count; i++)
                fans[i].localPosition = new Vector3(-5.2f, 0.6f + (phase >= 2 ? Mathf.Abs(Mathf.Sin(Time.time * 8f + i)) * 0.35f : 0f), 6.5f + i * 2.2f);
        }

        static void Advance(ref float z, ref float v, ref float finish, ref float brake, float a, float t, float dt, Car car)
        {
            if (finish < 0)
            {
                v += a * dt;
                z += v * dt;
                if (z >= Len) { finish = t; brake = v * v / (2f * 7f); car.Flames(false, 0); }
            }
            else
            {
                v = Mathf.MoveTowards(v, 0, Mathf.Max(brake, 4f) * dt);
                z += v * dt;
            }
        }

        void Finished()
        {
            Progress.Award("law2.try");
            bool won = pFinish < rFinish - 0.01f;
            if (won)
            {
                Shapes.Confetti(Root.TransformPoint(new Vector3(0, 0.5f, Len)), 160);
                SoundFx.Play(SoundFx.Fanfare, 0.6f);
                if (boxes >= 3)
                {
                    Say($"You won while carrying {boxes} boxes! {F:0} newtons pushing {Mass:0} kilograms gave you {A:0.0} m/s², faster than my 2. You're a rocket scientist!");
                    Progress.Award("law2.win");
                }
                else Say($"You won! Your car sped up at {A:0.0} m/s² and mine at 2. Now try to win while carrying 3 or more boxes. You'll need lots of force!");
            }
            else if (Mathf.Abs(pFinish - rFinish) <= 0.01f)
                Say($"A tie! We both sped up at {A:0.0} m/s². Add a little more force, or a little less mass, to beat me.");
            else
                Say($"I win this time! Your acceleration was {A:0.0} m/s² ({F:0} N ÷ {Mass:0} kg). More force or less mass makes a car speed up faster!");
        }

        public override string Readout() =>
            $"Rockets: <color=#FFD23F>{rockets}</color>  =  force {F:0} N\n" +
            $"Boxes: <color=#FFD23F>{boxes}</color>  =  mass {Mass:0} kg\n" +
            $"Acceleration = {F:0} ÷ {Mass:0} = <color=#7CF0B8>{A:0.0} m/s²</color>\n" +
            $"Newt's car: <color=#8FE3FF>2.0 m/s²</color>\n" +
            $"Your speed: {pv:0.0} m/s\n" +
            "<size=25>Goal: beat Newt carrying 3 or more boxes</size>";

        sealed class Car
        {
            public readonly Transform Root;
            readonly List<GameObject> rockets = new(), boxes = new();
            readonly List<ParticleSystem> flames = new();
            readonly List<Transform> wheels = new();

            public Car(Transform parent, Vector3 pos, Color color)
            {
                Root = new GameObject("Car").transform;
                Root.SetParent(parent, false);
                Root.localPosition = pos;
                var paint = Mat.Lit(color, 0.85f);
                Mat.Prim(PrimitiveType.Cube, Root, new Vector3(0, 0.5f, -0.1f), new Vector3(1.2f, 0.45f, 1.9f), paint);
                Mat.Prim(PrimitiveType.Sphere, Root, new Vector3(0, 0.5f, 0.85f), new Vector3(1.2f, 0.45f, 0.8f), paint);
                Mat.Prim(PrimitiveType.Sphere, Root, new Vector3(0, 0.8f, 0.05f), new Vector3(0.95f, 0.55f, 1.0f), Mat.Lit(Pal.H("#BDEBFF"), 0.98f));
                Mat.Prim(PrimitiveType.Cube, Root, new Vector3(0, 0.73f, -0.1f), new Vector3(0.22f, 0.01f, 1.95f), Mat.Lit(Color.white, 0.6f));
                foreach (int side in new[] { -1, 1 })
                {
                    Mat.Prim(PrimitiveType.Sphere, Root, new Vector3(side * 0.28f, 0.62f, 1.13f), Vector3.one * 0.27f, Mat.Lit(Color.white, 0.7f));
                    Mat.Prim(PrimitiveType.Sphere, Root, new Vector3(side * 0.28f, 0.63f, 1.24f), Vector3.one * 0.13f, Mat.Lit(Pal.Navy, 0.9f));
                    foreach (int end in new[] { -1, 1 })
                    {
                        var w = new GameObject("Wheel").transform;
                        w.SetParent(Root, false);
                        w.localPosition = new Vector3(side * 0.62f, 0.3f, end * 0.62f - 0.05f);
                        Mat.Prim(PrimitiveType.Cylinder, w, Vector3.zero, new Vector3(0.6f, 0.12f, 0.6f), Mat.Lit(Pal.Navy, 0.3f), Quaternion.Euler(0, 0, 90));
                        Mat.Prim(PrimitiveType.Cylinder, w, new Vector3(side * 0.02f, 0, 0), new Vector3(0.28f, 0.13f, 0.28f), Mat.Lit(Pal.Yellow, 0.7f), Quaternion.Euler(0, 0, 90));
                        Mat.Prim(PrimitiveType.Cube, w, new Vector3(side * 0.13f, 0, 0), new Vector3(0.02f, 0.4f, 0.08f), Mat.Lit(Color.white, 0.5f));
                        wheels.Add(w);
                    }
                }
                for (int k = 0; k < 5; k++)
                {
                    var r = new GameObject("Rocket");
                    r.transform.SetParent(Root, false);
                    r.transform.localPosition = new Vector3((k - 2) * 0.25f, 0.55f + (k % 2) * 0.12f, -1.2f);
                    Mat.Prim(PrimitiveType.Cylinder, r.transform, Vector3.zero, new Vector3(0.2f, 0.25f, 0.2f), Mat.Lit(Color.white, 0.7f), Quaternion.Euler(90, 0, 0));
                    Mat.Prim(PrimitiveType.Cylinder, r.transform, new Vector3(0, 0, -0.27f), new Vector3(0.16f, 0.04f, 0.16f), Mat.Lit(Pal.Navy, 0.6f), Quaternion.Euler(90, 0, 0));
                    Mat.Prim(PrimitiveType.Cylinder, r.transform, new Vector3(0, 0, 0.1f), new Vector3(0.21f, 0.04f, 0.21f), Mat.Lit(Pal.Orange, 0.6f), Quaternion.Euler(90, 0, 0));
                    var ps = Fx.Particles("Flame", r.transform, new Color(1f, 0.55f, 0.15f, 1f), 120);
                    ps.transform.localPosition = new Vector3(0, 0, -0.3f);
                    ps.transform.localRotation = Quaternion.Euler(0, 180, 0);
                    var main = ps.main;
                    main.loop = true;
                    main.startLifetime = new ParticleSystem.MinMaxCurve(0.2f, 0.4f);
                    main.startSpeed = new ParticleSystem.MinMaxCurve(3f, 5f);
                    main.startSize = new ParticleSystem.MinMaxCurve(0.15f, 0.32f);
                    var em = ps.emission; em.rateOverTime = 70;
                    var shape = ps.shape; shape.shapeType = ParticleSystemShapeType.Cone; shape.angle = 12f; shape.radius = 0.05f;
                    var col = ps.colorOverLifetime; col.enabled = true;
                    col.color = new Gradient
                    {
                        colorKeys = new[] { new GradientColorKey(new Color(1f, 0.95f, 0.5f), 0), new GradientColorKey(new Color(1f, 0.35f, 0.1f), 1) },
                        alphaKeys = new[] { new GradientAlphaKey(1, 0), new GradientAlphaKey(0, 1) },
                    };
                    rockets.Add(r);
                    flames.Add(ps);
                }
                for (int k = 0; k < 4; k++)
                {
                    var b = Mat.Prim(PrimitiveType.Cube, Root, new Vector3(0, 0.93f + k * 0.37f, -0.72f), Vector3.one * 0.35f, Mat.Lit(Pal.H("#C98B4B"), 0.2f), Quaternion.Euler(0, (k % 2) * 12f - 6f, 0));
                    Mat.Prim(PrimitiveType.Cube, b.transform, new Vector3(0, 0, 0), new Vector3(1.02f, 1.02f, 0.25f), Mat.Lit(Pal.H("#F2D28B"), 0.2f));
                    boxes.Add(b);
                }
            }

            public void Set(int r, int b)
            {
                for (int k = 0; k < 5; k++) rockets[k].SetActive(k < r);
                for (int k = 0; k < 4; k++) boxes[k].SetActive(k < b);
            }

            public void Flames(bool on, int r)
            {
                for (int k = 0; k < flames.Count; k++)
                {
                    if (on && k < r) flames[k].Play();
                    else flames[k].Stop();
                }
            }

            public void Spin(float dz)
            {
                foreach (var w in wheels) w.Rotate(Vector3.right, dz / 0.3f * Mathf.Rad2Deg, Space.Self);
            }
        }
    }
}
