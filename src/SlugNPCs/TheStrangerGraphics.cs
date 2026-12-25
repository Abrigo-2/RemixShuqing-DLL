using BepInEx.Logging;
using JollyCoop;
using MonoMod.RuntimeDetour;
using MoreSlugcats;
using RWCustom;
using Shuqing.ShuqingPlayer;
using SlugBase.DataTypes;
using SlugBase.SaveData;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.Serialization;
using UnityEngine;
using Color = UnityEngine.Color;

namespace ShuqingRemix.SlugNPCs
{
    internal class TheStrangerGraphicsHooks
    {
        public static void Hook()
        {
            On.PlayerGraphics.InitiateSprites += StrangerNPC_PlayerGraphics_InitiateSprites;
            On.PlayerGraphics.ApplyPalette += StrangerNPC_PlayerGraphics_ApplyPalette;
            On.PlayerGraphics.DrawSprites += StrangerNPC_PlayerGraphics_DrawSprites;
            On.PlayerGraphics.Update += StrangerNPC_PlayerGraphics_Update;
        }
        public static void Unhook()
        {
            On.PlayerGraphics.InitiateSprites -= StrangerNPC_PlayerGraphics_InitiateSprites;
            On.PlayerGraphics.ApplyPalette -= StrangerNPC_PlayerGraphics_ApplyPalette;
            On.PlayerGraphics.DrawSprites -= StrangerNPC_PlayerGraphics_DrawSprites;
            On.PlayerGraphics.Update -= StrangerNPC_PlayerGraphics_Update;
        }


        private static void StrangerNPC_PlayerGraphics_InitiateSprites(On.PlayerGraphics.orig_InitiateSprites orig, PlayerGraphics self, RoomCamera.SpriteLeaser sLeaser, RoomCamera rCam)
        {
            orig(self, sLeaser, rCam);

            bool isStranger = (self.player.isNPC && self.player.abstractCreature.ID.RandomSeed == ShuqingRemixFeatures.TheStrangerID.RandomSeed);
            TheStrangerModuleManager.TheStrangerModule playerModule;

            if (isStranger && TheStrangerModuleManager.PlayerModules.TryGetValue(self.player, out playerModule))
            {
                self.markBaseAlpha = 1f;

                // Body (neck fluff)
                sLeaser.sprites[0].element = Futile.atlasManager.GetElementWithName("TheStrangerBodyA");
                sLeaser.sprites[0].scaleY *= logproperty_chestHeight;

                // Eye pupils...
                playerModule.StrangerSpritesLength = sLeaser.sprites.Length;
                Array.Resize<FSprite>(ref sLeaser.sprites, playerModule.StrangerSpritesLength + 1);
                sLeaser.sprites[playerModule.StrangerSpritesLength] = new FSprite("FaceA0", true);

                TriangleMesh.Triangle[] tris =
                [
                    new TriangleMesh.Triangle(0, 1, 2),
                new TriangleMesh.Triangle(1, 2, 3),
                new TriangleMesh.Triangle(4, 5, 6),
                new TriangleMesh.Triangle(5, 6, 7),
                new TriangleMesh.Triangle(8, 9, 10),
                new TriangleMesh.Triangle(9, 10, 11),
                new TriangleMesh.Triangle(12, 13, 14),
                new TriangleMesh.Triangle(2, 3, 4),
                new TriangleMesh.Triangle(3, 4, 5),
                new TriangleMesh.Triangle(6, 7, 8),
                new TriangleMesh.Triangle(7, 8, 9),
                new TriangleMesh.Triangle(10, 11, 12),
                new TriangleMesh.Triangle(11, 12, 13)
                ];
                TriangleMesh triangleMesh = new TriangleMesh("Futile_White", tris, true, false);
                sLeaser.sprites[2] = triangleMesh;

                self.AddToContainer(sLeaser, rCam, null);
            }
        }

        private static void StrangerNPC_PlayerGraphics_Update(On.PlayerGraphics.orig_Update orig, PlayerGraphics self)
        {
            orig(self);

            bool isStranger = (self.player.isNPC && self.player.abstractCreature.ID.RandomSeed == ShuqingRemixFeatures.TheStrangerID.RandomSeed);

            if (isStranger)
            {
                float nextAlpha = 1f - 0.22f * Mathf.Pow(UnityEngine.Random.value, 4f);
                if (self.player.dead)
                    nextAlpha = 0f;

                // Trying to use lerp here just doesn't work apparently.
                self.markAlpha = Mathf.Lerp(self.lastMarkAlpha, nextAlpha, 0.0333f);
            }
        }

        private static void StrangerNPC_PlayerGraphics_ApplyPalette(On.PlayerGraphics.orig_ApplyPalette orig, PlayerGraphics self, RoomCamera.SpriteLeaser sLeaser, RoomCamera rCam, RoomPalette palette)
        {
            orig(self, sLeaser, rCam, palette);

            bool isStranger = ((self.player.isNPC || self.player.isSlugpup) && self.player.abstractCreature.ID.RandomSeed == ShuqingRemixFeatures.TheStrangerID.RandomSeed);
            if (isStranger)
            {
                // Color tail!
                TriangleMesh triangleMesh = (sLeaser.sprites[2] as TriangleMesh);
                int tailLength = triangleMesh.verticeColors.Length;
                for (int j = 0; j < tailLength; j++)
                {
                    float nearnessToTailTip = (float)(j / 2) * 2f / (float)(tailLength - 1);

                    float tailColorationStart = logproperty_tailColorationStart;
                    triangleMesh.verticeColors[j] = StrangerNPC_GradientTailColor(tailColorationStart, Mathf.Lerp(0f, 1f, nearnessToTailTip), sLeaser.sprites[0].color);
                }
                triangleMesh.Init(FFacetType.Triangle, triangleMesh.element, tailLength);
            }

        }

        private static void StrangerNPC_PlayerGraphics_DrawSprites(On.PlayerGraphics.orig_DrawSprites orig, PlayerGraphics self, RoomCamera.SpriteLeaser sLeaser, RoomCamera rCam, float timeStacker, Vector2 camPos)
        {
            orig(self, sLeaser, rCam, timeStacker, camPos);

            if (rCam.room.game.DEBUGMODE)
                return;

            bool isStranger = (self.player.abstractCreature.ID.RandomSeed == ShuqingRemixFeatures.TheStrangerID.RandomSeed);
            TheStrangerModuleManager.TheStrangerModule playerModule;

            if (!isStranger || !TheStrangerModuleManager.PlayerModules.TryGetValue(self.player, out playerModule))
                return;

            // Head!
            sLeaser.sprites[3].element = Futile.atlasManager.GetElementWithName("TheStranger" + sLeaser.sprites[3].element.name);
            sLeaser.sprites[3].y += logproperty_headpos;

            if (sLeaser.sprites.Length >= playerModule.StrangerSpritesLength)
            {
                // Eye Pupils!
                int startSprite = playerModule.StrangerSpritesLength;
                sLeaser.sprites[startSprite].element = Futile.atlasManager.GetElementWithName("TheStranger" + sLeaser.sprites[9].element.name);
                sLeaser.sprites[startSprite].color = new Color(1f, 1f, 1f, 2f) - rCam.currentPalette.blackColor;
                sLeaser.sprites[startSprite].isVisible = self.player.Consious;
                sLeaser.sprites[startSprite].alpha = sLeaser.sprites[9].alpha;

                sLeaser.sprites[startSprite].x = Mathf.Lerp(sLeaser.sprites[9].x, sLeaser.sprites[3].x, 0.55f);
                sLeaser.sprites[startSprite].y = Mathf.Lerp(sLeaser.sprites[9].y, sLeaser.sprites[3].y, 0.55f);
                sLeaser.sprites[startSprite].y -= 1f;

                playerModule.StrangerREMTick++;
                if (playerModule.StrangerREMTick % 4 == 0)
                {
                    float randomEyeshift = Mathf.Pow(UnityEngine.Random.value, 0.8f);
                    float randomEyeside = Mathf.Abs(-0.5f + UnityEngine.Random.value);
                    playerModule.StrangerREMShift = 3.0f * randomEyeside * randomEyeshift;
                }
                sLeaser.sprites[startSprite].x += playerModule.StrangerREMShift;

                sLeaser.sprites[startSprite].rotation = sLeaser.sprites[9].rotation;
            }

            // Eyes, acting as eye sockets.
            sLeaser.sprites[9].element = Futile.atlasManager.GetElementWithName("TheStrangerEyeSockets" + sLeaser.sprites[9].element.name);
            sLeaser.sprites[9].color = Color.Lerp(rCam.currentPalette.blackColor, new Color(1f, 1f, 1f, 2f) - rCam.currentPalette.blackColor, self.player.npcStats.EyeColor);

            // Eye position.
            sLeaser.sprites[9].x = Mathf.Lerp(sLeaser.sprites[9].x, sLeaser.sprites[3].x, 0.8f);
            sLeaser.sprites[9].y = Mathf.Lerp(sLeaser.sprites[9].y, sLeaser.sprites[3].y, 0.8f);
            sLeaser.sprites[9].y -= 3f;


            // Legs!
            sLeaser.sprites[4].element = Futile.atlasManager.GetElementWithName("TheStranger" + sLeaser.sprites[4].element.name);

            // Body!
            sLeaser.sprites[0].y += logproperty_chestHeight;
            sLeaser.sprites[0].scaleY = logproperty_chestScaleHeight;

        }

        public static Color StrangerNPC_GradientTailColor(float tailColorationStart, float nearnessToTailTip, Color bodyColor)
        {
            if (nearnessToTailTip < tailColorationStart)
                return bodyColor;

            // I can use any bodypart's color, so... this should be fine?
            float gradientPatternsGradient = nearnessToTailTip / (1f - logproperty_tailColorationPatternStart);
            Color gradColor = Color.Lerp(StrangerNPC_TailA, StrangerNPC_TailB, StrangerNPC_GradientTailColorationFormula(1f - gradientPatternsGradient));
            return Color.Lerp(bodyColor, gradColor, nearnessToTailTip);
        }

        static float logproperty_tailColorationStart = 0.6f;
        static float logproperty_tailColorationPatternStart = 0.54f;
        static float logproperty_chestScaleHeight = 1.456f;

        // I would substract these by 1, but Stranger looks taller like this and you never see them crouch so.
        static float logproperty_chestHeight = 7f;
        static float logproperty_headpos = 6f;

        static Color StrangerNPC_TailA = new Color(0.4f, 0.38f, 0.43f);
        static Color StrangerNPC_TailB = new Color(0.88f, 0.84f, 0.48f);

        // Returns between 0 and 1.
        public static float StrangerNPC_GradientTailColorationFormula(float x)
        {
            // Made this formula with Desmos!
            float a = Mathf.PI * (-6f - (2.5f * 8f * x));
            float b = 59f;
            float c = 8f * x;
            float formula = Mathf.Sin((a / b) * c);
            return Mathf.Max(0, formula);
        }
    }
}
