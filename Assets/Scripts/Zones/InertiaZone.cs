using NewtonsPlayground.Core;
using UnityEngine;

namespace NewtonsPlayground.Zones
{
    /// <summary>Law 1: four buddies get the same push on space, ice, grass and sand.</summary>
    public sealed class InertiaZone : Zone
    {
        static readonly string[] Names = { "SPACE", "ICE", "GRASS", "SAND" };
        static readonly string[] Subs = { "no friction", "tiny friction", "more friction", "lots of friction" };
        static readonly float[] Mu = { 0f, 0.08f, 0.4f, 0.9f };
        static readonly float[] LaneX = { -3.3f, -1.1f, 1.1f, 3.3f };
        const float Len = 18f, G = 9.81f, GoldMin = 9f, GoldMax = 11f;

        int power = 4;
        readonly float[] z = new float[4], v = new float[4], squash = new float[4];
        readonly Transform[] buddies = new Transform[4], bodies = new Transform[4];
        readonly Label3D[] tags = new Label3D[4];
        readonly Arrow[] arrows = new Arrow[4];
        bool running, explainedSpace;
        int bounces;
        float pushTime;
        Label3D powerLabel;

        float V0 => 1f + power;

        public override void Build()
        {
            Index = 0;
            Color = Pal.Sky;
            Title = "LAW 1 · ICE RINK";
            Subtitle = "Things keep doing what they're doing!";
            Intro = "Welcome to the Ice Rink! Newton's 1st law: still things stay still, and moving things keep moving... unless a force like friction changes them. Press PUSH!";
            Gate("LAW 1 · ICE RINK");

            Color[] laneCols = { Pal.H("#241F5C"), Pal.H("#CFF4FF"), Pal.H("#3FC24F"), Pal.H("#F5C66A") };
            float[] gloss = { 0.7f, 0.98f, 0.1f, 0.05f };
            Mat.Prim(PrimitiveType.Cube, Root, new Vector3(0, 0.03f, Len / 2 - 0.5f), new Vector3(9.6f, 0.06f, Len + 2f), M(Pal.White, 0.3f));
            for (int i = 0; i < 4; i++)
            {
                Mat.Prim(PrimitiveType.Cube, Root, new Vector3(LaneX[i], 0.08f, Len / 2 - 0.5f), new Vector3(2f, 0.06f, Len + 1f), M(laneCols[i], gloss[i]));
                Label3D.Create(Root, $"{Names[i]}\n<size=30>{Subs[i]}</size>", new Vector3(LaneX[i], 2.35f, 0.8f), 0.2f, laneCols[i] * 0.85f + new Color(0, 0, 0, 1), i == 1 ? Pal.Navy : Color.white, false, 48, 420);
            }
            for (int i = 0; i < 3; i++)
                Mat.Prim(PrimitiveType.Cube, Root, new Vector3(-2.2f + i * 2.2f, 0.13f, Len / 2 - 0.5f), new Vector3(0.1f, 0.1f, Len + 1f), M(Color.white, 0.5f));
            foreach (int side in new[] { -1, 1 })
                Mat.Prim(PrimitiveType.Cylinder, Root, new Vector3(side * 4.65f, 0.25f, Len / 2 - 0.5f), new Vector3(0.32f, (Len + 2f) / 2, 0.32f), M(side < 0 ? Pal.Coral : Pal.Purple, 0.7f), Quaternion.Euler(90, 0, 0));
            Mat.Prim(PrimitiveType.Cube, Root, new Vector3(0, 0.35f, Len + 0.25f), new Vector3(9.6f, 0.7f, 0.4f), M(Pal.Coral, 0.6f));
            for (int k = 0; k < 5; k++)
                Mat.Prim(PrimitiveType.Cube, Root, new Vector3(-3.8f + k * 1.9f, 0.35f, Len + 0.03f), new Vector3(0.7f, 0.72f, 0.05f), M(Color.white, 0.5f));
            Mat.Prim(PrimitiveType.Cube, Root, new Vector3(LaneX[0], 0.3f, -0.95f), new Vector3(2f, 0.6f, 0.3f), M(Pal.Purple, 0.6f));

            var rng = new System.Random(3);
            for (int k = 0; k < 40; k++)
                Mat.Prim(PrimitiveType.Sphere, Root, new Vector3(LaneX[0] + (float)rng.NextDouble() * 1.8f - 0.9f, 0.115f, (float)rng.NextDouble() * Len), Vector3.one * (0.04f + (float)rng.NextDouble() * 0.05f), Mat.Glow(Color.white, 2.5f));
            for (int k = 0; k < 12; k++)
                Mat.Prim(PrimitiveType.Cube, Root, new Vector3(LaneX[1] + (float)rng.NextDouble() * 1.4f - 0.7f, 0.112f, (float)rng.NextDouble() * Len), new Vector3(0.05f, 0.01f, 0.8f), M(Color.white, 1f), Quaternion.Euler(0, (float)rng.NextDouble() * 40f - 20f, 0));
            for (int k = 0; k < 30; k++)
                Mat.Prim(PrimitiveType.Sphere, Root, new Vector3(LaneX[2] + (float)rng.NextDouble() * 1.8f - 0.9f, 0.12f, (float)rng.NextDouble() * Len), new Vector3(0.12f, 0.12f, 0.12f), M(Pal.H("#3FAE4A"), 0.1f));
            for (int k = 0; k < 30; k++)
                Mat.Prim(PrimitiveType.Sphere, Root, new Vector3(LaneX[3] + (float)rng.NextDouble() * 1.8f - 0.9f, 0.11f, (float)rng.NextDouble() * Len), new Vector3(0.3f, 0.08f, 0.3f), M(Pal.H("#E2BC6E"), 0.05f));

            var gold = Mat.Additive(Pal.Yellow * 0.9f, 0);
            Mat.Prim(PrimitiveType.Quad, Root, new Vector3(LaneX[1], 0.12f, (GoldMin + GoldMax) / 2), new Vector3(1.9f, GoldMax - GoldMin, 1), gold, Quaternion.Euler(90, 0, 0));
            Label3D.Create(Root, "GOLD ZONE", new Vector3(LaneX[1], 0.9f, (GoldMin + GoldMax) / 2), 0.2f, Pal.Yellow, Pal.Navy);

            for (int m = 3; m <= 15; m += 3)
            {
                Mat.Prim(PrimitiveType.Cube, Root, new Vector3(-4.65f, 0.6f, m), new Vector3(0.08f, 0.6f, 0.08f), M(Color.white, 0.3f));
                Label3D.Create(Root, $"{m} m", new Vector3(-4.65f, 1.3f, m), 0.18f, Pal.Navy, Color.white);
            }

            Color[] buddyCols = { Pal.Purple, Pal.H("#5AA9FF"), Pal.Mint, Pal.Orange };
            for (int i = 0; i < 4; i++)
            {
                buddies[i] = Shapes.Buddy(Root, new Vector3(LaneX[i], 0.11f, 0), buddyCols[i], 0.75f);
                Mat.Prim(PrimitiveType.Cube, buddies[i], new Vector3(0, 0.03f, 0), new Vector3(0.85f, 0.08f, 1f), M(Pal.Coral, 0.6f));
                foreach (int side in new[] { -1, 1 })
                    Mat.Prim(PrimitiveType.Cube, buddies[i], new Vector3(side * 0.33f, -0.02f, 0), new Vector3(0.06f, 0.05f, 1.1f), M(Color.white, 0.9f));
                bodies[i] = buddies[i].Find("Body");
                tags[i] = Label3D.Create(Root, "0.0 m", new Vector3(LaneX[i], 1.25f, 0), 0.17f, new Color(0.17f, 0.18f, 0.26f, 0.85f), Color.white);
                arrows[i] = Arrow.Create(Root, Pal.Coral, "friction");
            }

            Button3D.Create(Root, new Vector3(-1.35f, 0, -3.4f), "-", Pal.Sky, 0.42f, () => SetPower(power - 1));
            Button3D.Create(Root, new Vector3(0, 0, -3.4f), "PUSH!", Pal.Coral, 0.7f, Push);
            Button3D.Create(Root, new Vector3(1.35f, 0, -3.4f), "+", Pal.Sky, 0.42f, () => SetPower(power + 1));
            powerLabel = Label3D.Create(Root, "", new Vector3(0, 2.1f, -3.4f), 0.2f, Pal.Navy, Color.white);
            SetPower(power);

            MakeQuiz(new Vector3(7f, 0, -1.8f), "law1.quiz", new[]
            {
                new QuizBoard.Q("A ball rolls on super smooth ice. If nothing touches it, what happens?", 1,
                    "With no force to stop it, it keeps rolling. That's inertia!", "It stops right away", "It keeps rolling", "It turns around"),
                new QuizBoard.Q("Why did the sand buddy stop so fast?", 1,
                    "Sand has lots of friction, a force that slows things down.", "Sand is sleepy", "Lots of friction", "It got tired"),
                new QuizBoard.Q("In space there's no friction. A buddy you push will...", 0,
                    "Nothing slows it down, so it keeps going and going!", "Keep going and going", "Slow down and stop", "Fall asleep"),
            });
        }

        public void SetPower(int p)
        {
            power = Mathf.Clamp(p, 1, 5);
            powerLabel.Set($"Push power: {power} / 5");
        }

        public void Push()
        {
            for (int i = 0; i < 4; i++) { z[i] = 0; v[i] = V0; squash[i] = 1f; }
            running = true;
            pushTime = Time.time;
            bounces = 0;
            SoundFx.Play(SoundFx.Whoosh, 0.7f);
            SoundFx.Play(SoundFx.Boing, 0.4f);
        }

        void Bump(int i)
        {
            squash[i] = 1f;
            SoundFx.Play(SoundFx.Boing, 0.4f, 1.3f);
            if (i != 0) return;
            bounces++;
            if (bounces == 2 && !explainedSpace && !running)
            {
                explainedSpace = true;
                Say("Look! The space buddy never slows down. With no friction, there's no force to stop it, so it keeps going forever. That's inertia!");
            }
        }

        void Update()
        {
            bool anyMoving = false;
            float dt = Time.deltaTime;
            for (int i = 0; i < 4; i++)
            {
                if (v[i] != 0)
                {
                    float dec = Mu[i] * G * dt;
                    if (Mathf.Abs(v[i]) <= dec) v[i] = 0;
                    else v[i] -= Mathf.Sign(v[i]) * dec;
                    z[i] += v[i] * dt;
                    if (z[i] > Len - 0.5f) { z[i] = Len - 0.5f; v[i] = -Mathf.Abs(v[i]); Bump(i); }
                    if (z[i] < -0.4f) { z[i] = -0.4f; v[i] = Mathf.Abs(v[i]) * (i == 0 ? 1f : 0.5f); Bump(i); }
                    if (i > 0 && v[i] != 0) anyMoving = true;
                }
                squash[i] = Mathf.MoveTowards(squash[i], 0, dt * 2.5f);
                buddies[i].localPosition = new Vector3(LaneX[i], 0.11f, z[i]);
                buddies[i].localRotation = Quaternion.Euler(0, v[i] < 0 ? 180 : 0, 0);
                float sq = Mathf.Sin(squash[i] * Mathf.PI * 3) * squash[i] * 0.25f;
                bodies[i].localScale = new Vector3(1 + sq, 1 - sq, 1 + sq);
                tags[i].Set(i == 0 && v[0] != 0 ? "still going!" : $"{Mathf.Max(0, z[i]):0.0} m");
                tags[i].transform.localPosition = new Vector3(LaneX[i], 1.3f, z[i]);
                if (v[i] != 0 && Mu[i] > 0)
                {
                    var back = -Root.forward * Mathf.Sign(v[i]);
                    arrows[i].Show(buddies[i].position + Vector3.up * 0.45f + back * 0.45f, back, 0.35f + Mu[i] * 1.3f, 0.07f);
                }
                else arrows[i].Hide();
            }
            if (running && !anyMoving && Time.time > pushTime + 0.3f) { running = false; Finished(); }
        }

        void Finished()
        {
            Progress.Award("law1.try");
            float ice = z[1];
            if (ice >= GoldMin && ice <= GoldMax)
            {
                Say($"Bullseye! The ice buddy stopped at {ice:0.0} m, right in the gold zone. Same push, but sand stopped at only {z[3]:0.0} m because of friction!");
                Progress.Award("law1.gold");
            }
            else
                Say($"Everyone got the same push! Sand stopped at {z[3]:0.0} m, but ice slid {ice:0.0} m. Friction slows things down. Can you land the ice buddy in the GOLD zone? Try {(ice > GoldMax ? "less" : "more")} push power.");
        }

        public override string Readout() =>
            $"Push power: <color=#FFD23F>{power} / 5</color>  ({V0:0} m/s)\n" +
            $"<color=#C3B3FF>Space</color>   {(v[0] != 0 ? "still going!" : $"{Mathf.Max(0, z[0]):0.0} m")}\n" +
            $"<color=#8FE3FF>Ice</color>        {Mathf.Max(0, z[1]):0.0} m\n" +
            $"<color=#7EE08A>Grass</color>    {Mathf.Max(0, z[2]):0.0} m\n" +
            $"<color=#F5D38E>Sand</color>     {Mathf.Max(0, z[3]):0.0} m\n" +
            "<size=25>Goal: stop the ice buddy in the gold zone (9 - 11 m)</size>";
    }
}
