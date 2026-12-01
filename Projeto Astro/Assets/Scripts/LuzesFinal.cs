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
        if (nivel < 0.2f)
            prontaParaBatida = true;

        if (prontaParaBatida && nivel >= 0.5f && agora >= proximaBatida)
        {
            SortearAcao(agora);
            prontaParaBatida = false;
            proximaBatida = agora + 0.35f;
        }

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

        // 0 = apagar, 1 = pulso forte, 2 = acender.
        int acao = acesas.Count == 0 ? 2 : Random.Range(0, podeAcender ? 3 : 2);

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