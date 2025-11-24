using UnityEngine;

public class BreakObjectReceiver : MonoBehaviour
{
    public void Break()
    {
        Destroy(gameObject);
    }
}
