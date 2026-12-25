using UnityEngine;

public class Car : MonoBehaviour {
    public float speed;
    float max, accel, turn;
    CharacterController body;

    public static GameObject Model(Vector3 pos, Color c, bool bike) {
        var root = new GameObject("Vehicle");
        root.transform.position = pos;
        var t = root.transform;
        float w = bike ? 0.4f : 2f, len = bike ? 1.8f : 4f;
        World.Part(PrimitiveType.Cube, new Vector3(0, 0.7f, 0), new Vector3(w, 0.6f, len), c, t, false);
        if (!bike) World.Part(PrimitiveType.Cube, new Vector3(0, 1.3f, -0.3f), new Vector3(1.8f, 0.6f, 2), c * 0.6f, t, false);
        foreach (var x in bike ? new[] { 0f } : new[] { -1f, 1f })
            foreach (var z in new[] { -len * 0.38f, len * 0.38f })
                World.Part(PrimitiveType.Cylinder, new Vector3(x, 0.4f, z), new Vector3(0.8f, 0.15f, 0.8f), Color.black, t, false)
                    .transform.localRotation = Quaternion.Euler(0, 0, 90);
        return root;
    }

    public static Car Make(Vector3 pos, Color c, bool bike, float max, float accel, float turn) {
        var car = Model(pos, c, bike).AddComponent<Car>();
        car.max = max; car.accel = accel; car.turn = turn;
        car.body = car.gameObject.AddComponent<CharacterController>();
        float r = bike ? 0.6f : 1.2f;
        car.body.radius = r; car.body.height = r * 2; car.body.center = new Vector3(0, r, 0);
        return car;
    }

    public void Drive(float throttle, float steer, bool handbrake) {
        float target = handbrake ? 0 : throttle * max * (throttle < 0 ? 0.35f : 1);
        float rate = accel * (handbrake ? 4 : throttle * speed < 0 ? 3 : 1);
        speed = Mathf.MoveTowards(speed, target, rate * Time.deltaTime);
        transform.Rotate(0, steer * turn * Mathf.Clamp(speed / 8, -1, 1) * Time.deltaTime, 0);
        body.Move((transform.forward * speed + Vector3.down * 10) * Time.deltaTime);
        if ((body.collisionFlags & CollisionFlags.Sides) != 0) speed *= 0.92f;
    }
}
