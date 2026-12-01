using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

// Coloque no MESMO objeto do AudioManager (ou em qualquer objeto da cena).
// Toca um efeito sonoro sempre que QUALQUER botao (UI Button) da cena for clicado,
// inclusive os que comecam desativados (ex.: menu de pause).
// O efeito precisa estar na lista "Efeitos" do AudioManager, com o mesmo nome abaixo.
public class SomDosBotoes : MonoBehaviour
{
    [Tooltip("Nome do efeito na lista 'Efeitos' do AudioManager")]
    public string nomeDoEfeito = "clique";

    [Tooltip("Botoes que NAO devem tocar o som (ex.: objetos clicaveis do cenario que usam Button)")]
    public Button[] ignorar;

    readonly HashSet<Button> registrados = new HashSet<Button>();

    void Start()
    {
        RegistrarTodos();
    }

    // Se voce criar botoes novos durante o jogo (Instantiate), chame este metodo de novo.
    public void RegistrarTodos()
    {
        Button[] botoes = FindObjectsByType<Button>(FindObjectsInactive.Include, FindObjectsSortMode.None);

        foreach (Button b in botoes)
        {
            if (b == null || registrados.Contains(b)) continue;
            if (ignorar != null && System.Array.IndexOf(ignorar, b) >= 0) continue;

            registrados.Add(b);
            b.onClick.AddListener(TocarSom);
        }
    }

    void TocarSom()
    {
        if (AudioManager.Instance != null)
            AudioManager.Instance.TocarEfeito(nomeDoEfeito);
    }
}