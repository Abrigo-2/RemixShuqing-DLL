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
using SlugBase.Assets;
using SlugBase.Features;
using System;
using System.Runtime.CompilerServices;
using System.Threading;
using UnityEngine;
using static SlugBase.Features.FeatureTypes;

namespace ShuqingRemix
{
    [BepInPlugin(MOD_ID, "Shuqing Remix!", "0.1.0")]
    [BepInDependency("slime-cubed.slugbase")]
    public class ShuqingRemixFeatures : BaseUnityPlugin
    {
        public const string MOD_ID = "abrigo2.shuqingremix";
        public static SlugcatStats.Name Shuqing_Name;
        public static MenuScene.SceneID Shuqing_AltEndScene_ID;
        public static MenuScene.SceneID Shuqing_SelectMenuScene_ID;
        public static new ManualLogSource Logger { get; private set; }


        // Variables for disabling the weird blue glow during the void sea cutscene (too hard...)
        //Color color = RainWorld.SaturatedGold * ((this.inEndingRoom && !rCam.voidSeaMode) ? 2f : 1f);

        internal readonly ShuqingRemixStoryChanges storyChanges = new ShuqingRemixStoryChanges();

        // Add hooks
        public void OnEnable()
        {
            Logger = base.Logger;

            On.RainWorld.OnModsInit += Extras.WrapInit(LoadResources);
            On.RainWorld.OnModsInit += ManualHooks;

            On.Room.Update += RoomLF_E05.UpdateTutorial;
            On.Room.Update += RoomRWS_wup3.UpdateTutorial;
            On.Room.Update += RoomRWS_pea2.UpdateTutorial;

            On.Player.Update += Player_Update_ExhaustionBubbles;
            On.Player.Update += Player_Update_LenientBoostChain;

            On.Player.TerrainImpact += Player_TerrainImpact_LenientBoostChain;

            // Insect weirdness....
            CosmeticInsectType.RegisterValues();
            MyCoolEpicHotAwesomeBuggeHooks.Hook();

            storyChanges.Hook();

        }
        public void OnDisable()
        {
            CosmeticInsectType.UnregisterValues();

            storyChanges.Unhook();
        }
        // Load any resources, such as sprites or sounds
        private void LoadResources(RainWorld rainWorld)
        {
            Shuqing_Name = new("Shuqing"); // This calls for the registered ExtEnum that SlugBase created
            Shuqing_SelectMenuScene_ID = new("slugcat_Shuqing");
            Shuqing_AltEndScene_ID = new("back_Shuqing");
        }

        

        internal static ShuqingRemixOptions options;
        private bool _isInit = false;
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
        public bool ShuqingExhausted;


        // Blows LizardBubbles if the Shuqing is exhausted.
        public void Player_Update_ExhaustionBubbles(On.Player.orig_Update orig, Player self, bool eu)
        {
            orig.Invoke(self, eu);
            // Only run the following code for the Shuqing!
            if (self.room.world.game.StoryCharacter != Shuqing_Name)
            {
                return;
            }

            ClassMechanicsShuqing_ExhaustionCheck(self);
            
            if (this.ShuqingExhausted)
            {
                if ( (int)(self.room.game.clock) % 4 == 0)
                {
                    PlayerBubble lizardBubble = new PlayerBubble(self.graphicsModule as PlayerGraphics, 1.5f, UnityEngine.Random.value, 2f + UnityEngine.Random.value, Shuqing_Plugin_getColor2(self) );
                    self.room.AddObject(lizardBubble);
                }
            }

        }


        private int ChainBoostLeniencyTime;
        private int ChainBoostLeniencyCooldown;
        private bool ChainBoostLeniencyIsVertical;
        private float ChainBoostLeniencyDirection;

        // Gives a small graze period for chaining boosts
        public void Player_TerrainImpact_LenientBoostChain(On.Player.orig_TerrainImpact orig, Player self, int chunk, IntVector2 direction, float speed, bool firstContact)
        {
            orig(self, chunk, direction, speed, firstContact);

            if (self.room.world.game.StoryCharacter != Shuqing_Name)
            {
                return;
            }
            else if (ModManager.MMF && MMF.cfgWallpounce.Value && !options.UntestedWallpounceLeniency.Value)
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
            
            // Only run the following code for the Shuqing!
            if (self.room.world.game.StoryCharacter != Shuqing_Name)
            {
                return;
            }
            // Only run if wallpounces are disabled.
            else if (ModManager.MMF && MMF.cfgWallpounce.Value && !options.UntestedWallpounceLeniency.Value)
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
                && (!isInvalidState || self.standing) ) //bodyMode == Player.BodyModeIndex.Crawl || self.animation == Player.AnimationIndex.CrawlTurn
            {
                if (!isMovingY) 
                {
                    Shuqing.ShuqingPlayer.PlayerHook.ShuqingJump(self, new Vector2((float)dir.x * 16f, 10f).normalized); 
                }
                else { Shuqing.ShuqingPlayer.PlayerHook.ShuqingJump(self); }
                
                ChainBoostLeniencyCooldown = 20;
            }

        }


        // Same as Shuqing_Jump, but adjusts the vector angle for horizontal and vertical boosts.
        private static void ShuqingJump_Remix(Action<Player> orig, Player self)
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
                dir = new Vector2( (float)self.flipDirection * Cos(options.BoostAngleVertical.Value), Sin(options.BoostAngleVertical.Value) );
            }

            // Horizontal boost.
            else if (Math.Abs(dir.y) < 0.5)
            {
                dir = new Vector2( (float)dir.x * Cos(options.BoostAngleHorizontal.Value), Sin(options.BoostAngleHorizontal.Value) );
            }
            Shuqing.ShuqingPlayer.PlayerHook.ShuqingJump(self, dir);
        }


        // Class for generating in-game tutorials...~!
        public class AbstractRoomTutorial
        {
            private string SaveDataID { get; set; }
            private string TriggerRoomName { get; set; }
            
            // for C# noobs (me): The last value indicates the function's return type. All other indicate argument types.
            // for void functions, use Action<>
            private Func<int, Room, bool> EmittingMessageEnded;
            private int minCycle { get; set; }

            public AbstractRoomTutorial(string _1, string _2, Func<int,Room, bool> _3, int _4 = -1)
            {
                SaveDataID = _1; TriggerRoomName = _2.ToLower(); EmittingMessageEnded = _3; minCycle = _4;
            }

            public void UpdateTutorial(On.Room.orig_Update orig, Room self)
            {
                orig(self);

                bool Tutorial_Started = self.game.GetStorySession.saveState.unrecognizedSaveStrings.Contains(SaveDataID+"-Begin");
                bool Tutorial_Ended = self.game.GetStorySession.saveState.unrecognizedSaveStrings.Contains(SaveDataID+"-End");

                // Quit if not playing a story campaign.
                if (self.game.session is not StoryGameSession)
                {
                    if (!Tutorial_Started) { this._message = 0; }
                    return;
                }
                // Quit if not playing as the Shuqing or if not at the tutorial room.
                else if (self.world.game.StoryCharacter != Shuqing_Name || self.roomSettings.name != TriggerRoomName)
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
                else if (options.HideTutorials.Value)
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
                        self.game.GetStorySession.saveState.unrecognizedSaveStrings.Add(SaveDataID+"-Begin");
                    }

                    if ( EmittingMessageEnded(this._message, self) )
                    {
                        self.game.GetStorySession.saveState.unrecognizedSaveStrings.Add(SaveDataID+"-End");
                    }
                    this._message++;
                }
            }

            private int _message;
        }

        private AbstractRoomTutorial RoomLF_E05   = new AbstractRoomTutorial("BoostTutorial", "lf_e05", BoostTutorial);
        private AbstractRoomTutorial RoomRWS_wup3 = new AbstractRoomTutorial("PoleBoostTutorial", "rws_wup3", PoleBoostTutorial);
        private AbstractRoomTutorial RoomRWS_pea2 = new AbstractRoomTutorial("ExhaustionCheatTutorial", "rws_pea2", ExhaustionCheatTutorial);


        // Tutorial for the (first!) major obstacle!
        // Note- Tutorials are not death persistent.
        public static bool BoostTutorial(int message, Room self)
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
        public static bool PoleBoostTutorial(int message, Room self)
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
        public static bool ExhaustionCheatTutorial(int message, Room self)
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


    }


}