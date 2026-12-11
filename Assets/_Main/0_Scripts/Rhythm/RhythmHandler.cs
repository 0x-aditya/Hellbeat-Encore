
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using FMODUnity;
using FMOD.Studio;

public class RhythmHandler : ScriptLibrary.Singletons.Singleton<RhythmHandler>
{
    public event Action OnSpawn;

    [Header("Music Settings")]
    public float bpm = 124f;
    public float startDelay = 2.0f;
    public float travelTime = 2.438f;

    [Header("Beat Positions")]
    public Transform hitPoint;
    public Transform spawnPoint;

    [Tooltip("Seconds to compensate for audio/output latency.")]
    public float latencyOffset = 0f;

    [Header("FMOD Music Event")]
    [SerializeField] private EventReference musicEvent;

    private EventInstance _musicInstance;
    private Bus _masterBus;

    private float _nextBeatTime;
    private float _secondsPerBeat;
    private float _songLength;

    private float _musicVolume = 1f;
    private float _masterVolume = 1f;

    private bool _songStarted = false;
    private bool _musicReleased = false;
    private bool _isPaused = false;

    private Queue<bool> _beatQueue = new Queue<bool>();

    void Start()
    {
        _secondsPerBeat = 60f / bpm;

        // Get FMOD master bus.
        _masterBus = RuntimeManager.GetBus("bus:/");
        _masterBus.setVolume(_masterVolume);

        // Load beat map.
        LoadBeatsFromJSON("BeatMap");

        // Create music instance.
        _musicInstance = RuntimeManager.CreateInstance(musicEvent);

        _musicInstance.setVolume(_musicVolume);

        // Start music after delay.
        StartCoroutine(StartSongAfterDelay(startDelay));
    }

    // PAUSE AND RESUME MUSIC

    public void SetMusicPaused(bool paused)
    {
        if (_musicReleased || !_musicInstance.isValid())
            return;

        _isPaused = paused;

        _musicInstance.setPaused(paused);
    }

    // MUSIC VOLUME

    public void SetMusicVolume(float volume)
    {
        _musicVolume = Mathf.Clamp01(volume);

        if (!_musicReleased && _musicInstance.isValid())
        {
            FMOD.RESULT result = _musicInstance.setVolume(_musicVolume);

            Debug.Log("Music Volume: " + _musicVolume + " | " + result);
        }
    }

    // MASTER VOLUME

    public void SetMasterVolume(float volume)
    {
        _masterVolume = Mathf.Clamp01(volume);

        if (_masterBus.isValid())
        {
            FMOD.RESULT result = _masterBus.setVolume(_masterVolume);

            Debug.Log("Master Volume: " + _masterVolume + " | " + result);
        }
    }

    // STOP MUSIC

    public void StopMusic()
    {
        if (_musicReleased)
            return;

        StopAllCoroutines();

        _songStarted = false;
        _isPaused = false;

        if (_musicInstance.isValid())
        {
            _musicInstance.stop(FMOD.Studio.STOP_MODE.IMMEDIATE);
            _musicInstance.release();
        }

        _musicReleased = true;
    }

    private void OnDestroy()
    {
        StopMusic();
    }

    // START SONG

    private IEnumerator StartSongAfterDelay(float delay)
    {
        yield return new WaitForSeconds(delay);

        if (_musicReleased || !_musicInstance.isValid())
            yield break;

        _musicInstance.start();

        EventDescription eventDescription;
        _musicInstance.getDescription(out eventDescription);

        int lengthMs;
        eventDescription.getLength(out lengthMs);

        _songLength = lengthMs / 1000f;

        _nextBeatTime = 0f;
        _songStarted = true;
    }

    // LOAD BEAT MAP

    private void LoadBeatsFromJSON(string fileName)
    {
        TextAsset jsonFile = Resources.Load<TextAsset>(fileName);

        if (jsonFile == null)
        {
            Debug.LogError($"Couldn't load {fileName}");
            return;
        }

        try
        {
            BeatPattern pattern =
                JsonUtility.FromJson<BeatPattern>(jsonFile.text);

            if (pattern?.beats == null || pattern.beats.Length == 0)
            {
                Debug.LogError("Beat pattern is empty!");
                return;
            }

            for (int i = 0; i < pattern.beats.Length; i++)
            {
                _beatQueue.Enqueue(pattern.beats[i]);
            }

            Debug.Log($"Loaded {_beatQueue.Count} beats from {fileName}");
        }
        catch (Exception e)
        {
            Debug.LogError($"Parsing error: {e.Message}");
        }
    }

    // UPDATE

    void Update()
    {
        if (!_songStarted || _musicReleased || _isPaused)
            return;

        PLAYBACK_STATE playbackState;

        _musicInstance.getPlaybackState(out playbackState);

        if (playbackState == PLAYBACK_STATE.STOPPED)
            return;

        int positionMs;

        _musicInstance.getTimelinePosition(out positionMs);

        float songPosition = (positionMs / 1000f) + latencyOffset;

        if (songPosition >= _nextBeatTime - travelTime)
        {
            if (songPosition < _songLength - 1.0f)
            {
                bool shouldPlayBeat =
                    _beatQueue.Count <= 0 || _beatQueue.Dequeue();

                if (shouldPlayBeat)
                {
                    OnSpawn?.Invoke();
                }

                _nextBeatTime += _secondsPerBeat;
            }
        }

        if (songPosition >= _songLength)
        {
            _songStarted = false;

            StopMusic();

            GameManager.Instance.EndGame();
        }
    }

    // NOTE SPEED

    public float GetNoteSpeed(
        Vector3 initialPosition,
        Vector3 finalPosition)
    {
        float distance = Mathf.Abs(
            initialPosition.z - finalPosition.z
        );

        return distance / travelTime;
    }
}

[Serializable]
public class BeatPattern
{
    public bool[] beats;
}
