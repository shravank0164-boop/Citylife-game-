using UnityEngine;

// Pedestrians and traffic both follow a looping path.
public class Walker : MonoBehaviour {
    public Vector3[] path;
    public int next;
    public float speed;
    public bool vehicle;

    void Update() {
        var to = path[next] - transform.position;
        if (to.magnitude < 0.5f) { next = (next + 1) % path.Length; return; }
        var rel = Game.Focus.position - transform.position;
        rel.y = 0;
        if (vehicle && rel.magnitude < 9 && Vector3.Dot(rel.normalized, to.normalized) > 0.7f) return; // brake
        if (!vehicle && Game.DrivingFast && rel.magnitude < 8) { // flee
            var away = -rel.normalized;
            transform.position += away * speed * 3 * Time.deltaTime;
            transform.forward = away;
            return;
        }
        transform.forward = to.normalized;
        transform.position = Vector3.MoveTowards(transform.position, path[next], speed * Time.deltaTime);
    }

    public static void Spawn(GameObject g, float cx, float cz, float off, float speed, bool vehicle, int start) {
        float y = g.transform.position.y;
        var w = g.AddComponent<Walker>();
        w.path = new[] { new Vector3(cx - off, y, cz - off), new Vector3(cx - off, y, cz + off),
                         new Vector3(cx + off, y, cz + off), new Vector3(cx + off, y, cz - off) };
        g.transform.position = w.path[start % 4];
        w.next = (start + 1) % 4;
        w.speed = speed; w.vehicle = vehicle;
    }
}
