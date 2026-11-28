using Content.Server._Goobstation.Heretic.UI;
using Content.Server._Impstation.Heretic.Components;
using Content.Server.Antag;
using Content.Server.Cloning;
using Content.Server.EUI;
using Content.Server.Humanoid;
using Content.Shared._Impstation.Heretic.Components;
using Content.Shared._Impstation.Heretic.EntitySystems;
using Content.Shared._MACRO.Body.Components;
using Content.Shared.Cloning;
using Content.Shared.Examine;
using Content.Shared.Eye.Blinding.Components;
using Content.Shared.Eye.Blinding.Systems;
using Content.Shared.Gibbing;
using Content.Shared.Heretic;
using Content.Shared.Heretic.Prototypes;
using Content.Shared.Humanoid;
using Content.Shared.Mind;
using Content.Shared.Mind.Components;
using Content.Shared.Tag;
using Robust.Server.GameObjects;
using Robust.Shared.Audio;
using Robust.Shared.EntitySerialization;
using Robust.Shared.EntitySerialization.Systems;
using Robust.Shared.Physics;
using Robust.Shared.Physics.Systems;
using Robust.Shared.Player;
using Robust.Shared.Prototypes;
using Robust.Shared.Random;
using Robust.Shared.Timing;
using Robust.Shared.Utility;
using System.Collections.Immutable;
using System.Linq;

//this is kind of badly named since we're doing infinite archives stuff now but i dont feel like changing it :)

namespace Content.Server._Impstation.Heretic.EntitySystems;

/// <summary>
/// Handles moving people in and out of hell during heretic sacrifices, as well as adding sacrifice debuffs
/// </summary>
public sealed class HellWorldSystem : SharedHellWorldSystem
{

    [Dependency] private readonly BlindableSystem _blind = default!;
    [Dependency] private readonly EuiManager _euiMan = default!;
    [Dependency] private readonly HumanoidAppearanceSystem _humanoid = default!;
    [Dependency] private readonly IGameTiming _timing = default!;
    [Dependency] private readonly ISharedPlayerManager _playerManager = default!;
    [Dependency] private readonly IRobustRandom _random = default!;
    [Dependency] private readonly IPrototypeManager _prototypeManager = default!;
    [Dependency] private readonly MapLoaderSystem _mapLoader = default!;
    [Dependency] private readonly SharedPhysicsSystem _physics = default!;
    [Dependency] private readonly SharedMapSystem _map = default!;
    [Dependency] private readonly SharedMindSystem _mind = default!;
    [Dependency] private readonly SharedTransformSystem _xform = default!;
    [Dependency] private readonly TransformSystem _transform = default!;
    [Dependency] private readonly CloningSystem _cloning = default!;
    [Dependency] private readonly AntagSelectionSystem _antag = default!;
    [Dependency] private readonly GibbingSystem _gibbing = default!;

    private readonly ResPath _mapPath = new("Maps/_Impstation/Nonstations/InfiniteArchives.yml");
    private readonly ProtoId<CloningSettingsPrototype> _cloneSettings = "HellClone";

    private readonly Dictionary<ProtoId<TagPrototype>, EntProtoId> _tagsToSouls = new()
    {
        {"Eyes", "SoulFragmentSight" },
        {"Stomach", "SoulFragmentHunger" },
        {"Brain", "SoulFragmentDreams" },
        {"Lungs", "SoulFragmentBreath" },
        {"Kidneys", "SoulFragmentStone" },
        {"Liver", "SoulFragmentLife" },
        {"Heart", "SoulFragmentHeart" }
    };

    private readonly float _organReplaceChance = 0.5f;

    public override void Initialize()
    {
        base.Initialize();

        SubscribeLocalEvent<HellVictimComponent, ComponentInit>(OnInit);
        SubscribeLocalEvent<HellVictimComponent, ExaminedEvent>(OnExamine);
        SubscribeLocalEvent<InHellComponent, HereticBeforeHellEvent>(BeforeSend);
        SubscribeLocalEvent<InHellComponent, HereticSendToHellEvent>(OnSend);
        SubscribeLocalEvent<InHellComponent, HereticReturnFromHellEvent>(OnReturn);
    }

    /// <summary>
    /// Creates the hell world map.
    /// </summary>
    public void MakeHell()
    {
        if (_mapLoader.TryLoadMap(_mapPath, out var map, out _, new DeserializationOptions { InitializeMaps = true }))
            _map.SetPaused(map.Value.Comp.MapId, false);
    }

    public override void Update(float frameTime)
    {
        base.Update(frameTime);

        //if they've been in hell long enough, let them out
        var returnQuery = EntityQueryEnumerator<InHellComponent>();
        while (returnQuery.MoveNext(out var uid, out var hellComp))
        {
            if (_timing.CurTime >= hellComp.ExitHellTime)
            {
                RaiseLocalEvent(uid, new HereticReturnFromHellEvent());
            }
        }
    }

    /// <summary>
    /// collects and stores all the info we'll need for the trip to hell
    /// </summary>
    private void BeforeSend(Entity<InHellComponent> uid, ref HereticBeforeHellEvent args)
    {
        //THE SOUL SPAWNING CODE IS A LITTLE SCARY SO IM SPLITTING IT INTO MULTIPLE STEPS.
        //STEP ONE: ORGANS
        //spawn a clone of the victim
        _cloning.TryCloning(uid, _transform.GetMapCoordinates(uid), uid.Comp.CloneSettings, out var clone);

        //gib clone to get matching organs. some might be deleted later.
        if (clone == null)
        {
            return;
        }
        //get a list of all those organs
        var organs = _gibbing.Gib(clone.Value);
        var missingTags = _tagsToSouls.Keys.ToList();
        Dictionary<ProtoId<TagPrototype>, EntityUid> tagsToOrgans = new();

        //for each organ spawned,
        foreach (EntityUid organ in organs)
        {
            //get its tags,
            var tags = TryComp<TagComponent>(organ, out var tagComp);
            if (tagComp != null)
            {
                //and remove those tags from the list of missing tags.
                foreach (var organTag in tagComp.Tags)
                {
                    missingTags.Remove(organTag);
                    if (_tagsToSouls.Keys.Contains(organTag)) //only do this for the organ tags
                    {
                        tagsToOrgans.Add(organTag, organ); //save which organ does which for step 3
                    }
                }
            }

        }

        //STEP TWO: MISSING SOUL PARTS
        //spawn soul parts for all the missing tags.
        foreach (var tag in missingTags)
        {
            _tagsToSouls.TryGetValue(tag, out var partToSpawn);
            var partEnt = Spawn(partToSpawn, _xform.GetMapCoordinates(uid));
            FlingDroppedEntity(partEnt);
        }

        //STEP THREE: ORGAN REPLACEMENT
        //randomly replace some organs with their corresponding soul parts
        foreach (var tag in tagsToOrgans.Keys)
        {
            if (_random.Prob(_organReplaceChance))
            {
                tagsToOrgans.TryGetValue(tag, out var organToReplace);
                _tagsToSouls.TryGetValue(tag, out var partToSpawn);
                EntityManager.DeleteEntity(organToReplace);
                var partEnt = Spawn(partToSpawn, _xform.GetMapCoordinates(uid));
                FlingDroppedEntity(partEnt);
            }
        }

        //set original body to put the mind back in later
        uid.Comp.OriginalBody = uid;
        uid.Comp.ExitHellTime = _timing.CurTime + uid.Comp.HellDuration;
        //make sure the victim has a mind
        if (!TryComp<MindContainerComponent>(uid, out var mindContainer) || !mindContainer.HasMind)
        {
            return;
        }
        uid.Comp.Mind = mindContainer.Mind.Value;
    }

    /// <summary>
    /// handles creation of the hell clone and moving the mind into it
    /// </summary>
    private void OnSend(Entity<InHellComponent> uid, ref HereticSendToHellEvent args)
    {
        var inHell = EnsureComp<InHellComponent>(uid);

        //get all possible spawn points, choose one, then get the place
        var spawnPoints = EntityManager.GetAllComponents(typeof(HellSpawnPointComponent)).ToImmutableList();
        var newSpawn = _random.Pick(spawnPoints);

        //if there is no mind (e.g. salvage corpse), don't bother with juggling all this crap
        if (inHell.Mind == null)
        {
            SacrificeCleanup(uid);
            return;
        }

        //get mind, keep it from escaping my cutscene
        var mindComp = Comp<MindComponent>(inHell.Mind.Value);
        mindComp.PreventGhosting = true;

        //make clone
        _cloning.TryCloning(uid, _xform.GetMapCoordinates(newSpawn.Uid), _cloneSettings, out var clone); //RIP SacrifialWhiteBoy variable name

        if (clone != null)
        {
            inHell.CloneBody = clone;
        }

        if (TryComp<BlindableComponent>(clone, out _))
        {
            _blind.AdjustEyeDamage(clone.Value, 5); //make it more disorienting

        }

        //and then send the mind into the hellsona
        _mind.TransferTo(inHell.Mind.Value, clone);

        //add the victim & resacrifice comp to the original body
        SacrificeCleanup(uid);
    }

    /// <summary>
    /// Handles moving the mind back into the original body and applying the status effect
    /// </summary>
    private void OnReturn(Entity<InHellComponent> uid, ref HereticReturnFromHellEvent args)
    {
        if (!TryComp<InHellComponent>(uid, out var inHell))
        {
            return;
        }
        if (inHell.Mind == null)
        {
            return;
        }

        //put them back in the original body
        _mind.TransferTo(inHell.Mind.Value, inHell.OriginalBody);

        //let them ghost again
        var mindComp = Comp<MindComponent>(inHell.Mind.Value);
        mindComp.PreventGhosting = false;


        //cleanup so they don't get in here again
        RemComp<InHellComponent>(uid);

        if (!TryComp<HellVictimComponent>(uid, out var hellVictim))
        {
            return;
        }

        //feel the effects (separate from generateTrait so the popup can occur only on return)
        AddHellTrait(uid, hellVictim);

        //tell them about the metashield & the trait that got added
        if (_playerManager.TryGetSessionById(mindComp.UserId, out var session))
        {
            _euiMan.OpenEui(new HellMemoryEui(), session);
            if (hellVictim.Effect == null)
                return;
            var brief = Loc.GetString(hellVictim.Effect.Message);
            _antag.SendBriefing(session, brief, Color.MediumPurple, new SoundPathSpecifier("/Audio/_Goobstation/Heretic/Ambience/Antag/Heretic/heretic_gain.ogg"));
        }

        //delete hell clone
        Del(inHell.CloneBody);
    }

    /// <summary>
    /// Adds a random debuff to the sac victim
    /// </summary>
    private void AddHellTrait(EntityUid uid, HellVictimComponent hellVictim)
    {
        //store the effect for later
        var effect = hellVictim.Effect;

        if (effect == null)
            return;

        EntityManager.AddComponents(uid, effect.Components, true);

    }

    /// <summary>
    /// adds the component disallowing sacrifice
    /// happens BEFORE onreturn, so effects are generated here
    /// </summary>
    private void SacrificeCleanup(EntityUid uid, HereticSacrificeEffectPrototype? effect = null)
    {
        EnsureComp<NoSacrificeComponent>(uid);
        EnsureComp<HellVictimComponent>(uid, out var victim);
        victim.Effect = GenerateHellTrait();
    }

    private HereticSacrificeEffectPrototype GenerateHellTrait()
    {
        //get a random effect from the list
        var allEffects = _prototypeManager.EnumeratePrototypes<HereticSacrificeEffectPrototype>().ToList();
        return _random.Pick(allEffects);
    }

    /// <summary>
    /// Handles recoloring sac victims via desaturating their skin
    /// </summary>
    private void OnInit(EntityUid ent, HellVictimComponent component, ComponentInit args)
    {
        //TODO: apply this to markings as well
        if (TryComp<HumanoidAppearanceComponent>(ent, out var humanoid))
        {
            //there's no color saturation methods so you get this garbage instead
            var skinColor = humanoid.SkinColor;
            var colorHSV = Color.ToHsv(skinColor);
            colorHSV.Y /= 4;
            var newColor = Color.FromHsv(colorHSV);
            //make them look like they've seen some shit
            _humanoid.SetSkinColor(ent, newColor, true, false, humanoid);
            _humanoid.SetBaseLayerColor(ent, HumanoidVisualLayers.Eyes, Color.White, true, humanoid);
        }
    }

    /// <summary>
    /// Handles the extra examine text for hell victims
    /// </summary>
    private void OnExamine(Entity<HellVictimComponent> ent, ref ExaminedEvent args)
    {
        args.PushMarkup($"[color=red]{Loc.GetString("heretic-hell-victim-examine", ("ent", args.Examined))}[/color]");
    }
}
