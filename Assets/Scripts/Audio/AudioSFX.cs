using UnityEngine;

public class AudioSFX : MonoBehaviour
{
    [SerializeField] public AudioSource audioJuego;

    [SerializeField] public AudioClip clickBoton;
    [SerializeField] public AudioClip hit;
    [SerializeField] public AudioClip cambioDeLuzSemaforo;
    [SerializeField] public AudioClip winSound;

    private void Awake()
    {
        if (audioJuego == null)
        {
            audioJuego = GetComponent<AudioSource>();
        }

        if (audioJuego == null)
        {
            Debug.LogError($"No hay un AdioSource asignado en {name}");
        }
    }

    public void Reproducir(AudioClip sonido, float volumen)
    {
        if (audioJuego == null || sonido == null) return;

        audioJuego.PlayOneShot(sonido, volumen);
    }

    public void ReproducirClickBotonSound()
    {
        Reproducir(clickBoton, 0.9f);
    }

    public void ReproducirHitSound()
    {
        Reproducir(hit, 1f);
    }

    public void ReproducirCambioDeLuzSemaforoSound()
    {
        Reproducir(cambioDeLuzSemaforo, 1f);
    }

    public void ReproducirWinSound()
    {
        Reproducir(winSound, 1f);
    }
}