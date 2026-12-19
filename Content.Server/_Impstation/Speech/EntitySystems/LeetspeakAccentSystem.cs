using System.Text.RegularExpressions;
using Content.Server._Impstation.Speech.Components;
using Content.Shared.Speech;
using Robust.Shared.Random;
using System.Text;

namespace Content.Server._Impstation.Speech.EntitySystems;

public sealed class LeetspeakAccentSystem : EntitySystem
{
    [Dependency] private readonly IRobustRandom _random = default!;

    public string Replace(string message)
    {
        var msg = message;


        var msgBuilder = new StringBuilder(msg);

        // random letter number replacements
        for (var i = 0; i < msgBuilder.Length; i++)
        {
            {
                if (_random.Prob(0.5f)) // 50% to replace letters with numbers
                {
                    msgBuilder[i] = msgBuilder[i] switch
                    {
                        'A' => '4',
                        'a' => '4',
                        'E' => '3',
                        'e' => '3',
                        'I' => '1',
                        'i' => '1',
                        'O' => '0',
                        'o' => '0',
                        'S' => '5',
                        's' => '5',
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
        SubscribeLocalEvent<LeetspeakAccentComponent, AccentGetEvent>(OnAccent);
    }

    private void OnAccent(EntityUid uid, LeetspeakAccentComponent component, ref AccentGetEvent args)
    {
        args.Message = Replace(args.Message);
    }
}
