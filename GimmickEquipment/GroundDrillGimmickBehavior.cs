using UnityEngine;

public class GroundDrillGimmickBehavior : MonoBehaviour, IGimmickBehavior
{
    // 착용 시 대지 상태이상에 면역
    // 장비 획득 시 상호작용 키를 이용해 대지 기믹 활성화 가능
    // 사용 시 드릴로 전방 공격. 해당 공격 시 특정 몬스터의 외피 벗기기(보스 포함) 가 가능해짐


    private CharacterBase player;

    public GimmickKey GimmickKey => GimmickKey.GroundDrill;

    [SerializeField] private float drillCooldown = 5f;
    [SerializeField] private float drillRange = 3f;
    [SerializeField] private float drillDamage = 50f;
    [SerializeField] private PoolObjectData drillEffectPrefab;

    public void OnEquip(PlayerCharacter owner)
    {
        this.player = owner;

        player.ElementWeaknessSystem.AddImmunity(ElementType.Earth);
    }

    public float OnUse()
    {
        DrillAttack();

        return drillCooldown;
    }

    public void OnUnequip()
    {
        player.ElementWeaknessSystem.RemoveImmunity(ElementType.Earth);
    }

    private void DrillAttack()
    {
        if (drillEffectPrefab != null)
        {
            var effectPrefab = PoolManager.Instance.Get(drillEffectPrefab);
            effectPrefab.transform.position = player.transform.position + player.transform.forward;
        }

        Vector3 origin = player.transform.position;
        Vector3 direction = player.transform.forward;

        if (Physics.SphereCast(origin, 0.5f, direction, out RaycastHit hit, drillRange))
        {
            if (hit.collider.TryGetComponent<CharacterBase>(out var enemy))
            {
                DamageData data = new DamageData()
                {
                    amount = drillDamage,
                    element = ElementType.Earth,
                    attacker = player,
                    sourceType = DamageSourceType.StatusEffect,
                    ignoreDefense = false
                };
                enemy.TakeDamage(enemy.CalculateDamage(data));

                // TODO: 적 상세 구현 후 추가하기(부위 파괴 시스템)
            }
        }
    }
}
