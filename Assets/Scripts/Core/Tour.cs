using System.Collections;
using System.IO;
using NewtonsPlayground.Player;
using NewtonsPlayground.UI;
using NewtonsPlayground.Zones;
using UnityEngine;

namespace NewtonsPlayground.Core
{
    /// <summary>Preview mode (-tour &lt;folder&gt;): plays through each zone and saves screenshots, then quits.</summary>
    public sealed class Tour : MonoBehaviour
    {
        string dir;
        Zone[] zones;

        public static void StartIfRequested(Zone[] zones)
        {
            var args = System.Environment.GetCommandLineArgs();
            int i = System.Array.IndexOf(args, "-tour");
            if (i < 0 || i + 1 >= args.Length) return;
            var t = new GameObject("Tour").AddComponent<Tour>();
            t.dir = args[i + 1];
            t.zones = zones;
        }

        IEnumerator Start()
        {
            Progress.ResetAll();
            Directory.CreateDirectory(dir);
            var w = Walker.Instance;
            yield return new WaitForSeconds(4f);
            yield return Shot("01-park");

            var z1 = (InertiaZone)zones[0];
            w.Teleport(z1.StationWorld, z1.StationYaw, 16f);
            yield return new WaitForSeconds(4f);
            yield return Shot("02-ice-rink");
            z1.SetPower(3); z1.Push();
            yield return new WaitForSeconds(1.3f);
            yield return Shot("03-ice-push");
            yield return new WaitForSeconds(4.5f);
            yield return Shot("04-ice-gold-star");
            yield return new WaitForSeconds(5f);

            var z2 = (ForceZone)zones[1];
            w.Teleport(z2.StationWorld, z2.StationYaw, 12f);
            z2.Set(5, 3);
            yield return new WaitForSeconds(4f);
            yield return Shot("05-rocket-racers");
            z2.Go();
            yield return new WaitForSeconds(5.2f);
            yield return Shot("06-race");
            yield return new WaitForSeconds(4f);
            yield return Shot("07-race-finish");
            yield return new WaitForSeconds(5f);

            var z3 = (ReactionZone)zones[2];
            w.Teleport(z3.StationWorld, z3.StationYaw, 14f);
            for (int i = 0; i < 5; i++) { z3.Pump(); yield return new WaitForSeconds(0.3f); }
            yield return new WaitForSeconds(3f);
            yield return Shot("08-balloon-ready");
            z3.Release();
            yield return new WaitForSeconds(0.9f);
            yield return Shot("09-balloon-launch");
            yield return new WaitForSeconds(6f);
            z3.Throw();
            yield return new WaitForSeconds(0.4f);
            yield return Shot("10-skate-throw");
            yield return new WaitForSeconds(4f);

            var q = z1.Quiz.transform;
            var pos = q.position - q.forward * 3.6f;
            w.Teleport(pos, q.eulerAngles.y, -4f);
            yield return new WaitForSeconds(2.5f);
            yield return Shot("11-quiz");
            z1.Quiz.Answer(z1.Quiz.CurrentCorrect);
            yield return new WaitForSeconds(0.5f);
            yield return Shot("12-quiz-correct");
            yield return new WaitForSeconds(3f);

            Hud.Instance.ToggleBook(true);
            yield return new WaitForSeconds(0.8f);
            yield return Shot("13-sticker-book");
            Application.Quit();
        }

        IEnumerator Shot(string name)
        {
            yield return new WaitForEndOfFrame();
            ScreenCapture.CaptureScreenshot(Path.Combine(dir, name + ".png"));
            yield return null;
            yield return null;
            Debug.Log("[Tour] " + name);
        }
    }
}
