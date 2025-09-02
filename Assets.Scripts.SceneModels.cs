using System.Collections.Generic;

[System.Serializable]
public class SceneData
{
    public string location;
    public List<string> characters;
    public string dialogue;
    public float minDuration = 5f;
}

[System.Serializable]
public class ScriptData
{
    public List<SceneData> scenes = new List<SceneData>();
}
