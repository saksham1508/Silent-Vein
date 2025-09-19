using UnityEngine;

namespace SilentVein.Systems.Fractures
{
    public enum FractureOutcome
    {
        Success,
        Fail,
        Timeout
    }

    [CreateAssetMenu(menuName = "SilentVein/Fractures/Memory Fracture Event", fileName = "MemoryFractureEvent")]
    public class MemoryFractureEvent : ScriptableObject
    {
        [Header("Identity")] public string eventId = System.Guid.NewGuid().ToString();
        public string displayName;

        [Header("Rules")] [Range(5f, 120f)] public float timeLimitSeconds = 30f;
        public bool allowObjectDuplication = true;
        public bool enableInfiniteCorridors = true;
        public bool distortLighting = true;

        [Header("Sanity Effects")] [Range(0f, 50f)] public float onFailSanityLoss = 20f;
        [Range(0f, 10f)] public float onSuccessSanityRestore = 5f;

        [Header("Spawns")] public SilentVein.Systems.Enemies.EnemyDefinition failSpawnEnemy;
        [Range(0, 5)] public int failSpawnCount = 1;

        [TextArea] public string designerNotes;
    }
}