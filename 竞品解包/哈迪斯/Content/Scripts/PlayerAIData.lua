PlayerAIPersonaData = 
{
	Default = 
	{
		--DefaultTargetWeight = 1.0f
		--RecentTargetWeightMultiplier = 1.0f
		Maps = 
		{ 
			-- Valid for all maps
			{ 
				Name = ".*", 
				Weight = 1.0 
			} 
		},
	},
	SlightlyMoreCompetentAI =
	{
		Maps =
		{
			{
				Name = "[ABCD]_Combat.*",
				Weight = 1.0
			},
			{
				Name = "RoomOpening",
				Weight = 1.0
			}
		},
		TargetPriorities =
		{
			{
				Name = "RoomReward[\\w\\d]*",
				Weight = 1.1
			},
			{
				Name = "[\\w\\d]*Loot",
				Weight = 1.1
			},
			{
				Name = "[\\w\\d]*Upgrade",
				Weight = 1.1
			},
			-- The AI runs at Doors a little too often
			{
				Name = ".*Door.*",
				Weight = 0.85
			},
			{
				Name = "WellShop",
				Weight = 1.25
			}
		}
	},
	DeathAreaPrioritizeRuns = 
	{
		RecentTargetWeightMultiplier = 0.25, -- 75% less likely to choose recent targets
		Maps = 
		{
			{
				Name = "DeathArea",
				Weight = 1.75
			},
			{
				Name = "DeathAreaBedroom",
				Weight = 1.75
			},
			{
				Name = "RoomPreRun",
				Weight = 1.75
			}
		},
		TargetPriorities = 
		{
			{
				Name = "InvisibleTarget",
				Weight = 1.5 -- 2X more likely to pick than anything else
			},
			{
				Name = "MetaUpgradeScreen",
				Weight = 2.0
			},
			{
				Name = "HouseChair[\\d]*",
				Weight = 0.15
			},
			-- Prioritize upgrades over downgrades
			{
				Name = "LevelUpArrowRight",
				Weight = 1.25
			},
			{
				Name = "LevelUpArrowLeft",
				Weight = 0.05
			},
			{
				Name = "InspectPoint",
				Weight = 0.15
			},
			{
				Name = "NewRunExitDoor",
				Weight = 1.25
			}
		}
	},
	DeathAreaPreRunPrioritizeRuns =
	{
		Maps = 
		{
			{
				Name = "RoomPreRun",
				Weight = 1.75
			}
		},
		TargetPriorities = 
		{
			{
				Name = "WeaponKit01",
				Weight = 1.5
			},
			{
				Name = "NewRunDoor",
				Weight = 1.45
			},
			{
				Name = "InvisibleTarget",
				Weight = 0.05
			}
		}
	},
	DeathAreaBedroomPrioritizeUpgrades = 
	{
		RecentTargetWeightMultiplier = 0.25, -- 75% less likely to choose recent targets
		Maps = 
		{
			{
				Name = "DeathAreaBedroom",
				Weight = 100.0
			}
		},
		TargetPriorities = 
		{
			{
				Name = "InvisibleTarget",
				Weight = 1.1 -- 2X more likely to pick than anything else
			},
			{
				Name = "MetaUpgradeScreen",
				Weight = 2.0
			},
			-- Prioritize upgrades over downgrades
			{
				Name = "LevelUpArrowRight",
				Weight = 10.0
			},
			{
				Name = "LevelUpArrowLeft",
				Weight = 0.0
			},
			{
				Name = "InspectPoint",
				Weight = 0.15
			}
		}
	},
}