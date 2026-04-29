using UnityEngine;

[CreateAssetMenu(fileName = "InputAction", menuName = "Input/Action")]
public class InputActionData : ScriptableObject
{
    public string actionName;
    public string debug;
    public KeyCode key;
}