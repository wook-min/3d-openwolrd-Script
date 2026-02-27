using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GimmickManager : SingletonBase<GimmickManager>
{
    // FireAmulet 등 유틸리티 기믹
    private Dictionary<GimmickKey, IGimmickBehavior> gimmicks = new(5);
    public IReadOnlyDictionary<GimmickKey, IGimmickBehavior> Gimmicks => gimmicks;

    // Bow, Bomb 등 착용하고 사용하는 기믹
    private Dictionary<WeaponGimmickKey, IWeaponGimmickBehavior> weaponGimmicks = new(2);
    public IReadOnlyDictionary<WeaponGimmickKey, IWeaponGimmickBehavior> WeaponGimmciks => weaponGimmicks;

    private IGimmickBehavior currentGimmick;
    private IWeaponGimmickBehavior currentWeaponGimmick;

    private PlayerCharacter owner;

    private bool isGimmickOnCooldown = false;
    private float currentCooldown = 0f;

    // 아이템을 얻을때 이닛 호출하기.
    public void Init(PlayerCharacter owner)
    {
        this.owner = owner;
        gimmicks.Clear();
        weaponGimmicks.Clear();

        foreach (var g in GetComponentsInChildren<IGimmickBehavior>(true))
        {
            gimmicks[g.GimmickKey] = g;
        }

        foreach (var g in GetComponentsInChildren<IWeaponGimmickBehavior>(true))
        {
            weaponGimmicks[g.WeaponGimmickKey] = g;
        }
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyboardManager.Instance.GetKey(KeyboardManager.WeaponGimmickUse)))
        {

        }

        if (Input.GetKeyDown(KeyboardManager.Instance.GetKey(KeyboardManager.WeaponGimmickChange)))
        {
            ChangeWeaponGimmick();
        }

        if (Input.GetKeyDown(KeyboardManager.Instance.GetKey(KeyboardManager.GimmickUse)))
        {
            TryUseGimmick();
        }
    }

    #region 유틸 기믹용
    public void Equip(GimmickKey key)
    {
        currentGimmick?.OnUnequip();

        if (gimmicks.TryGetValue(key, out var gimmick))
        {
            currentGimmick = gimmick;
            gimmick.OnEquip(owner);
        }
        else
        {
            DebugLogger.Warn($"[GimmickManager] 기믹 키 {key}를 찾을 수 없음");
        }
    }

    public void UpdateGimmick()
    {
        currentGimmick?.OnUse();
    }

    public bool HasGimmick(GimmickKey key)
    {
        return gimmicks.ContainsKey(key);
    }

    private void TryUseGimmick()
    {
        if (isGimmickOnCooldown) return;
        if (currentGimmick == null) return;

        float cooldown = currentGimmick.OnUse();
        if (cooldown > 0f)
        {
            StartCoroutine(GimmickCooldownRoutine(cooldown));
        }
    }

    private IEnumerator GimmickCooldownRoutine(float cooldown)
    {
        isGimmickOnCooldown = true;
        currentCooldown = cooldown;

        // TODO: 플레이어 ui 통합해서 추가하기

        float elapsed = 0f;
        while (elapsed < cooldown)
        {
            elapsed += Time.deltaTime;
            // gimmickUI.UpdateCooldown(elapsed / cooldown);
            yield return null;
        }

        // gimmickUI.EndCooldown();
        isGimmickOnCooldown = false;
    }

    #endregion

    #region 웨폰기믹용
    public void WeaponEquip(WeaponGimmickKey key)
    {
        currentWeaponGimmick?.OnUnequip();

        if (weaponGimmicks.TryGetValue(key, out var gimmick))
        {
            currentWeaponGimmick = gimmick;
            gimmick.OnEquip(owner);
        }
        else
        {
            DebugLogger.Warn($"[GimmickManager] 기믹 키 {key}를 찾을 수 없음");
        }
    }
    public void UpdateWeaponGimmick()
    {
        currentWeaponGimmick?.OnUse();
    }

    public bool HasWeaponGimmick(WeaponGimmickKey key)
    {
        return weaponGimmicks.ContainsKey(key);
    }

    public void ChangeWeaponGimmick()
    {
        if (weaponGimmicks.Count == 2)
        {
            if (currentWeaponGimmick.WeaponGimmickKey == WeaponGimmickKey.Bow)
            {
                WeaponEquip(WeaponGimmickKey.Bomb);
            }
            else
            {
                WeaponEquip(WeaponGimmickKey.Bow);
            }
        }
        else
        {
            DebugLogger.Warn($"[GimmckManager] WeaponGimmick 개수가 1개 이하입니다.");
            return;
        }
    }
    #endregion
}
