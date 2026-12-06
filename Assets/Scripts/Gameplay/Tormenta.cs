using UnityEngine;

public class Tormenta : MonoBehaviour
{
    public Vector3 velocidad = new Vector3(.7f, 0, .4f);
    public float radio = 4.5f;
    public GameObject rayo;
    public Islas islas;
    float apagar;

    public void PrepararMovimiento(float dt)
    {
        Vector3 posicion = transform.position;
        if (Mathf.Abs(posicion.x + velocidad.x * dt) > 46) velocidad.x *= -1;
        if (Mathf.Abs(posicion.z + velocidad.z * dt) > 25) velocidad.z *= -1;
        foreach (Transform isla in islas.puntos)
        {
            Vector3 distancia = SteeringAgent.Plano(posicion - isla.position);
            if (distancia.magnitude < 10f && Vector3.Dot(distancia, velocidad) < 0)
                velocidad = Vector3.Reflect(velocidad, distancia.normalized);
        }
    }

    public void Mover(float dt, float tiempo)
    {
        transform.position += velocidad * dt;
        if (rayo.activeSelf && tiempo >= apagar) rayo.SetActive(false);
    }

    public void Relampago(float tiempo)
    {
        rayo.SetActive(true);
        apagar = tiempo + .22f;
    }
}
