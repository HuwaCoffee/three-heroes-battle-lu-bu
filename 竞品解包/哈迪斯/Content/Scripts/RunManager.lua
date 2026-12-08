function CreateNewHero( prevRun )
	local newHeroData = GetEligibleHero()
	local newHero = DeepCopyTable( newHeroData )
	newHero.SpeakerId = 1
	newHero.Traits = {}

	newHero.SuperMeter = 0
	newHero.SuperMeterLimit = CalculateSuperMeter()

	if prevRun ~= nil then
		newHero.Weapons = ShallowCopyTable( prevRun.Hero.Weapons )
	end

	for s = 1, GetNumMetaUpgrades("ExtraChanceMetaUpgrade" ) do
		for i = 1, MetaUpgradeData["ExtraChanceMetaUpgrade"].ChangeValue do
			AddTrait( newHero, "MetaUpgradeLastStandTrait")
		end
	end

	newHero.RallyHealth.ConversionPercent = newHero.RallyHealth.ConversionPercent + ( GetNumMetaUpgrades( "RallyMetaUpgrade" ) * ( MetaUpgradeData.RallyMetaUpgrade.ChangeValue - 1 ))

	EquipLastAwardTrait( nil, newHero )

	if prevRun ~= nil and prevRun.BonusDarknessWeapon ~= nil and newHero.Weapons[ prevRun.BonusDarknessWeapon ] then
		AddTrait( newHero, "UnusedWeaponBonusTrait" )
	end

	return newHero
end

function CalculateStartingMoney()
	local maxRetainedMoney = GetTotalHeroTraitValue( "RetainedMoneyOnDeath" )
	local retainedMoney = 0

	local prevRun = GameState.RunHistory[#GameState.RunHistory]
	if prevRun ~= nil and prevRun.EndingMoney ~= nil then
		retainedMoney = math.min( maxRetainedMoney, prevRun.EndingMoney )
	end

	return retainedMoney + GetNumMetaUpgrades("MoneyMetaUpgrade") * MetaUpgradeData.MoneyMetaUpgrade.ChangeValue
end

function CalculateSuperMeter()
	return 100 -- this will be something fancy some day
end

function IsTraitEligible( currentRun, traitData )
	if traitData.ForceAtCompletedRuns ~= nil and GetCompletedRuns() == traitData.ForceAtCompletedRuns then
		return true
	end

	if traitData.MaxAmount ~= nil and traitData.MaxAmount <= GetTraitCount(CurrentRun.Hero, traitData) then
		return false
	end

	if not IsGameStateEligible( currentRun, traitData ) then
		return
	end

	return true

end

function GetEligibleHero()
	local eligibleHeroes = { }
	local runsComplete = GetCompletedRuns()
	DebugPrint({ Text = "GetEligibleHero - Runs Complete: "..tostring(runsComplete), LogOnly = true })
	for heroKey, heroData in pairs( HeroData ) do
		if heroData.RequiredMinCompletedRuns ~= nil and GetCompletedRuns() < heroData.RequiredMinCompletedRuns then
			-- haven't completed enough runs
			DebugPrint({ Text = "GetEligibleHero - Unavailable: (not enough runs) "..tostring(heroKey), LogOnly = true })
		elseif heroData.UnavailableAfterCompletedRuns ~= nil and GetCompletedRuns() >= heroData.UnavailableAfterCompletedRuns then
			-- completed too many runs
			DebugPrint({ Text = "GetEligibleHero - Unavailable: (too many runs) "..tostring(heroKey), LogOnly = true })
		else
			DebugPrint({ Text = "GetEligibleHero - Available: "..tostring(heroKey), LogOnly = true })
			eligibleHeroes[heroKey] = heroData
		end
	end
	local pickedHero = GetRandomValue( eligibleHeroes )
	return pickedHero
end

function StartNewGame()

	DebugAssert({ Condition = GameState == nil, "Overwriting existing game state!" })

	GameState = {}
	GameState.WeaponHistory = {}
	GameState.WeaponsTouched = {}
	GameState.WeaponsUnlocked = {}
	GameState.RunHistory = {}
	GameState.MetaUpgrades = {}
	GameState.WeaponKills = {}
	GameState.LootPickups = {}
	GameState.Cosmetics = {}
	GameState.NPCInteractions = {}
	GameState.ItemInteractions = {}
	GameState.EnemySpawns = {}
	GameState.EnemyKills = {}
	GameState.EnemyDamage = {}
	GameState.CompletedObjectiveSets = {}
	GameState.HintsShown = {}
	GameState.MetaPoints = 0
	GameState.GiftPoints = 0
	GameState.LockKeys = 0
	GameState.LockKeysGained = GameState.LockKeys
	GameState.HeardGhostLines = {}

	GameState.MetaUpgradesUnlocked = {}
	for metaUpgradeName, metaUpgradeData in pairs( MetaUpgradeData ) do
		if metaUpgradeData.Starting then
			GameState.MetaUpgradesUnlocked[metaUpgradeName] = true
		end
	end
	InitializeGiftData()
	GameState.ReturnedRandomEligibleSourceNames = {}
	GameState.Flags = {}
	if GetConfigOptionValue({ Name = "KioskMode" }) then
		GameState.Flags.KioskMode = true
	else
		GameState.Flags.DefaultMode = true
	end

	if CurrentRun == nil then
		StartNewRun()
	end

end

function StartNewRun( prevRun )

	SetupRunData()
	ResetUI()

	CurrentRun = {}
	CurrentRun.Hero = CreateNewHero( prevRun )
	CurrentRun.RoomHistory = {}
	UpdateRunHistoryCache( CurrentRun )

	CurrentRun.RoomCreations= {}
	CurrentRun.LootTypeHistory = {}
	CurrentRun.NPCInteractions = {}
	CurrentRun.AnimationState = {}
	CurrentRun.ActivationRecord = {}
	CurrentRun.SpeechRecord = {}
	CurrentRun.TextRecord = {}
	CurrentRun.TextLinesRecord = {}
	CurrentRun.TriggerRecord = {}
	CurrentRun.UseRecord = {}
	CurrentRun.GiftRecord = {}
	CurrentRun.HintRecord = {}
	CurrentRun.EnemyUpgrades = {}
	CurrentRun.BlockedEncounters = {}
	CurrentRun.InvulnerableFlags = {}
	CurrentRun.PhasingFlags = {}
	CurrentRun.Money = CalculateStartingMoney()
	CurrentRun.MoneySpent = 0
	CurrentRun.MoneyRecord = {}
	CurrentRun.BonusDarknessWeapon = GetRandomUnequippedWeapon()
	CurrentRun.ActiveObjectives = {}
	CurrentRun.RunDepthCache = 0
	CurrentRun.DamageRecord = {}
	CurrentRun.HealthRecord = {}
	CurrentRun.ActualHealthRecord = {}

	if not TextLinesRecord.AthenaFirstPickup then
		CurrentRun.Hero.TargetMetaRewardsAdjustSpeed = 10.0
	end

	InitializeRewardStores( CurrentRun )

	CurrentRun.CurrentRoom = ChooseStartingRoom( CurrentRun, "Tartarus" )

	for weaponName in pairs(CurrentRun.Hero.Weapons) do
		GameplayEvent({ EventId = "Weapons:"..weaponName..":NewRun" })
	end

	return CurrentRun

end

function GenerateRoomsAhead( currentRun )

	local runAhead = DeepCopyTable( currentRun )
	currentRun.RoomsAhead = {}
	local firstRoom = true
	while firstRoom or runAhead.CurrentRoom.NextRoomSet == nil do
		firstRoom = false
		local nextRoomData = ChooseNextRoomData( runAhead, {} )
		local nextRoom = CreateRoom( nextRoomData )
		table.insert( runAhead.RoomHistory, runAhead.CurrentRoom )
		runAhead.CurrentRoom = nextRoom
		table.insert( currentRun.RoomsAhead, nextRoom )
	end

end

function UpdateWeaponHistory(currentRun)
	local eligibleMeleeWeapons = GetEligibleMeleeWeapons()
	for index, weaponData in pairs(eligibleMeleeWeapons) do
		local weaponName = weaponData.Name
		if GameState.WeaponHistory[weaponName] == nil then
			GameState.WeaponHistory[weaponName] = 0
		end

		if currentRun.Hero.Weapons[weaponName] then
			GameState.WeaponHistory[weaponName] = 0
		else
			GameState.WeaponHistory[weaponName] = GameState.WeaponHistory[weaponName] + 1
		end
	end
end

function ChooseStartingRoom( currentRun, roomSetName )

	if GetCompletedRuns() == 0 then
		local forcedStartingRoom = GetMapName({ })
		if forcedStartingRoom ~= nil and forcedStartingRoom ~= "" then
			if RoomData[forcedStartingRoom] == nil then
				forcedStartingRoom = RoomData.BaseRoom.Name
			end
			local startingRoom = CreateRoom( RoomData[forcedStartingRoom] )
			return startingRoom
		end
	end

	local eligibleRooms = {}
	local forcedRooms = {}
	for roomName, roomData in pairs( RoomSetData[roomSetName] ) do
		if roomData.Starting and IsRoomEligible( currentRun, nil, roomData ) then
			table.insert( eligibleRooms, roomData )
			if IsRoomForced( currentRun, nil, roomData ) then
				table.insert( forcedRooms, roomData )
			end
		end
	end

	local startingRoomData = nil
	if not IsEmpty( forcedRooms ) then
		startingRoomData = GetRandomValue( forcedRooms )
	else
		startingRoomData = GetRandomValue( eligibleRooms )
	end

	local startingRoom = CreateRoom( startingRoomData )
	return startingRoom

end

function CreateRoom( roomData, args )
	if args == nil then
		args = {}
	end

	local room = DeepCopyTable( roomData )
	room.SpawnPoints = {}
	room.SpawnPointsUsed = {}
	room.VoiceLinesPlayed = {}
	if not args.SkipChooseEncounter then
		room.Encounter = ChooseEncounter( CurrentRun, room )
		RecordEncounter( CurrentRun, room.Encounter )
	end
	room.NumLieutenants = 0
	if args.RewardStoreName == nil then
		args.RewardStoreName = roomData.ForcedRewardStore or "RunProgress"
	end

	if not args.SkipChooseReward then
		room.RewardStoreName = args.RewardStoreName
		room.ChosenRewardType = ChooseRoomReward( CurrentRun, room, args.RewardStoreName, args.PreviouslyChosenRewards )
		SetupRoomReward( CurrentRun, room, args.PreviouslyChosenRewards )
	end

	local secretChance = room.SecretSpawnChance or RoomData.BaseRoom.SecretSpawnChance
	room.SecretChanceSuccess =  RandomChance( secretChance )

	local challengeChance = room.ChallengeSpawnChance or RoomData.BaseRoom.ChallengeSpawnChance
	room.ChallengeChanceSuccess = RandomChance( challengeChance )

	local wellShopChance = room.WellShopSpawnChance or RoomData.BaseRoom.WellShopSpawnChance
	room.WellShopChanceSuccess = RandomChance( wellShopChance )

	if CurrentRun.RoomCreations[room.Name] == nil then
		CurrentRun.RoomCreations[room.Name] = 0
	end
	CurrentRun.RoomCreations[room.Name] = CurrentRun.RoomCreations[room.Name] + 1

	return room
end

function SetupRoomReward( currentRun, room, previouslyChosenRewards )

	if room.ChosenRewardType == "Boon" and not room.ForceLootName then

		local chosenGod = nil
		if previouslyChosenRewards ~= nil then
			for i, data in pairs( previouslyChosenRewards ) do
				if data.RewardType == "Boon" then
					chosenGod = data.ForceLootName
				end
			end
		end
		-- Pre-generate specific type
		local lootData = ChooseLoot( chosenGod )
		for k, trait in pairs( CurrentRun.Hero.Traits ) do
			if trait ~= nil and trait.ForceBoonName ~= nil and trait.Uses > 0 then
				trait.Uses = trait.Uses - 1
				lootData = { Name = trait.ForceBoonName }
			end
		end
		room.ForceLootName = lootData.Name

	elseif room.ChosenRewardType == "Devotion" then
		local devotionEncounterName = GetRandomValue(room.DevotionEncounters)
		local encounterData = EncounterData[devotionEncounterName]
		local encounter = SetupEncounter( encounterData )
		room.Encounter = encounter
		RecordEncounter( currentRun, room.Encounter )

		room.Encounter.LootAName = GetInteractedGodThisRun()
		room.Encounter.LootBName = GetInteractedGodThisRun( room.Encounter.LootAName )

	end
end

function ChooseNextRoomData( currentRun, args )
	local currentRoom = currentRun.CurrentRoom
	local roomSetName = currentRun.CurrentRoom.RoomSetName or "Tartarus"
	if args.ForceNextRoomSet ~= nil then
		roomSetName = args.ForceNextRoomSet
	elseif currentRoom.NextRoomSet ~= nil then
		roomSetName = GetRandomValue( currentRoom.NextRoomSet )
	elseif currentRoom.UsePreviousRoomSet then
		local previousRoom = GetPreviousRoom(currentRun) or currentRoom
		roomSetName = previousRoom.RoomSetName or "Tartarus"
	elseif currentRoom.NextRoomSetNoGenerate ~= nil then
		roomSetName = GetRandomValue( currentRoom.NextRoomSetNoGenerate )
	end

	local roomDataSet = args.RoomDataSet or RoomSetData[roomSetName]
	local nextRoomData = nil
	if ForceNextRoom ~= nil and RoomData[ForceNextRoom] ~= nil then
		nextRoomData = RoomData[ForceNextRoom]
		ForceNextRoom = nil
	elseif args.ForceNextRoom ~= nil and RoomData[args.ForceNextRoom] ~= nil then
		nextRoomData = RoomData[args.ForceNextRoom]
	elseif currentRoom.LinkedRoom ~= nil or currentRoom.LinkedRooms ~= nil then
		local nextRoomName = currentRoom.LinkedRoom
		if currentRoom.LinkedRooms ~= nil then
			local validRoomNames = {}
			for i, linkedRoomName in ipairs( CollapseTableOrdered( currentRoom.LinkedRooms ) ) do
				if IsRoomEligible( currentRun, currentRoom, roomDataSet[linkedRoomName], args ) then
					table.insert( validRoomNames, linkedRoomName )
				end
			end
			nextRoomName = GetRandomValue( validRoomNames )
		end

		if nextRoomName ~= nil then
			nextRoomData = roomDataSet[nextRoomName]
		end
	end

	if nextRoomData == nil then
		local eligibleRooms = {}
		local forcedRooms = {}
		for i, kvp in ipairs( CollapseTableAsOrderedKeyValuePairs( roomDataSet ) ) do
			local roomName = kvp.Key
			local roomData = kvp.Value
			if IsRoomEligible( currentRun, currentRoom, roomData, args ) then
				table.insert( eligibleRooms, roomData )
				if IsRoomForced( currentRun, currentRoom, roomData, args ) then
					table.insert( forcedRooms, roomData )
				end
			end
		end
		if not IsEmpty( forcedRooms ) then
			nextRoomData = GetRandomValue( forcedRooms )
		else
			nextRoomData = GetRandomValue( eligibleRooms )
		end
	end
	return nextRoomData

end

function IsRoomForced( currentRun, currentRoom, nextRoomData, args )
	if nextRoomData.AlwaysForce then
		return true
	end

	if args == nil then
		args = {}
	end

	local depthSkip = args.RoomsSkipped or 0
	local currentRunDepth = currentRun.RunDepthCache + depthSkip
	if nextRoomData.ForceAtRunDepth ~= nil and currentRunDepth == nextRoomData.ForceAtRunDepth then
		return true
	end
	if nextRoomData.ForceAtRunDepthMin ~= nil and currentRunDepth >= nextRoomData.ForceAtRunDepthMin then
		if currentRunDepth >= nextRoomData.ForceAtRunDepthMax then
			return true
		else
			local forcedChance = 1 / (nextRoomData.ForceAtRunDepthMax - currentRunDepth)
			if RandomChance( forcedChance ) then
				return true
			end
		end
	end
	local currentBiomeDepth = currentRun.BiomeDepthCache + depthSkip
	if nextRoomData.ForceAtBiomeDepth ~= nil and currentBiomeDepth == nextRoomData.ForceAtBiomeDepth then
		return true
	end
	if nextRoomData.ForceAtBiomeDepthMin ~= nil and currentBiomeDepth >= nextRoomData.ForceAtBiomeDepthMin then
		if currentBiomeDepth >= nextRoomData.ForceAtBiomeDepthMax then
			return true
		else
			local forcedChance = 1 / (nextRoomData.ForceAtBiomeDepthMax - currentBiomeDepth)
			if RandomChance( forcedChance ) then
				return true
			end
		end
	end

	if nextRoomData.ForceChooseFirstTimeEligible and not HasSeenRoom( nextRoomData.Name ) then
		return true
	end

	return false

end

function IsRoomEligible( currentRun, currentRoom, nextRoomData, args )
	if args == nil then
		args = {}
	end

	if nextRoomData == nil then
		return false
	end

	local excludedNames = args.ExcludedNames
	local excludedTypes = args.ExcludedTypes
	local excludedRewards = args.ExcludedRewards
	local roomsSkipped = args.DepthSkip or 0

	if nextRoomData.DebugOnly then
		return false
	end

	if excludedNames ~= nil and excludedNames[nextRoomData.Name] then
		return false
	end

	if excludedTypes ~= nil and excludedTypes[nextRoomData.Type] then
		return false
	end

	if excludedRewards ~= nil and not IsEmpty(nextRoomData.RewardTypes) and ContainsAll(excludedRewards, nextRoomData.RewardTypes) then
		return false
	end

	if currentRoom ~= nil then
		if nextRoomData.Name == currentRoom.Name then
			return false
		end
		if nextRoomData.Starting and not currentRoom.AllowNextRoomStarting then
			return false
		end
		if nextRoomData.RequiresLinked then
			if currentRoom.LinkedRoom ~= nextRoomData.Name and ( currentRoom.LinkedRooms == nil or not Contains( currentRoom.LinkedRooms, nextRoomData.Name ) ) then
				return false
			end
		end

	end

	if nextRoomData.MaxAppearancesThisRun ~= nil and currentRun.RoomCountCache[nextRoomData.Name] ~= nil and currentRun.RoomCountCache[nextRoomData.Name] >= nextRoomData.MaxAppearancesThisRun then
		return false
	end
	if nextRoomData.MaxAppearancesThisBiome ~= nil and currentRun.BiomeRoomCountCache[nextRoomData.Name] ~= nil and currentRun.BiomeRoomCountCache[nextRoomData.Name] >= nextRoomData.MaxAppearancesThisBiome then
		return false
	end

	if nextRoomData.MaxCreationsThisRun ~= nil and currentRun.RoomCreations[nextRoomData.Name] ~= nil and currentRun.RoomCreations[nextRoomData.Name] >= nextRoomData.MaxCreationsThisRun then
		return false
	end

	if not IsGameStateEligible( currentRun, nextRoomData , nil, args) then
		return false
	end
	return true

end

function GetNumRoomAppearances( roomHistory, nextRoomData )
	if roomHistory == nil then
		return 0
	end

	local numAppearances = 0
	for roomOrder, roomData in pairs( roomHistory ) do
		if roomData.Name == nextRoomData.Name then
			numAppearances = numAppearances + 1
		end
	end
	return numAppearances
end

function ChooseEncounter( currentRun, room )

	DebugAssert({ Condition = room ~= nil, Text = "Choosing an encounter for a nil room!" })

	local encounterData = nil
	if ForceNextEncounter ~= nil then
		encounterData = EncounterData[ForceNextEncounter]
		ForceNextEncounter = nil
	else
		local eligibleEncounters = {}
		local forcedEncounters = {}
		if room.LegalEncounters ~= nil then
			for k, encounterName in pairs( room.LegalEncounters ) do
				local encounterData = EncounterData[encounterName]
				if IsEncounterEligible( currentRun, room, encounterData ) then
					table.insert( eligibleEncounters, encounterData )
					if IsEncounterForced( currentRun, room, encounterData ) then
						table.insert( forcedEncounters, encounterData )
					end
				end
			end
		else
			for encounterName, encounterData in pairs( EncounterData ) do
				if IsEncounterEligible( currentRun, room, encounterData ) then
					table.insert( eligibleEncounters, encounterData )
					if IsEncounterForced( currentRun, room, encounterData ) then
						table.insert( forcedEncounters, encounterData )
					end
				end
			end
		end

		local roomName = room.Name
		if roomName == nil then
			roomName = GetKey(RoomData, room)
		end

		if roomName == nil then
			roomName = tostring(room.HelpTextId)..":"..tostring(room.Type)..":"..tostring(room.LegalEncounters[1])
		end

		DebugAssert({ Condition = not IsEmpty( eligibleEncounters ) or not IsEmpty(forcedEncounters), Text = "No encounters available for "..tostring(roomName).."!" })

		if not IsEmpty( forcedEncounters ) then
			encounterData = GetRandomValue( forcedEncounters )
		else
			encounterData = GetRandomValue( eligibleEncounters )
		end
	end

	local makeHardEncounter = false
	if room.ChosenRewardType == "RoomRewardMetaPointDropHard" or room.ChosenRewardType == "RoomRewardMoneyDropHard" then
		makeHardEncounter = true
	end

	local encounter = SetupEncounter(encounterData, makeHardEncounter)

	return encounter

end

function SetupEncounter( encounterData, makeHardEncounter )
	local encounter = DeepCopyTable( encounterData )
	encounter.IsHardEncounter = makeHardEncounter

	if encounter.Generated then
		GenerateEncounter(CurrentRun, CurrentRun.CurrentRoom, encounter)
	end

	-- Check if enemies need to be introduced
	if encounter ~= nil and encounter.SpawnWaves ~= nil and not encounter.SkipIntroEncounterCheck then
		for k, wave in pairs(encounter.SpawnWaves) do
			for k, spawnData in pairs(wave.Spawns) do
				local requiredIntroEncounterName = EnemyData[spawnData.Name].RequiredIntroEncounter
				if requiredIntroEncounterName ~= nil and not HasEncounterBeenCompleted(requiredIntroEncounterName) and IsGameStateEligible( CurrentRun, EncounterData[requiredIntroEncounterName] ) then
					encounter = DeepCopyTable(EncounterData[requiredIntroEncounterName])
					if encounter.Generated then
						GenerateEncounter(CurrentRun, CurrentRun.CurrentRoom, encounter)
					end
				end
			end
		end
	end

	return encounter
end

function ChooseChallengeEncounter( room )

	DebugAssert({ Condition = room ~= nil, Text = "Choosing a challenge for a nil room." })

	local encounterName = room.ChallengeEncounterName
	DebugAssert({ Condition = encounterName ~= nil, Text = "Room has no ChallengeEncounter set." })
	local encounter = DeepCopyTable( EncounterData[encounterName] )

	if encounter.Generated then
		GenerateEncounter(CurrentRun, room, encounter)
	end

	return encounter
end

function GenerateEncounter( currentRun, room, encounterData )
	if encounterData.IsHardEncounter and encounterData.HardEncounterOverrideValues then
		DebugPrint({ Text = "Overwriting for hard encounter" })
		OverwriteTableKeys(encounterData, encounterData.HardEncounterOverrideValues)
	end

	-- Encounter Difficulty
	local depthDifficultyRamp = encounterData.DepthDifficultyRamp or 0.45
	local difficultyModifer = encounterData.DifficultyModifier or 0

	-- resources
	local metaPointStoreRamp = encounterData.MetaPointStoreRamp or 0
	encounterData.MetaPointStore = math.ceil( currentRun.RunDepthCache * metaPointStoreRamp * GetTotalHeroTraitValue("RoomMetaPointMultiplier", { IsMultiplier = true }))

	local moneyDropStoreRamp = encounterData.MoneyDropCapDepthRamp or 0
	encounterData.MoneyDropStore = ( RandomInt( encounterData.MoneyDropCapMin, encounterData.MoneyDropCapMax ) + currentRun.RunDepthCache * moneyDropStoreRamp ) or 0
	DebugPrint({ Text = "Encounter Money Store Cap: "..tostring( encounterData.MoneyDropStore ) })

	local baseDifficulty = encounterData.BaseDifficulty or EncounterData.Generated.BaseDifficulty
	encounterData.DifficultyRating = baseDifficulty + currentRun.BiomeDepthCache * depthDifficultyRamp + difficultyModifer

	if encounterData.ManualDifficulty ~= nil then
		local manualDifficulty = encounterData.ManualDifficulty[currentRun.BiomeDepthCache]
		if manualDifficulty ~= nil then
			encounterData.DifficultyRating = manualDifficulty + difficultyModifer
		end
	end

	local minDifficulty = encounterData.MinimumDifficulty or MinimumDifficulty
	encounterData.DifficultyRating = math.max(minDifficulty, encounterData.DifficultyRating)

	encounterData.ActiveEnemyCap = CalculateActiveEnemyCap( currentRun, currentRoom, encounterData )
	encounterData.Blacklist = encounterData.Blacklist or {}

	-- Encounter Blueprint

	-- Wave Count
	local minWaves = encounterData.MinWaves or 1
	local maxWaves = encounterData.MaxWaves or 1
	local waveCount = RandomInt(minWaves, maxWaves)

	-- Wave Setup
	local preExistingWaves = 0
	for waveIndex=1, waveCount do
		if encounterData.SpawnWaves[waveIndex] == nil then
			local waveTemplate = encounterData.WaveTemplate
			if encounterData.ManualWaveTemplates ~= nil and encounterData.ManualWaveTemplates[waveIndex] ~= nil then
				waveTemplate = encounterData.ManualWaveTemplates[waveIndex]
			elseif encounterData.ManualWaveTemplates ~= nil and encounterData.ManualWaveTemplates[-1 * (waveCount - waveIndex)] then
				waveTemplate = encounterData.ManualWaveTemplates[-1 * (waveCount - waveIndex)]
			end
			encounterData.SpawnWaves[waveIndex] = DeepCopyTable(waveTemplate)
			local wave = encounterData.SpawnWaves[waveIndex]

			if waveIndex == 1 then
				wave.StartDelay = 0
				wave.OverrideValues = nil
			end

			if encounterData.WaveTemplate.AddAtTime ~= nil then
				wave.AddAtTime = encounterData.TimeLimit - (encounterData.AddAtTimeInterval * (waveIndex - 1))
			end

			-- Wave Difficulty
			wave.DifficultyRating = WaveDifficultyPatterns[waveCount][waveIndex] * encounterData.DifficultyRating
		else
			local wave = encounterData.SpawnWaves[waveIndex]
			wave.DifficultyRating = WaveDifficultyPatterns[waveCount][waveIndex] * encounterData.DifficultyRating
			preExistingWaves = preExistingWaves + 1
		end
	end

	local requireCompletedIntro = encounterData.RequireCompletedIntro
	local minDepthBeforeIntros = RoomData.BaseRoom.MinDepthBeforeIntros
	if room ~= nil then
		minDepthBeforeIntros = room.MinDepthBeforeIntros or RoomData.BaseRoom.MinDepthBeforeIntros
	end
	if GetBiomeDepth(CurrentRun) < minDepthBeforeIntros then
		requireCompletedIntro = true
	end


	if not encounterData.BlockHighlightEncounter and preExistingWaves == 0 and waveCount > 1 and encounterData.EncounterType ~= "SurvivalChallenge" then
		-- Highlight Encounter - Pick an enemy as the highlight in each wave
		DebugPrint({ Text = "Generating Highlght Encounter" })
		local eligibleEnemies = {}
		encounterData.SpawnWaves[1].TypeCount = 1
		for k, enemyName in pairs( encounterData.EnemySet ) do
			if IsEnemyEligible(enemyName, encounterData, encounterData.SpawnWaves[1]) then
				table.insert(eligibleEnemies, enemyName)
			end
		end

		if IsEmpty( eligibleEnemies ) then
			DebugAssert({ Condition = true, Text = "No eligible enemies to highlight!" })
		else
			local highlightEnemy = RemoveRandomValue(eligibleEnemies)
			if EnemyData[highlightEnemy].EnemySightedVoiceLines ~= nil then
				encounterData.DistanceTriggers = encounterData.DistanceTriggers or {}
				table.insert(encounterData.DistanceTriggers,
					{
						Name = highlightEnemy.."SightedVoiceLines",
						TriggerGroup = {"GroundEnemies", "FlyingEnemies"}, WithinDistance = 700,
						VoiceLines = EnemyData[highlightEnemy].EnemySightedVoiceLines
					}
				)
			end

			encounterData.Blacklist[highlightEnemy] = true
			local waveTypeCount = 1
			for waveNum, wave in ipairs(encounterData.SpawnWaves) do
				AddToSpawnTable(wave.Spawns, highlightEnemy)
				local encounterMaxTypes = math.floor(encounterData.MaxTypes + (encounterData.TypeCountDepthRamp * GetBiomeDepth(CurrentRun)))
				wave.TypeCount = math.min(waveTypeCount, encounterMaxTypes)
				waveTypeCount = waveTypeCount + 1

				wave.RequireCompletedIntro = wave.requireCompletedIntro or requireCompletedIntro
				FillEnemyTypes(encounterData, wave)
				FillEnemyCounts(encounterData, wave)
			end
		end
	else
		-- Family Encounter
		DebugPrint({ Text = "Generating Family Encounter" })
		for waveNum, wave in pairs(encounterData.SpawnWaves) do
			if waveNum > preExistingWaves then
				wave.RequireCompletedIntro = wave.requireCompletedIntro or requireCompletedIntro
				FillEnemyTypes(encounterData, wave)
				FillEnemyCounts(encounterData, wave)
			end
		end
	end
end

function FillEnemyTypes( encounterData, wave )
	local spawnTable = wave.Spawns
	local requireCompletedIntro = wave.RequireCompletedIntro

	local typeCountDepthRamp = encounterData.TypeCountDepthRamp or 0
	local minTypes = wave.MinTypes or encounterData.MinTypes
	local maxTypes = wave.MaxTypes or math.floor(encounterData.MaxTypes + (typeCountDepthRamp * GetBiomeDepth(CurrentRun)))
	local enemyTypeCount = wave.TypeCount or RandomInt(minTypes, maxTypes)
	if enemyTypeCount > encounterData.MaxTypesCap then
		enemyTypeCount = encounterData.MaxTypesCap
	end
	encounterData.TypeCount = enemyTypeCount

	local eligibleEnemies = {}
	for k, enemyName in pairs( encounterData.EnemySet ) do
		if IsEnemyEligible(enemyName, encounterData, wave) then
			table.insert(eligibleEnemies, enemyName)
		end
	end

	local typesToAdd = enemyTypeCount - TableLength(spawnTable)

	-- Make sure there are enough enemy types to choose from
	local eligibleEnemiesCount = TableLength(eligibleEnemies)
	DebugAssert({ Condition = eligibleEnemiesCount > 0, Text = "No eligible enemies. Did you direct load this map?" })
	if eligibleEnemiesCount < typesToAdd then
		typesToAdd = eligibleEnemiesCount
		DebugPrint({ Text = "Not enough eligible enemies. Reducing type count." })
	end

	for i=1, typesToAdd do
		local newTypeName = RemoveRandomValue(eligibleEnemies)
		AddToSpawnTable(spawnTable, newTypeName)

		if EnemyData[newTypeName].GeneratorData ~= nil and EnemyData[newTypeName].GeneratorData.BlockEnemyTypes ~= nil then
			for k, enemyType in pairs(EnemyData[newTypeName].GeneratorData.BlockEnemyTypes) do
				RemoveValue(eligibleEnemies, enemyType)
			end
		end

		if encounterData.EncounterType == "SurvivalChallenge" then
			if EnemyData[newTypeName].GeneratorData ~= nil and EnemyData[newTypeName].GeneratorData.BlockEnemyTypesSurvival ~= nil then
				for k, enemyType in pairs(EnemyData[newTypeName].GeneratorData.BlockEnemyTypesSurvival) do
					RemoveValue(eligibleEnemies, enemyType)
				end
			end
		end
	end
end

function AddToSpawnTable(spawnTable, newTypeName)
	local newTypeData = { Name = newTypeName, TotalCount = 0, Generated = true }
	table.insert(spawnTable, newTypeData)
end

function FillEnemyCounts( encounterData, wave )
	local spawnTable = wave.Spawns

	if encounterData.InfiniteSpawns then
		for k, spawnData in ipairs( spawnTable ) do
			if spawnData.Generated or spawnData.CountMin == nil and spawnData.CountMax == nil and spawnData.TotalCount == nil then
				spawnData.InfiniteSpawns = true
			end
		end
		return
	end

	local accumulatedDifficulty = 0
	local generateCount = 0

	for k, spawnData in ipairs( spawnTable ) do
		DebugAssert({ Condition = spawnData.Name ~= nil, Text = "Enemy spawn  is nil. Probably did not have any eligible enemies (because of direct load?)." })

		-- Calculate how much difficulty the pre-made spawns have
		if not spawnData.Generated and ((spawnData.CountMin ~= nil and spawnData.CountMax ~= nil) or spawnData.TotalCount ~= nil) then
			local count = spawnData.TotalCount or spawnData.CountMax
			accumulatedDifficulty = accumulatedDifficulty + (EnemyData[spawnData.Name].GeneratorData.DifficultyRating * count)
		else
			spawnData.Generated = true
			spawnData.TotalCount = spawnData.TotalCount or 0
			spawnData.GeneratorData = EnemyData[spawnData.Name].GeneratorData
			generateCount = generateCount + 1
		end
	end

	-- Allot each enemy type their piece of the difficulty pie
	for typesGenerated, spawnData in ipairs( spawnTable ) do
		if spawnData.Generated then
			local remainingDifficulty = wave.DifficultyRating - accumulatedDifficulty
			local difficultySlice = 0

			if typesGenerated == generateCount then
				if remainingDifficulty < 0 then
					remainingDifficulty = 0
				end

				difficultySlice = remainingDifficulty
			else
				local mean = wave.DifficultyRating/generateCount
				local stddev = mean / 3
				difficultySlice = RandomNormal(mean, stddev)

				if difficultySlice > remainingDifficulty then
					difficultySlice = remainingDifficulty
				end
				-- Spawn a minimum of one of each enemy type
				if difficultySlice < spawnData.GeneratorData.DifficultyRating then
					difficultySlice = spawnData.GeneratorData.DifficultyRating
				end
			end

			local allowedCount = math.ceil(difficultySlice / spawnData.GeneratorData.DifficultyRating)

			-- Dont go over a types individual maximum
			if spawnData.GeneratorData.MaxCount ~= nil and allowedCount > spawnData.GeneratorData.MaxCount then
				allowedCount = spawnData.GeneratorData.MaxCount
			end

			if allowedCount < 0 then
				allowedCount = 0
			end

			spawnData.TotalCount = spawnData.TotalCount + allowedCount

			local typeDifficulty = spawnData.GeneratorData.DifficultyRating * allowedCount
			accumulatedDifficulty = accumulatedDifficulty + typeDifficulty
		end
	end
end

function IsEnemyEligible( enemyName, encounterData, wave )
	if wave ~= nil and wave.RequireCompletedIntro and EnemyData[enemyName].RequiredIntroEncounter ~= nil and not HasEncounterBeenCompleted(EnemyData[enemyName].RequiredIntroEncounter) then
		return false
	end

	if encounterData.Blacklist ~= nil and encounterData.Blacklist[enemyName] then
		return false
	end

	if wave ~= nil then
		if wave.TypeCount == 1 and EnemyData[enemyName].GeneratorData.BlockSolo then
			return false
		end

		for k, spawnData in pairs(wave.Spawns) do
			if spawnData.Name ~= nil and enemyName == spawnData.Name then
				return false
			end

			if spawnData.Name ~= nil and EnemyData[spawnData.Name].GeneratorData ~= nil and EnemyData[spawnData.Name].GeneratorData.BlockEnemyTypes ~= nil then
				for k, enemyType in pairs(EnemyData[spawnData.Name].GeneratorData.BlockEnemyTypes) do
					if enemyType == enemyName then
						return false
					end
				end
			end
		end
	end

	if not IsGameStateEligible(CurrentRun, EnemyData[enemyName]) then
		return false
	end

	return true
end

function IsEncounterForced( currentRun, room, nextEncounterData )

	if nextEncounterData.AlwaysForce then
		return true
	end

	if nextEncounterData.ForceAfterRun ~= nil and GetCompletedRuns() > nextEncounterData.ForceAfterRun then
		return true
	end

	return false

end

function IsEncounterEligible( currentRun, room, nextEncounterData )

	if room.LegalEncounters ~= nil and not room.LegalEncountersDictionary[nextEncounterData.Name] then
		return false
	end

	if room.IllegalEncounters ~= nil and room.IllegalEncountersDictionary[nextEncounterData.Name] then
		return false
	end

	if nextEncounterData.MaxAppearancesThisRun ~= nil and currentRun.EncountersOccuredCache[nextEncounterData.Name] ~= nil and currentRun.EncountersOccuredCache[nextEncounterData.Name] >= nextEncounterData.MaxAppearancesThisRun then
		return false
	end
	if nextEncounterData.MaxAppearancesThisBiome ~= nil and currentRun.EncountersOccuredBiomeCache[nextEncounterData.Name] ~= nil and currentRun.EncountersOccuredBiomeCache[nextEncounterData.Name] >= nextEncounterData.MaxAppearancesThisBiome then
		return false
	end

	if nextEncounterData.MinRoomsBetweenType ~= nil and currentRun.EncountersDepthCache[nextEncounterData.Name] ~= nil then
		local roomsSinceType = currentRun.RunDepthCache - currentRun.EncountersDepthCache[nextEncounterData.Name]
		if roomsSinceType < nextEncounterData.MinRoomsBetweenType then
			return false
		end
	end

	if currentRun.BlockedEncounters[nextEncounterData.Name] then
		return false
	end

	if nextEncounterData.BlockedByPreviousEncountersThisRun ~= nil then
		for k, blockingEncounterName in pairs( nextEncounterData.BlockedByPreviousEncountersThisRun ) do
			if HasEncounterOccurred( currentRun, blockingEncounterName ) then
				return false
			end
		end
	end

	if not IsGameStateEligible( currentRun, nextEncounterData ) then
		return false
	end

	return true

end

function GetNumEncounterAppearances( roomHistory, nextEncounterData )
	local numAppearances = 0
	for roomOrder, roomData in pairs( roomHistory ) do
		if roomData.Encounter.Name == nextEncounterData.Name then
			numAppearances = numAppearances + 1
		end
	end
	return numAppearances
end

function HasEncounterOccurred( currentRun, encounterName, requireCompleted )

	if requireCompleted then
		if currentRun.EncountersCompletedCache[encounterName] ~= nil then
			return true
		end
	else
		if currentRun.EncountersOccuredCache[encounterName] ~= nil then
			return true
		end
	end

	return false

end

function HasEncounterBeenCompleted( encounterName )

	if CurrentRun.EncountersCompletedCache[encounterName] ~= nil then
		return true
	end

	for k, run in pairs( GameState.RunHistory ) do
		if run.EncountersCompletedCache[encounterName] ~= nil then
			return true
		end
	end

	return false
end

function IsInspectPointEligible( currentRun, source, inspectPointData )

	if inspectPointData.PlayOnce and HasUsed( inspectPointData.ObjectId ) then
		return false
	end

	if inspectPointData.PlayOnceThisRun and HasUsedThisRun( inspectPointData.ObjectId ) then
		return false
	end

	if not IsGameStateEligible( currentRun, inspectPointData ) then
		return false
	end

	return true
end

function ChooseLoot( excludeLootName, forceLootName )

	local newLootName = nil
	if forceLootName ~= nil then
		newLootName = forceLootName
	else
		local eligibleLootNames = GetEligibleLootNames( excludeLootName )
		newLootName = GetRandomValue( eligibleLootNames )
	end

	local newlootData = LootData[newLootName]
	return newlootData

end

function InitializeRewardStores( run )

	run.RewardStores = {}
	for storeName, storeData in pairs( RewardStoreData ) do
		run.RewardStores[storeName] = DeepCopyTable( storeData )
	end

end

function IsRoomRewardEligible( run, room, reward, previouslyChosenRewards )

	if not reward.AllowDuplicates and previouslyChosenRewards ~= nil then
		local previouslyChosen = false
		for k, prevReward in pairs( previouslyChosenRewards ) do
			if prevReward.RewardType == reward.Name then
				return false
			end
		end
	end

	if room.EligibleRewards ~= nil and not Contains( room.EligibleRewards, reward.Name ) then
		return false
	end

	if room.IneligibleRewards ~= nil and Contains( room.IneligibleRewards, reward.Name ) then
		return false
	end

	if not IsGameStateEligible( run, reward, reward.GameStateRequirements ) then
		return false
	end

	return true

end

function ChooseRoomReward( run, room, rewardStoreName, previouslyChosenRewards )

	if room.NoReward then
		return nil
	end

	if room.ForcedReward ~= nil then
		return room.ForcedReward
	end
	if room.ForcedFirstReward ~= nil and IsEmpty( previouslyChosenRewards ) then
		return room.ForcedFirstReward
	end

	if room.ChooseRewardRequirements ~= nil then
		if not IsGameStateEligible( run, room, room.ChooseRewardRequirements ) then
			return nil
		end
	end

	if room.ForcedRewards ~= nil then
		for k, forcedReward in pairs( room.ForcedRewards ) do
			if IsGameStateEligible( run, forcedReward, forcedReward.GameStateRequirements ) then
				room.ForceLootName = forcedReward.LootName
				return forcedReward.Name
			end
		end
	end

	local eligibleRewardKeys = {}
	for key, reward in pairs( run.RewardStores[rewardStoreName] ) do
		if IsRoomRewardEligible( CurrentRun, room, reward, previouslyChosenRewards ) then
			table.insert( eligibleRewardKeys, key )
		end
	end

	if IsEmpty( eligibleRewardKeys ) then
		-- Nothing eligible, add another set (no need to throw out the ineligible rewards remaining)
		local newRewardSet = DeepCopyTable( RewardStoreData[rewardStoreName] )
		ConcatTableValues( run.RewardStores[rewardStoreName], newRewardSet )
		return ChooseRoomReward( run, room, rewardStoreName, previouslyChosenRewards )
	end

	local rewardKey = GetRandomValue( eligibleRewardKeys )
	local reward = run.RewardStores[rewardStoreName][rewardKey]
	run.RewardStores[rewardStoreName][rewardKey] = nil
	CollapseTable( run.RewardStores[rewardStoreName] )

	return reward.Name

end

function GetEligibleLootNames( excludeLootName )
	local eligibleLootNames = nil
	if ReachedMaxGods() then
		eligibleLootNames = OrderedKeysToList( CurrentRun.LootTypeHistory )
	else
		eligibleLootNames = OrderedKeysToList( LootData )
	end

	local output = {}
	for i, lootName in pairs(eligibleLootNames) do
		local lootData = LootData[lootName]
		if not lootData.DebugOnly and lootData.GodLoot and IsGameStateEligible( CurrentRun, lootData ) then
			table.insert(output, lootName)
		end
	end
	RemoveValue( output, excludeLootName )
	return output
end

function GetInteractedGods( needsEnemyUpgrade )
	needsEnemyUpgrade = needsEnemyUpgrade or false
	local interactedGods = {}
	if GameState.LootPickups ~= nil then
		for lootName, amount in pairs( GameState.LootPickups ) do
			if amount >= 1 and ( not needsEnemyUpgrade or EnemyUpgradeData[lootName] ~= nil ) then
				table.insert( interactedGods, lootName )
			end
		end
	end
	return interactedGods
end

function GetEligibleInteractedGods( ignoredGod )
	local eligibleGods = GetEligibleLootNames(ignoredGod)
	local interactedGods = GetInteractedGods()
	local unionGods = {}
	for i, godName in pairs(eligibleGods) do
		if Contains(interactedGods, godName ) then
			table.insert( unionGods, godName )
		end
	end
	if IsEmpty(unionGods) then
		DebugPrint({ Text = "No god both eligible and interacted with! Probably a debug save?"})
		return eligibleGods
	end
	return unionGods
end

function GetEligibleInteractedGod( ignoredGod )
	return GetRandomValue(GetEligibleInteractedGods( ignoredGod ))
end

function GetInteractedGodsThisRun(ignoredGod)
	local interactedGods = {}
	for lootName, i in pairs(CurrentRun.LootTypeHistory) do
		if LootData[lootName].GodLoot and lootName ~= ignoredGod then
			table.insert( interactedGods, lootName )
		end
	end
	return interactedGods
end

function GetInteractedGodThisRun( ignoredGod )
	return GetRandomValue(GetInteractedGodsThisRun(ignoredGod))
end

function ReachedMaxGods()
	local maxLootTypes = 4
	return TableLength(GetInteractedGodsThisRun()) >= maxLootTypes
end

function EndRun( currentRun )
	table.insert( GameState.RunHistory, currentRun )
	CurrentRun.CurrentRoom = nil
	CurrentRun = nil
end

function UpdateRunHistoryCache( run, roomAdded )

	run.RoomCountCache = run.RoomCountCache or {}
	run.BiomeRoomCountCache = run.BiomeRoomCountCache or {}

	run.EncountersOccuredCache = run.EncountersOccuredCache or {}
	run.EncountersOccuredBiomeCache = run.EncountersOccuredBiomeCache or {}
	run.EncountersCompletedCache = run.EncountersCompletedCache or {}
	run.EncountersDepthCache = run.EncountersDepthCache or {}

	run.RunDepthCache = GetRunDepth( run )
	run.BiomeDepthCache = GetBiomeDepth( run )

	if roomAdded ~= nil then
		if run.RoomCountCache[roomAdded.Name] == nil then
			run.RoomCountCache[roomAdded.Name] = 0
		end
		run.RoomCountCache[roomAdded.Name] = run.RoomCountCache[roomAdded.Name] + 1

		if roomAdded.RoomSetName ~= run.RoomHistory[#run.RoomHistory].RoomSetName then
			run.BiomeRoomCountCache = {}
			run.EncountersOccuredBiomedCache = {}
		end

		if run.BiomeRoomCountCache[roomAdded.Name] == nil then
			run.BiomeRoomCountCache[roomAdded.Name] = 0
		end
		run.BiomeRoomCountCache[roomAdded.Name] = run.BiomeRoomCountCache[roomAdded.Name] + 1
	end

end

function GetRunDepth( currentRun )
	if currentRun.RoomHistory == nil then
		return 0
	end

	local depth = 1
	if currentRun.CurrentRoom and currentRun.CurrentRoom.DepthSkip then
		depth = currentRun.CurrentRoom.DepthSkip + 1
	end
	for k, room in pairs( currentRun.RoomHistory ) do
		if room.DepthSkip then
			depth = depth + room.DepthSkip
		end
		depth = depth + 1
	end
	return depth

end

function GetBiomeDepth( currentRun )

	local depth = 1
	if currentRun.CurrentRoom and currentRun.CurrentRoom.DepthSkip then
		depth = currentRun.CurrentRoom.DepthSkip + 1
	end
	if currentRun.CurrentRoom == nil or currentRun.CurrentRoom.NextRoomSet ~= nil then
		-- @refactor Ambiguous point 'between' biomes?
		return depth
	end

	for roomIndex = #currentRun.RoomHistory, 1, -1 do
		local room = currentRun.RoomHistory[roomIndex]
		if room.NextRoomSet ~= nil then
			return depth
		end
		if room.DepthSkip then
			depth = depth + room.DepthSkip
		end
		depth = depth + 1
	end
	return depth

end

function GetBiomeRoomHistory( currentRun )

	local roomHistory = {}

	if currentRun.CurrentRoom == nil or currentRun.CurrentRoom.NextRoomSet ~= nil then
		-- @refactor Ambiguous point 'between' biomes?
		return roomHistory
	end

	for roomIndex = #currentRun.RoomHistory, 1, -1 do
		local room = currentRun.RoomHistory[roomIndex]
		if room.NextRoomSet ~= nil then
			return roomHistory
		end
		table.insert( roomHistory, 1, room )
	end
	return roomHistory

end

function GetPreviousRoom( currentRun )
	local prevRoomIndex = TableLength( currentRun.RoomHistory )
	return currentRun.RoomHistory[prevRoomIndex]
end

function GetRunCompletedRooms( currentRun )
	return TableLength( currentRun.RoomHistory )
end

function GetCompletedRuns()
	GameState.CompletedRunsCache = TableLength( GameState.RunHistory )
	return GameState.CompletedRunsCache
end

function HasSeenRoom( roomName )
	for k, run in ipairs( GameState.RunHistory ) do
		for j, room in ipairs( run.RoomHistory ) do
			if room.Name == roomName then
				return true
			end
		end
	end

	return false
end

-- 'cleared' means achieved a victory condition as opposed to dying
function GetNumRunsCleared()
	local runsCleared = 0
	if CurrentRun.Cleared then
		runsCleared = runsCleared + 1
	end
	for k, run in pairs( GameState.RunHistory ) do
		if run.Cleared then
			runsCleared = runsCleared + 1
		end
	end

	return runsCleared
end

function HasSeenRoomInRun( run, roomName )
	for j, room in ipairs( run.RoomHistory ) do
		if room.Name == roomName then
			return true
		end
	end
	return false
end

function GetNumMetaUpgrades( upgradeName )

	if GameState.MetaUpgrades[upgradeName] == nil then
		return 0
	end

	return GameState.MetaUpgrades[upgradeName]

end

function GetTotalAccumulatedMetaPoints()
	local total = GameState.MetaPoints
	for k, upgradeName in pairs( MetaUpgradeOrder ) do
		for i = 1, GetNumMetaUpgrades(upgradeName) do
			if GetMetaUpgradePrice(MetaUpgradeData[upgradeName], i - 1) ~= nil then
				total = total + GetMetaUpgradePrice(MetaUpgradeData[upgradeName], i - 1)
			end
		end
	end
	return total
end

function GetEligibleMeleeWeapons()
	local eligibleMeleeWeaponData = {}
	for k, weaponName in ipairs( HeroMeleeWeapons ) do
		local weaponData = WeaponData[weaponName]
		if IsWeaponEligible( CurrentRun, weaponData ) then
			table.insert( eligibleMeleeWeaponData, weaponData )
		end
	end
	return eligibleMeleeWeaponData
end

function IsWeaponEligible( currentRun, weaponData )

	if not weaponData.StartingWeapon then
		return false
	end

	if weaponData.ForceAtCompletedRuns ~= nil and GetCompletedRuns() == weaponData.ForceAtCompletedRuns then
		return true
	end

	if not IsGameStateEligible( currentRun, weaponData ) then
		return false
	end

	return true

end

OnSpawn{
	function( triggerArgs )
		local obstacleData = ObstacleData[triggerArgs.name]
		if obstacleData ~= nil then
			wait(0.01) -- @refactor Order of initialization issue
			local obstacle = DeepCopyTable( obstacleData )
			obstacle.ObjectId = triggerArgs.triggeredById
			SetupObstacle( obstacle, true )
		elseif triggerArgs.NeedsLuaInitialization and EnemyData[triggerArgs.name] ~= nil then
			local enemyData = DeepCopyTable(EnemyData[triggerArgs.name])
			enemyData.ObjectId = triggerArgs.triggeredById
			SetupEnemyObject( enemyData, CurrentRun )
		end
	end
}

function SetupObstacle( obstacle, replaceOnlyNull )
	AttachLua({ Id = obstacle.ObjectId, Table = obstacle, OnlyNullKeys = replaceOnlyNull })
	ActiveObstacles[obstacle.ObjectId] = obstacle

	ExtractValues( CurrentRun.Hero, obstacle, obstacle )

	if obstacle.IsDefaultDoor then
		OfferedExitDoors[obstacle.ObjectId] = obstacle
	end

	if obstacle.BlockExitUntilUsed then
		ActivatedObjects[obstacle.ObjectId] = obstacle
	end

	if obstacle.OverheadText ~= nil then
		CreateTextBox({
			Id = obstacle.ObjectId,
			Text = obstacle.OverheadText,
			Font = obstacle.OverheadTextFont or "FellType",
			FontSize = obstacle.OverheadTextFontSize or 16,
			OffsetY = obstacle.OverheadTextOffset or -65,
			Color = obstacle.OverheadTextColor or Color.White
			})
	end

	if obstacle.AlphaMin ~= nil and obstacle.AlphaMax ~= nil then
		local fraction = RandomFloat( obstacle.AlphaMin, obstacle.AlphaMax )
		SetAlpha({ Id = obstacle.ObjectId, Fraction = fraction })
	end

	if obstacle.SpawnPropertyChanges ~= nil then
		ApplyUnitPropertyChanges( obstacle, obstacle.SpawnPropertyChanges, true )
	end

	if obstacle.InteractDistance ~= nil then
		SetInteractProperty({ DestinationId = obstacle.ObjectId, Property = "Distance", Value = obstacle.InteractDistance })
	end
	if obstacle.InteractOffsetX ~= nil then
		SetInteractProperty({ DestinationId = obstacle.ObjectId, Property = "OffsetX", Value = obstacle.InteractOffsetX })
	end
	if obstacle.InteractOffsetY ~= nil then
		SetInteractProperty({ DestinationId = obstacle.ObjectId, Property = "OffsetY", Value = obstacle.InteractOffsetY })
	end
	if obstacle.AutoActivate ~= nil then
		SetInteractProperty({ DestinationId = obstacle.ObjectId, Property = "AutoActivate", Value = obstacle.AutoActivate })
	end

	if obstacle.AddToGroup ~= nil then
		AddToGroup({ Id = obstacle.ObjectId, Name = obstacle.AddToGroup })
	end

	ProcessTextLines( obstacle.OnUsedTextLineSets )

end

function IsGameStateEligible( currentRun, source, requirements, args )
	if args == nil then
		args = {}
	end
	local roomSkip = args.RoomsSkipped or 0

	if source == nil then
		return false
	end

	if requirements == nil then
		requirements = source
	end

	if IsEmpty( requirements ) then
		return true
	end

	if requirements.Skip then
		return false
	end

	if requirements.Force then
		return true
	end

	local currentRunDepth = currentRun.RunDepthCache  + roomSkip
	if requirements.ForceAtRunDepth ~= nil and currentRunDepth ~= requirements.ForceAtRunDepth then
		return false
	end
	if requirements.ForceAtRunDepthMin ~= nil and currentRunDepth < requirements.ForceAtRunDepthMin then
		return false
	end

	local currentBiomeDepth = currentRun.BiomeDepthCache + roomSkip
	if requirements.ForceAtBiomeDepth ~= nil and currentBiomeDepth ~= requirements.ForceAtBiomeDepth then
		return false
	end
	if requirements.ForceAtBiomeDepthMin ~= nil and currentBiomeDepth < requirements.ForceAtBiomeDepthMin then
		return false
	end

	if requirements.RequiredTextLines ~= nil then
		for k, textLineSet in pairs( requirements.RequiredTextLines ) do
			if TextLinesRecord[textLineSet] == nil then
				return false
			end
		end
	end

	if requirements.RequiredAnyTextLines ~= nil then
		local anyTrue = false
		for k, textLineSet in pairs( requirements.RequiredAnyTextLines ) do
			if TextLinesRecord[textLineSet] then
				anyTrue = true
				break
			end
		end
		if not anyTrue then
			return false
		end
	end

	if requirements.RequiredTextLinesThisRun ~= nil and currentRun.TextLinesRecord ~= nil and not currentRun.TextLinesRecord[requirements.RequiredTextLinesThisRun] then
		return false
	end

	if requirements.RequiredFalseTextLines ~= nil then
		for k, textLineSet in pairs( requirements.RequiredFalseTextLines ) do
			if TextLinesRecord[textLineSet] ~= nil then
				return false
			end
		end
	end

	local prevRun = GameState.RunHistory[#GameState.RunHistory]
	if requirements.RequiredFalseTextLinesLastRun ~= nil and prevRun ~= nil and prevRun.TextLinesRecord ~= nil and prevRun.TextLinesRecord[requirements.RequiredFalseTextLinesLastRun] then
		return false
	end

	if requirements.RequiredCodexEntry ~= nil then
		local requiredEntryName = requirements.RequiredCodexEntry.EntryName
		local requiredEntryIndex = requirements.RequiredCodexEntry.EntryIndex or 1

		local codexEntryFound = false
		for chapterName, chapterData in pairs(Codex) do
			for entryName in pairs(Codex[chapterName].Entries) do
				if entryName == requiredEntryName and ( CodexStatus[chapterName][entryName] == nil or CodexStatus[chapterName][entryName][requiredEntryIndex] == nil or not CodexStatus[chapterName][entryName][requiredEntryIndex].Unlocked ) then
					return false
				else
					codexEntryFound = true
				end
			end
		end
		if not codexEntryFound then
			return false
		end
	end

	if requirements.ChanceToPlay ~= nil and not RandomChance( requirements.ChanceToPlay ) then
		return false
	end

	if requirements.RequiredGodLoot ~= nil and not CurrentRun.LootTypeHistory[ requirements.RequiredGodLoot ] then
		return false
	end

	if requirements.RequiredFalseGodLoot ~= nil and CurrentRun.LootTypeHistory[ requirements.RequiredGodLoot ] then
		return false
	end

	if requirements.RequiredWeapon ~= nil and not CurrentRun.Hero.Weapons[requirements.RequiredWeapon] then
		return false
	end

	if requirements.RequiredFalseWeapon ~= nil and CurrentRun.Hero.Weapons[requirements.RequiredWeapon] then
		return false
	end

	if requirements.ConsecutiveDeathsInRoom ~= nil then
		local consecutiveDeathsInRoom = 0
		if currentRun.Hero.IsDead then
			if currentRun.CurrentRoom.Name == requirements.ConsecutiveDeathsInRoom.Name then
				consecutiveDeathsInRoom = consecutiveDeathsInRoom + 1
			else
				return false
			end
		end

		for i = #GameState.RunHistory, 1 , -1 do
			if GameState.RunHistory[i].RoomHistory[#GameState.RunHistory[i].RoomHistory].Name == requirements.ConsecutiveDeathsInRoom.Name then
				consecutiveDeathsInRoom = consecutiveDeathsInRoom + 1
			else
				break
			end
		end

		DebugPrint({ Text = "consecutiveDeathsInRoom = "..consecutiveDeathsInRoom })
		if consecutiveDeathsInRoom < requirements.ConsecutiveDeathsInRoom.Count then
			return false
		end
	end

	if requirements.ConsecutiveClearsOfRoom ~= nil then
		local consecutiveClearsOfRoom = 0
		local streakBroken = false
		if CurrentRun.Hero.IsDead then
			if HasSeenRoomInRun(CurrentRun, requirements.ConsecutiveClearsOfRoom.Name) and CurrentRun.RoomHistory[#CurrentRun.RoomHistory].Name ~= requirements.ConsecutiveClearsOfRoom.Name then
				consecutiveClearsOfRoom = 1
			else
				return false
			end
		end

		for i = #GameState.RunHistory, 1 , -1 do
			if not streakBroken and HasSeenRoomInRun(GameState.RunHistory[i], requirements.ConsecutiveClearsOfRoom.Name) then
				if GameState.RunHistory[i].RoomHistory[#GameState.RunHistory[i].RoomHistory].Name ~= requirements.ConsecutiveClearsOfRoom.Name then
					consecutiveClearsOfRoom = consecutiveClearsOfRoom + 1
				else
					streakBroken = true
				end
			end
		end
		if consecutiveClearsOfRoom < requirements.ConsecutiveClearsOfRoom.Count then
			return false
		end
	end

	if requirements.RequiredLastKilledByUnits ~= nil and not Contains( requirements.RequiredLastKilledByUnits, LastKilledByUnitName ) then
		return false
	end

	if requirements.RequiredTrait ~= nil and not HeroHasTrait( requirements.RequiredTrait ) then
		return false
	end

	if requirements.RequiredFalseTrait ~= nil and HeroHasTrait( requirements.RequiredFalseTrait ) then
		return false
	end

	if requirements.RequiredTraitCount ~= nil and requirements.RequiredTraitCount > GetTotalTraitCount(CurrentRun.Hero) then
		return false
	end

	if requirements.RequiredRoom ~= nil then
		if currentRun.Hero.IsDead and CurrentDeathAreaRoom ~= nil then
			if CurrentDeathAreaRoom.Name ~= requirements.RequiredRoom then
				return false
			end
		elseif currentRun.CurrentRoom.Name ~= requirements.RequiredRoom then
			return false
		end
	end

	if requirements.RequiredRooms ~= nil then
		if currentRun.Hero.IsDead then
			if not Contains( requirements.RequiredRooms, CurrentDeathAreaRoom.Name ) then
				return false
			end
		elseif currentRun.CurrentRoom == nil or not Contains( requirements.RequiredRooms, currentRun.CurrentRoom.Name ) then
			return false
		end
	end

	if requirements.RequiredDeathRoom ~= nil and currentRun.Hero.IsDead and currentRun.CurrentRoom.Name ~= requirements.RequiredDeathRoom then
		return false
	end

	if requirements.RequiresInRun then
		if currentRun.Hero.IsDead then
			return false
		end
	end
	if requirements.RequiresNotInRun then
		if not currentRun.Hero.IsDead then
			return false
		end
	end

	if requirements.RequiredAnyPrevRoom ~= nil then
		local previousRoom = GetPreviousRoom( currentRun )
		if previousRoom == nil then
			return false
		end
		if not Contains( requirements.RequiredAnyPrevRoom, previousRoom.Name ) then
			return false
		end
	end

	if requirements.RequiredMinExits ~= nil then
		if currentRun.CurrentRoom == nil then
			return false
		end
		DebugAssert({ Condition = currentRun.CurrentRoom.NumExits ~= nil, Text = currentRun.CurrentRoom.Name.." missing NumExits data." })
		if currentRun.CurrentRoom.NumExits < requirements.RequiredMinExits then
			return false
		end
	end

	if requirements.RequiredMinOfferedRewardTypes ~= nil then
		local offeredTypes = {}
		if currentRun.CurrentRoom.OfferedRewards ~= nil then
			for k, rewardType in pairs( currentRun.CurrentRoom.OfferedRewards ) do
				offeredTypes[rewardType] = true
			end
		end
		if TableLength( offeredTypes ) < requirements.RequiredMinOfferedRewardTypes then
			return false
		end
	end

	if requirements.RequiredFalseRooms ~= nil and currentRun.CurrentRoom ~= nil and Contains( requirements.RequiredFalseRooms, currentRun.CurrentRoom.Name ) then
		return false
	end

	if requirements.RequiredFalseRoomSet ~= nil and currentRun.CurrentRoom ~= nil and currentRun.CurrentRoom.RoomSetName == requirements.RequiredFalseRoomSet then
		return false
	end

	if requirements.RequiredEncounters ~= nil and not Contains( requirements.RequiredEncounters, currentRun.CurrentRoom.Encounter.Name ) then
		return false
	end

	if requirements.RequiredFalseEncounters ~= nil and Contains( requirements.RequiredFalseEncounters, currentRun.CurrentRoom.Encounter.Name ) then
		return false
	end

	if requirements.RequiredEncounterActiveEnemyCapMin ~= nil and currentRun.CurrentRoom.Encounter ~= nil then
		if currentRun.CurrentRoom.Encounter.ActiveEnemyCap ~= nil and currentRun.CurrentRoom.Encounter.ActiveEnemyCap < requirements.RequiredEncounterActiveEnemyCapMin then
			return false
		end
	end

	if requirements.RequiredCompletedRuns ~= nil and GetCompletedRuns() ~= requirements.RequiredCompletedRuns then
		return false
	end

	if requirements.RequiredFalseCompletedRuns ~= nil and GetCompletedRuns() == requirements.RequiredFalseCompletedRuns then
		return false
	end

	if requirements.RequiredMinCompletedRuns ~= nil and GetCompletedRuns() < requirements.RequiredMinCompletedRuns then
		return false
	end

	if requirements.RequiredMaxCompletedRuns ~= nil and GetCompletedRuns() > requirements.RequiredMaxCompletedRuns then
		return false
	end

	if requirements.RequiredCompletedRunsModulo ~= nil then
		local remainder = GetCompletedRuns() % requirements.RequiredCompletedRunsModulo
		if remainder ~= requirements.RequiredCompletedRunsModuloRemainder then
			return false
		end
	end

	if requirements.RequiredCompletedRunSets ~= nil and not Contains( requirements.RequiredCompletedRunSets, GetCompletedRuns() ) then
		return false
	end

	if requirements.RequiresRunCleared ~= nil and not currentRun.Cleared then
		return false
	end

	if requirements.RequiredRunDepth ~= nil and currentRunDepth ~= requirements.RequiredRunDepth then
		return false
	end

	if requirements.RequiredMinDepth ~= nil and currentRunDepth < requirements.RequiredMinDepth then
		return false
	end

	if requirements.RequiredMaxDepth ~= nil and currentRunDepth >= requirements.RequiredMaxDepth then
		return false
	end

	if requirements.RequiredBiomeDepth ~= nil and currentBiomeDepth ~= requirements.RequiredBiomeDepth then
		return false
	end

	if requirements.RequiredMinBiomeDepth ~= nil and currentBiomeDepth < requirements.RequiredMinBiomeDepth then
		return false
	end

	if requirements.RequiredMaxBiomeDepth ~= nil and currentBiomeDepth > requirements.RequiredMaxBiomeDepth then
		return false
	end

	if requirements.RequiredLastLinePlayed ~= nil and not Contains( requirements.RequiredLastLinePlayed, LastLinePlayed ) then
		return false
	end

	if requirements.RequiredPlayed ~= nil then
		if type(requirements.RequiredPlayed) ~= "table" then
			if SpeechRecord[requirements.RequiredPlayed] == nil then
				return false
			end
		else
			for k, voiceLine in pairs( requirements.RequiredPlayed ) do
				if SpeechRecord[voiceLine] == nil then
					return false
				end
			end
		end
	end

	if requirements.RequiredPlayedThisRoom ~= nil and not ContainsAny( requirements.RequiredPlayedThisRoom, currentRun.CurrentRoom.VoiceLinesPlayed ) then
		return false
	end

	if requirements.RequiredNotPlayedThisRoom ~= nil and ContainsAny( requirements.RequiredNotPlayedThisRoom, currentRun.CurrentRoom.VoiceLinesPlayed ) then
		return false
	end

	if requirements.RequiredRoomThisRun ~= nil then
		local roomData = RoomData[requirements.RequiredRoomThisRun]
		if roomData == nil or currentRun.RoomCountCache[roomData.Name] == nil or currentRun.RoomCountCache[roomData.Name] < 1 then
			return false
		end
	end

	if requirements.RequiredRoomLastRun ~= nil then
		local roomData = RoomData[requirements.RequiredRoomLastRun]
		if roomData == nil or prevRun == nil or prevRun.RoomCountCache[roomData.Name] == nil or prevRun.RoomCountCache[roomData.Name] < 1  then
			return false
		end
	end

	if requirements.RequiredKillEnemiesFound and IsEmpty( RequiredKillEnemies ) then
		return false
	end

	if requirements.RequiredKillEnemiesNotFound ~= nil and not IsEmpty( RequiredKillEnemies ) then
		return false
	end

	if requirements.RequiredUnitAlive ~= nil then
		local unitId = GetClosestUnitOfType({ Id = CurrentRun.Hero.ObjectId, DestinationName = requirements.RequiredUnitAlive, Distance = 1200 })
		if not IsAlive({ Id = unitId }) then
			return false
		end
	end


	if requirements.RequiredMainWeapon ~= nil and not currentRun.Hero.Weapons[requirements.RequiredMainWeapon] then
		return false
	end

	if requirements.RequiredMetaUpgradeUnlocked ~= nil and not GameState.MetaUpgradesUnlocked[requirements.RequiredMetaUpgradeUnlocked] then
		return false
	end

	if requirements.RequiredMinAwardTraits ~= nil and UIData.AwardMenu.AvailableTraits ~= nil then
		local numAwardTraits = 0
		for itemIndex, upgradeData in ipairs(UIData.AwardMenu.AvailableTraits) do
			if upgradeData.Unlocked then
				numAwardTraits = numAwardTraits + 1
			end
		end
		if requirements.RequiredMinAwardTraits > numAwardTraits then
			return false
		end
	end

	if requirements.RequiredFalseLootPickup ~= nil and GameState.LootPickups[requirements.RequiredFalseLootPickup] ~= nil then
		return false
	end

	if requirements.RequiredMinNumLockedWeapons ~= nil and GetNumLockedWeapons() < requirements.RequiredMinNumLockedWeapons then
		return false
	end

	if requirements.RequiredMinTotalKills ~= nil and ( GameState.TotalRequiredEnemyKills == nil or GameState.TotalRequiredEnemyKills > requirements.RequiredMinTotalKills ) then
		return false
	end

	if requirements.RequiredKills ~= nil then
		for k, requiredKill in pairs(requirements.RequiredKills) do
			if GameState.EnemyKills[requiredKill] == nil or GameState.EnemyKills[requiredKill] <= 0 then
				return false
			end
		end
	end

	if requirements.RequiredFalseKills ~= nil then
		for k, requiredKill in pairs(requirements.RequiredFalseKills ) do
			if GameState.EnemyKills[requiredKill] ~= nil and GameState.EnemyKills[requiredKill] > 0 then
				return false
			end
		end
	end

	if requirements.RequiredKillsThisRun ~= nil then
		local numKillsThisRun = 0
		for k, requiredKill in pairs( requirements.RequiredKillsThisRun ) do
			for roomOrder, room in pairs( currentRun.RoomHistory ) do
				if room.Kills ~= nil and room.Kills[requiredKill] ~= nil then
					numKillsThisRun = numKillsThisRun + room.Kills[requiredKill]
				end
			end
		end
		if numKillsThisRun <= 0 then
			return false
		end
	end

	if requirements.RequiredMaxHealthFraction ~= nil then
		local currentHealthFraction = GetHealthFraction({ Id = currentRun.Hero.ObjectId })
		if currentHealthFraction > requirements.RequiredMaxHealthFraction then
			return false
		end
	end

	if requirements.RequiredObjectId ~= nil and requirements.ObjectId ~= requirements.RequiredObjectId then
		return false
	end

	if requirements.RequiredLastGodLoot ~= nil and CurrentLootData ~= nil and CurrentLootData.Name ~= requirements.RequiredLastGodLoot then
		return false
	end

	if requirements.RequiredLastGodGender ~= nil and CurrentLootData ~= nil and CurrentLootData.Gender ~= requirements.RequiredLastGodGender then
		return false
	end

	if requirements.ValuableUpgradeInRoom ~= nil and CurrentLootData ~= nil then
		local meetsMinRarityRequirement = false
		local meetsHighestRarityRequirement = false

		if requirements.ValuableUpgradeInRoom.AllAtLeastRarity ~= nil and AllAtLeastRarity( CurrentLootData, requirements.ValuableUpgradeInRoom.AllAtLeastRarity) then
			meetsMinRarityRequirement = true
		end

		if requirements.ValuableUpgradeInRoom.HasAtLeastRarity ~= nil and HasAtLeastRarity( CurrentLootData, requirements.ValuableUpgradeInRoom.HasAtLeastRarity) then
			meetsHighestRarityRequirement = true
		end
		if not meetsMinRarityRequirement and not meetsHighestRarityRequirement then
			return false
		end
	end

	if requirements.RequiredRewardInRoom ~= nil then
		local hasReward = false
		for i, value in pairs( ActivatedObjects ) do
			if value.Name == requirements.RequiredRewardInRoom then
				hasReward = true
				break
			end
		end
		if not hasReward then
			return false
		end
	end

	if requirements.RequiredFalseRewardTypesInRoom ~= nil then
		for i, value in pairs( ActivatedObjects ) do
			if Contains( requirements.RequiredRewardInRoom, value.Name ) then
				return false
			end
		end
	end

	if requirements.RequiredRejectedGodGender ~= nil and CurrentRun.RejectedLootData ~= nil and CurrentRun.RejectedLootData.Gender ~= requirements.RequiredRejectedGodGender then
		return false
	end

	if requirements.RequiredMinRunsCleared ~= nil and GetNumRunsCleared() < requirements.RequiredMinRunsCleared then
		return false
	end

	if requirements.RequiredRunsCleared ~= nil and GetNumRunsCleared() ~= requirements.RequiredRunsCleared then
		return false
	end

	if requirements.PlayerMaxHealthFraction ~= nil and GetHealthFraction({ Id = currentRun.Hero.ObjectId }) >= requirements.PlayerMaxHealthFraction then
		return false
	end

	if requirements.IsIdAlive ~= nil and not IsAlive({ Id = requirements.IsIdAlive }) then
		return false
	end

	if requirements.MaxThanatosSpawnsThisRun ~= nil and currentRun.ThanatosSpawns ~= nil and currentRun.ThanatosSpawns >= requirements.MaxThanatosSpawnsThisRun then
		return false
	end

	if requirements.RequiredTrueConfigOptions ~= nil then
		for k, configOption in pairs( requirements.RequiredTrueConfigOptions ) do
			if not GetConfigOptionValue({ Name = configOption }) then
				return false
			end
		end
	end
	if requirements.RequiredFalseConfigOptions ~= nil then
		for k, configOption in pairs( requirements.RequiredFalseConfigOptions ) do
			if GetConfigOptionValue({ Name = configOption }) then
				return false
			end
		end
	end

	if requirements.RequiredHasPendingCosmeticItems ~= nil then
		local hasPending = false
		local ids = GetIds({ Names = { "Conditional" }})
		for k, id in pairs (ids) do
			local name = GetName({ Id = id })
			if GameState.Cosmetics[name] == UIData.Constants.PENDING_REVEAL then
				hasPending = true
			end
		end

		if not hasPending then
			return false
		end
	end

	if requirements.RequiredCosmeticItemVisible and GameState.Cosmetics[requirements.RequiredCosmeticItemVisible] ~= UIData.Constants.VISIBLE then
		return false
	end

	if requirements.RequiredTrueFlags ~= nil then
		for k, flag in pairs( requirements.RequiredTrueFlags ) do
			if not GameState.Flags[flag] then
				return false
			end
		end
	end
	if requirements.RequiredFalseFlags ~= nil then
		for k, flag in pairs( requirements.RequiredFalseFlags ) do
			if GameState.Flags[flag] then
				return false
			end
		end
	end
	if requirements.RequiredAnyTrueFlags ~= nil then
		local anyTrue = false
		for k, flag in pairs( requirements.RequiredAnyTrueFlags ) do
			if GameState.Flags[flag] then
				anyTrue = true
				break
			end
		end
		if not anyTrue then
			return false
		end
	end

	if requirements.RequiredAccumulatedMetaPoints ~= nil then
		if GetTotalAccumulatedMetaPoints() < requirements.RequiredAccumulatedMetaPoints then
			return false
		end
	end

	if requirements.RequiredGiftPointsMin ~= nil then
		if GameState.GiftPoints < requirements.RequiredGiftPointsMin then
			return false
		end
	end

	if requirements.RequiredLockKeysMax ~= nil then
		if GameState.LockKeys > requirements.RequiredLockKeysMax then
			return false
		end
	end

	if requirements.RequiredLockKeysMin ~= nil then
		if GameState.LockKeys < requirements.RequiredLockKeysMin then
			return false
		end
	end

	if requirements.RequiredLockKeysGainedMin ~= nil then
		if GameState.LockKeysGained < requirements.RequiredLockKeysGainedMin then
			return false
		end
	end

	if requirements.RequiredLockKeysGainedMax ~= nil then
		if GameState.LockKeysGained > requirements.RequiredLockKeysGainedMax then
			return false
		end
	end

	if requirements.RequireNewTraits ~= nil then
		if not HasNewTraits() then
			return false
		end
	end

	if requirements.RequiredNoEquipedAwardTrait ~= nil then
		if GameState.LastAwardTrait ~= nil then
			return false
		end
	end

	if requirements.RequiredNoWeaponUpgrade ~= nil then
		if currentRun.LootTypeHistory and currentRun.LootTypeHistory.WeaponUpgrade and currentRun.LootTypeHistory.WeaponUpgrade >= 0 then
			return false
		end
		if currentRun.CurrentRoom ~= nil and currentRun.CurrentRoom.ChosenRewardType == "WeaponUpgrade" then
			return false
		end
	end

	if requirements.RequiredNotInStore ~= nil then
		if currentRun.CurrentRoom ~= nil and currentRun.CurrentRoom.Store ~= nil and currentRun.CurrentRoom.Store.StoreOptions ~=nil then
			for i, value in pairs(currentRun.CurrentRoom.Store.StoreOptions) do
				if value.Name == requirements.RequiredNotInStore then
					return false
				end
			end
		end
	end

	if requirements.RequiredPurchasedWorldItemCountMin ~= nil or requirements.RequiredPurchasedWorldItemCountMax ~= nil then
		local num = 0
		if CurrentRun.CurrentRoom.Store ~= nil and CurrentRun.CurrentRoom.Store.SpawnedStoreItems ~= nil then
			for i, item in pairs(CurrentRun.CurrentRoom.Store.SpawnedStoreItems) do
				if not IsAlive({Id = item.ObjectId}) then
					num = num + 1
				end
			end
		end
		if requirements.RequiredPurchasedWorldItemCountMin and num < requirements.RequiredPurchasedWorldItemCountMin then
			return false
		end
		if requirements.RequiredPurchasedWorldItemCountMax and num > requirements.RequiredPurchasedWorldItemCountMax then
			return false
		end
	end

	if requirements.RequiredMusicName ~= nil then
		if requirements.RequiredMusicName ~= MusicName then
			return false
		end
	end

	if requirements.RequiredMusicSection ~= nil then
		if requirements.RequiredMusicSection ~= MusicSection then
			return false
		end
	end

	if requirements.RequiredMusicSectionRoomDuration ~= nil and MusicSectionStartDepth ~= nil then
		local duration = GetRunDepth( currentRun ) - MusicSectionStartDepth
		if duration < requirements.RequiredMusicSectionRoomDuration then
			return false
		end
	end

	-- for Orpheus music state and serving appropriate events
	if requirements.RequiresAmbientMusicId ~= nil and AmbientMusicId == nil then
		return false
	end
	if requirements.RequiresNullAmbientMusicId ~= nil and AmbientMusicId ~= nil then
		return false
	end

	if requirements.RequiredInteractionThisRun ~= nil then
		if not CurrentRun.NPCInteractions[requirements.RequiredInteractionThisRun] then
			return false
		end
	end

	if requirements.RequiredUpgradeableGodTraits ~= nil then
		if not UpgradableGodTraitCountAtLeast( requirements.RequiredUpgradeableGodTraits ) then
			return false
		end
	end

	if requirements.RequiredInteractedGods ~= nil then
		if TableLength( GetEligibleInteractedGods() ) < requirements.RequiredInteractedGods then
			return false
		end
	end

	if requirements.RequiredInteractedGodsThisRun ~= nil then
		if TableLength( GetInteractedGodsThisRun() ) < requirements.RequiredInteractedGodsThisRun then
			return false
		end
	end

	if requirements.RequiredMinRoomsSinceWellShop ~= nil then
		if currentRun.LastWellShopDepth ~= nil and currentRun.LastWellShopDepth ~= currentRun.RunDepthCache and currentRun.RunDepthCache - requirements.RequiredMinRoomsSinceWellShop < currentRun.LastWellShopDepth then
			return false
		end
	end

	return true

end

function GetRandomEligibleGameState( currentRun, sources )

	local eligibleSources = {}
	for k, source in pairs( sources ) do
		if IsGameStateEligible( currentRun, source ) then
			table.insert( eligibleSources, source )
		end
	end
	return GetRandomValue( eligibleSources )

end

function GetRandomRemainingEligibleGameState( currentRun, sources )

	if sources == nil then
		return nil
	end

	local availableEligibleSources = {}
	local allEligibleSources = {}
	for k, source in pairs( sources ) do
		if IsGameStateEligible( currentRun, source ) then
			table.insert( allEligibleSources, source )
			if not GameState.ReturnedRandomEligibleSourceNames[source.Name] then
				table.insert( availableEligibleSources, source )
			end
		end
	end

	if IsEmpty( allEligibleSources ) then
		return nil
	end

	local randomSource = nil
	if IsEmpty( availableEligibleSources ) then
		-- All sources returned, start the record over
		for k, source in pairs( sources ) do
			GameState.ReturnedRandomEligibleSourceNames[source.Name] = nil
		end
		randomSource = GetRandomValue( allEligibleSources )
	else
		randomSource = GetRandomValue( availableEligibleSources )
	end
	GameState.ReturnedRandomEligibleSourceNames[randomSource.Name] = true
	return randomSource

end

function UpdateConfigOptionCache()
	ConfigOptionCache = ConfigOptionCache or {}
	ConfigOptionCache.ShowDamageNumbers = GetConfigOptionValue({ Name = "ShowDamageNumbers" })
end