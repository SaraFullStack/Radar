using UnityEngine;

public class AjustarAgua : MonoBehaviour
{
    public Camera camara;

    void Update()
    {
        float alto = camara.orthographicSize * 2;
        float ancho = alto * camara.aspect;

        transform.localScale = new Vector3(
            ancho, transform.localScale.y, alto);
    }
}