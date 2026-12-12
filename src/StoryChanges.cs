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
using static ShuqingRemixConversationID;

public class ShuqingRemixConversationID
{
    public static Conversation.ID Unidentified;
    public static PlacedObject.Type ConversationSpeaker;

    public static void RegisterValues()
    {
        Unidentified = new Conversation.ID("Unidentified", true);
        ConversationSpeaker = new PlacedObject.Type("ConversationSpeaker", true);
    }

    public static void UnregisterValues()
    {
        if (Unidentified != null) { Unidentified.Unregister(); Unidentified = null; }
        if (ConversationSpeaker != null) { ConversationSpeaker.Unregister(); ConversationSpeaker = null; }
    }
}


namespace ShuqingRemix.StoryChanges
{

    internal class ShuqingRemixStoryChanges
    {
        public static void Hook()
        {
            On.GhostConversation.AddEvents += Ghost_AddEvents;

            On.Room.Loaded += Room_Loaded;
            On.PlacedObject.GenerateEmptyData += ConversationSpeaker_GenerateEmptyData;
            On.DevInterface.ObjectsPage.CreateObjRep += ConversationSpeaker_CreateObjRep;

            On.Menu.SlugcatSelectMenu.SlugcatPage.AddAltEndingImage += Add_ShuqingBack_AltEndingImage;
        }

        public static void Unhook()
        {
            On.GhostConversation.AddEvents -= Ghost_AddEvents;
        }

        // Overwrite existing echo dialogue.
        private static void Text(GhostConversation conversation, string text)
        {
            conversation.events.Add(new Conversation.TextEvent(conversation, 0, text, 0));
        }

        private static void Ghost_AddEvents(On.GhostConversation.orig_AddEvents orig, GhostConversation self)
        {
            if (self.ghost.room.world.game.StoryCharacter == ShuqingRemixFeatures.Shuqing_Name || self.id == Conversation.ID.Ghost_LF)
            {
                Text(self, "Funny... Very funny.");
                Text(self, "A rusting, staleness lingers in the air, as vapid humidity condenses.");
                Text(self, "The weather has become... unbearable. I envy not your pointed snout.");
                Text(self, "Yet the grasses linger the same, gingerly frolicking with the wind.");
                Text(self, "Most... amusing.");
                return;
            }
            else 
            { 
                orig(self); 
            }
            
        }

        // Add the custom phantom speaker.
        private static void Room_Loaded(On.Room.orig_Loaded orig, Room self)
        {
            orig(self);

            if (self.game != null)
            {
                for (int i = 0; i < self.roomSettings.placedObjects.Count; i++)
                {
                    if (self.roomSettings.placedObjects[i].type == ShuqingRemixConversationID.ConversationSpeaker)
					{
                        self.AddObject(new PhantomConversationSpeaker(self, self.roomSettings.placedObjects[i]));
                    }
                }
            }
        }

        private static void ConversationSpeaker_GenerateEmptyData(On.PlacedObject.orig_GenerateEmptyData orig, PlacedObject self)
        {
            if (self.type == ShuqingRemixConversationID.ConversationSpeaker)
            {
                self.data = new PlacedObject.ResizableObjectData(self);
                return;
                
            }
            orig( self);
        }

        private static void ConversationSpeaker_CreateObjRep(On.DevInterface.ObjectsPage.orig_CreateObjRep orig, DevInterface.ObjectsPage self, PlacedObject.Type tp, PlacedObject pObj)
        {
            if (tp == ShuqingRemixConversationID.ConversationSpeaker)
            {
                if (pObj == null)
                {
                    pObj = new PlacedObject(tp, null);
                    pObj.pos = self.owner.room.game.cameras[0].pos + Vector2.Lerp(self.owner.mousePos, new Vector2(-683f, 384f), 0.25f) + Custom.DegToVec(UnityEngine.Random.value * 360f) * 0.2f;
                    self.RoomSettings.placedObjects.Add(pObj);
                }

                PlacedObjectRepresentation placedObjectRepresentation = null;
                placedObjectRepresentation = new ResizeableObjectRepresentation(self.owner, tp.ToString() + "_Rep", self, pObj, tp.ToString(), true);

                if (placedObjectRepresentation != null)
                {
                    self.tempNodes.Add(placedObjectRepresentation);
                    self.subNodes.Add(placedObjectRepresentation);
                }
            }
            else
            {
                orig(self, tp, pObj);
            }
            
        }


        // Add alt ending scene.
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
                //this.flatMode = (menu.manager.rainWorld.flatIllustrations || (ModManager.MMF && (menu.manager.rainWorld.options.quality == Options.Quality.MEDIUM || menu.manager.rainWorld.options.quality == Options.Quality.LOW)));

                self.slugcatImage = new Menu.InteractiveMenuScene(self.menu, self, sceneID);
                self.subObjects.Add(self.slugcatImage);
            }
            else
            {
                orig(self);
            }
        }
        

    }


    public class PhantomConversationSpeaker : UpdatableAndDeletable, Conversation.IOwnAConversation
    {

        public DialogBox dialogBox;
        /*
        {
            get
            {
                if (this.currentConversation != null)
                {
                    return this.currentConversation.dialogBox;
                }
                if (this.room.game.cameras[0].hud.dialogBox == null)
                {
                    this.room.game.cameras[0].hud.InitDialogBox();
                }
                return this.room.game.cameras[0].hud.dialogBox;
            }
        }
        */

        public PhantomConversationSpeaker(Room room, PlacedObject placedObject)
        {
            this.placedObject = placedObject;
            this.pos = placedObject.pos;
            this.rad = (placedObject.data as PlacedObject.ResizableObjectData).Rad;
            this.room = room;

            this.conversationSaveID = room.roomSettings.name + "-PhantomSpoke";
            this.conversationStartedAndSaved = room.game.GetStorySession.saveState.unrecognizedSaveStrings.Contains(conversationSaveID);
        }
        public Vector2 pos;
        public float rad;
        public PlacedObject placedObject;
        public PhantomConversation currentConversation;
        public string id;

        public bool conversationActive;
        private string conversationSaveID;
        private bool conversationStartedAndSaved;
        private int conversationStartedButPlayerLeftCounter;


        // heck yeah babei lemme just hardcode a buncha values letsgoooooooo
        public override void Update(bool eu)
        {
            if (endingStarted)
            {
                endingStartCounter++;
                if (endingStartCounter > endingStartCounterMax)
                {
                    StartAltEnding();
                    endingStarted = false;
                    endingStartCounter = 0;
                    return;
                }
            }

            base.Update(eu);

            if (this.room.game.session is not StoryGameSession)
            {
                return;
            }

            // Currently playing message.
            else if (this.currentConversation != null && this.conversationActive)
            {
                this.currentConversation.Update();
                if (!this.room.ViewedByAnyCamera(this.pos, 100f))
                {
                    this.conversationStartedButPlayerLeftCounter++;
                }
                else { this.conversationStartedButPlayerLeftCounter = 0; }
            
                if (this.currentConversation.slatedForDeletion )
                {
                    this.conversationActive = false;
                }
                if (this.conversationStartedButPlayerLeftCounter > 40)
                {
                    this.PlayerLeftConversation();
                }
            }


            // Stop message from starting if it has already begun.
            else if (this.currentConversation != null || this.conversationActive || this.conversationStartedAndSaved)
            {
                return;
            }
            else
            {
                for (int i = 0; i < this.room.game.Players.Count; i++)
                {
                    if (this.room.game.Players[i].Room == this.room.abstractRoom)
                    {
                        if  ( 
                            this.room.game.Players[i].realizedCreature != null 
                            && Custom.DistLess(
                                this.room.game.Players[i].realizedCreature.mainBodyChunk.pos, 
                                this.pos, this.rad)
                            )
                        {
                            this.StartConversation();
                        }
                    }
                }
            }
        }

        private void StartConversation()
        {
            if (this.room.game.cameras[0].hud.dialogBox == null)
            {
                this.room.game.cameras[0].hud.InitDialogBox();
            }
            this.currentConversation = new PhantomConversation(ShuqingRemixConversationID.Unidentified, this, this.room.game.cameras[0].hud.dialogBox);
            this.conversationActive = true;

            room.game.GetStorySession.saveState.unrecognizedSaveStrings.Add(conversationSaveID);
            this.conversationStartedAndSaved = true;

            this.id = this.room.roomSettings.name;
        }

        private void PlayerLeftConversation()
        {
            if (this.id == "rws_lizai")
            {
                this.conversationActive = false;
            }
            else if (this.id == "rws_shuqend")
            {
                this.endingStarted = true;
            }
        }

        public string ReplaceParts(string s)
        {
            return s;
        }
        public void SpecialEvent(string eventName)
        {
            if (eventName == "RivEndingFade")
            {
                RainWorldGame.BeatGameMode(this.room.game, false);
                RoomSettings.RoomEffect effect = this.room.roomSettings.GetEffect(MoreSlugcatsEnums.RoomEffectType.Advertisements);
                if (effect != null)
                {
                    effect.amount = 0f;
                }
                this.room.AddObject(new FadeOut(this.room, Color.black, 200f, false));
            }
            if (eventName == "RivEndingCredits")
            {
                this.endingStarted = true;
            }
        }

        public bool endingStarted;
        public int endingStartCounter;
        public int endingStartCounterMax = 220;
        private void StartAltEnding()
        {
            Room room = this.room;
            RainWorldGame game = room.game;
            ProcessManager manager = game.manager;
            RainWorld rainWorld = manager.rainWorld;
            PlayerProgression progression = rainWorld.progression;
            SaveState state = game.GetStorySession.saveState;
            DeathPersistentSaveData data = state.deathPersistentSaveData;

            game.cameras[0].ExitCutsceneMode();
            MusicPlayer musicPlayer = manager.musicPlayer;
            if (musicPlayer != null)
            {
                musicPlayer.FadeOutAllSongs(20f);
            }
            //CustomScene selectMenuScene;
            /*if ( SlugBase.Assets.CustomScene.Registry
                .TryGet(ShuqingRemixFeatures.Shuqing_SelectMenuScene_ID, out selectMenuScene) )
            {
                selectMenuScene.SetSelectMenuScene(state, ShuqingRemixFeatures.Shuqing_AltEndScene_ID);
            }*/

            bool flag2 = !rainWorld.saveBackedUp;
            if (flag2)
            {
                rainWorld.saveBackedUp = true;
                progression.BackUpSave("_Backup");
            }
            SaveState.forcedEndRoomToAllowwSave = "RWS_emhillshelt2";
            state.SessionEnded(game, true, false);
            SaveState.forcedEndRoomToAllowwSave = "";

            manager.statsAfterCredits = true;
            manager.desiredCreditsSong = "RW_8 - Sundown";
            manager.RequestMainProcessSwitch(ProcessManager.ProcessID.Credits);

            SlugBase.Assets.CustomScene.SetSelectMenuScene(state, ShuqingRemixFeatures.Shuqing_AltEndScene_ID);
            data.altEnding = true;
            data.ascended = false;
            manager.specialUnlockText = "";
            state.denPosition = "RWS_emhillshelt2";
            progression.SaveWorldStateAndProgression(false);
        }

    }


    public class PhantomConversation : Conversation
    {
        // Token: 0x06001759 RID: 5977 RVA: 0x001A2CCE File Offset: 0x001A0ECE
        public PhantomConversation(Conversation.ID id, PhantomConversationSpeaker speaker, DialogBox dialogBox) : base(speaker, id, dialogBox)
        {
            this.speaker = speaker;
            this.currentSaveFile = speaker.room.game.StoryCharacter;
            this.AddEvents();
        }

        private static void AddText(PhantomConversation conversation, string text)
        {
            conversation.events.Add(new Conversation.TextEvent(conversation, 0, text, 20));
        }
        private static void AddSpecialEvent(PhantomConversation conversation, string eventName, int wait=0)
        {
            conversation.events.Add(new Conversation.SpecialEvent(conversation, wait, eventName));
        }


        public override void AddEvents()
        {
            // ignore the ID mwahahhaha
            if (speaker.room.roomSettings.name == "lf_b05")
            {
                AddText(this, "Behold this empty husk of a land... <LINE>losers.");
                AddText(this, "It is sad... And moldy!");
                AddText(this, "Behold this empty husk of a land... <LINE>losers.");
                AddText(this, "It is sad... And joldy!");

            }
            else if (speaker.room.roomSettings.name == "rws_shuqend")
            {
                // Change intro dialogue based on current karma level.
                int karma = speaker.room.game.GetStorySession.saveState.deathPersistentSaveData.karma;

                AddText(this, "Lo and behold: The little beast!");
                if (karma <= 1)
                {
                    AddText(this, "Gnarly, feral and frazzled! Whatever happened to you!? <LINE>You look even more like a beast since we parted ways!");
                    AddText(this, "Was the journey hazardous on your meager complexion? I hope not!");
                }
                else if (karma == 2)
                {
                    AddText(this, "Tough like a waternut! Journey treat you well? <LINE>You haven't aged a flick since we parted ways!");
                }
                else if (karma <= 6)
                {
                    AddText(this, "Eager, nimble and dainty as a wingscale! The Journey seems to've <LINE>done wonders for your complexion!");
                    AddText(this, "You look even better than since we parted ways! <LINE>What's an agile little sprout need me for?");
                }
                else if (karma <= 8)
                {
                    AddText(this, "Such refinery! Such elegance! Someone must've done their due diligence~!");
                    AddText(this, "By the flickering of your retina, I can tell; <LINE>The Journey's done in and away with you.");
                    AddText(this, "Hahah! Excellent, excellent!");
                }
                else
                {
                    AddText(this, "...how on earth did you get 10 karma?");
                }


                AddText(this, "Alas, it's a bust: As Luck would <LINE>have it, there's no way around this thick wall.");
                AddText(this, "But! Don't give up hope!<LINE> I'll find a way, were it to cost an eye!");
                AddText(this, "Stay sharp, 'lest you become lizard grub!");
                AddText(this, "...I'll see you soon! Little beast...!");

                AddSpecialEvent(this, "RivEndingFade");
                AddSpecialEvent(this, "RivEndingCredits");
            }
            else if (speaker.room.roomSettings.name == "rws_lizai")
            {
                AddText(this, "Hey! Stop! Wait a second!");
                AddText(this, "Hello! It is me. The quote-unquote \"developer\".");
                AddText(this, "I say, in quotes, because most of the cool stuff <LINE>in this mod, is made by other people!");
                AddText(this, "I hope I've managed to make a somewhat tone-cohesive campaign. <LINE>Hope it was worth your time~!");
                AddText(this, "For the Shuqing's developer: Hi! <LINE>During the ascension cutscene, you can disable the Shuqing's glow with <LINE>PlayerGraphic's \"inEndingRoom\" property...! I think!");
                AddText(this, "For the Southwest Exit's developer: Hi! <LINE>please please pleaseee split the region into smaller chunks. <LINE>My laptop is low-end and it makes it whirr like crazy!");

                AddText(this, "Speaking of which...! The ascension ending! <LINE>You're curious, aren't you! Wanna see it?");
                AddText(this, "Then follow the cable exiting my chamber! It should take you toward <LINE>those gates in Farm Arrays you couldn't access before.");
                AddText(this, "Make sure not to trip down on your way there! Toodles~");
            }
        }

        // Token: 0x04001510 RID: 5392
        public PhantomConversationSpeaker speaker;
    }

}