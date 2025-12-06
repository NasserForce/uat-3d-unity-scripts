using UnityEngine;
using System.Collections.Generic;
using System.Linq;

public class LevelData : MonoBehaviour
{
    [Header("Player Movement Limit")]
    public float playerYLimit = 50f; // Designer editable

    [Header("Prefabs")]
    public GameObject ufoPrefab;
    public GameObject healthPackPrefab;
    public GameObject astronautPrefab;

    [Header("Spawn Settings")]
    public int numUFOs = 3;
    public int numHealthPacks = 3;
    public int numAstronauts = 3;

    [Header("Internal Spawn Points List")]
    public List<SpawnPoint> spawnPoints;

    private void Awake()
    {
        // Gather all SpawnPoint components from children (so you just place spawn points as children of this Level object)
        spawnPoints = new List<SpawnPoint>(GetComponentsInChildren<SpawnPoint>());
    }

    private void Start()
    {
        SpawnEntities();
    }

    private void Update()
    {
        // Enforce Y axis limit for player ship
        GameObject player = GameObject.FindWithTag("Player");
        if (player != null && player.transform.position.y > playerYLimit)
        {
            var pos = player.transform.position;
            player.transform.position = new Vector3(pos.x, playerYLimit, pos.z);
        }
    }

    private void SpawnEntities()
    {
        // UFOs
        var ufoPoints = spawnPoints.Where(p => p.spawnType == EntityType.UFO).ToList();
        for (int i = 0; i < Mathf.Min(numUFOs, ufoPoints.Count); i++)
        {
            Instantiate(ufoPrefab, ufoPoints[i].transform.position, ufoPoints[i].transform.rotation);
        }

        // Health Packs
        var healthPoints = spawnPoints.Where(p => p.spawnType == EntityType.HealthPack).ToList();
        for (int i = 0; i < Mathf.Min(numHealthPacks, healthPoints.Count); i++)
        {
            Instantiate(healthPackPrefab, healthPoints[i].transform.position, healthPoints[i].transform.rotation);
        }

        // Astronauts
        var astroPoints = spawnPoints.Where(p => p.spawnType == EntityType.Astronaut).ToList();
        for (int i = 0; i < Mathf.Min(numAstronauts, astroPoints.Count); i++)
        {
            Instantiate(astronautPrefab, astroPoints[i].transform.position, astroPoints[i].transform.rotation);
        }
    }
}
