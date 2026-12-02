using UnityEngine;
using DG.Tweening;
public class MovingObstacle : MonoBehaviour
{
    [SerializeField] private Vector3 movement = new Vector3(0, 10f, 0);
    [SerializeField] private float duration = 2f;
    [SerializeField] private float delay = 0f;


    void Start()
    {
        transform.DOLocalMove(transform.localPosition + movement, duration)
            .SetEase(Ease.InOutSine)
            .SetLoops(-1, LoopType.Yoyo)
            .SetDelay(Random.Range(1F,2F));
    }

    private void OnDestroy()
    {
        transform.DOKill();
    }

}
