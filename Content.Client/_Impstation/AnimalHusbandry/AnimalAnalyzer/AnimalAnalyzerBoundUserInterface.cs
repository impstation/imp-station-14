using Content.Shared._Impstation.AnimalHusbandry.UI;
using JetBrains.Annotations;
using Robust.Client.UserInterface;

namespace Content.Client._Impstation.AnimalHusbandry.AnimalAnalyzer;

[UsedImplicitly]
public sealed class AnimalAnalyzerBoundUserInterface(EntityUid owner, Enum uiKey) : BoundUserInterface(owner, uiKey)
{
    [ViewVariables] private AnimalAnalyzerWindow? _window;
    private AnimalAnalyzerState? _state;

    protected override void Open()
    {
        base.Open();
        _window = this.CreateWindow<AnimalAnalyzerWindow>();

        _window.OpenCenteredRight();
        _window.Title = EntMan.GetComponent<MetaDataComponent>(Owner).EntityName;
        Update();
    }

    protected override void UpdateState(BoundUserInterfaceState state)
    {
        base.UpdateState(state);
        if (state is not AnimalAnalyzerState animal)
            return;

        _state = animal;
    }

    public override void Update()
    {
        base.Update();

        if (_state is not { } state)
            return;

        _window?.Update(state);
    }
}
