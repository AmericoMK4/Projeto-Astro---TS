using UnityEngine;

public class ObjectController : MonoBehaviour
{
    [SerializeField] private GameObject avisoInteragir;
    [SerializeField] private Light[] luzes;

    [SerializeField]
    private Color[] cores =
    {
        Color.magenta,
        Color.cyan,
        new Color(0.45f, 0.20f, 1f)
    };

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
            // Aplica uma tonalidade suave para preservar os detalhes do vídeo.
            Color tonalidade = Color.Lerp(Color.gray, cor, 0.45f);
            skyboxDaCena.SetColor("_Tint", tonalidade);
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