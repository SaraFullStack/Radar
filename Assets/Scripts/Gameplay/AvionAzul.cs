using UnityEngine;
using System.Collections.Generic;

[RequireComponent(typeof(SteeringAgent), typeof(RadarSensor))]
public class AvionAzul : MonoBehaviour
{
    public Islas islas;
    public GameObject modelo;
    public Renderer radar, evasion;
    public LineRenderer trayectoria;
    public float segundosOculto = 5f;
    public float pesoMeta = 1f;
    public float pesoEvade = .65f;
    public float anticipacion = 1.4f;
    public float margenSeguridad = 2.6f;
    public string accion = "SEEK", explicacion = "Ir hacia la isla.";
    public bool Oculto { get; private set; }
    public Vector3 Refugio { get; private set; }
    public int Llegadas { get; private set; }
    public SteeringAgent agente;
    RadarSensor sensor;
    float descanso;
    readonly List<RadarSensor.Contacto> contactos = new List<RadarSensor.Contacto>();

    public void Preparar()
    {
        agente = GetComponent<SteeringAgent>();
        sensor = GetComponent<RadarSensor>();
        Llegadas = 0;
        Oculto = false;
        descanso = 0;
        agente.detenido = false;
        agente.velocidad = Vector3.zero;
        modelo.SetActive(true);
    }

    public void ActualizarRefugio(float dt)
    {
        if (Oculto)
        {
            descanso -= dt;
            if (descanso > .0001f) return;
            islas.CambiarMeta();
            Oculto = false;
            agente.detenido = false;
            modelo.SetActive(true);
        }
        if (sensor.Distancia(islas.Destino) >= .65f || agente.velocidad.magnitude >= 1.6f) return;

        Refugio = islas.Destino;
        Llegadas++;
        Oculto = true;
        descanso = segundosOculto;
        agente.detenido = true;
        agente.direccionDeseada = Vector3.zero;
        modelo.SetActive(false);
        accion = "ARRIVE";
        explicacion = "Oculto en la isla.";
    }

    public void Decidir(float dt, float tiempo)
    {
        if (Oculto) return;

        Vector3 rumbo = RumboIsla(tiempo);
        sensor.Detectar(contactos, dt);
        agente.direccionDeseada = EvitarPeligros(rumbo, dt);
    }

    Vector3 RumboIsla(float tiempo)
    {
        Vector3 posicion = transform.position;
        Vector3 meta = islas.Destino;
        float distancia = sensor.Distancia(meta);
        float velocidad = agente.velocidadMaxima;

        if (distancia < 7f)
        {
            accion = "ARRIVE";
            explicacion = "Frenar y llegar al centro.";
            return ArriveBehavior.Calcular(posicion, meta, velocidad, 5f);
        }
        if (distancia < 20f)
        {
            float angulo = tiempo * .7f;
            Vector3 punto = meta + new Vector3(Mathf.Cos(angulo), 0, Mathf.Sin(angulo)) * 1.5f;
            Vector3 movimiento = new Vector3(-Mathf.Sin(angulo), 0, Mathf.Cos(angulo)) * 1.05f;
            accion = "PURSUIT";
            explicacion = "Anticipar la aproximación.";
            return PursuitBehavior.Calcular(posicion, punto, movimiento, velocidad);
        }
        accion = "SEEK";
        explicacion = "Ir hacia la isla.";
        return SeekBehavior.Calcular(posicion, meta, velocidad);
    }

    Vector3 EvitarPeligros(Vector3 rumbo, float dt)
    {
        Vector3 evadir = Vector3.zero;
        bool peligro = false;
        float margen = margenSeguridad + 1f;
        float velocidad = agente.velocidadMaxima;
        foreach (RadarSensor.Contacto contacto in contactos)
        {
            float libre = Separacion(rumbo, contacto, dt);
            if (libre >= margen) continue;
            peligro = true;
            float peso = Mathf.Clamp01(1 - libre / margen);
            evadir += EvadeBehavior.Calcular(transform.position, contacto.posicion, contacto.velocidad, velocidad) * peso;
        }
        if (!peligro) return rumbo;

        accion = "EVADE";
        explicacion = "Esquivar amenazas.";
        return BuscarRumbo(rumbo, Vector3.ClampMagnitude(evadir, velocidad), dt);
    }

    float Separacion(Vector3 rumbo, RadarSensor.Contacto contacto, float dt)
    {
        Vector3 posicion = transform.position;
        Vector3 siguiente = agente.PreverPosicion(rumbo, dt);
        Vector3 velocidadPaso = (siguiente - posicion) / dt;
        float cerca = EvadeBehavior.DistanciaPrevista(posicion, velocidadPaso,
            contacto.posicion, contacto.velocidad, dt);
        float futuro = EvadeBehavior.DistanciaPrevista(siguiente, rumbo,
            contacto.posicion + contacto.velocidad * dt, contacto.velocidad, anticipacion);
        return Mathf.Min(cerca, futuro) - contacto.radio;
    }

    Vector3 BuscarRumbo(Vector3 rumbo, Vector3 evadir, float dt)
    {
        Vector3 combinado = SteeringManager.Combinar(rumbo, pesoMeta, evadir, pesoEvade);
        Vector3 haciaMeta = SteeringAgent.Plano(islas.Destino - transform.position).normalized;
        Vector3 mejor = rumbo;
        float mejorNota = float.NegativeInfinity;
        for (int i = 0; i <= 24; i++)
        {
            Vector3 candidato = i == 24 ? rumbo :
                Quaternion.Euler(0, i * 15f, 0) * haciaMeta * agente.velocidadMaxima;
            float libre = 10f;
            foreach (RadarSensor.Contacto contacto in contactos)
                libre = Mathf.Min(libre, Separacion(candidato, contacto, dt));
            Vector3 futuro = transform.position + candidato * anticipacion;
            float nota = 3f * Vector3.Dot(candidato.normalized, haciaMeta)
                + Vector3.Dot(candidato.normalized, combinado.normalized);
            nota -= 10f * Mathf.Max(0, margenSeguridad + 1f - libre);
            if (Mathf.Abs(futuro.x) > 49 || Mathf.Abs(futuro.z) > 27) nota -= 15f;
            if (nota > mejorNota)
            {
                mejorNota = nota;
                mejor = candidato;
            }
        }
        return mejor;
    }
}
