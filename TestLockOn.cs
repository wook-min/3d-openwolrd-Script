using UnityEngine;
using IObject;

public class TestLockOn : MonoBehaviour, ILockable
{
    public Transform LockPoint => transform;

    public bool IsLockable => true;
}
