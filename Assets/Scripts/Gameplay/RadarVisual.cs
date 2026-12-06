using UnityEngine;

public class RadarVisual : MonoBehaviour
{
    public AvionAzul azul;
    public RadarSensor sensor;
    public Renderer sombra;
    public Material normal, aviso, peligro;

    float radioExterior = -1, radioInterior = -1;

    public void Actualizar()
    {
        if (radioExterior != sensor.alcance || radioInterior != sensor.radioEvasion)
        {
            radioExterior = sensor.alcance;
            radioInterior = sensor.radioEvasion;
            azul.radar.GetComponent<CirculoRadar>().Dibujar(radioExterior);
            azul.evasion.GetComponent<CirculoRadar>().Dibujar(radioInterior);
            sombra.transform.localScale = new Vector3(radioInterior * 2, .01f, radioInterior * 2);
        }
        bool visible = !azul.Oculto;
        azul.radar.enabled = azul.evasion.enabled = azul.trayectoria.enabled = visible;
        int nivel = sensor.NivelAlerta();
        azul.radar.sharedMaterial = nivel >= 1 ? aviso : normal;
        azul.evasion.sharedMaterial = nivel == 2 ? peligro : normal;
        sombra.enabled = visible && nivel == 2;
        Vector3 posicion = azul.transform.position + Vector3.up * .25f;
        azul.trayectoria.SetPosition(0, posicion);
        azul.trayectoria.SetPosition(1, posicion + azul.agente.direccionDeseada * 1.25f);
    }
    void OnGUI()
    {
        if (azul == null) return;

        Rect cuadro = new Rect(
            20, Screen.height - 100, 320, 80);

        GUI.Box(cuadro, "");

        GUIStyle titulo = new GUIStyle(GUI.skin.label);
        titulo.fontSize = 20;
        titulo.fontStyle = FontStyle.Bold;
        titulo.normal.textColor = Color.white;

        GUIStyle texto = new GUIStyle(GUI.skin.label);
        texto.fontSize = 16;
        texto.normal.textColor = Color.white;

        GUI.Label(
            new Rect(cuadro.x + 12, cuadro.y + 8, 300, 30),
            "ACCIÓN: " + azul.accion, titulo);

        GUI.Label(
            new Rect(cuadro.x + 12, cuadro.y + 40, 300, 30),
            azul.explicacion, texto);
    }
}
