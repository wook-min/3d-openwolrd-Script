using UnityEngine;

public static class BallisticUtility
{
    /// <summary>
    /// 포물선 궤적으로 목표 지점까지 도달할 수 있는 초기 속도를 계산합니다.
    /// </summary>
    /// <param name="startPos">발사 지점</param>
    /// <param name="targetPos">도달할 목표 지점</param>
    /// <param name="launchSpeed">초기 속도(세기)</param>
    /// <param name="launchVelocity">계산된 발사 벡터</param>
    /// <returns>성공 시 true, 도달 불가능한 궤도면 false</returns>
    
    public static bool CalculateVelocity
        (
            Vector3 startPos,
            Vector3 targetPos,
            float launchSpeed,
            out Vector3 launchVelocity
        )
    {
        launchVelocity = Vector3.zero;
        Vector3 toTarget = targetPos - startPos;
        Vector3 toTargetXZ = new Vector3(toTarget.x, 0f, toTarget.z);

        float distanceXZ = toTargetXZ.magnitude;
        float yOffset = toTarget.y;
        float gravity = Mathf.Abs(Physics.gravity.y);

        float speedSquared = launchSpeed * launchSpeed;
        float discriminant = speedSquared * speedSquared
            - gravity * (gravity * distanceXZ * distanceXZ + 2 * yOffset * speedSquared);

        if (discriminant < 0f)
            return false;

        float sqrt = Mathf.Sqrt(discriminant);

        float angle = Mathf.Atan((speedSquared - sqrt) / (gravity * distanceXZ));

        Vector3 directionXZ = toTargetXZ.normalized;
        Vector3 launchDir = Quaternion.AngleAxis(Mathf.Rad2Deg * angle,
            Vector3.Cross(directionXZ, Vector3.up)) * directionXZ;

        launchVelocity = launchDir * launchSpeed;
        return true;
    }
}
