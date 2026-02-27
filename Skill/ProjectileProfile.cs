using UnityEngine;

// 탄토 계산용 스크립트
[CreateAssetMenu(menuName = "Projectile/ProjectileProfile")]
public class ProjectileProfile : ScriptableObject
{
    public float baseForce = 15f;
    public float sizeFactor = 1f; // 0.5f(가볍고 빠름) ~ 2.0f(무겁고 둔함)
    public float gravityMultiplier = 1f;
}
