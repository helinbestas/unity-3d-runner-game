using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SocialPlatforms;

public class CarSpawner : MonoBehaviour
{
    [SerializeField] private Transform[] spawnPoints;
    [SerializeField] GameObject[] carPrefabs;
    [SerializeField] private GameObject[] Coins;  // coin üretilecek
    

    // minimum ve maksimum üretme aralýðý 
    [SerializeField] private float minSpawnTime = 1f;
    [SerializeField] private float maxSpawnTime = 3f;
    [SerializeField] float CoinsSpawnMin= 2f;
    [SerializeField] float CoinsSpawnMax = 10f;


    [SerializeField] karakterKontrol karakterKontrol;
    
    void Start()
    {
        StartCoroutine(routine: SpawnCars());
        StartCoroutine(routine:SpawnCoins());
    }
    IEnumerator SpawnCars()
    {
        while (karakterKontrol.isAlive)
        {
            // rasgele bir süre bekletmeliyiz 
            float randomTime = Random.Range(minSpawnTime, maxSpawnTime);
            yield return new WaitForSeconds(randomTime);

            // rasgele bir referans seçelim 
            int randomIndex = Random.Range(0, spawnPoints.Length);
            Transform spawnPoint = spawnPoints[randomIndex];

            // arabayý üretmek 
            Vector3 spawnPos = spawnPoint.position;
            spawnPos.y = 0f;

            Instantiate(carPrefabs[Random.Range(0, carPrefabs.Length)], spawnPos, spawnPoint.rotation);


        }
    }
    IEnumerator SpawnCoins()
    {
        while (karakterKontrol.isAlive)
        {
            // rasgele bir süre bekletmeliyiz 
            float randomTime = Random.Range(CoinsSpawnMin, CoinsSpawnMax);
            yield return new WaitForSeconds(randomTime);

            // rasgele bir referans seçelim 
            int randomIndex = Random.Range(0, spawnPoints.Length);
            Transform spawnPoint = spawnPoints[randomIndex];

            // peynir üretmek
            Instantiate(Coins[0],spawnPoint.position + new Vector3(0,0.01f,0),spawnPoint.rotation);
           
        }
    }
   
    
}
    
