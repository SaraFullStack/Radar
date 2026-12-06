using UnityEngine;

public class Islas : MonoBehaviour
{
    public Transform[] puntos;
    public TextMesh[] numeros;
    public Renderer[] bordes;
    public int meta;
    public Vector3 Destino { get { return puntos[meta].position; } }

    public void CambiarMeta()
    {
        meta = (meta + Random.Range(1, puntos.Length)) % puntos.Length;
        Actualizar();
    }

    public void Actualizar()
    {
        for (int i = 0; i < puntos.Length; i++)
        {
            numeros[i].color = i == meta ? new Color(.55f, 1, .25f) : Color.white;
            bordes[i].enabled = i == meta;
        }
    }
}
