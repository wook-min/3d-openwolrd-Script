using UnityEngine;

public class PlayerCharacter : CharacterBase
{
    [SerializeField] private GimmickManager gimmickManager;
    public GimmickManager GimmickManager => gimmickManager;

    [SerializeField] private GameObject weaponObject;
    [SerializeField] private GameObject shieldObject;

    private PlayerMovement playerMovement;

    protected override void Awake()
    {
        base.Awake();
        gimmickManager.Init(this);
        playerMovement = GetComponent<PlayerMovement>();
    }

    protected override void Update()
    {
        base.Update();
        gimmickManager.UpdateGimmick();
    }

    public void SetWeaponActive(bool isActive)
    {
        if (weaponObject != null)
            weaponObject.SetActive(isActive);
    }

    public void SetShieldActive(bool isActive)
    {
        if (shieldObject != null)
            shieldObject.SetActive(isActive);
    }

    public override void PauseCharacter()
    {
        playerMovement.StopMovement();
    }

    public override void ResumeCharacter()
    {
        playerMovement.ResumeMovement();
    }


}
