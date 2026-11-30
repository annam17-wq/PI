using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// Coloque em UM objeto vazio da cena (ex: "AudioManager"), fora do Canvas.
// Musica de fundo + efeitos sonoros, tudo chamavel por UnityEvent (Ao Terminar, etc).
public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance { get; private set; }

    [System.Serializable]
    public class Som
    {
        public string nome;
        public AudioClip clip;
        [Range(0f, 1f)] public float volume = 1f;
    }

    [Header("Musica de fundo")]
    public AudioClip musicaDaCena;
    [Range(0f, 1f)] public float volumeMusica = 0.6f;
    public bool tocarAoIniciar = true;
    public float duracaoFade = 1f;

    [Header("Outras musicas (para trocar durante a cena)")]
    public List<Som> musicas = new List<Som>();

    [Header("Efeitos sonoros")]
    [Range(0f, 1f)] public float volumeEfeitos = 1f;
    public List<Som> efeitos = new List<Som>();

    AudioSource fonteMusica;
    AudioSource fonteEfeitos;
    float fator = 1f;          // 1 = volume normal, 0 = mudo
    Coroutine fadeAtual;

    void Awake()
    {
        Instance = this;

        fonteMusica = gameObject.AddComponent<AudioSource>();
        fonteMusica.loop = true;
        fonteMusica.playOnAwake = false;

        fonteEfeitos = gameObject.AddComponent<AudioSource>();
        fonteEfeitos.loop = false;
        fonteEfeitos.playOnAwake = false;
    }

    void Start()
    {
        if (tocarAoIniciar && musicaDaCena != null)
        {
            fonteMusica.clip = musicaDaCena;
            fator = 0f;
            AplicarVolume();
            fonteMusica.Play();
            Fade(1f, duracaoFade, false);
        }
    }

    void Update()
    {
        AplicarVolume(); // permite mexer no volume no Inspector durante o Play
    }

    void AplicarVolume()
    {
        fonteMusica.volume = volumeMusica * fator;
    }

    // ---------- EFEITOS ----------

    // Use no UnityEvent: AudioManager > TocarEfeito (string) e escreva o nome do efeito.
    public void TocarEfeito(string nome)
    {
        Som s = efeitos.Find(x => x.nome == nome);
        if (s == null || s.clip == null)
        {
            Debug.LogWarning("[AudioManager] Efeito nao encontrado: " + nome);
            return;
        }
        fonteEfeitos.PlayOneShot(s.clip, s.volume * volumeEfeitos);
    }

    // ---------- MUSICA ----------

    // Troca para outra musica da lista "Outras musicas" (com fade).
    public void TocarMusica(string nome)
    {
        Som s = musicas.Find(x => x.nome == nome);
        if (s == null || s.clip == null)
        {
            Debug.LogWarning("[AudioManager] Musica nao encontrada: " + nome);
            return;
        }
        if (fonteMusica.clip == s.clip && fonteMusica.isPlaying) return;
        StartCoroutine(TrocarMusica(s.clip));
    }

    // Musica some aos poucos e fica MUDA (continua rodando por baixo). Use RetomarMusica para voltar.
    public void SilenciarMusica()
    {
        Fade(0f, duracaoFade, false);
    }

    // Volta ao volume normal.
    public void RetomarMusica()
    {
        if (!fonteMusica.isPlaying && fonteMusica.clip != null) fonteMusica.Play();
        Fade(1f, duracaoFade, false);
    }

    // Some aos poucos e PARA de vez.
    public void PararMusica()
    {
        Fade(0f, duracaoFade, true);
    }

    // Silencia, espera X segundos e volta sozinha.
    public void SilenciarPorSegundos(float segundos)
    {
        StartCoroutine(SilenciarTemporario(segundos));
    }

    // ---------- INTERNO ----------

    void Fade(float alvo, float duracao, bool pararNoFim)
    {
        if (fadeAtual != null) StopCoroutine(fadeAtual);
        fadeAtual = StartCoroutine(FadeRotina(alvo, duracao, pararNoFim));
    }

    IEnumerator FadeRotina(float alvo, float duracao, bool pararNoFim)
    {
        float inicio = fator;
        float t = 0f;
        while (t < duracao)
        {
            t += Time.unscaledDeltaTime;
            fator = Mathf.Lerp(inicio, alvo, t / duracao);
            yield return null;
        }
        fator = alvo;
        if (pararNoFim) fonteMusica.Stop();
        fadeAtual = null;
    }

    IEnumerator TrocarMusica(AudioClip novo)
    {
        Fade(0f, duracaoFade, false);
        yield return new WaitForSecondsRealtime(duracaoFade);
        fonteMusica.clip = novo;
        fonteMusica.Play();
        Fade(1f, duracaoFade, false);
    }

    IEnumerator SilenciarTemporario(float segundos)
    {
        Fade(0f, duracaoFade, false);
        yield return new WaitForSecondsRealtime(duracaoFade + segundos);
        Fade(1f, duracaoFade, false);
    }
}