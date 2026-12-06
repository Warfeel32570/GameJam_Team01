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

        public string SceneName => _sceneName;
        public AudioClip Music => _music;
    }

    [Header("Speakers")]
    [Tooltip("Plays looping music")]
    [SerializeField] private AudioSource _music;
    [Tooltip("Plays short sounds")]
    [SerializeField] private AudioSource _effects;
    [Tooltip("Plays the talking sound while dialogue text types")]
    [SerializeField] private AudioSource _voice;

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

    private static SoundManager _instance;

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
            if (_music.clip == entry.Music) return;

            _music.clip = entry.Music;
            _music.Play();
            return;
        }
    }

    public static void PlayStep()
    {
        if (_instance == null) return;
        _instance._effects.PlayOneShot(_instance._step);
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
}
