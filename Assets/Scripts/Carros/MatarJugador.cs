using UnityEngine;

[RequireComponent(typeof(Collider2D))]
public class IgnorarVehiculoCollider : MonoBehaviour
{
    [SerializeField] private Collider2D colider;

    private void Awake()
    {
        if (colider == null)
        {
            colider = GetComponent<Collider2D>();
        }

        colider.isTrigger = true;
    }

    private void OnTriggerEnter2D(Collider2D collision)//lol no es collision pero igual
    {
        Debug.Log($"Golpe por: {name} en {collision.name}", this);
        if (collision.CompareTag("Vehiculo") == true)
        {
            return;
        }

        if (collision.CompareTag("Player") == true)
        {
            MatarJugador(collision.gameObject);
        }
    }

    private void MatarJugador(GameObject jugadorObject)
    {
        var jugadorScript = jugadorObject.GetComponent<Player>();

        if (jugadorScript.vidaActual > 1)
        {
            jugadorScript.vidaActual--;
            jugadorScript.transform.position = jugadorScript.posRespawn;
        }
        else    
        {
            jugadorScript.vidaActual--;
            jugadorScript.Morir();
        }
    }
}