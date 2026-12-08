ConsumableData =
{
	BaseConsumable =
	{
		UsePromptOffsetX = 65,
		UsePromptOffsetY = 0,
		DebugOnly = true,
	},

	Tier1Consumable =
	{
		RarityLevels =
		{
			Common =
			{
				MinMultiplier = 1.00,
				MaxMultiplier = 1.00,
			},
			Rare =
			{
				MinMultiplier = 1.3,
				MaxMultiplier = 1.5,
			},
			Epic =
			{
				MinMultiplier = 2.0,
				MaxMultiplier = 2.5,
			}
		}
	},

	HealDropRange =
	{
		InheritFrom = { "BaseConsumable" },
		Icon = "Shop_Vase",
		HealCostPerPercent = 1,
		HealFraction =
		{
			BaseMin = 0.21,
			BaseMax = 0.39,
		},
		HideWorldText = true,
		UseText = "UseHealDrop",
		PurchaseText = "Shop_UseHealDrop",
		ConsumeSound = "/Leftovers/Menu Sounds/TalismanPaperEquipLEGENDARY",
		OnConsumedGlobalVoiceLines = "UsedHealDropVoiceLines",
		ExtractValues =
		{
			{
				Key = "HealFraction",
				ExtractAs = "TooltipHeal",
				Format = "PercentPlayerHealth",
			},
			{
				Key = "HealFraction",
				ExtractAs = "TooltipHealPercent",
				Format = "Percent",
			}
		}
	},

	MetaDropRange =
	{
		InheritFrom = { "BaseConsumable" },
		Icon = "Shop_Pearl",
		CostPerMetaPoint = 2.5,
		AddMetaPoints =
		{
			BaseMin = 10,
			BaseMax = 30,
			AsInt = true,
		},
		UseText = "UseTakeItem",
	},

	LastStandDrop =
	{
		InheritFrom = { "BaseConsumable" },
		Icon = "Shop_Jug",
		Cost = 90,
		UseFunctionName =  "AddTraitToHero",
		UseFunctionArgs = { TraitName = "MetaUpgradeLastStandTrait" },
	},

	BoatUnlockDrop =
	{
		InheritFrom = { "BaseConsumable" },
		Cost = 40,
		UseFunctionName = "SkipToPreBoss",
		RequiredNextMaps = { "A_Shop01", "B_Shop01" }
	},

	ShopSkipDrop =
	{
		InheritFrom = { "BaseConsumable" },
		Cost = 20,
		UseFunctionName = "SkipToShop",
		RequiredFalseNextMaps = { "A_Shop01", "A_PreBoss01", "B_Shop01", "B_PreBoss01" }
	},

	BiomeSkipDrop =
	{
		InheritFrom = { "BaseConsumable" },
		Cost = 100,
		UseFunctionName = "SkipToBiome",
	},

	HealDropMinor =
	{
		InheritFrom = { "BaseConsumable" },
		Cost = 30,
		HealFraction = 0.10,
		UseText = "UseHealDrop",
		PurchaseText = "Shop_UseHealDrop",
		HideWorldText = true,
		OnConsumedGlobalVoiceLines = "UsedHealDropVoiceLines",
	},

	GiftDrop =
	{
		InheritFrom = { "BaseConsumable" },
		Cost = 300,
		AddGiftPoints = 1,
		UseText = "UseTakeItem",
		UsePromptOffsetY = 30,
		PurchaseText = "Shop_UseGiftDrop",
		SpawnSound = "/SFX/GiftAmbrosiaBottleDrop",
		ConsumeSound = "/SFX/GiftAmbrosiaBottlePickup",
		PlayInteract = true,
		HideWorldText = true,

		OnSpawnVoiceLines =
		{
			-- An Ambrosia bottle...
			{ Cue = "/VO/ZagreusField_0729", ChanceToPlayAgain = 0.25, PreLineWait = 0.65, },
		},
		ConsumedVoiceLines =
		{
			RandomRemaining = true,
			BreakIfPlayed = true,
			PreLineWait = 0.55,
			SuccessiveChanceToPlayAll = 0.33,
			-- Someone back home would practically die for this stuff.
			{ Cue = "/VO/ZagreusField_0730", },
			-- Look at this...
			{ Cue = "/VO/ZagreusField_0284", RequiredPlayed = { "/VO/ZagreusField_0730" } },
			-- Wow...
			{ Cue = "/VO/ZagreusField_0285", RequiredPlayed = { "/VO/ZagreusField_0730" } },
			-- What a find.
			{ Cue = "/VO/ZagreusField_0286", RequiredPlayed = { "/VO/ZagreusField_0730" } },
			-- Oh...
			{ Cue = "/VO/ZagreusField_0287", RequiredPlayed = { "/VO/ZagreusField_0730" } },
			-- A souvenir.
			{ Cue = "/VO/ZagreusField_0288", RequiredPlayed = { "/VO/ZagreusField_0730" } },
			-- Very nice.
			{ Cue = "/VO/ZagreusField_0228", RequiredPlayed = { "/VO/ZagreusField_0730" } },
			-- Nice.
			{ Cue = "/VO/ZagreusField_0229", RequiredPlayed = { "/VO/ZagreusField_0730" } },
			-- Excellent.
			{ Cue = "/VO/ZagreusField_0230", RequiredPlayed = { "/VO/ZagreusField_0730" } },
			-- I'll take it.
			{ Cue = "/VO/ZagreusField_0232", RequiredPlayed = { "/VO/ZagreusField_0730" } },
			-- All mine.
			{ Cue = "/VO/ZagreusField_0233", RequiredPlayed = { "/VO/ZagreusField_0730" } },
			-- I'll just help myself.
			{ Cue = "/VO/ZagreusField_0235", RequiredPlayed = { "/VO/ZagreusField_0730" } },
			-- Cheers.
			{ Cue = "/VO/ZagreusField_0236", RequiredPlayed = { "/VO/ZagreusField_0730" } },
			-- Ambrosia.
			{ Cue = "/VO/ZagreusField_1035", RequiredPlayed = { "/VO/ZagreusField_0730" } },
			-- Someone's going to enjoy this.
			{ Cue = "/VO/ZagreusField_1036", RequiredPlayed = { "/VO/ZagreusField_0730" } },
			-- Someone'll like this.
			{ Cue = "/VO/ZagreusField_1037", RequiredPlayed = { "/VO/ZagreusField_0730" } },
			-- Good stuff.
			{ Cue = "/VO/ZagreusField_1038", RequiredPlayed = { "/VO/ZagreusField_0730" } },
			-- The good stuff.
			{ Cue = "/VO/ZagreusField_1039", RequiredPlayed = { "/VO/ZagreusField_0730" } },
			-- Fit for a god.
			{ Cue = "/VO/ZagreusField_1040", RequiredPlayed = { "/VO/ZagreusField_0730" } },
		},
	},

	LockKeyDrop =
	{
		InheritFrom = { "BaseConsumable" },
		Cost = 150,
		AddLockKeys = 1,
		UseText = "UseTakeItem",
		SpawnSound = "/SFX/KeyDrop",
		ConsumeSound = "/Leftovers/Menu Sounds/TalismanRockUpLEGENDARY",
		PlayInteract = true,
		HideWorldText = true,
		OnSpawnVoiceLines =
		{
			PlayOnce = true,
			PreLineWait = 0.85,

			-- It's a Skeleton Key...
			{ Cue = "/VO/ZagreusField_0731", PlayOnce = true },
			-- It's a key...
			-- { Cue = "/VO/ZagreusField_0384", PlayOnce = true },
		},
		ConsumedVoiceLines =
		{
			{
				BreakIfPlayed = true,
				PreLineWait = 0.55,
				PlayOnce = true,
				RequiredCompletedRuns = 0,

				-- Wonder where I can use this.
				{ Cue = "/VO/ZagreusField_0909" },
			},
			{
				RandomRemaining = true,
				BreakIfPlayed = true,
				PreLineWait = 0.55,
				RequiredLockKeysGainedMax = 8,
				RequiredMinCompletedRuns = 1,

				-- This can unlock a weapon back at home.
				{ Cue = "/VO/ZagreusField_0381", RequiredPlayed = "/VO/ZagreusField_0656", RequiredMinNumLockedWeapons = 1 },
				-- I can use this to unlock a weapon.
				{ Cue = "/VO/ZagreusField_0382", RequiredPlayed = "/VO/ZagreusField_0656", RequiredMinNumLockedWeapons = 1 },
				-- This can unlock something back home.
				{ Cue = "/VO/ZagreusField_0656", },
				-- A key to a weapon...
				{ Cue = "/VO/ZagreusField_0383", RequiredPlayed = "/VO/ZagreusField_0656", RequiredMinNumLockedWeapons = 1 },
				-- A key for back home.
				{ Cue = "/VO/ZagreusField_0657", RequiredPlayed = "/VO/ZagreusField_0656" },
				-- I can use that back home.
				{ Cue = "/VO/ZagreusField_0436", RequiredPlayed = "/VO/ZagreusField_0656" },
			},
			{
				RandomRemaining = true,
				BreakIfPlayed = true,
				PreLineWait = 0.55,
				SuccessiveChanceToPlayAll = 0.25,
				ChanceToPlay = 0.5,
				CooldownTime = 6,

				-- Should be useful.
				{ Cue = "/VO/ZagreusField_0380", },
				-- Should come in handy.
				{ Cue = "/VO/ZagreusField_0118b" },
				-- I'll just keep this on me.
				{ Cue = "/VO/ZagreusField_0658", },
				-- One for the stash.
				{ Cue = "/VO/ZagreusField_0915", },
				-- That's one more.
				{ Cue = "/VO/ZagreusField_0916", },
				-- How many have I got now?
				{ Cue = "/VO/ZagreusField_0917", },
				-- Another key.
				{ Cue = "/VO/ZagreusField_0918", },
			}
		},
	},

	AmmoPack =
	{
		InheritFrom = { "BaseConsumable" },
		Cost = 0,
		AddAmmo = 1,
		HideWorldText = true,
		AcquireText = "GainedAmmo_Blank",
		CannotUseText = "AmmoPackCannotUse",
		CannotUseSound = "/Leftovers/SFX/OutOfAmmo",
		ConsumeSound = "/SFX/BloodstoneAmmoPickup",
		MagnetismEscalateDelay = 60.0,
		MagnetismEscalateAmount = 99000,
	},

	AmmoPackSpecial =
	{
		InheritFrom = { "BaseConsumable" },
		Cost = 0,
		AddAmmo = 3,
		AcquireText = "GainedAmmoSpecial",
		ConsumeSound = "/Leftovers/World Sounds/Disappearance",
		GiveObjectiveSet = "ModifierTutorial",
	},

	MoneyDrop =
	{
		InheritFrom = { "BaseConsumable", "Tier1Consumable" },
		Icon = "Boon_Athena_09",
		Cost = 0,
		DropMoney = {
			BaseMin = 100,
			BaseMax = 100,
			DepthMult = 0.05,
			AsInt = true,
		},
		ConsumeSound = "/Leftovers/Menu Sounds/MakingMoneyChaChing",
		UpgradeChoiceText = "UpgradeChoiceMenu_PermanentItem",
		HideWorldText = true,
	},

	FallbackMoneyDrop =
	{
		InheritFrom = { "MoneyDrop" },
		Cost = 0,
		DropMoney = {
			BaseMin = 100,
			BaseMax = 100,
			DepthMult = 0.05,
			AsInt = true,
		},
		HideWorldText = true,
	},

	MetaPointDrop =
	{
		InheritFrom = { "BaseConsumable", "Tier1Consumable" },
		Cost = 0,
		AddMetaPoints =
		{
			BaseMin = 5,
			BaseMax = 5,
			DepthMult = 0.1,
			AsInt = true,
		},
		HideWorldText = true,
		ConsumeSound = "/SFX/Player Sounds/DarknessCollectionPickup",
		UpgradeChoiceText = "UpgradeChoiceMenu_PermanentItem",
	},

	BoonHealDrop =
	{
		InheritFrom = { "BaseConsumable", "Tier1Consumable" },
		Cost = 0,
		HealFraction = 	{
			BaseMin = 0.2,
			BaseMax = 0.5,
		},
		UseText = "UsePurchaseHealing",
		UpgradeChoiceText = "UpgradeChoiceMenu_PermanentItem",
		ExtractValues =
		{
			{
				Key = "HealFraction",
				ExtractAs = "TooltipHeal",
				Format = "PercentPlayerHealth",
			},
			{
				Key = "HealFraction",
				ExtractAs = "TooltipHealPercent",
				Format = "Percent",
			}
		}
	},

	VariableHealDrop =
	{
		InheritFrom = { "BaseConsumable", "Tier1Consumable" },
		Cost = 0,
		Icon = "Boon_Dionysus_09",
		UseFunctionName = "SacrificeHealthAndHeal",
		UseFunctionArgs =
		{
			SacrificeHealthMin = 5,
			SacrificeHealthMax = 20,
			HealMultiplier =
			{
				BaseValue = 2,
				SourceIsMultiplier = true,
			},
			ExtractValues =
			{
				{
					Key = "HealMultiplier",
					ExtractAs = "TooltipHeal",
					Format = "Percent",
				}
			}
		},
		UseText = "UsePurchaseHealing",
		UpgradeChoiceText = "UpgradeChoiceMenu_PermanentItem",
	},

	RoomRewardHealDrop =
	{
		InheritFrom = { "BaseConsumable", },
		UsePromptOffsetY = 30,
		Cost =
		{
			BaseValue = 50,
			DepthMult = 0,
			AsInt = true,
		},
		HealFraction = 0.5,
		UseText = "UseHealDrop",
		PurchaseText = "Shop_UseHealDrop",
		ExtractValues =
		{
			{
				Key = "HealFraction",
				ExtractAs = "TooltipHeal",
				Format = "PercentPlayerHealth",
			},
		},
		BlockExitText = "ExitBlockedByHeal",
		PlayInteract = true,
		HideWorldText = true,
		SpawnSound = "/Leftovers/Menu Sounds/TalismanPowderUpLEGENDARY",

		OnSpawnVoiceLines =
		{
			-- Hey, it's food!
			{ Cue = "/VO/ZagreusField_0734", PlayOnce = true, PreLineWait = 0.65, },
		},
		ConsumedVoiceLines =
		{
			-- Five-second rule. That was five seconds right?
			{ Cue = "/VO/ZagreusField_0735", PlayOnce = true, PreLineWait = 0.55 },
		},

		OnConsumedGlobalVoiceLines = "UsedHealDropVoiceLines",
	},

	RoomRewardMaxHealthDrop =
	{
		InheritFrom = { "BaseConsumable", },
		Cost =
		{
			BaseValue = 150,
			DepthMult = 0,
			AsInt = true,
		},
		UseFunctionNames =  { "AddTraitToHero", "SpecialRewardText" },
		UseFunctionArgs = {{ TraitName = "RoomRewardMaxHealthTrait" }, { SpecialText = "MaxHealthIncrease" } },
		UseText = "UseMaxHealthDrop",
		UsePromptOffsetY = 30,
		PurchaseText = "Shop_UseMaxHealthDrop",
		BlockExitText = "ExitBlockedByHeal",
		SpawnSound = "/SFX/HealthIncreaseDrop",
		ConsumeSound = "/SFX/HealthIncreasePickup",
		PlayInteract = true,
		HideWorldText = true,

		OnSpawnVoiceLines =
		{
			-- A Centaur Heart...
			{ Cue = "/VO/ZagreusField_0939", PlayOnce = true, PreLineWait = 0.65, },
		},

		ConsumedVoiceLines =
		{
			RandomRemaining = true,
			BreakIfPlayed = true,
			PreLineWait = 0.55,
			SuccessiveChanceToPlayAll = 0.5,
			CooldownTime = 6,

			-- That ought to keep me going for a bit.
			{ Cue = "/VO/ZagreusField_0737", },
			-- Strength of the Centaurs.
			{ Cue = "/VO/ZagreusField_0940", RequiredPlayed = { "/VO/ZagreusField_0737" } },
			-- That's good.
			{ Cue = "/VO/ZagreusField_0386", RequiredPlayed = { "/VO/ZagreusField_0737" }, CooldownName = "SaidGoodRecently", CooldownTime = 40, },
			-- Yes.
			{ Cue = "/VO/ZagreusField_0387", RequiredPlayed = { "/VO/ZagreusField_0737" } },
			-- Better.
			{ Cue = "/VO/ZagreusField_0388", RequiredPlayed = { "/VO/ZagreusField_0737" } },
			-- Good for the health.
			{ Cue = "/VO/ZagreusField_0389", RequiredPlayed = { "/VO/ZagreusField_0737" } },
			-- That's a relief.
			{ Cue = "/VO/ZagreusField_0299", RequiredPlayed = { "/VO/ZagreusField_0737" } },
			-- Much better.
			{ Cue = "/VO/ZagreusField_0300", RequiredPlayed = { "/VO/ZagreusField_0737" } },
			-- That's better.
			{ Cue = "/VO/ZagreusField_0133", RequiredPlayed = { "/VO/ZagreusField_0737" } },
		},
	},

	RoomRewardMoneyDrop =
	{
		InheritFrom = { "BaseConsumable", "Tier1Consumable" },
		Cost =
		{
			BaseValue = 100,
			DepthMult = 0,
			AsInt = true,
		},
		SpawnSound = "/SFX/GoldCoinRewardDrop",
		ConsumeSound = "/SFX/GoldCoinRewardUse",
		UseText = "UseMoneyDrop",
		BlockExitText = "ExitBlockedByMoney",
		PlayInteract = true,
		HideWorldText = true,

		OnSpawnVoiceLines =
		{
			-- Coin from the dead...
			{ Cue = "/VO/ZagreusField_0738", PlayOnce = true, PreLineWait = 0.65, },
		},

		OnUsedGlobalVoiceLines = "UsedMoneyDropVoiceLines",
	},

	RoomRewardMoneyDropHard =
	{
		InheritFrom = { "BaseConsumable", "Tier1Consumable" },
		Cost =
		{
			BaseValue = 100,
			DepthMult = 0,
			AsInt = true,
		},
		RoomRewardMultiplier = 1.5,
		SpawnSound = "/SFX/GoldCoinRewardDrop",
		ConsumeSound = "/SFX/GoldCoinRewardUse",
		UseText = "UseMoneyDrop",
		BlockExitText = "ExitBlockedByMoney",
		PlayInteract = true,
		HideWorldText = true,

		OnSpawnVoiceLines =
		{
			-- Coin from the dead...
			{ Cue = "/VO/ZagreusField_0738", PlayOnce = true, PreLineWait = 0.65, },
		},

		OnUsedGlobalVoiceLines = "UsedMoneyDropVoiceLines",
	},

	RoomRewardMetaPointDrop =
	{
		InheritFrom = { "BaseConsumable", },
		Cost =
		{
			BaseValue = 50,
			DepthMult = 0,
			AsInt = true,
		},
		AddMetaPoints = 10,
		ApplyMetaPointMultiplier = false,
		DropMetaPointBonusSeparately = true,
		SpawnSound = "/SFX/Player Sounds/DarknessRewardDrop",
		ConsumeSound = "/SFX/Player Sounds/DarknessCollectionPickup",
		UseText = "UseMetaPointDrop",
		PurchaseText = "Shop_UseMetaPointDrop",
		BlockExitText = "ExitBlockedByMetaPoint",
		PlayInteract = true,
		HideWorldText = true,

		OnSpawnVoiceLines =
		{
			-- The Underworld's power.
			{ Cue = "/VO/ZagreusField_0733", ChanceToPlayAgain = 0.1, PreLineWait = 0.65, CooldownName = "SaidUnderworldRecently", CooldownTime = 40, },
		},

		ConsumedVoiceLines =
		{
			RandomRemaining = true,
			BreakIfPlayed = true,
			PreLineWait = 0.55,
			SuccessiveChanceToPlayAll = 0.5,
			CooldownTime = 6,

			-- Good.
			{ Cue = "/VO/ZagreusField_0135", CooldownName = "SaidGoodRecently", CooldownTime = 40, },
			-- Nice.
			{ Cue = "/VO/ZagreusField_0229", },
			-- Mmm-hm.
			{ Cue = "/VO/ZagreusField_0275", },
			-- I'll take that.
			{ Cue = "/VO/ZagreusField_0276", },
			-- Sure.
			{ Cue = "/VO/ZagreusField_0277", },
			-- Right.
			{ Cue = "/VO/ZagreusField_0278", },
			-- Mine.
			{ Cue = "/VO/ZagreusField_0273", },
			-- All mine.
			{ Cue = "/VO/ZagreusField_0233", },
			-- Something for the Mirror.
			{ Cue = "/VO/ZagreusField_0433" },
			-- The Underworld's power.
			{ Cue = "/VO/ZagreusField_0733", CooldownName = "SaidUnderworldRecently", CooldownTime = 40, },
			-- Darkness.
			{ Cue = "/VO/ZagreusField_1041" },
			-- Hmm.
			{ Cue = "/VO/ZagreusField_1042" },
			-- For the Mirror.
			{ Cue = "/VO/ZagreusField_1043" },
			-- Felt something.
			{ Cue = "/VO/ZagreusField_1044" },
			-- Ah.
			{ Cue = "/VO/ZagreusField_1045" },
			-- For safe keeping.
			{ Cue = "/VO/ZagreusField_1046" },
			-- By my birthright.
			{ Cue = "/VO/ZagreusField_1047" },
			-- On my authority.
			{ Cue = "/VO/ZagreusField_1048" },
		},
	},

	RoomRewardMetaPointDropHard =
	{
		InheritFrom = { "RoomRewardMetaPointDrop", "BaseConsumable", },
		Cost =
		{
			BaseValue = 50,
			DepthMult = 0,
			AsInt = true,
		},
		RoomRewardMultiplier = 2.0,
	},

	RandomLoot =
	{
		InheritFrom = { "BaseConsumable", },
		Cost =
		{
			BaseValue = 200,
			DepthMult = 0,
			AsInt = true,
		},
		UseText = "UsePurchaseLoot",
		UseFunctionName = "GiveLoot",
	},

	StackUpgradeDrop =
	{
		InheritFrom = { "BaseConsumable", },
		Cost =
		{
			BaseValue = 100,
			DepthMult = 0,
			AsInt = true,
		},
		RequireUpgradableTraits = true,
		UseText = "UseStackUpgrade",
		UseFunctionName = "CreateStackLoot",
	},

	WeaponUpgradeDrop =
	{
		InheritFrom = { "BaseConsumable", },
		Cost =
		{
			BaseValue = 100,
			DepthMult = 0,
			AsInt = true,
		},
		UseText = "UseWeaponUpgrade",
		UseFunctionName = "CreateWeaponLoot",
		RequiredNoWeaponUpgrade = true,
	},

	RandomMinorLootDrop =
	{
		InheritFrom = { "BaseConsumable", "Tier1Consumable" },
		Icon = "Boon_Poseidon_06",
		Cost = 0,
		UseText = "UseHealDrop",
		PurchaseText = "Shop_UseHealDrop",
		UseFunctionName = "StartRandomConsumableThread",
		UseFunctionArgs =
		{
			Delay = 0.5,
			LootOptions =
			{
				{
					Name = "Money",
					MinAmount = 30,
					MaxAmount = 60,
				},
				{
					Name = "HealDropMinor",
					MinAmount = 1,
					MaxAmount = 2,
				},
				{
					Name = "MinorMetaPointDrop",
					MinAmount = 1,
					MaxAmount = 3,
				},
				{
					Name = "GiftDrop",
					Chance = 0.1,
				}
			}
		},
	},

	MinorMetaPointDrop =
	{
		InheritFrom = { "BaseConsumable", },
		Cost = 0,
		AddMetaPoints = 1,
		ConsumeSound = "/SFX/Player Sounds/DarknessCollectionPickupSMALL",
		ApplyMetaPointMultiplier = false,
		HideWorldText = true,
	},

	EnemyHealthBuffer =
	{
		InheritFrom = { "BaseConsumable", },
		Cost = 0,
		HideWorldText = true,
		AddHealthBuffer = 50,
		PlayerMultiplier = 0.1,
		RequireNoHealthBuffer = false,
	},
}