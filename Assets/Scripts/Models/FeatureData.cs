using UnityEngine;
using UnityEngine.UIElements;

[CreateAssetMenu(fileName = "FeatureData", menuName = "Infotainment/Feature Data")]
public class FeatureData : ScriptableObject
{
    public VectorImage Icon;

    public string Title;

    [TextArea(2, 4)]
    public string Description;

    [TextArea(4, 10)]
    public string DetailText;
}