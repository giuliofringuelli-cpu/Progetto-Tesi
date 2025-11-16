using UnityEngine;

public class GameObjectPrefab : MonoBehaviour
{
    public GameObject prefab;

    [Header("Random Scale Range")]
    [SerializeField] private Vector3 minScale = Vector3.one;
    [SerializeField] private Vector3 maxScale = Vector3.one;

    [Header("Random Rotation Range")]
    [SerializeField] private Vector3 minRotation = Vector3.zero;
    [SerializeField] private Vector3 maxRotation = Vector3.zero;

    public Vector3 GetMinScale()
    {
        return minScale;
    }

    public Vector3 GetMaxScale()
    {
        return maxScale;
    }

    public Vector3 GetMinRotation()
    {
        return minRotation;
    }

    public Vector3 GetMaxRotation()
    {
        return maxRotation;
    }
}
