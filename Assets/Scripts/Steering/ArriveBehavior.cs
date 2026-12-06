using UnityEngine;

public static class ArriveBehavior
{
    public static Vector3 Calcular(Vector3 origen, Vector3 meta, float velocidad, float radio)
    {
        Vector3 distancia = SteeringAgent.Plano(meta - origen);
        return distancia.normalized * velocidad * Mathf.Clamp01(distancia.magnitude / radio);
    }
}
