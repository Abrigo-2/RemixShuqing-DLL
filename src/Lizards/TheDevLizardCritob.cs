using Fisobs.Creatures;
using Fisobs.Core;
using Fisobs.Sandbox;
using UnityEngine;
using System.Collections.Generic;
using DevInterface;

namespace ShuqingRemix.Lizards;

sealed class TheDevLizardCritob : Critob
{
    Color iconcolor = new Color(0.4f, 0.2f, 0.73f);

    internal TheDevLizardCritob() : base(CreatureTemplateType.TheDevLizard)
    {
        // the icon of your lizard
        Icon = new SimpleIcon("Kill_DevLizard_Icon_1", iconcolor);
        // stuff (i don't know what it is)
        LoadedPerformanceCost = 50f;
        SandboxPerformanceCost = new(.25f, .25f);
        // unlock stuff
        RegisterUnlock(KillScore.Configurable(1), SandboxUnlockID.TheDevLizard);
    }

    public override int ExpeditionScore() => 2;

    public override Color DevtoolsMapColor(AbstractCreature acrit) => iconcolor;

    public override string DevtoolsMapName(AbstractCreature acrit) => "DEV";

    public override IEnumerable<string> WorldFileAliases() => ["TheDevLizard", "stupiddumbidiotlizard"];


    // room att, basically determines the categories for that
    public override IEnumerable<RoomAttractivenessPanel.Category> DevtoolsRoomAttraction() =>
    [
        RoomAttractivenessPanel.Category.Lizards
    ];

    // don't mess with this
    public override CreatureTemplate CreateTemplate() => LizardBreeds.BreedTemplate(Type, StaticWorld.GetCreatureTemplate(CreatureTemplate.Type.LizardTemplate), StaticWorld.GetCreatureTemplate(CreatureTemplate.Type.PinkLizard), StaticWorld.GetCreatureTemplate(CreatureTemplate.Type.BlueLizard), StaticWorld.GetCreatureTemplate(CreatureTemplate.Type.GreenLizard));

    // watcher creatures are in WatcherEnums.CreatureTemplateType
    // dlc shared are in DLCSharedEnums.CreatureTemplateType
    public override void EstablishRelationships()
    {
        var s = new Relationships(Type);
        s.Ignores(CreatureTemplate.Type.LizardTemplate);
        s.Ignores(CreatureTemplate.Type.Slugcat);
        s.IgnoredBy(CreatureTemplate.Type.Slugcat);
        s.Ignores(CreatureTemplate.Type.Scavenger);
        s.IgnoredBy(CreatureTemplate.Type.Scavenger);

        s.Fears(CreatureTemplate.Type.Vulture, .9f);
        s.Fears(CreatureTemplate.Type.KingVulture, 1f);
        s.Fears(CreatureTemplate.Type.BigEel, 1f);
        s.Fears(CreatureTemplate.Type.RedCentipede, .9f);
        s.Fears(CreatureTemplate.Type.TentaclePlant, .2f);
        s.Fears(CreatureTemplate.Type.DaddyLongLegs, 1f);

        s.EatenBy(CreatureTemplate.Type.Vulture, 1f);
        s.EatenBy(CreatureTemplate.Type.KingVulture, 1f);
        s.EatenBy(CreatureTemplate.Type.DaddyLongLegs, 1f);
    }

    public override ArtificialIntelligence CreateRealizedAI(AbstractCreature acrit) => new LizardAI(acrit, acrit.world);

    public override Creature CreateRealizedCreature(AbstractCreature acrit) => new TheDevLizard(acrit, acrit.world);

    // don't change this
    public override CreatureState CreateState(AbstractCreature acrit) => new LizardState(acrit);
    public override void LoadResources(RainWorld rainWorld) { }

    public override CreatureTemplate.Type? ArenaFallback() => CreatureTemplate.Type.CyanLizard;
}
