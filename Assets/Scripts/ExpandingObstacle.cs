using UnityEngine;
using DG.Tweening;

public class ExpandingObstacle : MonoBehaviour
{
    [SerializeField] private float targetScale = 2f;
    [SerializeField] private float expandDuration = 1f;
    [SerializeField] private float shrinkDuration = 1f;
    [SerializeField] private float pauseExpanded = 0.5f;
    [SerializeField] private float pauseNormal = 0.5f;

    void Start()
    {
        Vector3 originalScale = transform.localScale;

        Sequence seq = DOTween.Sequence();
        seq.Append(transform.DOScale(originalScale * targetScale, expandDuration).SetEase(Ease.OutQuad));
        seq.AppendInterval(pauseExpanded);
        seq.Append(transform.DOScale(originalScale, shrinkDuration).SetEase(Ease.InQuad));
        seq.AppendInterval(pauseNormal);
        seq.SetLoops(-1, LoopType.Restart);
        seq.SetLink(gameObject);
    }
}