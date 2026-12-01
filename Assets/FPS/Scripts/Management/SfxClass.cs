using UnityEngine;

[CreateAssetMenu(fileName = "SfxClass", menuName = "Scriptable Objects/SfxClass")]
public class SfxClass : ScriptableObject{
    public AudioClip[] Clips;
    public float MinimumPitch = 1;
    public float MaximumPitch = 1;
}
