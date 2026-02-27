using UnityEngine;

/// <summary>
/// Portrait 초상화 프리팹 자식 Layer를 모두 일괄적으로 바꿔주고, 리턴 시 다시 default로 바꿔주는 스크립트
/// </summary>
public class LayerSync : MonoBehaviour, IPoolable
{
    private int[] originalLayers;
    private Transform[] children;

    private int overrideLayer;

    [SerializeField] private PoolObjectData poolData;

    PoolObjectData IPoolable.poolData => poolData;

    public void OnGetFromPool() { }

    public void SetLayer(int newLayer)
    {
        overrideLayer = newLayer;

        children = GetComponentsInChildren<Transform>(true);
        originalLayers = new int[children.Length];

        for (int i = 0; i < children.Length; i++)
        {
            originalLayers[i] = children[i].gameObject.layer;
            children[i].gameObject.layer = overrideLayer;
        }
    }

    public void OnReturnToPool()
    {
        if (children == null || originalLayers == null) return;

        for (int i = 0; i < children.Length; i++)
        {
            if (children[i] != null)
                children[i].gameObject.layer = originalLayers[i];

        }
    }
}
