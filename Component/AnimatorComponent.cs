using UnityEditor.ShaderGraph.Internal;
using UnityEngine;

public abstract class AnimatorComponent : MonoBehaviour
{
    [SerializeField] protected CharacterComponent hub;
    [SerializeField] protected Animator animator;

    public Animator Raw => animator;

    private void Awake()
    {
        if (!NullCheck.TryGetInParent(gameObject, out hub)) return;
        if (!NullCheck.TryGetInParent(gameObject, out animator)) return;
    }
}
