using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class RebindUI : MonoBehaviour
{
    public InputActionData action;

    [SerializeField] private TextMeshProUGUI actionNameText;
    [SerializeField] private TextMeshProUGUI keyText;
    [SerializeField] private Button rebindButton;

    private void Start()
    {
        actionNameText.text = action.actionName;

        UpdateVisual();

        rebindButton.onClick.AddListener(() =>
        {
            InputManager.instance.StartRebind(action, this);
            keyText.text = "Press a key...";
        });
    }

    public void UpdateVisual()
    {
        keyText.text = action.key.ToString();
    }
}