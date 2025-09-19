using UnityEngine;

namespace SilentVein.Systems.Enemies
{
    [CreateAssetMenu(menuName = "SilentVein/Enemies/Boss Phase", fileName = "BossPhaseDefinition")]
    public class BossPhaseDefinition : ScriptableObject
    {
        [Header("Identity")] public string phaseId = System.Guid.NewGuid().ToString();
        public string displayName;

        [Header("Tuning")] public int phaseHP = 250;
        [Range(0f, 10f)] public float moveSpeedMultiplier = 1.0f;
        [Range(0f, 10f)] public float damageMultiplier = 1.0f;

        [Header("VFX/SFX")] public AudioClip phaseMusic;
        public ParticleSystem enterVfx;

        [TextArea]
        public string behaviorNotes; // designer notes (e.g., tendril pattern, minion spawns)
    }
}