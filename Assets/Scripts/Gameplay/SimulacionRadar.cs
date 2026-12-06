using UnityEngine;

public class SimulacionRadar : MonoBehaviour
{
    public AvionAzul azul;
    public Enemigo[] enemigos;
    public Clima clima;
    public RadarVisual visual;
    public const float Paso = .05f;
    public float Tiempo { get; private set; }
    float acumulado;

    void Start()
    {
        Preparar();
    }

    public void Preparar()
    {
        Tiempo = 0;
        acumulado = 0;
        azul.Preparar();
        azul.islas.CambiarMeta();
        clima.Preparar();
        foreach (Enemigo enemigo in enemigos) enemigo.Preparar();
        visual.Actualizar();
    }

    void Update()
    {
        acumulado += Mathf.Min(Time.deltaTime, .25f);
        while (acumulado >= Paso)
        {
            Avanzar();
            acumulado -= Paso;
        }
        visual.Actualizar();
    }

    public void Avanzar()
    {
        Tiempo += Paso;
        azul.ActualizarRefugio(Paso);
        foreach (Tormenta nube in clima.nubes) nube.PrepararMovimiento(Paso);
        foreach (Enemigo enemigo in enemigos) enemigo.Decidir(Paso, Tiempo);
        azul.Decidir(Paso, Tiempo);
        azul.agente.Mover(Paso);
        foreach (Enemigo enemigo in enemigos) enemigo.GetComponent<SteeringAgent>().Mover(Paso);
        foreach (Tormenta nube in clima.nubes) nube.Mover(Paso, Tiempo);
        clima.Actualizar(Tiempo);
    }
}
