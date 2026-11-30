using DG.Tweening;
using UnityEngine;

public class BackgroundPulse : MonoBehaviour
{
    [SerializeField] private Color colorA = new Color(0.02f, 0.02f, 0.10f);
    [SerializeField] private Color colorB = new Color(0.10f, 0.03f, 0.20f);
    [SerializeField] private float duration = 6f;

    void Start()
    {
        Camera cam = GetComponent<Camera>();
        cam.clearFlags = CameraClearFlags.SolidColor;
        cam.backgroundColor = colorA;

        cam.DOColor(colorB, duration)
            .SetEase(Ease.InOutSine)
            .SetLoops(-1, LoopType.Yoyo)
            .SetLink(gameObject);
    }
}