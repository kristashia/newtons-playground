using NewtonsPlayground.UI;
using UnityEngine;

namespace NewtonsPlayground.Core
{
    /// <summary>Stars and badges, saved between sessions.</summary>
    public static class Progress
    {
        public const int Total = 9;
        public static readonly string[] Badges = { "Ice Rink Champ", "Rocket Scientist", "Reaction Hero" };
        public static readonly string[][] StarIds =
        {
            new[] { "law1.try", "law1.gold", "law1.quiz" },
            new[] { "law2.try", "law2.win", "law2.quiz" },
            new[] { "law3.try", "law3.flag", "law3.quiz" },
        };
        public static readonly string[][] StarNames =
        {
            new[] { "Give the buddies a push", "Land on the gold zone", "Ice Rink quiz" },
            new[] { "Race your rocket car", "Win carrying 3+ boxes", "Rocket Racers quiz" },
            new[] { "Launch the balloon or throw a ball", "Balloon reaches the flag", "Balloon Launch quiz" },
        };
        public static event System.Action Changed;

        public static bool Has(string id) => PlayerPrefs.GetInt("star." + id, 0) == 1;

        public static int ZoneCount(int zone)
        {
            int n = 0;
            foreach (var id in StarIds[zone]) if (Has(id)) n++;
            return n;
        }

        public static int Count => ZoneCount(0) + ZoneCount(1) + ZoneCount(2);

        public static bool Award(string id)
        {
            if (Has(id)) return false;
            PlayerPrefs.SetInt("star." + id, 1);
            PlayerPrefs.Save();
            int zone = System.Array.FindIndex(StarIds, z => System.Array.IndexOf(z, id) >= 0);
            string name = zone >= 0 ? StarNames[zone][System.Array.IndexOf(StarIds[zone], id)] : id;
            Changed?.Invoke();
            Hud.Instance?.Celebrate("STAR EARNED!", name, Pal.Yellow);
            SoundFx.Play(SoundFx.Fanfare, 0.8f);
            var head = View.Head;
            if (head) Shapes.Confetti(head.position + Vector3.ProjectOnPlane(head.forward, Vector3.up).normalized * 2.5f - Vector3.up * 0.6f);
            if (zone >= 0 && ZoneCount(zone) == 3) Hud.Instance?.Celebrate("NEW BADGE!", Badges[zone], Pal.Purple);
            if (Count == Total) Hud.Instance?.Celebrate("NEWTON MASTER!", "You found all 9 stars!", Pal.Pink);
            return true;
        }

        public static void ResetAll()
        {
            foreach (var z in StarIds) foreach (var id in z) PlayerPrefs.DeleteKey("star." + id);
            Changed?.Invoke();
        }
    }
}
