using UnityEngine;
public class EnemyController : MonoBehaviour
{
    private bool _IsInDesperation;
    public bool IsInDesperation()
    {
        return _IsInDesperation;
    }
    public virtual void DesperationMode()
    {
        _IsInDesperation = true;
    }
    public virtual void DisableSelf()
    {
    }
    public virtual void EnableSelf()
    {
    }
}
