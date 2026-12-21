using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Linq;

public class EscenarioJuego : MonoBehaviour
{
    public GameObject objetoPadre;
    [SerializeField] public GameObject jugadorObject;
    [SerializeField] public Player jugadorScript;

    [SerializeField] public Vector2 posRespawn;
    public Vector2 posJugador;

    [Header("HUD PUNTOS")]//creo que solo será de vida igual
    [SerializeField] public Image panelCorazones;
    [SerializeField] public Image[] corazones;


    [Header("Menu Muerte")]
    public bool PanelMuerteAbierto;
    [SerializeField] public Canvas canvasMenuMuerte;
    [SerializeField] public Image panelMuerte;
    [SerializeField] public TMP_Text TituloPanelMuerte;
    [SerializeField] public Button botonRestart;//sera un icono de flecha sin txto
    [SerializeField] public Button botonSalirAMenuPrincipal;//sera una casita sin texto

    private void Start()
    {
        if (jugadorObject == null)
        {
            jugadorObject = GameObject.FindGameObjectWithTag("Player");
        }

        if (jugadorObject == null)
        {
            Debug.LogError($"No detecta el gameObject del jugador en {name}");
            return;
        }

        if (jugadorScript == null)
        {
            jugadorScript = BuscarJugadorScript();
        }

        if (jugadorScript == null)
        {
            Debug.LogError($"{name} no tiene asignado el script del jugador");
            return;
        }

        objetoPadre = transform.root.gameObject;

        if (objetoPadre == null)
        {
            Debug.LogError($"{name} no está en la jerarquia del escenario. Ponelo ahi, respetá la jerarquia");
            return;
        }

        if (canvasMenuMuerte == null)
        {
            MyUtilities.BuscarCanvasPorSiAcasoSonNulos("Menu Muerte", objetoPadre);
        }

        canvasMenuMuerte.enabled = false;

        jugadorObject.transform.position = posRespawn;
    }

    private void Update()
    {
        Verificar0VidasJugador();
    }

    public Player BuscarJugadorScript()
    {
        var playerObject = GameObject.FindGameObjectWithTag("Player");

        if (playerObject == null)
        {
            Debug.LogWarning("No hay un gameobject con el Tag \"Player\" o tal vez no hay jugador xd");
        }

        var playerScript = playerObject.GetComponent<Player>();

        if (playerScript == null)
        {
            playerScript = playerObject.GetComponentInParent<Player>();
        }

        return playerScript;
    }

    //lo de la vida
    public void SetearCorazones()
    {
        if (jugadorScript == null)
        {
            Debug.LogError("Escenario Juego no tiene asignado jugadorScript");
            return;
        }

        if(corazones.Length == 0) return;

        if(jugadorScript.vidaActual == 0)
        {
            foreach (Image i in corazones)
            {
                i.enabled = false;
            }
        }
        else
        {
            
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

        jugadorScript.vidaActual = 3;
        jugadorScript.transform.position = posRespawn;
        jugadorScript.velocidad = 5f;
    }

    //lo del panel muerte
    public void Verificar0VidasJugador()
    {
        if (jugadorScript.vidaActual == 0)
        {
            ActivarPanelMuerte();
        }
    }

    public void ActivarPanelMuerte()
    {
        if (PanelMuerteAbierto == true) return;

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
            Respawnear();
        });

        botonSalirAMenuPrincipal.onClick.AddListener(() =>
        {

        });
    }


}