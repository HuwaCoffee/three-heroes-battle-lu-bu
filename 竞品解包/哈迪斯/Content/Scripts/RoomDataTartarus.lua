RoomSetData.Tartarus =
{
	BaseTartarus =
	{
		DebugOnly = true,

		LegalEncounters = TartarusEncountersDefault,
		ChallengeEncounterName = "TimeChallengeTartarus",
		LocationText = "Location_Tartarus",
		DevotionEncounters = {"DevotionTestTartarus"},
		SecretSpawnChance = 0.15,
		SecretMinDepth = 5,
		SecretMinInterval = 4,
		ChallengeSpawnChance = 0.35,
		WellShopSpawnChance = 0.35,
		WellShopRequirements =
		{
			RequiredMinBiomeDepth = 4,
			RequiredMinCompletedRuns = 1,
			RequiredMinRoomsSinceWellShop = 3,
		},
		ChallengeMinDepth = 7,
		ChallengeMinInterval = 4,
		TrapOptions = TrapsBiome1,
		UsePromptOffsetX = 20,
		UsePromptOffsetY = -100,
		StopSecretMusic = true,
		MaxAppearancesThisBiome = 1,
		SoftClamp = 0.75,
		BreakableOptions = { "BreakableIdle1", "BreakableIdle2", "BreakableIdle3" },
		BreakableValueOptions = { MaxHighValueBreakables = 3 },

		SwapSounds =
		{
			["/SFX/Player Sounds/FootstepsHardSurface"] = "/SFX/Player Sounds/FootstepsHardSurface",
			["/SFX/Player Sounds/FootstepsHardSurfaceRun"] = "/SFX/Player Sounds/FootstepsHardSurfaceRun",
		},
	},

	RoomSimple01 =
	{
		InheritFrom = { "BaseTartarus" },

		MaxAppearancesThisBiome = 1,
		AlwaysForce = true,
		RequiredFalseTextLines = { "AthenaFirstPickUp", },
		LegalEncounters = { "EnemyIntroFight01" },
		NumExits = 1,

		ForcedRewardStore = "RunProgress",
		ForcedRewards =
		{
			{
				Name = "Boon",
				LootName = "AthenaUpgrade",
				GameStateRequirements =
				{
					RequiredFalseTextLines = { "AthenaFirstPickUp", },
				}
			},
		},

		ForceCommonLootFirstRun = true,
		ForceLootTableFirstRun = { "AthenaWeaponTrait", "AthenaRushTrait", "AthenaRangedTrait" },
		IntroSequenceDuration = 0.8,
		EntranceDirection = "Right",
		ZoomFraction = 1.0,
		CameraZoomWeights =
		{
			[430025] = 0.85,
			[40012] = 1.0,
			[40020] = 1.0,
		},

		Ambience = "/Leftovers/Object Ambiences/EvilLairAmbienceMatchSiteE",

		MusicSection = 2,

		FlipHorizontalChance = 0.0,

		ThanatosSpawnChance = 0,

		DistanceTriggers =
		{
			-- Intro
			{
				TriggerGroup = "GroundEnemies", WithinDistance = 600, RequiredCompletedRuns = 0,
				TriggerOnceThisRun = true,
				VoiceLines =
				{
					PreLineWait = 0.01,
					-- I'm leaving. Try and stop me.
					{ Cue = "/VO/ZagreusScratch_0005", PlayOnce = true },
				},
			},
		},
	},

	A_PreBoss01 =
	{
		InheritFrom = { "BaseTartarus" },

		LinkedRoom = "A_Boss01",
		ForceAtBiomeDepthMin = 12,
		ForceAtBiomeDepthMax = 12,

		LegalEncounters = { "Shop" },
		ForcedFirstReward = "Shop",
		ForcedRewardStore = "RunProgress",
		IneligibleRewards = { "Devotion", "RoomRewardMoneyDrop", },
		NumExits = 1,

		ZoomFraction = 0.85,

		EntranceDirection = "LeftRight",
		FlipHorizontalChance = 0.0,
		BlockRunProgressUI = true,

		-- MusicActiveStems = { "Bass", "Drums" },
		-- MusicMutedStems = { "Guitar" },

		SpawnRewardOnId = 486416,

		InspectPoints =
		{
			[370027] =
			{
				PlayOnce = true,
				UseText = "UseExamineMisc",
				InteractTextLineSets =
				{
					A_PreBoss_01_FirstInspect =
					{
						-- And I can reckon quite a bit.
						EndCue = "/VO/ZagreusField_0931",
						EndWait = 0.3,
						{ Cue = "/VO/Storyteller_0195",
							Text = "{#DialogueItalicFormat}Beyond the present chamber lies the outermost perimeter of Tartarus, promising terrifying dangers far beyond the Underworld Prince's reckoning." },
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

		MusicMutedStems = { "Drums" },
		ReverbValue = 2.0,
	},

	A_Boss01 =
	{
		InheritFrom = {"BaseTartarus", "RandomizeTrapTypes"},
		TrapOptions = TrapsBiome1,

		RequiresLinked = true,
		LinkedRoom = "A_PostBoss01",
		Milestone = true,
		MilestoneIcon = "BossIcon",
		ResetBinks = true,
		LegalEncounters = { "Boss01", },
		ForcedRewardStore = "MetaProgress",
		EligibleRewards = { "RoomRewardMetaPointDrop" },
		RewardAmount = 30,
		EntranceDirection = "Right",
		BlockRunProgressUI = true,
		BlockTreasureImps = true,
		ZoomFraction = 0.9,
		NumExits = 1,
		SkipLastKillPresentation = true,

		ThanatosSpawnChance = 0,
		FlipHorizontalChance = 0.0,

		EntranceFunctionName = "RoomEntranceBoss",
		IntroSequenceDuration = 2.7,
		BlockCameraReattach = true,

		EnterVoiceLines =
		{
			{
				PreLineWait = 1.35,
				BreakIfPlayed = true,
				RandomRemaining = true,
				SuccessiveChanceToPlay = 0.75,

				-- It's you.
				-- { Cue = "/VO/ZagreusField_0868" },
				-- Well this is awkward.
				{ Cue = "/VO/ZagreusField_0870" },
				-- Oh, no.
				{ Cue = "/VO/ZagreusField_0869", RequiredPlayed = { "/VO/ZagreusField_0870" }, },
				-- Hi, Meg.
				{ Cue = "/VO/ZagreusField_0324", RequiredPlayed = { "/VO/ZagreusField_0870" }, },
				-- Oh hello!
				{ Cue = "/VO/ZagreusField_0441", RequiredPlayed = { "/VO/ZagreusField_0870" }, },
				-- Hey there Meg.
				{ Cue = "/VO/ZagreusField_0326", RequiredPlayed = { "/VO/ZagreusField_0870" }, },
				-- Hello, Meg.
				{ Cue = "/VO/ZagreusField_0437", RequiredPlayed = { "/VO/ZagreusField_0870" }, },
				-- I'm back, Meg.
				{ Cue = "/VO/ZagreusField_0438", RequiredPlayed = { "/VO/ZagreusField_0870" }, },
				-- I'm here, Meg.
				{ Cue = "/VO/ZagreusField_0439", RequiredPlayed = { "/VO/ZagreusField_0870" }, },
				-- We meet again!
				{ Cue = "/VO/ZagreusField_0440", RequiredPlayed = { "/VO/ZagreusField_0870" }, },
				-- Can't get rid of me, Meg.
				{ Cue = "/VO/ZagreusField_0442", RequiredPlayed = { "/VO/ZagreusField_0870" }, },
			},
		},

		UnthreadedEvents =
		{
			{
				FunctionName = "BossIntro",
				Args =
				{
					EnemyType = "Harpy",
					VoiceLines =
					{
						PreLineWait = 0.2,
						BreakIfPlayed = true,
						RandomRemaining = true,
						SuccessiveChanceToPlayAll = 0.66,
						ObjectType = "Harpy",

						-- Hmm.
						{ Cue = "/VO/MegaeraHome_0061" },
						-- Tsch.
						{ Cue = "/VO/MegaeraHome_0053", RequiredPlayed = { "/VO/MegaeraHome_0061" }, },
					},
				},
			},
		},

		RequiredKillsObject = "Harpy",
		RequiredKillsCount = 1,
		RequiredKillVoiceLines =
		{
			BreakIfPlayed = true,
			RandomRemaining = true,
			PreLineWait = 7.2,

			-- Got you that time, Meg.
			{ Cue = "/VO/ZagreusField_0174" },
			-- Be seeing you around, Meg.
			{ Cue = "/VO/ZagreusField_0173", },
			-- Got you.
			{ Cue = "/VO/ZagreusField_0175" },
			-- Yes!
			{ Cue = "/VO/ZagreusField_0327" },
			-- Yes.
			{ Cue = "/VO/ZagreusField_0328" },
			-- I did it!
			{ Cue = "/VO/ZagreusField_0329" },
			-- I did it.
			{ Cue = "/VO/ZagreusField_0330" },
		},

		Ambience = "/Leftovers/Ambience/CreepyHauntedWindLoop",
		MusicSection = 1,
		MusicActiveStems = { "Bass", "Drums" },
		MusicMutedStems = { "Guitar" },
		MusicStartDelay = 0.25,
	},

	A_PostBoss01 =
	{
		InheritFrom = { "BaseTartarus" },
		LegalEncounters = { "Empty" },
		UnthreadedEvents = EncounterEventsNonCombat,

		RequiresLinked = true,
		NextRoomSet = { "Asphodel", },
		IgnoreMusic = true,
		UseBiomeMap = true,
		BlockRunProgressUI = true,
		Ambience = "/Leftovers/Ambience/CreepyHauntedWindLoop",
		EntranceDirection = "Right",
		NoReward = true,
		ZoomFraction = 0.75,
		NumExits = 1,
		FlipHorizontalChance = 0.0,

		SkipLastKillPresentation = true,
		ChallengeSpawnChance = 0.0,
		WellShopSpawnChance = 1.0,
		ForceWellShop = true,
		WellShopRequirements =
		{
			-- None
		},
		SecretSpawnChance = 0.0,

		ThreadedEvents =
		{
			{ FunctionName = "HadesSpeakingPresentation", Args = { VoiceLines = GlobalVoiceLines.HadesPostBossVoiceLines, StartDelay = 2 } },
		},
		EnterVoiceLines =
		{
			{
				PreLineWait = 5.8,
				RandomRemaining = true,
				BreakIfPlayed = true,
				SuccessiveChanceToPlay = 0.75,
				-- OK...
				{ Cue = "/VO/ZagreusField_0258", RequiredPlayed = { "/VO/ZagreusField_0888" }, },
				-- Got to keep going.
				{ Cue = "/VO/ZagreusField_0259", RequiredPlayed = { "/VO/ZagreusField_0888" }, },
				-- Well, Father? I'm tresspassing through your secret hall, and going up.
				{ Cue = "/VO/ZagreusField_0887", RequiredPlayed = { "/VO/ZagreusField_0888" }, },
				-- Don't mind me, Father.
				{ Cue = "/VO/ZagreusField_0888" },
				-- I'll just be a moment, Father.
				{ Cue = "/VO/ZagreusField_0891", RequiredPlayed = { "/VO/ZagreusField_0888" }, },
			},
		},
		ExitVoiceLines =
		{
			{
				PreLineWait = 0.5,
				RandomRemaining = true,
				BreakIfPlayed = true,
				-- Up we go then.
				{ Cue = "/VO/ZagreusField_0260" },
				-- I'll just go on up.
				{ Cue = "/VO/ZagreusField_0889" },
				-- Going up.
				{ Cue = "/VO/ZagreusField_0890" },
			},
		},

		InspectPoints =
		{
			[480766] =
			{
				PlayOnce = true,
				UseText = "UseExamineMisc",
				RequiredMinCompletedRuns = 1,
				InteractTextLineSets =
				{
					A_PostBoss_01_FirstInspect =
					{
						-- Lovely.
						EndCue = "/VO/ZagreusField_0533",
						EndWait = 0.4,
						{ Cue = "/VO/Storyteller_0159",
							Text = "{#DialogueItalicFormat}The path from Tartarus is finally laid bare. Far above, the heat from Phlegethon, the river of flame, is faintly felt already... even as its dangers lie in wait." },
					},
				},
			},
		},
	},

	A_MiniBoss01 =
	{
		InheritFrom = { "BaseTartarus" },

		LegalEncounters = { "MiniBossGrenadier", "MiniBossSelfDestruct" },
		MaxCreationsThisRun = 1,
		ResetBinks = true,
		ForceAtBiomeDepthMin = 5,
		ForceAtBiomeDepthMax = 9,
		NumExits = 1,
		MusicSection = 2,
		MusicActiveStems = { "Guitar", "Bass", "Drums", },
		EndMusicOnCombatOver = 20,
		WellShopSpawnChance = 0.0,

		CameraWalls = false,
		ThanatosSpawnChance = 0,

		Ambience = "/Leftovers/Object Ambiences/EvilLairAmbienceMatchSiteE",

		MaxAppearancesThisBiome = 1,
		EntranceDirection = "Left",
		ForcedRewardStore = "RunProgress",
		EligibleRewards = { "Boon" },
		BlockTreasureImps = true,
		ZoomFraction = 0.95,
		CameraZoomWeights =
		{
			[50064] = 1.0,
			[40001] = 0.8,
		},

		BoonRaritiesOverride = { LegendaryChance = 0.1, EpicChance = 0.25, RareChance = 1.0 },
		SecretSpawnChance = 0.0,
		--HealthGateRequirements = {},
		ThreadedEvents =
		{
			{ FunctionName = "MiniBossRoomPresentation" },
		},

		CombatResolvedVoiceLines =
		{
			RandomRemaining = true,
			BreakIfPlayed = true,
			PreLineWait = 2.0,
			SuccessiveChanceToPlayAll = 0.66,
			ThreadName = "RoomThread",

			-- Anyone else...?
			{ Cue = "/VO/ZagreusField_0653" },
			-- Had enough?
			{ Cue = "/VO/ZagreusField_0654" },
			-- That's what you get.
			{ Cue = "/VO/ZagreusField_0655" },
		},
	},

	-- small combat arena
	A_Combat01 =
	{
		InheritFrom = { "BaseTartarus", "RandomizeTrapTypes" },

		RequiredMaxBiomeDepth = 6,
		EntranceDirection = "Right",
		NumExits = 1,
		ZoomFraction = 0.95,
	},

	-- medium combat arena
	A_Combat02 =
	{
		InheritFrom = { "BaseTartarus", "RandomizeTrapTypes" },

		EntranceDirection = "LeftRight",
		NumExits = 1,
		ZoomFraction = 0.85,
	},

	-- barrel + dart + small arena
	A_Combat04 =
	{
		InheritFrom = { "BaseTartarus" },
		LegalEncounters = TartarusEncountersNoSurvival,

		RequiredMaxBiomeDepth = 6,
		EntranceDirection = "Right",
		NumExits = 1,
		ZoomFraction = 0.95,
	},

	-- guys in the middle
	A_Combat05 =
	{
		InheritFrom = { "BaseTartarus" },

		EntranceDirection = "Right",
		NumExits = 2,
		ZoomFraction = 0.95,

		ExitsUnlockedDistanceTriggers =
		{
			{
				TriggerObjectType = "HeroExit",
				WithinDistance = 600,
				GlobalVoiceLines = "ForkingPathVoiceLines",
			},
		},

		EnterVoiceLines =
		{
			RequiredTrueFlags = { "KioskMode", },

			-- Out of my way.
			{ Cue = "/VO/ZagreusHome_0095", PreLineWait = 2.0 },
		},
	},

	-- smaller room l-shape cover
	A_Combat06 =
	{
		InheritFrom = { "BaseTartarus" },

		RequiredMaxBiomeDepth = 6,
		EntranceDirection = "Left",
		NumExits = 2,
		ZoomFraction = 0.95,
	},

	-- smaller room with gaps
	A_Combat07 =
	{
		InheritFrom = { "BaseTartarus", "RandomizeTrapTypes" },

		RequiredMaxBiomeDepth = 6,
		EntranceDirection = "Right",
		NumExits = 1,
		ZoomFraction = 0.95,
		RushMaxRangeOverride = 525,
	},

	A_Combat08A =
	{
		InheritFrom = { "BaseTartarus", "RandomizeTrapTypes" },
		RequiredMaxBiomeDepth = 6,

		EntranceDirection = "Right",
		NumExits = 1,
		ZoomFraction = 0.95,
	},

	A_Combat08B =
	{

		InheritFrom = { "BaseTartarus", "RandomizeTrapTypes" },
		RequiredMinBiomeDepth = 7,

		EntranceDirection = "Right",
		NumExits = 1,
		ZoomFraction = 0.95,
	},

	-- Long room with enemies spawning near bombs
	A_Combat09 =
	{
		InheritFrom = { "BaseTartarus", "RandomizeTrapTypes" },
		RequiredMaxBiomeDepth = 6,

		StartUnthreadedEvents =
		{
			{ FunctionName = "ActivatePrePlaced", Args = { FractionMin = 0.5, FractionMax = 1.0, Groups = { "Traps" } } },
		},
		EntranceDirection = "Right",
		NumExits = 1,
		ZoomFraction = 0.95,
	},

	-- U Shaped room with combat focused around pillars
	A_Combat10 =
	{
		InheritFrom = { "BaseTartarus", "RandomizeTrapTypes" },

		EntranceDirection = "Left",
		NumExits = 2,
		ZoomFraction = 0.9,

		Ambience = "/Leftovers/Ambience/MatchSiteIPoolAmbience",

		ExitsUnlockedDistanceTriggers =
		{
			{
				TriggerObjectType = "HeroExit",
				WithinDistance = 600,
				GlobalVoiceLines = "ForkingPathVoiceLines",
			},
		},

		EnterVoiceLines =
		{
			RequiredTrueFlags = { "KioskMode", },
			RandomRemaining = true,
			BreakIfPlayed = true,

			-- You know who you're dealing with?
			{ Cue = "/VO/ZagreusField_0099b", PreLineWait = 1.5, },

			-- Get out of my WAY!
			{ Cue = "/VO/ZagreusField_0098a", PreLineWait = 1.5, },

			-- Another day in Tartarus. Or night, I have no idea.
			-- { Cue = "/VO/ZagreusField_0348", PreLineWait = 1.2 },
		},
	},

	-- Maze-like room where units can chase you into a corner
	A_Combat11 =
	{
		InheritFrom = { "BaseTartarus", "RandomizeTrapTypes" },
		RequiredMinBiomeDepth = 7,

		EntranceDirection = "Left",
		LegalEncounters = TartarusEncountersNoSurvival,
		--RushMaxRangeOverride = 200,
		NumExits = 1,
		ZoomFraction = 0.9,
	},

	-- Arena Pit
	A_Combat12 =
	{
		InheritFrom = { "BaseTartarus", "RandomizeTrapTypes" },
		RequiredMaxBiomeDepth = 6,

		EntranceDirection = "LeftRight",
		NumExits = 2,
		ZoomFraction = 0.9,

		ExitsUnlockedDistanceTriggers =
		{
			{
				TriggerObjectType = "HeroExit",
				WithinDistance = 600,
				GlobalVoiceLines = "ForkingPathVoiceLines",
			},
		},
	},

	-- Bridge with attackers on both sides
	A_Combat15 =
	{
		InheritFrom = { "BaseTartarus", "RandomizeTrapTypesAll" },

		EntranceDirection = "Left",
		NumExits = 1,
		ZoomFraction = 0.95,
	},

	-- bridge with rows of low impassability
	A_Combat17 =
	{
		InheritFrom = { "BaseTartarus" },
		RequiredMinBiomeDepth = 7,

		Ambience = "/Leftovers/Ambience/StillWaterAmbience",
		EntranceDirection = "Right",
		LegalEncounters = TartarusEncountersNoSurvival,
		NumExits = 2,
		ZoomFraction = 0.95,

		ExitsUnlockedDistanceTriggers =
		{
			{
				TriggerObjectType = "HeroExit",
				WithinDistance = 600,
				GlobalVoiceLines = "ForkingPathVoiceLines",
			},
		},
	},

	-- west-leaning corridor with dart traps
	A_Combat18 =
	{
		InheritFrom = { "BaseTartarus", "AllPrePlacedTraps" },
		RequiredMinBiomeDepth = 7,

		EntranceDirection = "Right",
		LegalEncounters = TartarusEncountersNoSurvival,
		NumExits = 1,
		ZoomFraction = 0.9,
	},

	-- antechamber w/ pillars & spikewalls
	A_Combat19 =
	{
		InheritFrom = { "BaseTartarus", "AllPrePlacedTraps" },

		EntranceDirection = "Right",
		NumExits = 1,
		ZoomFraction = 0.95,
	},

	-- wide chamber with central pillars and surrounding traps
	A_Combat20 =
	{
		InheritFrom = { "BaseTartarus", "RandomizeTrapTypes" },
		RequiredMinBiomeDepth = 7,

		EntranceDirection = "LeftRight",
		NumExits = 2,
		ZoomFraction = 0.9,

		ExitsUnlockedDistanceTriggers =
		{
			{
				TriggerObjectType = "HeroExit",
				WithinDistance = 600,
				GlobalVoiceLines = "ForkingPathVoiceLines",
			},
		},
	},

	-- apostrophe shape room with pillars and passive spiketraps
	A_Combat21 =
	{
		InheritFrom = { "BaseTartarus", "RandomizeTrapTypesAll" },
		RequiredMaxBiomeDepth = 6,

		EntranceDirection = "LeftRight",
		LegalEncounters = TartarusEncountersNoSurvival,
		NumExits = 1,
		ZoomFraction = 0.95,
	},

	-- adjacent rooms with traps on the periphery
	A_Combat24 =
	{
		InheritFrom = { "BaseTartarus", "RandomizeTrapTypesAll" },
		LegalEncounters = TartarusEncountersNoSurvival,
		RequiredMaxBiomeDepth = 6,

		EntranceDirection = "Left",
		RushMaxRangeOverride = 200,
		NumExits = 1,
		ZoomFraction = 0.95,
	},

	A_Reprieve01 =
	{
		InheritFrom = { "BaseTartarus" },
		IneligibleRewards = { "Devotion", "RoomRewardMetaPointDropHard" },
		RequiredMinCompletedRuns = 0,
		RequiredMinBiomeDepth = 3,
		MaxCreationsThisRun = 1,
		LegalEncounters = { "HealthRestore" },
		EntranceDirection = "LeftRight",
		SecretMusic = "/Music/BlankMusicCue",
		--ZoomFraction = 0.75,
		SpawnRewardOnId = 410000,
		IntroSequenceDuration = 0.02,
		NumExits = 2,

		MusicMutedStems = { "Drums" },
		EnterGlobalVoiceLines = "EnteredReprieveRoomVoiceLines",

		CameraZoomWeights =
		{
			[482574] = 0.750,
			[482572] = 1.100,
			[482573] = 0.750,
		},

		Ambience = "/Leftovers/Ambience/StillWaterAmbience",

		InspectPoints =
		{
			[480765] =
			{
				PlayOnce = true,
				UseText = "UseExamineMisc",
				RequiredMinCompletedRuns = 1,
				InteractTextLineSets =
				{
					A_Reprieve_01_FirstInspect =
					{
						-- And not a moment too soon.
						EndCue = "/VO/ZagreusField_0532",
						EndWait = 0.4,
						{ Cue = "/VO/Storyteller_0158",
							Text = "{#DialogueItalicFormat}A place of calm and respite, whilst perhaps unimaginable in the Underworld, occasionally is to be found, in fact." },
					},
				},
			},
		},
	},

	A_Shop01 =
	{
		InheritFrom = { "BaseTartarus" },
		MaxCreationsThisRun = 1,
		ForceAtBiomeDepthMin = 4,
		ForceAtBiomeDepthMax = 6,
		RequiredMinExits = 2,
		RequiredMaxDepth = 10,
		LegalEncounters = { "Shop" },
		ForcedReward = "Shop",

		SpawnRewardOnId = 486418,

		NumExits = 1,
		ZoomFraction = 0.85,

		EntranceDirection = "Right",

		Ambience = "/Leftovers/Object Ambiences/ShipwreckAmbience",
		SpawnRewardGlobalVoiceLines = "FoundShopVoiceLines",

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
						-- That would be me.
						EndCue = "/VO/ZagreusField_0674",
						EndWait = 0.3,
						{ Cue = "/VO/Storyteller_0116",
							Text = "{#DialogueItalicFormat}The infernal wares of the stygian boatman, Charon, lie sprawled about, available for sale to whomever would be willing to quench the boatman's great thirst for riches." },
					},
				},
			},
		},

		DistanceTriggers =
		{
			{
				TriggerObjectType = "NPC_Charon_01", WithinDistance = 1600,
				VoiceLines =
				{
					-- The gods were pleased with all his bravery.
					-- { Cue = "/VO/Storyteller_0046", PreLineWait = 0.35 },
				},
			},
		},

		-- MusicMutedStems = { "Drums" },
		ReverbValue = 2.0,

		ThreadedEvents =
		{
			{
				FunctionName = "PatrolPath",
				Args =
				{
					GroupName = "GhostShoppers",
					--NewGroupName= "Active3DGhosts",
					--RemoveFromGroup = true,
					--AddToGroup = true,
					MaxPatrols = 40,
					SendPatrolInterval = 0.0,
					SpeedMin = 30,
					SpeedMax = 60,
					Loop = true,
					Path =
					{
						{ Id = 508114, OffsetRadius = 30 },
						{ Id = 508095, OffsetRadius = 50 },
						{ Id = 508096, OffsetRadius = 50 },
						{
							Branch =
							{
								{
									{ Id = 508097, OffsetRadius = 10 },
									{ Id = 508098, OffsetRadius = 10, AngleTowardIdOnStop = 480237, PostArriveWait = 7 },
									{ Id = 508097, OffsetRadius = 10 },
								},
								{
									{ Id = 508099, OffsetRadius = 10 },
									{ Id = 508100, OffsetRadius = 10, AngleTowardIdOnStop = 50074, PostArriveWait = 7 },
									{ Id = 508099, OffsetRadius = 10 },
								},
								{
									{ Id = 508101, OffsetRadius = 10 },
									{ Id = 508102, OffsetRadius = 10, AngleTowardIdOnStop = 480238, PostArriveWait = 7 },
									{ Id = 508101, OffsetRadius = 10 },
								},
								{
									{ Id = 508105, OffsetRadius = 10, AngleTowardIdOnStop = 508106, PostArriveWait = 5, EmoteOnEnd = "StatusIconFear", MinUseInterval = 10 },
								},
							},
						},
					},
				},
			},

			{
				FunctionName = "PatrolPath",
				Args =
				{
					GroupName = "GhostBoaters",
					--NewGroupName= "Active3DGhosts",
					--RemoveFromGroup = true,
					--AddToGroup = true,
					MaxPatrols = 5,
					SendPatrolInterval = 6,
					SpeedMin = 40,
					SpeedMax = 60,
					Loop = true,
					Path =
					{
						{ Id = 508103, OffsetRadius = 50 },
						{ Id = 508104, OffsetRadius = 50, PostArriveWait = 10 },
						{ Id = 508103, OffsetRadius = 50 },
						{ Id = 508096, OffsetRadius = 50 },
						{ Id = 508113, OffsetRadius = 50, PostArriveWait = 10 },
					},
				},
			},
		},
	},

	RoomOpening =
	{
		InheritFrom = { "BaseTartarus" },
		Starting = true,
		LegalEncounters = { "OpeningEmpty", "OpeningGenerated" },
		IntroSequenceDuration = 1.8,
		LinkedRooms = { "RoomSimple01" },
		NextRoomSet = { "Tartarus", },
		ThanatosSpawnChance = 0,
		ForcedRewardStore = "RunProgress",
		IneligibleRewards = { "Devotion", },
		--[[HealthGateRequirements =
		{
			RequiredTextLines = { "ChaosFirstPickup" },
		},]]--
		ChooseRewardRequirements =
		{
			RequiredTextLines = { "AthenaFirstPickUp", },
		},
		ForcedRewards =
		{
			{
				Name = "Boon",
				LootName = "ZeusUpgrade",
				GameStateRequirements =
				{
					RequiredTextLines = { "AthenaFirstPickUp", },
					RequiredFalseTextLines = { "ZeusFirstPickUp", },
				}
			},
			{
				Name = "WeaponUpgrade",
				GameStateRequirements =
				{
					RequiredTextLines = { "ZeusFirstPickUp", },
					RequiredFalseLootPickup = "WeaponUpgrade",
				}
			},
		},

		EntranceDirection = "Right",
		BlockRunProgressUI = true,
		NumExits = 1,
		ZoomFraction = 0.75,
		EntranceFunctionName = "RoomEntranceOpening",
		CameraZoomWeights =
		{
			[410008] = 1.00,
			[410007] = 1.15,
		},
		SpawnRewardOnId = 410006,

		StartUnthreadedEvents =
		{
			{
				FunctionName = "StartDemoPresentation",
				GameStateRequirements =
				{
					RequiredTrueFlags = { "KioskMode", },
					RequiredMaxCompletedRuns = 0,
				},
			},
			{
				FunctionName = "ShowRunIntro",
				GameStateRequirements =
				{
					RequiredTrueConfigOptions = { "ShowUIAnimations", },
					RequiredFalseConfigOptions = { "EditingMode", },
				},
			},
		},

		UnthreadedEvents =
		{
			{
				FunctionName = "SpawnRoomReward",
				Args =
				{
					VoiceLines =
					{
						PreLineWait = 0.65,
						BreakIfPlayed = true,
						RandomRemaining = true,
						SuccessiveChanceToPlay = 0.5,
						CooldownTime = 10,
						CooldownName = "RemembrancePlayed",

						-- Hoh, what's this.
						{ Cue = "/VO/ZagreusField_0536" },
						-- Already.
						{ Cue = "/VO/ZagreusField_0537" },
						-- Oh good.
						{ Cue = "/VO/ZagreusField_0538", CooldownName = "SaidGoodRecently", CooldownTime = 40, },
						-- Should help me on my way.
						{ Cue = "/VO/ZagreusField_0697" },
						-- A gift from the gods.
						{ Cue = "/VO/ZagreusField_0698" },
						-- Somebody's looking out for me.
						{ Cue = "/VO/ZagreusField_0699" },
						-- Something from Olympus.
						{ Cue = "/VO/ZagreusField_0700" },
						-- Something for my journey.
						{ Cue = "/VO/ZagreusField_0701" },
						-- One for the road.
						{ Cue = "/VO/ZagreusField_0702" },
					},
					WaitUntilPickup = true,
				},
				GameStateRequirements =
				{
					RequiredTextLines = { "AthenaFirstPickUp", },
				},
			},
		},

		LeaveUnthreadedEvents =
		{
			{
				FunctionName = "EndDemoPresentation",
				GameStateRequirements =
				{
					RequiredTrueFlags = { "KioskMode", },
					RequiredMinCompletedRuns = 1,
				},
			},
		},

		ThreadedEvents =
		{
			{ FunctionName = "DisplayLocationText", Args = { Text = "Location_Tartarus" } },
			{
				FunctionName = "PatrolPath",
				Args =
				{
					GroupName = "GhostPatrols",
					NewGroupName= "ActiveGhosts",
					RemoveFromGroup = true,
					AddToGroup = true,
					MaxPatrols = 10,
					SendPatrolInterval = 1.0,
					SpeedMin = 30,
					SpeedMax = 80,
					Path =
					{
						{ Id = 410943, OffsetRadius = 10, },
						{
						Branch =
						{
							{
								{ Id = 410940, OffsetRadius = 10 },
							},
							{
								{ Id = 410957, OffsetRadius = 10, AngleTowardIdOnStop = 410959, PostArriveWait = 5 },
							},
							{
								{ Id = 410956, OffsetRadius = 10, AngleTowardIdOnStop = 410960, PostArriveWait = 5 },
							},
							{
								{ Id = 410958, OffsetRadius = 10 },
								{ Id = 410951, OffsetRadius = 10 },
								{
									Branch =
									{
										{
											{ Id = 410955, OffsetRadius = 10, PostArriveWait = 15, MinUseInterval = 15 },
											{ Id = 410951, OffsetRadius = 10 },
										},

										{
											{ Id = 410954, OffsetRadius = 10, PostArriveWait = 13, MinUseInterval = 13  },
											{ Id = 410951, OffsetRadius = 10 },
										},

									},
								},
								{ Id = 410944, OffsetRadius = 10 },
								{
									Branch =
									{
										{
											{ Id = 410945, OffsetRadius = 10, PostArriveWait = 15, MinUseInterval = 15 },
											{ Id = 410944, OffsetRadius = 10 },
											{ Id = 410951, OffsetRadius = 10 },
											{ Id = 410958, OffsetRadius = 10 },
										},

										{
											{ Id = 410961, OffsetRadius = 10, PostArriveWait = 13, MinUseInterval = 13 },
											{ Id = 410944, OffsetRadius = 10  },
											{ Id = 410951, OffsetRadius = 10 },
											{ Id = 410958, OffsetRadius = 10 },
										},

									},
								},
							},
							{
								{ Id = 410941, OffsetRadius = 10 },
								{
									Branch =
									{
										{
											{ Id = 410942, OffsetRadius = 10, PostArriveWait = 15, MinUseInterval = 15 },
											{ Id = 410941, OffsetRadius = 10 },
										},

										{
											{ Id = 410953, OffsetRadius = 10, PostArriveWait = 13, MinUseInterval = 13 },
											{ Id = 410941, OffsetRadius = 10  },
										},

										{
											{ Id = 410946, OffsetRadius = 10 },
											{ Id = 410947, OffsetRadius = 10, PostArriveWait = 13, MinUseInterval = 13 },
											{ Id = 410946, OffsetRadius = 10 },
											{ Id = 410941, OffsetRadius = 10 },
										},

									},
								},
							},
						},
						},
					},
				},
			},
		},

		--
		-- RequiredKillsObject = "Breakable",
		-- RequiredKillsCount = 6,
		-- RequiredKillsWeapons = { "MeleeWeapon", "RangedWeapon", "MeleeWeaponPostFireCharge", "RangedWeaponPostFireCharge", "RushWeapon" },

		-- Room Audio Below This Line
		Music = "/Music/MusicExploration4_MC",
		MusicSection = 1,
		MusicActiveStems = { "Keys", "Drums" },
		MusicStartDelay = 2.75,
		MusicRequirements =
		{
			RequiredMaxCompletedRuns = 0,
		},
		Ambience = "/Leftovers/Ambience/MatchSiteIPoolAmbience",
		EnterVoiceLines =
		{
			-- Good-bye, Father.
			{ Cue = "/VO/ZagreusField_0011", RequiredCompletedRuns = 0, PreLineWait = 3.0 },
			-- To hell with this place.
			{ Cue = "/VO/ZagreusScratch_0004", RequiredCompletedRuns = 0, PreLineWait = 6.0, BreakIfPlayed = true },
			-- Shut up, old man.
			-- { Cue = "/VO/ZagreusScratch_0002b", RequiredCompletedRuns = 0, BreakIfPlayed = true, RequiredFalseFlags = { "KioskMode" }, },
			{
				BreakIfPlayed = true,
				RandomRemaining = true,
				RequiredMinCompletedRuns = 1,
				SkipAnim = true,
				CooldownTime = 10,
				CooldownName = "RemembrancePlayed",

				-- Wasn't planning on it.
				{ Cue = "/VO/ZagreusField_0002a", PreLineWait = 0.15, RequiredLastLinePlayed = { "/VO/Hades_0061" }, },
				-- No. Not on your life.
				{ Cue = "/VO/ZagreusField_0003", PreLineWait = 0.15, RequiredLastLinePlayed = { "/VO/Hades_0062" }, },
				-- You failed. I won't.
				{ Cue = "/VO/ZagreusField_0004", PreLineWait = 0.15, RequiredLastLinePlayed = { "/VO/Hades_0063" }, },
				-- I'm not staying. Not even for him.
				{ Cue = "/VO/ZagreusField_0005", PreLineWait = 0.15, RequiredLastLinePlayed = { "/VO/Hades_0064" }, },
				-- I'll show you.
				{ Cue = "/VO/ZagreusField_0006", PreLineWait = 0.15, RequiredLastLinePlayed = { "/VO/Hades_0065" }, },
				-- I'll have to be more careful.
				{ Cue = "/VO/ZagreusField_0007", PreLineWait = 0.15, RequiredLastLinePlayed = { "/VO/Hades_0066" }, },
				-- What's life without a little pain.
				{ Cue = "/VO/ZagreusField_0008b", PreLineWait = 0.15, RequiredLastLinePlayed = { "/VO/Hades_0067" }, },
				-- Get out of my head.
				{ Cue = "/VO/ZagreusField_0009", PreLineWait = 0.15, RequiredLastLinePlayed = { "/VO/Hades_0068" }, },
				-- Fear is for the weak.
				{ Cue = "/VO/ZagreusField_0010", PreLineWait = 0.15, RequiredLastLinePlayed = { "/VO/Hades_0069" }, },
				-- Good-bye, Father.
				{ Cue = "/VO/ZagreusField_0011", PreLineWait = 0.15, RequiredLastLinePlayed = { "/VO/Hades_0070" }, },
				-- I'm well past wondering.
				{ Cue = "/VO/ZagreusField_0560", PreLineWait = 0.15, RequiredLastLinePlayed = { "/VO/Hades_0196" }, },
				-- At last I know the gods more than by name.
				{ Cue = "/VO/ZagreusField_0561", PreLineWait = 0.15, RequiredLastLinePlayed = { "/VO/Hades_0197" }, },
				-- Blood and darkness, well indeed.
				{ Cue = "/VO/ZagreusField_0562", PreLineWait = 0.15, RequiredLastLinePlayed = { "/VO/Hades_0198" }, },
				-- This one's for you, Achilles.
				{ Cue = "/VO/ZagreusField_0563", PreLineWait = 0.15, RequiredLastLinePlayed = { "/VO/Hades_0199" }, },
				-- That's what you think.
				{ Cue = "/VO/ZagreusField_0564", PreLineWait = 0.15, RequiredLastLinePlayed = { "/VO/Hades_0200" }, },
				-- At least Zeus is helping me.
				{ Cue = "/VO/ZagreusField_0565", PreLineWait = 0.15, RequiredLastLinePlayed = { "/VO/Hades_0201" }, },
				-- I'll find my place all right.
				{ Cue = "/VO/ZagreusField_0566", PreLineWait = 0.15, RequiredLastLinePlayed = { "/VO/Hades_0202" }, },
				-- My place is with my mother.
				{ Cue = "/VO/ZagreusField_0567", PreLineWait = 0.15, RequiredLastLinePlayed = { "/VO/Hades_0203" }, },
				-- We've put each other through a lot, haven't we, Meg.
				{ Cue = "/VO/ZagreusField_0568", PreLineWait = 0.15, RequiredLastLinePlayed = { "/VO/Hades_0204" }, },
				-- I'll show you neat and orderly.
				{ Cue = "/VO/ZagreusField_0569", PreLineWait = 0.15, RequiredLastLinePlayed = { "/VO/Hades_0205" }, },
				-- There is.
				{ Cue = "/VO/ZagreusField_0570", PreLineWait = 0.15, RequiredLastLinePlayed = { "/VO/Hades_0206" }, },
			},
			{
				RandomRemaining = true,
				PreLineWait = 2.65,
				SuccessiveChanceToPlay = 0.2,
				RequiredFalseFlags = { "KioskMode" },

				-- Wait for me, Mother. I'll be there soon.
				{ Cue = "/VO/ZagreusScratch_0003", RequiredMinCompletedRuns = 6, RequiredTextLines = { "Flashback_Mother_01", } },
				-- To hell with this place.
				{ Cue = "/VO/ZagreusScratch_0004", RequiredMinCompletedRuns = 20, },
				-- I'm getting out of here.
				{ Cue = "/VO/ZagreusField_0013", RequiredMinCompletedRuns = 5, },
			},
		},

		InspectPoints =
		{
			[390001] =
			{
				PlayOnce = true,
				UseText = "UseExamineMisc",
				RequiredMinCompletedRuns = 1,
				RequiredFalseFlags = { "KioskMode", },
				InteractTextLineSets =
				{
					OpeningFirstInspect =
					{
						-- Good thing I'm not dead.
						EndCue = "/VO/ZagreusField_0530",
						EndWait = 0.35,
						{ Cue = "/VO/Storyteller_0118",
							Text = "{#DialogueItalicFormat}Composed of such innumerable ever-shifting interlocking chambers, the Underworld of Lord Hades all but guarantees the dead shall there remain until the end of time." },
					},
				},
			},
			--[[[410182] =
			{
				PlayOnce = true,
				UseText = "UseExamineMisc",
				RequiredTextLines = { "CharonFirstMeeting", "OpeningProcGenHint" },
				InteractTextLineSets =
				{
					OpeningBoatInspect =
					{
						-- Too bad it can't just bring me to the surface.
						EndCue = "/VO/ZagreusField_0531",
						EndWait = 0.35,
						{ Cue = "/VO/Storyteller_0155",
							Text = "{#DialogueItalicFormat}An unassuming ferryboat floats gently on the waters of the Styx. It has brought countless dead to their eternal resting place." },
					},
				},
			},]]--
			[410183] =
			{
				PlayOnce = true,
				UseText = "UseExamineMisc",
				RequiredTextLines = { "CharonFirstMeeting", "OpeningFirstInspect" },
				InteractTextLineSets =
				{
					OpeningProcGenHint =
					{
						-- Built to ensure no one gets out. We'll see about that.
						EndCue = "/VO/ZagreusField_0529",
						EndWait = 0.35,
						{ Cue = "/VO/Storyteller_0154",
							Text = "{#DialogueItalicFormat}Each time the Prince delves back into the Underworld, its ever-shifting chambers realign to frustrate his attempts to maybe map it out." },
					},
				},
			},
		},
	},

	-- NPC room layout 1
	A_Story01 =
	{
		InheritFrom = { "BaseTartarus" },
		ForcedReward = "Story",
		RequiredMinCompletedRuns = 1,
		MaxCreationsThisRun = 1,
		RequiredMinBiomeDepth = 4,

		SecretMusic = "/Music/MusicExploration1_MC",
		ZoomFraction = 0.85,

		FlipHorizontalChance = 0.0,
		LegalEncounters = { "Story_Sisyphus_01" },
		EntranceDirection = "LeftRight",
		NumExits = 1,

		InspectPoints =
		{
			[506297] =
			{
				PlayOnce = true,
				UseText = "UseExamineMisc",
				RequiredTextLines = { "SisyphusFirstMeeting" },
				InteractTextLineSets =
				{
					Inspect_A_Story_01_01 =
					{
						-- Lots of wretchedness to go around, I guess.
						EndCue = "/VO/ZagreusField_0935",
						EndWait = 0.3,
						{ Cue = "/VO/Storyteller_0199",
							Text = "{#DialogueItalicFormat}Within the depths of Tartarus reside the most wretched of all the shades who linger for eternity within the Underworld, whose Lord and Master is especially unkind to those attempting to cheat death." },
					},
				},
			},
		},

		ThreadedEvents =
		{
			{
				FunctionName = "PatrolPath",
				Args =
				{
					GroupName = "GhostPatrols",
					NewGroupName= "ActiveGhosts",
					RemoveFromGroup = true,
					AddToGroup = true,
					MaxPatrols = 10,
					SendPatrolInterval = 1.5,
					SpeedMin = 20,
					SpeedMax = 70,
					Path =
					{
						--{ Id = 486417, OffsetRadius = 280 },
						{
							Branch =
							{
								{
									{ Id = 486418, OffsetRadius = 10, PostArriveWait = 5, EmoteOnEnd = "StatusIconFear", MinUseInterval = 10 },
								},
								{
									{ Id = 486427, OffsetRadius = 50 },
									{
										Branch =
										{
											{
												{ Id = 486419, OffsetRadius = 10, AngleTowardIdOnStop = 370001, MinUseInterval = 7.1, PostArriveWait = 7.0, EmoteOnEnd = "StatusIconOhBoy" },
											},
											{
												{ Id = 486420, OffsetRadius = 10, AngleTowardIdOnStop = 370001, MinUseInterval = 7.1, PostArriveWait = 7.0, EmoteOnEnd = "StatusIconOhBoy" },
											},
											{
												{ Id = 486421, OffsetRadius = 10, AngleTowardIdOnStop = 486068, MinUseInterval = 7.1, PostArriveWait = 7.0, EmoteOnEnd = "StatusIconSmile" },
											},
											{
												{ Id = 486422, OffsetRadius = 10, AngleTowardIdOnStop = 486068, MinUseInterval = 7.1, PostArriveWait = 7.0, EmoteOnEnd = "StatusIconSmile" },
											},
										},
									},
								},
								{
									{ Id = 486423, OffsetRadius = 20, MinUseInterval = 10, },
									{ Id = 486424, OffsetRadius = 20, PostArriveWait = 10 },
								},
								{
									{ Id = 486429, OffsetRadius = 10, MinUseInterval = 3.1, },
									{ Id = 486430, OffsetRadius = 10, MinUseInterval = 10.1, PostArriveWait = 10.0, EmoteOnEnd = "StatusIconOhBoy" },
								},
							},
						},
					},
				},
			},
		},
	},
}

OverwriteTableKeys( RoomData, RoomSetData.Tartarus )