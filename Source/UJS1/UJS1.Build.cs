// Copyright Epic Games, Inc. All Rights Reserved.

using UnrealBuildTool;

public class UJS1 : ModuleRules
{
	public UJS1(ReadOnlyTargetRules Target) : base(Target)
	{
		PCHUsage = PCHUsageMode.UseExplicitOrSharedPCHs;

		PublicDependencyModuleNames.AddRange(new string[] {
			"Core",
			"CoreUObject",
			"Engine",
			"InputCore",
			"EnhancedInput",
			"AIModule",
			"StateTreeModule",
			"GameplayStateTreeModule",
			"UMG",
			"Slate"
		});

		PrivateDependencyModuleNames.AddRange(new string[] { });

		PublicIncludePaths.AddRange(new string[] {
			"UJS1",
			"UJS1/Variant_Platforming",
			"UJS1/Variant_Platforming/Animation",
			"UJS1/Variant_Combat",
			"UJS1/Variant_Combat/AI",
			"UJS1/Variant_Combat/Animation",
			"UJS1/Variant_Combat/Gameplay",
			"UJS1/Variant_Combat/Interfaces",
			"UJS1/Variant_Combat/UI",
			"UJS1/Variant_SideScrolling",
			"UJS1/Variant_SideScrolling/AI",
			"UJS1/Variant_SideScrolling/Gameplay",
			"UJS1/Variant_SideScrolling/Interfaces",
			"UJS1/Variant_SideScrolling/UI"
		});

		// Uncomment if you are using Slate UI
		// PrivateDependencyModuleNames.AddRange(new string[] { "Slate", "SlateCore" });

		// Uncomment if you are using online features
		// PrivateDependencyModuleNames.Add("OnlineSubsystem");

		// To include OnlineSubsystemSteam, add it to the plugins section in your uproject file with the Enabled attribute set to true
	}
}
