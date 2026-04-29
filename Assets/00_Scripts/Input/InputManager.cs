using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class InputManager : MonoBehaviour
{
    public static InputManager instance;

    [Header("Actions")]
    public List<InputActionData> actions;

    [Header("UI")]
    public TextMeshProUGUI feedbackText;

    private InputActionData waitingRebind;
    private RebindUI waitingUI;

    private bool isRebinding => waitingRebind != null;

    private void Awake()
    {
        if (instance != null && instance != this)
        {
            Destroy(gameObject);
            return;
        }

        instance = this;
    }

    private void Update()
    {
        if (!isRebinding)
        {
            HandleInput();
        }
        else
        {
            HandleRebind();
        }

        if (isRebinding && Input.GetKeyDown(KeyCode.Escape))
        {
            CancelRebind();
        }
    }

    void HandleInput()
    {
        foreach (var action in actions)
        {
            if (Input.GetKeyDown(action.key))
            {
                feedbackText.text = action.debug;
            }
        }
    }

    public void StartRebind(InputActionData action, RebindUI ui)
    {
        waitingRebind = action;
        waitingUI = ui;

        feedbackText.text = "Appuyez sur une touche...";
    }

    void HandleRebind()
    {
        if (!Input.anyKeyDown) return;

        foreach (KeyCode key in System.Enum.GetValues(typeof(KeyCode)))
        {
            if (!Input.GetKeyDown(key)) continue;

            foreach (var a in actions)
            {
                if (a != waitingRebind && a.key == key)
                {
                    feedbackText.text = "Touche déjà utilisée !";
                    return;
                }
            }

            waitingRebind.key = key;

            feedbackText.text =
                waitingRebind.actionName + " assigné à " + key;

            waitingUI.UpdateVisual();

            ClearRebind();
            return;
        }
    }

    void CancelRebind()
    {
        feedbackText.text = "Rebind annulé";

        ClearRebind();
    }

    void ClearRebind()
    {
        waitingRebind = null;
        waitingUI = null;
    }
}