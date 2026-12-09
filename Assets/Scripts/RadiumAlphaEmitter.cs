
using UnityEngine;

public class RadiumAlphaEmitter : MonoBehaviour
{
    [Header("Alpha Particle Prefab")]
    [SerializeField] GameObject alphaPrefab;

    [Header("Spawn Point")]
    [SerializeField] Transform spawnPoint;

    [Header("Emission")]
    [SerializeField] float minInterval = 0.6f;
    [SerializeField] float maxInterval = 1.8f;
    [SerializeField] float particleSpeed = 1.5f;
    [SerializeField] float particleLifetime = 4f;

    [Header("Debug")]
    [SerializeField] bool showSpawnGizmo = true;

    private float emissionTimer;

    void Start()
    {
        ScheduleNextEmission();
    }

    void Update()
    {
        emissionTimer -= Time.deltaTime;

        if (emissionTimer <= 0f)
        {
            EmitAlpha();
            ScheduleNextEmission();
        }
    }

    void ScheduleNextEmission()
    {
        emissionTimer = Random.Range(
            Mathf.Max(0.05f, minInterval),
            Mathf.Max(0.05f, maxInterval)
        );
    }

    public void EmitAlpha()
    {
        if (alphaPrefab == null || spawnPoint == null)
            return;

        // Random direction in 3D space.
        Vector3 randomDirection = Random.onUnitSphere;

        // Spawn EXACTLY at the spawn point.
        Vector3 spawnPosition = spawnPoint.position;

        GameObject alpha = Instantiate(
            alphaPrefab,
            spawnPosition,
            Quaternion.identity
        );

        Debug.Log(
        "SpawnPoint Position: " + spawnPoint.position +
        " | Alpha Root Position: " + alpha.transform.position
    );

    Debug.DrawLine(
        spawnPoint.position,
        alpha.transform.position,
        Color.yellow,
        3f
    );

        // Prevent inherited scale from a parent.
        alpha.transform.SetParent(null);

        // Ensure position is exact.
        alpha.transform.position = spawnPosition;

        AlphaParticleMovement movement =
            alpha.GetComponent<AlphaParticleMovement>();

        if (movement != null)
        {
            movement.Initialize(
                randomDirection,
                particleSpeed,
                particleLifetime
            );
        }
        else
        {
            Debug.LogWarning(
                "AlphaParticleMovement script missing!"
            );

            Destroy(alpha, particleLifetime);
        }
    }

    void OnDrawGizmos()
    {
        if (!showSpawnGizmo || spawnPoint == null)
            return;

        Gizmos.color = Color.green;

        Gizmos.DrawWireSphere(
            spawnPoint.position,
            0.05f
        );
    }
}
