using UnityEngine;

public static class WanderBehavior
{
    public static Vector3 Calcular(Vector3 direccion, float angulo, float velocidad)
    {
        return Quaternion.Euler(0, angulo, 0) * direccion.normalized * velocidad;
    }
}
