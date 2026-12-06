using UnityEngine;

public static class SteeringManager
{
    public static Vector3 Combinar(Vector3 primera, float pesoPrimera, Vector3 segunda, float pesoSegunda)
    {
        float suma = pesoPrimera + pesoSegunda;
        if (suma <= 0f) return Vector3.zero;
        return (primera * pesoPrimera + segunda * pesoSegunda) / suma;
    }
}
