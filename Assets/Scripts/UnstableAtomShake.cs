
using System.Collections.Generic;
using UnityEngine;

public class UnstableAtomShake : MonoBehaviour
{
    [Header("Protons and Neutrons")]
    [SerializeField] List<Transform> particles =
        new List<Transform>();

    [Header("Shake Settings")]
    [SerializeField] float shakeAmount = 0.015f;
    [SerializeField] float shakeSpeed = 12f;
    [SerializeField] bool enableShake = true;

    Vector3[] originalPositions;
    Vector3[] randomOffsets;

    void Start()
    {
        int count = particles.Count;

        originalPositions = new Vector3[count];
        randomOffsets = new Vector3[count];

        for (int i = 0; i < count; i++)
        {
            if (particles[i] == null)
                continue;

            originalPositions[i] =
                particles[i].localPosition;

            // Different motion for each particle.
            randomOffsets[i] = new Vector3(
                Random.Range(0f, 100f),
                Random.Range(0f, 100f),
                Random.Range(0f, 100f)
            );
        }
    }

    void Update()
    {
        if (!enableShake)
            return;

        float time = Time.time * shakeSpeed;

        for (int i = 0; i < particles.Count; i++)
        {
            if (particles[i] == null)
                continue;

            Vector3 offset = new Vector3(
                Mathf.PerlinNoise(
                    randomOffsets[i].x, time
                ) * 2f - 1f,

                Mathf.PerlinNoise(
                    randomOffsets[i].y, time
                ) * 2f - 1f,

                Mathf.PerlinNoise(
                    randomOffsets[i].z, time
                ) * 2f - 1f
            );

            particles[i].localPosition =
                originalPositions[i] +
                offset * shakeAmount;
        }
    }

    public void SetShake(bool value)
    {
        enableShake = value;

        if (!enableShake)
            ResetPositions();
    }

    void ResetPositions()
    {
        if (originalPositions == null)
            return;

        for (int i = 0; i < particles.Count; i++)
        {
            if (particles[i] != null)
            {
                particles[i].localPosition =
                    originalPositions[i];
            }
        }
    }

    void OnDisable()
    {
        ResetPositions();
    }
}
