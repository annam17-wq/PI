using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

[RequireComponent(typeof(Image))]
public class LanternaBoneca : MonoBehaviour, IPointerClickHandler
{
    public CasaDeBonecas casa;
    public Lanterna tipo;

    [Tooltip("Nome do efeito na lista 'Efeitos' do AudioManager")]
    public string efeitoClique = "lanterna";

    void Awake()
    {
        GetComponent<Image>().raycastTarget = true;
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        if (AudioManager.Instance != null) AudioManager.Instance.TocarEfeito(efeitoClique);
        if (casa != null) casa.AlternarLanterna(tipo);
    }
}