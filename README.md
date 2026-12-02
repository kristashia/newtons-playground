# Newton's Playground

A colorful 3D learning game for kids about **Newton's three laws of motion**. Explore a cartoon park with Newt the robot guide, play with hands-on experiments, answer quizzes and collect stars and badges.

Runs on **phones** (handheld or in a Cardboard-style viewer) and **computers** (Windows, macOS, Linux). No VR headset needed.

## Play zones

| Zone | Law | What you do |
|---|---|---|
| Ice Rink | 1st law: inertia | Push four buddies with the same force on space, ice, grass and sand. Friction arrows show what slows them down. Land the ice buddy in the gold zone. |
| Rocket Racers | 2nd law: F = m × a | Pick 1–5 rockets (force) and 0–4 boxes (mass), then race Newt's car. A live board shows a = F ÷ m. |
| Balloon Launch | 3rd law: action and reaction | Pump and release a balloon rocket, or throw a tennis, soccer or bowling ball from a skateboard and roll backward. |

Each zone has 3 stars (try it, a challenge, and a quiz). Collect all 3 to earn the zone badge, and all 9 to become a **Newton Master**. Progress is saved.

## Controls

| Mode | Move | Press buttons | Sticker book |
|---|---|---|---|
| Computer | WASD / arrow keys, or click the ground; hold right mouse to look | Click | Tab |
| Phone (handheld) | Joystick or tap the ground; move or drag the phone to look | Tap | STARS button |
| Phone (Cardboard) | Look at the ground and tap | Look at it and tap | Back exits Cardboard mode |
| Gamepad | Left stick / right stick | A | Start |

## Building

Open the project in Unity **6000.3.29f1** with Unity Hub (Add project from disk), then use the **Newtons Playground** menu:

- Configure Project And Scene
- Build Android APK / Build iOS Xcode Project
- Build Windows / Build macOS / Build Linux

Everything (park, characters, sounds, UI) is generated at runtime from code in `Assets/Scripts`.

## Play in a web browser

1. In Unity Hub, add the **Web Build Support** module to this Unity version (Installs, the gear icon, Add modules).
2. Open the project and choose **Newtons Playground > Build Web (browser)**. The build goes to `Builds/Web/NewtonsPlayground`.
3. Upload that folder to any static host: GitHub Pages, itch.io (zip the folder and mark it as playable in the browser) or a plain web server. Open `index.html` through the host, not from your computer, because browsers block the game files when opened as a local file.

Works in current Chrome, Edge, Firefox and Safari on computers, and in mobile browsers. Without a phone gyroscope in the browser, you drag to look around. Cardboard mode works best in the phone app builds.
