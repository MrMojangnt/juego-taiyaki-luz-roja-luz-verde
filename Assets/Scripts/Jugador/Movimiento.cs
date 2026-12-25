using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody2D))]
public class Movimiento : MonoBehaviour
{
    public Player jugadorScript;
    public Vector2 direccion;
    public Rigidbody2D rb;


    private void Start()
    {
        if (jugadorScript == null) jugadorScript = GetComponent<Player>();

        if (jugadorScript == null) jugadorScript = GetComponentInChildren<Player>();

        if (jugadorScript == null) jugadorScript = GetComponentInParent<Player>();

        if (jugadorScript == null)
        {
            Debug.LogError($"{name} no tiene el componente Player. Kavayo!!!!");
            return;
        }

        if (rb == null) rb = GetComponent<Rigidbody2D>();

        if (rb == null) rb = GetComponentInChildren<Rigidbody2D>();

        if (rb == null) rb = GetComponentInParent<Rigidbody2D>();


    }

    private void Update()
    {
        if(jugadorScript.animacionesScript == null)
        {
            Debug.LogError("No hay un script de animaciones asignado en el objeto Player");
            return;
        }

        LeerEntradaDeMovimiento();
    }

    private void FixedUpdate()
    {
        if (rb == null) return;

        if (Time.timeScale <= 0f)
        {
            rb.linearVelocity = Vector2.zero;
            return;
        }

        rb.linearVelocity = direccion * jugadorScript.velocidad;
    }
    public void LeerEntradaDeMovimiento()
    {
        var teclado = Keyboard.current;
        if (teclado == null)
        {
            direccion = Vector2.zero;
            return;
        }

        if (jugadorScript == null) return;

        float movX = 0f;
        float movY = 0f;

        float valorDeMovimiento = 1f;
        jugadorScript.animacionesScript.isMoving = false;

        if (jugadorScript.ModoInvertido == true) valorDeMovimiento *= -1;

        if(teclado.leftArrowKey.isPressed || teclado.aKey.isPressed)
        {
            jugadorScript.animacionesScript.direccion = 2;
            jugadorScript.animacionesScript.spriteRenderer.flipX = true;
            jugadorScript.animacionesScript.isMoving = true;
            movX -= valorDeMovimiento;
        }

        if(teclado.rightArrowKey.isPressed || teclado.dKey.isPressed)
        {
            jugadorScript.animacionesScript.direccion = 2;
            jugadorScript.animacionesScript.spriteRenderer.flipX = false;
            jugadorScript.animacionesScript.isMoving = true;
            movX += valorDeMovimiento;
        }

        if(teclado.downArrowKey.isPressed || teclado.sKey.isPressed)
        {
            jugadorScript.animacionesScript.direccion = 0;
            jugadorScript.animacionesScript.spriteRenderer.flipX = false;
            jugadorScript.animacionesScript.isMoving = true;
            movY -= valorDeMovimiento;
        }

        if(teclado.upArrowKey.isPressed || teclado.wKey.isPressed)
        {
            jugadorScript.animacionesScript.direccion = 4;
            jugadorScript.animacionesScript.spriteRenderer.flipX = false;
            jugadorScript.animacionesScript.isMoving = true;
            movY += valorDeMovimiento;
        }

        direccion = new Vector2(movX, movY).normalized;

    }
}