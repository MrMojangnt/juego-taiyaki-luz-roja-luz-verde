using UnityEngine;

public class Animaciones : MonoBehaviour
{
    [SerializeField] private SpriteRenderer spriteRenderer;
    [SerializeField] private Transform jugadorVisual;

    [Header("Los frames")]
    [SerializeField] private Sprite[] framesIdle;
}