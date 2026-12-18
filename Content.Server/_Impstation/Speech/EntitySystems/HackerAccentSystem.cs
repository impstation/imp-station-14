using System.Text.RegularExpressions;
using Content.Server._Impstation.Speech.Components;
using Content.Server.Speech.EntitySystems;
using Content.Shared.Speech;

namespace Content.Server._Impstation.Speech.EntitySystems;

public sealed class HackerAccentSystem : EntitySystem
{
    [Dependency] private readonly ReplacementAccentSystem _replacement = default!;

    private static readonly Dictionary<Regex, string> Regexes = new()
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
        {new ("4nd"),"&"}, //letters are replaced before words so i have to do this for "and"
        {new ("4nn3d"),"&"}, //concerning
    };

    public override void Initialize()
    {
        base.Initialize();
        SubscribeLocalEvent<HackerAccentComponent, AccentGetEvent>(OnAccent);
    }

    private void OnAccent(Entity<HackerAccentComponent> entity, ref AccentGetEvent args)
    {
        var message = args.Message;

        message = _replacement.ApplyReplacements(message, "hacker_accent");

        foreach (var keypair in Regexes)
        {
            message = keypair.Key.Replace(message, keypair.Value);
        }

        args.Message = message;
    }
}
