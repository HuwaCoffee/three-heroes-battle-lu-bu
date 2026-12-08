function ActivateRandomGroups( eventSource, args )

	if args.Groups == nil then
		return
	end
	local groups = ShallowCopyTable( args.Groups )

	local count = args.Count or 1
	for i = 1, count do
		local groupToActivate = RemoveRandomValue( groups )
		Activate({ Name = groupToActivate })
		local ids = GetIds({ Name = groupToActivate })
		SetupEnemyObjects( ids )
	end
end

function ActivatePrePlaced( eventSource, args )

	local doPresentation = true
	if args.SkipPresentation then
		doPresentation = false
	end
	if args.Types ~= nil then
		for k, type in pairs( args.Types ) do
			local typeIds = GetInactiveIdsByType({ Name = type })
			Activate({ Ids = typeIds, DoPresentation = doPresentation })
			SetupEnemyObjects( typeIds, args )
		end
		return
	end

	if args.FractionMin == nil then
		args.FractionMin = 1.0
	end
	if args.FractionMax == nil then
		args.FractionMax = 1.0
	end

	local currentRun = CurrentRun

	local toActivate = {}
	if args.Groups ~= nil then
		for k, groupName in pairs( args.Groups ) do
			local ids = GetInactiveIds({ Name = groupName })
			for j, id in pairs( ids ) do
				local name = GetName({ Id = id, CheckInactive = true })
				local enemyData = EnemyData[name]
				if IsActivationEligible( id, enemyData ) then
					toActivate[id] = enemyData
				end
			end
		end
	else
		for enemyName, enemyData in pairs( EnemyData ) do
			local enemyTypeIds = GetInactiveIdsByType({ Name = enemyName })
			if args.LegalTypes == nil or Contains( args.LegalTypes, enemyName ) then
				for k, id in pairs( enemyTypeIds ) do
					if IsActivationEligible( id, enemyData ) then
						toActivate[id] = enemyData
					end
				end
			end
		end
	end

	local prePlacedFraction = RandomFloat( args.FractionMin, args.FractionMax )
	local prePlacedCount = TableLength( toActivate )
	local activateCount = round( prePlacedCount * prePlacedFraction )

	for i = 1, activateCount, 1 do
		local enemyId = GetRandomKey( toActivate )
		local enemyData = toActivate[enemyId]
		local newEnemy = DeepCopyTable( enemyData )
		newEnemy.ObjectId = enemyId
		Activate({ Id = newEnemy.ObjectId, DoPresentation = doPresentation })
		SetupEnemyObject( newEnemy, currentRun, args )
		toActivate[enemyId] = nil
	end

end

function ActivatePrePlacedObstacles( eventSource, args )
	Activate({ Ids = args.Ids, Names = args.Groups })
end

function ActivateOneOfAPrePlacedGroupSet( eventSource, args )
	if args.ActivationChance then
		if not RandomChance( args.ActivationChance ) then
			return
		end
	end
	local randomGroup = RemoveRandomValue( args.Groups )
	Activate({ Name = randomGroup })
	local ids = GetIds({ Name = randomGroup })
	for k, id in pairs( ids ) do
		local unitName = GetName({ Id = id })
		local unitData = EnemyData[unitName]
		if unitData ~= nil then
			local newUnit = DeepCopyTable( unitData )
			newUnit.ObjectId = id
			SetupEnemyObject( newUnit, CurrentRun, args )
		end
	end
end

function ActivateRotatingNPCs( eventSource, args )

	local doPresentation = true
	if args.SkipPresentation then
		doPresentation = false
	end
	local numActivations = 0
	local activationCap = nil
	if args.ActivationCapMin ~= nil and args.ActivationCapMax ~= nil then
		activationCap = RandomInt( args.ActivationCapMin, args.ActivationCapMax )
	end

	local ids = {}
	ConcatTableValues( ids, args.Ids )
	if args.Types ~= nil then
		for k, type in ipairs( args.Types ) do
			local typeIds = GetInactiveIdsByType({ Name = type })
			ConcatTableValues( ids, typeIds )
		end
	end

	while not IsEmpty( ids ) do
		local id = RemoveRandomValue( ids )
		local name = GetName({ Id = id, CheckInactive = true })
		local unitData = EnemyData[name]
		if IsActivationEligible( id, unitData ) then
			if ShouldRotatorActivate( id, unitData, numActivations, activationCap ) then
				Activate({ Ids = id, DoPresentation = doPresentation })

				local newUnit = DeepCopyTable( unitData )
				newUnit.ObjectId = id
				SetupEnemyObject( newUnit, CurrentRun )
				if CurrentRun.AnimationState[newUnit.ObjectId] ~= nil then
					SetAnimation({ DestinationId = newUnit.ObjectId, Name = CurrentRun.AnimationState[newUnit.ObjectId] })
				end

				CurrentRun.ActivationRecord[id] = true
				numActivations = numActivations + 1
			else
				if unitData.MissingDistanceTrigger ~= nil then
					local missingUnit = {}
					missingUnit.Name = name
					missingUnit.ObjectId = SpawnObstacle({ Name = "BlankObstacle", TriggerOnSpawn = false })
					local location = GetLocation({ Id = id, CheckInactive = true })
					DebugPrint({ Text = "location = "..tostring(location) })
					Teleport({ Id = missingUnit.ObjectId, OffsetX = location.X, OffsetY = location.Y })
					thread( CheckDistanceTrigger, unitData.MissingDistanceTrigger, missingUnit )
				end
			end
		end
	end

end

function ShouldRotatorActivate( id, unitData, numActivations, activationCap )

	if activationCap == nil then
		return true
	end

	if numActivations < activationCap then
		return true
	end

	if not GameState.NPCInteractions[unitData.Name] then
		return true
	end

	if not IsEmpty( GameState.RunHistory ) then
		local prevRun = GameState.RunHistory[#GameState.RunHistory]
		if prevRun ~= nil and not prevRun.ActivationRecord[id] then
			return true
		end
	end

	return false

end

function RandomizeTrapTypes( eventSource, args )
	local room = eventSource
	local trapOptions = args.TrapOptions or room.TrapOptions
	local trapType = GetRandomValue(trapOptions)
	if room ~= nil then
		room.TrapType = trapType
	end

	if args.FractionMin == nil then
		args.FractionMin = 1.0
	end
	if args.FractionMax == nil then
		args.FractionMax = 1.0
	end
	local activateFraction = RandomFloat(args.FractionMin, args.FractionMax)

	local deactivatedTraps = GetMapThingsByType({ Names = {"TrapPadDisabled", "TrapFissureDisabled"} })
	local deactivatedCount = TableLength( deactivatedTraps )
	local activateCount = round( deactivatedCount * activateFraction )

	for i = 0, activateCount, 1 do
		local disabledId = RemoveRandomKey( deactivatedTraps )
		if disabledId ~= nil then
			ActivateTrap( disabledId, trapType )
		end
	end
end

function ActivateTrap( disabledId, trapType )
	SwapName({ DestinationId = disabledId, Name = trapType })
end

function IsActivationEligible( id, sourceData )

	if sourceData == nil then
		return false
	end

	if sourceData.ActivateRequirements ~= nil and not IsGameStateEligible( CurrentRun, sourceData.ActivateRequirements ) then
		return false
	end

	if sourceData.IdActivateRequirements ~= nil and sourceData.IdActivateRequirements[id] ~= nil and not IsGameStateEligible( CurrentRun, sourceData.IdActivateRequirements[id] ) then
		return false
	end

	return true

end

function SetupEnemyObjects( ids, args )

	for k, id in pairs( ids ) do
		local name = GetName({ Id = id })
		local enemyData = EnemyData[name]
		if enemyData ~= nil then
			local newEnemy = DeepCopyTable( enemyData )
			newEnemy.ObjectId = id
			SetupEnemyObject( newEnemy, CurrentRun )
			if args.CheckConversations then
				CheckConversations( newEnemy )
			end
		end
	end

end

function DisableObjects( eventSource, args )

	local thingIds = GetIdsByType({ Name = args.Type })
	UseableOff({ Ids = thingIds })
	for k, thingId in pairs( thingIds ) do
		ActivatedObjects[thingId] = nil
	end

end

function HandleDiscoverySpawns( )
	local discoveryUnits = CurrentRun.CurrentRoom.DiscoveryUnits
	if discoveryUnits == nil then
		return
	end

	local unitData = EnemyData[discoveryUnits]
	if RandomChance( unitData.SpawnChance ) then

		local spawnPointIds = GetIdsByType({ Name = "DiscoveryPoint" })
		local spawnPointId = GetRandomValue( spawnPointIds )

		if spawnPointId == nil then
			return

		end

		local newUnit = DeepCopyTable( unitData )
		newUnit.ObjectId = SpawnUnit({ Name = discoveryUnits, Group = "Standing", DestinationId = spawnPointId })
		SetupEnemyObject( newUnit, CurrentRun)
	end
end

-- Thanatos isn't ready to make an entrance... yet.
function HandleThanatosSpawn( eventSource )
	if IsEmpty( RequiredKillEnemies ) then
		return
	end
	local currentRun = CurrentRun
	local currentRoom = CurrentRun.CurrentRoom
	local currentEncounter = CurrentRun.CurrentRoom.Encounter

	if not IsGameStateEligible( currentRun, ThanatosSpawnRequirements ) then
		return
	end

	local baseThanatosSpawnChance = 0.05
	if RandomChance( currentRoom.ThanatosSpawnChance or currentEncounter.ThanatosSpawnChance or baseThanatosSpawnChance ) then
		DebugPrint({ Text = "Thanatos eligible and incoming." })
		local waitTime = RandomFloat( 1.0, 1.0 )
		wait( waitTime )
		if IsEmpty( RequiredKillEnemies ) then
			DebugPrint({ Text = "Thanatos did not spawn; no enemies remaining." })
			return
		end
		local spawnPointId = SelectRoomRewardSpawnPoint( CurrentRun.CurrentRoom)
		if spawnPointId == nil then
			DebugPrint({ Text = "Thanatos could not spawn; no valid loot points." })
			return
		end

		if currentRun.ThanatosSpawns == nil then
			currentRun.ThanatosSpawns = 0
		end
		currentRun.ThanatosSpawns = currentRun.ThanatosSpawns + 1

		ThanatosDestroyAllEnemies()

		local unitData = EnemyData.NPC_Thanatos_Field_01
		local newUnit = DeepCopyTable( unitData )
		newUnit.ObjectId = SpawnUnit({ Name = "NPC_Thanatos_Field_01", Group = "Standing", DestinationId = spawnPointId, OffsetX = 255 })
		currentEncounter.ThanatosId = newUnit.ObjectId
		SetupEnemyObject( newUnit, CurrentRun )

		thread( ThanatosSpawnPresentation, newUnit.ObjectId )
	end
end

OnKeyPressed{ "Shift G", Name = "HandleThanatosSpawn",
	function( triggerArgs )
		HandleThanatosSpawn()
	end
}

function ThanatosDestroyAllEnemies()

	local currentEncounter = CurrentRun.CurrentRoom.Encounter
	currentEncounter.SkipLastKillPresentation = true

	AdjustColorGrading({ Name = "Team05", Duration = 0.5 })
	AdjustFullscreenBloom({ Name = "Subtle", Duration = 0.5 })
	ShakeScreen({ Distance = 7, Speed = 400, FalloffSpeed = 2000, Duration = 0.5 })
	PlaySound({ Name = "/Leftovers/World Sounds/ThunderHuge" })

	EquipWeapon({ Name = "MagicShieldThanatos", DestinationId = CurrentRun.Hero.ObjectId })
	FireWeaponFromUnit({ Weapon = "MagicShieldThanatos", Id = CurrentRun.Hero.ObjectId })
	thread( PlayVoiceLines, HeroVoiceLines.ThanatosSpawningVoiceLines, true )

	wait(1.0)
	thread( DisplayLocationText, nil, { Text = "ThanatosMessage", Delay = 0.95 } )
	thread( PlayVoiceLines, GlobalVoiceLines.ThanatosSpawnVoiceLines )
	PlaySound({ Name = "/Leftovers/Menu Sounds/EmoteAnger" })

	wait(0.5)

	for enemyId, enemy in pairs( RequiredKillEnemies ) do
		FireWeaponFromUnit({ Weapon = "ThanatosWeapon2", Id = CurrentRun.Hero.ObjectId, DestinationId = enemyId, AutoEquip = true })
		wait(0.5)
	end
	wait(1.0)
	PlaySound({ Name = "/Leftovers/Menu Sounds/EmoteAscended" })

	Destroy({ Name = "EnemyTeam" })
	wait(0.2)

	AdjustFullscreenBloom({ Name = "Off", Duration = 0.5 })
	currentEncounter.SkipLastKillPresentation = false
	wait(0.5)

end

function HandleEnemySpawns( eventSource )

	if GetConfigOptionValue({ Name = "EditingMode" }) then
		waitUntil( "EditingModeOff" )
	end

	local currentRun = CurrentRun
	local currentRoom = CurrentRun.CurrentRoom
	local currentEncounter = eventSource

	if currentEncounter.SpawnWaves == nil then
		if currentEncounter.Spawns ~= nil then
			currentEncounter.SpawnWaves = { {Spawns = currentEncounter.Spawns} }
		else
			DebugPrint({ Text = "Encounter has no spawns!" })
			return
		end
	end

	if currentEncounter.SpawnHazards then
		thread(HandleHazardSpawns, currentRoom)
	end

	CheckObjectiveSet( currentEncounter.EncounterType )

	currentEncounter.ActiveEnemyCap = currentEncounter.ActiveEnemyCap or CalculateActiveEnemyCap( currentRun, currentRoom, currentEncounter )

	local waves = currentEncounter.SpawnWaves
	local waveCount = TableLength( waves )

	for waveNum, wave in ipairs( waves ) do
		DebugPrint({ Text = "Starting Wave "..waveNum })
		currentEncounter.CurrentWaveNum = waveNum

		-- Start a new wave
		if currentEncounter.WaveStartPresentationFunction ~= nil then
			local waveStartFunction = _G[currentEncounter.WaveStartPresentationFunction]
			waveStartFunction(currentEncounter)
		end

		waitGameplayTime( wave.StartDelay, RoomThreadName )

		if wave.OverrideValues ~= nil then
			OverwriteTableKeys(currentEncounter, wave.OverrideValues)
			currentEncounter.ActiveEnemyCap = CalculateActiveEnemyCap( currentRun, currentRoom, currentEncounter )
		end

		WaveStartChanges(wave, currentEncounter)

		currentEncounter.Spawns = {}
		AddEncounterLayer( currentRun, currentRoom, currentEncounter, wave )

		local ignoreSpawnPreferences = currentEncounter.IgnoreSpawnPreferences or false
		if currentEncounter.PreSpawnEnemies and waveNum == 1 then
			currentEncounter.PreSpawning = true
			currentEncounter.RequireMinPlayerDistance = currentEncounter.PreSpawnMinPlayerDistance
		end
		while GetRemainingSpawns( currentRun, currentRoom, currentEncounter ) > 0 and currentEncounter.InProgress do

			if currentEncounter.GroupReinforcements and currentEncounter.WaitingForAllDead then
				if GetActiveEnemyCount() == 0 then
					currentEncounter.WaitingForAllDead = false
					ignoreSpawnPreferences = true
				end
			end

			local nextSpawnInterval = RandomFloat( currentEncounter.SpawnIntervalMin, currentEncounter.SpawnIntervalMax )
			if currentEncounter.PreSpawnEnemies and currentEncounter.PreSpawning and waveNum == 1 then
				nextSpawnInterval = 0
			end

			if GetActiveEnemyCount() < currentEncounter.ActiveEnemyCap and not currentEncounter.WaitingForAllDead then
				HandleNextSpawn( currentEncounter, ignoreSpawnPreferences )
			else
				-- Hit cap
				nextSpawnInterval = 0.2 -- @refactor callback for enemy killed instead of spinning
				currentEncounter.RequireMinPlayerDistance = 0
				currentEncounter.PreSpawning = false

				if currentEncounter.ReinforcementsDataOverride ~= nil then
					OverwriteTableKeys(currentEncounter, currentEncounter.ReinforcementsDataOverride)
				end

				local minEnemiesLeft = 5
				if currentEncounter.GroupReinforcements and GetRemainingSpawns( currentRun, currentRoom, currentEncounter ) > minEnemiesLeft then
					currentEncounter.WaitingForAllDead = true
				end

				if currentEncounter.GroupReinforcements and currentEncounter.RequireNearPlayerDistance ~= nil then
					currentRoom.SpawnPointsUsed = {}
				end
			end

			--DebugAssert({ Condition = nextSpawnInterval > 0, Text = "0 spawn interval may cause freeze." })
			waitGameplayTime( nextSpawnInterval, RoomThreadName )

		end
		if waveNum < waveCount then
			CheckForEncounterEnemiesDead(eventSource)
		end
	end
end

function WaveStartChanges(wave, encounter)
	if wave.EnableRoomTraps then
		EnableRoomTraps( )
	end

	if wave.DisableRoomTraps then
		DisableRoomTraps( )
	end

	if wave.PauseHazards then
		encounter.PauseHazards = true
	end

	if wave.UnpauseHazards then
		encounter.PauseHazards = false
	end
end

function HandleNextSpawn( encounter, ignoreSpawnPreferences )
	local spawnInfo = GetNextSpawn( encounter )

	if spawnInfo == nil then
		DebugPrint({ Text = "Nothing spawned!" })
		return nil
	end

	if EnemyData[spawnInfo.Name] == nil then
		DebugPrint({ Text = "Invalid name: "..spawnInfo.Name })

		-- Back Compat: If the enemy we're trying to spawn is invalid, attempt
		-- to choose another one from the encounter's EnemySet
		local validEnemyName = spawnInfo.Name
		local tries = 0
		local maxTries = TableLength( encounter.EnemySet )
		while EnemyData[validEnemyName] == nil and tries < maxTries do
			validEnemyName = GetRandomValue(encounter.EnemySet)
			tries = tries + 1
		end

		DebugAssert({ Condition = tries < maxTries, Text = "Failed to find another enemy to spawn. The game may hang because there is nothing to spawn." })
		if tries >= maxTries then
			return
		end

		spawnInfo.Name = validEnemyName
	end

	local newEnemy = DeepCopyTable( EnemyData[spawnInfo.Name] )
	if encounter.SpawnAggroed then
		newEnemy.StartAggroed = true
	end

	if ignoreSpawnPreferences then
		newEnemy.PreferredSpawnPoint = nil
	end

	local spawnPointId = spawnInfo.SpawnOnId or RemoveRandomValue(spawnInfo.SpawnOnIds) or SelectSpawnPoint(CurrentRun.CurrentRoom, newEnemy.PreferredSpawnPoint, encounter)

	if spawnPointId == nil then
		return nil
	end

	local spawnPointOffset = { X = RandomInt( -5, 5 ), Y = RandomInt( -5, 5 ) }

	local doActivatePresentation = true
	if encounter.PreSpawnEnemies and encounter.PreSpawning and encounter.CurrentWaveNum == 1 then
		doActivatePresentation = false

		newEnemy.AggroReactionTimeMin = newEnemy.PreSpawnAggroReactionTimeMin
		newEnemy.AggroReactionTimeMax = newEnemy.PreSpawnAggroReactionTimeMax
	end

	newEnemy.ObjectId = SpawnUnit({ Name = newEnemy.Name, Group = "Standing", DestinationId = spawnPointId, OffsetX = spawnPointOffset.X, OffsetY = spawnPointOffset.Y, ForceToValidLocation = true, DoActivatePresentation = doActivatePresentation })
	SetupEnemyObject( newEnemy, CurrentRun )
	AddToGroup({ Id = newEnemy.ObjectId, Name = encounter.Name.."Spawns" })

	if encounter.SpawnedUnitAnimation ~= nil then
		CreateAnimation({ Name = encounter.SpawnedUnitAnimation, DestinationId = newEnemy.ObjectId, Scale = 0.15 })
		newEnemy.SpawnedUnitAnimation = encounter.SpawnedUnitAnimation
	end

	if not spawnInfo.InfiniteSpawns then
		spawnInfo.RemainingSpawns = spawnInfo.RemainingSpawns - 1
	end

	return newEnemy.ObjectId
end

function SelectSpawnPoint( currentRoom, preferredSpawnPoint, encounter )

	if currentRoom.SpawnPoints == nil then
		DebugAssert({ Condition = false, Text = "Room is missing spawn points!" })
		return nil
	end

	if preferredSpawnPoint ~= nil and currentRoom.SpawnPoints[preferredSpawnPoint] == nil then
		currentRoom.SpawnPoints[preferredSpawnPoint] = ShallowCopyTable(GetIdsByType({ Name = preferredSpawnPoint }))
	end

	local spawnPointOptions = {}

	local spawnPointTable = currentRoom.SpawnPoints[preferredSpawnPoint] or GetIds({ Name = "SpawnPoints" })
	for k, id in pairs(spawnPointTable) do
		if IsSpawnPointEligible(id, encounter, currentRoom) then
			table.insert(spawnPointOptions, id)
		end
	end

	if IsEmpty(spawnPointOptions) then
		if preferredSpawnPoint ~= nil then
			currentRoom.SpawnPointsUsed[preferredSpawnPoint] = {}
			preferredSpawnPoint = nil
			return SelectSpawnPoint(currentRoom, preferredSpawnPoint, encounter)
		end
		if encounter.RequireNearPlayerDistance ~= nil and encounter.RequireNearPlayerDistance < 5000 then
			DebugPrint({ Text = "No eligible spawn point nearby, increasing eligible distance." })
			encounter.RequireNearPlayerDistance = encounter.RequireNearPlayerDistance * 1.5
			return SelectSpawnPoint(currentRoom, preferredSpawnPoint, encounter)
		end
		currentRoom.SpawnPointsUsed = {}
		return
	end

	local spawnPointId = GetRandomValue(spawnPointOptions)
	local spawnName = GetName({ Id = spawnPointId })

	if spawnPointId == nil then
		return nil
	end

	if currentRoom.SpawnPoints[spawnName] == nil then
		currentRoom.SpawnPoints[spawnName] = ShallowCopyTable(GetIdsByType({ Name = spawnName }))
	end
	if currentRoom.SpawnPointsUsed[spawnName] == nil then
		currentRoom.SpawnPointsUsed[spawnName] = {}
	end

	table.insert(currentRoom.SpawnPointsUsed[spawnName], spawnPointId)

	if TableLength(currentRoom.SpawnPointsUsed[spawnName]) >= TableLength(currentRoom.SpawnPoints[spawnName]) then
		currentRoom.SpawnPointsUsed[spawnName] = {}
	end

	return spawnPointId
end

function IsSpawnPointEligible( spawnPointId, encounter, currentRoom )
	local spawnPointType = GetName({ Id = spawnPointId })
	if spawnPointType == nil then
		return false
	end
	if currentRoom.SpawnPointsUsed[spawnPointType] == nil then
		currentRoom.SpawnPointsUsed[spawnPointType] = {}
	end

	if Contains(currentRoom.SpawnPointsUsed[spawnPointType], spawnPointId) then
		return false
	end

	if encounter.SpawnNearId ~= nil and encounter.SpawnRadius ~= nil then
		local distance = GetDistance({ Id = spawnPointId, DestinationId = encounter.SpawnNearId })
		if distance > encounter.SpawnRadius then
			return false
		end
	end

	if encounter.RequireMinPlayerDistance ~= nil then
		local distance = GetDistance({ Id = currentRoom.HeroEndPoint, DestinationId = spawnPointId })
		if distance < encounter.RequireMinPlayerDistance then
			return false
		end
		--DebugPrint({ Text = "Pre Spawn Distance: "..distance.." Encounter: "..encounter.RequireMinPlayerDistance })
	end

	if encounter.RequireNearPlayerDistance ~= nil then
		local distance = GetDistance({ Id = CurrentRun.Hero.ObjectId, DestinationId = spawnPointId })
		if distance > encounter.RequireNearPlayerDistance then
			return false
		end
	end

	return true
end

MaxActiveEnemyCount = 15
function CalculateActiveEnemyCap( currentRun, currentRoom, currentEncounter )
	local enemyCap = currentEncounter.ActiveEnemyCapBase or MaxActiveEnemyCount
	local maxEnemyCap = currentEncounter.ActiveEnemyCapMax or MaxActiveEnemyCount

	if currentEncounter.ActiveEnemyCap and currentEncounter.ActiveEnemyCapDepthRamp then
		enemyCap = enemyCap + (currentRun.BiomeDepthCache * currentEncounter.ActiveEnemyCapDepthRamp)
	end

	if enemyCap > maxEnemyCap then
		enemyCap = maxEnemyCap
	end
	DebugPrint({ Text = "Active Enemy Cap: "..enemyCap })
	return enemyCap
end

function HandleTimedSpawns( eventSource, args )

	local currentRun = CurrentRun
	local currentRoom = CurrentRun.CurrentRoom
	local currentEncounter = eventSource

	local newSpawns = currentEncounter.SpawnWaves
	local nextLayerIndex = 1

	local timeLimit = currentEncounter.TimeLimit
	local startingTime = _worldTime
	local remainingTime = timeLimit

	CheckObjectiveSet( currentEncounter.EncounterType )
	UpdateObjective( currentEncounter.EncounterType, "RemainingSeconds", math.ceil(remainingTime))
	thread( SurvivalObjectivePresentation, currentEncounter )

	currentEncounter.ActiveEnemyCap = currentEncounter.ActiveEnemyCap or CalculateActiveEnemyCap(currentRun, currentRoom, currentEncounter)

	if currentEncounter.SpawnHazards then
		thread(HandleHazardSpawns, currentRoom)
	end

	waitGameplayTime( 1.0, RoomThreadName )

	local spawnIntervalStart = 0
	local nextSpawnInterval = 0

	local lastTrapActivateTime = 0
	local trapType = GetRandomValue(currentEncounter.TrapTypes)
	currentEncounter.DisabledTrapIds = GetIds({ Name = "Traps" })
	currentEncounter.EnabledTrapIds = {}

	-- While there is still time
	currentEncounter.TimeIsUp = false
	while startingTime + timeLimit > _worldTime do
		remainingTime = timeLimit - (_worldTime - startingTime)

		-- Check if there are new spawn layers to add
		if newSpawns ~= nil and newSpawns[nextLayerIndex] ~= nil and remainingTime <= newSpawns[nextLayerIndex].AddAtTime then
			AddEncounterLayer(currentRun, currentRoom, currentEncounter, newSpawns[nextLayerIndex])
			nextLayerIndex = nextLayerIndex + 1
		end

		-- Spawn a new unit
		if _worldTime > spawnIntervalStart + nextSpawnInterval then
			if currentEncounter.ActiveEnemyCap == nil or GetActiveEnemyCount() < currentEncounter.ActiveEnemyCap then
				HandleNextSpawn(currentEncounter)
			elseif GetActiveEnemyCount() >= currentEncounter.ActiveEnemyCap then
				if currentEncounter.SpawnIntervalMin == 0 and currentEncounter.SpawnIntervalMax == 0 then
					nextSpawnInterval = 0.2
				end
			end

			nextSpawnInterval = RandomFloat( currentEncounter.SpawnIntervalMin, currentEncounter.SpawnIntervalMax )
			spawnIntervalStart = _worldTime
		end

		waitGameplayTime( 0.25, RoomThreadName )

	end
	currentEncounter.TimeIsUp = true
	GameState.Flags.SurvivalEncounter = nil
	thread( HadesSpeakingPresentation, eventSource, { VoiceLines = GlobalVoiceLines.SurvivalEncounterSurvivedVoiceLines } )

	if currentEncounter.EncounterType == "SurvivalChallenge" then
		thread(DestroyRequiredKills, true, currentEncounter.DestroyEnemyInterval or 0.05)
		Destroy({ Ids = GetIdsByType({ Name = "LightningStorm" }) })
	end
	thread( MarkObjectiveComplete, currentEncounter.EncounterType )
end

function AddEncounterLayer( currentRun, currentRoom, currentEncounter, layerData )

	for k, spawnInfo in pairs( layerData.Spawns ) do
		spawnInfo.RemainingSpawns = CalcTotalSpawns( currentRun, currentRoom, currentEncounter, spawnInfo )

		if spawnInfo.Name == nil then
			spawnInfo.Name = k
			DebugPrint({ Text = "WARNING "..k.."'s spawnInfo had no name, adding now" })
		end

		currentEncounter.Spawns[spawnInfo.Name] = spawnInfo
		--DebugPrint({ Text = spawnInfo.Name.." added to encounter ("..spawnInfo.RemainingSpawns..")" })
	end
end

function GetActiveEnemyCount()
	local count = 0
	for id, enemy in pairs( RequiredKillEnemies ) do
		if not enemy.SkipActiveCount then
			count = count + 1
		end
	end
	return count
end

function CheckForAllEnemiesDead( eventSource, args )
	local currentRoom = CurrentRun.CurrentRoom
	local currentEncounter = eventSource or CurrentRun.CurrentRoom.Encounter
	local notifyName = "AllRequiredKillEnemiesDead"

	if not IsEmpty( RequiredKillEnemies ) then
		--NotifyOnAllDead({ Name = "RequiredKillEnemies", Notify = notifyName })
		waitUntil( notifyName, RoomThreadName )
	end

	if ShouldDoLastKillPresentation(currentEncounter) then
		local lastKillFunctionName = currentEncounter.LastKillPresentationFunction or "LastKillPresentation"
		local lastKillFunction = _G[lastKillFunctionName]
		lastKillFunction(LastEnemyKilled.ObjectId)
	end

	thread(MarkObjectiveComplete, "KillRequiredEnemies")
end

function CheckForEncounterEnemiesDead( eventSource, args )
	local currentRoom = CurrentRun.CurrentRoom
	local currentEncounter = eventSource or CurrentRun.CurrentRoom.Encounter
	local notifyName = "AllEncounterEnemiesDead"

	NotifyOnAllDead({ Name = currentEncounter.Name.."Spawns", Notify = notifyName })
	waitUntil( notifyName )
end

function HandleChampionSpawns( eventSource )
	local encounter = eventSource

	local eligibleSpawnTypes = {}
	for k, enemyName in pairs(encounter.EnemySetChampions) do
		if IsEnemyEligible(enemyName, encounter, nil, false) then
			table.insert(eligibleSpawnTypes, enemyName)
		end
	end
	if TableLength(eligibleSpawnTypes) <= 0 then
		DebugAssert({ Text = "No eligible champions to spawn!" })
	end

	local spawnPointIds = GetIds({ Name = encounter.ChampionSpawnGroupName })
	for k, spawnPointId in pairs(spawnPointIds) do
		local enemyName = GetRandomValue(eligibleSpawnTypes)

		local newEnemy = DeepCopyTable( EnemyData[enemyName] )
		newEnemy.ObjectId = SpawnUnit({ Name = enemyName, Group = "Standing", DestinationId = spawnPointId, ForceToValidLocation = true, DoActivatePresentation = false })
		SetupEnemyObject( newEnemy, CurrentRun )
	end
end

function ShouldDoLastKillPresentation( currentEncounter )
	if currentEncounter.SkipLastKillPresentation then
		return false
	end
	if CurrentRun.CurrentRoom.SkipLastKillPresentation then
		return false
	end
	if LastEnemyKilled == nil then
		return false
	end
	if CurrentRun.Hero.HandlingDeath then
		return false
	end
	local currentWaveNum = currentEncounter.CurrentWaveNum or 1
	if currentEncounter.SpawnWaves ~= nil and TableLength(currentEncounter.SpawnWaves) > currentWaveNum then
		return false
	end

	return true
end

function EncounterAudio( eventSource )

	local currentRun = CurrentRun
	local currentRoom = CurrentRun.CurrentRoom
	local currentEncounter = CurrentRun.CurrentRoom.Encounter

	if currentEncounter.StartVoiceLines ~= nil then
		thread( PlayVoiceLines, currentEncounter.StartVoiceLines )
	end
	if currentEncounter.StartGlobalVoiceLines ~= nil then
		thread( PlayVoiceLines, GlobalVoiceLines[currentEncounter.StartGlobalVoiceLines] )
	elseif not currentEncounter.SkipCombatBeginsVoiceLines then
		thread( PlayVoiceLines, GlobalVoiceLines.CombatBeginsVoiceLines, true )
	end
	local music = currentEncounter.Music
	if music ~= nil then
		if currentEncounter.MusicTarget then
			local musicTargetId = GetClosest({ Id = CurrentRun.Hero.ObjectId, DestinationNames = currentEncounter.MusicTarget, Distance = 99999 })
			MusicPlayer( music, nil, musicTargetId )
			SetSoundCueValue({ Id = MusicId, Names = { "LowPass" }, Value = 0.0, Duration = 0.5 })
		else
			MusicPlayer( music )
		end
	end
	if currentEncounter.MusicianMusic ~= nil and currentEncounter.MusicTarget ~= nil then
		MusicianMusic( currentEncounter, { TrackName = currentEncounter.MusicianMusic, TargetName = currentEncounter.MusicTarget } )
		SetSoundCueValue({ Id = AmbientMusicId, Names = { "LowPass" }, Value = 0.0, Duration = 0.5 })
	end
	thread( MusicMixer, currentEncounter )
end

function PostCombatAudio( eventSource )

	local currentRun = CurrentRun
	local currentRoom = CurrentRun.CurrentRoom
	local currentEncounter = CurrentRun.CurrentRoom.Encounter

	if currentEncounter.Spawns ~= nil then
		-- VO
		if currentEncounter.ThanatosId == nil then
			local currentHealth = GetLifeProperty({ Id = currentRun.Hero.ObjectId, Property = "Health" })
			local currentHealthFraction = GetHealthFraction({ Id = currentRun.Hero.ObjectId })
			local prevRoom = GetPreviousRoom( currentRun )
			if currentRoom.CombatResolvedVoiceLines ~= nil then
				thread( PlayVoiceLines, currentRoom.CombatResolvedVoiceLines, true )
			else
				-- if you suffered a lot of damage and were reduced to low health
				if prevRoom ~= nil and prevRoom.EndingHealth ~= nil and prevRoom.EndingHealth - currentHealth >= 25 and currentHealthFraction < 0.3 then
					thread( PlayVoiceLines, GlobalVoiceLines.CombatResolvedLowHealthVoiceLines, true )
				end
				thread( PlayVoiceLines, GlobalVoiceLines.CombatResolvedVoiceLines, true )
			end
		else
			-- thanatos-specific VO to be added
		end

		local endMusicDuration = currentRoom.EndMusicOnCombatOver or currentEncounter.EndMusicOnCombatOver
		if endMusicDuration ~= nil then
			EndMusic( MusicId, MusicName, endMusicDuration )
		end

		if MusicSection ~= 2 then
			SetSoundCueValue({ Names = { "Guitar" }, Id = MusicId, Value = 0, Duration = 0.25 })
		end

		CheckMusicEvents( currentRun, CombatOverMusicEvents )

	end

	if currentEncounter.EncounterResolvedGlobalVoiceLines ~= nil then
		thread( PlayVoiceLines, GlobalVoiceLines[currentEncounter.EncounterResolvedGlobalVoiceLines] )
	end

end

function GrantLoot(eventSource, args)
	CreateLoot( LootData[args.ConsumableName] )
end

function IsConsumableEligible( consumableData, currentRun, currentEncounter )

	if consumableData.Cost == 0 then
		return false
	end

	if not IsGameStateEligible( currentRun, consumableData ) then
		return false
	end

	return true
end

function OfferConsumable( eventSource, args )

	local lootPointIds = GetIdsByType({ Name = "ShopPoint" })
	for k, lootPointId in pairs( lootPointIds ) do
		local consumableId = SpawnObstacle({ Name = args.ConsumableName, DestinationId = lootPointId, Group = "Standing" })
		CreateConsumableItem( consumableId, args.ConsumableName )
	end

end

function ActivateObjects( eventSource, args )
	if args.ObjectType == nil then
		return nil
	end

	local ids = GetInactiveIdsByType({ Name = args.ObjectType })
	Activate({ Ids = ids })

end

function ActivateConditionalItems()
	local ids = GetIds({ Names = { "Conditional" }})
	local hiddenItems = {}
	for k, id in pairs (ids) do
		local name = GetName({ Id = id })
		if ( not GameState.Cosmetics[name]
			and ConditionalItemData[name] ~= nil
			and not IsGameStateEligible(CurrentRun, ConditionalItemData[name].AlwaysOnIf ))
			or GameState.Cosmetics[name] == UIData.Constants.PENDING_REVEAL then

			if ConditionalItemData[name].ConnectedIds ~= nil then
				SetAlpha({ Ids = ConditionalItemData[name].ConnectedIds, Fraction = 0, Duration = 0 })
				SetThingProperty({ Property = "StopsUnits", Value = false, DestinationIds = ConditionalItemData[name].ConnectedIds})
				BlockVfx({ DestinationIds = ConditionalItemData[name].ConnectedIds })
				UseableOff({ Ids = ConditionalItemData[name].ConnectedIds })
			end
			SetAlpha({ Id = id, Fraction = 0, Duration = 0 })
			BlockVfx({ DestinationIds = ConditionalItemData[name].ConnectedIds })
			SetThingProperty({ Property = "StopsUnits", Value = false, DestinationId = id})
			UseableOff({ Id = id })
		end
	end
end

OnUsed{ "CosmeticRevealPoint",
	function(triggerArgs)
		-- PlayInteractAnimation( triggerArgs.triggeredById )
		SetAnimation({ Name = "ZagreusLanding", DestinationId = CurrentRun.Hero.ObjectId })
		CreateAnimation({ Name = "ProjectileFlareIceDeath", DestinationId = CurrentRun.Hero.ObjectId, Scale = 2.0 })
		PlaySound({ Name = "/SFX/Menu Sounds/ObjectiveCompletedSparkles", Id = CurrentRun.Hero.ObjectId })
		UseableOff({ Id = triggerArgs.triggeredById })
		BlockVfx({ DestinationId = triggerArgs.triggeredById })
		SetAlpha({ Id = triggerArgs.triggeredById, Fraction = 0.0, Duration = 0.25 })
	end
}

function RevealPendingItems()
	local ids = GetIds({ Names = { "Conditional" }})
	local revealedItems = {}
	for k, id in pairs (ids) do
		local name = GetName({ Id = id })
		if GameState.Cosmetics[name] == UIData.Constants.PENDING_REVEAL then
			table.insert( revealedItems, { Name = name, Id = id, DoReveal = true, InspectPoint = ConditionalItemData[name].InspectPoint })
			if ConditionalItemData[name].ConnectedIds ~= nil then
				for i, connectedId in pairs(ConditionalItemData[name].ConnectedIds) do
					table.insert( revealedItems, { Name = name, Id = connectedId, DoReveal = false })
				end
			end
			GameState.Cosmetics[name] = UIData.Constants.VISIBLE
		end
	end
	PlayVoiceLines( GlobalVoiceLines.CosmeticUnlockedVoiceLines, true )
	for i, data in pairs (revealedItems) do
		if data.DoReveal then
			local sparkleId = SpawnObstacle({ Name = "GenericSparkles", Group = "FX_Standing", DestinationId = data.Id })
			PlaySound({ Name = "/Leftovers/Menu Sounds/EmoteExcitement", Id = data.Id })
			PanCamera({ Id = data.Id, Duration = 1.5, EaseIn = 0.05, EaseOut = 0.3 })
			SetAlpha({ Id = data.Id, Fraction = 1, Duration = 1.75 })
			if ConditionalItemData[data.Name].RevealVoiceLines then
				thread( PlayVoiceLines, ConditionalItemData[data.Name].RevealVoiceLines, true )
				wait(0.25)
			else
				wait(2.5)
			end
			Destroy({ Id = sparkleId })
		end

		if data.InspectPoint then
			Activate({Id = data.InspectPoint})
			AttachLua({ Id = data.InspectPoint, Table = CurrentDeathAreaRoom.InspectPoints[data.InspectPoint] })
		end

		UnblockVfx({ DestinationId = data.Id })
		SetAlpha({ Id = data.Id, Fraction = 1, Duration = 3 })
		UseableOn({ Id = data.Id})
		SetThingProperty({ Property = "StopsUnits", Value = true, DestinationId = data.Id})
	end
	PanCamera({ Id = CurrentRun.Hero.ObjectId, Duration = 1.75 })
end

OnUsed{ "HouseWaterBowl01",
	function(triggerArgs)
		if CheckCooldown( "WaterBowl", 3) then
			UseableOff({ Id = triggerArgs.triggeredById })
			local targetId = triggerArgs.triggeredById
			local numRuns = 1
			local numKills = 0
			if GameState then
				numRuns = numRuns + TableLength(GameState.RunHistory)
				numKills = GameState.TotalRequiredEnemyKills or 0
			end

			local displayText = GetDisplayName({ Text = "ScryingPoolMessage" })..numRuns
			local displayText2 = GetDisplayName({ Text = "ScryingPoolMessage_2" })..numKills

			local fadeInDuration = 0.5
			local fadeOutDuration = 0.5
			local holdDuration = 2

			local speechbubble = SpawnObstacle({ Name = "BlankObstacle", Group = "Combat_UI_World_Backing", DestinationId = targetId, OffsetY = -150 })
			Shake({ Id = targetId, Distance = 2, Speed = 200, Duration = 0.15 })
			PlaySound({ Name = "/Leftovers/World Sounds/Caravan Interior/DishesInteract", Id = targetId })
			PlaySound({ Name = "/Leftovers/World Sounds/ClickSplash", Id = targetId })
			CreateAnimation({ Name = "ScryingPoolInteract", DestinationId = targetId, Group = "Overlay" })
			SetAnimation({ Name = "GhostDialogue", DestinationId = speechbubble, Scale = 1.0 })
			CreateTextBox({ Id = speechbubble, Text = displayText, FontSize = 16, Width = 250, OffsetX = -120, OffsetY = -15, Justification = "Left", Font = "AlegreyaSansSCMedium", Color = White, OutlineColor = {0.113, 0.113, 0.113, 1}, OutlineThickness = 2 })
			CreateTextBox({ Id = speechbubble, Text = displayText2, FontSize = 16, Width = 250, OffsetX = -120, OffsetY = 17, Justification = "Left", Font = "AlegreyaSansSCMedium", Color = White, OutlineColor = {0.113, 0.113, 0.113, 1}, OutlineThickness = 2 })

			Move({Ids = { speechbubble }, Angle = 90, Distance = 20, Duration = fadeInDuration, SmoothStep = true })

			thread( PlayVoiceLines, HeroVoiceLines.RunAttemptsVoiceLines, true )

			wait(fadeInDuration)
			wait(holdDuration)

			SetAlpha({ Ids = { speechbubble }, Fraction = 0.0, Duration = fadeOutDuration })
			Move({ Ids = { speechbubble }, Angle = 90, Distance = 20, Duration = fadeOutDuration, EaseOut = 1 })
			ModifyTextBox({ Ids = { speechbubble }, FadeTarget = 0, FadeDuration = fadeOutDuration})
			wait(fadeOutDuration)
			Destroy({ Ids = { speechbubble } })
			wait(0.25)
			UseableOn({ Id = triggerArgs.triggeredById })
		end
	end
}

function SpawnRoomReward( eventSource, args )

	local currentRun = CurrentRun
	local currentRoom = CurrentRun.CurrentRoom
	local currentEncounter = CurrentRun.CurrentRoom.Encounter

	if currentRoom.ChosenRewardType == nil or currentRoom.ChosenRewardType == "Story"  then
		if args ~= nil and args.VoiceLines ~= nil then
			thread( PlayVoiceLines, args.VoiceLines, true )
		end
		return
	end

	if currentRoom.SpawnRewardGlobalVoiceLines ~= nil then
		thread( PlayVoiceLines, GlobalVoiceLines[currentRoom.SpawnRewardGlobalVoiceLines], true )
	end

	if currentRoom.ChosenRewardType == "Shop" then
		if args ~= nil and args.VoiceLines ~= nil then
			thread( PlayVoiceLines, args.VoiceLines, true )
		end

		-- @refactor Move to data
		SpawnStoreItemsInWorld()
		ActivatePrePlaced( eventSource, { FractionMin = 1.0, FractionMax = 1.0, LegalTypes = { "NPC_Charon_01" } } )
		local shopIds = GetInactiveIds({ Name = "Shop" })
		for k, id in pairs( shopIds ) do
			Activate({ Id = id })
		end
		local boatIds = GetInactiveIds({ Name = "Boat" })
		for k, id in pairs( boatIds ) do
			Activate({ Id = id })
		end
		return
	end

	local offsetTowardId = SelectRoomRewardSpawnPoint( CurrentRun.CurrentRoom )
	local lootPointId = currentRoom.SpawnRewardOnId or currentRun.Hero.ObjectId
	local angle = 0
	local lootOffset = {X=0, Y=0}

	local reward = nil

	if currentRoom.SpawnRewardOnId == nil then
		angle = GetAngleBetween({ Id = currentRun.Hero.ObjectId, DestinationId = offsetTowardId })
		lootOffset = CalcOffset( math.rad(angle), 110 )
	end

	if currentRoom.ChosenRewardType == "StackUpgrade" then
		reward = CreateStackLoot({ SpawnPoint = lootPointId })
	elseif currentRoom.ChosenRewardType == "WeaponUpgrade" then
		reward = CreateWeaponLoot({ SpawnPoint = lootPointId })
	elseif currentRoom.ChosenRewardType == "Boon" then
		reward = GiveLoot({ ForceLootName = currentRoom.ForceLootName, SpawnPoint = lootPointId, OffsetX = lootOffset.X, OffsetY = lootOffset.Y })
		local lootSpacing = 100
		local numBonusLoot = GetTotalHeroTraitValue("BonusLootAmount")
		UseHeroTraitsWithValue("BonusLootAmount")
		while numBonusLoot > 0 do
			numBonusLoot = numBonusLoot - 1
			GiveLoot({ OffsetX = lootOffset.X, OffsetY = lootOffset.Y })
			lootOffset.X = lootOffset.X + lootSpacing
		end
	elseif currentRoom.ChosenRewardType == "Devotion" then
		reward = GiveLoot({ ForceLootName = currentEncounter.SpurnedGodName })
		reward.CanReceiveGift = false
		-- Reconcile presentation
	else
		local roomRewardMultiplier = GetTotalHeroTraitValue("RoomRewardBonus", { IsMultiplier = true })
		local consumableId = SpawnObstacle({ Name = currentRoom.ChosenRewardType, DestinationId = lootPointId, Group = "Standing", OffsetX = lootOffset.X, OffsetY = lootOffset.Y })
		reward = CreateConsumableItem( consumableId, currentRoom.ChosenRewardType, 0 )
		if reward ~= nil then
			local rewardRoomMultiplier = reward.RoomRewardMultiplier or 1
			if currentRoom.ChosenRewardType == "RoomRewardMetaPointDrop" or currentRoom.ChosenRewardType == "RoomRewardMetaPointDropHard" then
				reward.BaseMetaPoints = ( currentRoom.RewardAmount or CalculateMetaPoints() )
				reward.AddMetaPoints = round( reward.BaseMetaPoints * ( 1 + ( roomRewardMultiplier - 1 ) + ( rewardRoomMultiplier - 1 )))
			elseif currentRoom.ChosenRewardType == "RoomRewardMoneyDrop" or currentRoom.ChosenRewardType == "RoomRewardMoneyDropHard" then
				reward.DropMoney = currentRun.Hero.RoomRewardMoney * roomRewardMultiplier * ( 1 + ( roomRewardMultiplier - 1 ) + ( rewardRoomMultiplier - 1 ))
			end

			ActivatedObjects[consumableId] = reward

			if reward.SpawnSound ~= nil then
				PlaySound({ Name = reward.SpawnSound, Id = reward.ObjectId })
			end
			thread( PlayRandomEligibleVoiceLines, { reward.OnSpawnVoiceLines, GlobalVoiceLines.MiscRewardGrantedVoiceLines } )
		end

	end

	if args ~= nil and args.VoiceLines ~= nil then
			thread( PlayVoiceLines, args.VoiceLines, true )
		end

	if args ~= nil and args.WaitUntilPickup then
		if reward.MenuNotify ~= nil then
			waitUntil( UIData.BoonMenuId )
		else
			reward.NotifyName = "OnUsed"..reward.ObjectId
			waitUntil( reward.NotifyName )
		end
	end

end

function CalculateMetaPoints( )
	local amount = 0
	local currentRun = CurrentRun
	local runDepth = GetRunDepth( currentRun )
	if currentRun.Hero.MetaPointsByRunDepthTable[runDepth] ~= nil then
		amount = currentRun.Hero.MetaPointsByRunDepthTable[runDepth]
	else
		amount = currentRun.Hero.MetaPointsDefault
	end
	return amount
end

function CalcMetaProgressRatio( run )

	local metaProgressCount = 0
	local totalCount = 0

	if run.CurrentRoom.ChosenRewardType ~= nil then
		totalCount = totalCount + 1
		if run.CurrentRoom.RewardStoreName == "MetaProgress" then
			metaProgressCount = metaProgressCount + 1
		end
	end

	for k, room in ipairs( run.RoomHistory ) do
		if room.ChosenRewardType ~= nil then
			totalCount = totalCount + 1
			if room.RewardStoreName == "MetaProgress" then
				metaProgressCount = metaProgressCount + 1
			end
		end
	end

	if totalCount == 0 then
		DebugPrint({ Text = "CalcMetaProgressRatio = 0.0 (0/0)" })
		return nil
	end

	local ratio = metaProgressCount / totalCount
	DebugPrint({ Text = "CalcMetaProgressRatio = "..ratio.." ("..metaProgressCount.."/"..totalCount..")" })
	return ratio

end

function HandleChallengeLoot( challengeSwitch, challengeEncounter )
	if challengeEncounter ~= nil then
		Destroy({ Id = challengeEncounter.ValueTextAnchor })
		SetAnimation({ DestinationId = challengeSwitch.ObjectId, Name = "ChallengeSwitchOpen" })

		-- presentation
		PlaySound({ Name = "/Leftovers/World Sounds/Caravan Interior/ChestOpen", Id = challengeSwitch.ObjectId })
		PlaySound({ Name = "/Leftovers/Menu Sounds/EmoteAffection" })
		thread( PlayVoiceLines, GlobalVoiceLines.ChallengeSwitchOpenedVoiceLines, true )

		UseableOff({ Id = challengeSwitch.ObjectId })

		local lootPointId = CurrentRun.Hero.ObjectId
		--local angle = GetAngleBetween({ Id = challengeSwitch.ObjectId, DestinationId = lootPointId })
		local angle = GetAngleBetween({ Id = challengeSwitch.ObjectId, DestinationId = CurrentRun.Hero.ObjectId })
		local distance = GetDistance({ Id = challengeSwitch.ObjectId, DestinationId = CurrentRun.Hero.ObjectId })
		local dropOffset = CalcOffset(math.rad(angle), distance/2)

		for lootName, lootData in pairs(challengeEncounter.LootDrops) do
			if lootData.DropChance == nil or RandomChance(lootData.DropChance) then
				local minDrop = lootData.MinDrop or 1
				local maxDrop = lootData.MaxDrop or 1
				local dropCount = lootData.DropCount or RandomInt(minDrop, maxDrop)

				for index = 1, dropCount, 1 do
					local consumableId = SpawnObstacle({ Name = lootName, DestinationId = challengeSwitch.ObjectId, Group = "Standing", OffsetX = dropOffset.X, OffsetY = dropOffset.Y })
					local cost = 0 -- All challenge loot is free
					CreateConsumableItem( consumableId, lootName, cost )
				end
			end
		end

		thread( GushMoney, { Amount = challengeEncounter.CurrentValue, LocationId = challengeSwitch.ObjectId, Radius = 50, Source = challengeSwitch.Name, Offset = dropOffset } )
	end
end

function HandleChallengeLootDecay( challengeSwitch, challengeEncounter )
	local startingValue = challengeEncounter.StartingValue
	local minValue = challengeEncounter.MinValue
	local currentValue = startingValue
	local decayAmount = challengeEncounter.ValueDecayAmount * GetTotalHeroTraitValue("ChallengeDecayIncrease", {IsMultiplier = true})

	local challengeSwitchId = challengeSwitch.ObjectId

	wait( challengeEncounter.DecayStartDelay, RoomThreadName )

	ModifyTextBox({ Id = challengeEncounter.ValueTextAnchor, ColorTarget = {1, 0.8, 0, 1}, ColorDuration = 0.2 })
	ModifyTextBox({ Id = challengeEncounter.ValueTextAnchor, ColorTarget = {1, 1, 1, 1}, ColorDuration = 2, Delay = 0.2 })
	thread(PulseText, {Id = challengeEncounter.ValueTextAnchor, ScaleTarget = 1.8, ScaleDuration = 0.15, HoldDuration = 0.0})

	while( currentValue > minValue and challengeEncounter.InProgress and not CurrentRun.Hero.IsDead ) do
		wait( challengeEncounter.LootDecayInterval, RoomThreadName )

		currentValue = currentValue - decayAmount

		if currentValue < minValue then
			currentValue = minValue
		end

		ModifyTextBox({ Id = challengeEncounter.ValueTextAnchor, Text = "ChallengeSwitch_Value", LuaKey = "Amount", LuaValue = round(currentValue), Format = "LootFormat" })
		--UpdateObjective( "TimeChallengeValue", "Amount", currentValue)
		if currentValue % 10 == 0 then
			thread(PulseText, {Id = challengeEncounter.ValueTextAnchor, ScaleTarget = 1.5, ScaleDuration = 0.15, HoldDuration = 0.0})
			PlaySound({ Name = "/Leftovers/Menu Sounds/RosterPickup" })
		end

		challengeEncounter.CurrentValue = currentValue
	end
end

function StartDevotionTest( currentRun, currentRoom, currentEncounter )
	currentRun = currentRun or CurrentRun
	currentRoom = currentRoom or CurrentRun.CurrentRoom
	currentEncounter = currentEncounter or CurrentRun.CurrentRoom.Encounter

	DisableRoomTraps()

	thread( PlayVoiceLines, GlobalVoiceLines.DevotionLootGrantedVoiceLines )

	local lootA = GiveLoot({ OffsetX = -75, OffsetY = 10, ForceLootName = currentEncounter.LootAName, SuppressSpawnSounds = true })
	lootA.CanReceiveGift = false
	local lootB = GiveLoot({ OffsetX = 75, OffsetY = -10, ForceLootName = currentEncounter.LootBName, SuppressSpawnSounds = true })
	lootB.CanReceiveGift = false
	waitUntil( UIData.BoonMenuId )

	local lootAId = lootA.ObjectId
	local lootBId = lootB.ObjectId
	local newLoots = { lootAId, lootBId }
	-- upgrade enemies with alternate upgrade
	local chosenLootName = NotifyResultsTable[ UIData.BoonMenuId ]
	local alternateLootData = nil
	if lootA.Name == chosenLootName then
		alternateLootId = lootBId
		alternateLootData = lootB
	elseif lootB.Name == chosenLootName then
		alternateLootId = lootAId
		alternateLootData = lootA
	end

	currentEncounter.SpurnedGodName = alternateLootData.Name

	-- wait until slot upgrade is done
	DebugPrint({ Text = "Apply "..alternateLootData.Name.." to Enemies" })
	AddEnemyUpgrade( alternateLootData.Name, CurrentRun )
	currentEncounter.RemoveUpgradeOnEnd = alternateLootData.Name
	CurrentRun.RejectedLootData = alternateLootData
	UseableOff({ Ids = newLoots })
	wait(1.0)
	thread( InCombatText, alternateLootId, "Player_GodDispleased", 2.5, {LuaKey = "TempTextData", LuaValue = { Name = alternateLootData.Name }})
	PlaySound({ Name = "/Leftovers/Menu Sounds/TextReveal3", Id = alternateLootId })
	wait(0.5)
	PlaySound({ Name = "/Leftovers/Menu Sounds/EmoteAnger" })

	PlayRandomRemainingTextLines( alternateLootData, alternateLootData.RejectionTextLines )

	if alternateLootData.RejectionVoiceLines ~= nil then
		thread( PlayVoiceLines, alternateLootData.RejectionVoiceLines )
	else
		thread( PlayVoiceLines, GlobalVoiceLines.RejectionVoiceLines, true )
	end
	wait(1.0)
	CreateAnimation({ Name = "RadialNovaAres", DestinationId = alternateLootId })
	Destroy({ Ids = newLoots })
	EnableRoomTraps()
	ActivatedObjects[alternateLootId] = nil
end

function BossIntro( eventSource, args )
	AddInputBlock({ Name = "BossIntro" })

	PlayVoiceLines( args.VoiceLines )
	wait( 0.4, RoomThreadName )

	for id, enemy in pairs( ActiveEnemies ) do
		if enemy.Name == args.EnemyType then
			AngleTowardTarget({ Id = id, DestinationId = CurrentRun.Hero.ObjectId })
			PanCamera({ Ids = id, Duration = 1.5, EaseIn = 0.05, EaseOut = 0.3 })
			ProcessTextLines( enemy.BossPresentationIntroTextLineSets )
			ProcessTextLines( enemy.BossPresentationTextLineSets )
			ProcessTextLines( enemy.BossPresentationRepeatableTextLineSets )
			if not PlayRandomRemainingTextLines( enemy, enemy.BossPresentationIntroTextLineSets ) then
				if not PlayRandomRemainingTextLines( enemy, enemy.BossPresentationTextLineSets ) then
					PlayRandomRemainingTextLines( enemy, enemy.BossPresentationRepeatableTextLineSets )
				end
			end
			StartBossRoomMusic()
			LockCamera({ Id = CurrentRun.Hero.ObjectId, Duration = 1.25 })
		end
	end

	RemoveInputBlock({ Name = "BossIntro" })

	for id, enemy in pairs( ActiveEnemies ) do
		if enemy.Name == args.EnemyType then
			CreateBossHealthBar(enemy)
			wait(1.5)
			SetupAI( CurrentRun, enemy )
			--LockCamera({ Ids = {CurrentRun.Hero.ObjectId, id}, DynamicZoom = true, Acceleration = 10.0, ResetWeights = false })
		end
	end
end

function BossStageTransition(boss, currentRun, aiStage)
	local bossId = boss.ObjectId
	SetInvulnerable({ Id = bossId })
	--CreateAnimation({ Name = "Invincibubble", DestinationId = bossId, Scale = 2.0 })
	if aiStage.TransitionAnimation then
		SetAnimation({ DestinationId = bossId, Name = aiStage.TransitionAnimation })
	end
	if aiStage.CombatText ~= nil then
		thread(InCombatText, bossId, aiStage.CombatText, 3)
	end

	if aiStage.StageTransitionLines ~= nil and IsAlive({ Id = bossId }) then
		thread( PlayVoiceLines, aiStage.StageTransitionLines, nil, boss )
	end

	wait(2.0)

	SetVulnerable({ Id = bossId })
	StopAnimation({ Name = "Invincibubble", DestinationId = bossId })
end

function StartChallengeEncounter( challengeSwitch )
	local challengeSwitchId = challengeSwitch.ObjectId
	SetAnimation({ DestinationId = challengeSwitch.ObjectId, Name = "ChallengeSwitchInProgress" })
	challengeSwitch.IsOpen = false
	challengeSwitch.UseText = "UseChallengeSwitchInProgress"

	if CurrentRun.CurrentRoom.WellShop then
		SetAnimation({ DestinationId = CurrentRun.CurrentRoom.WellShop.ObjectId, Name = "WellShopRelock" })
		UseableOff({ Id = CurrentRun.CurrentRoom.WellShop.ObjectId })
	end

	EnableRoomTraps()

	local challengeEncounter = ChooseChallengeEncounter(CurrentRun.CurrentRoom)
	challengeEncounter.Switch = challengeSwitch
	challengeEncounter.SpawnNearId = challengeSwitchId
	CurrentRun.CurrentRoom.ChallengeEncounter = challengeEncounter
	challengeEncounter.InProgress = true
	RecordEncounter( CurrentRun, CurrentRun.CurrentRoom.ChallengeEncounter )

	local startingValue = challengeEncounter.StartingValue * (1 + challengeEncounter.ValueDepthRamp * GetRunDepth(CurrentRun)) * GetTotalHeroTraitValue("ChallengeRewardIncrease", {IsMultiplier = true})
	challengeEncounter.ValueTextAnchor = SpawnObstacle({ Name = "BlankObstacle", DestinationId = challengeSwitchId })
	Attach({ Id = challengeEncounter.ValueTextAnchor, DestinationId = challengeSwitchId})
	CreateTextBox({ Id = challengeEncounter.ValueTextAnchor, Text = "ChallengeSwitch_Value", LuaKey = "Amount", OffsetY = -220, LuaValue = startingValue, Font = "FellType", FontSize = 40, Color = Color.White, OutlineThickness = 1, OutlineColor = {0.0, 0.0, 0.0,1}, TextSymbolScale = 0.5, })
	challengeEncounter.StartingValue = startingValue
 	ModifyTextBox({ Id = challengeEncounter.ValueTextAnchor, FadeTarget = 0.0, FadeDuration = 0.0, ScaleTarget = 1.2, ScaleDuration = 0 })
 	ModifyTextBox({ Id = challengeEncounter.ValueTextAnchor, FadeTarget = 1.0, FadeDuration = 0.35, ScaleTarget = 1.0, ScaleDuration = 1, Delay = 2 })

	thread( HandleChallengeLootDecay, challengeSwitch, CurrentRun.CurrentRoom.ChallengeEncounter )
	StartEncounter( CurrentRun, CurrentRun.CurrentRoom, CurrentRun.CurrentRoom.ChallengeEncounter )
end

function EndChallengeEncounter( eventSource )
	local challengeEncounter = eventSource
	local challengeSwitch = challengeEncounter.Switch
	challengeEncounter.InProgress = false
	thread(MarkObjectiveComplete, "TimeChallenge")

	ChallengeEncounterEndPresentation( eventSource )

	SetAnimation({ DestinationId = challengeSwitch.ObjectId, Name = "ChallengeSwitchReadyToOpen" })
	UseableOn({ Id = challengeSwitch.ObjectId })
	challengeSwitch.UseText = challengeSwitch.ChallengeResolvedUseText
	challengeSwitch.ReadyToUse = true

	if CurrentRun.CurrentRoom.WellShop then
		SetAnimation({ DestinationId = CurrentRun.CurrentRoom.WellShop.ObjectId, Name = "WellShopUnlocked" })
		UseableOn({ Id = CurrentRun.CurrentRoom.WellShop.ObjectId })
	end
end

function EnableCodex()
	CodexStatus.Enabled = true
	wait(0.25)
	DisplayUnlockText({
		TitleText = "Codex_Unlocked",
		SubtitleText = "Codex_Unlocked_Subtitle",
		SubtitleData = { LuaKey = "TempTextData", LuaValue = { Name = weaponName }},
		-- Duration = 4.5,
	})

	wait(0.25)
	thread( ShowCodexUpdate )
end

function EnableRespec()
	GameState.Flags.SubtractionEnabled = true
	wait(0.25)
	DisplayUnlockText({
		TitleText = "MetaUpgradeRespec_Unlocked",
		SubtitleText = "MetaUpgradeRespec_Unlocked_Subtitle",
		SubtitleData = { LuaKey = "TempTextData", LuaValue = { Name = weaponName }},
		-- Duration = 4.5,
	})
end

function AssignWeaponKits( eventSource, args )

	local kitIds = GetIdsByType({ Name = "WeaponKit01" })
	CurrentRun.CurrentRoom.WeaponKits = {}
	for k, weaponName in ipairs( HeroMeleeWeapons ) do

		local weaponData = WeaponData[weaponName]
		local kitId = RemoveFirstValue( kitIds )
		AttachLua({ Id = kitId, Table = weaponData })
		weaponData.ObjectId = kitId
		CurrentRun.CurrentRoom.WeaponKits[kitId] = weaponData

		if IsWeaponEligible( CurrentRun, weaponData ) then

			weaponData.TextAnchorId = SpawnObstacle({ Name = "BlankObstacle", Group = "Standing", DestinationId = kitId, OffsetZ = 81 })
			if IsWeaponUnlocked( weaponName ) then
				if IsWeaponUnused( weaponData.Name ) then
					weaponData.MetaPointPercentBonus = (TraitData.UnusedWeaponBonusTrait.MetaPointMultiplier - 1) * 100
					weaponData.UseText = "UseWeaponKit_MetaPointBonus"
				end
			else
				if GameState.LockKeys >= weaponData.KeyCost then
					weaponData.UseText = "UseWeaponKit_LockedHasKey"
					SetAnimation({ Name="LockedIconHasKey", DestinationId = weaponData.TextAnchorId })
				else
					weaponData.UseText = "UseWeaponKit_LockedNoKey"
					SetAnimation({ Name="LockedIconNoKey", DestinationId = weaponData.TextAnchorId })
				end
			end

		end

	end

	-- Remove any unused kits
	Destroy({ Ids = CollapseTable( kitIds ) })

	UpdateWeaponKits()
end

function SpawnAllLoot( eventSource, args )

	local lootPointIds = GetIdsByType({ Name = "LootPoint" })
	table.sort( lootPointIds )
	local lootNames = GetAllKeys( LootData )
	table.sort( lootNames )
	for k, lootName in ipairs( lootNames ) do
		if not LootData[lootName].DebugOnly then
			local lootPointId = RemoveFirstIndexValue( lootPointIds )
			local loot = GiveLoot({ ForceLootName = lootName, SpawnPoint = lootPointId })
			loot.RespawnAfterUse = args.RespawnAfterUse
			loot.WipeRecordsAfterUse = args.WipeRecordsAfterUse
			if args.StripInteractTextRequirements and loot.PickupTextLineSets ~= nil then
				for lineSetName, lineSet in pairs( loot.PickupTextLineSets ) do
					StripRequirements( lineSet )
				end
			end
		end
	end
	local weaponLoot = CreateWeaponLoot({ SpawnPoint = RemoveFirstIndexValue( lootPointIds )})
	weaponLoot.RespawnAfterUse = args.RespawnAfterUse
	weaponLoot.WipeRecordsAfterUse = args.WipeRecordsAfterUse
	weaponLoot.UpgradeOptions = nil

	local stackLoot = CreateStackLoot({ SpawnPoint = RemoveFirstIndexValue( lootPointIds )})
	stackLoot.RespawnAfterUse = args.RespawnAfterUse
	stackLoot.WipeRecordsAfterUse = args.WipeRecordsAfterUse

end

function SpawnAllConsumables( eventSource, args )

	local spawnPointIds = GetIds({ Name = "ConsumablePoints" })
	table.sort( spawnPointIds )
	local names = GetAllKeys( ConsumableData )
	for k, excludeName in pairs( args.ExcludeNames ) do
		RemoveValueAndCollapse( names, excludeName )
	end
	table.sort( names )
	for k, name in ipairs( names ) do
		local consumableId = SpawnObstacle({ Name = name, DestinationId = spawnPointIds[k], Group = "Standing" })
		local rampedData = GetRampedConsumableData( ConsumableData[name] )
		local consumable = CreateConsumableItemFromData( consumableId, rampedData, 0, args )
	end

end

function CreateEnemySpawnButtons( eventSource, args )

	local spawnButtonIds = ShallowCopyTable( args.SpawnButtonIds )
	for k, name in ipairs( args.Names ) do
		local spawnPointId = GetClosest({ Id = CurrentRun.Hero.ObjectId, DestinationIds = spawnButtonIds })
		RemoveValueAndCollapse( spawnButtonIds, spawnPointId )
		local spawnButton = { OnUsedSpawnUnit = name, OnUsedSpawnOnId = args.SpawnOnId, }
		AttachLua({ Id = spawnPointId, Table = spawnButton })
		CreateTextBox({ Id = spawnPointId, Text = name, FontSize = 16, OffsetY = 50, Color = Color.White, OutlineColor = Color.Black, OutlineThickness = 1, Justification = "CENTER" })
	end

end

function EnemyNamePlates( eventSource, args )

	for enemyId, enemy in pairs( ActiveEnemies ) do
		CreateTextBox({ Id = enemyId, Text = enemy.Name, FontSize = 18, Font = "MonospaceTypewriterBold", ShadowOffset = {0, 2}, ShadowBlur = 0, ShadowColor = {0,0,0,1}, ShadowOffset = {0, 4}, OutlineThickness = 2, OutlineColor = {0.0, 0.0, 0.0,1} })
	end

end

function ShowMaterialText( eventSource, args )

	local ids = GetIds({ Name = args.Group })
	for k, id in pairs( ids ) do
		local obstacle = ActiveObstacles[id]
		local name = nil
		if obstacle ~= nil then
			name = obstacle.Name
		else
			name = GetName({ Id = id })
		end
		local material = GetMaterial( name, obstacle )
		local text = "Material = "..material
		CreateTextBox({ Id = id, Text = text, FontSize = 18, Font = "MonospaceTypewriterBold", ShadowOffset = {0, 2}, ShadowBlur = 0, ShadowColor = {0,0,0,1}, ShadowOffset = {0, 4}, OutlineThickness = 2, OutlineColor = {0.0, 0.0, 0.0,1} })
	end

end

function StripInteractTextRequirements( eventSource, args )

	for enemyId, enemy in pairs( ActiveEnemies ) do
		if enemy.InteractTextLineSets ~= nil then
			for lineSetName, lineSet in pairs( enemy.InteractTextLineSets ) do
				lineSet.UseableOffSource = false
				StripRequirements( lineSet )
			end
		end
	end

end

function StripRequirements( source )

	if not GetConfigOptionValue({ Name = "AllowStripRequirements" }) then
		return
	end

	--@refactor Make more universal
	source.RequiredTextLinesThisRun = nil
	source.RequiredFalseTextLinesThisRun = nil
	source.RequiredMinCompletedRuns = nil
	source.RequiredMinDepth = nil
	source.RequiredRoom = nil
	source.RequiredRooms = nil
	source.RequiredTextLines = nil
end

function AddResources( eventSource, args )

	AddMetaPoints( args.MetaPoints )
	AddMoney( args.Money, "AddResources" )
	AddGiftPoints( args.GiftPoints, "AddResources" )
	AddLockKeys( args.LockKeys, "AddResources" )

end

function HandleCoverSpawns( eventSource )
	local encounter = eventSource.Encounter or eventSource
	local coverData = encounter.CoverData
	if coverData == nil then
		return
	end

	coverData.SpawnIds = GetIds({ Name = coverData.SpawnPointGroupName })

	if coverData.StartDelay ~= nil then
		wait(coverData.StartDelay, RoomThreadName)
	end

	for i=1, coverData.StartingCount do
		local desinationId = RemoveRandomValue(coverData.SpawnIds)
		if IsEmpty(coverData.SpawnIds) then
			coverData.SpawnIds = GetIds({ Name = coverData.SpawnPointGroupName })
		end
		SpawnMovingObstacle(coverData.ObstacleName, desinationId, coverData)
	end

	thread(HandleObstacleSpawns, encounter, encounter.CoverData)
end

function HandleObstacleSpawns( encounter, spawnData )
	if spawnData == nil then
		return
	end

	local spawnRate = spawnData.SpawnRate or 0.3
	while not encounter.Completed do
		wait(spawnRate, RoomThreadName)

		if encounter.Completed then
			break
		end

		local spawnsPerBurst = spawnData.SpawnsPerBurst
		if spawnData.SpawnsPerBurstMin ~= nil and spawnData.SpawnsPerBurstMax ~= nil then
			spawnsPerBurst = RandomInt(spawnData.SpawnsPerBurstMin, spawnData.SpawnsPerBurstMax)
		end
		for i=1, spawnsPerBurst do
			local desinationId = RemoveRandomValue(spawnData.SpawnIds)
			if IsEmpty(spawnData.SpawnIds) then
				spawnData.SpawnIds = GetIds({ Name = spawnData.SpawnPointGroupName or "SpawnPoints" })
			end
			SpawnMovingObstacle(spawnData.ObstacleName, desinationId, spawnData)
		end
	end
end

function HandleHazardSpawns( currentRoom )
	local spawnData = currentRoom.HazardData
	if spawnData == nil then
		return
	end
	spawnData.SpawnIds = GetIds({ Name = spawnData.SpawnPointGroupName or "Hazards" })
	if IsEmpty(spawnData.SpawnIds) then
		return
	end

	if spawnData.StartDelay ~= nil then
		wait( spawnData.StartDelay, RoomThreadName )
	end

	spawnData.TimesSpawned = 0
	local spawnRate = spawnData.SpawnRate or 0.3
	local currentEncounter = currentRoom.Encounter
	while currentEncounter ~= nil and not currentEncounter.Completed do
		if currentEncounter.PauseHazards then
			wait(0.5)
		else
			spawnRate = spawnData.SpawnRate or 0.3
			if spawnData.SkipInitialDelay and spawnData.TimesSpawned == 0 then
				spawnRate = 0.1
			end
			wait( spawnRate, RoomThreadName )

			if currentRoom.Encounter == nil or currentRoom.Encounter.Completed then
				break
			elseif not currentEncounter.PauseHazards then
				local spawnsPerBurst = spawnData.SpawnsPerBurst
				if spawnData.SpawnsPerBurstMin ~= nil and spawnData.SpawnsPerBurstMax ~= nil then
					spawnsPerBurst = RandomInt(spawnData.SpawnsPerBurstMin, spawnData.SpawnsPerBurstMax)
				end
				spawnData.SpawnIds = GetIds({ Name = spawnData.SpawnPointGroupName or "Hazards" })
				for i=1, spawnsPerBurst do
					local desinationId = RemoveRandomValue(spawnData.SpawnIds)
					if IsEmpty(spawnData.SpawnIds) then
						spawnData.SpawnIds = GetIds({ Name = spawnData.SpawnPointGroupName or "Hazards" })
					end

					local newHazard = DeepCopyTable( EnemyData[spawnData.ObstacleName] )
					newHazard.ObjectId = SpawnUnit({ Name = spawnData.ObstacleName, Group = "Standing", DestinationId = desinationId })
					SetupEnemyObject( newHazard, CurrentRun )
				end
				spawnData.TimesSpawned = spawnData.TimesSpawned + 1
			end
		end
	end
end

function HandleWrappingObstacles(encounter)
	local wrappingData = encounter.WrappingData
	wrappingData.StaringIds = GetIds({ Name = wrappingData.StartingGroupName })
	wrappingData.EndingIds = GetIds({ Name = wrappingData.EndingGroupName })
	wrappingData.SpawnIds = GetIds({ Name = wrappingData.SpawnPointGroupName })

	for k, id in pairs(wrappingData.EndingIds) do
		local offset = CalcOffset(math.rad(-145), -1000)
		Teleport({ Id = id, DestinationId = id, OffsetX = offset.X, OffsetY = offset.Y })
	end

	wait(3.0)
	for k, id in pairs(wrappingData.StaringIds) do
		local offset = CalcOffset(math.rad(-145), 1000)
		Move({ Id = id, DestinationId = id, OffsetX = offset.X, OffsetY = offset.Y, Duration = 5.0, EaseIn = 0.1 })
		Destroy({ Id = id, Delay = 5.0 })
	end
	wait(5.0)

	local spawnRate = wrappingData.SpawnRate or 0.3
	while not encounter.Completed do
		wait(spawnRate)

		local spawnsPerBurst = wrappingData.SpawnsPerBurst or 1
		if wrappingData.SpawnsPerBurstMin ~= nil and wrappingData.SpawnsPerBurstMax ~= nil then
			spawnsPerBurst = RandomInt(wrappingData.SpawnsPerBurstMin, wrappingData.SpawnsPerBurstMax)
		end
		for i=1, spawnsPerBurst do
			local desinationId = RemoveRandomValue(wrappingData.SpawnIds)
			if IsEmpty(wrappingData.SpawnIds) then
				wrappingData.SpawnIds = GetIds({ Name = wrappingData.SpawnPointGroupName })
			end
			local wrappingObstacleData = GetRandomValue(wrappingData.ObstacleOptions)
			local spawnData = MergeTables(wrappingData, wrappingObstacleData)
			local obstacleId = SpawnMovingObstacle(wrappingObstacleData.Name, desinationId, spawnData)
			SetObstacleProperty({ DestinationId = obstacleId, Property = "CollidesWithObstacles", Value = false })
			Destroy({ Id = obstacleId, Delay = 10.0 })
		end
	end

	for k, id in pairs(wrappingData.EndingIds) do
		local offset = CalcOffset(math.rad(-145), 1000)
		Move({ Id = id, DestinationId = id, OffsetX = offset.X, OffsetY = offset.Y, Duration = 2.5, EaseOut = 0.8 })
	end
	wait(5.0)
end

function SpawnMovingObstacle( obstacleName, destinationId, spawnData )
	local spawnGroup = spawnData.SpawnGroupName or "Standing"
	local obstacleId = SpawnObstacle({ Name = obstacleName, DestinationId = destinationId, Group = spawnGroup })

	local spawnScale = spawnData.SpawnScale
	if spawnData.SpawnScaleMin ~= nil and spawnData.SpawnScaleMax ~= nil then
		spawnScale = RandomFloat(spawnData.SpawnScaleMin, spawnData.SpawnScaleMax)
	end
	if spawnScale ~= nil then
		SetScale({ Id = obstacleId, Fraction = spawnScale })
	end
	if spawnData.SpawnOffsetZ ~= nil then
		AdjustZLocation({ Id = obstacleId, Distance = spawnData.SpawnOffsetZ })
	end
	if spawnData.FallForce ~= nil then
		ApplyUpwardForce({ Id = obstacleId, Speed = -spawnData.FallForce })
	end
	if spawnData.LerpMovement then
		local offset = CalcOffset(math.rad(-145), 3000)
		SetObstacleProperty({ DestinationId = obstacleId, Property = "CollidesWithObstacles", Value = false })
		Move({ Id = obstacleId, DestinationId = obstacleId, OffsetX = offset.X, OffsetY = offset.Y, Duration = 10.0 })
	elseif spawnData.MoveSpeed ~= nil then
		ApplyForce({ Id = obstacleId, Speed = spawnData.MoveSpeed, Angle = spawnData.MoveAngle })
	end
	if spawnData.AllowFlip and CoinFlip() then
		FlipHorizontal({ Id = obstacleId })
	end

	return obstacleId
end

function AccelerateRiverObstacle(obstacleId, accelerationRate)
	while IsAlive({ Id = obstacleId }) do
		ApplyForce({ Id = obstacleId, Speed = accelerationRate, Angle = 205 })
		wait(1/accelerationRate)
	end
end

function SetAnimationState( source, args )
	SetAnimation({ DestinationId = source.ObjectId, Name = args.Animation })
	CurrentRun.AnimationState[source.ObjectId] = args.Animation
end