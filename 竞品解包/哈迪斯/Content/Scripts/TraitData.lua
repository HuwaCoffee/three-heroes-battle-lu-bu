local DepthDamageMultiplier = 0.0
local DuplicateMultiplier = -0.5
TraitData =
{
	ShopTier1Trait =
	{
		Cost = 30,
		RarityLevels =
		{
			Common =
			{
				MinMultiplier = 1.0,
				MaxMultiplier = 1.0,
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

	ShopTier2Trait =
	{
		Cost = 60,
		RarityLevels =
		{
			Common =
			{
				MinMultiplier = 1.0,
				MaxMultiplier = 1.0,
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
			},
		}
	},

	ShopTier3Trait =
	{
		Cost = 120,
		RarityLevels =
		{
			Legendary =
			{
				MinMultiplier = 1,
				MaxMultiplier = 1,
			},
		}
	},

	WeaponTrait =
	{
		Frame = "Hammer"
	},

	ShopTrait =
	{
		Frame = "Shop"
	},

	GiftTrait =
	{
		Frame = "Gift"
	},

	-- Zeus
	RetaliateWeaponTrait =
	{
		InheritFrom = { "ShopTier1Trait" },
		AddOnHitWeapons = { "LightningStrikeRetaliate" },
		Icon = "Boon_Zeus_01",
		PropertyChanges =
		{
			{
				WeaponName = "LightningStrikeRetaliate",
				ProjectileProperty = "DamageLow",
				BaseMin = 60,
				BaseMax = 80,
				DepthMult = DepthDamageMultiplier,
				IdenticalMultiplier =
				{
					Value = DuplicateMultiplier,
				},
				ExtractValue =
				{
					ExtractAs = "TooltipDamage",
				}
			},
			{
				WeaponName = "LightningStrikeRetaliate",
				ProjectileProperty = "DamageHigh",
				DeriveValueFrom = "DamageLow",
			},
		},
	},

	LimitGainTrait =
	{
		Icon = "Boon_Zeus_02",
		InheritFrom = { "ShopTier1Trait" },
		LimitGainMultiplier =
		{
			BaseMin = 1.10,
			BaseMax = 1.50,
			SourceIsMultiplier = true,
			IdenticalMultiplier =
			{
				Value = DuplicateMultiplier,
			},
		},
		ExtractValues =
		{
			{
				Key = "LimitGainMultiplier",
				ExtractAs = "TooltipMultiplier",
				Format = "PercentDelta",
			}
		}
	},

	ZeusBonusBounceTrait = {
		Icon = "Boon_Zeus_03",
		InheritFrom = { "ShopTier2Trait" },
		God = "Zeus",
		PreEquipWeapons = { "ChainLightning" },
		PropertyChanges =
		{
			{
				WeaponName = "ChainLightning",
				ProjectileProperty = "NumJumps",
				BaseMin = 2,
				BaseMax = 4,
				ChangeType = "Add",
				ExtractValue =
				{
					ExtractAs = "BonusJumps",
				}
			},
			{
				TraitName = "ZeusRangedTrait",
				WeaponNames = HeroNonPhysicalWeapons,
				ProjectileProperty = "NumJumps",
				BaseMin = 2,
				BaseMax = 4,
				ChangeType = "Add",
			},
		},
	},

	ZeusWeaponTrait =
	{
		Icon = "Boon_Zeus_04",
		InheritFrom = { "ShopTier1Trait" },
		God = "Zeus",
		Slot = "Melee",
		AddOnDamageWeapons = { "ChainLightning" },
		OnDamageWeaponProperties = { FirstHitOnly = true, FireFromVictimLocation = true},
		LegalOnDamageWeapons = HeroPhysicalWeapons,
		PropertyChanges =
		{
			{
				WeaponName = "ChainLightning",
				ProjectileProperty = "DamageLow",
				BaseMin = 10,
				BaseMax = 15,
				DepthMult = DepthDamageMultiplier,
				IdenticalMultiplier =
				{
					Value = DuplicateMultiplier,
				},
				ExtractValue =
				{
					ExtractAs = "TooltipDamage",
				}
			},
			{
				WeaponName = "ChainLightning",
				ProjectileProperty = "DamageHigh",
				DeriveValueFrom = "DamageLow"
			},

			{
				WeaponName = "SwordWeapon",
				WeaponProperty = "FireFx",
				ChangeValue = "SwordSwipeAFlipped-Zeus",
				ChangeType = "Absolute",
				ExcludeLinked = true,
			},

			{
				WeaponName = "SwordWeapon2",
				WeaponProperty = "FireFx",
				ChangeValue = "SwordSwipeB-Zeus",
				ChangeType = "Absolute",
				ExcludeLinked = true,
			},
			{
				WeaponName = "SwordWeapon3",
				WeaponProperty = "FireFx",
				ChangeValue = "SwordSwipeC-Zeus",
				ChangeType = "Absolute",
				ExcludeLinked = true,
			},

			{
				WeaponName = "SwordWeapon3",
				WeaponProperty = "ChargeFx",
				ChangeValue = "ChargeAttack-Zeus",
				ChangeType = "Absolute",
				ExcludeLinked = true,
			},

			{
				WeaponName = "SwordWeapon",
				ProjectileProperty = "StartFx",
				ChangeValue = "SwordSwipeA-Emitter-Zeus",
				ChangeType = "Absolute",
				ExcludeLinked = true,
			},

			{
				WeaponName = "SwordWeapon2",
				ProjectileProperty = "StartFx",
				ChangeValue = "SwordSwipeA-Emitter-Zeus",
				ChangeType = "Absolute",
				ExcludeLinked = true,
			},
			{
				WeaponName = "SwordWeaponDash",
				WeaponProperty = "FireFx",
				ChangeValue = "SwordSwipeC-Zeus",
				ChangeType = "Absolute",
				ExcludeLinked = true,
			},

			{
				WeaponName = "SwordWeaponDash",
				WeaponProperty = "ChargeFx",
				ChangeValue = "ChargeAttack-Zeus",
				ChangeType = "Absolute",
				ExcludeLinked = true,
			},
			{
				WeaponName = "SpearWeapon",
				ProjectileProperty = "Graphic",
				ChangeValue = "SpearThrustProjectile-Zeus",
				ChangeType = "Absolute",
				ExcludeLinked = true,
			},
			{
				WeaponName = "SpearWeapon2",
				ProjectileProperty = "Graphic",
				ChangeValue = "SpearThrustProjectile-Zeus",
				ChangeType = "Absolute",
				ExcludeLinked = true,
			},
			{
				WeaponName = "SpearWeapon3",
				ProjectileProperty = "Graphic",
				ChangeValue = "SpearThrustProjectile-Zeus",
				ChangeType = "Absolute",
				ExcludeLinked = true,
			},
			{
				WeaponName = "SpearWeaponDash",
				ProjectileProperty = "Graphic",
				ChangeValue = "SpearThrustProjectile-Zeus",
				ChangeType = "Absolute",
				ExcludeLinked = true,
			},

			{
				WeaponName = "SpearWeaponSpin",
				ProjectileProperty = "DetonateGraphic",
				ChangeValue = "SpearSwipe360-Zeus",
				ChangeType = "Absolute",
				ExcludeLinked = true,
			},

			{
				WeaponName = "SpearWeaponSpin2",
				ProjectileProperty = "DetonateGraphic",
				ChangeValue = "SpearSwipe360-Zeus",
				ChangeType = "Absolute",
				ExcludeLinked = true,
			},

			{
				WeaponName = "SpearWeaponSpin3",
				ProjectileProperty = "DetonateGraphic",
				ChangeValue = "SpearSwipe360-Zeus",
				ChangeType = "Absolute",
				ExcludeLinked = true,
			},

			{
				WeaponName = "BowWeapon",
				ProjectileProperty = "Graphic",
				ChangeValue = "BowWeaponArrow-Zeus",
				ChangeType = "Absolute",
				ExcludeLinked = true,
			},


			{
				WeaponName = "BowWeapon",
				WeaponProperty = "ChargeStartFx",
				ChangeValue = "BowCharge-Zeus",
				ChangeType = "Absolute",
				ExcludeLinked = true,
			},

			{
				WeaponName = "BowWeaponDash",
				ProjectileProperty = "Graphic",
				ChangeValue = "BowWeaponArrow-Zeus",
				ChangeType = "Absolute",
				ExcludeLinked = true,
			},
			{
				WeaponName = "BowWeaponDash",
				WeaponProperty = "ChargeStartFx",
				ChangeValue = "BowChargeFast-Zeus",
				ChangeType = "Absolute",
				ExcludeLinked = true,
			},

			{
				WeaponName = "ShieldWeapon",
				ProjectileProperty = "DetonateGraphic",
				ChangeValue = "ShieldSwipe-Zeus",
				ChangeType = "Absolute",
				ExcludeLinked = true,
			},
			{
				WeaponName = "ShieldWeaponDash",
				ProjectileProperty = "DetonateGraphic",
				ChangeValue = "ShieldSwipe-Zeus",
				ChangeType = "Absolute",
				ExcludeLinked = true,
			},

			{
				WeaponName = "ShieldWeaponRush",
				WeaponProperty = "ChargeStartFx",
				ChangeValue = "ShieldCharge-Zeus",
				ChangeType = "Absolute",
				ExcludeLinked = true,
			},

			{
				WeaponName = "ShieldWeaponRush",
				ProjectileProperty = "Graphic",
				ChangeValue = "ShieldRush3D-Zeus",
				ChangeType = "Absolute",
				ExcludeLinked = true,
			},

			{
				WeaponName = "ShieldWeaponRush",
				ProjectileProperty = "DissipateGraphic",
				ChangeValue = "ShieldRush3D-Out-Zeus",
				ChangeType = "Absolute",
				ExcludeLinked = true,
			},
		},
	},

	ZeusSecondaryTrait =
	{
		Icon = "Boon_Zeus_07",
		InheritFrom = { "ShopTier1Trait" },
		God = "Zeus",
		Slot = "Secondary",
		AddOnDamageWeapons = { "LightningStrikeSecondary" },
		OnDamageWeaponProperties = { FireFromVictimLocation = true},
		PreEquipWeapons = { "LightningStrikeSecondary" },
		LegalOnDamageWeapons = HeroSecondaryWeapons,
		PropertyChanges =
		{
			{
				WeaponName = "LightningStrikeSecondary",
				ProjectileProperty = "DamageLow",
				BaseMin = 10,
				BaseMax = 15,
				DepthMult = DepthDamageMultiplier,
				IdenticalMultiplier =
				{
					Value = DuplicateMultiplier,
				},
				ExtractValue =
				{
					ExtractAs = "TooltipDamage",
				}
			},
			{
				WeaponName = "LightningStrikeSecondary",
				ProjectileProperty = "DamageHigh",
				DeriveValueFrom = "DamageLow"
			},

			{
				WeaponNames = HeroSecondaryWeapons,
				ProjectileProperty = "DetonateGraphic",
				ChangeValue = "RadialNovaSwordParry-Zeus",
				ChangeType = "Absolute",
				ExcludeLinked = true,
			},

			{
				WeaponName = "SpearWeaponThrow",
				ProjectileProperty = "Graphic",
				ChangeValue = "SpearThrowProjectile-Zeus",
				ChangeType = "Absolute",
				ExcludeLinked = true,
			},

			{
				WeaponName = "SpearWeaponThrowReturn",
				ProjectileProperty = "Graphic",
				ChangeValue = "SpearThrowProjectile-Zeus",
				ChangeType = "Absolute",
				ExcludeLinked = true,
			},
			
			{
				WeaponName = "ShieldThrow",
				ProjectileProperty = "Graphic",
				ChangeValue = "ProjectileShield-Zeus",
				ChangeType = "Absolute",
				ExcludeLinked = true,
			},
		},
	},



	ZeusRangedTrait =
	{
		Icon = "Boon_Zeus_05",
		InheritFrom = { "ShopTier1Trait" },
		God = "Zeus",
		Slot = "Ranged",
		PropertyChanges =
		{
			{
				WeaponNames = HeroNonPhysicalWeapons,
				WeaponProperty = "Projectile",
				ChangeValue = "ZeusProjectile",
				ChangeType = "Absolute",
			},
			{
				WeaponNames = HeroNonPhysicalWeapons,
				ProjectileProperty = "DamageLow",
				BaseMin = 60,
				BaseMax = 60,
				DepthMult = DepthDamageMultiplier,
				IdenticalMultiplier =
				{
					Value = DuplicateMultiplier,
				},
				ExtractValue =
				{
					ExtractAs = "TooltipDamage",
				}
			},
			{
				WeaponNames = HeroNonPhysicalWeapons,
				ProjectileProperty = "DamageHigh",
				DeriveValueFrom = "DamageLow"
			},
		},
		ExtractValues =
		{
			{
				ExtractAs = "BaseRangedDamage",
				External = true,
				BaseType = "Projectile",
				BaseName = "RangedWeapon",
				BaseProperty = "DamageLow",
			}
		}
	},

	ZeusChargedBoltTrait =
	{
		Icon = "Boon_Zeus_02",
		InheritFrom = { "ShopTier3Trait" },
		God = "Zeus",
		PreEquipWeapons = { "ChainLightning", "LightningStrikeRetaliate", "LightningStrikeX", "LightningStrikeSecondary"},
		PropertyChanges =
		{
			{
				WeaponName = "LightningStrikeRetaliate",
				ProjectileProperty = "SpawnType",
				ChangeValue="PROJECTILE",
			},
			{
				WeaponName = "LightningStrikeRetaliate",
				ProjectileProperty = "SpawnOnDetonate",
				ChangeValue="LightningSpark",
			},
			{
				WeaponName = "LightningStrikeRetaliate",
				ProjectileProperty = "SpawnCount",
				ChangeValue="1",
			},
			{
				WeaponName = "LightningStrikeRetaliate",
				ProjectileName = "LightningSpark",
				ProjectileProperty = "DamageLow",
				BaseMin = 40,
				BaseMax = 40,
				DepthMult = DepthDamageMultiplier,
				IdenticalMultiplier =
				{
					Value = DuplicateMultiplier,
				},
				AutoRamp = true,
				ExtractValue =
				{
					ExtractAs = "TooltipDamage",
				},
				DeriveSource = "DeriveSource",
			},
			{
				WeaponName = "LightningStrikeRetaliate",
				ProjectileName = "LightningSpark",
				ProjectileProperty = "DamageHigh",
				DeriveValueFrom = "DeriveSource",
			},
			{
				WeaponName = "ChainLightning",
				ProjectileProperty = "SpawnType",
				ChangeValue="PROJECTILE",
			},
			{
				WeaponName = "ChainLightning",
				ProjectileProperty = "SpawnOnImpact",
				ChangeValue="LightningSpark",
			},
			{
				WeaponName = "ChainLightning",
				ProjectileProperty = "SpawnCount",
				ChangeValue="1",
			},
			{
				WeaponName = "ChainLightning",
				ProjectileName = "LightningSpark",
				ProjectileProperty = "DamageLow",
				DeriveValueFrom = "DeriveSource",
			},
			{
				WeaponName = "ChainLightning",
				ProjectileName = "LightningSpark",
				ProjectileProperty = "DamageHigh",
				DeriveValueFrom = "DeriveSource",
			},
			{
				WeaponName = "LightningStrikeX",
				ProjectileProperty = "SpawnType",
				ChangeValue="PROJECTILE",
			},
			{
				WeaponName = "LightningStrikeX",
				ProjectileProperty = "SpawnOnDetonate",
				ChangeValue="LightningSpark",
			},
			{
				WeaponName = "LightningStrikeX",
				ProjectileProperty = "SpawnCount",
				ChangeValue="1",
			},
			{
				WeaponName = "LightningStrikeX",
				ProjectileName = "LightningSpark",
				ProjectileProperty = "DamageLow",
				DeriveValueFrom = "DeriveSource",
			},
			{
				WeaponName = "LightningStrikeX",
				ProjectileName = "LightningSpark",
				ProjectileProperty = "DamageHigh",
				DeriveValueFrom = "DeriveSource",
			},
			{
				TraitName = "ZeusRangedTrait",
				WeaponNames = HeroNonPhysicalWeapons,
				ProjectileProperty = "SpawnType",
				ChangeValue="PROJECTILE",
			},
			{
				TraitName = "ZeusRangedTrait",
				WeaponNames = HeroNonPhysicalWeapons,
				ProjectileProperty = "SpawnOnImpact",
				ChangeValue="LightningSpark",
			},
			{
				TraitName = "ZeusRangedTrait",
				WeaponNames = HeroNonPhysicalWeapons,
				ProjectileProperty = "SpawnCount",
				ChangeValue="1",
			},
			{
				TraitName = "ZeusRangedTrait",
				WeaponNames = HeroNonPhysicalWeapons,
				ProjectileName = "LightningSpark",
				ProjectileProperty = "DamageLow",
				DeriveValueFrom = "DeriveSource",
			},
			{
				TraitName = "ZeusRangedTrait",
				WeaponNames = HeroNonPhysicalWeapons,
				ProjectileName = "LightningSpark",
				ProjectileProperty = "DamageHigh",
				DeriveValueFrom = "DeriveSource",
			},

			{
				TraitName = "ZeusRushTrait",
				WeaponName = "LightningDash",
				ProjectileProperty = "SpawnType",
				ChangeValue="PROJECTILE",
			},
			{
				TraitName = "ZeusRushTrait",
				WeaponName = "LightningDash",
				ProjectileProperty = "SpawnOnDetonate",
				ChangeValue="LightningSpark",
			},
			{
				TraitName = "ZeusRushTrait",
				WeaponName = "LightningDash",
				ProjectileProperty = "SpawnCount",
				ChangeValue="1",
			},
			{
				TraitName = "ZeusRushTrait",
				WeaponName = "LightningDash",
				ProjectileName = "LightningSpark",
				ProjectileProperty = "DamageLow",
				DeriveValueFrom = "DeriveSource",
			},
			{
				TraitName = "ZeusRushTrait",
				WeaponName = "LightningDash",
				ProjectileName = "LightningSpark",
				ProjectileProperty = "DamageHigh",
				DeriveValueFrom = "DeriveSource",
			},
			{
				WeaponName = "LightningStrikeSecondary",
				ProjectileProperty = "SpawnType",
				ChangeValue="PROJECTILE",
			},
			{
				WeaponName = "LightningStrikeSecondary",
				ProjectileProperty = "SpawnOnDetonate",
				ChangeValue="LightningSpark",
			},
			{
				WeaponName = "LightningStrikeSecondary",
				ProjectileProperty = "SpawnCount",
				ChangeValue="1",
			},
			{
				WeaponName = "LightningStrikeSecondary",
				ProjectileName = "LightningSpark",
				ProjectileProperty = "DamageLow",
				DeriveValueFrom = "DeriveSource",
			},
			{
				WeaponName = "LightningStrikeSecondary",
				ProjectileName = "LightningSpark",
				ProjectileProperty = "DamageHigh",
				DeriveValueFrom = "DeriveSource",
			},
		},
	},

	ZeusRushTrait =
	{
		Icon = "Boon_Zeus_06",
		InheritFrom = { "ShopTier1Trait" },
		God = "Zeus",
		Slot = "Rush",
		PreEquipWeapons = { "LightningDash" },

		AddRush = {
			FunctionName = "ZeusDash"
		},
		PropertyChanges =
		{
			{
				WeaponName = "LightningDash",
				ProjectileProperty = "DamageLow",
				BaseMin = 15,
				BaseMax = 25,
				DepthMult = DepthDamageMultiplier,
				IdenticalMultiplier =
				{
					Value = DuplicateMultiplier,
				},
				ExtractValue =
				{
					ExtractAs = "TooltipDamage",
				}
			},
			{
				WeaponName = "LightningDash",
				ProjectileProperty = "DamageHigh",
				DeriveValueFrom = "DamageLow"
			},
		},
	},

	ZeusShoutTrait =
	{
		Icon = "Boon_Zeus_07",
		InheritFrom = { "ShopTier1Trait" },
		God = "Zeus",
		Slot = "Shout",
		AddShout =
		{
			DisplayName = "ZeusUpgrade_ShoutWeapon",
			Color = { 250, 235, 215, 255 },
			FunctionName = "ZeusShout",
			Portrait = "ZeusFull",
		},
		PreEquipWeapons = { "LightningStrikeX" },
		PropertyChanges =
		{
			{
				WeaponName = "LightningStrikeX",
				ProjectileProperty = "DamageLow",
				BaseMin = 40,
				BaseMax = 60,
				IdenticalMultiplier =
				{
					Value = DuplicateMultiplier,
				},
				ExtractValue =
				{
					ExtractAs = "TooltipDamage",
				}
			},
			{
				WeaponName = "LightningStrikeX",
				ProjectileProperty = "DamageHigh",
				DeriveValueFrom = "DamageLow"
			},
		}
	},

	WrathDamageBuffTrait =
	{
		Icon = "Boon_Zeus_08",
		InheritFrom = { "ShopTier1Trait" },
		DamagePerSuperStock =
		{
			BaseValue = 0.15,
			IdenticalMultiplier =
			{
				Value = DuplicateMultiplier,
			},
		},
		SetupFunction =
		{
			Name = "SetupSuperDamageBonus",
			RunOnce = true,
		},
		ExtractValues =
		{
			{
				Key = "DamagePerSuperStock",
				ExtractAs = "TooltipDamage",
				Format = "Percent",
			}
		}
	},

	RetainTempHealthTrait =
	{
		InheritFrom = { "ShopTier1Trait" },
	},

	-- Athena
	AthenaWeaponTrait =
	{
		Icon = "Boon_Athena_01",
		InheritFrom = { "ShopTier1Trait" },
		God = "Athena",
		Slot = "Melee",
		PropertyChanges =
		{
			{
				WeaponNames = HeroPhysicalWeapons,
				ProjectileProperty = "DeflectProjectiles",
				ChangeValue = true,
				ChangeType = "Absolute"
			},
			{
				WeaponNames = HeroPhysicalWeapons,
				ProjectileProperty = "DamageLow",
				BaseMin = 1.40,
				BaseMax = 1.40,
				ChangeType="MultiplyBase",
				DepthMult = DepthDamageMultiplier,
				SourceIsMultiplier = true,
				IdenticalMultiplier =
				{
					Value = DuplicateMultiplier,
				},
				ExtractValue =
				{
					ExtractAs = "TooltipDamage",
					Format = "PercentDelta"
				}
			},
			{
				WeaponNames = HeroPhysicalWeapons,
				ProjectileProperty = "DamageHigh",
				DeriveValueFrom = "DamageLow",
			},
			{
				WeaponName = "ShieldWeapon",
				EffectName = "ShieldAttackReflect",
				EffectProperty = "Deflect",
				ChangeValue = true,
			},
			{
				WeaponName = "ShieldWeaponDash",
				EffectName = "ShieldDashReflect",
				EffectProperty = "Deflect",
				ChangeValue = true,
			},
			{
				WeaponName = "ShieldWeaponRush",
				EffectName = "ShieldFireSelfReflection",
				EffectProperty = "Deflect",
				ChangeValue = true,
			},
			{
				WeaponName = "SwordWeapon",
				WeaponProperty = "FireFx",
				ChangeValue = "SwordSwipeAFlipped-Athena",
				ChangeType = "Absolute",
				ExcludeLinked = true,
			},

			{
				WeaponName = "SwordWeapon2",
				WeaponProperty = "FireFx",
				ChangeValue = "SwordSwipeB-Athena",
				ChangeType = "Absolute",
				ExcludeLinked = true,
			},
			{
				WeaponName = "SwordWeapon3",
				WeaponProperty = "FireFx",
				ChangeValue = "SwordSwipeC-Athena",
				ChangeType = "Absolute",
				ExcludeLinked = true,
			},
			{
				WeaponName = "SwordWeapon3",
				WeaponProperty = "ChargeFx",
				ChangeValue = "ChargeAttack-Poseidon",
				ChangeType = "Absolute",
				ExcludeLinked = true,
			},
			{
				WeaponName = "SwordWeaponDash",
				WeaponProperty = "FireFx",
				ChangeValue = "SwordSwipeC-Athena",
				ChangeType = "Absolute",
				ExcludeLinked = true,
			},
			{
				WeaponName = "SwordWeaponDash",
				WeaponProperty = "ChargeFx",
				ChangeValue = "ChargeAttack-Poseidon",
				ChangeType = "Absolute",
				ExcludeLinked = true,
			},

			{
				WeaponName = "SwordWeapon",
				ProjectileProperty = "StartFx",
				ChangeValue = "SwordSwipeA-Emitter-Athena",
				ChangeType = "Absolute",
				ExcludeLinked = true,
			},

			{
				WeaponName = "SwordWeapon2",
				ProjectileProperty = "StartFx",
				ChangeValue = "SwordSwipeA-Emitter-Athena",
				ChangeType = "Absolute",
				ExcludeLinked = true,
			},

			{
				WeaponName = "SwordWeapon3",
				ProjectileProperty = "StartFx",
				ChangeValue = "SwordSwipeC-Athena-Spike",
				ChangeType = "Absolute",
				ExcludeLinked = true,
			},

			{
				WeaponName = "SwordWeaponDash",
				ProjectileProperty = "StartFx",
				ChangeValue = "SwordSwipeC-Athena-Spike",
				ChangeType = "Absolute",
				ExcludeLinked = true,
			},

			{
				WeaponName = "SpearWeapon",
				ProjectileProperty = "Graphic",
				ChangeValue = "SpearThrustProjectile-Athena",
				ChangeType = "Absolute",
				ExcludeLinked = true,
			},
			{
				WeaponName = "SpearWeapon2",
				ProjectileProperty = "Graphic",
				ChangeValue = "SpearThrustProjectile-Athena",
				ChangeType = "Absolute",
				ExcludeLinked = true,
			},
			{
				WeaponName = "SpearWeapon3",
				ProjectileProperty = "Graphic",
				ChangeValue = "SpearThrustProjectile-Athena",
				ChangeType = "Absolute",
				ExcludeLinked = true,
			},
			{
				WeaponName = "SpearWeaponDash",
				ProjectileProperty = "Graphic",
				ChangeValue = "SpearThrustProjectile-Athena",
				ChangeType = "Absolute",
				ExcludeLinked = true,
			},

			{
				WeaponName = "SpearWeapon",
				ProjectileProperty = "GroupName",
				ChangeValue = "Standing",
				ChangeType = "Absolute",
				ExcludeLinked = true,
			},
			{
				WeaponName = "SpearWeapon2",
				ProjectileProperty = "GroupName",
				ChangeValue = "Standing",
				ChangeType = "Absolute",
				ExcludeLinked = true,
			},
			{
				WeaponName = "SpearWeapon3",
				ProjectileProperty = "GroupName",
				ChangeValue = "Standing",
				ChangeType = "Absolute",
				ExcludeLinked = true,
			},
			{
				WeaponName = "SpearWeaponDash",
				ProjectileProperty = "GroupName",
				ChangeValue = "Standing",
				ChangeType = "Absolute",
				ExcludeLinked = true,
			},

			{
				WeaponName = "SpearWeaponSpin",
				ProjectileProperty = "DetonateGraphic",
				ChangeValue = "SpearSwipe360-Athena",
				ChangeType = "Absolute",
				ExcludeLinked = true,
			},

			{
				WeaponName = "SpearWeaponSpin2",
				ProjectileProperty = "DetonateGraphic",
				ChangeValue = "SpearSwipe360-Athena",
				ChangeType = "Absolute",
				ExcludeLinked = true,
			},

			{
				WeaponName = "SpearWeaponSpin3",
				ProjectileProperty = "DetonateGraphic",
				ChangeValue = "SpearSwipe360-Athena",
				ChangeType = "Absolute",
				ExcludeLinked = true,
			},

			{
				WeaponName = "BowWeapon",
				ProjectileProperty = "Graphic",
				ChangeValue = "BowWeaponArrow-Athena",
				ChangeType = "Absolute",
				ExcludeLinked = true,
			},
			{
				WeaponName = "BowWeapon",
				WeaponProperty = "ChargeStartFx",
				ChangeValue = "BowCharge-Athena",
				ChangeType = "Absolute",
				ExcludeLinked = true,
			},

			{
				WeaponName = "BowWeaponDash",
				ProjectileProperty = "Graphic",
				ChangeValue = "BowWeaponArrow-Athena",
				ChangeType = "Absolute",
				ExcludeLinked = true,
			},
			{
				WeaponName = "BowWeaponDash",
				WeaponProperty = "ChargeStartFx",
				ChangeValue = "BowChargeFast-Athena",
				ChangeType = "Absolute",
				ExcludeLinked = true,
			},

			{
				WeaponName = "ShieldWeapon",
				ProjectileProperty = "DetonateGraphic",
				ChangeValue = "ShieldSwipe-Athena",
				ChangeType = "Absolute",
				ExcludeLinked = true,
			},
			{
				WeaponName = "ShieldWeaponDash",
				ProjectileProperty = "DetonateGraphic",
				ChangeValue = "ShieldSwipe-Athena",
				ChangeType = "Absolute",
				ExcludeLinked = true,
			},

			{
				WeaponName = "ShieldWeaponRush",
				WeaponProperty = "ChargeStartFx",
				ChangeValue = "ShieldCharge-Athena",
				ChangeType = "Absolute",
				ExcludeLinked = true,
			},

			{
				WeaponName = "ShieldWeaponRush",
				ProjectileProperty = "Graphic",
				ChangeValue = "ShieldRush3D-Athena",
				ChangeType = "Absolute",
				ExcludeLinked = true,
			},

			{
				WeaponName = "ShieldWeaponRush",
				ProjectileProperty = "DissipateGraphic",
				ChangeValue = "ShieldRush3D-Out-Athena",
				ChangeType = "Absolute",
				ExcludeLinked = true,
			},
		},
	},

	AthenaSecondaryTrait =
	{
		Icon = "Boon_Athena_04",
		InheritFrom = { "ShopTier1Trait" },
		God = "Athena",
		Slot = "Secondary",
		PropertyChanges =
		{
			{
				WeaponNames = { "SpearWeaponThrow", "SpearWeaponThrowReturn", "SwordParry", "ShieldThrow", "BowSplitShot" },
				ProjectileProperty = "DeflectProjectiles",
				ChangeValue = true,
				ChangeType = "Absolute"
			},
			{
				WeaponName = "SpearWeaponThrow",
				ProjectileProperty = "ProjectileDefenseRadius",
				ChangeValue = 75,
				ChangeType = "Absolute"
			},
			{
				WeaponName = "SpearWeaponThrowReturn",
				ProjectileProperty = "ProjectileDefenseRadius",
				ChangeValue = 75,
				ChangeType = "Absolute"
			},
			{
				WeaponName = "ShieldThrow",
				ProjectileProperty = "ProjectileDefenseRadius",
				ChangeValue = 75,
				ChangeType = "Absolute"
			},
			{
				WeaponNames = HeroSecondaryWeapons,
				ProjectileProperty = "DamageLow",
				BaseMin = 1.50,
				BaseMax = 1.50,
				ChangeType="MultiplyBase",
				DepthMult = DepthDamageMultiplier,
				SourceIsMultiplier = true,
				IdenticalMultiplier =
				{
					Value = DuplicateMultiplier,
				},
				ExtractValue =
				{
					ExtractAs = "TooltipDamage",
					Format = "PercentDelta"
				}
			},
			{
				WeaponNames = HeroSecondaryWeapons,
				ProjectileProperty = "DamageHigh",
				DeriveValueFrom = "DamageLow",
			},
			{
				WeaponName = "SwordParry",
				EffectName = "SwordParrySelfReflection",
				EffectProperty = "Active",
				ChangeValue = true,
			},
			{
				WeaponName = "SwordParry",
				EffectName = "SwordParrySelfInvulnerable",
				EffectProperty = "Active",
				ChangeValue = true,
			},
			{
				WeaponName = "SwordParry",
				EffectName = "SwordParrySelfReflectRange",
				EffectProperty = "Active",
				ChangeValue = true,
			},

			{
				WeaponName = "SwordParry",
				ProjectileProperty = "DetonateGraphic",
				ChangeValue = "RadialNovaSwordParry-Athena",
				ChangeType = "Absolute",
				ExcludeLinked = true,
			},

			{
				WeaponName = "SpearWeaponThrow",
				ProjectileProperty = "Graphic",
				ChangeValue = "SpearThrowProjectile-Athena",
				ChangeType = "Absolute",
				ExcludeLinked = true,
			},
			{
				WeaponName = "SpearWeaponThrow",
				ProjectileProperty = "GroupName",
				ChangeValue = "Standing",
				ChangeType = "Absolute",
				ExcludeLinked = true,
			},
			{
				WeaponName = "BowSplitShot",
				ProjectileProperty = "Graphic",
				ChangeValue = "BowWeaponArrow-Athena",
				ChangeType = "Absolute",
				ExcludeLinked = true,
			},

			{
				WeaponName = "BowSplitShot",
				WeaponProperty = "ChargeStartFx",
				ChangeValue = "BowCharge-Athena",
				ChangeType = "Absolute",
				ExcludeLinked = true,
			},

			{
				WeaponName = "ShieldThrow",
				ProjectileProperty = "DetonateGraphic",
				ChangeValue = "ShieldSwipe-Athena",
				ChangeType = "Absolute",
				ExcludeLinked = true,
			},

			{
				WeaponName = "ShieldThrow",
				ProjectileProperty = "Graphic",
				ChangeValue = "ProjectileShield-Athena",
				ChangeType = "Absolute",
				ExcludeLinked = true,
			},
		},
	},


	AthenaRangedTrait =
	{
		Icon = "Boon_Athena_02",
		InheritFrom = { "ShopTier1Trait" },
		God = "Athena",
		Slot = "Ranged",
		PropertyChanges =
		{
			{
				WeaponNames = HeroNonPhysicalWeapons,
				WeaponProperty = "Projectile",
				ChangeValue = "AthenaDeflectingProjectile",
				ChangeType = "Absolute",
			},
			{
				WeaponNames = HeroNonPhysicalWeapons,
				WeaponProperty = "FireFx",
				ChangeValue = "ProjectileFireRing-Athena",
				ChangeType = "Absolute",
			},
			{
				WeaponNames = HeroNonPhysicalWeapons,
				ProjectileProperty = "DamageLow",
				BaseMin = 50,
				BaseMax = 55,
				DepthMult = DepthDamageMultiplier,
				IdenticalMultiplier =
				{
					Value = DuplicateMultiplier,
				},
				ExtractValue =
				{
					ExtractAs = "TooltipDamage",
				}
			},
			{
				WeaponNames = HeroNonPhysicalWeapons,
				ProjectileProperty = "DamageHigh",
				DeriveValueFrom = "DamageLow"
			},
		},
		ExtractValues =
		{
			{
				ExtractAs = "BaseRangedDamage",
				External = true,
				BaseType = "Projectile",
				BaseName = "RangedWeapon",
				BaseProperty = "DamageLow",
			}
		}
	},

	AthenaRushTrait =
	{
		Icon = "Boon_Athena_03",
		InheritFrom = { "ShopTier1Trait" },
		God = "Athena",
		Slot = "Rush",
		--PreEquipWeapons = { "MagicShieldBlast" },
		PreEquipWeapons = { "MagicDashShield" },
		--[[
		DashChargeProperties =
		{
			RadialBlurStrength = 0.3,
			RadialBlurDistance = 0.3,
			RadialBlurStartDuration = 0.0,
		},
		]]
		PropertyChanges =
		{
			{
				WeaponNames = HeroRushWeapons,
				WeaponProperty = "FireFx",
				ChangeValue = "BlinkTrail-AthenaDark",
				ChangeType = "Absolute",
			},
			{
				WeaponNames = HeroRushWeapons,
				WeaponProperty = "ChargeTime",
				ChangeValue = 0.2,
				ChangeType = "Absolute",
			},
			{
				WeaponNames = HeroRushWeapons,
				WeaponProperty = "ChargeGraphic",
				ChangeValue = "ZagreusStop",
				ChangeType = "Absolute",
			},
			{
				WeaponNames = HeroRushWeapons,
				WeaponProperty = "ShowFreeAimLine",
				ChangeValue = true,
				ChangeType = "Absolute",
			},
			{
				WeaponNames = HeroRushWeapons,
				WeaponProperty = "AimLineAnimation",
				ChangeValue = "AuraAimLine",
				ChangeType = "Absolute",
			},
			{
				WeaponNames = HeroRushWeapons,
				ProjectileProperty = "DetonateGraphic",
				ChangeValue = "null",
				ChangeType = "Absolute",
			},
			{
				WeaponNames = HeroRushWeapons,
				ProjectileProperty = "DamageRadius",
				ChangeValue = 250,
				ChangeType = "Absolute",
			},
			{
				WeaponNames = HeroRushWeapons,
				ProjectileProperty = "Fuse",
				ChangeValue = 0,
				ChangeType = "Absolute",
			},
			{
				WeaponNames = HeroRushWeapons,
				WeaponProperty = "BlinkDetonateOnInterval",
				ChangeValue = 60,
				ChangeType = "Absolute",
			},
			{
				WeaponNames = HeroRushWeapons,
				EffectName = "MagicDashShield",
				EffectProperty = "Active",
				ChangeValue = true,
			},
			{
				WeaponNames = HeroRushWeapons,
				ProjectileProperty = "ImmunityDuration",
				ChangeValue = 0.1,
				ChangeType = "Absolute",
			},
			--[[
			{
				WeaponNames = HeroRushWeapons,
				EffectName = "DashDamageShield",
				EffectProperty = "Active",
				ChangeValue = true,
			},
			]]
			{
				WeaponNames = HeroRushWeapons,
				ProjectileProperty = "DamageLow",
				BaseMin = 10,
				BaseMax = 15,
				DepthMult = DepthDamageMultiplier,
				IdenticalMultiplier =
				{
					Value = DuplicateMultiplier,
				},
				ExtractValue =
				{
					ExtractAs = "TooltipDamage",
				}
			},
			{
				WeaponNames = HeroRushWeapons,
				ProjectileProperty = "DamageHigh",
				DeriveValueFrom = "DamageLow"
			},
		},
	},

	AthenaShieldTrait =
	{
		Icon = "Boon_Athena_05",
		InheritFrom = { "ShopTier2Trait" },
		God = "Athena",
		EnemyPropertyChanges =
		{
			{
				UnitProperty = "FriendlyDamageTakenMultiplier",
				BaseMin = 1.2,
				BaseMax = 1.2,
				SourceIsMultiplier = true,
				IdenticalMultiplier =
				{
					Value = DuplicateMultiplier,
				},
				ChangeType = "MultiplyBase",
				ExtractValue =
				{
					ExtractAs = "TooltipDamageIncrease",
					Format = "PercentDelta",
				}
			},
		}
	},

	AthenaShoutTrait =
	{
		Icon = "Boon_Athena_04",
		InheritFrom = { "ShopTier1Trait" },
		God = "Athena",
		Slot = "Shout",
		AddShout =
		{
			DisplayName = "AthenaUpgrade_ShoutWeapon",
			Color = { 255, 215, 0, 255 },
			FunctionName = "AthenaShout",
			Portrait = "AthenaFull",
		},
		PreEquipWeapons = { "AthenaShieldBlast" },
		PropertyChanges =
		{
			{
				WeaponName = "AthenaShieldBlast",
				ProjectileProperty = "DamageLow",
				BaseMin = 100,
				BaseMax = 110,
				IdenticalMultiplier =
				{
					Value = DuplicateMultiplier,
				},
				ExtractValue =
				{
					ExtractAs = "TooltipDamage",
				}
			},
			{
				WeaponName = "AthenaShieldBlast",
				ProjectileProperty = "DamageHigh",
				DeriveValueFrom = "DamageLow"
			},
		}
	},

	EnemyDamageTrait =
	{
		Icon = "Boon_Athena_06",
		InheritFrom = { "ShopTier1Trait" },
		EnemyPropertyChanges =
		{
			{
				UnitProperty = "EnemyDamageOutputMultiplier",
				BaseMin = 0.90,
				BaseMax = 0.95,
				SourceIsMultiplier = true,
				IdenticalMultiplier =
				{
					Value = DuplicateMultiplier,
				},
				ChangeType = "MultiplyBase",
				ExtractValue =
				{
					ExtractAs = "TooltipDamageReduction",
					Format = "NegativePercentDelta",
				}
			},
		},
	},

	TrapDamageTrait =
	{
		Icon = "Boon_Athena_07",
		InheritFrom = { "ShopTier1Trait" },
		EnemyPropertyChanges =
		{
			{
				UnitProperty = "EnemyDamageOutputMultiplier",
				BaseMin = 0.60,
				BaseMax = 0.75,
				SourceIsMultiplier = true,
				IdenticalMultiplier =
				{
					Value = DuplicateMultiplier,
				},
				ChangeType = "MultiplyBase",
				ExtractValue =
				{
					ExtractAs = "TooltipDamageReduction",
					Format = "NegativePercentDelta",
				}
			},
		},
		SkipModifiersOnly = true,
	},

	AthenaRetaliateTrait =
	{
		Icon = "Boon_Athena_08",
		InheritFrom = { "ShopTier1Trait" },
		AddOnHitWeapons = { "MagicShieldRetaliate" },
		PropertyChanges =
		{
			{
				WeaponName = "MagicShieldRetaliate",
				ProjectileProperty = "DamageLow",
				BaseMin = 10,
				BaseMax = 15,
				DepthMult = DepthDamageMultiplier,
				IdenticalMultiplier =
				{
					Value = DuplicateMultiplier,
				},
				ExtractValue =
				{
					ExtractAs = "TooltipDamage",
				}
			},
			{
				WeaponName = "MagicShieldRetaliate",
				ProjectileProperty = "DamageHigh",
				DeriveValueFrom = "DamageLow",
			},
		},
	},

	LastStandTrait =
	{
		Icon = "Boon_Athena_10",
		InheritFrom = { "ShopTier2Trait" },
		LastStandWeapon = "LastStandShield",
		RemainingUses = 1,
		PropertyChanges =
		{
			{
				LifeProperty = "LastStandHealth",
				ChangeValue = 5,
				ChangeType = "Absolute",
				ExtractValue =
				{
					ExtractAs = "TooltipLastStandHealth",
				}
			},
			{
				LifeProperty = "LastStandEnabled",
				ChangeValue = true,
			},
		}
	},

	ShieldHitTrait =
	{
		InheritFrom = { "ShopTier3Trait" },
		Icon = "Boon_Athena_10",
		CurrentCooldown = 0,
		RoomCooldown = 1,
		ReactivateFunction = "ReactivateInvulnerability"
	},

	-- Poseidon
	PoseidonWeaponTrait =
	{
		InheritFrom = { "ShopTier1Trait" },
		God = "Poseidon",
		Slot = "Melee",
		Icon = "Boon_Poseidon_01",
		PropertyChanges =
		{
			{
				WeaponNames = HeroPhysicalWeapons,
				ProjectileProperty = "DamageLow",
				BaseMin = 1.30,
				BaseMax = 1.30,
				ChangeType="MultiplyBase",
				DepthMult = DepthDamageMultiplier,
				SourceIsMultiplier = true,
				IdenticalMultiplier =
				{
					Value = DuplicateMultiplier,
				},
				ExtractValue =
				{
					ExtractAs = "TooltipDamage",
					Format = "PercentDelta"
				}
			},
			{
				WeaponNames = HeroPhysicalWeapons,
				ProjectileProperty = "DamageHigh",
				DeriveValueFrom = "DamageLow",
			},

			{
				WeaponNames = HeroPhysicalWeapons,
				ProjectileProperty = "ImpactVelocity",
				ChangeType = "Add",
				BaseMin = 2000,
				BaseMax = 2000,
				IdenticalMultiplier =
				{
					Value = -1,
				},
			},
			{
				WeaponNames = HeroPhysicalWeapons,
				ProjectileProperty = "ImpactVelocityCap",
				ChangeType = "Add",
				BaseMin = 2000,
				BaseMax = 2000,
				IdenticalMultiplier =
				{
					Value = -1,
				},
			},

			{
				WeaponNames = HeroPhysicalWeapons,
				ProjectileProperty = "StartFx",
				ChangeValue = "PoseidonSplashNova",
				ChangeType = "Absolute",
				ExcludeLinked = true,
			},

			{
				WeaponName = "SwordWeapon",
				ProjectileProperty = "StartFx",
				ChangeValue = "null",
				ChangeType = "Absolute",
				ExcludeLinked = true,
			},
			{
				WeaponName = "SwordWeapon",
				WeaponProperty = "FireFx",
				ChangeValue = "SwordSwipeAFlipped-Poseidon",
				ChangeType = "Absolute",
				ExcludeLinked = true,
			},

			{
				WeaponName = "SwordWeapon2",
				WeaponProperty = "FireFx",
				ChangeValue = "SwordSwipeB-Poseidon",
				ChangeType = "Absolute",
				ExcludeLinked = true,
			},
			{
				WeaponName = "SwordWeapon3",
				WeaponProperty = "FireFx",
				ChangeValue = "SwordSwipeC-Poseidon",
				ChangeType = "Absolute",
				ExcludeLinked = true,
			},

			{
				WeaponName = "SwordWeapon3",
				WeaponProperty = "ChargeFx",
				ChangeValue = "ChargeAttack-Poseidon",
				ChangeType = "Absolute",
				ExcludeLinked = true,
			},
			{
				WeaponName = "SwordWeaponDash",
				WeaponProperty = "FireFx",
				ChangeValue = "SwordSwipeC-Poseidon",
				ChangeType = "Absolute",
				ExcludeLinked = true,
			},
			{
				WeaponName = "SwordWeaponDash",
				WeaponProperty = "ChargeFx",
				ChangeValue = "ChargeAttack-Poseidon",
				ChangeType = "Absolute",
				ExcludeLinked = true,
			},
			{
				WeaponName = "SpearWeapon",
				ProjectileProperty = "Graphic",
				ChangeValue = "SpearThrustProjectile-Poseidon",
				ChangeType = "Absolute",
				ExcludeLinked = true,
			},
			{
				WeaponName = "SpearWeapon2",
				ProjectileProperty = "Graphic",
				ChangeValue = "SpearThrustProjectile-Poseidon",
				ChangeType = "Absolute",
				ExcludeLinked = true,
			},
			{
				WeaponName = "SpearWeapon3",
				ProjectileProperty = "Graphic",
				ChangeValue = "SpearThrustProjectile-Poseidon",
				ChangeType = "Absolute",
				ExcludeLinked = true,
			},
			{
				WeaponName = "SpearWeaponDash",
				ProjectileProperty = "Graphic",
				ChangeValue = "SpearThrustProjectile-Poseidon",
				ChangeType = "Absolute",
				ExcludeLinked = true,
			},

			{
				WeaponName = "SpearWeaponSpin",
				ProjectileProperty = "DetonateGraphic",
				ChangeValue = "SpearSwipe360-Poseidon",
				ChangeType = "Absolute",
				ExcludeLinked = true,
			},

			{
				WeaponName = "SpearWeaponSpin2",
				ProjectileProperty = "DetonateGraphic",
				ChangeValue = "SpearSwipe360-Poseidon",
				ChangeType = "Absolute",
				ExcludeLinked = true,
			},

			{
				WeaponName = "SpearWeaponSpin3",
				ProjectileProperty = "DetonateGraphic",
				ChangeValue = "SpearSwipe360-Poseidon",
				ChangeType = "Absolute",
				ExcludeLinked = true,
			},

			{
				WeaponName = "BowWeapon",
				ProjectileProperty = "Graphic",
				ChangeValue = "BowWeaponArrow-Poseidon",
				ChangeType = "Absolute",
				ExcludeLinked = true,
			},


			{
				WeaponName = "BowWeapon",
				WeaponProperty = "ChargeStartFx",
				ChangeValue = "BowCharge-Poseidon",
				ChangeType = "Absolute",
				ExcludeLinked = true,
			},


			{
				WeaponName = "BowWeaponDash",
				ProjectileProperty = "Graphic",
				ChangeValue = "BowWeaponArrow-Poseidon",
				ChangeType = "Absolute",
				ExcludeLinked = true,
			},


			{
				WeaponName = "BowWeaponDash",
				WeaponProperty = "ChargeStartFx",
				ChangeValue = "BowChargeFast-Poseidon",
				ChangeType = "Absolute",
				ExcludeLinked = true,
			},

			{
				WeaponName = "ShieldWeapon",
				ProjectileProperty = "DetonateGraphic",
				ChangeValue = "ShieldSwipe-Poseidon",
				ChangeType = "Absolute",
				ExcludeLinked = true,
			},

			{
				WeaponName = "ShieldWeaponDash",
				ProjectileProperty = "DetonateGraphic",
				ChangeValue = "ShieldSwipe-Poseidon",
				ChangeType = "Absolute",
				ExcludeLinked = true,
			},


			{
				WeaponName = "ShieldWeaponRush",
				WeaponProperty = "ChargeStartFx",
				ChangeValue = "ShieldCharge-Poseidon",
				ChangeType = "Absolute",
				ExcludeLinked = true,
			},

			{
				WeaponName = "ShieldWeaponRush",
				ProjectileProperty = "Graphic",
				ChangeValue = "ShieldRush3D-Poseidon",
				ChangeType = "Absolute",
				ExcludeLinked = true,
			},

			{
				WeaponName = "ShieldWeaponRush",
				ProjectileProperty = "DissipateGraphic",
				ChangeValue = "ShieldRush3D-Out-Poseidon",
				ChangeType = "Absolute",
				ExcludeLinked = true,
			},

		},
	},

	PoseidonSecondaryTrait =
	{
		InheritFrom = { "ShopTier1Trait" },
		God = "Poseidon",
		Slot = "Secondary",
		Icon = "Boon_Poseidon_04",
		PropertyChanges =
		{
			{
				WeaponNames = HeroSecondaryWeapons,
				ProjectileProperty = "DamageLow",
				BaseMin = 1.25,
				BaseMax = 1.25,
				ChangeType="MultiplyBase",
				DepthMult = DepthDamageMultiplier,
				SourceIsMultiplier = true,
				IdenticalMultiplier =
				{
					Value = DuplicateMultiplier,
				},
				ExtractValue =
				{
					ExtractAs = "TooltipDamage",
					Format = "PercentDelta"
				}
			},
			{
				WeaponNames = HeroSecondaryWeapons,
				ProjectileProperty = "DamageHigh",
				DeriveValueFrom = "DamageLow",
			},

			{
				WeaponNames = HeroSecondaryWeapons,
				ProjectileProperty = "ImpactVelocity",
				ChangeType = "Add",
				BaseMin = 2000,
				BaseMax = 2000,
				IdenticalMultiplier =
				{
					Value = -1,
				},
			},
			{
				WeaponNames = HeroSecondaryWeapons,
				ProjectileProperty = "ImpactVelocityCap",
				ChangeType = "Add",
				BaseMin = 2000,
				BaseMax = 2000,
				IdenticalMultiplier =
				{
					Value = -1,
				},
			},

			{
				WeaponNames = HeroSecondaryWeapons,
				ProjectileProperty = "StartFx",
				ChangeValue = "PoseidonSplashNova",
				ChangeType = "Absolute",
				ExcludeLinked = true,
			},

			{
				WeaponName = "SwordParry",
				ProjectileProperty = "StartFx",
				ChangeValue = "null",
				ChangeType = "Absolute",
				ExcludeLinked = true,
			},
			{
				WeaponName = "SwordParry",
				WeaponProperty = "FireFx",
				ChangeValue = "null",
				ChangeType = "Absolute",
				ExcludeLinked = true,
			},

			{
				WeaponName = "SwordParry",
				ProjectileProperty = "DetonateGraphic",
				ChangeValue = "RadialNovaSwordParry-Poseidon",
				ChangeType = "Absolute",
				ExcludeLinked = true,
			},

			{
				WeaponName = "SpearWeaponThrow",
				ProjectileProperty = "Graphic",
				ChangeValue = "SpearThrowProjectile-Poseidon",
				ChangeType = "Absolute",
				ExcludeLinked = true,
			},

			{
				WeaponName = "SpearWeaponThrowReturn",
				ProjectileProperty = "Graphic",
				ChangeValue = "SpearThrowProjectile-Poseidon",
				ChangeType = "Absolute",
				ExcludeLinked = true,
			},

			{
				WeaponName = "SpearWeaponThrow",
				ProjectileProperty = "StartFx",
				ChangeValue = "PoseidonSplashNovaSpearThrow",
				ChangeType = "Absolute",
				ExcludeLinked = true,
			},

			{
				WeaponName = "BowSplitShot",
				ProjectileProperty = "Graphic",
				ChangeValue = "BowWeaponArrow-Poseidon",
				ChangeType = "Absolute",
				ExcludeLinked = true,
			},

			{
				WeaponName = "ShieldThrow",
				ProjectileProperty = "DetonateGraphic",
				ChangeValue = "ShieldSwipe-Poseidon",
				ChangeType = "Absolute",
				ExcludeLinked = true,
			},

			{
				WeaponName = "ShieldThrow",
				WeaponProperty = "ChargeStartFx",
				ChangeValue = "ShieldCharge-Poseidon",
				ChangeType = "Absolute",
				ExcludeLinked = true,
			},
			
			{
				WeaponName = "ShieldThrow",
				ProjectileProperty = "Graphic",
				ChangeValue = "ProjectileShield-Poseidon",
				ChangeType = "Absolute",
				ExcludeLinked = true,
			},

		},
	},

	PoseidonRangedTrait =
	{
		InheritFrom = { "ShopTier1Trait" },
		God = "Poseidon",
		Slot = "Ranged",
		Icon = "Boon_Poseidon_02",
		PropertyChanges =
		{
			{
				WeaponNames = HeroNonPhysicalWeapons,
				WeaponProperty = "Projectile",
				ChangeValue = "PoseidonProjectile",
				ChangeType = "Absolute",
			},
			{
				WeaponNames = HeroNonPhysicalWeapons,
				WeaponProperty = "FireFx",
				ChangeValue = "ProjectileFireRing-Poseidon",
				ChangeType = "Absolute",
			},
			{
				WeaponNames = HeroNonPhysicalWeapons,
				ProjectileProperty = "DamageLow",
				BaseMin = 55,
				BaseMax = 59,
				DepthMult = DepthDamageMultiplier,
				IdenticalMultiplier =
				{
					Value = DuplicateMultiplier,
				},
				ExtractValue =
				{
					ExtractAs = "TooltipDamage",
				}
			},
			{
				WeaponNames = HeroNonPhysicalWeapons,
				ProjectileProperty = "DamageHigh",
				DeriveValueFrom = "DamageLow",
			},
		},
		ExtractValues =
		{
			{
				ExtractAs = "BaseRangedDamage",
				External = true,
				BaseType = "Projectile",
				BaseName = "RangedWeapon",
				BaseProperty = "DamageLow",
			}
		}
	},

	PoseidonRushTrait =
	{
		InheritFrom = { "ShopTier1Trait" },
		God = "Poseidon",
		Slot = "Rush",
		Icon = "Boon_Poseidon_03",
		PreEquipWeapons = { "RamWeapon" },
		SetupFunction =
		{
			Name = "SetupRamWeapon",
			RunOnce = true,
		},
		PropertyChanges =
		{
			{
				WeaponNames = HeroRushWeapons,
				WeaponProperty = "SelfVelocity",
				ChangeValue = 2500,
				ChangeType = "Absolute",
			},
			{
				WeaponNames = HeroRushWeapons,
				WeaponProperty = "SelfVelocityCap",
				ChangeValue = 1200,
				ChangeType = "Absolute",
			},
			{
				WeaponNames = HeroRushWeapons,
				WeaponProperty = "Duration",
				ChangeValue = 0.6,
				ChangeType = "Absolute",
			},
			{
				WeaponNames = HeroRushWeapons,
				EffectName = "PoseidonRotation",
				EffectProperty = "Active",
				ChangeValue = true,
				ChangeType = "Absolute",
			},
			{
				WeaponNames = HeroRushWeapons,
				EffectName = "PoseidonBubble",
				EffectProperty = "Active",
				ChangeValue = true,
				ChangeType = "Absolute",
			},
			{
				WeaponNames = HeroRushWeapons,
				WeaponProperty = "RamTotalDistance",
				ChangeValue = 0,
				ChangeType = "Absolute",
			},
			{
				WeaponNames = HeroRushWeapons,
				WeaponProperty = "FireGraphic",
				ChangeValue = "ZagreusDashWater",
				ChangeType = "Absolute",
			},
			{
				WeaponNames = HeroRushWeapons,
				ProjectileProperty = "DetonateGraphic",
				ChangeValue = "PoseidonWaveDashSprite",
				ChangeType = "Absolute",
			},
			{
				WeaponNames = HeroRushWeapons,
				WeaponProperty = "Projectile",
				ChangeValue = "WaterBlastRam",
				ChangeType = "Absolute",
			},
			{
				WeaponNames = HeroRushWeapons,
				ProjectileProperty = "DamageLow",
				BaseMin = 20,
				BaseMax = 25,
				DepthMult = DepthDamageMultiplier,
				IdenticalMultiplier =
				{
					Value = DuplicateMultiplier,
				},
				ExtractValue =
				{
					ExtractAs = "TooltipDamage",
				}
			},
			{
				WeaponNames = HeroRushWeapons,
				ProjectileProperty = "DamageHigh",
				DeriveValueFrom = "DamageLow"
			},
		},
	},

	PoseidonRushTrait_OLD =
	{
		InheritFrom = { "ShopTier1Trait" },
		God = "Poseidon",
		Slot = "Rush",
		Icon = "Boon_Poseidon_03",
		PreEquipWeapons = { "WaterBlastDash" },
		AddRush = {
			FunctionName = "PoseidonDash"
		},
		PropertyChanges =
		{
			{
				WeaponNames = HeroRushWeapons,
				ProjectileProperty = "DetonateGraphic",
				ChangeValue = "BlinkTrailVerticalB-Poseidon",
				ChangeType = "Absolute",
			},
			{
				WeaponName = "WaterBlastDash",
				ProjectileProperty = "DamageLow",
				BaseMin = 10,
				BaseMax = 15,
				DepthMult = DepthDamageMultiplier,
				IdenticalMultiplier =
				{
					Value = DuplicateMultiplier,
				},
				ExtractValue =
				{
					ExtractAs = "TooltipDamage",
				}
			},
			{
				WeaponName = "WaterBlastDash",
				ProjectileProperty = "DamageHigh",
				DeriveValueFrom = "DamageLow"
			},
		},
	},

	PoseidonShoutTrait =
	{
		InheritFrom = { "ShopTier1Trait" },
		God = "Poseidon",
		Slot = "Shout",
		Icon = "Boon_Poseidon_04",
		AddShout =
		{
			DisplayName = "PoseidonUpgrade_ShoutWeapon",
			Color = { 0, 191, 255, 255 },
			FunctionName = "PoseidonShout",
			Portrait = "ZeusFull",
		},
		PreEquipWeapons = { "PoseidonShoutWeapon" },
		PropertyChanges =
		{
			{
				WeaponName = "PoseidonShoutWeapon",
				ProjectileProperty = "DamageLow",
				BaseMin = 400,
				BaseMax = 600,
				IdenticalMultiplier =
				{
					Value = DuplicateMultiplier,
				},
				ExtractValue =
				{
					ExtractAs = "TooltipDamage",
				}
			},
			{
				WeaponName = "PoseidonShoutWeapon",
				ProjectileProperty = "DamageHigh",
				DeriveValueFrom = "DamageLow"
			},
		}
	},

	BonusCollisionTrait =
	{
		InheritFrom = { "ShopTier1Trait" },
		God = "Poseidon",
		Icon = "Boon_Poseidon_05",
		BonusCollisionVulnerability =
		{
			BaseValue = 1.5,
			SourceIsMultiplier = true,
			IdenticalMultiplier =
			{
				Value = DuplicateMultiplier,
			},
		},
		ExtractValues =
		{
			{
				Key = "BonusCollisionVulnerability",
				ExtractAs = "TooltipVulnerability",
				Format = "PercentDelta",
			}
		}
	},

	SlamStunTrait =
	{
		InheritFrom = { "ShopTier2Trait" },
		God = "Poseidon",
		Icon = "Boon_Poseidon_08",
		AddOnSlamWeapons = { "PoseidonCollisionBlast" },
		PropertyChanges =
		{
			{
				WeaponName = "PoseidonCollisionBlast",
				EffectName = "WaterStun",
				EffectProperty = "Duration",
				BaseValue = 3,
				ChangeType = "Add",
				IdenticalMultiplier =
				{
					Value = DuplicateMultiplier,
				},
				ExtractValue =
				{
					ExtractAs = "TooltipDuration",
				}
			},
		}
	},

	DoubleCollisionTrait =
	{
		InheritFrom = { "ShopTier3Trait" },
		RequiredFalseTrait = "DoubleCollisionTrait",
		Icon = "Boon_Poseidon_07",
		PropertyChanges =
		{
			{
				WeaponNames = HeroRushWeapons,
				EffectName = "DelayedKnockback",
				EffectProperty = "Active",
				ChangeValue = true,
			},
			{
				WeaponNames = HeroNonPhysicalWeapons,
				EffectName = "DelayedKnockback",
				EffectProperty = "Active",
				ChangeValue = true,
			},
			{
				WeaponNames = HeroPhysicalWeapons,
				EffectName = "DelayedKnockback",
				EffectProperty = "Active",
				ChangeValue = true,
			},
			{
				WeaponNames = HeroSecondaryWeapons,
				EffectName = "DelayedKnockback",
				EffectProperty = "Active",
				ChangeValue = true,
			},
			{
				WeaponNames = HeroRushWeapons,
				EffectName = "DelayedKnockbackTag",
				EffectProperty = "Active",
				ChangeValue = true,
			},
			{
				WeaponNames = HeroNonPhysicalWeapons,
				EffectName = "DelayedKnockbackTag",
				EffectProperty = "Active",
				ChangeValue = true,
			},
			{
				WeaponNames = HeroPhysicalWeapons,
				EffectName = "DelayedKnockbackTag",
				EffectProperty = "Active",
				ChangeValue = true,
			},
			{
				WeaponNames = HeroSecondaryWeapons,
				EffectName = "DelayedKnockbackTag",
				EffectProperty = "Active",
				ChangeValue = true,
			},
		}
	},

	RoomRewardBonusTrait =
	{
		InheritFrom = { "ShopTier1Trait" },
		Icon = "Boon_Poseidon_09",
		RoomRewardBonus =
		{
			BaseValue = 1.5,
			SourceIsMultiplier = true,
			IdenticalMultiplier =
			{
				Value = DuplicateMultiplier,
			},
		},
		ExtractValues =
		{
			{
				Key = "RoomRewardBonus",
				ExtractAs = "TooltipPercentIncrease",
				Format = "PercentDelta",
			}
		}
	},

	ReducedEnemySpawnsTrait =
	{
		InheritFrom = { "ShopTier1Trait" },
		SpawnMultiplier =
		{
			BaseValue = 0.8,
			SourceIsMultiplier = true,
			IdenticalMultiplier =
			{
				Value = DuplicateMultiplier,
			},
		},
		ExtractValues =
		{
			{
				Key = "SpawnMultiplier",
				ExtractAs = "TooltipSpawnMultiplier",
				Format = "NegativePercentDelta",
			}
		}
	},

	EnemySpawnTrialTrait =
	{
		InheritFrom = { "ShopTier1Trait" },
		RemainingRooms = 3,
		SpawnMultiplier = 1.3,
		MetaPointMultiplier = 1.1,
		OnExpire = {
			Traits = {"EnemySpawnTrialPassedTrait"}
		},
		ExtractValues =
		{
			{
				Key = "SpawnMultiplier",
				ExtractAs = "TooltipSpawnMultiplier",
				Format = "PercentDelta",
			},
			{
				Key = "MetaPointMultiplier",
				ExtractAs = "TooltipMetaPointMultiplier",
				Format = "PercentDelta",
			}
		}
	},

	EnemySpawnTrialPassedTrait = {
		MetaPointMultiplier = 1.1,
	},

	UnusedWeaponBonusTrait = {
		Frame = "MetaUpgrade",
		Icon = "BonusDarkness_01",
		MetaPointMultiplier = 1.1,
		BonusMetaPointDropOnKillChance = 0,
	},

	HealthBonusTrait =
	{
		InheritFrom = { "ShopTier1Trait" },
		PropertyChanges =
		{
			{
				LifeProperty = "MaxHealth",
				ChangeValue = 20,
				ChangeType = "Add",
				ExtractValue =
				{
					ExtractAs = "TooltipHealth",
				}
			},
		},
	},

	RoomRewardMaxHealthTrait =
	{
		InheritFrom = { "ShopTier1Trait" },
		Hidden = true,
		PropertyChanges =
		{
			{
				LifeProperty = "MaxHealth",
				BaseValue = 25,
				MultipliedByHeroValue = "RoomRewardBonus",
				ChangeType = "Add",
				ExtractValue =
				{
					ExtractAs = "TooltipHealth",
				}
			},
		},
	},

	-- Artemis
	ArtemisWeaponTrait =
	{
		InheritFrom = { "ShopTier1Trait" },
		Icon = "Boon_Artemis_01",
		God = "Artemis",
		Slot = "Melee",
		RarityLevels =
		{
			Common =
			{
				MinMultiplier = 1.00,
				MaxMultiplier = 1.00,
			},
			Rare =
			{
				MinMultiplier = 1.25,
				MaxMultiplier = 1.25,
			},
			Epic =
			{
				MinMultiplier = 1.5,
				MaxMultiplier = 1.5,
			}
		},
		PropertyChanges =
		{
			{
				WeaponNames = HeroPhysicalWeapons,
				ProjectileProperty = "CriticalHitChance",
				BaseValue = 0.40,
				ChangeType = "Add",
				IdenticalMultiplier =
				{
					Value = -0.75,
				},
				ExtractValue =
				{
					ExtractAs = "TooltipCritChance",
					Format = "Percent",
				}
			},
			{
				WeaponName = "SwordWeapon",
				WeaponProperty = "FireFx",
				ChangeValue = "SwordSwipeAFlipped-Artemis",
				ChangeType = "Absolute",
				ExcludeLinked = true,
			},

			{
				WeaponName = "SwordWeapon2",
				WeaponProperty = "FireFx",
				ChangeValue = "SwordSwipeB-Artemis",
				ChangeType = "Absolute",
				ExcludeLinked = true,
			},
			{
				WeaponName = "SwordWeapon3",
				WeaponProperty = "FireFx",
				ChangeValue = "SwordSwipeC-Artemis",
				ChangeType = "Absolute",
				ExcludeLinked = true,
			},
			{
				WeaponName = "SwordWeaponDash",
				WeaponProperty = "FireFx",
				ChangeValue = "SwordSwipeC-Artemis",
				ChangeType = "Absolute",
				ExcludeLinked = true,
			},
			{
				WeaponName = "SwordWeapon",
				ProjectileProperty = "StartFx",
				ChangeValue = "SwordSwipeA-Emitter-Artemis",
				ChangeType = "Absolute",
				ExcludeLinked = true,
			},
			{
				WeaponName = "SwordWeapon2",
				ProjectileProperty = "StartFx",
				ChangeValue = "SwordSwipeA-Emitter-Artemis",
				ChangeType = "Absolute",
				ExcludeLinked = true,
			},
			{
				WeaponName = "SwordWeapon3",
				ProjectileProperty = "StartFx",
				ChangeValue = "SwordSwipeC-Emitter-Artemis",
				ChangeType = "Absolute",
				ExcludeLinked = true,
			},
			{
				WeaponName = "SwordWeapon3",
				WeaponProperty = "ChargeFx",
				ChangeValue = "ChargeAttack-Artemis",
				ChangeType = "Absolute",
				ExcludeLinked = true,
			},
			{
				WeaponName = "SwordWeaponDash",
				ProjectileProperty = "StartFx",
				ChangeValue = "SwordSwipeC-Emitter-Artemis",
				ChangeType = "Absolute",
				ExcludeLinked = true,
			},
			{
				WeaponName = "SwordWeaponDash",
				WeaponProperty = "ChargeFx",
				ChangeValue = "ChargeAttack-Artemis",
				ChangeType = "Absolute",
				ExcludeLinked = true,
			},

			{
				WeaponName = "SpearWeapon",
				ProjectileProperty = "Graphic",
				ChangeValue = "SpearThrustProjectile-Artemis",
				ChangeType = "Absolute",
				ExcludeLinked = true,
			},
			{
				WeaponName = "SpearWeapon2",
				ProjectileProperty = "Graphic",
				ChangeValue = "SpearThrustProjectile-Artemis",
				ChangeType = "Absolute",
				ExcludeLinked = true,
			},
			{
				WeaponName = "SpearWeapon3",
				ProjectileProperty = "Graphic",
				ChangeValue = "SpearThrustProjectile-Artemis",
				ChangeType = "Absolute",
				ExcludeLinked = true,
			},
			{
				WeaponName = "SpearWeaponDash",
				ProjectileProperty = "Graphic",
				ChangeValue = "SpearThrustProjectile-Artemis",
				ChangeType = "Absolute",
				ExcludeLinked = true,
			},
			{
				WeaponName = "SpearWeaponSpin",
				ProjectileProperty = "DetonateGraphic",
				ChangeValue = "SpearSwipe360-Artemis",
				ChangeType = "Absolute",
				ExcludeLinked = true,
			},

			{
				WeaponName = "SpearWeaponSpin2",
				ProjectileProperty = "DetonateGraphic",
				ChangeValue = "SpearSwipe360-Artemis",
				ChangeType = "Absolute",
				ExcludeLinked = true,
			},

			{
				WeaponName = "SpearWeaponSpin3",
				ProjectileProperty = "DetonateGraphic",
				ChangeValue = "SpearSwipe360-Artemis",
				ChangeType = "Absolute",
				ExcludeLinked = true,
			},

			{
				WeaponName = "BowWeapon",
				ProjectileProperty = "Graphic",
				ChangeValue = "BowWeaponArrow-Artemis",
				ChangeType = "Absolute",
				ExcludeLinked = true,
			},
			{
				WeaponName = "BowWeapon",
				WeaponProperty = "ChargeStartFx",
				ChangeValue = "BowCharge-Artemis",
				ChangeType = "Absolute",
				ExcludeLinked = true,
			},

			{
				WeaponName = "BowWeaponDash",
				ProjectileProperty = "Graphic",
				ChangeValue = "BowWeaponArrow-Artemis",
				ChangeType = "Absolute",
				ExcludeLinked = true,
			},
			{
				WeaponName = "BowWeaponDash",
				WeaponProperty = "ChargeStartFx",
				ChangeValue = "BowChargeFast-Artemis",
				ChangeType = "Absolute",
				ExcludeLinked = true,
			},

			{
				WeaponName = "ShieldWeapon",
				ProjectileProperty = "DetonateGraphic",
				ChangeValue = "ShieldSwipe-Artemis",
				ChangeType = "Absolute",
				ExcludeLinked = true,
			},
			{
				WeaponName = "ShieldWeaponDash",
				ProjectileProperty = "DetonateGraphic",
				ChangeValue = "ShieldSwipe-Artemis",
				ChangeType = "Absolute",
				ExcludeLinked = true,
			},

			{
				WeaponName = "ShieldWeaponRush",
				WeaponProperty = "ChargeStartFx",
				ChangeValue = "ShieldCharge-Artemis",
				ChangeType = "Absolute",
				ExcludeLinked = true,
			},

			{
				WeaponName = "ShieldWeaponRush",
				ProjectileProperty = "Graphic",
				ChangeValue = "ShieldRush3D-Artemis",
				ChangeType = "Absolute",
				ExcludeLinked = true,
			},

			{
				WeaponName = "ShieldWeaponRush",
				ProjectileProperty = "DissipateGraphic",
				ChangeValue = "ShieldRush3D-Out-Artemis",
				ChangeType = "Absolute",
				ExcludeLinked = true,
			},


		},
	},

	ArtemisSecondaryTrait =
	{
		InheritFrom = { "ShopTier1Trait" },
		Icon = "Boon_Artemis_04",
		God = "Artemis",
		Slot = "Secondary",
		RarityLevels =
		{
			Common =
			{
				MinMultiplier = 1.00,
				MaxMultiplier = 1.00,
			},
			Rare =
			{
				MinMultiplier = 1.34,
				MaxMultiplier = 1.34,
			},
			Epic =
			{
				MinMultiplier = 1.5,
				MaxMultiplier = 1.5,
			}
		},
		PropertyChanges =
		{
			{
				WeaponNames = HeroSecondaryWeapons,
				ProjectileProperty = "CriticalHitChance",
				BaseValue = 0.30,
				ChangeType = "Add",
				IdenticalMultiplier =
				{
					Value = -0.75,
				},
				ExtractValue =
				{
					ExtractAs = "TooltipCritChance",
					Format = "Percent",
				}
			},
			{
				WeaponName = "SwordParry",
				WeaponProperty = "FireFx",
				ChangeValue = "SwordSwipeAFlipped-Artemis",
				ChangeType = "Absolute",
				ExcludeLinked = true,
			},

			{
				WeaponName = "SwordParry",
				ProjectileProperty = "StartFx",
				ChangeValue = "SwordSwipeA-Emitter-Artemis",
				ChangeType = "Absolute",
				ExcludeLinked = true,
			},
			{
				WeaponName = "SpearWeaponThrow",
				ProjectileProperty = "Graphic",
				ChangeValue = "SpearThrowProjectile-Artemis",
				ChangeType = "Absolute",
				ExcludeLinked = true,
			},

			{
				WeaponName = "SpearWeaponThrowReturn",
				ProjectileProperty = "Graphic",
				ChangeValue = "SpearThrowProjectile-Artemis",
				ChangeType = "Absolute",
				ExcludeLinked = true,
			},

			{
				WeaponName = "SpearWeaponThrow",
				ProjectileProperty = "StartFx",
				ChangeValue = "ArtemisSpearThrowStartFx",
				ChangeType = "Absolute",
				ExcludeLinked = true,
			},

			{
				WeaponName = "BowSplitShot",
				ProjectileProperty = "Graphic",
				ChangeValue = "BowWeaponArrow-Artemis",
				ChangeType = "Absolute",
				ExcludeLinked = true,
			},

			{
				WeaponName = "BowSplitShot",
				WeaponProperty = "ChargeStartFx",
				ChangeValue = "BowCharge-Artemis",
				ChangeType = "Absolute",
				ExcludeLinked = true,
			},

			{
				WeaponName = "ShieldThrow",
				ProjectileProperty = "DetonateGraphic",
				ChangeValue = "ShieldSwipe-Artemis",
				ChangeType = "Absolute",
				ExcludeLinked = true,
			},

			{
				WeaponName = "ShieldThrow",
				WeaponProperty = "ChargeStartFx",
				ChangeValue = "ShieldCharge-Artemis",
				ChangeType = "Absolute",
				ExcludeLinked = true,
			},

			{
				WeaponNames = HeroSecondaryWeapons,
				ProjectileProperty = "DetonateGraphic",
				ChangeValue = "RadialNovaSwordParry-Artemis",
				ChangeType = "Absolute",
				ExcludeLinked = true,
			},

			{
				WeaponName = "ShieldThrow",
				ProjectileProperty = "Graphic",
				ChangeValue = "ProjectileShield-Artemis",
				ChangeType = "Absolute",
				ExcludeLinked = true,
			},
		},
	},

	ArtemisRangedTrait =
	{
		InheritFrom = { "ShopTier1Trait" },
		God = "Artemis",
		Slot = "Ranged",
		Icon = "Boon_Artemis_02",
		PropertyChanges =
		{
			{
				WeaponNames = HeroNonPhysicalWeapons,
				WeaponProperty = "Projectile",
				ChangeValue = "ArtemisProjectile",
				ChangeType = "Absolute",
			},
			{
				WeaponNames = HeroNonPhysicalWeapons,
				WeaponProperty = "FireFx",
				ChangeValue = "ProjectileFireRing-Artemis",
				ChangeType = "Absolute",
			},
			{
				WeaponNames = HeroNonPhysicalWeapons,
				WeaponProperty = "ProjectileInterval",
				ChangeValue = 0.04,
				ChangeType = "Absolute",
			},

			{
				WeaponNames = HeroNonPhysicalWeapons,
				ProjectileProperty = "DamageLow",
				BaseMin = 70,
				BaseMax = 80,
				DepthMult = DepthDamageMultiplier,
				IdenticalMultiplier =
				{
					Value = DuplicateMultiplier,
				},
				ExtractValue =
				{
					ExtractAs = "TooltipDamage",
				}
			},
			{
				WeaponNames = HeroNonPhysicalWeapons,
				ProjectileProperty = "DamageHigh",
				DeriveValueFrom = "DamageLow"
			},
			--[[
			{
				WeaponNames = HeroNonPhysicalWeapons,
				WeaponProperty = "NumProjectiles",
				ChangeValue = 1,
				ChangeType = "Absolute",
				ExtractValue =
				{
					ExtractAs = "TooltipProjectiles",
				}
			},
			]]
			{
				WeaponNames = HeroNonPhysicalWeapons,
				WeaponProperty = "ProjectileSpacing",
				ChangeValue = 0,
				ChangeType = "Absolute",
			},
		},
		ExtractValues =
		{
			{
				ExtractAs = "BaseRangedDamage",
				External = true,
				BaseType = "Projectile",
				BaseName = "RangedWeapon",
				BaseProperty = "DamageLow",
			}
		}
	},

	ArtemisRushTrait =
	{
		InheritFrom = { "ShopTier1Trait" },
		God = "Artemis",
		Icon = "Boon_Artemis_03",
		Slot = "Rush",
		RarityLevels =
		{
			Common =
			{
				MinMultiplier = 1.0,
				MaxMultiplier = 1.0,
			},
			Rare =
			{
				MinMultiplier = 2.0,
				MaxMultiplier = 2.0,
			},
			Epic =
			{
				MinMultiplier = 3.0,
				MaxMultiplier = 3.0,
			}
		},
		AddRush = {
			FunctionName = "ArtemisDash",
		},
		GuaranteedMeleeCrit =
		{
			BaseValue = 1
		},
		PropertyChanges =
		{
			{
				WeaponNames = HeroRushWeapons,
				ProjectileProperty = "DetonateGraphic",
				ChangeValue = "BlinkTrailVerticalB-Artemis",
				ChangeType = "Absolute",
			},
			{
				WeaponNames = HeroRushWeapons,
				EffectName = "DashDamageIncrease",
				EffectProperty = "Active",
				ChangeValue = true,
				ChangeType = "Absolute",
			},
			{
				WeaponNames = HeroRushWeapons,
				EffectName = "DashDamageIncrease",
				EffectProperty = "Duration",
				ChangeValue = 1.0,
				ChangeType = "Add",
				ExtractValue =
				{
					ExtractAs = "TooltipCritDamageDuration",
					DecimalPlaces = 1,
				}
			},
		},
		ExtractValues =
		{
			{
				Key = "GuaranteedMeleeCrit",
				ExtractAs = "TooltipInstance",
			}
		}
	},

	ArtemisCriticalTrait =
	{
		InheritFrom = { "ShopTier2Trait" },
		Icon = "Boon_Artemis_05",
		PropertyChanges =
		{
			{
				UnitProperty = "CritMultiplierAddition",
				BaseValue = 0.5,
				IdenticalMultiplier =
				{
					Value = DuplicateMultiplier,
				},
				ChangeType = "Add",
				ExtractValue =
				{
					ExtractAs = "TooltipCritDamageBonus",
					Format = "Percent",
				}
			},
		}
	},

	CriticalBufferMultiplierTrait =
	{
		Icon = "Boon_Artemis_09",
		InheritFrom = { "ShopTier2Trait" },
		CriticalHealthBufferMultiplier =
		{
			BaseValue = 2,
			SourceIsMultiplier = true,
			IdenticalMultiplier =
			{
				Value = DuplicateMultiplier,
			},
		},
		ExtractValues =
		{
			{
				Key = "CriticalHealthBufferMultiplier",
				ExtractAs = "TooltipDamageBonus",
				Format = "PercentDelta",
			}
		}
	},

	CriticalStunTrait =
	{
		Icon = "Boon_Artemis_05",
		InheritFrom = { "ShopTier2Trait" },
		AddOnDamageWeapons = { "CriticalStunApplier" },
		OnDamageWeaponProperties = { CritOnly = true },
		PropertyChanges =
		{
			{
				WeaponName = "CriticalStunApplier",
				EffectName = "CriticalStun",
				EffectProperty = "Duration",
				BaseValue = 1,
				IdenticalMultiplier =
				{
					Value = DuplicateMultiplier,
				},
				ChangeType = "Add",
				ExtractValue =
				{
					ExtractAs = "TooltipDuration",
				}
			},
		}
	},

	ArtemisShoutTrait =
	{
		InheritFrom = { "ShopTier1Trait" },
		God = "Artemis",
		Slot = "Shout",
		Icon = "Boon_Artemis_04",
		AddShout =
		{
			DisplayName = "ArtemisUpgrade_ShoutWeapon",
			Color = { 64, 224, 208, 255 },
			FunctionName = "ArtemisShout",
			Portrait = "AthenaFull",
		},
		PreEquipWeapons = { "ArtemisShoutWeapon" },
		PropertyChanges =
		{
			{
				WeaponName = "ArtemisShoutWeapon",
				ProjectileProperty = "DamageLow",
				BaseMin = 10,
				BaseMax = 10,
				IdenticalMultiplier =
				{
					Value = DuplicateMultiplier,
				},
				ExtractValue =
				{
					ExtractAs = "TooltipDamage",
				}
			},
			{
				WeaponName = "ArtemisShoutWeapon",
				ProjectileProperty = "DamageHigh",
				DeriveValueFrom = "DamageLow"
			},
		}
	},

	ArtemisBonusProjectileTrait =
	{
		InheritFrom = { "ShopTier2Trait" },
		God = "Artemis",
		Icon = "Boon_Artemis_06",
		PropertyChanges =
		{
			{
				TraitName = "ArtemisRangedTrait",
				WeaponNames = HeroNonPhysicalWeapons,
				WeaponProperty = "NumProjectiles",
				ChangeValue = 1,
				ChangeType = "Add",
				ExtractValue =
				{
					ExtractAs = "TooltipProjectiles",
				}
			},
			{
				TraitName = "ArtemisRangedTrait",
				WeaponNames = HeroNonPhysicalWeapons,
				WeaponProperty = "ProjectileInterval",
				ChangeValue = 0.15,
				ChangeType = "Absolute",
			},
		},
	},

	MoreAmmoTrait =
	{
		InheritFrom = { "ShopTier1Trait" },
		Icon = "Boon_Artemis_07",
		PropertyChanges =
		{
			{
				WeaponNames = HeroNonPhysicalWeapons,
				WeaponProperty = "MaxAmmo",
				BaseValue = 1.0,
				ChangeType = "Add",
				ExtractValue =
				{
					ExtractAs = "TooltipCapacity",
				}
			},
		},

	},

	RoomAmmoTrait =
	{
		InheritFrom = { "ShopTier1Trait" },
		RoomAmmoRestore = 3,
		Icon = "Boon_Artemis_10",
		ExtractValues =
		{
			{
				Key = "RoomAmmoRestore",
				ExtractAs = "TooltipAmmo",
			}
		}
	},

	AmmoReclaimTrait =
	{
		InheritFrom = { "ShopTier1Trait" },
		Icon = "Boon_Artemis_10",

		AmmoReclaimTimeDivisor =
		{
			BaseValue = 4,
			IdenticalMultiplier =
			{
				Value = DuplicateMultiplier,
			},
		},
		ExtractValues =
		{
			{
				Key = "AmmoReclaimTimeDivisor",
				ExtractAs = "TooltipAmmo",
				Format = "AmmoDelayDivisor",
				DecimalPlaces = 2,
			}
		}
	},

	CritBonusTrait =
	{
		InheritFrom = { "ShopTier1Trait" },
		Icon = "Boon_Artemis_08",
		PropertyChanges =
		{
			{
				UnitProperty = "CritAddition",
				BaseValue = 0.1,
				ChangeType = "Add",
				IdenticalMultiplier =
				{
					Value = DuplicateMultiplier,
				},
				ExtractValue =
				{
					ExtractAs = "TooltipCritBonus",
					Format = "Percent",
				}
			},
		}
	},

	ArtemisSupportingFireTrait =
	{
		InheritFrom = { "ShopTier3Trait" },
		Icon = "Boon_Artemis_12",
		AddOnDamageWeapons = {"ArtemisLegendary"},
		OnDamageWeaponProperties = { FirstHitOnly = true },
		LegalOnDamageWeapons = HeroPrimarySecondaryWeapons,
		AddOnFireWeapons = { "ArtemisLegendary" },
		LegalOnFireWeapons = HeroNonPhysicalWeapons,
		RequiredFalseTrait = "ArtemisSupportingFireTrait",
		PropertyChanges =
		{
			{
				WeaponName = "ArtemisLegendary",
				ProjectileProperty = "DamageLow",
				BaseMin = 15,
				BaseMax = 15,
				DepthMult = DepthDamageMultiplier,
				AutoRamp = true,
				ExtractValue =
				{
					ExtractAs = "TooltipDamage",
				}
			},
			{
				WeaponName = "ArtemisLegendary",
				ProjectileProperty = "DamageHigh",
				DeriveValueFrom = "DamageLow",
			},
		},
	},
	-- Aphrodite
	AphroditeDurationTrait =
	{
		InheritFrom = { "ShopTier2Trait" },
		God = "Aphrodite",
		Icon = "Boon_Aphrodite_05",
		PreEquipWeapons = { "AphroditeShoutWeapon", "AreaWeakenAphrodite" },
		PropertyChanges =
		{
			{
				WeaponNames = HeroPhysicalWeapons,
				EffectName = "ReduceDamageOutput",
				EffectProperty = "Duration",
				ChangeValue = 5,
				IdenticalMultiplier =
				{
					Value = DuplicateMultiplier,
				},
				ChangeType = "Add",
				ExtractValue =
				{
					ExtractAs = "TooltipDuration",
				},
				DeriveSource = "DeriveSource",
			},
			{
				TraitName = "AphroditeRangedTrait",
				WeaponNames = HeroNonPhysicalWeapons,
				EffectName = "ReduceDamageOutput",
				EffectProperty = "Duration",
				DeriveValueFrom = "DeriveSource",
			},
			{
				WeaponNames = { "AphroditeShoutWeapon", "AreaWeakenAphrodite" },
				EffectName = "ReduceDamageOutput",
				EffectProperty = "Duration",
				DeriveValueFrom = "DeriveSource",
			},
			{
				WeaponNames = HeroPhysicalWeapons,
				EffectName = "IncreaseDamageTaken",
				EffectProperty = "Duration",
				DeriveValueFrom = "DeriveSource",
			},
			{
				WeaponNames = HeroNonPhysicalWeapons,
				EffectName = "IncreaseDamageTaken",
				EffectProperty = "Duration",
				DeriveValueFrom = "DeriveSource",
			},
			{
				WeaponNames = { "AphroditeShoutWeapon", "AreaWeakenAphrodite" },
				EffectName = "IncreaseDamageTaken",
				EffectProperty = "Duration",
				DeriveValueFrom = "DeriveSource",
			},
			{
				TraitName = "AphroditeRushTrait",
				WeaponNames = HeroRushWeapons,
				EffectName = "IncreaseDamageTaken",
				EffectProperty = "Duration",
				DeriveValueFrom = "DeriveSource",
			},
			{
				TraitName = "AphroditeRushTrait",
				WeaponNames = HeroRushWeapons,
				EffectName = "ReduceDamageOutput",
				EffectProperty = "Duration",
				DeriveValueFrom = "DeriveSource",
			},
			{
				TraitName = "AphroditeSecondaryTrait",
				WeaponNames = HeroSecondaryWeapons,
				EffectName = "IncreaseDamageTaken",
				EffectProperty = "Duration",
				DeriveValueFrom = "DeriveSource",
			},
			{
				TraitName = "AphroditeSecondaryTrait",
				WeaponNames = HeroSecondaryWeapons,
				EffectName = "ReduceDamageOutput",
				EffectProperty = "Duration",
				DeriveValueFrom = "DeriveSource",
			},
		},
		EnemyPropertyChanges =
		{
			{
				TraitName = "AphroditeDeathTrait",
				WeaponNames = {"DeathAreaWeakenAphrodite"},
				EffectName = "IncreaseDamageTaken",
				EffectProperty = "Duration",
				DeriveValueFrom = "DeriveSource",
			},
			{
				TraitName = "AphroditeDeathTrait",
				WeaponNames = {"DeathAreaWeakenAphrodite"},
				EffectName = "ReduceDamageOutput",
				EffectProperty = "Duration",
				DeriveValueFrom = "DeriveSource",
			},
		}
	},

	AphroditeWeaponTrait =
	{
		InheritFrom = { "ShopTier1Trait" },
		God = "Aphrodite",
		Slot = "Melee",
		Icon = "Boon_Aphrodite_01",
		PropertyChanges =
		{
			{
				WeaponNames = HeroPhysicalWeapons,
				ProjectileProperty = "DamageLow",
				BaseMin = 1.50,
				BaseMax = 1.50,
				SourceIsMultiplier = true,
				ChangeType="MultiplyBase",
				DepthMult = DepthDamageMultiplier,
				IdenticalMultiplier =
				{
					Value = DuplicateMultiplier,
				},
				ExtractValue =
				{
					ExtractAs = "TooltipDamage",
					Format = "PercentDelta"
				}
			},
			{
				WeaponNames = HeroPhysicalWeapons,
				ProjectileProperty = "DamageHigh",
				DeriveValueFrom = "DamageLow",
			},

			{
				WeaponNames = HeroPhysicalWeapons,
				EffectName = "ReduceDamageOutput",
				EffectProperty = "Active",
				ChangeValue = true,
			},
			{
				WeaponNames = HeroPhysicalWeapons,
				ProjectileProperty = "DetonateChildGraphics",
				ChangeValue = "Cone180Athena",
				ChangeType = "Add",
			},
			{
				WeaponName = "SwordWeapon",
				WeaponProperty = "FireFx",
				ChangeValue = "SwordSwipeAFlipped-Aphrodite",
				ChangeType = "Absolute",
				ExcludeLinked = true,
			},
			{
				WeaponName = "SwordWeapon2",
				WeaponProperty = "FireFx",
				ChangeValue = "SwordSwipeB-Aphrodite",
				ChangeType = "Absolute",
				ExcludeLinked = true,
			},
			{
				WeaponName = "SwordWeapon3",
				WeaponProperty = "FireFx",
				ChangeValue = "SwordSwipeC-Aphrodite",
				ChangeType = "Absolute",
				ExcludeLinked = true,
			},
			{
				WeaponName = "SwordWeaponDash",
				WeaponProperty = "FireFx",
				ChangeValue = "SwordSwipeC-Aphrodite",
				ChangeType = "Absolute",
				ExcludeLinked = true,
			},
			{
				WeaponName = "SwordWeapon",
				ProjectileProperty = "StartFx",
				ChangeValue = "SwordSwipeA-Emitter-Aphrodite",
				ChangeType = "Absolute",
				ExcludeLinked = true,
			},
			{
				WeaponName = "SwordWeapon2",
				ProjectileProperty = "StartFx",
				ChangeValue = "SwordSwipeA-Emitter-Aphrodite",
				ChangeType = "Absolute",
				ExcludeLinked = true,
			},
			{
				WeaponName = "SwordWeapon3",
				ProjectileProperty = "StartFx",
				ChangeValue = "SwordSwipeC-Emitter-Aphrodite",
				ChangeType = "Absolute",
				ExcludeLinked = true,
			},

			{
				WeaponName = "SwordWeapon3",
				WeaponProperty = "ChargeFx",
				ChangeValue = "ChargeAttack-Aphrodite",
				ChangeType = "Absolute",
				ExcludeLinked = true,
			},

			{
				WeaponName = "SwordWeaponDash",
				ProjectileProperty = "StartFx",
				ChangeValue = "SwordSwipeC-Emitter-Aphrodite",
				ChangeType = "Absolute",
				ExcludeLinked = true,
			},

			{
				WeaponName = "SwordWeaponDash",
				WeaponProperty = "ChargeFx",
				ChangeValue = "ChargeAttack-Aphrodite",
				ChangeType = "Absolute",
				ExcludeLinked = true,
			},

			{
				WeaponName = "SpearWeapon",
				ProjectileProperty = "Graphic",
				ChangeValue = "SpearThrustProjectile-Aphrodite",
				ChangeType = "Absolute",
				ExcludeLinked = true,
			},
			{
				WeaponName = "SpearWeapon2",
				ProjectileProperty = "Graphic",
				ChangeValue = "SpearThrustProjectile-Aphrodite",
				ChangeType = "Absolute",
				ExcludeLinked = true,
			},
			{
				WeaponName = "SpearWeapon3",
				ProjectileProperty = "Graphic",
				ChangeValue = "SpearThrustProjectile-Aphrodite",
				ChangeType = "Absolute",
				ExcludeLinked = true,
			},
			{
				WeaponName = "SpearWeaponDash",
				ProjectileProperty = "Graphic",
				ChangeValue = "SpearThrustProjectile-Aphrodite",
				ChangeType = "Absolute",
				ExcludeLinked = true,
			},

			{
				WeaponName = "SpearWeaponSpin",
				ProjectileProperty = "DetonateGraphic",
				ChangeValue = "SpearSwipe360-Aphrodite",
				ChangeType = "Absolute",
				ExcludeLinked = true,
			},

			{
				WeaponName = "SpearWeaponSpin2",
				ProjectileProperty = "DetonateGraphic",
				ChangeValue = "SpearSwipe360-Aphrodite",
				ChangeType = "Absolute",
				ExcludeLinked = true,
			},

			{
				WeaponName = "SpearWeaponSpin3",
				ProjectileProperty = "DetonateGraphic",
				ChangeValue = "SpearSwipe360-Aphrodite",
				ChangeType = "Absolute",
				ExcludeLinked = true,
			},

			{
				WeaponName = "BowWeapon",
				ProjectileProperty = "Graphic",
				ChangeValue = "BowWeaponArrow-Aphrodite",
				ChangeType = "Absolute",
				ExcludeLinked = true,
			},
			{
				WeaponName = "BowWeapon",
				WeaponProperty = "ChargeStartFx",
				ChangeValue = "BowCharge-Aphrodite",
				ChangeType = "Absolute",
				ExcludeLinked = true,
			},
			{
				WeaponName = "BowWeaponDash",
				ProjectileProperty = "Graphic",
				ChangeValue = "BowWeaponArrow-Aphrodite",
				ChangeType = "Absolute",
				ExcludeLinked = true,
			},
			{
				WeaponName = "BowWeaponDash",
				WeaponProperty = "ChargeStartFx",
				ChangeValue = "BowChargeFast-Aphrodite",
				ChangeType = "Absolute",
				ExcludeLinked = true,
			},

			{
				WeaponName = "ShieldWeapon",
				ProjectileProperty = "DetonateGraphic",
				ChangeValue = "ShieldSwipe-Aphrodite",
				ChangeType = "Absolute",
				ExcludeLinked = true,
			},
			{
				WeaponName = "ShieldWeaponDash",
				ProjectileProperty = "DetonateGraphic",
				ChangeValue = "ShieldSwipe-Aphrodite",
				ChangeType = "Absolute",
				ExcludeLinked = true,
			},

			{
				WeaponName = "ShieldWeaponRush",
				WeaponProperty = "ChargeStartFx",
				ChangeValue = "ShieldCharge-Aphrodite",
				ChangeType = "Absolute",
				ExcludeLinked = true,
			},

			{
				WeaponName = "ShieldWeaponRush",
				ProjectileProperty = "Graphic",
				ChangeValue = "ShieldRush3D-Aphrodite",
				ChangeType = "Absolute",
				ExcludeLinked = true,
			},

			{
				WeaponName = "ShieldWeaponRush",
				ProjectileProperty = "DissipateGraphic",
				ChangeValue = "ShieldRush3D-Out-Aphrodite",
				ChangeType = "Absolute",
				ExcludeLinked = true,
			},
		}
	},

	AphroditeSecondaryTrait =
	{
		InheritFrom = { "ShopTier1Trait" },
		God = "Aphrodite",
		Slot = "Secondary",
		Icon = "Boon_Aphrodite_04",
		PropertyChanges =
		{
			{
				WeaponNames = HeroSecondaryWeapons,
				ProjectileProperty = "DamageLow",
				BaseMin = 1.75,
				BaseMax = 1.75,
				SourceIsMultiplier = true,
				ChangeType="MultiplyBase",
				DepthMult = DepthDamageMultiplier,
				IdenticalMultiplier =
				{
					Value = DuplicateMultiplier,
				},
				ExtractValue =
				{
					ExtractAs = "TooltipDamage",
					Format = "PercentDelta"
				}
			},
			{
				WeaponNames = HeroSecondaryWeapons,
				ProjectileProperty = "DamageHigh",
				DeriveValueFrom = "DamageLow",
			},

			{
				WeaponNames = HeroSecondaryWeapons,
				EffectName = "ReduceDamageOutput",
				EffectProperty = "Active",
				ChangeValue = true,
			},

			{
				WeaponName = "SwordParry",
				ProjectileProperty = "DetonateGraphic",
				ChangeValue = "RadialNovaSwordParry-Aphrodite",
				ChangeType = "Absolute",
				ExcludeLinked = true,
			},

			{
				WeaponName = "SpearWeaponThrow",
				ProjectileProperty = "Graphic",
				ChangeValue = "SpearThrowProjectile-Aphrodite",
				ChangeType = "Absolute",
				ExcludeLinked = true,
			},

			{
				WeaponName = "SpearWeaponThrowReturn",
				ProjectileProperty = "Graphic",
				ChangeValue = "SpearThrowProjectile-Aphrodite",
				ChangeType = "Absolute",
				ExcludeLinked = true,
			},

			{
				WeaponName = "SpearWeaponThrow",
				ProjectileProperty = "StartFx",
				ChangeValue = "AphroditeSpearThrowStartFx",
				ChangeType = "Absolute",
				ExcludeLinked = true,
			},

			{
				WeaponName = "BowSplitShot",
				ProjectileProperty = "Graphic",
				ChangeValue = "BowWeaponArrow-Aphrodite",
				ChangeType = "Absolute",
				ExcludeLinked = true,
			},

			{
				WeaponName = "BowSplitShot",
				WeaponProperty = "ChargeStartFx",
				ChangeValue = "BowCharge-Aphrodite",
				ChangeType = "Absolute",
				ExcludeLinked = true,
			},

			{
				WeaponName = "ShieldThrow",
				ProjectileProperty = "DetonateGraphic",
				ChangeValue = "ShieldSwipe-Aphrodite",
				ChangeType = "Absolute",
				ExcludeLinked = true,
			},

			{
				WeaponName = "ShieldThrow",
				WeaponProperty = "ChargeStartFx",
				ChangeValue = "ShieldCharge-Aphrodite",
				ChangeType = "Absolute",
				ExcludeLinked = true,
			},

			{
				WeaponName = "ShieldThrow",
				ProjectileProperty = "Graphic",
				ChangeValue = "ProjectileShield-Aphrodite",
				ChangeType = "Absolute",
				ExcludeLinked = true,
			},
		}
	},

	AphroditeRangedTrait =
	{
		InheritFrom = { "ShopTier1Trait" },
		God = "Aphrodite",
		Icon = "Boon_Aphrodite_02",
		Slot = "Ranged",
		PropertyChanges =
		{
			{
				WeaponNames = HeroNonPhysicalWeapons,
				WeaponProperty = "Projectile",
				ChangeValue = "AphroditeProjectile",
				ChangeType = "Absolute",
			},

			{
				WeaponNames = HeroNonPhysicalWeapons,
				WeaponProperty = "NumProjectiles",
				ChangeValue = 6,
				ChangeType = "Absolute",
				ExtractValue =
				{
					ExtractAs = "TooltipProjectiles",
				}
			},

			{
				WeaponNames = HeroNonPhysicalWeapons,
				WeaponProperty = "ProjectileSpacing",
				ChangeValue = 0,
				ChangeType = "Absolute",
			},

			{
				WeaponNames = HeroNonPhysicalWeapons,
				WeaponProperty = "ProjectileAngleOffset",
				ChangeValue = 25,
				ChangeType = "Absolute",
			},
			{
				WeaponNames = HeroNonPhysicalWeapons,
				EffectName = "ReduceDamageOutput",
				EffectProperty = "Active",
				ChangeValue = true,
			},
			{
				WeaponNames = HeroNonPhysicalWeapons,
				WeaponProperty = "AutoLockRange",
				ChangeValue = 290,
				ChangeType = "Absolute",
			},
			{
				WeaponNames = HeroNonPhysicalWeapons,
				ProjectileProperty = "DetonateChildGraphics",
				ChangeValue = "Cone180Athena",
				ChangeType = "Add",
			},

			{
				WeaponNames = HeroNonPhysicalWeapons,
				WeaponProperty = "FireFx",
				ChangeValue = "ProjectileFireRing-Aphrodite",
				ChangeType = "Absolute",
			},
			{
				WeaponNames = HeroNonPhysicalWeapons,
				ProjectileProperty = "DamageLow",
				BaseMin = 15,
				BaseMax = 15,
				DepthMult = DepthDamageMultiplier,
				IdenticalMultiplier =
				{
					Value = DuplicateMultiplier,
				},
				ExtractValue =
				{
					ExtractAs = "TooltipDamage",
				}
			},
			{
				WeaponNames = HeroNonPhysicalWeapons,
				ProjectileProperty = "DamageHigh",
				DeriveValueFrom = "DamageLow"
			},
		},
		ExtractValues =
		{
			{
				ExtractAs = "BaseRangedDamage",
				External = true,
				BaseType = "Projectile",
				BaseName = "RangedWeapon",
				BaseProperty = "DamageLow",
			}
		}
	},

	AphroditeRushTrait =
	{
		InheritFrom = { "ShopTier1Trait" },
		God = "Aphrodite",
		Slot = "Rush",
		Icon = "Boon_Aphrodite_03",

		PropertyChanges =
		{
			{
				WeaponNames = HeroRushWeapons,
				ProjectileProperty = "DamageLow",
				BaseMin = 15,
				BaseMax = 19,
				DepthMult = DepthDamageMultiplier,
				IdenticalMultiplier =
				{
					Value = DuplicateMultiplier,
				},
				ExtractValue =
				{
					ExtractAs = "TooltipDamage",
				}
			},
			{
				WeaponNames = HeroRushWeapons,
				ProjectileProperty = "DamageHigh",
				DeriveValueFrom = "DamageLow"
			},
			{
				WeaponNames = HeroRushWeapons,
				WeaponProperty = "BlinkDetonateAtOrigin",
				ChangeValue = true,
				ChangeType = "Absolute",
			},
			{
				WeaponNames = HeroRushWeapons,
				WeaponProperty = "BlinkDetonateAtEndpoint",
				ChangeValue = true,
				ChangeType = "Absolute",
			},
			{
				WeaponNames = HeroRushWeapons,
				WeaponProperty = "BlinkDetonateAtEndpointDelay",
				ChangeValue = 0.1,
				ChangeType = "Absolute",
			},
			{
				WeaponNames = HeroRushWeapons,
				ProjectileProperty = "DetonateGraphic",
				ChangeValue = "AphroditeHeartDash",
				ChangeType = "Absolute",
			},
			{
				WeaponNames = HeroRushWeapons,
				EffectName = "ReduceDamageOutput",
				EffectProperty = "Active",
				ChangeValue = true,
			},
			{
				WeaponNames = HeroRushWeapons,
				WeaponProperty = "FireFx",
				ChangeValue = "BlinkTrailVerticalB-Aphrodite",
				ChangeType = "Absolute",
			},
			{
				WeaponNames = HeroRushWeapons,
				ProjectileProperty = "ImpactSound",
				ChangeValue = "/SFX/Player Sounds/AphroditeLoveImpact",
				ChangeType = "Absolute",
			},
			{
				WeaponNames = HeroRushWeapons,
				ProjectileProperty = "DamageRadius",
				ChangeValue = 250,
				ChangeType = "Absolute",
			},
		},
	},

	AphroditeShoutTrait =
	{
		InheritFrom = { "ShopTier1Trait" },
		God = "Aphrodite",
		Slot = "Shout",
		Icon = "Boon_Aphrodite_04",
		AddShout =
		{
			DisplayName = "AphroditeUpgrade_ShoutWeapon",
			Color = { 255, 192, 203, 255 },
			FunctionName = "AphroditeShout",
			Portrait = "AthenaFull",
		},
		PreEquipWeapons = { "AphroditeShoutWeapon" },
		PropertyChanges =
		{
			{
				WeaponName = "AphroditeShoutWeapon",
				ProjectileProperty = "DamageLow",
				BaseMin = 50,
				BaseMax = 70,
				IdenticalMultiplier =
				{
					Value = DuplicateMultiplier,
				},
				ExtractValue =
				{
					ExtractAs = "TooltipDamage",
				}
			},
			{
				WeaponName = "AphroditeShoutWeapon",
				ProjectileProperty = "DamageHigh",
				DeriveValueFrom = "DamageLow"
			},
		}
	},

	AphroditeWeakenTrait =
	{
		God = "Aphrodite",
		InheritFrom = {"ShopTier2Trait"},
		PreEquipWeapons = {"AphroditeShoutWeapon", "AreaWeakenAphrodite"},
		Icon = "Boon_Aphrodite_06",
		PropertyChanges =
		{
			{
				TraitName = "AphroditeWeaponTrait",
				WeaponNames = HeroPhysicalWeapons,
				EffectName = "IncreaseDamageTaken",
				EffectProperty = "Active",
				ChangeValue = true,
			},
			{
				TraitName = "AphroditeRangedTrait",
				WeaponNames = HeroNonPhysicalWeapons,
				EffectName = "IncreaseDamageTaken",
				EffectProperty = "Active",
				ChangeValue = true,
			},
			{
				WeaponNames = {"AphroditeShoutWeapon", "AreaWeakenAphrodite"},
				EffectName = "IncreaseDamageTaken",
				EffectProperty = "Active",
				ChangeValue = true,
			},
			{
				WeaponNames = HeroPhysicalWeapons,
				EffectName = "IncreaseDamageTaken",
				EffectProperty = "Modifier",
				BaseMin = 0.3,
				BaseMax = 0.5,
				IdenticalMultiplier =
				{
					Value = DuplicateMultiplier,
				},
				ExtractValue =
				{
					ExtractAs = "TooltipDamage",
					Format = "Percent",
				},
				ChangeType = "Add",
				DeriveSource = "DeriveSource"
			},
			{
				WeaponNames = HeroNonPhysicalWeapons,
				EffectName = "IncreaseDamageTaken",
				EffectProperty = "Modifier",
				DeriveValueFrom = "DeriveSource",
			},
			{
				WeaponNames = {"AphroditeShoutWeapon", "AreaWeakenAphrodite"},
				EffectName = "IncreaseDamageTaken",
				EffectProperty = "Modifier",
				DeriveValueFrom = "DeriveSource",
			},
			{
				TraitName = "AphroditeRushTrait",
				WeaponNames = HeroRushWeapons,
				EffectName = "IncreaseDamageTaken",
				EffectProperty = "Active",
				ChangeValue = true,
			},
			{
				TraitName = "AphroditeRushTrait",
				WeaponNames = HeroRushWeapons,
				EffectName = "IncreaseDamageTaken",
				EffectProperty = "Modifier",
				DeriveValueFrom = "DeriveSource",
			},
			{
				TraitName = "AphroditeSecondaryTrait",
				WeaponNames = HeroSecondaryWeapons,
				EffectName = "IncreaseDamageTaken",
				EffectProperty = "Active",
				ChangeValue = true,
			},
			{
				TraitName = "AphroditeSecondaryTrait",
				WeaponNames = HeroSecondaryWeapons,
				EffectName = "IncreaseDamageTaken",
				EffectProperty = "Modifier",
				DeriveValueFrom = "DeriveSource",
			},
		},
		EnemyPropertyChanges =
		{
			{
				TraitName = "AphroditeDeathTrait",
				WeaponNames = {"DeathAreaWeakenAphrodite"},
				EffectName = "IncreaseDamageTaken",
				EffectProperty = "Active",
				ChangeValue = true,
			},
			{
				TraitName = "AphroditeDeathTrait",
				WeaponNames = {"DeathAreaWeakenAphrodite"},
				EffectName = "IncreaseDamageTaken",
				EffectProperty = "Modifier",
				DeriveValueFrom = "DeriveSource",
			},
		}
	},

	AphroditeRetaliateTrait =
	{
		God = "Aphrodite",
		InheritFrom = { "ShopTier1Trait" },
		AddOnHitWeapons = { "AreaWeakenAphrodite" },
		Icon = "Boon_Aphrodite_09",
		PropertyChanges =
		{
			{
				WeaponName = "AreaWeakenAphrodite",
				ProjectileProperty = "DamageLow",
				BaseMin = 10,
				BaseMax = 15,
				DepthMult = DepthDamageMultiplier,
				IdenticalMultiplier =
				{
					Value = DuplicateMultiplier,
				},
				ExtractValue =
				{
					ExtractAs = "TooltipDamage",
				}
			},
			{
				WeaponName = "AreaWeakenAphrodite",
				ProjectileProperty = "DamageHigh",
				DeriveValueFrom = "DamageLow",
			},
		},
	},

	AphroditeDeathTrait =
	{
		InheritFrom = { "ShopTier1Trait" },
		Icon = "Boon_Aphrodite_08",
		EnemyPropertyChanges =
		{
			{
				WeaponName = "DeathAreaWeakenAphrodite",
				ProjectileProperty = "DamageLow",
				BaseMin = 10,
				BaseMax = 15,
				DepthMult = DepthDamageMultiplier,
				IdenticalMultiplier =
				{
					Value = DuplicateMultiplier,
				},
				ExtractValue =
				{
					ExtractAs = "TooltipDamage",
				}
			},
			{
				WeaponName = "DeathAreaWeakenAphrodite",
				ProjectileProperty = "DamageHigh",
				DeriveValueFrom = "DamageLow",
			},
		},
		AddEnemyOnDeathWeapons =
		{
			{
				Weapon = "DeathAreaWeakenAphrodite"
			}
		},
	},

	ProximityArmorTrait =
	{
		Icon = "Boon_Aphrodite_07",
		InheritFrom = { "ShopTier1Trait" },
		PropertyChanges =
		{
			{
				UnitProperty = "ProximityDamageTakenMultiplier",
				BaseMin = 0.75,
				BaseMax = 0.85,
				SourceIsMultiplier = true,
				IdenticalMultiplier =
				{
					Value = DuplicateMultiplier,
				},
				ChangeType = "MultiplyBase",
				ExtractValue =
				{
					ExtractAs = "TooltipDamageReduction",
					Format = "NegativePercentDelta",
				}
			},
			{
				UnitProperty = "ProximityThreshold",
				ChangeValue = 400,
				ChangeType = "Absolute",
			},
		},
	},

	CharmTrait =
	{
		Icon = "Boon_Aphrodite_10",
		RequiredFalseTrait = "CharmTrait",
		God = "Aphrodite",
		InheritFrom = { "ShopTier3Trait" },
		AddOnEffectWeapons =
		{
			EffectName = "ReduceDamageOutput",
			Weapon = "AphroditeCharmWeapon",
			AffectChance = 0.1,
			IgnoreEnemies = { "Harpy", "HydraHead" },
		},
		PropertyChanges =
		{
			{
				WeaponName = "AphroditeCharmWeapon",
				EffectName = "Charm",
				EffectProperty = "Duration",
				ChangeValue = 5,
				ChangeType = "Add",
				ExtractValue =
				{
					ExtractAs = "TooltipDuration",
				},
				DeriveTarget = "DurationTarget"
			},
			{
				WeaponName = "AphroditeCharmWeapon",
				EffectName = "CharmBerserk",
				EffectProperty = "Duration",
				DeriveValueFrom = "DurationTarget"
			},
			{
				WeaponName = "AphroditeCharmWeapon",
				EffectName = "CharmBerserk",
				EffectProperty = "Modifier",
				ChangeValue = 5,
				ChangeType = "Multiply",
			},
		}
	},

	-- Ares
	AresWeaponTrait =
	{
		Icon = "Boon_Ares_01",
		InheritFrom = { "ShopTier1Trait" },
		God = "Ares",
		Slot = "Melee",
		PropertyChanges =
		{
			{
				WeaponNames = HeroPhysicalWeapons,
				EffectName = "DelayedDamage",
				EffectProperty = "Active",
				ChangeValue = true,
			},
			{
				WeaponNames = HeroPhysicalWeapons,
				EffectName = "DelayedDamage",
				EffectProperty = "Amount",
				BaseMin = 40,
				BaseMax = 40,
				DepthMult = DepthDamageMultiplier,
				IdenticalMultiplier =
				{
					Value = DuplicateMultiplier,
				},
				ExtractValue =
				{
					ExtractAs = "TooltipDamage",
				}
			},

			{
				WeaponName = "SwordWeapon",
				WeaponProperty = "FireFx",
				ChangeValue = "SwordSwipeAFlipped-Ares",
				ChangeType = "Absolute",
				ExcludeLinked = true,
			},
			{
				WeaponName = "SwordWeapon2",
				WeaponProperty = "FireFx",
				ChangeValue = "SwordSwipeB-Ares",
				ChangeType = "Absolute",
				ExcludeLinked = true,
			},
			{
				WeaponName = "SwordWeapon3",
				WeaponProperty = "FireFx",
				ChangeValue = "SwordSwipeC-Ares",
				ChangeType = "Absolute",
				ExcludeLinked = true,
			},
			{
				WeaponName = "SwordWeaponDash",
				WeaponProperty = "FireFx",
				ChangeValue = "SwordSwipeC-Ares",
				ChangeType = "Absolute",
				ExcludeLinked = true,
			},
			{
				WeaponName = "SwordWeapon",
				ProjectileProperty = "StartFx",
				ChangeValue = "SwordSwipe-Ares",
				ChangeType = "Absolute",
				ExcludeLinked = true,
			},
			{
				WeaponName = "SwordWeapon2",
				ProjectileProperty = "StartFx",
				ChangeValue = "null",
				ChangeType = "Absolute",
				ExcludeLinked = true,
			},
			{
				WeaponName = "SwordWeapon3",
				ProjectileProperty = "StartFx",
				ChangeValue = "null",
				ChangeType = "Absolute",
				ExcludeLinked = true,
			},
			{
				WeaponName = "SwordWeapon3",
				WeaponProperty = "ChargeFx",
				ChangeValue = "ChargeAttack-Ares",
				ChangeType = "Absolute",
				ExcludeLinked = true,
			},
			{
				WeaponName = "SwordWeaponDash",
				ProjectileProperty = "StartFx",
				ChangeValue = "null",
				ChangeType = "Absolute",
				ExcludeLinked = true,
			},
			{
				WeaponName = "SwordWeaponDash",
				WeaponProperty = "ChargeFx",
				ChangeValue = "ChargeAttack-Ares",
				ChangeType = "Absolute",
				ExcludeLinked = true,
			},

			{
				WeaponName = "SpearWeapon",
				ProjectileProperty = "Graphic",
				ChangeValue = "SpearThrustProjectile-Ares",
				ChangeType = "Absolute",
				ExcludeLinked = true,
			},
			{
				WeaponName = "SpearWeapon2",
				ProjectileProperty = "Graphic",
				ChangeValue = "SpearThrustProjectile-Ares",
				ChangeType = "Absolute",
				ExcludeLinked = true,
			},
			{
				WeaponName = "SpearWeapon3",
				ProjectileProperty = "Graphic",
				ChangeValue = "SpearThrustProjectile-Ares",
				ChangeType = "Absolute",
				ExcludeLinked = true,
			},
			{
				WeaponName = "SpearWeaponDash",
				ProjectileProperty = "Graphic",
				ChangeValue = "SpearThrustProjectile-Ares",
				ChangeType = "Absolute",
				ExcludeLinked = true,
			},

			{
				WeaponName = "SpearWeaponSpin",
				ProjectileProperty = "DetonateGraphic",
				ChangeValue = "SpearSwipe360-Ares",
				ChangeType = "Absolute",
				ExcludeLinked = true,
			},

			{
				WeaponName = "SpearWeaponSpin2",
				ProjectileProperty = "DetonateGraphic",
				ChangeValue = "SpearSwipe360-Ares",
				ChangeType = "Absolute",
				ExcludeLinked = true,
			},

			{
				WeaponName = "SpearWeaponSpin3",
				ProjectileProperty = "DetonateGraphic",
				ChangeValue = "SpearSwipe360-Ares",
				ChangeType = "Absolute",
				ExcludeLinked = true,
			},

			{
				WeaponName = "BowWeapon",
				ProjectileProperty = "Graphic",
				ChangeValue = "BowWeaponArrow-Ares",
				ChangeType = "Absolute",
				ExcludeLinked = true,
			},

			{
				WeaponName = "BowWeapon",
				WeaponProperty = "ChargeStartFx",
				ChangeValue = "BowCharge-Ares",
				ChangeType = "Absolute",
				ExcludeLinked = true,
			},

			{
				WeaponName = "BowWeaponDash",
				ProjectileProperty = "Graphic",
				ChangeValue = "BowWeaponArrow-Ares",
				ChangeType = "Absolute",
				ExcludeLinked = true,
			},

			{
				WeaponName = "BowWeaponDash",
				WeaponProperty = "ChargeStartFx",
				ChangeValue = "BowChargeFast-Ares",
				ChangeType = "Absolute",
				ExcludeLinked = true,
			},

			{
				WeaponName = "ShieldWeapon",
				ProjectileProperty = "DetonateGraphic",
				ChangeValue = "ShieldSwipe-Ares",
				ChangeType = "Absolute",
				ExcludeLinked = true,
			},
			{
				WeaponName = "ShieldWeaponDash",
				ProjectileProperty = "DetonateGraphic",
				ChangeValue = "ShieldSwipe-Ares",
				ChangeType = "Absolute",
				ExcludeLinked = true,
			},

			{
				WeaponName = "ShieldWeaponRush",
				WeaponProperty = "ChargeStartFx",
				ChangeValue = "ShieldCharge-Ares",
				ChangeType = "Absolute",
				ExcludeLinked = true,
			},

			{
				WeaponName = "ShieldWeaponRush",
				ProjectileProperty = "Graphic",
				ChangeValue = "ShieldRush3D-Ares",
				ChangeType = "Absolute",
				ExcludeLinked = true,
			},

			{
				WeaponName = "ShieldWeaponRush",
				ProjectileProperty = "DissipateGraphic",
				ChangeValue = "ShieldRush3D-Out-Ares",
				ChangeType = "Absolute",
				ExcludeLinked = true,
			},
		},
	},

	AresSecondaryTrait =
	{
		Icon = "Boon_Ares_04",
		InheritFrom = { "ShopTier1Trait" },
		God = "Ares",
		Slot = "Secondary",
		PropertyChanges =
		{
			{
				WeaponNames = HeroSecondaryWeapons,
				EffectName = "DelayedDamage",
				EffectProperty = "Active",
				ChangeValue = true,
			},
			{
				WeaponNames = HeroSecondaryWeapons,
				EffectName = "DelayedDamage",
				EffectProperty = "Amount",
				BaseMin = 20,
				BaseMax = 20,
				DepthMult = DepthDamageMultiplier,
				IdenticalMultiplier =
				{
					Value = DuplicateMultiplier,
				},
				ExtractValue =
				{
					ExtractAs = "TooltipDamage",
				}
			},

			{
				WeaponName = "SwordParry",
				WeaponProperty = "FireFx",
				ChangeValue = "null",
				ChangeType = "Absolute",
				ExcludeLinked = true,
			},
			{
				WeaponName = "SwordParry",
				ProjectileProperty = "StartFx",
				ChangeValue = "null",
				ChangeType = "Absolute",
				ExcludeLinked = true,
			},

			{
				WeaponName = "SwordParry",
				ProjectileProperty = "DetonateGraphic",
				ChangeValue = "RadialNovaSwordParry-Ares",
				ChangeType = "Absolute",
				ExcludeLinked = true,
			},

			{
				WeaponName = "SpearWeaponThrow",
				ProjectileProperty = "Graphic",
				ChangeValue = "SpearThrowProjectile-Ares",
				ChangeType = "Absolute",
				ExcludeLinked = true,
			},

			{
				WeaponName = "SpearWeaponThrow",
				ProjectileProperty = "StartFx",
				ChangeValue = "AresSpearThrowStartFx",
				ChangeType = "Absolute",
				ExcludeLinked = true,
			},

			{
				WeaponName = "SpearWeaponThrowReturn",
				ProjectileProperty = "Graphic",
				ChangeValue = "SpearThrowProjectile-Ares",
				ChangeType = "Absolute",
				ExcludeLinked = true,
			},

			{
				WeaponName = "BowSplitShot",
				ProjectileProperty = "Graphic",
				ChangeValue = "BowWeaponArrow-Ares",
				ChangeType = "Absolute",
				ExcludeLinked = true,
			},

			{
				WeaponName = "BowSplitShot",
				WeaponProperty = "ChargeStartFx",
				ChangeValue = "BowCharge-Ares",
				ChangeType = "Absolute",
				ExcludeLinked = true,
			},

			{
				WeaponName = "ShieldThrow",
				ProjectileProperty = "DetonateGraphic",
				ChangeValue = "ShieldSwipe-Ares",
				ChangeType = "Absolute",
				ExcludeLinked = true,
			},

			{
				WeaponName = "ShieldThrow",
				WeaponProperty = "ChargeStartFx",
				ChangeValue = "ShieldCharge-Ares",
				ChangeType = "Absolute",
				ExcludeLinked = true,
			},

			{
				WeaponName = "ShieldThrow",
				ProjectileProperty = "Graphic",
				ChangeValue = "ProjectileShield-Ares",
				ChangeType = "Absolute",
				ExcludeLinked = true,
			},

		},
	},

	OnSpawnSwordTrait =
	{
		InheritFrom = { "ShopTier1Trait" },
		AddOnEnemySpawnWeapon = {
			Weapon = "SpawnDelayDamage",
			AffectChance = 0.5,
		},
		PropertyChanges =
		{
			{
				WeaponName = "SpawnDelayDamage",
				EffectName = "DelayedDamage",
				EffectProperty = "Amount",
				BaseMin = 50,
				BaseMax = 150,
				DepthMult = DepthDamageMultiplier,
				IdenticalMultiplier =
				{
					Value = DuplicateMultiplier,
				},
				ExtractValue =
				{
					ExtractAs = "TooltipDamage",
				},
			},
		}
	},

	AresRangedTrait =
	{
		Icon = "Boon_Ares_02",
		InheritFrom = { "ShopTier1Trait" },
		God = "Ares",
		Slot = "Ranged",
		PropertyChanges =
		{
			{
				WeaponNames = HeroNonPhysicalWeapons,
				WeaponProperty = "Projectile",
				ChangeValue = "AresProjectile",
				ChangeType = "Absolute",
			},
			{
				WeaponNames = HeroNonPhysicalWeapons,
				ProjectileProperty = "DamageLow",
				BaseMin = 5,
				BaseMax = 9,
				DepthMult = DepthDamageMultiplier,
				IdenticalMultiplier =
				{
					Value = DuplicateMultiplier,
				},
				ExtractValue =
				{
					ExtractAs = "TooltipDamage",
				}
			},
			{
				WeaponNames = HeroNonPhysicalWeapons,
				ProjectileProperty = "DamageHigh",
				DeriveValueFrom = "DamageLow"
			},
		},
		ExtractValues =
		{
			{
				ExtractAs = "BaseRangedDamage",
				External = true,
				BaseType = "Projectile",
				BaseName = "RangedWeapon",
				BaseProperty = "DamageLow",
			}
		}
	},

	AresRushTrait =
	{
		Icon = "Boon_Ares_03",
		InheritFrom = { "ShopTier1Trait" },
		God = "Ares",
		Slot = "Rush",
		PreEquipWeapons = { "RamWeapon" },
		SetupFunction =
		{
			Name = "SetupRamWeapon",
			RunOnce = true,
		},
		PropertyChanges =
		{
			{
				WeaponNames = HeroRushWeapons,
				WeaponProperty = "Projectile",
				ChangeValue = "AresInvisibleAoE",
				ChangeType = "Absolute",
			},
			{
				WeaponNames = HeroRushWeapons,
				WeaponProperty = "ProjectileInterval",
				ChangeValue = 0.1,
				ChangeType = "Absolute",
			},
			{
				WeaponNames = HeroRushWeapons,
				ProjectileProperty = "DamageLow",
				BaseMin = 15,
				BaseMax = 19,
				DepthMult = DepthDamageMultiplier,
				IdenticalMultiplier =
				{
					Value = DuplicateMultiplier,
				},
				ExtractValue =
				{
					ExtractAs = "TooltipDamage",
				}
			},
			{
				WeaponNames = HeroRushWeapons,
				ProjectileProperty = "DamageHigh",
				DeriveValueFrom = "DamageLow"
			},
			{
				WeaponNames = HeroRushWeapons,
				WeaponProperty = "Duration",
				ChangeValue = 0.6,
				ChangeType = "Absolute",
				DeriveSource = "DurationSource",
			},
			{
				WeaponNames = HeroRushWeapons,
				WeaponProperty = "RamDistanceInterval",
				ChangeValue = 0,
				ChangeType = "Absolute",
			},
			{
				WeaponNames = HeroRushWeapons,
				WeaponProperty = "RamTotalDistance",
				ChangeValue = 0,
				ChangeType = "Absolute",
			},
			{
				WeaponNames = HeroRushWeapons,
				WeaponProperty = "SelfVelocity",
				ChangeValue = 0,
				ChangeType = "Absolute",
			},
			{
				WeaponNames = HeroRushWeapons,
				WeaponProperty = "SelfVelocityCap",
				ChangeValue = 0,
				ChangeType = "Absolute",
			},
			{
				WeaponNames = HeroRushWeapons,
				WeaponProperty = "FireGraphic",
				ChangeValue = "ZagreusDashBlade",
				ChangeType = "Absolute",
			},
			{
				WeaponNames = HeroRushWeapons,
				EffectName= "AresRotation",
				EffectProperty = "Duration",
				ChangeType = "Absolute",
				DeriveValueFrom = "DurationSource",
			},
			{
				WeaponNames = HeroRushWeapons,
				EffectName= "AresSpeed",
				EffectProperty = "Duration",
				DeriveValueFrom = "DurationSource",
				ChangeType = "Absolute",
			},
			{
				WeaponNames = HeroRushWeapons,
				EffectName= "AresInvisibleAoE",
				EffectProperty = "Duration",
				ChangeType = "Absolute",
				DeriveValueFrom = "DurationSource",
			},
			{
				WeaponNames = HeroRushWeapons,
				EffectName= "AresRotation",
				EffectProperty = "Active",
				ChangeValue = true,
				ChangeType = "Absolute",
			},
			{
				WeaponNames = HeroRushWeapons,
				EffectName= "AresSpeed",
				EffectProperty = "Active",
				ChangeValue = true,
				ChangeType = "Absolute",
			},
			{
				WeaponNames = HeroRushWeapons,
				EffectName = "AresBubble",
				EffectProperty = "Active",
				ChangeValue = true,
				ChangeType = "Absolute",
			},
		},
	},

	AresShoutTrait =
	{
		InheritFrom = { "ShopTier1Trait" },
		God = "Ares",
		Slot = "Shout",
		AddShout =
		{
			DisplayName = "AresUpgrade_ShoutWeapon",
			Color = { 255, 0, 0, 255 },
			FunctionName = "AresShout",
			Portrait = "ZeusFull",
		},
		PreEquipWeapons = { "AresShoutWeapon" },
		PropertyChanges =
		{
			{
				WeaponName = "AresShoutWeapon",
				ProjectileProperty = "DamageLow",
				BaseMin = 10,
				BaseMax = 15,
				IdenticalMultiplier =
				{
					Value = DuplicateMultiplier,
				},
				ExtractValue =
				{
					ExtractAs = "TooltipDamage",
				}
			},
			{
				WeaponName = "AresShoutWeapon",
				ProjectileProperty = "DamageHigh",
				DeriveValueFrom = "DamageLow"
			},
		}
	},

	AresAoETrait =
	{
		Icon = "Boon_Ares_07",
		InheritFrom = { "ShopTier2Trait" },
		God = "Ares",
		PropertyChanges =
		{
			{
				TraitName = "AresRangedTrait",
				WeaponNames = HeroNonPhysicalWeapons,
				ProjectileProperty = "DamageRadius",
				BaseValue = 50,
				ChangeType = "Add",
				IdenticalMultiplier =
				{
					Value = DuplicateMultiplier,
				},
				ExtractValue =
				{
					ExtractAs = "TooltipAoE",
					Format = "PercentOfBase",
					BaseType = "Projectile",
					BaseName = "AresProjectile",
					BaseProperty = "DamageRadius",
				}
			},
			{
				TraitName = "AresRushTrait",
				WeaponNames = HeroRushWeapons,
				ProjectileProperty = "DamageRadius",
				DeriveValueFrom = "AresRangedTrait"
			},
			{
				TraitName = "AresShoutTrait",
				WeaponName = "AresShoutWeapon",
				ProjectileProperty = "DamageRadius",
				DeriveValueFrom = "AresRangedTrait"
			},
		},
	},

	AresHomingTrait =
	{
		Icon = "Boon_Ares_07",
		InheritFrom = { "ShopTier2Trait" },
		PropertyChanges =
		{
			{
				TraitName = "AresRangedTrait",
				WeaponNames = HeroNonPhysicalWeapons,
				ProjectileProperty = "MaxAdjustRate",
				ChangeValue = 10,
				ChangeType = "Absolute",
			},
			{
				TraitName = "AresRangedTrait",
				WeaponNames = HeroNonPhysicalWeapons,
				ProjectileProperty = "TotalFuse",
				ChangeValue = 1,
				ChangeType = "Add",
				ExtractValue =
				{
					ExtractAs = "TooltipDuration",
				},
				DeriveTarget = "TotalFuseTarget"
			},
		}
	},

	AresDragTrait =
	{
		Icon = "Boon_Ares_08",
		InheritFrom = { "ShopTier3Trait" },
		RequiredFalseTrait = "AresDragTrait",
		PropertyChanges =
		{
			{
				TraitName = "AresRangedTrait",
				WeaponNames = HeroNonPhysicalWeapons,
				ProjectileProperty = "VacuumStrength",
				ChangeValue = 800,
				ChangeType = "Add",
			},
			{
				TraitName = "AresRangedTrait",
				WeaponNames = HeroNonPhysicalWeapons,
				ProjectileProperty = "VacuumDistance",
				ChangeValue = 500,
				ChangeType = "Add",
			},
			{
				TraitName = "AresRushTrait",
				WeaponNames = HeroRushWeapons,
				ProjectileProperty = "VacuumStrength",
				ChangeValue = 800,
				ChangeType = "Add",
			},
			{
				TraitName = "AresRushTrait",
				WeaponNames = HeroRushWeapons,
				ProjectileProperty = "VacuumDistance",
				ChangeValue = 500,
				ChangeType = "Add",
			},
			{
				TraitName = "AresShoutTrait",
				WeaponName = "AresShoutWeapon",
				ProjectileProperty = "VacuumStrength",
				ChangeValue = 800,
				ChangeType = "Add",
			},
			{
				TraitName = "AresShoutTrait",
				WeaponName = "AresShoutWeapon",
				ProjectileProperty = "VacuumDistance",
				ChangeValue = 500,
				ChangeType = "Add",
			},
		},
	},

	AresRetaliateTrait =
	{
		Icon = "Boon_Ares_05",
		InheritFrom = { "ShopTier1Trait" },
		AddOnHitWeapons = { "AresRetaliate" },
		PropertyChanges =
		{
			--[[
			{
				WeaponName = "AresRetaliate",
				ProjectileProperty = "DamageLow",
				BaseMin = 15,
				BaseMax = 15,
				DepthMult = DepthDamageMultiplier,
				IdenticalMultiplier =
				{
					Value = DuplicateMultiplier,
				},
				ExtractValue =
				{
					ExtractAs = "TooltipDamage",
				}
			},
			{
				WeaponName = "AresRetaliate",
				ProjectileProperty = "DamageHigh",
				DeriveValueFrom = "DamageLow",
			},
			]]

			{
				WeaponName = "AresRetaliate",
				EffectName = "DelayedDamage",
				EffectProperty = "Active",
				ChangeValue = true,
			},
			{
				WeaponName = "AresRetaliate",
				EffectName = "DelayedDamage",
				EffectProperty = "Amount",
				BaseMin = 60,
				BaseMax = 60,
				DepthMult = DepthDamageMultiplier,
				IdenticalMultiplier =
				{
					Value = DuplicateMultiplier,
				},
				ExtractValue =
				{
					ExtractAs = "TooltipDamage",
				}
			},

		},
	},

	IncreasedDamageTrait =
	{
		Icon = "Boon_Ares_06",
		InheritFrom = { "ShopTier1Trait" },
		God = "Ares",
		PropertyChanges =
		{
			{
				WeaponNames = HeroPhysicalWeapons,
				WeaponProperty = "DamageMultiplier",
				BaseValue = 0.10,
				IdenticalMultiplier =
				{
					Value = DuplicateMultiplier,
				},
				ExtractValue =
				{
					ExtractAs = "TooltipDamage",
					Format = "Percent",
				},
				ChangeType = "Add",
			},
			{
				WeaponNames = HeroNonPhysicalWeapons,
				WeaponProperty = "DamageMultiplier",
				DeriveValueFrom = "DamageMultiplier"
			},
		}
	},

	-- Dionysus
	DionysusSlowTrait =
	{
		InheritFrom = { "ShopTier1Trait" },
		God = "Dionysus",
		Icon = "Boon_Dionysus_06",
		PropertyChanges =
		{
			{
				TraitName = "DionysusRangedTrait",
				WeaponNames = HeroNonPhysicalWeapons,
				EffectName= "WineSlow",
				EffectProperty = "Active",
				ChangeValue = true,
				ChangeType = "Absolute",
			},
			{
				TraitName = "DionysusRushTrait",
				WeaponNames = HeroRushWeapons,
				EffectName= "WineSlow",
				EffectProperty = "Active",
				ChangeValue = true,
				ChangeType = "Absolute",
			},
			{
				TraitName = "DionysusWeaponTrait",
				WeaponName = "DionysusOnHit",
				EffectName= "WineSlow",
				EffectProperty = "Active",
				ChangeValue = true,
				ChangeType = "Absolute",
			},
			{
				TraitName = "DionysusShoutTrait",
				WeaponName = "DionysusShoutWeapon",
				EffectName= "WineSlow",
				EffectProperty = "Active",
				ChangeValue = true,
				ChangeType = "Absolute",
			},
			{
				TraitName = "ContinuousWineTrait",
				WeaponName = "DionysusContinuousWine",
				EffectName= "WineSlow",
				EffectProperty = "Active",
				ChangeValue = true,
				ChangeType = "Absolute",
			},
			{
				TraitName = "DionysusRangedTrait",
				WeaponNames = HeroNonPhysicalWeapons,
				EffectName= "WineSlow",
				EffectProperty = "Modifier",
				ChangeValue = 0.65,
				ChangeType = "Multiply",
				DeriveSource = "ModifierSource",
				ExtractValue =
				{
					ExtractAs = "InitialSlow",
					Format = "NegativePercentDelta",
				}
			},
			{
				TraitName = "DionysusRushTrait",
				WeaponNames = HeroRushWeapons,
				EffectName= "WineSlow",
				EffectProperty = "Modifier",
				DeriveValueFrom = "ModifierSource"
			},
			{
				TraitName = "DionysusWeaponTrait",
				WeaponName = "DionysusOnHit",
				EffectName= "WineSlow",
				EffectProperty = "Modifier",
				DeriveValueFrom = "ModifierSource"
			},
			{
				TraitName = "DionysusShoutTrait",
				WeaponName = "DionysusShoutWeapon",
				EffectName= "WineSlow",
				EffectProperty = "Modifier",
				DeriveValueFrom = "ModifierSource"
			},
			{
				TraitName = "ContinuousWineTrait",
				WeaponName = "DionysusContinuousWine",
				EffectName= "WineSlow",
				EffectProperty = "Modifier",
				DeriveValueFrom = "ModifierSource"
			},
			{
				TraitName = "DionysusRangedTrait",
				WeaponNames = HeroNonPhysicalWeapons,
				EffectName= "WineSlow",
				EffectProperty = "Duration",
				ChangeValue = 3,
				ChangeType = "Add",
				DeriveSource = "DurationSource",
				ExtractValue =
				{
					ExtractAs = "SlowDuration",
				}
			},
			{
				TraitName = "DionysusRushTrait",
				WeaponNames = HeroRushWeapons,
				EffectName= "WineSlow",
				EffectProperty = "Duration",
				DeriveValueFrom = "DurationSource"
			},
			{
				TraitName = "DionysusWeaponTrait",
				WeaponName = "DionysusOnHit",
				EffectName= "WineSlow",
				EffectProperty = "Duration",
				DeriveValueFrom = "DurationSource"
			},
			{
				TraitName = "DionysusShoutTrait",
				WeaponName = "DionysusShoutWeapon",
				EffectName= "WineSlow",
				EffectProperty = "Duration",
				DeriveValueFrom = "DurationSource"
			},
			{
				TraitName = "ContinuousWineTrait",
				WeaponName = "DionysusContinuousWine",
				EffectName= "WineSlow",
				EffectProperty = "Duration",
				DeriveValueFrom = "DurationSource"
			},
		},
		EnemyPropertyChanges =
		{
			{
				TraitName = "DionysusDeathTrait",
				WeaponNames = {"DionysusDeathWeapon"},
				EffectName= "WineSlow",
				EffectProperty = "Active",
				ChangeValue = true,
				ChangeType = "Absolute",
			},
			{
				TraitName = "DionysusDeathTrait",
				WeaponNames = {"DionysusDeathWeapon"},
				EffectName= "WineSlow",
				EffectProperty = "Modifier",
				DeriveValueFrom = "ModifierSource"
			},
			{
				TraitName = "DionysusDeathTrait",
				WeaponNames = {"DionysusDeathWeapon"},
				EffectName= "WineSlow",
				EffectProperty = "Duration",
				DeriveValueFrom = "DurationSource"
			},
		}
	},

	DionysusAoETrait =
	{
		InheritFrom = { "ShopTier2Trait" },
		God = "Dionysus",
		Icon = "Boon_Dionysus_05",
		PropertyChanges =
		{
			{
				TraitName = "DionysusRangedTrait",
				WeaponNames = HeroNonPhysicalWeapons,
				ProjectileProperty = "DamageRadius",
				BaseValue = 10,
				IdenticalMultiplier =
				{
					Value = DuplicateMultiplier,
				},

				ChangeType = "Add",
				ExtractValue =
				{
					ExtractAs = "TooltipAoE",
					Format = "PercentOfBase",
					BaseType = "Projectile",
					BaseName = "DionysusField",
					BaseProperty = "DamageRadius",
				}
			},
			{
				TraitName = "DionysusRushTrait",
				WeaponNames = HeroRushWeapons,
				ProjectileProperty = "DamageRadius",
				DeriveValueFrom = "DionysusRangedTrait"
			},
			{
				TraitName = "DionysusWeaponTrait",
				WeaponName = "DionysusOnHit",
				ProjectileProperty = "DamageRadius",
				DeriveValueFrom = "DionysusRangedTrait"
			},
			{
				TraitName = "DionysusShoutTrait",
				WeaponName = "DionysusShoutWeapon",
				ProjectileProperty = "DamageRadius",
				DeriveValueFrom = "DionysusRangedTrait"
			},
			{
				TraitName = "ContinuousWineTrait",
				WeaponName = "DionysusContinuousWine",
				ProjectileProperty = "DamageRadius",
				DeriveValueFrom = "DionysusRangedTrait"
			},
		},
		EnemyPropertyChanges =
		{
			{
				TraitName = "DionysusDeathTrait",
				WeaponNames = {"DionysusDeathWeapon"},
				ProjectileProperty = "DamageRadius",
				DeriveValueFrom = "DionysusRangedTrait"
			},
		}
	},

	DionysusDurationTrait =
	{
		InheritFrom = { "ShopTier2Trait" },
		God = "Dionysus",
		Icon = "Boon_Dionysus_10",
		PropertyChanges =
		{
			{
				TraitName = "DionysusRushTrait",
				WeaponNames = HeroRushWeapons,
				ProjectileProperty = "TotalFuse",
				ChangeValue = 2,
				ChangeType = "Add",
				ExtractValue =
				{
					ExtractAs = "TooltipDuration",
				}
			},
			{
				TraitName = "DionysusWeaponTrait",
				WeaponName = "DionysusOnHit",
				ProjectileProperty = "TotalFuse",
				DeriveValueFrom = "DionysusRushTrait"
			},
			{
				TraitName = "DionysusRangedTrait",
				WeaponNames = HeroNonPhysicalWeapons,
				ProjectileProperty = "TotalFuse",
				DeriveValueFrom = "DionysusRushTrait"
			},
			{
				TraitName = "DionysusShoutTrait",
				WeaponName = "DionysusShoutWeapon",
				ProjectileProperty = "TotalFuse",
				DeriveValueFrom = "DionysusRushTrait"
			},
			{
				TraitName = "ContinuousWineTrait",
				WeaponName = "DionysusContinuousWine",
				ProjectileProperty = "TotalFuse",
				DeriveValueFrom = "DionysusRushTrait"
			},
		},
		EnemyPropertyChanges =
		{
			{
				TraitName = "DionysusDeathTrait",
				WeaponNames = {"DionysusDeathWeapon"},
				ProjectileProperty = "TotalFuse",
				DeriveValueFrom = "DionysusRangedTrait"
			},
		}
	},

	DionysusWeaponTrait =
	{
		InheritFrom = { "ShopTier1Trait" },
		God = "Dionysus",
		Slot = "Melee",
		Icon = "Boon_Dionysus_01",
		AddOnDamageWeapons = { "DionysusOnHit" },
		LegalOnDamageWeapons = HeroPhysicalWeapons,
		PropertyChanges =
		{
			{
				WeaponName = "DionysusOnHit",
				ProjectileProperty = "DamageLow",
				BaseMin = 4,
				BaseMax = 5,
				DepthMult = DepthDamageMultiplier,
				IdenticalMultiplier =
				{
					Value = DuplicateMultiplier,
				},
				ExtractValue =
				{
					ExtractAs = "TooltipDamage",
				}
			},
			{
				WeaponName = "DionysusOnHit",
				ProjectileProperty = "DamageHigh",
				DeriveValueFrom = "DamageLow"
			},
		},
	},

	DionysusRangedTrait =
	{
		InheritFrom = { "ShopTier1Trait" },
		God = "Dionysus",
		Slot = "Ranged",
		Icon = "Boon_Dionysus_02",
		PropertyChanges =
		{
			{
				WeaponNames = HeroNonPhysicalWeapons,
				WeaponProperty = "Projectile",
				ChangeValue = "DionysusProjectile",
				ChangeType = "Absolute",
			},
			{
				WeaponNames = HeroNonPhysicalWeapons,
				ProjectileProperty = "DamageLow",
				BaseMin = 10,
				BaseMax = 15,
				DepthMult = DepthDamageMultiplier,
				IdenticalMultiplier =
				{
					Value = DuplicateMultiplier,
				},
				ExtractValue =
				{
					ExtractAs = "TooltipDamage",
				}
			},
			{
				WeaponNames = HeroNonPhysicalWeapons,
				ProjectileProperty = "DamageHigh",
				DeriveValueFrom = "DamageLow"
			},
		},
		ExtractValues =
		{
			{
				ExtractAs = "BaseRangedDamage",
				External = true,
				BaseType = "Projectile",
				BaseName = "RangedWeapon",
				BaseProperty = "DamageLow",
			}
		}
	},

	DionysusRushTrait =
	{
		InheritFrom = { "ShopTier1Trait" },
		God = "Dionysus",
		Slot = "Rush",
		Icon = "Boon_Dionysus_03",
		PropertyChanges =
		{
			{
				WeaponNames = HeroRushWeapons,
				WeaponProperty = "Projectile",
				ChangeValue = "DionysusDashField",
				ChangeType = "Absolute",
			},

			{
				WeaponNames = HeroRushWeapons,
				WeaponProperty = "BlinkDetonateOnInterval",
				ChangeValue = 30,
				ChangeType = "Absolute",
			},
			{
				WeaponNames = HeroRushWeapons,
				WeaponProperty = "BlinkDetonateAtOrigin",
				ChangeValue = false,
				ChangeType = "Absolute",
			},
			{
				WeaponNames = HeroRushWeapons,
				WeaponProperty = "BlinkDetonateAtEndpoint",
				ChangeValue = false,
				ChangeType = "Absolute",
			},
			{
				WeaponNames = HeroRushWeapons,
				ProjectileProperty = "DamageLow",
				BaseMin = 5,
				BaseMax = 7,
				DepthMult = DepthDamageMultiplier,
				IdenticalMultiplier =
				{
					Value = DuplicateMultiplier,
				},
				ExtractValue =
				{
					ExtractAs = "TooltipDamage",
				}
			},
			{
				WeaponNames = HeroRushWeapons,
				ProjectileProperty = "DamageHigh",
				DeriveValueFrom = "DamageLow"
			},
		},
	},

	DionysusShoutTrait =
	{
		InheritFrom = { "ShopTier1Trait" },
		God = "Dionysus",
		Slot = "Shout",
		Icon = "Boon_Dionysus_04",
		AddShout =
		{
			DisplayName = "DionysusUpgrade_ShoutWeapon",
			Color = { 128, 0, 128, 255 },
			FunctionName = "DionysusShout",
			Portrait = "AthenaFull",
		},
		PreEquipWeapons = { "DionysusShoutWeapon" },
		PropertyChanges =
		{
			{
				WeaponName = "DionysusShoutWeapon",
				ProjectileProperty = "DamageLow",
				BaseMin = 30,
				BaseMax = 35,
				IdenticalMultiplier =
				{
					Value = DuplicateMultiplier,
				},
				ExtractValue =
				{
					ExtractAs = "TooltipDamage",
				}
			},
			{
				WeaponName = "DionysusShoutWeapon",
				ProjectileProperty = "DamageHigh",
				DeriveValueFrom = "DamageLow"
			},
		}
	},

	DionysusDeathTrait =
	{
		InheritFrom = { "ShopTier1Trait" },
		Icon = "Boon_Dionysus_08",
		EnemyPropertyChanges =
		{
			{
				WeaponName = "DionysusDeathWeapon",
				ProjectileProperty = "DamageLow",
				BaseMin = 5,
				BaseMax = 10,
				DepthMult = DepthDamageMultiplier,
				IdenticalMultiplier =
				{
					Value = DuplicateMultiplier,
				},
				ExtractValue =
				{
					ExtractAs = "TooltipDamage",
				}
			},
			{
				WeaponName = "DionysusDeathWeapon",
				ProjectileProperty = "DamageHigh",
				DeriveValueFrom = "DamageLow",
			},
		},
		AddEnemyOnDeathWeapons =
		{
			{
				Weapon = "DionysusDeathWeapon"
			}
		},
		SkipModifiersOnly = true,
	},


	ContinuousWineTrait =
	{
		InheritFrom = { "ShopTier3Trait" },
		PreEquipWeapons = { "DionysusContinuousWine" },
		Icon = "Boon_Dionysus_11",
		PropertyChanges =
		{
			{
				UnitProperty = "ContinuousWeapon",
				ChangeValue = "DionysusContinuousWine",
				ChangeType = "Absolute"
			},
			{
				WeaponName = "DionysusContinuousWine",
				ProjectileName = "DionysusContinuousField",
				ProjectileProperty = "DamageLow",
				BaseMin = 10,
				BaseMax = 10,
				DepthMult = DepthDamageMultiplier,
				AutoRamp = true,
				ExtractValue =
				{
					ExtractAs = "TooltipDamage",
				},
			},
			{
				WeaponName = "DionysusContinuousWine",
				ProjectileName = "DionysusContinuousField",
				ProjectileProperty = "DamageHigh",
				DeriveValueFrom = "DamageLow",
			},
		}
	},


	DoorHealTrait =
	{
		InheritFrom = { "ShopTier1Trait" },
		Icon = "Boon_Dionysus_07",
		DoorHeal =
		{
			BaseMin = 0.02,
			BaseMax = 0.04,
			IdenticalMultiplier =
			{
				Value = DuplicateMultiplier,
			},
		},
		ExtractValues =
		{
			{
				Key = "DoorHeal",
				ExtractAs = "TooltipHeal",
				Format = "Percent",
			}
		}
	},

	FastManaTrait =
	{
		InheritFrom = { "ShopTier1Trait" },
		PropertyChanges =
		{
			{
				LuaProperty = "StaminaRecoveryTime",
				ChangeValue = 0.5,
				ChangeType = "Multiply",
				ExtractValue =
				{
					ExtractAs = "TooltipStaminaRecovery",
					Format = "Percent",
				}
			},
		},
	},

	FastStaminaTrait =
	{
		InheritFrom = { "ShopTier1Trait" },
		PropertyChanges =
		{
			{
				LuaProperty = "StaminaRecoveryTime",
				ChangeValue = 0.5,
				ChangeType = "Multiply",
			},
		},
	},

	HealthTrialTrait =
	{
		InheritFrom = { "ShopTier1Trait" },
		RemainingRooms = 3,
		PropertyChanges =
		{
			{
				LifeProperty = "MaxHealth",
				ChangeValue = -40,
				ChangeType = "Add",
				ExtractValue =
				{
					ExtractAs = "TooltipHealth",
				}
			},
		},
		OnExpire = {
			HealAmount = 60,
			Traits = {"HealthTrialPassedTrait"}
		}
	},

	HealthTrialPassedTrait =
	{
		PropertyChanges =
		{
			{
				LifeProperty = "MaxHealth",
				ChangeValue = 60,
				ChangeType = "Add",
				ExtractValue =
				{
					ExtractAs = "TooltipHealth",
				}
			},
		},
	},

	DamageTrialTrait =
	{
		InheritFrom = { "ShopTier1Trait" },
		RemainingRooms = 5,
		OnExpire = {
			Traits = {"DamageTrialPassedTrait"}
		},
		EnemyPropertyChanges =
		{
			{
				UnitProperty = "DamageOutputMultiplier",
				ChangeValue = 1.0,
				ChangeType = "Add",
				ExtractValue =
				{
					ExtractAs = "TooltipDamagePenalty",
					Format = "Percent",
				}
			},
		},
		PropertyChanges =
		{
			{
				UnitProperty = "DamageOutputMultiplier",
				ChangeValue = 0.5,
				ChangeType = "Add",
				ExtractValue =
				{
					ExtractAs = "TooltipDamageBonus",
					Format = "Percent",
				}
			}
		}
	},

	DamageTrialPassedTrait =
	{
		PropertyChanges =
		{
			{
				UnitProperty = "DamageOutputMultiplier",
				ChangeValue = 0.5,
				ChangeType = "Add",
				ExtractValue =
				{
					ExtractAs = "TooltipDamageBonus",
					Format = "Percent",
				}
			}
		}
	},

	-- Hermes
	HermesWeaponTrait =
	{
		InheritFrom = { "ShopTier1Trait" },
		God = "Dionysus",
		Slot = "Melee",
		PropertyChanges =
		{
			{
				WeaponNames = HeroPhysicalWeapons,
				WeaponProperty = "DisableOwnerForDuration",
				ChangeValue = 0.7,
				ChangeType = "Multiply"
			},
			{
				WeaponNames = HeroPhysicalWeapons,
				WeaponProperty = "ChargeTime",
				ChangeValue = 0.7,
				ChangeType = "Multiply",
			},
		}
	},

	HermesRushTrait =
	{
		InheritFrom = { "ShopTier1Trait" },
		God = "Dionysus",
		Slot = "Rush",
		AddRush = {
			FunctionName = "HermesDash"
		}
	},

	DashSpeedAttack =
	{
		InheritFrom = { "ShopTier1Trait" },
		Hidden = true,
		PropertyChanges =
		{
			{
				WeaponNames = HeroPhysicalWeapons,
				WeaponProperty = "ChargeTime",
				ChangeValue = 0.01,
				ChangeType = "Multiply",
			},
		},
		Duration = 0.5,
	},

	HermesBonusSpeedTrait =
	{
		InheritFrom = { "ShopTier1Trait" },
		PropertyChanges =
		{
			{
				UnitProperty = "Speed",
				ChangeValue = 200,
				ChangeType = "Add",
			},
			{
				WeaponNames = HeroPhysicalWeapons,
				WeaponProperty = "DisableOwnerForDuration",
				ChangeValue = 0.7,
				ChangeType = "Multiply"
			},
			{
				WeaponNames = HeroPhysicalWeapons,
				WeaponProperty = "ChargeTime",
				ChangeValue = 0.7,
				ChangeType = "Multiply",
			},
		},
		Duration = 1.5,
	},

	HermesBonusProjectilesTrait =
	{
		InheritFrom = { "ShopTier1Trait" },
		PropertyChanges =
		{
			{
				TraitName = "HermesRangedTrait",
				WeaponNames = HeroNonPhysicalWeapons,
				WeaponProperty = "NumProjectiles",
				ChangeValue = 5,
				ChangeType = "Add",
				ExtractValue =
				{
					ExtractAs = "TooltipProjectiles",
				}
			},
		}
	},

	HermesRangedTrait =
	{
		InheritFrom = { "ShopTier1Trait" },
		PropertyChanges =
		{
			{
				WeaponNames = HeroNonPhysicalWeapons,
				WeaponProperty = "Projectile",
				ChangeValue = "HermesProjectile",
				ChangeType = "Absolute",
			},

			{
				WeaponNames = HeroNonPhysicalWeapons,
				WeaponProperty = "NumProjectiles",
				ChangeValue = 5,
				ChangeType = "Absolute",
			},

			{
				WeaponNames = HeroNonPhysicalWeapons,
				WeaponProperty = "ProjectileInterval",
				ChangeValue = 0.04,
				ChangeType = "Absolute",
			},

			{
				WeaponNames = HeroNonPhysicalWeapons,
				WeaponProperty = "ProjectileAngleOffsetMin",
				ChangeValue = -0.087,
				ChangeType = "Absolute",
			},
			{
				WeaponNames = HeroNonPhysicalWeapons,
				WeaponProperty = "ProjectileAngleOffsetMax",
				ChangeValue = 0.087,
				ChangeType = "Absolute",
			},

			{
				WeaponNames = HeroNonPhysicalWeapons,
				ProjectileProperty = "DamageLow",
				BaseMin = 20,
				BaseMax = 40,
				DepthMult = DepthDamageMultiplier,
				IdenticalMultiplier =
				{
					Value = DuplicateMultiplier,
				},
				ExtractValue =
				{
					ExtractAs = "TooltipDamage",
				}
			},
			{
				WeaponNames = HeroNonPhysicalWeapons,
				ProjectileProperty = "DamageHigh",
				DeriveValueFrom = "DamageLow"
			},
		},
	},
	-- Demeter
	DemeterWeaponTrait =
	{
		InheritFrom = { "ShopTier1Trait" },
		God = "Dionysus",
		Slot = "Melee",
		UpgradeHeroWeapon = {
			WeaponNames = HeroPhysicalWeapons,
			UpgradeName = "DemeterDebuff",
		},
		PropertyChanges =
		{
			{
				WeaponNames = HeroPhysicalWeapons,
				EffectName = "StunSpeed",
				EffectProperty = "Active",
				ChangeValue = true,
				ChangeType = "Absolute",
			},
			{
				WeaponNames = HeroPhysicalWeapons,
				EffectName = "StunSpeed",
				EffectProperty = "Duration",
				ChangeValue = 1,
				ChangeType = "Absolute",
			},
		}
	},

	DemeterRushTrait =
	{
		InheritFrom = { "ShopTier1Trait" },
		God = "Dionysus",
		Slot = "Rush",
		UpgradeHeroWeapon = {
			WeaponNames = {"RushWeapon"},
			UpgradeName = "DemeterDebuff",
		},
		PropertyChanges =
		{
			{
				WeaponNames = HeroRushWeapons,
				WeaponProperty = "Projectile",
				ChangeValue = "DemeterExplosion",
				ChangeType = "Absolute",
			},
			{
				WeaponNames = HeroRushWeapons,
				WeaponProperty = "BlinkDetonateAtOrigin",
				ChangeValue = true,
				ChangeType = "Absolute",
			},
			{
				WeaponNames = HeroRushWeapons,
				WeaponProperty = "BlinkDetonateAtEndpoint",
				ChangeValue = false,
				ChangeType = "Absolute",
			},
			{
				WeaponNames = HeroRushWeapons,
				ProjectileProperty = "DamageLow",
				BaseMin = 20,
				BaseMax = 40,
				DepthMult = DepthDamageMultiplier,
				IdenticalMultiplier =
				{
					Value = DuplicateMultiplier,
				},
				ExtractValue =
				{
					ExtractAs = "TooltipDamage",
				}
			},
			{
				WeaponNames = HeroRushWeapons,
				ProjectileProperty = "DamageHigh",
				DeriveValueFrom = "DamageLow"
			},
		},
	},

	DemeterRangedTrait =
	{
		InheritFrom = { "ShopTier1Trait" },
		PropertyChanges =
		{
			{
				WeaponNames = HeroNonPhysicalWeapons,
				WeaponProperty = "Projectile",
				ChangeValue = "DemeterProjectile",
				ChangeType = "Absolute",
			},
			{
				WeaponNames = HeroNonPhysicalWeapons,
				ProjectileProperty = "DamageLow",
				BaseMin = 50,
				BaseMax = 60,
				DepthMult = DepthDamageMultiplier,
				IdenticalMultiplier =
				{
					Value = DuplicateMultiplier,
				},
				ExtractValue =
				{
					ExtractAs = "TooltipDamage",
				}
			},
			{
				WeaponNames = HeroNonPhysicalWeapons,
				ProjectileProperty = "DamageHigh",
				DeriveValueFrom = "DamageLow"
			},
		},
	},

	DemeterAoETrait =
	{
		InheritFrom = { "ShopTier1Trait" },
		God = "Ares",
		PropertyChanges =
		{
			{
				TraitName = "DemeterRangedTrait",
				WeaponNames = HeroNonPhysicalWeapons,
				ProjectileProperty = "DamageRadius",
				ChangeValue = 100,
				ChangeType = "Add"
			},
			{
				TraitName = "DemeterRushTrait",
				WeaponNames = HeroRushWeapons,
				ProjectileProperty = "DamageRadius",
				ChangeValue = 100,
				ChangeType = "Add"
			},
		},
	},

	DemeterAttackSlowTrait =
	{
		InheritFrom = { "ShopTier1Trait" },
		AnimationName = "StatusIconVulnerable",
		PropertyChanges =
		{
			{
				LuaProperty = "PreAttackDuration",
				ChangeValue = 2,
				ChangeType = "Add",
			},
			{
				LuaProperty = "PostAttackDuration",
				ChangeValue = 2,
				ChangeType = "Add",
			},
		},
		OnDuplicatePropertyChanges =
		{
		},
		Duration = 3,
	},
	-- Others

	HephRangedTrait =
	{
		InheritFrom = { "ShopTier1Trait" },
		God = "Zeus",
		Slot = "Ranged",
		PropertyChanges =
		{
			{
				WeaponNames = HeroNonPhysicalWeapons,
				WeaponProperty = "Projectile",
				ChangeValue = "HephProjectile",
				ChangeType = "Absolute",
			},
		},
	},

	ApolloRangedTrait =
	{
		InheritFrom = { "ShopTier1Trait" },
		God = "Zeus",
		Slot = "Ranged",
		PropertyChanges =
		{
			{
				WeaponNames = HeroNonPhysicalWeapons,
				WeaponProperty = "Projectile",
				ChangeValue = "ApolloProjectile",
				ChangeType = "Absolute",
			},
			{
				WeaponNames = HeroNonPhysicalWeapons,
				WeaponProperty = "NumProjectiles",
				ChangeValue = 1,
				ChangeType = "Absolute",
			},
			{
				WeaponNames = HeroNonPhysicalWeapons,
				WeaponProperty = "BarrelLength",
				ChangeValue = 120,
				ChangeType = "Absolute",
			},

			{
				WeaponNames = HeroNonPhysicalWeapons,
				WeaponProperty = "ProjectileInterval",
				ChangeValue = 0.05,
				ChangeType = "Absolute",
			},
		},
	},


	ManaRegenTrait =
	{
		PropertyChanges =
		{
			{
				UnitProperty = "StaminaRegenDelay",
				ChangeValue = 0.5,
				ChangeType = "Multiply",
			},
			{
				UnitProperty = "StaminaRegenInterval",
				ChangeValue = 0.5,
				ChangeType = "Multiply",
			},
		},
	},

	LootBonusTrait =
	{
		RequiredMinCompletedRuns = 4,
		ForceAtCompletedRuns = 4,
		RemainingUses = 1,
		BonusLootAmount = 1,
	},

	TroveChaosTrait =
	{
		InheritFrom = { "ShopTier1Trait" },
		ChallengeRewardIncrease = 2,
		ChallengeDecayIncrease = 3,
		ExtractValues =
		{
			{
				Key = "ChallengeRewardIncrease",
				ExtractAs = "TooltipRewardIncrease",
				Format = "Percent",
			},
			{
				Key = "ChallengeDecayIncrease",
				ExtractAs = "TooltipDecayIncrease",
				Format = "Percent",
			}
		}
	},

	CheapSecretTrialTrait =
	{
		InheritFrom = { "ShopTier1Trait" },
		RemainingRooms = 3,
		OnExpire = {
			HealAmount = 30,
			Traits = {"CheapSecretTrialPassedTrait"}
		},
		SecretDoorCostMultiplier = 0.8,
		PropertyChanges =
		{
			{
				LifeProperty = "MaxHealth",
				ChangeValue = -30,
				ChangeType = "Add",
				ExtractValue =
				{
					ExtractAs = "TooltipHealth",
				}
			},
		},
		ExtractValues =
		{
			{
				Key = "SecretDoorCostMultiplier",
				ExtractAs = "TooltipCostChange",
				Format = "Percent",
			},
		}
	},

	CheapSecretTrialPassedTrait =
	{
		SecretDoorCostMultiplier = 0.2,
		ExtractValues =
		{
			{
				Key = "SecretDoorCostMultiplier",
				ExtractAs = "TooltipCostChange",
				Format = "Percent",
			},
		}
	},

	MoneyMultiplierTrait =
	{
		MoneyMultiplier = 2.0,
		RemainingRooms = 3,
	},

	-- Shop Traits --

	ImprovedWeaponTrait =
	{
		Cost = 100,
		CostIncreasePerStack = 500,
		PropertyChanges =
		{
			{
				WeaponNames = HeroPhysicalWeapons,
				ProjectileProperty = "DamageLow",
				ChangeValue="1.2",
				ChangeType="MultiplyBase",
				ExtractValue =
				{
					ExtractAs = "TooltipDamageBonus",
					Format = "PercentDelta",
				}
			},
			{
				WeaponNames = HeroPhysicalWeapons,
				ProjectileProperty = "DamageHigh",
				ChangeValue="1.2",
				ChangeType="MultiplyBase",
			}
		}
	},

	ReducedCooldownTrait =
	{
		Cost = 100,
		CostIncreasePerStack = 500,
		MaxAmount = 1,
		PropertyChanges =
		{
			{
				WeaponNames = HeroPhysicalWeapons,
				WeaponProperty = "CooldownWeaponSlotThree",
				ChangeValue = 0.75,
				ChangeType = "Multiply",
				ExtractValue =
				{
					ExtractAs = "TooltipCooldownReduction",
					Format = "NegativePercentDelta",
				}
			},
			{
				WeaponNames = HeroPhysicalWeapons,
				WeaponProperty = "ReloadTime",
				ChangeValue = 0.75,
				ChangeType = "Multiply",
			},
		}
	},

	MetaUpgradeLastStandTrait =
	{
		Frame = "MetaUpgrade",
		Icon = "SecondChance_01",
		LastStandWeapon = "LastStandMetaUpgradeShield",
		RemainingUses = 1,
		PropertyChanges =
		{
			{
				LifeProperty = "LastStandHealth",
				ChangeValue = 20,
				ChangeType = "Absolute",
				ExtractValue =
				{
					ExtractAs = "TooltipLastStandHealth",
				}
			},
			{
				LifeProperty = "LastStandEnabled",
				ChangeValue = true,
			},
		}
	},

	-- Gift Traits
	LifeOnUrnTrait=
	{
		Icon = "Keepsake_Duster",
		InheritFrom = { "GiftTrait" },
		DropOnKill = {
			Chance = 0.01,
			DropCap = 1,
			Name = "HealDropMinor",
			ValidEnemies = { "Breakable" },
			ExtractValues =
			{
				{
					Key = "Chance",
					ExtractAs = "TooltipDropChance",
					Format = "Percent",
				}
			}
		},
	},

	ShopDurationTrait =
	{
		Icon = "Keepsake_Hourglass",
		InheritFrom = { "GiftTrait" },
		TraitDurationIncrease =
		{
			ValidTraits = {
			"TemporaryImprovedWeaponTrait",
			"TemporaryImprovedRangedTrait",
			"TemporaryWeaponLifeOnKillTrait",
			"TemporaryMoreAmmoTrait",
			"TemporaryBonusDamageTrait",
			"TemporaryMoveSpeedTrait",
			"TemporaryForcedSecretDoorTrait",
			"TemporaryForcedChallengeSwitchTrait",
			"TemporaryDoorHealTrait",
			},
			Amount = 2,
			ExtractValues =
			{
				{
					Key = "Amount",
					ExtractAs = "TooltipDurationBonus",
				}
			}
		},
	},


	ReincarnationTrait =
	{
		InheritFrom = { "GiftTrait" },
		Icon = "Keepsake_Skelly_Tooth",
		LastStandWeapon = "LastStandReincarnateShield",
		RemainingUses = 1,
		PropertyChanges =
		{
			{
				LifeProperty = "LastStandHealth",
				ChangeValue = 1,
				ChangeType = "Absolute",
				ExtractValue =
				{
					ExtractAs = "TooltipLastStandHealth",
				}
			},
			{
				LifeProperty = "LastStandEnabled",
				ChangeValue = true,
			},
		}
	},

	SkellyBuddyTrait =
	{
		InheritFrom = { "GiftTrait" },
		SetupFunction =
		{
			Name = "CreateSkellyBuddy",
		},
	},

	DarknessRoomTrait =
	{
		InheritFrom = { "GiftTrait" },
		DarknessPerRoom = {
			Base = 1,
			DepthMult = 0,
		}
	},

	DiscountTrait =
	{
		InheritFrom = { "GiftTrait" },
		StoreCostMultiplier = 0.8,
	},

	AlphaStrikeTrait =
	{
		InheritFrom = { "GiftTrait" },
		PropertyChanges =
		{
			{
				UnitProperty = "TargetHighHealthDamageOutputMultiplier",
				ChangeValue = 1.5,
				ChangeType = "Add",
			},
			{
				UnitProperty = "TargetHighHealthThreshold",
				ChangeValue = 0.8,
				ChangeType = "Absolute",
			},
		},
	},

	DirectionalArmorTrait =
	{
		Icon = "Keepsake_Bracer",
		InheritFrom = { "GiftTrait" },
		PropertyChanges =
		{
			{
				LifeProperty = "ArmorDamageMultiplier",
				ChangeValue = 0.8,
				ChangeType = "Absolute",
				ExtractValue =
				{
					ExtractAs = "TooltipDefense",
					Format = "NegativePercentDelta",
				},
				DataValue = false,
			},
			{
				LifeProperty = "ArmorCoverage",
				ChangeValue = math.rad(200) ,
				ChangeType = "Absolute",
				DataValue = false,
			},
			{
				LifeProperty = "VulnerabilityDamageMultiplier",
				ChangeValue = 1.2,
				ChangeType = "Absolute",
				DataValue = false,
				ExtractValue =
				{
					ExtractAs = "TooltipVulnerability",
					Format = "PercentDelta",
				}
			},
		},
	},

	LowHealthDamageTrait =
	{
		Icon = "Keepsake_Earring",
		InheritFrom = { "GiftTrait" },
		LowHealthThresholdText =
		{
			-- Display variable only, to change the data value change the value below under "LowHealthThreshold"
			Threshold = 0.2,
			Text = "Hint_LowHealthDamageTrait",
		},
		PropertyChanges =
		{
			{
				UnitProperty = "LowHealthDamageOutputMultiplier",
				ChangeValue = 2,
				ChangeType = "Add",
				ExtractValue =
				{
					ExtractAs = "TooltipBonus",
					Format = "Percent",
				}
			},
			{
				UnitProperty = "LowHealthThreshold",
				-- Make sure to change the value in LowHealthThresholdText!
				ChangeValue = 0.20,
				ChangeType = "Absolute",
				ExtractValue =
				{
					ExtractAs = "TooltipThreshold",
					Format = "Percent",
				}
			},
		},
	},

	NoCollisionTrait =
	{
		Icon = "Keepsake_Shawl",
		InheritFrom = { "GiftTrait" },
		PropertyChanges =
		{
			{
				UnitProperty = "CollideWithUnits",
				ChangeValue = false,
				ChangeType = "Absolute",
			}
		},
		PermanentNoUnitCollision = true,
	},

	MegaRubbleTrait =
	{
		Icon = "Keepsake_Shackle",
		InheritFrom = { "GiftTrait" },
		PreEquipWeapons = RubbleWeapons,
		PropertyChanges =
		{
			{
				WeaponNames = RubbleWeapons,
				ProjectileProperty = "DamageLow",
				ChangeValue="5",
				ChangeType="MultiplyBase",
				ExtractValue =
				{
					ExtractAs = "TooltipDamageBonus",
					Format = "Percent",
				}
			},
			{
				WeaponNames = RubbleWeapons,
				ProjectileProperty = "DamageHigh",
				ChangeValue="5",
				ChangeType="MultiplyBase",
			}
		}
	},

	DistanceDamageTrait =
	{
		Icon = "Keepsake_Memory",
		InheritFrom = { "GiftTrait" },
		PropertyChanges =
		{
			{
				UnitProperty = "DistanceDamageMultiplier",
				ChangeValue = 1.20,
				ChangeType = "Add",
				ExtractValue =
				{
					ExtractAs = "TooltipDamageBonus",
					Format = "Percent",
				}
			},
			{
				UnitProperty = "DistanceThreshold",
				ChangeValue = 500,
				ChangeType = "Absolute",
			},
		},
	},

	ProximityDamageTrait =
	{
		InheritFrom = { "GiftTrait" },
		PropertyChanges =
		{
			{
				UnitProperty = "ProximityDamageMultiplier",
				ChangeValue = 1.30,
				ChangeType = "Add",
			},
			{
				UnitProperty = "ProximityThreshold",
				ChangeValue = 300,
				ChangeType = "Absolute",
			},
		},
	},

	BloodAmmoTrait =
	{
		InheritFrom = { "GiftTrait" },
		PropertyChanges =
		{
			{
				WeaponNames = HeroNonPhysicalWeapons,
				WeaponProperty = "UseHealthForAmmo",
				ChangeValue = 5,
				ChangeType = "Add",
			},
		},
	},

	MaxHealthKeepsakeTrait =
	{
		Icon = "Keepsake_Collar",
		InheritFrom = { "GiftTrait" },
		PropertyChanges =
		{
			{
				LifeProperty = "MaxHealth",
				ChangeValue = 25,
				ChangeType = "Add",
				ExtractValue =
				{
					ExtractAs = "TooltipHealth",
				}
			},
		},
	},

	LifeOnKillTrait =
	{
		InheritFrom = { "GiftTrait" },
		DropOnKill = {
			Chance = 0.01,
			DropCap = 1,
			Name = "HealDropMinor",
			ExtractValues =
			{
				{
					Key = "Chance",
					ExtractAs = "TooltipDropChance",
					Format = "Percent",
				}
			}
		},
	},

	IncreasedWrathStockTrait =
	{
		InheritFrom = { "GiftTrait" },
		PropertyChanges =
		{
			{
				LuaProperty = "ExMoveThreshold",
				ChangeValue = 0.5,
				ChangeType = "Multiply",
			},
		},
	},

	MagnetismTrait =
	{
		InheritFrom = { "GiftTrait" },
		PropertyChanges =
		{
			{
				UnitProperty = "Magnetism",
				ChangeValue = 600,
				ChangeType = "Add",
			},
		},
	},

	RetainMoneyOnDeathTrait =
	{
		Icon = "Keepsake_Purse",
		InheritFrom = { "GiftTrait" },
		RetainedMoneyOnDeath = 200,
	},

	FreeHealthGateTrait =
	{
		InheritFrom = { "GiftTrait" },
		PropertyChanges =
		{
			{
				LifeProperty = "MaxHealth",
				ChangeValue = 0.5,
				ChangeType = "Multiply",
				ExtractValue =
				{
					ExtractAs = "TooltipHealth",
				}
			},

		},
		FreeHealthGates = true,
	},

	HealthAsAmmoTrait =
	{
		HealthCostPerAmmo = 10,
	},

	DefensiveRushTrait =
	{
		InheritFrom = { "GiftTrait" },
		PropertyChanges =
		{
			{
				WeaponNames = HeroRushWeapons,
				EffectName = "DashDamageShield",
				EffectProperty = "Active",
				ChangeValue = true,
			},
			{
				WeaponNames = HeroRushWeapons,
				EffectName = "DashDamageShield",
				EffectProperty = "Modifier",
				ChangeValue = 0.75,
			},
			{
				WeaponNames = HeroRushWeapons,
				EffectName = "DashDamageShield",
				EffectProperty = "Duration",
				ChangeValue = 1.5,
			},
		},
	},

	ForceZeusBoonTrait =
	{
		Icon = "Keepsake_Signet",
		InheritFrom = { "GiftTrait" },
		ForceBoonName = "ZeusUpgrade",
		Uses = 1,
		RarityBonus =
		{
			RequiredGod = "ZeusUpgrade",
			RareBonus = 0.3,
			EpicBonus = 0.1,
			LegendaryBonus = 0.1,
		}
	},

	ForceArtemisBoonTrait =
	{
		Icon = "Keepsake_Arrowhead",
		InheritFrom = { "GiftTrait" },
		ForceBoonName = "ArtemisUpgrade",
		Uses = 1,
		RarityBonus =
		{
			RequiredGod = "ArtemisUpgrade",
			RareBonus = 0.3,
			EpicBonus = 0.1,
			LegendaryBonus = 0.1,
		}
	},

	ForceAphroditeBoonTrait =
	{
		Icon = "Keepsake_Rose",
		InheritFrom = { "GiftTrait" },
		ForceBoonName = "AphroditeUpgrade",
		Uses = 1,
		RarityBonus =
		{
			RequiredGod = "AphroditeUpgrade",
			RareBonus = 0.3,
			EpicBonus = 0.1,
			LegendaryBonus = 0.1,
		}
	},

	ForceAresBoonTrait =
	{
		Icon = "Keepsake_Vial",
		InheritFrom = { "GiftTrait" },
		ForceBoonName = "AresUpgrade",
		Uses = 1,
		RarityBonus =
		{
			RequiredGod = "AresUpgrade",
			RareBonus = 0.3,
			EpicBonus = 0.1,
			LegendaryBonus = 0.1,
		}
	},

	ForceAthenaBoonTrait =
	{
		Icon = "Keepsake_Pendant",
		InheritFrom = { "GiftTrait" },
		ForceBoonName = "AthenaUpgrade",
		Uses = 1,
		RarityBonus =
		{
			RequiredGod = "AthenaUpgrade",
			RareBonus = 0.3,
			EpicBonus = 0.1,
			LegendaryBonus = 0.1,
		}
	},

	ForceDionysusBoonTrait =
	{
		InheritFrom = { "GiftTrait" },
		ForceBoonName = "DionysusUpgrade",
		Uses = 1,
		RarityBonus =
		{
			RequiredGod = "DionysusUpgrade",
			RareBonus = 0.3,
			EpicBonus = 0.1,
			LegendaryBonus = 0.1,
		}
	},

	ForcePoseidonBoonTrait =
	{
		Icon = "Keepsake_Conch",
		InheritFrom = { "GiftTrait" },
		ForceBoonName = "PoseidonUpgrade",
		Uses = 1,
		RarityBonus =
		{
			RequiredGod = "PoseidonUpgrade",
			RareBonus = 0.3,
			EpicBonus = 0.1,
			LegendaryBonus = 0.1,
		}
	},

	InfiniteAmmoTrait =
	{
		InfiniteAmmo = true,
	},

	ReturnAmmoTrait =
	{
		ReturnAmmoChance = 0.15,
		ExtractValues =
		{
			{
				Key = "ReturnAmmoChance",
				ExtractAs = "TooltipAmmoChance",
				Format = "Percent",
			}
		},
		Cost = 250,
		CostIncreasePerStack = 250,
	},


	TemporaryImprovedWeaponTrait =
	{
		InheritFrom = { "ShopTrait" },
		Icon = "Shop_Jerky",
		Cost = 80,
		RemainingRooms = 3,
		PropertyChanges =
		{
			{
				WeaponNames = HeroPhysicalWeapons,
				WeaponProperty = "DamageMultiplier",
				BaseValue = 0.40,
				IdenticalMultiplier =
				{
					Value = DuplicateMultiplier,
				},
				ExtractValue =
				{
					ExtractAs = "TooltipDamageBonus",
					Format = "Percent",
				},
				ChangeType = "Add",
			},
		},
	},

	TemporaryWeaponLifeOnKillTrait =
	{
		InheritFrom = { "ShopTrait" },
		Icon = "Shop_Lamia",
		Cost = 15,
		RemainingRooms = 3,
		DropOnKill = {
			Chance = 0.15,
			DropCap = 1,
			Name = "HealDropMinor",
			ExtractValues =
			{
				{
					Key = "Chance",
					ExtractAs = "TooltipDropChance",
					Format = "Percent",
				}
			}
		},
		ExtractValues =
		{
			{
				Key = "RemainingRooms",
				ExtractAs = "TooltipChambers",
			}
		}
	},

	TemporaryImprovedRangedTrait =
	{
		InheritFrom = { "ShopTrait" },
		Icon = "Shop_Braid",
		Cost = 40,
		RemainingRooms = 3,
		PropertyChanges =
		{
{
				WeaponNames = HeroNonPhysicalWeapons,
				WeaponProperty = "DamageMultiplier",
				BaseValue = 0.60,
				IdenticalMultiplier =
				{
					Value = DuplicateMultiplier,
				},
				ExtractValue =
				{
					ExtractAs = "TooltipDamageBonus",
					Format = "Percent",
				},
				ChangeType = "Add",
			},
		}
	},

	TemporaryBonusDamageTrait =
	{
		InheritFrom = { "ShopTrait" },
		Cost = 30,
		RemainingRooms = 3,
		PropertyChanges =
		{
			{
				UnitProperty = "DamageOutputMultiplier",
				ChangeValue = 0.50,
				ChangeType = "Add",
				ExtractValue =
				{
					ExtractAs = "TooltipDamage",
					Format = "Percent"
				}
			},
		},
	},

	TemporaryDoorHealTrait =
	{
		InheritFrom = { "ShopTrait" },
		Icon = "Shop_Stein",
		RemainingUses = 3,
		UsesAsRooms = true,
		DoorHeal = 0.15,
		Cost = 70,
		ExtractValues =
		{
			{
				Key = "DoorHeal",
				ExtractAs = "TooltipHeal",
				Format = "Percent",
			}
		},
	},

	TemporaryMoreAmmoTrait =
	{
		InheritFrom = { "ShopTrait" },
		Icon = "Shop_Stone",
		Cost = 20,
		RemainingRooms = 3,
		PropertyChanges =
		{
			{
				WeaponNames = HeroNonPhysicalWeapons,
				WeaponProperty = "MaxAmmo",
				ChangeValue = 1,
				ChangeType = "Add",
				ExtractValue =
				{
					ExtractAs = "TooltipAmmo",
				}
			},
		},
	},

	TemporaryTempHealthTrait =
	{
		InheritFrom = { "ShopTrait" },
		Cost = 50,
		RemainingRooms = 3,
	},

	TemporaryForcedChallengeSwitchTrait =
	{
		InheritFrom = { "ShopTrait" },
		Icon = "Shop_Emblem",
		Cost = 50,
		RemainingRooms = 2,
		ForceChallengeSwitch = true,
	},

	TemporaryForcedSecretDoorTrait =
	{
		InheritFrom = { "ShopTrait" },
		Icon = "Shop_Lamp",
		Cost = 40,
		RemainingRooms = 1,
		ForceSecretDoor = true,
	},

	TemporaryMoveSpeedTrait =
	{
		InheritFrom = { "ShopTrait" },
		Icon = "Shop_Vial",
		Cost = 10,
		RemainingRooms = 3,
		PropertyChanges =
		{
			{
				UnitProperty = "Speed",
				ChangeValue = 120,
				ChangeType = "Add",
				ExtractValue =
				{
					ExtractAs = "TooltipSpeed",
					Format = "PercentOfBase",
					BaseType = "Unit",
					BaseName = "_PlayerUnit",
					BaseProperty = "Speed",
				}
			},
		}
	},

	TemporaryBoonRarityTrait =
	{
		InheritFrom = { "ShopTrait" },
		Icon = "Shop_Yarn",
		Cost = 70,
		RarityBonus =
		{
			RareBonus = 1,
			EpicBonus = 0.25,
			LegendaryBonus = 0.1,
		},
		RemainingUses = 1,
	},

	-- Weapon Traits --

	-- Sword

	SwordCriticalTrait =
	{
		InheritFrom = { "WeaponTrait" },
		Icon = "Boon_Zeus_05",
		RequiredWeapon = "SwordWeapon",
		PropertyChanges =
		{
			{
				WeaponNames = { "SwordWeapon3" },
				ProjectileProperty = "CriticalHitChance",
				BaseMin = 1,
				BaseMax = 1,
			},
		},
	},

	SwordHealthBufferDamageTrait =
	{
		InheritFrom = { "WeaponTrait" },
		Icon = "Weapon_Sword_06",
		RequiredWeapon = "SwordWeapon",
		HealthBufferDamageMultiplier =
		{
			ValidWeapons = HeroPhysicalWeapons,
			Multiplier = 4,
		},
	},

	SwordCriticalParryTrait =
	{
		InheritFrom = { "WeaponTrait" },
		Icon = "Weapon_Sword_05",
		RequiredWeapon = "SwordWeapon",
		PropertyChanges =
		{
			{
				WeaponNames = { "SwordParry" },
				EffectName = "SwordPostParryCritical",
				EffectProperty = "Active",
				ChangeValue = true,
			},
			{
				WeaponNames = { "SwordParry" },
				EffectName = "SwordPostParryCritical",
				EffectProperty = "Duration",
				ChangeValue = 3.0,
				ExtractValue =
				{
					ExtractAs = "TooltipDuration",
				}
			},
		},
	},

	SwordDoubleDashAttackTrait =
	{
		InheritFrom = { "WeaponTrait" },
		Icon = "Weapon_Sword_07",
		RequiredWeapon = "SwordWeapon",
		PropertyChanges =
		{
			{
				WeaponName = "SwordWeaponDash",
				WeaponProperty = "NumProjectiles",
				ChangeValue = 2,
				ChangeType = "Absolute",
			},

			{
				WeaponName = "SwordWeaponDash",
				WeaponProperty = "ProjectileInterval",
				ChangeValue = 0.1,
				ChangeType = "Absolute",
			},

			{
				WeaponName = "SwordWeaponDash",
				ProjectileProperty = "CriticalHitChance",
				BaseMin = 1,
				BaseMax = 1,
			},
		},
	},

	-- Not Used
	SwordThirdStrikeChargeTrait =
	{
		InheritFrom = { "WeaponTrait" },
		Icon = "Boon_Zeus_05",
		RequiredWeapon = "SwordWeapon",
		PropertyChanges =
		{
			{
				WeaponNames = { "SwordWeapon3" },
				WeaponProperty = "FireOnRelease",
				ChangeValue = true,
				ChangeType = "Absolute",
			},
			{
				WeaponNames = { "SwordWeapon3" },
				WeaponProperty = "ChargeTime",
				ChangeValue = 0.6,
				ChangeType = "Absolute",
			},
			{
				WeaponNames = { "SwordWeapon3" },
				WeaponProperty = "LockTriggerForCharge",
				ChangeValue = false,
				ChangeType = "Absolute",
			},
			{
				WeaponNames = { "SwordWeapon3" },
				WeaponProperty = "ForceReleaseOnSwap",
				ChangeValue = false,
				ChangeType = "Absolute",
			},
			{
				WeaponNames = { "SwordWeapon3" },
				WeaponProperty = "ControlWindow",
				ChangeValue = 0.4,
				ChangeType = "Absolute",
			},
			{
				WeaponNames = { "SwordWeapon3" },
				WeaponProperty = "ChargeDamageMultiplier",
				ChangeValue = 4.0,
				ChangeType = "Absolute",
			},
			{
				WeaponNames = { "SwordWeapon3" },
				WeaponProperty = "MinChargeToFire",
				ChangeValue = 0.2,
				ChangeType = "Absolute",
			},

			{
				WeaponName = "SwordDisable2",
				EffectName = "SwordDisableCancelableAndLockTrigger2",
				EffectProperty = "Active",
				ChangeValue = false,
				ChangeType = "Absolute",
			},

			{
				WeaponName = "SwordWeapon2",
				EffectName = "SwordDisableCancelableAndLockTrigger2",
				EffectProperty = "Active",
				ChangeValue = false,
				ChangeType = "Absolute",
			},

			--[[
			{
				WeaponName = "SwordWeapon2",
				EffectName = "SwordDisableCancelableAndLockTriggerChargeAttack",
				EffectProperty = "Active",
				ChangeValue = true,
				ChangeType = "Absolute",
			},
			]]

			{
				WeaponName = "SwordWeapon2",
				EffectName = "SwordDisableCancelableAndLockTrigger2",
				EffectProperty = "Active",
				ChangeValue = false,
				ChangeType = "Absolute",
			},
		},
	},

	SwordTwoComboTrait =
	{
		InheritFrom = { "WeaponTrait" },
		Icon = "Weapon_Sword_01",
		RequiredWeapon = "SwordWeapon",
		PropertyChanges =
		{
			{
				WeaponName = "SwordWeapon2",
				WeaponProperty = "SwapOnFire",
				ChangeValue = "SwordWeapon",
				ChangeType = "Absolute",
			},
			{
				WeaponNames = { "SwordWeapon", "SwordWeapon2" },
				WeaponProperty = "ChargeTime",
				ChangeValue = 0.5,
				ChangeType = "Multiply",
			},
		},
	},

	SwordSecondaryAreaDamageTrait =
	{
		InheritFrom = { "WeaponTrait" },
		Icon = "Weapon_Sword_08",
		RequiredWeapon = "SwordWeapon",
		PropertyChanges =
		{
			{
				WeaponName = "SwordParry",
				ProjectileProperty = "DamageRadius",
				ChangeValue = 1.4,
				ChangeType = "Multiply",
			},
			{
				WeaponName = "SwordParry",
				ProjectileProperty = "DamageLow",
				ChangeValue = 2.0,
				ChangeType = "Multiply",
			},
			{
				WeaponName = "SwordParry",
				ProjectileProperty = "DamageHigh",
				DeriveValueFrom = "DamageLow",
			},
		},
	},

	SwordHeavySecondStrikeTrait =
	{
		InheritFrom = { "WeaponTrait" },
		Icon = "Weapon_Sword_03",
		RequiredWeapon = "SwordWeapon",
		SetupFunction =
		{
			Name = "PermanentSwitchWeapon",
			Args = "SwordWeapon2",
			RunOnce = true
		},
		ReplaceMeleeWeapon = "SwordWeapon2",
		PropertyChanges =
		{
			{
				WeaponName = "SwordWeaponDash",
				WeaponProperty = "SwapOnFire",
				ChangeValue = "SwordWeapon2",
				ChangeType = "Absolute",
				ExcludeLinked = true,
			},
			{
				WeaponName = "SwordWeapon2",
				WeaponProperty = "SlotType",
				ChangeValue = "THIRD",
				ChangeType = "Absolute",
				ExcludeLinked = true,
			},
			{
				WeaponName = "SwordWeapon2",
				WeaponProperty = "ControlWindow",
				ChangeValue = 0,
				ChangeType = "Absolute",
				ExcludeLinked = true,
			},
			{
				WeaponName = "SwordWeapon2",
				WeaponProperty = "SwapOnFire",
				ChangeValue = "null",
				ChangeType = "Absolute",
				ExcludeLinked = true,
			},
			{
				WeaponName = "SwordWeapon2",
				WeaponProperty = "ChargeTime",
				ChangeValue = 0.26,
				ChangeType = "Absolute",
				ExcludeLinked = true,
			},

			{
				WeaponName = "SwordWeapon2",
				WeaponProperty = "Cooldown",
				ChangeValue = 0.32,
				ChangeType = "Absolute",
				ExcludeLinked = true,
			},
			{
				WeaponName = "SwordWeapon",
				EffectName = "SwordDisableCancelableAndLockTrigger",
				EffectProperty = "Active",
				ChangeValue = false,
				ChangeType = "Absolute",
				ExcludeLinked = true,
			},

			{
				WeaponName = "SwordWeapon2",
				EffectName = "SwordSelfSlow",
				EffectProperty = "Active",
				ChangeValue = false,
				ChangeType = "Absolute",
				ExcludeLinked = true,
			},

			{
				WeaponName = "SwordWeapon2",
				EffectName = "SwordDisable",
				EffectProperty = "Active",
				ChangeValue = false,
				ChangeType = "Absolute",
				ExcludeLinked = true,
			},

			{
				WeaponName = "SwordWeapon2",
				EffectName = "SwordDisableHeavy",
				EffectProperty = "Active",
				ChangeValue = true,
				ChangeType = "Absolute",
				ExcludeLinked = true,
			},


			{
				WeaponName = "SwordWeapon2",
				ProjectileProperty = "ImpactVelocity",
				ChangeValue = 1300,
				ChangeType = "Absolute",
				ExcludeLinked = true,
			},

			{
				WeaponName = "SwordWeapon2",
				ProjectileProperty = "DamageMultiplier",
				ChangeValue = 4,
				ChangeType = "Absolute",
				ExcludeLinked = true,
			},

		},
	},

	SwordSecondaryBlinkTrait =
	{
		InheritFrom = { "WeaponTrait" },
		Icon = "Weapon_Sword_04",
		RequiredWeapon = "SwordWeapon",
		PropertyChanges =
		{
			{
				WeaponName = "SwordParry",
				EffectName = "SwordBlink",
				EffectProperty = "Active",
				ChangeValue = true,
				ChangeType = "Absolute",
			},
			{
				WeaponName = "SwordParry",
				WeaponProperty = "UseTargetAngle",
				ChangeValue = true,
				ChangeType = "Absolute",
			},
			{
				WeaponName = "SwordParry",
				WeaponProperty = "CanUseKeyboardAim",
				ChangeValue = true,
				ChangeType = "Absolute",
			},
		},
	},

	SwordSecondaryReflectionTrait =
	{
		InheritFrom = { "WeaponTrait" },
		Icon = "Weapon_Sword_08",
		RequiredWeapon = "SwordWeapon",
		PropertyChanges =
		{
			{
				WeaponName = "SwordParry",
				EffectName = "SwordParrySelfReflection",
				EffectProperty = "Duration",
				BaseValue = 3,
				ChangeType = "Multiply",
				IdenticalMultiplier =
				{
					Value = DuplicateMultiplier,
				},
				ExtractValue =
				{
					ExtractAs = "TooltipDuration",
				}
			},
		},
		EnemyPropertyChanges =
		{
			{
				UnitProperty = "FriendlyDamageTakenMultiplier",
				BaseMin = 3.0,
				BaseMax = 3.0,
				SourceIsMultiplier = true,
				IdenticalMultiplier =
				{
					Value = DuplicateMultiplier,
				},
				ChangeType = "MultiplyBase",
				ExtractValue =
				{
					ExtractAs = "TooltipDamageIncrease",
					Format = "PercentDelta",
				}
			},
		}
	},

	SwordLifestealTrait =
	{
		InheritFrom = { "WeaponTrait" },
		Icon = "Weapon_Sword_09",
		RequiredWeapon = "SwordWeapon",
		PropertyChanges =
		{
			{
				WeaponName = "SwordWeapon3",
				ProjectileProperty = "LifeSteal",
				ChangeValue = 0.1,
				ChangeType = "Absolute",
			},
			{
				LifeProperty = "MaxHealth",
				ChangeValue = 0.5,
				ChangeType = "Multiply",
				ExtractValue =
				{
					ExtractAs = "TooltipHealth",
				}
			},
			{
				LuaProperty = "MaxHealthMultiplier",
				DeriveValueFrom = "MaxHealth",
			},
		},
	},

	-- Bow


	BowCloseRangeDamageTrait =
	{
		InheritFrom = { "WeaponTrait" },
		Icon = "Weapon_Bow_01",
		RequiredWeapon = "BowWeapon",
		PropertyChanges =
		{
			{
				WeaponNames = { "BowWeapon", "BowWeaponDash" },
				ProjectileProperty = "ProximityDamageMultiplier",
				ChangeValue = 3.5,
				ChangeType = "Absolute",
				ExcludeLinked = true,
				ExtractValue =
				{
					ExtractAs = "TooltipDamageIncrease",
					Format = "Percent",
				},
			},
			{
				WeaponNames = { "BowWeapon", "BowWeaponDash" },
				ProjectileProperty = "ProximityThreshold",
				ChangeValue = 300,
				ChangeType = "Absolute",
				ExcludeLinked = true,
			},
		},
	},

	BowLongRangeDamageTrait =
	{
		InheritFrom = { "WeaponTrait" },
		Icon = "Weapon_Bow_02",
		RequiredWeapon = "BowWeapon",
		PropertyChanges =
		{
			{
				WeaponNames = { "BowWeapon", "BowWeaponDash" },
				ProjectileProperty = "DistanceDamageMultiplier",
				ChangeValue = 2,
				ChangeType = "Absolute",
				ExcludeLinked = true,
			},
			{
				WeaponNames = { "BowWeapon", "BowWeaponDash" },
				ProjectileProperty = "DistanceThreshold",
				ChangeValue = 525,
				ChangeType = "Absolute",
				ExcludeLinked = true,
			},
		},
	},

	BowSlowChargeDamageTrait =
	{
		InheritFrom = { "WeaponTrait" },
		Icon = "Weapon_Bow_03",
		RequiredWeapon = "BowWeapon",
		PropertyChanges =
		{
			{
				WeaponNames = { "BowWeapon", "BowWeaponDash" },
				WeaponProperty = "ChargeTime",
				ChangeValue = 2.0,
				ChangeType = "Multiply",
				ExcludeLinked = true,
			},

			{
				WeaponNames = { "BowWeapon", "BowWeaponDash" },
				ProjectileProperty = "DamageLow",
				ChangeValue = 3.0,
				ChangeType = "Multiply",
				ExcludeLinked = true,
				ExtractValue =
				{
					ExtractAs = "TooltipDamageIncrease",
					Format = "Percent",
				},
			},

			{
				WeaponNames = { "BowWeapon", "BowWeaponDash" },
				WeaponProperty = "MinChargeToFire",
				ChangeValue = 0.5,
				ChangeType = "Multiply",
				ExcludeLinked = true,
			},

			{
				WeaponNames = { "BowWeapon", "BowWeaponDash" },
				ProjectileProperty = "DamageHigh",
				DeriveValueFrom = "DamageLow",
				ExcludeLinked = true,
			},
		},
	},

	BowTapFireTrait =
	{
		InheritFrom = { "WeaponTrait" },
		Icon = "Weapon_Bow_04",
		RequiredWeapon = "BowWeapon",
		PropertyChanges =
		{
			{
				WeaponNames = { "BowWeapon", "BowWeaponDash" },
				WeaponProperty = "LockTriggerForCharge",
				ChangeValue = true,
				ChangeType = "Absolute",
				ExcludeLinked = true,
			},

			{
				WeaponNames = { "BowWeapon", "BowWeaponDash" },
				WeaponProperty = "FireOnRelease",
				ChangeValue = false,
				ChangeType = "Absolute",
				ExcludeLinked = true,
			},

			{
				WeaponNames = { "BowWeapon", "BowWeaponDash" },
				WeaponProperty = "FullyAutomatic",
				ChangeValue = false,
				ChangeType = "Absolute",
				ExcludeLinked = true,
			},

			{
				WeaponNames = { "BowWeapon", "BowWeaponDash" },
				WeaponProperty = "ShowFreeAimLine",
				ChangeValue = false,
				ChangeType = "Absolute",
				ExcludeLinked = true,
			},

			{
				WeaponNames = { "BowWeapon", "BowWeaponDash" },
				WeaponProperty = "MinChargeToFire",
				ChangeValue = 1.0,
				ChangeType = "Absolute",
				ExcludeLinked = true,
			},

			{
				WeaponNames = { "BowWeapon", "BowWeaponDash" },
				WeaponProperty = "ChargeTime",
				ChangeValue = 0.2,
				ChangeType = "Absolute",
				ExcludeLinked = true,
			},

			{
				WeaponNames = { "BowWeapon", "BowWeaponDash" },
				WeaponProperty = "ReloadTime",
				ChangeValue = 0.25,
				ChangeType = "Absolute",
				ExcludeLinked = true,
			},

			{
				WeaponName = "BowWeapon",
				WeaponProperty = "ClipSize",
				ChangeValue = 3,
				ChangeType = "Absolute",
				ExcludeLinked = true,
			},

			{
				WeaponNames = { "BowWeapon", "BowWeaponDash" },
				WeaponProperty = "ChargeDamageMultiplier",
				ChangeValue = 2.4,
				ChangeType = "Absolute",
				ExcludeLinked = true,
			},

			{
				WeaponNames = { "BowWeapon", "BowWeaponDash" },
				WeaponProperty = "PerfectChargeWindowDuration",
				ChangeValue = 0.0,
				ChangeType = "Absolute",
				ExcludeLinked = true,
			},
		},
	},

	BowPenetrationTrait =
	{
		InheritFrom = { "WeaponTrait" },
		Icon = "Weapon_Bow_05",
		RequiredWeapon = "BowWeapon",
		HealthBufferDamageMultiplier =
		{
			ValidWeapons = { "BowWeapon", "BowWeaponDash" },
			Multiplier = 2,
		},
		PropertyChanges =
		{
			{
				WeaponNames = { "BowWeapon", "BowWeaponDash" },
				ProjectileProperty = "UnlimitedUnitPenetration",
				ChangeValue = true,
				ChangeType = "Absolute",
				ExcludeLinked = true,
			},
		},
	},

	BowPowerShotTrait =
	{
		InheritFrom = { "WeaponTrait" },
		Icon = "Weapon_Bow_06",
		RequiredWeapon = "BowWeapon",
		PropertyChanges =
		{
			{
				WeaponNames = { "BowWeapon", "BowWeaponDash" },
				WeaponProperty = "PerfectChargeDamageMultiplier",
				ChangeValue = 2.5,
				ChangeType = "Absolute",
				ExcludeLinked = true,
				ExtractValue =
				{
					ExtractAs = "TooltipDamageIncrease",
					Format = "Percent",
				},
			},
		},
	},

	BowSecondaryBarrageTrait =
	{
		InheritFrom = { "WeaponTrait" },
		Icon = "Weapon_Bow_07",
		RequiredWeapon = "BowWeapon",
		PropertyChanges =
		{
			{
				WeaponName = "BowSplitShot",
				WeaponProperty = "NumProjectiles",
				ChangeValue = 2,
				ChangeType = "Multiply",
			},

			{
				WeaponName = "BowSplitShot",
				WeaponProperty = "ProjectileAngleOffset",
				ChangeValue = 0.5,
				ChangeType = "Multiply",
			},
		},
	},

	BowDoubleShotTrait =
	{
		InheritFrom = { "WeaponTrait" },
		Icon = "Weapon_Bow_08",
		RequiredWeapon = "BowWeapon",
		PropertyChanges =
		{
			{
				WeaponNames = { "BowWeapon", "BowWeaponDash" },
				WeaponProperty = "NumProjectiles",
				ChangeValue = 2,
				ChangeType = "Absolute",
				ExcludeLinked = true,
			},

			{
				WeaponNames = { "BowWeapon", "BowWeaponDash" },
				WeaponProperty = "ProjectileInterval",
				ChangeValue = 0,
				ChangeType = "Absolute",
				ExcludeLinked = true,
			},

			{
				WeaponNames = { "BowWeapon", "BowWeaponDash" },
				WeaponProperty = "ProjectileSpacing",
				ChangeValue = 28,
				ChangeType = "Absolute",
				ExcludeLinked = true,
			},

			{
				WeaponName = "BowWeapon",
				EffectName = "BowWeaponDisable",
				EffectProperty = "Active",
				ChangeValue = false,
				ChangeType = "Absolute",
				ExcludeLinked = true,
			},

			{
				WeaponName = "BowWeapon",
				EffectName = "BowWeaponDisableCancelable",
				EffectProperty = "Active",
				ChangeValue = false,
				ChangeType = "Absolute",
				ExcludeLinked = true,
			},

			{
				WeaponName = "BowWeapon",
				EffectName = "BowWeaponDisablePerfectCharge",
				EffectProperty = "Active",
				ChangeValue = false,
				ChangeType = "Absolute",
				ExcludeLinked = true,
			},
			{
				WeaponName = "BowWeapon",
				EffectName = "BowWeaponDisableCancelablePerfectCharge",
				EffectProperty = "Active",
				ChangeValue = false,
				ChangeType = "Absolute",
				ExcludeLinked = true,
			},

			{
				WeaponName = "BowWeapon",
				EffectName = "BowDoubleShotDisable",
				EffectProperty = "Active",
				ChangeValue = true,
				ChangeType = "Absolute",
				ExcludeLinked = true,
			},

			{
				WeaponName = "BowWeapon",
				EffectName = "BowDoubleShotDisableCancelable",
				EffectProperty = "Active",
				ChangeValue = true,
				ChangeType = "Absolute",
				ExcludeLinked = true,
			},
		},
	},

	BowTripleShotTrait =
	{
		InheritFrom = { "WeaponTrait" },
		Icon = "Weapon_Bow_09",
		RequiredWeapon = "BowWeapon",
		PropertyChanges =
		{
			{
				WeaponNames = { "BowWeapon", "BowWeaponDash" },
				WeaponProperty = "NumProjectiles",
				ChangeValue = 3,
				ChangeType = "Absolute",
				ExcludeLinked = true,
			},

			{
				WeaponNames = { "BowWeapon", "BowWeaponDash" },
				WeaponProperty = "ProjectileInterval",
				ChangeValue = 0.03,
				ChangeType = "Absolute",
				ExcludeLinked = true,
			},

			{
				WeaponNames = { "BowWeapon", "BowWeaponDash" },
				WeaponProperty = "ProjectileSpacing",
				ChangeValue = 0,
				ChangeType = "Absolute",
				ExcludeLinked = true,
			},

			{
				WeaponNames = { "BowWeapon", "BowWeaponDash" },
				WeaponProperty = "ProjectileAngleOffset",
				ChangeValue = 0.32,
				ChangeType = "Absolute",
				ExcludeLinked = true,
			},
		},
	},

	-- Shield

	ShieldDamageReductionTrait =
	{
		InheritFrom = { "WeaponTrait" },
		Icon = "Weapon_Shield_01",
		RequiredWeapon = "ShieldWeapon",
		EnemyPropertyChanges =
		{
			{
				UnitProperty = "EnemyDamageOutputMultiplier",
				BaseValue = 0.80,
				SourceIsMultiplier = true,
				IdenticalMultiplier =
				{
					Value = DuplicateMultiplier,
				},
				ChangeType = "MultiplyBase",
				ExtractValue =
				{
					ExtractAs = "TooltipDamageReduction",
					Format = "NegativePercentDelta",
				}
			},
		},
		AllApplicableTargets = true,
	},

	ShieldDamageBarrierTrait =
	{
		InheritFrom = { "WeaponTrait" },
		Icon = "Weapon_Shield_02",
		RequiredWeapon = "ShieldWeapon",
		AddOnHitWeapons = { "ShieldBarrier" },
	},

	ShieldThrowFastTrait =
	{
		InheritFrom = { "WeaponTrait" },
		Icon = "Weapon_Shield_04",
		RequiredWeapon = "ShieldWeapon",
		PropertyChanges =
		{
			{
				WeaponName = "ShieldThrow",
				ProjectileProperty = "NumJumps",
				ChangeValue = 2.0,
				ChangeType = "Multiply",
			},
		},
	},
	
	ShieldThrowSingleTargetTrait =
	{
		InheritFrom = { "WeaponTrait" },
		Icon = "Weapon_Shield_07",
		RequiredWeapon = "ShieldWeapon",
		PropertyChanges =
		{
			{
				WeaponName = "ShieldThrow",
				ProjectileProperty = "NumJumps",
				ChangeValue = 1,
				ChangeType = "Absolute",
			},
			{
				WeaponName = "ShieldThrow",
				ProjectileProperty = "Speed",
				ChangeValue = 1.5,
				ChangeType = "MultiplyBase"
			},
			{
				WeaponName = "ShieldThrow",
				WeaponProperty = "DisableOwnerForDuration",
				ChangeValue = 0.3,
				ChangeType = "MultiplyBase"
			},
		},
	},

	ShieldThrowJumpDamageTrait =
	{
		InheritFrom = { "WeaponTrait" },
		Icon = "Weapon_Shield_09",
		RequiredWeapon = "ShieldWeapon",
		PropertyChanges =
		{
			{
				WeaponName = "ShieldThrow",
				ProjectileProperty = "JumpDamageMultiplier",
				ChangeValue = 2.0,
				ChangeType = "Absolute",
				ExtractValue =
				{
					ExtractAs = "TooltipDamageIncrease",
					Format = "PercentDelta",
				},
			},
		},
	},

	ShieldThrowExplode =
	{
		InheritFrom = { "WeaponTrait" },
		Icon = "Weapon_Shield_04",
		RequiredWeapon = "ShieldWeapon",
		PropertyChanges =
		{
			{
				WeaponName = "ShieldThrow",
				ProjectileProperty = "DamageRadius",
				ChangeValue = 350,
				ChangeType = "Absolute",
			},
			{
				WeaponName = "ShieldThrow",
				ProjectileProperty = "DetonateGraphic",
				ChangeValue = "MineExplosionFadeDecal",
				ChangeType = "Absolute",
			},
		},
	},
	ShieldChargeSpeedTrait =
	{
		InheritFrom = { "WeaponTrait" },
		Icon = "Weapon_Shield_05",
		RequiredWeapon = "ShieldWeapon",
		PropertyChanges =
		{
			{
				WeaponName = "ShieldWeaponRush",
				WeaponProperty = "ChargeTime",
				ChangeValue = 0.30,
				ChangeType = "Multiply",
			},
		},
	},

	ShieldBashReflectTrait =
	{
		InheritFrom = { "WeaponTrait" },
		Icon = "Weapon_Shield_07",
		RequiredWeapon = "ShieldWeapon",
		EnemyPropertyChanges =
		{
			{
				UnitProperty = "FriendlyDamageTakenMultiplier",
				BaseMin = 5.0,
				BaseMax = 5.0,
				SourceIsMultiplier = true,
				IdenticalMultiplier =
				{
					Value = DuplicateMultiplier,
				},
				ChangeType = "MultiplyBase",
				ExtractValue =
				{
					ExtractAs = "TooltipDamageIncrease",
					Format = "Percent",
				}
			},
		}
	},

	ShieldBashDamageTrait =
	{
		InheritFrom = { "WeaponTrait" },
		Icon = "Weapon_Shield_06",
		RequiredWeapon = "ShieldWeapon",
		PropertyChanges =
		{
			{
				WeaponNames = { "ShieldWeapon", "ShieldWeaponDash" },
				ProjectileProperty = "ImpactVelocity",
				ChangeValue = 0,
				ChangeType = "Absolute",
				ExcludeLinked = true,
			},
			{
				WeaponNames = { "ShieldWeapon", "ShieldWeaponDash" },
				ProjectileProperty = "DamageMultiplier",
				ChangeValue = 1.5,
				ChangeType = "Absolute",
				ExcludeLinked = true,
				ExtractValue =
				{
					ExtractAs = "TooltipDamageIncrease",
					Format = "Percent",
				},
			},
		},
	},

	ShieldSlowChargeDamage =
	{
		InheritFrom = { "WeaponTrait" },
		Icon = "Weapon_Shield_08",
		RequiredWeapon = "ShieldWeapon",
		PropertyChanges =
		{
			{
				WeaponName = "ShieldWeaponRush",
				WeaponProperty = "ChargeTime",
				ChangeValue = 2.0,
				ChangeType = "Multiply",
			},
			{
				WeaponName = "ShieldWeaponRush",
				ProjectileProperty = "DamageLow",
				ChangeValue = 10,
				ChangeType = "Absolute",
			},

			{
				WeaponName = "ShieldWeaponRush",
				ProjectileProperty = "DamageHigh",
				DeriveValueFrom = "DamageLow",
			},
		},
	},

	-- Spear

	SpearMultiAttack =
	{
		InheritFrom = { "WeaponTrait" },
		Icon = "Weapon_Spear_01",
		RequiredWeapon = "SpearWeapon",
		PropertyChanges =
		{
			{
				WeaponNames = { "SpearWeapon", "SpearWeapon2", "SpearWeapon3" },
				WeaponProperty = "NumProjectiles",
				ChangeValue = 2,
				ChangeType = "Absolute",
				ExcludeLinked = true,
			},

			{
				WeaponNames = { "SpearWeapon", "SpearWeapon2", "SpearWeapon3" },
				WeaponProperty = "ProjectileInterval",
				ChangeValue = 0.08,
				ChangeType = "Absolute",
				ExcludeLinked = true,
			},

			{
				WeaponNames = { "SpearWeapon", "SpearWeapon2", "SpearWeapon3" },
				WeaponProperty = "AddOnFire",
				ChangeValue = "null",
				ChangeType = "Absolute",
				ExcludeLinked = true,
			},

			{
				WeaponNames = { "SpearWeapon", "SpearWeapon2", "SpearWeapon3" },
				WeaponProperty = "FullyAutomatic",
				ChangeValue = true,
				ChangeType = "Absolute",
				ExcludeLinked = true,
			},
		},
	},

	SpearReachAttack =
	{
		InheritFrom = { "WeaponTrait" },
		Icon = "Weapon_Spear_03",
		RequiredWeapon = "SpearWeapon",
		PropertyChanges =
		{
			{
				WeaponNames = { "SpearWeapon", "SpearWeapon2", "SpearWeapon3" },
				ProjectileProperty = "Range",
				ChangeValue = 1.4,
				ChangeType = "Multiply",
				ExcludeLinked = true,
			},
			{
				WeaponNames = { "SpearWeapon", "SpearWeapon2", "SpearWeapon3" },
				WeaponProperty = "AutoLockRange",
				ChangeValue = 1.4,
				ChangeType = "Multiply",
				ExcludeLinked = true,
			},
			{
				WeaponNames = { "SpearWeapon", "SpearWeapon2", "SpearWeapon3" },
				ProjectileProperty = "DistanceDamageMultiplier",
				ChangeValue = 1.3,
				ChangeType = "Absolute",
				ExcludeLinked = true,
				ExtractValue =
				{
					ExtractAs = "TooltipDamageBonus",
					Format = "Percent",
				},
			},
			{
				WeaponNames = { "SpearWeapon", "SpearWeapon2", "SpearWeapon3" },
				ProjectileProperty = "DistanceThreshold",
				ChangeValue = 475,
				ChangeType = "Absolute",
				ExcludeLinked = true,
			},
		},
	},

	SpearThrowFarRangeDamage =
	{
		InheritFrom = { "WeaponTrait" },
		Icon = "Weapon_Spear_02",
		RequiredWeapon = "SpearWeapon",
		PropertyChanges =
		{
			{
				WeaponName = "SpearWeaponThrow",
				ProjectileProperty = "DistanceDamageMultiplier",
				ChangeValue = 2,
				ChangeType = "Absolute",
				ExcludeLinked = true,
				ExtractValue =
				{
					ExtractAs = "TooltipDamageBonus",
					Format = "Percent",
				},
			},
			{
				WeaponName = "SpearWeaponThrow",
				ProjectileProperty = "DistanceThreshold",
				ChangeValue = 525,
				ChangeType = "Absolute",
				ExcludeLinked = true,
			},
			{
				WeaponName = "SpearWeaponThrow",
				ProjectileProperty = "ProximityDamageMultiplier",
				ChangeValue = 0.333,
				ChangeType = "Absolute",
				ExcludeLinked = true,
			},
			{
				WeaponName = "SpearWeaponThrow",
				ProjectileProperty = "ProximityThreshold",
				ChangeValue = 325,
				ChangeType = "Absolute",
				ExcludeLinked = true,
			},
		},
	},

	SpearThrowExplode =
	{
		InheritFrom = { "WeaponTrait" },
		Icon = "Weapon_Spear_09",
		RequiredWeapon = "SpearWeapon",
		PropertyChanges =
		{
			{
				WeaponName = "SpearWeaponThrow",
				ProjectileProperty = "DamageRadius",
				ChangeValue = 450,
				ChangeType = "Absolute",
				ExcludeLinked = true,
			},
			{
				WeaponName = "SpearWeaponThrow",
				ProjectileProperty = "DamageRadiusScaleX",
				ChangeValue = 0.9,
				ChangeType = "Absolute",
				ExcludeLinked = true,
			},
			{
				WeaponName = "SpearWeaponThrow",
				ProjectileProperty = "DamageRadiusScaleY",
				ChangeValue = 0.5,
				ChangeType = "Absolute",
				ExcludeLinked = true,
			},
			{
				WeaponName = "SpearWeaponThrow",
				ProjectileProperty = "DetonateGraphic",
				ChangeValue = "MineExplosionFadeDecal",
				ChangeType = "Absolute",
				ExcludeLinked = true,
			},
			{
                WeaponName = "SpearWeaponThrow",
                ProjectileProperty = "DetonateSound",
                ChangeValue = "/SFX/Explosion1",
                ChangeType = "Absolute",
                ExcludeLinked = true,
            },
		},
	},

	SpearThrowBounce =
	{
		InheritFrom = { "WeaponTrait" },
		Icon = "Weapon_Spear_04",
		RequiredWeapon = "SpearWeapon",
		PropertyChanges =
		{
			{
				WeaponName = "SpearWeaponThrow",
				ProjectileProperty = "NumJumps",
				ChangeValue = 1,
				ChangeType = "Absolute",
			},
			{
				WeaponName = "SpearWeaponThrow",
				ProjectileProperty = "Speed",
				ChangeValue = 2,
				ChangeType = "Multiply",
			},
			{
				WeaponName = "SpearWeaponThrow",
				WeaponProperty = "ChargeTime",
				ChangeValue = 0.10,
				ChangeType = "Absolute",
			},
			{
				WeaponName = "SpearWeaponThrow",
				ProjectileProperty = "ExpireWhenOutOfJumps",
				ChangeValue = true,
				ChangeType = "Absolute",
			},
		},
	},

	SpearThrowPenetrate =
	{
		InheritFrom = { "WeaponTrait" },
		Icon = "Weapon_Spear_05",
		RequiredWeapon = "SpearWeapon",
		HealthBufferDamageMultiplier =
		{
			ValidWeapons = { "SpearWeaponThrow", "SpearWeaponThrowReturn" },
			Multiplier = 5,
		},
	},

	SpearThrowCritical =
	{
		InheritFrom = { "WeaponTrait" },
		Icon = "Weapon_Spear_06",
		RequiredWeapon = "SpearWeapon",
		PropertyChanges =
		{
			{
				WeaponNames = { "SpearWeaponThrow", "SpearWeaponThrowReturn" },
				ProjectileProperty = "CriticalHitChance",
				BaseMin = 1,
				BaseMax = 1,
				ExcludeLinked = true,
			},
		},
	},

	SpearSpinDamageRadius =
	{
		InheritFrom = { "WeaponTrait" },
		Icon = "Weapon_Spear_07",
		RequiredWeapon = "SpearWeapon",
		PropertyChanges =
		{
			{
				WeaponNames = { "SpearWeaponSpin", "SpearWeaponSpin2", "SpearWeaponSpin3" },
				ProjectileProperty = "DamageRadius",
				ChangeValue = 1.20,
				ChangeType = "Multiply",
			},
		},
	},

	SpearSpinChargeLevelTime =
	{
		InheritFrom = { "WeaponTrait" },
		Icon = "Weapon_Spear_08",
		RequiredWeapon = "SpearWeapon",
		PropertyChanges =
		{

		},
	},

}