RoomSetData.Base =
{
	BaseRoom =
	{
		DebugOnly = true,
		SecretSpawnChance = 0.2,
		SecretMinDepth = 3,
		SecretMinInterval = 4,
		ChallengeSpawnChance = 0.25,
		WellShopSpawnChance = 0.40,
		WellShopRequirements =
		{
			RequiredMinBiomeDepth = 3,
			RequiredMinRoomsSinceWellShop = 2,
		},
		ChallengeMinDepth = 5,
		ChallengeMinInterval = 3,
		MinDepthBeforeIntros = 3,
		LockedUseSound = "/Leftovers/World Sounds/Caravan Interior/ChestClose",
		UnlockedUseSound = "/Leftovers/SFX/DoorClose",
		UsePromptOffsetX = 10,
		UsePromptOffsetY = -50,
		StopSecretMusic = true,
		IntroSequenceDuration = 0.1,
	},

	_TartarusTemplateRoom =
	{
		InheritFrom = { "BaseRoom" },
	},
	_AsphodelTemplateRoom =
	{
		InheritFrom = { "BaseRoom" },
	},
	_ElysiumTemplateRoom =
	{
		InheritFrom = { "BaseRoom" },
	},

	RandomizeTrapTypes =
	{
		InheritFrom = { "BaseRoom" },
		DebugOnly = true,

		PreThingCreationUnthreadedEvents =
		{
			{
				FunctionName = "RandomizeTrapTypes", Args =
				{
					FractionMin = 0.0,
					FractionMax = 1.0,
				}
			},
		},
	},

	RandomizeTrapTypesAll =
	{
		InheritFrom = { "BaseRoom" },
		DebugOnly = true,

		PreThingCreationUnthreadedEvents =
		{
			{
				FunctionName = "RandomizeTrapTypes", Args =
				{
					FractionMin = 1.0,
					FractionMax = 1.0,
				}
			},
		},
	},

	AllPrePlacedTraps =
	{
		InheritFrom = { "BaseRoom" },
		DebugOnly = true,

		StartUnthreadedEvents =
		{
			{ FunctionName = "ActivatePrePlaced", Args = { FractionMin = 1.0, FractionMax = 1.0 } },
		},
	},

	RoomTreasure01 =
	{
		InheritFrom = { "BaseRoom" },
		DebugOnly = true,
		DescriptionId = "Treasure_Desc_01",
		RequiredMinCompletedRuns = 2,
		RequiredMinBiomeDepth = 3,
		MaxAppearancesThisBiome = 1,
		LegalEncounters = MiniEncounters,
	},

	TestEnemies =
	{
		InheritFrom = { "RandomizeTrapTypes" },
		-- LinkedRooms = { "A_Reprieve01" },
		-- NextRoomSet = { "Tartarus", },

		LegalEncounters = { "TestFight" },
		NumExits = 1,
		ChallengeEncounterName = "TimeChallengeTartarus",
		ChallengeSpawnChance = 1.0,
		WellShopSpawnChance = 1.0,
		WellShopRequirements =
		{
			-- None
		},
		SecretSpawnChance = 1.0,
		ForceChallengeSwitch = true,
		ForceSecretDoor = true,
		StartUnthreadedEvents =
		{
			{
				FunctionName = "LiveFillInShopOptions",
				Args =
				{
				},
			},
		},
	},

	TestNPCs =
	{
		InheritFrom = { "BaseRoom" },
		LegalEncounters = { "TestNPCs" },
		Ambience = "/Leftovers/Ambience/BurningAmbience",
		Music = "/Music/MusicExploration4_MC",
		MusicActiveStems = { "Bass", "Guitar" },
		MusicMutedStems = { "Drums" },
		InspectPoints =
		{
			[370002] =
			{
				PlayOnce = true,
				UseText = "UseExamineMisc",
				InteractTextLineSets =
				{
					RugFirstInspect =
					{
						{ Cue = "/VO/Scratch_0003",
							Text = "The House of Hades is dark, gloomy, and oppressive, but it is home." },
					},
				},
			},
			[370000] =
			{
				PlayOnce = true,
				UseText = "UseExamineMisc",
				InteractTextLineSets =
				{
					PersephoneVOTest1 =
					{
						{ Cue = "/VO/Persephone_0002",
							Text = "{#DialogueItalicFormat}'Hades: I can no longer tolerate my life here in this place. So, I am leaving, even if it kills me. I won't be returning to Olympus. If there is a place where I belong in this world, it must be somewhere between heaven and hell. Perhaps it's on the coast and has a little garden. Take care of Cerberus; I shall miss him.  --Persephone'" },
					},
				},
			},
		},

		PostUnthreadedEvents =
		{
			{
				FunctionName = "CheckConversations",
				Args = {},
			},
		},
	},

	TestJoshRoomEnemyTest =
	{
		InheritFrom = { "BaseRoom" },
		LegalEncounters = { "CombatTestJosh" },
	},

	TestAlice =
	{
		InheritFrom = { "BaseRoom" },
		NextRoomSet = { "Tartarus", },
		LegalEncounters = { "Empty" },
		BlockHeroLight = true,
		NumExits = 1,
	},

	TestJen =
	{
		InheritFrom = { "BaseRoom" },
		NextRoomSet = { "Tartarus", },
		LegalEncounters = { "Empty" },
	},

	TestJoanne =
	{
		InheritFrom = { "BaseRoom" },
		NextRoomSet = { "Tartarus", },
		LegalEncounters = { "Empty" },
	},

	TestTuning =
	{
		InheritFrom = { "RandomizeTrapTypes" },
		-- LinkedRooms = { "A_Reprieve01" },
		-- NextRoomSet = { "Tartarus", },
		SecretSpawnChance = 0.0,
		ChallengeSpawnChance = 0.0,
		WellShopSpawnChance = 0.0,

		LegalEncounters = { "TuningFight" },
	},

	TestMorgan =
	{
		InheritFrom = { "BaseRoom" },
		LegalEncounters = { "MorganFight" },
		DistanceTriggers =
		{
			 { TriggerGroup = "EnemyTrap", WithinDistance = 100, ActivateGroup = "PrePlacedEnemies"  },
		},
	},

	TestEduardo =
	{
		InheritFrom = { "BaseRoom" },
		LegalEncounters = { "Empty" },
		--[[UnthreadedEvents =
		{
			{ FunctionName = "BeginTestRoomInro"},
		},]]--
	},

	TestAnimations =
	{
		InheritFrom = { "BaseRoom" },
		LegalEncounters = { "Empty" },
		ThreadedEvents =
		{
			{ FunctionName = "AnimateOnDistance", Args = {AnimationName = "ZagreusWalk", Name = "NPC_Hades_01", Distance = 500} },
		},
	},

	TestAllThings =
	{
		InheritFrom = { "BaseRoom" },
		LegalEncounters = { "Empty" },
		NoReward = true,
		ZoomFraction = 0.75,
		AlwaysAllowLootInteraction = true,
		SecretSpawnChance = 1.0,
		ChallengeSpawnChance = 1.0,
		WellShopSpawnChance = 1.0,
		WellShopRequirements =
		{
			-- None
		},
		ForceSecretDoor = true,
		ForceChallengeSwitch = true,
		--HealthGateRequirements = {},
		StartUnthreadedEvents =
		{
			{
				FunctionName = "AddResources",
				Args =
				{
					MetaPoints = 9999,
					Money = 9999,
					GiftPoints = 1,
					LockKeys = 10,
				},
			},
			{
				FunctionName = "AssignWeaponKits",
				Args =
				{

				},
			},
			{
				FunctionName = "SpawnAllLoot",
				Args =
				{
					StripInteractTextRequirements = true,
					RespawnAfterUse = true,
					WipeRecordsAfterUse = true,
				},
			},
			{
				FunctionName = "SpawnAllConsumables",
				Args =
				{
					ExcludeNames = { "StackUpgradeDrop", "WeaponUpgradeDrop", "BaseConsumable", "RandomLoot", "Tier1Consumable", "Tier2Consumable", "Tier3Consumable", "BoatUnlockDrop", "BiomeSkipDrop", "RandomMinorLootDrop", "ShopSkipDrop"},
					HideWorldTextOverride = false,
				},
			},
			{
				FunctionName = "CreateEnemySpawnButtons",
				Args =
				{
					SpawnButtonIds = { 410105, 410055, 410057, 410058, 410104, 410106, 410107, 410100, 410099, 410139, 410137, 410138, 410140, 410142, 410141 },
					Names = EnemiesBiome1,
					SpawnOnId = 410144,
					ExcludeNames = {  },
				},
			},
			{
				FunctionName = "CreateEnemySpawnButtons",
				Args =
				{
					SpawnButtonIds = { 410115, 410111, 410112, 410113, 410114, 410116, 410117, 410118, 410119, 410120, 410121, 410122, 410123, 410124, 410125, 410126, 410127, },
					Names = EnemiesBiome2,
					SpawnOnId = 410098,
					ExcludeNames = {  },
				},
			},
			{
				FunctionName = "CheckConversations",
				Args = {},
			},
			{
				FunctionName = "ShowMaterialText",
				Args =
				{
					Group = "MaterialExamples",
				},
			},
			{
				FunctionName = "StripInteractTextRequirements",
				Args =
				{
				},
			},
			{
				FunctionName = "ShowCombatUI",
				Args =
				{
				},
			},
			{
				FunctionName = "LiveFillInShopOptions",
				Args =
				{
				},
			},
			{
				FunctionName = "UnlockEntireCodex",
				Args =
				{
				},
			},
		},
	},


}

OverwriteTableKeys( RoomData, RoomSetData.Base )