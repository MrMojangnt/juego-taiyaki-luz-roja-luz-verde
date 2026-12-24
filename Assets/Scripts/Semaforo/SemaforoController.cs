using System;
using System.Collections;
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

    [Header("Duracion de las luces")]
    [SerializeField] public float duracionRojo = 4f;
    [SerializeField] public float duracionAmarillo = 2f;
    [SerializeField] public float duracionVerde = 6f;

    [Header("Sprites")]
    [SerializeField] private SpriteRenderer spriteRenderer;
    [SerializeField] private Sprite spriteLuzRoja;
    [SerializeField] private Sprite spriteLuzAmarilla;
    [SerializeField] private Sprite spriteLuzVerde;
}