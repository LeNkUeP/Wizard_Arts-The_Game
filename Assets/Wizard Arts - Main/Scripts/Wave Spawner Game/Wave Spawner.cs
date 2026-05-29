using System.Collections;
using UnityEngine;

public class WaveSpawner : MonoBehaviour
{
    public EnemySpawner[] spawners;
    public GameObject enemies;

    public static int enemyGoldAmount = 10;
    public static int enemyCount = 0;
    public static int gold = 0;
    public static int currentWave = 0;

    public void startWave(int wave)
    {
        if(wave == 1)
        {
            StartWaveOne();
        }else if(wave == 2)
        {
            StartWaveTwo();
        }else if (wave == 3) {
            StartWaveThree();
        }else
        {
            StartWaveFour();
        }
    }

    public void StartWaveOne()
    {
        int[] enemyTypes = { 0, 0, 1 };
        ArrayList alreadyUsed = new ArrayList();
        for (int i = 0; i < 3; i++)
        {
            int randomSpawner = Random.Range(0, spawners.Length);
            if (!alreadyUsed.Contains(randomSpawner))
            {
                spawners[randomSpawner].SpawnEnemy(enemyTypes[i]);
                alreadyUsed.Add(randomSpawner);
            }
            else
            {
                i--;
            }
        }
        enemyCount = 3;
        currentWave = 1;
    }

    public void StartWaveTwo()
    {
        int[] enemyTypes = { 0, 0, 1, 1, 0 };
        ArrayList alreadyUsed = new ArrayList();
        for (int i = 0; i < 5; i++)
        {
            int randomSpawner = Random.Range(0, spawners.Length);
            if (!alreadyUsed.Contains(randomSpawner))
            {
                spawners[randomSpawner].SpawnEnemy(enemyTypes[i]);
                alreadyUsed.Add(randomSpawner);
            }
            else
            {
                i--;
            }
        }
        enemyCount = 5;
        currentWave = 2;
    }

    public void StartWaveThree()
    {
        int[] enemyTypes = { 0, 0, 1, 1, 1, 1 };
        ArrayList alreadyUsed = new ArrayList();
        for (int i = 0; i < 6; i++)
        {
            int randomSpawner = Random.Range(0, spawners.Length);
            if (!alreadyUsed.Contains(randomSpawner))
            {
                spawners[randomSpawner].SpawnEnemy(enemyTypes[i]);
                alreadyUsed.Add(randomSpawner);
            }
            else
            {
                i--;
            }
        }
        enemyCount = 6;
        currentWave = 3;
    }

    public void StartWaveFour()
    {
        int[] enemyTypes = { 1, 1, 1, 1, 1, 1, 1, 1 };
        for (int i = 0; i < spawners.Length; i++)
        {
            spawners[i].SpawnEnemy(enemyTypes[i]);
        }
        enemyCount = spawners.Length;
        currentWave = 4;
    }

    public static void DecreaseEnemyCount()
    {
        enemyCount--;
    }

    public static void IncreaseEarnedGold(int earnedGold)
    {
        gold += earnedGold;
    }

    public static void IncreaseEarnedGold()
    {
        gold += enemyGoldAmount + (enemyGoldAmount * (currentWave-1));
    }

    public static void ResetGold()
    {
        gold = 0;
    }

    public void Reset()
    {
        currentWave = 0;
        ResetGold();
        DestroyAllEnemies();
    }

    public void DestroyAllEnemies()
    {
        foreach (Transform child in enemies.transform)
        {
            if (child.GetComponent<Enemy>() != null)
            {
                child.GetComponent<Enemy>().Death();
            }
        }
        enemyCount = 0;
    }
}
