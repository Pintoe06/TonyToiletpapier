using System.Collections;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

public class MinimalEnemyPatrolTest
{
    [UnityTest]
    public IEnumerator TestEnemyMovement()
    {
        var container = new GameObject("Container");
        var enemy = new GameObject("Enemy");
        enemy.transform.SetParent(container.transform);
        var animator = enemy.AddComponent<Animator>();

        var patrolType = System.Type.GetType("EnemyPatrol, Assembly-CSharp");
        if (patrolType == null)
        {
            Debug.LogError("EnemyPatrol type niet gevonden! Controleer namespace.");
            yield break;
        }

        var patrol = container.AddComponent(patrolType) as MonoBehaviour;

        patrolType.GetField("enemy", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)
            .SetValue(patrol, enemy.transform);
        patrolType.GetField("leftEdge", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)
            .SetValue(patrol, new GameObject("LeftEdge").transform);
        patrolType.GetField("righttEdge", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)
            .SetValue(patrol, new GameObject("RightEdge").transform);
        patrolType.GetField("anim", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)
            .SetValue(patrol, animator);

        // Test uitvoeren
        var startPos = enemy.transform.position;
        yield return null;

        // Controleren
        Assert.AreNotEqual(startPos, enemy.transform.position, "Enemy zou moeten bewegen");

        // Opruimen
        GameObject.DestroyImmediate(container);
    }
}