using UnityEngine;

[RequireComponent(typeof(AudioSource))]
public class LuzesNoRitmo : MonoBehaviour
{
    [SerializeField] private Light[] luzes;
    [SerializeField, Min(0f)] private float sensibilidade = 25f;

    private AudioSource musica;
    private float[] intensidadesOriginais;
    private readonly float[] espectro = new float[1024];
    private float pulso;

    private void OnEnable()
    {
        musica = GetComponent<AudioSource>();
        intensidadesOriginais = new float[luzes.Length];
        pulso = 0f;

        for (int i = 0; i < luzes.Length; i++)
        {
            if (luzes[i] != null)
                intensidadesOriginais[i] = luzes[i].intensity;
        }
    }

    private void Update()
    {
        float grave = 0f;

        if (musica.isPlaying)
        {
            musica.GetSpectrumData(espectro, 0, FFTWindow.BlackmanHarris);

            // Pega o pico das frequências graves, onde costuma bater o bumbo.
            for (int i = 2; i <= 6; i++)
                grave = Mathf.Max(grave, espectro[i]);
        }

        float alvo = Mathf.Clamp01(grave * sensibilidade);
        float velocidade = alvo > pulso ? 12f : 4f;
        pulso = Mathf.MoveTowards(pulso, alvo, velocidade * Time.deltaTime);

        // Cada luz varia entre 30% e 100% da intensidade que você configurou.
        float brilho = Mathf.Lerp(0.3f, 1f, pulso);

        for (int i = 0; i < luzes.Length; i++)
        {
            if (luzes[i] != null)
                luzes[i].intensity = intensidadesOriginais[i] * brilho;
        }
    }

    private void OnDisable()
    {
        for (int i = 0; i < luzes.Length; i++)
        {
            if (luzes[i] != null)
                luzes[i].intensity = intensidadesOriginais[i];
        }
    }
}