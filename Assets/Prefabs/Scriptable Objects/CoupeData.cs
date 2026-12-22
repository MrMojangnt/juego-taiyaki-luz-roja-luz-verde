using UnityEngine;

public enum Colores
{
    Black,
    Blue,
    Brown,
    Green,
    Magenta,
    Red,
    White,
    Yellow
}

[CreateAssetMenu(fileName = "CoupeData", menuName = "Carros/CoupeData")]
public class CoupeData : ScriptableObject
{
    public string nombreCarro;
    public Colores colorCarro;
    public Sprite carroViendoPaArriba;
    public Sprite carroViendoPaAbajo;

}