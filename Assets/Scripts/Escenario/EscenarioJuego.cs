using UnityEngine;
using UnityEngine.UI;
using TMPro;
using Unity.VisualScripting;

public class EscenarioJuego : MonoBehaviour
{
    public GameObject objetoPadre;
    [SerializeField] public GameObject jugadorObject;

    [Header("Referencias Importantes")]
    [SerializeField] public TransicionController transicionControllerScript;
    [SerializeField] public EscenarioController escenarioControllerScript;
    [SerializeField] public Player jugadorScript;
    [SerializeField] public GameObject semaforoObject;
    [SerializeField] public SemaforoController semaforoControllerScript;

    [Header("Posiciones del jugador")]
    private Vector2 posRespawn;
    public Vector2 posJugador;

    [Header("Sonidos")]
    [SerializeField] public AudioSFX audioJuegoScript;

    [Header("El mapa")]
    [SerializeField] public Canvas canvasBackground;

    [Header("HUD VIDA")]
    [SerializeField] public Canvas canvasHUD;
    [SerializeField] public Image panelCorazones;
    [SerializeField] public Image[] corazones;
    public bool vidaCompleta;

    [Header("Menu Muerte")]
    public bool PanelMuerteAbierto;
    [SerializeField] public Canvas canvasMenuMuerte;
    [SerializeField] public Image panelMuerte;
    [SerializeField] public TMP_Text TituloPanelMuerte;
    [SerializeField] public Button botonRestart;//sera un icono de flecha sin txto
    [SerializeField] public Button botonSalirAMenuPrincipal;//sera una casita sin texto

    private int ultimaVida = -1;

    [Header("Panel Win")]
    [SerializeField] public Collider2D colliderWin;
    [SerializeField] public Canvas canvasMenuWin;
    [SerializeField] public Image panelWin;
    [SerializeField] public TMP_Text TituloPanelWin;
    [SerializeField] public Button botonRestartWin;
    [SerializeField] public Button botonSalirMenuWin;
    public bool panelWinAbierto;

    [Header("Vehiculos")]//estas tienen que ser puestas si o si dede unity
    [SerializeField] public VehiculoSpawner vehiculoSpawnerArriba;
    [SerializeField] public VehiculoSpawner vehiculoSpawnerAbajo;

    [Header("Variables estaticas para controlar los respawns")]
    public static bool puedeRespawnear;
    public static bool hiteado;

    private void Start()
    {
        if (InicializarVariables() == false) return;

        canvasMenuMuerte.enabled = false;
        PanelMuerteAbierto = false;

        canvasMenuWin.enabled = false;
        panelWin.enabled = false;


        semaforoObject.SetActive(false);
        canvasHUD.enabled = true;
        canvasBackground.enabled = true;

        posRespawn = new Vector2(-7.74f, -3.09f);

        jugadorObject.transform.position = posRespawn;
        posJugador = posRespawn;

        vidaCompleta = true;
        SetearCorazones(true);
    }

    private void Update()
    {
        if (jugadorScript == null || jugadorObject == null) return;

        posJugador = jugadorObject.transform.position;

        if (jugadorScript.vidaActual != ultimaVida)
        {
            SetearCorazones(false);
        }

        if (PanelMuerteAbierto == true)
        {
            vehiculoSpawnerAbajo.enabled = false;
            vehiculoSpawnerArriba.enabled = false;
        }

        Verificar0VidasJugador();
    }

    private bool InicializarVariables()
    {
        if (jugadorObject == null)
        {
            jugadorObject = GameObject.FindGameObjectWithTag("Player");
        }

        if (jugadorObject == null)
        {
            Debug.LogError($"No detect el gameObject del jugador en {name}");
            return false;
        }

        if (jugadorScript == null)
        {
            jugadorScript = BuscarJugadorScript();
        }

        if (jugadorScript == null)
        {
            Debug.LogError($"{name} no tiene asignado el script del jugador");
            return false;
        }

        objetoPadre = transform.root.gameObject;

        if (objetoPadre == null)
        {
            Debug.LogError($"{name} no está en la jerarquía del escenario. Ponelo ahi, respetá la jerarquía");
            return false;
        }

        if (escenarioControllerScript == null)
        {
            escenarioControllerScript = FindAnyObjectByType<EscenarioController>();
        }

        if (canvasMenuMuerte == null)
        {
            canvasMenuMuerte = MyUtilities.BuscarCanvasPorSiAcasoSonNulos("Menu Muerte", objetoPadre);
        }

        if (canvasMenuMuerte == null)
        {
            Debug.LogError($"No se encontró el canvas para la muerte en {name}");
            return false;
        }

        if (canvasBackground == null)
        {
            Debug.LogError("No hay mapa en escenario juego");
            return false;
        }

        if (canvasHUD == null)
        {
            Debug.LogError("No hay canvas HUD en escenario Juego");
            return false;
        }

        if (corazones == null || corazones.Length == 0 || corazones.Length > Player.vidaMaxima)
        {
            Debug.LogError("Las imagenes de los corazones no están puestos o hay más de 3");
            return false;
        }

        if (vehiculoSpawnerAbajo == null || vehiculoSpawnerArriba == null)
        {
            Debug.LogError($"Hace falta poner el script de vehiculospawner en {name}");
            return false;
        }

        if (semaforoControllerScript == null)
        {
            Debug.LogError($"No hay semaforoController asignado en {name}");
            return false;
        }

        if (semaforoControllerScript != null && semaforoObject == null)
        {
            semaforoObject = semaforoControllerScript.transform.gameObject;
        }

        return true;
    }

    public Player BuscarJugadorScript()
    {
        if (jugadorObject == null)
        {
            jugadorObject = GameObject.FindGameObjectWithTag("Player");
        }

        if (jugadorObject == null)
        {
            Debug.LogWarning("No hay un gameobject con el Tag \"Player\" o tal vez no hay jugador xd");
        }

        var playerScript = jugadorObject.GetComponent<Player>();

        if (playerScript == null)
        {
            playerScript = jugadorObject.GetComponentInParent<Player>();
        }

        return playerScript;
    }

    //lo de la vida
    public void SetearCorazones(bool setear)
    {
        int vidaActual = jugadorScript.vidaActual;

        if (vidaActual < 0)
        {
            vidaActual = 0;
        }

        if (vidaActual > corazones.Length)
        {
            vidaActual = corazones.Length;
        }

        if (setear == false && vidaActual == ultimaVida) return;

        for (int i = 0; i < corazones.Length; i++)
        {
            if (corazones[i] == null) continue;

            if (i < vidaActual)
            {
                corazones[i].enabled = true;
            }
            else
            {
                corazones[i].enabled = false;
            }
        }

        ultimaVida = vidaActual;
        if (vidaActual == corazones.Length)
        {
            vidaCompleta = true;
        }
        else
        {
            vidaCompleta = false;
        }
    }

    //para revivir
    public void Respawnear()
    {
        if (PanelMuerteAbierto == true)
        {
            PanelMuerteAbierto = false;
            canvasMenuMuerte.enabled = false;
        }

        if (panelWinAbierto == true)
        {
            panelWinAbierto = false;
            canvasMenuWin.enabled = false;
        }

        jugadorObject.SetActive(true);
        EscenarioJuego.hiteado = false;
        EscenarioJuego.puedeRespawnear = true;
        Player.isAlive = true;
        jugadorScript.vidaActual = 3;
        jugadorScript.transform.position = posRespawn;
        jugadorScript.velocidad = 2f;
        SetearCorazones(true);
    }

    //lo del panel win
    public void ActivarPanelWin()
    {
        if (panelWinAbierto == true) return;

        if(audioJuegoScript != null)
        {
            audioJuegoScript.ReproducirWinSound();
        }

        vehiculoSpawnerAbajo.enabled = false;
        vehiculoSpawnerArriba.enabled = false;
        semaforoControllerScript.jugando = false;
        semaforoControllerScript.enabled = false;
        EliminarCarros();
        Time.timeScale = 0f;
        jugadorObject.SetActive(false);
        canvasMenuWin.enabled = true;
        panelWin.enabled = true;
        panelWinAbierto = true;
        SetearBotonesMenuWin();
    }

    private void SetearBotonesMenuWin()
    {
        if (botonRestartWin == null || botonSalirMenuWin == null)
        {
            Debug.LogError($"No están inicializados los botones del menu win en {name}");
            return;
        }

        if (TituloPanelWin != null)
        {
            TituloPanelWin.text = "HAS GANADO";
        }

        botonRestartWin.onClick.RemoveAllListeners();
        botonSalirMenuWin.onClick.RemoveAllListeners();

        botonRestartWin.onClick.AddListener(() =>
        {
            Time.timeScale = 1f;
            EliminarCarros();
            vehiculoSpawnerAbajo.enabled = true;
            vehiculoSpawnerArriba.enabled = true;
            semaforoObject.SetActive(true);
            semaforoControllerScript.jugando = true;
            semaforoControllerScript.enabled = false;//por si acaso
            semaforoControllerScript.enabled = true;
            Respawnear();
        });

        botonSalirMenuWin.onClick.AddListener(() =>
        {
            Time.timeScale = 1f;
            EliminarCarros();
            semaforoControllerScript.jugando = false;
            semaforoObject.SetActive(false);
            panelWinAbierto = false;
            canvasMenuWin.enabled = false;
            canvasBackground.enabled = false;
            vehiculoSpawnerAbajo.enabled = false;
            vehiculoSpawnerArriba.enabled = false;
            puedeRespawnear = true;
            canvasHUD.enabled = false;
            MyUtilities.IrAlMenuConFade(transicionControllerScript, escenarioControllerScript, Estados.MenuPrincipal, canvasMenuWin);
        });
    }

    //lo del panel muerte
    public void Verificar0VidasJugador()
    {
        if (jugadorScript.vidaActual <= 0)
        {
            ActivarPanelMuerte();
        }
    }

    public void ActivarPanelMuerte()
    {
        if (PanelMuerteAbierto == true) return;

        EliminarCarros();
        Time.timeScale = 0f;
        Player.isAlive = false;
        jugadorObject.SetActive(false);
        PanelMuerteAbierto = true;
        canvasMenuMuerte.enabled = true;
        SetearBotones();
    }
    public void SetearBotones()
    {
        if (botonRestart == null || botonSalirAMenuPrincipal == null)
        {
            Debug.LogError("LOS BOTONES DEL PANEL MUERTE NO PUEDEN SER NULOS");
            return;
        }

        botonRestart.onClick.RemoveAllListeners();
        botonSalirAMenuPrincipal.onClick.RemoveAllListeners();

        botonRestart.onClick.AddListener(() =>
        {
            Time.timeScale = 1f;
            vehiculoSpawnerAbajo.enabled = true;
            vehiculoSpawnerArriba.enabled = true;
            semaforoControllerScript.enabled = false;
            semaforoControllerScript.enabled = true;
            Respawnear();
        });

        botonSalirAMenuPrincipal.onClick.AddListener(() =>
        {
            Time.timeScale = 1f;
            EliminarCarros();
            semaforoControllerScript.jugando = false;
            semaforoObject.SetActive(false);
            PanelMuerteAbierto = false;
            canvasMenuMuerte.enabled = false;
            canvasHUD.enabled = false;
            canvasBackground.enabled = false;
            vehiculoSpawnerAbajo.enabled = false;
            vehiculoSpawnerArriba.enabled = false;
            EscenarioJuego.puedeRespawnear = true;
            escenarioControllerScript.CambiarEstadoConFade(transicionControllerScript, Estados.MenuPrincipal, canvasMenuMuerte);
        });
    }

    public void EliminarCarros()
    {
        var carrosList = GameObject.FindGameObjectsWithTag("Vehiculo");

        foreach (GameObject i in carrosList)
        {
            Destroy(i);
        }
    }

}