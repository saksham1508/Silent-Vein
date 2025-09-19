using UnityEngine;

namespace SilentVein.Systems.Enemies
{
    public enum EnemyArchetype
    {
        Runner,
        Lurker,
        Shrieker,
        Boss
    }

    [CreateAssetMenu(menuName = "SilentVein/Enemies/Enemy Definition", fileName = "EnemyDefinition")]
    public class EnemyDefinition : ScriptableObject
    {
        [Header("Identity")] public string enemyId = System.Guid.NewGuid().ToString();
        public string displayName;
        public EnemyArchetype archetype;
        public Sprite icon;
        public GameObject prefab; // Addressable or direct reference

        [Header("Stats")] public int maxHP = 50;
        [Range(0f, 10f)] public float moveSpeed = 3.0f;
        [Range(0f, 10f)] public float attackDamage = 10f;
        [Range(0f, 50f)] public float detectionRange = 12f;
        [Range(0f, 180f)] public float visionAngle = 90f;
        [Range(0f, 25f)] public float hearingRadius = 10f;

        [Header("Behavior")] public bool lightSensitive;
        public bool reactsToSound = true;
        public bool canClimbWalls;
        public bool canScreamAlert;

        [Header("Loot")] public int minScrapDrop = 0;
        public int maxScrapDrop = 2;

        [TextArea]
        public string notes;
    }
}