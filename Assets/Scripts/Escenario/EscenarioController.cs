using UnityEngine;
using UnityEngine.UI;
using TMPro;

public enum Estados
{
    MenuPrincipal,
    BarraProgreso,
    Jugando,
    Pausa,
    Configuracion
}

public class EscenarioController : MonoBehaviour
{
    public SemaforoController semaforoController;
    public Estados estadoActual;


    [Header("Lo del jugador")]
    [SerializeField] Player jugadorScript;
    //ya se me olvidó porque era necesario XD

    [Header("Menu Principal")]
    [SerializeField] public Canvas canvasMenuPrincipal;
    [SerializeField] public Image panelMenuPrincipal;
    [SerializeField] public TMP_Text TituloMenuPrincipal;
    [SerializeField] public Button botonJugar;
    [SerializeField] public TMP_Text textoBotonJugar;
    [SerializeField] public Button botonConfiguracion;
    [SerializeField] public TMP_Text textoBotonConfiguracion;
    [SerializeField] public Button botonSalir;
    [SerializeField] public TMP_Text textoBotonSalir;

    [Header("Lo de la pausa")]
    [SerializeField] public Canvas canvasPausa;
    [SerializeField] public Image panelPausa;
    [SerializeField] public Button botonReanudar;
    [SerializeField] public TMP_Text textoBotonReanudar;
    [SerializeField] public Button botonSalirAlMenu;
    [SerializeField] public TMP_Text textoBotonSalirAlMenu;
    [SerializeField] public Button botonConfiguracionPausa;
    [SerializeField] public TMP_Text textoBotonConfiguracionPausa;
    private bool panelPausaAbierto;

    [Header("Configuracion")] //solo es para el volumen, podes o mutear todo o dejarlo todo alto xd
    [SerializeField] public Button botonVolumenJuego;//no tiene texto, solo icono
    [SerializeField] public Button botonVolumenMusica;//no tiene texto, solo icono
    public bool volumenMusicaActivado;
    public bool volumenJuegoActivado;

    private void Start()
    {
        estadoActual = Estados.MenuPrincipal;

        VerificarCanvasYImage();

        canvasPausa.enabled = false;
    }

    //para controlar los estados de escena
    public void CambiarEstado(Estados nuevoEstado)
    {
        switch (nuevoEstado)
        {
            case Estados.MenuPrincipal:
                estadoActual = Estados.MenuPrincipal;
                ActivarMenuPrincipal();
                break;
        }
    }

    //lo del menu principal
    public void ActivarMenuPrincipal()
    {
        if (canvasMenuPrincipal == null)
        {
            Debug.LogError($"{name} no tiene asignado un canvas para el Menú Principal");
            return;
        }

        canvasMenuPrincipal.enabled = true;
        SetearElementosMenuPrincipal();
    }

    private void SetearElementosMenuPrincipal()
    {
        TituloMenuPrincipal.text = "Luz Roja, Luz Verde";


    }

    private void SetearBotonesMenuPrincipal()
    {
        if (botonJugar == null || botonConfiguracion == null || botonSalir == null)
        {
            Debug.LogError($"{name} no tiene asignados los botones del menú principal");
            return;
        }

        botonJugar.onClick.RemoveAllListeners();
        botonJugar.onClick.AddListener(() =>
        {
            canvasMenuPrincipal.enabled = false;
            CambiarEstado(Estados.Jugando);
        });

        botonConfiguracion.onClick.RemoveAllListeners();
        botonConfiguracion.onClick.AddListener(() =>
        {
            //aqui no se borra el menu porque la configuracion no ocupara toda la pantalla
            CambiarEstado(Estados.Configuracion);
        });
    }

    //lo de la pausa
    public void AbrirPanelPausa()
    {
        if (VerificarCanvasYImage() == false) return;

        if (panelPausaAbierto == true) return;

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

    private void SetearBotonesPausa()
    {
        if (botonSalir == null || botonReanudar == null || botonConfiguracion == null)
        {
            Debug.LogError($"Falta asignar un botón en {name}");
            return;
        }

        botonReanudar.onClick.RemoveAllListeners();
        botonSalirAlMenu.onClick.RemoveAllListeners();
        botonConfiguracionPausa.onClick.RemoveAllListeners();

        botonReanudar.onClick.AddListener(ReanudarJuego);
        botonSalirAlMenu.onClick.AddListener(SalirAlMenu);
        botonConfiguracionPausa.onClick.AddListener(AbrirConfiguracion);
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