using UnityEngine;

public class EnemyAnimationEvents : MonoBehaviour
{
    private EnemyController enemy;

    private void Awake()
    {
        enemy = GetComponentInParent<EnemyController>();
    }

    public void AttackHit()
    {
        if (enemy != null)
        {
            enemy.DealDamage();
        }
    }

  
}
