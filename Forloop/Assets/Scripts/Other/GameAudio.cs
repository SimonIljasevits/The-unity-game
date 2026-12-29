using System.Collections;
using UnityEngine;

public class GameAudio : MonoBehaviour
{
    public static GameAudio instance;

    AudioSource _source;
    AudioClip _clickClip;
    AudioClip _moveClip;
    AudioClip _shootClip;
    AudioClip _hitClip;
    AudioClip _victoryClip;
    AudioClip _defeatClip;
    Coroutine _shakeCoroutine;

    public static void EnsureExists()
    {
        if (instance != null) return;
        GameObject go = new GameObject("GameAudio");
        instance = go.AddComponent<GameAudio>();
        DontDestroyOnLoad(go);
    }

    void Awake()
    {
        if (instance != null && instance != this)
        {
            Destroy(gameObject);
            return;
        }
        instance = this;
        _source = gameObject.AddComponent<AudioSource>();
        _source.playOnAwake = false;
        _source.volume = 0.45f;

        _clickClip = CreateTone("Click", 0.05f, 720f, 480f, false);
        _moveClip = CreateTone("Move", 0.09f, 220f, 130f, false);
        _shootClip = CreateTone("Shoot", 0.08f, 640f, 220f, true);
        _hitClip = CreateTone("Hit", 0.11f, 180f, 75f, true);
        _victoryClip = CreateChord("Victory", 0.45f, new float[] { 523.25f, 659.25f, 783.99f, 1046.5f });
        _defeatClip = CreateChord("Defeat", 0.45f, new float[] { 392f, 329.63f, 261.63f, 196f });
    }

    AudioClip CreateTone(string name, float duration, float startFreq, float endFreq, bool addNoise)
    {
        int sampleRate = 22050;
        int samples = Mathf.Max(1, Mathf.RoundToInt(sampleRate * duration));
        float[] data = new float[samples];
        float phase = 0f;

        for (int i = 0; i < samples; i++)
        {
            float t = (float)i / samples;
            float env = (1f - t) * (1f - t);
            float freq = Mathf.Lerp(startFreq, endFreq, t);
            phase += freq / sampleRate;
            float wave = Mathf.Sin(phase * Mathf.PI * 2f);
            if (addNoise)
                wave = wave * 0.65f + (Random.value * 2f - 1f) * 0.35f;
            data[i] = wave * env * 0.5f;
        }

        AudioClip clip = AudioClip.Create(name, samples, 1, sampleRate, false);
        clip.SetData(data, 0);
        return clip;
    }

    AudioClip CreateChord(string name, float duration, float[] notes)
    {
        int sampleRate = 22050;
        int samples = Mathf.Max(1, Mathf.RoundToInt(sampleRate * duration));
        float[] data = new float[samples];
        int noteLen = samples / notes.Length;

        for (int i = 0; i < samples; i++)
        {
            int idx = Mathf.Min(notes.Length - 1, i / Mathf.Max(1, noteLen));
            float localT = (float)(i % Mathf.Max(1, noteLen)) / Mathf.Max(1, noteLen);
            float env = Mathf.Sin(Mathf.Clamp01(localT) * Mathf.PI);
            float wave = Mathf.Sin((float)i / sampleRate * notes[idx] * Mathf.PI * 2f);
            data[i] = wave * env * 0.4f;
        }

        AudioClip clip = AudioClip.Create(name, samples, 1, sampleRate, false);
        clip.SetData(data, 0);
        return clip;
    }

    public static void PlayTileClick() { EnsureExists(); if (instance._clickClip != null) instance._source.PlayOneShot(instance._clickClip); }
    public static void PlayPieceMove() { EnsureExists(); if (instance._moveClip != null) instance._source.PlayOneShot(instance._moveClip); }
    public static void PlayShoot() { EnsureExists(); if (instance._shootClip != null) instance._source.PlayOneShot(instance._shootClip); }
    public static void PlayHit() { EnsureExists(); if (instance._hitClip != null) instance._source.PlayOneShot(instance._hitClip); }
    public static void PlayVictory() { EnsureExists(); if (instance._victoryClip != null) instance._source.PlayOneShot(instance._victoryClip); }
    public static void PlayDefeat() { EnsureExists(); if (instance._defeatClip != null) instance._source.PlayOneShot(instance._defeatClip); }

    public static void ShakeCamera(Camera cam, float intensity = 0.14f, float duration = 0.15f)
    {
        if (cam == null) return;
        EnsureExists();
        if (instance._shakeCoroutine != null)
            instance.StopCoroutine(instance._shakeCoroutine);
        instance._shakeCoroutine = instance.StartCoroutine(instance.ShakeRoutine(cam, intensity, duration));
    }

    IEnumerator ShakeRoutine(Camera cam, float intensity, float duration)
    {
        Vector3 origin = cam.transform.localPosition;
        float elapsed = 0f;
        while (elapsed < duration && cam != null)
        {
            elapsed += Time.deltaTime;
            float decay = 1f - Mathf.Clamp01(elapsed / duration);
            Vector2 offset = Random.insideUnitCircle * (intensity * decay);
            cam.transform.localPosition = origin + new Vector3(offset.x, offset.y, 0f);
            yield return null;
        }
        if (cam != null)
            cam.transform.localPosition = origin;
        _shakeCoroutine = null;
    }
}
