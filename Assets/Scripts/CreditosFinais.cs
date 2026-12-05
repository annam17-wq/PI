using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.SceneManagement;

// Coloque no objeto "Creditos" (filho do Canvas, DEPOIS do NarracaoFinal na lista).
//   Creditos   -> CanvasGroup + Image preta + ESTE script
//     Texto    -> TextMeshPro (filho de Creditos), texto branco
public class CreditosFinais : MonoBehaviour
{
    [Header("UI")]
    public CanvasGroup telaCreditos;
    public TMP_Text texto;

    [Header("Texto dos creditos")]
    [TextArea(10, 30)]
    public string creditos =
        "<size=120%><b>CRIADORES</b></size>\n\n" +
        "Nome 1\n" +
        "Nome 2\n\n\n" +
        "<size=120%><b>OBRIGADO POR JOGAR!</b></size>";

    [Header("Rolagem")]
    [Tooltip("Pixels por segundo (menor = mais lento)")]
    public float velocidade = 60f;
    public float multiplicadorAcelerar = 4f;
    [Tooltip("Marcado: desce (cima -> baixo). Desmarcado: sobe")]
    public bool descer = true;
    [Tooltip("Folga extra fora da tela no comeco e no fim")]
    public float margemExtra = 100f;

    [Header("Tempos")]
    public float duracaoFade = 1.5f;
    public float pausaAntesDeRolar = 0.8f;
    public float pausaNoFinal = 1f;

    [Header("Quando terminar")]
    public string cenaAoTerminar = "TelaInicial";
    public UnityEvent aoTerminar;

    bool rodando;

    void Awake()
    {
        if (telaCreditos == null) telaCreditos = GetComponent<CanvasGroup>();
        if (texto == null) texto = GetComponentInChildren<TMP_Text>(true);

        // Garante que o Creditos cobre a tela inteira, com escala 1
        RectTransform self = (RectTransform)transform;
        self.anchorMin = Vector2.zero;
        self.anchorMax = Vector2.one;
        self.offsetMin = Vector2.zero;
        self.offsetMax = Vector2.zero;
        self.localScale = Vector3.one;

        if (telaCreditos != null)
        {
            telaCreditos.alpha = 0f;
            telaCreditos.blocksRaycasts = false;
            telaCreditos.interactable = false;
        }
        if (texto != null) texto.text = "";
    }

    // Ligar em "Ao Terminar" do NarracaoFinal
    public void Iniciar()
    {
        if (rodando) return;
        if (telaCreditos == null || texto == null)
        {
            Debug.Log("[CreditosFinais] Ignorado: faltam CanvasGroup ou Texto");
            return;
        }
        StartCoroutine(Rotina());
    }

    IEnumerator Rotina()
    {
        rodando = true;

        telaCreditos.blocksRaycasts = true;
        telaCreditos.interactable = true;

        // Mede a altura da TELA pelo Canvas principal
        Canvas canvas = GetComponentInParent<Canvas>();
        if (canvas != null) canvas = canvas.rootCanvas;
        Canvas.ForceUpdateCanvases();
        float alturaTela = canvas != null
            ? ((RectTransform)canvas.transform).rect.height
            : Screen.height;

        // Prepara o texto
        RectTransform rt = texto.rectTransform;
        float largura = rt.rect.width;
        if (largura < 10f) largura = 1000f;

        texto.alignment = TextAlignmentOptions.Center;
        texto.text = creditos;

        rt.anchorMin = new Vector2(0.5f, 0.5f);
        rt.anchorMax = new Vector2(0.5f, 0.5f);
        rt.pivot = new Vector2(0.5f, 0.5f);

        float alturaTexto = texto.GetPreferredValues(creditos, largura, 0f).y;
        rt.sizeDelta = new Vector2(largura, alturaTexto);

        // Posicao inicial: texto TODO fora da tela (em cima, se descer)
        float limite = alturaTela * 0.5f + alturaTexto * 0.5f + margemExtra;
        float yInicio = descer ?  limite : -limite;
        float yFim    = descer ? -limite :  limite;

        rt.anchoredPosition = new Vector2(0f, yInicio);

        // Fade in da tela preta (o texto ainda esta fora da tela)
        float t = 0f;
        while (t < duracaoFade)
        {
            t += Time.unscaledDeltaTime;
            telaCreditos.alpha = Mathf.Lerp(0f, 1f, t / duracaoFade);
            yield return null;
        }
        telaCreditos.alpha = 1f;

        yield return new WaitForSecondsRealtime(pausaAntesDeRolar);

        // Rolagem: o texto entra pelo topo e desce ate sair por baixo
        float dir = descer ? -1f : 1f;
        while (descer ? rt.anchoredPosition.y > yFim : rt.anchoredPosition.y < yFim)
        {
            float mult = (Input.GetKey(KeyCode.Space) || Input.GetMouseButton(0)) ? multiplicadorAcelerar : 1f;
            Vector2 p = rt.anchoredPosition;
            p.y += dir * velocidade * mult * Time.unscaledDeltaTime;
            rt.anchoredPosition = p;
            yield return null;
        }

        yield return new WaitForSecondsRealtime(pausaNoFinal);

        rodando = false;
        if (aoTerminar != null) aoTerminar.Invoke();

        if (!string.IsNullOrEmpty(cenaAoTerminar))
            SceneManager.LoadScene(cenaAoTerminar);
    }
}