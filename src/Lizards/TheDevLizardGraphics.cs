using LizardCosmetics;
using Random = UnityEngine.Random;
using RWCustom;
using ShuqingRemix;
using ShuqingRemix.Lizards.Hooks;
using System;
using UnityEngine;

namespace ShuqingRemix.Lizards;

sealed class TheDevLizardGraphics : LizardGraphics
{
    public TheDevLizardGraphics(TheDevLizard ow) : base(ow)
    {
        var state = Random.state;
        Random.InitState(ow.abstractPhysicalObject.ID.RandomSeed);

        // Lizard cosmetics!
        var spriteIndex = this.startOfExtraSprites + this.extraSprites;

        // Wipe annoying default traits.
        for (int c = 0; c < this.cosmetics.Count; c++)
        {
            Template cosmetic = this.cosmetics[c];
            spriteIndex -= cosmetic.numberOfSprites;
            this.extraSprites -= cosmetic.numberOfSprites;
        }
        cosmetics.Clear();

        if (Random.value < 0.65f)
            spriteIndex = AddCosmetic(spriteIndex, new WingScales(this, spriteIndex));
        else
            this.gradientAmount = Mathf.Pow(Random.value, 1.6f) + 0.1f;

        if (this.iVars.tailColor < 0.2f)
            this.iVars.tailColor = 0.2f + 0.7f * Random.value;

        if (Random.value < 0.5f)
        {
            spriteIndex = AddCosmetic(spriteIndex, new TailGeckoScales(this, spriteIndex));
        }
        else
        {
            spriteIndex = AddCosmetic(spriteIndex, new TailTuft(this, spriteIndex));
        }

        if (Random.value < 0.07f)
        {
            spriteIndex = AddCosmetic(spriteIndex, new Whiskers(this, spriteIndex));
        }

        spriteIndex = AddCosmetic(spriteIndex, new JumpRings(this, spriteIndex));


        // Cyan lizard tail thickness.
        for (int k = 0; k < this.lizard.lizardParams.tailSegments; k++)
        {
            float num4 = Mathf.InverseLerp(0f, (float)(this.lizard.lizardParams.tailSegments - 1), (float)k);
            this.tail[k].rad += Mathf.Sin(Mathf.Pow(num4, 0.7f) * Mathf.PI) * 2.5f;
            this.tail[k].rad *= 1f - Mathf.Sin(Mathf.InverseLerp(0f, 0.4f, num4) * Mathf.PI) * 0.5f;
        }

        // And wrap effect colors around the HSL hue spectrum.
        Vector3 effectHSL_A = Custom.RGB2HSL(this.lizard.lizardParams.standardColor);
        effectHSL_A.x -= 0.03f * ShuqingRemixFeatures.PowerVariation(Random.value, 3.8f);
        if (effectHSL_A.x < 0f) effectHSL_A.x += 1f;

        Vector3 effectHSL_B = Custom.RGB2HSL(new Color(.85f, 0.1f, 1f));
        effectHSL_B.x += 0.03f * ShuqingRemixFeatures.PowerVariation(Random.value, 3.8f);
        if (effectHSL_B.x > 1f) effectHSL_A.x -= 1f;

        this.effectColorA = Custom.HSL2RGB(effectHSL_A.x, effectHSL_A.y, effectHSL_A.z);
        this.effectColorB = Custom.HSL2RGB(effectHSL_B.x, effectHSL_B.y, effectHSL_B.z);


        Random.state = state;
    }
    public readonly Color effectColorA ;
    public readonly Color effectColorB ;
    public float gradientAmount = 0f;
    public float lastTimestacker;


    public override void InitiateSprites(RoomCamera.SpriteLeaser sLeaser, RoomCamera rCam)
    {
        base.InitiateSprites(sLeaser, rCam);
    }

    public override void ApplyPalette(RoomCamera.SpriteLeaser sLeaser, RoomCamera rCam, RoomPalette palette)
    {
        base.ApplyPalette(sLeaser, rCam, palette);

        if (!this.debugVisualization)
        {
            if (this.lizard.tongue != null)
            {
                sLeaser.sprites[this.SpriteTongueStart].color = palette.blackColor;
                sLeaser.sprites[this.SpriteTongueStart + 1].color = palette.blackColor;
            }


            // Update the black color used for the body.
            this.ivarBodyColor = this.palette.blackColor;

            this.ColorBody(sLeaser, palette.blackColor);

            sLeaser.sprites[this.SpriteHeadStart].color = palette.blackColor;
            sLeaser.sprites[this.SpriteHeadStart + 3].color = palette.blackColor;
        }
    }


    public override void DrawSprites(RoomCamera.SpriteLeaser sLeaser, RoomCamera rCam, float timeStacker, Vector2 camPos)
    {
        lastTimestacker = timeStacker;

        base.DrawSprites(sLeaser, rCam, timeStacker, camPos);
        if (this.culled)
        {
            return;
        }
        if (this.freeze > 0)
        {
            timeStacker = 1f;
        }

        if (!this.debugVisualization && this.lizard.Template.type == CreatureTemplateType.TheDevLizard)
        {
            Color effectColor = this.effectColor;

            // Full-body gradient !! AAAAA
            if (this.gradientAmount > 0f && effectColor != Color.white)
            {
                this.ivarBodyColor = Color.Lerp(this.palette.blackColor, effectColor, 0.08f + this.gradientAmount * 0.15f);
            }
            // No fullbody gradient.
            else
                this.ivarBodyColor = this.palette.blackColor;

            this.ColorBody(sLeaser, this.ivarBodyColor);

            // Tail gradient...!
            for (int j = 0; j < (sLeaser.sprites[this.SpriteTail] as TriangleMesh).verticeColors.Length; j++)
            {
                float t = (float)(j / 2) * 2f / (float)((sLeaser.sprites[this.SpriteTail] as TriangleMesh).verticeColors.Length - 1);
                (sLeaser.sprites[this.SpriteTail] as TriangleMesh).verticeColors[j] = this.BodyColor(Mathf.Lerp(this.bodyLength / this.BodyAndTailLength, 1f, t));
            }


            // Keep the head black
            sLeaser.sprites[this.SpriteHeadStart].color = this.ivarBodyColor;
            sLeaser.sprites[this.SpriteHeadStart + 3].color = this.ivarBodyColor;


            // Color limbs!
            int num7 = this.SpriteLimbsColorStart - this.SpriteLimbsStart;
            for (int l = this.SpriteLimbsStart; l < this.SpriteLimbsEnd; l++)
            {
                sLeaser.sprites[l + num7].color = effectColor;
                sLeaser.sprites[l + num7].alpha = Mathf.Lerp(1f, 0.45f, Mathf.Abs(Mathf.Lerp(this.lastDepthRotation, this.depthRotation, timeStacker)));
            }

            // Colored eyes!
            float num = Mathf.Lerp(this.lastHeadDepthRotation, this.headDepthRotation, timeStacker);
            int num13 = 3 - (int)(Mathf.Abs(num) * 3.9f);
            sLeaser.sprites[this.SpriteHeadStart + 4].element = Futile.atlasManager.GetElementWithName("TheDevLizardEyes" + num13.ToString() + "." + this.lizard.lizardParams.headGraphics[4].ToString());

            sLeaser.sprites[this.SpriteHeadStart + 4].color = effectColor;

            // Colored MAW... mwahahah
            sLeaser.sprites[this.SpriteHeadStart + 1].color = effectColor;
            sLeaser.sprites[this.SpriteHeadStart + 2].color = effectColor;
        }
    }

    public override void Update()
    {
        base.Update();
    }

}
