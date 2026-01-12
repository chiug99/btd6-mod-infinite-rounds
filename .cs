using MelonLoader;
using BTD_Mod_Helper;
using BTD_Mod_Helper.Api.Towers;
using BTD_Mod_Helper.Api.ModOptions;
using Il2CppAssets.Scripts.Models.Towers;
using Il2CppAssets.Scripts.Models.Towers.Projectiles.Behaviors;
using Il2CppAssets.Scripts.Unity;
using BTD_Mod_Helper.Extensions;
using Il2CppAssets.Scripts.Simulation.Towers;

[assembly: MelonInfo(typeof(TimeMasterMod.TimeMasterMod), "Time Master Monkey", "1.0.0", "TuNombre")]
[assembly: MelonGame("Ninja Kiwi", "BloonsTD6")]

namespace TimeMasterMod
{
    // 1. LA CLASE PRINCIPAL DEL MOD (Configuración)
    public class TimeMasterMod : BloonsTD6Mod
    {
        // Aquí guardamos la ronda a la que quieres saltar con la habilidad
        public static readonly ModSettingInt TargetRound = new ModSettingInt(100)
        {
            displayName = "Ronda Objetivo (Target Round)",
            description = "La habilidad 'Salto Temporal' te llevará a esta ronda.",
            min = 1,
            max = 999999
        };
    }

    // 2. LA TORRE (El Mono)
    public class ChronoMonkey : ModTower
    {
        public override string TowerSet => TowerSetType.Support;
        public override string BaseTower => TowerType.NinjaMonkey; // Usamos el modelo del Ninja
        public override int Cost => 500;
        public override int TopPathUpgrades => 0;
        public override int MiddlePathUpgrades => 2; // Aquí estarán las habilidades
        public override int BottomPathUpgrades => 0;
        
        public override string Description => "Un mono capaz de controlar el tiempo.";
        public override string DisplayName => "Mono Cronolord";

        public override void ModifyBaseTowerModel(TowerModel towerModel)
        {
            // Hacemos que ataque lento o no haga daño si prefieres
            // Aquí lo dejamos normal como un Ninja básico
        }
    }

    // 3. MEJORA DE NIVEL 1 (Habilidad: +1 Ronda)
    public class SkipRoundUpgrade : ModUpgrade<ChronoMonkey>
    {
        public override int Path => MIDDLE; // Camino del medio
        public override int Tier => 1;
        public override int Cost => 1000;
        public override string DisplayName => "Salto Corto (+1 Ronda)";
        public override string Description => "Habilidad: Salta a la siguiente ronda instantáneamente.";

        public override void ApplyUpgrade(TowerModel towerModel)
        {
            // Añadimos la habilidad al mono
            towerModel.AddBehavior(Game.instance.model.GetTowerFromId("Quincy 3").GetAbility().Duplicate());
            // Reemplazamos el efecto de Quincy por el nuestro
            towerModel.GetAbility().GetBehavior<ActivateAbilityModel>().name = "SkipAbility";
            towerModel.GetAbility().displayName = "Salto Corto";
            towerModel.GetAbility().icon = GetSpriteReference(VanillaSprites.FastForwardIcon);
            towerModel.GetAbility().cooldown = 10; // 10 segundos de recarga
        }
    }

    // Lógica de la Habilidad 1
    [HarmonyLib.HarmonyPatch(typeof(Il2CppAssets.Scripts.Simulation.Towers.Behaviors.Abilities.Ability), "Activate")]
    internal class AbilityPatch
    {
        [HarmonyLib.HarmonyPostfix]
        private static void Postfix(Il2CppAssets.Scripts.Simulation.Towers.Behaviors.Abilities.Ability __instance)
        {
            // Detectamos si la habilidad usada es la nuestra
            if (__instance.abilityModel.displayName == "Salto Corto")
            {
                if (InGame.instance.bridge != null)
                {
                    int current = InGame.instance.bridge.GetCurrentRound();
                    InGame.instance.bridge.SetRound(current + 1);
                    ModHelper.Msg<TimeMasterMod>("¡Saltando 1 ronda!");
                }
            }
            else if (__instance.abilityModel.displayName == "Salto Temporal")
            {
                if (InGame.instance.bridge != null)
                {
                    int target = TimeMasterMod.TargetRound;
                    InGame.instance.bridge.SetRound(target - 1);
                    ModHelper.Msg<TimeMasterMod>($"¡Viajando a la ronda {target}!");
                }
            }
        }
    }

    // 4. MEJORA DE NIVEL 2 (Habilidad: Ir a Ronda X)
    public class TimeJumpUpgrade : ModUpgrade<ChronoMonkey>
    {
        public override int Path => MIDDLE;
        public override int Tier => 2;
        public override int Cost => 5000;
        public override string DisplayName => "Salto Temporal (Set Round)";
        public override string Description => "Habilidad: Viaja a la ronda configurada en las Opciones del Mod.";

        public override void ApplyUpgrade(TowerModel towerModel)
        {
            // Añadimos una segunda habilidad. 
            // Nota: Tener 2 habilidades requiere un poco más de gestión, 
            // aquí simplemente reemplazamos la anterior para simplificar el código.
            // Si quieres las dos, el código se complica mucho más. 
            // Este código actualiza la habilidad anterior a la "fuerte".
            
            towerModel.GetAbility().displayName = "Salto Temporal";
            towerModel.GetAbility().icon = GetSpriteReference(VanillaSprites.DartTimeIcon);
            towerModel.GetAbility().cooldown = 30; 
        }
    }
}
