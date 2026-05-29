using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

public class EnemySpawner : MonoBehaviour
{
    public GameObject[] enemies;
    public GameObject enemyContainer;
    public Transform target;
    public Transform spawnPoint;
    public Transform endPoint;
    public float startSpeed = 4f;

    public void SpawnEnemy(int enemyType)
    {
        StartCoroutine(Spawn(enemyType));
    }

    private void activateEnemy(GameObject enemy)
    {
        enemy.GetComponentInChildren<Animator>().SetBool("isWalking", false);
        enemy.GetComponent<NavMeshAgent>().enabled = true;
        enemy.GetComponent<Enemy>().enabled = true;
        enemy.GetComponent<Enemy>().target = target;
        enemy.GetComponent<CapsuleCollider>().enabled = true;
    }

    private IEnumerator Spawn(int enemyType)
    {
        yield return new WaitForFixedUpdate();
        GameObject enemy = Instantiate(this.enemies[enemyType], this.spawnPoint.position, this.spawnPoint.rotation);
        enemy.GetComponentInChildren<Animator>().SetBool("isWalking", true);
        enemy.transform.SetParent(enemyContainer.transform);
        while (enemy.transform.position != endPoint.position)
        {
            enemy.transform.position = Vector3.MoveTowards(enemy.transform.position, endPoint.position, startSpeed);

            yield return new WaitForFixedUpdate();
        }
        activateEnemy(enemy);
    }
}
