using UnrealBuildTool;
public class SummitK2Target : TargetRules
{
    public SummitK2Target(TargetInfo target) : base(target)
    {
        Type = TargetType.Game;
        DefaultBuildSettings = BuildSettingsVersion.V5;
        IncludeOrderVersion = EngineIncludeOrderVersion.Unreal5_6;
        ExtraModuleNames.Add("SummitK2");
    }
}
