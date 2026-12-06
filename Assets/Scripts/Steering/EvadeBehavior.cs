using UnityEngine;

public static class EvadeBehavior
{
    public static Vector3 Calcular(Vector3 origen, Vector3 amenaza, Vector3 movimiento, float velocidad)
    {
        return SeekBehavior.Calcular(amenaza + movimiento * .8f, origen, velocidad);
    }

    public static float DistanciaPrevista(Vector3 p, Vector3 v, Vector3 q, Vector3 u, float tiempo)
    {
        Vector3 distancia = SteeringAgent.Plano(p - q);
        Vector3 relativa = SteeringAgent.Plano(v - u);
        float t = relativa.sqrMagnitude < .001f ? 0 :
            Mathf.Clamp(-Vector3.Dot(distancia, relativa) / relativa.sqrMagnitude, 0, tiempo);
        return (distancia + relativa * t).magnitude;
    }
}
