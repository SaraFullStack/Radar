using UnityEngine;

public static class PursuitBehavior
{
    public static Vector3 Calcular(Vector3 origen, Vector3 meta, Vector3 movimiento, float velocidad)
    {
        float distancia = SteeringAgent.Plano(meta - origen).magnitude;
        float tiempo = Mathf.Min(2f, distancia / Mathf.Max(.1f, velocidad));
        return SeekBehavior.Calcular(origen, SteeringAgent.LimitarMapa(meta + movimiento * tiempo), velocidad);
    }
}
