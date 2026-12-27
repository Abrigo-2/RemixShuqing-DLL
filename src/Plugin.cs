global using ShuqingRemix.Lizards;
global using static ShuqingRemix.ShuqingRemixEnums;
using BepInEx;
using BepInEx.Logging;
using Fisobs.Core;
using HUD;
using IL;
using JollyCoop;
using Menu;
using MonoMod.RuntimeDetour;
using MoreSlugcats;
using On;
using RWCustom;
using Shuqing;
using Shuqing.ShuqingPlayer;
using ShuqingRemix.Gameplay;
using ShuqingRemix.Lizards.Hooks;
using ShuqingRemix.SlugNPCs;
using ShuqingRemix.StoryChanges;
using SlugBase.Assets;
using SlugBase.Features;
using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Runtime.Remoting.Contexts;
using System.Security.Permissions;
using System.Threading;
using UnityEngine;
using static SlugBase.Features.FeatureTypes;

// does this actually do anything
#pragma warning disable CS0618
[assembly: SecurityPermission(SecurityAction.RequestMinimum, SkipVerification = true)]
#pragma warning restore CS0618


namespace ShuqingRemix
{
    [BepInPlugin(MOD_ID, "Shuqing Remix!", "0.1.0")]
    [BepInDependency("slime-cubed.slugbase", BepInDependency.DependencyFlags.HardDependency)]
    public class ShuqingRemixFeatures : BaseUnityPlugin
    {
        public const string MOD_ID = "abrigo2.shuqingremix";
        public static SlugcatStats.Name Shuqing_Name;
        public static SlugcatStats.Name Shuqing_Data_Name;
        public static MenuScene.SceneID Shuqing_AltEndScene_ID;
        public static MenuScene.SceneID Shuqing_SelectMenuScene_ID;
        public static new ManualLogSource Logger { get; private set; }

        internal static ShuqingRemixOptions options;

        
        public static readonly EntityID TheStrangerID = new EntityID(-1, 1987);

        // Variables for disabling the weird blue glow during the void sea cutscene (too hard...)
        //Color color = RainWorld.SaturatedGold * ((this.inEndingRoom && !rCam.voidSeaMode) ? 2f : 1f);

        // Add hooks
        public void OnEnable()
        {
            Logger = base.Logger;

            On.RainWorld.OnModsInit += Extras.WrapInit(LoadResources);
            On.RainWorld.OnModsInit += ManualHooks;
            On.RainWorld.OnModsInit += LoadAtlases;
            if (!_isInitPreConditions)
            {
                _isInitPreConditions = true;
                WorldLoader.Preprocessing.preprocessorConditions.Add(DiagonalBoostsEnabled_Spawns);
            }
            On.RainWorld.PostModsInit += OverwriteSlugbaseCharacterFeatures;

            // Enums....
            ShuqingRemixEnums.Register();

            SlugbaseFeaturesOverwrite.Hook();
            GameChanges.Hook();
            StoryChangesHooks.Hook();

            // New Creatures!
            MyCoolEpicHotAwesomeBuggeHooks.Hook();
            LizardHooks.Hook();
            Content.Register(new TheDevLizardCritob());

            SlugNPCHooks.Hook();
        }

        public void OnDisable()
        {
            if (_isInitPreConditions)
            {
                _isInitPreConditions = false;
                WorldLoader.Preprocessing.preprocessorConditions.Remove(DiagonalBoostsEnabled_Spawns);
            }

            // Enums.... hiss
            ShuqingRemixEnums.Unregister();

            GameChanges.Unhook();
            StoryChangesHooks.Unhook();

            MyCoolEpicHotAwesomeBuggeHooks.Unhook();
            SlugNPCHooks.Unhook();
        }
        // Load any resources, such as sprites or sounds
        private void LoadResources(RainWorld rainWorld)
        {
            Shuqing_Name = new("Shuqing"); // This calls for the registered ExtEnum that SlugBase created
            Shuqing_Data_Name = new("ShuqingData");
            Shuqing_SelectMenuScene_ID = new("slugcat_Shuqing");
            Shuqing_AltEndScene_ID = new("back_Shuqing");
        }

        
        private bool _isInit = false;
        private bool _isInitGraphics = false;
        private bool _isInitPreConditions = false;
        private int _isInitSlugbaseFeaturesCounter = 0 ;
        private void ManualHooks(On.RainWorld.orig_OnModsInit orig, RainWorld self)
        {
            orig(self);
            if (_isInit) return;
            _isInit = true;

            Logger.LogMessage("MIMIMIMIMIMIMIIMIMIMMIMMMIMMIIMMIMIMIMIMIMIMMIMIMIIIMI");
            Logger.LogError("MIMIMIMIMIMIMIIMIMIMMIMMMIMMIIMMIMIMIMIMIMIMMIMIMIIIMI");
            Logger.LogMessage("MIMIMIMIMIMIMIIMIMIMMIMMMIMMIIMMIMIMIMIMIMIMMIMIMIIIMI");
            Logger.LogError("MIMIMIMIMIMIMIIMIMIMMIMMMIMMIIMMIMIMIMIMIMIMMIMIMIIIMI");
            Logger.LogMessage("MIMIMIMIMIMIMIIMaaaauAUAUAUUAAUAUUAAAUUAAIMIMMIMMMIMMIIMAUUAUAUAMIMIMIMIMIMIMMIMIMIIIMI");
            Logger.LogMessage("MIMIMIMIMIMIMIIMIMIMMIMMMIMMIIMMIMIMIMIMIMIMMIMIMIIIMI");
            Logger.LogError("MIMIMIMIUAUUAAAAAAAAAAAAAUAUUAUAUAUAMIMIMIIMIMIMMIMMMIMMIIMMIMIUAUAUAUWAWAHWHAHAHHAHAHHAMIMIMIMIMMIMIMII");
            Logger.LogMessage("MIMIMIMIMIMIMIIMIMIMMIMMMIMMIIMMIMIMIMIMIMIMMIMIMIIIMI");
            Logger.LogError("MIMIMIMIMIMIMIIMIMIMMIMMMIMMIIMMIMIMIMIMIMIMMIMIMIIIMI");
            Logger.LogMessage("MIMIMIMIMIMIMIIMIMIMMIMMMIMMIIMMIMIMIMIMIMIMMIMIMIIIMI");

            // Hooks.
            try
            {
                // Finds the function with maching name and required arguments to hook.
                var _tm = typeof(Shuqing.ShuqingPlayer.PlayerHook)
                    .GetMethod(nameof(Shuqing.ShuqingPlayer.PlayerHook.ShuqingJump),
                    new Type[] { typeof(Player) });
                _ = new Hook(_tm, ShuqingJump_Remix);
            }
            catch (Exception e)
            {
                Logger.LogError(e);
            }
            
            try
            {
                _ = new Hook(typeof(LizardJumpModule).GetProperty(nameof(LizardJumpModule.canChainJump)).GetGetMethod(), LizardJumpModule_canChainJump_get);
                Logger.LogMessage("Hooking thedevlizard chain method...");
            }
            catch (Exception e)
            {
                Logger.LogError(e);
            }
            
            try
            {
                _ = new Hook(typeof(LizardGraphics).GetProperty(nameof(LizardGraphics.effectColor)).GetGetMethod(), LizardGraphics_effectColor_get);
                Logger.LogMessage("Hooking thedevlizard effectcolor method...");
            }
            catch (Exception e)
            {
                Logger.LogError(e);
            }

            // Remix config  menu.
            options = new ShuqingRemixOptions();
            try
            {
                MachineConnector.SetRegisteredOI("abrigo2.shuqingremix", options);
            }
            catch (Exception ex)
            {
                Debug.Log($"Remix Menu Template examples: Hook_OnModsInit options failed init error {options}{ex}");
                base.Logger.LogError(ex);
                base.Logger.LogMessage("WHOOPS");
            }
        }
        private void LoadAtlases(On.RainWorld.orig_OnModsInit orig, RainWorld self)
        {
            orig(self);
            if (_isInitGraphics) return;
            _isInitGraphics = true;

            // Load atlases!
            Futile.atlasManager.LoadAtlas("atlases/TheDevLizardEyes");
            Futile.atlasManager.LoadAtlas("atlases/Kill_DevLizard_Icon");

            Futile.atlasManager.LoadAtlas("atlases/TheStrangerBody");
            Futile.atlasManager.LoadAtlas("atlases/TheStrangerEyeSockets");
            Futile.atlasManager.LoadAtlas("atlases/TheStrangerFace");
            Futile.atlasManager.LoadAtlas("atlases/TheStrangerHead");
            Futile.atlasManager.LoadAtlas("atlases/TheStrangerLegs");
        }
        
        private void OverwriteSlugbaseCharacterFeatures(On.RainWorld.orig_PostModsInit orig, RainWorld self)
        {
            orig(self);

            // "OnModsInit" and friends may be called more than once if the game triggers the "Some mods have been updated" popup. Hence why an integer counter is used, rather than a boolean check.
            if (_isInitSlugbaseFeaturesCounter < 2)
            {
                SlugbaseFeaturesOverwrite.FeatureOverride();
                _isInitSlugbaseFeaturesCounter++;
            }
            
        }


        // Manual Hooks of Shame.
        // Same as Shuqing_Jump, but adjusts the vector angle for horizontal and vertical boosts.
        public static void ShuqingJump_Remix(Action<Player> orig, Player self)
        {
            // hopefully this doesnt matter.....
            //if (PlayerModuleManager.PlayerModules.TryGetValue(self, out var _))
            Vector2 dir = new Vector2(RWInput.PlayerInput(self.playerState.playerNumber).x, RWInput.PlayerInput(self.playerState.playerNumber).y);

            // Is in ZeroG; Omnidirectional boost.
            if (self.bodyMode == Player.BodyModeIndex.ZeroG)
            {
                //nothing.
            }
            // Vertical boost.
            else if (dir.x == 0)
            {
                dir = new Vector2((float)self.flipDirection * Cos(options.BoostAngleVertical.Value), Sin(options.BoostAngleVertical.Value));
            }

            // Horizontal boost.
            else if (Math.Abs(dir.y) < 0.5)
            {
                dir = new Vector2((float)dir.x * Cos(options.BoostAngleHorizontal.Value), Sin(options.BoostAngleHorizontal.Value));
            }

            // Block diagonal *upward* boosts, convert them to horizontal boosts.
            else if (options.BlockDiagonalBoosts.Value == true && dir.y > 0)
            {
                dir = new Vector2((float)dir.x * Cos(options.BoostAngleVertical.Value), Sin(options.BoostAngleVertical.Value));
            }

            Shuqing.ShuqingPlayer.PlayerHook.ShuqingJump(self, dir);
        }

        // Allow dev lizard to chain boost.
        private static bool LizardJumpModule_canChainJump_get(Func<LizardJumpModule, bool> orig, LizardJumpModule self)
        {
            //bool isBoosterLizard = (self.lizard.Template.type == CreatureTemplate.Type.CyanLizard || self.lizard.Template.type == CreatureTemplateType.TheDevLizard);
            return (self.lizard.grasps[0] == null);
        }
        // Override effectColor in cosmetics.
        private static Color LizardGraphics_effectColor_get(Func<LizardGraphics, Color> orig, LizardGraphics self)
        {
            if (self.lizard.Template.type == CreatureTemplateType.TheDevLizard)
            {
                return self.HeadColor((self as TheDevLizardGraphics).lastTimestacker);
            }
            else
            {
                return orig(self);
            }
        }

        // Math funcs. Receives angles in integer degrees.
        internal static float Sin(int angle)
        {
            float rad = ((float)angle * Mathf.PI) / 180f;
            return Mathf.Sin(rad);
        }
        internal static float Cos(int angle)
        {
            float rad = ((float)angle * Mathf.PI) / 180f;
            return Mathf.Cos(rad);
        }
        internal static float PowerVariation(float value, float k)
        {
            return Mathf.Pow(Mathf.Abs(value), k);
        }

        // Preprocessor conditions.
        public static bool? DiagonalBoostsEnabled_Spawns(string text, RainWorldGame game)
        {
            if (!text.StartsWith("DiagonalBoostMode") || game == null)
                return null;
            Logger.LogMessage("Diagonal condition read!!");

            if (!game.IsStorySession)
                return true;

            Logger.LogMessage("Returning blockdiagonals value!" + options.BlockDiagonalBoosts.Value.ToString());
            return options.BlockDiagonalBoosts.Value;
        }

        // Comment for dataminers.
        private static void DontDecompileTheDLLJustLookUpTheCodeInGithub()
        {
            Logger.LogMessage("Yeah, I've got the whole project's files and DLL set up at one of my github repositories (github.com/Abrigo-2), dependencies not included. The code won't have anoying token lines, and it's got some comments for advice!");
        }
    }
}