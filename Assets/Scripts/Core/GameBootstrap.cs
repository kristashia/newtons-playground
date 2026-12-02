using NewtonsPlayground.Player;
using NewtonsPlayground.UI;
using NewtonsPlayground.World;
using NewtonsPlayground.Zones;
using UnityEngine;

namespace NewtonsPlayground.Core
{
    /// <summary>The only object in the scene: builds the park, zones, robot, player and UI at runtime.</summary>
    public sealed class GameBootstrap : MonoBehaviour
    {
        void Awake()
        {
            GameInput.Init();
            Application.targetFrameRate = 60;

            RenderSettings.fog = true;
            RenderSettings.fogColor = Pal.H("#D4EEFF");
            RenderSettings.fogMode = FogMode.Linear;
            RenderSettings.fogStartDistance = 70f;
            RenderSettings.fogEndDistance = 260f;
            var sky = new Material(Shader.Find("NP/Sky"));
            sky.SetColor("_Zenith", Pal.H("#2F9BF0"));
            sky.SetColor("_Horizon", Pal.H("#CDEFFF"));
            sky.SetColor("_Ground", Pal.H("#BFE6C8"));
            RenderSettings.skybox = sky;
            RenderSettings.ambientMode = UnityEngine.Rendering.AmbientMode.Trilight;
            RenderSettings.ambientSkyColor = Pal.H("#BFDFFF");
            RenderSettings.ambientEquatorColor = Pal.H("#CDE8C4");
            RenderSettings.ambientGroundColor = Pal.H("#6E8F5E");

            var sun = FindAnyObjectByType<Light>();
            if (sun == null) { sun = new GameObject("Sun").AddComponent<Light>(); sun.type = LightType.Directional; }
            sun.color = new Color(1f, 0.96f, 0.88f);
            sun.intensity = 1.25f;
            sun.shadows = LightShadows.Soft;
            sun.shadowStrength = 0.6f;
            sun.transform.rotation = Quaternion.Euler(50, -35, 0);
            RenderSettings.sun = sun;
            PostFx.Create();

            var zones = new Zone[] { MakeZone<InertiaZone>(-52f), MakeZone<ForceZone>(0f), MakeZone<ReactionZone>(52f) };
            Park.Build(zones);
            Robot.Create(new Vector3(2f, 0, -11.5f));

            var player = new GameObject("Player");
            var rig = new GameObject("PlayerRig").AddComponent<PlayerRig>();
            rig.transform.SetParent(player.transform, false);
            rig.Build();
            var walker = player.AddComponent<Walker>();
            walker.Init(rig);
            walker.Teleport(new Vector3(0, 0, -16f), 0, 6f);

            Hud.Create(rig.Head.transform);
            new GameObject("ZoneManager").AddComponent<ZoneManager>().Zones = zones;
            if (GameInput.IsPhone) PhoneControls.Create();
            SoundFx.StartMusic(rig.Head.gameObject);

            Robot.Instance.Say($"Hi, I'm Newt! Welcome to Newton's Playground. Visit the 3 play zones to learn Newton's laws of motion and collect all 9 stars! {GameInput.SteerHint}.");
            Hud.Instance.Toast(GameInput.MenuHint, 7f);
            Tour.StartIfRequested(zones);
        }

        static T MakeZone<T>(float angle) where T : Zone
        {
            var go = new GameObject(typeof(T).Name);
            var rot = Quaternion.Euler(0, angle, 0);
            go.transform.SetPositionAndRotation(rot * new Vector3(0, 0, 22f), rot);
            var z = go.AddComponent<T>();
            z.Build();
            return z;
        }
    }
}
