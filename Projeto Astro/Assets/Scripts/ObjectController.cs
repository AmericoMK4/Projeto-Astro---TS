using UnityEngine;

public class ObjectController : MonoBehaviour
{
    [SerializeField] private GameObject avisoInteragir;
    [SerializeField] private Light[] luzes;
    [SerializeField] private AudioSource fonteMusica;
    [SerializeField] private AudioClip[] musicas;
    [SerializeField] private Color[] cores = {  Color.magenta,  Color.cyan,   new Color(0.45f, 0.20f, 1f) };

    private Material skyboxOriginal;
    private Material skyboxDaCena;
    private int proximaCor;

    private void Awake()
    {
        if (avisoInteragir != null)
            avisoInteragir.SetActive(false);

        skyboxOriginal = RenderSettings.skybox;

        if (skyboxOriginal != null && skyboxOriginal.HasProperty("_Tint"))
        {
            skyboxDaCena = new Material(skyboxOriginal);
            RenderSettings.skybox = skyboxDaCena;
        }
    }

    public void OnPointerEnter()
    {
        if (avisoInteragir != null)
            avisoInteragir.SetActive(true);
    }

    public void OnPointerExit()
    {
        if (avisoInteragir != null)
            avisoInteragir.SetActive(false);
    }

    public void OnPointerClick()
    {
        TrocarMusica();
        if (cores == null || cores.Length == 0)
            return;

        Color cor = cores[proximaCor];
        proximaCor = (proximaCor + 1) % cores.Length;

        foreach (Light luz in luzes)
        {
            if (luz != null)
                luz.color = cor;
        }

        if (skyboxDaCena != null)
        {
            // Aplica uma tonalidade suave para preservar os detalhes do v�deo.
            Color tonalidade = Color.Lerp(Color.gray, cor, 0.45f);
            skyboxDaCena.SetColor("_Tint", tonalidade);
        }
    }
private void TrocarMusica()
{
    if (fonteMusica == null || musicas == null || musicas.Length == 0)
        return;

    int atual = System.Array.IndexOf(musicas, fonteMusica.clip);

    for (int passo = 1; passo <= musicas.Length; passo++)
    {
        AudioClip faixa = musicas[(atual + passo) % musicas.Length];

        if (faixa == null || faixa == fonteMusica.clip)
            continue;

        fonteMusica.clip = faixa;
        fonteMusica.Play();
        return;
    }
}
    private void OnDisable()
    {
        if (avisoInteragir != null)
            avisoInteragir.SetActive(false);
    }

    private void OnDestroy()
    {
        if (skyboxDaCena == null)
            return;

        if (RenderSettings.skybox == skyboxDaCena)
            RenderSettings.skybox = skyboxOriginal;

        Destroy(skyboxDaCena);
    }
}