global using static ShuqingRemix.Lizards.Hooks.LizardHooks;
using IL.MoreSlugcats;
using LizardCosmetics;
using MoreSlugcats;
using RWCustom;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;
using Random = UnityEngine.Random;

namespace ShuqingRemix.Lizards.Hooks;

public class LizardHooks
{
    public static void Hook()
    {
        On.LizardBreeds.BreedTemplate_Type_CreatureTemplate_CreatureTemplate_CreatureTemplate_CreatureTemplate += On_LizardBreeds_BreedTemplate_Type_CreatureTemplate_CreatureTemplate_CreatureTemplate_CreatureTemplate;
        On.LizardVoice.GetMyVoiceTrigger += On_LizardVoice_GetMyVoiceTrigger;
        On.LizardTongue.ctor += LizardTongue_ctor;

        // Stupid gradient...
        On.LizardGraphics.HeadColor += LizardGraphics_HeadColor_devisbi;
        On.LizardGraphics.BodyColor += LizardGraphics_BodyColor_devisbi;

        // Fix cosmetics!
        On.LizardCosmetics.JumpRings.DrawSprites += TheDevLizard_JumpRings_DrawSprites;
        On.LizardCosmetics.LongBodyScales.DrawSprites += TheDevLizard_LongBodyScales_DrawSprites;
    }


    public static Color LizardGraphics_HeadColor_devisbi(On.LizardGraphics.orig_HeadColor orig, LizardGraphics self, float timeStacker)
    {
        if (self.lizard.Template.type == CreatureTemplateType.TheDevLizard)
        {
            // Just borrowed the code from LizardGraphics.
            if (self.whiteFlicker > 0 && (self.whiteFlicker > 15 || self.everySecondDraw))
            {
                return Color.white;
            }
            
            float roomclock = 40f;
            if (self.lizard.room != null)
            {
                if (self.lizard.room.game != null)
                {
                    roomclock = self.lizard.room.game.clock;
                }
            }

            // Color gradient formula! I tested it in desmos...
            float num = Mathf.Sin( ( 0.66f * Mathf.PI * roomclock) / (60f - 25.5f * self.lizard.AI.excitement) );
            num = Mathf.Pow(Mathf.Abs(num), 1.66f) ;

            // Black to color gradient. Borrowed.
            float num2 = 1f - Mathf.Pow(0.5f + 0.5f * Mathf.Sin(Mathf.Lerp(self.lastBlink, self.blink, timeStacker) * 2f * Mathf.PI), 1.5f + self.lizard.AI.excitement * 1.5f);
            if (self.headColorSetter != 0f)
            {
                num2 = Mathf.Lerp(num2, (self.headColorSetter > 0f) ? 1f : 0f, Mathf.Abs(self.headColorSetter));
            }
            if (self.flicker > 10)  
            {
                num2 = self.flickerColor;
            }
            num2 = Mathf.Lerp(num2, Mathf.Pow(Mathf.Max(0f, Mathf.Lerp(self.lastVoiceVisualization, self.voiceVisualization, timeStacker)), 0.75f), Mathf.Lerp(self.lastVoiceVisualizationIntensity, self.voiceVisualizationIntensity, timeStacker));

            return Color.Lerp( self.ivarBodyColor, 
                Color.Lerp( (self as TheDevLizardGraphics).effectColorB, (self as TheDevLizardGraphics).effectColorA,  num ),
                num2);
        }
        return orig(self, timeStacker);
    }

    public static Color LizardGraphics_BodyColor_devisbi(On.LizardGraphics.orig_BodyColor orig, LizardGraphics self, float nearnessToTail)
    {
        if (self.lizard.Template.type == CreatureTemplateType.TheDevLizard)
        {
            if (nearnessToTail < self.bodyLength / self.BodyAndTailLength || self.iVars.tailColor == 0f)
            {
                return self.ivarBodyColor;
            }
            float value = Mathf.InverseLerp(self.bodyLength / self.BodyAndTailLength, 1f, nearnessToTail);
            float num = Mathf.Clamp(Mathf.InverseLerp(self.lizard.lizardParams.tailColorationStart, 0.95f, value), 0f, 1f);
            num = Mathf.Pow(num, self.lizard.lizardParams.tailColorationExponent) * self.iVars.tailColor;

            return Color.Lerp(self.ivarBodyColor, self.effectColor, num);
        }
        return orig(self, nearnessToTail);
    }


    private static CreatureTemplate On_LizardBreeds_BreedTemplate_Type_CreatureTemplate_CreatureTemplate_CreatureTemplate_CreatureTemplate(On.LizardBreeds.orig_BreedTemplate_Type_CreatureTemplate_CreatureTemplate_CreatureTemplate_CreatureTemplate orig, CreatureTemplate.Type type, CreatureTemplate lizardAncestor, CreatureTemplate pinkTemplate, CreatureTemplate blueTemplate, CreatureTemplate greenTemplate)
    {

        if (type == CreatureTemplateType.TheDevLizard)
        {
            LizardBreedParams lizardBreedParams = new LizardBreedParams(type)
            {
                terrainSpeeds = new LizardBreedParams.SpeedMultiplier[Enum.GetNames(typeof(AItile.Accessibility)).Length]
            };
            for (int i = 0; i < lizardBreedParams.terrainSpeeds.Length; i++)
            {
                lizardBreedParams.terrainSpeeds[i] = new LizardBreedParams.SpeedMultiplier(0.1f, 1f, 1f, 1f);
            }
            lizardBreedParams.bodyRadFac = 1f;
            lizardBreedParams.pullDownFac = 1f;
            lizardBreedParams.bodyLengthFac = 1f;

            lizardBreedParams.template = type;
            lizardBreedParams.baseSpeed = 4.85f+1.65f;
            lizardBreedParams.terrainSpeeds[1] = new(1f, 1f, 1f, 1f);
            lizardBreedParams.terrainSpeeds[3] = new(1f, 1f, 1f, 1f);
            lizardBreedParams.terrainSpeeds[4] = new(1f, 1f, 1f, 1f);
            lizardBreedParams.terrainSpeeds[5] = new(.8f, 1f, 1f, 1f);
            lizardBreedParams.terrainSpeeds[6] = new(.6f, 1f, 1f, 1f);
            lizardBreedParams.standardColor = new Color(0.3f, 0.1f, 1f);
            lizardBreedParams.biteDelay = 12;
            lizardBreedParams.biteInFront = 25f;
            lizardBreedParams.biteHomingSpeed = 1.4f;
            lizardBreedParams.biteChance = 0.46511626f;
            lizardBreedParams.attemptBiteRadius = 90f;
            lizardBreedParams.getFreeBiteChance = 0.72f;
            lizardBreedParams.biteDamage = 0.1f;
            lizardBreedParams.biteDamageChance = 0.3333333f;
            lizardBreedParams.toughness = 0.9f;
            lizardBreedParams.stunToughness = 0.3f;
            lizardBreedParams.regainFootingCounter = 3+1;
            lizardBreedParams.bodyMass = 2f;
            lizardBreedParams.bodySizeFac = 1f;
            lizardBreedParams.floorLeverage = 0.5f;
            lizardBreedParams.maxMusclePower = 4f;
            lizardBreedParams.aggressionCurveExponent = 0.9f;
            lizardBreedParams.wiggleSpeed = 1f;
            lizardBreedParams.wiggleDelay = 15;
            lizardBreedParams.bodyStiffnes = 0f;
            lizardBreedParams.swimSpeed = 0.45f;
            lizardBreedParams.idleCounterSubtractWhenCloseToIdlePos = 1;
            lizardBreedParams.headShieldAngle = 35f;
            lizardBreedParams.canExitLounge = true;
            lizardBreedParams.canExitLoungeWarmUp = true;
            lizardBreedParams.findLoungeDirection = 1f;
            lizardBreedParams.loungeDistance = 130f+10f;
            lizardBreedParams.preLoungeCrouch = 35;
            lizardBreedParams.preLoungeCrouchMovement = -0.3f;
            lizardBreedParams.loungeSpeed = 4.5f+0.35f;
            lizardBreedParams.loungeMaximumFrames = 20+20;
            lizardBreedParams.loungePropulsionFrames = 10-2;
            lizardBreedParams.loungeJumpyness = 0.9f;
            lizardBreedParams.loungeDelay = 110-20;
            lizardBreedParams.riskOfDoubleLoungeDelay = 0.8f;
            lizardBreedParams.postLoungeStun = 10+5;
            lizardBreedParams.loungeTendensy = 1f/30f;
            lizardBreedParams.perfectVisionAngle = Mathf.Lerp(1f, -1f, 0.083333336f);
            lizardBreedParams.periferalVisionAngle = Mathf.Lerp(1f, -1f, 0.45833334f);
            lizardBreedParams.biteDominance = 0.3f;
            lizardBreedParams.limbSize = 1f;
            lizardBreedParams.limbThickness = 1f-0.22f;
            lizardBreedParams.stepLength = 0.4f;
            lizardBreedParams.liftFeet = 0f;
            lizardBreedParams.feetDown = 0f;
            lizardBreedParams.noGripSpeed = 0.2f;
            lizardBreedParams.limbSpeed = 6f;
            lizardBreedParams.limbQuickness = 0.6f;
            lizardBreedParams.limbGripDelay = 1;
            lizardBreedParams.smoothenLegMovement = true;
            lizardBreedParams.legPairDisplacement = 0f;
            lizardBreedParams.walkBob = 2f+1f;
            lizardBreedParams.tailSegments = 6;
            lizardBreedParams.tailStiffness = 250f;
            lizardBreedParams.tailStiffnessDecline = 0.2f;
            lizardBreedParams.tailLengthFactor = 1.8f;
            lizardBreedParams.tailColorationStart = 0.3f;
            lizardBreedParams.tailColorationExponent = 2f+0.2f;
            lizardBreedParams.headSize = 0.95f;
            lizardBreedParams.neckStiffness = 0.8f;
            lizardBreedParams.jawOpenAngle = 110f;
            lizardBreedParams.jawOpenLowerJawFac = 0.55f;
            lizardBreedParams.jawOpenMoveJawsApart = 22f;
            lizardBreedParams.headGraphics = new int[5];
            lizardBreedParams.framesBetweenLookFocusChange = 80;
            lizardBreedParams.tongue = true;
            lizardBreedParams.tongueAttackRange = 160f;
            lizardBreedParams.tongueWarmUp = 8;
            lizardBreedParams.tongueSegments = 7;
            lizardBreedParams.tongueChance = 1f / 3f;
            lizardBreedParams.danger = 0.9f-0.5f;

            List<TileTypeResistance> list = [];
            List<TileConnectionResistance> list2 = [];
            list.Add(new TileTypeResistance(AItile.Accessibility.Floor, 1f, PathCost.Legality.Allowed));
            list.Add(new TileTypeResistance(AItile.Accessibility.Corridor, 1.2f, PathCost.Legality.Allowed));
            list.Add(new TileTypeResistance(AItile.Accessibility.Climb, 0.8f, PathCost.Legality.Allowed));
            list.Add(new TileTypeResistance(AItile.Accessibility.Wall, 1f, PathCost.Legality.Allowed));
            list.Add(new TileTypeResistance(AItile.Accessibility.Ceiling, 1.2f, PathCost.Legality.Allowed));
            list2.Add(new TileConnectionResistance(MovementConnection.MovementType.DropToFloor, 2f, PathCost.Legality.Allowed));
            list2.Add(new TileConnectionResistance(MovementConnection.MovementType.DropToClimb, 2f, PathCost.Legality.Allowed));
            list2.Add(new TileConnectionResistance(MovementConnection.MovementType.ShortCut, 5f, PathCost.Legality.Allowed));
            list2.Add(new TileConnectionResistance(MovementConnection.MovementType.ReachOverGap, 1.1f, PathCost.Legality.Allowed));
            list2.Add(new TileConnectionResistance(MovementConnection.MovementType.ReachUp, 1.1f, PathCost.Legality.Allowed));
            list2.Add(new TileConnectionResistance(MovementConnection.MovementType.ReachDown, 1.1f, PathCost.Legality.Allowed));
            list2.Add(new TileConnectionResistance(MovementConnection.MovementType.CeilingSlope, 2f, PathCost.Legality.Allowed));

            CreatureTemplate creatureTemplate = new CreatureTemplate(type, lizardAncestor, list, list2, new CreatureTemplate.Relationship(CreatureTemplate.Relationship.Type.Ignores, 0f))
            {
                type = type,
                name = "TheDevLizard",
                breedParameters = lizardBreedParams,


                dangerousToPlayer = lizardBreedParams.danger,
                visualRadius = 990f*2f,
                waterVision = 0.4f+0.1f,
                throughSurfaceVision = 0.85f,

                doPreBakedPathing = false,
                //creatureTemplate.requireAImap = true;
                preBakedPathingAncestor = blueTemplate,
                virtualCreature = false,
                // Useless Safari controls.
                throwAction = "Launch",
                pickupAction = "Bite",

                meatPoints = 1 + (int)(Random.value * 4),
                baseDamageResistance = lizardBreedParams.toughness * 2f * 10f,
                baseStunResistance = lizardBreedParams.stunToughness * 0.96f
            };
            if (lizardBreedParams.tongue)
            {
                creatureTemplate.jumpAction = "Tongue";
            }
            else if (lizardBreedParams.loungeTendensy >= 0.5f)
            {
                creatureTemplate.jumpAction = "Lunge";
            }


            creatureTemplate.damageRestistances[(int)Creature.DamageType.Bite, 0] = 2.5f * 10f;
            creatureTemplate.damageRestistances[(int)Creature.DamageType.Bite, 1] = 3f * 10f;
            creatureTemplate.damageRestistances[(int)Creature.DamageType.Explosion, 0] = 1.9f * 9f;
            return creatureTemplate;
        }
        return orig(type, lizardAncestor, pinkTemplate, blueTemplate, greenTemplate);
    }


    private static SoundID On_LizardVoice_GetMyVoiceTrigger(On.LizardVoice.orig_GetMyVoiceTrigger orig, LizardVoice self)
    {
        var res = orig(self);
        string str = "";
        string[] array = new string[0];
        SoundID soundID = SoundID.None;
        if (self.lizard is Lizard l)
        {
            if (l is TheDevLizard)
            {
                // Set this voice as default.
                soundID = SoundID.Lizard_Voice_Pink_C;

                // Find MSC voice clips for Cyans.
                str = "Cyan";
                array = new string[]
                {
                    "A",
                    "B",
                    "C"
                };
                string voice_string = "Lizard_Voice_" + str + "_" + array[Random.Range(0, array.Length)];
                if (ExtEnum<SoundID>.values.entries.Contains(voice_string) && soundID.Index != -1 
                    && l.abstractPhysicalObject.world.game.soundLoader.workingTriggers[soundID.Index])
                {
                    soundID = new SoundID(voice_string, false);
                }

                res = soundID;
            }
     
        }
        return res;
    }

    private static void LizardTongue_ctor(On.LizardTongue.orig_ctor orig, LizardTongue self, Lizard lizard)
    {
        orig(self, lizard);
        if (lizard.Template.type == CreatureTemplateType.TheDevLizard)
        {
            self.range = 160f;
            self.elasticRange = 0.55f;
            self.lashOutSpeed = 16f;
            self.reelInSpeed = 0.002f;
            self.chunkDrag = 0.01f;
            self.terrainDrag = 0.01f;
            self.dragElasticity = 0.1f;
            self.emptyElasticity = 0.8f;
            self.involuntaryReleaseChance = 0.005f;
            self.voluntaryReleaseChance = 0.02f;
        }
    }

    private static void TheDevLizard_JumpRings_DrawSprites(On.LizardCosmetics.JumpRings.orig_DrawSprites orig, LizardCosmetics.JumpRings self, RoomCamera.SpriteLeaser sLeaser, RoomCamera rCam, float timeStacker, Vector2 camPos)
    {
        orig(self, sLeaser, rCam, timeStacker, camPos);

        if (self.lGraphics.lizard.Template.type == CreatureTemplateType.TheDevLizard)
        {
            TheDevLizardGraphics lizdevGraphics = (self.lGraphics as TheDevLizardGraphics);

            if (lizdevGraphics.gradientAmount > 0f)
            {
                for (int i = 0; i < 2; i++)
                {
                    for (int j = 0; j < 2; j++)
                    {
                        sLeaser.sprites[self.RingSprite(i, j, 1)].color = lizdevGraphics.ivarBodyColor;
                    }
                }
            }
        }
    }

    private static void TheDevLizard_LongBodyScales_DrawSprites (On.LizardCosmetics.LongBodyScales.orig_DrawSprites orig, LizardCosmetics.LongBodyScales self, RoomCamera.SpriteLeaser sLeaser, RoomCamera rCam, float timeStacker, Vector2 camPos)
    {
        orig(self, sLeaser, rCam, timeStacker, camPos);

        if (self.lGraphics.lizard.Template.type == CreatureTemplateType.TheDevLizard)
        {
            self.ApplyPalette(sLeaser, rCam, self.palette);
        }
    }


}
