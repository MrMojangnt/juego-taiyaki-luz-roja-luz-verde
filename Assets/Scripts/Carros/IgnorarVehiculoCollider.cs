using Unity.VisualScripting;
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

        colider.isTrigger = false;
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision == null)
        {
            return;
        }

        if (collision.gameObject.CompareTag("Vehiculo"))
        {
            colider.isTrigger = true;
        }
        else if (collision.gameObject.CompareTag("Player"))
        {
            colider.isTrigger = false;
        }

    }

    private void OnCollisionExit2D(Collision2D collision)
    {
        colider.isTrigger = false;
    }
}