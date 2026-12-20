using Unity.Hierarchy.Editor;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

public class EscenarioController : MonoBehaviour
{
    public SemaforoController semaforoController;

    [Header("Lo del jugador")]
    [SerializeField] Player jugadorScript;
    //ya se me olvidó porque era necesario XD

    [Header("Lo de la pausa")]
    [SerializeField] public Canvas canvasPausa;
    [SerializeField] public Image panelPausa;
    [SerializeField] public Button botonReanudar;
    [SerializeField] public Button botonSalir;
    [SerializeField] public Button botonConfiguracion;
    private bool panelPausaAbierto;

    [Header("Configuracion")] //solo es para el volumen, podes o mutear todo o dejarlo todo alto xd
    [SerializeField] public Button botonVolumenJuego;
    [SerializeField] public Button botonVolumenMusica;
    public bool volumenMusicaActivado;
    public bool volumenJuegoActivado;

    private void Start()
    {
        VerificarCanvasYImage();

        canvasPausa.enabled = false;
    }


    //lo de la pausa
    public void AbrirPanelPausa()
    {
        if(VerificarCanvasYImage() == false) return;

        if(panelPausaAbierto == true) return;

        canvasPausa.enabled = true;
        panelPausaAbierto = true;
    }

    private bool VerificarCanvasYImage()
    {
        bool verificarCanvasPausa;
        bool verificarPanelPausa;

        if (canvasPausa == null)
        {
            verificarCanvasPausa = TryGetComponent<Canvas>(out Canvas sa);
            Debug.LogError($"No hay Canvas asignado para la pausa en {name}");
            if (verificarCanvasPausa == false) return false;
        }

        if (panelPausa == null)
        {
            verificarPanelPausa = TryGetComponent<Image>(out Image sa);
            Debug.LogError($"No hay Image asignado para la pause en {name}");
            if (verificarPanelPausa == false) return false;
        }
    
        return true;
    }

    private void SetearBotones()
    {
        if (botonSalir == null || botonReanudar == null || botonConfiguracion == null)
        {
            Debug.LogError($"Falta asignar un botón en {name}");
            return;
        }

        botonReanudar.onClick.RemoveAllListeners();
        botonSalir.onClick.RemoveAllListeners();
        botonConfiguracion.onClick.RemoveAllListeners();

        botonReanudar.onClick.AddListener(ReanudarJuego);
        botonSalir.onClick.AddListener(SalirAlMenu);
        botonConfiguracion.onClick.AddListener(AbrirConfiguracion);
    }

    private void ReanudarJuego()
    {

    }

    private void AbrirConfiguracion()
    {

    }

    private void SalirAlMenu()
    {

    }
}