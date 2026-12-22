using System.Collections;
using UnityEngine;

public class Entity_VFX : MonoBehaviour
{

    private SpriteRenderer sr;

    [Header("On Damage VFX Details")]
    [SerializeField] private Material onDamageMaterial;
    [SerializeField] private float VFXDuration = 0.2f;
    private Material originalMaterial;
    private Coroutine onDamageVFXCourutine;

    private void Awake()
    {
        sr = GetComponentInChildren<SpriteRenderer>();
        originalMaterial = sr.material;
    }

    private IEnumerator OnDamageVFXCo()
    {
        sr.material = onDamageMaterial;

        yield return new WaitForSeconds(VFXDuration);

        sr.material = originalMaterial;
    }

    public void PlayOnDamageVFX()
    {

        if(onDamageVFXCourutine != null)
            StopCoroutine(onDamageVFXCourutine);

        onDamageVFXCourutine = StartCoroutine(OnDamageVFXCo());
    }


}
