ObjectiveData =
{
	-- most of this is auto-populated from WeaponData
	EXMove = { Description = "Objective_EXMove" },
	SuperMove = { Description = "Objective_SuperMove"},
	BuildSuper = { Description = "Objective_BuildMeter"},
	Mythmaker = { Description = "Objective_Mythmaker"},
	KillRequiredEnemies = { Description = "Objective_KillRequiredEnemies"},
	PickUpLoot = { Description = "Objective_PickUpLoot"},
	GiftPrompt = { Description = "Objective_GiveGift" },
	MetaPrompt = { Description = "Objective_MetaSpend" },
	ShopPrompt = { Description = "Objective_ShopSpend" },
	BedPrompt = { Description = "Objective_UseBed" },
	UnlockWeapon = { Description = "Objective_UnlockWeapon" },
	UnlockMetaUpgrade = { Description = "Objective_UnlockMetaUpgrade" },
	GiftRackPrompt = { Description = "Objective_UseGiftRack" },
	AdvancedTooltipPrompt = { Description = "Objective_AdvancedTooltip" },

	TimeChallenge = { Description = "Objective_TimeChallenge" },
	TimeChallengeValue = { Description = "ChallengeSwitch_Value", LuaKey = "RemainingSeconds", StartingLuaValue = "-" },
	TimeChallengeReward = { Description = "Objective_TimeChallengeReward" },

	SurvivalChallenge = { Description = "Objective_SurvivalTimer", LuaKey = "RemainingSeconds", StartingLuaValue = "-" },

	ModifiedRush = { Description = "Objective_ModifiedRush"},
	ModifiedRanged = { Description = "Objective_ModifiedRanged"},
	PerfectCharge = { Description = "Objective_PerfectCharge"}
}

ObjectiveSetData =
{
	-- turning these off temporarily
	--[[
	BasicTutorial =
	{
		RequiredRoom = "RoomOpening",
		RequiredMainWeapon = "SwordWeapon",
		Objectives =
		{
			{"SwordWeapon"},
			{"RushWeapon"},
			{"RangedWeapon"},
		},
		StartDelay = 3,
	},

	RoomStructureTutorial =
	{
		RequiredRoom = "RoomSimple01",
		RequiredEncounters = {"EnemyIntroFight01"},
		Objectives =
		{
			{"KillRequiredEnemies"},
			{"PickUpLoot"},
		},
		StartDelay = 30,
	},


	MythmakerTutorial =
	{
		RequiredFalseObjectiveTriggers = { "RoomStart" },
		RequiredEncounters = { "FirstMythPoint" },
		RequiredRoom = "RoomSimple03",
		Objectives =
		{
			{"Mythmaker"}
		},
	},

	LimitTutorial =
	{
		--RequiredFalseObjectiveTriggers = { "RoomStart" },
		RequiredEncounters = { "MeterIntroduction" },
		RequiredRoom = "RoomSimple03",
		Objectives =
		{
			{"BuildSuper", "EXMove", "SuperMove"}
		},
	},

	ModifierTutorial =
	{
		RequiredFalseObjectiveTriggers = { "RoomStart" },
		RequiredEncounters = { "ModifierIntroduction" },
		RequiredRoom = "RoomSimple03",
		Objectives =
		{
			{"ModifiedRush", "ModifiedRanged"}
		},
	},
	]]--

	SwordTutorial =
	{
		AllowRepeat = true,
		OverrideExistingObjective = false,
		RequiredFalseObjectiveTriggers = { "RoomStart" },
		RequiredMainWeapon = "SwordWeapon",
		Objectives =
		{
			{"SwordWeapon", "SwordParry"}
		},
	},

	ShieldTutorial =
	{
		AllowRepeat = true,
		OverrideExistingObjective = false,
		RequiredFalseObjectiveTriggers = { "RoomStart" },
		RequiredMainWeapon = "ShieldWeapon",
		Objectives =
		{
			{"ShieldWeapon", "ShieldWeaponRush", "ShieldThrow"}
		},
	},

	SpearTutorial =
	{
		AllowRepeat = true,
		OverrideExistingObjective = false,
		RequiredFalseObjectiveTriggers = { "RoomStart" },
		RequiredMainWeapon = "SpearWeapon",
		Objectives =
		{
			{"SpearWeapon", "SpearWeaponSpin", "SpearWeaponThrow"}
		},
	},

	BowTutorial =
	{
		AllowRepeat = true,
		OverrideExistingObjective = false,
		RequiredFalseObjectiveTriggers = { "RoomStart" },
		RequiredMainWeapon = "BowWeapon",
		Objectives =
		{
			{"BowWeapon", "BowSplitShot", "PerfectCharge"}
		},
	},

	MonsterTutorial =
	{
		AllowRepeat = true,
		OverrideExistingObjective = false,
		RequiredFalseObjectiveTriggers = { "RoomStart" },
		RequiredRoom = "RoomPreRun",
		RequiredMainWeapon = "MonsterWeapon",
		Objectives =
		{
			{"MonsterWeapon"}
		},
	},

	TimeChallenge =
	{
		AllowRepeat = true,
		ManualActivationOnly = true,
		Objectives =
		{
			{ "TimeChallenge" },
			{ "TimeChallengeReward" },
		},
	},

	SurvivalChallenge =
	{
		AllowRepeat = true,
		ManualActivationOnly = true,
		Objectives =
		{
			{ "SurvivalChallenge" }
		},
	},

	GiftPrompt =
	{
		AllowRepeat = false,
		RequiredRoom = "DeathArea",
		RequiredGiftPointsMin = 1,
		Objectives =
		{
			{ "GiftPrompt" }
		},
		StartDelay = 5.75,
	},

	AdvancedTooltipPrompt =
	{
		AllowRepeat = false,
		ManualActivationOnly = true,
		RequiredTraitCount = 3,
		Objectives =
		{
			{ "AdvancedTooltipPrompt" }
		},
	},

	MetaPrompt =
	{
		ManualActivationOnly = true,
		AllowRepeat = false,
		RequiredRoom = "DeathAreaBedroom",
		Objectives =
		{
			{ "MetaPrompt" }
		},
		StartDelay = 2.25,
	},

	BedPrompt =
	{
		ManualActivationOnly = true,
		AllowRepeat = false,
		RequiredTextLines = { "HadesFirstMeeting" },
		RequiredTrueFlags = { "AllowFlashback" },
		RequiredRoom = "DeathAreaBedroom",
		RequiredFalseTextLines = { "Flashback_Mother_01", },
		Objectives =
		{
			{ "BedPrompt" }
		},
		StartDelay = 2.25,
	},
	--[[ShopPrompt =
	{
		AllowRepeat = false,
		RequiredRoom = "A_Shop01",
		Objectives =
		{
			{ "ShopPrompt" }
		},
		StartDelay = 3,
	},]]--

	UnlockWeapon =
	{
		AllowRepeat = false,
		PriorityLevel = 1,
		RequiredRoom = "RoomPreRun",
		RequiredLockKeysMin = 1,
		Objectives =
		{
			{ "UnlockWeapon" }
		},
	},

	GiftRackPrompt =
	{
		AllowRepeat = false,
		PriorityLevel = 2,
		OverrideExistingObjective = false,
		RequiredRoom = "RoomPreRun",
		RequiredNoEquipedGiftTrait = 1,
		RequireNewTraits = true,
		Objectives =
		{
			{ "GiftRackPrompt" }
		},
	},

	UnlockMetaUpgrade =
	{
		ManualActivationOnly = true,
		AllowRepeat = false,
		Objectives =
		{
			{ "UnlockMetaUpgrade" }
		},
	},
}

