using System;
using UnityEngine;
using UnityEngine.UI;

public enum SettingsContext
{
    Audio,
    Graphics,
    Subtitles,
    Input
}

public class SettingsController : MonoBehaviour
{
    private static readonly int IsActive = Shader.PropertyToID("_IsActive");
    private static readonly int OutlineIntensity = Shader.PropertyToID("_Outline_Size");
    private static readonly int OutlineColor = Shader.PropertyToID("_OutlineColor");

    [Header("Common")] [SerializeField] private Button _applyButton;

    [Header("Audio")] [SerializeField] private GameObject _audioSettingsPanel;
    [SerializeField] private Slider _masterSlider;
    [SerializeField] private Slider _musicSlider;
    [SerializeField] private Slider _sfxSlider;
    [SerializeField] private Slider _voiceSlider;
    [SerializeField] private Button _audioButton;

    [Header("Graphics")] [SerializeField] private GameObject _graphicsSettingsPanel;

    [SerializeField] private Button _graphicsButton;
    [SerializeField] private Material _outlineMaterial;
    [SerializeField] private Toggle _outlineToggle;
    [SerializeField] private Slider _outlineIntensitySlider;
    [SerializeField] private float _outlineMinIntensity = .0f;
    [SerializeField] private float _outlineMaxIntensity = .5f;
    [SerializeField] private float _outlineStartIntensity = .25f;
    [SerializeField] private FlexibleColorPicker _outlineColorPicker;

    [Header("Subtitles")] [SerializeField] private GameObject _subtitlesSettingsPanel;
    [SerializeField] private Button _subtitlesButton;

    [Header("Input")] [SerializeField] private Button _inputSettingsButton;
    [SerializeField] private GameObject _inputSettingsPanel;

    private SettingsContext _settingsContext = SettingsContext.Audio;

    private void Start()
    {
        InitializeAudioSettings();
        InitializeGraphicsSettings();
        InitializeButtons();
        OpenPanel(SettingsContext.Audio);
    }

    private void Update()
    {
        _outlineMaterial.SetColor(OutlineColor, _outlineColorPicker.color);
    }

    private void InitializeAudioSettings()
    {
        _masterSlider.value = PlayerPrefs.GetFloat("MasterVolume", 1f);
        _musicSlider.value = PlayerPrefs.GetFloat("MusicVolume", 1f);
        _sfxSlider.value = PlayerPrefs.GetFloat("SFXVolume", 1f);
        _voiceSlider.value = PlayerPrefs.GetFloat("VoiceVolume", 1f);

        AudioManager.Instance.SetMasterVolume(_masterSlider.value);
        AudioManager.Instance.SetMusicVolume(_musicSlider.value);
        AudioManager.Instance.SetSFXVolume(_sfxSlider.value);
        AudioManager.Instance.SetVoiceVolume(_voiceSlider.value);

        _masterSlider.onValueChanged.AddListener(AudioManager.Instance.SetMasterVolume);
        _musicSlider.onValueChanged.AddListener(AudioManager.Instance.SetMusicVolume);
        _sfxSlider.onValueChanged.AddListener(AudioManager.Instance.SetSFXVolume);
        _voiceSlider.onValueChanged.AddListener(AudioManager.Instance.SetVoiceVolume);
    }

    private void InitializeButtons()
    {
        _applyButton.onClick.AddListener(SaveVolumes);
        _audioButton.onClick.AddListener(OpenAudioSettings);
        _graphicsButton.onClick.AddListener(OpenGraphics);
        _subtitlesButton.onClick.AddListener(OpenSubtitles);
        _inputSettingsButton.onClick.AddListener(OpenInputSettings);
    }

    private void InitializeGraphicsSettings()
    {
        _outlineToggle.isOn = true;
        _outlineMaterial.SetFloat(IsActive, 1f);
        _outlineToggle.onValueChanged.AddListener(isOn => { _outlineMaterial.SetFloat(IsActive, isOn ? 1f : 0f); });

        _outlineIntensitySlider.maxValue = _outlineMaxIntensity;
        _outlineIntensitySlider.minValue = _outlineMinIntensity;

        _outlineMaterial.SetFloat(OutlineIntensity, _outlineStartIntensity);
        _outlineIntensitySlider.value = _outlineStartIntensity;

        _outlineIntensitySlider.onValueChanged.AddListener(value =>
        {
            _outlineMaterial.SetFloat(OutlineIntensity, value);
        });
    }

    private void OpenAudioSettings()
    {
        OpenPanel(SettingsContext.Audio);
    }

    private void OpenGraphics()
    {
        OpenPanel(SettingsContext.Graphics);
    }

    private void OpenSubtitles()
    {
        OpenPanel(SettingsContext.Subtitles);
    }

    private void OpenInputSettings()
    {
        OpenPanel(SettingsContext.Input);
    }

    private void OpenPanel(SettingsContext settingsContext)
    {
        _settingsContext = settingsContext;

        switch (_settingsContext)
        {
            case SettingsContext.Audio:
                _audioSettingsPanel.SetActive(true);
                _graphicsSettingsPanel.SetActive(false);
                _subtitlesSettingsPanel.SetActive(false);
                _inputSettingsPanel.SetActive(false);
                _audioButton.interactable = false;
                _graphicsButton.interactable = true;
                _subtitlesButton.interactable = true;
                _inputSettingsButton.interactable = true;
                break;
            case SettingsContext.Graphics:
                _graphicsSettingsPanel.SetActive(true);
                _inputSettingsPanel.SetActive(false);
                _subtitlesSettingsPanel.SetActive(false);
                _audioSettingsPanel.SetActive(false);
                _audioButton.interactable = true;
                _graphicsButton.interactable = false;
                _subtitlesButton.interactable = true;
                _inputSettingsButton.interactable = true;
                break;
            case SettingsContext.Subtitles:
                _subtitlesSettingsPanel.SetActive(true);
                _inputSettingsPanel.SetActive(false);
                _graphicsSettingsPanel.SetActive(false);
                _audioSettingsPanel.SetActive(false);
                _audioButton.interactable = true;
                _graphicsButton.interactable = true;
                _subtitlesButton.interactable = false;
                _inputSettingsButton.interactable = true;
                break;
            case SettingsContext.Input:
                _inputSettingsPanel.SetActive(true);
                _subtitlesSettingsPanel.SetActive(false);
                _graphicsSettingsPanel.SetActive(false);
                _audioSettingsPanel.SetActive(false);
                _audioButton.interactable = true;
                _graphicsButton.interactable = true;
                _subtitlesButton.interactable = true;
                _inputSettingsButton.interactable = false;
                break;
            default:
                throw new ArgumentOutOfRangeException();
        }
    }

    private void SaveVolumes()
    {
        PlayerPrefs.SetFloat("MasterVolume", _masterSlider.value);
        PlayerPrefs.SetFloat("MusicVolume", _musicSlider.value);
        PlayerPrefs.SetFloat("SFXVolume", _sfxSlider.value);
        PlayerPrefs.SetFloat("VoiceVolume", _voiceSlider.value);
        PlayerPrefs.Save();
    }
}