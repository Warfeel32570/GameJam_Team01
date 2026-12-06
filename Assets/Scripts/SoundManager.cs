using System;
using UnityEngine;
using UnityEngine.SceneManagement;

public class SoundManager : MonoBehaviour
{
    [Serializable]
    public class SceneMusic
    {
        [Tooltip("Scene name exactly as in the build list")]
        [SerializeField] private string _sceneName;
        [Tooltip("Music that loops in this scene")]
        [SerializeField] private AudioClip _music;
        [SerializeField] private AudioClip _ambience;
        [SerializeField] private AudioClip _step;

        public string SceneName => _sceneName;
        public AudioClip Music => _music;
        public AudioClip Ambience => _ambience;
        public AudioClip Step => _step;
    }

    [Header("Speakers")]
    [Tooltip("Plays looping music")]
    [SerializeField] private AudioSource _music;
    [Tooltip("Plays short sounds")]
    [SerializeField] private AudioSource _effects;
    [Tooltip("Plays the talking sound while dialogue text types")]
    [SerializeField] private AudioSource _voice;
    [SerializeField] private AudioSource _ambience;

    [Header("Music")]
    [Tooltip("Which music plays in which scene")]
    [SerializeField] private SceneMusic[] _sceneMusic;

    [Header("Sounds")]
    [Tooltip("step of the hero")]
    [SerializeField] private AudioClip _step;
    [Tooltip("snack goes into the bag")]
    [SerializeField] private AudioClip _pickup;
    [Tooltip("hero eats a snack")]
    [SerializeField] private AudioClip _eat;
    [Tooltip("bag has no free slot")]
    [SerializeField] private AudioClip _bagFull;
    [Tooltip("talking sound, the same for every character, loops while text types")]
    [SerializeField] private AudioClip _textBlip;
    [Tooltip("menu button is clicked")]
    [SerializeField] private AudioClip _button;
    [SerializeField] private AudioClip _hover;
    [SerializeField] private AudioClip _hungry;
    [SerializeField] private AudioClip _bagOpen;
    [SerializeField] private AudioClip _bagClose;
    [SerializeField] private AudioClip _gift;
    [SerializeField] private AudioClip _choice;
    [SerializeField] private AudioClip _yawn;

    private static SoundManager _instance;

    private AudioClip _sceneStep;

    private void Awake()
    {
        if (_instance != null)
        {
            Destroy(gameObject);
            return;
        }

        _instance = this;
        DontDestroyOnLoad(gameObject);
        SceneManager.sceneLoaded += PlayMusicForScene;
    }

    private void OnDestroy()
    {
        if (_instance != this) return;

        SceneManager.sceneLoaded -= PlayMusicForScene;
        _instance = null;
    }

    // temporary: M turns the test music off and on again, to remove
    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.M)) _music.mute = !_music.mute;
    }

    private void PlayMusicForScene(Scene scene, LoadSceneMode mode)
    {
        foreach (var entry in _sceneMusic)
        {
            if (entry.SceneName != scene.name) continue;

            _sceneStep = entry.Step;
            PlayAmbience(entry.Ambience);

            if (_music.clip == entry.Music) return;

            _music.clip = entry.Music;
            _music.Play();
            return;
        }
    }

    private void PlayAmbience(AudioClip clip)
    {
        if (_ambience == null) return;

        if (clip == null)
        {
            _ambience.Stop();
            _ambience.clip = null;
            return;
        }

        if (_ambience.clip == clip && _ambience.isPlaying) return;

        _ambience.clip = clip;
        _ambience.Play();
    }

    private static void Play(AudioClip clip)
    {
        if (_instance == null) return;
        if (clip == null) return;

        _instance._effects.PlayOneShot(clip);
    }

    public static void PlayStep()
    {
        if (_instance == null) return;

        if (_instance._sceneStep != null)
            Play(_instance._sceneStep);
        else
            Play(_instance._step);
    }

    public static void PlayPickup()
    {
        if (_instance == null) return;
        _instance._effects.PlayOneShot(_instance._pickup);
    }

    public static void PlayEat()
    {
        if (_instance == null) return;
        _instance._effects.PlayOneShot(_instance._eat);
    }

    public static void PlayBagFull()
    {
        if (_instance == null) return;
        _instance._effects.PlayOneShot(_instance._bagFull);
    }

    public static void SetTalking(bool isTalking)
    {
        if (_instance == null) return;
        if (_instance._voice.isPlaying == isTalking) return;

        if (!isTalking)
        {
            _instance._voice.Stop();
            return;
        }

        _instance._voice.clip = _instance._textBlip;
        _instance._voice.time = UnityEngine.Random.Range(0f, _instance._textBlip.length - 1f);
        _instance._voice.Play();
    }

    public static void PlayButton()
    {
        if (_instance == null) return;
        _instance._effects.PlayOneShot(_instance._button);
    }

    public static void PlayHover()
    {
        if (_instance == null) return;
        Play(_instance._hover);
    }

    public static void PlayHungry()
    {
        if (_instance == null) return;
        Play(_instance._hungry);
    }

    public static void PlayBagOpen()
    {
        if (_instance == null) return;
        Play(_instance._bagOpen);
    }

    public static void PlayBagClose()
    {
        if (_instance == null) return;
        Play(_instance._bagClose);
    }

    public static void PlayGift()
    {
        if (_instance == null) return;
        Play(_instance._gift);
    }

    public static void PlayChoice()
    {
        if (_instance == null) return;
        Play(_instance._choice);
    }

    public static void PlayYawn()
    {
        if (_instance == null) return;
        Play(_instance._yawn);
    }

    public static void PlaySound(AudioClip clip)
    {
        Play(clip);
    }
}
