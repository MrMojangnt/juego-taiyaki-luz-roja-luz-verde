using UnityEngine;

public class EscenarioJuego : MonoBehaviour
{
    [SerializeField] public Player jugadorScript;

    private void Start()
    {
        if (jugadorScript == null)
        {
            jugadorScript = BuscarJugadorScript();
        }
    }

    public Player BuscarJugadorScript()
    {
        var playerObject = GameObject.FindGameObjectWithTag("Player");

        var playerScript = playerObject.GetComponent<Player>();

        if (playerScript == null)
        {
            playerScript = playerObject.GetComponentInParent<Player>();
        }

        return playerScript;
    }
}