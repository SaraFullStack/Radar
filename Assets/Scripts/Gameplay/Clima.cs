using UnityEngine;

public class Clima : MonoBehaviour
{
    public Tormenta[] nubes;
    public float intervalo = 3f;
    public int Relampagos { get; private set; }
    float siguiente;

    public void Preparar()
    {
        siguiente = intervalo;
        Relampagos = 0;
        foreach (Tormenta nube in nubes) nube.rayo.SetActive(false);
    }

    public void Actualizar(float tiempo)
    {
        if (tiempo < siguiente || nubes.Length == 0) return;
        siguiente += intervalo;
        nubes[Random.Range(0, nubes.Length)].Relampago(tiempo);
        Relampagos++;
    }
}
