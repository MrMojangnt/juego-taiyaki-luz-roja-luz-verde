using UnityEngine;

public class VehiculoController : MonoBehaviour
{
    [SerializeField] private VehiculoData datosDelVehiculo;
    [SerializeField] private TipoCarro tipoVehiculo;
    [SerializeField] private Colores colorActual = Colores.Black;
    [SerializeField] private int direccionY = 1; //1 pa arriba, -1 pa abajo

    [SerializeField] public float velocidadInicial;

    [SerializeField] private SpriteRenderer spriteRenderer;


    private Rigidbody2D rb;
    public bool vehiculoDetenido;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();

        if (rb == null)
        {
            Debug.LogError($"No tiene asignado un rigidbody2D el {name}");
            return;
        }

        if(spriteRenderer == null)
        {
            spriteRenderer = GetComponent<SpriteRenderer>();
        }

        if (spriteRenderer == null)
        {
            spriteRenderer = GetComponentInChildren<SpriteRenderer>();
        }

        if (spriteRenderer == null)
        {
            Debug.LogError($"{name} no tiene asignado un spriteRenderer");
            return;
        }

        velocidadInicial = 4f;
    }

    private void FixedUpdate()
    {
        if (rb == null)
        {
            return;
        }

        if(vehiculoDetenido == true)
        {
            rb.linearVelocity = Vector2.zero;
            return; 
        }

        if(Player.isAlive == false)
        {
            Destroy(gameObject);
        }
        Debug.Log(rb.linearVelocity);

        float velocidadDireccionada = velocidadInicial * direccionY;
        rb.linearVelocity = new Vector2(0f, velocidadDireccionada);
        Debug.Log(rb.linearVelocity);
    }

    public void InicializarVehiculoData(VehiculoData nuevosDatosDelVehiculo, Colores nuevoColor, int nuevaDireccionY, float nuevaVelocidadInicial)
    {
        datosDelVehiculo = nuevosDatosDelVehiculo;
        colorActual = nuevoColor;
        tipoVehiculo = datosDelVehiculo.tipoCarroVehiculo;

        if (nuevaDireccionY >= 0)
        {
            direccionY = 1;
        }
        else
        {
            direccionY = -1;
        }

        velocidadInicial = nuevaVelocidadInicial * datosDelVehiculo.multiplicadorVelocidad;
        vehiculoDetenido = false;

        SetearDatos();
    }

    public void SetearDatos()
    {
        if (datosDelVehiculo == null || spriteRenderer == null)
        {
            return;
        }

        Sprite spriteDireccionado = InicializarSprite(datosDelVehiculo, colorActual, direccionY);

        if (spriteDireccionado != null)
        {
            spriteRenderer.sprite = spriteDireccionado;
        }
        else
        {
            Debug.LogError($"No hay sprites dentro del {datosDelVehiculo}");
        }
    }

    public static Sprite InicializarSprite(VehiculoData datoVehiculo, Colores color, int direccion)
    {
        if(datoVehiculo.spritesPorColores == null)
        {
            return null;
        }

        for(int i = 0; i < datoVehiculo.spritesPorColores.Length; i++)
        {
            SpritesPorColor spawn = datoVehiculo.spritesPorColores[i];
            if(spawn.color != color)
            {
                continue;
            }

            if(direccion >= 0 && spawn.carroViendoPaArriba != null)
            {
                return spawn.carroViendoPaArriba;
            }

            if(direccion < 0 && spawn.carroViendoPaAbajo != null)
            {
                return spawn.carroViendoPaAbajo;
            }
        }

        return null;
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
                Debug.Log($"Golpe por: {name} en {collision.gameObject.name}",this);

        if(collision.collider.CompareTag("Player") == true)
        {
            vehiculoDetenido = true;
            rb.linearVelocity = Vector2.zero;
            OnCollisionPlayer(collision);
            return;
        }

        if(collision.collider.TryGetComponent<VehiculoController>(out _))
        {
            vehiculoDetenido = true;
            rb.linearVelocity = Vector2.zero;
        }
    }

    private void OnCollisionExit2D(Collision2D collision)
    {
        if (collision.collider.TryGetComponent<VehiculoController>(out _))
        {
            vehiculoDetenido = false;
        }
    }

    private void OnCollisionPlayer(Collision2D collision)
    {
        var jugadorScript = ObtenerJugadorScript(collision.gameObject);

        if(jugadorScript.vidaActual > 1)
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

    private Player ObtenerJugadorScript(GameObject jugadorObject)
    {
        if(jugadorObject == null) return null;

        var jugadorScript = jugadorObject.GetComponent<Player>();

        if(jugadorScript == null)
        {
            jugadorScript = jugadorObject.GetComponentInChildren<Player>();
        }

        if(jugadorScript == null)
        {
            jugadorScript = jugadorObject.GetComponentInParent<Player>();
        }

        if(jugadorScript == null)
        {
            Debug.LogError($"{jugadorObject} no tiene asignado un PlayerScript");
            return null;
        }

        return jugadorScript;
    }
}