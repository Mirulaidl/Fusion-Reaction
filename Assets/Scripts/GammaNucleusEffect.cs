
using System.Collections.Generic;
using UnityEngine;

public class GammaNucleusEffects : MonoBehaviour
{
    [Header("Timeline Animation Values")]
    [Range(0f, 0.1f)]
    public float shakeStrength = 0.005f;

    [Range(0f, 40f)]
    public float shakeSpeed = 12f;

    [Range(0f, 10f)]
    public float emissionStrength = 0f;

    [Header("Shake Settings")]
    [SerializeField] Transform[] nucleons;

    [Header("Emission Settings")]
    [SerializeField] Renderer[] glowingRenderers;

    [ColorUsage(true, true)]
    [SerializeField] Color glowColor = Color.yellow;

    private Vector3[] originalPositions;
    private Vector3[] noiseSeeds;

    private MaterialPropertyBlock propertyBlock;

    private static readonly int EmissionColorID =
        Shader.PropertyToID("_EmissionColor");

    void Awake()
    {
        originalPositions = new Vector3[nucleons.Length];
        noiseSeeds = new Vector3[nucleons.Length];

        for (int i = 0; i < nucleons.Length; i++)
        {
            if (nucleons[i] == null)
                continue;

            originalPositions[i] =
                nucleons[i].localPosition;

            noiseSeeds[i] = new Vector3(
                Random.Range(0f, 1000f),
                Random.Range(0f, 1000f),
                Random.Range(0f, 1000f)
            );
        }

        propertyBlock = new MaterialPropertyBlock();
    }

    void LateUpdate()
    {
        UpdateVibration();
        UpdateEmission();
    }

    void UpdateVibration()
    {
        float t = Time.time * shakeSpeed;

        for (int i = 0; i < nucleons.Length; i++)
        {
            Transform particle = nucleons[i];

            if (particle == null)
                continue;

            Vector3 noise = new Vector3(
                Mathf.PerlinNoise(
                    noiseSeeds[i].x, t
                ) * 2f - 1f,

                Mathf.PerlinNoise(
                    noiseSeeds[i].y, t
                ) * 2f - 1f,

                Mathf.PerlinNoise(
                    noiseSeeds[i].z, t
                ) * 2f - 1f
            );

            particle.localPosition =
                originalPositions[i] +
                noise * shakeStrength;
        }
    }

    void UpdateEmission()
    {
        if (propertyBlock == null)
            return;

        Color emission =
            glowColor * Mathf.Max(0f, emissionStrength);

        foreach (Renderer renderer in glowingRenderers)
        {
            if (renderer == null)
                continue;

            renderer.GetPropertyBlock(propertyBlock);

            propertyBlock.SetColor(
                EmissionColorID,
                emission
            );

            renderer.SetPropertyBlock(propertyBlock);
        }
    }

    public void ResetEffects()
    {
        shakeStrength = 0f;
        emissionStrength = 0f;

        RestorePositions();
        UpdateEmission();
    }

    void RestorePositions()
    {
        if (originalPositions == null)
            return;

        for (int i = 0; i < nucleons.Length; i++)
        {
            if (nucleons[i] != null)
            {
                nucleons[i].localPosition =
                    originalPositions[i];
            }
        }
    }

    void OnDisable()
    {
        RestorePositions();

        emissionStrength = 0f;
        UpdateEmission();
    }
}
