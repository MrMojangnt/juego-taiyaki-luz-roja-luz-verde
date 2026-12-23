using UnityEngine;
using System;

public enum Colores
{
    Black,
    Blue,
    Brown,
    Green,
    Magenta,
    Red,
    White,
    Yellow,
    UniqueColor
}

public enum TipoCarro
{
    Coupe,
    Civic,
    Sedan,
    Taxi,
    Supercar,
    SUV,
    Limosina,
    Pickup,
    Wagon,
    BoxTruck,
}

[Serializable]
public struct SpritesPorColor
{
    public Colores color;
    public Sprite carroViendoPaAbajo;
    public Sprite carroViendoPaArriba;
}

[CreateAssetMenu(fileName = "VehiculoData", menuName = "Vehiculos/VehiculoData")]
public class VehiculoData : ScriptableObject
{
    public string nombreCarro;
    public TipoCarro tipoCarroVehiculo;
    public SpritesPorColor[] spritesPorColores;
    public float multiplicadorVelocidad;
    public float probabilidadDeAparecer; //se me acaba de ocurrir porque iba a hacer el scriptable object de la limosina lol
}