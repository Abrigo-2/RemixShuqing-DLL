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
    internal class ShuqingRemixStoryChanges
    {
        public static void Hook()
        {
            On.GhostConversation.AddEvents += Ghost_AddEvents;

            On.Room.Loaded += Room_Loaded;
            On.PlacedObject.GenerateEmptyData += ConversationSpeaker_GenerateEmptyData;
            On.DevInterface.ObjectsPage.CreateObjRep += ConversationSpeaker_CreateObjRep;

            On.RainWorldGame.GoToRedsGameOver += StartShuqingAltEnding;
            On.Menu.SlugcatSelectMenu.SlugcatPage.AddAltEndingImage += Add_ShuqingBack_AltEndingImage;
        }

        public static void Unhook()
        {
            On.GhostConversation.AddEvents -= Ghost_AddEvents;

            On.Room.Loaded -= Room_Loaded;
            On.PlacedObject.GenerateEmptyData -= ConversationSpeaker_GenerateEmptyData;
            On.DevInterface.ObjectsPage.CreateObjRep -= ConversationSpeaker_CreateObjRep;

            On.RainWorldGame.GoToRedsGameOver -= StartShuqingAltEnding;
            On.Menu.SlugcatSelectMenu.SlugcatPage.AddAltEndingImage -= Add_ShuqingBack_AltEndingImage;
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
                    if (self.roomSettings.placedObjects[i].type == DevtoolsType.ConversationSpeaker)
					{
                        self.AddObject(new PhantomConversationSpeaker(self, self.roomSettings.placedObjects[i]));
                    }
                }
            }
        }

        private static void ConversationSpeaker_GenerateEmptyData(On.PlacedObject.orig_GenerateEmptyData orig, PlacedObject self)
        {
            if (self.type == DevtoolsType.ConversationSpeaker)
            {
                self.data = new PlacedObject.ResizableObjectData(self);
                return;
                
            }
            orig( self);
        }

        private static void ConversationSpeaker_CreateObjRep(On.DevInterface.ObjectsPage.orig_CreateObjRep orig, DevInterface.ObjectsPage self, PlacedObject.Type tp, PlacedObject pObj)
        {
            if (tp == DevtoolsType.ConversationSpeaker)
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


    public class PhantomConversationSpeaker : UpdatableAndDeletable, Conversation.IOwnAConversation
    {

        public DialogBox dialogBox;

        public PhantomConversationSpeaker(Room room, PlacedObject placedObject)
        {
            this.placedObject = placedObject;
            this.pos = placedObject.pos;
            this.rad = (placedObject.data as PlacedObject.ResizableObjectData).Rad;
            this.room = room;

            this.players = room.game.Players;

            this.conversationSaveID = room.roomSettings.name + "-PhantomSpoke";
            this.conversationStartedAndSaved = room.game.GetStorySession.saveState.unrecognizedSaveStrings.Contains(conversationSaveID);

            this.id = room.roomSettings.name;
        }
        public Vector2 pos;
        public float rad;
        public PlacedObject placedObject;
        public PhantomConversation currentConversation;
        public string id;
        private List<AbstractCreature> players;

        public bool conversationActive;
        private string conversationSaveID;
        private bool conversationStartedAndSaved;
        private int conversationStartedButPlayerLeftCounter;


        // heck yeah babei lemme just hardcode a buncha values letsgoooooooo
        public override void Update(bool eu)
        {
            if (this.room == null) return;
            if (this.room.game == null) return;

            if (endingStarted)
            {
                endingStartCounter++;
                if (endingStartCounter > endingStartCounterMax)
                {
                    this.room.game.GoToRedsGameOver();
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
                    if (this.PlayerLeftConversation())
                    {
                        this.conversationActive = false;
                        return;
                    }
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
                dialogBox = this.room.game.cameras[0].hud.InitDialogBox();
            }
            this.currentConversation = new PhantomConversation(ConversationID.Unidentified, this, dialogBox);
            this.conversationActive = true;

            room.game.GetStorySession.saveState.unrecognizedSaveStrings.Add(conversationSaveID);
            this.conversationStartedAndSaved = true;

            this.id = this.room.roomSettings.name;
        }

        private bool PlayerLeftConversation()
        {
            if (this.id == "rws_lizai")
            {
                if (this.dialogBox != null) this.dialogBox.Interrupt("Okay, bye!", 0);
                return true;
            }
            else if (this.id == "rws_shuqend")
            {
                if (this.dialogBox != null) this.dialogBox.Interrupt("WHERE ARE YOU GOING!?", 0);

                for (int i = 0; i < this.players.Count; i++)
                {
                    if (this.players[i].realizedCreature != null)
                    {
                        if (i==0)
                            this.players[0].realizedCreature.room.PlaySound(SoundID.Firecracker_Bang, this.room.game.Players[i].realizedCreature.mainBodyChunk, false, 1f, 0.87f);
                        this.players[i].realizedCreature.room.AddObject(new ShockWave((this.room.game.Players[i].realizedCreature.graphicsModule as PlayerGraphics).head.pos, 100f, 0.07f, 6, false));

                        this.players[i].realizedCreature.Stun(555);
                    }
                }


                this.room.game.GoToRedsGameOver();
                this.endingStarted = false;
                endingStartCounter = 0;

                return true;
            }

            return false;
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
        public int endingStartCounterMax = 40;
        
    }


    public class PhantomConversation : Conversation
    {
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

                string playername = "beast";

                AddText(this, "Took you long enough.");
                AddText(this, "Did you expect me to hold your paw?<LINE>I've been waiting here for ages!");
                AddText(this, "Now, let's see how you did...");
                if (karma <= 1)
                {
                    AddText(this, "...you look dirty, squalid, miserable, etc, among others.");
                    AddText(this, "That might be a problem, since I was counting on you being<LINE> able to keep up... Oh well. I'll figure that out.");
                }
                else if (karma == 2)
                {
                    playername = "friend";
                    AddText(this, "You look... okay. Nice. I was hoping you wouldn't become<LINE>lizard grub by the time I found you, and you've succeeded in<LINE>not doing that. Good job.");
                }
                else if (karma <= 6)
                {
                    playername = "survivor";
                    AddText(this, "...what's this? There's not a scratch on you! Amazing! ");
                    AddText(this, "You have officialy survived. Clap clap. Consider yourself psychologically <LINE>patted on the back, which I'd normally do physically.");
                }
                else if (karma <= 8)
                {
                    playername = "survivor";
                    AddText(this, "...Interesting. You turned out better than expected.<LINE>Much better than expected.");
                    AddText(this, "Maybe abandonment is actually kinda good for you?<LINE>...What, I'm kidding! It's funny! Yes it is!");
                }
                else
                {
                    playername = "cheater";
                    AddText(this, "...how did you get 10 karma?");
                }


                AddText(this, "Unforunately, there seems to be a huge wall in the way. <LINE>There's no way around it. Don't even try.");
                AddText(this, "But! It's fine! It's totally fine!<LINE>At least I know where you're at.");
                AddText(this, "Now, please do us both a favor and remain STILL while <LINE>I make my way over there. Can you do that? Excellent!");
                AddText(this, "I'll see you soon, little <PLAYERNAME>.".Replace("<PLAYERNAME>", playername));

                AddSpecialEvent(this, "RivEndingFade");
                AddSpecialEvent(this, "RivEndingCredits");
            }
            else if (speaker.room.roomSettings.name == "rws_lizai")
            {
                AddText(this, "Hey! Stop! Wait a second!");
                AddText(this, "Hello! It is me. The quote-unquote \"developer\".");
                AddText(this, "I say, in quotes, because most of the cool stuff <LINE>in this mod, is made by other people!");
                AddText(this, "I hope I've managed to make a somewhat tone-cohesive campaign. <LINE>Hope it was worth your time!");
                AddText(this, "For the Shuqing's developer: Hi! <LINE>During the ascension cutscene, you can disable the Shuqing's glow with <LINE>PlayerGraphic's \"inEndingRoom\" property...! I think!");
                AddText(this, "For the Southwest Exit's developer: Hi! <LINE>please please pleaseee split the region into smaller chunks. <LINE>My laptop is low-end and it makes it whirr like crazy!");

                AddText(this, "Speaking of which...! The ascension ending! <LINE>You're curious, aren't you! Wanna see it?");
                AddText(this, "Then follow the cable exiting my chamber! It should take you toward <LINE>those gates in Farm Arrays you couldn't access before.");
                AddText(this, "Make sure not to trip down on your way there! Toodles~");
            }
        }

        public PhantomConversationSpeaker speaker;
    }

}