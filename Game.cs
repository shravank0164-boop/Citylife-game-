using UnityEngine;

public class Game : MonoBehaviour {
    public static Transform Focus;
    public static bool DrivingFast;

    class Mission { public string name; public float limit; public int reward; public Vector3[] points; }
    static Vector3 P(float x, float z) => new Vector3(x, 0, z);
    readonly Mission[] missions = {
        new Mission { name = "First Delivery", reward = 200, points = new[] { P(0, 30), P(-60, -45) } },
        new Mission { name = "Street Race", reward = 500, limit = 45, points = new[] { P(0, 60), P(60, 60), P(60, -60), P(0, -60), P(0, 0) } },
        new Mission { name = "Taxi Fare", reward = 300, limit = 40, points = new[] { P(30, 0), P(-60, 60) } } };

    CharacterController player;
    Car[] cars;
    Car current;
    Camera cam;
    GameObject marker, passenger;
    Vector2 stick, origin;
    int stickId = -1, mission, step, money;
    float yaw, pitch = 20, vy, stamina = 100, timer, noteUntil;
    string note = "";
    bool menu = true;

    [RuntimeInitializeOnLoadMethod]
    static void Boot() => new GameObject("Game").AddComponent<Game>();

    void Start() {
        Application.targetFrameRate = 60;
        World.Build();
        cam = Camera.main;
        if (!cam) cam = new GameObject("Cam").AddComponent<Camera>();

        var p = new GameObject("Player");
        p.transform.position = new Vector3(3, 1.1f, 8);
        player = p.AddComponent<CharacterController>();
        World.Part(PrimitiveType.Capsule, Vector3.zero, new Vector3(0.8f, 0.9f, 0.8f), Color.blue, p.transform, false);
        World.Part(PrimitiveType.Cube, new Vector3(0, 0.5f, 0.4f), new Vector3(0.4f, 0.15f, 0.1f), Color.black, p.transform, false);
        Focus = p.transform;

        cars = new[] {
            Car.Make(P(2.5f, 16), Color.red, false, 32, 14, 90),    // sports
            Car.Make(P(-2.5f, 24), Color.white, false, 22, 9, 75),  // sedan
            Car.Make(P(7, 7), Color.black, true, 27, 16, 120) };    // bike

        for (int i = 0; i < 24; i++) {
            var ped = World.Part(PrimitiveType.Capsule, new Vector3(0, 0.8f, 0), new Vector3(0.7f, 0.8f, 0.7f), Random.ColorHSV(), null, false);
            Walker.Spawn(ped, i % 2 == 0 ? -30 : 30, i / 2 % 2 == 0 ? -30 : 30, 22, Random.Range(1.2f, 2.5f), false, i / 4);
        }
        for (int i = 0; i < 8; i++) {
            var t = Car.Model(Vector3.zero, Random.ColorHSV(0, 1, 0.5f, 1, 0.6f, 1), false);
            t.AddComponent<BoxCollider>().size = new Vector3(2, 2, 4);
            Walker.Spawn(t, i % 2 == 0 ? -30 : 30, i / 2 % 2 == 0 ? -30 : 30, 27.5f, 9, true, i / 4 * 2);
        }
        marker = World.Part(PrimitiveType.Cylinder, Vector3.zero, new Vector3(4, 3, 4), Color.yellow, null, false);
        passenger = World.Part(PrimitiveType.Capsule, new Vector3(34, 1, 6), Vector3.one, Color.magenta, null, false);
        Time.timeScale = 0;
    }

    // Controls
    float U => Screen.height / 100f;
    Rect B(int col, int row) => new Rect(Screen.width - (col * 17 + 18) * U, Screen.height - (row * 17 + 18) * U, 15 * U, 15 * U);
    static Vector2 Flip(Vector2 p) => new Vector2(p.x, Screen.height - p.y);

    bool Held(Rect r, bool down = false) {
        foreach (var t in Input.touches)
            if ((!down || t.phase == TouchPhase.Began) && r.Contains(Flip(t.position))) return true;
        bool mouse = down ? Input.GetMouseButtonDown(0) : Input.GetMouseButton(0);
        return Input.touchCount == 0 && mouse && r.Contains(Flip(Input.mousePosition));
    }

    bool ReadTouches() {
        bool looking = false;
        foreach (var t in Input.touches) {
            bool ended = t.phase == TouchPhase.Ended || t.phase == TouchPhase.Canceled;
            if (t.phase == TouchPhase.Began && t.position.x < Screen.width / 2f && t.position.y < Screen.height * 0.6f) {
                stickId = t.fingerId; origin = t.position;
            }
            if (t.fingerId == stickId) {
                stick = ended ? Vector2.zero : Vector2.ClampMagnitude((t.position - origin) / (10 * U), 1);
                if (ended) stickId = -1;
            } else if (t.position.x > Screen.width / 2f) {
                var p = Flip(t.position);
                if (B(0, 0).Contains(p) || B(1, 0).Contains(p) || B(2, 0).Contains(p) || B(0, 1).Contains(p)) continue;
                yaw += t.deltaPosition.x / Screen.width * 250;
                pitch = Mathf.Clamp(pitch - t.deltaPosition.y / Screen.height * 120, 5, 60);
                looking = true;
            }
        }
        if (Input.GetMouseButton(1)) { yaw += Input.GetAxis("Mouse X") * 4; looking = true; }
        return looking;
    }

    void Update() {
        if (menu) return;
        float dt = Time.deltaTime;
        bool looking = ReadTouches();
        var move = stick + new Vector2(Input.GetAxisRaw("Horizontal"), Input.GetAxisRaw("Vertical"));
        move = Vector2.ClampMagnitude(move, 1);
        bool use = Input.GetKeyDown(KeyCode.E) || Held(B(0, 1), true);

        if (current) {
            float gas = Input.GetAxisRaw("Vertical");
            if (Held(B(0, 0))) gas = 1;
            if (Held(B(1, 0))) gas = -1;
            current.Drive(gas, move.x, Held(B(2, 0)) || Input.GetKey(KeyCode.Space));
            if (!looking) yaw = Mathf.LerpAngle(yaw, current.transform.eulerAngles.y, 3 * dt);
            if (use && Mathf.Abs(current.speed) < 3) {
                player.transform.position = current.transform.position - current.transform.right * 2.5f + Vector3.up * 1.2f;
                current.speed = 0; current = null;
                player.gameObject.SetActive(true);
            }
        } else {
            var dir = Quaternion.Euler(0, yaw, 0) * new Vector3(move.x, 0, move.y);
            bool sprint = stamina > 0 && (Held(B(1, 0)) || Input.GetKey(KeyCode.LeftShift));
            stamina = Mathf.Clamp(stamina + (sprint && dir != Vector3.zero ? -20 : 10) * dt, 0, 100);
            if (player.isGrounded) vy = Held(B(0, 0), true) || Input.GetKeyDown(KeyCode.Space) ? 7 : -2;
            vy -= 20 * dt;
            player.Move((dir * (sprint ? 9 : 5) + Vector3.up * vy) * dt);
            if (dir.sqrMagnitude > 0.01f) player.transform.forward = dir.normalized;
            if (use) foreach (var c in cars)
                if (Vector3.Distance(c.transform.position, player.transform.position) < 4) {
                    current = c; player.gameObject.SetActive(false); break;
                }
        }
        Focus = current ? current.transform : player.transform;
        DrivingFast = current && Mathf.Abs(current.speed) > 8;
        RunMission(dt);
    }

    void LateUpdate() {
        var target = Focus.position + Vector3.up * (current ? 3 : 1.5f);
        var want = target + Quaternion.Euler(pitch, yaw, 0) * new Vector3(0, 0, current ? -10 : -7);
        if (Physics.Linecast(target, want, out var hit)) want = hit.point;
        cam.transform.position = want;
        cam.transform.LookAt(target);
    }

    // Missions
    void RunMission(float dt) {
        bool active = mission < missions.Length;
        marker.SetActive(active);
        passenger.SetActive(mission == 2 && step == 0);
        if (!active) return;
        var m = missions[mission];
        marker.transform.position = m.points[step] + Vector3.up * 3;
        if (m.limit > 0 && step > 0 && (timer -= dt) <= 0) { step = 0; Say("MISSION FAILED. Return to the marker."); return; }
        var d = Focus.position - m.points[step]; d.y = 0;
        if (!current || d.magnitude > 5) return;
        if (step == 0) timer = m.limit;
        if (++step < m.points.Length) return;
        money += m.reward; mission++; step = 0;
        PlayerPrefs.SetInt("money", money); PlayerPrefs.SetInt("mission", mission); PlayerPrefs.Save();
        Say("MISSION COMPLETE  +$" + m.reward);
    }

    void Say(string s) { note = s; noteUntil = Time.time + 3; }

    // HUD, menu, mini-map
    void Dot(Rect map, Vector3 p, Color c, float w, float h) {
        GUI.color = c;
        GUI.DrawTexture(new Rect(map.x + (p.x + 100) / 200 * map.width - w / 2, map.y + (100 - p.z) / 200 * map.height - h / 2, w, h), Texture2D.whiteTexture);
        GUI.color = Color.white;
    }

    void Begin(bool fresh) {
        if (fresh) PlayerPrefs.DeleteAll();
        money = PlayerPrefs.GetInt("money"); mission = PlayerPrefs.GetInt("mission"); step = 0;
        menu = false; Time.timeScale = 1;
    }

    void OnGUI() {
        float u = U;
        GUI.skin.button.fontSize = GUI.skin.label.fontSize = GUI.skin.box.fontSize = (int)(4 * u);
        if (menu) {
            float x = Screen.width / 2f - 25 * u;
            GUI.Box(new Rect(x, 10 * u, 50 * u, 70 * u), "CITY LIFE");
            if (GUI.Button(new Rect(x + 5 * u, 22 * u, 40 * u, 13 * u), "Continue")) Begin(false);
            if (GUI.Button(new Rect(x + 5 * u, 40 * u, 40 * u, 13 * u), "New Game")) Begin(true);
            if (GUI.Button(new Rect(x + 5 * u, 58 * u, 40 * u, 13 * u), "Exit")) Application.Quit();
            return;
        }
        var map = new Rect(2 * u, 2 * u, 30 * u, 30 * u);
        Dot(map, Vector3.zero, new Color(0, 0, 0, 0.6f), map.width, map.height);
        foreach (var r in World.Roads) {
            Dot(map, P(r, 0), Color.gray, u, map.height);
            Dot(map, P(0, r), Color.gray, map.width, u);
        }
        foreach (var c in cars) Dot(map, c.transform.position, Color.cyan, u * 1.5f, u * 1.5f);
        if (marker.activeSelf) Dot(map, marker.transform.position, Color.yellow, u * 2.5f, u * 2.5f);
        Dot(map, Focus.position, Color.red, u * 2, u * 2);

        string goal = mission < missions.Length ? missions[mission].name + ": drive to the yellow marker" : "All missions done. Free roam!";
        if (mission < missions.Length && missions[mission].limit > 0 && step > 0) goal += "  " + Mathf.CeilToInt(timer) + "s";
        GUI.Label(new Rect(35 * u, 2 * u, Screen.width - 55 * u, 12 * u), goal);
        GUI.Label(new Rect(35 * u, 14 * u, 80 * u, 7 * u), "$" + money + "   Stamina " + (int)stamina);
        if (Time.time < noteUntil) GUI.Box(new Rect(Screen.width / 2f - 40 * u, 35 * u, 80 * u, 10 * u), note);
        if (GUI.Button(new Rect(Screen.width - 18 * u, 2 * u, 16 * u, 8 * u), "Menu")) { menu = true; Time.timeScale = 0; }

        if (current) { GUI.Box(B(0, 0), "Gas"); GUI.Box(B(1, 0), "Brake"); GUI.Box(B(2, 0), "HB"); GUI.Box(B(0, 1), "Exit"); }
        else { GUI.Box(B(0, 0), "Jump"); GUI.Box(B(1, 0), "Run"); GUI.Box(B(0, 1), "Enter"); }
    }
}
