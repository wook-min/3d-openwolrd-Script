using UnityEngine;

public interface IArrowReactive
{
    // 화살에 맞으면 반응할 오브젝트에 붙이세요.
    abstract void OnArrowHit(DamageData data);
}
