using UnityEngine;

[CreateAssetMenu(fileName = "Hint", menuName = "Data")]
public class Hints : ScriptableObject
{
    public string sentence;
    public string wordEmphased;
    public Enums.ItemCategory category;
}
