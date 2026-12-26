using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody2D))]
public class Movimiento : MonoBehaviour
{
    public Player jugadorScript;
    public Vector2 direccion;
    public Rigidbody2D rb;

    private Animaciones an;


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

        an = jugadorScript.animacionesScript;


    }

    private void Update()
    {
        if (jugadorScript == null) return;

        if (jugadorScript.animacionesScript == null)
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
            Player.isMoving = false;
            return;
        }

        float movX = 0f;
        float movY = 0f;

        float valorDeMovimiento = 1f;

        if (jugadorScript.ModoInvertido == true)
        {
            valorDeMovimiento *= -1f;
        }

        direccion = Vector2.zero;
        Player.isMoving = false;

        if(EscenarioJuego.hiteado == true) return;  

        if (teclado.leftArrowKey.isPressed || teclado.aKey.isPressed)
        {
            movX -= valorDeMovimiento;
        }

        if (teclado.rightArrowKey.isPressed || teclado.dKey.isPressed)
        {
            movX += valorDeMovimiento;
        }

        if (teclado.downArrowKey.isPressed || teclado.sKey.isPressed)
        {
            movY -= valorDeMovimiento;
        }

        if (teclado.upArrowKey.isPressed || teclado.wKey.isPressed)
        {
            movY += valorDeMovimiento;
        }

        direccion = new Vector2(movX, movY).normalized;


        if (direccion.sqrMagnitude > 0.001f)
        {
            Player.isMoving = true;
        }
        else
        {
            Player.isMoving = false;
        }

        bool cambiaEnX = false;
        bool cambiaEnY = false; //estas dos son para diagonales

        if (direccion.x < -0.01f)
        {
            an.spriteRenderer.flipX = true;
            cambiaEnX = true;
        }
        else if (direccion.x > 0.01f)
        {
            an.spriteRenderer.flipX = false;
            cambiaEnX = true;
        }

        if (direccion.y < 0.01f || direccion.y > 0.01f)
        {
            cambiaEnY = true;
        }

        if (cambiaEnX == true && cambiaEnY == true)
        {
            if (direccion.y < 0f)
            {
                an.direccion = 1;
            }
            else
            {
                an.direccion = 3;
            }
        }
        else if (cambiaEnX)
        {
            an.direccion = 2;
        }
        else if (direccion.y > 0f)
        {
            an.direccion = 4;
        }
        else
        {
            an.direccion = 0;
        }
    }
}