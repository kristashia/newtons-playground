using NewtonsPlayground.Core;
using NewtonsPlayground.UI;
using UnityEngine;

namespace NewtonsPlayground.World
{
    /// <summary>Newt, the friendly hovering robot guide.</summary>
    public sealed class Robot : MonoBehaviour
    {
        public static Robot Instance { get; private set; }

        static readonly string[] Facts =
        {
            "Isaac Newton was a scientist who lived over 300 years ago. He wrote three laws that explain how everything moves!",
            "A force is just a push or a pull. Kicking a ball is a force. So is pulling a wagon!",
            "Rockets use the 3rd law: they push hot gas down, and the gas pushes the rocket up into space!",
            "Friction is a force that slows things down when they rub together. That's why it's hard to slide on carpet.",
            "Mass is how much stuff is in something. A bowling ball has way more mass than a balloon.",
            "Try clicking the red apples on the big tree. Something fun happens!",
            "Seat belts protect you because of the 1st law: when a car stops, your body wants to keep going!",
        };

        Vector3 target;
        Transform body, head, armL, armR, eyes, antenna;
        int factIndex;

        public static Robot Create(Vector3 pos)
        {
            var go = new GameObject("Newt");
            go.transform.position = pos;
            var r = go.AddComponent<Robot>();
            Instance = r;
            r.target = pos;
            r.Build();
            return r;
        }

        void Build()
        {
            var white = Mat.Lit(Pal.White, 0.75f);
            var orange = Mat.Lit(Pal.Orange, 0.6f);
            var navy = Mat.Lit(Pal.Navy, 0.85f);
            var cyan = Mat.Glow(new Color(0.35f, 1f, 0.95f), 2.2f);

            body = new GameObject("Body").transform;
            body.SetParent(transform, false);
            Mat.Prim(PrimitiveType.Sphere, body, new Vector3(0, 0.75f, 0), new Vector3(0.64f, 0.72f, 0.58f), white);
            Mat.Prim(PrimitiveType.Cylinder, body, new Vector3(0, 0.68f, 0), new Vector3(0.66f, 0.05f, 0.6f), orange);
            Mat.Prim(PrimitiveType.Sphere, body, new Vector3(0, 0.86f, 0.27f), new Vector3(0.17f, 0.17f, 0.06f), Mat.Glow(Pal.Yellow, 1.8f));
            Mat.Prim(PrimitiveType.Sphere, body, new Vector3(0, 0.38f, 0), new Vector3(0.32f, 0.16f, 0.32f), navy);
            var jet = Fx.Disc(body, new Color(0.4f, 0.9f, 1f, 0.8f), 0.8f, 3);
            jet.transform.localPosition = new Vector3(0, 0.26f, 0);

            head = new GameObject("Head").transform;
            head.SetParent(body, false);
            head.localPosition = new Vector3(0, 1.36f, 0);
            Mat.Prim(PrimitiveType.Sphere, head, Vector3.zero, new Vector3(0.66f, 0.52f, 0.58f), white);
            Mat.Prim(PrimitiveType.Sphere, head, new Vector3(0, -0.01f, 0.14f), new Vector3(0.52f, 0.37f, 0.34f), navy);
            eyes = new GameObject("Eyes").transform;
            eyes.SetParent(head, false);
            foreach (int side in new[] { -1, 1 })
            {
                Mat.Prim(PrimitiveType.Sphere, eyes, new Vector3(side * 0.11f, 0.03f, 0.3f), new Vector3(0.1f, 0.12f, 0.04f), cyan);
                Mat.Prim(PrimitiveType.Cylinder, head, new Vector3(side * 0.33f, 0, 0), new Vector3(0.16f, 0.04f, 0.16f), orange, Quaternion.Euler(0, 0, 90));
            }
            Mat.Prim(PrimitiveType.Cube, eyes, new Vector3(0, -0.08f, 0.305f), new Vector3(0.11f, 0.025f, 0.02f), cyan);
            Mat.Prim(PrimitiveType.Cylinder, head, new Vector3(0, 0.32f, 0), new Vector3(0.025f, 0.1f, 0.025f), navy);
            antenna = Mat.Prim(PrimitiveType.Sphere, head, new Vector3(0, 0.44f, 0), Vector3.one * 0.11f, Mat.Glow(Pal.Coral, 2f)).transform;

            armL = Arm(-1, white, orange);
            armR = Arm(1, white, orange);

            var col = gameObject.AddComponent<CapsuleCollider>();
            col.center = new Vector3(0, 1.1f, 0); col.height = 1.9f; col.radius = 0.45f;
            gameObject.AddComponent<ClickTarget>().OnPress = () => Say(Facts[factIndex++ % Facts.Length]);
        }

        Transform Arm(int side, Material white, Material orange)
        {
            var pivot = new GameObject("Arm").transform;
            pivot.SetParent(body, false);
            pivot.localPosition = new Vector3(side * 0.34f, 0.95f, 0);
            Mat.Prim(PrimitiveType.Capsule, pivot, new Vector3(0, -0.2f, 0), new Vector3(0.13f, 0.2f, 0.13f), white);
            Mat.Prim(PrimitiveType.Sphere, pivot, new Vector3(0, -0.42f, 0), Vector3.one * 0.14f, orange);
            return pivot;
        }

        public void GoTo(Vector3 p) => target = p;

        public void Say(string text)
        {
            Hud.Instance?.Say(text);
            SoundFx.Play(SoundFx.Chirp, 0.5f, Random.Range(0.9f, 1.2f));
        }

        void Update()
        {
            transform.position = Vector3.Lerp(transform.position, target, Time.deltaTime * 1.5f);
            float t = Time.time;
            body.localPosition = new Vector3(0, 0.25f + Mathf.Sin(t * 2f) * 0.08f, 0);
            var viewer = View.Head;
            if (viewer)
            {
                var d = viewer.position - transform.position;
                d.y = 0;
                if (d.sqrMagnitude > 0.01f) transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.LookRotation(d), Time.deltaTime * 4f);
            }
            bool talking = Hud.Instance && Hud.Instance.Talking;
            armR.localRotation = Quaternion.Euler(0, 0, talking ? 140f + Mathf.Sin(t * 9f) * 25f : 12f + Mathf.Sin(t * 2f) * 5f);
            armL.localRotation = Quaternion.Euler(0, 0, -12f - Mathf.Sin(t * 2f) * 5f);
            eyes.localScale = new Vector3(1, Mathf.Repeat(t, 3.5f) < 0.12f ? 0.1f : 1f, 1);
            head.localRotation = Quaternion.Euler(Mathf.Sin(t * 1.3f) * 4f, 0, Mathf.Sin(t * 0.9f) * (talking ? 10f : 5f));
            antenna.localScale = Vector3.one * (0.11f + (talking ? Mathf.Abs(Mathf.Sin(t * 10f)) * 0.04f : 0));
        }
    }
}
