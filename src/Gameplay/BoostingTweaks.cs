using BepInEx;
using BepInEx.Logging;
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
using ShuqingRemix.Lizards.Hooks;
using ShuqingRemix.SlugNPCs;
using ShuqingRemix.StoryChanges;
using SlugBase;
using SlugBase.Assets;
using SlugBase.DataTypes;
using SlugBase.Features;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.Remoting.Contexts;
using System.Security.Permissions;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using UnityEngine;
using static SlugBase.Features.FeatureTypes;

namespace ShuqingRemix.Gameplay
{
    // Handles the graze-period for chaining boosts.
    internal class BoostingTweaks
    {
        // Same as Shuqing.ShuqingPlayer.PlayerHook Player_Update. Replicates the tracking of player exhaustion, since that property is unaccessible.
        public static void ClassMechanicsShuqing_ExhaustionCheck(Player self)
        {
            ShuqingModuleManager.ShuqingModule playerModule;
            if (!ShuqingModuleManager.PlayerModules.TryGetValue(self, out playerModule))
                return;

            if ((double)self.aerobicLevel >= 0.95)
                playerModule.ShuqingExhausted = true;

            if (self.aerobicLevel < 0.4f)
                playerModule.ShuqingExhausted = false;
        }
        static int ChainBoostLeniencyTimeMax = 20;



        // Records whether the player met conditions for chaining a boost upon hitting the ground, but didn't press an input.
        public static void Player_TerrainImpact_LenientBoostChain(On.Player.orig_TerrainImpact orig, Player self, int chunk, IntVector2 direction, float speed, bool firstContact)
        {
            orig(self, chunk, direction, speed, firstContact);

            bool isShuqing = (self.slugcatStats.name == ShuqingRemixFeatures.Shuqing_Name);
            ShuqingModuleManager.ShuqingModule playerModule;
            if (!isShuqing || !ShuqingModuleManager.PlayerModules.TryGetValue(self, out playerModule))
                return;

            else if (ModManager.MMF && MMF.cfgWallpounce.Value && !ShuqingRemixFeatures.options.UntestedWallpounceLeniency.Value)
                return;

            bool isValidSpeed = (6.8f < speed);
            bool isInvalidState = (self.bodyMode == Player.BodyModeIndex.CorridorClimb || self.bodyMode == Player.BodyModeIndex.ClimbIntoShortCut || self.animation == Player.AnimationIndex.BellySlide || self.bodyMode == Player.BodyModeIndex.Crawl);

            if (!isInvalidState && direction.x != 0 && chunk == 0 && isValidSpeed && self.input[0].x == direction.x && !self.standing)
            {
                playerModule.ChainBoostLeniencyDirection = (float)direction.x;
                playerModule.ChainBoostLeniencyIsVertical = false;
                playerModule.ChainBoostLeniencyTime = ChainBoostLeniencyTimeMax;
            }
            if (!isInvalidState && direction.y < 0 && chunk == 0 && isValidSpeed && self.input[0].y != direction.y && !self.standing)
            {
                playerModule.ChainBoostLeniencyIsVertical = true;
                playerModule.ChainBoostLeniencyTime = ChainBoostLeniencyTimeMax;
            }
        }


        public static void Player_Update_LenientBoostChain(On.Player.orig_Update orig, Player self, bool eu)
        {
            bool isjmp = self.input[0].jmp;
            orig.Invoke(self, eu);

            // Only run the following code for the Shuqing!
            bool isShuqing = (self.slugcatStats.name == ShuqingRemixFeatures.Shuqing_Name);
            ShuqingModuleManager.ShuqingModule playerModule;
            if (!isShuqing || !ShuqingModuleManager.PlayerModules.TryGetValue(self, out playerModule))
                return;

            // Only run if wallpounces are disabled.
            else if (ModManager.MMF && MMF.cfgWallpounce.Value && !ShuqingRemixFeatures.options.UntestedWallpounceLeniency.Value)
                return;


            if (playerModule.ShuqingExhausted)
            {
                playerModule.ChainBoostLeniencyTime = 0;
            }
            else if (self.animation == Player.AnimationIndex.RocketJump || self.bodyMode == Player.BodyModeIndex.Swimming)
            {
                // delete leniency when swimming cuz screw you.
                playerModule.ChainBoostLeniencyTime = 0;
                playerModule.ChainBoostLeniencyCooldown--;
            }
            else
            {
                playerModule.ChainBoostLeniencyTime--;
                playerModule.ChainBoostLeniencyCooldown--;
            }


            Vector2 dir = new Vector2(RWInput.PlayerInput(self.playerState.playerNumber).x, RWInput.PlayerInput(self.playerState.playerNumber).y);

            bool isMovingX = (dir.x != 0);
            bool isMovingY = (dir.y >= 0);

            bool isInvalidState = (self.animation == Player.AnimationIndex.BellySlide || self.bodyMode == Player.BodyModeIndex.ClimbIntoShortCut);

            if (playerModule.ChainBoostLeniencyTime > 0 && playerModule.ChainBoostLeniencyCooldown < 0 && isjmp && (isMovingX || isMovingY)
                && (!isInvalidState || self.standing)) //bodyMode == Player.BodyModeIndex.Crawl || self.animation == Player.AnimationIndex.CrawlTurn
            {
                if (!isMovingY)
                {
                    Shuqing.ShuqingPlayer.PlayerHook.ShuqingJump(self, new Vector2((float)dir.x * 16f, 10f).normalized);
                }
                else if (isMovingX && !playerModule.ChainBoostLeniencyIsVertical && ShuqingRemixFeatures.options.WallpounceAgainstWalls.Value)
                {
                    Shuqing.ShuqingPlayer.PlayerHook.ShuqingJump(self, new Vector2(playerModule.ChainBoostLeniencyDirection * -17f, 10f).normalized);
                }
                else { Shuqing.ShuqingPlayer.PlayerHook.ShuqingJump(self); }

                // Reduce amount of stamina lost during double-check wallpounces.
                if (ModManager.MMF && MMF.cfgWallpounce.Value && ShuqingRemixFeatures.options.UntestedWallpounceLeniency.Value)
                    self.aerobicLevel -= (playerModule.ShuqingExhausted) ? 0.2f : 0.11f;

                playerModule.ChainBoostLeniencyCooldown = 20;
            }

        }

        // Blows LizardBubbles if the Shuqing is exhausted.
        public static void Player_Update_ExhaustionBubbles(On.Player.orig_Update orig, Player self, bool eu)
        {
            orig.Invoke(self, eu);

            bool isShuqing = (self.slugcatStats.name == ShuqingRemixFeatures.Shuqing_Name);
            ShuqingModuleManager.ShuqingModule playerModule;
            if (!isShuqing || !ShuqingModuleManager.PlayerModules.TryGetValue(self, out playerModule))
                return;

            ClassMechanicsShuqing_ExhaustionCheck(self);

            if (playerModule.ShuqingExhausted)
            {
                if ((int)(playerModule.BubbleSpawnClock) % 4 == 0)
                {
                    PlayerBubble lizardBubble = new PlayerBubble( self.graphicsModule as PlayerGraphics, 1.5f, UnityEngine.Random.value, 2f + UnityEngine.Random.value, GameChanges.Shuqing_Plugin_getColor2(self) );
                    self.room.AddObject(lizardBubble);
                }
                playerModule.BubbleSpawnClock++;
            }

        }

    }

    public class ShuqingModuleManager
    {
        public static readonly ConditionalWeakTable<Player, ShuqingModuleManager.ShuqingModule> PlayerModules = new ConditionalWeakTable<Player, ShuqingModuleManager.ShuqingModule>();

        public class ShuqingModule
        {
            public ShuqingModule(Player player)
            {
                this.playerRef = new WeakReference<Player>(player);
            }
            private WeakReference<Player> playerRef;

            public bool ShuqingExhausted;
            public int BubbleSpawnClock = 0;
            public int ChainBoostLeniencyTime;
            public int ChainBoostLeniencyCooldown;
            public bool ChainBoostLeniencyIsVertical;
            public float ChainBoostLeniencyDirection;
        }
    }
}
