using UnityEngine;

[RequireComponent(typeof(Camera))]
public class EncuadreRadar : MonoBehaviour
{
    Camera camara;

    void Awake()
    {
        camara = GetComponent<Camera>();
    }

    void Update()
    {
        camara.orthographicSize = Mathf.Max(32, 54 / Mathf.Max(.1f, camara.aspect));
    }
}
