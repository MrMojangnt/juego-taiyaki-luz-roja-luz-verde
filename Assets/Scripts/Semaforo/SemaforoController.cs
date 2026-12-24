using System;
using System.Collections;
using Unity.VisualScripting;
using UnityEngine;

public enum ColorLuz
{
    Rojo,
    Amarillo,
    Verde
}

public class SemaforoController : MonoBehaviour
{
    [SerializeField] private ColorLuz luzInicial = ColorLuz.Verde;
    public ColorLuz luzActual;
    public bool jugando;//esta la controlará escenario juego

    [Header("Duracion de las luces")]
    [SerializeField] public float duracionRojo = 4f;
    [SerializeField] public float duracionAmarillo = 2f;
    [SerializeField] public float duracionVerde = 6f;

    [Header("Sprites")]
    [SerializeField] private SpriteRenderer spriteRenderer;
    [SerializeField] private Sprite spriteLuzRoja;
    [SerializeField] private Sprite spriteLuzAmarilla;
    [SerializeField] private Sprite spriteLuzVerde;

    private Coroutine rutinaLuces;

    private void Awake()
    {
        luzActual = luzInicial;
        if (VerificarVariables() == false) return;
        SetearSprites(luzActual);

    }


    //manipulacion de los estados
    public void CambiarLuz(ColorLuz nuevaLuz)
    {
        luzActual = nuevaLuz;
        SetearSprites(nuevaLuz);
    }

    public void IniciarCiclo()
    {
        if (jugando == false) return;
        rutinaLuces = StartCoroutine(CicloSemaforo());
    }

    private IEnumerator CicloSemaforo()
    {
        while (true)
        {
            CambiarLuz(ColorLuz.Verde);
            yield return new WaitForSeconds(duracionVerde);

            CambiarLuz(ColorLuz.Amarillo);
            yield return new WaitForSeconds(duracionAmarillo);

            CambiarLuz(ColorLuz.Rojo);
            yield return new WaitForSeconds(duracionRojo);
        }
    }

    //inicializacion de variables
    private bool VerificarVariables()
    {
        if (spriteRenderer == null)
        {
            spriteRenderer = gameObject.GetComponent<SpriteRenderer>();
        }

        if (spriteRenderer == null)
        {
            spriteRenderer = gameObject.GetComponentInChildren<SpriteRenderer>();
        }

        if (spriteRenderer == null)
        {
            spriteRenderer = gameObject.GetComponentInParent<SpriteRenderer>();
        }

        if (spriteRenderer == null)
        {
            return false;
        }

        if (spriteLuzRoja == null)
        {
            Debug.LogError($"El sprite del semáforo con la luz roja activa no está asignada");
            return false;
        }

        if (spriteLuzAmarilla == null)
        {
            Debug.LogError($"El sprite del semáforo con la luz amarilla activa no está asignada");
            return false;
        }

        if (spriteLuzVerde == null)
        {
            Debug.LogError($"El sprite del semáforo con la luz verde activa no está asignada");
            return false;
        }

        return true;
    }

    private void SetearSprites(ColorLuz luz)
    {
        switch (luz)
        {
            case ColorLuz.Verde:
                spriteRenderer.sprite = spriteLuzVerde;
                break;
            case ColorLuz.Amarillo:
                spriteRenderer.sprite = spriteLuzAmarilla;
                break;
            case ColorLuz.Rojo:
                spriteRenderer.sprite = spriteLuzRoja;
                break;
            default:
                Debug.LogWarning("No hay luz actual");
                break;
        }
    }
}