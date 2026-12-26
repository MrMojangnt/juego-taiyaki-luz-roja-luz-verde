using UnityEngine;

public class Win : MonoBehaviour
{
    [SerializeField] EscenarioJuego escenarioJuegoScript;
    [SerializeField] Collider2D col;

    private void Awake()
    {
        if(escenarioJuegoScript == null)
        {
            Debug.LogError("No hay un script del escenarioJuego asignado en el colliderWIn");
            return;
        }

        if(col == null)
        {
            col = GetComponent<Collider2D>();
        }

        if(col == null)
        {
            Debug.LogError("El collider de colliderwin no tiene collider lol");
            return;
        }
    }

    private void OnTriggerEnter2D(Collider2D collidersito)
    {
        if (collidersito.CompareTag("Player"))
        {
            escenarioJuegoScript.ActivarPanelWin();
        }
    }

}