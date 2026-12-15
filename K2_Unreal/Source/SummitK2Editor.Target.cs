using UnrealBuildTool;
public class SummitK2EditorTarget : TargetRules
{
    public SummitK2EditorTarget(TargetInfo target) : base(target)
    {
        Type = TargetType.Editor;
        DefaultBuildSettings = BuildSettingsVersion.V5;
        IncludeOrderVersion = EngineIncludeOrderVersion.Unreal5_6;
        ExtraModuleNames.Add("SummitK2");
    }
}
