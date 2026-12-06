using UnityEngine;

public static class SeekBehavior
{
    public static Vector3 Calcular(Vector3 origen, Vector3 meta, float velocidad)
    {
        return SteeringAgent.Plano(meta - origen).normalized * velocidad;
    }
}
