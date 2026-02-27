using UnityEngine;

public interface IBallisticProjectile
{
    public void InitializeBallistics(Vector3 target, ProjectileProfile profile);
}
