using UnityEngine;

public class ArrowProjectile : MonoBehaviour
{
    [SerializeField] private float lifeTime = 5f;
    [SerializeField] private Transform trailVFXAnchor;

    private ElementArrowDataSO arrowDataSO;
    private GameObject trailVFXInstance;
    private DamageData damageData;

    private AudioSource source;

    private bool isDespawned = false;

    private void OnEnable()
    {
        isDespawned = false;
        Invoke(nameof(Despawn), lifeTime);
    }

    private void OnDisable()
    {
        CancelInvoke();
    }

    public void Initialize(ElementArrowDataSO data, CharacterBase attacker)
    {
        arrowDataSO = data;

        damageData = new DamageData()
        {
            amount = data.damage,
            element = data.elementType,
            attacker = attacker,
            sourceType = DamageSourceType.Ranged,
            ignoreDefense = false
        };

        source = SoundManager.Instance.PlaySound(arrowDataSO.arrowSound,
            gameObject.transform.position);
        source.transform.parent = gameObject.transform;

        if (arrowDataSO.arrowTrailVFX != null && trailVFXAnchor != null)
        {
            var obj = PoolManager.Instance.Get(arrowDataSO.arrowTrailVFX);
            obj.transform.SetParent(trailVFXAnchor);
            obj.transform.localPosition = Vector3.zero;
            obj.transform.localRotation = Quaternion.identity;
            trailVFXInstance = obj;
        }
    }

    private void OnCollisionEnter(Collision other)
    {
        if (string.IsNullOrEmpty(other.collider.tag) == false)
        {
            damageData.hitPoint = other.collider.tag switch
            {
                "Head" => HitArea.Head,
                "Body" => HitArea.Body,
                "Limbs" => HitArea.Limbs,
                _ => HitArea.Body
            };
        }
        else
        {
            damageData.hitPoint = HitArea.Body;
        }

        if (other.collider.TryGetComponent<IArrowReactive>(out var reactive))
        {
            reactive.OnArrowHit(damageData);
        }

        if (arrowDataSO.tipVFX != null)
        {
            var obj = PoolManager.Instance.Get(arrowDataSO.tipVFX);
            obj.transform.position = other.GetContact(0).point;
            obj.transform.rotation = transform.rotation;

            if (obj.TryGetComponent(out EffectComponent effect))
            {
                effect.InitEffect(arrowDataSO.tipVFX);
            }
        }

        if (trailVFXInstance != null)
        {
            PoolManager.Instance.ReturnToPool(trailVFXInstance);
            trailVFXInstance = null;
        }

        Despawn();
    }

    private void Despawn()
    {
        if (isDespawned) return;
        isDespawned = true;

        if (source != null)
        {
            SoundManager.Instance.StopSound(source);
        }
            
        PoolManager.Instance.ReturnToPool(gameObject);
    }
}
