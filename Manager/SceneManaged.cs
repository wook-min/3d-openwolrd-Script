using System;
using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneManaged : SingletonBase<SceneManaged>
{
    //Todo: public event Action OnLoadingEnd;

    private SceneState targetScene;
    public SceneState TargetScene => targetScene;

    public void LoadSceneTitle()
    {
        SceneManager.LoadScene("TitleScene");
    }
    
    public void LoadSceneWithLoading(SceneState nextScene)
    {
        targetScene = nextScene;
        SceneManager.LoadScene("LoadingScene");
    }

    public IEnumerator StartActualSceneLoad()
    {
        yield return LoadTargetSceneAsync();
    }

    private IEnumerator LoadTargetSceneAsync()
    {
        AsyncOperation loadOp = SceneManager.LoadSceneAsync(targetScene.ToString());
        loadOp.allowSceneActivation = false;

        while (loadOp.progress < 0.9f)
        {
            // 로딩바 ui 갱신
            yield return null;
        }

        // 툴팁 넘김, 캐릭터 연출 끝난 후 호출
        loadOp.allowSceneActivation = true;
    }
}
public enum SceneState
{
    None,
    Title,
    Loading,
    Tutorial_Cave,
    Village,

    Field_Desert,
    Field_Forest,

    Dungeon_Desert,
    Dungeon_Forest,
}
