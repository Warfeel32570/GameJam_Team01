using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class CutsceneTrigger : MonoBehaviour
{
    [Header("Cutscene")]
    [Tooltip("The cutscene that plays")]
    [SerializeField] private CutscenePlayer _cutscene;
    [Tooltip("Plays instead when the hero is naked, can stay empty")]
    [SerializeField] private CutscenePlayer _nakedCutscene;

    [Header("Start")]
    [Tooltip("Plays when the scene starts")]
    [SerializeField] private bool _playOnStart;
    [Tooltip("Plays when the hero walks into the trigger area")]
    [SerializeField] private bool _playOnEnter;
    [Tooltip("Plays when the hero presses E here, after the talk or the sit")]
    [SerializeField] private bool _playOnUse;
    [Tooltip("Plays only when the hero came through the mirror")]
    [SerializeField] private bool _onlyFromMirror;

    [Header("After")]
    [Tooltip("The hero took the shower, so the hero is naked from now on")]
    [SerializeField] private bool _tookShower;
    [Tooltip("The scene to load when the cutscene ends, can stay empty")]
    [SerializeField] private string _nextScene;

    private Interactable _interactable;
    private DialogueBox _dialogueBox;
    private bool _played;

    private void Awake()
    {
        _interactable = GetComponent<Interactable>();
        _dialogueBox = FindFirstObjectByType<DialogueBox>();
    }

    private void OnEnable()
    {
        if (_playOnUse) _interactable.OnInteracted += Play;
    }

    private void OnDisable()
    {
        if (_playOnUse) _interactable.OnInteracted -= Play;
    }

    private void Start()
    {
        if (_playOnStart) Play();
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (_playOnEnter && other.CompareTag("Player")) Play();
    }

    private void Play()
    {
        var game = GameManager.instance;
        if (_played) return;
        if (_onlyFromMirror && (game == null || !game.cameThroughMirror)) return;

        _played = true;
        StartCoroutine(PlayAndFinish());
    }

    private IEnumerator PlayAndFinish()
    {
        var game = GameManager.instance;
        var cutscene = _cutscene;
        if (game != null && game.isNaked && _nakedCutscene != null) cutscene = _nakedCutscene;

        yield return null;
        while (_dialogueBox.IsActive) yield return null;
        yield return null;

        if (cutscene != null)
        {
            cutscene.Play();
            yield return null;
            while (cutscene.IsPlaying) yield return null;
        }

        if (game != null)
        {
            if (_tookShower)
            {
                game.tookShower = true;
                game.isNaked = true;
            }
            if (_onlyFromMirror) game.cameThroughMirror = false;
        }

        if (_nextScene == "") yield break;
        if (game != null) game.SaveGame(_nextScene);
        SceneManager.LoadScene(_nextScene);
    }
}
