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
    public class GameChanges
    {
        public static void Hook()
        {
            // Add in-game mechanic tutorials
            On.RoomSpecificScript.AddRoomSpecificScript += AddRoomSpecificTutorials;

            // Improve chain boost leniency.
            //On.Player.Update += Player_Update_ExhaustionBubbles;
            //On.Player.Update += Player_Update_LenientBoostChain;
            //On.Player.TerrainImpact += Player_TerrainImpact_LenientBoostChain;
        }
        public static void Unhook()
        {
            On.RoomSpecificScript.AddRoomSpecificScript -= AddRoomSpecificTutorials;
        }


        public static void AddRoomSpecificTutorials(On.RoomSpecificScript.orig_AddRoomSpecificScript orig, Room room)
        {
            orig(room);

            string name = room.abstractRoom.name.ToUpper();
            if (name == "LF_E05" && room.game.IsStorySession && room.game.StoryCharacter == ShuqingRemixFeatures.Shuqing_Name)
            {
                room.AddObject(new RoomTutorial_Boosting(room));
            }
            if (name == "RWS_WUP3" && room.game.IsStorySession && room.game.StoryCharacter == ShuqingRemixFeatures.Shuqing_Name)
            {
                room.AddObject(new RoomTutorial_PoleBoosting(room));
            }
            if (name == "RWS_PEA2" && room.game.IsStorySession && room.game.StoryCharacter == ShuqingRemixFeatures.Shuqing_Name)
            {
                room.AddObject(new RoomTutorial_ExhaustionCheat(room));
            }
        }


        public bool ShuqingExhausted;
        private int ChainBoostLeniencyTime;
        private int ChainBoostLeniencyCooldown;
        private bool ChainBoostLeniencyIsVertical;
        private float ChainBoostLeniencyDirection;


        // Same as Shuqing.ShuqingPlayer.PlayerHook Player_Update, only the internal values. 
        public void ClassMechanicsShuqing_ExhaustionCheck(Player self)
        {
            if ((double)self.aerobicLevel >= 0.95)
            {
                this.ShuqingExhausted = true;
            }

            if (self.aerobicLevel < 0.4f)
            {
                this.ShuqingExhausted = false;
            }
        }
        

        // Gives a small graze period for chaining boosts
        public void Player_TerrainImpact_LenientBoostChain(On.Player.orig_TerrainImpact orig, Player self, int chunk, IntVector2 direction, float speed, bool firstContact)
        {
            orig(self, chunk, direction, speed, firstContact);

            if (self.room.world.game.StoryCharacter != ShuqingRemixFeatures.Shuqing_Name)
            {
                return;
            }
            else if (ModManager.MMF && MMF.cfgWallpounce.Value && !ShuqingRemixFeatures.options.UntestedWallpounceLeniency.Value)
            {
                return;
            }

            bool isValidSpeed = (6.8f < speed);
            bool isInvalidState = (self.bodyMode == Player.BodyModeIndex.CorridorClimb || self.bodyMode == Player.BodyModeIndex.ClimbIntoShortCut || self.animation == Player.AnimationIndex.BellySlide || self.bodyMode == Player.BodyModeIndex.Crawl);

            if (!isInvalidState && direction.x != 0 && chunk == 0 && isValidSpeed && self.input[0].x == direction.x && !self.standing)
            {
                ChainBoostLeniencyDirection = (float)direction.x;
                ChainBoostLeniencyIsVertical = false;
                ChainBoostLeniencyTime = 20;
            }
            if (!isInvalidState && direction.y < 0 && chunk == 0 && isValidSpeed && self.input[0].y != direction.y && !self.standing)
            {
                ChainBoostLeniencyIsVertical = true;
                ChainBoostLeniencyTime = 20;
            }

        }
        public void Player_Update_LenientBoostChain(On.Player.orig_Update orig, Player self, bool eu)
        {
            bool isjmp = self.input[0].jmp;
            orig.Invoke(self, eu);

            if (self.room == null) return;
            if (self.room.game == null) return;

            // Only run the following code for the Shuqing!
            if (self.room.world.game.StoryCharacter != ShuqingRemixFeatures.Shuqing_Name)
            {
                return;
            }
            // Only run if wallpounces are disabled.
            else if (ModManager.MMF && MMF.cfgWallpounce.Value && !ShuqingRemixFeatures.options.UntestedWallpounceLeniency.Value)
            {
                return;
            }

            if (this.ShuqingExhausted)
            {
                ChainBoostLeniencyTime = 0;
            }
            else if (self.animation == Player.AnimationIndex.RocketJump || self.bodyMode == Player.BodyModeIndex.Swimming)
            {
                // delete leniency when swimming cuz screw you.
                ChainBoostLeniencyTime = 0;
                ChainBoostLeniencyCooldown--;
            }
            else
            {
                ChainBoostLeniencyTime--;
                ChainBoostLeniencyCooldown--;
            }


            Vector2 dir = new Vector2(RWInput.PlayerInput(self.playerState.playerNumber).x, RWInput.PlayerInput(self.playerState.playerNumber).y);

            bool isMovingX = (dir.x != 0);
            bool isMovingY = (dir.y >= 0);

            bool isInvalidState = (self.animation == Player.AnimationIndex.BellySlide || self.bodyMode == Player.BodyModeIndex.ClimbIntoShortCut);

            if (ChainBoostLeniencyTime > 0 && ChainBoostLeniencyCooldown < 0 && isjmp && (isMovingX || isMovingY)
                && (!isInvalidState || self.standing)) //bodyMode == Player.BodyModeIndex.Crawl || self.animation == Player.AnimationIndex.CrawlTurn
            {
                if (!isMovingY)
                {
                    Shuqing.ShuqingPlayer.PlayerHook.ShuqingJump(self, new Vector2((float)dir.x * 16f, 10f).normalized);
                }
                else if (isMovingX && !this.ChainBoostLeniencyIsVertical && ShuqingRemixFeatures.options.WallpounceAgainstWalls.Value)
                {
                    Shuqing.ShuqingPlayer.PlayerHook.ShuqingJump(self, new Vector2(ChainBoostLeniencyDirection * -17f, 10f).normalized);
                }
                else { Shuqing.ShuqingPlayer.PlayerHook.ShuqingJump(self); }

                // Reduce amount of stamina lost during double-check wallpounces.
                if (ModManager.MMF && MMF.cfgWallpounce.Value && ShuqingRemixFeatures.options.UntestedWallpounceLeniency.Value)
                    self.aerobicLevel -= (this.ShuqingExhausted) ? 0.2f : 0.11f;

                ChainBoostLeniencyCooldown = 20;
            }

        }


        // Blows LizardBubbles if the Shuqing is exhausted.
        public void Player_Update_ExhaustionBubbles(On.Player.orig_Update orig, Player self, bool eu)
        {
            orig.Invoke(self, eu);

            if (!(self.room != null)) return;
            if (!(self.room.game != null)) return;

            // Only run the following code for the Shuqing!
            if (self.room.world.game.StoryCharacter != ShuqingRemixFeatures.Shuqing_Name)
            {
                return;
            }

            ClassMechanicsShuqing_ExhaustionCheck(self);

            if (this.ShuqingExhausted)
            {
                if ((int)(self.room.game.clock) % 4 == 0)
                {
                    PlayerBubble lizardBubble = new PlayerBubble(self.graphicsModule as PlayerGraphics, 1.5f, UnityEngine.Random.value, 2f + UnityEngine.Random.value, Shuqing_Plugin_getColor2(self));
                    self.room.AddObject(lizardBubble);
                }
            }

        }


        // Same as Shuqing.Plugin.Color, except it's now in a public class.
        public static Color Shuqing_Plugin_getColor2(Player self)
        {
            if (ModManager.MMF && PlayerGraphics.CustomColorsEnabled() && self.room != null && !self.room.game.IsArenaSession)
            {
                return PlayerGraphics.CustomColorSafety(2);
            }

            if (Custom.rainWorld.options.jollyColorMode == Options.JollyColorMode.CUSTOM && self.room != null && !self.room.game.IsArenaSession)
            {
                return PlayerGraphics.JollyColor(self.playerState.playerNumber, 2);
            }

            Color color;
            if (Custom.rainWorld.options.jollyColorMode == Options.JollyColorMode.AUTO && self.room != null && !self.room.game.IsArenaSession)
            {
                ColorUtility.TryParseHtmlString("#04FDDD", out color);
                if (self.playerState.playerNumber == 0)
                {
                    return color;
                }

                color = PlayerGraphics.JollyColor(self.playerState.playerNumber, 0);
                HSLColor hSLColor = JollyCustom.RGB2HSL(color);
                float num = hSLColor.hue + 0.2383333f;
                if (num > 0f)
                {
                    num -= 1f;
                }

                hSLColor.hue = num;
                hSLColor.saturation = 1f;
                hSLColor.lightness = 0.8039f;
                return hSLColor.rgb;
            }

            if (self.room != null && self.room.game.IsArenaSession)
            {
                switch (self.playerState.playerNumber)
                {
                    case 0:
                        ColorUtility.TryParseHtmlString("#FFFFFF", out color);
                        return color;
                    case 1:
                        ColorUtility.TryParseHtmlString("#FFDC63", out color);
                        return color;
                    case 2:
                        ColorUtility.TryParseHtmlString("#FF5353", out color);
                        return color;
                    case 3:
                        ColorUtility.TryParseHtmlString("#7F37DB", out color);
                        return color;
                }
            }

            ColorUtility.TryParseHtmlString("#04FDDD", out color);
            return color;
        }
        
    }

    


}
