using UnityEngine;
using Unity.Properties;

[CreateAssetMenu(fileName = "FeaturePageData", menuName = "Infotainment/Feature Page Data")]
public class FeaturePageData : ScriptableObject
{
    [CreateProperty]
    public FeatureData Cell1;

    [CreateProperty]
    public FeatureData Cell2;

    [CreateProperty]
    public FeatureData Cell3;

    [CreateProperty]
    public FeatureData Cell4;
}