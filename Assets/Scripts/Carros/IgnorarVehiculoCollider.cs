using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
[RequireComponent(typeof(Collider2D))]
public class IgnorarVehiculoCollider : MonoBehaviour
{
    [SerializeField] private Rigidbody2D rb;
    [SerializeField] private Collider2D colider;

    private void Awake()
    {
        if (rb == null)
        {
            rb = GetComponent<Rigidbody2D>();
        }

        if (colider == null)
        {
            colider = GetComponent<Collider2D>();
        }

        colider.isTrigger = true;
    }

    private void OnTriggerEnter2D(Collider2D collision)//lol no es collision pero igual
    {
        if (collision.CompareTag("Vehiculo") == true)
        {
            return;
        }

        if(collision.CompareTag("Player") == true)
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