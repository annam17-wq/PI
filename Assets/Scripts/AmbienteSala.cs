using UnityEngine;

// Coloque na RAIZ da sala do aquario (o objeto que fica ativo so quando voce esta nela).
// Entrou na sala (objeto ativa / cena carrega) -> o som de ambiente entra com fade e fica em loop.
// Saiu da sala (objeto desativa / cena troca) -> o som some com fade e para.
public class AmbienteSala : MonoBehaviour
{
    [Tooltip("Nome do som na lista 'Sons de ambiente' do AudioManager")]
    public string nomeAmbiente = "bolhas";

    void OnEnable()
    {
        if (AudioManager.Instance != null) AudioManager.Instance.TocarAmbiente(nomeAmbiente);
    }

    void OnDisable()
    {
        if (AudioManager.Instance != null) AudioManager.Instance.PararAmbiente();
    }
}