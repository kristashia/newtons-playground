using System.Collections.Generic;
using NewtonsPlayground.Core;
using UnityEngine;
using UnityEngine.UI;

namespace NewtonsPlayground.UI
{
    /// <summary>Kid-friendly overlay: star counter, zone banner, robot speech bubble, lab meter, celebrations and sticker book.</summary>
    public sealed class Hud : UiScreen
    {
        public static Hud Instance { get; private set; }
        static readonly Color Panel = new Color(0.17f, 0.18f, 0.26f, 0.88f);

        Text starText, zoneTitle, zoneSub, speech, readout, toastText, celebTitle, celebSub;
        Image zoneBanner, celebStar, reticle, starIcon, eyeL, eyeR;
        RectTransform speechGroup, celebGroup, toastGroup, readoutGroup, book;
        readonly List<(Image medal, Text count)> medals = new();
        string speechFull = "";
        float speechStart, speechUntil, toastUntil, celebUntil, celebStart, starPulse;
        readonly Queue<(string, string, Color)> celebQueue = new();
        System.Func<string> readoutSource;

        public bool Talking => speechGroup.gameObject.activeSelf && Time.time < speechUntil;
        public bool BookOpen => book.gameObject.activeSelf;

        public static Hud Create(Transform head)
        {
            var go = new GameObject("Hud", typeof(RectTransform));
            var h = go.AddComponent<Hud>();
            Instance = h;
            h.Head = head;
            h.BuildScreen(5);
            h.Build();
            Progress.Changed += h.RefreshStars;
            return h;
        }

        protected override void OnDestroy() { base.OnDestroy(); Progress.Changed -= RefreshStars; }

        static Vector2 C => new Vector2(0.5f, 0.5f);

        void Build()
        {
            var sp = WorldUI.Panel("Stars", Root, new Vector2(0, 1), new Vector2(0, 1), new Vector2(30, -30), new Vector2(300, 116), Panel);
            starIcon = WorldUI.Icon(sp.transform, WorldUI.Star, new Vector2(0, 0.5f), new Vector2(66, 2), new Vector2(96, 96), Pal.Yellow);
            starText = WorldUI.Text(sp.rectTransform, 56, TextAnchor.MiddleLeft, new Vector2(0.4f, 0), Vector2.one, FontStyle.Bold);

            zoneBanner = WorldUI.Panel("Zone", Root, new Vector2(0.5f, 1), new Vector2(0.5f, 1), new Vector2(0, -30), new Vector2(720, 124), Pal.Sky);
            zoneTitle = WorldUI.Text(zoneBanner.rectTransform, 44, TextAnchor.UpperCenter, Vector2.zero, Vector2.one, FontStyle.Bold);
            zoneSub = WorldUI.Text(zoneBanner.rectTransform, 28, TextAnchor.LowerCenter, Vector2.zero, Vector2.one);

            var tp = WorldUI.Panel("Toast", Root, new Vector2(0.5f, 1), new Vector2(0.5f, 1), new Vector2(0, -180), new Vector2(1150, 84), Panel);
            toastGroup = tp.rectTransform;
            toastText = WorldUI.Text(tp.rectTransform, 34, TextAnchor.MiddleCenter, Vector2.zero, Vector2.one, FontStyle.Bold);

            speechGroup = WorldUI.Rect("Speech", Root, Vector2.zero, Vector2.zero, new Vector2(30, 30), new Vector2(1260, 200));
            var avatar = WorldUI.Icon(speechGroup, WorldUI.Circle, Vector2.zero, new Vector2(95, 100), new Vector2(184, 184), Pal.Sky);
            WorldUI.Icon(avatar.transform, WorldUI.Circle, C, Vector2.zero, new Vector2(170, 170), Color.white);
            var face = WorldUI.Panel("Face", avatar.transform, C, C, new Vector2(0, -2), new Vector2(128, 96), Pal.Navy, 0.7f);
            var cyan = new Color(0.4f, 1f, 0.95f);
            eyeL = WorldUI.Icon(face.transform, WorldUI.Circle, C, new Vector2(-28, 10), new Vector2(32, 34), cyan);
            eyeR = WorldUI.Icon(face.transform, WorldUI.Circle, C, new Vector2(28, 10), new Vector2(32, 34), cyan);
            WorldUI.Panel("Smile", face.transform, C, C, new Vector2(0, -24), new Vector2(48, 12), cyan, 0.25f);
            var antenna = WorldUI.Icon(avatar.transform, WorldUI.Circle, new Vector2(0.5f, 1), new Vector2(0, 8), new Vector2(34, 34), Pal.Coral);
            antenna.transform.SetAsFirstSibling();

            var bubble = WorldUI.Panel("Bubble", speechGroup, Vector2.zero, Vector2.zero, new Vector2(210, 12), new Vector2(1040, 180), new Color(1, 1, 1, 0.97f));
            var tag = WorldUI.Panel("Name", bubble.transform, new Vector2(0, 1), new Vector2(0, 0.5f), new Vector2(34, 0), new Vector2(150, 48), Pal.Coral, 0.6f);
            var nt = WorldUI.Text(tag.rectTransform, 28, TextAnchor.MiddleCenter, Vector2.zero, Vector2.one, FontStyle.Bold);
            nt.rectTransform.offsetMin = nt.rectTransform.offsetMax = Vector2.zero;
            nt.text = "NEWT";
            speech = WorldUI.Text(bubble.rectTransform, 33, TextAnchor.MiddleLeft, Vector2.zero, Vector2.one);
            speech.rectTransform.offsetMin = new Vector2(36, 14); speech.rectTransform.offsetMax = new Vector2(-30, -26);
            speech.color = Pal.Navy;
            speech.GetComponent<Shadow>().enabled = false;

            var rp = WorldUI.Panel("Readout", Root, new Vector2(1, 1), new Vector2(1, 1), new Vector2(-30, -30), new Vector2(560, 380), Panel);
            readoutGroup = rp.rectTransform;
            var rtp = WorldUI.Panel("Title", rp.transform, new Vector2(0.5f, 1), new Vector2(0.5f, 1), new Vector2(0, -16), new Vector2(524, 58), Pal.Yellow, 0.6f);
            var rtt = WorldUI.Text(rtp.rectTransform, 30, TextAnchor.MiddleCenter, Vector2.zero, Vector2.one, FontStyle.Bold);
            rtt.rectTransform.offsetMin = rtt.rectTransform.offsetMax = Vector2.zero;
            rtt.text = "LAB METER"; rtt.color = Pal.Navy; rtt.GetComponent<Shadow>().enabled = false;
            readout = WorldUI.Text(rp.rectTransform, 31, TextAnchor.UpperLeft, Vector2.zero, Vector2.one);
            readout.rectTransform.offsetMin = new Vector2(28, 14); readout.rectTransform.offsetMax = new Vector2(-24, -92);
            readout.lineSpacing = 1.1f;

            celebGroup = WorldUI.Rect("Celebrate", Root, C, C, new Vector2(0, 40), new Vector2(900, 560));
            WorldUI.Icon(celebGroup, WorldUI.Circle, new Vector2(0.5f, 1), new Vector2(0, -160), new Vector2(400, 400), new Color(1, 1, 1, 0.3f));
            celebStar = WorldUI.Icon(celebGroup, WorldUI.Star, new Vector2(0.5f, 1), new Vector2(0, -160), new Vector2(300, 300), Pal.Yellow);
            var cp = WorldUI.Panel("Plate", celebGroup, new Vector2(0.5f, 0), new Vector2(0.5f, 0), Vector2.zero, new Vector2(880, 210), Panel);
            celebTitle = WorldUI.Text(cp.rectTransform, 66, TextAnchor.UpperCenter, Vector2.zero, Vector2.one, FontStyle.Bold);
            celebTitle.color = Pal.Yellow;
            celebSub = WorldUI.Text(cp.rectTransform, 40, TextAnchor.LowerCenter, Vector2.zero, Vector2.one);

            reticle = WorldUI.Icon(Root, WorldUI.Circle, C, Vector2.zero, new Vector2(24, 24), new Color(1, 1, 1, 0.9f));
            WorldUI.Icon(reticle.transform, WorldUI.Circle, C, Vector2.zero, new Vector2(12, 12), Pal.Coral);

            BuildBook();
            SetZone(null, null, Color.white, null);
            speechGroup.gameObject.SetActive(false);
            toastGroup.gameObject.SetActive(false);
            celebGroup.gameObject.SetActive(false);
            RefreshStars();
        }

        void BuildBook()
        {
            book = WorldUI.Rect("StickerBook", Root, C, C, Vector2.zero, new Vector2(1560, 880));
            var paper = WorldUI.Panel("Paper", book, C, C, Vector2.zero, new Vector2(1560, 880), Pal.Cream);
            var head = WorldUI.Panel("Head", paper.transform, new Vector2(0.5f, 1), new Vector2(0.5f, 0.5f), new Vector2(0, -10), new Vector2(760, 120), Pal.Coral);
            var title = WorldUI.Text(head.rectTransform, 64, TextAnchor.MiddleCenter, Vector2.zero, Vector2.one, FontStyle.Bold);
            title.text = "My Sticker Book";
            string[] names = { Progress.Badges[0], Progress.Badges[1], Progress.Badges[2], "Newton Master" };
            for (int i = 0; i < 4; i++)
            {
                float x = -555 + i * 370;
                var medal = WorldUI.Icon(paper.transform, WorldUI.Circle, C, new Vector2(x, 90), new Vector2(270, 270), Color.gray);
                WorldUI.Icon(medal.transform, WorldUI.Circle, C, Vector2.zero, new Vector2(230, 230), new Color(1, 1, 1, 0.35f));
                WorldUI.Icon(medal.transform, WorldUI.Star, C, new Vector2(0, 2), new Vector2(170, 170), Color.white);
                var label = WorldUI.Rect("Name", paper.transform, C, C, new Vector2(x, -110), new Vector2(360, 80));
                var lt = WorldUI.Text(label, 36, TextAnchor.MiddleCenter, Vector2.zero, Vector2.one, FontStyle.Bold);
                lt.text = names[i]; lt.color = Pal.Navy; lt.GetComponent<Shadow>().enabled = false;
                var cr = WorldUI.Rect("Count", paper.transform, C, C, new Vector2(x, -170), new Vector2(360, 60));
                var ct = WorldUI.Text(cr, 32, TextAnchor.MiddleCenter, Vector2.zero, Vector2.one);
                ct.color = Pal.Navy; ct.GetComponent<Shadow>().enabled = false;
                medals.Add((medal, ct));
            }
            var foot = WorldUI.Rect("Foot", paper.transform, new Vector2(0.5f, 0), C, new Vector2(0, 110), new Vector2(1400, 120));
            var ft = WorldUI.Text(foot, 34, TextAnchor.MiddleCenter, Vector2.zero, Vector2.one);
            ft.color = Pal.Navy; ft.GetComponent<Shadow>().enabled = false;
            ft.text = "Collect 3 stars in a zone to earn its badge. Find all 9 stars to become a Newton Master!";
            book.gameObject.SetActive(false);
        }

        public void ToggleBook(bool? open = null)
        {
            bool show = open ?? !BookOpen;
            book.gameObject.SetActive(show);
            if (!show) return;
            Color[] cols = { Pal.Sky, Pal.Coral, Pal.Mint, Pal.Purple };
            for (int i = 0; i < 4; i++)
            {
                int have = i < 3 ? Progress.ZoneCount(i) : Progress.Count;
                int need = i < 3 ? 3 : Progress.Total;
                medals[i].medal.color = have >= need ? cols[i] : new Color(0.75f, 0.75f, 0.78f);
                medals[i].count.text = $"{have} / {need} stars";
            }
            SoundFx.Play(SoundFx.Pop, 0.6f);
        }

        void RefreshStars() { starText.text = $"{Progress.Count} / {Progress.Total}"; starPulse = 1f; }

        public void SetZone(string title, string sub, Color color, System.Func<string> readoutFn)
        {
            zoneBanner.gameObject.SetActive(title != null);
            if (title != null) { zoneBanner.color = color; zoneTitle.text = title; zoneSub.text = sub; }
            readoutSource = readoutFn;
            readoutGroup.gameObject.SetActive(readoutFn != null);
        }

        public void Say(string text)
        {
            speechFull = text;
            speechStart = Time.time;
            speechUntil = Time.time + 3.5f + text.Length * 0.06f;
            speechGroup.gameObject.SetActive(true);
        }

        public void Toast(string text, float seconds = 3f)
        {
            toastText.text = text;
            toastUntil = Time.time + seconds;
            toastGroup.gameObject.SetActive(true);
        }

        public void Celebrate(string title, string sub, Color color) => celebQueue.Enqueue((title, sub, color));

        void Update()
        {
            if (GameInput.Menu.WasPressedThisFrame() || (BookOpen && GameInput.Confirm.WasPressedThisFrame())) ToggleBook();

            if (readoutSource != null)
            {
                string s = readoutSource();
                readout.text = s;
                int lines = 1;
                foreach (char ch in s) if (ch == '\n') lines++;
                readoutGroup.sizeDelta = new Vector2(560, 120 + lines * 38);
            }

            bool handheld = GameInput.Mode == ControlMode.Handheld;
            readoutGroup.anchoredPosition = new Vector2(-30, handheld ? -190 : -30);
            speechGroup.anchoredPosition = new Vector2(handheld ? 400 : 30, 30);
            speechGroup.localScale = Vector3.one * (handheld ? 0.88f : 1f);

            if (speechGroup.gameObject.activeSelf)
            {
                int n = Mathf.Min(speechFull.Length, (int)((Time.time - speechStart) * 55f));
                speech.text = speechFull.Substring(0, n);
                if (Time.time > speechUntil) speechGroup.gameObject.SetActive(false);
                float blink = Mathf.Repeat(Time.time, 3.2f) < 0.12f ? 0.15f : 1f;
                eyeL.rectTransform.localScale = eyeR.rectTransform.localScale = new Vector3(1, blink, 1);
            }

            if (toastGroup.gameObject.activeSelf && Time.time > toastUntil) toastGroup.gameObject.SetActive(false);

            if (Time.time > celebUntil)
            {
                if (celebQueue.Count > 0)
                {
                    var (t, s, c) = celebQueue.Dequeue();
                    celebTitle.text = t; celebSub.text = s; celebStar.color = c;
                    celebUntil = Time.time + 2.8f; celebStart = Time.time;
                    celebGroup.gameObject.SetActive(true);
                }
                else if (celebGroup.gameObject.activeSelf) celebGroup.gameObject.SetActive(false);
            }
            if (celebGroup.gameObject.activeSelf)
            {
                float k = Time.time - celebStart;
                float sc = k < 0.4f ? EaseOutBack(k / 0.4f) : 1f + Mathf.Sin(k * 4f) * 0.03f;
                celebGroup.localScale = Vector3.one * sc;
                celebStar.rectTransform.localRotation = Quaternion.Euler(0, 0, Mathf.Sin(k * 3f) * 10f);
            }

            starPulse = Mathf.MoveTowards(starPulse, 0, Time.deltaTime * 1.5f);
            starIcon.rectTransform.localScale = Vector3.one * (1 + starPulse * 0.45f);
            starIcon.rectTransform.localRotation = Quaternion.Euler(0, 0, Mathf.Sin(Time.time * 1.5f) * 8f);
            reticle.gameObject.SetActive(GameInput.Mode != ControlMode.Desktop && !BookOpen);
        }

        static float EaseOutBack(float x)
        {
            const float c1 = 1.70158f, c3 = c1 + 1;
            return 1 + c3 * Mathf.Pow(x - 1, 3) + c1 * Mathf.Pow(x - 1, 2);
        }
    }
}
