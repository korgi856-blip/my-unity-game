using UnityEngine;

public class Game : MonoBehaviour
{
    private GameObject cube;

    [RuntimeInitializeOnLoadMethod]
    static void Init()
    {
        var camObj = new GameObject("Main Camera");
        var cam = camObj.AddComponent<Camera>();
        cam.clearFlags = CameraClearFlags.SolidColor;
        cam.backgroundColor = new Color(0.15f, 0.2f, 0.3f);
        camObj.transform.position = new Vector3(0, 1.5f, -4f);
        camObj.transform.LookAt(Vector3.zero);

        var lightObj = new GameObject("Sun");
        var light = lightObj.AddComponent<Light>();
        light.type = LightType.Directional;
        lightObj.transform.rotation = Quaternion.Euler(50, -30, 0);

        var manager = new GameObject("GameManager").AddComponent<Game>();
        manager.cube = GameObject.CreatePrimitive(PrimitiveType.Cube);
        manager.cube.GetComponent<Renderer>().material.color = Color.green;
    }

    void Update()
    {
        if (cube != null)
            cube.transform.Rotate(30f * Time.deltaTime, 60f * Time.deltaTime, 0);
    }
}
