--[[ * DEBUG SCRIPTS ]]
OnKeyPressed{ "ControlShift Y", Name = "DestroyEnemies",
	function( triggerArgs )
		validEnemyGroups = { "TeamB", "InvaderTeam", "EnemyTeam" }
		local nearestEnemy = GetClosest({ Id = CurrentRun.Hero.ObjectId, DestinationNames = validEnemyGroups, Distance = 3000 })
		if nearestEnemy ~= nil then
			local nearestEnemyGroup = GetGroupName({ Id = nearestEnemy })
			Destroy({ Name = nearestEnemyGroup })
		end
	end
}

-- Camera Unleash
OnKeyPressed{ "ControlShift K", Name = "CameraUnleash",
	function( triggerArgs )
		-- CameraUnleash()
		ClearCameraClamp({ })
		ClearCameraRail({ })
		LockCamera({ Name = "Player", Duration = 2.0 })
	end
}

-- UI / ART CHEATS
OnKeyPressed{ "ControlShift L", Name = "LoadCheckpoint",
	function( triggerArgs )
		DebugPrint({ Text = "Game Loading" })
		LoadCheckpoint({ })
		DebugPrint({ Text = "Game Loaded" })
	end
}

OnKeyPressed{ "ControlShift X", Name = "DamageActiveUnit",
	function( triggerArgs )
		SacrificeHealth({SacrificeHealthMin = 10, SacrificeHealthMax = 10, MinHealth = 1 })
	end
}

OnKeyPressed{ "Alt L", Name = "OpenUpgradeChoiceMenu",
	function( triggerArgs )
		CreateWeaponLoot()
	end
}

OnKeyPressed{ "Control X", Name = "DestroyActiveUnit",
	function( triggerArgs )
		local activeId = GetActiveUnitId({ PlayerIndex = 1 })
		if GameState.MetaPoints == nil then
			GameState.MetaPoints = 5
		end
		Destroy({ Id = activeId })
	end
}

OnKeyPressed({"None F11", Name = "ToggleUI",
	function( triggerArgs )
		if ShowingCombatUI then
			HideCombatUI()
			SetConfigOption({ Name = "ShowUIAnimations", Value = false })
			SetConfigOption({ Name = "UseOcclusion", Value = false })
		else
			ShowCombatUI()
			SetConfigOption({ Name = "ShowUIAnimations", Value = true })
			SetConfigOption({ Name = "UseOcclusion", Value = true })
		end
	end
})

function ToggleConfigOption( name )
	if GetConfigOptionValue({ Name = name }) then
		SetConfigOption({ Name = name, Value = false })
	else
		SetConfigOption({ Name = name, Value = true })
	end
	DebugPrint({ Text = name.." = "..tostring(GetConfigOptionValue({ Name = name })) })
end

function ToggleDebugScreen( screenName )

	if GetTopScreenName({ }) == screenName then
		ExitMenu({ Name = screenName })
	else

		if DebugScreenOpen ~= nil then
			ExitMenu({ Name = DebugScreenOpen })
			DebugScreenOpen = nil
		end

		OpenMenu({ Name = screenName, PopExistingToFront = true })
		DebugScreenOpen = screenName

	end
end

OnKeyPressed{ "ControlShift P", Name = "Toggle AutoPlay",
	function( triggerArgs )

		if GetConfigOptionValue({ Name = "FastForward" }) then
			AutoPlayOff()
		else
			AutoPlayOn()
		end

	end
}

OnKeyPressed{ "ControlAltShift P", Name = "Toggle AutoPlay PreventLethalDamage",
	function( triggerArgs )

		if GetConfigOptionValue({ Name = "FastForward" }) then
			AutoPlayOff()
			SetConfigOption({ Name = "PreventLethalPlayerDamage", Value = false })
		else
			AutoPlayOn()
			SetConfigOption({ Name = "PreventLethalPlayerDamage", Value = true })
		end

	end
}

function AutoPlayOn()

	SetConfigOption({ Name = "FastForward", Value = true })
	SetConfigOption({ Name = "RequireFocusToUpdate", Value = false })
	SetConfigOption({ Name = "UseMouse", Value = false })
	SetConfigOption({ Name = "PlayerOneAI", Value = true })
	SetConfigOption({ Name = "PlayerOneAIHandicap", Value = 0.3 })
	DebugPrint({ Text = "Auto-Play On" })

end

function AutoPlayOff()

	SetConfigOption({ Name = "FastForward", Value = false })
	SetConfigOption({ Name = "RequireFocusToUpdate", Value = true })
	--SetConfigOption({ Name = "UsePlatformCursor", Value = true })
	SetConfigOption({ Name = "PlayerOneAI", Value = GetConfigOptionValue({ Name = "CampaignPlayerOneAI" }) })
	SetConfigOption({ Name = "PlayerOneAIHandicap", Value = GetConfigOptionValue({ Name = "PlayerTwoAIHandicap" }) })
	DebugPrint({ Text = "Auto-Play Off" })

end

OnAnyLoad
{
	function( triggerArgs )

		HotLoadInfo = HotLoadInfo or {}

		if GetConfigOptionValue({ Name = "FastForward" }) and GetUsername({ }) == "Morgan" then
			AutoPlayOn()
		end

	end
}

function ValidateIds( ids )
	if ids ~= nil then
		for _, id in pairs(ids) do
			assert( IdExists({ Id = id }), "Missing id: "..id )
		end
	end
end

-- Minos Keys

OnKeyPressed{ "ControlShift W", Name = "Grant Upgrade",
	function( triggerArgs )
		AddMoney(9000, "GrantUpgrade")
		LiveFillInShopOptions()
		StartUpStore()
	end
}

function LiveFillInShopOptions()
	CurrentRun.CurrentRoom.Store = FillInShopOptions( { StoreData = StoreData.RoomShop , RoomName = CurrentRun.CurrentRoom.Name } )
end

OnKeyPressed{ "Control W", Name = "UnlockRoomExits",
	function( triggerArgs )
		UnlockRoomExits()
	end
}

--ForceEvent = "HypnosCutawayTest2"

function ForcePlayTextLines( source, textLinesName )

	local possibleSets =
	{
		"OnUsedTextLineSets", "InteractTextLineSets", "RepeatableTextLineSets",
		"PriorityPickupTextLineSets", "PickupTextLineSets", "RejectionTextLines", "MakeUpTextLines", "BoughtTextLines", "GiftTextLineSets",
		"BossPresentationIntroTextLineSets", "BossPresentationTextLineSets", "BossPresentationRepeatableTextLineSets",
	}
	for k, possibleSet in pairs( possibleSets ) do
		local set = source[possibleSet]
		if set ~= nil then
			local event = set[textLinesName]
			if event ~= nil then
				event.Force = true
				PlayTextLines( source, event )
				event.Force = false
				return true
			end
		end
	end

	return false

end

OnKeyPressed{ "Control N", Name = "Force Next Room & Encounter",
	function( triggerArgs )
		ForceNextRoom = "A_Story01"
		DebugPrint({ Text = "ForceNextRoom = "..tostring(ForceNextRoom) })
		--ForceNextEncounter = "BaseDevotion"
		--DebugPrint({ Text = "ForceNextEncounter = "..tostring(ForceNextEncounter) })
	end
}

function SpawnDummyEnemy( args )
	if args == nil then
		args = {}
	end

	if args.Name == nil then
		args.Name = "HeavyMelee"
	end

	local enemyData = EnemyData[args.Name]
	--local enemyData = EnemyData.HeavyRanged
	local newEnemy = DeepCopyTable( enemyData )
	if not args.Active then
		newEnemy.AIOptions = {}
	else
		newEnemy.AIOptions = enemyData.AIOptions
	end

	if args.HealthBuffer ~= nil then
		newEnemy.HealthBuffer = args.HealthBuffer
	end
	newEnemy.BlocksLootInteraction = false

	local invaderSpawnPoint = 40000
	newEnemy.ObjectId = SpawnUnit({
			Name = enemyData.Name,
			Group = "Standing",
			DestinationId = invaderSpawnPoint, OffsetX = 400, OffsetY = 200 })

	SetupEnemyObject( newEnemy, CurrentRun )

	if args.Health ~= nil then
		SetLifeProperty({ Property = "MaxHealth", Value = args.Health, DestinationId = newEnemy.ObjectId })
		RunLifeMethod({ Id = newEnemy.ObjectId, Method = "HealFraction", Parameters = {1, "debug heal" }})
	end

	return newEnemy
end

OnKeyPressed{ "ControlShift S", Name = "Fill Super Meter",
	function(triggerArgs)
		BuildSuperMeter( CurrentRun, 100 )
	end
}

OnKeyPressed{ "Shift X", Name = "Spawn God Boon",
	function(triggerArgs)
		--local debugBoons = {GetRandomValue(GetEligibleLootNames())}
		local debugBoons = { "ZeusUpgrade"}

		for k, debugBoon in pairs( debugBoons ) do
			CreateLoot({ Name = debugBoon, OffsetX = k * 100 })
		end

		wait(2)
		local numDummies = 1
		for dummy = 1, numDummies, 1 do
			SpawnDummyEnemy()
		end
	end
}

OnKeyPressed{ "Alt J", Name = "Survival Presentation",
	function( triggerArgs )
		SurvivalEncounterStartPresentation()
	end
}
OnKeyPressed{ "Alt X", Name = "Spawn MetaUpgrade",
	function(triggerArgs)
		local debugBoon = "HealthMetaUpgrade"
		--local debugBoon = GetRandomKey( MetaUpgradeData )
		local lootData = MetaUpgradeData[debugBoon]
		local lootArea = GetIdsByType({ Name = "LootPoint" })

		local lootId = nil
		if lootArea ~= nil then
			lootId = SpawnObstacle({ Name = debugBoon, DestinationId = lootArea[1], Group = "MetaUpgrades" })
		end

		if GameState.MetaPoints == nil then
			AddMetaPoints(100)
		end

		--local maxHealth = 100
		--SetLifeProperty({ Property = "Health", Value = maxHealth * 0.5, DestinationId = CurrentRun.Hero.ObjectId, DataValue = false })
		--SetLifeProperty({ Property = "MaxHealth", Value = maxHealth, DestinationId = CurrentRun.Hero.ObjectId })

		wait(2)
		SpawnDummyEnemy()
		SpawnDummyEnemy()
		SpawnDummyEnemy()
		SpawnDummyEnemy()
	end
}

OnKeyPressed{ "ControlAlt X", Name = "Add Meta Points",
	function( triggerArgs )
		AddMetaPoints(10, true, true, true)
	end
}

OnKeyPressed{ "Alt A", Name = "Spawn Ammo",
	function(triggerArgs)
		local consumableName = "AmmoPack"
		local playerId = GetIdsByType({ Name = "_PlayerUnit" })
		local consumableId = SpawnObstacle({ Name = consumableName, DestinationId = playerId, Group = "Standing" })
		local consumable = CreateConsumableItem( consumableId, consumableName, 0 )
	end
}

OnKeyPressed{ "Alt H", Name = "Spawn Health",
	function(triggerArgs)
		local playerId = GetIdsByType({ Name = "_PlayerUnit" })
		DropHealth( "HealDropMinor", playerId )
	end
}

OnKeyPressed{ "Alt G", Name = "Spawn GiftPoint",
	function(triggerArgs)
		local consumableName = "GiftDrop"
		local playerId = GetIdsByType({ Name = "_PlayerUnit" })
		local consumableId = SpawnObstacle({ Name = consumableName, DestinationId = playerId, Group = "Standing" })
		local consumable = CreateConsumableItem( consumableId, consumableName, 0 )
	end
}

OnKeyPressed{ "Alt O", Name = "Spawn LockKey",
	function(triggerArgs)
		local consumableName = "LockKeyDrop"
		local playerId = GetIdsByType({ Name = "_PlayerUnit" })
		local consumableId = SpawnObstacle({ Name = consumableName, DestinationId = playerId, Group = "Standing" })
		local consumable = CreateConsumableItem( consumableId, consumableName, 0 )
	end
}

OnKeyPressed{ "Alt M", Name = "Spawn Money",
	function(triggerArgs)
		thread( GushMoney, { Amount = 50, LocationId = CurrentRun.Hero.ObjectId, Radius = 100, Source = "DebugSpawnMoney" } )
	end
}

OnKeyPressed{ "ControlShift E", Name = "Last Stand Presentation",
	function( triggerArgs )
		PlayerLastStandPresentation()
	end
}


OnKeyPressed{ "ControlShift G", Name = "Max All Gifts",
	function(triggerArgs)
		for npcName, npcData in pairs(GiftData) do
			if true then
				IncrementGiftMeter( npcName, GetMaxGiftLevel(npcName))

				if GameState.Gift[npcName].NewTraits == nil then
					GameState.Gift[npcName].NewTraits = {}
				end
				for i, data in pairs(npcData) do
					if type(data) == "table" and data.Gift ~= nil then
						table.insert( GameState.Gift[npcName].NewTraits, data.Gift )
					end
				end
			end
		end
	end
}

OnKeyPressed{ "Alt Q", Name = "Fill Money/Myth/Ammo",
	function(triggerArgs)
		PlaySound({ Name = "/Leftovers/SFX/PositiveTalismanProc_1" })
		CurrentRun.Money = 9999
		UpdateMoneyUI(CurrentRun.Money)
		local currentWeaponInSlot = GetWeaponInSlot({ Id = CurrentRun.Hero.ObjectId, Slot = "SECONDARY" })
		RunWeaponMethod({ Id = CurrentRun.Hero.ObjectId, Weapon = currentWeaponInSlot, Method = "AddAmmo", Parameters = { 3 } })
		AddAmmoPresentation()
	end
}

OnKeyPressed{ "Alt D", Name = "Spawn Dummy",
	function(triggerArgs)
		SpawnDummyEnemy({ Name = "BloodlessGrenadierElite", Health = 400, HealthBuffer = 280, Active = false })
	end
}

OnKeyPressed{ "Alt F", Name = "Spawn Treasure Imp",
	function(triggerArgs)
		local newUnit = DeepCopyTable( EnemyData.TreasureImp )
		newUnit.ObjectId = SpawnUnit({ Name = newUnit.Name, Group = "Standing", DestinationId = CurrentRun.Hero.ObjectId })
		SetupEnemyObject( newUnit, CurrentRun )
	end
}

OnKeyPressed{ "Alt T", Name = "Add Traits",
	function(triggerArgs)
		AddTraitToHero({ TraitName = "AthenaWeaponTrait", ProcessForDisplay = true })
		AddTraitToHero({TraitName = "AthenaRushTrait", ProcessForDisplay = true})
		AddTraitToHero({TraitName = "SwordCriticalParryTrait", ProcessForDisplay = true})
	end
}

OnKeyPressed{ "ControlShift F", Name = "Full Wrath & Trait",
	function(triggerArgs)
		AddTraitToHero({TraitName = "ArtemisShoutTrait"})
		BuildSuperMeter( CurrentRun, 100 )
	end
}

OnKeyPressed{ "Alt K", Name = "Kill Required Kills",
	function(triggerArgs)
		DestroyRequiredKills()
	end
}

OnKeyPressed{ "Alt I", Name = "Display Run Info",
	function(triggerArgs)
		DebugPrint({ Text = "Run #: "..GetCompletedRuns() })
		DebugPrint({ Text = "Depth: "..GetRunDepth( CurrentRun ) })
		DebugPrint({ Text = "Encounter: "..CurrentRun.CurrentRoom.Encounter.Name })
	end
}

OnKeyPressed{ "Alt B", Name = "SendBats",
	function( triggerArgs )
		--SendBats({ })
		--SendBats({ MinBats = 3, MaxBats = 6, StartX = -1150, StartY = -100, MinAngle = 30, MaxAngle = 135, MinSpeed = 100, MaxSpeed = 1000, MinInterval = 0.2, MaxInterval = 1.2 })
		SendBats({ MinBats = 2, MaxBats = 2, StartX = -1150, StartY = 800, MinAngle = 45, MaxAngle = 45, MinSpeed = 1000, MaxSpeed = 1000, MinInterval = 0.2, MaxInterval = 1.2 })
	end
}

OnKeyPressed{ "ControlAlt L", Name = "Open MetaUpgradeMenu",
	function( triggerArgs )
		AddMetaPoints( 1000 )
		AddLockKeys( 100, "Item" )
		GameState.Flags.SubtractionEnabled = true
		OpenMetaUpgradeMenu()
	end
}

OnKeyPressed{ "ControlAlt W", Name = "Open WellShop",
	function(triggerArgs)
		CurrentRun.Money = 1000
		CurrentRun.CurrentRoom.Store = nil
		StartUpStore()
	end
}

function CreateDevSaveName( currentRun, args )
	-- Only legal Windows file path characters allowed
	-- Ordering is now such that sorting by name sorts by 'deepest' saves
	local name = ""
	name = name.."Run "..(GetCompletedRuns() + 1)..", "
	if args ~= nil and args.StartNextMap ~= nil then
		name = name.."Dead, "..args.StartNextMap
	else
		name = name.."Depth "..GetRunDepth( currentRun )..", "
		name = name..currentRun.CurrentRoom.Name..", "
		name = name..currentRun.CurrentRoom.Encounter.Name
		if args ~= nil and args.PostReward then
			name = name.." (PostReward)"
		elseif currentRun.CurrentRoom.ChosenRewardType ~= nil then
			name = name.." ("..currentRun.CurrentRoom.ChosenRewardType
			if currentRun.CurrentRoom.ForceLootName ~= nil then
				name = name.." - "..currentRun.CurrentRoom.ForceLootName
			end
			name = name..")"
		end
	end
	return name
end

function EquipDebugWeapons( newEnemy )
	local debugContinuousWeapon = "DionysusEnemyWeapon"
	EquipWeapon({ Name = debugContinuousWeapon, DestinationId = newEnemy.ObjectId })
	SetUnitProperty({ Property = "ContinuousWeapon", Value = debugContinuousWeapon, DestinationId = newEnemy.ObjectId })

end

function OnHotLoadXML()
	thread( PostHotloadXML )
end

function PostHotloadXML()
	if CurrentRun ~= nil then
		SetHeroProperties( CurrentRun )
		for enemyId, enemy in pairs( ActiveEnemies ) do
			thread( RemoveEnemyHealthBar, enemy.ObjectId )
			enemy.HasHealthBar = false
			SetupEnemyObject( enemy, CurrentRun )
		end

		HideCombatUI()
		ShowCombatUI()
	end
end

function OnHotLoadLua()

	if SetupRunData ~= nil then
		SetupRunData()
	end

	if HotLoadInfo ~= nil then
		if HotLoadInfo.CurrentTextLines ~= nil then
			HotLoadInfo.CurrentTextLines = TextLinesCache[HotLoadInfo.CurrentTextLines.Name]
		end

		if HotLoadInfo.TextBoxCache ~= nil then
			for id, formatName in pairs( HotLoadInfo.TextBoxCache ) do
				local params = ShallowCopyTable( TextFormats[formatName] )
				params.Id = id
				ModifyTextBox( params )
			end
		end
	end

end

OnKeyPressed{ "ControlShift C", Name = "UnlockEntireCodex",
	function(triggerArgs)
		UnlockEntireCodex()
		thread( ShowCodexUpdate )
	end
}

function UnlockEntireCodex()

	CodexStatus.Enabled = true
	--[[
	local num = 10

	for chapterName, chapterData in pairs(Codex) do
		if chapterData.Entries ~= nil then
			for entryName, entryData in pairs(chapterData.Entries) do
				for i = 1, num do
					UnlockCodexEntry(chapterName, entryName, i, true )
				end
			end
		end
	end]]
end

function GetRewardsTaken( room, rewardsTakenTotals )
	if room.ChosenRewardType ~= nil then
		if rewardsTakenTotals[room.ChosenRewardType] == nil then
			rewardsTakenTotals[room.ChosenRewardType] = 0
		end
		rewardsTakenTotals[room.ChosenRewardType] = rewardsTakenTotals[room.ChosenRewardType] + 1

		-- Track boons individually as well, whereas "Boon" is the sum of all boons
		--if room.ChosenRewardType == "Boon" and room.ForceLootName ~= nil then
			--rewardsTakenTotals[room.ForceLootName] = (rewardsTakenTotals[room.ForceLootName] or 0) + 1
		--end
	end

	if room.ChosenRewardType == "Boon" and room.ForceLootName ~= nil then
		return tostring(room.ForceLootName)
	else
		return tostring(room.ChosenRewardType)
	end
end

function GetRewardsOffered( room, rewardsOfferedTotals, sep )
	local rewardsOfferedStr = nil
	if sep == nil then
		sep = ", "
	end
	if room.OfferedRewards ~= nil then
		for doorId, offeredReward in pairs( room.OfferedRewards ) do
			if rewardsOfferedStr == nil then
				rewardsOfferedStr = offeredReward
			else
				rewardsOfferedStr = rewardsOfferedStr..sep..offeredReward
			end
			if OfferedExitDoors[doorId] ~= nil and OfferedExitDoors[doorId].Room ~= nil then
				rewardsOfferedStr = rewardsOfferedStr.." ("..OfferedExitDoors[doorId].Room.Name..")"
			end
			if rewardsOfferedTotals[offeredReward] == nil then
				rewardsOfferedTotals[offeredReward] = 0
			end
			rewardsOfferedTotals[offeredReward] = rewardsOfferedTotals[offeredReward] + 1
		end
	end
	return tostring(rewardsOfferedStr)
end

OnKeyPressed{ "ControlAlt G", Name = "DumpGameStateStats",
	function(triggerArgs)
		DumpGameStateStats()
	end
}

OnKeyPressed{ "ControlShift CapsLock", Name = "DumpRunHistoryStats",
	function(triggerArgs)
		DumpRunHistoryStats()
	end
}

function DumpGameStateStats()
	local runs = TableLength( GameState.RunHistory ) + 1
	DebugPrint({ Text = "GameState:" })
	DebugPrint({ Text = "  Runs: "..runs })
	DebugPrint({ Text = "  Collected MetaPoints: "..GetTotalAccumulatedMetaPoints() })
	DebugPrint({ Text = "  Spent MetaPoints: "..GetTotalAccumulatedMetaPoints() - GameState.MetaPoints })

	DebugPrint({ Text = "  Damage Dealers: " })
	for name, count in pairs( GameState.EnemySpawns ) do
		if GameState.EnemyDamage[name] ~= nil then
			DebugPrint({ Text = "    Name: "..name..", Spawns: "..count..", Kills: "..tostring(GameState.EnemyKills[name]).." Damage: "..tostring(GameState.EnemyDamage[name]) })
		end
	end

	DumpRunStats( CurrentRun, runs )
end

function DumpRunHistoryStats()
	local runs = TableLength( GameState.RunHistory ) + 1
	local outFile = "RunHistoryFullDump.txt"

	DebugPrint({ File = outFile, Text = "GameState:" })
	DebugPrint({ File = outFile, Text = "  Runs: "..runs })
	DebugPrint({ File = outFile, Text = "  Collected MetaPoints: "..GetTotalAccumulatedMetaPoints() })
	DebugPrint({ File = outFile, Text = "  Spent MetaPoints: "..GetTotalAccumulatedMetaPoints() - GameState.MetaPoints })

	-- Full room history of all runs
	local header = { "Room", "Depth", "Chosen Reward", "Reward Taken", "Next Rewards Offered" }
	local csvFile = "GameStatsDump.csv"
	local rewardsOfferedTotals = {}
	local rewardsTakenTotals = {}
	local roomDists = {}
	local runDepthHistogram = {}
	local allRunHistory = ShallowCopyTable( GameState.RunHistory )
	table.insert(allRunHistory, CurrentRun)
	if runs > 1 then
		if allRunHistory[1] ~= nil then
			DebugPrint({ File = csvFile, Text = table.concat(header, ",") })
		end
	end
	if runs > 1 then
		for runIndex, run in ipairs(allRunHistory) do
			DumpRunStats( run, runIndex, outFile )
			for depth, room in ipairs(run.RoomHistory) do
				if room ~= nil then
					local row = {}
					-- Track room distributions
					if roomDists[room.Name] == nil then
						roomDists[room.Name] = { 1 }
					else
						roomDists[room.Name] = { roomDists[room.Name][1] + 1 }
					end
					table.insert(row, room.Name)
					table.insert(row, depth)
					table.insert(row, room.ChosenRewardType)
					table.insert(row, GetRewardsTaken(room, rewardsTakenTotals))
					table.insert(row, '"'..GetRewardsOffered(room, rewardsOfferedTotals)..'"')
					DebugPrint({ File = csvFile, Text = table.concat(row, ",") })
				end
			end
			runDepthHistogram[#run.RoomHistory] = (runDepthHistogram[#run.RoomHistory] or 0) + 1
		end
	end

	-- RunDepthHistogram.csv
	-- We want this sorted by KEY, so use orderedPairs
	local depthHistogramCsv = "RunDepthHistogram.csv"
	DebugPrint({ File = depthHistogramCsv, Text = table.concat({ "Depth", "# of runs at depth", "% of total runs" }, ",")})
	for depth, instances in orderedPairs(runDepthHistogram) do
		local percentage = "0%"
		if runs > 0 then
			percentage = tostring( instances / runs * 100 ).."%"
		end
		DebugPrint({ File = depthHistogramCsv, Text = table.concat({ depth, instances, percentage }, ",")})
	end

	-- Room.csv aggregation
	local roomsCsv = "RoomDistributions.csv"
	local totalRoomsSeen = 0
	roomDists = CollapseTableAsOrderedKeyValuePairs( roomDists )
	DebugPrint({ File = roomsCsv, Text = table.concat({ "Room Name", "Times Seen", "% Seen" }, ",") })
	for i, kvp in ipairs(roomDists) do
		local timesSeen = kvp.Value[1]
		totalRoomsSeen = totalRoomsSeen + timesSeen
	end
	if totalRoomsSeen > 0 then
		for i, kvp in ipairs(roomDists) do
			local roomName = kvp.Key
			local timesSeen = kvp.Value[1]

			DebugPrint({ File = roomsCsv, Text = table.concat({ kvp.Key, timesSeen, tostring(timesSeen / totalRoomsSeen * 100).."%" }, ",")})
		end
	end

	-- Rewards taken/offered aggregation
	rewardsTakenTotals = CollapseTableAsOrderedKeyValuePairs(rewardsTakenTotals)
	rewardsOfferedTotals = CollapseTableAsOrderedKeyValuePairs(rewardsOfferedTotals)

	local rewardsCsv = "RewardsData.csv"
	header = { "Reward Name", "Times Taken", "Times Offered", "% Taken", "% Offered" }
	local rows = {}
	local totalRewardsTaken = 0
	local totalRewardsOffered = 0
	for i, kvp in ipairs(rewardsOfferedTotals) do
		local rewardName = kvp.Key
		local timesTaken = 0
		local timesOffered = kvp.Value
		for j, takenKvp in ipairs(rewardsTakenTotals) do
			if takenKvp.Key == rewardName then
				timesTaken = takenKvp.Value
				totalRewardsTaken = totalRewardsTaken + (timesTaken or 0)
			end
		end
		totalRewardsOffered = totalRewardsOffered + (timesOffered or 0)
		local row = { rewardName, timesTaken, timesOffered }
		table.insert(rows, row)
	end
	table.sort(rows, function (a, b)
		-- Sort by most taken, then by most offered
		if a[2] > b[2] == 0 then
			return a[3] > b[3]
		end
		return a[2] > b[2]
	end)
	if totalRewardsTaken > 0 then
		DebugPrint({ File = rewardsCsv, Text = table.concat(header, ",")})
		for i, row in ipairs(rows) do
			table.insert(row, tostring(row[2] / totalRewardsTaken * 100).."%")
			table.insert(row, tostring(row[3] / totalRewardsOffered * 100).."%")
			DebugPrint({ File = rewardsCsv, Text = table.concat(row, ",")})
		end
	end
end

function DumpRunStats( currentRun, runIndex, outFile )

	if runIndex == nil then
		runIndex = 1
	end
	if currentRun == nil then
		return
	end

	DebugPrint({ File = outFile, Text = "Run #"..runIndex..":" })
	DebugPrint({ File = outFile, Text = "  Collected Money: "..currentRun.Money + currentRun.MoneySpent })
	DebugPrint({ File = outFile, Text = "  Spent Money: "..currentRun.MoneySpent })
	DebugPrint({ File = outFile, Text = "  Money Sources: " })
	for source, amount in pairs( currentRun.MoneyRecord ) do
		DebugPrint({ File = outFile, Text = "      Source: "..source..", Amount: "..amount })
	end

	DebugPrint({ Text = "  Damage Sources: " })
	for source, amount in pairs( currentRun.DamageRecord ) do
		DebugPrint({ File = outFile, Text = "      Source: "..source..", Amount: "..amount })
	end
	DebugPrint({ Text = "  Health Sources: " })
	for source, amount in pairs( currentRun.HealthRecord ) do
		DebugPrint({ File = outFile, Text = "      Source: "..source..", Amount: "..amount })
	end
	DebugPrint({ Text = "  Actual Health Sources: " })
	for source, amount in pairs( currentRun.ActualHealthRecord ) do
		DebugPrint({ File = outFile, Text = "      Source: "..source..", Amount: "..amount })
	end

	DebugPrint({ File = outFile, Text = "    Room History:" })
	local rewardsOfferedTotals = {}
	local rewardsTakenTotals = {}
	for depth, room in ipairs( currentRun.RoomHistory ) do
		if room ~= nil then
			local rewardStr = GetRewardsTaken( room, rewardsTakenTotals )
			local rewardsOfferedStr = GetRewardsOffered( room, rewardsOfferedTotals )
			DebugPrint({ File = outFile, Text = "      Depth: "..depth.." | Room: "..room.Name.." | Reward: "..rewardStr.." | Next Rewards Offered: "..rewardsOfferedStr })
		end
	end
	if currentRun.CurrentRoom ~= nil then
		local rewardStr = GetRewardsTaken( currentRun.CurrentRoom, rewardsTakenTotals )
		local rewardsOfferedStr = GetRewardsOffered( currentRun.CurrentRoom, rewardsOfferedTotals )
		DebugPrint({ File = outFile, Text = "      Current Depth: "..GetRunDepth( currentRun ).." | Room: "..currentRun.CurrentRoom.Name.." | Reward: "..rewardStr.." | Next Rewards Offered: "..rewardsOfferedStr })
	else
		DebugPrint({ File = outFile, Text = "      Current Depth:  (DeathArea)"})
	end

	DebugPrint({ File = outFile, Text = "    Rewards Offered Totals:" })
	for rewardType, rewardCount in pairs( rewardsOfferedTotals ) do
		DebugPrint({ File = outFile, Text = "      "..rewardType..": "..rewardCount })
	end

	DebugPrint({ File = outFile, Text = "    Rewards Taken Totals:" })
	for rewardType, rewardCount in pairs( rewardsTakenTotals ) do
		DebugPrint({ File = outFile, Text = "      "..rewardType..": "..rewardCount })
	end

	for storeName, rewardStore in pairs( currentRun.RewardStores ) do
		local storeStr = ""
		for j, reward in pairs( rewardStore ) do
			storeStr = storeStr..reward.Name..", "
		end
		DebugPrint({ File = outFile, Text = "    Upcoming Rewards ("..storeName.."): "..storeStr })
	end
end


function AnimateOnDistance(eventSource, args)
	local notifyName = "WithinDistance"..args.Name

	NotifyWithinDistance({ Id = CurrentRun.Hero.ObjectId, DestinationId = GetIdsByType({ Name = args.Name }), Distance = args.Distance, Notify = notifyName })
	waitUntil( notifyName )

	--SetAnimation({ DestinationId = CurrentRun.Hero.ObjectId, Name = args.AnimationName })

	SetUnitProperty({ Property = "MoveGraphic", Value = args.AnimationName, DestinationId = CurrentRun.Hero.ObjectId })
	--SetThingProperty({ Property = "Graphic", Value = "HeroDeadIdle", DestinationId = currentRun.Hero.ObjectId })
	SetUnitProperty({ Property = "Speed", Value = 200, DestinationId = CurrentRun.Hero.ObjectId })

	thread(AnimateOutsideDistance(eventSource, args))
end

function AnimateOutsideDistance(eventSource, args)
local notifyName = "OutsideDistance"..args.Name

	NotifyOutsideDistance({ Id = CurrentRun.Hero.ObjectId, DestinationId = GetIdsByType({ Name = args.Name }), Distance = args.Distance, Notify = notifyName })
	waitUntil( notifyName )

	--SetAnimation({ DestinationId = CurrentRun.Hero.ObjectId, Name = args.AnimationName })

	SetUnitProperty({ Property = "MoveGraphic", Value = "ZagreusRun", DestinationId = CurrentRun.Hero.ObjectId })
	--SetThingProperty({ Property = "Graphic", Value = "HeroDeadIdle", DestinationId = currentRun.Hero.ObjectId })
	SetUnitProperty({ Property = "Speed", Value = 500, DestinationId = CurrentRun.Hero.ObjectId })

	thread(AnimateOnDistance(eventSource, args))
end

OnKeyPressed{ "Alt D1", Name = "ChangeWeaponSword",
	function(triggerArgs)
		EquipPlayerWeapon( WeaponData.SwordWeapon, { PreLoadBinks = true } )
	end
}
OnKeyPressed{ "Alt D2", Name = "ChangeWeaponSpear",
	function(triggerArgs)
		EquipPlayerWeapon( WeaponData.SpearWeapon, { PreLoadBinks = true } )
	end
}
OnKeyPressed{ "Alt D3", Name = "ChangeWeaponShield",
	function(triggerArgs)
		EquipPlayerWeapon( WeaponData.ShieldWeapon, { PreLoadBinks = true } )
	end
}
OnKeyPressed{ "Alt D4", Name = "ChangeWeaponBow",
	function(triggerArgs)
		EquipPlayerWeapon( WeaponData.BowWeapon, { PreLoadBinks = true } )
	end
}
OnKeyPressed{ "Alt D5", Name = "ChangeWeaponMonster",
	function(triggerArgs)
		EquipPlayerWeapon( WeaponData.MonsterWeapon, { PreLoadBinks = true } )
	end
}

function EditingModeOn()
	if CurrentDeathAreaRoom ~= nil and CurrentDeathAreaRoom.Name == "DeathAreaBedroom" then
		local ids = GetIds({ Names = { "Conditional" }})
		for k, id in pairs (ids) do
			SetAlpha({ Id = id, Fraction = 1, Duration = 0 })
		end
	end
end

function EditingModeOff()

	if CurrentDeathAreaRoom ~= nil and CurrentDeathAreaRoom.ZoomFraction ~= nil then
		FocusCamera({ Fraction = CurrentDeathAreaRoom.ZoomFraction, Duration = 0.01 })
	elseif CurrentRun ~= nil and CurrentRun.CurrentRoom ~= nil and CurrentRun.CurrentRoom.ZoomFraction ~= nil then
		FocusCamera({ Fraction = CurrentRun.CurrentRoom.ZoomFraction, Duration = 0.01 })
	else
		FocusCamera({ Fraction = 1.0, Duration = 0.01 })
	end
	notify( "EditingModeOff" )

end