using System.Text;
using System.Text.RegularExpressions;
using Content.Server._Impstation.Speech.Components;
using Content.Shared.Speech;
using Content.Server.Speech.EntitySystems;
using Robust.Shared.Random;

namespace Content.Server._Impstation.Speech.EntitySystems;

public sealed class HackerAccentSystem : EntitySystem
{
    [Dependency] private readonly IRobustRandom _random = default!;
    [Dependency] private readonly ReplacementAccentSystem _replacement = default!;

    public string Replace(string message)
    {
        var msg = message;


        var msgBuilder = new StringBuilder(msg);

        // hacker word replacements
        msg = _replacement.ApplyReplacements(msg, "hacker_accent");

        // random letter number replacements
        for (var i = 0; i < msgBuilder.Length; i++)
        {
            {
                if (_random.Prob(0.7f)) // 70% to replace letters with numbers, more than leetspeak accent
                {
                    msgBuilder[i] = msgBuilder[i] switch
                    {
                        'A' => '4',
                        'a' => '4',
                        'B' => '8', // hacker accent has more replacements
                        'b' => '8',
                        'E' => '3',
                        'e' => '3',
                        'I' => '1',
                        'i' => '1',
                        'O' => '0',
                        'o' => '0',
                        'S' => '5',
                        's' => '5',
                        'T' => '7',
                        't' => '7',
                        _ => msgBuilder[i]
                    };
                }
            }
        }

        return msgBuilder.ToString();
    }
    public override void Initialize()
    {
        base.Initialize();
        SubscribeLocalEvent<HackerAccentComponent, AccentGetEvent>(OnAccent);
    }

    private void OnAccent(EntityUid uid, HackerAccentComponent component, ref AccentGetEvent args)
    {
        args.Message = Replace(args.Message);
    }
}
