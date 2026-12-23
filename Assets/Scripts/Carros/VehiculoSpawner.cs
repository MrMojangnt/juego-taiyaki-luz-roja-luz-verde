using System;
using System.Collections.Generic;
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

        if (temporizador > 0f)
        {
            return;
        }

        SpawnearCarro();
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

    private void SpawnearCarro()
    {
        int indiceCarril = UnityEngine.Random.Range(0, carriles.Length);
        CarrilStruct carril = carriles[indiceCarril];

        if (carril.puntoSpawn == null)
        {
            Debug.LogError($"El carril {indiceCarril} no tiene punto de spawn asignado");
            return;
        }

        VehiculoStruct vehiculo = SetearVehiculoStruct();
        if (vehiculo.datosDelVehiculo == null || vehiculo.prefabVehiculo == null)
        {
            Debug.LogError($"Hacen falta el scriptable object o el prefab dentro de vehiculo struct");
            return;
        }

        Colores colorActual = SetearColor(vehiculo.datosDelVehiculo);

        GameObject instancia = Instantiate(vehiculo.prefabVehiculo, carril.puntoSpawn.position, Quaternion.identity);
        VehiculoController controlador = instancia.GetComponent<VehiculoController>();

        if (controlador == null)
        {
            Debug.LogError($"El prefab de {vehiculo.prefabVehiculo.name} no tiene el script de VehiculoController");
            Destroy(instancia);
            return;
        }

        controlador.InicializarVehiculoData(vehiculo.datosDelVehiculo, colorActual, carril.direccionY, carril.velocidadInicial);
    }

    private VehiculoStruct SetearVehiculoStruct()
    {
        float probabilidadTotal = 0f;

        for (int i = 0; i < catalogoDeVehiculos.Length; i++)
        {
            VehiculoStruct vehiculo = catalogoDeVehiculos[i];
            if (vehiculo.datosDelVehiculo == null || vehiculo.prefabVehiculo == null) continue;

            if (vehiculo.datosDelVehiculo.probabilidadDeAparecer <= 0f) continue;

            probabilidadTotal += vehiculo.datosDelVehiculo.probabilidadDeAparecer;
        }

        if (probabilidadTotal <= 0f)
        {
            return catalogoDeVehiculos[0];
        }

        float tirada = UnityEngine.Random.Range(0f, probabilidadTotal);
        float valorAcumulado = 0f;

        for (int i = 0; i < catalogoDeVehiculos.Length; i++)
        {
            VehiculoStruct vehiculo = catalogoDeVehiculos[i];
            if (vehiculo.datosDelVehiculo == null || vehiculo.prefabVehiculo == null) continue;

            if (vehiculo.datosDelVehiculo.probabilidadDeAparecer <= 0f) continue;

            valorAcumulado += vehiculo.datosDelVehiculo.probabilidadDeAparecer;
            if (tirada <= valorAcumulado)
            {
                return vehiculo;
            }
        }

        return catalogoDeVehiculos[catalogoDeVehiculos.Length - 1];
    }

    private Colores SetearColor(VehiculoData datosVehiculo)
    {
        List<Colores> coloresDisponibles = new List<Colores>();


        for (int i = 0; i < datosVehiculo.spritesPorColores.Length; i++)
        {
            SpritesPorColor colorActual = datosVehiculo.spritesPorColores[i];

            if (colorActual.carroViendoPaAbajo != null && colorActual.carroViendoPaArriba != null)
            {
                coloresDisponibles.Add(colorActual.color);
            }
        }

        if (coloresDisponibles.Count == 0)
        {
            Debug.LogError($"{datosVehiculo} no tiene colores asignados");
            return Colores.Black;
        }

        int indice = UnityEngine.Random.Range(0, coloresDisponibles.Count);
        return coloresDisponibles[indice];
    }
}