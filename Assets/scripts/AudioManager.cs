using UnityEngine;
using System;
using Random = UnityEngine.Random;
using UnityEngine.Audio;

// Not currently scalable: Will load all sounds in memory at start?

public enum SoundType
{
    Buzzer,
    Correct,
    Incorrect,
    IncorrectBassBoosted,
    MusEditor,
    MusJeopardyTheme,
    MusMainMenu,
    MusQuizGame,
    QuestionReveal,
    QuizIntro,
    WinClapping,
}
// When you add any sound file, add it in the enum above & in the prefab

[Serializable]
public struct SoundVariants
{
    public AudioClip[] Variants { get => variants; }
    [HideInInspector] public string name;
    [SerializeField] private AudioClip[] variants;
}

[ExecuteInEditMode]
public class AudioManager : MonoBehaviour
{
    [SerializeField] private AudioMixer audioMixer;
    
    [SerializeField] private SoundVariants[] soundList;
    public static AudioManager Instance;
    private GameObject _gameObject;

    public static int maxEvents = 15;
    public static int maxLoops = 5;
    int minSounds = Math.Min(maxEvents, maxLoops);

    private static float eventVolume;
    private static float loopVolume;

#if UNITY_EDITOR
    // Creates editable array in the AudioManager script component
    void OnEnable()
    {
        string[] soundNames = Enum.GetNames(typeof(SoundType));
        Array.Resize(ref soundList, soundNames.Length);
        for (int i = 0; i < soundList.Length; i++)
            soundList[i].name = soundNames[i];
    }
#endif
  
    void Awake()
    {
        /* if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        } */
        Instance = this;
        _gameObject = gameObject;
        //DontDestroyOnLoad(gameObject);
    }

    /// <summary> Takes the player preferences and sets the correct volume of
    /// all playing sounds </summary>
    public static void SetVolumes()
    {
        eventVolume = PlayerPrefs.GetFloat("sfxVolume", 0.5f);
        loopVolume = PlayerPrefs.GetFloat("musicVolume", 0.5f);
        AudioSource[] sourceList = Instance._gameObject
            .GetComponents<AudioSource>();
        if (sourceList == null)
            return;
        foreach (var source in sourceList)
        {
            if (source.loop == false)
            {
                source.volume = eventVolume;
                continue;
            }
            if (source.loop == true)
            {
                source.volume = loopVolume;
                continue;
            }
        }
    }

    void Start()
    {
        SetVolumes();
    }
      
    /* void OnDestroy()
    {
        if (Instance == this) Instance = null;
    } */

    /// <summary> Destroys extra audio sources based on maxEvents and maxLoops
    /// </summary>
    void CullExtraSounds()
    {
        if (Instance == null)
            return;
        AudioSource[] sourceList = Instance._gameObject
            .GetComponents<AudioSource>();
        if (sourceList == null)
            return;
        if (sourceList.Length <= minSounds)
            return;
#region Conditional to 5+ sources
        int countEvent = 0;
        int countLoop = 0;
        foreach (var source in sourceList)
        {
            if (source.loop == true)
            {
                countLoop++;
                if (countLoop > maxLoops)
                    Destroy(source);
                continue;
            }
            if (source.loop == false)
            {
                countEvent++;
                if (countEvent > maxEvents)
                    Destroy(source);
                continue;
            }
        }
#endregion
    }

    void Update()
    {
        CullExtraSounds();
    }
    
    /// <summary>
    /// Plays a one-off sound effect
    /// </summary>
    /// <param name="sound"> Name of sound found in AudioManager's enum </param>
    /// <param name="volume"> Value from 0-1 </param>
    /// <param name="semitoneRange"> Pitch variation: 12 means it plays between
    /// an octave lower/higher </param>
    public static void PlaySoundEvent(SoundType sound, float volume = 1,
        float semitoneRange = 0)
    {
        AudioSource source = Instance._gameObject.AddComponent<AudioSource>();

        AudioClip[] variants = Instance.soundList[(int) sound].Variants;
        AudioClip randomVariant = variants[Random.Range(0, variants.Length)];

        if (randomVariant == null) return;

        if (volume > 1) volume = 1;
        float semitone = Random.Range(-semitoneRange, semitoneRange);
        float pitch = Mathf.Pow(2, semitone / 12);

        source.pitch = pitch;
        source.volume = volume * eventVolume;
        source.clip = randomVariant;

        source.Play();
        Destroy(source, randomVariant.length / pitch);
    }
    
    /// <summary> Plays a looping sound </summary>
    /// <param name="sound"> Name of sound found in AudioManager's enum </param>
    /// <param name="volume"> Value from 0-1 </param>
    public static void PlaySoundLoop(SoundType sound, float volume = 1)
    {
        AudioSource source = Instance._gameObject.AddComponent<AudioSource>();

        AudioClip[] variants = Instance.soundList[(int) sound].Variants;
        AudioClip randomVariant = variants[Random.Range(0, variants.Length)];

        if (randomVariant == null) return;

        if (volume > 1) volume = 1;
        source.loop = true;
        source.volume = volume * loopVolume;
        source.clip = randomVariant;

        if (source.clip != randomVariant)
        {
            source.clip = randomVariant;
            source.Play();
        }
        else if (!source.isPlaying)
        {
            source.Play();
        }
    }
    /// <summary> Stops any sound matching the SoundType </summary>
    /// <param name="sound"> Name of sound found in AudioManager's enum </param>
    public static void StopSound(SoundType sound)
    {
        AudioSource[] sourceList = Instance._gameObject
            .GetComponents<AudioSource>();

        AudioClip[] variants = Instance.soundList[(int) sound].Variants;
        foreach (var source in sourceList)
        {
            foreach (var variant in variants)
            {
                if (source.clip = variant)
                    source.Stop();
            }   
        }
    }
}