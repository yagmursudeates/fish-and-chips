using UnityEngine;

public class Collectable : MonoBehaviour
{
    [SerializeField] public bool isRefreshment;
    public void CollectCollectable()
    {
        Destroy(gameObject);
    }
}
