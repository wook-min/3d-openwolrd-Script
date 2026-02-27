using UnityEngine;

public class ThunderBootsGimmickBehavior : MonoBehaviour, IGimmickBehavior
{
    // 전기 부츠
    // 착용 시 전기 상태이상에 면역
    // 획득 시 상호작용 키를 이용해 전기 기믹 활성화 가능
    // 사용 시 발을 구르며 전기 충격파 생성
    // 충격파는 발 밑부터 시작해 정해진 만큼 원으로 커지며 적을 마비시키고 전기 속성 공격을 함

    private CharacterBase player;
    [SerializeField] private PoolObjectData effectSO;
    

    public GimmickKey GimmickKey => GimmickKey.ThunderBoots;

    public void OnEquip(PlayerCharacter owner)
    {
        player = owner;

        player.ElementWeaknessSystem.AddImmunity(ElementType.Electric);
        // ui 활성화 필요
        // TODO: 플레이어 장비 프리팹 착용 시스템 작성 후 기믹 장비 외형 착용 추가
    }

    public float OnUse()
    {
        var effect = PoolManager.Instance.Get(effectSO);
        effect.transform.position = player.FootPoint.position;

        if (effect.TryGetComponent(out ThunderWave wave))
        {
            wave.Init(player);
        }

        // 발밑에서 시작하고 싶은데 transform.position은 중앙 기준 아닌지?
        return 5f;
    }

    public void OnUnequip()
    {
        if (player.ElementWeaknessSystem.IsImmuneTo(ElementType.Electric))
        {
            player.ElementWeaknessSystem.RemoveImmunity(ElementType.Electric);
        }
        
    }

}
