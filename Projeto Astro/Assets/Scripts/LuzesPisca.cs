using UnityEngine;

[RequireComponent(typeof(AudioSource))]
public class LuzesPisca : MonoBehaviour
{
    [SerializeField] private Light[] luzes;
    [SerializeField, Min(0f)] private float sensibilidade = 25f;

    private AudioSource musica;
    private readonly float[] espectro = new float[1024];
    private bool[] estadosOriginais;
    private int luzAtual = -1;
    private bool prontaParaBatida;

    private void OnEnable()
    {
        musica = GetComponent<AudioSource>();
        estadosOriginais = new bool[luzes.Length];

        for (int i = 0; i < luzes.Length; i++)
        {
            if (luzes[i] == null) continue;

            estadosOriginais[i] = luzes[i].enabled;
            luzes[i].enabled = false;
        }

        luzAtual = -1;
        prontaParaBatida = true;
    }

    private void Update()
    {
        if (!musica.isPlaying)
        {
            ApagarLuzAtual();
            prontaParaBatida = true;
            return;
        }

        musica.GetSpectrumData(espectro, 0, FFTWindow.BlackmanHarris);

        float grave = 0f;
        for (int i = 2; i <= 6; i++)
            grave = Mathf.Max(grave, espectro[i]);

        float nivel = grave * sensibilidade;

        // O grave precisa baixar antes de contar outra batida.
        if (nivel < 0.2f)
            prontaParaBatida = true;

        if (prontaParaBatida && nivel >= 0.5f)
        {
            prontaParaBatida = false;
            TrocarLuz();
        }
    }

    private void TrocarLuz()
    {
        if (luzes.Length == 0) return;

        int proxima;
        if (luzAtual == -1 || luzes.Length == 1)
        {
            proxima = Random.Range(0, luzes.Length);
        }
        else
        {
            // Sorteia entre as outras luzes, pulando a que já está acesa.
            proxima = Random.Range(0, luzes.Length - 1);
            if (proxima >= luzAtual) proxima++;
        }

        if (luzes[proxima] == null) return;

        ApagarLuzAtual();
        luzes[proxima].enabled = true;
        luzAtual = proxima;
    }

    private void ApagarLuzAtual()
    {
        if (luzAtual >= 0 && luzes[luzAtual] != null)
            luzes[luzAtual].enabled = false;

        luzAtual = -1;
    }

    private void OnDisable()
    {
        for (int i = 0; i < estadosOriginais.Length && i < luzes.Length; i++)
        {
            if (luzes[i] != null)
                luzes[i].enabled = estadosOriginais[i];
        }
    }
}