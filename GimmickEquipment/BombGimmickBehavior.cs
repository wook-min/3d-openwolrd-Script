using UnityEngine;

public class BombGimmickBehavior : MonoBehaviour, IWeaponGimmickBehavior
{
    // ElementType 기준 0무속성 1불 2얼음 3전기 4바람 5땅

    // TODO: 폭탄이 떨어질 위치 인게임 내에서 표시하기 (이거는 고려해보기 없을때가 더
    // 깔끔할수도 있으니)

    [SerializeField] private Transform firePoint;
    [SerializeField] private PoolObjectData bombPoolSO;
    [SerializeField] private LayerMask targetLayer;

    private PlayerCharacter owner;

    public WeaponGimmickKey WeaponGimmickKey => WeaponGimmickKey.Bomb;

    public void OnEquip(PlayerCharacter owner)
    {
        this.owner = owner;

        owner.SetWeaponActive(false);
        owner.SetShieldActive(false);
        // TODO: 차후 애니메이션으로 무기 수납 + 폭탄 들어올리기 스크립트 추가.
        // 여기서 폭탄을 들고 있어야함.
    }

    public void OnUnequip()
    {
        owner.SetWeaponActive(true);
        owner.SetShieldActive(true);
    }

    public void OnUse()
    {
       
            ThrowBomb();
            // 여기서 폭탄을 던져야 하고, 폭탄은 일정 시간이 지난 후에 터지며, 이건
            // 폭탄 투사체에서 처리하면 됨.
        
    }

    public void ThrowBomb()
    {
        GameObject bomb = PoolManager.Instance.Get(bombPoolSO);
        if (bomb.TryGetComponent(out ProjectileProfileHolder holder)
            && bomb.TryGetComponent(out IBallisticProjectile ballistic))
        {
            Vector3 target = GetTargetPosition();
            ballistic.InitializeBallistics(target, holder.profile);
        }
    }

    private Vector3 GetTargetPosition()
    {
        return firePoint.position + firePoint.forward * 10f;
    }
}
