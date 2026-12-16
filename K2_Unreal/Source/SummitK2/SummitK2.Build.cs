using UnrealBuildTool;
public class SummitK2 : ModuleRules
{
    public SummitK2(ReadOnlyTargetRules target) : base(target)
    {
        PCHUsage = PCHUsageMode.UseExplicitOrSharedPCHs;
        PublicDependencyModuleNames.AddRange(new string[] {"Core","CoreUObject","Engine","InputCore","ProceduralMeshComponent","Json","Slate","SlateCore"});
        RuntimeDependencies.Add("$(ProjectDir)/SourceData/Atlas/Bilder/*.png", StagedFileType.UFS);
        RuntimeDependencies.Add("$(ProjectDir)/SourceData/Atlas/Book.json", StagedFileType.UFS);
        RuntimeDependencies.Add("$(ProjectDir)/SourceData/Fonts/*.ttf", StagedFileType.UFS);
        RuntimeDependencies.Add("$(ProjectDir)/SourceData/Tour/...", StagedFileType.UFS);
        RuntimeDependencies.Add("$(ProjectDir)/SourceData/Data/K2.bytes", StagedFileType.UFS);
        RuntimeDependencies.Add("$(ProjectDir)/SourceData/Data/K2Range.bytes", StagedFileType.UFS);
    }
}
