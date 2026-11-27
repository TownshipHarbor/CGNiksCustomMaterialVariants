using System.Collections.Generic;
using DyeingAPI;
using MateriaLib;
using MelonLoader;
using UnityEngine;

[assembly: MelonInfo(typeof(CGNiksCustomMaterialVariants.Core), "CGNiksCustomMaterialVariants", CGNiksCustomMaterialVariants.Port.Version, "CGNik, ported by Shadow", null)]
[assembly: MelonGame("Alta", "Att_Quest")]
[assembly: MelonAdditionalDependencies("MateriaLib-Quest", "DyeingAPI")]

namespace CGNiksCustomMaterialVariants
{
    public class Core : MelonMod
    {
        public override void OnInitializeMelon()
        {
            if (!Port.Init(LoggerInstance))
                return;
            LoggerInstance.Msg("Initialized.");
            MateriaLib.Main.SetupMaterial += SetupMaterial;
            DyeingAPI.Core.SetUpDyeRecipes += SetUpDyeRecipes;
        }

        private static LibMaterial AddLeather(string name, int hash, MaterialConfig materialConfig, Vector4 color0, Vector4 color1, Vector4 color2)
        {
            LibMaterial libMaterial = new LibMaterial(name, hash, LibMaterial.MaterialType.leather);

            LibMaterial.NewMaterials.Add(libMaterial);

            libMaterial.Configure(materialConfig);

            Material material = Plat.Clone(libMaterial.physicalMaterial.GetMaterial(PhysicalMaterialChannel.A));

            material.name = name;

            material.SetVector("_Color", color0);
            material.SetVector("_Color1", color1);
            material.SetVector("_Color2", color2);

            libMaterial.ReplaceAllMaterials(material);

            Port.Added((uint)hash);

            return libMaterial;
        }

        private static LibMaterial AddCanvas(string name, int hash, MaterialConfig materialConfig, Vector4 colorA_worn, Vector4 color_worn, Vector4 colorA_cutout, Vector4 color_cutout)
        {
            LibMaterial libMaterial = new LibMaterial(name, hash, LibMaterial.MaterialType.canvas);

            LibMaterial.NewMaterials.Add(libMaterial);

            libMaterial.Configure(materialConfig);

            Material worn = Plat.Clone(libMaterial.physicalMaterial.GetMaterial(PhysicalMaterialChannel.A));
            Material cutout = Plat.Clone(libMaterial.physicalMaterial.GetMaterial(PhysicalMaterialChannel.B));

            worn.name = name + " Worn";
            cutout.name = name + " Cutout";

            worn.SetVector("_ColorA", colorA_worn);
            worn.SetVector("_Color", color_worn);
            cutout.SetVector("_ColorA", colorA_cutout);
            cutout.SetVector("_Color", color_cutout);

            libMaterial.ReplaceAllMaterials(worn, cutout);

            Port.Added((uint)hash);

            return libMaterial;
        }

        private static LibMaterial AddRope(string name, int hash, MaterialConfig materialConfig, Vector4 colorA, Vector4 color)
        {
            LibMaterial libMaterial = new LibMaterial(name, hash, LibMaterial.MaterialType.rope);

            LibMaterial.NewMaterials.Add(libMaterial);

            libMaterial.Configure(materialConfig);

            Material mateial = Plat.Clone(libMaterial.physicalMaterial.GetMaterial(PhysicalMaterialChannel.A));

            mateial.name = name;

            mateial.SetVector("_ColorA", colorA);
            mateial.SetVector("_Color", color);

            libMaterial.ReplaceAllMaterials(mateial);

            Port.Added((uint)hash);

            return libMaterial;
        }

        public static void SetupMaterial()
        {
            AddLeather(
                "Natural Leather",
                37301,
                new MaterialConfig() { NailHealthMultiplier = 0.6f, MaxCraftingDamageMultiplier = 1f },
                new Vector4(0.35f * 1.5f, 0.14f * 1.5f, 0.06f * 1.5f, 1f),
                new Vector4(0.7f * 1.3f, 0.45f * 1.3f, 0.2f * 1.3f, 1f),
                new Vector4(0.91f * 1.1f, 0.59f * 1.1f, 0.35f * 1.1f, 1f)
            );

            AddLeather(
                "Charcoal Leather",
                37302,
                new MaterialConfig() { WeightMultiplier = 0.9f, NailHealthMultiplier = 1.1f, MaxCraftingDamageMultiplier = 0.9f },
                new Vector4(0.05f, 0.05f, 0.05f, 1f),
                new Vector4(0.15f, 0.15f, 0.15f, 1f),
                new Vector4(0.25f, 0.25f, 0.25f, 1f)
            );

            AddLeather(
                "Mahogany Leather",
                37303,
                new MaterialConfig() { WeightMultiplier = 0.95f },
                new Vector4(0.15f, 0.05f, 0f, 1f),
                new Vector4(0.3f, 0.1f, 0f, 1f),
                new Vector4(0.45f, 0.15f, 0f, 1f)
            );

            AddLeather(
                "Walnut Leather",
                37304,
                new MaterialConfig() { WeightMultiplier = 0.8f, NailHealthMultiplier = 1.5f, MaxCraftingDamageMultiplier = 0.7f },
                new Vector4(0.1f, 0.05f, 0.025f, 1f),
                new Vector4(0.2f, 0.1f, 0.05f, 1f),
                new Vector4(0.4f, 0.2f, 0.1f, 1f)
            );

            AddLeather(
                "Wyrm Stomach Leather",
                37305,
                new MaterialConfig() { WeightMultiplier = 1.2f, NailHealthMultiplier = 1.4f, MaxCraftingDamageMultiplier = 0.8f },
                new Vector4(0.85f * 0.7f * 0.85f, 0.65f * 0.7f * 0.85f, 0.5f * 0.7f * 0.85f, 1f),
                new Vector4(0.85f * 0.7f, 0.65f * 0.7f, 0.5f * 0.7f, 1f),
                new Vector4(0.85f * 0.7f * 1.15f, 0.65f * 0.7f * 1.15f, 0.5f * 0.7f * 1.15f, 1f)
            );

            AddLeather(
                "Wyrm Back Leather",
                37306,
                new MaterialConfig() { WeightMultiplier = 0.8f, NailHealthMultiplier = 1.6f, MaxCraftingDamageMultiplier = 0.6f },
                new Vector4(0.3f, 0.15f, 0.12f, 1f),
                new Vector4(0.5f, 0.25f, 0.2f, 1f),
                new Vector4(0.7f, 0.35f, 0.28f, 1f)
            );

            AddLeather(
                "Crystal Wyrm Face Leather",
                37307,
                new MaterialConfig() { WeightMultiplier = 0.6f, NailHealthMultiplier = 2f, MaxCraftingDamageMultiplier = 0.5f },
                new Vector4(0.19f, 0.18f, 0.2f, 1f),
                new Vector4(0.325f, 0.35f, 0.3f, 1f),
                new Vector4(0.41f, 0.42f, 0.4f, 1f)
            );

            AddLeather(
                "Crystal Wyrm Stomach Leather",
                37308,
                new MaterialConfig() { WeightMultiplier = 1.3f, NailHealthMultiplier = 0.8f, MaxCraftingDamageMultiplier = 0.5f },
                new Vector4(0.5f * 0.7f, 0.5f * 0.7f, 0.45f * 0.7f, 1f),
                new Vector4(0.7f * 0.7f, 0.75f * 0.7f, 0.6f * 0.7f, 1f),
                new Vector4(0.9f * 0.7f, 1f * 0.7f, 0.75f * 0.7f, 1f)
            );

            AddLeather(
                "Crystal Wyrm Back Leather",
                37309,
                new MaterialConfig() { WeightMultiplier = 1.1f, NailHealthMultiplier = 1.3f, MaxCraftingDamageMultiplier = 0.9f },
                new Vector4(0.09f, 0.11f, 0.08f, 1f),
                new Vector4(0.19f, 0.22f, 0.16f, 1f),
                new Vector4(0.29f, 0.33f, 0.24f, 1f)
            );

            AddLeather(
                "White Leather",
                37310,
                new MaterialConfig() { NailHealthMultiplier = 0.8f, MaxCraftingDamageMultiplier = 0.8f },
                new Vector4(0.6f, 0.6f, 0.6f, 1f),
                new Vector4(0.8f, 0.8f, 0.8f, 1f),
                new Vector4(1f, 1f, 1f, 1f)
            );

            AddLeather(
                "Pink Leather",
                37311,
                new MaterialConfig() { NailHealthMultiplier = 0.9f, MaxCraftingDamageMultiplier = 0.9f },
                Color.HSVToRGB(312f / 360f, 0.915f, 0.87f * 2 / 3f),
                Color.HSVToRGB(312f / 360f, 0.915f, 0.75f),
                Color.HSVToRGB(312f / 360f, 0.915f, 1f)
            );

            AddLeather(
                "Dark Blue Leather",
                37312,
                new MaterialConfig() { NailHealthMultiplier = 1.2f, MaxCraftingDamageMultiplier = 0.8f },
                new Vector4(0.14f * 0.67f, 0.25f * 0.67f, 0.375f * 0.67f, 1f),
                new Vector4(0.14f, 0.25f, 0.375f, 1f),
                new Vector4(0.14f * 1.33f, 0.25f * 1.33f, 0.375f * 1.33f, 1f)
            );

            AddCanvas(
                "Light Gray Canvas",
                61791,
                new MaterialConfig() { WeightMultiplier = 0.95f, NailHealthMultiplier = 0.9f, MaxCraftingDamageMultiplier = 1.1f },
                new Vector4(0.53f, 0.53f, 0.53f, 1f),
                new Vector4(0.6f, 0.6f, 0.6f, 1f),
                new Vector4(0.565f, 0.565f, 0.565f, 1f),
                new Vector4(0.6f, 0.6f, 0.6f, 1f)
            );

            AddCanvas(
                "Dark Gray Canvas",
                61792,
                new MaterialConfig() { WeightMultiplier = 0.8f, NailHealthMultiplier = 1.2f, MaxCraftingDamageMultiplier = 0.8f },
                new Vector4(0.26f, 0.26f, 0.26f, 1f),
                new Vector4(0.3f, 0.3f, 0.3f, 1f),
                new Vector4(0.28f, 0.28f, 0.28f, 1f),
                new Vector4(0.3f, 0.3f, 0.3f, 1f)
            );

            AddCanvas(
                "White Canvas",
                61793,
                new MaterialConfig() { },
                new Vector4(0.7f, 0.7f, 0.65f, 1f),
                new Vector4(0.8f, 0.8f, 0.75f, 1f),
                new Vector4(0.75f, 0.75f, 0.7f, 1f),
                new Vector4(0.8f, 0.8f, 0.75f, 1f)
            );

            AddCanvas(
                "Light Brown Canvas",
                61794,
                new MaterialConfig() { WeightMultiplier = 1.1f, NailHealthMultiplier = 0.6f, MaxCraftingDamageMultiplier = 0.6f },
                new Vector4(0.75f, 0.51f, 0.19f, 1f),
                new Vector4(0.85f, 0.55f, 0.2f, 1f),
                new Vector4(0.8f, 0.53f, 0.195f, 1f),
                new Vector4(0.85f, 0.55f, 0.2f, 1f)
            );

            AddCanvas(
                "Dark Brown Canvas",
                61795,
                new MaterialConfig() { WeightMultiplier = 1.2f, NailHealthMultiplier = 0.8f, MaxCraftingDamageMultiplier = 0.8f },
                new Vector4(0.75f * 0.35f, 0.51f * 0.35f, 0.19f * 0.35f, 1f),
                new Vector4(0.85f * 0.35f, 0.55f * 0.35f, 0.2f * 0.35f, 1f),
                new Vector4(0.8f * 0.35f, 0.53f * 0.35f, 0.195f * 0.35f, 1f),
                new Vector4(0.85f * 0.35f, 0.55f * 0.35f, 0.2f * 0.35f, 1f)
            );

            AddCanvas(
                "Black Canvas",
                61796,
                new MaterialConfig() { NailHealthMultiplier = 1.2f },
                new Vector4(0.12f, 0.12f, 0.12f, 1f),
                new Vector4(0.15f, 0.15f, 0.15f, 1f),
                new Vector4(0.135f, 0.135f, 0.135f, 1f),
                new Vector4(0.15f, 0.15f, 0.15f, 1f)
            );

            AddCanvas(
                "Pink Canvas",
                61797,
                new MaterialConfig() { NailHealthMultiplier = 0.9f, MaxCraftingDamageMultiplier = 0.9f },
                Color.HSVToRGB(312f / 360f, 0.915f, 0.87f * 7 / 8f),
                Color.HSVToRGB(312f / 360f, 0.915f, 0.87f),
                Color.HSVToRGB(312f / 360f, 0.915f, 0.87f * 15 / 16f),
                Color.HSVToRGB(312f / 360f, 0.915f, 0.87f)
            );

            AddCanvas(
                "Dark Blue Canvas",
                61798,
                new MaterialConfig() { NailHealthMultiplier = 1.2f, MaxCraftingDamageMultiplier = 0.8f },
                new Vector4(0.14f * 0.8f, 0.25f * 0.8f, 0.375f * 0.8f, 1f),
                new Vector4(0.14f, 0.25f, 0.375f, 1f),
                new Vector4(0.14f * 0.9f, 0.25f * 0.9f, 0.375f * 0.9f, 1f),
                new Vector4(0.14f, 0.25f, 0.375f, 1f)
            );

            AddRope(
                "White Rope",
                35211,
                new MaterialConfig() { },
                new Vector4(0.7f, 0.7f, 0.7f, 1f),
                new Vector4(0.9f, 0.9f, 0.9f, 1f)
            );

            AddRope(
                "Light Gray Rope",
                35212,
                new MaterialConfig() { },
                new Vector4(0.4f, 0.4f, 0.4f, 1f),
                new Vector4(0.6f, 0.6f, 0.6f, 1f)
            );

            AddRope(
                "Dark Gray Rope",
                35213,
                new MaterialConfig() { },
                new Vector4(0.25f, 0.25f, 0.25f, 1f),
                new Vector4(0.35f, 0.35f, 0.35f, 1f)
            );

            AddRope(
                "Black Rope",
                35214,
                new MaterialConfig() { },
                new Vector4(0.1f, 0.1f, 0.1f, 1f),
                new Vector4(0.2f, 0.2f, 0.2f, 1f)
            );

            AddRope(
                "Light Brown Rope",
                35215,
                new MaterialConfig() { },
                new Vector4(0.47f * 1.4f, 0.3f * 1.4f, 0.11f * 1.4f, 1f),
                new Vector4(0.6f * 1.4f, 0.4f * 1.4f, 0.18f * 1.4f, 1f)
            );

            AddRope(
                "Dark Brown Rope",
                35216,
                new MaterialConfig() { },
                new Vector4(0.47f * 0.7f, 0.3f * 0.7f, 0.11f * 0.7f, 1f),
                new Vector4(0.6f * 0.7f, 0.4f * 0.7f, 0.18f * 0.7f, 1f)
            );

            AddRope(
                "Pink Rope",
                35217,
                new MaterialConfig() { NailHealthMultiplier = 0.9f, MaxCraftingDamageMultiplier = 0.9f },
                Color.HSVToRGB(312f / 360f, 0.915f, 0.87f * 0.75f),
                Color.HSVToRGB(312f / 360f, 0.915f, 0.87f)
            );

            AddRope(
                "Dark Blue Rope",
                35218,
                new MaterialConfig() { NailHealthMultiplier = 1.2f, MaxCraftingDamageMultiplier = 0.8f },
                new Vector4(0.14f * 0.75f, 0.25f * 0.75f, 0.375f * 0.75f, 1f),
                new Vector4(0.14f, 0.25f, 0.375f, 1f)
            );
        }

        private void SetUpDyeRecipes()
        {
            DyeRecipe.Create(
                "Pink Leather Recipe",
                37201,
                DyeingAPI.Core.leatherPrefabHashes,
                new List<uint> { 10201u },
                false,
                new List<uint> { 27100u },
                37311u,
                new List<Color> { Color.HSVToRGB(312f / 360f, 0.915f, 0.87f) },
                15,
                0.15f,
                0.15f
            );

            DyeRecipe.Create(
                "Pink Canvas Recipe",
                37202,
                DyeingAPI.Core.canvasPrefabHashes,
                new List<uint> { 10202u },
                false,
                new List<uint> { 27100u },
                61797u,
                new List<Color> { Color.HSVToRGB(312f / 360f, 0.915f, 0.87f) },
                15,
                0.15f,
                0.15f
            );

            DyeRecipe.Create(
                "Pink Rope Recipe",
                37203,
                DyeingAPI.Core.ropePrefabHashes,
                new List<uint> { 10203u },
                false,
                new List<uint> { 27100u },
                35217u,
                new List<Color> { Color.HSVToRGB(312f / 360f, 0.915f, 0.87f) },
                15,
                0.15f,
                0.15f
            );

            DyeRecipe.Create(
                "Charcoal Leather Recipe",
                37204,
                DyeingAPI.Core.leatherPrefabHashes,
                new List<uint> { 10201u },
                false,
                new List<uint> { },
                37302u,
                new List<Color> { Color.HSVToRGB(180 / 360f, 0.5f, 0.1f) },
                180,
                0.5f,
                0.1f
            );

            DyeRecipe.Create(
                "Black Canvas Recipe",
                37205,
                DyeingAPI.Core.canvasPrefabHashes,
                new List<uint> { 10202u },
                false,
                new List<uint> { },
                61796u,
                new List<Color> { Color.HSVToRGB(180 / 360f, 0.5f, 0.1f) },
                180,
                0.5f,
                0.1f
            );

            DyeRecipe.Create(
                "Black Rope Recipe",
                37206,
                DyeingAPI.Core.ropePrefabHashes,
                new List<uint> { 10203u },
                false,
                new List<uint> { },
                35214u,
                new List<Color> { Color.HSVToRGB(180 / 360f, 0.5f, 0.1f) },
                180,
                0.5f,
                0.1f
            );

            DyeRecipe.Create(
                "Dark Blue Leather Recipe",
                37207,
                DyeingAPI.Core.leatherPrefabHashes,
                new List<uint> { 10201u },
                false,
                new List<uint> { 1180u },
                37312u,
                new List<Color> { new Color(0.14f, 0.25f, 0.375f) },
                15,
                0.15f,
                0.15f
            );

            DyeRecipe.Create(
                "Dark Blue Canvas Recipe",
                37208,
                DyeingAPI.Core.canvasPrefabHashes,
                new List<uint> { 10202u },
                false,
                new List<uint> { 1180u },
                61798u,
                new List<Color> { new Color(0.14f, 0.25f, 0.375f) },
                15,
                0.15f,
                0.15f
            );

            DyeRecipe.Create(
                "Dark Blue Rope Recipe",
                37209,
                DyeingAPI.Core.ropePrefabHashes,
                new List<uint> { 10203u },
                false,
                new List<uint> { 1180u },
                35218u,
                new List<Color> { new Color(0.14f, 0.25f, 0.375f) },
                15,
                0.15f,
                0.15f
            );

            DyeRecipe.Create(
                "White Leather Recipe",
                37210,
                DyeingAPI.Core.leatherPrefabHashes,
                new List<uint> { 10201u },
                false,
                new List<uint> { },
                37310u,
                new List<Color> { new Color(0.8f, 0.8f, 0.8f) },
                15,
                0.15f,
                0.15f
            );

            DyeRecipe.Create(
                "White Canvas Recipe",
                37211,
                DyeingAPI.Core.canvasPrefabHashes,
                new List<uint> { 10202u },
                false,
                new List<uint> { },
                61793u,
                new List<Color> { new Color(0.8f, 0.8f, 0.8f) },
                15,
                0.15f,
                0.15f
            );

            DyeRecipe.Create(
                "White Rope Recipe",
                37212,
                DyeingAPI.Core.ropePrefabHashes,
                new List<uint> { 10203u },
                false,
                new List<uint> { },
                35211u,
                new List<Color> { new Color(0.8f, 0.8f, 0.8f) },
                15,
                0.15f,
                0.15f
            );
        }
    }
}
