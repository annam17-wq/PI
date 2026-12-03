using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// Coloque em UM objeto vazio da cena (ex: "AudioManager"), fora do Canvas.
// Musica do menu + musica da historia (tela preta e dialogos) + efeitos sonoros.
// As musicas sempre tocam em LOOP e a troca e um CROSSFADE:
// a antiga diminui ate silenciar enquanto a nova aumenta ate o volume normal.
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

    class Canal
    {
        public AudioSource fonte;
        public float fator; // 1 = volume normal, 0 = mudo
    }

    [Header("Musicas principais")]
    public AudioClip musicaMenu;       // toca na tela inicial (botoes Jogar etc.)
    public AudioClip musicaHistoria;   // toca na tela preta + dialogos
    [Range(0f, 1f)] public float volumeMusica = 0.6f;
    public bool tocarMenuAoIniciar = true;

    [Tooltip("Duracao da transicao entre musicas (segundos)")]
    public float duracaoFade = 2f;

    [Header("Outras musicas (opcional, chamadas por nome)")]
    public List<Som> musicas = new List<Som>();

    [Header("Efeitos sonoros")]
    [Range(0f, 1f)] public float volumeEfeitos = 1f;
    public List<Som> efeitos = new List<Som>();

    [Header("Sons de ambiente (loop, tocam POR CIMA da musica)")]
    [Range(0f, 1f)] public float volumeAmbiente = 0.5f;
    public float duracaoFadeAmbiente = 1f;
    public List<Som> ambientes = new List<Som>();

    // Duas fontes de musica: uma toca enquanto a outra entra no crossfade
    Canal[] canais = new Canal[2];
    Coroutine[] fades = new Coroutine[2];
    Coroutine transicaoAtual;
    int ativo = 0;

    AudioSource fonteEfeitos;
    AudioSource fonteFala; // fonte propria para a voz dos personagens (pitch variavel)

    AudioSource fonteAmbiente;   // som de ambiente em loop (ex: bolhas do aquario)
    float fatorAmbiente = 0f;
    float volumeSomAmbiente = 1f; // volume do item escolhido na lista
    Coroutine fadeAmbiente;

    void Awake()
    {
        Instance = this;

        for (int i = 0; i < 2; i++)
        {
            canais[i] = new Canal();
            canais[i].fonte = gameObject.AddComponent<AudioSource>();
            canais[i].fonte.loop = true;          // SEMPRE em loop
            canais[i].fonte.playOnAwake = false;
            canais[i].fator = 0f;
        }

        fonteEfeitos = gameObject.AddComponent<AudioSource>();
        fonteEfeitos.loop = false;
        fonteEfeitos.playOnAwake = false;

        fonteFala = gameObject.AddComponent<AudioSource>();
        fonteFala.loop = false;
        fonteFala.playOnAwake = false;

        fonteAmbiente = gameObject.AddComponent<AudioSource>();
        fonteAmbiente.loop = true;
        fonteAmbiente.playOnAwake = false;
    }

    void Start()
    {
        if (tocarMenuAoIniciar && musicaMenu != null)
        {
            Canal c = canais[ativo];
            c.fonte.clip = musicaMenu;
            c.fonte.loop = true;
            c.fator = 0f;
            AplicarVolume();
            c.fonte.Play();
            Fade(ativo, 1f, duracaoFade, false);
        }
    }

    void Update()
    {
        AplicarVolume(); // permite mexer no volume no Inspector durante o Play
    }

    void AplicarVolume()
    {
        for (int i = 0; i < 2; i++)
            canais[i].fonte.volume = volumeMusica * canais[i].fator;

        fonteAmbiente.volume = volumeAmbiente * volumeSomAmbiente * fatorAmbiente;
    }

    // ---------- EFEITOS ----------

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

    // Som de fala: igual ao efeito, mas com variacao de pitch para nao ficar repetitivo.
    // variacaoPitch = 0.1 -> pitch sorteado entre 0.9 e 1.1
    public void TocarEfeitoFala(string nome, float variacaoPitch = 0.1f)
    {
        Som s = efeitos.Find(x => x.nome == nome);
        if (s == null || s.clip == null)
        {
            Debug.LogWarning("[AudioManager] Efeito de fala nao encontrado: " + nome);
            return;
        }
        fonteFala.pitch = 1f + Random.Range(-variacaoPitch, variacaoPitch);
        fonteFala.PlayOneShot(s.clip, s.volume * volumeEfeitos);
    }

    // ---------- AMBIENTE ----------

    // Toca um som da lista "Sons de ambiente" em LOOP, entrando com fade.
    // Nao mexe na musica. Se ja estiver tocando esse mesmo som, nao reinicia.
    public void TocarAmbiente(string nome)
    {
        Som s = ambientes.Find(x => x.nome == nome);
        if (s == null || s.clip == null)
        {
            Debug.LogWarning("[AudioManager] Ambiente nao encontrado: " + nome);
            return;
        }

        volumeSomAmbiente = s.volume;

        if (fonteAmbiente.clip != s.clip || !fonteAmbiente.isPlaying)
        {
            fonteAmbiente.Stop();
            fonteAmbiente.clip = s.clip;
            fonteAmbiente.loop = true;
            fatorAmbiente = 0f;
            AplicarVolume();
            fonteAmbiente.Play();
        }

        FadeAmbientePara(1f, false);
    }

    // Some aos poucos e PARA o som de ambiente.
    public void PararAmbiente()
    {
        FadeAmbientePara(0f, true);
    }

    void FadeAmbientePara(float alvo, bool pararNoFim)
    {
        if (fadeAmbiente != null) StopCoroutine(fadeAmbiente);
        fadeAmbiente = StartCoroutine(FadeAmbienteRotina(alvo, pararNoFim));
    }

    IEnumerator FadeAmbienteRotina(float alvo, bool pararNoFim)
    {
        float inicio = fatorAmbiente;
        float t = 0f;
        float dur = Mathf.Max(0.01f, duracaoFadeAmbiente);

        while (t < dur)
        {
            t += Time.unscaledDeltaTime;
            fatorAmbiente = Mathf.Lerp(inicio, alvo, t / dur);
            yield return null;
        }

        fatorAmbiente = alvo;
        if (pararNoFim) fonteAmbiente.Stop();
        fadeAmbiente = null;
    }

    // ---------- MUSICA ----------

    // Sem parametro: ideal para UnityEvent (botao Jogar, NarracaoIntro, etc).
    public void TocarMusicaMenu()
    {
        TrocarPara(musicaMenu);
    }

    public void TocarMusicaHistoria()
    {
        TrocarPara(musicaHistoria);
    }

    // Troca por nome, usando a lista "Outras musicas".
    public void TocarMusica(string nome)
    {
        Som s = musicas.Find(x => x.nome == nome);
        if (s == null || s.clip == null)
        {
            Debug.LogWarning("[AudioManager] Musica nao encontrada: " + nome);
            return;
        }
        TrocarPara(s.clip);
    }

    // Musica some aos poucos e fica MUDA (continua rodando por baixo). Use RetomarMusica para voltar.
    public void SilenciarMusica()
    {
        Fade(ativo, 0f, duracaoFade, false);
    }

    public void RetomarMusica()
    {
        Canal c = canais[ativo];
        if (!c.fonte.isPlaying && c.fonte.clip != null) c.fonte.Play();
        Fade(ativo, 1f, duracaoFade, false);
    }

    // Some aos poucos e PARA de vez.
    public void PararMusica()
    {
        Fade(ativo, 0f, duracaoFade, true);
    }

    public void SilenciarPorSegundos(float segundos)
    {
        StartCoroutine(SilenciarTemporario(segundos));
    }

    // ---------- INTERNO ----------

    void TrocarPara(AudioClip novo)
    {
        if (novo == null)
        {
            Debug.LogWarning("[AudioManager] Musica nao atribuida no Inspector.");
            return;
        }

        // ja esta tocando essa musica: nao reinicia
        Canal atual = canais[ativo];
        if (atual.fonte.clip == novo && atual.fonte.isPlaying && atual.fator > 0f) return;

        if (transicaoAtual != null) StopCoroutine(transicaoAtual);
        transicaoAtual = StartCoroutine(Crossfade(novo));
    }

    // A musica antiga diminui ate silenciar ao MESMO tempo em que a nova aumenta ate o volume normal.
    IEnumerator Crossfade(AudioClip novo)
    {
        int idxVelho = ativo;
        int idxNovo = 1 - ativo;
        Canal velho = canais[idxVelho];
        Canal nv = canais[idxNovo];

        // para fades isolados que estejam rodando nos dois canais
        PararFades();

        // prepara a nova musica (sempre em loop) comecando muda
        nv.fonte.Stop();
        nv.fonte.clip = novo;
        nv.fonte.loop = true;
        nv.fator = 0f;
        AplicarVolume();
        nv.fonte.Play();

        ativo = idxNovo;

        float inicioVelho = velho.fator;
        float t = 0f;
        float dur = Mathf.Max(0.01f, duracaoFade);

        while (t < dur)
        {
            t += Time.unscaledDeltaTime;
            float k = Mathf.Clamp01(t / dur);
            velho.fator = Mathf.Lerp(inicioVelho, 0f, k);
            nv.fator = Mathf.Lerp(0f, 1f, k);
            yield return null;
        }

        velho.fator = 0f;
        nv.fator = 1f;
        velho.fonte.Stop();
        transicaoAtual = null;
    }

    void PararFades()
    {
        for (int i = 0; i < 2; i++)
        {
            if (fades[i] != null)
            {
                StopCoroutine(fades[i]);
                fades[i] = null;
            }
        }
    }

    void Fade(int idx, float alvo, float duracao, bool pararNoFim)
    {
        if (fades[idx] != null) StopCoroutine(fades[idx]);
        fades[idx] = StartCoroutine(FadeRotina(idx, alvo, duracao, pararNoFim));
    }

    IEnumerator FadeRotina(int idx, float alvo, float duracao, bool pararNoFim)
    {
        Canal c = canais[idx];
        float inicio = c.fator;
        float t = 0f;
        float dur = Mathf.Max(0.01f, duracao);

        while (t < dur)
        {
            t += Time.unscaledDeltaTime;
            c.fator = Mathf.Lerp(inicio, alvo, t / dur);
            yield return null;
        }

        c.fator = alvo;
        if (pararNoFim) c.fonte.Stop();
        fades[idx] = null;
    }

    IEnumerator SilenciarTemporario(float segundos)
    {
        Fade(ativo, 0f, duracaoFade, false);
        yield return new WaitForSecondsRealtime(duracaoFade + segundos);
        Fade(ativo, 1f, duracaoFade, false);
    }
}