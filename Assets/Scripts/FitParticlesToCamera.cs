using UnityEngine;

[RequireComponent(typeof(ParticleSystem))]
public class FitParticlesToCamera : MonoBehaviour
{
    [SerializeField] private Camera cam;
    [SerializeField] private float margin = 1.05f;   // un 5% extra para que no se vean los bordes

    void Start()
    {
        if (cam == null) cam = Camera.main;
        Fit();
    }

    private void Fit()
    {
        float height;

        if (cam.orthographic)
        {
            height = cam.orthographicSize * 2f;
        }
        else
        {
            float distance = Mathf.Abs(transform.position.z - cam.transform.position.z);
            height = 2f * distance * Mathf.Tan(cam.fieldOfView * 0.5f * Mathf.Deg2Rad);
        }

        float width = height * cam.aspect;

        ParticleSystem ps = GetComponent<ParticleSystem>();
        ps.Stop();
        ps.Clear();

        var shape = ps.shape;
        shape.shapeType = ParticleSystemShapeType.Box;
        shape.rotation = Vector3.zero;
        shape.scale = new Vector3(width * margin, height * margin, 0f);

        // Centra el sistema delante de la cámara
        transform.position = new Vector3(cam.transform.position.x, cam.transform.position.y, transform.position.z);

        ps.Play();
    }
}