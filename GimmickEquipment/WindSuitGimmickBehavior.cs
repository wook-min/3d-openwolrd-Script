using UnityEngine;

public class WindSuitGimmickBehavior : MonoBehaviour, IGimmickBehavior
{
    private CharacterBase player;
    // 플레이어 앞에 소환될 windwall 거리
    [SerializeField] private float distance = 1f;
    [SerializeField] private PoolObjectData windWall;

    public GimmickKey GimmickKey => GimmickKey.WindSuit;

    public void OnEquip(PlayerCharacter owner)
    {
        this.player = owner;

        player.ElementWeaknessSystem.AddImmunity(ElementType.Wind);

    }

    public float OnUse()
    {
        var windWallGO = PoolManager.Instance.Get(windWall);
        windWallGO.transform.position = transform.position + distance * Vector3.forward;

        if (TryGetComponent<WindWall>(out var windwall))
        {
            windwall.Init(player);
        }

        return 10f;
    }

    public void OnUnequip()
    {
        player.ElementWeaknessSystem.RemoveImmunity(ElementType.Wind);
    }

    
}
