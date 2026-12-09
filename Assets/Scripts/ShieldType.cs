
using UnityEngine;

public enum ShieldType
{
    Paper,
    Aluminium,
    Lead
}

public class ShieldBlock : MonoBehaviour
{
    [Header("Shield Material")]
    public ShieldType shieldType;
}
