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
        public void Hook()
        {
            // Add in-game mechanic tutorials
            On.Room.Update += RoomLF_E05.UpdateTutorial;
            On.Room.Update += RoomRWS_wup3.UpdateTutorial;
            On.Room.Update += RoomRWS_pea2.UpdateTutorial;
            // Improve chain boost leniency.
            On.Player.Update += Player_Update_ExhaustionBubbles;
            On.Player.Update += Player_Update_LenientBoostChain;
            On.Player.TerrainImpact += Player_TerrainImpact_LenientBoostChain;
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

        
        private RoomTutorial RoomLF_E05 = new RoomTutorial("BoostTutorial", "lf_e05", RoomTutorialEvents.Boosting);
        private RoomTutorial RoomRWS_wup3 = new RoomTutorial("PoleBoostTutorial", "rws_wup3", RoomTutorialEvents.PoleBoosting);
        private RoomTutorial RoomRWS_pea2 = new RoomTutorial("ExhaustionCheatTutorial", "rws_pea2", RoomTutorialEvents.ExhaustionCheat);


        
    }

    // Class for generating in-game tutorials...~!
    public class RoomTutorial
    {
        private string SaveDataID { get; set; }
        private string TriggerRoomName { get; set; }

        // for C# noobs (me): The last value indicates the function's return type. All other indicate argument types.
        // for void functions, use Action<>
        private Func<int, Room, bool> EmittingMessageEnded;
        private int MinCycle { get; set; }
        private int _message;

        public RoomTutorial(string _1, string _2, Func<int, Room, bool> _3, int _4 = -1)
        {
            SaveDataID = _1; TriggerRoomName = _2.ToLower(); EmittingMessageEnded = _3; MinCycle = _4;
        }

        public void UpdateTutorial(On.Room.orig_Update orig, Room self)
        {
            orig(self);

            if (self.game == null) return;

            bool Tutorial_Started = self.game.GetStorySession.saveState.unrecognizedSaveStrings.Contains(SaveDataID + "-Begin");
            bool Tutorial_Ended = self.game.GetStorySession.saveState.unrecognizedSaveStrings.Contains(SaveDataID + "-End");


            // Quit if not playing a story campaign.
            if (self.game.session is not StoryGameSession)
            {
                if (!Tutorial_Started) { this._message = 0; }
                return;
            }
            // Quit if not playing as the Shuqing or if not at the tutorial room.
            else if (self.game.StoryCharacter != ShuqingRemixFeatures.Shuqing_Name || self.roomSettings.name != TriggerRoomName)
            {
                if (!Tutorial_Started) { this._message = 0; }
                return;
            }
            // Quit after Cycle 1. This is so stupid- whose's idea was it!? ... Oh.
            /*else if (minCycle > 0 && self.game.GetStorySession.saveState.cycleNumber > minCycle)
            {
                return;
            }*/
            // Quit if tutorials were disabled by Remix.
            else if (ShuqingRemixFeatures.options.HideTutorials.Value)
            {
                return;
            }
            // Quit if message has been shown.
            else if (Tutorial_Ended)
            {
                return;
            }
            else if (self.game.cameras[0].hud != null && self.game.cameras[0].hud.textPrompt.messages.Count < 1)
            {
                if (!Tutorial_Started)
                {
                    self.game.GetStorySession.saveState.unrecognizedSaveStrings.Add(SaveDataID + "-Begin");
                }

                if (EmittingMessageEnded(this._message, self))
                {
                    self.game.GetStorySession.saveState.unrecognizedSaveStrings.Add(SaveDataID + "-End");
                }
                this._message++;
            }
        }
    }

    public static class RoomTutorialEvents
    {
        // Tutorial for the (first!) major obstacle!
        // Note- Tutorials are not death persistent.
        public static bool Boosting(int message, Room self)
        {
            switch (message)
            {
                case 0:
                    self.game.cameras[0].hud.textPrompt.AddMessage("Hold JUMP while moving to boost in that direction.", 40, 160, true, false);
                    return false;
                case 1:
                    self.game.cameras[0].hud.textPrompt.AddMessage("Before landing, tap JUMP to boost again! You can chain up to 3.", 60, 200, true, false);
                    return false;
                case 2:
                    self.game.cameras[0].hud.textPrompt.AddMessage("Be careful not to exhaust yourself.", 40, 90, true, false);
                    return false;
                case 3:
                    return true;
                default:
                    return true;
            }
        }

        // Convenient tutorials.
        public static bool PoleBoosting(int message, Room self)
        {
            switch (message)
            {
                case 0:
                    self.game.cameras[0].hud.textPrompt.AddMessage("You can start and chain boosts while grabbing onto poles.", 120, 220, true, false);
                    return false;
                case 1:
                    self.game.cameras[0].hud.textPrompt.AddMessage("Holding JUMP while standing on poles will yield the same effect.", 80, 220, true, false);
                    return false;
                case 2:
                    return true;
                default:
                    return true;
            }
        }
        public static bool ExhaustionCheat(int message, Room self)
        {
            switch (message)
            {
                case 0:
                    self.game.cameras[0].hud.textPrompt.AddMessage("If struggling, you may disable boost exhuastion in REMIX.", 40, 160, true, false);
                    return false;
                case 1:
                    self.game.cameras[0].hud.textPrompt.AddMessage("For easier boost chains, disable Legacy Wallpouncing in REMIX.", 40, 160, true, false);
                    return false;
                case 2:
                    return true;
                default:
                    return true;
            }
        }

    }



}
