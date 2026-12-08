RoomSetData.Elysium =
{
	BaseElysium =
	{
		DebugOnly = true,

		LegalEncounters = { "GeneratedElysium" },
		DevotionEncounters = {"DevotionTestElysium"},
		LocationText = "Location_Elysium",
		SecretSpawnChance = 0.15,
		SecretMinDepth = 2,
		SecretMinInterval = 4,
		ChallengeSpawnChance = 0.3,
		WellShopSpawnChance = 0.4,
		WellShopRequirements =
		{
			RequiredMinCompletedRuns = 1,
			RequiredMinRoomsSinceWellShop = 2,
		},
		ChallengeMinDepth = 3,
		ChallengeMinInterval = 3,
		TrapOptions = TrapsBiome2,
		MaxAppearancesThisBiome = 1,
	},

	C_Combat01 =
	{
		InheritFrom = { "BaseElysium", "RandomizeTrapTypes" },

		NumExits = 3,
		ZoomFraction = 0.85,
	},

	C_Combat02 =
	{
		InheritFrom = { "BaseElysium", "RandomizeTrapTypes" },

		NumExits = 3,
		ZoomFraction = 0.85,
	},

	C_Combat03 =
	{
		InheritFrom = { "BaseElysium", "RandomizeTrapTypes" },

		NumExits = 3,
		ZoomFraction = 0.85,
	},

	C_PreBoss01 =
	{
		InheritFrom = { "BaseElysium" },

		LinkedRoom = "B_Boss01",
		ForceAtBiomeDepthMin = 12,
		ForceAtBiomeDepthMax = 12,

		LegalEncounters = { "Shop" },
		ForcedFirstReward = "Shop",
		ForcedRewardStore = "RunProgress",
		IneligibleRewards = { "Devotion", "RoomRewardMoneyDrop", },

		Ambience = "/Leftovers/Object Ambiences/ShipwreckAmbience",
		MusicActiveStems = { "Bass", "Drums" },
		MusicMutedStems = { "Guitar" },

		DistanceTriggers =
		{
			{
				TriggerObjectType = "WeaponShop", WithinDistance = 1600,
				VoiceLines =
				{
					-- The gods were pleased with all his bravery.
					-- { Cue = "/VO/Storyteller_0046", PreLineWait = 0.35 },
				},
			},
		},

		MusicMutedStems = { "Drums" },
		ReverbValue = -1.0,
	},

	C_Boss01 =
	{
		InheritFrom = { "BaseElysium" },

		RequiresLinked = true,
		LinkedRoom = "B_PostBoss01",
		Milestone = true,
		MilestoneIcon = "BossIcon",
		ResetBinks = true,
		LegalEncounters = { "Empty", },
		ForcedRewardStore = "MetaProgress",
		EligibleRewards = { "RoomRewardMetaPointDrop" },
		RewardAmount = 200,
		BlockTreasureImps = true,

		ThanatosSpawnChance = 0,

		IntroSequenceDuration = 1.5,

		UnthreadedEvents =
		{
			{ FunctionName = "BossIntro", Args = { EnemyType = "Fiend" } },
		},

		EnterVoiceLines =
		{
			-- You. Come to fulfill my father's wishes?
			{ Cue = "/VO/ZagreusField_0127", PreLineWait = 1.35, ChanceToPlayAgain = 0.3 },
		},

		RequiredKillsObject = "Fiend",
		RequiredKillsCount = 1,
		RequiredKillVoiceLines =
		{
			BreakIfPlayed = true,
			RandomRemaining = true,

			-- Be seeing you around, Meg.
			-- { Cue = "/VO/ZagreusField_0173", PreLineWait = 1.0 },
			-- Got you that time, Meg.
			-- { Cue = "/VO/ZagreusField_0174", PreLineWait = 1.0 },
			-- Got you.
			-- { Cue = "/VO/ZagreusField_0175", PreLineWait = 1.0 },
		},

		Ambience = "/Leftovers/Ambience/CreepyHauntedWindLoop",
		MusicActiveStems = { "Bass", "Drums" },
		MusicMutedStems = { "Guitar" },
		MusicStartDelay = 0.25,
	},

	C_PostBoss01 =
	{
		InheritFrom = { "BaseElysium" },
		LegalEncounters = { "Empty" },

		RequiresLinked = true,
		NextRoomSet = { "Asphodel" },
		NoReward = true,
		UseBiomeMap = true,
		BlockRunProgressUI = true,
	},

	C_MiniBoss01 =
	{
		InheritFrom = { "BaseElysium" },

		MaxCreationsThisRun = 1,
		ForceAtBiomeDepthMin = 5,
		ForceAtBiomeDepthMax = 9,
		Music = "/Music/MusicExploration2_MC",
		MusicSection = 2,
		EndMusicOnCombatOver = 20,
		BlockTreasureImps = true,
		ForcedRewardStore = "RunProgress",
		EligibleRewards = { "Boon" },

		ThanatosSpawnChance = 0,

		SecretSpawnChance = 0.0,
		--HealthGateRequirements = {},
		ThreadedEvents =
		{
			{ FunctionName = "MiniBossRoomPresentation" },
		},
	},

	C_Shop01 =
	{
		InheritFrom = { "BaseElysium" },
		MaxCreationsThisRun = 1,
		ForceAtBiomeDepthMin = 4,
		ForceAtBiomeDepthMax = 7,
		RequiredMinExits = 2,
		LegalEncounters = { "Shop" },
		ForcedReward = "Shop",

		EntranceDirection = "Right",

		Ambience = "/Leftovers/Object Ambiences/ShipwreckAmbience",
		MusicActiveStems = { "Bass", "Drums" },
		MusicMutedStems = { "Guitar" },
		-- Music = "/Music/MusicExploration3_MC",
		-- EndMusicOnExit = 5,

		InspectPoints =
		{
			[390000] =
			{
				PlayOnce = true,
				UseText = "UseExamineMisc",
				InteractTextLineSets =
				{
					CharonFirstInspect =
					{
						{ Cue = "/VO/Storyteller_0116",
							Text = "{#DialogueItalicFormat}The infernal wares of the stygian boatman, Charon, lie sprawled about, available for sale to whomever would be willing to quench the boatman's great thirst for riches." },
					},
				},
			},
		},

		DistanceTriggers =
		{
			{
				TriggerObjectType = "WeaponShop", WithinDistance = 1600,
				VoiceLines =
				{
					-- The gods were pleased with all his bravery.
					-- { Cue = "/VO/Storyteller_0046", PreLineWait = 0.35 },
				},
			},
		},

		-- MusicMutedStems = { "Drums" },
		ReverbValue = 2.0,
	},

	C_Reprieve01 =
	{
		InheritFrom = { "BaseElysium" },
		IneligibleRewards = { "Devotion" },
		RequiredMinCompletedRuns = 0,
		RequiredMinBiomeDepth = 3,
		MaxCreationsThisRun = 1,
		LegalEncounters = { "HealthRestore" },
		EntranceDirection = "LeftRight",

		Ambience = "/Leftovers/Ambience/StillWaterAmbience",
		MusicActiveStems = { "Bass", "Drums" },
		MusicMutedStems = { "Guitar" },
	},

	C_Intro =
	{
		InheritFrom = { "BaseElysium" },
		LegalEncounters = { "Empty" },
		IntroSequenceDuration = 1.0,
		ThanatosSpawnChance = 0,
		NoReward = true,

		ForceAtBiomeDepthMin = 0,
		ForceAtBiomeDepthMax = 1,
		MaxAppearancesThisBiome = 1,

		ThreadedEvents =
		{
			{ FunctionName = "DisplayLocationText", Args = { Text = "Location_Elysium" } },
		},

		-- Room Audio Below This Line
		MusicActiveStems = { "Guitar", "Bass", "Drums" },
		MusicStartDelay = 1.75,
		MusicMutedStems = { "Drums" },

		InspectPoints =
		{
			[430448] =
			{
				PlayOnce = true,
				UseText = "UseExamineMisc",
				InteractTextLineSets =
				{
					ElysiumIntroFirstInspect =
					{
						EndWait = 0.35,
						{Text = "{#DialogueItalicFormat}The great ampitheater of Rhadamanthys. The righteous dead flock through the gates to bear witness to a competition like no other." },
					},
				},
			},
		},
	},
}

OverwriteTableKeys( RoomData, RoomSetData.Elysium )