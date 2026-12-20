using UnityEngine;

public class EscenarioJuego : MonoBehaviour
{
    [SerializeField] public Player jugadorScript;

    public Vector2 posRespawn;
    public Vector2 posJugador;


    [Header("Panel Muerte")]
    public bool PanelMuerteAbierto;

    private void Start()
    {
        if (jugadorScript == null)
        {
            jugadorScript = BuscarJugadorScript();
        }
    }

    private void Update()
    {
        if(PanelMuerteAbierto == false)
        {
            //algo para abrir eso
            PanelMuerteAbierto = true;
        }
    }

    public Player BuscarJugadorScript()
    {
        var playerObject = GameObject.FindGameObjectWithTag("Player");

        if(playerObject == null)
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
}