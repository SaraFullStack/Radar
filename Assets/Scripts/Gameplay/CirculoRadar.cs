using UnityEngine;

[RequireComponent(typeof(LineRenderer))]
public class CirculoRadar : MonoBehaviour
{
    public float radio = 6f;

    public void Dibujar(float nuevoRadio)
    {
        radio = nuevoRadio;
        LineRenderer linea = GetComponent<LineRenderer>();
        linea.useWorldSpace = false;
        linea.loop = true;
        linea.positionCount = 40;
        for (int i = 0; i < 40; i++)
        {
            float angulo = i * 2 * Mathf.PI / 40;
            linea.SetPosition(i, new Vector3(Mathf.Cos(angulo), 0, Mathf.Sin(angulo)) * radio);
        }
    }
}
