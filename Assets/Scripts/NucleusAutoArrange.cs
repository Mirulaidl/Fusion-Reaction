
using System.Collections.Generic;
using UnityEngine;

public class NucleusAutoArrange : MonoBehaviour
{
    [Header("Particle Arrangement")]
    [Min(0.001f)]
    [SerializeField] float particleDiameter = 0.2f;

    [Range(1f, 1.5f)]
    [SerializeField] float spacingMultiplier = 1.0f;

    [Header("Random Distribution")]
    [SerializeField] int randomSeed = 42;

    [ContextMenu("Arrange Nucleus")]
    public void ArrangeNucleus()
    {
        // Collect only direct children with meshes.
        List<Transform> particles = new List<Transform>();

        foreach (Transform child in transform)
        {
            if (child.GetComponent<MeshFilter>() != null)
                particles.Add(child);
        }

        int count = particles.Count;

        if (count == 0)
        {
            Debug.LogWarning(
                "No particle spheres found under Nucleons."
            );
            return;
        }

        // Face-centred cubic packing:
        // Even parity creates regularly packed sphere centres.
        float spacing =
            particleDiameter * spacingMultiplier
            / Mathf.Sqrt(2f);

        int range = Mathf.CeilToInt(
            Mathf.Pow(count * 2f, 1f / 3f)
        ) + 5;

        List<Vector3> positions = new List<Vector3>();

        for (int x = -range; x <= range; x++)
        {
            for (int y = -range; y <= range; y++)
            {
                for (int z = -range; z <= range; z++)
                {
                    if (((x + y + z) & 1) != 0)
                        continue;

                    positions.Add(
                        new Vector3(x, y, z) * spacing
                    );
                }
            }
        }

        // Fill the closest positions first,
        // producing a compact, roughly spherical cluster.
        positions.Sort((a, b) =>
            a.sqrMagnitude.CompareTo(b.sqrMagnitude)
        );

        // Randomize which coloured particle goes where.
        System.Random random = new System.Random(randomSeed);

        for (int i = count - 1; i > 0; i--)
        {
            int j = random.Next(i + 1);

            Transform temp = particles[i];
            particles[i] = particles[j];
            particles[j] = temp;
        }

        // Record positions so Ctrl+Z can undo the operation.
#if UNITY_EDITOR
        foreach (Transform particle in particles)
        {
            UnityEditor.Undo.RecordObject(
                particle,
                "Arrange Nucleus"
            );
        }
#endif

        for (int i = 0; i < count; i++)
        {
            particles[i].localPosition = positions[i];

#if UNITY_EDITOR
            UnityEditor.PrefabUtility
                .RecordPrefabInstancePropertyModifications(
                    particles[i]
                );
#endif
        }

        Debug.Log(
            "Arranged " + count +
            " particles into a compact nucleus."
        );
    }
}
