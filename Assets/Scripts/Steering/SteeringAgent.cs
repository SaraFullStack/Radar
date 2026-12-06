using UnityEngine;

public class SteeringAgent : MonoBehaviour
{
    public float velocidadMaxima = 10f;
    public float fuerzaMaxima = 35f;
    public Vector3 velocidad;
    public Vector3 direccionDeseada;
    public bool detenido;

    public static Vector3 Plano(Vector3 vector)
    {
        vector.y = 0;
        return vector;
    }

    public Vector3 PreverVelocidad(Vector3 deseada, float dt)
    {
        if (detenido) return Vector3.zero;
        deseada = Vector3.ClampMagnitude(Plano(deseada), velocidadMaxima);
        Vector3 fuerza = Vector3.ClampMagnitude(deseada - velocidad, fuerzaMaxima * dt);
        return Vector3.ClampMagnitude(velocidad + fuerza, velocidadMaxima);
    }

    public static Vector3 LimitarMapa(Vector3 posicion)
    {
        posicion.x = Mathf.Clamp(posicion.x, -50, 50);
        posicion.z = Mathf.Clamp(posicion.z, -28, 28);
        return posicion;
    }

    public Vector3 PreverPosicion(Vector3 deseada, float dt)
    {
        return LimitarMapa(transform.position + PreverVelocidad(deseada, dt) * dt);
    }

    public void Mover(float dt)
    {
        Vector3 anterior = transform.position;
        transform.position = PreverPosicion(direccionDeseada, dt);
        velocidad = (transform.position - anterior) / dt;
        if (velocidad.sqrMagnitude > .01f)
            transform.rotation = Quaternion.LookRotation(velocidad);
    }
}
