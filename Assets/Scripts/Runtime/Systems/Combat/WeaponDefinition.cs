using UnityEngine;

namespace SilentVein.Systems.Combat
{
    public enum WeaponType
    {
        Melee,
        Pistol,
        Shotgun,
        Throwable
    }

    [CreateAssetMenu(menuName = "SilentVein/Combat/Weapon Definition", fileName = "WeaponDefinition")]
    public class WeaponDefinition : ScriptableObject
    {
        [Header("Identity")] public string weaponId = System.Guid.NewGuid().ToString();
        public string displayName;
        public WeaponType weaponType;
        public Sprite icon;
        public GameObject prefab;

        [Header("Common Stats")] [Range(0f, 500f)] public float damage = 10f;
        [Range(0f, 10f)] public float attackRate = 1f; // attacks per second
        [Range(0f, 10f)] public float reloadTime = 1.2f; // for firearms

        [Header("Firearms")] public bool usesAmmo;
        public SilentVein.Systems.Items.ItemDefinition ammoItem;
        [Range(0, 999)] public int magazineSize = 8;
        [Range(0f, 200f)] public float range = 25f;
        [Range(0f, 5f)] public float recoil = 0.5f;

        [Header("Melee")] [Range(0f, 5f)] public float meleeRange = 1.5f;
        [Range(0f, 10f)] public float staminaCost = 2f;

        [TextArea] public string notes;
    }
}