using System.Collections;
using UnityEngine;
using TMPro;
using System.Collections.Generic;
using UnityEngine.UI;

public class DialogueManager : MonoBehaviour
{
    public static DialogueManager instance;

    [Header("Data")] public DialogueData dialogueData;

    [Header("UI")] public TextMeshProUGUI subtitleText;
    public Toggle subtitlesToggle;
    public Toggle autoPlayToggle;
    public Toggle subtitleBackgroundToggle;

    private bool subtitlesEnabled;
    private bool autoPlay;

    private int currentIndex = 0;
    private Coroutine dialogueCoroutine;

    [SerializeField] private FlexibleColorPicker _backgroundColorPicker;
    [SerializeField] private FlexibleColorPicker _fontColorPicker;

    [SerializeField] private Image _backgroundImage;
    
    [SerializeField] private TMP_InputField fontSizeInput;
    
    [SerializeField] private TMP_Dropdown fontDropdown;
    [SerializeField] private List<TMP_FontAsset> fonts;
    
    [SerializeField] private InputActionData nextLineAction;

    private void Awake()
    {
        if (!instance)
        {
            instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    private void Start()
    {
        subtitlesToggle.isOn = true;
        subtitlesEnabled = true;
        subtitlesToggle.onValueChanged.AddListener(ToggleSubtitles);

        autoPlayToggle.isOn = true;
        autoPlay = true;
        autoPlayToggle.onValueChanged.AddListener(ToggleAutoPlay);
        
        subtitleBackgroundToggle.isOn = false;
        subtitleBackgroundToggle.onValueChanged.AddListener(EnableBackground);

        fontSizeInput.onEndEdit.AddListener(UpdateFontSize);
        
        fontDropdown.onValueChanged.AddListener(ChangeFont);
        
        StartDialogue();
    }

    private void Update()
    {
        _backgroundImage.color = _backgroundColorPicker.color;
        subtitleText.color = _fontColorPicker.color;

        if (!subtitlesEnabled) return;

        if (nextLineAction && Input.GetKeyDown(nextLineAction.key))
        {
            AdvanceLine();
        }
    }
    
    private void ChangeFont(int index)
    {
        if (fonts == null || fonts.Count == 0)
            return;

        if (index < 0 || index >= fonts.Count)
            return;

        subtitleText.font = fonts[index];
    }
    
    private void UpdateFontSize(string value)
    {
        if (float.TryParse(value, out float size))
        {
            size = Mathf.Clamp(size, 10f, 200f);

            subtitleText.fontSize = size;
        }
        else
        {
            Debug.Log("Entrée invalide : veuillez entrer un nombre.");
        }
    }

    private void EnableBackground(bool value)
    {
        _backgroundImage.gameObject.SetActive(value);
    }

    private void ToggleSubtitles(bool value)
    {
        subtitlesEnabled = value;

        if (subtitlesEnabled)
        {
            RestartDialogue();
        }
        else
        {
            StopDialogue();
            subtitleText.text = "";
            subtitleText.gameObject.SetActive(false);
        }
    }

    private void ToggleAutoPlay(bool value)
    {
        autoPlay = value;

        if (!subtitlesEnabled) return;
        
        if (autoPlay)
        {
            RestartAutoPlay();
        }
        else
        {
            if (dialogueCoroutine != null)
                StopCoroutine(dialogueCoroutine);
        }
    }

    private void StartDialogue()
    {
        if (!subtitlesEnabled || dialogueData == null || dialogueData.lines.Count == 0)
            return;

        subtitleText.gameObject.SetActive(true);

        currentIndex = 0;
        ShowLine();

        if (autoPlay)
        {
            RestartAutoPlay();
        }
    }

    private void RestartDialogue()
    {
        StopDialogue();
        StartDialogue();
    }

    private void StopDialogue()
    {
        if (dialogueCoroutine != null)
        {
            StopCoroutine(dialogueCoroutine);
            dialogueCoroutine = null;
        }

        subtitleText.gameObject.SetActive(false);
    }

    private void ShowLine()
    {
        subtitleText.text = dialogueData.lines[currentIndex];
    }

    private void NextLine()
    {
        currentIndex++;

        if (currentIndex >= dialogueData.lines.Count)
        {
            currentIndex = 0;
        }

        ShowLine();
    }
    
    private void AdvanceLine()
    {
        NextLine();

        if (autoPlay)
        {
            RestartAutoPlay();
        }
    }
    
    private void RestartAutoPlay()
    {
        if (dialogueCoroutine != null)
        {
            StopCoroutine(dialogueCoroutine);
        }

        dialogueCoroutine = StartCoroutine(AutoPlayRoutine());
    }

    private IEnumerator AutoPlayRoutine()
    {
        while (subtitlesEnabled && autoPlay)
        {
            yield return new WaitForSeconds(dialogueData.autoDelay);
            NextLine();
        }
    }
}