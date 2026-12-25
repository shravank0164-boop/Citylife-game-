using UnityEngine;

public static class World {
    public static readonly float[] Roads = { -60, 0, 60 };

    public static GameObject Part(PrimitiveType type, Vector3 pos, Vector3 scale, Color c, Transform parent = null, bool solid = true) {
        var g = GameObject.CreatePrimitive(type);
        if (!solid) Object.DestroyImmediate(g.GetComponent<Collider>());
        g.transform.SetParent(parent, false);
        g.transform.localPosition = pos;
        g.transform.localScale = scale;
        g.GetComponent<Renderer>().material.color = c;
        return g;
    }

    public static void Build() {
        var cube = PrimitiveType.Cube;
        Part(cube, new Vector3(0, -0.5f, 0), new Vector3(200, 1, 200), new Color(0.45f, 0.55f, 0.35f));
        foreach (var r in Roads) {
            Part(cube, new Vector3(r, 0.01f, 0), new Vector3(10, 0.02f, 200), Color.gray * 0.5f, null, false);
            Part(cube, new Vector3(0, 0.02f, r), new Vector3(200, 0.02f, 10), Color.gray * 0.5f, null, false);
        }
        Random.InitState(7);
        float[] centres = { -82, -30, 30, 82 };
        float[] offs = { -11, 11 };
        foreach (var x in centres) foreach (var z in centres)
            foreach (var dx in offs) foreach (var dz in offs) {
                float h = Random.Range(6f, Mathf.Abs(x) < 40 && Mathf.Abs(z) < 40 ? 30f : 12f);
                Part(cube, new Vector3(x + dx, h / 2, z + dz), new Vector3(16, h, 16), Color.HSVToRGB(Random.value, 0.25f, 0.8f));
            }
        foreach (var s in new[] { -101f, 101f }) {
            Part(cube, new Vector3(s, 2, 0), new Vector3(2, 4, 204), Color.gray);
            Part(cube, new Vector3(0, 2, s), new Vector3(204, 4, 2), Color.gray);
        }
    }
}
