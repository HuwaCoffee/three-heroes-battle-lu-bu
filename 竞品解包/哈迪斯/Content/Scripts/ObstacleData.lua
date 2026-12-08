ObstacleData =
{
	ExitDoor =
	{
		IsDefaultDoor = true,

		UseText = "UseExitDoorWhileLocked",
		UnlockedUseText = "UseLeaveRoom",

		LockedUseSound = "/Leftovers/World Sounds/Caravan Interior/ChestClose",
		UnlockedUseSound = "/Leftovers/SFX/DoorClose",

		AddToGroup = "ExitDoors",

		ExitBlockedVoiceLines =
		{
			BreakIfPlayed = true,
			RandomRemaining = true,
			PreLineWait = 0.25,
			CooldownTime = 6,

			-- I can't.
			{ Cue = "/VO/ZagreusField_0390", RequiredKillEnemiesNotFound = true, },
			-- Can't do that.
			{ Cue = "/VO/ZagreusField_0391", RequiredKillEnemiesNotFound = true, },
			-- It's no use.
			{ Cue = "/VO/ZagreusField_0392", RequiredKillEnemiesNotFound = true, },
			-- No use.
			{ Cue = "/VO/ZagreusField_0393", RequiredKillEnemiesNotFound = true, },
			-- No way.
			{ Cue = "/VO/ZagreusField_0394", RequiredKillEnemiesNotFound = true, },
			-- Not now.
			{ Cue = "/VO/ZagreusField_0395", RequiredKillEnemiesNotFound = true, },
			-- Not yet.
			{ Cue = "/VO/ZagreusField_0238", RequiredKillEnemiesNotFound = true, },

			-- I can't!
			{ Cue = "/VO/ZagreusField_0084", RequiredKillEnemiesFound = true, },
			-- Can't do that!
			{ Cue = "/VO/ZagreusField_0088", RequiredKillEnemiesFound = true, },
			-- Not now!
			{ Cue = "/VO/ZagreusField_0090", RequiredKillEnemiesFound = true, },
			-- Not yet!
			{ Cue = "/VO/ZagreusField_0239", RequiredKillEnemiesFound = true, },
			-- Got to fight!
			{ Cue = "/VO/ZagreusField_0246", RequiredKillEnemiesFound = true, },
			-- Stuck!
			{ Cue = "/VO/ZagreusField_0247", RequiredKillEnemiesFound = true, },
			-- No use!
			{ Cue = "/VO/ZagreusField_0248", RequiredKillEnemiesFound = true, },
			-- It's no use!
			{ Cue = "/VO/ZagreusField_0249", RequiredKillEnemiesFound = true, },
		},
	},

	TartarusDoor03b =
	{
		InheritFrom = { "ExitDoor", },

		UsePromptOffsetX = 20,
		UsePromptOffsetY = -30,
		ExitThroughCenter = true,

		UnlockedAnimation = "DoorUnlocked",
		ExitDoorOpenAnimation = "DoorOpen",
		ExitDoorCloseAnimation = "DoorClose",

		-- intentionally blank, on the anim
		UnlockedUseSound = "",
	},

	AsphodelExitDoor =
	{
		InheritFrom = { "ExitDoor", },

		UnlockedUseText = "UseLeaveRoomAsphodel",

		LockedUseSound = "/Leftovers/SFX/OutOfAmmo",
		UnlockedUseSound = "/SFX/WeaponUnlock",

		ExitFunctionName = "AsphodelLeaveRoomPresentation",

		UnlockedAnimation = "ExitDoorLinesAsphodelUnlocked",
		ExitDoorOpenAnimation = "ExitDoorLinesAsphodelUsed",
		ExitDoorCloseAnimation = "ExitDoorLinesAsphodelUsed",
	},

	WeaponShop =
	{
		UseText = "UseStore",

		OverheadTextFontSize = 20,
		OverheadTextOffset = -110,
		OverheadTextColor = Color.Gold,
	},

	BoatPoint =
	{
		UseText = "UseStore",
	},

	GiftRack =
	{
		UseText = "UseAwardMenu",
		UsePromptOffsetX = 65,
		UsePromptOffsetY = -50,
	},

	MetaUpgradeScreen =
	{
		UseText = "UseMetaUpgradeScreen",
	},

	HealthFountain =
	{
		UseText = "UseFountainHeal",
		-- UsedText = "PlayerHealed_Fountain",
		UseSound = "/Leftovers/Menu Sounds/AscensionConfirm",
		BlockExitUntilUsed = true,
		BlockExitText = "ExitBlockedByReprieve",
		HealingSpentAnimation = "HealthFountainEmpty",
		HealFraction = 0.40,
		ExtractValues =
		{
			{
				Key = "HealFraction",
				ExtractAs = "TooltipHeal",
				Format = "PercentPlayerHealth",
			},
		},
		OnUsedVoiceLines =
		{
			RandomRemaining = true,
			BreakIfPlayed = true,
			PreLineWait = 0.55,
			-- That's better.
			{ Cue = "/VO/ZagreusField_0133", },
			-- Hmm.
			{ Cue = "/VO/ZagreusField_0134", },
			-- Good.
			{ Cue = "/VO/ZagreusField_0135", CooldownName = "SaidGoodRecently", CooldownTime = 40, },
			-- That's a relief.
			{ Cue = "/VO/ZagreusField_0299", },
			-- Much better.
			{ Cue = "/VO/ZagreusField_0300", },
			-- There we go.
			{ Cue = "/VO/ZagreusField_0301", },
			-- Mmph.
			{ Cue = "/VO/ZagreusField_0302", },
			-- Whew...
			{ Cue = "/VO/ZagreusField_0303", },
		},

	},

	TartarusGhost01 =
	{
		OnKillGlobalVoiceLines = "ShadeKilledVoiceLines",
		KillsRequiredForVoiceLines = 10,
		EmoteReactionOnCollide = true,
		AlphaMin = 0.2,
		AlphaMax = 1.0,
	},

	GhostInspectPoint =
	{
		UseText = "UseGhostInspectPoint",
	},

	TartarusPillarBase04 =
	{
		Material = "Stone",

		OnHitShake = { Distance = 3, Speed = 300, Duration = 0.15 },
		ImpactReaction =
		{
			Animation = "TartarusPillarBase04A-Fx",
			RequiredHitsForImpactReaction = 1,
			SpawnRandomObstacle = { "TartarusRubble02", "TartarusRubble02b", "TartarusRubble02c", },
			SpawnOffsetXMin = 50,
			SpawnOffsetXMax = 150,
			SpawnOffsetYMin = 50,
			SpawnOffsetYMax = 130,
			SpawnOffsetZ = 1000,
			FallForce = 1500,
			SpawnScaleMin = 0.2,
			SpawnScaleMax = 0.4,
			SwapData = "TartarusPillarBase04A",
		},
	},

	TartarusPillarBase04A =
	{
		Material = "Stone",

		OnHitShake = { Distance = 3, Speed = 300, Duration = 0.15 },
		ImpactReaction =
		{
			Animation = "TartarusPillarBase04B-Fx",
			RequiredHitsForImpactReaction = 2,
			SpawnRandomObstacle = { "TartarusRubble02", "TartarusRubble02b", "TartarusRubble02c", },
			SpawnAmount = 2,
			SpawnOffsetXMin = 50,
			SpawnOffsetXMax = 150,
			SpawnOffsetYMin = 50,
			SpawnOffsetYMax = 130,
			SpawnOffsetZ = 2000,
			FallForce = 3000,
			SpawnScaleMin = 0.2,
			SpawnScaleMax = 0.4,
			SwapData = "TartarusPillarBase04B",
			GlobalVoiceLines = "BreakingStuffVoiceLines",
			CausesOcclusion = false,
		},
	},

	TartarusPillarBase04B =
	{
		Material = "Stone",

		OnHitShake = { Distance = 3, Speed = 300, Duration = 0.15 },
		ImpactReaction =
		{
			Animation = "TartarusPillarBase04C-Fx",
			RequiredHitsForImpactReaction = 3,
			SpawnRandomObstacle = { "TartarusRubble02", "TartarusRubble02b", "TartarusRubble02c", },
			SpawnAmount = 4,
			SpawnOffsetXMin = 50,
			SpawnOffsetXMax = 150,
			SpawnOffsetYMin = 50,
			SpawnOffsetYMax = 130,
			SpawnOffsetZ = 1000,
			FallForce = 3000,
			SpawnScaleMin = 0.2,
			SpawnScaleMax = 0.4,
			SwapData = "TartarusPillarBase04C",
			CausesOcclusion = false,
		},
	},

	TartarusPillarBase04C =
	{
		Material = "Stone",

		SpawnPropertyChanges =
		{
			{
				ThingProperty = "StopsProjectiles",
				ChangeValue = false,
			},
			{
				ThingProperty = "DrawVfxOnTop",
				ChangeValue = true,
			},
		},
	},

	TartarusHalfPillarBase04 =
	{
		Material = "Stone",

		OnHitShake = { Distance = 3, Speed = 300, Duration = 0.15 },
		ImpactReaction =
		{
			Animation = "Tilesets\\Tartarus\\Tartarus_HalfPillarBase_04A",
			RequiredHitsForImpactReaction = 3,
			SpawnOffsetXMin = 50,
			SpawnOffsetXMax = 150,
			SpawnOffsetYMin = 50,
			SpawnOffsetYMax = 130,
			SpawnOffsetZ = 1000,
			FallForce = 1500,
			SpawnScaleMin = 0.2,
			SpawnScaleMax = 0.4,
			SwapData = "TartarusHalfPillarBase04A",
		},
	},

	TartarusHalfPillarBase04A =
	{
		Material = "Stone",

		OnHitShake = { Distance = 3, Speed = 300, Duration = 0.15 },
		ImpactReaction =
		{
			Animation = "Tilesets\\Tartarus\\Tartarus_HalfPillarBase_04B",
			RequiredHitsForImpactReaction = 5,
			SpawnAmount = 2,
			SpawnOffsetXMin = 50,
			SpawnOffsetXMax = 150,
			SpawnOffsetYMin = 50,
			SpawnOffsetYMax = 130,
			SpawnOffsetZ = 2000,
			FallForce = 3000,
			SpawnScaleMin = 0.2,
			SpawnScaleMax = 0.4,
			SwapData = "TartarusHalfPillarBase04B",
			GlobalVoiceLines = "BreakingStuffVoiceLines",
		},
	},

	TartarusHalfPillarBase04B =
	{
		Material = "Stone",

		OnHitShake = { Distance = 3, Speed = 300, Duration = 0.15 },
		ImpactReaction =
		{
			Animation = "Tilesets\\Tartarus\\Tartarus_HalfPillarBase_04C",
			RequiredHitsForImpactReaction = 7,
			SpawnRandomObstacle = { "TartarusRubble02", "TartarusRubble02b", "TartarusRubble02c", },
			SpawnAmount = 4,
			SpawnOffsetXMin = 50,
			SpawnOffsetXMax = 150,
			SpawnOffsetYMin = 50,
			SpawnOffsetYMax = 130,
			SpawnOffsetZ = 1000,
			FallForce = 3000,
			SpawnScaleMin = 0.2,
			SpawnScaleMax = 0.4,
			SwapData = "TartarusHalfPillarBase04C",
		},
	},

	TartarusHalfPillarBase04C =
	{
		Material = "Stone",

		SpawnPropertyChanges =
		{
			{
				ThingProperty = "StopsProjectiles",
				ChangeValue = false,
			},
			{
				ThingProperty = "DrawVfxOnTop",
				ChangeValue = true,
			},
		},
	},

	TartarusRubble02 =
	{
		OnHitShake = { Distance = 3, Speed = 300, Duration = 0.15 },
		OnTouchdown =
		{
			Weapon = "RubbleFall",
		},

		AmmoDropOnDeath =
		{
			Chance = 0.20,
			MinAmmo = 1,
			MaxAmmo = 1,
		},
	},

	TartarusRubble02b =
	{
		InheritFrom = { "TartarusRubble02", },
	},

	TartarusRubble02c =
	{
		InheritFrom = { "TartarusRubble02", },
	},

	TartarusWallBrick03 =
	{
		RandomSwaps = { "TartarusWallPillar01", "TartarusWallMural01"},
	},

	AsphodelPillar06 =
	{
		Material = "Stone",

		OnTouchdown =
		{
			Weapon = "RubbleFall",
		},

		OnHitShake = { Distance = 3, Speed = 300, Duration = 0.15 },
		ImpactReaction =
		{
			Animation = "AsphodelPillar06A",
			RequiredHitsForImpactReaction = 1,
			SpawnRandomObstacle = {"AsphodelTerrainRock01", "AsphodelTerrainRock02", "AsphodelTerrainRock03"},
			SpawnOffsetXMin = 50,
			SpawnOffsetXMax = 150,
			SpawnOffsetYMin = 50,
			SpawnOffsetYMax = 130,
			SpawnOffsetZ = 1000,
			FallForce = 1500,
			SpawnScaleMin = 0.10,
			SpawnScaleMax = 0.15,
			SwapData = "AsphodelPillar06A",
		},
	},

	AsphodelPillar06A =
	{
		Material = "Stone",

		OnHitShake = { Distance = 3, Speed = 300, Duration = 0.15 },
		ImpactReaction =
		{
			Animation = "AsphodelPillar06B",
			RequiredHitsForImpactReaction = 4,
			SpawnRandomObstacle = {"AsphodelTerrainRock01", "AsphodelTerrainRock02", "AsphodelTerrainRock03"},
			SpawnAmount = 2,
			SpawnOffsetXMin = 50,
			SpawnOffsetXMax = 150,
			SpawnOffsetYMin = 50,
			SpawnOffsetYMax = 130,
			SpawnOffsetZ = 2000,
			FallForce = 3000,
			SpawnScaleMin = 0.10,
			SpawnScaleMax = 0.15,
			SwapData = "AsphodelPillar06B",
			GlobalVoiceLines = "BreakingStuffVoiceLines",
			CausesOcclusion = false,
		},
	},

	AsphodelPillar06B =
	{
		Material = "Stone",

		OnHitShake = { Distance = 3, Speed = 300, Duration = 0.15 },
		ImpactReaction =
		{
			Animation = "AsphodelPillar06C",
			RequiredHitsForImpactReaction = 5,
			SpawnObstacle = "AsphodelSkull",
			SpawnAmount = 1,
			SpawnOffsetXMin = 0,
			SpawnOffsetXMax = 0,
			SpawnOffsetYMin = -100,
			SpawnOffsetYMax = -100,
			SpawnOffsetZ = 2000,
			ShakeScreenSpeed = 100,
			ShakeScreenDistance = 5,
			ShakeScreenFalloffSpeed = 1000,
			ShakeScreenDuration = 0.5,
			FallForce = 8000,
			SpawnScaleMin = 1.0,
			SpawnScaleMax = 1.0,
			SwapData = "AsphodelPillar06C",
			CausesOcclusion = false,
			DropMoney =
			{
				Chance = 1.0,
				MinParcels = 5,
				MaxParcels = 8,
				ValueMultiplier = 0.10,
				Radius = 170,
			},
		},
	},

	AsphodelPillar06C =
	{
		Material = "Stone",

		SpawnPropertyChanges =
		{
			{
				ThingProperty = "StopsProjectiles",
				ChangeValue = false,
			},
			{
				ThingProperty = "DrawVfxOnTop",
				ChangeValue = true,
			},
		},
	},

	AsphodelDestructibleStalagmite =
	{
		Material = "Stone",

		OnTouchdown =
		{
			Weapon = "RubbleFall",
		},

		OnHitShake = { Distance = 3, Speed = 300, Duration = 0.15 },
		ImpactReaction =
		{
			Animation = "AsphodelDestructibleStalagmiteA",
			RequiredHitsForImpactReaction = 1,
			SpawnRandomObstacle = {"AsphodelTerrainRock01", "AsphodelTerrainRock02", "AsphodelTerrainRock03"},
			SpawnOffsetXMin = 50,
			SpawnOffsetXMax = 200,
			SpawnOffsetYMin = 50,
			SpawnOffsetYMax = 150,
			SpawnOffsetZ = 1000,
			FallForce = 1500,
			SpawnScaleMin = 0.10,
			SpawnScaleMax = 0.15,
			SwapData = "AsphodelDestructibleStalagmiteA",
		},
	},

	AsphodelDestructibleStalagmiteA =
	{
		Material = "Stone",

		OnHitShake = { Distance = 3, Speed = 300, Duration = 0.15 },
		ImpactReaction =
		{
			Animation = "AsphodelDestructibleStalagmiteB",
			RequiredHitsForImpactReaction = 4,
			SpawnRandomObstacle = {"AsphodelTerrainRock01", "AsphodelTerrainRock02", "AsphodelTerrainRock03"},
			SpawnAmount = 2,
			SpawnOffsetXMin = 50,
			SpawnOffsetXMax = 200,
			SpawnOffsetYMin = 50,
			SpawnOffsetYMax = 150,
			SpawnOffsetZ = 2000,
			FallForce = 3000,
			SpawnScaleMin = 0.10,
			SpawnScaleMax = 0.15,
			SwapData = "AsphodelDestructibleStalagmiteB",
			GlobalVoiceLines = "BreakingStuffVoiceLines",
			CausesOcclusion = false,
		},
	},

	AsphodelDestructibleStalagmiteB =
	{
		Material = "Stone",

		OnHitShake = { Distance = 3, Speed = 300, Duration = 0.15 },
		ImpactReaction =
		{
			Animation = "AsphodelDestructibleStalagmiteC",
			RequiredHitsForImpactReaction = 4,
			SpawnRandomObstacle = {"AsphodelTerrainRock01", "AsphodelTerrainRock02", "AsphodelTerrainRock03"},
			SpawnAmount = 2,
			SpawnOffsetXMin = 50,
			SpawnOffsetXMax = 200,
			SpawnOffsetYMin = 50,
			SpawnOffsetYMax = 150,
			SpawnOffsetZ = 2000,
			FallForce = 3000,
			SpawnScaleMin = 0.10,
			SpawnScaleMax = 0.15,
			SwapData = "AsphodelDestructibleStalagmiteC",
			GlobalVoiceLines = "BreakingStuffVoiceLines",
			CausesOcclusion = false,
			DropMoney =
			{
				Chance = 1.0,
				MinParcels = 5,
				MaxParcels = 8,
				ValueMultiplier = 0.10,
				Radius = 170,
			},
		},
	},

	AsphodelDestructibleStalagmiteC =
	{
		Material = "Stone",

		SpawnPropertyChanges =
		{
			{
				ThingProperty = "StopsProjectiles",
				ChangeValue = false,
			},
		},
	},

	AsphodelBoulder01 =
	{
		OnTouchdown =
		{
			Weapon = "RubbleFallLarge",
		},

		AmmoDropOnDeath =
		{
			Chance = 1.0,
			MinAmmo = 1,
			MaxAmmo = 1,
		},
	},

	AsphodelTerrainRock01 =
	{
		OnHitShake = { Distance = 3, Speed = 300, Duration = 0.15 },
		OnTouchdown =
		{
			Weapon = "RubbleFall",
		},

		AmmoDropOnDeath =
		{
			Chance = 1.0,
			MinAmmo = 1,
			MaxAmmo = 1,
		},
	},

	AsphodelTerrainRock02 =
	{
		InheritFrom = {"AsphodelTerrainRock01"},
	},

	AsphodelTerrainRock03 =
	{
		InheritFrom = {"AsphodelTerrainRock01"},
	},

	AsphodelSkull =
	{
		OnHitShake = { Distance = 3, Speed = 300, Duration = 0.15 },
		OnTouchdown =
		{
			Weapon = "RubbleFallLarge",
		},

		AmmoDropOnDeath =
		{
			Chance = 1.0,
			MinAmmo = 1,
			MaxAmmo = 1,
		},
	},

	ChallengeSwitch =
	{
		UseText = "UseChallengeSwitch_Locked",
		ChallengeAvailableUseText = "UseChallengeSwitch_Unlocked",
		ChallengeResolvedUseText = "UseChallengeSwitch_RewardAvailable",
		ChallengeSwitchUseFunctionName = "UseChallengeSwitch",
		CannotUseText = "ChallengeSwitchBlockedByEncounter",
		BlockDuringChallenge = true,

		UsePromptOffsetX = 40,
	},

	WellShop =
	{
		UseText = "UseWell_Locked",
		AvailableUseText = "UseWell_Unlocked",
		ChallengeSwitchUseFunctionName = "UseWellShop",
		CannotUseText = "WellShopBlockedByEncounter",
		BlockDuringChallenge = true,

		UsePromptOffsetX = 40,
	},

	SecretDoor =
	{
		HideRewardPreview = true,

		UsePromptOffsetY = -5,
		UsePromptOffsetX = 60,

		--OverheadText = "RoomReward_Random",
		OverheadTextFontSize = 14,
		OverheadTextOffset = -150,
		OverheadTextColor = Color.DarkOrange,

		UseText = "UseSecretDoor_Locked_PreReward",
		LockedUseText = "UseSecretDoor_Locked_PostReward",
		UnlockedUseText = "UseSecretDoor_Unlocked",

		-- UseSound = "/Leftovers/SFX/NomadSprint",
		LockedUseSound = "/Leftovers/SFX/OutOfAmmo2",
		UnlockedUseSound = "/Leftovers/SFX/NomadSprint",

		ExitFunctionName = "ExitSecretRoomPresentation",

		ExitDoorOpenAnimation = "SecretDoor_Revealed",
		ExitDoorCloseAnimation = "SecretDoor_Revealed",
		UnlockedAnimation = "SecretDoor_Revealed"
	},

	SecretExitDoor =
	{
		IsDefaultDoor = true,
		HideRewardPreview = true,

		UsePromptOffsetY = -5,
		UsePromptOffsetX = 60,

		UseText = "UseSecretDoor_Locked_PreReward",
		LockedUseText = "UseSecretDoor_Locked_PostReward",
		UnlockedUseText = "UseExitSecretRoom",

		UseSound = "/Leftovers/SFX/NomadSprint",
		LockedUseSound = "/Leftovers/SFX/OutOfAmmo2",
		UnlockedUseSound = "/Leftovers/SFX/NomadSprint",

		ExitDoorOpenAnimation = "SecretDoor_Revealed",
		ExitDoorCloseAnimation = "SecretDoor_Revealed",
		UnlockedAnimation = "SecretDoor_Revealed"
	},

	HealthGate =
	{
		RequireFullHealth = true,

		--OverheadText = "RoomReward_MetaModifier",
		OverheadTextFontSize = 14,
		OverheadTextOffset = -170,
		OverheadTextColor = Color.DarkRed,

		UseSound = "/Leftovers/SFX/NomadSprint",
		UnlockedUseSound = "/Leftovers/SFX/PlayerRespawn",
		ExitDoorOpenAnimation = "HealthGate_Revealed",
		ExitDoorCloseAnimation = "HealthGate_Revealed",
	},

	BoatGate =
	{
		UseText = "UseEnterBoat",
		UseSound = "/Leftovers/SFX/NomadSprint",
		ExitDoorOpenAnimation = "HealthGate_Revealed",
		ExitDoorCloseAnimation = "HealthGate_Revealed",
	},

	BoatPoint =
	{
		RequiredAccumulatedMetaPoints = 320,
	},

	GlowPulseBSlow =
	{
		MovementReaction =
		{
			DisappearDuration = 2.0,
		},
	},
	CandleWisp =
	{
		MovementReaction =
		{
			DisappearDuration = 2.0,
		},
	},
	CandleFlame =
	{
		MovementReaction =
		{
			DisappearDuration = 2.0,
			ReactionSound = "/Leftovers/World Sounds/Caravan Interior/CandleBlow",
		},
		ReappearSound =	"/Leftovers/World Sounds/Caravan Interior/CandleBlow",
	},
	LightEllipse02Anim =
	{
		MovementReaction =
		{
			DisappearDuration = 2.0,
		},
	},
	TartarusFlame =
	{
		MovementReaction =
		{
			DisappearDuration = 2.0,
			ReactionSound = "/Leftovers/World Sounds/Caravan Interior/CandleBlow",
		},
		ReappearSound =	"/Leftovers/World Sounds/Caravan Interior/CandleBlow",
	},
	TorchFlame =
	{
		MovementReaction =
		{
			DisappearDuration = 2.0,
			ReactionSound = "/Leftovers/World Sounds/Caravan Interior/CandleBlow",
		},
		ReappearSound =	"/Leftovers/World Sounds/Caravan Interior/CandleBlow",
	},
	AtmosphereGlow01 =
	{
		MovementReaction =
		{
			DisappearDuration = 2.0,
		},
	},
	LightAngularCircle01 =
	{
		MovementReaction =
		{
			DisappearDuration = 2.0,
		},
	},
	LightEllipse02 =
	{
		MovementReaction =
		{
			DisappearDuration = 2.0,
		},
	},
	TartarusFireGlow =
	{
		MovementReaction =
		{
			DisappearDuration = 2.0,
		},
	},
	SmokeRising =
	{
		MovementReaction =
		{
			DisappearDuration = 2.0,
		},
	},
	SmokeRisingHardBright =
	{
		MovementReaction =
		{
			DisappearDuration = 2.0,
		},
	},

	-- Enemy Equipment Obstacles
	EnemyJavelin =
	{
		AddEquipmentOnPickup = "Javelin",
	},

	-- Walls
	_Impassable_Tile64IsoUnitsOnly_Tall =
	{
		HitText = "PitSlamHit",
	},
	_Impassable_Tile64IsoUnitsOnly_Short =
	{
		HitText = "PitSlamHit",
	},
}

MaterialDefaults =
{
	Chains = "MetalObstacle",
	Brick = "BrickObstacle",
	Pedestal = "StoneObstacle",
	Pedastal = "StoneObstacle",
	Fence = "StoneObstacle",
	Door = "StoneObstacle",
	Gable = "StoneObstacle",
	Brick = "StoneObstacle",
	Pillar = "StoneObstacle",
	Rubble = "StoneObstacle",
	Statue = "StoneObstacle",
	Urn = "PorcelainObstacle",
	Wall = "StoneObstacle",
	Tile = "StoneObstacle",
	Impassable = "StoneObstacle",
}