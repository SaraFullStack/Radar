using UnityEngine;
using System.Collections.Generic;

public class RadarSensor : MonoBehaviour
{
    public float alcance = 16f;
    public float radioEvasion = 6f;
    public float distanciaCaptura = 2.6f;
    public float margenAvion = .8f, margenNube = .5f;
    public SteeringAgent[] enemigos;
    public Tormenta[] nubes;

    public struct Contacto
    {
        public Vector3 posicion, velocidad;
        public float radio;
        public Contacto(Vector3 posicion, Vector3 velocidad, float radio)
        {
            this.posicion = posicion;
            this.velocidad = velocidad;
            this.radio = radio;
        }
    }

    public void Detectar(List<Contacto> contactos, float dt)
    {
        contactos.Clear();
        foreach (SteeringAgent enemigo in enemigos)
        {
            if (Distancia(enemigo.transform.position) <= alcance)
            {
                Vector3 siguiente = enemigo.PreverPosicion(enemigo.direccionDeseada, dt);
                Vector3 velocidad = (siguiente - enemigo.transform.position) / dt;
                contactos.Add(new Contacto(enemigo.transform.position, velocidad, distanciaCaptura + margenAvion));
            }
        }
        foreach (Tormenta nube in nubes)
        {
            if (Distancia(nube.transform.position) <= alcance + nube.radio)
                contactos.Add(new Contacto(nube.transform.position, nube.velocidad, nube.radio + margenNube));
        }
    }

    public float Distancia(Vector3 punto)
    {
        return SteeringAgent.Plano(punto - transform.position).magnitude;
    }

    public int NivelAlerta()
    {
        float distancia = float.PositiveInfinity;
        foreach (SteeringAgent enemigo in enemigos)
            distancia = Mathf.Min(distancia, Distancia(enemigo.transform.position));
        if (distancia <= radioEvasion) return 2;
        if (distancia <= alcance) return 1;
        return 0;
    }

}
