
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerAttack : MonoBehaviour
{
   
    public float attackRange = 2.5f;
    public Key attackKey = Key.E;
    public LayerMask enemyLayers = ~0;

    private void Update()
    {
        if (Keyboard.current != null &&
            Keyboard.current[attackKey].wasPressedThisFrame)
        {
            TryAttack();
        }
    }

    public void TryAttack()
    {
        Collider[] enemies = Physics.OverlapSphere(
            transform.position,
            attackRange,
            enemyLayers
        );

        foreach (Collider enemy in enemies)
        {
            OverworldEnemy overworldEnemy =
                enemy.GetComponentInParent<OverworldEnemy>();

            if (overworldEnemy != null)
            {
                overworldEnemy.StartBattle();
                return;
            }
        }

        Debug.Log("No enemy in range.");
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(
            transform.position,
            attackRange
        );
    }
}
