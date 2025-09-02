using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System.IO;

public class MasterDirector : MonoBehaviour
{
    public GameObject[] characterPrefabs;
    public GameObject[] locationPrefabs;

    public Transform locationRoot;
    public Transform charactersRoot;
    public CameraDirector camDirector;

    public float interScenePause = 0.5f;

    Dictionary<string, GameObject> _charIndex = new Dictionary<string, GameObject>();
    Dictionary<string, GameObject> _locIndex  = new Dictionary<string, GameObject>();

    void Awake() { IndexPrefabs(); }
    void Start() { StartCoroutine(RunFromJson()); }

    void IndexPrefabs()
    {
        _charIndex.Clear();
        foreach (var p in characterPrefabs) if (p) _charIndex[p.name] = p;
        _locIndex.Clear();
        foreach (var p in locationPrefabs) if (p) _locIndex[p.name] = p;
    }

    IEnumerator RunFromJson()
    {
        string path = Path.Combine(Application.streamingAssetsPath, "script.json");
        string json = File.ReadAllText(path);
        ScriptData data = JsonUtility.FromJson<ScriptData>(json);

        for (int i = 0; i < data.scenes.Count; i++)
        {
            yield return PlayScene(i, data.scenes[i]);
            yield return new WaitForSeconds(interScenePause);
        }
    }

    IEnumerator PlayScene(int index, SceneData scene)
    {
        foreach (Transform c in charactersRoot) Destroy(c.gameObject);
        foreach (Transform l in locationRoot) Destroy(l.gameObject);

        GameObject loc = null;
        if (!string.IsNullOrEmpty(scene.location) && _locIndex.TryGetValue(scene.location, out var locPrefab))
            loc = Instantiate(locPrefab, locationRoot);

        var spawned = new List<GameObject>();
        for (int i = 0; i < scene.characters.Count; i++)
        {
            var name = scene.characters[i];
            GameObject prefab = null;
            if (!_charIndex.TryGetValue(name, out prefab) && characterPrefabs.Length > 0)
                prefab = characterPrefabs[Random.Range(0, characterPrefabs.Length)];
            var go = Instantiate(prefab, charactersRoot);
            go.name = name;
            go.transform.position = new Vector3(-1.5f + i * 1.5f, 0f, 0f);
            spawned.Add(go);
        }

        float longest = 0f;
        for (int i = 0; i < spawned.Count; i++)
        {
            var go = spawned[i];
            var src = go.GetComponent<AudioSource>() ?? go.AddComponent<AudioSource>();

            string charName = scene.characters.Count > i ? scene.characters[i] : go.name;
            string clipPath = $"Voices/{charName}_{index}";
            var clip = Resources.Load<AudioClip>(clipPath);
            if (clip)
            {
                src.clip = clip;
                src.Play();
                longest = Mathf.Max(longest, clip.length);
            }
        }

        if (camDirector)
        {
            var targets = new List<Transform>();
            foreach (var go in spawned) targets.Add(go.transform);
            yield return camDirector.FocusBetween(targets, 1.25f);
        }

        float wait = Mathf.Max(scene.minDuration, longest);
        yield return new WaitForSeconds(wait);
    }
}
