using UnityEngine;
public enum EntityType { UFO, HealthPack, Astronaut }
public class SpawnPoint : MonoBehaviour
{
    public EntityType spawnType = EntityType.UFO; // Designer sets type in Inspector
}
