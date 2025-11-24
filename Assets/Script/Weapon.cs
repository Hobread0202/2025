using UnityEditor.Experimental.GraphView;
using UnityEngine;

public class Weapon : MonoBehaviour
{

    public void Shoot(Vector2 playerDirection)
    {
        GameObject bullet = ObjectPoolManager.Instance.GetBullet();

        if (bullet == null)
        {
            return;
        }

        bullet.transform.position = gameObject.transform.position;
    }
}
