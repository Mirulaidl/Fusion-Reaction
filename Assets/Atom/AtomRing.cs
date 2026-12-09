using UnityEngine;

[RequireComponent(typeof(LineRenderer))]
public class AtomRing : MonoBehaviour
{
    public int segments = 50;
    public float radius = 2f;

    void Start()
    {
        LineRenderer line = GetComponent<LineRenderer>();
        line.positionCount = segments + 1;
        line.useWorldSpace = false;

        for (int i = 0; i <= segments; i++)
        {
            float angle = (float)i / segments * 2.0f * Mathf.PI;
            line.SetPosition(i, new Vector3(Mathf.Cos(angle) * radius, Mathf.Sin(angle) * radius, 0));
        }
    }
}
