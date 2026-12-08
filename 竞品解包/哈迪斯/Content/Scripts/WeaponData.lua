WeaponData =
{
	BaseUnlockableWeapon =
	{
		UsePromptOffsetX = 64,
		UsePromptOffsetY = -64,
		StartingWeapon = true,
		KeyCost = 1,
	},

	RangedWeapon =
	{
		UpgradeChoiceText = "UpgradeChoiceMenu_Ranged",

		--ChargeCameraMotion = { ZoomType = "Overshoot", Fraction = 1.04, Duration = 0.22 },
		--FireCameraMotion = { ZoomType = "Ease", Fraction = 1.0, Duration = 0.1 },
		--HitScreenshake = { Distance = 3, Speed = 1000, Duration = 0.05, FalloffSpeed = 3000 },

		FireRumbleParameters =
		{
			{ ScreenPreWait = 0.06, Fraction = 0.17, Duration = 0.17 },
		},

		StoreAmmoOnHit = 1,
		AmmoDropDelay = 16,

		CauseImpactReaction = true,
		ImpactReactionHitsOverride = 10,

		NotReadySound = "/Leftovers/SFX/OutOfAmmo2",
		NotReadyText = "OutOfAmmo_Alt",
		NotReadyAmmoPackText = "RetrieveAmmo",
		NotReadyAmmoInEnemyText = "RetrieveAmmoFromEnemy",
		NotReadyPulseStoredAmmo = true,
		--SkipAttackNotReadySounds = true,

		Sounds =
		{
			ChargeSounds =
			{
				{
					Name = "/Leftovers/SFX/AuraCharge",
					StoppedBy = { "ChargeCancel", "Fired" }
				}
			},
			FireSounds =
			{
				{
					-- StoppedBy = { "SpeechFromCue" }
				},
			},

			ImpactSounds =
			{
				Invulnerable = "/SFX/Player Sounds/ZagreusBloodshotImpact",
				Armored = "/SFX/Player Sounds/ZagreusShieldRicochet",
				Bone = "/SFX/Player Sounds/ZagreusBloodshotImpact",
				Brick = "/SFX/Player Sounds/ZagreusBloodshotImpact",
				Stone = "/SFX/Player Sounds/ZagreusBloodshotImpact",
				Organic = "/SFX/Player Sounds/ZagreusBloodshotImpact",
				StoneObstacle = "/SFX/Player Sounds/ZagreusBloodshotImpact",
				BrickObstacle = "/SFX/Player Sounds/ZagreusBloodshotImpact",
				MetalObstacle = "/SFX/Player Sounds/ZagreusBloodshotImpact",
			},
		},

		HitSimSlowParameters =
		{
			{ ScreenPreWait = 0.02, Fraction = 0.3, LerpTime = 0 },
			{ ScreenPreWait = 0.02, Fraction = 1.0, LerpTime = 0.07 },
		},

		Binks =
		{
			"ZagreusRangedWeapon_Bink"
		},
	},

	MonsterWeapon =
	{
		InheritFrom = { "BaseUnlockableWeapon", },
		UpgradeChoiceText = "UpgradeChoiceMenu_Melee",

		RequiredMinCompletedRuns = 6,
		KeyCost = 10,

		--FireScreenshake = { Distance = 2, Speed = 300, FalloffSpeed = 0, Duration = 0.1, Angle = 90 },

		EquipVoiceLines =
		{
			RandomRemaining = true,
			BreakIfPlayed = true,
			PreLineWait = 0.35,
			PlayOnceFromTableThisRun = true,

			-- Tartarum, the Flame of Agony; I need you to burn my enemies.
			{ Cue = "/VO/ZagreusField_0155", PlayOnce = true, },
			-- Let's go with this one.
			{ Cue = "/VO/ZagreusField_0358", RequiredPlayed = "/VO/ZagreusField_0155" },
			-- Think I'll try this one.
			{ Cue = "/VO/ZagreusField_0156",RequiredPlayed = "/VO/ZagreusField_0155" },
		},

		Sounds =
		{
			FreshFireSounds =
			{
				{ Name = "/VO/ZagreusEmotes/EmoteRangedALT3" },
				{
					Name = "/SFX/Enemy Sounds/Brimstone/CrystalBeamAttackLoop",
					StoppedBy = { "TriggerRelease" }
				},
			},
			FireSounds =
			{
				{ Name = "/SFX/Player Sounds/BowFire" },
			},
			ImpactSounds =
			{
				Invulnerable = "/SFX/Player Sounds/ZagreusShieldRicochet",
				Armored = "/SFX/Player Sounds/ZagreusShieldRicochet",
				Bone = "/SFX/ArrowMetalBoneSmash",
				Brick = "/SFX/ArrowMetalStoneClang",
				Stone = "/SFX/ArrowMetalStoneClang",
				Organic = "/SFX/ArrowImpactSplatter",
				StoneObstacle = "/SFX/ArrowWallHitClankSmall",
				BrickObstacle = "/SFX/ArrowWallHitClankSmall",
				MetalObstacle = "/SFX/ArrowWallHitClankSmall",
			},
		},
	},

	BowWeapon =
	{
		InheritFrom = { "BaseUnlockableWeapon", },
		EquippedKitAnimation = "WeaponBowFloatingIdleOff",
		UnequippedKitAnimation = "WeaponBowFloatingIdle",
		BonusUnequippedKitAnimation = "WeaponBowFloatingIdleBonus",
		UpgradeChoiceText = "UpgradeChoiceMenu_Melee",
		DashWeapon = "BowWeaponDash",
		SecondaryWeapon = "BowSplitShot",
		KeyCost = 1,

		ChargeCameraMotion = { ZoomType = "Overshoot", Fraction = 0.95, Duration = 0.6 },
		FireCameraMotion = { ZoomType = "Ease", Fraction = 1.0, Duration = 0.06 },

		--FireScreenshake = { Distance = 2, Speed = 300, FalloffSpeed = 0, Duration = 0.1, Angle = 90 },
		--HitScreenshake = { Distance = 6, Speed = 3000, FalloffSpeed = 0, Duration = 0.1, Angle = 90 },

		HitSimSlowParameters =
		{
			{ ScreenPreWait = 0.02, Fraction = 0.1, LerpTime = 0 },
			{ ScreenPreWait = 0.04, Fraction = 1.0, LerpTime = 0.1 },
		},

		FireRumbleParameters =
		{
			{ ScreenPreWait = 0.02, RightFraction = 0.3, Duration = 0.15 },
		},


		EquipVoiceLines =
		{
			RandomRemaining = true,
			BreakIfPlayed = true,
			PreLineWait = 0.35,
			PlayOnceFromTableThisRun = true,

			-- Coronacht, the Heart-Seaker; let's deal some death.
			{ Cue = "/VO/ZagreusField_0154", PlayOnce = true, },
			-- Let's go with this one.
			{ Cue = "/VO/ZagreusField_0358", RequiredPlayed = "/VO/ZagreusField_0154" },
			-- Think I'll try this one.
			{ Cue = "/VO/ZagreusField_0156", RequiredPlayed = "/VO/ZagreusField_0154" },
		},

		Sounds =
		{
			FireSounds =
			{
				PerfectChargeSounds =
				{
					{ Name = "/SFX/Player Sounds/ZagreusCriticalFire" },
					{ Name = "/VO/ZagreusEmotes/EmoteAttacking_BowPowerShot" },
					{ Name = "/SFX/Player Sounds/ZagreusBowFire" },
				},
				ImperfectChargeSounds =
				{
					{ Name = "/VO/ZagreusEmotes/EmoteAttacking_Bow"},
					{ Name = "/SFX/Player Sounds/ZagreusBowFire" },
				},
				{ Name = "/Leftovers/SFX/AuraOn"},
			},
			ChargeSounds =
			{
				{
					Name = "/SFX/Player Sounds/ZagreusBowChargeup" ,
					StoppedBy = { "ChargeCancel", "TriggerRelease", "Fired" },
				},
			},
			ImpactSounds =
			{
				Invulnerable = "/SFX/SwordWallHitClank",
				Armored = "/SFX/Player Sounds/ZagreusShieldRicochet",
				Bone = "/SFX/ArrowMetalBoneSmash",
				Brick = "/SFX/ArrowMetalStoneClang",
				Stone = "/SFX/ArrowMetalStoneClang",
				Organic = "/SFX/ArrowImpactSplatter",
				StoneObstacle = "/SFX/ArrowWallHitClankSmall",
				BrickObstacle = "/SFX/ArrowWallHitClankSmall",
				MetalObstacle = "/SFX/ArrowWallHitClankSmall",
			},
		},

		Binks =
		{
			"ZagreusBow_Bink",
			"ZagreusBowRapidFire_Bink",
		},

		Upgrades = { },
	},

	BowSplitShot =
	{
		StartingWeapon = false,
		CodexWeaponName = "BowWeapon",

		--ChargeCameraMotion = { ZoomType = "Overshoot", Fraction = 0.96, Duration = 0.6 },
		--FireCameraMotion = { ZoomType = "Ease", Fraction = 1.0, Duration = 0.06 },

		--FireScreenshake = { Distance = 2, Speed = 300, FalloffSpeed = 0, Duration = 0.1, Angle = 90 },
		--HitScreenshake = { Distance = 6, Speed = 3000, FalloffSpeed = 0, Duration = 0.1, Angle = 90 },

		HitSimSlowParameters =
		{
			{ ScreenPreWait = 0.02, Fraction = 0.1, LerpTime = 0 },
			{ ScreenPreWait = 0.02, Fraction = 1.0, LerpTime = 0.1 },
		},

		FireRumbleParameters =
		{
			{ ScreenPreWait = 0.02, LeftFraction = 0.225, Duration = 0.15 },
			{ ScreenPreWait = 0.17, LeftFraction = 0.225, Duration = 0.15 },
			{ ScreenPreWait = 0.17, RightFraction = 0.225, Duration = 0.2 },
			--{ ScreenPreWait = 0.20, RightFraction = 0.6, Duration = 0.3 },
		},

		Sounds =
		{
			FireSounds =
			{
				{ Name = "/VO/ZagreusEmotes/EmoteRanged", },
				{ Name = "/Leftovers/SFX/AuraOn"},
			},
			ImpactSounds =
			{
				Invulnerable = "/SFX/SwordWallHitClank",
				Armored = "/SFX/Player Sounds/ZagreusShieldRicochet",
				Bone = "/SFX/ArrowMetalBoneSmash",
				Brick = "/SFX/ArrowMetalStoneClang",
				Stone = "/SFX/ArrowMetalStoneClang",
				Organic = "/SFX/ArrowImpactSplatter",
				StoneObstacle = "/SFX/ArrowWallHitClankSmall",
				BrickObstacle = "/SFX/ArrowWallHitClankSmall",
				MetalObstacle = "/SFX/ArrowWallHitClankSmall",
			},
		},

		Upgrades =
		{

		},
	},

	BowWeaponDash =
	{
		StartingWeapon = false,
		CodexWeaponName = "BowWeapon",

		HitSimSlowParameters =
		{
			{ ScreenPreWait = 0.02, Fraction = 0.1, LerpTime = 0 },
			{ ScreenPreWait = 0.07, Fraction = 1.0, LerpTime = 0.1 },
		},

		FireRumbleParameters =
		{
			{ ScreenPreWait = 0.02, RightFraction = 0.5, Duration = 0.2 },
		},

		Sounds =
		{
			FireSounds =
			{
				PerfectChargeSounds =
				{
					{ Name = "/Leftovers/SFX/AuraPerfectThrow" },
					{ Name = "/VO/ZagreusEmotes/EmoteAttacking_BowPowerShot" },
				},
				ImperfectChargeSounds =
				{
					{ Name = "/VO/ZagreusEmotes/EmoteAttacking_Bow"},
					{ Name = "/SFX/Player Sounds/BowFire" },
				},
				{ Name = "/Leftovers/SFX/AuraOn"},
			},
			ChargeSounds =
			{
				{
					Name = "/SFX/Player Sounds/ZagreusBowChargeup" ,
					StoppedBy = { "ChargeCancel", "TriggerRelease", "Fired" },
				},
			},
			ImpactSounds =
			{
				Invulnerable = "/SFX/SwordWallHitClank",
				Armored = "/SFX/Player Sounds/ZagreusShieldRicochet",
				Bone = "/SFX/ArrowMetalBoneSmash",
				Brick = "/SFX/ArrowMetalStoneClang",
				Stone = "/SFX/ArrowMetalStoneClang",
				Organic = "/SFX/ArrowImpactSplatter",
				StoneObstacle = "/SFX/ArrowWallHitClankSmall",
				BrickObstacle = "/SFX/ArrowWallHitClankSmall",
				MetalObstacle = "/SFX/ArrowWallHitClankSmall",
			},
		},

		Upgrades =
		{

		},
	},

	ShieldWeapon =
	{
		InheritFrom = { "BaseUnlockableWeapon", },
		EquippedKitAnimation = "WeaponShieldFloatingIdleOff",
		UnequippedKitAnimation = "WeaponShieldFloatingIdle",
		BonusUnequippedKitAnimation = "WeaponShieldFloatingIdleBonus",
		UpgradeChoiceText = "UpgradeChoiceMenu_Melee",
		DashWeapon ="ShieldWeaponDash",
		ExpireDashWeaponOnDash = true,
		SecondaryWeapon = "ShieldThrow",
		KeyCost = 3,

		--FireScreenshake = { Distance = 6, Speed = 300, FalloffSpeed = 4000, Duration = 0.1, DynamicAngleOffset = 0 },

		HitSimSlowParameters =
		{
			{ ScreenPreWait = 0.02, Fraction = 0.01, LerpTime = 0 },
			{ ScreenPreWait = 0.06, Fraction = 0.30, LerpTime = 0.06 },
			{ ScreenPreWait = 0.04, Fraction = 1.0, LerpTime = 0.06 },
		},

		HitRumbleParameters =
		{
			{ ScreenPreWait = 0.0, RightFraction = 0.15, Duration = 0.15 },
		},

		EquipVoiceLines =
		{
			RandomRemaining = true,
			BreakIfPlayed = true,
			PreLineWait = 0.35,
			PlayOnceFromTableThisRun = true,

			-- Aegis, Shield of Chaos; lend me your power.
			{ Cue = "/VO/ZagreusField_0152", PlayOnce = true, },
			-- Let's go with this one.
			{ Cue = "/VO/ZagreusField_0358", RequiredPlayed = "/VO/ZagreusField_0152" },
			-- Think I'll try this one.
			{ Cue = "/VO/ZagreusField_0156", RequiredPlayed = "/VO/ZagreusField_0152" },
		},

		Sounds =
		{
			FireSounds =
			{
				{ Name = "/VO/ZagreusEmotes/EmoteAttacking_Shield" },
				{ Name = "/SFX/Player Sounds/ZagreusShieldSwipe" },
			},
			ImpactSounds =
			{
				Invulnerable = "/SFX/SwordWallHitClank",
				Armored = "/SFX/Player Sounds/ZagreusShieldRicochet",
				Bone = "/SFX/MetalBoneSmashSHIELD",
				Brick = "/SFX/MetalStoneClangSHIELD",
				Stone = "/SFX/MetalStoneClangSHIELD",
				Organic = "/SFX/MetalOrganicHitSHIELD",
				StoneObstacle = "/SFX/Player Sounds/ShieldObstacleHit",
				BrickObstacle = "/SFX/Player Sounds/ShieldObstacleHit",
				MetalObstacle = "/SFX/Player Sounds/ShieldObstacleHit",
			},
		},

		Upgrades = { },

		Binks = {
			"ZagreusShieldThrowReceive_Bink",
			"ZagreusShieldQuickAttack_Bink",
			"ZagreusShieldAttack_Bink",
			"ZagreusShieldRun_Bink",
			"ZagreusShieldWalk_Bink",
			"ZagreusShieldIdle_Bink",
		},
	},

	ShieldWeaponDash =
	{
		StartingWeapon = false,
		CodexWeaponName = "ShieldWeapon",

		HitRumbleParameters =
		{
			{ ScreenPreWait = 0.0, RightFraction = 0.15, Duration = 0.15 },
		},

		Sounds =
		{
			FireSounds =
			{
				{ Name = "/VO/ZagreusEmotes/EmoteAttacking_Shield" },
				{ Name = "/SFX/Player Sounds/ZagreusShieldSwipe" },
			},
			ImpactSounds =
			{
				Invulnerable = "/SFX/SwordWallHitClank",
				Armored = "/SFX/Player Sounds/ZagreusShieldRicochet",
				Bone = "/SFX/MetalBoneSmashSHIELD",
				Brick = "/SFX/MetalStoneClangSHIELD",
				Stone = "/SFX/MetalStoneClangSHIELD",
				Organic = "/SFX/MetalOrganicHitSHIELD",
				StoneObstacle = "/SFX/Player Sounds/ShieldObstacleHit",
				BrickObstacle = "/SFX/Player Sounds/ShieldObstacleHit",
				MetalObstacle = "/SFX/Player Sounds/ShieldObstacleHit",
			},
		},

		HitSimSlowParameters =
		{
			{ ScreenPreWait = 0.02, Fraction = 0.01, LerpTime = 0 },
			{ ScreenPreWait = 0.06, Fraction = 0.30, LerpTime = 0.06 },
			{ ScreenPreWait = 0.04, Fraction = 1.0, LerpTime = 0.06 },
		},

		Upgrades = { },
	},

	ShieldWeaponRush =
	{
		StartingWeapon = false,
		FireScreenshake = { Distance = 2, Speed = 300, FalloffSpeed = 1200, Duration = 0.2 },
		CodexWeaponName = "ShieldWeapon",

		CauseImpactReaction = true,
		RushOverride = true,
		--ChargeCameraMotion = { ZoomType = "Overshoot", Fraction = 1.16, Duration = 0.8 },
		--FireCameraMotion = { ZoomType = "Ease", Fraction = 1.0, Duration = 0.3 },
		--HitCameraMotion = { ZoomType = "Ease", Fraction = 1.2, Duration = 0.01, RestoreDefaultDuration = 0.1 },
		--HitScreenshake = { Distance = 3, Speed = 10000, Duration = 0.15, FalloffSpeed = 30000 },

		HitSimSlowParameters =
		{
			--[[
			{ ScreenPreWait = 0.04, Fraction = 0.01, LerpTime = 0 },
			{ ScreenPreWait = 0.08, Fraction = 1.0, LerpTime = 0 },
			]]
			{ ScreenPreWait = 0.06, Fraction = 0.01, LerpTime = 0 },
			{ ScreenPreWait = 0.08, Fraction = 0.1, LerpTime = 0 },
			{ ScreenPreWait = 0.10, Fraction = 1.0, LerpTime = 0.1 },
		},

		FireRumbleParameters =
		{
			{ ScreenPreWait = 0.02, LeftFraction = 0.18, Duration = 0.4 },
		},

		Sounds =
		{
			FireSounds =
			{
				{ Name = "/VO/ZagreusEmotes/EmoteParrying" },
				{ Name = "/SFX/Player Sounds/ZagreusShieldRush" },
			},
			ChargeSounds =
			{
				{
					Name = "/SFX/Player Sounds/ZagreusWeaponChargeup",
					StoppedBy = { "ChargeCancel", "TriggerRelease", "Fired" },
				},
				{
					Name = "/VO/ZagreusEmotes/EmoteRangedCharging",
					StoppedBy = { "ChargeCancel", "TriggerRelease", "Fired" },
				}
			},
			ImpactSounds =
			{
				Invulnerable = "/SFX/SwordWallHitClank",
				Armored = "/SFX/Player Sounds/ZagreusShieldRicochet",
				Bone = "/SFX/MetalBoneSmashSHIELD",
				Brick = "/SFX/MetalStoneClangSHIELD",
				Stone = "/SFX/MetalStoneClangSHIELD",
				Organic = "/SFX/MetalOrganicHitSHIELD",
				StoneObstacle = "/SFX/Player Sounds/ShieldObstacleHit",
				BrickObstacle = "/SFX/Player Sounds/ShieldObstacleHit",
				MetalObstacle = "/SFX/Player Sounds/ShieldObstacleHit",

			},
		},

		Upgrades = { },
	},

	ShieldThrow =
	{
		StartingWeapon = false,
		CodexWeaponName = "ShieldWeapon",

		HitSimSlowParameters =
		{
			{ ScreenPreWait = 0.01, Fraction = 0.2, LerpTime = 0 },
			{ ScreenPreWait = 0.04, Fraction = 1.0, LerpTime = 0.04 },
		},

		--FireScreenshake = { Distance = 4, Speed = 200, FalloffSpeed = 1200, Duration = 0.1 },

		FireRumbleParameters =
		{
			{ ScreenPreWait = 0.02, LeftFraction = 0.17, Duration = 0.17 },
		},

		Sounds =
		{
			FireSounds =
			{
				{ Name = "/VO/ZagreusEmotes/EmoteRanged" },
				{ Name = "/SFX/Player Sounds/ZagreusBowFire" },
				{ Name = "/SFX/Player Sounds/ZagreusSpearThrow" },
			},
			ImpactSounds =
			{
				Invulnerable = "/SFX/SwordWallHitClank",
				Armored = "/SFX/Player Sounds/ZagreusShieldRicochet",
				Bone = "/SFX/Player Sounds/ZagreusShieldRicochet",
				Brick = "/SFX/Player Sounds/ZagreusShieldRicochet",
				Stone = "/SFX/Player Sounds/ZagreusShieldRicochet",
				Organic = "/SFX/Player Sounds/ZagreusShieldRicochet",
				StoneObstacle = "/SFX/Player Sounds/ZagreusShieldRicochet",
				BrickObstacle = "/SFX/Player Sounds/ZagreusShieldRicochet",
				MetalObstacle = "/SFX/Player Sounds/ZagreusShieldRicochet",

			},
		},

		Upgrades =
		{

		},
	},

	MagicShieldBlast =
	{
		Sounds =
		{
			ImpactSounds =
			{
				Invulnerable = "/SFX/SwordWallHitClank",
				Armored = "/SFX/Player Sounds/ZagreusShieldRicochet",
				Bone = "/SFX/HellFireImpact",
				Brick = "/SFX/HellFireImpact",
				Stone = "/SFX/HellFireImpact",
				Organic = "/SFX/HellFireImpact",
			},
		},
	},

	SpearWeapon =
	{
		InheritFrom = { "BaseUnlockableWeapon", },
		EquippedKitAnimation = "WeaponSpearFloatingIdleOff",
		UnequippedKitAnimation = "WeaponSpearFloatingIdle",
		BonusUnequippedKitAnimation = "WeaponSpearFloatingIdleBonus",
		UpgradeChoiceText = "UpgradeChoiceMenu_Melee",
		DashWeapon ="SpearWeaponDash",
		ExpireDashWeaponOnDash = true,
		SecondaryWeapon = "SpearWeaponThrow",
		KeyCost = 4,
		LockKeyTextOffsetY = -125,
		--DashWeaponWindow = 0.6,

		--FireScreenshake = { Distance = 6, Speed = 300, FalloffSpeed = 0, Duration = 0.1, DynamicAngleOffset = 0 },

		HitSimSlowParameters =
		{
			{ ScreenPreWait = 0.02, Fraction = 0.05, LerpTime = 0 },
			{ ScreenPreWait = 0.04, Fraction = 1.0, LerpTime = 0.02 },
		},

		HitRumbleParameters =
		{
			{ ScreenPreWait = 0.03, RightFraction = 0.2, Duration = 0.2 },
		},

		EquipVoiceLines =
		{
			PlayOnce = true,
			BreakIfPlayed = true,
			PreLineWait = 0.35,
			PlayOnceFromTableThisRun = true,

			-- Varatha, the Eternal Spear; join my pursuit.
			{ Cue = "/VO/ZagreusField_0153", PlayOnce = true },
			-- Let's go with this one.
			{ Cue = "/VO/ZagreusField_0358", RequiredPlayed = "/VO/ZagreusField_0153" },
			-- Think I'll try this one.
			{ Cue = "/VO/ZagreusField_0156", RequiredPlayed = "/VO/ZagreusField_0153" },
		},

		Sounds =
		{
			FireSounds =
			{
				{ Name = "/VO/ZagreusEmotes/EmoteAttacking_Spear" },
				{ Name = "/SFX/Player Sounds/ZagreusSpearThrust" },
			},
			ImpactSounds =
			{
				Invulnerable = "/SFX/SwordWallHitClank",
				Armored = "/SFX/Player Sounds/ZagreusShieldRicochet",
				Bone = "/SFX/MetalBoneSmash",
				Brick = "/SFX/MetalStoneClang",
				Stone = "/SFX/MetalStoneClang",
				Organic = "/SFX/StabSplatter",
				StoneObstacle = "/SFX/SwordWallHitClank",
				BrickObstacle = "/SFX/SwordWallHitClank",
				MetalObstacle = "/SFX/SwordWallHitClank",
			},
		},

		Binks =
		{
			"ZagreusSpear_Bink",
			"ZagreusSpearReturnToIdle_Bink",
			"ZagreusSpearSpin_Bink",
			"ZagreusSpearThrow_Bink",
			"ZagreusSpearThrowReceive_Bink",
		},
	},

	SpearWeapon2 =
	{
		--FireScreenshake = { Distance = 6, Speed = 300, FalloffSpeed = 0, Duration = 0.1, DynamicAngleOffset = 0 },
		CodexWeaponName = "SpearWeapon",

		HitSimSlowParameters =
		{
			{ ScreenPreWait = 0.02, Fraction = 0.05, LerpTime = 0 },
			{ ScreenPreWait = 0.03, Fraction = 1.0, LerpTime = 0.02 },
		},

		HitRumbleParameters =
		{
			{ ScreenPreWait = 0.03, RightFraction = 0.2, Duration = 0.2 },
		},


		Sounds =
		{
			FireSounds =
			{
				{ Name = "/VO/ZagreusEmotes/EmoteAttacking_Spear" },
				{ Name = "/SFX/Player Sounds/ZagreusSpearThrust" },
			},
			ImpactSounds =
			{
				Invulnerable = "/SFX/SwordWallHitClank",
				Armored = "/SFX/Player Sounds/ZagreusShieldRicochet",
				Bone = "/SFX/MetalBoneSmash",
				Brick = "/SFX/MetalStoneClang",
				Stone = "/SFX/MetalStoneClang",
				Organic = "/SFX/StabSplatter",
				StoneObstacle = "/SFX/SwordWallHitClank",
				BrickObstacle = "/SFX/SwordWallHitClank",
				MetalObstacle = "/SFX/SwordWallHitClank",
			},
		},

	},

	SpearWeapon3 =
	{
		--FireScreenshake = { Distance = 6, Speed = 300, FalloffSpeed = 0, Duration = 0.1, DynamicAngleOffset = 0 },
		CodexWeaponName = "SpearWeapon",

		HitSimSlowParameters =
		{
			{ ScreenPreWait = 0.02, Fraction = 0.05, LerpTime = 0 },
			{ ScreenPreWait = 0.04, Fraction = 1.0, LerpTime = 0.02 },
		},

		HitRumbleParameters =
		{
			{ ScreenPreWait = 0.03, RightFraction = 0.2, Duration = 0.2 },
		},


		Sounds =
		{
			FireSounds =
			{
				{ Name = "/VO/ZagreusEmotes/EmoteAttacking_Spear" },
				{ Name = "/SFX/Player Sounds/ZagreusSpearThrust" },
				{ Name = "/SFX/Player Sounds/BowFire" },
			},
			ImpactSounds =
			{
				Invulnerable = "/SFX/SwordWallHitClank",
				Armored = "/SFX/Player Sounds/ZagreusShieldRicochet",
				Bone = "/SFX/MetalBoneSmash",
				Brick = "/SFX/MetalStoneClang",
				Stone = "/SFX/MetalStoneClang",
				Organic = "/SFX/StabSplatter",
				StoneObstacle = "/SFX/SwordWallHitClank",
				BrickObstacle = "/SFX/SwordWallHitClank",
				MetalObstacle = "/SFX/SwordWallHitClank",
			},
		},
	},

	SpearWeaponDash =
	{
		--FireScreenshake = { Distance = 6, Speed = 300, FalloffSpeed = 0, Duration = 0.1, DynamicAngleOffset = 0 },
		CodexWeaponName = "SpearWeapon",

		HitSimSlowParameters =
		{
			{ ScreenPreWait = 0.02, Fraction = 0.05, LerpTime = 0 },
			{ ScreenPreWait = 0.04, Fraction = 0.1, LerpTime = 0.02 },
			{ ScreenPreWait = 0.08, Fraction = 1.0, LerpTime = 0.02 },
		},

		HitRumbleParameters =
		{
			{ ScreenPreWait = 0.03, RightFraction = 0.2, Duration = 0.2 },
		},

		Sounds =
		{
			FireSounds =
			{
				{ Name = "/VO/ZagreusEmotes/EmoteAttacking_Spear" },
				{ Name = "/SFX/Player Sounds/ZagreusSpearThrust" },
			},
			ImpactSounds =
			{
				Invulnerable = "/SFX/SwordWallHitClank",
				Armored = "/SFX/Player Sounds/ZagreusShieldRicochet",
				Bone = "/SFX/MetalBoneSmash",
				Brick = "/SFX/MetalStoneClang",
				Stone = "/SFX/MetalStoneClang",
				Organic = "/SFX/StabSplatter",
				StoneObstacle = "/SFX/SwordWallHitClank",
				BrickObstacle = "/SFX/SwordWallHitClank",
				MetalObstacle = "/SFX/SwordWallHitClank",
			},
		},
	},

	SpearWeaponThrow =
	{
		StartingWeapon = false,

		--FireScreenshake = { Distance = 6, Speed = 300, FalloffSpeed = 0, Duration = 0.1, Angle = 0 },
		--HitScreenshake = { Distance = 6, Speed = 1000, FalloffSpeed = 3000, Duration = 0.1, Angle = 0 },
		CodexWeaponName = "SpearWeapon",

		HitSimSlowParameters =
		{
			{ ScreenPreWait = 0.02, Fraction = 0.1, LerpTime = 0 },
			{ ScreenPreWait = 0.04, Fraction = 1.0, LerpTime = 0.1 },
		},

		FireRumbleParameters =
		{
			{ ScreenPreWait = 0.02, RightFraction = 0.17, Duration = 0.17 },
		},

		Sounds =
		{
			FireSounds =
			{
				{ Name = "/SFX/Player Sounds/ZagreusBowFire" },
				{ Name = "/SFX/Player Sounds/ZagreusSpearThrow" },
				{
					Name = "/VO/ZagreusEmotes/EmoteSpearThrow",
					Cooldown = 0.5
				},
			},
			ChargeSounds =
			{
				{ Name = "/VO/ZagreusEmotes/EmoteRanged" },
				{
					Name = "/Leftovers/SFX/AuraCharge" ,
					StoppedBy = { "TriggerRelease" }
				},
			},
			ImpactSounds =
			{
				Invulnerable = "/SFX/SwordWallHitClank",
				Armored = "/SFX/Player Sounds/ZagreusShieldRicochet",
				Bone = "/SFX/ArrowMetalBoneSmash",
				Brick = "/SFX/ArrowMetalStoneClang",
				Stone = "/SFX/ArrowMetalStoneClang",
				Organic = "/SFX/ArrowImpactSplatter",
				StoneObstacle = "/SFX/SwordWallHitClankSmall",
				BrickObstacle = "/SFX/SwordWallHitClankSmall",
				MetalObstacle = "/SFX/SwordWallHitClankSmall",
			},
		},

		Upgrades = { },
	},

	SpearWeaponThrowReturn =
	{
		StartingWeapon = false,

		--FireScreenshake = { Distance = 6, Speed = 300, FalloffSpeed = 0, Duration = 0.1, Angle = 0 },
		--HitScreenshake = { Distance = 6, Speed = 1000, FalloffSpeed = 3000, Duration = 0.1, Angle = 0 },
		CodexWeaponName = "SpearWeapon",

		HitSimSlowParameters =
		{
			{ ScreenPreWait = 0.02, Fraction = 0.1, LerpTime = 0 },
			{ ScreenPreWait = 0.04, Fraction = 1.0, LerpTime = 0.1 },
		},

		FireRumbleParameters =
		{
			{ ScreenPreWait = 0.1, LeftFraction = 0.17, Duration = 0.17 },
		},

		Sounds =
		{
			FireSounds =
			{
				{ Name = "/SFX/Player Sounds/ZagreusSpearReturn" },
				{
					Name = "/VO/ZagreusEmotes/EmoteAttacking_Bow",
					Cooldown = 0.5
				},
			},
			ImpactSounds =
			{
				Invulnerable = "/SFX/SwordWallHitClank",
				Armored = "/SFX/Player Sounds/ZagreusShieldRicochet",
				Bone = "/SFX/ArrowMetalBoneSmash",
				Brick = "/SFX/ArrowMetalStoneClang",
				Stone = "/SFX/ArrowMetalStoneClang",
				Organic = "/SFX/ArrowImpactSplatter",
				StoneObstacle = "/SFX/SwordWallHitClankSmall",
				BrickObstacle = "/SFX/SwordWallHitClankSmall",
				MetalObstacle = "/SFX/SwordWallHitClankSmall",
			},
		},

		Upgrades = { },
	},

	SpearWeaponSpin =
	{
		StartingWeapon = false,
		FireScreenshake = { Distance = 10, Speed = 400, FalloffSpeed = 0, Duration = 0.35, DynamicAngleOffset = 0 },
		ChargeCameraMotion = { ZoomType = "Overshoot", Fraction = 0.96, Duration = 0.2 },
		FireCameraMotion = { ZoomType = "Undershoot", Fraction = 1.0, Duration = 0.1, RestoreDefaultDuration = 0.1  },
		CodexWeaponName = "SpearWeapon",
		MaxChargeText = { Text = "SpearSpinMaxMessage", Duration = 0.4, OffsetY = -160, },

		CauseImpactReaction = true,
		ImpactReactionHitsOverride = 5,

		HitSimSlowParameters =
		{
			{ ScreenPreWait = 0.06, Fraction = 0.01, LerpTime = 0 },
			{ ScreenPreWait = 0.08, Fraction = 0.30, LerpTime = 0.1 },
			{ ScreenPreWait = 0.20, Fraction = 1.0, LerpTime = 0 },
		},

		FireRumbleParameters =
		{
			{ ScreenPreWait = 0.02, Fraction = 0.5, Duration = 0.5 },
		},

		Sounds =
		{
			FireSounds =
			{
				{ Name = "/VO/ZagreusEmotes/EmotePoweringUp" },
				{ Name = "/SFX/Player Sounds/ZagreusSpearSwipe" },
				{ Name = "/Leftovers/SFX/AuraThrow" }
			},
			ImpactSounds =
			{
				Invulnerable = "/SFX/SwordWallHitClank",
				Armored = "/SFX/Player Sounds/ZagreusShieldRicochet",
				Bone = "/SFX/MetalBoneSmash",
				Brick = "/SFX/MetalStoneClang",
				Stone = "/SFX/MetalStoneClang",
				Organic = "/SFX/StabSplatter",
				StoneObstacle = "/SFX/SwordWallHitClank",
				BrickObstacle = "/SFX/SwordWallHitClank",
				MetalObstacle = "/SFX/SwordWallHitClank",
			},

			ChargeSounds =
			{
				{ Name = "/VO/ZagreusEmotes/EmoteCharging" },
				{
					Name = "/SFX/Player Sounds/ZagreusWeaponChargeup" ,
					StoppedBy = { "ChargeCancel", "TriggerRelease", "Fired" },
				},
			},
		},

		Upgrades = { },
	},

	SpearWeaponSpin2 =
	{
		InheritFrom = { "SpearWeaponSpin" },
		CompleteObjectiveOnFire = "SpearWeaponSpin",
	},

	SpearWeaponSpin3 =
	{
		InheritFrom = { "SpearWeaponSpin" },
		CompleteObjectiveOnFire = "SpearWeaponSpin",
	},

	DeathBallRetaliate =
	{
		Sounds =
		{
			ImpactSounds =
			{
				Invulnerable = "/SFX/SwordWallHitClank",
				Armored = "/SFX/Player Sounds/ZagreusShieldRicochet",
				Bone = "/SFX/HellFireImpact",
				Brick = "/SFX/HellFireImpact",
				Stone = "/SFX/HellFireImpact",
				Organic = "/SFX/HellFireImpact",
			},
		},
	},

	RushWeapon =
	{
		UpgradeChoiceText = "UpgradeChoiceMenu_Rush",

		IgnoreCancelSimOnEffects = { "RushWeaponDisable", "RushWeaponDisableCancelable" },
		CancelEffectSimSlowParameters =
		{
			{ ScreenPreWait = 0.0, Fraction = 0.01, LerpTime = 0 },
			{ ScreenPreWait = 0.1, Fraction = 0.1, LerpTime = 0.07 },
			{ ScreenPreWait = 0.1, Fraction = 1.0, LerpTime = 0.1 },
		},

		FireRumbleParameters =
		{
			{ ScreenPreWait = 0.02, Fraction = 0.125, Duration = 0.1 },
		},

		Binks =
		{
			"ZagreusStart_Bink",
			"ZagreusDash_Bink",
			"ZagreusStop_Bink",
		},

		NearbyEnemyFireSimSlowDistance = 250,
		NearbyEnemyFireSimSlowParameters =
		{
			--{ ScreenPreWait = 0.0, Fraction = 0.01, LerpTime = 0 },
			--{ ScreenPreWait = 0.04, Fraction = 0.3, LerpTime = 0.07 },
			--{ ScreenPreWait = 0.10, Fraction = 1.0, LerpTime = 0.1 },
		},

		SimSlowBlur =
		{
			Strength = 0.3,
			Distance = 1.6,
			FXInTime = 0.06,
			FXHoldTime = 0.4,
			FXOutTime = 0.4,
		},

		SkipAttackNotReadySounds = true,
		Sounds =
		{
			FireSounds =
			{
				{ Name = "/VO/ZagreusEmotes/EmoteEvading" },
				{ Name = "/SFX/Player Sounds/ZagreusDash" },
			},

			CancelEffectSounds =
			{
			},

			NearbyEnemyFireSounds =
			{
				{ Name = "/Leftovers/Menu Sounds/TitanToggleShort" },
			},
		},

		NoExpressiveAnim = true,

		Upgrades = { },
	},

	RamWeapon =
	{
		UpgradeChoiceText = "UpgradeChoiceMenu_Rush",

		IgnoreCancelSimOnEffects = { "RushWeaponDisable", "RushWeaponDisableCancelable" },
		CancelEffectSimSlowParameters =
		{
			{ ScreenPreWait = 0.0, Fraction = 0.01, LerpTime = 0 },
			{ ScreenPreWait = 0.1, Fraction = 0.1, LerpTime = 0.07 },
			{ ScreenPreWait = 0.1, Fraction = 1.0, LerpTime = 0.1 },
		},

		NearbyEnemyFireSimSlowDistance = 250,
		NearbyEnemyFireSimSlowParameters =
		{
			--{ ScreenPreWait = 0.0, Fraction = 0.01, LerpTime = 0 },
			--{ ScreenPreWait = 0.04, Fraction = 0.3, LerpTime = 0.07 },
			--{ ScreenPreWait = 0.10, Fraction = 1.0, LerpTime = 0.1 },
		},

		SimSlowBlur =
		{
			Strength = 0.3,
			Distance = 1.6,
			FXInTime = 0.06,
			FXHoldTime = 0.4,
			FXOutTime = 0.4,
		},

		SkipAttackNotReadySounds = true,
		Sounds =
		{
			FireSounds =
			{
				{ Name = "/VO/ZagreusEmotes/EmoteEvading" },
				{ Name = "/SFX/Player Sounds/ZagreusDash" },
			},

			CancelEffectSounds =
			{
				{ Name = "/Leftovers/Menu Sounds/TitanToggleShort" },
			},

			NearbyEnemyFireSounds =
			{
				{ Name = "/Leftovers/Menu Sounds/TitanToggleShort" },
			},
		},

		-- NotReadyText = "OutOfStamina",

		Upgrades = { },
	},

	RadialNova =
	{

		Sounds =
		{

			ImpactSounds =
			{
				Invulnerable = "/SFX/SwordWallHitClank",
				Armored = "/SFX/Player Sounds/ZagreusShieldRicochet",
				Bone = "/SFX/HellFireImpact",
				Brick = "/SFX/HellFireImpact",
				Stone = "/SFX/HellFireImpact",
				Organic = "/SFX/HellFireImpact",
			},
		},

	},

	ShoutWeapon =
	{
		UpgradeChoiceText = "UpgradeChoiceMenu_Shout",

		Sounds =
		{
		},

		Upgrades = { },
	},

	WrathBlast =
	{
		FireSimSlowParameters =
		{
			{ ScreenPreWait = 0.0, Fraction = 0.01, LerpTime = 0 },
			{ ScreenPreWait = 0.9, Fraction = 0.1, LerpTime = 0.07 },
			{ ScreenPreWait = 0.6, Fraction = 1.0, LerpTime = 0.1 },
		},

		Sounds =
		{
		},

		Upgrades = { },
	},

	SwordWeapon =
	{
		InheritFrom = { "BaseUnlockableWeapon", },
		EquippedKitAnimation = "WeaponSwordFloatingIdleOff",
		UnequippedKitAnimation = "WeaponSwordFloatingIdle",
		BonusUnequippedKitAnimation = "WeaponSwordFloatingIdleBonus",
		UseText = "UseWeaponKit",
		UpgradeChoiceText = "UpgradeChoiceMenu_Melee",
		DashWeapon = "SwordWeaponDash",
		ExpireDashWeaponOnDash = true,
		SecondaryWeapon = "SwordParry",

		CauseImpactReaction = true,

		--FireScreenshake = { Distance = 2, Speed = 200, FalloffSpeed = 1400, Duration = 0.1, Angle = 225 },

		HitSimSlowParameters =

		{
			{ ScreenPreWait = 0.0, Fraction = 0.1, LerpTime = 0 },
			{ ScreenPreWait = 0.04, Fraction = 1.0, LerpTime = 0.03 },
		},

		HitRumbleParameters =
		{
			{ ScreenPreWait = 0.02, RightFraction = 0.17, Duration = 0.15 },
		},

		EquipVoiceLines =
		{
			PlayOnce = true,
			BreakIfPlayed = true,
			PreLineWait = 0.35,
			PlayOnceFromTableThisRun = true,

			-- Maybe this one.
			{ Cue = "/VO/ZagreusField_0359", },
			-- Stygius, Blade of the Underworld; I need your strength.
			{ Cue = "/VO/ZagreusField_0151", RequiredMinCompletedRuns = 1, PlayOnce = true },
			-- Think I'll try this one.
			{ Cue = "/VO/ZagreusField_0156", },
		},

		Sounds =
		{
			FireSounds =
			{
				{ Name = "/VO/ZagreusEmotes/EmoteAttacking_Sword" },
				{ Name = "/SFX/Player Sounds/ZagreusSwordSwipe" },
			},
			ImpactSounds =
			{
				Invulnerable = "/SFX/SwordWallHitClank",
				Armored = "/SFX/Player Sounds/ZagreusShieldRicochet",
				Bone = "/SFX/MetalBoneSmash",
				Brick = "/SFX/MetalStoneClang",
				Stone = "/SFX/MetalStoneClang",
				Organic = "/SFX/StabSplatter",
				StoneObstacle = "/SFX/SwordWallHitClank",
				BrickObstacle = "/SFX/SwordWallHitClank",
				MetalObstacle = "/SFX/SwordWallHitClank",
			},
		},

		Binks =
		{
			"ZagreusSword_Bink",
			"ZagreusSwordReturnToIdle_Bink",
			"ZagreusSword_Bink"
		},
	},

	SwordWeapon2 =
	{
		StartingWeapon = false,
		CauseImpactReaction = true,
		CodexWeaponName = "SwordWeapon",
		--FireScreenshake = { Distance = 2, Speed = 300, FalloffSpeed = 0, Duration = 0.1, Angle = 90 },
		HitScreenshake = { Distance = 6, Speed = 300, FalloffSpeed = 0, Duration = 0.1, Angle = 90 },

		HitSimSlowParameters =
		{
			{ ScreenPreWait = 0.01, Fraction = 0.01, LerpTime = 0 },
			{ ScreenPreWait = 0.04, Fraction = 1.0, LerpTime = 0.07 },
		},

		FireRumbleParameters =
		{
			{ ScreenPreWait = 0.02, RightFraction = 0.3, Duration = 0.2 },
		},

		Sounds =
		{
			FireSounds =
			{
				{ Name = "/VO/ZagreusEmotes/EmoteAttacking" },
				{ Name = "/SFX/Player Sounds/ZagreusSwordOverhead" },
			},
			ImpactSounds =
			{
				Invulnerable = "/SFX/SwordWallHitClank",
				Armored = "/SFX/Player Sounds/ZagreusShieldRicochet",
				Bone = "/SFX/MetalBoneSmash",
				Brick = "/SFX/MetalStoneClang",
				Stone = "/SFX/MetalStoneClang",
				Organic = "/SFX/StabSplatter",
				StoneObstacle = "/SFX/SwordWallHitClank",
				BrickObstacle = "/SFX/SwordWallHitClank",
				MetalObstacle = "/SFX/SwordWallHitClank",
			},
		},

		Upgrades = { },
	},

	SwordWeapon3 =
	{
		StartingWeapon = false,
		CauseImpactReaction = true,
		CodexWeaponName = "SwordWeapon",

		--ChargeCameraMotion = { ZoomType = "Overshoot", Fraction = 0.96, Duration = 0.3 },
		--FireCameraMotion = { ZoomType = "Ease", Fraction = 1.0, Duration = 0.2 },
		--HitScreenshake = { Distance = 3, Speed = 10000, Duration = 0.08, FalloffSpeed = 30000 },

		--[[FireSimSlowParameters =
		{
			{ ScreenPreWait = 0.04, Fraction = 0.01, LerpTime = 0 },
			{ ScreenPreWait = 0.02, Fraction = 0.1, LerpTime = 0 },
			{ ScreenPreWait = 0.2, Fraction = 1.0, LerpTime = 0.1 },
		},
		]]

		HitSimSlowParameters =
		{
			{ ScreenPreWait = 0.01, Fraction = 0.01, LerpTime = 0 },
			{ ScreenPreWait = 0.06, Fraction = 0.3, LerpTime = 0.07 },
			{ ScreenPreWait = 0.08, Fraction = 1.0, LerpTime = 0.07 },

			--{ ScreenPreWait = 0.04, Fraction = 0.01, LerpTime = 0 },
			--{ ScreenPreWait = 0.02, Fraction = 0.1, LerpTime = 0 },
			--{ ScreenPreWait = 0.2, Fraction = 1.0, LerpTime = 0.1 },
		},

		HitRumbleParameters =
		{
			{ ScreenPreWait = 0.02, LeftFraction = 0.25, Duration = 0.2 },
		},

		Sounds =
		{
			FireSounds =
			{
				{ Name = "/VO/ZagreusEmotes/EmotePowerAttacking_Sword" },
			},
			ChargeSounds =
			{
				{
					Name = "/Leftovers/SFX/AuraCharge" ,
					StoppedBy = { "TriggerRelease" }
				},
			},
			ImpactSounds =
			{
				Invulnerable = "/SFX/SwordWallHitClank",
				Armored = "/SFX/Player Sounds/ZagreusShieldRicochet",
				Bone = "/SFX/MetalBoneSmash",
				Brick = "/SFX/MetalStoneClang",
				Stone = "/SFX/MetalStoneClang",
				Organic = "/SFX/StabSplatter",
				StoneObstacle = "/SFX/SwordWallHitClank",
				BrickObstacle = "/SFX/SwordWallHitClank",
				MetalObstacle = "/SFX/SwordWallHitClank",
			},
		},

		Upgrades = { },
	},

	SwordWeaponDash =
	{
		StartingWeapon = false,
		CauseImpactReaction = true,
		CodexWeaponName = "SwordWeapon",

		--HitScreenshake = { Distance = 3, Speed = 10000, Duration = 0.08, FalloffSpeed = 30000 },
		HitRumbleParameters =
		{
			{ ScreenPreWait = 0.02, LeftFraction = 0.125, Duration = 0.125 },
		},

		HitSimSlowParameters =
		{
			{ ScreenPreWait = 0.00, Fraction = 0.01, LerpTime = 0 },
			{ ScreenPreWait = 0.02, Fraction = 0.15, LerpTime = 0.07 },
			{ ScreenPreWait = 0.035, Fraction = 1.0, LerpTime = 0.1 },

			--{ ScreenPreWait = 0.04, Fraction = 0.01, LerpTime = 0 },
			--{ ScreenPreWait = 0.02, Fraction = 0.1, LerpTime = 0 },
			--{ ScreenPreWait = 0.2, Fraction = 1.0, LerpTime = 0.1 },
		},

		Sounds =
		{
			FireSounds =
			{
				{ Name = "/VO/ZagreusEmotes/EmoteAttacking_Bow" },
				{ Name = "/SFX/Player Sounds/ZagreusSwordSwipe" },
			},
			ChargeSounds =
			{
				{ Name = "/VO/ZagreusEmotes/EmoteCharging" },
				{
					Name = "/Leftovers/SFX/AuraCharge" ,
					StoppedBy = { "TriggerRelease" }
				},
			},
			ImpactSounds =
			{
				Invulnerable = "/SFX/SwordWallHitClank",
				Armored = "/SFX/Player Sounds/ZagreusShieldRicochet",
				Bone = "/SFX/MetalBoneSmash",
				Brick = "/SFX/MetalStoneClang",
				Stone = "/SFX/MetalStoneClang",
				Organic = "/SFX/StabSplatter",
				StoneObstacle = "/SFX/SwordWallHitClank",
				BrickObstacle = "/SFX/SwordWallHitClank",
				MetalObstacle = "/SFX/SwordWallHitClank",
			},
		},

		Upgrades = { },
	},

	SwordParry =
	{
		StartingWeapon = false,
		CodexWeaponName = "SwordWeapon",

		ChargeScreenshake = { Distance = 3, Speed = 300, FalloffSpeed = 4000, Duration = 0.25, Angle = 0 },
		ChargeCameraMotion = { ZoomType = "Ease", Fraction = 1.1, Duration = 0.04, HoldDuration = 0.4, RestoreDefaultDuration = 0.8 },

		FireSimSlowParameters =
		{
			{ ScreenPreWait = 0.0, Fraction = 0.01, LerpTime = 0 },
			{ ScreenPreWait = 0.1, Fraction = 0.1, LerpTime = 0.07 },
			{ ScreenPreWait = 0.2, Fraction = 1.0, LerpTime = 0.1 },
		},

		FireRumbleParameters =
		{
			{ ScreenPreWait = 0.08, Fraction = 0.2, Duration = 0.28 },
		},

		Sounds =
		{
			FireSounds =
			{
				{ Name = "/VO/ZagreusEmotes/EmoteParry_Sword" },
				{ Name = "/SFX/Player Sounds/ZagreusSwordParry" },
			},
			ImpactSounds =
			{
				Armored = "/SFX/Player Sounds/ZagreusShieldRicochet",
				Bone = "/SFX/ArrowMetalBoneSmash",
				Brick = "/SFX/ArrowMetalStoneClang",
				Stone = "/SFX/ArrowMetalStoneClang",
				Organic = "/SFX/ArrowImpactSplatter",
				StoneObstacle = "/SFX/SwordWallHitClankSmall",
				BrickObstacle = "/SFX/SwordWallHitClankSmall",
				MetalObstacle = "/SFX/SwordWallHitClankSmall",
			},
		},

		Binks =
		{
			"ZagreusSwordParry_Bink"
		},

		Upgrades = { },
	},

	-- Enemy Weapons
	SmallEnemyMelee =
	{
		StartingWeapon = false,

		HitScreenshake = { Distance = 3, Speed = 300, Duration = 0.06, FalloffSpeed = 3000 },
		HitSimSlowParameters =
		{
			{ ScreenPreWait = 0.04, Fraction = 0.01, LerpTime = 0 },
			{ ScreenPreWait = 0.06, Fraction = 1.0, LerpTime = 0.1 },
		},

		Upgrades = { },
	},

	BloodlessMelee =
	{
		AIData =
		{
			PreAttackDuration = 0.3,
			PreAttackEndDuration = 0.3,
			PreAttackWaitForAnimation = false,
			PreAttackEndShake = true,
			PreFireDuration = 0.10,
			FireDuration = 0.3,
			PostAttackDuration = 0.45,
			PostAttackCooldown = 0.35,
			PreAttackCancelDuration = 0.1,
			AIAttackDistance = 170,
			AIBufferDistance = 100,
			AIAngleTowardsPlayerWhileFiring = false,
			AITrackTargetDuringCharge = true,
		},

		Sounds =
		{
			FireSounds =
			{
				{ Name = "/SFX/Enemy Sounds/WrechPunchSwing" },
			},
		},

		HitScreenshake = { Distance = 3, Speed = 1000, Duration = 0.12, FalloffSpeed = 3000 },
		HitSimSlowParameters =
		{
			{ ScreenPreWait = 0.02, Fraction = 0.01, LerpTime = 0 },
			{ ScreenPreWait = 0.14, Fraction = 1.0, LerpTime = 0 },
		},
	},

	BloodlessArcherMelee =
	{
		AIData =
		{
			MaxPlayerDistance = 200,
			ForceWithinPlayerDistance = 200,

			PreAttackDuration = 1.0,
			PostAttackDuration = 1.0,
			AIAttackDistance = 150,
			AIBufferDistance = 100,
			AIRequireUnitLineOfSight = false,
			AIMoveWithinRangeTimeout = 3.0,
			AIAngleTowardsPlayerWhileFiring = false,
			AITrackTargetDuringCharge = true,
			AIAimLine = "EnemyAimLine",
			AIAimLineDuringCharge = true,
		},

		Sounds =
		{
			FireSounds =
			{
				{ Name = "/SFX/Enemy Sounds/WrechPunchSwing" },
			},
		},
	},

	BloodlessRanged =
	{
		AIData =
		{
			PreAttackDuration = 1.0,
			PostAttackDuration = 1.5,
			AIAttackDistance = 750,
			AIBufferDistance = 900,
			AIRequireUnitLineOfSight = true,
			AILineOfSightBuffer = 150,
			AIAngleTowardsPlayerWhileFiring = false,
			AITrackTargetDuringCharge = true,
			AIAimLine = "EnemyAimLine",
			AIAimLineDuringCharge = true,
		},

		Sounds =
		{
			FireSounds =
			{
				{ Name = "/SFX/Player Sounds/BowFire" },
			},
		},
	},

	BloodlessSkullToss =
	{
		AIData =
		{
			PreAttackDuration = 0.5,
			PostAttackDuration = 1.5,
			AIAttackDistance = 750,
			AIBufferDistance = 900,
			AIRequireUnitLineOfSight = true,
			AILineOfSightBuffer = 150,
			AIAngleTowardsPlayerWhileFiring = false,
			AITrackTargetDuringCharge = false,

			PreAttackAnimation = "Enemy_BloodlessGrenadierAttack_Charge",
			FireAnimation = "Enemy_BloodlessGrenadierAttack_Fire",
			PostAttackAnimation = "Enemy_BloodlessGrenadierAttack_ReturnToIdle"
		},

		Sounds =
		{
			FireSounds =
			{
				{ Name = "/SFX/Player Sounds/BowFire" },
			},
		},
	},

	BloodlessJavelin =
	{
		AIData =
		{
			AIAngleTowardsPlayerWhileFiring = true,
			AITrackTargetDuringCharge = true,
			AIAimLine = "EnemyAimLine",
			AIAimLineDuringCharge = true,
			RequiredEquipment = {"Javelin"},
			LoseEquipmentOnUse = {"Javelin"},
		},
	},

	BloodlessLance =
	{
		AIData =
		{
			PreAttackDuration = 1.0,
			PreAttackEndShake = true,
			PreFireDuration = 0.15,
			FireDuration = 0.3,
			PostAttackDuration = 0.45,
			PostAttackCooldown = 1.0,
			AIAttackDistance = 300,
			AIBufferDistance = 250,
			AIAngleTowardsPlayerWhileFiring = false,
			AITrackTargetDuringCharge = true,
			AIAimLine = "EnemyAimLine",
			AIAimLineDuringCharge = false,
			RequiredEquipment = {"Javelin"},
		},
	},

	BloodlessShieldBash =
	{
	},

	BloodlessDagger =
	{
		AIData =
		{
			PreAttackDuration = 0.3,
			PostAttackDuration = 1.0,
			AIAttackDistance = 150,
			AIRequireProjectileLineOfSight = true,
			AILineOfSightBuffer = 100,
			AIAngleTowardsPlayerWhileFiring = true,
			AIAimLineDuringCharge = true,
			AITrackTargetDuringCharge = false,
		},
	},

	BloodlessBladeSpin =
	{
		AIData =
		{
			PreAttackAnimation = "EnemySkellyAttackCharge",
			PreAttackDuration = 2.0,
			PostAttackDuration = 3.0,

			AIAttackDistance = 300,
			AIRequireUnitLineOfSight = false,

			AIFireTicksMin = 10,
			AIFireTicksMax = 10,
			AIFireTicksCooldown = 0.15,
			AIAngleTowardsPlayerWhileFiring = true,
			AITrackTargetDuringCharge = true,
			AIRequireUnitLineOfSight = true,
			AILineOfSightBuffer = 150,

			MinAttacksBetweenUse = 2,
		},

		Sounds =
		{
			FireSounds =
			{
				{ Name = "/SFX/Player Sounds/WeaponSwing" },
			},
		},
	},

	BloodlessBladeMelee =
	{
		AIData =
		{
			PreAttackAnimation = "EnemySkellyAttackCharge",
			PreAttackDuration = 0.5,
			PostAttackDuration = 0.5,

			AIAttackDistance = 250,
			AIRequireUnitLineOfSight = false,

			AIAngleTowardsPlayerWhileFiring = false,
			AITrackTargetDuringCharge = false,
			AIRequireUnitLineOfSight = true,
			AILineOfSightBuffer = 150,
		},

		Sounds =
		{
			FireSounds =
			{
				{ Name = "/SFX/Player Sounds/WeaponSwing" },
			},
		},
	},

	BloodlessGrenadierRanged =
	{
		AIData =
		{
			AIAngleTowardsPlayerWhileFiring = true,

			PreAttackWaitForAnimation = true,
			FireDuration = 0.32,
			PostAttackDuration = 0.2,
			PostAttackCooldownMin = 0.3,
			PostAttackCooldownMax = 0.7,

			PreAttackAnimation = "Enemy_BloodlessGrenadierAttack_Charge",
			FireAnimation = "Enemy_BloodlessGrenadierAttack_Fire",
			PostAttackAnimation = "Enemy_BloodlessGrenadierAttack_ReturnToIdle"
		},

		Sounds =
		{
			FireSounds =
			{
				{ Name = "/SFX/Enemy Sounds/EnemyGrenadeMortarLaunch" },
			},
		},

		HitScreenshake = { Distance = 3, Speed = 1000, Duration = 0.12, FalloffSpeed = 3000 },
		HitSimSlowParameters =
		{
			{ ScreenPreWait = 0.02, Fraction = 0.1, LerpTime = 0 },
			{ ScreenPreWait = 0.12, Fraction = 1.0, LerpTime = 0.1 },
		},
	},

	BloodlessGrenadierRangedElite =
	{
		AIData =
		{
			AIAngleTowardsPlayerWhileFiring = true,

			PreAttackWaitForAnimation = true,
			FireDuration = 0.32,
			PostAttackDuration = 0.1,
			PostAttackCooldownMin = 0.3,
			PostAttackCooldownMax = 1.3,

			PreAttackAnimation = "Enemy_BloodlessGrenadierAttack_Charge",
			FireAnimation = "Enemy_BloodlessGrenadierAttack_Fire",
			PostAttackAnimation = "Enemy_BloodlessGrenadierAttack_ReturnToIdle"

		},

		Sounds =
		{
			FireSounds =
			{
				{ Name = "/SFX/Enemy Sounds/EnemyGrenadeMortarLaunch" },
			},
		},

		HitScreenshake = { Distance = 3, Speed = 1000, Duration = 0.12, FalloffSpeed = 3000 },
		HitSimSlowParameters =
		{
			{ ScreenPreWait = 0.02, Fraction = 0.1, LerpTime = 0 },
			{ ScreenPreWait = 0.12, Fraction = 1.0, LerpTime = 0.1 },
		},
	},

	BloodlessGrenadierCluster =
	{
		AIData =
		{
			AIAttackDistance = 300,
			PostAttackDuration = 0.0,
			AIRequireUnitLineOfSight = false,

			MinAttacksBetweenUse = 3,
			MaxPlayerDistance = 300,
			RetreatLeapAfterUse = true,

			PreAttackDuration = 0.5,
			PreAttackAnimation = "Enemy_BloodlessGrenadierIdle",
		},

		HitScreenshake = { Distance = 3, Speed = 1000, Duration = 0.12, FalloffSpeed = 3000 },
		HitSimSlowParameters =
		{
			{ ScreenPreWait = 0.02, Fraction = 0.1, LerpTime = 0 },
			{ ScreenPreWait = 0.12, Fraction = 1.0, LerpTime = 0.1 },
		},
	},

	BloodlessGrenadierDive =
	{
		AIData =
		{
			AIAttackDistance = 200,
			AIAngleTowardsPlayerWhileFiring = true,
			AIRequireUnitLineOfSight = true,
			RetreatAfterAttack = true,

			PreAttackWaitForAnimation = true,
			FireDuration = 0.32,
			PostAttackDuration = 0.5,
			PostAttackCooldownMin = 0.2,
			PostAttackCooldownMax = 0.5,

			MaxConsecutiveUses = 1,

			PreAttackAnimation = "Enemy_BloodlessGrenadierSelfDestruct_Charge",
			FireAnimation = "Enemy_BloodlessGrenadierSelfDestruct_Fire",
		},

		Sounds =
		{
			FireSounds =
			{
				{ Name = "/SFX/Enemy Sounds/EnemyGrenadeMortarLaunch" },
				{ Name = "/SFX/Explosion1" },
			},
		},

		HitScreenshake = { Distance = 3, Speed = 1000, Duration = 0.12, FalloffSpeed = 3000 },
		HitSimSlowParameters =
		{
			{ ScreenPreWait = 0.02, Fraction = 0.01, LerpTime = 0 },
			{ ScreenPreWait = 0.10, Fraction = 1.0, LerpTime = 0 },
		},
	},

	BloodlessReposition =
	{
		AIData =
		{
			RepositionLeap = true,
			AIAttackDistance = 1000,
			PreAttackDuration = 0.1,
			FireDuration = 0.0,
			PostAttackDuration = 0.0,
			PostAttackCooldownMin = 0.0,
			PostAttackCooldownMax = 0.1,
			MaxConsecutiveUses = 3,
			PreAttackAnimation = "Enemy_BloodlessGrenadierIdle",
			FireAnimation = "Enemy_BloodlessGrenadierIdle",
			SkipFireWeapon = true,
		}
	},

	FiendRoar =
	{
		StartingWeapon = false,

		FireScreenshake = { Distance = 16, Speed = 1200, FalloffSpeed = 1400, Duration = 1.0 },
		Upgrades = { },
	},

	FiendMelee =
	{
		StartingWeapon = false,

		FireScreenshake = { Distance = 20, Speed = 700, FalloffSpeed = 1400, Duration = 0.3 },

		HitScreenshake = { Distance = 3, Speed = 1000, Duration = 0.12, FalloffSpeed = 3000 },
		HitSimSlowParameters =
		{
			{ ScreenPreWait = 0.02, Fraction = 0.01, LerpTime = 0 },
			{ ScreenPreWait = 0.1, Fraction = 1.0, LerpTime = 0 },
		},

		Upgrades = { },
	},

	HarpyLunge =
	{
		StartingWeapon = false,

		CauseImpactReaction = true,
		ImpactReactionHitsOverride = 5,

		AIData =
		{
			PreAttackAnimation = "FuryLungeCharge",
			FireAnimation = "FuryLungeFire",
			PostAttackAnimation = "FuryLungeReturnToIdle",

			FireDuration = 0.3,
			PreAttackDuration = 0.7,
			PostAttackDuration = 1.5,
			AIAttackDistance = 600,
			AIBufferDistance = 500,
			AIRequireUnitLineOfSight = true,
			AILineOfSightBuffer = 100,
			AIMoveWithinRangeTimeout = 10.0,

			MaxConsecutiveUses = 2,

			--AIAimLine = "EnemyAimLine",
			--AIAimLineDuringCharge = true,
			AITrackTargetDuringCharge = false,
		},

		Sounds =
		{
			FireSounds =
			{
				{ Name = "/SFX/Enemy Sounds/Megaera/EmoteAttacking" },
				{ Name = "/SFX/Player Sounds/ZagreusShieldRush" },
			},
		},

		FireScreenshake = { Distance = 6, Speed = 400, FalloffSpeed = 1400, Duration = 0.4 },

		HitScreenshake = { Distance = 3, Speed = 1000, Duration = 0.12, FalloffSpeed = 3000 },
		HitSimSlowParameters =
		{
			{ ScreenPreWait = 0.02, Fraction = 0.01, LerpTime = 0 },
			{ ScreenPreWait = 0.15, Fraction = 1.0, LerpTime = 0 },
		},

		Upgrades = { },
	},

	HarpyWhipWhirl =
	{
		StartingWeapon = false,

		FireScreenshake = { Distance = 6, Speed = 400, FalloffSpeed = 1400, Duration = 0.4 },

		HitScreenshake = { Distance = 3, Speed = 1000, Duration = 0.12, FalloffSpeed = 3000 },
		HitSimSlowParameters =
		{
			{ ScreenPreWait = 0.02, Fraction = 0.01, LerpTime = 0 },
			{ ScreenPreWait = 0.20, Fraction = 1.0, LerpTime = 0 },
		},

		AIData =
		{
			PreAttackDuration = 1.0,
			PostAttackDuration = 0.3,
			PreAttackAnimation = "FuryWhipWhirlCharge",
			FireAnimation = "FuryWhipWhirlFire",
			PostAttackAnimation = "FuryWhipWhirlFire",
			--AttackWarningAnimation = "LobWarningDecal",
			--AttackWarningAnimationRadius = 580,

			MinAttacksBetweenUse = 2,
			MaxPlayerDistance = 600,
			--ForceWithinPlayerDistance = 200,

			AIAttackDistance = 200,
			AIBufferDistance = 125,
			AIRequireUnitLineOfSight = false,
			AIAimLineDuringCharge = true,

			PreAttackVoiceLines =
			{
				RandomRemaining = true,
				BreakIfPlayed = true,
				PreLineWait = 0.35,
				CooldownTime = 60,

				-- You are a waste of time.
				{ Cue = "/VO/MegaeraField_0083" },
				-- Hold it right there.
				{ Cue = "/VO/MegaeraField_0084" },
				-- I'll make this quick.
				{ Cue = "/VO/MegaeraField_0085" },
				-- Beg me for mercy, fool.
				{ Cue = "/VO/MegaeraField_0086" },
				-- You want a taste of this?
				{ Cue = "/VO/MegaeraField_0087" },
				-- Come closer, Zagreus.
				{ Cue = "/VO/MegaeraField_0088" },
				-- You stay right there.
				{ Cue = "/VO/MegaeraField_0079" },
			},
		},

		Sounds =
		{
			FireSounds =
			{
				{ Name = "/SFX/Enemy Sounds/Megaera/EmotePowerAttacking" },
			},
		},

		FireScreenshake = { Distance = 6, Speed = 400, FalloffSpeed = 1400, Duration = 0.4 },

		HitScreenshake = { Distance = 3, Speed = 1000, Duration = 0.12, FalloffSpeed = 3000 },
		HitSimSlowParameters =
		{
			{ ScreenPreWait = 0.02, Fraction = 0.01, LerpTime = 0 },
			{ ScreenPreWait = 0.15, Fraction = 1.0, LerpTime = 0 },
		},

		Upgrades = { },
	},

	HarpyBeam =
	{
		StartingWeapon = false,

		HitScreenshake = { Distance = 3, Speed = 1000, Duration = 0.12, FalloffSpeed = 3000 },
		HitSimSlowParameters =
		{
			{ ScreenPreWait = 0.02, Fraction = 0.01, LerpTime = 0 },
			{ ScreenPreWait = 0.08, Fraction = 1.0, LerpTime = 0 },
		},

		AIData =
		{
			FireTicks = 15,
			FireCooldown = 0.25,
			FireInterval = 6,
			AIAngleTowardsPlayerWhileFiring = true,

			PreAttackAnimation = "FuryBeamCharge",
			FireAnimation = "FuryBeam",
			PostAttackAnimation = "FuryLungeReturnToIdle",
			AttackSound = "/SFX/Enemy Sounds/Megaera/EmoteSustainedAttacking",
			PreAttackDuration = 0.5,
			PostAttackDuration = 1.5,


			AIAttackDistance = 1200,
			AIBufferDistance = 800,

			MinAttacksBetweenUse = 3,

			--AIAimLine = "EnemyAimLine",
			--AIAimLineDuringCharge = true,
			AITrackTargetDuringCharge = false,

			PreAttackVoiceLines =
			{
				RandomRemaining = true,
				BreakIfPlayed = true,
				PreLineWait = 0.15,
				CooldownTime = 60,

				-- Take this!
				{ Cue = "/VO/MegaeraField_0064" },
				-- Try this!
				{ Cue = "/VO/MegaeraField_0065" },
				-- Catch this!
				{ Cue = "/VO/MegaeraField_0066" },
				-- Dodge this!
				{ Cue = "/VO/MegaeraField_0067" },
				-- Eat this!
				{ Cue = "/VO/MegaeraField_0068" },
				-- Here!
				{ Cue = "/VO/MegaeraField_0069" },
				-- Die!
				{ Cue = "/VO/MegaeraField_0070" },
				-- Kill!
				{ Cue = "/VO/MegaeraField_0071" },
				-- Suffer!
				{ Cue = "/VO/MegaeraField_0072" },
				-- Catch!
				{ Cue = "/VO/MegaeraField_0073" },
			},
		},

		Sounds =
		{
			ChargeSounds =
			{
				{ Name = "/SFX/Enemy Sounds/Megaera/EmoteCharging" },
			},
			FireSounds =
			{
				{ Name = "/SFX/Enemy Sounds/Megaera/MegaeraRapidEnergyBlastFire" },
			},
		},

		Upgrades = { },
	},

	HarpyLightning =
	{
		StartingWeapon = false,

		HitSimSlowParameters =
		{
			{ ScreenPreWait = 0.02, Fraction = 0.01, LerpTime = 0 },
			{ ScreenPreWait = 0.08, Fraction = 1.0, LerpTime = 0 },
		},

		AIData =
		{
			FireTicks = 5,
			AttackSlotsPerTickMin = 3,
			AttackSlotsPerTickMax = 4,
			AttackSlots =
			{
				{ Angle = 0, OffsetDistance = 0, OffsetScaleY = 0.48 },
				{ Angle = 0, OffsetDistance = 425, OffsetScaleY = 0.48 },
				{ Angle = 90, OffsetDistance = 425, OffsetScaleY = 0.48 },
				{ Angle = 180, OffsetDistance = 425, OffsetScaleY = 0.48 },
				{ Angle = 270, OffsetDistance = 425, OffsetScaleY = 0.48 },
			},
			FireCooldown = 1.2,
			FireInterval = 5,
			AIAngleTowardsPlayerWhileFiring = false,
			FireAnimation = "FuryLightning",
			PostAttackAnimation = "FuryLungeReturnToIdle",
			AttackSound = "/SFX/Enemy Sounds/Megaera/EmoteSustainedAttacking",
			PostAttackDuration = 1.0,

			MinAttacksBetweenUse = 3,

			PreAttackVoiceLines =
			{
				RandomRemaining = true,
				BreakIfPlayed = true,
				PreLineWait = 0.15,
				CooldownTime = 60,

				-- Blood and darkness!
				{ Cue = "/VO/MegaeraField_0074" },
				-- You asked for this!
				{ Cue = "/VO/MegaeraField_0075" },
				-- Start running, fool!
				{ Cue = "/VO/MegaeraField_0076" },
				-- I'll kill you where you stand!
				{ Cue = "/VO/MegaeraField_0077" },
				-- Enough!
				{ Cue = "/VO/MegaeraField_0078" },
				-- Run for it, little man!
				{ Cue = "/VO/MegaeraField_0079" },
				-- You can't escape from me.
				{ Cue = "/VO/MegaeraField_0080" },
				-- Have some of this...!
				{ Cue = "/VO/MegaeraField_0081" },
				-- I'll make you pay...!
				{ Cue = "/VO/MegaeraField_0082" },
			},
		},

		Sounds =
		{
			FireSounds =
			{
				{ Name = "/SFX/Player Sounds/ElectricZapSmall" },
			},
		},

		HitScreenshake = { Distance = 3, Speed = 1000, Duration = 0.12, FalloffSpeed = 3000 },

		Upgrades = { },
	},

	HarpySpawns =
	{
		StartingWeapon = false,

		AIData =
		{
			MoveToId = 410021,
			FireFunctionName = "HarpySpawns",
			SkipFireWeapon = true,
			FireAnimation = "FuryLightning",
			PreAttackDuration = 0.0,
			PostAttackDuration = 1.0,
			AIAttackDistance = 50,
			AIBufferDistance = 10,
			FireCooldown = 0,

			MaxActiveSpawns = 5,
			MinAttacksBetweenUse = 10,
			ForceUseIfReady = true,

			SpawnRadius = 700,
			SpawnInterval = 0.1,
			SpawnCount = 6,
			SpawnOptions =
			{
				"HeavyMelee",
				"LightRanged",
			},
		},

		HitScreenshake = { Distance = 3, Speed = 1000, Duration = 0.12, FalloffSpeed = 3000 },
		HitSimSlowParameters =
		{
			{ ScreenPreWait = 0.02, Fraction = 0.01, LerpTime = 0 },
			{ ScreenPreWait = 0.1, Fraction = 1.0, LerpTime = 0 },
		},

		Sounds =
		{
			FireSounds =
			{
				{ Name = "/SFX/Player Sounds/ElectricZapSmall" },
			},
		},

		Upgrades = { },
	},

	-- Hydra
	HydraBite =
	{
		HitSimSlowParameters =
		{
			{ ScreenPreWait = 0.02, Fraction = 0.01, LerpTime = 0 },
			{ ScreenPreWait = 0.12, Fraction = 1.0, LerpTime = 0 },
		},

		AIData =
		{
			PreAttackAnimation = "EnemyHydraMouthOpening_Start",
			FireAnimation = "EnemyHydraMouthOpening_End",
			PostAttackAnimation = "EnemyHydraIdle",
			PreAttackDuration = 0.5,
			FireDuration = 0.2,
			PostAttackDuration = 0.5,
			AIAttackDistance = 150,
			AIAngleTowardsPlayerWhileFiring = false,
			AITrackTargetDuringCharge = false,
			AIMoveWithinRangeTimeout = 3.0,

			MaxPlayerDistance = 300,
			MaxConsecutiveUses = 3,
		},

		HitScreenshake = { Distance = 3, Speed = 1000, Duration = 0.12, FalloffSpeed = 3000 },
		HitSimSlowParameters =
		{
			{ ScreenPreWait = 0.02, Fraction = 0.01, LerpTime = 0 },
			{ ScreenPreWait = 0.10, Fraction = 1.0, LerpTime = 0 },
		},
	},

	HydraBiteSmall =
	{
		InheritFrom = { "HydraBite" },
	},

	HydraLunge =
	{
		HitSimSlowParameters =
		{
			{ ScreenPreWait = 0.02, Fraction = 0.01, LerpTime = 0 },
			{ ScreenPreWait = 0.12, Fraction = 1.0, LerpTime = 0 },
		},

		AIData =
		{
			PreAttackAnimation = "EnemyHydraMouthOpening_Start",
			FireAnimation = "EnemyHydraMouthOpening_Loop",
			PostAttackAnimation = "EnemyHydraMouthOpening_End",
			PreAttackDuration = 1.5,
			FireDuration = 0.3,
			PostAttackDuration = 0.0,
			AIAttackDistance = 50,
			AIBufferDistance = 50,
			AIAngleTowardsPlayerWhileFiring = true,
			AIAimLineDuringCharge = true,
			AITrackTargetDuringCharge = false,
			MoveToId = 480903,

			MinAttacksBetweenUse = 3,
			MinPlayerDistance = 400,
			ForceUseIfReady = true,
		},
		Sounds =
		{
			FireSounds =
			{
				{ Name = "/SFX/Enemy Sounds/HydraHead/EmoteAttacking" },
			},
		},

		HitScreenshake = { Distance = 3, Speed = 1000, Duration = 0.12, FalloffSpeed = 3000 },
		HitSimSlowParameters =
		{
			{ ScreenPreWait = 0.02, Fraction = 0.01, LerpTime = 0 },
			{ ScreenPreWait = 0.10, Fraction = 1.0, LerpTime = 0 },
		},
	},

	HydraSlam =
	{
		HitSimSlowParameters =
		{
			{ ScreenPreWait = 0.02, Fraction = 0.01, LerpTime = 0 },
			{ ScreenPreWait = 0.12, Fraction = 1.0, LerpTime = 0 },
		},

		AIData =
		{
			PreAttackAnimation = "EnemyHydraIdle",
			FireAnimation = "EnemyHydraSlamCharge",
			PostAttackAnimation = "EnemyHydraSlamFire",
			PreAttackDuration = 0.0,
			FireDuration = 1.0,
			PostAttackDuration = 2.0,
			AIAttackDistance = 400,
			AIMoveWithinRangeTimeout = 3.0,
			AIAngleTowardsPlayerWhileFiring = false,
			AITrackTargetDuringCharge = false,

			MaxPlayerDistance = 600,
			MinAttacksBetweenUse = 3,
			ForceUseIfReady = true,
		},
		Sounds =
		{
			FireSounds =
			{
				{ Name = "/SFX/Enemy Sounds/HydraHead/EmoteAttacking" },
			},
		},

		HitScreenshake = { Distance = 3, Speed = 1000, Duration = 0.12, FalloffSpeed = 3000 },
		HitSimSlowParameters =
		{
			{ ScreenPreWait = 0.02, Fraction = 0.01, LerpTime = 0 },
			{ ScreenPreWait = 0.15, Fraction = 1.0, LerpTime = 0 },
		},
	},


	HydraSlamFrenzy =
	{
		HitSimSlowParameters =
		{
			{ ScreenPreWait = 0.02, Fraction = 0.01, LerpTime = 0 },
			{ ScreenPreWait = 0.12, Fraction = 1.0, LerpTime = 0 },
		},

		AIData =
		{
			PreAttackAnimation = "EnemyHydraIdle",
			FireAnimation = "EnemyHydraSlamCharge",
			PostAttackAnimation = "EnemyHydraSlamFire",
			PreAttackDuration = 0.0,
			FireDuration = 1.0,
			PostAttackDuration = 2.0,
			AIAttackDistance = 400,
			AIMoveWithinRangeTimeout = 3.0,
			AIAngleTowardsPlayerWhileFiring = false,
			AITrackTargetDuringCharge = false,

			AIFireTicksMin = 3,
			AIFireTicksMax = 3,
			AIFireTicksCooldown = 1.0,

			MaxPlayerDistance = 600,
			MinAttacksBetweenUse = 1,
		},

		HitScreenshake = { Distance = 3, Speed = 1000, Duration = 0.12, FalloffSpeed = 3000 },
		HitSimSlowParameters =
		{
			{ ScreenPreWait = 0.02, Fraction = 0.01, LerpTime = 0 },
			{ ScreenPreWait = 0.15, Fraction = 1.0, LerpTime = 0 },
		},
	},

	HydraLavaSpit =
	{
		AIData =
		{
			PreAttackAnimation = "EnemyHydraMouthOpening_Start",
			FireAnimation = "EnemyHydraMouthOpening_Loop",
			PostAttackAnimation = "EnemyHydraMouthOpening_End",
			PreAttackDuration = 1.0,
			FireDuration = 0.5,
			PostAttackDuration = 1.0,
			AIAttackDistance = 1050,
			AIAngleTowardsPlayerWhileFiring = true,
			AITrackTargetDuringCharge = true,
			AIFireTicksMin = 5,
			AIFireTicksMax = 6,
			AIFireTicksCooldown = 0.1,
		},
	},

	HydraDart =
	{
		AIData =
		{
			PreAttackAnimation = "EnemyHydraRangedPreAttack",
			FireAnimation = "EnemyHydraRangedFire",
			PostAttackAnimation = "EnemyHydraRangedPostAttack",
			PreAttackWaitForAnimation = true,
			FireDuration = 0.6,
			PostAttackDuration = 0.5,
			AIAttackDistance = 50,
			AIBufferDistance = 50,
			AIAngleTowardsPlayerWhileFiring = true,
			AITrackTargetDuringCharge = true,
			MoveToId = 480903,

			AIFireTicksMin = 5,
			AIFireTicksMax = 5,
			AIFireTicksCooldown = 0.6,

			MinAttacksBetweenUse = 2,
		},
		Sounds =
		{
			FireSounds =
			{
				{ Name = "/SFX/Enemy Sounds/HydraHead/EmoteAttacking" },
				{ Name = "/SFX/HellFireShoot" },
			},
		},

		HitSimSlowParameters =
		{
			{ ScreenPreWait = 0.02, Fraction = 0.25, LerpTime = 0 },
			{ ScreenPreWait = 0.12, Fraction = 1.0, LerpTime = 0.1 },
		},
	},

	HydraDartFrenzy =
	{
		AIData =
		{
			PreAttackAnimation = "EnemyHydraMouthOpening_Start",
			FireAnimation = "EnemyHydraMouthOpening_End",
			PostAttackAnimation = "EnemyHydraIdle",
			PreAttackDuration = 1.0,
			FireDuration = 0.5,
			PostAttackDuration = 1.0,
			AIAttackDistance = 50,
			AIBufferDistance = 50,
			AIAngleTowardsPlayerWhileFiring = true,
			AITrackTargetDuringCharge = true,
			MoveToId = 480903,
			AIFireTicksMin = 7,
			AIFireTicksMax = 7,
			AIFireTicksCooldown = 0.3,
			RetreatBeforeAttack = true,
			MinAttacksBetweenUse = 1,
		},

		HitSimSlowParameters =
		{
			{ ScreenPreWait = 0.02, Fraction = 0.25, LerpTime = 0 },
			{ ScreenPreWait = 0.12, Fraction = 1.0, LerpTime = 0.1 },
		},
	},

	HydraDartVolley =
	{
		AIData =
		{
			PreAttackAnimation = "EnemyHydraMouthOpening_Start",
			FireAnimation = "EnemyHydraMouthOpening_Loop",
			PostAttackAnimation = "EnemyHydraMouthOpening_End",
			PreAttackDuration = 1.0,
			FireDuration = 3.0,
			PostAttackDuration = 1.0,
			AIAttackDistance = 50,
			AIBufferDistance = 50,
			AIAngleTowardsPlayerWhileFiring = true,
			AITrackTargetDuringCharge = true,
			MoveToId = 480903,
			MinAttacksBetweenUse = 1,
		},

		HitSimSlowParameters =
		{
			{ ScreenPreWait = 0.02, Fraction = 0.25, LerpTime = 0 },
			{ ScreenPreWait = 0.12, Fraction = 1.0, LerpTime = 0.1 },
		},
	},

	HydraShockwave =
	{
		AIData =
		{
			PreAttackAnimation = "EnemyHydraRoarPreAttack",
			FireAnimation = "EnemyHydraRoarFire",
			PostAttackAnimation = "EnemyHydraRoarReturnToIdle",
			PreAttackDuration = 0.8,
			FireDuration = 0.5,
			PostAttackDuration = 2.0,
			AIAttackDistance = 2000,
			AIAngleTowardsPlayerWhileFiring = true,
			AITrackTargetDuringCharge = false,

			MinAttacksBetweenUse = 2,
		},

		HitSimSlowParameters =
		{
			{ ScreenPreWait = 0.02, Fraction = 0.25, LerpTime = 0 },
			{ ScreenPreWait = 0.12, Fraction = 1.0, LerpTime = 0.1 },
		},
	},

	HydraRoar =
	{
		AIData =
		{
			PreAttackAnimation = "EnemyHydraRoarPreAttack",
			FireAnimation = "EnemyHydraRoarFire",
			PostAttackAnimation = "EnemyHydraRoarReturnToIdle",
			PreAttackDuration = 1.0,
			FireDuration = 3.0,
			PostAttackDuration = 3.0,
			AIAttackDistance = 2000,
			AIAngleTowardsPlayerWhileFiring = true,
			AITrackTargetDuringCharge = false,

			MinAttacksBetweenUse = 2,
		},

		Sounds =
		{
			FireSounds =
			{
				{ Name = "/SFX/Enemy Sounds/HydraHead/EmoteAlerted" },
			},
		},
	},

	HydraSummon =
	{
		AIData =
		{
			PreAttackAnimation = "EnemyHydraMouthOpening_Start",
			FireAnimation = "EnemyHydraMouthOpening_End",
			PostAttackAnimation = "EnemyHydraIdle",
			PreAttackDuration = 1.0,
			FireDuration = 0.2,
			PostAttackDuration = 0.5,
			AIAttackDistance = 950,
			AIBufferDistance = 600,
			AIAngleTowardsPlayerWhileFiring = false,
			AITrackTargetDuringCharge = true,

			MaxActiveSpawns = 5,
			SpawnGroupName = "Spawner480902",

			MinAttacksBetweenUse = 3,

			AIFireTicksMin = 2,
			AIFireTicksMax = 3,
			AIFireTicksCooldown = 0.4,
		}
	},

	HydraSpawns =
	{
		StartingWeapon = false,

		AIData =
		{
			FireFunctionName = "HydraSpawns",
			--FireAnimation = "FuryLightning",
			AIAttackDistance = 50,
			AIBufferDistance = 10,
			FireCooldown = 0,

			SpawnRadius = 0,
			SpawnInterval = 0.0,
			SpawnCount = 1,
			SpawnOptions =
			{
				"BloodlessNaked",
			},
		},
	},

	HydraHeal =
	{
		AIData =
		{
			PreAttackAnimation = "EnemyHydraHealing",
			FireAnimation = "EnemyHydraHealing",
			PostAttackAnimation = "EnemyHydraHealing",
			PreAttackDuration = 1.0,
			FireDuration = 3.0,
			PostAttackDuration = 1.0,
			AIAttackDistance = 1500,
			AIAngleTowardsPlayerWhileFiring = true,
			AITrackTargetDuringCharge = false,
			TargetFriends = true,

			MinAttacksBetweenUse = 1,
		},
	},

	HeavyMelee =
	{
		StartingWeapon = false,

		HitScreenshake = { Distance = 3, Speed = 1000, Duration = 0.12, FalloffSpeed = 3000 },
		HitSimSlowParameters =
		{
			{ ScreenPreWait = 0.02, Fraction = 0.01, LerpTime = 0 },
			{ ScreenPreWait = 0.16, Fraction = 1.0, LerpTime = 0 },
		},

		AIData =
		{
			AITrackTargetDuringCharge = false,
			AIAngleTowardsPlayerWhileFiring = false,
		},

		Upgrades = { },
	},

	PunchingBagUnitWeapon =
	{
		StartingWeapon = false,

		HitScreenshake = { Distance = 3, Speed = 1000, Duration = 0.12, FalloffSpeed = 3000 },
		HitSimSlowParameters =
		{
			{ ScreenPreWait = 0.02, Fraction = 0.01, LerpTime = 0 },
			{ ScreenPreWait = 0.18, Fraction = 1.0, LerpTime = 0 },
		},
		Sounds =
		{

			ImpactSounds =
			{
				Invulnerable = "/SFX/ArrowWallHitClankSmall",
				BrickObstacle = "/SFX/SwordWallHitClankSmall",
				StoneObstacle = "/SFX/ArrowMetalStoneClang",
				MetalObstacle = "/SFX/ArrowMetalStoneClang",
			},
		},

		AIData =
		{
			AITrackTargetDuringCharge = false,
			AIAngleTowardsPlayerWhileFiring = false,
		},

		Upgrades = { },
	},

	GluttonObstacleStun =
	{
		Sounds =
		{
			FireSounds =
			{
				{ Name = "/SFX/Enemy Sounds/PunchingBag/EmoteDizzy" },
			},
		},
	},

	BerserkMeleeWeapon =
	{
		StartingWeapon = false,

		HitScreenshake = { Distance = 3, Speed = 1000, Duration = 0.12, FalloffSpeed = 3000 },
		HitSimSlowParameters =
		{
			{ ScreenPreWait = 0.02, Fraction = 0.01, LerpTime = 0 },
			{ ScreenPreWait = 0.1, Fraction = 1.0, LerpTime = 0 },
		},
		Upgrades = { },
	},

	DamageOnTouchWeapon =
	{
		StartingWeapon = false,

		HitScreenshake = { Distance = 3, Speed = 1000, Duration = 0.12, FalloffSpeed = 3000 },
		HitSimSlowParameters =
		{
			{ ScreenPreWait = 0.02, Fraction = 0.01, LerpTime = 0 },
			{ ScreenPreWait = 0.1, Fraction = 1.0, LerpTime = 0 },
		},
		Upgrades = { },
	},

	LightRangedWeapon =
	{
		StartingWeapon = false,

		HitScreenshake = { Distance = 3, Speed = 300, Duration = 0.06, FalloffSpeed = 3000 },
		HitSimSlowParameters =
		{
			{ ScreenPreWait = 0.02, Fraction = 0.25, LerpTime = 0 },
			{ ScreenPreWait = 0.16, Fraction = 1.0, LerpTime = 0.1 },
		},
		Upgrades = { },
	},

	LightRangedWeaponElite =
	{
		StartingWeapon = false,

		HitScreenshake = { Distance = 3, Speed = 300, Duration = 0.06, FalloffSpeed = 3000 },
		HitSimSlowParameters =
		{
			{ ScreenPreWait = 0.02, Fraction = 0.25, LerpTime = 0 },
			{ ScreenPreWait = 0.16, Fraction = 1.0, LerpTime = 0.1 },
		},
		Upgrades = { },
	},

	SwarmerMelee =
	{
		StartingWeapon = false,

		--HitScreenshake = { Distance = 2, Speed = 200, Duration = 0.06, FalloffSpeed = 3000 },
		HitSimSlowParameters =
		{
			{ ScreenPreWait = 0.02, Fraction = 0.25, LerpTime = 0 },
			{ ScreenPreWait = 0.12, Fraction = 1.0, LerpTime = 0.1 },
		},
		Upgrades = { },

	},

	SwarmerSelfDestruct =
	{
		StartingWeapon = false,

		HitScreenshake = { Distance = 8, Speed = 800, Duration = 0.08, FalloffSpeed = 3000 },
		HitSimSlowParameters =
		{
			{ ScreenPreWait = 0.02, Fraction = 0.01, LerpTime = 0 },
			{ ScreenPreWait = 0.04, Fraction = 1.0, LerpTime = 0.1 },
		},
		Upgrades = { },
	},

	HeavyRangedWeapon =
	{
		StartingWeapon = false,
		RapidDamageType = true,

		HitScreenshake = { Distance = 3, Speed = 300, Duration = 0.06, FalloffSpeed = 3000 },
		Upgrades = { },

		CauseImpactReaction = false,
		ImpactReactionHitsOverride = 0.1,
	},

	SeekingShotWeapon =
	{
		StartingWeapon = false,

		HitSimSlowParameters =
		{
			{ ScreenPreWait = 0.02, Fraction = 0.25, LerpTime = 0 },
			{ ScreenPreWait = 0.1, Fraction = 1.0, LerpTime = 0.1 },
		},
		Upgrades = { },
	},

	SpreadShotWeapon =
	{
		StartingWeapon = false,

		HitSimSlowParameters =
		{
			{ ScreenPreWait = 0.02, Fraction = 0.25, LerpTime = 0 },
			{ ScreenPreWait = 0.1, Fraction = 1.0, LerpTime = 0.1 },
		},
		Upgrades = { },
	},

	ExplosiveBlast =
	{
		StartingWeapon = false,

		HitSimSlowParameters =
		{
			{ ScreenPreWait = 0.1, Fraction = 0.25, LerpTime = 0 },
			{ ScreenPreWait = 0.1, Fraction = 1.0, LerpTime = 0.1 },
		},
		Upgrades = { },
	},

	BloodMineBlast1 =
	{
		StartingWeapon = false,

		HitSimSlowParameters =
		{
			{ ScreenPreWait = 0.1, Fraction = 0.25, LerpTime = 0 },
			{ ScreenPreWait = 0.1, Fraction = 1.0, LerpTime = 0.1 },
		},
		Upgrades = { },
	},

	BloodMineBlast2 =
	{
		StartingWeapon = false,

		HitSimSlowParameters =
		{
			{ ScreenPreWait = 0.1, Fraction = 0.25, LerpTime = 0 },
			{ ScreenPreWait = 0.1, Fraction = 1.0, LerpTime = 0.1 },
		},
		Upgrades = { },
	},

	HeavyLunger =
	{
		StartingWeapon = false,

		HitScreenshake = { Distance = 3, Speed = 1000, Duration = 0.12, FalloffSpeed = 3000 },
		HitSimSlowParameters =
		{
			{ ScreenPreWait = 0.02, Fraction = 0.01, LerpTime = 0 },
			{ ScreenPreWait = 0.20, Fraction = 1.0, LerpTime = 0 },
		},
		Upgrades = { },
	},

	GrenadierWeapon =
	{
		StartingWeapon = false,

		HitSimSlowParameters =
		{
			{ ScreenPreWait = 0.02, Fraction = 0.25, LerpTime = 0 },
			{ ScreenPreWait = 0.1, Fraction = 1.0, LerpTime = 0.1 },
		},
		Upgrades = { },

		Sounds =
		{
			FireSounds =
			{
				{ Name = "/SFX/Enemy Sounds/Caster/EmoteGrenadeAttacking" },
			},
		},
	},

	HeavyAssaultMelee =
	{
		StartingWeapon = false,

		HitSimSlowParameters =
		{
			{ ScreenPreWait = 0.02, Fraction = 0.01, LerpTime = 0 },
			{ ScreenPreWait = 0.12, Fraction = 1.0, LerpTime = 0.1 },
		},
		Upgrades = { },
	},

	HeavyAssaultRangedAttack =
	{
		StartingWeapon = false,

		HitSimSlowParameters =
		{
			{ ScreenPreWait = 0.02, Fraction = 0.25, LerpTime = 0 },
			{ ScreenPreWait = 0.12, Fraction = 1.0, LerpTime = 0.1 },
		},
		Upgrades = { },
	},

	ShieldAllies =
	{
		Sounds =
		{
			ImpactSounds =
			{
				Bone = "/Leftovers/SFX/PositiveTalismanProc_1",
				Brick = "/Leftovers/SFX/PositiveTalismanProc_1",
				Organic = "/Leftovers/SFX/PositiveTalismanProc_1",
			},
		},
	},

	FreezeTrapWeapon =
	{
		OnHitFunctionNames = { "HitByFreezeWeaponPresentation", "FreezeEscape", "DisplayFreezeEscapeHint" }
	},

	LavaTileWeapon =
	{
		RapidDamageType = true,
		CauseLeap = true,
		RumbleOnlyOnPlayerHit = true,
	},
	LavaTileTriangle01Weapon =
	{
		InheritFrom = { "LavaTileWeapon", },
	},
	LavaTileTriangle02Weapon =
	{
		InheritFrom = { "LavaTileWeapon", },
	},

	-- Environmental Weapons
	DartTrapWeapon =
	{
		Sounds =
		{

			ImpactSounds =
			{
				Invulnerable = "/SFX/ArrowWallHitClankSmall",
				Armored = "/SFX/Player Sounds/ZagreusShieldRicochet",
				Bone = "/SFX/ArrowMetalBoneSmash",
				Brick = "/SFX/SwordWallHitClankSmall",
				Stone = "/SFX/ArrowMetalStoneClang",
				Organic = "/SFX/ArrowImpactSplatter",
			},
		},
	},

	RubbleFall =
	{
		StartingWeapon = false,

		FireScreenshake = { Distance = 3, Speed = 300, Duration = 0.15, FalloffSpeed = 3000 },
		HitSimSlowParameters =
		{
			{ ScreenPreWait = 0.02, Fraction = 0.01, LerpTime = 0 },
			{ ScreenPreWait = 0.02, Fraction = 0.10, LerpTime = 0 },
			{ ScreenPreWait = 0.06, Fraction = 1.0, LerpTime = 0.07 },
		},

		Upgrades = { },
		HitText = "RubbleSlamHit",
		KillText = "RubbleSlamKill",

		ImpactSounds =
		{
			Invulnerable = "/SFX/Player Sounds/ZagreusShieldRicochet",
			Armored = "/SFX/Player Sounds/ZagreusShieldRicochet",
			Bone = "/SFX/ArrowMetalBoneSmash",
			Brick = "/SFX/ArrowMetalStoneClang",
			Stone = "/SFX/ArrowMetalStoneClang",
			Organic = "/SFX/ArrowImpactSplatter",
			StoneObstacle = "/SFX/ArrowWallHitClankSmall",
			BrickObstacle = "/SFX/ArrowWallHitClankSmall",
			MetalObstacle = "/SFX/ArrowWallHitClankSmall",
		},
		OnDestroyVoiceLines =
		{
			BreakIfPlayed = true,
			RandomRemaining = true,
			PlayOnceThisRun = true,
			PreLineWait = 0.45,
			CooldownTime = 50,
			CooldownName = "ZagQuipped",

			-- Heads up.
			{ Cue = "/VO/ZagreusField_0995", },
			-- That's what you get.
			{ Cue = "/VO/ZagreusField_0996", },
			-- You're nothing.
			{ Cue = "/VO/ZagreusField_0997", },
			-- Back to dust.
			{ Cue = "/VO/ZagreusField_0998", },
			-- Crushed.
			{ Cue = "/VO/ZagreusField_0999", },
		},
	},

	RubbleFallLarge =
	{
		InheritFrom = { "RubbleFall", },

		HitSimSlowParameters =
		{
			{ ScreenPreWait = 0.02, Fraction = 0.01, LerpTime = 0 },
			{ ScreenPreWait = 0.04, Fraction = 0.10, LerpTime = 0 },
			{ ScreenPreWait = 0.08, Fraction = 1.0, LerpTime = 0.07 },
		},
	},

	PoisonGasWeapon =
	{
		OnHitFunctionNames = { "HitByPoisonGasWeaponPresentation",  }
	},

	ArtemisShoutWeapon =
	{
		BlockWrathGain = true,
	},

	LightningStrikeX =
	{
		BlockWrathGain = true,
	},

	AthenaShieldBlast =
	{
		BlockWrathGain = true,
	},

	PoseidonShoutWeapon =
	{
		BlockWrathGain = true,
	},

	AphroditeShoutWeapon =
	{
		BlockWrathGain = true,
	},

	AresShoutWeapon =
	{
		BlockWrathGain = true,
	},

	DionysusShoutWeapon =
	{
		BlockWrathGain = true,
	},
}

ProjectileData =
{
	NoShakeProjectile =
	{
		CancelCameraShake = true,
	},
	NoSlowFrameProjectile =
	{
		CancelSlowFrames = true,
	},
	HydraHeal =
	{
		InheritFrom = { "NoSlowFrameProjectile", },
	},
	HealBeam =
	{
		InheritFrom = { "NoSlowFrameProjectile", },
	},
	ShieldBeam =
	{
		InheritFrom = { "NoSlowFrameProjectile", },
		NoHitInvulnerableText = true,
	},
	HeavyRangedWeapon =
	{
		InheritFrom = { "NoSlowFrameProjectile", },
	},
	AresEnemyWeapon =
	{
		InheritFrom = { "NoSlowFrameProjectile", },
	},
	AphroditeEnemyWeapon =
	{
		InheritFrom = { "NoSlowFrameProjectile", },
	},
	ZeusProjectile =
	{
		InheritFrom = { "NoSlowFrameProjectile", },
	},
	LightningSpark =
	{
		InheritFrom = { "NoSlowFrameProjectile", },
		NeverStore = true,
	},
	AphroditeProjectile =
	{
		InheritFrom = { "NoSlowFrameProjectile", },
		StoreAmmoInLastHit = true,
	},
	AresProjectile =
	{
		InheritFrom = { "NoSlowFrameProjectile", "NoShakeProjectile"},
		Sounds =
		{
			ImpactSounds =
			{
				Invulnerable = "/SFX/AresBladeSlice",
				Armored = "/SFX/Player Sounds/ZagreusShieldRicochet",
				Bone = "/SFX/AresBladeSlice",
				Brick = "/SFX/AresBladeSlice",
				Stone = "/SFX/AresBladeSlice",
				Organic = "/SFX/AresBladeSlice",
				StoneObstacle = "/SFX/AresBladeSlice",
				BrickObstacle = "/SFX/AresBladeSlice",
				MetalObstacle = "/SFX/AresBladeSlice",
			},
		},
	},
	HermesProjectile =
	{
		InheritFrom = { "NoSlowFrameProjectile", "NoShakeProjectile" },
	},
	DionysusProjectile =
	{
		InheritFrom = { "NoSlowFrameProjectile", "NoShakeProjectile" },
	},
	DionysusField =
	{
		InheritFrom = { "NoSlowFrameProjectile", "NoShakeProjectile" },
	},
	AthenaShieldSpawner =
	{
		InheritFrom = { "NoSlowFrameProjectile", "NoShakeProjectile" },
	},
	AthenaShieldSpawnerAlt =
	{
		InheritFrom = { "NoSlowFrameProjectile", "NoShakeProjectile" },
	},
	DeathBallDash =
	{
		InheritFrom = { "NoSlowFrameProjectile", "NoShakeProjectile" },
	},

	WaterBlastRam =
	{
		Sounds =
		{
			ImpactSounds =
			{
				Armored = "/SFX/Player Sounds/ZagreusShieldRicochet",
				Bone = "/Leftovers/World Sounds/PhysicalImpact",
				Brick = "/Leftovers/World Sounds/PhysicalImpact",
				Stone = "/Leftovers/World Sounds/PhysicalImpact",
				Organic = "/Leftovers/World Sounds/PhysicalImpact",
			},
		}
	},
	AresInvisibleAoE =
	{
		InheritFrom = { "AresProjectile" },
	},
	AphroditeInvisibleAoE =
	{
		InheritFrom = { "NoSlowFrameProjectile", "NoShakeProjectile" },
	},
	DionysusOnHit =
	{
		InheritFrom = { "NoSlowFrameProjectile", "NoShakeProjectile" },
	},
	ArtemisShoutWeapon =
	{
		InheritFrom = { "NoSlowFrameProjectile", "NoShakeProjectile" },
	},
	ThanatosWeapon2 =
	{
		InheritFrom = { "NoSlowFrameProjectile", "NoShakeProjectile" },
	},
	ApolloProjectile =
	{
		InheritFrom = { "NoSlowFrameProjectile", "NoShakeProjectile" },
	},
	DionysusDashField =
	{
		InheritFrom = { "NoSlowFrameProjectile", "NoShakeProjectile" },
	},
	AphroditeShoutWeapon =
	{
		InheritFrom = { "NoSlowFrameProjectile", "NoShakeProjectile" },
	},
	AresShoutWeapon =
	{
		InheritFrom = { "NoSlowFrameProjectile", "NoShakeProjectile" },
	},
	DionysusShoutField =
	{
		InheritFrom = { "NoSlowFrameProjectile", "NoShakeProjectile" },
	},
	DionysusContinuousField =
	{
		InheritFrom = { "NoSlowFrameProjectile", "NoShakeProjectile" },
	},
	DionysusDeathField =
	{
		InheritFrom = { "NoSlowFrameProjectile", "NoShakeProjectile" },
	},

	RangedWeapon =
	{
		AmmoDropKillForceMin = 900,
		AmmoDropKillForceMax = 950,
		AmmoDropKillUpwardForceMin = 300,
		AmmoDropKillUpwardForceMax = 300,
	},
	PoseidonProjectile =
	{
		AmmoDropForceMin = 100,
		AmmoDropForceMax = 200,
		AmmoDropUpwardForceMin = 1000,
		AmmoDropUpwardForceMax = 1000,

		AmmoDropKillForceMin = 900,
		AmmoDropKillForceMax = 950,
		AmmoDropKillUpwardForceMin = 300,
		AmmoDropKillUpwardForceMax = 300,
	},
	AthenaDeflectingProjectile =
	{
		StoreAmmoInLastHit = true,
	},
}

GlobalVoiceLines = GlobalVoiceLines or {}
GlobalVoiceLines.OpenedShopLines_Old =
{
	{
		RandomRemaining = true,
		PlayOnceThisRun = true,

		-- The smithing god appeared before him then.
		{ Cue = "/VO/Storyteller_0099", PreLineWait = 0.45 },

		-- The god of smithing made available his peerless craft.
		{ Cue = "/VO/Storyteller_0100", PreLineWait = 0.45 },

	},
}

GlobalVoiceLines.PurchasedWeaponMetaUpgradeLines_Old =
{
	{
		RandomRemaining = true,
		PlayOnceThisRun = true,

		-- A taste of sweet ambrosia sent the blacksmith straight to work.
		{ Cue = "/VO/Storyteller_0101", PreLineWait = 0.35 },
	},
}
