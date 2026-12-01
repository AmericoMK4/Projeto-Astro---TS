using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(AudioSource))]
public class LuzesFinal : MonoBehaviour
{
    [SerializeField] private Light[] luzes;
    [SerializeField, Min(0f)] private float sensibilidade = 5f;
    [SerializeField, Range(1f, 2f)] private float forcaDoPulso = 1.5f;

    private AudioSource musica;
    private readonly float[] espectro = new float[1024];
    private readonly List<Light> refletores = new List<Light>();
    private readonly List<int> acesas = new List<int>();
    private readonly List<int> apagadas = new List<int>();
    private float[] intensidadeOriginal;
    private bool[] estadoOriginal;
    private bool prontaParaBatida;
    private float proximaBatida;
    private int luzDoPulso;
    private float fimDoPulso;
    private float mediaDoGrave;
    private bool ultimoFoiPulso;
    private bool tocandoAntes;

    private void OnEnable()
    {
        musica = GetComponent<AudioSource>();
        refletores.Clear();

        if (luzes != null)
        {
            foreach (Light luz in luzes)
            {
                if (luz != null && !refletores.Contains(luz))
                    refletores.Add(luz);
            }
        }

        intensidadeOriginal = new float[refletores.Count];
        estadoOriginal = new bool[refletores.Count];

        for (int i = 0; i < refletores.Count; i++)
        {
            intensidadeOriginal[i] = refletores[i].intensity;
            estadoOriginal[i] = refletores[i].enabled;
        }

        Reiniciar();
    }

    private void Reiniciar()
    {
        foreach (Light luz in refletores)
        {
            if (luz != null)
                luz.enabled = false;
        }

        prontaParaBatida = true;
        proximaBatida = 0f;
        luzDoPulso = -1;
        mediaDoGrave = 0f;
        ultimoFoiPulso = false;
        tocandoAntes = false;
    }

    private void Update()
    {
        if (!musica.isPlaying)
        {
            Reiniciar();
            return;
        }

        musica.GetSpectrumData(espectro, 0, FFTWindow.BlackmanHarris);

        float grave = 0f;
        for (int i = 2; i <= 6; i++)
            grave = Mathf.Max(grave, espectro[i]);

        float nivel = grave * sensibilidade;
        float agora = Time.unscaledTime;

        // O grave precisa baixar antes de contar a próxima batida.
        if (!tocandoAntes)
        {
            SortearAcao(agora);
            tocandoAntes = true;
        }

        // Compara o grave atual com o grave do último trecho da música.
        float limiarBatida = Mathf.Max(0.12f, mediaDoGrave * 1.30f);
        float limiarRearme = Mathf.Max(0.08f, mediaDoGrave * 1.05f);

        if (nivel <= limiarRearme)
            prontaParaBatida = true;

        if (prontaParaBatida && nivel >= limiarBatida && agora >= proximaBatida)
        {
            SortearAcao(agora);
            prontaParaBatida = false;
            proximaBatida = agora + 0.35f;
        }

        float peso = 1f - Mathf.Exp(-Time.unscaledDeltaTime / 0.4f);
        mediaDoGrave = Mathf.Lerp(mediaDoGrave, nivel, peso);

        for (int i = 0; i < refletores.Count; i++)
        {
            Light luz = refletores[i];
            if (luz == null || !luz.enabled)
                continue;

            float brilho = Mathf.Lerp(0.65f, 1f, Mathf.Clamp01(nivel));

            if (i == luzDoPulso)
            {
                float pulso = Mathf.Clamp01((fimDoPulso - agora) / 0.2f);
                brilho = Mathf.Lerp(brilho, forcaDoPulso, pulso);
            }

            luz.intensity = intensidadeOriginal[i] * brilho;
        }
    }

    private void SortearAcao(float agora)
    {
        acesas.Clear();
        apagadas.Clear();

        for (int i = 0; i < refletores.Count; i++)
        {
            if (refletores[i] == null)
                continue;

            if (refletores[i].enabled)
                acesas.Add(i);
            else
                apagadas.Add(i);
        }

        bool podeAcender = acesas.Count < 2 && apagadas.Count > 0;

        if (acesas.Count == 0 && !podeAcender)
            return;

        int acao;

        // 0 = apagar, 1 = pulso forte, 2 = acender.
        if (acesas.Count == 0)
        {
            acao = 2;
        }
        else if (acesas.Count == 1 && !podeAcender)
        {
            acao = 1;
        }
        else if (ultimoFoiPulso)
        {
            // Depois de um pulso, a próxima batida muda quais luzes estão acesas.
            acao = podeAcender ? 2 : 0;
        }
        else if (acesas.Count == 1)
        {
            // Com uma acesa, pode pulsar ou acender a segunda.
            acao = Random.Range(1, 3);
        }
        else
        {
            // Com duas acesas, pode apagar uma ou pulsar.
            acao = Random.Range(0, 2);
        }

        ultimoFoiPulso = acao == 1;

        if (acao == 2)
        {
            int indice = apagadas[Random.Range(0, apagadas.Count)];
            refletores[indice].enabled = true;
            return;
        }

        int escolhida = acesas[Random.Range(0, acesas.Count)];

        if (acao == 0)
        {
            refletores[escolhida].enabled = false;
        }
        else
        {
            luzDoPulso = escolhida;
            fimDoPulso = agora + 0.2f;
        }
    }

    private void OnDisable()
    {
        for (int i = 0; i < refletores.Count; i++)
        {
            if (refletores[i] == null)
                continue;

            refletores[i].intensity = intensidadeOriginal[i];
            refletores[i].enabled = estadoOriginal[i];
        }
    }
}