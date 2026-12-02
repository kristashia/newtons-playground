using NewtonsPlayground.Core;
using UnityEngine;

namespace NewtonsPlayground.Zones
{
    /// <summary>Law 3: a balloon rocket on a string, and a skater who throws balls. Every push gets an equal push back.</summary>
    public sealed class ReactionZone : Zone
    {
        const float StringLen = 14f, FlagZ = 12f, BalloonX = -2.6f, StringY = 1.75f, Drag = 3f;
        static readonly string[] BallNames = { "Tennis ball", "Soccer ball", "Bowling ball" };
        static readonly float[] BallMass = { 0.06f, 0.45f, 5f }, BallSpeed = { 12f, 9f, 4f }, BallSize = { 0.16f, 0.3f, 0.32f };
        static readonly Color[] BallCol = { Pal.H("#D7F542"), Color.white, Pal.Purple };
        const float SkaterMass = 25f, SkateX = 2.6f, Roll = 0.25f, SkateStart = 5f;

        int air, ballType = 2;
        float bz, bv, flightStart, lastFlight, flightAir, sz = SkateStart, sv, lastRoll, arrowsUntil;
        bool flying, ballFlying, rolling;
        Transform balloon, balloonBody, skater, skaterBody, ball;
        Material ballMat;
        ParticleSystem jet;
        Arrow actA, reaA, throwA, pushA;
        Label3D airLabel, ballLabel;
        Vector3 ballPos, ballVel;
        float squash;

        public override void Build()
        {
            Index = 2;
            Color = Pal.Mint;
            Title = "LAW 3 · BALLOON LAUNCH";
            Subtitle = "Every push has an equal push back!";
            Intro = "Welcome to Balloon Launch! Newton's 3rd law: when you push on something, it pushes back on you just as hard. Pump up the balloon and let it go, or throw a ball from the skateboard!";
            Gate("LAW 3 · BALLOON LAUNCH");

            Mat.Prim(PrimitiveType.Cube, Root, new Vector3(0, 0.03f, 6.5f), new Vector3(9.6f, 0.06f, 17f), M(Pal.H("#FFF0D6"), 0.3f));
            for (int k = 0; k < 8; k++)
                Mat.Prim(PrimitiveType.Cube, Root, new Vector3(BalloonX, 0.065f, k * 2f), new Vector3(2.2f, 0.01f, 0.08f), M(Pal.H("#F7C6D9"), 0.3f));
            foreach (float zz in new[] { -0.4f, StringLen })
            {
                Mat.Prim(PrimitiveType.Cylinder, Root, new Vector3(BalloonX, StringY / 2, zz), new Vector3(0.18f, StringY / 2 + 0.05f, 0.18f), M(Pal.Purple, 0.6f));
                Mat.Prim(PrimitiveType.Sphere, Root, new Vector3(BalloonX, StringY + 0.12f, zz), Vector3.one * 0.3f, M(Pal.Yellow, 0.6f));
            }
            Mat.Prim(PrimitiveType.Cylinder, Root, new Vector3(BalloonX, StringY, StringLen / 2 - 0.2f), new Vector3(0.015f, StringLen / 2 + 0.2f, 0.015f), M(Color.white, 0.4f), Quaternion.Euler(90, 0, 0));
            for (int m = 4; m <= 12; m += 4)
                Label3D.Create(Root, $"{m} m", new Vector3(BalloonX - 1.45f, 0.5f, m), 0.18f, Pal.Navy, Color.white);
            Mat.Prim(PrimitiveType.Cylinder, Root, new Vector3(BalloonX + 1.1f, 1.4f, FlagZ), new Vector3(0.07f, 1.4f, 0.07f), M(Color.white, 0.5f));
            Mat.Prim(PrimitiveType.Cube, Root, new Vector3(BalloonX + 1.1f, 2.5f, FlagZ - 0.4f), new Vector3(0.03f, 0.5f, 0.8f), M(Pal.Yellow, 0.4f));
            Label3D.Create(Root, "FLAG  12 m", new Vector3(BalloonX + 1.1f, 3.15f, FlagZ), 0.2f, Pal.Yellow, Pal.Navy);

            balloon = new GameObject("BalloonRig").transform;
            balloon.SetParent(Root, false);
            Mat.Prim(PrimitiveType.Cylinder, balloon, Vector3.zero, new Vector3(0.06f, 0.2f, 0.06f), M(Pal.Yellow, 0.6f), Quaternion.Euler(90, 0, 0));
            Mat.Prim(PrimitiveType.Cube, balloon, new Vector3(0, -0.1f, 0), new Vector3(0.05f, 0.2f, 0.12f), M(Color.white, 0.3f));
            balloonBody = new GameObject("Balloon").transform;
            balloonBody.SetParent(balloon, false);
            Mat.Prim(PrimitiveType.Sphere, balloonBody, Vector3.zero, new Vector3(1f, 1f, 1.3f), M(Pal.Pink, 0.95f));
            Mat.Prim(PrimitiveType.Sphere, balloonBody, new Vector3(0, 0, -0.68f), new Vector3(0.2f, 0.2f, 0.12f), M(Pal.Pink * 0.8f + new Color(0, 0, 0, 1), 0.5f));
            jet = Fx.Particles("Air", balloon, new Color(0.9f, 0.97f, 1f, 0.7f), 200);
            jet.transform.localRotation = Quaternion.Euler(0, 180, 0);
            var main = jet.main;
            main.loop = true;
            main.startLifetime = new ParticleSystem.MinMaxCurve(0.3f, 0.6f);
            main.startSpeed = new ParticleSystem.MinMaxCurve(2f, 4f);
            main.startSize = new ParticleSystem.MinMaxCurve(0.08f, 0.22f);
            var shape = jet.shape; shape.shapeType = ParticleSystemShapeType.Cone; shape.angle = 18f; shape.radius = 0.03f;
            var col = jet.colorOverLifetime; col.enabled = true;
            col.color = new Gradient
            {
                colorKeys = new[] { new GradientColorKey(Color.white, 0), new GradientColorKey(Color.white, 1) },
                alphaKeys = new[] { new GradientAlphaKey(0.8f, 0), new GradientAlphaKey(0, 1) },
            };
            actA = Arrow.Create(Root, Pal.Orange, "ACTION: balloon pushes air back");
            reaA = Arrow.Create(Root, Pal.Mint, "REACTION: air pushes balloon forward");

            Mat.Prim(PrimitiveType.Cube, Root, new Vector3(SkateX, 0.07f, 6f), new Vector3(2.4f, 0.02f, 14f), M(Pal.H("#CDE7FF"), 0.4f));
            for (int k = 0; k < 7; k++)
                Mat.Prim(PrimitiveType.Cube, Root, new Vector3(SkateX, 0.085f, k * 2f), new Vector3(2.4f, 0.01f, 0.08f), M(Color.white, 0.3f));
            skater = new GameObject("Skater").transform;
            skater.SetParent(Root, false);
            Mat.Prim(PrimitiveType.Cube, skater, new Vector3(0, 0.16f, 0), new Vector3(0.6f, 0.06f, 1.1f), M(Pal.Coral, 0.6f));
            foreach (int side in new[] { -1, 1 })
            foreach (int end in new[] { -1, 1 })
                Mat.Prim(PrimitiveType.Cylinder, skater, new Vector3(side * 0.22f, 0.07f, end * 0.38f), new Vector3(0.14f, 0.05f, 0.14f), M(Pal.Yellow, 0.6f), Quaternion.Euler(0, 0, 90));
            var bud = Shapes.Buddy(skater, new Vector3(0, 0.19f, 0), Pal.Purple, 0.9f);
            skaterBody = bud.Find("Body");
            foreach (int side in new[] { -1, 1 })
                Mat.Prim(PrimitiveType.Capsule, bud, new Vector3(side * 0.38f, 0.5f, 0.22f), new Vector3(0.12f, 0.2f, 0.12f), M(Pal.Purple, 0.5f), Quaternion.Euler(70, 0, side * -20f));
            ballMat = new Material(M(BallCol[ballType], 0.7f));
            ball = Mat.Prim(PrimitiveType.Sphere, Root, Vector3.zero, Vector3.one, ballMat).transform;
            throwA = Arrow.Create(Root, Pal.Orange, "ACTION: push on ball");
            pushA = Arrow.Create(Root, Pal.Mint, "REACTION: push on you");

            Button3D.Create(Root, new Vector3(-3.3f, 0, -3.4f), "PUMP", Pal.Pink, 0.5f, Pump);
            Button3D.Create(Root, new Vector3(-1.9f, 0, -3.4f), "LET GO!", Pal.Coral, 0.5f, Release);
            Button3D.Create(Root, new Vector3(1.9f, 0, -3.4f), "BALL", Pal.Purple, 0.5f, () => SetBall(ballType + 1));
            Button3D.Create(Root, new Vector3(3.3f, 0, -3.4f), "THROW!", Pal.Mint, 0.5f, Throw);
            airLabel = Label3D.Create(Root, "", new Vector3(-2.6f, 2.15f, -3.4f), 0.2f, Pal.Pink, Color.white);
            ballLabel = Label3D.Create(Root, "", new Vector3(2.6f, 2.15f, -3.4f), 0.2f, Pal.Purple, Color.white);

            MakeQuiz(new Vector3(7f, 0, -1.8f), "law3.quiz", new[]
            {
                new QuizBoard.Q("The balloon pushes air backward. What pushes the balloon forward?", 0,
                    "The air pushes back on the balloon. Action and reaction!", "The air it pushed", "The wind outside", "Magic"),
                new QuizBoard.Q("You throw a heavy ball forward from a skateboard. You roll...", 1,
                    "The ball pushes back on you, so you roll backward.", "Forward", "Backward", "Nowhere"),
                new QuizBoard.Q("When you push on a wall, the wall...", 0,
                    "The wall pushes back on you just as hard. That's the 3rd law!", "Pushes back on you", "Does nothing", "Falls over"),
            });
            SetBall(2);
            ResetBalloon();
        }

        void ResetBalloon()
        {
            flying = false;
            bz = 0; bv = 0;
            air = 0;
            jet.Stop();
            UpdateAirLabel();
        }

        void UpdateAirLabel() => airLabel.Set($"Air: {air} / 5");

        public void Pump()
        {
            if (flying) return;
            if (bz > 0.01f) { bz = 0; air = 0; }
            air = Mathf.Min(5, air + 1);
            squash = 1f;
            SoundFx.Play(SoundFx.Squeak, 0.6f, 0.8f + air * 0.12f);
            UpdateAirLabel();
        }

        public void Release()
        {
            if (flying) return;
            if (air == 0) { Say("Pump some air into the balloon first! Press PUMP a few times."); return; }
            float d = 0.55f * air * air;
            bv = Mathf.Sqrt(2f * Drag * d);
            flightAir = air;
            flying = true;
            flightStart = bz = 0;
            jet.Play();
            SoundFx.Play(SoundFx.Whoosh, 0.9f, 1.3f);
            SoundFx.Play(SoundFx.Rocket, 0.4f, 1.6f);
        }

        public void SetBall(int t)
        {
            if (ballFlying) return;
            ballType = (t + 3) % 3;
            ballMat.SetColor("_BaseColor", BallCol[ballType]);
            ball.localScale = Vector3.one * BallSize[ballType];
            ballLabel.Set($"{BallNames[ballType]}  {BallMass[ballType]:0.##} kg");
        }

        public void Throw()
        {
            if (ballFlying || rolling) return;
            ballFlying = true;
            float sp = BallSpeed[ballType];
            ballPos = new Vector3(SkateX, 0.95f, sz + 0.6f);
            ballVel = new Vector3(0, sp * Mathf.Sin(20f * Mathf.Deg2Rad), sp * Mathf.Cos(20f * Mathf.Deg2Rad));
            sv = -BallMass[ballType] * sp / SkaterMass;
            rolling = true;
            squash = 1f;
            arrowsUntil = Time.time + 1.3f;
            SoundFx.Play(SoundFx.Whoosh, 0.6f);
            SoundFx.Play(SoundFx.Boing, 0.35f, 0.8f);
        }

        void Update()
        {
            float dt = Time.deltaTime;
            squash = Mathf.MoveTowards(squash, 0, dt * 2.5f);
            float sq = Mathf.Sin(squash * Mathf.PI * 3) * squash * 0.2f;

            // balloon
            float size = flying ? Mathf.Lerp(0.25f + flightAir * 0.13f, 0.25f, Mathf.Clamp01(bz / Mathf.Max(0.01f, 0.55f * flightAir * flightAir))) : 0.25f + air * 0.13f;
            if (flying)
            {
                bv = Mathf.Max(0, bv - Drag * dt);
                bz += bv * dt;
                if (bz >= StringLen - 0.6f) { bz = StringLen - 0.6f; bv = 0; }
                var em = jet.emission; em.rateOverTime = 20f + bv * 25f;
                if (bv <= 0f) { flying = false; jet.Stop(); lastFlight = bz; air = 0; UpdateAirLabel(); BalloonDone(); }
            }
            balloon.localPosition = new Vector3(BalloonX, StringY, bz);
            balloonBody.localPosition = new Vector3(0, -size * 0.55f - 0.05f, 0);
            balloonBody.localScale = Vector3.one * size * (1 + (flying ? 0 : sq));
            balloonBody.localRotation = flying ? Quaternion.Euler(Mathf.Sin(Time.time * 25f) * 6f, Mathf.Sin(Time.time * 19f) * 8f, 0) : Quaternion.identity;
            jet.transform.localPosition = new Vector3(0, -size * 0.55f - 0.05f, -size * 0.7f);
            if (flying && bv > 0.2f)
            {
                var c = balloonBody.position;
                float len = 0.6f + bv * 0.15f;
                actA.Show(c - Root.forward * (size * 0.7f + 0.15f) + Vector3.up * 0.0f, -Root.forward, len);
                reaA.Show(c + Root.forward * (size * 0.7f + 0.15f) + Vector3.up * 0.0f, Root.forward, len);
            }
            else { actA.Hide(); reaA.Hide(); }

            // skater
            if (rolling)
            {
                sv = Mathf.MoveTowards(sv, 0, Roll * dt);
                sz += sv * dt;
                if (sv == 0) { rolling = false; lastRoll = SkateStart - sz; }
            }
            skater.localPosition = new Vector3(SkateX, 0, sz);
            skaterBody.localScale = new Vector3(1 + sq, 1 - sq, 1 + sq);
            if (ballFlying)
            {
                ballVel.y -= 9.81f * dt;
                ballPos += ballVel * dt;
                float r = BallSize[ballType] / 2f;
                if (ballPos.y < r + 0.08f)
                {
                    ballPos.y = r + 0.08f;
                    if (ballVel.y < -1f) { ballVel.y = -ballVel.y * 0.45f; ballVel.z *= 0.7f; SoundFx.Play(SoundFx.Pop, 0.4f, 0.8f); }
                    else { ballVel.y = 0; ballVel.z = Mathf.MoveTowards(ballVel.z, 0, 3f * dt); }
                }
                if (ballPos.z > 13f) { ballPos.z = 13f; ballVel.z = -Mathf.Abs(ballVel.z) * 0.3f; }
                if (Mathf.Abs(ballVel.z) < 0.05f && ballVel.y == 0 && !rolling) { ballFlying = false; ThrowDone(); }
                ball.localPosition = ballPos;
            }
            else
            {
                ball.localPosition = new Vector3(SkateX, 0.95f, sz + 0.6f);
            }
            if (Time.time < arrowsUntil)
            {
                float len = 1.1f;
                throwA.Show(Root.TransformPoint(new Vector3(SkateX + 0.5f, 1.35f, sz + 0.5f)), Root.forward, len);
                pushA.Show(Root.TransformPoint(new Vector3(SkateX + 0.5f, 1.35f, sz - 0.5f)), -Root.forward, len);
            }
            else { throwA.Hide(); pushA.Hide(); }
        }

        void BalloonDone()
        {
            Progress.Award("law3.try");
            if (lastFlight >= FlagZ - 0.05f)
            {
                Say($"Zoom! The balloon flew {lastFlight:0.0} m and reached the flag! More air pushed out the back means a bigger push forward.");
                Progress.Award("law3.flag");
            }
            else Say($"The balloon flew {lastFlight:0.0} m. The air rushes out the back, and the air pushes the balloon forward. Pump in more air to reach the flag!");
        }

        void ThrowDone()
        {
            Progress.Award("law3.try");
            string what = ballType == 2 ? "The heavy bowling ball pushed you back a lot!" : ballType == 1 ? "The soccer ball pushed you back a tiny bit." : "The tennis ball is so light you barely moved!";
            Say($"You pushed the ball forward, and the ball pushed you backward {lastRoll:0.00} m. {what} Try a different ball!");
            sz = SkateStart;
        }

        public override string Readout() =>
            $"Balloon air: <color=#FFD23F>{air} / 5</color>\n" +
            $"Balloon flew: {(flying ? bz : lastFlight):0.0} m  <size=25>(flag at 12 m)</size>\n" +
            $"Ball: <color=#FFD23F>{BallNames[ballType]}</color> ({BallMass[ballType]:0.##} kg)\n" +
            $"You rolled back: {(rolling ? SkateStart - sz : lastRoll):0.00} m\n" +
            "<size=25>Every push has an equal and opposite push back!</size>";
    }
}
