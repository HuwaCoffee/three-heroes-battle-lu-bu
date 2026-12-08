ConditionalItemData =
{
	DefaultCosmeticItem =
	{
		Cost = 40,
		Icon = "Shop_BedroomDecor",
		AlwaysOnIf =
		{
			RequiredTrueFlags = {"KioskMode"},
		}
	},

	HousePoster01 =
	{
		InheritFrom = { "DefaultCosmeticItem" },
		InspectPoint = 421071,
		Cost = 300,
	},

	HousePoster02 =
	{
		InheritFrom = { "DefaultCosmeticItem" },
		InspectPoint = 421070,
		Cost = 500,
	},

	HouseDagger01 =
	{
		InheritFrom = { "DefaultCosmeticItem" },
		ConnectedIds = { 310039, 310038 },
		InspectPoint = 421072,
		Cost = 200,
	},

	HouseWaterBowl01 =
	{
		InheritFrom = { "DefaultCosmeticItem" },
		ConnectedIds = { 390314, 390224, 390227 },
		InspectPoint = 421074,
		Cost = 50,
	},

	GiftRack =
	{
		AlwaysOnIf =
		{
			RequiredFalseFlags = {"KioskMode"},
		}
	},
}