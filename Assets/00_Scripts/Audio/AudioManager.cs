using UnityEngine;
using UnityEngine.Audio;

public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance;

    [Header("Mixer")] [SerializeField] private AudioMixer _audioMixer;

    private const string MasterKey = "MasterVolume";
    private const string MusicKey = "MusicVolume";
    private const string SFXKey = "SFXVolume";
    private const string VoiceKey = "VoiceVolume";

    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            LoadVolumes();
        }
        else
        {
            Destroy(gameObject);
        }
    }

    private float ConvertToDecibel(float value)
    {
        return Mathf.Log10(Mathf.Clamp(value, 0.0001f, 1f)) * 20;
    }

    public void SetMasterVolume(float value)
    {
        _audioMixer.SetFloat("MasterVolume", ConvertToDecibel(value));
        PlayerPrefs.SetFloat(MasterKey, value);
    }

    public void SetMusicVolume(float value)
    {
        _audioMixer.SetFloat("MusicVolume", ConvertToDecibel(value));
        PlayerPrefs.SetFloat(MusicKey, value);
    }

    public void SetSFXVolume(float value)
    {
        _audioMixer.SetFloat("SFXVolume", ConvertToDecibel(value));
        PlayerPrefs.SetFloat(SFXKey, value);
    }

    public void SetVoiceVolume(float value)
    {
        _audioMixer.SetFloat("VoiceVolume", ConvertToDecibel(value));
        PlayerPrefs.SetFloat(VoiceKey, value);
    }

    private void LoadVolumes()
    {
        SetMasterVolume(PlayerPrefs.GetFloat(MasterKey, 1f));
        SetMusicVolume(PlayerPrefs.GetFloat(MusicKey, 1f));
        SetSFXVolume(PlayerPrefs.GetFloat(SFXKey, 1f));
        SetVoiceVolume(PlayerPrefs.GetFloat(VoiceKey, 1f));
    }
}