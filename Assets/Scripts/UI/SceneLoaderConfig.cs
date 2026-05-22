using UnityEngine;
using System.Collections.Generic;

[System.Serializable]
public class LandmarkConfig
{
    public string landmarkName;
    public string nextSceneName;
    public bool goToNextScene = true;
    public bool useHoverHighlight = true;
    public Color highlightColor = new Color(1.2f, 1.2f, 1.2f, 1f);
}

[CreateAssetMenu(fileName = "MapLandmarkConfig", menuName = "游戏/地图地标配置")]
public class SceneLoaderConfig : ScriptableObject
{
    public List<LandmarkConfig> allLandmarks;
    public LandmarkConfig GetConfig(string name) => allLandmarks.Find(x => x.landmarkName == name);
}