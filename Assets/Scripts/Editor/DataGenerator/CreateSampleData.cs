#if UNITY_EDITOR
using UnityEditor;
using UnityEngine;
using SilentVein.Systems.Items;
using SilentVein.Systems.Enemies;
using SilentVein.Systems.Crafting;
using SilentVein.Systems.Combat;
using SilentVein.Systems.Sanity;
using SilentVein.Systems.Fractures;

public static class CreateSampleData
{
    private const string Root = "Assets/Content/ScriptableObjects";

    [MenuItem("SilentVein/Generate Sample Data")]
    public static void GenerateAll()
    {
        System.IO.Directory.CreateDirectory($"{Root}/Enemies");
        System.IO.Directory.CreateDirectory($"{Root}/Items");
        System.IO.Directory.CreateDirectory($"{Root}/Crafting");
        System.IO.Directory.CreateDirectory($"{Root}/Fractures");

        // Items
        var scrap = CreateAsset<ItemDefinition>("Items/Scrap", a =>
        {
            a.displayName = "Scrap";
            a.category = ItemCategory.Resource;
            a.stackable = true;
            a.maxStack = 50;
        });
        var medkit = CreateAsset<ItemDefinition>("Items/Medkit", a =>
        {
            a.displayName = "Medkit";
            a.category = ItemCategory.Consumable;
            a.stackable = true;
            a.maxStack = 5;
            a.usable = true;
        });
        var pistolAmmo = CreateAsset<ItemDefinition>("Items/PistolAmmo", a =>
        {
            a.displayName = "Pistol Ammo";
            a.category = ItemCategory.Ammo;
            a.maxStack = 60;
        });

        // Weapons
        var pistol = CreateAsset<WeaponDefinition>("Items/Weapons/Pistol", a =>
        {
            a.displayName = "Handgun";
            a.weaponType = WeaponType.Pistol;
            a.damage = 20f;
            a.usesAmmo = true;
            a.ammoItem = pistolAmmo;
            a.magazineSize = 8;
        });
        var knife = CreateAsset<WeaponDefinition>("Items/Weapons/Knife", a =>
        {
            a.displayName = "Knife";
            a.weaponType = WeaponType.Melee;
            a.damage = 10f;
            a.meleeRange = 1.2f;
        });

        // Enemies
        var runner = CreateAsset<EnemyDefinition>("Enemies/Runner", a =>
        {
            a.displayName = "Runner Echo";
            a.archetype = EnemyArchetype.Runner;
            a.maxHP = 30;
            a.moveSpeed = 5.5f;
            a.attackDamage = 8f;
            a.reactsToSound = true;
        });
        var lurker = CreateAsset<EnemyDefinition>("Enemies/Lurker", a =>
        {
            a.displayName = "Lurker Echo";
            a.archetype = EnemyArchetype.Lurker;
            a.maxHP = 50;
            a.moveSpeed = 3.0f;
            a.canClimbWalls = true;
        });
        var shrieker = CreateAsset<EnemyDefinition>("Enemies/Shrieker", a =>
        {
            a.displayName = "Shrieker Echo";
            a.archetype = EnemyArchetype.Shrieker;
            a.maxHP = 45;
            a.moveSpeed = 3.2f;
            a.canScreamAlert = true;
        });

        // Crafting
        var medkitRecipe = CreateAsset<CraftingRecipe>("Crafting/MedkitRecipe", a =>
        {
            a.displayName = "Craft Medkit";
            a.inputs = new[]
            {
                new Ingredient { item = scrap, quantity = 5 },
            };
            a.outputItem = medkit;
            a.outputQuantity = 1;
            a.craftTime = 2.0f;
        });

        // Sanity
        var sanity = CreateAsset<SanityConfig>("Sanity/DefaultSanity", a =>
        {
            a.maxSanity = 100;
            a.recoverPerSecond = 0.4f;
            a.fractureFailLoss = 20f;
            a.hallucinationThreshold = 60;
            a.aimDriftThreshold = 40;
            a.criticalThreshold = 20;
        });

        // Fracture
        var fracture = CreateAsset<MemoryFractureEvent>("Fractures/TutorialFracture", a =>
        {
            a.displayName = "First Fracture";
            a.timeLimitSeconds = 30f;
            a.failSpawnEnemy = shrieker;
            a.failSpawnCount = 1;
        });

        Debug.Log("Silent Vein sample data generated.");
    }

    private static T CreateAsset<T>(string relativePath, System.Action<T> init) where T : ScriptableObject
    {
        var asset = ScriptableObject.CreateInstance<T>();
        init?.Invoke(asset);
        var fullPath = $"{Root}/{relativePath}.asset";
        EnsureParentDirectory(fullPath);
        AssetDatabase.CreateAsset(asset, fullPath);
        EditorUtility.SetDirty(asset);
        return asset;
    }

    private static void EnsureParentDirectory(string assetPath)
    {
        var dir = System.IO.Path.GetDirectoryName(assetPath);
        if (!System.IO.Directory.Exists(dir)) System.IO.Directory.CreateDirectory(dir);
    }
}
#endif