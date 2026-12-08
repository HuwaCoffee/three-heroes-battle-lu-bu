MinimumDifficulty = 10

WaveDifficultyPatterns =
{
	{ 1 },
	{ 0.5, 0.5 },
	{ 0.15, 0.30, 0.55 },
	{ 0.1, 0.25, 0.25, 0.4 },
	{ 0.1, 0.15, 0.15, 0.25, 0.35 },
}

ThanatosSpawnRequirements =
{
	RequiredMinCompletedRuns = 5,
	RequiredMinDepth = 6,
	MaxThanatosSpawnsThisRun = 1,
}

BaseWaveOverrideValues =
{
	RequireNearPlayerDistance = 750,
	SpawnAggroed = true,
	IgnoreSpawnPreferences = true,
}

IntroWaveOverrideValues =
{
	ActiveEnemyCapBase = 2.3,
	ActiveEnemyCapMax = 10,
	ActiveEnemyCapDepthRamp = 0.35,
	SpawnIntervalMin = 0.175,
	SpawnIntervalMax = 0.225,
	RequireNearPlayerDistance = 750,
	SpawnAggroed = true,
	IgnoreSpawnPreferences = true,
}

EncounterData =
{
	NonCombat =
	{
		EncounterType = "NonCombat",
	},

	Empty =
	{
		InheritFrom = { "NonCombat" },
	},

	Generated =
	{
		EncounterType = "Default",
		Generated = true,
		PreSpawnEnemies = true,
		PreSpawnMinPlayerDistance = 750,
		GroupReinforcements = false,
		UnthreadedEvents = EncounterEventsGenerated,

		SpawnIntervalMin = 0.175,
		SpawnIntervalMax = 0.225,
		ActiveEnemyCapBase = 2.3,
		ActiveEnemyCapMax = 10,
		ActiveEnemyCapDepthRamp = 0.35,
		MinTypes = 1,
		MaxTypes = 2,
		MinWaves = 1,
		MaxWaves = 3,
		MaxTypesCap = 4,
		TypeCountDepthRamp = 0.20,
		BaseDifficulty = 30,
		DepthDifficultyRamp = 10,
		MetaPointStoreRamp = 0.5,
		MoneyDropCapMin = 10,
		MoneyDropCapMax = 10,
		MoneyDropCapDepthRamp = 0.5,
		--ManualDifficulty = EncounterDifficultyCurve1,
		EnemySet = EnemiesBiome1,
		WaveStartPresentationFunction = "StartWavePresentation",

		Spawns = {},
		SpawnWaves = {},
		WaveTemplate =
		{
			Spawns =
			{

			},
			OverrideValues = BaseWaveOverrideValues,
			StartDelay = 1.0
		},

		ReinforcementsDataOverride =
		{
			RequireNearPlayerDistance = 750,
			SpawnAggroed = true,
		},

		HardEncounterOverrideValues =
		{
			DepthDifficultyRamp = 12,
			EnemySet = EnemiesBiome1Hard
		},
	},

	Challenge =
	{
		LootDrops =
		{
			GiftDrop =
			{
				DropChance = 0.1,
				DropCount = 1,
			},

			LockKeyDrop =
			{
				DropChance = 0.1,
				DropCount = 1,
			},

			MinorMetaPointDrop =
			{
				DropChance = 1.0,
				MinDrop = 4,
				MaxDrop = 6,
			},
		},
		StartingValue = 100,
		MinValue = 10,
		ValueDepthRamp = 0.0,
		ValueDecayAmount = 1,
		LootDecayInterval = 0.7,
		DecayStartDelay = 5.0,

		SpawnRadius = 1000,
		SpawnAggroed = true,
		DifficultyModifier = 1,
		RequireCompletedIntro = true,
		IgnoreSpawnPreferences = true,
		PreSpawnEnemies = false,
		PreSpawnMinPlayerDistance = 0,

		Blacklist = { LightSpawner = true, LightSpawnerElite = true, SelfDestructSpawner = true },
	},

	GeneratedTartarus =
	{
		InheritFrom = { "Generated" },
		EnemySet = EnemiesBiome1,
	},

	GeneratedAsphodel =
	{
		InheritFrom = { "Generated" },
		EnemySet = EnemiesBiome2,
		SpawnHazards = true,
		PreSpawnMinPlayerDistance = 1150,
		RequireNearPlayerDistance = 1500,
		BaseDifficulty = 170,
		ActiveEnemyCapBase = 4.0,
		ActiveEnemyCapMax = 10,
		ActiveEnemyCapDepthRamp = 1.0,
		TypeCountDepthRamp = 0.35,
		MinTypes = 2,
		MaxTypes = 2,
		MaxTypesCap = 5,
		MinWaves = 2,
		MaxWaves = 4,
		DepthDifficultyRamp = 25,
		MoneyDropCapMin = 15,
		MoneyDropCapMax = 25,
		MoneyDropCapDepthRamp = 0,

		StartRoomUnthreadedEvents =
		{
			{ FunctionName = "DisableRoomTraps" },
		},

		ManualWaveTemplates =
		{
			-- Wave 1
			[1] = {
				Spawns =
				{

				},
				OverrideValues = BaseWaveOverrideValues,
				StartDelay = 1.0,
				PauseHazards = true,
			},

			-- 1 Wave left (second to last wave)
			[-1] =
			{
				Spawns =
				{

				},
				OverrideValues = BaseWaveOverrideValues,
				StartDelay = 1.0,
				EnableRoomTraps = true,
			},

			-- 0 Waves left (last wave)
			[0] =
			{
				Spawns =
				{

				},
				OverrideValues = BaseWaveOverrideValues,
				StartDelay = 1.0,
				UnpauseHazards = true,
			},
		},

		HardEncounterOverrideValues =
		{
			DepthDifficultyRamp = 30,
			EnemySet = EnemiesBiome2Hard
		},
	},

	GeneratedElysium =
	{
		InheritFrom = { "Generated" },
		UnthreadedEvents = EncounterEventsChampions,
		EnemySet = EnemiesBiome3,
		EnemySetChampions = EnemiesBiome3Champions,
		ChampionSpawnGroupName = "SpawnPointsChampions",
		--WaveDifficultyOverride = 150,
	},

	TimeChallengeTartarus =
	{
		InheritFrom = { "Challenge", "GeneratedTartarus" },
		EncounterType = "TimeChallenge",
		GroupReinforcements = false,
		PreSpawnEnemies = false,

		SpawnIntervalMin = 0.175,
		SpawnIntervalMax = 0.225,
		ThanatosSpawnChance = 0,

		DifficultyModifier = 0,
		DepthDifficultyRamp = 0,
		ManualDifficulty = { 110, 110, 110, 110, 110, 110, 110, 110, 110, 110, 110, 110, 110, 110, 110, 110 },

		MinTypes = 2,
		MaxTypes = 3,
		MaxTypesCap = 3,
		TypeCountDepthRamp = 0,
		MaxWaves = 1,

		ActiveEnemyCapBase = 8,
		ActiveEnemyCapMin = 8,
		ActiveEnemyCapMax = 8,

		UnthreadedEvents = EncounterEventsTimeChallenge,

		TimedSpawnsVictoryText = "TimedChallenge_Victory",
		TimedSpawnsFailureText = "TimedChallenge_Failure"
	},

	TimeChallengeAsphodel =
	{
		InheritFrom = { "TimeChallengeTartarus" },
		EnemySet = EnemiesBiome2,
		StartingValue = 120,
		ManualDifficulty = { 300, 300, 300, 300, 300, 300, 300, 300, 300, 300, 300, 300, 300, 300, 300, 300 },
	},

	BaseDevotion =
	{
		DifficultyModifier = 0,
		DepthDifficultyRamp = 0,
		ManualDifficulty = { 150, 150, 150, 150, 150, 150, 150, 150, 150, 150, 150, 150, 150, 150, 150, 150 },
		RequireCompletedIntro = true,
		PreSpawnEnemies = false,
		SpawnAggroed = true,
		RequireNearPlayerDistance = 750,
		IgnoreSpawnPreferences = true,
		SpawnIntervalMin = 1.0,
		SpawnIntervalMax = 2.0,
		ActiveEnemyCapBase = 9,
		ActiveEnemyCapMax = 9,
		ActiveEnemyCapDepthRamp = 0,
		TypeCountDepthRamp = 0,
		MinTypes = 3,
		MaxTypes = 4,
		MaxTypesCap = 4,
		MinWaves = 1,
		MaxWaves = 1,
		MoneyDropCapMin = 30,
		MoneyDropCapMax = 30,
		MoneyDropCapDepthRamp = 0,

		WaveTemplate =
		{
			Spawns =
			{

			},
			StartDelay = 1.0
		},
		PreUnthreadedEvents =
		{
			{ FunctionName = "StartDevotionTest" },
		},
		DistanceTriggers =
		{
			{
				TriggerObjectType = "LootPoint", WithinDistance = 700, GlobalVoiceLines = "DevotionChoicePresentedVoiceLines", FunctionName = "DevotionTestPresentation",
			},
			{
				TriggerGroup = "GroundEnemies", WithinDistance = 1000,
				VoiceLines =
				{
					RandomRemaining = true,
					BreakIfPlayed = true,
					SuccessiveChanceToPlayAll = 0.33,

					-- I angered her I guess.
					{ Cue = "/VO/ZagreusField_0169", RequiredRejectedGodGender = "Female" },
					-- I angered him I guess.
					{ Cue = "/VO/ZagreusField_0170", RequiredRejectedGodGender = "Male" },
					-- Looks like I angered her.
					{ Cue = "/VO/ZagreusField_0171", RequiredRejectedGodGender = "Female" },
					-- Looks like I angered him.
					{ Cue = "/VO/ZagreusField_0172", RequiredRejectedGodGender = "Male" },
					-- He's angry now.
					{ Cue = "/VO/ZagreusField_0411", RequiredRejectedGodGender = "Male" },
					-- She's angry now.
					{ Cue = "/VO/ZagreusField_0412", RequiredRejectedGodGender = "Female" },
					-- Now he's angry.
					{ Cue = "/VO/ZagreusField_0413", RequiredRejectedGodGender = "Male" },
					-- Now she's angry.
					{ Cue = "/VO/ZagreusField_0414", RequiredRejectedGodGender = "Female" },
					-- Guess he's upset.
					{ Cue = "/VO/ZagreusField_0415", RequiredRejectedGodGender = "Male" },
					-- Guess she's upset.
					{ Cue = "/VO/ZagreusField_0416", RequiredRejectedGodGender = "Female" },
				},
			},
		},
	},

	DevotionTestTartarus =
	{
		InheritFrom = { "BaseDevotion", "GeneratedTartarus" },
		EnemySet = EnemiesBiome1Devotion,
	},

	DevotionTestAsphodel =
	{
		InheritFrom = { "BaseDevotion", "GeneratedAsphodel" },
		EnemySet = EnemiesBiome2Devotion,
		ManualDifficulty = { 350, 350, 350, 350, 350, 350, 350, 350, 350, 350, 350, 350, 350, 350, 350, 350 },
		MinTypes = 4,
		MaxTypes = 5,
		MaxTypesCap = 5,
		MinWaves = 2,
		MaxWaves = 2,
	},

	DevotionTestElysium =
	{
		InheritFrom = { "BaseDevotion", "GeneratedElysium" },
		MinimumDifficulty = 85,
	},

	BaseSurvival =
	{
		EncounterType = "SurvivalChallenge",

		MinRoomsBetweenType = 11,
		ActiveEnemyCapBase = 12,
		ThanatosSpawnChance = 0,
		SkipCombatBeginsVoiceLines = true,
		RequireCompletedIntro = true,
		SkipLastKillPresentation = true,
		SpawnAggroed = true,
		RequireNearPlayerDistance = 750,
		MoneyDropCapMin = 30,
		MoneyDropCapMax = 30,
		MoneyDropCapDepthRamp = 0,

		RequiredKills = {},
		UnthreadedEvents = EncounterEventsSurvival,

		Spawns = {},
		Blacklist = { ThiefMineLayer = true, ThiefMineLayerElite = true, ThiefPoisonLayer = true },
		DestroyEnemyInterval = 0.05,

		StartGlobalVoiceLines = "SurvivalStartVoiceLines",
		TimeExpiringGlobalVoiceLines = "SurvivalExpiringVoiceLines",
		EncounterResolvedGlobalVoiceLines = "SurvivalResolvedVoiceLines",
	},

	SurvivalTartarus =
	{
		InheritFrom = { "BaseSurvival", "GeneratedTartarus" },
		RequiredMinBiomeDepth = 6,
		ActiveEnemyCapBase = 10,

		SpawnIntervalMin = 0.8,
		SpawnIntervalMax = 2.0,
		MinWaves = 2,
		MaxWaves = 3,
		MinTypes = 2,
		MaxTypes = 2,
		TypeCountDepthRamp = 0.0,

		TimeLimit = 45,
		AddAtTimeInterval = 12,
		InfiniteSpawns = true,

		SpawnWaves =
		{
		},

		ManualWaveTemplates =
		{
			{
				AddAtTime = 45,
				Spawns = {},
				RequireCompletedIntro = true,
			}
		},

		WaveTemplate =
		{
			AddAtTime = 45,
			MinTypes = 1,
			MaxTypes = 1,
			Spawns = {},
			RequireCompletedIntro = true,
		},
	},

	SurvivalAsphodel =
	{
		InheritFrom = { "BaseSurvival", "GeneratedAsphodel" },
		EnemySet = EnemiesBiome2,

		RequiredMinBiomeDepth = 2,
		ActiveEnemyCapBase = 11,

		SpawnIntervalMin = 0.7,
		SpawnIntervalMax = 2.0,
		MinWaves = 2,
		MaxWaves = 3,
		MinTypes = 3,
		MaxTypes = 3,
		TypeCountDepthRamp = 0.0,

		TimeLimit = 55,
		AddAtTimeInterval = 15,
		InfiniteSpawns = true,

		SpawnWaves =
		{
		},

		ManualWaveTemplates =
		{
			{
				AddAtTime = 55,
				Spawns = {},
				RequireCompletedIntro = true,
			}
		},

		WaveTemplate =
		{
			AddAtTime = 55,
			MinTypes = 2,
			MaxTypes = 2,
			Spawns = {},
			RequireCompletedIntro = true,
		},
	},

	-- Intro Encounters
	BaseIntroEncounter =
	{
		RequiredFalseFlags = {"KioskMode"},

		SpawnIntervalMin = 0.0,
		SpawnIntervalMax = 0.0,

		Generated = true,
		PreSpawnEnemies = true,
		PreSpawnMinPlayerDistance = 750,
		UnthreadedEvents = EncounterEventsGenerated,
		MinWaves = 2,
		MaxWaves = 2,
		MinTypes = 2,
		MaxTypes = 2,
		MaxTypesCap = 2,

		EnemyCountDepthRamp = 0.0,
		ActiveEnemyCapBase = 2,
		ActiveEnemyCapDepthRamp = 0.0,
	},

	ThiefMineLayerIntro =
	{
		InheritFrom = { "BaseIntroEncounter", "GeneratedTartarus" },

		DistanceTriggers =
		{
			{
				Name = "ThiefMineLayerSightedVoiceLines",
				TriggerGroup = "GroundEnemies", WithinDistance = 700,
				VoiceLines = EnemyData.BaseThief.EnemySightedVoiceLines
			}
		},

		SpawnWaves =
		{
			{
				Spawns =
				{
					{
						Name = "ThiefMineLayer",
						CountMin = 2,
						CountMax = 2,
					},
				},
				StartDelay = 0
			},
		},

		WaveTemplate =
		{
			Spawns =
			{
				{
					Name = "ThiefMineLayer",
					Generated = true
				}
			},
			StartDelay = 1,
			OverrideValues = IntroWaveOverrideValues,
			RequireCompletedIntro = true,
		},
	},

	HeavyRangedIntro =
	{
		InheritFrom = { "BaseIntroEncounter", "GeneratedTartarus" },

		DistanceTriggers =
		{
			{
				Name = "HeavyRangedSightedVoiceLines",
				TriggerGroup = "FlyingEnemies", WithinDistance = 700,
				VoiceLines = EnemyData.BaseCrystal.EnemySightedVoiceLines
			}
		},

		SpawnWaves =
		{
			{
				Spawns =
				{
					{
						Name = "HeavyRanged",
						CountMin = 2,
						CountMax = 2,
					},
				},
				StartDelay = 0
			},
		},

		WaveTemplate =
		{
			Spawns =
			{
				{
					Name = "HeavyRanged",
					Generated = true
				}
			},
			StartDelay = 1,
			OverrideValues = IntroWaveOverrideValues,
			RequireCompletedIntro = true,
		},
	},

	PunchingBagIntro =
	{
		InheritFrom = { "BaseIntroEncounter", "GeneratedTartarus" },

		DistanceTriggers =
		{
			{
				Name = "PunchingBagSightedVoiceLines",
				TriggerGroup = "GroundEnemies", WithinDistance = 700,
				VoiceLines = EnemyData.BaseGlutton.EnemySightedVoiceLines
			},
		},

		SpawnWaves =
		{
			{
				Spawns =
				{
					{
						Name = "PunchingBagUnit",
						CountMin = 3,
						CountMax = 3,
					},
				},
				StartDelay = 0
			},
		},

		WaveTemplate =
		{
			Spawns =
			{
				{
					Name = "PunchingBagUnit",
					Generated = true
				}
			},
			StartDelay = 1,
			OverrideValues = IntroWaveOverrideValues,
			RequireCompletedIntro = true,
		},
	},

	LightSpawnerIntro =
	{
		InheritFrom = { "BaseIntroEncounter", "GeneratedTartarus" },

		DistanceTriggers =
		{
			{
				Name = "LightSpawnerSightedVoiceLines",
				TriggerGroup = "GroundEnemies", WithinDistance = 700,
				VoiceLines = EnemyData.BaseSpawner.EnemySightedVoiceLines
			}
		},

		SpawnWaves =
		{
			{
				Spawns =
				{
					{
						Name = "LightSpawner",
						CountMin = 2,
						CountMax = 2,
					},
				},
				StartDelay = 0
			},
		},

		WaveTemplate =
		{
			Spawns =
			{
				{
					Name = "LightSpawner",
					Generated = true
				}
			},
			StartDelay = 1,
			OverrideValues = IntroWaveOverrideValues,
			RequireCompletedIntro = true,
		},
	},

	SpreadShotIntro =
	{
		InheritFrom = { "BaseIntroEncounter", "GeneratedAsphodel" },
		MaxWaves = 4,

		SpawnWaves =
		{
			{
				Spawns =
				{
					{
						Name = "SpreadShotUnit",
						CountMin = 2,
						CountMax = 2,
					},
				},
				StartDelay = 0
			},
		},

		WaveTemplate =
		{
			Spawns =
			{
				{
					Name = "SpreadShotUnit",
					Generated = true
				}
			},
			StartDelay = 1,
			OverrideValues = IntroWaveOverrideValues,
			RequireCompletedIntro = true,
		},
	},

	ShieldRangedIntro =
	{
		InheritFrom = { "BaseIntroEncounter", "GeneratedAsphodel" },
		MaxWaves = 4,
		ActiveEnemyCapBase = 5,

		SpawnWaves =
		{
			{
				Spawns =
				{
					{
						Name = "ShieldRanged",
						CountMin = 1,
						CountMax = 1,
					},
					{
						Name = "BloodlessNakedElite",
						CountMin = 4,
						CountMax = 4,
					},
				},
				StartDelay = 0
			},
		},

		WaveTemplate =
		{
			Spawns =
			{
				{
					Name = "ShieldRanged",
					Generated = true
				}
			},
			StartDelay = 1,
			OverrideValues = IntroWaveOverrideValues,
			RequireCompletedIntro = true,
		},
	},

	BloodlessGrenadierIntro =
	{
		InheritFrom = { "BaseIntroEncounter", "GeneratedAsphodel" },
		MaxWaves = 4,

		Spawns = {},
		SpawnWaves =
		{
			{
				Spawns =
				{
					{
						Name = "BloodlessGrenadier",
						CountMin = 2,
						CountMax = 2,
					},
				},
				StartDelay = 0
			},
		},

		WaveTemplate =
		{
			Spawns =
			{
				{
					Name = "BloodlessGrenadier",
					Generated = true
				}
			},
			StartDelay = 1,
			OverrideValues = IntroWaveOverrideValues,
			RequireCompletedIntro = true,
		},
	},

	--[[
	SupportShieldsIntro =
	{
		InheritFrom = { "BaseIntroEncounter" },
		EnemySet = EnemiesBiome2,

		SpawnWaves =
		{
			{
				Spawns =
				{
					{
						Name = "SupportShields",
						CountMin = 1,
						CountMax = 1,
					},
					{
						Name = "SeekingShotUnit",
						CountMin = 3,
						CountMax = 3,
					},
				},
				StartDelay = 0
			},
		},

		WaveTemplate =
		{
			Spawns =
			{
				{
					Name = "SupportShields",
					Generated = true
				}
			},
			StartDelay = 1,
			OverrideValues = IntroWaveOverrideValues,
			RequireCompletedIntro = true,
		},
	},

	BloodlessBlademasterIntro =
	{
		InheritFrom = { "BaseIntroEncounter" },
		EnemySet = EnemiesBiome2,

		Spawns = {},
		SpawnWaves =
		{
			{
				Spawns =
				{
					{
						Name = "BloodlessBlademaster",
						CountMin = 2,
						CountMax = 2,
					},
				},
				StartDelay = 0
			},
		},

		WaveTemplate =
		{
			Spawns =
			{
				{
					Name = "BloodlessBlademaster",
					Generated = true
				}
			},
			StartDelay = 1,
			OverrideValues = IntroWaveOverrideValues,
			RequireCompletedIntro = true,
		},
	},

	BloodlessArcherIntro =
	{
		InheritFrom = { "BaseIntroEncounter" },
		EnemySet = EnemiesBiome2,

		Spawns = {},
		SpawnWaves =
		{
			{
				Spawns =
				{
					{
						Name = "BloodlessArcher",
						CountMin = 2,
						CountMax = 2,
					},
				},
				StartDelay = 0
			},
		},

		WaveTemplate =
		{
			Spawns =
			{
				{
					Name = "BloodlessArcher",
					Generated = true
				}
			},
			StartDelay = 1,
			OverrideValues = IntroWaveOverrideValues,
			RequireCompletedIntro = true,
		},
	},

	BloodlessLancerIntro =
	{
		InheritFrom = { "BaseIntroEncounter" },
		EnemySet = EnemiesBiome2,

		Spawns = {},
		SpawnWaves =
		{
			{
				Spawns =
				{
					{
						Name = "BloodlessLancer",
						CountMin = 2,
						CountMax = 2,
					},
				},
				StartDelay = 0
			},
		},

		WaveTemplate =
		{
			Spawns =
			{
				{
					Name = "BloodlessLancer",
					Generated = true
				}
			},
			StartDelay = 1,
			OverrideValues = IntroWaveOverrideValues,
			RequireCompletedIntro = true,
		},
	},

	BloodlessHeavyIntro =
	{
		InheritFrom = { "BaseIntroEncounter" },
		EnemySet = EnemiesBiome2,

		Spawns = {},
		SpawnWaves =
		{
			{
				Spawns =
				{
					{
						Name = "BloodlessHeavy",
						CountMin = 2,
						CountMax = 2,
					},
				},
				StartDelay = 0
			},
		},

		WaveTemplate =
		{
			Spawns =
			{
				{
					Name = "BloodlessHeavy",
					Generated = true
				}
			},
			StartDelay = 1,
			OverrideValues = IntroWaveOverrideValues,
			RequireCompletedIntro = true,
		},
	},

	BloodlessRogueIntro =
	{
		InheritFrom = { "BaseIntroEncounter" },
		EnemySet = EnemiesBiome2,

		Spawns = {},
		SpawnWaves =
		{
			{
				Spawns =
				{
					{
						Name = "BloodlessRogue",
						CountMin = 2,
						CountMax = 2,
					},
				},
				StartDelay = 0
			},
		},

		WaveTemplate =
		{
			Spawns =
			{
				{
					Name = "BloodlessRogue",
					Generated = true
				}
			},
			StartDelay = 1,
			OverrideValues = IntroWaveOverrideValues,
			RequireCompletedIntro = true,
		},
	},]]

	--[[
	HeavyLungerIntro =
	{
		InheritFrom = { "BaseIntroEncounter" },
		EnemySet = EnemiesBiome1,

		SpawnWaves =
		{
			{
				Spawns =
				{
					{
						Name = "HeavyLunger",
						CountMin = 2,
						CountMax = 2,
					},
				},
				StartDelay = 0
			},
		},

		WaveTemplate =
		{
			Spawns =
			{
				{
					Name = "HeavyLunger",
					Generated = true
				}
			},
			StartDelay = 1,
			OverrideValues = IntroWaveOverrideValues,
			RequireCompletedIntro = true,
		},
	},

	GrenadierIntro =
	{
		InheritFrom = { "BaseIntroEncounter" },
		EnemySet = EnemiesBiome1,
		RequiredMinCompletedRuns = 1,

		SpawnWaves =
		{
			{
				Spawns =
				{
					{
						Name = "Grenadier",
						CountMin = 1,
						CountMax = 1,
					},
				},
				StartDelay = 0
			},
		},

		WaveTemplate =
		{
			Spawns =
			{
				{
					Name = "Grenadier",
					Generated = true
				}
			},
			StartDelay = 1,
			OverrideValues = IntroWaveOverrideValues,
			RequireCompletedIntro = true,
		},
	},


	BerserkIntro =
	{
		InheritFrom = { "BaseIntroEncounter" },
		EnemySet = EnemiesBiome2,

		SpawnWaves =
		{
			{
				Spawns =
				{
					{
						Name = "Berserker",
						CountMin = 2,
						CountMax = 2,
					},
				},
				StartDelay = 0
			},
		},

		WaveTemplate =
		{
			Spawns =
			{
				{
					Name = "Berserker",
					Generated = true
				}
			},
			StartDelay = 1,
			OverrideValues = IntroWaveOverrideValues,
			RequireCompletedIntro = true,
		},
	},

	SeekingShotIntro =
	{
		InheritFrom = { "BaseIntroEncounter" },
		EnemySet = EnemiesBiome2,

		SpawnWaves =
		{
			{
				Spawns =
				{
					{
						Name = "SeekingShotUnit",
						CountMin = 2,
						CountMax = 2,
					},
				},
				StartDelay = 0
			},
		},

		WaveTemplate =
		{
			Spawns =
			{
				{
					Name = "SeekingShotUnit",
					Generated = true
				}
			},
			StartDelay = 1,
			OverrideValues = IntroWaveOverrideValues,
			RequireCompletedIntro = true,
		},
	},

	ChaserIntro =
	{
		InheritFrom = { "BaseIntroEncounter" },
		EnemySet = EnemiesBiome2,

		SpawnWaves =
		{
			{
				Spawns =
				{
					{
						Name = "Chaser",
						CountMin = 2,
						CountMax = 2,
					},
				},
				StartDelay = 0
			},
		},

		WaveTemplate =
		{
			Spawns =
			{
				{
					Name = "Chaser",
					Generated = true
				}
			},
			StartDelay = 1,
			OverrideValues = IntroWaveOverrideValues,
			RequireCompletedIntro = true,
		},
	},

	ThiefPoisonLayerIntro =
	{
		InheritFrom = { "BaseIntroEncounter" },
		EnemySet = EnemiesBiome2,

		SpawnWaves =
		{
			{
				Spawns =
				{
					{
						Name = "ThiefPoisonLayer",
						CountMin = 2,
						CountMax = 2,
					},
				},
				StartDelay = 0
			},
		},

		WaveTemplate =
		{
			Spawns =
			{
				{
					Name = "ThiefPoisonLayer",
					Generated = true
				}
			},
			StartDelay = 1,
			OverrideValues = IntroWaveOverrideValues,
			RequireCompletedIntro = true,
		},
	},

	SelfDestructSpawnerIntro =
	{
		InheritFrom = { "BaseIntroEncounter" },
		EnemySet = EnemiesBiome2,

		SpawnWaves =
		{
			{
				Spawns =
				{
					{
						Name = "SelfDestructSpawner",
						CountMin = 2,
						CountMax = 2,
					},
				},
				StartDelay = 0
			},
		},

		WaveTemplate =
		{
			Spawns =
			{
				{
					Name = "SelfDestructSpawner",
					Generated = true
				}
			},
			StartDelay = 1,
			OverrideValues = IntroWaveOverrideValues,
			RequireCompletedIntro = true,
		},
	},

	HeavyRangedForkIntro =
	{
		InheritFrom = { "BaseIntroEncounter" },
		EnemySet = EnemiesBiome2,

		Spawns = {},
		SpawnWaves =
		{
			{
				Spawns =
				{
					{
						Name = "HeavyRangedFork",
						CountMin = 2,
						CountMax = 2,
					},
				},
				StartDelay = 0
			},
		},

		WaveTemplate =
		{
			Spawns =
			{
				{
					Name = "HeavyRangedFork",
					Generated = true
				}
			},
			StartDelay = 1,
			OverrideValues = IntroWaveOverrideValues,
			RequireCompletedIntro = true,
		},
	},
	]]

	-- CUSTOM ENCOUNTERS
	WrappingAsphodel =
	{
		InheritFrom = { "GeneratedAsphodel" },
		EnemySet = EnemiesBloodlessElite,
		MinRoomsBetweenType = 0,
		PreSpawnEnemies = false,
		SkipIntroEncounterCheck = true,

		DifficultyModifier = 200,
		MinWaves = 4,
		MaxWaves = 4,
		MinTypes = 3,
		MaxTypes = 5,

		BlockHighlightEncounter = true,

		ManualWaveTemplates =
		{
			-- Wave 1
			[1] =
			{
				Spawns =
				{
					{
						Name = "ShieldRangedElite",
						Generated = true
					},
				},
				OverrideValues = BaseWaveOverrideValues,
				StartDelay = 1.0,
				PauseHazards = true,
				RequireCompletedIntro = true,
			},

			[2] =
			{
				Spawns =
				{
					{
						Name = "ShieldRangedElite",
						Generated = true
					},
				},
				OverrideValues = BaseWaveOverrideValues,
				StartDelay = 1.0,
				PauseHazards = true,
				RequireCompletedIntro = true,
			},

			-- 1 Wave left (second to last wave)
			[-1] =
			{
				Spawns =
				{
					{
						Name = "ShieldRangedElite",
						Generated = true
					},
				},
				OverrideValues = BaseWaveOverrideValues,
				StartDelay = 1.0,
				EnableRoomTraps = true,
				RequireCompletedIntro = true,
			},

			-- 0 Waves left (last wave)
			[0] =
			{
				Spawns =
				{
					{
						Name = "ShieldRangedElite",
						Generated = true
					},
				},
				OverrideValues = BaseWaveOverrideValues,
				StartDelay = 1.0,
				UnpauseHazards = true,
				RequireCompletedIntro = true,
			},
		},

		UnthreadedEvents = EncounterEventsWrapping,
		WrappingData =
		{
			StartingGroupName = "WaterStartingObjects",
			EndingGroupName = "WaterEndingObjects",
			SpawnGroupName = "Terrain_Below",
			SpawnPointGroupName = "WaterSpawnPoints",
			ObstacleOptions =
			{
				{
					Name = "AsphodelLavaFire",
					SpawnScaleMin = 1.0,
					SpawnScaleMax = 1.0,
				},
				{
					Name = "AsphodelLavaSmoke",
					SpawnScaleMin = 1.0,
					SpawnScaleMax = 1.0,
				},
				{
					Name = "AsphodelTerrainRock01",
					SpawnScaleMin = 0.15,
					SpawnScaleMax = 0.25,
				},
				{
					Name = "AsphodelTerrainRock02",
					SpawnScaleMin = 0.15,
					SpawnScaleMax = 0.25,
				},
				{
					Name = "AsphodelTerrainRock03",
					SpawnScaleMin = 0.15,
					SpawnScaleMax = 0.25,
				},
			},
			LerpMovement = true,
			SpawnRate = 2,
			SpawnsPerBurstMin = 1,
			SpawnsPerBurstMax = 3,
			AllowFlip = true,
		},
	},

	OpeningEmpty =
	{
		InheritFrom = { "NonCombat" },
		AlwaysForce = true,
		RequiredFalseTextLines = { "AthenaFirstPickUp" },

		UnthreadedEvents =
		{
			{ FunctionName = "EncounterAudio" },
			{ FunctionName = "PostCombatAudio" },
		}
	},

	OpeningGenerated =
	{
		InheritFrom = { "GeneratedTartarus" },
		RequireCompletedIntro = true,
		RequiredTextLines = { "AthenaFirstPickUp" },
		GroupReinforcements = false,
		MaxWaves = 1,
		DifficultyModifier = -30,

		UnthreadedEvents =
		{
			{ FunctionName = "EncounterAudio" },
			{ FunctionName = "HandleCoverSpawns" },
			{ FunctionName = "HandleEnemySpawns" },
			{ FunctionName = "CheckForAllEnemiesDead" },
			{ FunctionName = "PostCombatAudio" },
		}
	},

	EnemyIntroFight01 =
	{
		RequiredFalseTextLines = { "AthenaFirstPickUp" },
		StartRoomUnthreadedEvents =
		{
			{ FunctionName = "ActivatePrePlaced", Args = { LegalTypes = { "SpikeTrap" }, } },
		},
		PreSpawnEnemies = true,

		SpawnWaves =
        {
            {
                Spawns =
                {
					{
						Name = "SimpleMelee",
						CountMin = 1,
						CountMax = 1,
						SpawnOnId = 430025,
					},
                },
				StartDelay = 0,
				OverrideValues =
				{
					SpawnIntervalMin = 0.175,
					SpawnIntervalMax = 0.225,
				},
            },

			-- wave 2
			{
                Spawns =
                {
					{
						Name = "HeavyMelee",
						CountMin = 2,
						CountMax = 2,
					},
                },
                StartDelay = 1,
				OverrideValues =
				{
					SpawnIntervalMin = 0.175,
					SpawnIntervalMax = 0.225,
				},
            },

			-- wave 3
			{
                Spawns =
                {
					{
						Name = "LightRanged",
						CountMin = 3,
						CountMax = 3,
					},
                },
                StartDelay = 1,
				OverrideValues =
				{
					SpawnIntervalMin = 1.5,
					SpawnIntervalMax = 1.5,
				},
            },

			-- wave 4
			{
                Spawns =
                {
					{
						Name = "HeavyMelee",
						CountMin = 1,
						CountMax = 1,
						SpawnOnId = 430003,
					},

					{
						Name = "LightRanged",
						CountMin = 3,
						CountMax = 3,
					},
                },
                StartDelay = 1.0,
				OverrideValues =
				{
					SpawnIntervalMin = 0.3,
					SpawnIntervalMax = 0.3,
				},
            },
        },
	},

	TestFight =
	{
		StartRoomUnthreadedEvents =
		{
			{ FunctionName = "ActivatePrePlaced", Args = { FractionMin = 1.0, FractionMax = 1.0 } },
		},

		SpawnIntervalMin = 3.0,
		SpawnIntervalMax = 3.0,
		ActiveEnemyCapBase = 3,
		RequiredKills = {},

		Spawns =
		{
			{
				Name = "SwarmerElite",
				TotalCount = 0,
			},
			{
				Name = "ThiefMineLayer",
				TotalCount = 0,
			},
			{
				Name = "ThiefMineLayerElite",
				TotalCount = 0,
			},
			{
				Name = "LightSpawner",
				TotalCount = 0,
			},
			{
				Name = "LightSpawnerElite",
				TotalCount = 0,
			},
			{
				Name = "SelfDestructSpawner",
				TotalCount = 0,
			},
			{
				Name = "LightRanged",
				TotalCount = 0,
			},
			{
				Name = "LightRangedElite",
				TotalCount = 0,
			},
			{
				Name = "Grenadier",
				TotalCount = 0,
			},
			{
				Name = "HeavyMelee",
				TotalCount = 0,
			},
			{
				Name = "HeavyMeleeElite",
				TotalCount = 0,
			},
			{
				Name = "PunchingBagUnit",
				TotalCount = 0,
			},
			{
				Name = "HeavyRangedElite",
				TotalCount = 0,
			},
			{
				Name = "HeavyRanged",
				TotalCount = 0,
			},
			{
				Name = "HealRangedElite",
				TotalCount = 0,
			},
			{
				Name = "ShieldRanged",
				TotalCount = 0,
			},
			{
				Name = "ShieldRangedElite",
				TotalCount = 1,
			},
			{
				Name = "HydraHeadMelee",
				TotalCount = 0,
			},
			{
				Name = "SpreadShotUnit",
				TotalCount = 0,
			},
			{
				Name = "SpreadShotUnitElite",
				TotalCount = 1,
			},
			{
				Name = "HeavyLunger",
				TotalCount = 0,
			},
			{
				Name = "Harpy",
				TotalCount = 0,
			},
			{
				Name = "BloodlessNaked",
				TotalCount = 0,
			},
			{
				Name = "BloodlessNakedElite",
				TotalCount = 0,
			},
			{
				Name = "BloodlessSkullTosserElite",
				TotalCount = 0,
			},
			{
				Name = "BloodlessBlademaster",
				TotalCount = 0,
			},
			{
				Name = "BloodlessArcherElite",
				TotalCount = 0,
			},
			{
				Name = "BloodlessLancer",
				TotalCount = 0,
			},
			{
				Name = "BloodlessHeavyElite",
				TotalCount = 0,
			},
			{
				Name = "BloodlessRogue",
				TotalCount = 0,
			},
			{
				Name = "BloodlessGrenadierElite",
				TotalCount = 0,
			},
			{
				Name = "BloodlessSelfDestructElite",
				TotalCount = 0,
			},
			{
				Name = "ThiefArmorer",
				TotalCount = 0,
			},
		},
	},

	TuningFight =
	{
		StartRoomUnthreadedEvents =
		{
			{ FunctionName = "ActivatePrePlaced", Args = { FractionMin = 1.0, FractionMax = 1.0 } },
		},

		SpawnIntervalMin = 0.05,
		SpawnIntervalMax = 0.05,
		ActiveEnemyCapBase = 8,
		RequiredKills = {},

		Spawns =
		{
			{
				Name = "Swarmer",
				TotalCount = 0,
			},
			{
				Name = "SwarmerElite",
				TotalCount = 0,
			},
			{
				Name = "SwarmerSelfDestruct",
				TotalCount = 0,
			},
			{
				Name = "LightRanged",
				TotalCount = 1,
			},
			{
				Name = "LightRangedElite",
				TotalCount = 0,
			},
			{
				Name = "HeavyMelee",
				TotalCount = 0,
			},
			{
				Name = "HeavyMeleeElite",
				TotalCount = 0,
			},
			{
				Name = "Grenadier",
				TotalCount = 0,
			},
			{
				Name = "PunchingBagUnit",
				TotalCount = 0,
			},
			{
				Name = "PunchingBagUnitElite",
				TotalCount = 0,
			},
			{
				Name = "ThiefMineLayer",
				TotalCount = 0,
			},
			{
				Name = "ThiefMineLayerElite",
				TotalCount = 0,
			},
			{
				Name = "LightSpawner",
				TotalCount = 0,
			},
			{
				Name = "HeavyLunger",
				TotalCount = 0,
			},
			{
				Name = "Harpy",
				TotalCount = 0,
			},
			{
				Name = "HealRanged",
				TotalCount = 0,
			},
			{
				Name = "HeavyRanged",
				TotalCount = 0,
			},
			{
				Name = "HeavyRangedElite",
				TotalCount = 1,
			},
			{
				Name = "ShieldRanged",
				TotalCount = 0,
			},
			{
				Name = "SpreadShotUnitElite",
				TotalCount = 0,
			},
			{
				Name = "BloodlessBlademaster",
				TotalCount = 0,
			},
			{
				Name = "BloodlessArcher",
				TotalCount = 0,
			},
			{
				Name = "BloodlessNaked",
				TotalCount = 0,
			},
			{
				Name = "BloodlessGrenadier",
				TotalCount = 0,
			},
			{
				Name = "BloodlessSelfDestruct",
				TotalCount = 0,
			},
			{
				Name = "BloodlessSkullTosser",
				TotalCount = 0,
			},
		},
	},

	FL_Fight01 =
	{
		StartRoomUnthreadedEvents =
		{
			{ FunctionName = "ActivatePrePlaced", Args = { FractionMin = 1.0, FractionMax = 1.0 } },
		},

		SpawnIntervalMin = 0.1,
		SpawnIntervalMax = 0.1,
		ActiveEnemyCapBase = 10,
		RequiredKills = {},

		SpawnWaves =
        {
            {
			-- first wave
                Spawns =
                {
					{
						Name = "Swarmer",
						CountMin = 0,
						CountMax = 0,
					},
					{
						Name = "LightRanged",
						CountMin = 3,
						CountMax = 3,
					},
					{
						Name = "HeavyMelee",
						CountMin = 0,
						CountMax = 0,
					},
					{
						Name = "LightSpawner",
						CountMin = 0,
						CountMax = 0,
					},
                },
				StartDelay = 1,
				OverrideValues =
				{
					SpawnIntervalMin = 0.5,
					SpawnIntervalMax = 0.5,
				},
            },


			-- second wave
			{
                Spawns =
                {
					{
						Name = "Swarmer",
						CountMin = 3,
						CountMax = 3,
					},
					{
						Name = "LightRanged",
						CountMin = 0,
						CountMax = 0,
					},
					{
						Name = "HeavyMelee",
						CountMin = 0,
						CountMax = 0,
					},
					{
						Name = "LightSpawner",
						CountMin = 0,
						CountMax = 0,
					},
                },
                StartDelay = 0
            },

			-- third wave
			{
                Spawns =
                {
                    Swarmer =
					{
						Name = "Swarmer",
						CountMin = 0,
						CountMax = 0,
					},
					LightRanged =
					{
						Name = "LightRanged",
						CountMin = 3,
						CountMax = 3,
					},
					HeavyMelee =
					{
						Name = "HeavyMelee",
						CountMin = 2,
						CountMax = 2,
					},
					LightSpawner =
					{
						Name = "LightSpawner",
						CountMin = 0,
						CountMax = 0,
					},
                },
                StartDelay = 0,
				OverrideValues =
				{
					SpawnIntervalMin = 0.1,
					SpawnIntervalMax = 0.1,
				},
            },
        },
	},

	FL_Fight02 =
	{
		StartRoomUnthreadedEvents =
		{
			{ FunctionName = "ActivatePrePlaced", Args = { FractionMin = 1.0, FractionMax = 1.0 } },
		},

		SpawnIntervalMin = 0.1,
		SpawnIntervalMax = 0.1,
		ActiveEnemyCapBase = 10,
		RequiredKills = {},

		SpawnWaves =
        {
			-- first wave
			{
				Spawns =
				{
					{
						Name = "Swarmer",
						CountMin = 0,
						CountMax = 0,
					},
					{
						Name = "LightRanged",
						CountMin = 3,
						CountMax = 3,
					},
					{
						Name = "HeavyMelee",
						CountMin = 0,
						CountMax = 0,
					},
					{
						Name = "LightSpawner",
						CountMin = 1,
						CountMax = 1,
					},
				},
			},

			-- second wave
            {
                Spawns =
                {
					{
						Name = "Swarmer",
						CountMin = 0,
						CountMax = 0,
					},
					{
						Name = "LightRanged",
						CountMin = 0,
						CountMax = 0,
					},
					{
						Name = "HeavyMelee",
						CountMin = 0,
						CountMax = 0,
					},
					{
						Name = "LightSpawner",
						CountMin = 3,
						CountMax = 3,
					},
                },
				StartDelay = 1,
				OverrideValues = {
					SpawnIntervalMin = 0.5,
					SpawnIntervalMax = 0.5,
				},
            },
		},
	},

	FL_Fight03 =
	{
		SpawnIntervalMin = 0.1,
		SpawnIntervalMax = 0.1,
		ActiveEnemyCapBase = 10,
		RequiredKills = {},

		SpawnWaves =
        {
			-- first wave
			{
				Spawns =
				{
					{
						Name = "Swarmer",
						CountMin = 4,
						CountMax = 4,
					},
					{
						Name = "LightRanged",
						CountMin = 0,
						CountMax = 0,
					},
					{
						Name = "HeavyMelee",
						CountMin = 0,
						CountMax = 0,
					},
					{
						Name = "LightSpawner",
						CountMin = 0,
						CountMax = 0,
					},
				},
			},

			-- second wave
			{
				Spawns =
				{
					{
						Name = "Swarmer",
						CountMin = 0,
						CountMax = 0,
					},
					{
						Name = "LightRanged",
						CountMin = 2,
						CountMax = 2,
					},
					{
						Name = "HeavyMelee",
						CountMin = 1,
						CountMax = 1,
					},
					{
						Name = "LightSpawner",
						CountMin = 0,
						CountMax = 0,
					},
				},
			},
		},
	},

	MorganFight =
	{
		StartRoomUnthreadedEvents =
		{
			{ FunctionName = "ActivatePrePlaced", Args = { FractionMin = 0.7, FractionMax = 1.0, LegalTypes = { "SpikeTrap", "DartTrap", "DartTrapEmitter", "BlastCube", "GasTrapPassive" }, } },
		},

		EnemyCountDepthRamp = 0.2,
		SpawnIntervalMin = 0.5,
		SpawnIntervalMax = 0.2,
		EnemyCountDepthRamp = .2,
		EnemyCountRunRamp = .2,
		ActiveEnemyCapBase = 14,

		Spawns =
		{
			{
				Name = "HeavyRanged",
				CountMin = 3,
				CountMax = 6,
			},

			{
				Name = "HeavyMelee",
				CountMin = 3,
				CountMax = 6,
			},

			{
				Name = "Swarmer",
				CountMin = 5,
				CountMax = 10,
			},
		},
	},

	Boss01 =
	{
		StartRoomUnthreadedEvents =
		{
			{ FunctionName = "ActivatePrePlaced", Args = { FractionMin = 1.0, FractionMax = 1.0, LegalTypes = { "Harpy" }, IgnoreAI = true, SkipPresentation = true, PreLoadBinks = true } },
		},
		SpawnIntervalMin = 5,
		SpawnIntervalMax = 7,
		EnemyCountDepthRamp = 0,
		ActiveEnemyCapBase = 4,
		ThanatosSpawnChance = 0,
		EndMusicOnCombatOver = 20,
		SpawnAggroed = true,
		SkipLastKillPresentation = true,

		SpawnWaves =
		{
			{
				Spawns =
				{
					{
						Name = "LightRanged",
						InfiniteSpawns = true,
					},
					{
						Name = "HeavyMelee",
						InfiniteSpawns = true,
					},
				},
				StartDelay = 15
			},
		},

		--LastKillPresentationFunction = "LastKillPresentationBoss",

		CancelSpawnsOnKill = "Harpy",
	},

	BossHydra =
	{
		StartRoomUnthreadedEvents =
		{
			{ FunctionName = "ActivatePrePlaced", Args = { FractionMin = 1.0, FractionMax = 1.0, LegalTypes = { "HydraHeadImmortal" }, IgnoreAI = true, SkipPresentation = true, PreLoadBinks = true, } },
			{ FunctionName = "DisableRoomTraps" },
		},
		CancelSpawnsOnKill = "Hydra",
		SpawnHazards = true,

		SpawnIntervalMin = 0.5,
		SpawnIntervalMax = 0.5,
		EnemyCountDepthRamp = 0,
		ActiveEnemyCapBase = 7,
		ThanatosSpawnChance = 0,
		EndMusicOnCombatOver = 20,

		Spawns = {},
	},

	MiniBossGrenadier =
	{
		SpawnIntervalMin = 0.05,
		SpawnIntervalMax = 0.1,
		StartDelay = 2,
		EnemyCountDepthRamp = 0,
		ActiveEnemyCapBase = 2,
		ThanatosSpawnChance = 0,
		EndMusicOnCombatOver = 20,
		SpawnAggroed = true,
		MoneyDropCapMin = 15,
		MoneyDropCapMax = 15,
		MoneyDropCapDepthRamp = 0,

		SpawnWaves =
		{
			{
				Spawns =
				{
					{
						Name = "BloodlessGrenadierElite",
						TotalCount = 2,
						SpawnOnIds = { 410104, 410155, },
					},
				},
				StartDelay = 0.5,
			},
		},

		StartGlobalVoiceLines = "MiniBossEncounterStartVoiceLines",
	},

	MiniBossSelfDestruct =
	{
		SpawnIntervalMin = 0.05,
		SpawnIntervalMax = 0.1,
		StartDelay = 2,
		EnemyCountDepthRamp = 0,
		ActiveEnemyCapBase = 2,
		ThanatosSpawnChance = 0,
		EndMusicOnCombatOver = 20,
		SpawnAggroed = true,
		MoneyDropCapMin = 15,
		MoneyDropCapMax = 15,
		MoneyDropCapDepthRamp = 0,

		SpawnWaves =
		{
			{
				Spawns =
				{
					{
						Name = "BloodlessSelfDestructElite",
						TotalCount = 2,
						SpawnOnIds = { 410104, 410155, },
					},
				},
				StartDelay = 0.5,
			},
		},

		StartGlobalVoiceLines = "MiniBossEncounterStartVoiceLines",
	},

	MiniBossSkullTosser =
	{
		SpawnIntervalMin = 0.05,
		SpawnIntervalMax = 0.1,
		StartDelay = 2,
		EnemyCountDepthRamp = 0,
		ActiveEnemyCapBase = 2,
		ThanatosSpawnChance = 0,
		EndMusicOnCombatOver = 20,
		SpawnAggroed = true,
		MoneyDropCapMin = 15,
		MoneyDropCapMax = 15,
		MoneyDropCapDepthRamp = 0,

		SpawnWaves =
		{
			{
				Spawns =
				{
					{
						Name = "BloodlessSkullTosserElite",
						TotalCount = 2,
						SpawnOnIds = { 410104, 410155, },
					},
				},
				StartDelay = 0.5,
			},
		},

		StartGlobalVoiceLines = "MiniBossEncounterStartVoiceLines",
	},

	--[[MiniBossBlademaster =
	{
		SpawnIntervalMin = 0.05,
		SpawnIntervalMax = 0.1,
		StartDelay = 2,
		EnemyCountDepthRamp = 0,
		ActiveEnemyCapBase = 2,
		ThanatosSpawnChance = 0,
		EndMusicOnCombatOver = 20,
		SpawnAggroed = true,
		MoneyDropCapMin = 15,
		MoneyDropCapMax = 15,

		SpawnWaves =
		{
			{
				Spawns =
				{
					{
						Name = "BloodlessBlademasterElite",
						TotalCount = 1,
						SpawnOnIds = { 410104, 410155, },
					},
				},
				StartDelay = 0.5,
			},
		},

		StartGlobalVoiceLines = "MiniBossEncounterStartVoiceLines",
	},

	MiniBossHeavy =
	{
		SpawnIntervalMin = 0.05,
		SpawnIntervalMax = 0.1,
		StartDelay = 2,
		EnemyCountDepthRamp = 0,
		ActiveEnemyCapBase = 2,
		ThanatosSpawnChance = 0,
		EndMusicOnCombatOver = 20,
		SpawnAggroed = true,
		MoneyDropCapMin = 15,
		MoneyDropCapMax = 15,
		MoneyDropCapDepthRamp = 0,

		SpawnWaves =
		{
			{
				Spawns =
				{
					{
						Name = "BloodlessHeavyElite",
						TotalCount = 2,
						SpawnOnIds = { 410104, 410155, },
					},
				},
				StartDelay = 0.5,
			},
		},

		StartGlobalVoiceLines = "MiniBossEncounterStartVoiceLines",
	},

	MiniBossArcher =
	{
		SpawnIntervalMin = 0.05,
		SpawnIntervalMax = 0.1,
		EnemyCountDepthRamp = 0,
		ActiveEnemyCapBase = 3,
		ThanatosSpawnChance = 0,
		EndMusicOnCombatOver = 20,
		SpawnAggroed = true,
		MoneyDropCapMin = 15,
		MoneyDropCapMax = 15,
		MoneyDropCapDepthRamp = 0,

		SpawnWaves =
		{
			{
				Spawns =
				{
					{
						Name = "BloodlessArcherElite",
						TotalCount = 3,
						SpawnOnIds = { 410104, 410155, 481547 },
					},
				},
				StartDelay = 0.5,
			},
		},

		StartGlobalVoiceLines = "MiniBossEncounterStartVoiceLines",
	},]]--

	-- Hydra Fight Encounters
	BaseHydraEncounter =
	{
		UnthreadedEvents = EncounterEventsHydraPhase,
		SpawnIntervalMin = 1.0,
		SpawnIntervalMax = 1.0,
		EnemyCountDepthRamp = 0,
		ActiveEnemyCapBase = 10,
		ThanatosSpawnChance = 0,
	},

	-- Rank 1
	HydraHeads1 =
	{
		InheritFrom = {"BaseHydraEncounter"},

		Spawns =
		{
			{
				Name = "HydraHeadSupport",
				TotalCount = 2,
				SpawnOnIds = { 506380, 506381, },
				ForceFirst = true,
			},
		},
	},

	HydraHeads2 =
	{
		InheritFrom = {"BaseHydraEncounter"},

		Spawns =
		{
			{
				Name = "HydraHeadRanged",
				TotalCount = 2,
				SpawnOnIds = { 506380, 506381, },
				ForceFirst = true,
			},
		},
	},

	HydraHeads8 =
	{
		InheritFrom = {"BaseHydraEncounter"},

		Spawns =
		{
			{
				Name = "HydraHeadMelee",
				TotalCount = 2,
				SpawnOnIds = { 506380, 506381, },
				ForceFirst = true,
			},
		},
	},

	-- Rank 2
	HydraHeads3 =
	{
		InheritFrom = {"BaseHydraEncounter"},

		SpawnWaves =
		{
			{
				Spawns =
				{
					{
						Name = "HydraHeadRanged",
						TotalCount = 2,
						SpawnOnIds = { 506375, 506381, 506380, 506378, },
						ForceFirst = true,
					},
					{
						Name = "HydraHeadSupport",
						TotalCount = 2,
						SpawnOnIds = { 506376, 506377, },
						ForceFirst = true,
					},
				},
				StartDelay = 1,
			},
		},
	},

	HydraHeads7 =
	{
		InheritFrom = {"BaseHydraEncounter"},

		SpawnWaves =
		{
			{
				Spawns =
				{
					{
						Name = "HydraHeadRanged",
						TotalCount = 2,
						SpawnOnIds = { 506375, 506381, 506380,  },
						ForceFirst = true,
					},
					{
						Name = "HydraHeadSupport",
						TotalCount = 1,
						SpawnOnIds = { 506376, 506377, },
						ForceFirst = true,
					},
					{
						Name = "HydraHeadMelee",
						TotalCount = 1,
						SpawnOnIds = { 506378, },
						ForceFirst = true,
					},
				},
				StartDelay = 1,
			},
		},
	},

	-- Rank 3
	HydraHeads4 =
	{
		InheritFrom = {"BaseHydraEncounter"},

		SpawnWaves =
		{
			{
				Spawns =
				{
					{
						Name = "HydraHeadRanged",
						TotalCount = 2,
						SpawnOnIds = { 506381, 506376, },
						ForceFirst = true,
					},
					{
						Name = "HydraHeadSupport",
						TotalCount = 2,
						SpawnOnIds = { 506380, 506377, },
						ForceFirst = true,
					},
					{
						Name = "HydraHeadMelee",
						TotalCount = 2,
						SpawnOnIds = { 506375, 506378, },
						ForceFirst = true,
					},
				},
				StartDelay = 1,
			},
		},
	},

	HydraHeads5 =
	{
		InheritFrom = {"BaseHydraEncounter"},

		SpawnWaves =
		{
			{
				Spawns =
				{
					{
						Name = "HydraHeadMelee",
						TotalCount = 6,
						SpawnOnIds = { 506378, 506381, 506376, 506375, 506380, 506377, },
						ForceFirst = true,
					},
				},
				StartDelay = 1,
			},
		},
	},

	HydraHeads6 =
	{
		InheritFrom = {"BaseHydraEncounter"},

		SpawnWaves =
		{
			{
				Spawns =
				{
					{
						Name = "HydraHeadRanged",
						TotalCount = 2,
						SpawnOnIds = { 506381, 506376, },
						ForceFirst = true,
					},
					{
						Name = "HydraHeadMelee",
						TotalCount = 4,
						SpawnOnIds = { 506378, 506375, 506380, 506377, },
						ForceFirst = true,
					},
				},
				StartDelay = 1,
			},
		},
	},

	-- UNIQUE ROOM ENCOUNTERS
	HealthRestore =
	{
		InheritFrom = { "NonCombat" },
		UnthreadedEvents = EncounterEventsNonCombat,
		StartRoomUnthreadedEvents =
		{
			{ FunctionName = "ActivateObjects", Args = { ObjectType = "HealthFountain" } },
			{ FunctionName = "SpawnRoomReward" },
		},
	},

	Shop =
	{
		InheritFrom = { "NonCombat" },
		UnthreadedEvents = EncounterEventsNonCombat,
		StartRoomUnthreadedEvents =
		{
			{ FunctionName = "SpawnRoomReward" },
		},
		DistanceTriggers =
		{
			{
				TriggerObjectType = "NPC_Charon_01", WithinDistance = 600,
				LeaveDistanceBuffer = 60,
				VoiceLines =
				{
					{
						UsePlayerSource = true,
						RandomRemaining = true,
						ChanceToPlay = 0.5,
						SuccessiveChanceToPlay = 0.66,
						RequiredTextLines = { "CharonFirstMeeting" },
						CooldownName = "MentionedCharon",
						CooldownTime = 20,

						-- What's new, Charon?
						{ Cue = "/VO/ZagreusField_0495" },
						-- How goes it, mate?
						{ Cue = "/VO/ZagreusField_0496" },
						-- Greetings, Charon.
						{ Cue = "/VO/ZagreusField_0497" },
						-- Hi, Charon.
						{ Cue = "/VO/ZagreusField_0899" },
						-- Greetings, Charon.
						{ Cue = "/VO/ZagreusField_0900" },
						-- It's Charon.
						{ Cue = "/VO/ZagreusField_0901" },
						-- Good old Charon.
						{ Cue = "/VO/ZagreusField_0902" },
					},
					{
						RandomRemaining = true,

						-- Haaahhhhh....
						{ Cue = "/VO/Charon_0010" },
						-- Mmmrrrrnnn....
						{ Cue = "/VO/Charon_0011" },
						-- Hrrnmmmm....
						{ Cue = "/VO/Charon_0012" },
						-- Khhhrrrrr....
						{ Cue = "/VO/Charon_0013" },
						-- Heeehhhhhhh....
						{ Cue = "/VO/Charon_0014" },
						-- Hhrrrrnneehhhh....
						{ Cue = "/VO/Charon_0015" },
						-- Urrrrrrgggghhh...
						{ Cue = "/VO/Charon_0016" },
						-- Hrrrnnnhh....
						{ Cue = "/VO/Charon_0017" },
						-- Nnnnrrrrrhhh....
						{ Cue = "/VO/Charon_0018" },
						-- Hnnnggghhhh....
						{ Cue = "/VO/Charon_0019" },
						-- Hohhhh....
						{ Cue = "/VO/Charon_0020" },
						-- Hrrrnnnn...?
						{ Cue = "/VO/Charon_0021" },
					},
				},
			},
		},
	},

	--[[FirstMythPoint =
	{
		RequiredMaxCompletedRuns = 1,
		PostUnthreadedEvents =
		{
			{ FunctionName = "OfferConsumable", Args = { ConsumableName = "MythDropSpecial" } },
		},

		StartVoiceLines =
		{
			-- Up there. Contract shipment must've gotten lost.
			{ Cue = "/VO/ZagreusField_0146", PreLineWait = 1.5, PlayOnce = true, },
		},
	},

	HealthGateLoot =
	{
		PostUnthreadedEvents =
		{
			{ FunctionName = "GrantLoot", Args = { ConsumableName = "TrialUpgrade" } },
		},
	},

	MeterIntroduction =
	{
		RequiredCompletedRuns = 2,
		RequiredMaxCompletedRuns = 2,
		PostUnthreadedEvents =
		{
			--{ FunctionName = "OfferConsumable", Args = { ConsumableName = "LimitDropSpecial" } },
			{ FunctionName = "ActivatePrePlaced", Args = { LegalTypes = { "HighMeterMelee" }, } },
		},
	},

	ModifierIntroduction =
	{
		RequiredCompletedRuns = 3,
		RequiredMaxCompletedRuns = 3,
		PostUnthreadedEvents =
		{
			{ FunctionName = "OfferConsumable", Args = { ConsumableName = "AmmoPackSpecial" } },
			{ FunctionName = "ActivatePrePlaced", Args = { LegalTypes = { "SpreadShotUnit", "GasTrapPassive" }, } },
		},
	},]]

	CombatTestJosh =
	{
		SpawnIntervalMin = 1.0,
		SpawnIntervalMax = 2.0,
		ActiveEnemyCapBase = 10,
		EnemyCountDepthRamp = 0.2,

		Spawns =
		{
			{
				Name = "LightSpawner",
				CountMin = 0,
				CountMax = 0,
			},
		},

	},

	-- NPC Encounters
	TestNPCs =
	{
		InheritFrom = { "NonCombat" },
		StartRoomUnthreadedEvents =
		{
			{ FunctionName = "ActivatePrePlaced", Args = { FractionMin = 1.0, FractionMax = 1.0, LegalTypes = { "NPC_Hades_01", "NPC_Cerberus_01", "NPC_Achilles_01", "NPC_Nyx_01", "NPC_Dusa_01", "NPC_Skelly_01", "NPC_Charon_01", "NPC_Orpheus_01", "NPC_NymphGhost_01", "NPC_Sisyphus_01", "NPC_Hypnos_01", "NPC_Thanatos_01", "NPC_Thanatos_Field_01", "NPC_FurySister_01" }, } },
		},

		DistanceTriggers =
		{
			{
				TriggerGroup = "Art_NPCs", WithinDistance = 400, LockToCharacter = true,
				VoiceLines =
				{
					-- He remembered only meeting her.
					-- { Cue = "/VO/Storyteller_0056", PreLineWait = 0.35 },
				},
			},
		},
	},

	Story_HadesTest_01 =
	{
		InheritFrom = { "NonCombat" },
		StartRoomUnthreadedEvents =
		{
			{ FunctionName = "ActivatePrePlaced", Args = { FractionMin = 1.0, FractionMax = 1.0, LegalTypes = { "NPC_Hades_01", "NPC_Cerberus_01", "NPC_Achilles_01", "NPC_Nyx_01", "NPC_Dusa_01" }, } },
		},

		DistanceTriggers =
		{
			{
				-- TriggerGroup = "Art_NPCs", WithinDistance = 400, LockToCharacter = true,
				VoiceLines =
				{
					-- He remembered only meeting her.
					-- { Cue = "/VO/Storyteller_0056", PreLineWait = 0.35 },

					-- The Princess Ariadne.
					-- { Cue = "/VO/Storyteller_0057", PreLineWait = 0.85 },
				},
			},
		},

		GreetedVoiceLines =
		{
			-- He told her that the gods were on his side.
			-- { Cue = "/VO/Storyteller_0060", PreLineWait = 0.45, PlayOnce = true },

			-- She begged him for his safe return.
			-- { Cue = "/VO/Storyteller_0059", PreLineWait = 0.85, PlayOnce = true },
		},

	},

	Story_Sisyphus_01 =
	{
		InheritFrom = { "NonCombat" },
		UnthreadedEvents = EncounterEventsNonCombat,
		MaxAppearancesThisBiome = 1,
		-- ForceAfterRun = 4,
		StartRoomUnthreadedEvents =
		{
			{ FunctionName = "ActivatePrePlaced", Args = { FractionMin = 1.0, FractionMax = 1.0, LegalTypes = { "NPC_Sisyphus_01" }, } },
		},

		StartVoiceLines =
		{
			-- The strum of music brought him to an unexpected sight...
			-- { Cue = "/VO/Storyteller_0079", PreLineWait = 1.5, PlayOnce = true },
		},

		ExitVoiceLines =
		{
			ObjectType = "NPC_Sisyphus_01",
			{
				RandomRemaining = true,
				BreakIfPlayed = true,

				-- Well you take care!
				{ Cue = "/VO/Sisyphus_0122" },
				-- Bye now!
				{ Cue = "/VO/Sisyphus_0123" },
				-- You can do it!
				{ Cue = "/VO/Sisyphus_0124" },
				-- You got this, Prince!
				{ Cue = "/VO/Sisyphus_0125" },
				-- Farewell, then!
				{ Cue = "/VO/Sisyphus_0126" },
				-- All right, bye!
				{ Cue = "/VO/Sisyphus_0127" },
				-- Careful out there!
				{ Cue = "/VO/Sisyphus_0128" },
				-- Take care out there!
				{ Cue = "/VO/Sisyphus_0111" },
				-- Good luck out there!
				{ Cue = "/VO/Sisyphus_0112" },
				-- Godspeed and all!
				{ Cue = "/VO/Sisyphus_0113" },
				-- Take care of yourself!
				{ Cue = "/VO/Sisyphus_0114" },
				-- Go get them, Prince!
				{ Cue = "/VO/Sisyphus_0115" },
				-- Farewell, Highness!
				{ Cue = "/VO/Sisyphus_0116" },
				-- Safe travels!
				{ Cue = "/VO/Sisyphus_0117" },
				-- Bye now!
				{ Cue = "/VO/Sisyphus_0118" },
				-- You can do this!
				{ Cue = "/VO/Sisyphus_0119" },
				-- So long for now!
				{ Cue = "/VO/Sisyphus_0120" },
				-- Keep going, Prince!
				{ Cue = "/VO/Sisyphus_0121" },
			}
		},

		DistanceTriggers =
		{
			{
				TriggerObjectType = "NPC_Sisyphus_01", WithinDistance = 600,
				LeaveDistanceBuffer = 60,
				VoiceLines =
				{
					{
						RandomRemaining = true,

						-- Your Highness!
						{ Cue = "/VO/Sisyphus_0058" },
						-- Hullo!
						{ Cue = "/VO/Sisyphus_0054", RequiredPlayed = { "/VO/Sisyphus_0058" }, },
						-- That who I think it is...?
						{ Cue = "/VO/Sisyphus_0050", RequiredPlayed = { "/VO/Sisyphus_0058" }, },
						-- Ahoy!
						{ Cue = "/VO/Sisyphus_0051", RequiredPlayed = { "/VO/Sisyphus_0058" }, },
						-- Ahoy there!
						{ Cue = "/VO/Sisyphus_0052", RequiredPlayed = { "/VO/Sisyphus_0058" }, },
						-- Look who!
						{ Cue = "/VO/Sisyphus_0053", RequiredPlayed = { "/VO/Sisyphus_0058" }, },
						-- Hullo, hullo!
						{ Cue = "/VO/Sisyphus_0055", RequiredPlayed = { "/VO/Sisyphus_0058" }, },
						-- Just on a little break!
						{ Cue = "/VO/Sisyphus_0056", RequiredPlayed = { "/VO/Sisyphus_0058" }, },
						-- Perfect timing!
						{ Cue = "/VO/Sisyphus_0057", RequiredPlayed = { "/VO/Sisyphus_0058" }, },
						-- Well, well!
						{ Cue = "/VO/Sisyphus_0059", RequiredPlayed = { "/VO/Sisyphus_0058" }, },
						-- Aren't you a sight!
						{ Cue = "/VO/Sisyphus_0060", RequiredPlayed = { "/VO/Sisyphus_0058" }, },
						-- Prince Z.!
						{ Cue = "/VO/Sisyphus_0061", RequiredPlayed = { "/VO/Sisyphus_0058" }, },
						-- Hey, hey!
						{ Cue = "/VO/Sisyphus_0062", RequiredPlayed = { "/VO/Sisyphus_0058" }, },
						-- Good morning or whenever!
						{ Cue = "/VO/Sisyphus_0063", RequiredPlayed = { "/VO/Sisyphus_0058" }, },
					},
					{
						UsePlayerSource = true,
						RandomRemaining = true,
						SuccessiveChanceToPlay = 0.66,
						RequiredTextLines = { "SisyphusFirstMeeting" },

						-- Hello, sir.
						{ Cue = "/VO/ZagreusField_0463" },
						-- Hey sir!
						{ Cue = "/VO/ZagreusField_0464" },
					},
				},
			},
		},
	},
}