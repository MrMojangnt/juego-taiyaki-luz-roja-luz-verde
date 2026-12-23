using System;
using UnityEngine;

[Serializable]
public struct CarrilStruct
{
    public Transform puntoSpawn;
    public int direccionY;
    public float velocidadInicial;
}

[Serializable]
public struct VehiculoStruct //alch no se como ponerle xd
{
    public VehiculoData datosDelVehiculo;
    public GameObject prefabVehiculo;
}

public class VehiculoSpawner : MonoBehaviour
{
    [SerializeField] private VehiculoStruct[] catalogoDeVehiculos;
    [SerializeField] private CarrilStruct[] carriles;

    [SerializeField] public float intervaloSpawn = 1.4f;
    [SerializeField] public float variacionAleatoria = 0.35f;

    private float temporizador;

    private void Update()
    {
        if (catalogoDeVehiculos == null || carriles == null)
        {
            return;
        }

        if (catalogoDeVehiculos.Length == 0 || carriles.Length == 0)
        {
            return;
        }

        temporizador -= Time.deltaTime;

        if(temporizador > 0f)
        {
            return;
        }

        temporizador = SacarIntervalo();
    }

    private float SacarIntervalo()
    {
        float random = UnityEngine.Random.Range(-variacionAleatoria, variacionAleatoria);
        float intervalo = intervaloSpawn + random;

        if (intervalo < 0.25f)
        {
            return 0.25f;
        }

        return intervalo;
    }
}