using DevInterface;
using HUD;
using IL;
using MoreSlugcats;
using Music;
using On;
using RWCustom;
using ShuqingRemix;
using SlugBase.Assets;
using SlugBase.SaveData;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Text.RegularExpressions;
using UnityEngine;


namespace ShuqingRemix.StoryChanges
{
    internal class StoryChangesHooks
    {
        public static void Hook()
        {
            On.GhostConversation.AddEvents += EchoDialogues.Ghost_AddEvents;

            PhantomSpeakerObject.Hook();

            On.RainWorldGame.GoToRedsGameOver += StartShuqingAltEnding;
            On.Menu.SlugcatSelectMenu.SlugcatPage.AddAltEndingImage += Add_ShuqingBack_AltEndingImage;
        }

        public static void Unhook()
        {
            On.GhostConversation.AddEvents -= EchoDialogues.Ghost_AddEvents;

            PhantomSpeakerObject.Unhook();

            On.RainWorldGame.GoToRedsGameOver -= StartShuqingAltEnding;
            On.Menu.SlugcatSelectMenu.SlugcatPage.AddAltEndingImage -= Add_ShuqingBack_AltEndingImage;
        }
        

        // Add alt ending character select images.
        public static void Add_ShuqingBack_AltEndingImage(On.Menu.SlugcatSelectMenu.SlugcatPage.orig_AddAltEndingImage orig, Menu.SlugcatSelectMenu.SlugcatPage self)
        {
            if (self.slugcatNumber == ShuqingRemixFeatures.Shuqing_Name)
            {
                Menu.MenuScene.SceneID sceneID = ShuqingRemixFeatures.Shuqing_AltEndScene_ID;

                self.imagePos = new Vector2(683f, 484f);
                self.sceneOffset = default;
                self.slugcatDepth = 1f;

                if (SlugBase.Assets.CustomScene.Registry.TryGet(sceneID, out CustomScene AltEndScene))
                {
                    self.sceneOffset = (Vector2)AltEndScene.SelectMenuOffset;
                    self.sceneOffset.x -= (1366f - self.menu.manager.rainWorld.options.ScreenSize.x) / 2f;
                    self.slugcatDepth = (float)AltEndScene.SlugcatDepth;
                }

                // Enable flatmode if not the higgest quality setting. Should check it out with slugbase...
                // if (ModManager.MMF && world.game.rainWorld.options.quality == Options.Quality.LOW)
                //this.flatMode = (menu.manager.rainWorld.flatIllustrations || (ModManager.MMF && (menu.manager.rainWorld.options.quality == Options.Quality.MEDIUM || menu.manager.rainWorld.options.quality == Options.Quality.LOW)));

                self.slugcatImage = new Menu.InteractiveMenuScene(self.menu, self, sceneID);
                self.subObjects.Add(self.slugcatImage);
            }
            else
            {
                orig(self);
            }
        }

        public static void StartShuqingAltEnding(On.RainWorldGame.orig_GoToRedsGameOver orig, RainWorldGame game)
        {
            if (game.StoryCharacter == ShuqingRemixFeatures.Shuqing_Name)
            {
                game.cameras[0].ExitCutsceneMode();

                SaveState save = game.GetStorySession.saveState;
                save.denPosition = "RWS_emhillshelt2";
                save.deathPersistentSaveData.altEnding = true;
                save.deathPersistentSaveData.ascended = false;
                save.AppendCycleToStatistics(game.Players[0].realizedCreature as Player, game.GetStorySession, false, 0);

                game.manager.statsAfterCredits = true;
            }

            orig(game);
        }
    }

    

    
}