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
    // Add the custom phantom (disembodied) speaker.
    internal class PhantomSpeakerObject
    {
        public static void Hook()
        {
            On.Room.Loaded += Room_Loaded;
            On.PlacedObject.GenerateEmptyData += ConversationSpeaker_GenerateEmptyData;
            On.DevInterface.ObjectsPage.CreateObjRep += ConversationSpeaker_CreateObjRep;
        }

        public static void Unhook()
        {
            On.Room.Loaded -= Room_Loaded;
            On.PlacedObject.GenerateEmptyData -= ConversationSpeaker_GenerateEmptyData;
            On.DevInterface.ObjectsPage.CreateObjRep -= ConversationSpeaker_CreateObjRep;
        }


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
            orig(self);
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

    }
}
