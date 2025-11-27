using UnityEngine;

public class NeonColorChanger : MonoBehaviour
{
    [Header("Material e Propriedades")]
    public Renderer targetRenderer;
    public string colorProperty = "_EmissionColor";
    // Pode usar "_BaseColor" ou "_Color" se preferir

    [Header("Configuração de Cores")]
    public Color[] neonColors;
    public float changeSpeed = 2f;  // Velocidade da transição

    private Material mat;
    private int currentIndex = 0;
    private int nextIndex = 1;
    private float t = 0f;

    void Start()
    {
        if (targetRenderer == null)
            targetRenderer = GetComponent<Renderer>();

        mat = targetRenderer.material;

        // Caso o array esteja vazio, cria cores padrão neon
        if (neonColors == null || neonColors.Length < 2)
        {
            neonColors = new Color[] {
                Color.cyan * 5f,
                Color.magenta * 5f,
                Color.yellow * 5f
            };
        }

        // Ativa o emissive no material (URP/HDRP/Standard)
        mat.EnableKeyword("_EMISSION");
    }

    void Update()
    {
        t += Time.deltaTime * changeSpeed;

        // Transição suave entre cores
        Color newColor = Color.Lerp(neonColors[currentIndex], neonColors[nextIndex], t);
        mat.SetColor(colorProperty, newColor);

        // Quando chega ao final, troca para a próxima cor
        if (t >= 1f)
        {
            t = 0f;
            currentIndex = nextIndex;
            nextIndex = (nextIndex + 1) % neonColors.Length;
        }
    }
}