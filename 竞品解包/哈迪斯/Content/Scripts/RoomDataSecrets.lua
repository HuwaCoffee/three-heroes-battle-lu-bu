RoomSetData.Secrets =
{
	BaseSecret =
	{
		DebugOnly = true,

		EntranceFunctionName = "RoomEntrancePortal",
		NextRoomEntranceFunctionName = "RoomEntrancePortal",
		EntranceAnimation = "ZagreusDashEntrance",
		EntranceVfx = "ProjectileFlareIceDeath",
		ExitAnimation = "ZagreusSecretDoorExit",
		ExitVfx = "ProjectileFlareIceDeath",
		ExitDoorOpenAnimation = "ExitDoorLinesSpecial",
		ExitDoorCloseAnimation = "ExitDoorLinesSpecial",
		SkipLastKillPresentation = true,
		UsePromptOffsetY = 120,
		LocationText = "Location_Secret",
		Ambience = "/Leftovers/Ambience/MountainAmbience",
		SecretMusic = "/Music/MusicExploration3_MC",
		SkipLeavePrevRoomSFX = true,
		UsePreviousRoomSet = true,
		BlockHeroLight = true,
		ForcedRewardStore = "Secrets",
		LegalEncounters = { "Empty" },
		ZoomFraction = 0.75,
		BreakableOptions = { "BreakableIdle1", "BreakableIdle2", "BreakableIdle3" },
		BreakableValueOptions = { MaxHighValueBreakables = 3 },
		SoftClamp = 0.75,
		EnterVoiceLines =
		{
			BreakIfPlayed = true,
			RandomRemaining = true,
			PreLineWait = 1.4,
			ChanceToPlay = 0.75,
			SuccessiveChanceToPlay = 0.66,
			-- Huh...
			-- { Cue = "/VO/ZagreusField_0200" },
			-- Interesting.
			{ Cue = "/VO/ZagreusField_0201" },
			-- Where in the...
			{ Cue = "/VO/ZagreusField_0202" },
			-- Let's see...
			{ Cue = "/VO/ZagreusField_0203" },
			-- Well then...
			{ Cue = "/VO/ZagreusField_0204" },
			-- All right then.
			{ Cue = "/VO/ZagreusField_0205" },
			-- Oof.
			{ Cue = "/VO/ZagreusField_0206" },
			-- Where am I?
			{ Cue = "/VO/ZagreusField_0425" },
			-- Darkness...
			{ Cue = "/VO/ZagreusField_0122" },
		},
	},

	RoomSecret01 =
	{
		InheritFrom = { "BaseSecret" },
		SpawnRewardOnId = 412405,
		NumExits=1,

		InspectPoints =
		{
			[505097] =
			{
				PlayOnce = true,
				UseText = "UseExamineMisc",
				InteractTextLineSets =
				{
					Inspect_RoomSecret01_01 =
					{
						-- Could you keep it down?
						EndCue = "/VO/ZagreusField_0535",
						EndWait = 0.35,
						{ Cue = "/VO/Storyteller_0161",
							Text = "{#DialogueItalicFormat}The deepest reaches of the Underworld... the void from which all life and consciousness sprang forth during the dawn of time... the realm of Chaos. A land almost unseen even to denizens of death's kingdom." },
					},
				},
			},
		},
	},

	RoomSecret02 =
	{
		InheritFrom = { "BaseSecret" },
		SpawnRewardOnId = 412428,
		NumExits=1,

		InspectPoints =
		{
			[505099] =
			{
				PlayOnce = true,
				UseText = "UseExamineMisc",
				InteractTextLineSets =
				{
					Inspect_RoomSecret02_01 =
					{
						-- It wasn't all that hard to find really.
						EndCue = "/VO/ZagreusField_0937",
						EndWait = 0.35,
						{ Cue = "/VO/Storyteller_0201",
							Text = "{#DialogueItalicFormat}The fathomless expanses hidden in darkest corners of the Underworld stretch well past the notice of Lord Hades himself; and yet, the interfering Prince somehow discovers passage there." },
					},
				},
			},
		},
	},

	RoomSecret03 =
	{
		InheritFrom = { "BaseSecret" },
		SpawnRewardOnId = 412426,
		NumExits=1,

		InspectPoints =
		{
			[505098] =
			{
				PlayOnce = true,
				UseText = "UseExamineMisc",
				InteractTextLineSets =
				{
					Inspect_RoomSecret03_01 =
					{
						-- I'd best take all the evidence I find.
						EndCue = "/VO/ZagreusField_0938",
						EndWait = 0.35,
						{ Cue = "/VO/Storyteller_0202",
							Text = "{#DialogueItalicFormat}Within the Underworld's quietest, most solitary, darkest passageways lie hidden evidence of the beginning of all things, of Chaos! The most ancient sculptor that has shaped this world." },
					},
				},
			},
		},
	},
}

OverwriteTableKeys( RoomData, RoomSetData.Secrets )

RoomSetData.HealthGated =
{
	BaseHealthGatedRoom =
	{
		DebugOnly = true,

		UseText = "UseHealthGate_Locked_PreReward",
		LockedUseText = "UseHealthGate_Locked_PostReward",
		UnlockedUseText = "UseHealthGate_Unlocked",

		NextRoomSetNoGenerate = { "Tartarus" },
		LegalEncounters = { "Empty" },
		UseSound = "/Leftovers/SFX/NomadSprint",
		NoReward = true,

		EntranceFunctionName = "RoomEntrancePortal",
		NextRoomEntranceFunctionName = "RoomEntrancePortal",
		UsePreviousRoomSet = true,

		SecretMusic = "/Music/MusicExploration1_MC",
		Ambience = "/Leftovers/Ambience/MountainAmbience",

		EntranceAnimation = "ZagreusRangedWeapon_Fire",
		EntranceVfx = "PoseidonDashParticles",
		ExitAnimation = "ZagreusRangedWeapon_Fire",
		ExitVfx = "PoseidonDashParticles",
		UsePromptOffsetY = 120,
	},

	RoomTreasure02 =
	{
		InheritFrom = { "BaseHealthGatedRoom" },
		LegalEncounters = { "HealthGateLoot" },
		NumExits = 1,

		EnterVoiceLines =
		{
			BreakIfPlayed = true,
			RandomRemaining = true,
			PreLineWait = 1.5,
			SuccessiveChanceToPlayAll = 0.5,

			-- This is... unfamiliar.
			{ Cue = "/VO/ZagreusField_0424", PlayOnce = true, },
			-- Master Chaos! I've returned.
			{ Cue = "/VO/ZagreusField_0426", RequiredPlayed = { "/VO/ZagreusField_0424", "/VO/ZagreusField_0427" } },
			-- The heart of the Underworld.
			{ Cue = "/VO/ZagreusField_0427", PlayOnce = true, RequiredPlayed = { "/VO/ZagreusField_0424", } },
		},
	}
}
OverwriteTableKeys( RoomData, RoomSetData.HealthGated )