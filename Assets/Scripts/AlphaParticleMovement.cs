
using UnityEngine;

public class AlphaParticleMovement : MonoBehaviour
{
    private Vector3 direction;
    private float speed;
    private float lifetime;
    private float timer;

    private bool initialized;

    public void Initialize(
        Vector3 travelDirection,
        float travelSpeed,
        float duration)
    {
        direction = travelDirection.normalized;
        speed = travelSpeed;
        lifetime = duration;

        timer = 0f;
        initialized = true;
    }

    void Update()
    {
        if (!initialized)
            return;

        transform.position +=
            direction * speed * Time.deltaTime;

        timer += Time.deltaTime;

        if (timer >= lifetime)
            Destroy(gameObject);
    }
}
