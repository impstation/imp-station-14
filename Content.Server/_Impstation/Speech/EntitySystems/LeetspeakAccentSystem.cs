using System.Text.RegularExpressions;
using Content.Server._Impstation.Speech.Components;
using Content.Shared.StatusEffect;
using Content.Shared.Speech;
using Robust.Shared.Prototypes;

namespace Content.Server._Impstation.Speech.EntitySystems;

public sealed class LeetspeakAccentSystem : EntitySystem
{

    private static readonly Dictionary<Regex, string> Regexes = new() //planarian todo: randomize the frequency of the replacements somehow
    {
        {new ("a"),"4"},
        {new ("e"),"3"},
        {new ("i"),"1"},
        {new ("o"),"0"},
        {new ("s"),"5"},
        {new ("A"),"4"},
        {new ("E"),"3"},
        {new ("I"),"1"},
        {new ("O"),"0"},
        {new ("S"),"5"},
    };

    public override void Initialize()
    {
        base.Initialize();
        SubscribeLocalEvent<LeetspeakAccentComponent, AccentGetEvent>(OnAccent);
    }

    private void OnAccent(EntityUid uid, LeetspeakAccentComponent component, ref AccentGetEvent args)
    {
        var message = args.Message;

        foreach (var keypair in Regexes)
        {
            message = keypair.Key.Replace(message, keypair.Value);
        }

        args.Message = message;
    }
}
