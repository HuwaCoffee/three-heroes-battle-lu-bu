MetaUpgradeData =
{
	BaseMetaUpgrade =
	{
		UsePromptOffsetX = 60,
		UsePromptOffsetY = 15,
		KeyCost = 10,
	},

	HealthMetaUpgrade =
	{
		InheritFrom = { "BaseMetaUpgrade", },
		Skip = true,
		Cost = 10,
		CostIncreaseInterval = 1,
		CostIncrease = 10,
		Color = { 255, 255, 255, 255 },
		ShortTotal = "HealthMetaUpgrade_ShortTotal",
		TotalTooltip = "HealthMetaUpgrade_Total",
		DescriptionTooltip = "HealthMetaUpgrade_Description",
		IncreaseTooltip = "HealthMetaUpgrade_Increase",
		DecreaseTooltip = "HealthMetaUpgrade_Decrease",
		PropertyChanges =
		{
			{
				LifeProperty = "MaxHealth",
				ChangeValue = 10,
				ChangeType = "Add",
			},
		}
	},

	HealthEncounterEndRegenMetaUpgrade =
	{
		InheritFrom = { "BaseMetaUpgrade", },
		Skip = true,
		RequiredAccumulatedMetaPoints = 75,
		KeyCost = 3,
		CostTable = { 25, 75, 150, 500 },
		Color = { 255, 255, 255, 255 },
		ShortTotal = "HealthEncounterEndRegenMetaUpgrade_ShortTotal",
		ChangeValue = 10,
	},

	DoorHealMetaUpgrade =
	{
		InheritFrom = { "BaseMetaUpgrade", },
		Starting = true,
		--CostTable = { 20, 40, 60, 180, 320 },
		CostTable = { 10, 30, 80 },
		Color = { 255, 255, 255, 255 },
		ShortTotal = "DoorHealMetaUpgrade_ShortTotal",
		ChangeValue = 1,
	},

	HealthDropMetaUpgrade =
	{
		InheritFrom = { "BaseMetaUpgrade", },
		Skip = true,
		RequiredAccumulatedMetaPoints = 200,
		CostTable = { 50, 100, 150, 200, 300 },
		Color = { 255, 255, 255, 255 },
		ShortTotal = "HealthDropMetaUpgrade_ShortTotal",
		ChangeValue = 1.01,
		FormatAsPercent = true,
	},

	WeaponDamageMetaUpgrade =
	{
		InheritFrom = { "BaseMetaUpgrade", },
		Skip = true,
		Cost = 10,
		CostIncreaseInterval = 1,
		CostIncrease = 10,
		Color = { 255, 255, 255, 255 },
		ShortTotal = "WeaponDamageMetaUpgrade_ShortTotal",
		TotalTooltip = "WeaponDamageMetaUpgrade_Total",
		DescriptionTooltip = "WeaponDamageMetaUpgrade_Description",
		IncreaseTooltip = "WeaponDamageMetaUpgrade_Increase",
		DecreaseTooltip = "WeaponDamageMetaUpgrade_Decrease",
		PropertyChanges =
		{
			{
				WeaponNames = HeroPhysicalWeapons,
				ProjectileProperty = "DamageLow",
				ChangeValue = 1.10,
				ChangeType = "MultiplyBase",
			},
			{
				WeaponNames = HeroPhysicalWeapons,
				ProjectileProperty = "DamageHigh",
				ChangeValue = 1.10,
				ChangeType = "MultiplyBase",
			},
		},

	},

	DashAttackMetaUpgrade =
	{
		InheritFrom = { "BaseMetaUpgrade", },
		KeyCost = 3,
		CostTable = { 10, 30, 50, 70, 90 },
		ShortTotal = "DashAttackMetaUpgrade_ShortTotal",
		TotalTooltip = "DashAttackMetaUpgrade_Total",
		DescriptionTooltip = "DashAttackMetaUpgrade_Description",
		ReapplyOnWeaponSwitch = true,
		ChangeValue = 1.20,
		FormatAsPercent = true,
		PropertyChanges =
		{
			{
				WeaponName = "SwordWeaponDash",
				ProjectileProperty = "DamageAddition",
				ChangeValue = 2,
				ChangeType = "Add",
			},
			{
				WeaponName = "ShieldWeaponDash",
				ProjectileProperty = "DamageAddition",
				ChangeValue = 4,
				ChangeType = "Add",
			},
			{
				WeaponName = "SpearWeaponDash",
				ProjectileProperty = "DamageAddition",
				ChangeValue = 3,
				ChangeType = "Add",
			},
			{
				WeaponName = "BowWeaponDash",
				ProjectileProperty = "DamageAddition",
				ChangeValue = 6,
				ChangeType = "Add",
			},
		},
	},

	AmmoMetaUpgrade =
	{
		InheritFrom = { "BaseMetaUpgrade", },
		Starting = true,
		Cost = 10,
		--CostTable = { 10, 60, 120, 160 },
		CostTable = { 20, 60, 90 },
		Color = { 255, 255, 255, 255 },
		ShortTotal = "AmmoMetaUpgrade_ShortTotal",
		TotalTooltip = "AmmoMetaUpgrade_Total",
		DescriptionTooltip = "AmmoMetaUpgrade_Description",
		IncreaseTooltip = "AmmoMetaUpgrade_Increase",
		DecreaseTooltip = "AmmoMetaUpgrade_Decrease",
		PropertyChanges =
		{
			{
				WeaponNames = HeroNonPhysicalWeapons,
				WeaponProperty = "MaxAmmo",
				ChangeValue = 1,
				ChangeType = "Add",
			},
		},
	},

	StaminaMetaUpgrade =
	{
		InheritFrom = { "BaseMetaUpgrade", },
		Starting = true,
		--CostTable = { 50, 150, 300, 500 },
		CostTable = { 50, 250 },
		Color = { 255, 255, 255, 255 },
		ShortTotal = "StaminaMetaUpgrade_ShortTotal",
		TotalTooltip = "StaminaMetaUpgrade_Total",
		DescriptionTooltip = "StaminaMetaUpgrade_Description",
		IncreaseTooltip = "StaminaMetaUpgrade_Increase",
		DecreaseTooltip = "StaminaMetaUpgrade_Decrease",
		PropertyChanges =
		{
			{
				WeaponNames = HeroRushWeapons,
				WeaponProperty = "ClipSize",
				ChangeValue = 1,
				ChangeType = "Add",
			},
		},
	},

	BackstabMetaUpgrade =
	{
		InheritFrom = { "BaseMetaUpgrade", },
		Starting = true,
		CostTable = { 10, 15, 20, 25, 30, 80, 85, 90, 95, 100 },
		Color = { 255, 255, 255, 255 },
		ShortTotal = "BackstabMetaUpgrade_ShortTotal",
		TotalTooltip = "BackstabMetaUpgrade_Total",
		DescriptionTooltip = "BackstabMetaUpgrade_Description",
		IncreaseTooltip = "BackstabMetaUpgrade_Increase",
		DecreaseTooltip = "BackstabMetaUpgrade_Decrease",
		ChangeValue = 1.10,
		FormatAsPercent = true,
	},

	ExtraChanceMetaUpgrade =
	{
		InheritFrom = { "BaseMetaUpgrade", },
		KeyCost = 3,
		--CostTable = { 20, 80, 120, 200, 300 },
		CostTable = { 20, 100, 200 },
		Color = { 255, 255, 255, 255 },
		ShortTotal = "ExtraChanceMetaUpgrade_ShortTotal",
		TotalTooltip = "ExtraChanceMetaUpgrade_Total",
		DescriptionTooltip = "ExtraChanceMetaUpgrade_Description",
		ChangeValue = 1,
	},

	RallyMetaUpgrade =
	{
		InheritFrom = { "BaseMetaUpgrade", },
		Color = { 255, 255, 255, 255 },
		RequiredAccumulatedMetaPoints = 200,
		KeyCost = 6,
		CostTable = { 40, 120, 180 },
		ShortTotal = "RallyMetaUpgrade_ShortTotal",
		TotalTooltip = "RallyMetaUpgrade_Total",
		DescriptionTooltip = "RallyMetaUpgrade_Description",
		ChangeValue = 1.2,
		FormatAsPercent = true,
	},

	MoneyMetaUpgrade =
	{
		InheritFrom = { "BaseMetaUpgrade", },
		RequiredAccumulatedMetaPoints = 120,
		KeyCost = 6,
		CostTable = { 30, 35, 40, 45, 50, 55, 60, 65, 70, 75 },
		Color = { 255, 255, 255, 255 },
		ShortTotal = "MoneyMetaUpgrade_ShortTotal",
		TotalTooltip = "MoneyMetaUpgrade_Total",
		DescriptionTooltip = "MoneyMetaUpgrade_Description",
		IncreaseTooltip = "MoneyMetaUpgrade_Increase",
		DecreaseTooltip = "MoneyMetaUpgrade_Decrease",
		ChangeValue = 15,
	},

	RareBoonDropMetaUpgrade =
	{
		InheritFrom = { "BaseMetaUpgrade", },
		RequiredAccumulatedMetaPoints = 500,
		KeyCost = 12,
		Cost = 50,
		--CostIncreaseInterval = 10,
		--CostIncrease = 5,
		MaxInvestment = 50,
		ShortTotal = "RareBoonDropMetaUpgrade_ShortTotal",
		ChangeValue = 1.01,
	},

	EpicBoonDropMetaUpgrade =
	{
		InheritFrom = { "BaseMetaUpgrade", },
		RequiredAccumulatedMetaPoints = 1000,
		KeyCost = 24,
		Cost = 100,
		--CostIncreaseInterval = 20,
		--CostIncrease = 5,
		MaxInvestment = 25,
		ShortTotal = "EpicBoonDropMetaUpgrade_ShortTotal",
		ChangeValue = 1.01,
	},

	LimitMetaUpgrade =
	{
		InheritFrom = { "BaseMetaUpgrade", },
		Skip = true,
		Cost = 1,
		CostIncreaseInterval = 1,
		CostIncrease = 1,
		ShortTotal = "LimitMetaUpgrade_ShortTotal",
		TotalTooltip = "LimitMetaUpgrade_Total",
		DescriptionTooltip = "LimitMetaUpgrade_Description",
		IncreaseTooltip = "LimitMetaUpgrade_Increase",
		DecreaseTooltip = "LimitMetaUpgrade_Decrease",
		ChangeValue = 1.02,
	},

	SpeedMetaUpgrade =
	{
		InheritFrom = { "BaseMetaUpgrade", },
		Skip = true,
		Cost = 50,
		CostIncreaseInterval = 1,
		CostIncrease = 50,
		ShortTotal = "SpeedMetaUpgrade_ShortTotal",
		TotalTooltip = "SpeedMetaUpgrade_Total",
		DescriptionTooltip = "SpeedMetaUpgrade_Description",
		IncreaseTooltip = "SpeedMetaUpgrade_Increase",
		DecreaseTooltip = "SpeedMetaUpgrade_Decrease",
		PropertyChanges =
		{
			{
				UnitProperty = "Speed",
				ChangeValue = 100,
				ChangeType = "Add",
			},
		},
	},

}

MetaUpgradeOrder =
{
	"BackstabMetaUpgrade",
	"DoorHealMetaUpgrade",
	"AmmoMetaUpgrade",
	"StaminaMetaUpgrade",
	"DashAttackMetaUpgrade",
	"ExtraChanceMetaUpgrade",
	"MoneyMetaUpgrade",
	"RallyMetaUpgrade",
	"RareBoonDropMetaUpgrade",
	"EpicBoonDropMetaUpgrade",
}