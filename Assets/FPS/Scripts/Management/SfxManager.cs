using UnityEngine;

public class SfxManager : MonoBehaviour{
    private static SfxManager _instance = null;
    void Start()
    {
        if (_instance != null){ // Wenn es bereits einen Singleton gibt
            Destroy(gameObject); // Verabschiede dich.
            return;
        }

        _instance = this; // Ernenne dich selber zum Singleton
        DontDestroyOnLoad(gameObject);
    }

    public static void PlaySound(string key, Vector3 at){
        // todo
    }
    
}
