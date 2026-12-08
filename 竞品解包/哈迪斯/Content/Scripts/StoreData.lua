StoreData =
{
	RoomShop =
	{
		MaxOffers = 3,
		HealingOffers =
		{
			Min = 1,
			Max = 1,
			Options =
			{
				{
					Name = "HealDropRange",
					Type = "Consumable"
				},
				{
					Name = "HealDropRange",
					Type = "Consumable"
				},
				{
					Name = "TemporaryDoorHealTrait",
					Type = "Trait"
				},
				{
					Name = "TemporaryWeaponLifeOnKillTrait",
					Type = "Trait"
				}
			}
		},
		CosmeticOffers =
		{
			Min = 0,
			Max = 1,
			Options =
			{
				"HouseDagger01",
				"HousePoster01",
				"HousePoster02",
				"HouseWaterBowl01",
			}
		},
		Traits =
		{
			"TemporaryImprovedWeaponTrait",
			"TemporaryMoreAmmoTrait",
			"TemporaryImprovedRangedTrait",
			"TemporaryMoveSpeedTrait",
			"TemporaryForcedSecretDoorTrait",
			"TemporaryForcedChallengeSwitchTrait",
			"TemporaryBoonRarityTrait",
		},
		Consumables =
		{
			"LastStandDrop",
			"MetaDropRange",
		},
	},
	WorldShop =
	{
		MaxOffers = 3,
		GodTraitOffers =
		{
			Min = 0,
			Max = 1,
		},
		Consumables =
		{
			"StackUpgradeDrop",
			"GiftDrop",
			"RoomRewardHealDrop",
			"RoomRewardMaxHealthDrop",
			"RoomRewardMetaPointDrop",
			"WeaponUpgradeDrop",
		}
	},
	-- Default shop behavior below
	MaxOffers = 6,
	HealingOffers =
	{
		Amount = 1,
		Options =
		{
			{
				Name = "HealDropRange",
				Type = "Consumable"
			},
			{
				Name = "HealDropRange",
				Type = "Consumable"
			},
			{
				Name = "TemporaryDoorHealTrait",
				Type = "Trait"
			}
		}
	},
	GodTraitOffers =
	{
		Min = 1,
		Max = 2,
	},

	Traits =
	{
		"ImprovedWeaponTrait",
		"TemporaryMoreAmmoTrait",
		"TemporaryImprovedRangedTrait",
		"ReturnAmmoTrait",
	},
	Consumables =
	{
		"MetaDropRange",
	},
	CosmeticOffers =
	{
		Amount = 1,
		Options =
		{
			"HouseDagger01",
			"HousePoster01",
			"HousePoster02"
		}
	},
}