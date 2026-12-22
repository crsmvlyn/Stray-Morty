using System.Collections;
using UnityEngine;

public class PortalAnim : MonoBehaviour
{
    [SerializeField] private float firstAnim = 0.4145565f;
    [SerializeField] private float secondAnim = 0.3886468f;
    [SerializeField] private float thirdAnim = 0.3643563f;
    [SerializeField] private float fourthAnim = 0.39f;
    [SerializeField] private float interval = 0.15f;
    [SerializeField] private Transform animTransform;

    private Coroutine animationCoroutine;

    private void Awake()
    {
        if (animTransform == null)
            animTransform = transform;
    }

    private void OnEnable()
    {
        animationCoroutine = StartCoroutine(Animate());
    }

    private void OnDisable()
    {
        if (animationCoroutine != null)
        {
            StopCoroutine(animationCoroutine);
            animationCoroutine = null;
        }
    }

    private IEnumerator Animate()
    {
        float[] scales = { firstAnim, secondAnim, thirdAnim, fourthAnim };
        int index = 0;

        while (true)
        {
            animTransform.localScale = Vector3.one * scales[index];
            index = (index + 1) % scales.Length;

            yield return new WaitForSeconds(interval);
        }
    }
}
