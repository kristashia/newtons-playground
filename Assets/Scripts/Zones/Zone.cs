using NewtonsPlayground.Core;
using NewtonsPlayground.Player;
using NewtonsPlayground.UI;
using NewtonsPlayground.World;
using UnityEngine;

namespace NewtonsPlayground.Zones
{
    /// <summary>A play zone. Local +Z points away from the plaza; the player stands at (0,0,-5.5).</summary>
    public abstract class Zone : MonoBehaviour
    {
        public const float Station = -6.8f;
        public int Index;
        public string Title, Subtitle, Intro;
        public Color Color;
        public QuizBoard Quiz;

        public Vector3 StationWorld => transform.TransformPoint(new Vector3(0, 0, Station));
        public float StationYaw => transform.eulerAngles.y;
        public Vector3 GuideWorld => transform.TransformPoint(new Vector3(-4.4f, 0, -4.3f));

        public abstract void Build();
        public abstract string Readout();

        protected Transform Root => transform;
        protected static Material M(Color c, float gloss = 0.4f) => Mat.Lit(c, gloss);
        protected static void Say(string s) => Robot.Instance?.Say(s);

        protected static float YawToward(Vector3 from, Vector3 to) => Mathf.Atan2(to.x - from.x, to.z - from.z) * Mathf.Rad2Deg;

        protected void Gate(string sign)
        {
            foreach (int side in new[] { -1, 1 })
            {
                for (int k = 0; k < 7; k++)
                    Mat.Prim(PrimitiveType.Cylinder, Root, new Vector3(side * 3.4f, 0.27f + k * 0.54f, -10.5f), new Vector3(0.36f, 0.27f, 0.36f), M(k % 2 == 0 ? Color : Color.white, 0.6f));
                Mat.Prim(PrimitiveType.Sphere, Root, new Vector3(side * 3.4f, 4.05f, -10.5f), Vector3.one * 0.6f, Mat.Glow(Pal.Yellow, 1.2f));
            }
            Label3D.Create(Root, sign, new Vector3(0, 4.1f, -10.5f), 0.55f, Color, Color.white, false, 48, 1150);
            var pad = Fx.Disc(Root, Color * 1.2f, 1.6f, 1, 0.18f);
            pad.transform.localPosition = new Vector3(0, 0.06f, Station);
        }

        protected void MakeQuiz(Vector3 localPos, string starId, QuizBoard.Q[] qs)
        {
            float yaw = YawToward(new Vector3(0, 0, Station), localPos);
            Quiz = QuizBoard.Create(Root, localPos, yaw, Color, starId, qs);
        }
    }

    /// <summary>Notices which zone the player is in and tells the HUD and the robot.</summary>
    public sealed class ZoneManager : MonoBehaviour
    {
        public Zone[] Zones;
        Zone current;
        bool started;

        void Update()
        {
            if (!Walker.Instance) return;
            var p = Walker.Instance.transform.position;
            Zone best = null;
            foreach (var z in Zones)
            {
                var l = z.transform.InverseTransformPoint(p);
                if (Mathf.Abs(l.x) < 10f && l.z > -11.5f && l.z < 28f) best = z;
            }
            if (best == current && started) return;
            started = true;
            current = best;
            if (best)
            {
                Hud.Instance.SetZone(best.Title, best.Subtitle, best.Color, best.Readout);
                Robot.Instance.GoTo(best.GuideWorld);
                Robot.Instance.Say(best.Intro);
                SoundFx.Play(SoundFx.Ding, 0.5f);
            }
            else
            {
                Hud.Instance.SetZone(null, null, Color.white, null);
                Robot.Instance.GoTo(p.magnitude > 16f ? p * 0.88f + Vector3.Cross(Vector3.up, p).normalized * 1.5f : new Vector3(2f, 0, -11.5f));
            }
        }
    }

    /// <summary>A board with a question and three big answer plates.</summary>
    public sealed class QuizBoard : MonoBehaviour
    {
        public struct Q
        {
            public string Text, Why;
            public string[] Answers;
            public int Correct;
            public Q(string text, int correct, string why, params string[] answers) { Text = text; Correct = correct; Why = why; Answers = answers; }
        }

        static readonly Color[] PlateColors = { Pal.H("#1FA3D6"), Pal.Pink, Pal.H("#F28A00") };
        Q[] qs;
        int index;
        string starId;
        Label3D header, question;
        readonly Label3D[] answers = new Label3D[3];
        readonly Transform[] plates = new Transform[3];
        readonly Material[] plateMats = new Material[3];
        int flash = -1; bool flashGood; float flashT;

        public int CurrentCorrect => index < qs.Length ? qs[index].Correct : -1;

        public static QuizBoard Create(Transform parent, Vector3 localPos, float yaw, Color color, string starId, Q[] qs)
        {
            var go = new GameObject("QuizBoard");
            go.transform.SetParent(parent, false);
            go.transform.SetLocalPositionAndRotation(localPos, Quaternion.Euler(0, yaw, 0));
            var b = go.AddComponent<QuizBoard>();
            b.qs = qs; b.starId = starId;
            var t = go.transform;
            Mat.Prim(PrimitiveType.Cube, t, new Vector3(0, 1.95f, 0), new Vector3(3.5f, 2.7f, 0.14f), Mat.Lit(color, 0.5f));
            Mat.Prim(PrimitiveType.Cube, t, new Vector3(0, 1.95f, -0.06f), new Vector3(3.2f, 2.4f, 0.06f), Mat.Lit(Pal.Cream, 0.2f));
            foreach (int side in new[] { -1, 1 })
                Mat.Prim(PrimitiveType.Cylinder, t, new Vector3(side * 1.4f, 0.32f, 0), new Vector3(0.12f, 0.32f, 0.12f), Mat.Lit(Pal.Navy, 0.4f));
            b.header = Label3D.Create(t, "QUIZ TIME!", new Vector3(0, 3.35f, -0.12f), 0.3f, Pal.Yellow, Pal.Navy, false);
            b.question = Label3D.Create(t, "", new Vector3(0, 2.72f, -0.11f), 0.16f, Color.clear, Pal.Navy, false, 48, 1350);
            for (int i = 0; i < 3; i++)
            {
                float y = 2.05f - i * 0.52f;
                b.plateMats[i] = new Material(Mat.Lit(PlateColors[i], 0.6f));
                var plate = Mat.Prim(PrimitiveType.Cube, t, new Vector3(0, y, -0.12f), new Vector3(2.8f, 0.42f, 0.08f), b.plateMats[i]);
                plate.AddComponent<BoxCollider>();
                int idx = i;
                plate.AddComponent<ClickTarget>().OnPress = () => b.Answer(idx);
                b.plates[i] = plate.transform;
                b.answers[i] = Label3D.Create(t, "", new Vector3(0, y, -0.18f), 0.16f, Color.clear, Color.white, false, 48, 1150);
            }
            b.Show();
            return b;
        }

        public void Answer(int i)
        {
            if (index >= qs.Length) { index = 0; Show(); return; }
            var q = qs[index];
            flash = i; flashT = 1f;
            if (i == q.Correct)
            {
                flashGood = true;
                SoundFx.Play(SoundFx.Ding, 0.8f);
                Robot.Instance?.Say("Yes, that's right! " + q.Why);
                index++;
                if (index >= qs.Length) Progress.Award(starId);
                Invoke(nameof(Show), 1.1f);
            }
            else
            {
                flashGood = false;
                SoundFx.Play(SoundFx.Buzz, 0.6f);
                Robot.Instance?.Say("Hmm, not quite. Think about what you saw, and try again!");
            }
        }

        void Show()
        {
            if (index >= qs.Length)
            {
                header.Set("ALL DONE!");
                question.Set("Great job! You answered every question.\nClick a button to play again.");
                for (int i = 0; i < 3; i++) answers[i].Set(i == 1 ? "Play again" : "");
                return;
            }
            var q = qs[index];
            header.Set($"QUIZ  {index + 1} / {qs.Length}");
            question.Set(q.Text);
            for (int i = 0; i < 3; i++) answers[i].Set(q.Answers[i]);
        }

        void Update()
        {
            if (flash < 0) return;
            flashT = Mathf.MoveTowards(flashT, 0, Time.deltaTime * 1.5f);
            var c = flashGood ? Pal.Mint : Pal.Coral;
            plateMats[flash].SetColor("_EmissionColor", c * flashT * 1.5f);
            plates[flash].localScale = new Vector3(2.8f, 0.42f, 0.08f) * (1f + Mathf.Sin(flashT * Mathf.PI * 4) * 0.04f);
            if (flashT <= 0) flash = -1;
        }
    }
}
