RoomSetData.Asphodel =
{
	BaseAsphodel =
	{
		DebugOnly = true,

		LegalEncounters = { "GeneratedAsphodel", "GeneratedAsphodel", "GeneratedAsphodel", "SurvivalAsphodel" },
		ChallengeEncounterName = "TimeChallengeAsphodel",
		LocationText = "Location_Asphodel",
		DevotionEncounters = {"DevotionTestAsphodel"},
		--ExtraDoorActivateChance = 0.4,
		SecretSpawnChance = 0.15,
		SecretMinDepth = 2,
		SecretMinInterval = 4,
		ChallengeSpawnChance = 0.4,
		WellShopSpawnChance = 0.4,
		WellShopRequirements =
		{
			RequiredMinCompletedRuns = 1,
			RequiredMinRoomsSinceWellShop = 2,
		},
		ChallengeMinDepth = 2,
		ChallengeMinInterval = 2,
		TrapOptions = TrapsBiome2,
		ExitDoorIconOffzetZ = 100,
		ExitDoorIconOffzetY = 0,
		EntranceFunctionName = "AsphodelEnterRoomPresentation",
		ZoomFraction = 0.88,
		FootstepAnimationL = "AshFootstepL",
		FootstepAnimationR = "AshFootstepR",
		SwapSounds =
		{
			["/SFX/Player Sounds/FootstepsHardSurface"] = "/SFX/Player Sounds/FootstepsSandMEDIUM",
			["/SFX/Player Sounds/FootstepsHardSurfaceRun"] = "/SFX/Player Sounds/FootstepsSandMEDIUMRun",
		},
		StopSecretMusic = true,
		MinDepthBeforeIntros = 2,
		MaxAppearancesThisBiome = 1,
		IntroSequenceDuration = 0.8,

		ExitDoorOpenAnimation = "ExitDoorLinesAsphodelUsed",
		ExitDoorCloseAnimation = "ExitDoorLinesAsphodelUsed",

		HazardData =
		{
			SpawnPointGroupName = "Hazards",
			ObstacleName = "LavaSplash",
			SpawnRate = 10,
			SpawnsPerBurstMin = 4,
			SpawnsPerBurstMax = 5,
		},
		CameraWalls = true,
		SoftClamp = 0.0,
		--BreakableOptions = { "BreakableAsphodelIdle" },
		BreakableValueOptions = { MaxHighValueBreakables = 3 },
	},

	B_Combat01 =
	{
		InheritFrom = { "BaseAsphodel", "RandomizeTrapTypesAll" },
		NumExits = 2,
		EntranceDirection = "Left",

		ExitsUnlockedDistanceTriggers =
		{
			{
				TriggerObjectType = "HeroExit",
				WithinDistance = 600,
				GlobalVoiceLines = "ForkingPathVoiceLines",
			},
		},
	},

	B_Combat02 =
	{
		InheritFrom = { "BaseAsphodel", "RandomizeTrapTypes" },

		NumExits = 2,
		EntranceDirection = "Right",

		ExitsUnlockedDistanceTriggers =
		{
			{
				TriggerObjectType = "HeroExit",
				WithinDistance = 600,
				GlobalVoiceLines = "ForkingPathVoiceLines",
			},
		},
	},

	B_Combat03 =
	{
		InheritFrom = { "BaseAsphodel", "RandomizeTrapTypes" },

		NumExits = 2,
		EntranceDirection = "LeftRight",

		ExitsUnlockedDistanceTriggers =
		{
			{
				TriggerObjectType = "HeroExit",
				WithinDistance = 600,
				GlobalVoiceLines = "ForkingPathVoiceLines",
			},
		},
	},

	B_Combat04 =
	{
		InheritFrom = { "BaseAsphodel", "RandomizeTrapTypes" },

		NumExits = 3,
		EntranceDirection = "Right",

		ExitsUnlockedDistanceTriggers =
		{
			{
				TriggerObjectType = "HeroExit",
				WithinDistance = 600,
				GlobalVoiceLines = "ForkingPathVoiceLines",
			},
		},
	},

	B_Combat05 =
	{
		InheritFrom = { "BaseAsphodel", "RandomizeTrapTypes" },

		NumExits = 2,
		EntranceDirection = "Left",

		ExitsUnlockedDistanceTriggers =
		{
			{
				TriggerObjectType = "HeroExit",
				WithinDistance = 600,
				GlobalVoiceLines = "ForkingPathVoiceLines",
			},
		},
	},

	B_Combat06 =
	{
		InheritFrom = { "BaseAsphodel", "RandomizeTrapTypes" },

		NumExits = 2,
		EntranceDirection = "Left",

		ExitsUnlockedDistanceTriggers =
		{
			{
				TriggerObjectType = "HeroExit",
				WithinDistance = 600,
				GlobalVoiceLines = "ForkingPathVoiceLines",
			},
		},
	},

	B_Combat07 =
	{
		InheritFrom = { "BaseAsphodel", "RandomizeTrapTypes" },

		NumExits = 2,
		EntranceDirection = "Left",

		ExitsUnlockedDistanceTriggers =
		{
			{
				TriggerObjectType = "HeroExit",
				WithinDistance = 600,
				GlobalVoiceLines = "ForkingPathVoiceLines",
			},
		},
	},

	B_Combat08 =
	{
		InheritFrom = { "BaseAsphodel", "RandomizeTrapTypes" },

		NumExits = 2,
		EntranceDirection = "Left",

		ExitsUnlockedDistanceTriggers =
		{
			{
				TriggerObjectType = "HeroExit",
				WithinDistance = 600,
				GlobalVoiceLines = "ForkingPathVoiceLines",
			},
		},
	},

	B_PreBoss01 =
	{
		InheritFrom = { "BaseAsphodel" },
		NumExits = 1,
		EntranceDirection = "LeftRight",

		LinkedRoom = "B_Boss01",
		ForceAtBiomeDepthMin = 8,
		ForceAtBiomeDepthMax = 8,

		LegalEncounters = { "Shop" },
		ForcedFirstReward = "Shop",
		ForcedRewardStore = "RunProgress",
		IneligibleRewards = { "Devotion", "RoomRewardMoneyDrop", },
		SpawnRewardOnId = 370050,
		FlipHorizontalChance = 0.0,

		InspectPoints =
		{
			[370027] =
			{
				PlayOnce = true,
				UseText = "UseExamineMisc",
				InteractTextLineSets =
				{
					Inspect_B_PreBoss_01_01 =
					{
						-- Way to spoil the surprise, old man.
						EndCue = "/VO/ZagreusField_0932",
						EndWait = 0.4,
						{ Cue = "/VO/Storyteller_0196",
							Text = "{#DialogueItalicFormat}Having traversed the flaming river Phlegethon to gain this vantage point, relentless Zagreus must now confront a foe of unimaginable savagery, who lies ahead, awaiting patiently its time to strike." },
					},
				},
			},
		},
	},

	B_Boss01 =
	{
		InheritFrom = { "BaseAsphodel" },
		NumExits = 1,
		EntranceDirection = "Right",

		RequiresLinked = true,
		LinkedRoom = "B_PostBoss01",
		Milestone = true,
		MilestoneIcon = "BossIcon",
		ResetBinks = true,
		LegalEncounters = { "BossHydra", },
		ForcedRewardStore = "MetaProgress",
		EligibleRewards = { "RoomRewardMetaPointDrop" },
		RewardAmount = 40,
		SpawnRewardOnId = 40128,
		BlockTreasureImps = true,
		FlipHorizontalChance = 0.0,

		EntranceFunctionName = "RoomEntranceBossHydra",
		EntranceGroupName = "EntranceObstacles",
		ExitGroupName = "ExitObstacles",
		IntroSequenceDuration = 4.5,
		BlockCameraReattach = true,

		ZoomFraction = 0.75,
		CameraZoomWeights =
		{
			[510234] = 1.25, -- Top
			[510235] = 0.75,
			[510236] = 0.75,
			[510237] = 0.75,
		},

		ThanatosSpawnChance = 0,

		EnterVoiceLines =
		{
			BreakIfPlayed = true,
			RandomRemaining = true,
			PreLineWait = 1.35,

			-- You. Come to fulfill my father's wishes?
			{ Cue = "/VO/ZagreusField_0127", RequiredPlayed = { "/VO/ZagreusField_0447" } },
			-- Erm... hello?
			{ Cue = "/VO/ZagreusField_0447" },
			-- You touch me, and I shall have your head.
			{ Cue = "/VO/ZagreusField_0448", RequiredPlayed = { "/VO/ZagreusField_0447" } },
			-- You touch me, and I shall have your head(s).
			{ Cue = "/VO/ZagreusField_0449", RequiredPlayed = { "/VO/ZagreusField_0448" } },
			-- Big one, huh.
			{ Cue = "/VO/ZagreusField_0446", RequiredPlayed = { "/VO/ZagreusField_0447" } },
			-- Get back in the lava and no-one gets hurt.
			{ Cue = "/VO/ZagreusField_0450", RequiredPlayed = { "/VO/ZagreusField_0447" } },
			-- I wouldn't mess with me if I were you.
			{ Cue = "/VO/ZagreusField_0451", RequiredPlayed = { "/VO/ZagreusField_0447" } },
			-- Come and get it.
			{ Cue = "/VO/ZagreusField_0452", RequiredPlayed = { "/VO/ZagreusField_0447" } },
		},

		RequiredKillsObject = "HydraHeadImmortal",

		UnthreadedEvents =
		{
			{ FunctionName = "BossIntro", Args = { EnemyType = "HydraHeadImmortal" } },
		},

		RequiredKillsObject = "HydraHeadImmortal",
		RequiredKillsCount = 1,
		RequiredKillVoiceLines =
		{
			BreakIfPlayed = true,
			RandomRemaining = true,
			PreLineWait = 5.75,

			-- Got you.
			{ Cue = "/VO/ZagreusField_0458" },
			-- Whew, any more heads you'd like chopped off? No?
			{ Cue = "/VO/ZagreusField_0459" },
			-- And don't come back!
			{ Cue = "/VO/ZagreusField_0460" },
		},

		MusicActiveStems = { "Guitar", "Bass", "Drums" },
		MusicSection = 2,
		MusicStartDelay = 0.25,

		ExitFunctionName = "EndEarlyAccessPresentation",
		SkipLoadNextMap = true,
	},

	B_PostBoss01 =
	{
		InheritFrom = { "BaseAsphodel" },
		LegalEncounters = { "Empty" },

		RequiresLinked = true,
		NextRoomSet = { "Elysium" },
		NoReward = true,
		UseBiomeMap = true,
		BlockRunProgressUI = true,
		FlipHorizontalChance = 0.0,
	},

	B_Wrapping01 =
	{
		InheritFrom = { "BaseAsphodel", "RandomizeTrapTypes" },

		LegalEncounters = { "WrappingAsphodel" },
		FlipHorizontalChance = 0.0,

		ForcedRewardStore = "RunProgress",
		EligibleRewards = { "Boon" },
		BoonRaritiesOverride = { LegendaryChance = 0.1, EpicChance = 0.25, RareChance = 0.90 },

		MaxCreationsThisRun = 1,
		ForceAtBiomeDepthMin = 4,
		ForceAtBiomeDepthMax = 7,
		MaxAppearancesThisBiome = 1,
		NumExits = 1,
		EntranceDirection = "LeftRight",

		SecretMusic = "/Music/BlankMusicCue",

		CameraWalls = false,

		HazardData =
		{
			SpawnPointGroupName = "HazardSpawnPoints",
			ObstacleName = "LavaSplash",
			SpawnRate = 3,
			SpawnsPerBurstMin = 1,
			SpawnsPerBurstMax = 3,
			StartDelay = 4,
		},

		EnterVoiceLines =
		{
			RandomRemaining = true,
			PreLineWait = 4.25,
			SuccessiveChanceToPlayAll = 0.5,

			-- Here goes nothing.
			{ Cue = "/VO/ZagreusField_0557" },
			-- Away we go.
			{ Cue = "/VO/ZagreusField_0558" },
			-- Moving right along.
			{ Cue = "/VO/ZagreusField_0559" },
		},
	},

	B_Shop01 =
	{
		InheritFrom = { "BaseAsphodel" },
		NumExits = 1,
		MaxCreationsThisRun = 1,
		ForceAtBiomeDepthMin = 4,
		ForceAtBiomeDepthMax = 5,
		RequiredMinExits = 2,
		LegalEncounters = { "Shop" },
		ForcedReward = "Shop",
		EntranceDirection = "Right",

		SpawnRewardGlobalVoiceLines = "FoundShopVoiceLines",

		InspectPoints =
		{
			[390000] =
			{
				PlayOnce = true,
				UseText = "UseExamineMisc",
				InteractTextLineSets =
				{
					Inspect_B_Shop_01_01 =
					{
						-- I do enjoy dead people's fineries.
						EndCue = "/VO/ZagreusField_0933",
						EndWait = 0.3,
						{ Cue = "/VO/Storyteller_0197",
							Text = "{#DialogueItalicFormat}The searing flame and ashes of the river Phlegethon mean nothing to the ferryman, Charon, who travels all the waters of the Underworld, bearing the dead, the damned, and all their fineries." },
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
	},

	B_Reprieve01 =
	{
		InheritFrom = { "BaseAsphodel" },
		NumExits = 1,
		IneligibleRewards = { "Devotion", "RoomRewardMetaPointDropHard" },
		RequiredMinCompletedRuns = 0,
		RequiredMinBiomeDepth = 3,
		MaxCreationsThisRun = 1,
		LegalEncounters = { "HealthRestore" },
		EntranceDirection = "Left",
		SpawnRewardOnId = 410000,
		ZoomFraction = 0.75,

		MusicMutedStems = { "Guitar", "Drums", "Bass" },
		EnterGlobalVoiceLines = "EnteredReprieveRoomVoiceLines",

		InspectPoints =
		{
			[506296] =
			{
				PlayOnce = true,
				UseText = "UseExamineMisc",
				InteractTextLineSets =
				{
					Inspect_B_Reprieve_01_01 =
					{
						-- You feeling lucky, too, old man? Then show yourself! No...?
						EndCue = "/VO/ZagreusField_0934",
						EndWait = 0.3,
						{ Cue = "/VO/Storyteller_0198",
							Text = "{#DialogueItalicFormat}Hidden well within the limitless inferno of the river Phlegethon, somehow, a trickle of life-giving water yet remains; as though provided by the Fates themselves unto the very lucky Prince." },
					},
				},
			},
		},

		DistanceTriggers =
		{
			{
				TriggerObjectType = "HealthFountain", WithinDistance = 800,
				VoiceLines =
				{
					BreakIfPlayed = true,
					RandomRemaining = true,
					SuccessiveChanceToPlay = 0.33,

					-- What's this doing all the way out here?
					{ Cue = "/VO/ZagreusField_0760" },
					-- Is that a sight for sore eyes.
					{ Cue = "/VO/ZagreusField_0761" },
					-- What's that thing doing here?
					{ Cue = "/VO/ZagreusField_0762" },
					-- How'd that get here?
					{ Cue = "/VO/ZagreusField_0763" },
				},
			},
		},
	},

	B_Intro =
	{
		InheritFrom = { "BaseAsphodel" },
		NumExits = 1,
		LegalEncounters = { "Empty" },
		IntroSequenceDuration = 1.0,
		NoReward = true,
		SkipLastKillPresentation = true,
		EntranceFunctionName = "RoomEntranceStandard",
		UnthreadedEvents = EncounterEventsNonCombat,
		FlipHorizontalChance = 0.0,

		ForceAtBiomeDepthMin = 0,
		ForceAtBiomeDepthMax = 1,
		MaxAppearancesThisBiome = 1,

		ThreadedEvents =
		{
			{ FunctionName = "DisplayLocationText", Args = { Text = "Location_Asphodel" } },
		},

		-- Room Audio Below This Line
		MusicActiveStems = { "Guitar", "Bass", "Drums" },
		MusicStartDelay = 1.75,
		MusicMutedStems = { "Drums" },
		PlayBiomeMusic = true,
		MusicSection = 0,

		EnterVoiceLines =
		{
			RandomRemaining = true,
			PreLineWait = 2.65,
			-- Getting warmer.
			{ Cue = "/VO/ZagreusField_0261" },
			-- Now we're getting somewhere.
			{ Cue = "/VO/ZagreusField_0262" },
			-- Change of scenery at least.
			{ Cue = "/VO/ZagreusField_0263" },
			-- The Asphodel Meadows...
			{ Cue = "/VO/ZagreusField_0264" },
			-- Made it to Asphodel...
			{ Cue = "/VO/ZagreusField_0265" },
		},

		InspectPoints =
		{
			[480897] =
			{
				PlayOnce = true,
				UseText = "UseExamineMisc",
				InteractTextLineSets =
				{
					Inspect_B_Intro_01_01 =
					{
						-- I'm only flame-resistant not flame-proof.
						EndCue = "/VO/ZagreusField_0936",
						EndWait = 0.35,
						{ Cue = "/VO/Storyteller_0200",
							Text = "{#DialogueItalicFormat}The once-verdant plains of Asphodel are now engulfed in scintillating flame, having been flooded by the river Phlegethon, whose hideously superheated contents could bring death swiftly even to those resistant to most heat." },
					},
				},
			},
			[505096] =
			{
				PlayOnce = true,
				UseText = "UseExamineMisc",
				RequiredTextLines = { "Inspect_B_Intro_01_01", },
				InteractTextLineSets =
				{
					Inspect_B_Intro_02 =
					{
						-- Or until I crush their bones to dust.
						EndCue = "/VO/ZagreusField_0534",
						EndWait = 0.35,
						{ Cue = "/VO/Storyteller_0160",
							Text = "{#DialogueItalicFormat}Within the suffocating heat of Asphodel reside the vast majority of those who lived upon the earth and died. There they persist until the end of time." },
					},
				},
			},
		},
	},
}

OverwriteTableKeys( RoomData, RoomSetData.Asphodel )