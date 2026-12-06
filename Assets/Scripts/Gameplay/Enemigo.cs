using UnityEngine;

[RequireComponent(typeof(SteeringAgent))]
public class Enemigo : MonoBehaviour
{
    public enum Tipo { Amarillo, Naranja, Rojo }
    public Tipo tipo;
    public AvionAzul azul;
    public Islas islas;
    public Tormenta[] nubes;
    public float alcance = 13f, zona = 16f;
    public Vector3 basePatrulla;
    public bool Persiguiendo { get; private set; }
    SteeringAgent agente;
    float angulo, cambiar;

    public void Preparar()
    {
        agente = GetComponent<SteeringAgent>();
        agente.velocidad = Vector3.zero;
        cambiar = 0;
        Persiguiendo = false;
    }

    public void Decidir(float dt, float tiempo)
    {
        Vector3 rumbo = ElegirRumbo(tiempo);
        agente.direccionDeseada = EvitarObstaculos(rumbo, dt);
    }

    Vector3 ElegirRumbo(float tiempo)
    {
        Vector3 posicion = transform.position;
        Vector3 objetivo = azul.transform.position;
        float velocidad = agente.velocidadMaxima;
        Persiguiendo = false;

        if (azul.Oculto)
        {
            if (tiempo >= cambiar)
            {
                angulo = Random.Range(-40f, 40f);
                cambiar = tiempo + 1f;
            }
            Vector3 salida = SteeringAgent.Plano(posicion - azul.Refugio);
            if (salida.sqrMagnitude < .01f) salida = Vector3.forward;
            return WanderBehavior.Calcular(salida, angulo, velocidad);
        }

        bool cerca = Distancia(posicion, objetivo) < alcance && Distancia(basePatrulla, objetivo) < zona;
        if (tipo != Tipo.Rojo && !cerca)
            return ArriveBehavior.Calcular(posicion, basePatrulla, velocidad, 4f);

        Persiguiendo = true;
        if (tipo == Tipo.Amarillo)
            return SeekBehavior.Calcular(posicion, objetivo, velocidad);

        Vector3 rumbo = PursuitBehavior.Calcular(posicion, objetivo, azul.agente.velocidad, velocidad);
        if (rumbo.sqrMagnitude < .01f)
            return SeekBehavior.Calcular(posicion, objetivo, velocidad);
        return rumbo;
    }

    float Distancia(Vector3 a, Vector3 b)
    {
        return SteeringAgent.Plano(a - b).magnitude;
    }

    Vector3 EvitarObstaculos(Vector3 rumbo, float dt)
    {
        if (rumbo.sqrMagnitude < .01f) return Vector3.zero;
        Vector3 mejor = rumbo;
        float mejorNota = float.NegativeInfinity;
        Vector3 posicion = transform.position;
        for (int i = 0; i <= 16; i++)
        {
            Vector3 candidato = i == 16 ? Vector3.zero : Quaternion.Euler(0, i * 22.5f, 0) * rumbo;
            Vector3 siguiente = agente.PreverPosicion(candidato, dt);
            Vector3 paso = (siguiente - posicion) / dt;
            Vector3 futuro = siguiente + candidato * .8f;
            float libre = 20f;
            foreach (Transform isla in islas.puntos)
                libre = Mathf.Min(libre, Margen(posicion, paso, candidato, isla.position, Vector3.zero, 6.7f, dt));
            foreach (Tormenta nube in nubes)
                libre = Mathf.Min(libre, Margen(posicion, paso, candidato, nube.transform.position, nube.velocidad, nube.radio + .8f, dt));
            float nota = Vector3.Dot(candidato.normalized, rumbo.normalized) * 3f;
            nota -= Mathf.Max(0, 1f - libre) * 12f;
            if (Mathf.Abs(futuro.x) > 49 || Mathf.Abs(futuro.z) > 27) nota -= 12f;
            if (tipo != Tipo.Rojo && !azul.Oculto)
                nota -= Mathf.Max(0, Distancia(futuro, basePatrulla) - zona);
            if (nota > mejorNota)
            {
                mejorNota = nota;
                mejor = candidato;
            }
        }
        return mejor;
    }
    float Margen(Vector3 posicion, Vector3 paso, Vector3 rumbo, Vector3 obstaculo,
        Vector3 movimiento, float radio, float dt)
    {
        float ahora = EvadeBehavior.DistanciaPrevista(posicion, paso, obstaculo, movimiento, dt);
        float despues = EvadeBehavior.DistanciaPrevista(posicion + paso * dt, rumbo,
            obstaculo + movimiento * dt, movimiento, .8f);
        return Mathf.Min(ahora, despues) - radio;
    }
}
