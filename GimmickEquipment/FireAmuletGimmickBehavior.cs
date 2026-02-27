using UnityEngine;

public class FireAmuletGimmickBehavior : MonoBehaviour, IGimmickBehavior
{
    // 화염 아뮬렛 효과
    // 1. 착용 시 불 상태이상에 면역
    // + 가슴 부위에 목걸이 형태로 생성 및 착용
    // 2. 상호작용 키를 이용해 기믹 활성화 가능
    // 3. 사용 시 화염 보호막이 생성. 1회 공격을 막으며 적에게 화염 속성 공격과 반격 데미지.

    private CharacterBase player;
    [SerializeField] private PoolObjectData effectSO;

    public GimmickKey GimmickKey => GimmickKey.FireAmulet;

    public void OnEquip(PlayerCharacter owner)
    {
        player = owner;

        player.ElementWeaknessSystem.AddImmunity(ElementType.Fire);

        // TODO: 플레이어 장비 착용 시스템 구현 후 추가하기
    }

    public float OnUse()
    {
        var effect = PoolManager.Instance.Get(effectSO);
        effect.transform.position = player.transform.position;

        if (effect.TryGetComponent<FireAmuletShield>(out var shield))
        {
            shield.Init(player);
        }

        return 10f;
    }

    public void OnUnequip()
    {
        if (player.ElementWeaknessSystem.IsImmuneTo(ElementType.Fire))
        {
            player.ElementWeaknessSystem.RemoveImmunity(ElementType.Fire);
        }
    }

    
}
