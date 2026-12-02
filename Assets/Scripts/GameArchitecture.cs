using NightTrial;
using QFramework;

public sealed class GameArchitecture : Architecture<GameArchitecture>
{
    protected override void Init()
    {
        RegisterModel(new NightTrialModel());
        RegisterSystem(new NightTrialSystem());
    }
}
