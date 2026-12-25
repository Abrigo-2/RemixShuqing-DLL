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
            On.Player.ctor += ShuqingRemix_ctor;
            On.Player.Update += BoostingTweaks.Player_Update_ExhaustionBubbles;
            On.Player.Update += BoostingTweaks.Player_Update_LenientBoostChain;
            On.Player.TerrainImpact += BoostingTweaks.Player_TerrainImpact_LenientBoostChain;
        }
        public static void Unhook()
        {
            On.RoomSpecificScript.AddRoomSpecificScript -= AddRoomSpecificTutorials;

            On.Player.ctor -= ShuqingRemix_ctor;
            On.Player.Update -= BoostingTweaks.Player_Update_ExhaustionBubbles;
            On.Player.Update -= BoostingTweaks.Player_Update_LenientBoostChain;
            On.Player.TerrainImpact -= BoostingTweaks.Player_TerrainImpact_LenientBoostChain;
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

        private static void ShuqingRemix_ctor(On.Player.orig_ctor orig, Player self, AbstractCreature abstractCreature, World world)
        {
            orig(self, abstractCreature, world);
            ShuqingModuleManager.PlayerModules.Add(self, new ShuqingModuleManager.ShuqingModule(self));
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
