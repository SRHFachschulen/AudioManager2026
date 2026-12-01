using UnityEngine;

[CreateAssetMenu(fileName = "SfxClass", menuName = "Scriptable Objects/SfxClass")]
public class SfxClass : ScriptableObject{
    public AudioClip[] Clips;
    [Range(0.1f,3f)]
    public float MinimumPitch = 1;
    [Range(0.1f,3f)]
    public float MaximumPitch = 1;

    public AudioClip GetClip(){
        if (Clips.Length <= 0){
            Debug.LogWarning($"SfxClass \"{this.name}\" has 0 clips!");
            return null;
        }

        int randomIndex = Random.Range(0, Clips.Length);
        return Clips[randomIndex];
    }

    public float GetPitch(){
        return Random.Range(MinimumPitch, MaximumPitch);
    }
}
