// Copyright Epic Games, Inc. All Rights Reserved.

using UnrealBuildTool;

public class shoter : ModuleRules
{
	public shoter(ReadOnlyTargetRules Target) : base(Target)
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
			"shoter",
			"shoter/Variant_Platforming",
			"shoter/Variant_Platforming/Animation",
			"shoter/Variant_Combat",
			"shoter/Variant_Combat/AI",
			"shoter/Variant_Combat/Animation",
			"shoter/Variant_Combat/Gameplay",
			"shoter/Variant_Combat/Interfaces",
			"shoter/Variant_Combat/UI",
			"shoter/Variant_SideScrolling",
			"shoter/Variant_SideScrolling/AI",
			"shoter/Variant_SideScrolling/Gameplay",
			"shoter/Variant_SideScrolling/Interfaces",
			"shoter/Variant_SideScrolling/UI"
		});

		// Uncomment if you are using Slate UI
		// PrivateDependencyModuleNames.AddRange(new string[] { "Slate", "SlateCore" });

		// Uncomment if you are using online features
		// PrivateDependencyModuleNames.Add("OnlineSubsystem");

		// To include OnlineSubsystemSteam, add it to the plugins section in your uproject file with the Enabled attribute set to true
	}
}
