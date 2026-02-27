using System.Collections;
using UnityEngine;

public class IceScubaGimmickBehavior : MonoBehaviour, IGimmickBehavior
{
    // 아이스 스쿠버의 효과
    // 1. Ice 속성에 면역 o
    // 2. 착용 시 머리에 스쿠버 장비 착용 상태.
    // 3. 빙하 지대나 다른 지대에 가끔 존재하는 물 속에 들어가 수영 가능
    // (스쿠버 장비가 없다면 들어가기 불가)
    // 4. 활과 폭탄에 얼음 속성 인챈트가 가능해지며, 착용 시 냉기가 필요한 기믹들에 냉기 제공 가능
    // ex) 불이 붙은 곳을 끄기, 과열된 기계 식혀서 가동하기, 냉기 게이지가 필요한 곳에 냉기 주입 등

    private CharacterBase player;
    [SerializeField] private PoolObjectData effectSO; 

    public GimmickKey GimmickKey => GimmickKey.IceScuba;

    public void OnEquip(PlayerCharacter owner)
    {
        player = owner;

        player.ElementWeaknessSystem.AddImmunity(ElementType.Ice);

        // TODO: 플레이어 장비 착용 시스템 구현 후 추가하기
    }

    public float OnUse()
    {
        var effect = PoolManager.Instance.Get(effectSO);
        effect.transform.position = player.transform.position;

        if (effect.TryGetComponent<IceScubaShield>(out var shield))
        {
            shield.Init(player);
        }

        return 10f;
    }

    public void OnUnequip()
    {
        if (player.ElementWeaknessSystem.IsImmuneTo(ElementType.Ice))
        {
            player.ElementWeaknessSystem.RemoveImmunity(ElementType.Ice);
        }
        
    }
}
