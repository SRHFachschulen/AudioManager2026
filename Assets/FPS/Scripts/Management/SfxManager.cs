using System.Collections.Generic;
using UnityEditor.Rendering;
using UnityEngine;

public class SfxManager : MonoBehaviour{
    private static SfxManager _instance = null;
private Dictionary<string, SfxClass> _classes;
    void Start()
    {
        if (_instance != null){ // Wenn es bereits einen Singleton gibt
            Destroy(gameObject); // Verabschiede dich.
            return;
        }

        _instance = this; // Ernenne dich selber zum Singleton
        DontDestroyOnLoad(gameObject);

        var allClasses = Resources.LoadAll<SfxClass>("SfxClasses");

        foreach (var sfxClass in allClasses){
            _instance._classes[sfxClass.name] = sfxClass;
        }
        
    }

    public static void PlaySound(string key, Vector3 at){
        // Finde SfxClass mit dem Namen unter "key"

        if (_instance._classes.TryGetValue(key, out var sfxClass)){
            // Key ist das Äquivalent zum Index. Mit TryGetValue prüfen wir ob der key besetzt ist und gleichzeitig holen wir uns den Wert, wenn möglich.
            Debug.Log($"SfxClass \"{key}\" wurde gefunden.");
            
            //todo hier weiterer stuff
        }
        else{
            Debug.LogWarning($"SfxClass \"{key}\" was not found!");
        }
        
    }
    
}
