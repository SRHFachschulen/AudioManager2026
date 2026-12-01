using System.Collections.Generic;
using System.Linq;
using UnityEditor.Rendering;
using UnityEngine;


public class SfxManager : MonoBehaviour{
    private static SfxManager _instance = null;
    private Dictionary<string, SfxClass> _classes = new();
    [SerializeField] private List<AudioSource> _sourcesPool = new(20);
    [SerializeField] private int _sourceIndex;

    void Start(){
        if (_instance != null){ // Wenn es bereits einen Singleton gibt
            Destroy(gameObject); // Verabschiede dich.
            return;
        }

        _instance = this; // Ernenne dich selber zum Singleton
        DontDestroyOnLoad(gameObject);

        GameObject dummySource = new GameObject(); 
        dummySource.AddComponent<AudioSource>(); // Ein "Original" zum Instanziieren.
        for (int i = 0; i < _sourcesPool.Capacity; i++){
            _sourcesPool.Add(Instantiate(dummySource).GetComponent<AudioSource>());
            var newest = _sourcesPool.Last().gameObject;
            DontDestroyOnLoad(newest);
            newest.name = $"Pooled AudioSource [{i}]";
            newest.transform.parent = transform;
        }

        var allClasses = Resources.LoadAll<SfxClass>("SfxClasses");

        foreach (var sfxClass in allClasses){
            _instance._classes[sfxClass.name] = sfxClass;
        }
    }

    public static void PlaySound(string key, Vector3 at){
        // Finde SfxClass mit dem Namen unter "key"

        if (_instance._classes.TryGetValue(key, out var sfxClass)){
            // Key ist das Äquivalent zum Index. Mit TryGetValue prüfen wir ob der key besetzt ist und gleichzeitig holen wir uns den Wert, wenn möglich.
            AudioClip clip = sfxClass.GetClip();
            float pitch = sfxClass.GetPitch();

            AudioSource activeSource = _instance.GetSource();
            activeSource.pitch = pitch;
            activeSource.clip = clip;
            activeSource.transform.position = at;
            activeSource.Play();
        }
        else{
            Debug.LogWarning($"SfxClass \"{key}\" was not found!");
        }
    }

    private AudioSource GetSource(){
        AudioSource r = _sourcesPool[_sourceIndex];
        _sourceIndex++;
        _sourceIndex %= _sourcesPool.Count;
        return r;
    }
}