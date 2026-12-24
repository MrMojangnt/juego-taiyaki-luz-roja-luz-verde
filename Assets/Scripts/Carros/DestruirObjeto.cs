using UnityEngine;

[RequireComponent(typeof(Collider2D))]
public class DestruirObjeto : MonoBehaviour
{
    [SerializeField] private Collider2D colider;

    private void Start()
    {
        if (colider == null)
        {
            colider = GetComponent<Collider2D>();
        }
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        Destroy(collision.gameObject);
    }
}