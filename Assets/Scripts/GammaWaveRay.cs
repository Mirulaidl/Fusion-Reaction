
using UnityEngine;

[RequireComponent(typeof(LineRenderer))]
public class GammaWaveRay : MonoBehaviour
{
    [Header("Wave Path")]
    [SerializeField] Transform startPoint;
    [SerializeField] Transform endPoint;

    [Header("Timeline Animation")]
    [Range(0f, 1f)]
    public float waveProgress = 0f;

    [Header("Wave Appearance")]
    [Min(0.001f)]
    public float waveAmplitude = 0.06f;

    [Min(1)]
    public int waveCycles = 12;

    [Range(0.05f, 1f)]
    public float waveLength = 0.35f;

    [Range(8, 200)]
    public int points = 100;

    [Header("Wave Motion")]
    public float waveSpeed = 12f;

    private LineRenderer line;

    void Awake()
    {
        line = GetComponent<LineRenderer>();

        line.useWorldSpace = true;
        line.positionCount = points;
    }

    void LateUpdate()
    {
        DrawWave();
    }

    void DrawWave()
    {
        if (line == null ||
            startPoint == null ||
            endPoint == null)
            return;

        if (waveProgress <= 0f)
        {
            line.enabled = false;
            return;
        }

        line.enabled = true;

        Vector3 start = startPoint.position;
        Vector3 end = endPoint.position;

        Vector3 path = end - start;
        float distance = path.magnitude;

        if (distance < 0.001f)
        {
            line.enabled = false;
            return;
        }

        Vector3 forward = path.normalized;

        // Find a perpendicular axis for the wave.
        Vector3 sideways = Vector3.Cross(
            forward,
            Vector3.up
        );

        if (sideways.sqrMagnitude < 0.001f)
        {
            sideways = Vector3.Cross(
                forward,
                Vector3.right
            );
        }

        sideways.Normalize();

        // Leading edge moves from 0 to 1.
        float head = Mathf.Clamp01(waveProgress);

        // The wave has a limited visible length.
        float tail = Mathf.Max(
            0f,
            head - waveLength
        );

        line.positionCount = points;

        for (int i = 0; i < points; i++)
        {
            float t = (float)i / (points - 1);

            float positionAlongPath =
                Mathf.Lerp(tail, head, t);

            Vector3 center =
                Vector3.Lerp(start, end, positionAlongPath);

            // Create a sine wave.
            float phase =
                positionAlongPath *
                Mathf.PI * 2f *
                waveCycles -
                Time.time * waveSpeed;

            float wave = Mathf.Sin(phase);

            // Taper at the two wave ends.
            float envelope =
                Mathf.Sin(t * Mathf.PI);

            Vector3 offset =
                sideways *
                wave *
                waveAmplitude *
                envelope;

            line.SetPosition(i, center + offset);
        }
    }

    public void ResetWave()
    {
        waveProgress = 0f;

        if (line != null)
            line.enabled = false;
    }

    void OnDisable()
    {
        ResetWave();
    }
}
