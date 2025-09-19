using UnityEngine;

namespace SilentVein.Systems.Sanity
{
    [CreateAssetMenu(menuName = "SilentVein/Sanity/Config", fileName = "SanityConfig")]
    public class SanityConfig : ScriptableObject
    {
        [Header("Base")] [Range(0, 100)] public int maxSanity = 100;
        [Range(0f, 10f)] public float recoverPerSecond = 0.5f;

        [Header("Loss Sources")] [Range(0f, 50f)] public float damageHitLoss = 5f;
        [Range(0f, 50f)] public float parasiteZonePerSecond = 1.0f;
        [Range(0f, 50f)] public float fractureFailLoss = 20f;

        [Header("Thresholds")] [Range(0, 100)] public int hallucinationThreshold = 60;
        [Range(0, 100)] public int aimDriftThreshold = 40;
        [Range(0, 100)] public int criticalThreshold = 20;

        [Header("VFX Profiles")] public UnityEngine.Rendering.VolumeProfile normalProfile;
        public UnityEngine.Rendering.VolumeProfile lowSanityProfile;
        public UnityEngine.Rendering.VolumeProfile criticalProfile;

        [TextArea] public string notes;
    }
}