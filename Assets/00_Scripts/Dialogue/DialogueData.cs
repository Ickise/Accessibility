using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "DialogueData", menuName = "Dialogue/Test Dialogue")]
public class DialogueData : ScriptableObject
{
    public List<string> lines = new();
    public float autoDelay = 5f;
}