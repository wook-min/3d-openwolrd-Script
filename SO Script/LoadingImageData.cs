using UnityEngine;
using System.Collections.Generic;

[CreateAssetMenu(fileName = "LoadingImageData", menuName = "Game/Loading Image Data")]
public class LoadingImageData : ScriptableObject
{
    public SceneState sceneState;
    public List<Sprite> images;
}
