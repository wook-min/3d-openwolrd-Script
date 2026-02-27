using UnityEngine;

public interface IPoolable
{
    PoolObjectData poolData { get; }

    void OnGetFromPool();  // 풀에서 꺼낼 때 처리
    void OnReturnToPool(); // 풀로 반환할 때 처리
}
