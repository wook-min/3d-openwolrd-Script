using UnityEngine;

public class WaterTrigger : MonoBehaviour
{
    private void OnTriggerEnter(Collider other)
    {
        if (other.TryGetComponent<PlayerCharacter>(out var player))
        {
            if (player.GimmickManager.HasGimmick(GimmickKey.IceScuba))
            {
                // TODO: 수영 움직임 상태로 바꾸기.

            }
            else
            {
                // 플레이어 밀어내기
            }
        }
    }
}
