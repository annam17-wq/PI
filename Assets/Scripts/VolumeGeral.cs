using UnityEngine;
using UnityEngine.UI;

// Coloque no objeto do SLIDER de volume (o que tem o componente Slider).
// Controla o volume de TODO o jogo (musica, efeitos, fala e ambiente)
// e guarda o valor para as proximas vezes que o jogo abrir.
[RequireComponent(typeof(Slider))]
public class VolumeGeral : MonoBehaviour
{
    const string Chave = "volumeGeral";

    Slider slider;

    // Roda sozinho quando o jogo abre, mesmo com o menu de configuracoes fechado.
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    static void AplicarVolumeSalvo()
    {
        AudioListener.volume = PlayerPrefs.GetFloat(Chave, 1f);
    }

    void Awake()
    {
        slider = GetComponent<Slider>();
        slider.minValue = 0f;
        slider.maxValue = 1f;
    }

    void OnEnable()
    {
        slider.SetValueWithoutNotify(PlayerPrefs.GetFloat(Chave, 1f));
        slider.onValueChanged.AddListener(Mudar);
    }

    void OnDisable()
    {
        slider.onValueChanged.RemoveListener(Mudar);
        PlayerPrefs.Save();
    }

    void Mudar(float valor)
    {
        AudioListener.volume = valor;
        PlayerPrefs.SetFloat(Chave, valor);
    }
}