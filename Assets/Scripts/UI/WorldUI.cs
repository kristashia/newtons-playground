using System.Collections.Generic;
using NewtonsPlayground.Core;
using UnityEngine;
using UnityEngine.UI;

namespace NewtonsPlayground.UI
{
    /// <summary>UI building blocks: rounded panels, icons and text with procedurally generated sprites.</summary>
    public static class WorldUI
    {
        static Font font;
        static Sprite rounded, circle, star;
        public static Font Font => font ??= Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");

        public static Sprite Rounded => rounded ??= MakeSprite(64, 64, (x, y) => RoundRectAlpha(x, y, 64, 64, 24), new Vector4(28, 28, 28, 28));
        public static Sprite Star => star ??= MakeSprite(96, 96, (x, y) =>
        {
            var poly = new Vector2[10];
            for (int i = 0; i < 10; i++)
            {
                float ang = Mathf.PI / 2f + i * Mathf.PI / 5f;
                float rad = i % 2 == 0 ? 45f : 19f;
                poly[i] = new Vector2(48 + Mathf.Cos(ang) * rad, 45 + Mathf.Sin(ang) * rad);
            }
            int inside = 0;
            for (int sy = 0; sy < 4; sy++)
            for (int sx = 0; sx < 4; sx++)
            {
                var p = new Vector2(x + (sx + 0.5f) / 4f, y + (sy + 0.5f) / 4f);
                bool c = false;
                for (int i = 0, j = 9; i < 10; j = i++)
                    if ((poly[i].y > p.y) != (poly[j].y > p.y) && p.x < (poly[j].x - poly[i].x) * (p.y - poly[i].y) / (poly[j].y - poly[i].y) + poly[i].x) c = !c;
                if (c) inside++;
            }
            return inside / 16f;
        }, Vector4.zero);
        public static Sprite Circle => circle ??= MakeSprite(64, 64, (x, y) => Mathf.Clamp01(31.5f - Vector2.Distance(new Vector2(x + 0.5f, y + 0.5f), new Vector2(32, 32))), Vector4.zero);

        static float RoundRectAlpha(int x, int y, int w, int h, float r)
        {
            float px = x + 0.5f, py = y + 0.5f;
            float dx = Mathf.Max(r - px, px - (w - r), 0), dy = Mathf.Max(r - py, py - (h - r), 0);
            return Mathf.Clamp01(r - Mathf.Sqrt(dx * dx + dy * dy) + 0.5f);
        }

        public static Sprite MakeSprite(int w, int h, System.Func<int, int, float> alpha, Vector4 border)
        {
            var tex = new Texture2D(w, h, TextureFormat.RGBA32, false) { wrapMode = TextureWrapMode.Clamp, filterMode = FilterMode.Bilinear };
            var px = new Color32[w * h];
            for (int y = 0; y < h; y++) for (int x = 0; x < w; x++) px[y * w + x] = new Color32(255, 255, 255, (byte)(alpha(x, y) * 255));
            tex.SetPixels32(px); tex.Apply();
            return Sprite.Create(tex, new Rect(0, 0, w, h), Vector2.one * 0.5f, 100, 0, SpriteMeshType.FullRect, border);
        }

        public static RectTransform Rect(string name, Transform parent, Vector2 anchor, Vector2 pivot, Vector2 pos, Vector2 size)
        {
            var go = new GameObject(name, typeof(RectTransform));
            var rt = go.GetComponent<RectTransform>();
            rt.SetParent(parent, false);
            rt.anchorMin = rt.anchorMax = anchor; rt.pivot = pivot;
            rt.anchoredPosition = pos; rt.sizeDelta = size;
            return rt;
        }

        public static Image Panel(string name, Transform parent, Vector2 anchor, Vector2 pivot, Vector2 pos, Vector2 size, Color color, float cornerScale = 1f)
        {
            var img = Rect(name, parent, anchor, pivot, pos, size).gameObject.AddComponent<Image>();
            img.sprite = Rounded; img.type = Image.Type.Sliced; img.color = color;
            img.pixelsPerUnitMultiplier = 1f / cornerScale;
            img.raycastTarget = false;
            return img;
        }

        public static Image Icon(Transform parent, Sprite sprite, Vector2 anchor, Vector2 pos, Vector2 size, Color color)
        {
            var img = Rect("Icon", parent, anchor, new Vector2(0.5f, 0.5f), pos, size).gameObject.AddComponent<Image>();
            img.sprite = sprite; img.color = color; img.raycastTarget = false; img.preserveAspect = true;
            return img;
        }

        public static void Stretch(RectTransform rt, float left = 0, float right = 0, float top = 0, float bottom = 0)
        {
            rt.anchorMin = Vector2.zero; rt.anchorMax = Vector2.one;
            rt.offsetMin = new Vector2(left, bottom); rt.offsetMax = new Vector2(-right, -top);
        }

        public static Text Text(RectTransform parent, int size, TextAnchor anchor, Vector2 min, Vector2 max, FontStyle style = FontStyle.Normal)
        {
            var go = new GameObject("Text", typeof(RectTransform), typeof(Text));
            var rt = go.GetComponent<RectTransform>();
            rt.SetParent(parent, false);
            rt.anchorMin = min; rt.anchorMax = max;
            rt.offsetMin = new Vector2(20, 12); rt.offsetMax = new Vector2(-20, -12);
            var t = go.GetComponent<Text>();
            t.font = Font; t.fontSize = size; t.alignment = anchor; t.fontStyle = style;
            t.color = Color.white; t.supportRichText = true; t.raycastTarget = false;
            t.horizontalOverflow = HorizontalWrapMode.Wrap;
            t.verticalOverflow = VerticalWrapMode.Overflow;
            var shadow = go.AddComponent<Shadow>();
            shadow.effectColor = new Color(0, 0, 0, 0.45f); shadow.effectDistance = new Vector2(1.5f, -1.5f);
            return t;
        }

        /// <summary>A rounded progress bar; returns the fill rect (set anchorMax.x to the value).</summary>
        public static RectTransform Bar(Transform parent, Vector2 pos, Vector2 size, Color fill, out Image fillImage)
        {
            var bg = Panel("Bar", parent, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), pos, size, new Color(0, 0, 0, 0.45f), 0.6f);
            fillImage = Panel("Fill", bg.transform, Vector2.zero, Vector2.zero, Vector2.zero, Vector2.zero, fill, 0.6f);
            var rt = fillImage.rectTransform;
            rt.anchorMin = Vector2.zero; rt.anchorMax = new Vector2(0.5f, 1); rt.offsetMin = new Vector2(3, 3); rt.offsetMax = new Vector2(-3, -3);
            return rt;
        }

        public static Color Hex(string hex) => ColorUtility.TryParseHtmlString(hex, out var c) ? c : Color.magenta;

    }

    /// <summary>
    /// A full-screen UI layer. On desktop and handheld it is a screen overlay; in Cardboard mode the same layout
    /// becomes a world-space "virtual screen" that follows the head so both eyes see it.
    /// </summary>
    public class UiScreen : MonoBehaviour
    {
        public Transform Head;
        protected RectTransform Root;
        Canvas canvas;
        CanvasScaler scaler;
        protected CanvasGroup Group;

        protected void BuildScreen(int sortOrder)
        {
            canvas = gameObject.AddComponent<Canvas>();
            canvas.sortingOrder = sortOrder;
            scaler = gameObject.AddComponent<CanvasScaler>();
            scaler.referenceResolution = new Vector2(1920, 1080);
            scaler.matchWidthOrHeight = 0.5f;
            Group = gameObject.AddComponent<CanvasGroup>();
            Group.blocksRaycasts = false; Group.interactable = false;
            Root = GetComponent<RectTransform>();
            GameInput.ModeChanged += ApplyMode;
            ApplyMode(GameInput.Mode);
        }

        protected virtual void OnDestroy() => GameInput.ModeChanged -= ApplyMode;

        protected bool WorldMode => GameInput.Mode == ControlMode.Cardboard;

        void ApplyMode(ControlMode mode)
        {
            if (mode == ControlMode.Cardboard)
            {
                canvas.renderMode = RenderMode.WorldSpace;
                scaler.uiScaleMode = CanvasScaler.ScaleMode.ConstantPixelSize;
                Root.sizeDelta = new Vector2(1920, 1080);
                Root.localScale = Vector3.one * 0.0006f;
            }
            else
            {
                canvas.renderMode = RenderMode.ScreenSpaceOverlay;
                scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
                Root.localScale = Vector3.one;
            }
        }

        protected virtual void LateUpdate()
        {
            if (!WorldMode || !Head) return;
            var fwd = Head.forward;
            transform.position = Vector3.Lerp(transform.position, Head.position + fwd * 1.2f, Time.deltaTime * 8f);
            transform.rotation = Quaternion.LookRotation(transform.position - Head.position, Head.up);
        }
    }
}
