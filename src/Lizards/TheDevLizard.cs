using UnityEngine;
using RWCustom;
using ShuqingRemix.Lizards.Hooks;

namespace ShuqingRemix.Lizards;

sealed class TheDevLizard : Lizard
{
    public TheDevLizard(AbstractCreature abstractCreature, World world) : base(abstractCreature, world)
    {
        var state = Random.state;
        // only one dev lizard exists so they should always look the same. but doing this doesn't rlly work so.
        //favorite lizard ids: //7750 // 2341 //6852 //8406
        Random.InitState(abstractCreature.ID.RandomSeed);

        if (this.lizardParams.tongue)
            this.tongue = new LizardTongue(this);
        this.jumpModule = new LizardJumpModule(this);
        this.devlizmodule = new TheDevLizardModule(this );
        //Custom.HSL2RGB(Custom.WrappedRandomVariation(0.704f-0.1f, 0.02f, 0.55f), 1f, Custom.ClampedRandomVariation(0.48f, 0.08f, 0.1f))
        //Custom.HSL2RGB(Custom.WrappedRandomVariation(0.704f, 0.11f, 0.6f), 1f, Custom.ClampedRandomVariation(0.9f, 0.15f, 0.1f))

        Random.state = state;
    }
    public TheDevLizardModule devlizmodule;


    public override void InitiateGraphicsModule() => graphicsModule ??= new TheDevLizardGraphics(this);
    public override void LoseAllGrasps() => ReleaseGrasp(0);
}
