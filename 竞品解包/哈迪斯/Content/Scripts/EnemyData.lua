UnitSetData.Enemies =
{
	-- Top-level inheritance
	IsNeutral =
	{
		TriggersOnDamageEffects = false,
		TriggersOnHitEffects = true,
		SkipModifiers = true,
		DropItemsOnDeath = false,
		ContributesSuperHeal = false,
		BlocksLootInteraction = false,
		SimulationSlowOnHit = false,
		AggroMinimumDistance = 500,
	},

	BaseVulnerableEnemy =
	{
		HitInvulnerableText = "Combat_Invulnerable",
		TriggersOnDamageEffects = true,
		TriggersOnHitEffects = true,
		ContributesSuperHeal = true,
		DropItemsOnDeath  = true,
		BlocksLootInteraction = true,
		SimulationSlowOnHit = true,
		RequiredKill = true,
		AggroIfLastAlive = true,
		AggroMinimumDistance = 500,
		AIAggroRange = 500,

		HealthBufferedGripBonus = 0,

		AggroReactionTimeMin = 0.05,
		AggroReactionTimeMax = 0.25,
		PreSpawnAggroReactionTimeMin = 0.5,
		PreSpawnAggroReactionTimeMax = 2.0,
		NoTargetWanderDuration = 1.0,
		NoTargetWanderDistance = 200,

		MoneyDropOnDeath =
		{
			Chance = 0.7,
			MinParcels = 1,
			MaxParcels = 1,
			MinValue = 1,
			MaxValue = 1,
			ValuePerDifficulty = 0.33,
			ValuePerDifficultyMaxValueVariance = 1.3,
		},

		Outline =
		{
			R = 128,
			G = 255,
			B = 50,
			Opacity = 0.8,
			Thickness = 1,
			Threshold = 0.75,
		},
	},

	-- WRETCH THUG
	BaseThug =
	{
		PreferredSpawnPoint = "EnemyPointMelee",
		HealthBarOffsetY = -230,

		Groups = { "GroundEnemies" },
		IsAggroedSound = "/SFX/Enemy Sounds/HeavyMelee/EmoteAlerted",
		Binks =
		{
			"EnemyWretchThugAttack_Bink",
			"EnemyWretchThugDeathVFX_Bink",
			"EnemyWretchThugIdle_Bink",
			"EnemyWretchThugOnHit_Bink",
			"EnemyWretchThugStart_Bink",
			"EnemyWretchThugWalk_Bink"
		},

		AIOptions =
		{
			AggroAI,
		},
		AIAggroRange = 900,

		AmmoDropOnDeath =
		{
			Chance = 1.0,
			MinAmmo = 1,
			MaxAmmo = 1,
		},

		EnemySightedVoiceLines =
		{
			BreakIfPlayed = true,
			RandomRemaining = true,
			RequiredFalseEncounters = { "DevotionTest", },
			CooldownName = "CombatBeginsLinesPlayedRecently",
			CooldownTime = 60,
			SuccessiveChanceToPlay = 0.33,

			-- Wretches.
			{ Cue = "/VO/ZagreusField_0840", RequiredPlayed = { "/VO/ZagreusField_0841" } },
			-- Wretches!
			{ Cue = "/VO/ZagreusField_0841" },
			-- More Wretches!
			{ Cue = "/VO/ZagreusField_0842", RequiredPlayed = { "/VO/ZagreusField_0841" } },
			-- More Wretches?
			{ Cue = "/VO/ZagreusField_0843", RequiredPlayed = { "/VO/ZagreusField_0841" } },
		},
	},

	HeavyMelee =
	{
		InheritFrom = { "BaseVulnerableEnemy", "BaseThug" },
		GenusName = "HeavyMelee",

		Material = "Bone",

		PreAttackSound = "/SFX/Enemy Sounds/HeavyMelee/EmoteCharging",

		PreAttackAnimation = "EnemyWretchThugAttackCharge",
		PreAttackDuration = 0.4,
		PreFireAnimation = "EnemyWretchThugAttackCharge",
		PreFireDuration = 0.13,
		FireAnimation = "EnemyWretchThugAttackFire",
		FireDuration = 0.9,
		PostAttackAnimation = "EnemyWretchThugIdle",
		PostAttackDuration = 1.5,
		PreAttackCancelSound = "/Leftovers/SFX/ImpRef02_GoDown",
		PreAttackEndShake = true,
		PreAttackEndShakeSound = "/Leftovers/SFX/SprintChargeUp",

		AIAttackDistance = 200,
		AIBufferDistance = 150,
		AIAimLineDuringCharge = true,
		AITrackTargetDuringCharge = false,
		AIRequireUnitLineOfSight = true,

		WeaponOptions =
		{
			"HeavyMelee",
		},

		GeneratorData =
		{
			DifficultyRating = 7,
			BlockEnemyTypes = {"HeavyMeleeElite"}
		},
	},

	HeavyMeleeElite =
	{
		InheritFrom = { "BaseVulnerableEnemy", "BaseThug", "HeavyMelee" },

		EliteIcon = true,
		HealthBuffer = 325,

		PostAttackDuration = 0.5,

		IsAggroedSound = "/SFX/Enemy Sounds/HeavyMelee/EmoteTaunting",

		WeaponOptions =
		{
			"HeavyMelee",
		},

		GeneratorData =
		{
			DifficultyRating = 16,
			BlockEnemyTypes = {"HeavyMelee"}
			--MaxCount = 3,
		},

		Outline =
		{
			R = 128,
			G = 255,
			B = 50,
			Opacity = 0.8,
			Thickness = 4,
			Threshold = 0.85,
		},

		RequiredMinBiomeDepth = 3,
	},

	--[[HeavyLunger =
	{
		InheritFrom = { "BaseVulnerableEnemy", "BaseThug" },

		RequiredIntroEncounter = "HeavyLungerIntro",
		Color = { 155, 255, 255, 255 },

		Material = "Bone",
		HealthBarOffsetY = -225,

		PreAttackSound = "/Leftovers/SFX/ImpRef02_Bumped",

		PreAttackAnimation = "EnemyWretchThugAttackCharge",
		PreAttackDuration = 0.4,
		PreAttackEndShake = true,
		PreAttackEndShakeSound = "/Leftovers/SFX/CurSprint",
		PreFireAnimation = "EnemyWretchThugAttackCharge",
		PreFireDuration = 0.13,
		FireAnimation = "EnemyWretchThugAttackFire",
		FireDuration = 0.3,
		PostAttackAnimation = "EnemyWretchThugIdle",
		PostAttackDuration = 2.0,
		PreAttackCancelAnimation = "null",
		PreAttackCancelDuration = 0.6,
		PreAttackCancelSound = "/Leftovers/SFX/ImpRef02_GoDown",

		AIAttackDistance = 650,
		AIBufferDistance = 400,
		AIRequireUnitLineOfSight = true,
		AIAimLineDuringCharge = false,
		AITrackTargetDuringCharge = false,
		AIAimLineDuringCharge = true,

		WeaponOptions =
		{
			"HeavyLunger",
		},

		GeneratorData =
		{
			DifficultyRating = 10,
		},
	},

	Berserker =
	{
		InheritFrom = { "BaseThug" },
		PreferredSpawnPoint = "EnemyPointMelee",
		RequiredIntroEncounter = "BerserkIntro",
		Color = { 255, 85, 85, 255 },

		PreAttackAnimation = "EnemyWretchThugAttackCharge",
		PreFireAnimation = "EnemyWretchThugAttackCharge",
		FireAnimation = "EnemyWretchThugAttackFire",
		PostAttackAnimation = "EnemyWretchThugIdle",
		PreAttackDuration = 1.25,
		PreFireDuration = 0.13,
		FireDuration = 0.3,
		PostAttackCooldown = 3.0,
		PreAttackEndShake = true,

		AIFireTicksMin = 6,
		AIFireTicksMax = 10,
		AIFireTicksCooldown = 0.4,
		AIAngleTowardsPlayerWhileFiring = true,
		AIAttackDistance = 550,
		AIAimLineDuringCharge = true,
		AITrackTargetDuringCharge = false,
		AIRequireUnitLineOfSight = true,

		WeaponOptions =
		{
			"BerserkMeleeWeapon",
		},

		GeneratorData =
		{
			DifficultyRating = 15,
			--MaxCount = 3,
		},
	},]]

	-- WRETCH SWARMER
	BaseSwarmer =
	{
		PreferredSpawnPoint = "EnemyPointMelee",
		Groups = { "FlyingEnemies" },
		IsAggroedSound = "/SFX/Enemy Sounds/Swarmer/EmoteAlerted",
		Material = "Bone",

		PreAttackSound = "/SFX/Enemy Sounds/Swarmer/EmoteCharging",

		HealthBarOffsetY = -100,

		PreAttackEndShake = true,
		PreAttackFlashSound = "/Leftovers/SFX/AuraOnLoud",
		AggroAnimation = "EnemyWretchSwarmerAlert",
		PreAttackAnimation = "EnemyWretchSwarmerAttackCharge",
		FireAnimation = "EnemyWretchSwarmerAttackFire",
		PostAttackAnimation = "EnemyWretchSwarmerPostAttack",

		AggroDuration = 0.5,

		AIOptions =
		{
			AggroAI,
		},

		AmmoDropOnDeath =
		{
			Chance = 0.1,
			MinAmmo = 1,
			MaxAmmo = 1,
		},

		DeathForce = 1100,

		EnemySightedVoiceLines =
		{
			BreakIfPlayed = true,
			RandomRemaining = true,
			RequiredFalseEncounters = { "DevotionTest", },
			CooldownName = "CombatBeginsLinesPlayedRecently",
			CooldownTime = 60,
			SuccessiveChanceToPlay = 0.33,

			-- Numbskulls.
			{ Cue = "/VO/ZagreusField_0856", RequiredPlayed = { "/VO/ZagreusField_0857" } },
			-- Numbskulls!
			{ Cue = "/VO/ZagreusField_0857" },
			-- More Numbskulls!
			{ Cue = "/VO/ZagreusField_0858", RequiredPlayed = { "/VO/ZagreusField_0857" } },
			-- More Numbskulls?
			{ Cue = "/VO/ZagreusField_0859", RequiredPlayed = { "/VO/ZagreusField_0857" } },
		},
	},

	Swarmer =
	{
		InheritFrom = { "BaseVulnerableEnemy", "BaseSwarmer" },
		GenusName = "Swarmer",

		PreAttackDuration = 0.5,
		FireDuration = 0.5,
		PostAttackDuration = 0.5,

		AIAggroRange = 725,
		AIAttackDistance = 350,
		AIBufferDistance = 550,
		RetreatAfterAttack = true,

		AIRequireProjectileLineOfSight = true,
		AIRequireUnitLineOfSight = true,
		AILineOfSightBuffer = 80,
		AILineOfSighEndBuffer = 32,
		AIAngleTowardsPlayerWhileFiring = false,
		AIAimLineDuringCharge = false,
		AITrackTargetDuringCharge = false,

		WeaponOptions =
		{
			"SwarmerMelee",
		},

		GeneratorData =
		{
			DifficultyRating = 3,
			BlockEnemyTypes = {"SwarmerElite"}
		},

		MoneyDropOnDeath =
		{
			Chance = 0.25,
			MinParcels = 1,
			MaxParcels = 1,
			MinValue = 1,
			MaxValue = 1,
			ValuePerDifficulty = 0.33,
			ValuePerDifficultyMaxValueVariance = 1.3,
		},
	},

	SwarmerElite =
	{
		InheritFrom = { "Swarmer" },
		EliteIcon = true,
		HealthBuffer = 50,

		RequiredMinBiomeDepth = 3,

		PreAttackDuration = 0.5,
		FireDuration = 0.5,
		PostAttackDuration = 0.4,

		RetreatAfterAttack = false,

		Outline =
		{
			R = 128,
			G = 255,
			B = 50,
			Opacity = 0.8,
			Thickness = 0.75,
			Threshold = 0.65,
		},

		GeneratorData =
		{
			DifficultyRating = 7,
			BlockEnemyTypes = {"Swarmer"}
		},


		MoneyDropOnDeath =
		{
			Chance = 0.4,
			MinParcels = 1,
			MaxParcels = 1,
			MinValue = 1,
			MaxValue = 1,
			ValuePerDifficulty = 0.33,
			ValuePerDifficultyMaxValueVariance = 1.3,
		},
	},

	--[[SwarmerSelfDestruct =
	{
		InheritFrom = { "BaseVulnerableEnemy", "BaseSwarmer" },

		Color = { 255, 55, 55, 255 },

		BlockSelfDamageNumbers = true,

		PreFireAnimation = "EnemyWretchSwarmerAttackCharge",
		PreFireDuration = 0.5,

		AIAimLineDuringCharge = false,
		--AttackWarningAnimation = "LobWarningDecal",
		--AttackWarningAnimationRadius = 240,
		--AttackWarningAtTargetLocation = true,

		AIAggroRange = 725,
		AIAttackDistance = 200,
		AIBufferDistance = 250,

		WeaponOptions =
		{
			"SwarmerSelfDestruct",
		},

		GeneratorData =
		{
			DifficultyRating = 8,
		},
	},]]

	-- WRETCH GLUTTON
	BaseGlutton =
	{
		PreferredSpawnPoint = "EnemyPointMelee",
		Groups = { "GroundEnemies" },
		Binks =
		{
			"EnemyWretchGluttonAttack_Bink",
			"EnemyWretchGluttonDeathVFX_Bink",
			"EnemyWretchGluttonIdle_Bink",
			"EnemyWretchGluttonOnHit_Bink",
		},
		Material = "Organic",

		DeathForce = 1400,

		HealthBarOffsetY = -220,

		AIOptions =
		{
			AggroAI,
		},

		AmmoDropOnDeath =
		{
		  Chance = 1.0,
		  MinAmmo = 1,
		  MaxAmmo = 2,
		},

		EnemySightedVoiceLines =
		{
			BreakIfPlayed = true,
			RandomRemaining = true,
			RequiredFalseEncounters = { "DevotionTest", },
			CooldownName = "CombatBeginsLinesPlayedRecently",
			CooldownTime = 60,
			SuccessiveChanceToPlay = 0.33,

			-- Louts.
			{ Cue = "/VO/ZagreusField_0844", RequiredPlayed = { "/VO/ZagreusField_0845" } },
			-- Louts!
			{ Cue = "/VO/ZagreusField_0845" },
			-- More Louts!
			{ Cue = "/VO/ZagreusField_0846", RequiredPlayed = { "/VO/ZagreusField_0845" } },
			-- More Louts?
			{ Cue = "/VO/ZagreusField_0847", RequiredPlayed = { "/VO/ZagreusField_0845" } },
		},
	},

	PunchingBagUnit =
	{
		InheritFrom = { "BaseVulnerableEnemy", "BaseGlutton" },
		GenusName = "PunchingBagUnit",
		RequiredIntroEncounter = "PunchingBagIntro",

		PreAttackSound = "/SFX/Enemy Sounds/PunchingBag/EmoteCharging",
		PreAttackFlashSound = "/Leftovers/SFX/AuraOnLoud",
		PreAttackEndShake = true,
		-- PreAttackEndShakeSound = "/Leftovers/SFX/AuraOnLoud",
		PreAttackAnimation = "EnemyWretchGluttonAttackCharge",
		PreAttackWaitForAnimation = true,
		PostAttackDuration = 1.1,
		PreFireDuration = 0.13,
		FireAnimation = "EnemyWretchGluttonAttackFire",
		FireDuration = 0.5,
		PostAttackAnimation = "EnemyWretchGluttonIdle",
		PreAttackEndShake = true,
		PreAttackEndShakeSound = "/Leftovers/SFX/SprintChargeUp",
		IsAggroedSound = "/SFX/Enemy Sounds/PunchingBag/EmoteAlerted",

		AIAggroRange = 750,
		AIWanderDistance = 300,

		AIAngleTowardsPlayerWhileFiring = false,
		AIAttackDistance = 600,
		AIBufferDistance = 100,
		AIMoveWithinRangeTimeoutMin = 6.0,
		AIMoveWithinRangeTimeoutMax = 10.0,

		AILineOfSightBuffer = 85,
		AIRequireUnitLineOfSight = true,

		WeaponOptions =
		{
			"PunchingBagUnitWeapon",
		},
		--[[
		CollisionReaction =
		{
			FireFromSelf = true,
			Weapon = "GluttonObstacleStun",
			MinVelocity = 1500
		},
		]]

		GeneratorData =
		{
			DifficultyRating = 20,
			BlockEnemyTypes = {"PunchingBagUnitElite"}
		},
	},

	PunchingBagUnitElite =
	{
		InheritFrom = { "BaseVulnerableEnemy", "BaseGlutton", "PunchingBagUnit" },

		EliteIcon = true,
		HealthBuffer = 300,

		HealthBarOffsetY = -200,

		IsAggroedSound = "/SFX/Enemy Sounds/PunchingBag/EmoteTaunting",

		PostAttackDuration = 0.4,

		GeneratorData =
		{
			DifficultyRating = 40,
			BlockEnemyTypes = {"PunchingBagUnit"}
		},

		Outline =
		{
			R = 128,
			G = 255,
			B = 50,
			Opacity = 0.8,
			Thickness = 4,
			Threshold = 0.65,
		},

		RequiredMinBiomeDepth = 3,
	},

	-- WRETCH THIEF
	BaseThief =
	{
		PreferredSpawnPoint = "EnemyPointMelee",
		Material = "Stone",
		Groups = { "GroundEnemies" },
		Binks =
		{
			"EnemyWretchThiefFidget_Bink",
			"EnemyWretchThiefOnHit_Bink",
			"EnemyWretchThiefThrow_Bink",
			"EnemyWretchThiefWalk_Bink"
		},

		DeathForce = 1100,

		AmmoDropOnDeath =
		{
		  Chance = 1.0,
		  MinAmmo = 1,
		  MaxAmmo = 1,
		},

		EnemySightedVoiceLines =
		{
			BreakIfPlayed = true,
			RandomRemaining = true,
			RequiredFalseEncounters = { "DevotionTest", },
			CooldownName = "CombatBeginsLinesPlayedRecently",
			CooldownTime = 60,
			SuccessiveChanceToPlay = 0.33,

			-- Pests.
			{ Cue = "/VO/ZagreusField_0864", RequiredPlayed = { "/VO/ZagreusField_0865" } },
			-- Pests!
			{ Cue = "/VO/ZagreusField_0865" },
			-- More Pests!
			{ Cue = "/VO/ZagreusField_0866", RequiredPlayed = { "/VO/ZagreusField_0865" } },
			-- More Pests?
			{ Cue = "/VO/ZagreusField_0867", RequiredPlayed = { "/VO/ZagreusField_0865" } },
		},
	},

	ThiefMineLayer =
	{
		InheritFrom = { "BaseVulnerableEnemy", "BaseThief" },
		RequiredMinCompletedRuns = 2,

		RequiredIntroEncounter = "ThiefMineLayerIntro",

		HealthBarOffsetY = -135,

		FuseSpawnsOnDeath = true,
		FuseSpawnsInterval = 0.3,

		PreAttackSound = "/SFX/Enemy Sounds/ThiefMineLayer/EmoteCharging",
		IsAggroedSound = "/SFX/Enemy Sounds/ThiefMineLayer/EmoteAlerted",

		DefaultAIData =
		{
			DeepInheritance = true,

			BlendWithNames = { "Breakable", "BreakableAsphodel", "BreakableHighValue" },
			BlendMinDistance = 800,
			BlendMaxDistance = 2000,
			MoveSuccessDistance = 70,
			AIWanderDistanceMin = 300,
			AIWanderDistance = 600,
			AIRetreatDistance = 450,
			BlendInTime = 0.5,
			BlendTimeoutMin = 10.0,
			BlendTimeoutMax = 15.0,
			AttackWhileMovingIntervalMin = 1.75,
			AttackWhileMovingIntervalMax = 2.75,
			MaxActiveSpawns = 7,
			PreLayDropAnimation = "EnemyWretchThiefThrowCharge",
			LayDropAnimation = "EnemyWretchThiefThrowFire",

			PreAttackEndShake = true,
			PreAttackEndShakeSound = "/Leftovers/SFX/CroneSlowHiss",
			PreAttackDuration = 0.1,
			PostAttackDuration = 0.1,

			DropName = "BloodMine",
			SpawnDropAsUnit = true,
			DropOffsetZ = 100,
			DropUpwardForce = 500,
			DropScaleInDuration = 0.01,
		},

		AIOptions =
		{
			BlendInAI,
		},

		GeneratorData =
		{
			DifficultyRating = 5,
			BlockSolo = true,
			BlockEnemyTypes = {"ThiefMineLayerElite"}
		},
	},

	ThiefMineLayerElite =
	{
		InheritFrom = { "ThiefMineLayer" },

		EliteIcon = true,
		HealthBuffer = 90,

		IsAggroedSound = "/SFX/Enemy Sounds/ThiefMineLayer/EmoteStealing",

		DefaultAIData =
		{
			DeepInheritance = true,

			BlendWithNames = { },
			BlendMinDistance = 0,
			BlendMaxDistance = 0,
			BlendInTime = 0,
			BlendTimeoutMin = 0,
			BlendTimeoutMax = 0,
			MaxActiveSpawns = 8,

			AIWanderDistanceMin = 150,
			AIWanderDistance = 300,

			AttackWhileMovingIntervalMin = 1.4,
			AttackWhileMovingIntervalMax = 1.7,
		},

		GeneratorData =
		{
			DifficultyRating = 15,
			BlockEnemyTypes = {"ThiefMineLayer"}
		},

		Outline =
		{
			R = 128,
			G = 255,
			B = 50,
			Opacity = 0.8,
			Thickness = 1,
			Threshold = 0.75,
		},

		RequiredMinBiomeDepth = 3,
	},

	--[[
	ThiefArmorer =
	{
		InheritFrom = { "BaseVulnerableEnemy", "BaseThief" },
		PreferredSpawnPoint = "EnemyPointSupport",
		Color = { 0, 0, 0, 255 },

		PreAttackEndShake = true,
		PreAttackEndShakeSound = "/Leftovers/SFX/CroneSlowHiss",
		PreAttackDuration = 5.0,
		PostAttackDuration = 0.1,

		AIAttackDistance = 300,
		AIBufferDistance = 400,
		AIRetreatDistance = 350,
		AIMaxDistanceFromPlayer = 700,
		AIMoveWithinRangeTimeout = 5.0,
		MaxActiveSpawns = 5,
		DestroySpawnsOnDeath = false,
		DestroySpawnsInterval = 0.3,

		DropName = "EnemyHealthBuffer",
		SpawnDropAsConsumable = true,

		AIOptions =
		{
			GardenerAI,
		},

		LastEnemyDataOverrides =
		{
			AIRetreatDistance = 0,
			AIMaxDistanceFromPlayer = 300,
		},

		GeneratorData =
		{
			DifficultyRating = 5,
			BlockSolo = true,
		},
	},

	TreasureImp =
	{
		InheritFrom = { "BaseVulnerableEnemy", "BaseThief" },
		RequiredFalseFlags = { "KioskMode" },

		BlocksLootInteraction = false,
		RequiredKill = false,

		AmmoCountRequirement = 6,
		SpawnChanceOnAmmoDrop = 0.25,

		Color = { 255, 255, 10, 255 },

		WeaponOptions =
		{
		},
		AIOptions =
		{
			TreasureAI,
		},
		AILifeDuration = 20,
		AIWanderDistance = 800,
		AIBufferDistance = 500,
		AIRetreatDistance = 350,

		AIPickupType = "AmmoPack",
		AIPickupTime = 1.0,

		AmmoDropOnDeath =
		{
			Chance = 1.0,
			MinAmmo = 3,
			MaxAmmo = 3,
		},

		MoneyDropOnDeath =
		{
			Chance = 1.0,
			MinParcels = 8,
			MaxParcels = 10,
			ValueMultiplier = 1.0,
		},

		MoneyDropOnHit =
		{
			Chance = 0.35,
			MinParcels = 1,
			MaxParcels = 2,
			ValueMultiplier = 1.0,
		},
	},]]

	-- WRETCH CASTER
	BaseCaster =
	{
		PreferredSpawnPoint = "EnemyPointRanged",
		Groups = { "FlyingEnemies" },
		Binks =
		{
			"EnemyWretchCasterAttack_Bink",
			"EnemyWretchCasterAttackAlt_Bink",
			"EnemyWretchCasterDeathVFX_Bink",
			"EnemyWretchCasterIdle_Bink",
			"EnemyWretchCasterMove_Bink",
			"EnemyWretchCasterOnHit_Bink",
			"EnemyWretchCasterStart_Bink",
			"EnemyWretchCasterStop_Bink"
		},

		IsAggroedSound = "/SFX/Enemy Sounds/Caster/EmoteAlerted",
		Material = "Organic",

		PreAttackSound = "/SFX/Enemy Sounds/Caster/EmoteCharging",

		DeathForce = 900,

		HealthBarOffsetY = -180,

		PreAttackEndShake = true,

		PreAttackAnimation = "EnemyWretchCasterAttackCharge",
		PostAttackAnimation = "EnemyWretchCasterAttackFire",

		PreAttackDuration = 0.5,
		PostAttackDuration = 0.5,
		TakeCoverDuration = 2.5,
		CoverHugDistance = 150,
		AIAggroRange = 2000,
		AIAttackDistance = 1200,
		AIMoveWithinRangeTimeoutMin = 2.0,
		AIMoveWithinRangeTimeoutMax = 4.0,

		AIOptions =
		{
			AggroAI,
		},
		PostAggroAI = HideAndPeekAI,

		AmmoDropOnDeath =
		{
			Chance = 0.7,
			MinAmmo = 1,
			MaxAmmo = 1,
		},

		EnemySightedVoiceLines =
		{
			BreakIfPlayed = true,
			RandomRemaining = true,
			RequiredFalseEncounters = { "DevotionTest", },
			CooldownName = "CombatBeginsLinesPlayedRecently",
			CooldownTime = 60,
			SuccessiveChanceToPlay = 0.33,

			-- Witches.
			{ Cue = "/VO/ZagreusField_0848", RequiredPlayed = { "/VO/ZagreusField_0849" } },
			-- Witches!
			{ Cue = "/VO/ZagreusField_0849" },
			-- More Witches!
			{ Cue = "/VO/ZagreusField_0850", RequiredPlayed = { "/VO/ZagreusField_0849" } },
			-- More Witches?
			{ Cue = "/VO/ZagreusField_0851", RequiredPlayed = { "/VO/ZagreusField_0849" } },
		},
	},

	LightRanged =
	{
		InheritFrom = { "BaseCaster", "BaseVulnerableEnemy" },
		GenusName = "LightRanged",

		AIRequireProjectileLineOfSight = true,
		AILineOfSightBuffer = 80,
		AIAngleTowardsPlayerWhileFiring = false,
		AIAimLineDuringCharge = true,
		AITrackTargetDuringCharge = false,

		WeaponOptions =
		{
			"LightRangedWeapon",
		},

		GeneratorData =
		{
			DifficultyRating = 5,
			BlockEnemyTypes = {"LightRangedElite"}
		},
	},

	LightRangedElite =
	{
		InheritFrom = { "LightRanged", "BaseCaster", "BaseVulnerableEnemy" },

		EliteIcon = true,

		HealthBuffer = 100,

		PreAttackDuration = 0.25,
		PostAttackDuration = 0.50,
		TakeCoverDuration = 1.0,

		AIFireTicksMin = 3,
		AIFireTicksMax = 3,
		AIFireTicksCooldown = 0.15,

		AIMoveWithinRangeTimeoutMin = 1.0,
		AIMoveWithinRangeTimeoutMax = 1.5,

		IsAggroedSound = "/SFX/Enemy Sounds/Caster/EmoteTaunting",

		PreAttackAnimation = "EnemyWretchCasterAttackAltCharge",
		PostAttackAnimation = "EnemyWretchCasterAttackAltFire",

		WeaponOptions =
		{
			"LightRangedWeaponElite",
		},

		GeneratorData =
		{
			DifficultyRating = 15,
			BlockEnemyTypes = {"LightRanged"}
		},

		Outline =
		{
			R = 128,
			G = 255,
			B = 50,
			Opacity = 0.8,
			Thickness = 4.5,
			Threshold = 0.65,
		},

		RequiredMinBiomeDepth = 3,
	},

	SpreadShotUnit =
	{
		InheritFrom = { "LightRanged", "BaseVulnerableEnemy" },
		GenusName = "SpreadShotUnit",

		AIRequireProjectileLineOfSight = true,
		AILineOfSightBuffer = 160,
		AIAngleTowardsPlayerWhileFiring = false,

		PreAttackDuration = 0.25,
		PostAttackDuration = 1.0,

		MaxAttackers = 2,

		SurroundDistance = 800,
		StandOffTime = 0.5,
		PostAggroAI = SurroundAI,

		WeaponOptions =
		{
			"SpreadShotWeapon",
		},

		GeneratorData =
		{
			DifficultyRating = 10,
			BlockEnemyTypes = {"SpreadShotUnitElite"},
		},
	},

	SpreadShotUnitElite =
	{
		InheritFrom = { "SpreadShotUnit" },
		EliteIcon = true,

		PostAttackDuration = 0.5,

		HealthBuffer = 150,

		AIFireTicksMin = 3,
		AIFireTicksMax = 3,
		AIFireTicksCooldown = 0.3,

		PostAttackDuration = 0.3,
		PostAttackCooldown = 1.5,

		AIMoveWithinRangeTimeoutMin = 1.0,
		AIMoveWithinRangeTimeoutMax = 1.5,

		GeneratorData =
		{
			DifficultyRating = 20,
			BlockEnemyTypes = {"SpreadShotUnit"}
		},
		RequiredMinBiomeDepth = 2,
	},

	--[[Grenadier =
	{
		InheritFrom = { "BaseVulnerableEnemy", "BaseCaster" },

		RequiredIntroEncounter = "GrenadierIntro",

		PreAttackDuration = 0.1,

		AIFireTicksMin = 1,
		AIFireTicksMax = 1,
		--AIFireTicksCooldown = 0.2,
		AIAngleTowardsPlayerWhileFiring = true,
		AIAttackDistance = 1500,
		AIBufferDistance = 100,

		PreAttackAnimation = "EnemyWretchCasterAttackAltCharge",
		PostAttackAnimation = "EnemyWretchCasterAttackAltFire",

		PostAttackDuration = 1.5,
		TakeCoverDuration = 1.0,
		CoverHugDistance = 150,
		AIAggroRange = 1500,

		AIOptions =
		{
			AggroAI,
		},
		PostAggroAI = HideAndPeekAI,

		WeaponOptions =
		{
			"GrenadierWeapon",
		},

		GeneratorData =
		{
			DifficultyRating = 15,
			BlockSolo = true,
			MaxCount = 1,
		},
	},]]

	BaseCrystal =
	{
		PreferredSpawnPoint = "EnemyPointRanged",
		Groups = { "FlyingEnemies" },
		IsAggroedSound = "/SFX/Enemy Sounds/Caster/EmoteAlerted",
		Material = "Organic",

		PreAttackSound = "/SFX/Enemy Sounds/Caster/EmoteCharging",

		DeathForce = 900,

		HealthBarOffsetY = -235,

		PreAttackEndShake = true,

		AmmoDropOnDeath =
		{
			Chance = 0.7,
			MinAmmo = 1,
			MaxAmmo = 1,
		},

		EnemySightedVoiceLines =
		{
			BreakIfPlayed = true,
			RandomRemaining = true,
			RequiredFalseEncounters = { "DevotionTest", },
			CooldownName = "CombatBeginsLinesPlayedRecently",
			CooldownTime = 60,
			SuccessiveChanceToPlay = 0.33,

			-- Brimstones.
			{ Cue = "/VO/ZagreusField_0836", RequiredPlayed = { "/VO/ZagreusField_0837" } },
			-- Brimstones!
			{ Cue = "/VO/ZagreusField_0837" },
			-- More Brimstones!
			{ Cue = "/VO/ZagreusField_0838", RequiredPlayed = { "/VO/ZagreusField_0837" } },
			-- More Brimstones?
			{ Cue = "/VO/ZagreusField_0839", RequiredPlayed = { "/VO/ZagreusField_0837" } },
		},
	},

	HeavyRanged =
	{
		InheritFrom = { "BaseVulnerableEnemy", "BaseCrystal" },
		RequiredMinCompletedRuns = 2,

		RequiredIntroEncounter = "HeavyRangedIntro",
		HealthBarOffsetY = -150,

		IsAggroedSound = "/SFX/Enemy Sounds/Brimstone/CrystalAggro",
		AIAggroRange = 2000,
		Material = "Stone",

		DefaultAIData =
		{
			PreAttackSound = "/SFX/Enemy Sounds/Brimstone/CrystalTargetAcquired",
			PreAttackEndShake = true,

			PreAttackWaitForAnimation = true,
			PostAttackDuration = 3.0,
			StandOffTime = 1.2,
			SurroundDistance = 600,
			AIAttackDistance = 700,
			MaxAttackers = 2,
		},
		AIOptions =
		{
			AggroAI,
		},
		PostAggroAI = SurroundAI,

		WeaponOptions =
		{
			"HeavyRangedWeapon",
		},

		OnDeathRandomForceMin = 100,
		OnDeathRandomForceMax = 400,
		OnDeathUpwardForce = 1800,
		SpawnObstacleOnDeath = "HeavyRangedCrystal4",
		Tethers =
		{
			{ Name = "HeavyRangedCrystal1", SpawnRadius = 100, Distance = 20, Elasticity = 100.0, OwnerHitVelocity = 900, OwnerPreAttackVelocity = 500, },
			{ Name = "HeavyRangedCrystal2", SpawnRadius = 100, Distance = 10, Elasticity = 100.0, OwnerHitVelocity = 900, OwnerPreAttackVelocity = 500, },
			{ Name = "HeavyRangedCrystal3", SpawnRadius = 100, Distance = 10, Elasticity = 100.0, OwnerHitVelocity = 900, OwnerPreAttackVelocity = 500, },
		},

		AmmoDropOnDeath =
		{
			Chance = 1.0,
			MinAmmo = 1,
			MaxAmmo = 1,
		},

		GeneratorData =
		{
			DifficultyRating = 8,
			BlockEnemyTypes = {"HeavyRangedElite"}
		},
	},

	HeavyRangedElite =
	{
		InheritFrom = { "HeavyRanged" },

		EliteIcon = true,
		HealthBuffer = 150,

		DefaultAIData =
		{
			PreAttackSound = "/SFX/Enemy Sounds/Brimstone/CrystalTargetAcquired",
			PreAttackEndShake = true,

			PreAttackWaitForAnimation = true,
			PostAttackDuration = 3.0,
			StandOffTime = 0.2,
			SurroundDistance = 600,
			AIAttackDistance = 700,
			MaxAttackers = 4,
		},

		GeneratorData =
		{
			DifficultyRating = 20,
			BlockEnemyTypes = {"HeavyRanged"}
		},
		RequiredMinBiomeDepth = 3,
		Outline =
		{
			R = 128,
			G = 255,
			B = 50,
			Opacity = 0.8,
			Thickness = 4.5,
			Threshold = 0.65,
		},
	},

	HealRanged =
	{
		InheritFrom = { "BaseVulnerableEnemy", "BaseCrystal" },
		GenusName = "HealRanged",
		PreferredSpawnPoint = "EnemyPointSupport",
		HealthBarOffsetY = -160,

		IsAggroedSound = "/SFX/Enemy Sounds/Brimstone/ShieldCrystalAggro",
		AIAggroRange = 1500,
		Material = "Stone",

		DefaultAIData =
		{
			PreAttackSound = "/Leftovers/World Sounds/Caravan Interior/FloatingRockInteract",
			PreAttackEndShake = true,

			PreAttackWaitForAnimation = true,
			PostAttackDuration = 3.0,
			StandOffTime = 1.0,
			AIAttackDistance = 1000,
			TargetFriends = true,
			IgnoreSelfType = true,
			TargetWeak = true,
			AIWanderDistance = 100,
			AIRequireProjectileLineOfSight = true,
			AILineOfSightBuffer = 100,
		},
		AIOptions =
		{
			AggroAI,
		},
		PostAggroAI = AttackerAI,

		WeaponOptions =
		{
			"HealBeam",
		},

		OnDeathRandomForceMin = 100,
		OnDeathRandomForceMax = 400,
		OnDeathUpwardForce = 1800,
		SpawnObstacleOnDeath = "HealRangedCrystal4",
		Tethers =
		{
			{ Name = "HealRangedCrystal1", SpawnRadius = 100, Distance = 20, Elasticity = 100.0, OwnerHitVelocity = 900, OwnerPreAttackVelocity = 500, },
			{ Name = "HealRangedCrystal2", SpawnRadius = 100, Distance = 10, Elasticity = 100.0, OwnerHitVelocity = 900, OwnerPreAttackVelocity = 500, },
			{ Name = "HealRangedCrystal3", SpawnRadius = 100, Distance = 10, Elasticity = 100.0, OwnerHitVelocity = 900, OwnerPreAttackVelocity = 500, },
		},

		AmmoDropOnDeath =
		{
			Chance = 1.0,
			MinAmmo = 1,
			MaxAmmo = 1,
		},

		GeneratorData =
		{
			DifficultyRating = 10,
			BlockSolo = true,
			MaxCount = 4,
			BlockEnemyTypes = {"HealRangedElite"},
			BlockEnemyTypesSurvival = {"ShieldRanged", "ShieldRangedElite"},
		},
	},

	HealRangedElite =
	{
		InheritFrom = { "HealRanged" },

		EliteIcon = true,
		HealthBuffer = 100,

		GeneratorData =
		{
			DifficultyRating = 15,
			BlockSolo = true,
			MaxCount = 4,
			BlockEnemyTypes = {"HealRanged"},
			BlockEnemyTypesSurvival = {"ShieldRanged", "ShieldRangedElite"},
		},
		RequiredMinBiomeDepth = 3,
		Outline =
		{
			R = 128,
			G = 255,
			B = 50,
			Opacity = 0.8,
			Thickness = 4.5,
			Threshold = 0.65,
		},
	},

	ShieldRanged =
	{
		InheritFrom = { "BaseVulnerableEnemy", "BaseCrystal" },
		GenusName = "ShieldRanged",
		PreferredSpawnPoint = "EnemyPointSupport",
		RequiredIntroEncounter = "ShieldRangedIntro",

		HealthBarOffsetY = -160,
		NoTargetMoveTowardsPlayer = true,

		IsAggroedSound = "/SFX/Enemy Sounds/Brimstone/ShieldCrystalAggro",
		AIAggroRange = 1500,
		Material = "Stone",

		DefaultAIData =
		{
			PreAttackSound = "/Leftovers/World Sounds/Caravan Interior/FloatingRockInteract",
			PreAttackEndShake = true,

			PreAttackDuration = 1.05,
			PostAttackDuration = 6.0,
			AIAttackDistance = 300,
			AIBufferDistance = 300,

			TargetFriends = true,
			FireAtSelf = true,
			IgnoreSelfType = true,
			AIWanderDistance = 100,

			AIRequireProjectileLineOfSight = false,
			MoveSuccessDistance = 200,
		},
		AIOptions =
		{
			AggroAI,
		},
		PostAggroAI = AttackerAI,

		WeaponOptions =
		{
			"ShieldAlliesAoE",
		},

		OnDeathRandomForceMin = 100,
		OnDeathRandomForceMax = 400,
		OnDeathUpwardForce = 1800,
		SpawnObstacleOnDeath = "HealRangedCrystal4",
		Tethers =
		{
			{ Name = "HealRangedCrystal1", SpawnRadius = 100, Distance = 20, Elasticity = 100.0, OwnerHitVelocity = 900, OwnerPreAttackVelocity = 400, },
			{ Name = "HealRangedCrystal2", SpawnRadius = 100, Distance = 10, Elasticity = 100.0, OwnerHitVelocity = 900, OwnerPreAttackVelocity = 400, },
			{ Name = "HealRangedCrystal3", SpawnRadius = 100, Distance = 10, Elasticity = 100.0, OwnerHitVelocity = 900, OwnerPreAttackVelocity = 400, },
		},

		AmmoDropOnDeath =
		{
			Chance = 1.0,
			MinAmmo = 1,
			MaxAmmo = 1,
		},

		GeneratorData =
		{
			DifficultyRating = 22,
			BlockSolo = true,
			MaxCount = 3,
			BlockEnemyTypes = {"ShieldRangedElite"},
			BlockEnemyTypesSurvival = {"HealRanged", "HealRangedElite"},
		},
	},

	ShieldRangedElite =
	{
		InheritFrom = { "ShieldRanged" },

		EliteIcon = true,
		HealthBuffer = 400,

		GeneratorData =
		{
			DifficultyRating = 29,
			BlockSolo = true,
			MaxCount = 3,
			BlockEnemyTypes = {"ShieldRanged"},
			BlockEnemyTypesSurvival = {"HealRanged", "HealRangedElite"},
		},
		RequiredMinBiomeDepth = 2,
		Outline =
		{
			R = 128,
			G = 255,
			B = 50,
			Opacity = 0.8,
			Thickness = 4.5,
			Threshold = 0.65,
		},
	},

	--[[HeavyRangedFork =
	{
		InheritFrom = { "HeavyRanged" },
		--RequiredIntroEncounter = "HeavyRangedForkIntro",

		Color = { 255, 55, 55, 255 },


		WeaponOptions =
		{
			"HeavyRangedWeaponFork",
		},

		GeneratorData =
		{
			DifficultyRating = 10,
			--MaxCount = 4,
		},
	},

	SeekingShotUnit =
	{
		InheritFrom = { "BaseVulnerableEnemy", "LightRanged" },

		Color = { 255, 055, 255, 255 },

		PostAttackDuration = 0.15,
		ClipSize = 2,
		PostAttackCooldown = 2.5,

		AIAttackDistance = 700,
		AIFireTicksMin = 2,
		AIFireTicksMax = 2,
		AIFireTicksCooldown = 0.35,
		AIAngleTowardsPlayerWhileFiring = true,

		WeaponOptions =
		{
			"SeekingShotWeapon",
		},

		GeneratorData =
		{
			DifficultyRating = 8,
		},
	},]]

	SupportShields =
	{
		PreferredSpawnPoint = "EnemyPointSupport",
		RequiredIntroEncounter = "SupportShieldsIntro",

		RequiredKill = true,

		PreAttackDuration = 1.00,
		PreAttackSound = "/Leftovers/SFX/PlayerMovementPower",
		PreAttackAnimation = "GhostSupportAttackAnim",
		-- PreAttackEndShakeSound = "/Leftovers/Menu Sounds/TitanToggleShort",
		PostAttackCooldown = 6.00,
		PreAttackColor = Color.Blue,
		PostAttackAnimation = "GhostSupportIdleAnim",

		Material = "Organic",

		HealthBarOffsetY = -200,

		WeaponOptions =
		{
			"ShieldAlliesGun"
		},
		AIOptions =
		{
			AttackAllies,
		},
		AggroMinimumDistance = 500,

		GeneratorData =
		{
			DifficultyRating = 7,
			BlockSolo = true,
		},
	},

	-- SPAWNER
	BaseSpawner =
	{
		PreferredSpawnPoint = "EnemyPointSupport",
		Material = "Bone",

		HealthBarOffsetY = -130,

		AIOptions =
		{
			SpawnerAI,
		},
		AggroSpawnsOnHit = true,

		AmmoDropOnDeath =
		{
		  Chance = 1.0,
		  MinAmmo = 1,
		  MaxAmmo = 1,
		},

		EnemySightedVoiceLines =
		{
			BreakIfPlayed = true,
			RandomRemaining = true,
			RequiredFalseEncounters = { "DevotionTest", },
			CooldownName = "CombatBeginsLinesPlayedRecently",
			CooldownTime = 60,
			SuccessiveChanceToPlay = 0.33,

			-- Skullomats.
			{ Cue = "/VO/ZagreusField_0860", RequiredPlayed = { "/VO/ZagreusField_0861" } },
			-- Skullomats!
			{ Cue = "/VO/ZagreusField_0861" },
			-- More Skullomats!
			{ Cue = "/VO/ZagreusField_0862", RequiredPlayed = { "/VO/ZagreusField_0861" } },
			-- More Skullomats?
			{ Cue = "/VO/ZagreusField_0863", RequiredPlayed = { "/VO/ZagreusField_0861" } },
		},
	},

	LightSpawner =
	{
		InheritFrom = { "BaseVulnerableEnemy", "BaseSpawner" },
		GenusName = "LightSpawner",
		RequiredMinCompletedRuns = 1,

		RequiredIntroEncounter = "LightSpawnerIntro",

		SpawnAnimation = "SpawnerPopingSkulls",
		--SpawnedUnitAnimation = "GhostParticles",
		PostSpawnAnimation = "SpawnerIdleAnim",

		HealthBarOffsetY = -180,

		SpawnerOptions =
		{
			"Swarmer",
		},
		SpawnBurstDelay = 4.5,
		SpawnsPerBurst = 3,
		SpawnRadius = 0,
		SpawnRate = 1.2,
		SpawnDelay = 0.60,
		MaxActiveSpawns = 5,
		SpawnedAggroTetherDistance = 750,

		GeneratorData =
		{
			DifficultyRating = 10,
			MaxCount = 4,
			BlockSolo = true,
			BlockEnemyTypes = {"LightSpawnerElite"}
		},
	},

	LightSpawnerElite =
	{
		InheritFrom = { "LightSpawner" },
		EliteIcon = true,
		HealthBuffer = 250,

		RequiredKills = { "LightSpawner" },

		SpawnerOptions =
		{
			"SwarmerElite",
		},
		SpawnsPerBurst = 3,
		MaxActiveSpawns = 3,
		GeneratorData =
		{
			DifficultyRating = 15,
			MaxCount = 4,
			BlockSolo = true,
			BlockEnemyTypes = {"LightSpawner"}
		},
		Outline =
		{
			R = 128,
			G = 255,
			B = 50,
			Opacity = 0.8,
			Thickness = 8,
			Threshold = 0.75,
		},
	},

	--[[SelfDestructSpawner =
	{
		InheritFrom = { "LightSpawner" },
		--RequiredIntroEncounter = "SelfDestructSpawnerIntro",

		SpawnerOptions =
		{
			"SwarmerSelfDestruct",
		},
		SpawnBurstDelay = 5.0,
		SpawnsPerBurst = 1,
		SpawnRate = 3,
		MaxActiveSpawns = 5,

		GeneratorData =
		{
			DifficultyRating = 15,
			MaxCount = 4,
		},
	},
	]]

	-- BLOODLESS
	BaseBloodless =
	{
		InheritFrom = { "BaseVulnerableEnemy" },
		Groups = { "GroundEnemies" },
		Material = "Bone",
		IsAggroedSound = "/SFX/Enemy Sounds/Bloodless01/EmoteAlerted",
		HealthBarOffsetY = -200,

		AIOptions =
		{
			AggroAI,
		},
		AIAggroRange = 725,
		PostAggroAI = LeapIntoRangeAI,
		DefaultAIData =
		{
			DeepInheritance = true,
			LeapChargeSound = "/EmptyCue",
			LeapSound = "/SFX/Enemy Sounds/Bloodless01/EmoteThrustAttacking",
			LeapLandingSound = "/SFX/Enemy Sounds/Bloodless01/EmoteHurt",
			LeapWhenTargetBeyondDistance = 1400,
			LeapWhenTargetOutOfSight = true,
			LeapSpeed = 2000,
			LeapPrepareTime = 0.5,
			LeapRecoveryTime = 0.5,
			LeapOffsetRange = 600,
			AIMoveWithinRangeTimeoutMin = 4.0,
			AIMoveWithinRangeTimeoutMax = 8.0,

			PickupIfAvailable = {"EnemyHealthBuffer"},
			AIPickupType = "EnemyHealthBuffer",
			AIPickupRange = 100,
			AIPickupTime = 0.0,
		},

		AmmoDropOnDeath =
		{
		  Chance = 1.0,
		  MinAmmo = 1,
		  MaxAmmo = 3,
		},

		MoneyDropOnDeath =
		{
			Chance = 0.7,
			MinParcels = 1,
			MaxParcels = 1,
			MinValue = 1,
			MaxValue = 1,
			ValuePerDifficulty = 0.15,
			ValuePerDifficultyMaxValueVariance = 1.3,
		},

		EnemySightedVoiceLines =
		{
			BreakIfPlayed = true,
			RandomRemaining = true,
			RequiredFalseEncounters = { "DevotionTest", },
			RequiredFalseRooms = { "A_MiniBoss01", },
			CooldownName = "CombatBeginsLinesPlayedRecently",
			CooldownTime = 60,
			SuccessiveChanceToPlay = 0.33,

			-- Bloodless.
			{ Cue = "/VO/ZagreusField_0852", RequiredPlayed = { "/VO/ZagreusField_0853" } },
			-- Bloodless!
			{ Cue = "/VO/ZagreusField_0853" },
			-- More Bloodless!
			{ Cue = "/VO/ZagreusField_0854", RequiredPlayed = { "/VO/ZagreusField_0853" } },
			-- More Bloodless?
			{ Cue = "/VO/ZagreusField_0855", RequiredPlayed = { "/VO/ZagreusField_0853" } },
		},
	},

	BloodlessNaked =
	{
		InheritFrom = { "BaseBloodless" },
		GenusName = "BloodlessNaked",
		PreferredSpawnPoint = "EnemyPointMelee",
		HealthBuffer = 0,

		HealthBarOffsetY = -215,
		HealthBarType = "Medium",

		DefaultAIData =
		{
			DeepInheritance = true,

			--LeapRetreatAtHealthPercent = 0.4,
			RetreatLeapDistance = 2000,
			RetreatLeapMinDistance = 1000,
			DeaggroAfterRetreat = true,

			PreAttackSound = "/SFX/Enemy Sounds/Bloodless01/EmoteCharging",
			PreAttackAnimation = "EnemySkellyAttackChargeFast",
			PreFireAnimation = "EnemySkellyAttackPreFire",
			FireAnimation = "EnemySkellyAttackFire",

			LeapChargeAnimation = "Enemy_SkellyLeapLong_Charge",
			LeapLandingAnimation = "Enemy_SkellyLeapLong_Landing",
		},

		TargetGroups = { "GroundEnemies", "FlyingEnemies", "HeroTeam" },

		WeaponOptions =
		{
			"BloodlessMelee",
		},

		GeneratorData =
		{
			DifficultyRating = 10,
			BlockEnemyTypes = {"BloodlessNakedElite"}
		},

		Binks =
		{
			"Enemy_BloodlessNaked_OnHit_Bink",
			"Enemy_BloodlessNaked_Attack_Bink",
			"Enemy_BloodlessNaked_Idle_Bink",
			"Enemy_BloodlessNaked_StartStop_Bink",
			"Enemy_BloodlessNaked_Leap_Bink",
			"Enemy_BloodlessNaked_LeapLong_Bink",
			"Enemy_BloodlessNaked_Walk_Bink",
			"Enemy_BloodlessNaked_WalkFidget_Bink",
			"Enemy_SkellyDeathVFX_Bink",
		},
	},

	BloodlessNakedElite =
	{
		InheritFrom = { "BloodlessNaked" },

		EliteIcon = true,
		HealthBuffer = 200,
		IsAggroedSound = "/SFX/Enemy Sounds/Bloodless01/EmoteTaunting",

		GeneratorData =
		{
			DifficultyRating = 20,
			BlockEnemyTypes = {"BloodlessNaked"}
		},
		Outline =
		{
			R = 128,
			G = 255,
			B = 50,
			Opacity = 0.8,
			Thickness = 4.5,
			Threshold = 0.65,
		},
	},

	BloodlessGrenadier =
	{
		InheritFrom = { "BaseBloodless" },
		GenusName = "BloodlessGrenadier",
		PreferredSpawnPoint = "EnemyPointRanged",
		HealthBarType = "Large",
		HealthBarOffsetY = -220,

		WeaponOptions = { "BloodlessGrenadierRanged", "BloodlessGrenadierCluster" },
		--Nameplate = "BloodlessGrenadier_Nameplate",
		--RequiredIntroEncounter = "BloodlessGrenadierIntro",

		DefaultAIData =
		{
			DeepInheritance = true,

			LeapChargeAnimation = "Enemy_BloodlessGrenadierJump_Charge",
			LeapLandingAnimation = "Enemy_BloodlessGrenadierJump_Landing",

			-- LeapChargeSound = "/SFX/Enemy Sounds/Bloodless02/EmoteCharging",
			LeapSound = "/SFX/Enemy Sounds/Bloodless02/EmoteThrustAttacking",
			LeapLandingSound = "/SFX/Enemy Sounds/Bloodless02/EmoteHurt",

			PreAttackDuration = 0.3,
			PostAttackDuration = 1.5,
			AIRequireProjectileLineOfSight = false,
			AIRequireUnitLineOfSight = false,
			AIAngleTowardsPlayerWhileFiring = true,
			AITrackTargetDuringCharge = true,

			AIAttackDistance = 700,
			AIRetreatDistance = 600,
			LeapWhenTargetBeyondDistance = 500,
			RetreatLeapDistance = 1500,
			RetreatLeapMinDistance = 600,
			PreAttackEndShake = false,
		},

		GeneratorData =
		{
			DifficultyRating = 35,
			--MaxCount = 2,
			BlockEnemyTypes = {"BloodlessGrenadierElite"}
		},

		Binks =
		{
			"Enemy_BloodlessGrenadierIdle_Bink",
			"Enemy_BloodlessGrenadierWalk_Bink",
			"Enemy_BloodlessGrenadierJump_Bink",
			"Enemy_BloodlessGrenadierCharge_Bink",
			"Enemy_BloodlessGrenadierAttack_Bink",
			"Enemy_BloodlessGrenadierOnHit_Bink",
			"Enemy_BloodlessGrenadierSelfDestruct_Bink",
			"Enemy_BloodlessGrenadierDeathVFX_Bink",
			"Enemy_SkellyDeathVFX_Bink",
		}
	},

	BloodlessGrenadierElite =
	{
		InheritFrom = { "BloodlessGrenadier" },

		EliteIcon = true,
		HealthBuffer = 1000,
		RequiredMinBiomeDepth = 2,

		IsAggroedSound = "/SFX/Enemy Sounds/Bloodless02/EmoteTaunting",

		WeaponOptions = { "BloodlessGrenadierRangedElite", "BloodlessGrenadierCluster" },

		GeneratorData =
		{
			DifficultyRating = 50,
			--MaxCount = 3,
			BlockEnemyTypes = {"BloodlessGrenadier"}
		},
		Outline =
		{
			R = 128,
			G = 255,
			B = 50,
			Opacity = 0.8,
			Thickness = 4.5,
			Threshold = 0.65,
		},
	},

	BloodlessSelfDestruct =
	{
		InheritFrom = { "BaseBloodless" },
		GenusName = "BloodlessSelfDestruct",
		PreferredSpawnPoint = "EnemyPointMelee",
		HealthBarType = "Medium",
		HealthBarOffsetY = -160,

		WeaponOptions = { "BloodlessGrenadierDive", "BloodlessReposition", "BloodlessReposition" },

		IsAggroedSound = "/SFX/Enemy Sounds/Bloodless01/EmoteAlerted",

		DefaultAIData =
		{
			DeepInheritance = true,

			LeapChargeAnimation = "Enemy_BloodlessGrenadierJump_Charge",
			LeapLandingAnimation = "Enemy_BloodlessGrenadierJump_Landing",
			LeapLandingSound = "/EmptyCue",

			RepositionLeap = true,
			LeapOffsetRange = 300,
			LeapRecoveryTime = 0.0,
			AIBufferDistance = 500,
			RetreatTimeout = 1.5,

			PostAttackDuration = 0.5,
			LeapWhenTargetBeyondDistance = 300,
		},

		GeneratorData =
		{
			DifficultyRating = 30,
			BlockEnemyTypes = {"BloodlessSelfDestructElite"}
		},

		Binks =
		{
			"Enemy_BloodlessGrenadierIdle_Bink",
			"Enemy_BloodlessGrenadierWalk_Bink",
			"Enemy_BloodlessGrenadierJump_Bink",
			"Enemy_BloodlessGrenadierCharge_Bink",
			"Enemy_BloodlessGrenadierAttack_Bink",
			"Enemy_BloodlessGrenadierOnHit_Bink",
			"Enemy_BloodlessGrenadierSelfDestruct_Bink",
			"Enemy_BloodlessGrenadierDeathVFX_Bink"
		}
	},

	BloodlessSelfDestructElite =
	{
		InheritFrom = { "BloodlessSelfDestruct" },
		HealthBuffer = 800,
		EliteIcon = true,
		RequiredMinBiomeDepth = 2,

		IsAggroedSound = "/SFX/Enemy Sounds/Bloodless01/EmoteTaunting",

		WeaponOptions = { "BloodlessGrenadierDive", "BloodlessReposition", "BloodlessReposition" },
		ChanceToRepositionAsWeapon = 0.75,

		Outline =
		{
			R = 128,
			G = 255,
			B = 50,
			Opacity = 0.8,
			Thickness = 4.5,
			Threshold = 0.65,
		},

		GeneratorData =
		{
			DifficultyRating = 45,
			BlockEnemyTypes = {"BloodlessSelfDestruct"}
		},
	},

	BloodlessSkullTosser =
	{
		InheritFrom = { "BaseBloodless" },
		GenusName = "BloodlessSkullTosser",

		PreferredSpawnPoint = "EnemyPointRanged",
		--Nameplate = "BloodlessArcher_Nameplate",
		--RequiredIntroEncounter = "BloodlessArcherIntro",

		DefaultAIData =
		{
			DeepInheritance = true,

			LeapChargeAnimation = "Enemy_BloodlessGrenadierJump_Charge",
			LeapLandingAnimation = "Enemy_BloodlessGrenadierJump_Landing",

			PreAttackSound = "/SFX/Enemy Sounds/Bloodless02/EmoteCharging",
			PreAttackAnimation = "EnemySkellyAttackCharge",
			PreFireAnimation = "EnemySkellyAttackPreFire",
			FireAnimation = "EnemySkellyAttackFire",

			PreAttackEndShake = true,

			PreAttackDuration = 1.0,
			PostAttackDuration = 3.0,
			AIAttackDistance = 750,
			AIBufferDistance = 600,
			AIRequireProjectileLineOfSight = true,
			AILineOfSightBuffer = 100,
			AIAngleTowardsPlayerWhileFiring = true,
			AIAimLineDuringCharge = true,
			AITrackTargetDuringCharge = false,

			LeapWhenTargetBeyondDistance = 2000,
			LeapWhenTargetOutOfSight = true,
			LeapOffsetRange = 750,
			RetreatLeapWhenHitChance = 0.25,
			RetreatLeapDistance = 1500,
			RetreatLeapMinDistance = 500,
		},

		WeaponOptions = { "BloodlessSkullToss" },

		GeneratorData =
		{
			DifficultyRating = 15,
			BlockEnemyTypes = {"BloodlessSkullTosserElite"}
		},

		Binks =
		{
			"Enemy_BloodlessGrenadierIdle_Bink",
			"Enemy_BloodlessGrenadierWalk_Bink",
			"Enemy_BloodlessGrenadierJump_Bink",
			"Enemy_BloodlessGrenadierCharge_Bink",
			"Enemy_BloodlessGrenadierAttack_Bink",
			"Enemy_BloodlessGrenadierOnHit_Bink",
			"Enemy_BloodlessGrenadierSelfDestruct_Bink",
			"Enemy_BloodlessGrenadierDeathVFX_Bink"
		}
	},

	BloodlessSkullTosserElite =
	{
		InheritFrom = { "BloodlessSkullTosser" },

		EliteIcon = true,
		HealthBuffer = 400,
		RequiredMinBiomeDepth = 3,

		IsAggroedSound = "/SFX/Enemy Sounds/Bloodless02/EmoteTaunting",

		GeneratorData =
		{
			DifficultyRating = 25,
			BlockEnemyTypes = {"BloodlessSkullTosser"}
		},
		Outline =
		{
			R = 128,
			G = 255,
			B = 50,
			Opacity = 0.8,
			Thickness = 4.5,
			Threshold = 0.65,
		},
	},

	BloodlessArcher =
	{
		InheritFrom = { "BaseBloodless" },
		GenusName = "BloodlessArcher",

		PreferredSpawnPoint = "EnemyPointRanged",
		Color = { 85, 85, 85, 255 },
		--Nameplate = "BloodlessArcher_Nameplate",
		--RequiredIntroEncounter = "BloodlessArcherIntro",

		DefaultAIData =
		{
			DeepInheritance = true,

			-- LeapChargeSound = "/SFX/Enemy Sounds/Bloodless02/EmoteCharging",
			LeapLandingSound = "/SFX/Enemy Sounds/Bloodless02/EmoteHurt",

			PreAttackSound = "/SFX/Enemy Sounds/Bloodless02/EmoteCharging",
			-- PreAttackFlashSound = "/Leftovers/SFX/DemonSprint",
			PreAttackAnimation = "EnemySkellyAttackCharge",
			-- PreAttackEndShakeSound = "/Leftovers/SFX/PlayerMovementPower",
			PreFireAnimation = "EnemySkellyAttackPreFire",
			FireAnimation = "EnemySkellyAttackFire",

			PreAttackEndShake = true,

			PreAttackDuration = 1.0,
			PostAttackDuration = 3.0,
			AIAttackDistance = 750,
			AIBufferDistance = 600,
			AIRequireProjectileLineOfSight = true,
			AILineOfSightBuffer = 100,
			AIAngleTowardsPlayerWhileFiring = true,
			AIAimLineDuringCharge = true,
			AITrackTargetDuringCharge = false,

			LeapWhenTargetBeyondDistance = 2000,
			LeapWhenTargetOutOfSight = true,
			LeapOffsetRange = 750,
			RetreatLeapWhenHitChance = 0.25,
			RetreatLeapDistance = 1500,
			RetreatLeapMinDistance = 500,
		},

		WeaponOptions = { "BloodlessRanged", "BloodlessArcherMelee" },

		GeneratorData =
		{
			DifficultyRating = 15,
			BlockEnemyTypes = {"BloodlessArcherElite"}
		},
	},

	BloodlessArcherElite =
	{
		InheritFrom = { "BloodlessArcher" },

		EliteIcon = true,
		HealthBuffer = 300,
		RequiredMinBiomeDepth = 3,

		IsAggroedSound = "/SFX/Enemy Sounds/Bloodless02/EmoteTaunting",

		GeneratorData =
		{
			DifficultyRating = 25,
			--MaxCount = 3,
			BlockEnemyTypes = {"BloodlessArcher"}
		},
		Outline =
		{
			R = 128,
			G = 255,
			B = 50,
			Opacity = 0.8,
			Thickness = 4.5,
			Threshold = 0.65,
		},
	},

	BloodlessBlademaster =
	{
		InheritFrom = { "BaseBloodless" },
		GenusName = "BloodlessBlademaster",

		PreferredSpawnPoint = "EnemyPointMelee",
		Color = { 215, 85, 85, 255 },
		--Nameplate = "BloodlessBlademaster_Nameplate",
		--RequiredIntroEncounter = "BloodlessBlademasterIntro",

		DefaultAIData =
		{
			DeepInheritance = true,

			RepositionLeap = true,
			LeapOffsetRange = 300,
			LeapRecoveryTime = 0.0,
		},

		WeaponOptions = { "BloodlessBladeSpin", "BloodlessBladeMelee" },

		GeneratorData =
		{
			DifficultyRating = 20,
			BlockEnemyTypes = {"BloodlessBlademasterElite"}
		},
	},

	BloodlessBlademasterElite =
	{
		InheritFrom = { "BloodlessBlademaster" },

		EliteIcon = true,
		HealthBuffer = 500,
		RequiredMinBiomeDepth = 3,

		IsAggroedSound = "/SFX/Enemy Sounds/Bloodless01/EmoteTaunting",

		GeneratorData =
		{
			DifficultyRating = 35,
			BlockEnemyTypes = {"BloodlessBlademaster"}
		},
		Outline =
		{
			R = 128,
			G = 255,
			B = 50,
			Opacity = 0.8,
			Thickness = 4.5,
			Threshold = 0.65,
		},
	},

	--[[BloodlessLancer =
	{
		InheritFrom = { "BaseBloodless" },
		GenusName = "BloodlessLancer",

		PreferredSpawnPoint = "EnemyPointRanged",
		Color = { 85, 85, 85, 255 },
		Equipment = {"Javelin"},
		Nameplate = "BloodlessLancer_Nameplate",
		--RequiredIntroEncounter = "BloodlessLancerIntro",

		DefaultAIData =
		{
			DeepInheritance = true,

			PreAttackSound = "/SFX/Enemy Sounds/Bloodless02/EmoteCharging",
			-- PreAttackFlashSound = "/Leftovers/SFX/DemonSprint",
			PreAttackAnimation = "EnemySkellyAttackCharge",
			-- PreAttackEndShakeSound = "/Leftovers/SFX/PlayerMovementPower",
			PreFireAnimation = "EnemySkellyAttackPreFire",
			FireAnimation = "EnemySkellyAttackFire",

			PreAttackEndShake = true,

			PreAttackDuration = 1.0,
			PostAttackDuration = 1.0,
			AIAttackDistance = 750,
			AIBufferDistance = 600,
			AIRequireProjectileLineOfSight = true,
			AILineOfSightBuffer = 100,
			AIAngleTowardsPlayerWhileFiring = true,
			AIAimLineDuringCharge = true,
			AITrackTargetDuringCharge = false,

			PickupIfAvailable = {"EnemyHealthBuffer", "EnemyJavelin"},
			--PostAttackAI = "PickupAI",
			AIPickupType = "EnemyJavelin",
			AIPickupRange = 100,
			AIPickupTime = 0.0,
		},

		WeaponOptions = { "BloodlessJavelin", "BloodlessLance", },

		GeneratorData =
		{
			DifficultyRating = 10,
			BlockEnemyTypes = {"BloodlessLancerElite"}
		},
	},

	BloodlessLancerElite =
	{
		InheritFrom = { "BloodlessLancer" },

		EliteIcon = true,
		HealthBuffer = 300,
		RequiredMinBiomeDepth = 3,

		IsAggroedSound = "/SFX/Enemy Sounds/Bloodless01/EmoteTaunting",

		GeneratorData =
		{
			DifficultyRating = 1,
			--MaxCount = 3,
			BlockEnemyTypes = {"BloodlessLancer"}
		},
	},

	BloodlessHeavy =
	{
		InheritFrom = { "BaseBloodless" },
		GenusName = "BloodlessHeavy",

		PreferredSpawnPoint = "EnemyPointMelee",
		Color = { 255, 85, 85, 255 },
		Nameplate = "BloodlessHeavy_Nameplate",
		--RequiredIntroEncounter = "BloodlessHeavyIntro",

		WeaponOptions = { "BloodlessShieldBash", },
		OnHitWeapons = { BloodlessHeavyStun = true },

		DefaultAIData =
		{
			DeepInheritance = true,

			PreAttackSound = "/SFX/Enemy Sounds/Bloodless01/EmoteCharging",
			-- PreAttackFlashSound = "/Leftovers/SFX/DemonSprint",
			PreAttackAnimation = "EnemySkellyAttackCharge",
			-- PreAttackEndShakeSound = "/Leftovers/SFX/PlayerMovementPower",
			PreFireAnimation = "EnemySkellyAttackPreFire",
			FireAnimation = "EnemySkellyAttackFire",
			PreAttackEndShake = true,

			PreAttackDuration = 1.5,
			PostAttackDuration = 2.0,
			AIAttackDistance = 200,
			AIBufferDistance = 250,
			AIRequireProjectileLineOfSight = true,
			AILineOfSightBuffer = 100,
			AIAngleTowardsPlayerWhileFiring = false,
			AITrackTargetDuringCharge = false,
		},

		GeneratorData =
		{
			DifficultyRating = 15,
			--MaxCount = 3,
			BlockEnemyTypes = {"BloodlessHeavyElite"}
		},
	},

	BloodlessHeavyElite =
	{
		InheritFrom = { "BloodlessHeavy" },

		EliteIcon = true,
		HealthBuffer = 300,
		RequiredMinBiomeDepth = 3,

		IsAggroedSound = "/SFX/Enemy Sounds/Bloodless01/EmoteLaughing",

		GeneratorData =
		{
			DifficultyRating = 20,
			--MaxCount = 3,
			BlockEnemyTypes = {"BloodlessHeavy"}
		},
	},

	BloodlessRogue =
	{
		InheritFrom = { "BaseBloodless" },
		GenusName = "BloodlessRogue",
		PreferredSpawnPoint = "EnemyPointMelee",
		Color = { 85, 85, 85, 255 },
		Nameplate = "BloodlessRogue_Nameplate",
		--RequiredIntroEncounter = "BloodlessRogueIntro",

		DefaultAIData =
		{
			DeepInheritance = true,

			PreAttackSound = "/SFX/Enemy Sounds/Bloodless02/EmoteCharging",
			-- PreAttackFlashSound = "/Leftovers/SFX/DemonSprint",
			PreAttackAnimation = "EnemySkellyAttackCharge",
			-- PreAttackEndShakeSound = "/Leftovers/SFX/PlayerMovementPower",
			PreFireAnimation = "EnemySkellyAttackPreFire",
			FireAnimation = "EnemySkellyAttackFire",
			PreAttackEndShake = true,

			TakeCoverDuration = 3.0,
			CoverHugDistance = 150,
			PeekMoveSpeed = 800,
		},

		WeaponOptions = { "BloodlessDagger" },
		AIOptions =
		{
			HideAndPeekAI,
		},

		GeneratorData =
		{
			DifficultyRating = 10,
			BlockEnemyTypes = {"BloodlessRogueElite"}
		},
	},

	BloodlessRogueElite =
	{
		InheritFrom = { "BloodlessRogue" },

		EliteIcon = true,
		HealthBuffer = 300,
		RequiredMinBiomeDepth = 3,

		IsAggroedSound = "/SFX/Enemy Sounds/Bloodless02/EmoteTaunting",

		GeneratorData =
		{
			DifficultyRating = 20,
			--MaxCount = 3,
			BlockEnemyTypes = {"BloodlessRogue"}
		},
	},]]

	-- TRAINING DUMMIES
	-- Skelly
	TrainingMelee =
	{
		InheritFrom = { "BaseVulnerableEnemy", "NPC_Neutral", "NPC_Giftable" },
		GenusName = "NPC_Skelly_01",
		RequiredKill = false,

		HealthBarOffsetY = -145,
		AnimOffsetZ = 30,

		Groups = { "GroundEnemies", "TrainingEnemies" },

		Material = "Bone",

		--AITurnDelayMin = 0.5,
		--AITurnDelayMax = 0.5,

		MeterMultiplier = 0,
		RespawnAtIdOnDeath = 40107,
		RespawnDelay = 4.85,

		ActivateRequirements =
		{
			RequiredTrueFlags = { "SkellyUnlocked" },
			-- RequiredLockKeysGainedMin = 1,
		},

		WeaponOptions =
		{
			"HeavyMelee",
		},

		AIOptions =
		{
			TrainingAI,
		},
		AITetherToSpawnLocation = true,
		AITetherDistance = 0,

		Portrait = "Portrait_Skelly_Default_01",
		Groups = { "NPCs" },

		MoneyDropOnDeath =
		{
			Chance = 0,
		},

		InteractTextLineSets =
		{
			SkellyFirstMeeting =
			{
				PlayOnce = true,
				UseableOffSource = true,
				-- If you insist...!
				EndCue = "/VO/ZagreusHome_0165",
				EndWait = 0.45,
				{ Cue = "/VO/Skelly_0159",
					PreLineAnim = "ZagreusTalkEmpathyStart", PreLineAnimTarget = "Hero",
					Text = "Nice place you got here, boyo! But enough with the small talk already, I'm here to do a job. So let me have it! Give me everything you got!!" },
				{ Cue = "/VO/ZagreusHome_0164", Portrait = "Portrait_Zag_Serious_01", Speaker = "CharProtag",
					PostLineAnim = "ZagreusTalkEmpathy_Return", PostLineAnimTarget = "Hero",
					Text = "I don't remember having you on payroll, mate. Who's your supervisor?" },
				{ Cue = "/VO/Skelly_0160",
					Text = "Oh-hoh, I'm not about to rat my sources, pal, just try and beat it out of me!" },
			},
			SkellyMiscMeeting01 =
			{
				PlayOnce = true,
				RequiredTextLines = { "SkellyFirstMeeting", },
				UseableOffSource = true,
				{ Cue = "/VO/ZagreusField_0347", Portrait = "Portrait_Zag_Serious_01", Speaker = "CharProtag",
					Text = "Don't suppose I can talk you into fighting back this time?" },
				{ Cue = "/VO/Skelly_0006",
					Text = "Not a chance, boyo, I'm paid to take it not to dish it out! Now give it to me!!" },
			},
			SkellyMiscMeeting02 =
			{
				PlayOnce = true,
				RequiredTextLines = { "SkellyMiscMeeting01", },
				UseableOffSource = true,
				{ Cue = "/VO/Skelly_0161",
					Text = "Heeey, you're getting pretty strong, there, pal, though I am being paid to tell you that! But not being paid to not tell you that last part!" },
				{ Cue = "/VO/ZagreusHome_0169", Portrait = "Portrait_Zag_Serious_01", Speaker = "CharProtag",
					Text = "I have to ask you something, mate, what do you even need the pay for, anyway?" },
				{ Cue = "/VO/Skelly_0162",
					Text = "That, pal, is nobody's business but my own! Besides, it's impolite discussing money all the time! Now back to beating me to powder!" },
			},

			SkellyHintMeeting01 =
			{
				PlayOnce = true,
				RequiredTextLines = { "SkellyFirstMeeting", },
				RequiredMetaUpgradeUnlocked = "BackstabMetaUpgrade",
				UseableOffSource = true,
				-- I'll keep that in mind, mate.
				EndCue = "/VO/ZagreusScratch_0016a",
				EndWait = 0.45,
				{ Cue = "/VO/Skelly_0168",
					Text = "Let me give you a piece of advice, boyo. You run across a guy like me out there, you just give him a good stab right in the back without a second thought before he sends you crying back to Papa." },
			},
			SkellyHintMeeting02 =
			{
				PlayOnce = true,
				RequiredTextLines = { "SkellyFirstMeeting", },
				RequiredAccumulatedMetaPoints = 200,
				UseableOffSource = true,
				{ Cue = "/VO/Skelly_0003",
					Text = "You getting pretty strong, I'll give you that, boyo. Strong enough to smack a guy like me right up against the wall and I'd go straight to pieces, boom! You just remember, when you're duking it out, the walls are your friend!" },
				{ Cue = "/VO/ZagreusHome_0166", Portrait = "Portrait_Zag_Serious_01", Speaker = "CharProtag",
					Text = "Smack guys against walls. Sound advice as ever, mate." },
			},
			SkellyHintMeeting03 =
			{
				PlayOnce = true,
				RequiredTextLines = { "SkellyFirstMeeting", },
				UseableOffSource = true,
				{ Cue = "/VO/Skelly_0169",
					Text = "Hey pal watch where you throw those bloodstone things of yours, you drop them, you go pick them up, you understand? But if somebody gives you grief, you got my permission to chuck one right in his eye!" },
				{ Cue = "/VO/ZagreusHome_0479", Portrait = "Portrait_Zag_Serious_01", Speaker = "CharProtag",
					Text = "I'll just aim generally for the midsection since the eyes are a lot harder to hit in my experience." },
			},
			SkellyHintMeeting04 =
			{
				PlayOnce = true,
				RequiredTextLines = { "SkellyFirstMeeting", },
				UseableOffSource = true,
				{ Cue = "/VO/Skelly_0170",
					Text = "You're pretty quick, you know, boyo! Just be sure to use that fancy dash of yours and keep 'em guessing! Don't let 'em catch you standing still!" },
				{ Cue = "/VO/ZagreusHome_0168", Portrait = "Portrait_Zag_Serious_01", Speaker = "CharProtag",
					Text = "Dash like mad instead of standing still. That's not the worst advice, I guess." },
			},
			SkellyHintMeeting05 =
			{
				PlayOnce = true,
				RequiredTextLines = { "SkellyFirstMeeting", },
				RequiredAnyTextLines = { "CharonFirstMeeting", "CharonFirstMeeting_Alt" },
				UseableOffSource = true,
				{ Cue = "/VO/Skelly_0171",
					Text = "Little tip, boyo? You find any coinage while you're out there, you be sure to pawn it off to that old Charon, boatman guy? Use it or lose it, pal, use it or lose it." },
				{ Cue = "/VO/ZagreusHome_0167", Portrait = "Portrait_Zag_Serious_01", Speaker = "CharProtag",
					Text = "Thanks, mate, note to self: Always spend everything I earn instead of ever saving." },
			},
			SkellyHintMeeting06 =
			{
				PlayOnce = true,
				RequiredTextLines = { "SkellyFirstMeeting", },
				RequiredMinCompletedRuns = 4,
				UseableOffSource = true,
				{ Cue = "/VO/Skelly_0174",
					Text = "Once in a while, pal, you're gonna see a real fancy bozo try to ruin your good time. You'll know him 'cause he's glowing like a light, but that's his special armor, see? You gotta punch right through it, he is gonna shrug you off until you do!" },
				{ Cue = "/VO/ZagreusHome_0548", Portrait = "Portrait_Zag_Default_01", Speaker = "CharProtag",
					Text = "For a good time, beware the fancy glowing bozos on my quest. Check." },
			},
			SkellyHintMeeting07 =
			{
				PlayOnce = true,
				RequiredTextLines = { "SkellyFirstMeeting", },
				UseableOffSource = true,
				{ Cue = "/VO/Skelly_0173",
					Text = "You know something, boyo, I think you could do a real number on one of these columns holding up this place, and bring the whole thing down in just a few swipes, boom, boom, BOOM! I'd hate to be standing near to one them if you did!" },
				{ Cue = "/VO/ZagreusHome_0480", Portrait = "Portrait_Zag_Default_01", Speaker = "CharProtag",
					Text = "Wreck my father's finely crafted architecture every chance I get. That I can do for sure." },
			},
			SkellyHintMeeting08 =
			{
				PlayOnce = true,
				RequiredTextLines = { "SkellyHintMeeting999", },
				RequiredMinCompletedRuns = 4,
				UseableOffSource = true,
				{ Cue = "/VO/Skelly_0004",
					Text = "I know you got a temper on you, boyo, so be sure to let it out from time to time out there eh? Next you get surrounded by a bunch of guys who want a piece of you, you let your anger rip, and it's Divine Wrath for everybody in your way!" },

				{ Cue = "/VO/ZagreusHome_0086", Portrait = "Portrait_Zag_Default_01", Speaker = "CharProtag",
					Text = "Look for the perfect opportunity to unleash my much-feared temper. Check." },
			},

			SkellyRunProgress01 =
			{
				PlayOnce = true,
				RequiredAnyTextLines = { "MegaeraMeeting01", "MegaeraMeeting01_Alt" },
				UseableOffSource = true,
				{ Cue = "/VO/Skelly_0165",
					Text = "Got to say, you're really getting somewhere, boyo, I'm pretty impressed here! And they don't even pay me to do that, I'm just supposed to stand around!" },
				{ Cue = "/VO/ZagreusHome_0171", Portrait = "Portrait_Zag_Serious_01", Speaker = "CharProtag",
					PreLineAnim = "ZagreusTalkEmpathyStart", PreLineAnimTarget = "Hero",
					Text = "Appreciate the vote of confidence, mate. Maybe you're right and someday I'll get out of here. Hey, if I never come back, you won't just be stuck here forever, will you?" },
				{ Cue = "/VO/Skelly_0166",
					PreLineAnim = "ZagreusTalkEmpathy_Return", PreLineAnimTarget = "Hero",
					Text = "Heh, hehehe, that's a good one, no, probably not. Wasn't anything in the old contract about that. Huh." },
			},

			SkellyBackstory01 =
			{
				PlayOnce = true,
				RequiredTextLines = { "AchillesFirstMeeting", "NyxFirstMeeting", "SkellyFirstMeeting" },
				RequiresRunCleared = true,
				UseableOffSource = true,
				{ Cue = "/VO/ZagreusHome_0172", Portrait = "Portrait_Zag_Serious_01", Speaker = "CharProtag",
					PreLineAnim = "ZagreusTalkEmpathyStart", PreLineAnimTarget = "Hero",
					PostLineAnim = "ZagreusTalkEmpathy_Return", PostLineAnimTarget = "Hero",
					Text = "Come on, mate, won't you say who hired you? Was it Achilles? Couldn't have been Nyx...? Is it that big a deal?" },
				{ Cue = "/VO/Skelly_0167",
					Text = "I am an individual of some integrity, boyo, and protect my sources with my life! You'll have to kill me if you want to make me squeal!" },
			},
		},

		RepeatableTextLineSets =
		{
			SkellyChat01 =
			{
				UseableOffSource = true,
				{ Cue = "/VO/Skelly_0026",
					Text = "Less yakking more smacking, boyo, now come on!" },
			},
			SkellyChat02 =
			{
				UseableOffSource = true,
				{ Cue = "/VO/Skelly_0027",
					Text = "Less chatter more batter, boyo, hit me already!" },
			},
			SkellyChat03 =
			{
				UseableOffSource = true,
				{ Cue = "/VO/Skelly_0028",
					Text = "Less talking, more socking, here, pal!" },
			},
			SkellyChat04 =
			{
				UseableOffSource = true,
				{ Cue = "/VO/Skelly_0029",
					Text = "Come on, boyo, less gabbing, more stabbing over here!" },
			},
			SkellyChat05 =
			{
				UseableOffSource = true,
				{ Cue = "/VO/Skelly_0030",
					Text = "Less prattle, more battle, boyo, give me all you got!" },
			},
			SkellyChat06 =
			{
				UseableOffSource = true,
				{ Cue = "/VO/Skelly_0031",
					Text = "Can't break {#DialogueItalicFormat}these {#PreviousFormat}bones, pal, what you just try it!" },
			},
			SkellyChat07 =
			{
				UseableOffSource = true,
				{ Cue = "/VO/Skelly_0032",
					Text = "You want another a piece of this, or what?" },
			},
			SkellyChat08 =
			{
				UseableOffSource = true,
				{ Cue = "/VO/Skelly_0033",
					Text = "Enough with the small talk, boyo, hit me, go on!" },
			},
			SkellyChat09 =
			{
				UseableOffSource = true,
				{ Cue = "/VO/Skelly_0034",
					Text = "Trying to bore me to death with all this chat-chat, pal?" },
			},
			SkellyChat10 =
			{
				UseableOffSource = true,
				{ Cue = "/VO/Skelly_0035",
					Text = "This look like a shoulder to cry on to you, boyo?" },
			},
			SkellyChat11 =
			{
				UseableOffSource = true,
				{ Cue = "/VO/Skelly_0036",
					Text = "Let me have it already, boyo, no holding back!" },
			},
			SkellyChat12 =
			{
				UseableOffSource = true,
				{ Cue = "/VO/Skelly_0037",
					Text = "Let's see what you can do in terms of hitting me, pal!" },
			},
			SkellyChat13 =
			{
				UseableOffSource = true,
				{ Cue = "/VO/Skelly_0038",
					Text = "You could be hitting me right now, boyo!" },
			},
			SkellyChat14 =
			{
				UseableOffSource = true,
				{ Cue = "/VO/Skelly_0039",
					Text = "Sure could go for somebody just whaling away on me right now." },
			},
			SkellyChat15 =
			{
				UseableOffSource = true,
				{ Cue = "/VO/Skelly_0040",
					Text = "What's the matter, you gone soft or something, pal?" },
			},
			SkellyChat16 =
			{
				UseableOffSource = true,
				{ Cue = "/VO/Skelly_0041",
					Text = "You going to hit me over here, or what?" },
			},
			SkellyChat17 =
			{
				UseableOffSource = true,
				RequiredTextLines = { "SkellyGift05", },
				{ Cue = "/VO/Skelly_0042",
					Text = "Go on, boyo, give me your best shot, it's my job!" },
			},
			SkellyChat18 =
			{
				UseableOffSource = true,
				RequiredTextLines = { "SkellyGift05", },
				{ Cue = "/VO/Skelly_0043",
					Text = "Sure could use a good smack in the jaw from you right about now!" },
			},
			SkellyChat19 =
			{
				UseableOffSource = true,
				RequiredTextLines = { "SkellyGift05", },
				{ Cue = "/VO/Skelly_0044",
					Text = "You want to fight me, boyo, well hop to it, stat!" },
			},
			SkellyChat20 =
			{
				UseableOffSource = true,
				RequiredTextLines = { "SkellyGift05", },
				{ Cue = "/VO/Skelly_0045",
					Text = "What do I look like, pal, some kind of conversationalist?" },
			},
			SkellyChat21 =
			{
				UseableOffSource = true,
				RequiredTextLines = { "SkellyGift05", },
				{ Cue = "/VO/Skelly_0046",
					Text = "Our relationship, boyo, requires no exchange of words!" },
			},
		},

		GiftTextLineSets =
		{
			-- grants a gift
			SkellyGift01 =
			{
				PlayOnce = true,
				{ Cue = "/VO/ZagreusHome_0110", Portrait = "Portrait_Zag_Default_01", Speaker = "CharProtag",
					PreLineAnim = "ZagreusTalkDenialStart", PreLineAnimTarget = "Hero",
					PostLineAnim = "ZagreusTalkDenialReturnToIdle", PostLineAnimTarget = "Hero",
					Text = "For you, mate. Thought you might get a kick out of this." },
				{ Cue = "/VO/Skelly_0120",
					Text = "For me, pal? Awful nice of you, just awful nice, but guess what, I got this for you! Tit for tat, you understand, a deal's a deal!" },
			},
			SkellyGift02 =
			{
				PlayOnce = true,
				RequiredTextLines = { "SkellyGift01", },
				{ Cue = "/VO/Skelly_0115",
					Text = "Whoa-hoh, you being serious here, pal? You brought that all this way, for little old me?! That's real nice of you!!" },
				{ Cue = "/VO/ZagreusHome_0161", Portrait = "Portrait_Zag_Default_01", Speaker = "CharProtag",
					Text = "You're not so bad yourself, mate. Thanks for always being here for me to savagely attack without a second thought." },
			},
			SkellyGift03 =
			{
				PlayOnce = true,
				RequiredTextLines = { "SkellyGift02", },
				{ Cue = "/VO/Skelly_0116",
					Text = "Whoaaaa, now get a load of what you got there, boyo! Really that's for me, or you just pulling my leg?" },
				{ Cue = "/VO/ZagreusHome_0162", Portrait = "Portrait_Zag_Default_01", Speaker = "CharProtag",
					Text = "I'm really giving this to you, mate. Now go enjoy it, will you? Once I've finished pummeling you some more just for the sake of it." },
			},
			SkellyGift04 =
			{
				PlayOnce = true,
				RequiredTextLines = { "SkellyGift03", },
				{ Cue = "/VO/Skelly_0117",
					Text = "Heey now {#DialogueItalicFormat}that's {#PreviousFormat}what I'm talking about, thanks, boyo! Won't forget you doing me a solid like this, cross my heart!!" },
				{ Cue = "/VO/ZagreusHome_0163", Portrait = "Portrait_Zag_Default_01", Speaker = "CharProtag",
					Text = "No need to thank me, mate. But don't you dare forget it or I'll attack you repeatedly and without mercy." },
			},
			SkellyGift05 =
			{
				PlayOnce = true,
				RequiredTextLines = { "SkellyGift04", },
				{ Cue = "/VO/Skelly_0118",
					Text = "Hoh look here, pal, I can't just keep accepting these from you! Not when they're paying me already, I got standards to uphold, you know?" },
				{ Cue = "/VO/ZagreusHome_0513", Portrait = "Portrait_Zag_Default_01", Speaker = "CharProtag",
					Text = "I will look the other way if you do, mate, now here! Or else!" },
			},
			SkellyGift06 =
			{
				PlayOnce = true,
				RequiredTextLines = { "SkellyGift05", },
				{ Cue = "/VO/Skelly_0119",
					Text = "Haaah, you're kidding, what? Sometimes, boyo, you make me feel alive again, you know that? Being honest with you here, I'm grateful, really." },
				{ Cue = "/VO/ZagreusHome_0514", Portrait = "Portrait_Zag_Default_01", Speaker = "CharProtag",
					Text = "If not for you, my friend, I'd have no one to viciously attack with no fear of reprisal whatsoever." },
			},
		},

		GiftGivenVoiceLines =
		{
			BreakIfPlayed = true,
			PreLineWait = 1.0,
			PlayFromTarget = true,

			-- Cheers, mate.
			{ Cue = "/VO/ZagreusHome_0315" },
		},

		WeaponUnlockReactionVoiceLines =
		{
			BreakIfPlayed = true,
			RandomRemaining = true,
			PreLineWait = 5.5,
			CooldownTime = 10,

			-- Heeey nice!
			{ Cue = "/VO/Skelly_0085", },
			-- What'd you get, what'd you get?
			{ Cue = "/VO/Skelly_0086", },
			-- Get anything good?
			{ Cue = "/VO/Skelly_0087", },
			-- What is that thing?
			{ Cue = "/VO/Skelly_0088", },
			-- Hooh, you got one!
			{ Cue = "/VO/Skelly_0089", },
		},

		WeaponEquipReactionVoiceLines =
		{
			BreakIfPlayed = true,
			RandomRemaining = true,
			PreLineWait = 1.25,
			CooldownTime = 12,

			-- Change of plan there huh?
			{ Cue = "/VO/Skelly_0073", },
			-- Yeah that one's pretty nice.
			{ Cue = "/VO/Skelly_0074", },
			-- Ooh change of plan I like it!
			{ Cue = "/VO/Skelly_0075", },
			-- This ought to be good.
			{ Cue = "/VO/Skelly_0076", },
			-- Want to try that thing out?
			{ Cue = "/VO/Skelly_0077", },
			-- You using that thing now huh?
			{ Cue = "/VO/Skelly_0078", },
			-- Hey that looks pretty mean.
			{ Cue = "/VO/Skelly_0079", },
			-- Ooh would you look at that.
			{ Cue = "/VO/Skelly_0080", },
			-- Pretty mean knife you got there.
			{ Cue = "/VO/Skelly_0081", RequiredWeapon = "SwordWeapon" },
			-- Pretty scary serving platter there.
			{ Cue = "/VO/Skelly_0082", RequiredWeapon = "ShieldWeapon" },
			-- That some kind of fishing pole or what?
			{ Cue = "/VO/Skelly_0083", RequiredWeapon = "SpearWeapon" },
			-- Scared to get up close and personal, boyo?
			{ Cue = "/VO/Skelly_0084", RequiredWeapon = "BowWeapon" },
		},

		OnHitVoiceLinesQueueDelay = 0.6,

		OnHitByWeaponVoiceLines =
		{
			RangedWeapon =
			{
				CooldownTime = 5,
				CooldownName = "SkellyOnHit",

				BreakIfPlayed = true,
				RandomRemaining = true,

				-- Ah you shot me!
				{ Cue = "/VO/Skelly_0138", },
				-- I'll hang onto that!
				{ Cue = "/VO/Skelly_0139", },
				-- Caught it!
				{ Cue = "/VO/Skelly_0140", },
				-- Stuck me good!
				{ Cue = "/VO/Skelly_0141", },
				-- I'm hit!
				{ Cue = "/VO/Skelly_0142", },
			},
		},

		OnHitVoiceLines =
		{
			CooldownTime = 5,
			CooldownName = "SkellyOnHit",

			BreakIfPlayed = true,
			RandomRemaining = true,

			-- Eh, not bad!
			{ Cue = "/VO/Skelly_0012", },
			-- Felt that one!
			{ Cue = "/VO/Skelly_0013", },
			-- Eh nice!
			{ Cue = "/VO/Skelly_0014", },
			-- Yeah that's it!
			{ Cue = "/VO/Skelly_0015", },
			-- That's the stuff!
			{ Cue = "/VO/Skelly_0016", },
			-- Yeah boyo!
			{ Cue = "/VO/Skelly_0017", },
			-- Yeah!
			{ Cue = "/VO/Skelly_0018", },
			-- Oh yeah!
			{ Cue = "/VO/Skelly_0019", },
			-- Pretty nice!
			{ Cue = "/VO/Skelly_0020", },
			-- Whoa yeah!
			{ Cue = "/VO/Skelly_0021", },
			-- Oww nice!
			{ Cue = "/VO/Skelly_0022", },
			-- Good one!
			{ Cue = "/VO/Skelly_0023", },
			-- Almost felt that!
			{ Cue = "/VO/Skelly_0024", },
			-- Heh!
			{ Cue = "/VO/Skelly_0025", },
			-- Whoa-hoh!
			{ Cue = "/VO/Skelly_0063", },
			-- Yeeoww!
			{ Cue = "/VO/Skelly_0064", },
			-- That's the spirit!
			{ Cue = "/VO/Skelly_0065", },
			-- Yeah keep going!
			{ Cue = "/VO/Skelly_0066", },
			-- Ho-hohhh!
			{ Cue = "/VO/Skelly_0067", },
			-- Whoo!
			{ Cue = "/VO/Skelly_0068", },
			-- That kind of hurt!
			{ Cue = "/VO/Skelly_0069", },
			-- Hoh, yeah!
			{ Cue = "/VO/Skelly_0070", },
			-- Nice one!
			{ Cue = "/VO/Skelly_0071", },
			-- Real nice!
			{ Cue = "/VO/Skelly_0072", },
		},

		OnKillGlobalVoiceLines = "SkellyKilledVoiceLines",
		KillsRequiredForVoiceLines = 1,

		OnDeathVoiceLines =
		{
			{
				PlayOnce = true,
				BreakIfPlayed = true,
				SkipAnim = true,
				Queue = "Interrupt",

				-- No, nooooooo!
				{ Cue = "/VO/Skelly_0098", },
			},
			{
				BreakIfPlayed = true,
				RandomRemaining = true,
				CooldownTime = 5,
				SkipAnim = true,
				Queue = "Interrupt",

				-- Yep that'll do it...!
				{ Cue = "/VO/Skelly_0099", },
				-- Yeaaaah!
				{ Cue = "/VO/Skelly_0100", },
				-- Sweet release!
				{ Cue = "/VO/Skelly_0101", },
				-- AAAAAAAHH!!
				{ Cue = "/VO/Skelly_0102", },
				-- Ooh be right back...!
				{ Cue = "/VO/Skelly_0103", },
				-- Oops got to go!
				{ Cue = "/VO/Skelly_0104", },
				-- Ahhhhh...
				{ Cue = "/VO/Skelly_0104", },
			},
		},

		OnSpawnVoiceLines =
		{
			ThreadName = "RoomThread",
			{
				PlayOnce = true,
				PreLineWait = 2,
				-- Psst, over here!
				{ Cue = "/VO/Skelly_0007", },
			},
			{
				PlayOnce = true,
				UsePlayerSource = true,
				BreakIfPlayed = true,

				-- What the...?
				{ Cue = "/VO/ZagreusField_0396" },
			},
		},

		GreetingVoiceLines =
		{
			ThreadName = "RoomThread",
			BreakIfPlayed = true,
			RandomRemaining = true,
			PreLineWait = 2.75,

			-- Hey hey!
			{ Cue = "/VO/Skelly_0008" },
			-- Hey boyo!
			{ Cue = "/VO/Skelly_0009" },
			-- Want a piece of me boyo?
			{ Cue = "/VO/Skelly_0010" },
			-- Think you can take me boyo?
			{ Cue = "/VO/Skelly_0011" },
			-- Want to fight?
			{ Cue = "/VO/Skelly_0130" },
			-- Heh-heyy!
			{ Cue = "/VO/Skelly_0131" },
			-- How's it going?
			{ Cue = "/VO/Skelly_0132" },
		},

		OnRespawnVoiceLines =
		{
			ThreadName = "RoomThread",
			{
				BreakIfPlayed = true,
				RandomRemaining = true,
				PreLineWait = 1.8,
				CooldownTime = 5,

				-- Hah, haha, bet I got you pretty good!
				{ Cue = "/VO/Skelly_0106", RequiredPlayed = { "/VO/Skelly_0098" }, PlayOnce = true, },
			},
			{
				BreakIfPlayed = true,
				RandomRemaining = true,
				PreLineWait = 1.8,
				CooldownTime = 5,

				-- What'd I miss?
				{ Cue = "/VO/Skelly_0107" },
				-- Aand, we're back.
				{ Cue = "/VO/Skelly_0109" },
				-- All right back to work.
				{ Cue = "/VO/Skelly_0110" },
				-- Miss me, boyo?
				{ Cue = "/VO/Skelly_0111" },
				-- Heeey.
				{ Cue = "/VO/Skelly_0112" },
				-- Oh hi.
				{ Cue = "/VO/Skelly_0113" },
				-- All right I'm back!
				{ Cue = "/VO/Skelly_0114" },
			},
		},

		-- FYI Skelly's Binks are currently called *_Skeleton_*, whereas the normal skeleton/bloodless enemies are *_Skelly_*
		Binks =
		{
			"Enemy_Skeleton_OnHit_Bink",
			"Enemy_Skeleton_Attack_Bink",
			"Enemy_Skeleton_Activate_Bink",
			"Enemy_Skeleton_Dead_Bink",
		},
	},

	SimpleMelee =
	{
		InheritFrom = { "HeavyMelee" },
		AggroIfLastAlive = false,

		PreferredSpawnPoint = "EnemyPointMelee",

		AIMoveWithinRangeTimeout = 5.0,
		AIWanderDistance = 0,
		AIAggroRange = 800,
		AggroReactionTime = 0,
		WeaponOptions =
		{
			"HeavyMelee",
		},
	},

	-- Champions
	BaseChampion =
	{
		IsChampion = true,
		LevelText = "Champion",
		RequiredMinBiomeDepth = 0,
	},

	BloodlessGrenadierUnitChampion =
	{
		InheritFrom = { "BaseChampion", "BloodlessGrenadier", },
		AIAggroRange = 100,
	},

	-- Bosses
	-- Megaera
	Harpy =
	{
		InheritFrom = { "BaseVulnerableEnemy" },

		AnimOffsetZ = 90,

		UseBossHealthBar = true,

		Groups = { "FlyingEnemies" },
		OnDeathFunctionName = "HarpyKillPresentation",
		OnDeathFunctionArgs = { Message = "HarpyDefeatedMessage", CameraPanTime = 1.5, StartSound = "/Leftovers/Menu Sounds/EmoteShocked", BatsAfterDeath = true, },

		Material = "Organic",
		HealthBarOffsetY = -275,
		WipeEnemiesOnKill = true,
		RepulseOnNearbyInvulnerableHit = 400,

		DefaultAIData =
		{

		},
		WeaponOptions = { "HarpyLunge", "HarpyWhipWhirl" },
		DisarmedWeapon = "HarpyLunge",
		AIStages =
		{
			{
				RandomAIFunctionNames = { "AttackerAI" },
				AIData =
				{
					AIEndHealthThreshold = 0.75,
				},
			},
			{
				RandomAIFunctionNames = { "AttackerAI" },
				EquipRandomWeapon = { "HarpyLightning", "HarpyBeam" },
				TransitionFunction = "BossStageTransition",
				TransitionAnimation = "FuryShieldedStart",
				--CombatText = "PoweredUp",
				AIData =
				{
					AIEndHealthThreshold = 0.50,
				},

				StageTransitionLines =
				{
					RandomRemaining = true,
					BreakIfPlayed = true,
					PreLineWait = 0.75,
					CooldownTime = 20,
					CooldownName = "MegSpokeRecently",

					-- We're not finished yet.
					{ Cue = "/VO/MegaeraField_0113" },
					-- We're only getting started.
					{ Cue = "/VO/MegaeraField_0114" },
					-- I'll make you suffer.
					{ Cue = "/VO/MegaeraField_0116" },
					-- Best not get overconfident.
					{ Cue = "/VO/MegaeraField_0118" },
					-- You've got a lot of nerve.
					{ Cue = "/VO/MegaeraField_0122" },
				},
			},
			{
				RandomAIFunctionNames = { "AttackerAI" },
				EquipRandomWeapon = { "HarpySpawns" },
				TransitionFunction = "BossStageTransition",
				TransitionAnimation = "FuryShieldedStart",
				--CombatText = "PoweredUp",
				AIData =
				{
					AIEndHealthThreshold = 0.25,
				},

				StageTransitionLines =
				{
					RandomRemaining = true,
					BreakIfPlayed = true,
					PreLineWait = 0.75,
					CooldownTime = 12,
					CooldownName = "MegSpokeRecently",

					-- Wretches of Tartarus, to me!
					{ Cue = "/VO/MegaeraField_0106" },
					-- Wretches of the Underworld, to me!
					{ Cue = "/VO/MegaeraField_0107" },
					-- Hear me, on my authority!
					{ Cue = "/VO/MegaeraField_0108" },
					-- In the name of Hades!
					{ Cue = "/VO/MegaeraField_0109" },
					-- Hear me, you wretched shades!
					{ Cue = "/VO/MegaeraField_0110" },
					-- I need some backup, now!
					{ Cue = "/VO/MegaeraField_0111" },
					-- Let's see you handle this!
					{ Cue = "/VO/MegaeraField_0112" },
				},

			},
			{
				RandomAIFunctionNames = { "AttackerAI" },
				EquipRandomWeapon = { "HarpyLightning", "HarpyBeam" },
				TransitionFunction = "BossStageTransition",
				TransitionAnimation = "FuryShieldedStart",
				AIData =
				{
					AIEndHealthThreshold = 0.0,
				},
				StageTransitionLines =
				{
					RandomRemaining = true,
					BreakIfPlayed = true,
					PreLineWait = 0.75,
					CooldownTime = 12,
					CooldownName = "MegSpokeRecently",

					-- You're going to pay for this.
					{ Cue = "/VO/MegaeraField_0115" },
					-- I am not finished yet.
					{ Cue = "/VO/MegaeraField_0117" },
					-- This isn't over yet.
					{ Cue = "/VO/MegaeraField_0119" },
					-- I will not let you win.
					{ Cue = "/VO/MegaeraField_0120" },
					-- You haven't beat me yet.
					{ Cue = "/VO/MegaeraField_0121" },
				},
			},
		},

		PlayerInjuredVoiceLineThreshold = 0.35,
		PlayerInjuredVoiceLines =
		{
			RandomRemaining = true,
			BreakIfPlayed = true,
			PreLineWait = 0.75,
			CooldownTime = 12,
			CooldownName = "MegSpokeRecently",

			-- Go home, Zagreus.
			{ Cue = "/VO/MegaeraField_0123" },
			-- That's what you get.
			{ Cue = "/VO/MegaeraField_0124" },
			-- Hah! Idiot.
			{ Cue = "/VO/MegaeraField_0125" },
			-- To hell with you.
			{ Cue = "/VO/MegaeraField_0130" },
			-- Get the hell out of here.
			{ Cue = "/VO/MegaeraField_0131" },
			-- You stupid little fool.
			{ Cue = "/VO/MegaeraField_0132" },
			-- <Laughter>
			{ Cue = "/VO/MegaeraField_0134" },
			-- <Laughter>
			{ Cue = "/VO/MegaeraField_0135" },
			-- <Laughter>
			{ Cue = "/VO/MegaeraField_0136" },
		},
		CauseOfDeathVoiceLines =
		{
			{
				RandomRemaining = true,
				BreakIfPlayed = true,
				PreLineWait = 0.75,
				Queue = "Interrupt",
				SkipAnim = true,
				ConsecutiveClearsOfRoom =
				{
				  Name = "A_Boss01",
				  Count = 2,
				},
				-- About damn time I finally got you, Zag.
				{ Cue = "/VO/MegaeraField_0143", RequiredTextLines = { "MegaeraGift03" }, },
				-- That took me long enough.
				{ Cue = "/VO/MegaeraField_0144" },
				-- Revenge is always sweet.
				{ Cue = "/VO/MegaeraField_0145" },
				-- I finally got you, Zagreus.
				{ Cue = "/VO/MegaeraField_0146" },
				-- Did you go easy on me, Zagreus?
				{ Cue = "/VO/MegaeraField_0147" },
				-- Did you just let me win...?
				{ Cue = "/VO/MegaeraField_0148" },
				-- Give Hades my regards.
				{ Cue = "/VO/MegaeraField_0128" },
			},
			{
				RandomRemaining = true,
				BreakIfPlayed = true,
				PreLineWait = 0.75,
				Queue = "Interrupt",
				SkipAnim = true,
				ConsecutiveDeathsInRoom =
				{
				  Name = "A_Boss01",
				  Count = 2,
				},
				-- You'll never beat me, Zag.
				{ Cue = "/VO/MegaeraField_0137", RequiredFalseTextLines = { "MegaeraMeeting01", "MegaeraMeeting01_Alt" } },
				-- Don't you know when to quit?
				{ Cue = "/VO/MegaeraField_0138" },
				-- Give up, already, damn you.
				{ Cue = "/VO/MegaeraField_0139" },
				-- I'll kill you next time, too.
				{ Cue = "/VO/MegaeraField_0140" },
				-- Must I keep doing this?
				{ Cue = "/VO/MegaeraField_0141" },
				-- You just can't take a hint.
				{ Cue = "/VO/MegaeraField_0142" },
			},
			{
				RandomRemaining = true,
				BreakIfPlayed = true,
				PreLineWait = 0.75,
				Queue = "Interrupt",
				SkipAnim = true,

				-- Go home, Zagreus.
				{ Cue = "/VO/MegaeraField_0123" },
				-- That's what you get.
				{ Cue = "/VO/MegaeraField_0124" },
				-- Hah! Idiot.
				{ Cue = "/VO/MegaeraField_0125" },
				-- There! Now get out of my hall.
				{ Cue = "/VO/MegaeraField_0126" },
				-- You're nothing to me anymore.
				{ Cue = "/VO/MegaeraField_0127", RequiredFalseTextLines = { "MegaeraGift05" } },
				-- Give Hades my regards.
				{ Cue = "/VO/MegaeraField_0128" },
				-- You should have known better.
				{ Cue = "/VO/MegaeraField_0129" },
				-- To hell with you.
				{ Cue = "/VO/MegaeraField_0130" },
				-- Get the hell out of here.
				{ Cue = "/VO/MegaeraField_0131" },
				-- You stupid little fool.
				{ Cue = "/VO/MegaeraField_0132" },
				-- I think we're finished here.
				{ Cue = "/VO/MegaeraField_0133" },
				-- <Laughter>
				{ Cue = "/VO/MegaeraField_0134" },
				-- <Laughter>
				{ Cue = "/VO/MegaeraField_0135" },
				-- <Laughter>
				{ Cue = "/VO/MegaeraField_0136" },
			},
		},
		InvulnerableHitSound = "/SFX/Enemy Sounds/Megaera/EmoteLaugh",
		InvulnerableVoiceLines =
		{
			BreakIfPlayed = true,
			RandomRemaining = true,
			PreLineWait = 0.15,
			CooldownTime = 3,

			-- Placeholder
		},
		LowHealthVoiceLineThreshold = 0.6,
		LowHealthVoiceLines =
		{
			BreakIfPlayed = true,
			RandomRemaining = true,
			PlayOnceFromTableThisRun = true,
			CooldownTime = 12,
			CooldownName = "MegSpokeRecently",
			PreLineWait = 0.35,

			-- Bastard!
			{ Cue = "/VO/MegaeraField_0090", },
			-- You bastard!
			{ Cue = "/VO/MegaeraField_0091", },
			-- You little brat!
			{ Cue = "/VO/MegaeraField_0092", },
			-- You brat!
			{ Cue = "/VO/MegaeraField_0093", },
			-- How dare you!
			{ Cue = "/VO/MegaeraField_0094", },
			-- You dare?
			{ Cue = "/VO/MegaeraField_0095", },
			-- Why, you!
			{ Cue = "/VO/MegaeraField_0096", },
			-- That hurt.
			{ Cue = "/VO/MegaeraField_0097", },
		},
		CriticalHealthVoiceLineThreshold = 0.3,
		CriticalHealthVoiceLines =
		{
			BreakIfPlayed = true,
			RandomRemaining = true,
			PlayOnceFromTableThisRun = true,
			CooldownTime = 12,
			CooldownName = "MegSpokeRecently",
			PreLineWait = 0.35,

			-- Damn it!
			{ Cue = "/VO/MegaeraField_0098", },
			-- Damn you!
			{ Cue = "/VO/MegaeraField_0099", },
			-- Curse you!
			{ Cue = "/VO/MegaeraField_0100", },
			-- Blood and darkness!
			{ Cue = "/VO/MegaeraField_0101", },
			-- Not again!
			{ Cue = "/VO/MegaeraField_0102", RequiredAnyTextLines = { "MegaeraMeeting01", "MegaeraMeeting01_Alt" } },
			-- Enough of this!
			{ Cue = "/VO/MegaeraField_0103", },
			-- That does it!
			{ Cue = "/VO/MegaeraField_0104", },
			-- Enough!
			{ Cue = "/VO/MegaeraField_0105", },
		},
		DeathVoiceLines =
		{
			BreakIfPlayed = true,
			RandomRemaining = true,
			PreLineWait = 1.45,
			Queue = "Interrupt",
			SkipAnim = true,

			-- No...!
			{ Cue = "/VO/MegaeraField_0149", },
			-- No!
			{ Cue = "/VO/MegaeraField_0150", },
			-- How...!
			{ Cue = "/VO/MegaeraField_0151", },
			-- How...?!
			{ Cue = "/VO/MegaeraField_0152", },
			-- What...?!
			{ Cue = "/VO/MegaeraField_0153", },
			-- Impossible!
			{ Cue = "/VO/MegaeraField_0154", },
			-- I can't--!
			{ Cue = "/VO/MegaeraField_0155", },
			-- Again?!
			{ Cue = "/VO/MegaeraField_0156", RequiredAnyTextLines = { "MegaeraMeeting01", "MegaeraMeeting01_Alt" } },
			-- Not again?!
			{ Cue = "/VO/MegaeraField_0157", RequiredAnyTextLines = { "MegaeraMeeting01", "MegaeraMeeting01_Alt" } },
		},

		MetaPointDropOnDeath =
		{
			Chance = 0.0,
			MinParcels = 4,
			MaxParcels = 4,
		},

		MoneyDropOnDeath =
		{
			Chance = 0,
		},

		Portrait = "Portrait_FurySister01_Default_01",
		Groups = { "NPCs" },

		BossPresentationIntroTextLineSets =
		{
			FuryFirstAppearanceFirstRun =
			{
				PlayOnce = true,
				RequiredCompletedRuns = 0,
				{ Cue = "/VO/MegaeraField_0002", Speaker = "NPC_FurySister_01",
					Text = "Halt, Zagreus. Not one step further." },
				{ Portrait = "Portrait_Zag_Default_01", Speaker = "CharProtag", Cue = "/VO/ZagreusField_0461",
					Text = "Come on, Meg. Haven't we had more than enough of each other by now? Besides, don't you have someplace else to be?" },
				{ Cue = "/VO/MegaeraField_0003", Speaker = "NPC_FurySister_01",
					PreLineAnim = "FuryTaunt", PreLineWait = 0.35,
					PreLineFunctionName = "StartBossRoomMusic",
					Text = "You know exactly why I'm here. Now shut your mouth, and come die like a man." },
			},
			FuryFirstAppearance =
			{
				PlayOnce = true,
				RequiredMinCompletedRuns = 1,
				RequiredFalseTextLines = { "FuryFirstAppearanceFirstRun" },
				{ Cue = "/VO/MegaeraField_0002", Speaker = "NPC_FurySister_01",
					Text = "Halt, Zagreus. Not one step further." },

				{ Portrait = "Portrait_Zag_Default_01", Speaker = "CharProtag", Cue = "/VO/ZagreusField_0461",
					Text = "Come on, Meg. Haven't we had more than enough of each other by now? Besides, don't you have someplace else to be?" },

				{ Cue = "/VO/MegaeraField_0004", Speaker = "NPC_FurySister_01",
					Text = "Your father sent me. All in all, I'd rather be on your bad side than his. Now you can turn back like a good little man, or I can send you home the painful way. What'll it be?" },

				{ Portrait = "Portrait_Zag_Default_01", Speaker = "CharProtag", Cue = "/VO/ZagreusField_0137",
					Text = "...I'll have to go with the painful way." },

				{ Cue = "/VO/MegaeraField_0005", Speaker = "NPC_FurySister_01",
					PreLineAnim = "FuryTaunt", PreLineWait = 0.35,
					PreLineFunctionName = "StartBossRoomMusic",
					Text = "A man after my own heart." },
			},

			FuryEncounterStoryProgress01 =
			{
				PlayOnce = true,
				RequiredTextLines = { "FuryEncounter04", "Flashback_Mother_01" },
				{ Cue = "/VO/MegaeraField_0023", Speaker = "NPC_FurySister_01",
					Text = "Listen to me, Zagreus. Your mother is long gone. You're never getting out of here, and even if you did, what hope could you possibly have in finding her up in the world out there?" },
				{ Cue = "/VO/ZagreusField_0512", Portrait = "Portrait_Zag_Default_01", Speaker = "CharProtag",
					Text = "I've hope enough. Not that it's any of your business anymore." },
				{ Cue = "/VO/MegaeraField_0024", Speaker = "NPC_FurySister_01",
					PreLineAnim = "FuryTaunt", PreLineWait = 0.35,
					PreLineFunctionName = "StartBossRoomMusic",
					Text = "Your family is here. And so is your responsibility. You're running from yourself. Though I can slow you down a bit I think." },
			},

			FuryEncounterStoryProgress02 =
			{
				PlayOnce = true,
				RequiredRoomLastRun = "B_Boss01",
				RequiredTextLines = { "FuryEncounterStoryProgress01", },
				{ Cue = "/VO/MegaeraField_0025", Speaker = "NPC_FurySister_01",
					Text = "Tell me something, Zag, because I'm curious. Do your Olympian relatives know the real reason you've been trying to escape?" },
				{ Cue = "/VO/ZagreusField_0513", Portrait = "Portrait_Zag_Default_01", Speaker = "CharProtag",
					Text = "I'll get around to that in due time. They're family. They'll understand no doubt." },
				{ Cue = "/VO/MegaeraField_0026", Speaker = "NPC_FurySister_01",
					PreLineAnim = "FuryTaunt", PreLineWait = 0.35,
					PreLineFunctionName = "StartBossRoomMusic",
					Text = "You're in over your head, you idiot. You'll fray what bonds are left between Lord Hades and those ingrates on Olympus." },
			},
		},

		BossPresentationTextLineSets =
		{
			FuryEncounter01 =
			{
				PlayOnce = true,
				{ Cue = "/VO/MegaeraField_0006", Speaker = "NPC_FurySister_01",
					Text = "Ever stubborn, aren't you. Maybe my whip might make you reconsider whatever it is that you're attempting here." },
				{ Portrait = "Portrait_Zag_Default_01", Speaker = "CharProtag", Cue = "/VO/ZagreusField_0462",
					Text = "Your whip's not been all that persuasive in the past." },
				{ Cue = "/VO/MegaeraField_0007", Speaker = "NPC_FurySister_01",
					PreLineAnim = "FuryTaunt", PreLineWait = 0.35,
					PreLineFunctionName = "StartBossRoomMusic",
					Text = "Maybe persistence will pay off for both of us. Come, then." },
			},

			FuryEncounter02 =
			{
				PlayOnce = true,
				RequiredTextLines = { "FuryEncounter01" },
				{ Cue = "/VO/MegaeraField_0008", Speaker = "NPC_FurySister_01",
					Text = "And there you are again. Lord Hades ought to lock you up rather than let you run amok in his domain like this." },
				{ Cue = "/VO/ZagreusField_0505", Portrait = "Portrait_Zag_Default_01", Speaker = "CharProtag",
					Text = "I'm sure he'd welcome all this feedback from you, Meg. Or maybe you're just pining for my father's job?" },
				{ Cue = "/VO/MegaeraField_0009", Speaker = "NPC_FurySister_01",
					PreLineAnim = "FuryTaunt", PreLineWait = 0.35,
					PreLineFunctionName = "StartBossRoomMusic",
					Text = "I have no envy for your father's position. Besides, I happen to enjoy my own responsibilities." },
			},

			FuryEncounter03 =
			{
				PlayOnce = true,
				RequiredTextLines = { "FuryEncounter02" },
				RequiredFalseTextLines = { "MegaeraMeeting01" },
				{ Cue = "/VO/MegaeraField_0010", Speaker = "NPC_FurySister_01",
					Text = "Oh there you are. Just as I was beginning to think it's been too long since last I killed you, Zag." },
				{ Cue = "/VO/ZagreusField_0506", Portrait = "Portrait_Zag_Default_01", Speaker = "CharProtag",
					Text = "Admit it, Meg. You can't stop thinking about me." },
				{ Cue = "/VO/MegaeraField_0011", Speaker = "NPC_FurySister_01",
					PreLineAnim = "FuryTaunt", PreLineWait = 0.35,
					PreLineFunctionName = "StartBossRoomMusic",
					Text = "Don't flatter yourself. I think of you in pain. And now there's no more need for the imagination." },
			},

			FuryEncounter04 =
			{
				PlayOnce = true,
				RequiredTextLines = { "FuryEncounter02" },
				{ Cue = "/VO/MegaeraField_0012", Speaker = "NPC_FurySister_01",
					Text = "Well, Zag? Any last requests this time before I send you home?" },
				{ Cue = "/VO/ZagreusField_0539", Portrait = "Portrait_Zag_Default_01", Speaker = "CharProtag",
					Text = "Let's see, how about a swift and painful death, would that be possible?" },
				{ Cue = "/VO/MegaeraField_0013", Speaker = "NPC_FurySister_01",
					PreLineAnim = "FuryTaunt", PreLineWait = 0.35,
					PreLineFunctionName = "StartBossRoomMusic",
					Text = "Be cheeky all you like. You'll get exactly what you asked, and nothing more." },
			},

			-- fury win streak
			FuryWinStreak01 =
			{
				PlayOnce = true,
				RequiredTextLines = { "FuryEncounter04" },
				ConsecutiveDeathsInRoom =
				{
				  Name = "A_Boss01",
				  Count = 2,
				},
				{ Cue = "/VO/MegaeraField_0018", Speaker = "NPC_FurySister_01",
					Text = "Tsch. And here you are again. You're slow to learn the way of things I see." },
				{ Cue = "/VO/ZagreusField_0510", Portrait = "Portrait_Zag_Default_01", Speaker = "CharProtag",
					Text = "I may be slow to learn, but at least I'm rather patient!" },
				{ Cue = "/VO/MegaeraField_0019", Speaker = "NPC_FurySister_01",
					PreLineAnim = "FuryTaunt", PreLineWait = 0.35,
					PreLineFunctionName = "StartBossRoomMusic",
					Text = "This talk about your patience is beginning to test mine. Enough. Come on and die." },
			},

			FuryWinStreak02 =
			{
				PlayOnce = true,
				RequiredTextLines = { "FuryWinStreak01" },
				RequiredFalseKills = { "Harpy" },
				{ Cue = "/VO/MegaeraField_0016", Speaker = "NPC_FurySister_01",
					Text = "Give up already, Zag. Or I'll keep killing you each time you come this far." },
				{ Cue = "/VO/ZagreusField_0509", Portrait = "Portrait_Zag_Default_01", Speaker = "CharProtag",
					Text = "I have some bad news for you, Meg. Little by little, I'm getting stronger." },
				{ Cue = "/VO/MegaeraField_0017", Speaker = "NPC_FurySister_01",
					PreLineAnim = "FuryTaunt", PreLineWait = 0.35,
					PreLineFunctionName = "StartBossRoomMusic",
					Text = "That may be so. But you will never be my equal. Ever. You'd do well to remember that." },
			},

			FuryWinStreak03 =
			{
				PlayOnce = true,
				RequiredTextLines = { "FuryWinStreak02" },
				RequiredFalseKills = { "Harpy" },
				{ Cue = "/VO/MegaeraField_0014", Speaker = "NPC_FurySister_01",
					Text = "You're never getting past me, Zagreus." },
				{ Cue = "/VO/ZagreusField_0508", Portrait = "Portrait_Zag_Default_01", Speaker = "CharProtag",
					Text = "While that's probably the case, maybe I will this time." },
				{ Cue = "/VO/MegaeraField_0015", Speaker = "NPC_FurySister_01",
					PreLineAnim = "FuryTaunt", PreLineWait = 0.35,
					PreLineFunctionName = "StartBossRoomMusic",
					Text = "Keep telling yourself that. Maybe it'll help take your mind off the pain that is to come." },
			},

			-- fury lose streak
			FuryLoseStreak01 =
			{
				PlayOnce = true,
				RequiredRoomLastRun = "B_Intro",
				{ Cue = "/VO/MegaeraField_0021", Speaker = "NPC_FurySister_01",
					Text = "Even if you manage to get past me, there's no getting out of Asphodel. You saw what it was like. You really want to go back there?" },
				{ Cue = "/VO/ZagreusField_0511", Portrait = "Portrait_Zag_Default_01", Speaker = "CharProtag",
					Text = "It's not a matter of want. The way out is there in that direction, past the river of flame." },
				{ Cue = "/VO/MegaeraField_0022", Speaker = "NPC_FurySister_01",
					PreLineAnim = "FuryTaunt", PreLineWait = 0.35,
					PreLineFunctionName = "StartBossRoomMusic",
					Text = "You're more stubborn than your father. I never thought that such a thing was possible." },
			},

			FuryLoseStreak02 =
			{
				PlayOnce = true,
				RequiredTextLines = { "FuryEncounter04" },
				ConsecutiveClearsOfRoom =
				{
				  Name = "A_Boss01",
				  Count = 2,
				},
				{ Cue = "/VO/MegaeraField_0020", Speaker = "NPC_FurySister_01",
					PreLineAnim = "FuryTaunt", PreLineWait = 0.35,
					PreLineFunctionName = "StartBossRoomMusic",
					Text = "Finally, you're back. You won't get past me like you did last time. Though I would like to see you try." },
			},

			-- high relationship status / high affinity
			FuryPreMatchHighAffinity01 =
			{
				PlayOnce = true,
				RequiredTextLines = { "FuryEncounter02", "MegaeraGift05" },
				{ Cue = "/VO/MegaeraField_0027", Speaker = "NPC_FurySister_01",
					PreLineFunctionName = "StartBossRoomMusic", PreLineAnim = "FuryTaunt", PreLineWait = 0.35,
					Text = "Well, Zag? May I have this dance for old time's sake?" },
			},
			FuryPreMatchHighAffinity02 =
			{
				PlayOnce = true,
				RequiredTextLines = { "FuryEncounter02", "MegaeraGift05" },
				{ Cue = "/VO/MegaeraField_0028", Speaker = "NPC_FurySister_01",
					PreLineFunctionName = "StartBossRoomMusic", PreLineAnim = "FuryTaunt", PreLineWait = 0.35,
					Text = "You ready for me this time, Zagreus? Come on and fight. No holding back." },
			},
			FuryPreMatchHighAffinity03 =
			{
				PlayOnce = true,
				RequiredTextLines = { "FuryPreMatchHighAffinity01", "FuryPreMatchHighAffinity02", "MegaeraGift05",  },
				{ Cue = "/VO/MegaeraField_0028", Speaker = "NPC_FurySister_01",
					PreLineFunctionName = "StartBossRoomMusic", PreLineAnim = "FuryTaunt", PreLineWait = 0.35,
					Text = "I guess we know the drill by now, don't we. Not that I don't enjoy our little arguments, in my own way." },
			},
		},

		-- following are short misc repeatable evergreen combat start lines
		BossPresentationRepeatableTextLineSets =
		{
			-- for high affinity
			FuryMiscStartHighAffinity01 =
			{
				RequiredTextLines = { "MegaeraGift06",  },
				{ Cue = "/VO/MegaeraField_0055", Speaker = "NPC_FurySister_01",
					PreLineFunctionName = "StartBossRoomMusic", PreLineAnim = "FuryTaunt", PreLineWait = 0.35,
					Text = "I wish it didn't have to be this way." },
			},
			FuryMiscStartHighAffinity02 =
			{
				RequiredTextLines = { "MegaeraGift06",  },
				{ Cue = "/VO/MegaeraField_0056", Speaker = "NPC_FurySister_01",
					PreLineFunctionName = "StartBossRoomMusic", PreLineAnim = "FuryTaunt", PreLineWait = 0.35,
					Text = "Why must we always have to fight." },
			},
			FuryMiscStartHighAffinity03 =
			{
				RequiredTextLines = { "MegaeraGift06",  },
				{ Cue = "/VO/MegaeraField_0057", Speaker = "NPC_FurySister_01",
					PreLineFunctionName = "StartBossRoomMusic", PreLineAnim = "FuryTaunt", PreLineWait = 0.35,
					Text = "It's time we had one of our little fights." },
			},
			FuryMiscStartHighAffinity04 =
			{
				RequiredTextLines = { "MegaeraGift06",  },
				{ Cue = "/VO/MegaeraField_0058", Speaker = "NPC_FurySister_01",
					PreLineFunctionName = "StartBossRoomMusic", PreLineAnim = "FuryTaunt", PreLineWait = 0.35,
					Text = "I so was hoping you'd show up just now." },
			},
			FuryMiscStartHighAffinity05 =
			{
				RequiredTextLines = { "MegaeraGift06",  },
				{ Cue = "/VO/MegaeraField_0059", Speaker = "NPC_FurySister_01",
					PreLineFunctionName = "StartBossRoomMusic", PreLineAnim = "FuryTaunt", PreLineWait = 0.35,
					Text = "Now that you're here, how about a little dance." },
			},
			FuryMiscStartHighAffinity06 =
			{
				RequiredTextLines = { "MegaeraGift06",  },
				{ Cue = "/VO/MegaeraField_0060", Speaker = "NPC_FurySister_01",
					PreLineFunctionName = "StartBossRoomMusic", PreLineAnim = "FuryTaunt", PreLineWait = 0.35,
					Text = "How about we go once more for old time's sake?" },
			},
			FuryMiscStartHighAffinity07 =
			{
				RequiredTextLines = { "MegaeraGift06",  },
				{ Cue = "/VO/MegaeraField_0061", Speaker = "NPC_FurySister_01",
					PreLineFunctionName = "StartBossRoomMusic", PreLineAnim = "FuryTaunt", PreLineWait = 0.35,
					Text = "You ready for me, Zagreus?" },
			},
			FuryMiscStartHighAffinity08 =
			{
				RequiredTextLines = { "MegaeraGift06",  },
				{ Cue = "/VO/MegaeraField_0062", Speaker = "NPC_FurySister_01",
					PreLineFunctionName = "StartBossRoomMusic", PreLineAnim = "FuryTaunt", PreLineWait = 0.35,
					Text = "And here I was just wondering when you'd show up." },
			},
			FuryMiscStartHighAffinity09 =
			{
				RequiredTextLines = { "MegaeraGift06",  },
				{ Cue = "/VO/MegaeraField_0063", Speaker = "NPC_FurySister_01",
					PreLineFunctionName = "StartBossRoomMusic", PreLineAnim = "FuryTaunt", PreLineWait = 0.35,
					Text = "And there he is at last, the Prince himself." },
			},
			-- fury win streak
			FuryMiscStartWinStreak01 =
			{
				PlayOnce = true,
				ConsecutiveDeathsInRoom =
				{
				  Name = "A_Boss01",
				  Count = 1,
				},
				{ Cue = "/VO/MegaeraField_0042", Speaker = "NPC_FurySister_01",
					PreLineFunctionName = "StartBossRoomMusic", PreLineAnim = "FuryTaunt", PreLineWait = 0.35,
					Text = "You've come to die to me again?" },
			},
			FuryMiscStartWinStreak02 =
			{
				PlayOnce = true,
				ConsecutiveDeathsInRoom =
				{
				  Name = "A_Boss01",
				  Count = 1,
				},
				{ Cue = "/VO/MegaeraField_0043", Speaker = "NPC_FurySister_01",
					PreLineFunctionName = "StartBossRoomMusic", PreLineAnim = "FuryTaunt", PreLineWait = 0.35,
					Text = "I killed you last time, I'll kill you again." },
			},
			FuryMiscStartWinStreak03 =
			{
				PlayOnce = true,
				ConsecutiveDeathsInRoom =
				{
				  Name = "A_Boss01",
				  Count = 1,
				},
				{ Cue = "/VO/MegaeraField_0044", Speaker = "NPC_FurySister_01",
					PreLineFunctionName = "StartBossRoomMusic", PreLineAnim = "FuryTaunt", PreLineWait = 0.35,
					Text = "I guess you want to die again?" },
			},
			FuryMiscStartWinStreak04 =
			{
				PlayOnce = true,
				ConsecutiveDeathsInRoom =
				{
				  Name = "A_Boss01",
				  Count = 1,
				},
				{ Cue = "/VO/MegaeraField_0045", Speaker = "NPC_FurySister_01",
					PreLineFunctionName = "StartBossRoomMusic", PreLineAnim = "FuryTaunt", PreLineWait = 0.35,
					Text = "It seems you haven't learned your lesson yet." },
			},
			FuryMiscStartWinStreak05 =
			{
				PlayOnce = true,
				ConsecutiveDeathsInRoom =
				{
				  Name = "A_Boss01",
				  Count = 1,
				},
				{ Cue = "/VO/MegaeraField_0046", Speaker = "NPC_FurySister_01",
					PreLineFunctionName = "StartBossRoomMusic", PreLineAnim = "FuryTaunt", PreLineWait = 0.35,
					Text = "I hope you'll pose more of a threat this time." },
			},
			-- fury lose streak
			FuryMiscStartLoseStreak01 =
			{
				PlayOnce = true,
				RequiredFalseTextLines = { "MegaeraGift06" },
				ConsecutiveClearsOfRoom =
				{
				  Name = "A_Boss01",
				  Count = 1,
				},
				{ Cue = "/VO/MegaeraField_0048", Speaker = "NPC_FurySister_01",
					PreLineFunctionName = "StartBossRoomMusic", PreLineAnim = "FuryTaunt", PreLineWait = 0.35,
					Text = "I'll never stand aside for you." },
			},
			FuryMiscStartLoseStreak02 =
			{
				PlayOnce = true,
				ConsecutiveClearsOfRoom =
				{
				  Name = "A_Boss01",
				  Count = 1,
				},
				{ Cue = "/VO/MegaeraField_0049", Speaker = "NPC_FurySister_01",
					PreLineFunctionName = "StartBossRoomMusic", PreLineAnim = "FuryTaunt", PreLineWait = 0.35,
					Text = "I'm back again, and I'll keep coming back." },
			},
			FuryMiscStartLoseStreak03 =
			{
				PlayOnce = true,
				RequiredFalseTextLines = { "MegaeraGift06" },
				ConsecutiveClearsOfRoom =
				{
				  Name = "A_Boss01",
				  Count = 1,
				},
				{ Cue = "/VO/MegaeraField_0050", Speaker = "NPC_FurySister_01",
					PreLineFunctionName = "StartBossRoomMusic", PreLineAnim = "FuryTaunt", PreLineWait = 0.35,
					Text = "You'll get past me over my dead body." },
			},
			FuryMiscStartLoseStreak04 =
			{
				PlayOnce = true,
				RequiredFalseTextLines = { "MegaeraGift06" },
				ConsecutiveClearsOfRoom =
				{
				  Name = "A_Boss01",
				  Count = 1,
				},
				{ Cue = "/VO/MegaeraField_0051", Speaker = "NPC_FurySister_01",
					PreLineFunctionName = "StartBossRoomMusic", PreLineAnim = "FuryTaunt", PreLineWait = 0.35,
					Text = "I'm never going to back down from you." },
			},
			FuryMiscStartLoseStreak05 =
			{
				PlayOnce = true,
				ConsecutiveClearsOfRoom =
				{
				  Name = "A_Boss01",
				  Count = 1,
				},
				{ Cue = "/VO/MegaeraField_0053", Speaker = "NPC_FurySister_01",
					PreLineFunctionName = "StartBossRoomMusic", PreLineAnim = "FuryTaunt", PreLineWait = 0.35,
					Text = "I guess we know how this is going to go." },
			},
			FuryMiscStartLoseStreak06 =
			{
				PlayOnce = true,
				ConsecutiveClearsOfRoom =
				{
				  Name = "A_Boss01",
				  Count = 1,
				},
				{ Cue = "/VO/MegaeraField_0054", Speaker = "NPC_FurySister_01",
					PreLineFunctionName = "StartBossRoomMusic", PreLineAnim = "FuryTaunt", PreLineWait = 0.35,
					Text = "I'm pledged to stand against you, Zagreus." },
			},
			-- other general cases
			FuryMiscStart01 =
			{
				{ Cue = "/VO/MegaeraField_0032", Speaker = "NPC_FurySister_01",
					PreLineFunctionName = "StartBossRoomMusic", PreLineAnim = "FuryTaunt", PreLineWait = 0.35,
					Text = "I thought you might show up." },
			},
			FuryMiscStart02 =
			{
				{ Cue = "/VO/MegaeraField_0033", Speaker = "NPC_FurySister_01",
					PreLineFunctionName = "StartBossRoomMusic", PreLineAnim = "FuryTaunt", PreLineWait = 0.35,
					Text = "You're right on schedule." },
			},
			FuryMiscStart03 =
			{
				{ Cue = "/VO/MegaeraField_0034", Speaker = "NPC_FurySister_01",
					PreLineFunctionName = "StartBossRoomMusic", PreLineAnim = "FuryTaunt", PreLineWait = 0.35,
					Text = "No need for small talk, Zag." },
			},
			FuryMiscStart04 =
			{
				{ Cue = "/VO/MegaeraField_0035", Speaker = "NPC_FurySister_01",
					PreLineFunctionName = "StartBossRoomMusic", PreLineAnim = "FuryTaunt", PreLineWait = 0.35,
					Text = "Up for another fight I see?" },
			},
			FuryMiscStart05 =
			{
				{ Cue = "/VO/MegaeraField_0036", Speaker = "NPC_FurySister_01",
					PreLineFunctionName = "StartBossRoomMusic", PreLineAnim = "FuryTaunt", PreLineWait = 0.35,
					Text = "What say we get things started." },
			},
			FuryMiscStart06 =
			{
				{ Cue = "/VO/MegaeraField_0037", Speaker = "NPC_FurySister_01",
					PreLineFunctionName = "StartBossRoomMusic", PreLineAnim = "FuryTaunt", PreLineWait = 0.35,
					Text = "You ready for me, Zagreus?" },
			},
			FuryMiscStart07 =
			{
				{ Cue = "/VO/MegaeraField_0038", Speaker = "NPC_FurySister_01",
					PreLineFunctionName = "StartBossRoomMusic", PreLineAnim = "FuryTaunt", PreLineWait = 0.35,
					Text = "Come on and show me what you've got." },
			},
			FuryMiscStart08 =
			{
				{ Cue = "/VO/MegaeraField_0039", Speaker = "NPC_FurySister_01",
					PreLineFunctionName = "StartBossRoomMusic", PreLineAnim = "FuryTaunt", PreLineWait = 0.35,
					Text = "Let's go, then, Zagreus." },
			},
			FuryMiscStart09 =
			{
				{ Cue = "/VO/MegaeraField_0040", Speaker = "NPC_FurySister_01",
					PreLineFunctionName = "StartBossRoomMusic", PreLineAnim = "FuryTaunt", PreLineWait = 0.35,
					Text = "I'm ready for you, Zag." },
			},
			FuryMiscStart10 =
			{
				{ Cue = "/VO/MegaeraField_0041", Speaker = "NPC_FurySister_01",
					PreLineFunctionName = "StartBossRoomMusic", PreLineAnim = "FuryTaunt", PreLineWait = 0.35,
					Text = "Not one step further, Zag." },
			},
			FuryMiscStart11 =
			{
				{ Cue = "/VO/MegaeraField_0052", Speaker = "NPC_FurySister_01",
					PreLineFunctionName = "StartBossRoomMusic", PreLineAnim = "FuryTaunt", PreLineWait = 0.35,
					Text = "I can't just let you off without a fight." },
			},
			FuryMiscStart12 =
			{
				{ Cue = "/VO/MegaeraField_0047", Speaker = "NPC_FurySister_01",
					PreLineFunctionName = "StartBossRoomMusic", PreLineAnim = "FuryTaunt", PreLineWait = 0.35,
					Text = "It's you again, is it." },
			},
		},

		Binks =
		{
			"Enemy_Fury_Idle_Bink",
			"Enemy_Fury_Run_Bink",
			"Enemy_Fury_Lunge_Bink",
			"Enemy_Fury_Beam_Bink",
			"Enemy_Fury_Lightning_Bink",
			"Enemy_Fury_WhipWhirl_Bink",
			"Enemy_Fury_Shielded_Bink",
			"Enemy_Fury_Dead_Bink",
			"Enemy_Fury_Taunt_Bink",
		},
	},

	-- Hydra
	HydraHeadImmortal =
	{
		InheritFrom = { "BaseVulnerableEnemy" },
		GenusName = "HydraHead",
		UseBossHealthBar = true,
		HealthBarTextId = "HydraHeadImmortal_Full",
		Groups = { "GroundEnemies" },
		Material = "Organic",
		IsAggroedSound = "/SFX/Enemy Sounds/HydraHead/EmoteAlerted",
		WipeEnemiesOnKill = true,
		RepulseOnNearbyInvulnerableHit = 400,

		OnDeathFunctionName = "HydraKillPresentation",
		OnDeathFunctionArgs = { Message = "HydraDefeatedMessage", StartPanTime = 1.5, EndPanTime = 3.5, StartSound = "/SFX/Enemy Sounds/HydraHead/EmoteAttacking", EndAngle = 270 },

		Binks =
		{
			"Enemy_Hydra_Roar_Bink",
			"Enemy_Hydra_OnHit_Bink",
			"Enemy_Hydra_MouthOpening_Bink",
			"Enemy_Hydra_Slam_Bink",
			"Enemy_Hydra_Idle_Bink",
			"Enemy_Hydra_Ranged_Bink",
		},
		OtherEnemyBinks =
		{
			"BloodlessNaked",
			"BloodlessGrenadier",
		},

		WeaponOptions =
		{
			"HydraLunge", "HydraBite", "HydraDart", "HydraSlam"
		},

		AIOptions =
		{
			HydraHeadImmortalAI,
		},
		ResetPositionId = 480903,

		DefaultAIData =
		{
			PostAttackCooldown = 0.0,
			--RetreatAfterAttack = true,
			RetreatTimeout = 1.0,
			AIBufferDistance = 600,
			AIAttackDistance = 600,
		},

		AIStages =
		{
			{ -- 100%
				RandomAIFunctionNames = { "HydraHeadImmortalAI" },
				AIData =
				{
					AIEndHealthThreshold = 0.75,
				},
				DisableRoomTraps = true,
			},
			{ -- 75% Heads
				SelectRandomAIStage = "AIStagesRank1",
				TransitionFunction = "HydraStageTransition1",
				TransitionAnimation = "EnemyHydraRoarPreAttack",
				TransitionSound = "/SFX/Enemy Sounds/HydraHead/EmoteAlerted",
				NewVulnerability = false,
				AIData =
				{
					AIEndWithSpawnedEncounter = true,
				},

				StageTransitionLines =
				{
					RandomRemaining = true,
					BreakIfPlayed = true,
					PreLineWait = 0.75,
					CooldownTime = 60,
					CooldownName = "HydraQuipPlayedRecently",
					UsePlayerSource = true,

					-- Not finished yet?
					{ Cue = "/VO/ZagreusField_0453" },
					-- Brought friends, have you?
					{ Cue = "/VO/ZagreusField_0454" },
					-- Want more?
					{ Cue = "/VO/ZagreusField_0455" },
				},
			},
			{ -- 75%
				RandomAIFunctionNames = { "HydraHeadImmortalAI" },
				NewVulnerability = true,
				TransitionFunction = "HydraStageTransition1",
				TransitionAnimation = "EnemyHydraRoarPreAttack",
				TransitionSound = "/SFX/Enemy Sounds/HydraHead/EmoteAlerted",
				UnequipWeapons = {"HydraBite", "HydraDart" },
				EquipRandomWeapon = { "HydraDartVolley" },
				AIData =
				{
					AIEndHealthThreshold = 0.50,
				},
				DisableRoomTraps = true,

				StageTransitionLines =
				{
					RandomRemaining = true,
					BreakIfPlayed = true,
					PreLineWait = 0.75,
					CooldownTime = 60,
					CooldownName = "HydraQuipPlayedRecently",
					UsePlayerSource = true,

					-- Keep 'em coming!
					{ Cue = "/VO/ZagreusField_0456" },
				},
			},
			{ -- 50% Heads
				NewVulnerability = false,
				SelectRandomAIStage = "AIStagesRank2",
				TransitionFunction = "HydraStageTransition1",
				TransitionAnimation = "EnemyHydraRoarPreAttack",
				TransitionSound = "/SFX/Enemy Sounds/HydraHead/EmoteAlerted",
				AIData =
				{
					AIEndWithSpawnedEncounter = true,
				},
			},
			{ -- 50%
				RandomAIFunctionNames = { "HydraHeadImmortalAI" },
				NewVulnerability = true,
				TransitionFunction = "HydraStageTransition1",
				TransitionAnimation = "EnemyHydraRoarPreAttack",
				TransitionSound = "/SFX/Enemy Sounds/HydraHead/EmoteAlerted",
				UnequipWeapons = { "HydraSlam" },
				EquipRandomWeapon = { "HydraSlamFrenzy" },
				AIData =
				{
					AIEndHealthThreshold = 0.25,
				},
				DisableRoomTraps = true,

				StageTransitionLines =
				{
					RandomRemaining = true,
					BreakIfPlayed = true,
					PreLineWait = 0.75,
					CooldownTime = 60,
					CooldownName = "HydraQuipPlayedRecently",
					UsePlayerSource = true,

					-- How many of these are there?
					{ Cue = "/VO/ZagreusField_0457" },
				},
			},
			{ -- 25% Heads
				SelectRandomAIStage = "AIStagesRank3",
				TransitionFunction = "HydraStageTransition1",
				TransitionAnimation = "EnemyHydraRoarPreAttack",
				TransitionSound = "/SFX/Enemy Sounds/HydraHead/EmoteAlerted",
				NewVulnerability = false,
				AIData =
				{
					AIEndWithSpawnedEncounter = true,
				},
			},
			{ -- 25%
				TransitionFunction = "HydraStageTransition1",
				TransitionAnimation = "EnemyHydraRoarPreAttack",
				TransitionSound = "/SFX/Enemy Sounds/HydraHead/EmoteAlerted",
				NewVulnerability = true,
				AIData =
				{
					AIEndHealthThreshold = 0.0,
				},
			},
		},

		AIStagesRank1 =
		{
			{
				RandomAIFunctionNames = { "HydraHeadImmortalAI" },
				SpawnEncounter = "HydraHeads1",
				EnableRoomTraps = false,
				AIWaitTime = 1,
			},
			{
				RandomAIFunctionNames = { "HydraHeadImmortalAI" },
				SpawnEncounter = "HydraHeads2",
				EnableRoomTraps = false,
				AIWaitTime = 1,
			},
			{
				RandomAIFunctionNames = { "HydraHeadImmortalAI" },
				SpawnEncounter = "HydraHeads8",
				EnableRoomTraps = false,
				AIWaitTime = 1,
			},
		},

		AIStagesRank2 =
		{
			{
				RandomAIFunctionNames = { "HydraHeadImmortalAI" },
				SpawnEncounter = "HydraHeads3",
				EnableRoomTraps = false,
				AIWaitTime = 1,
			},
			{
				RandomAIFunctionNames = { "HydraHeadImmortalAI" },
				SpawnEncounter = "HydraHeads7",
				EnableRoomTraps = false,
				AIWaitTime = 1,
			},
		},

		AIStagesRank3 =
		{
			{
				RandomAIFunctionNames = { "HydraHeadImmortalAI" },
				SpawnEncounter = "HydraHeads4",
				EnableRoomTraps = false,
				AIWaitTime = 1,
			},
			{
				RandomAIFunctionNames = { "HydraHeadImmortalAI" },
				SpawnEncounter = "HydraHeads5",
				EnableRoomTraps = false,
				AIWaitTime = 1,
			},
			{
				RandomAIFunctionNames = { "HydraHeadImmortalAI" },
				SpawnEncounter = "HydraHeads6",
				EnableRoomTraps = false,
				AIWaitTime = 1,
			},
		},

		DestroyTethersOnDeath = true,
		Tethers =
		{
			{ Name = "HydraNeck", Distance = 73, RetractSpeed = 400, TrackZRatio = 0.92, Count = 9 },
			{ Name = "HydraBase", Distance = 75 },
			{ Name = "AsphodelLavaRippleHydra", Distance = 15, GroupName = "Lava_FX" },
		},

		AmmoDropOnDeath =
		{
			Chance = 0,
			MinAmmo = 1,
			MaxAmmo = 1,
		},

		MoneyDropOnDeath =
		{
			Chance = 0,
		},

		GeneratorData =
		{
			DifficultyRating = 1,
		},
	},

	BaseHydraHead =
	{
		InheritFrom = { "BaseVulnerableEnemy" },
		GenusName = "HydraHead",
		Groups = { "GroundEnemies" },
		Material = "Organic",

		WeaponOptions =
		{
			"HydraBiteSmall"
		},

		AIOptions =
		{
			HydraHeadAI,
		},

		DefaultAIData =
		{
			PostAttackCooldown = 0.0,
			RetreatAfterAttack = true,
			AIBufferDistance = 400,
			SurroundDistance = 400,
			AIAttackDistance = 700,
			StandOffTime = 2.0,
			MaxAttackers = 1,
		},

		DestroyTethersOnDeath = true,
		Tethers =
		{
			{ Name = "HydraNeck", Distance = 60, RetractSpeed = 400, TrackZRatio = 0.92, Count = 9 },
			{ Name = "HydraBase", Distance = 75 },
			{ Name = "AsphodelLavaRippleHydra", Distance = 15, GroupName = "Lava_FX" },
		},

		AmmoDropOnDeath =
		{
			Chance = 0,
			MinAmmo = 1,
			MaxAmmo = 1,
		},

		MoneyDropOnDeath =
		{
			Chance = 0,
		},

		GeneratorData =
		{
			DifficultyRating = 20,
		},
	},

	HydraHeadRanged =
	{
		InheritFrom = { "BaseHydraHead" },

		Tethers =
		{
			{ Name = "HydraNeckRanged", Distance = 73, RetractSpeed = 400, TrackZRatio = 0.92, Count = 9 },
			{ Name = "HydraBaseRanged", Distance = 75, GroupName = "FX_Terrain" },
			{ Name = "AsphodelLavaRippleHydra", Distance = 15, GroupName = "Lava_FX" },
		},

		WeaponOptions =
		{
			"HydraBite", "HydraLavaSpit"
		},
	},

	HydraHeadSupport =
	{
		InheritFrom = { "BaseHydraHead" },

		Tethers =
		{
			{ Name = "HydraNeckSupport", Distance = 73, RetractSpeed = 400, TrackZRatio = 0.92, Count = 9 },
			{ Name = "HydraBaseSupport", Distance = 75, GroupName = "FX_Terrain" },
			{ Name = "AsphodelLavaRippleHydra", Distance = 15, GroupName = "Lava_FX" },
		},

		WeaponOptions =
		{
			"HydraBite", "HydraRoar", "HydraSummon"
		},
	},

	HydraHeadMelee =
	{
		InheritFrom = { "BaseHydraHead" },

		Tethers =
		{
			{ Name = "HydraNeckMelee", Distance = 73, RetractSpeed = 400, TrackZRatio = 0.92, Count = 9 },
			{ Name = "HydraBaseMelee", Distance = 75, GroupName = "FX_Terrain" },
			{ Name = "AsphodelLavaRippleHydra", Distance = 15, GroupName = "Lava_FX" },
		},

		WeaponOptions =
		{
			"HydraBite", "HydraSlam"
		},
	},

	HydraTooth =
	{
		InheritFrom = { "BaseVulnerableEnemy" },

		PreAttackDuration = 5.0,
		PostAttackCooldown = 0.0,

		AIOptions = { AttackAndDie },
		DisplayAttackTimer = true,
		AttackTimerOffsetY = -50,
		WeaponOptions =
		{
			"HydraSpawns",
		},
	},

	Fiend =
	{
		InheritFrom = { "BaseVulnerableEnemy" },

		--Color = { 155, 255, 255, 255 },
		Groups = { "FlyingEnemies" },

		Material = "Metal",

		UseBossHealthBar = true,
		--FireAnimation = "PlayerLargeAuraTurnOn",
		--PostAttackAnimation = "PlayerLargeIdle",
		AIAttackDistance = 400,
		AIBufferDistance = 800,
		PreAttackDuration = 2.0,
		PostAttackDuration = 3.0,
		AIMoveWithinRangeTimeout = 4.0,

		PreAttackSound = "/Leftovers/SFX/CurSprint",

		HealthBarOffsetY = -300,
		WipeEnemiesOnKill = true,

		WeaponOptions =
		{
			"FiendMelee",
		},

		DumbFireWeapons =
		{
			{ Name = "FiendRangedWeapon", FireTicks = 1, FireInterval = 7, AngleToHero = false },
			{ Name = "FiendNova", FireTicks = 1, FireInterval = 13, AngleToHero = false },
			{ Name = "FiendRoar", FireTicks = 1, FireInterval = 19, AngleToHero = false },
		},

		AIOptions =
		{
			AttackerAI,
		},

		Portrait = "Portrait_Hero_01",

		InteractTextLineSets =
		{
			FiendFirstMeeting =
			{
				PlayOnce = true,
				{ Cue = "", Speaker = "NPC_Hero_01",
					Text = "You're not supposed to be here. And, for that matter, neither am I." },

				{ Portrait = "Portrait_Zag_Serious_01", Speaker = "CharProtag", Cue = "",
					Text = "You!! I thought we cut you already!" },

				{ Cue = "", Speaker = "NPC_Hero_01",
					--PreLineAnim = "PlayerLargeAuraTurnOn",
					PreLineWait = 0.35,
					Text = "The only demigod who's going to get cut is you, my friend." },
			},
		},
	},

	-- Traps
	BaseTrap =
	{
		InheritFrom = { "IsNeutral" },
		AllyKillHelpText = "TrapKill",
		RequiredKill = false,
		AggroMinimumDistance = 500,
		StartAggroed = true,
		TriggersOnHitEffects = false,
	},

	AthenaShield =
	{
		InheritFrom = { "IsNeutral" },
		RequiredKill = false,
		AlwaysTraitor = true,
		HideHealthBar = true,
		MeterMultiplier = 0,
		WeaponName = "AthenaShieldAuraBlast",
	},

	TrapPadDisabled =
	{
		InheritFrom = { "BaseTrap" },
	},

	TrapFissureDisabled =
	{
		InheritFrom = { "BaseTrap" },
	},

	HazardPoint =
	{
		InheritFrom = { "BaseTrap" },
	},

	SpikeTrap =
	{
		InheritFrom = { "BaseTrap" },

		PreAttackDuration = 0.2,
		PostAttackCooldown = 2.0,

		TargetGroups = { "GroundEnemies", "HeroTeam", "DestructibleGeo" },
		IdleAnimation = "SpikeTrapIdle",
		PreAttackAnimation = "SpikeTrapPreFire",
		PreAttackSound = "/SFX/SpikeTrapSetWithShake",
		PostAttackAnimation = "SpikeTrapPressed",
		ReloadingLoopSound = "/SFX/TrapSettingLoop",
		ReloadedSound = "/SFX/TrapSet",
		DisabledAnimation = "SpikeTrapDeactivated",

		Material = "MetalObstacle",

		WeaponOptions =
		{
			"SpikeTrapWeapon",
		},
		AIOptions =
		{
			AttackOnlyGroups,
		},
		AIAttackDistance = 100,
		AIResetDistance = 110,
		ToggleTrap = true
	},

	GasTrapPassive =
	{
		InheritFrom = { "BaseTrap" },

		IdleAnimation = "GasTrapActivated",
		PreAttackAnimation = "GasTrapActivated",
		DisabledAnimation = "TrapFissureDisabled",

		PreAttackDuration = 3.0,
		PostAttackCooldownMin = 15.0,
		PostAttackCooldownMax = 20.0,
		PreAttackColor = Color.White,

		WakeUpDelayMin = 5.0,
		WakeUpDelayMax = 15.0,

		TargetGroups = { "GroundEnemies", "FlyingEnemies", "HeroTeam" },
		-- ReloadingLoopSound = "/SFX/TrapSettingLoop",
		ReloadedSound = "/SFX/TrapSet",
		PostAttackFlash = false,

		WeaponOptions =
		{
			"PoisonGasWeapon",
		},
		AIOptions =
		{
			PassiveAttack,
		},
		TargetGroups = { "GroundEnemies", "HeroTeam" },
		AIAttackDistance = 100,
		AIResetDistance = 110,
		ToggleTrap = true,
	},

	SpikeCube =
	{
		InheritFrom = { "BaseTrap" },

		PreAttackDuration = 0.01,
		PostAttackCooldown = 0.75,

		--RequiredVictimVelocity = 1000,
		Color = { 255, 0, 0, 255 },

		AttackWarningAnimation = "LobWarningDecal",
		AttackWarningAnimationRadius = 210,

		TargetGroups = { "GroundEnemies", "FlyingEnemies", "HeroTeam" },

		Material = "MetalObstacle",

		WeaponOptions =
		{
			"SpikeWallWeapon",
		},
		AIOptions =
		{
			CollisionRetaliate,
		},
		ToggleTrap = true,
	},

	BlastCubeFused =
	{
		InheritFrom = { "BaseTrap" },

		SkipDamageText = true,
		HideHealthBar = true,
		HideLevelDisplay = true,

		FuseDuration = 1.5,
		FuseAnimation = "BlastCubeLit",
		FuseWarningAnimation = "BlastWarningDecal",
		FuseWarningWeapon = "BlastCubeExplosion",

		OnDeathShakeScreenSpeed = 350,
		OnDeathShakeScreenDistance = 8,
		OnDeathShakeScreenDuration = 0.65,
		OnDeathShakeScreenFalloff = 1500,

		OnDamagedFunctionName = "ActivateFuse",

		TargetGroups = { "GroundEnemies", "FlyingEnemies", "HeroTeam" },
	},

	BloodMine =
	{
		InheritFrom = { "BaseTrap" },
		SkipDamageText = true,
		HideHealthBar = true,
		HideLevelDisplay = true,

		FuseWarningAnimation = "BlastWarningDecal",

		TargetGroups = { "GroundEnemies", "FlyingEnemies", "HeroTeam" },

		OnDamagedFunctionName = "ActivateFuse",

		AIOptions =
		{
			MineAI,
		},
		AIAttackDistance = 100,

		FuseAnimation = "BloodMineActivated",
		FuseWarningWeapon = "BloodMineBlast2",
		FuseDuration = 1.0,
		TriggerDistance = 225,
		WakeUpDelay = 1.5,
	},

	AliceTestEnemy =
	{
		InheritFrom = { "BaseVulnerableEnemy" },
		Material = "MetalObstacle",

		AggroIfLastAlive = true,
		PreAttackDuration = 0.5,
		FireDuration = 0.1,
		PostAttackDuration = 0.5,

		AIRequireProjectileLineOfSight = false,
		AIRequireUnitLineOfSight = false,
		AILineOfSightBuffer = 80,
		AIAngleTowardsPlayerWhileFiring = false,
		AIAimLineDuringCharge = false,
		AITrackTargetDuringCharge = false,

		WeaponOptions =
		{
			"BaseAliceWeapon",
			"BaseAliceLaser",
		},

		DefaultAIData =
		{
			PreAttackSound = "/SFX/Enemy Sounds/Brimstone/CrystalTargetAcquired",
			PreAttackEndShake = true,
		},
		AIOptions =
		{
			AliceTestAI,
		},
	},

	BaseBreakable =
	{
		InheritFrom = { "IsNeutral" },
		GenusName = "Breakable",
		HideHealthBar = true,
		HideLevelDisplay = true,
		SkipDamageText = true,
		RequiredKill = false,
		OnKillGlobalVoiceLines = "BreakableDestroyedVoiceLines",
		KillsRequiredForVoiceLines = 2,
	},

	Breakable =
	{
		InheritFrom = { "BaseBreakable" },
		MeterMultiplier = 0,

		AmmoDropOnDeath =
		{
			Chance = 0.03,
			MinAmmo = 1,
			MaxAmmo = 1,
		},

		MoneyDropOnDeath =
		{
			Chance = 0,
			IgnoreRoomMoneyStore = true,
		},

		ValueOptions =
        {
			{
				Chance = 0.0001,
                MoneyDropOnDeath = { Chance = 1.0, MinParcels = 2, MaxParcels = 2, MinValue = 25, MaxValue = 25, IgnoreRoomMoneyStore = true, },
				Animation = "BreakableHighValueIdleSuper",
            },
			{
				Chance = 0.001,
                MoneyDropOnDeath = { Chance = 1.0, MinParcels = 1, MaxParcels = 1, MinValue = 11, MaxValue = 20, IgnoreRoomMoneyStore = true, },
				Animation = "BreakableHighValueIdle",
            },
			{
                Chance = 0.05,
                MoneyDropOnDeath = { Chance = 1.0, MinParcels = 1, MaxParcels = 1, MinValue = 10, MaxValue = 10, IgnoreRoomMoneyStore = true, },
				Animation = "BreakableHighValueIdle",
            },
        },
	},

	Breakable2 =
	{
		InheritFrom = { "Breakable" },
	},

	Breakable3 =
	{
		InheritFrom = { "Breakable" },
	},

	BreakableAsphodel =
	{
		InheritFrom = { "BaseBreakable" },

		MeterMultiplier = 0,

		AmmoDropOnDeath =
		{
			Chance = 0.03,
			MinAmmo = 1,
			MaxAmmo = 1,
		},

		MoneyDropOnDeath =
		{
			Chance = 0.1,
			MinParcels = 1,
			MaxParcels = 1,
			ValueMultiplier = 1.0
		},

		ValueOptions =
        {
			{
				Chance = 0.0001,
                MoneyDropOnDeath = { Chance = 1.0, MinParcels = 2, MaxParcels = 2, MinValue = 25, MaxValue = 25, IgnoreRoomMoneyStore = true, },
				Animation = "BreakableHighValueIdleSuper",
            },
			{
				Chance = 0.001,
                MoneyDropOnDeath = { Chance = 1.0, MinParcels = 1, MaxParcels = 1, MinValue = 11, MaxValue = 20, IgnoreRoomMoneyStore = true, },
				Animation = "BreakableHighValueIdle",
            },
			{
                Chance = 0.05,
                MoneyDropOnDeath = { Chance = 1.0, MinParcels = 1, MaxParcels = 1, MinValue = 10, MaxValue = 10, IgnoreRoomMoneyStore = true, },
				Animation = "BreakableHighValueIdle",
            },
        },
	},

	BreakableAsphodelHeal =
	{
		InheritFrom = { "BaseBreakable" },


		HealDropOnDeath =
		{
			Chance = 1.0,
			Name = "HealDropMinor",
			Radius = 50,
		},

		MeterMultiplier = 0,
	},

	BreakableHighValue =
	{
		InheritFrom = { "Breakable" },

		MoneyDropOnDeath =
		{
			Chance = 1.0,
			MinParcels = 1,
			MaxParcels = 1,
			MinValue = 10,
			MaxValue = 10,
		},

		OnKillGlobalVoiceLines = "BreakableHighValueDestroyedVoiceLines",
		KillsRequiredForVoiceLines = 1,
	},

	LightningStorm =
	{
		InheritFrom = { "IsNeutral" },
		PreAttackDuration = 0.0,
		PostAttackCooldown = 3.50,

		AttackRadius = 350,
		AttackRadiusIncrease = 100,
		LightningCount = 1,
		LightningCountIncrease = 3,
		MaxLightningCount = 15,

		LightningDelayMin = 0.1,
		LightningDelayMax = 0.2,

		WeaponOptions =
		{
			"LightningStrikePassiveWeapon",
		},
		AIOptions =
		{
			LightningStormAI
		},
	},

	LightningStrikePassive =
	{
		InheritFrom = { "BaseTrap" },

		PreAttackDuration = 0.5,
		PostAttackCooldown = 1.0,
		PreAttackColor = Color.White,

		TargetGroups = { "GroundEnemies", "FlyingEnemies", "HeroTeam" },
		-- ReloadingLoopSound = "/SFX/TrapSettingLoop",
		ReloadedSound = "/SFX/TrapSet",

		WeaponOptions =
		{
			"LightningStrikePassiveWeapon",
		},
		AIOptions =
		{
			AttackAndDie,
		},
	},

	DartTrap =
	{
		InheritFrom = { "BaseTrap" },

		PreAttackDuration = 0.2,
		PostAttackCooldown = 2.0,

		TargetGroups = { "GroundEnemies", "HeroTeam" },
		LinkedEnemy = "DartTrapEmitter",
		IdleAnimation = "DartTrapIdle",
		PreAttackAnimation = "DartTrapPreFire",
		PreAttackSound = "/SFX/TrapSet",
		PostAttackAnimation = "DartTrapPressed",
		ReloadingLoopSound = "/SFX/TrapSettingLoop",
		ReloadedSound = "/Leftovers/Menu Sounds/TalismanMetalClankDown",
		AIFireTicksMin = 3,
		AIFireTicksMax = 3,
		AIFireTicksCooldown = 0.15,
		AIAimLineDuringCharge = true,
		AITrackTargetDuringCharge = false,

		DisabledAnimation = "DartTrapDeactivated",

		WeaponOptions =
		{
			"DartTrapWeapon",
		},
		AIOptions =
		{
			RemoteAttack,
		},
		AIAttackDistance = 100,
		AIResetDistance = 110,
		ToggleTrap = true
	},

	DartTrapEmitter =
	{
		InheritFrom = { "IsNeutral" },
		Type = "Trap",

		PreAttackAnimation = "DartTrapEmitterFire",
		PostAttackAnimation = "DartTrapEmitterReturnToIdle",

		Material = "MetalObstacle",

		WeaponOptions =
		{
			"DartTrapWeapon",
		},
	},

	LavaWave =
	{
		InheritFrom = { "BaseTrap" },
		PreAttackDuration = 3.0,
		PostAttackCooldown = 0.5,
		PreAttackColor = Color.Red,

		TargetGroups = { "GroundEnemies", "FlyingEnemies", "HeroTeam" },
		PreAttackSound = "/SFX/TrapSet",
		-- ReloadingLoopSound = "/SFX/TrapSettingLoop",
		ReloadedSound = "/Leftovers/Menu Sounds/TalismanMetalClankDown",

		Material = "MetalObstacle",

		AIAimLine = "EnemyAimLine",
		AIAimLineDuringCharge = true,
		AITrackTargetDuringCharge = false,
		AIAngleTowardsPlayerWhileFiring = false,

		WeaponOptions =
		{
			"LavaWave",
		},
		AIOptions =
		{
			AttackAndDie,
		},
	},

	LavaSplash =
	{
		InheritFrom = { "BaseTrap" },
		PreAttackDuration = 4.0,
		PostAttackCooldown = 2.0,
		PreAttackColor = Color.Red,

		TargetGroups = { "GroundEnemies", "FlyingEnemies", "HeroTeam" },
		--PreAttackSound = "/SFX/TrapSet",
		--ReloadingLoopSound = "/SFX/TrapSettingLoop",
		ReloadedSound = "/Leftovers/Menu Sounds/TalismanMetalClankDown",

		Material = "MetalObstacle",

		WeaponOptions =
		{
			"LavaSplash",
		},
		AIOptions =
		{
			AttackAndDie,
		},
		DestroyOnTrapDisable = true,
	},

	LavaTile =
	{
		InheritFrom = { "BaseTrap" },
		TriggersOnHitEffects = false,
		PreAttackDuration = 0.0,
		PostAttackCooldown = 0.01,

		--AttackWarningAnimation = "DamagePreviewSpikeTrap",
		--AttackWarningAnimationRadius = 210,
		TargetGroups = { "GroundEnemies", "FlyingEnemies", "HeroTeam" },
		--IdleAnimation = "SpikeTrapIdle",
		--PreAttackAnimation = "SpikeTrapPreFire",
		PreAttackSound = "/SFX/SpikeTrapSetWithShake",
		--PostAttackAnimation = "SpikeTrapPressed",
		-- ReloadingLoopSound = "/SFX/TrapSettingLoop",
		ReloadedSound = "/SFX/TrapSet",
		DefaultAIData =
		{
			PointOnlyCollision = true,
		},

		Material = "MetalObstacle",

		WeaponOptions =
		{
			"LavaTileWeapon",
		},
		AIOptions =
		{
			FireAndQuit,
		},
	},

	LavaTileTriangle01 =
	{
		InheritFrom = { "LavaTile" },
		WeaponOptions =
		{
			"LavaTileTriangle01Weapon",
		},
	},

	LavaTileTriangle02 =
	{
		InheritFrom = { "LavaTile" },
		WeaponOptions =
		{
			"LavaTileTriangle02Weapon",
		},
	},



	-- NOT IN USE
	--[[HighMeterMelee =
	{
		InheritFrom = { "BaseVulnerableEnemy" },

		Color = { 255, 255, 55, 255 },
		Groups = { "GroundEnemies", "TrainingEnemies" },

		Material = "Bone",

		AITurnDelayMin = 5.0,
		AITurnDelayMax = 10.0,

		MeterMultiplier = 10,
		RespawnInPlaceOnDeath = true,
		RespawnDuration = 1.85,

		WeaponOptions =
		{
			"HeavyMelee",
		},

		AIOptions =
		{
			TrainingAI,
		},

		MoneyDropOnDeath =
		{
			Chance = 0,
			MinParcels = 2,
			MaxParcels = 4,
		},
	},]]
}

OverwriteTableKeys( EnemyData, UnitSetData.Enemies )

StatusAnimations =
{
	WantsToTalk = "StatusIconWantsToTalk",
	Speaking = "StatusIconSpeaking",
	Charmed = "StatusIconNPCCharmed"
}