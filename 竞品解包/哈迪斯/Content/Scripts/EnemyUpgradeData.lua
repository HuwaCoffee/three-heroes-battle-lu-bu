EnemyUpgradeData =
{
	EnemyDeathBombUpgrade =
	{
		ScreenPanel = "Harder",
		TreasureValue = 1,
		HideFromNameplate = true,
		MythPointMultiplier = 2.0,
		AddEnemyOnDeathWeapons =
		{
			{
				Weapon = "EnemyDeathWeapon"
			}
		},
	},

	HeroRegen =
	{
		ScreenPanel = "Easier",
		MetaPointMultiplier = -1.0,
		PropertyChanges =
		{

		},
	},

	EnemySpeedReduction =
	{
		ScreenPanel = "Easier",
		MythPointAddition = -1.0,
		PropertyChanges =
		{
			{
				LuaProperty = "SpeedMin",
				ChangeValue = 0.5,
				ChangeType = "Multiply",
			},
			{
				LuaProperty = "SpeedMax",
				ChangeValue = 0.5,
				ChangeType = "Multiply",
			},
		},
	},

	EnemyVolumeReduction =
	{
		ScreenPanel = "Easier",
		MoneyMultiplier = -1.0,
		SpawnMultiplier = 0.5,
		PropertyChanges =
		{

		},
	},

	SampleUpgrade8 =
	{
		ScreenPanel = "Different",
		PropertyChanges =
		{

		},
	},

	SampleUpgrade9 =
	{
		ScreenPanel = "Different",
		PropertyChanges =
		{

		},
	},


	-- God Boon Devotion / Spurn Upgrades --

	ZeusUpgrade =
	{
		ScreenPanel = nil,
		UpgradeString = "LtUpgrade_Zeus",
		AddSpecialWeapons = { ContinuousWeapon = "EnemyZeusWeapon" },
		LieutenantsOnly = true,
		Hidden = true,
		PropertyChanges = { },
	},

	ArtemisUpgrade =
	{
		ScreenPanel = nil,
		UpgradeString = "LtUpgrade_Artemis",
		LieutenantsOnly = true,
		Hidden = true,
		AddSpecialWeapons = { ContinuousWeapon = "EnemyArtemisWeapon" },
		PropertyChanges = { },
	},

	AresUpgrade =
	{
		ScreenPanel = nil,
		UpgradeString = "LtUpgrade_Ares",
		LieutenantsOnly = true,
		Hidden = true,
		AddSpecialWeapons = { ContinuousWeapon = "EnemyAresWeapon" },
		PropertyChanges = {	},
	},

	DemeterUpgrade =
	{
		ScreenPanel = nil,
		UpgradeString = "LtUpgrade_Demeter",
		LieutenantsOnly = true,
		Hidden = true,
		AddSpecialWeapons = { },
		PropertyChanges = {	},
	},

	HadesUpgrade =
	{
		ScreenPanel = nil,
		UpgradeString = "LtUpgrade_Hades",
		LieutenantsOnly = true,
		Hidden = true,
		AddSpecialWeapons = { ContinuousWeapon = "Terrify" },
		PropertyChanges = { },
	},

	AthenaUpgrade =
	{
		ScreenPanel = nil,
		UpgradeString = "LtUpgrade_Athena",
		LieutenantsOnly = true,
		Hidden = true,
		AddSpecialWeapons = { ContinuousWeapon = "EnemyAthenaWeapon" },
		PropertyChanges = {	},
	},

	AphroditeUpgrade =
	{
		ScreenPanel = nil,
		UpgradeString = "LtUpgrade_Aphrodite",
		LieutenantsOnly = true,
		Hidden = true,
		AddSpecialWeapons = { ContinuousWeapon = "EnemyAphroditeWeapon" },
		PropertyChanges = {	},
	},

	DionysusUpgrade =
	{
		ScreenPanel = nil,
		UpgradeString = "LtUpgrade_Dionysus",
		LieutenantsOnly = true,
		Hidden = true,
		AddSpecialWeapons = { ContinuousWeapon = "DionysusEnemyWeapon" },
		PropertyChanges = {	},
	},

	PoseidonUpgrade =
	{
		ScreenPanel = nil,
		UpgradeString = "LtUpgrade_Poseidon",
		LieutenantsOnly = true,
		Hidden = true,
		AddSpecialWeapons = { ContinuousWeapon = "EnemyPoseidonWeapon" },
		PropertyChanges = {	},
	},
}

GlobalTextLines = GlobalTextLines or {}

GlobalVoiceLines = GlobalVoiceLines or {}
GlobalVoiceLines.ChallengeSwitchActivatedLines =
{
	{
		RandomRemaining = true,
		PreLineWait = 0.55,
		SuccessiveChanceToPlayAll = 0.66,

		-- Whatever, let's try it.
		{ Cue = "/VO/ZagreusHome_0052" },
		-- Sure, why not.
		{ Cue = "/VO/ZagreusHome_0053" },
		-- How bad could it be?
		{ Cue = "/VO/ZagreusHome_0054" },
		-- Eh, might as well.
		{ Cue = "/VO/ZagreusHome_0055" },
		-- I'll take what's mine.
		{ Cue = "/VO/ZagreusField_0213" },
		-- Open up.
		{ Cue = "/VO/ZagreusField_0214" },
	},
	{
		RandomRemaining = true,
		PreLineWait = 3.5,
		SuccessiveChanceToPlayAll = 0.66,

		-- You lot, huh?
		{ Cue = "/VO/ZagreusField_0215", PreLineWait = 4.9, },
		-- Come and get it.
		{ Cue = "/VO/ZagreusField_0217" },
		-- Let's make this quick.
		{ Cue = "/VO/ZagreusField_0218" },
		-- No time to lose.
		{ Cue = "/VO/ZagreusField_0219" },
	}
}
