
OnDestroyAny{ "_PlayerUnit",
	function( triggerArgs )
		local killer = triggerArgs.KillerTable
		local victim = triggerArgs.VictimTable
		local currentRun = CurrentRun
		local killingUnitWeapon = triggerArgs.name
		local killingUnitId = triggerArgs.KillerId
		local killingUnitName = GetName({ Id = killingUnitId })
		local enemyData = EnemyData[killingUnitName]

		thread( CheckOnDeathPowers, victim, killer, killingUnitWeapon)

		killTaggedThreads( RoomThreadName )
		killWaitUntilThreads( "RequiredKillEnemyKilled" )
		killWaitUntilThreads( "AllRequiredKillEnemiesDead" )

		EndAmbience( 0.5 )
		EndMusic( MusicId, MusicName, 0.0 )

		if killer == nil then
			killer = {}
			killer.Name = killingUnitName
			killer.ObjectId = killingUnitId
		end
		HandleDeath( currentRun, killer, killingUnitWeapon )
	end
}

function HandleDeath( currentRun, killer, killingUnitWeapon )

	if GetConfigOptionValue({ Name = "EditingMode" }) then
		SetAnimation({ Name = "ZagreusDeadStartBlood", DestinationId = currentRun.Hero.ObjectId })
		return
	end

	ClearHealthShroud()
	CurrentRun.Hero.HandlingDeath = true
	CurrentRun.Hero.IsDead = true

	if not CurrentRun.CurrentRoom.CheckpointInvalidated then
		CurrentRun.CurrentRoom.CheckpointInvalidated = true
		SetConfigOption({ Name = "ValidCheckpoint", Value = false })
		SaveProfile({ ShowSaveSpinner = false })
	end

	DeathPresentation( currentRun, killer, killingUnitWeapon )

	currentRun.CurrentRoom.EndingHealth = GetLifeProperty({ Id = currentRun.Hero.ObjectId, Property = "Health" })
	currentRun.EndingMoney = currentRun.Money
	table.insert( currentRun.RoomHistory, currentRun.CurrentRoom )
	UpdateRunHistoryCache( currentRun, currentRun.CurrentRoom )

	local maxMoney = GetTotalHeroTraitValue( "RetainedMoneyOnDeath" )
	currentRun.Money = math.min( currentRun.Money, maxMoney )

	ZeroSuperMeter()
	ClearObjectives()
	ActiveScreens = {}

	CurrentRun.Hero.HandlingDeath = false
	local currentRoom = currentRun.CurrentRoom
	local deathMap = "DeathArea"
	GameState.LocationName = "Location_Home"
	RandomSetNextInitSeed()
	SaveCheckpoint({ StartNextMap = deathMap, DevSaveName = CreateDevSaveName( currentRun, { StartNextMap = deathMap } ) })
	ClearUpgrades()

	SetConfigOption({ Name = "FlipMapThings", Value = false })

	local runNumber = (GetCompletedRuns()+1)
	local runDepth = GetRunDepth( currentRun )

	PostRoomAnalytics()
	GameplayEvent({ EventId = "Meta:Time:"..currentRun.CurrentRoom.Name, Value = _worldTime - currentRun.CurrentRoom.StartTime })

	GameplayEvent({ EventId = "KilledBy:"..tostring(killer.Name)..":"..tostring(killingUnitWeapon) })
	GameplayEvent({ EventId = "Meta:Run", Value = runNumber })
	GameplayEvent({ EventId = "Meta:Depth", Value = runDepth })

	local totalMetaPoints = GetTotalAccumulatedMetaPoints()
	GameplayEvent({ EventId = "Meta:PointsTotal", Value = totalMetaPoints })
	GameplayEvent({ EventId = "Meta:PointsSpent", Value = totalMetaPoints - GameState.MetaPoints })
	GameplayEvent({ EventId = "Meta:MoneyCollected", Value = currentRun.EndingMoney + currentRun.MoneySpent })
	GameplayEvent({ EventId = "Meta:MoneySpent", Value = currentRun.MoneySpent })

	local currentArea = currentRun.CurrentRoom.RoomSetName
	ProgressionFail({ Progression1 = currentArea, Progression2 = currentRoom.Name, Score = runDepth })

	LoadMap({ Name = deathMap })
end

OnAnyLoad{ "DeathArea",
	function( triggerArgs )

		if GameState == nil then
			StartNewGame()
			CurrentRun.Hero.IsDead = true
		end

		DeathAreaStartTime = _worldTime
		if CurrentDeathAreaRoom ~= nil and CurrentDeathAreaRoom.Name == "DeathAreaBedroom" then
			DeathAreaRoomTransition( nil, { Name = "DeathArea" } )
		else
			StartDeathLoop( CurrentRun )
		end

	end
}

OnAnyLoad{ "DeathAreaBedroom",
	function( triggerArgs )

		if GameState == nil then
			StartNewGame()
			CurrentRun.Hero.IsDead = true
		end

		DeathAreaStartTime = _worldTime
		DeathAreaRoomTransition( nil, { Name = "DeathAreaBedroom" } )

	end
}

OnAnyLoad{ "RoomPreRun",
	function( triggerArgs )

		if GameState == nil then
			StartNewGame()
			CurrentRun.Hero.IsDead = true
		end

		DeathAreaStartTime = _worldTime
		DeathAreaRoomTransition( nil, { Name = "RoomPreRun" } )
	end
}

function StartDeathLoop( currentRun )

	DisableCombatControls()

	currentRun.BlockDeathAreaTransitions = true
	DeathAreaRoomTransition( nil, { Name = "DeathArea", SkipShowUI = true, } )
	StartDeathLoopPresentation( currentRun )

	local notifyName = "ReattachCameraOnInput"
	NotifyOnPlayerInput({ Notify = notifyName })
	waitUntil( notifyName )
	PanCamera({ Id = currentRun.Hero.ObjectId, Duration = 2.0, FromCurrentLocation = true, })

	EnableCombatControls()
	ShowCombatUI()
end

function SetupDeathArea( currentRun )

	StartRoomPreLoadBinks( currentRun )
	RunEvents( CurrentDeathAreaRoom )
	AssignObstacles( CurrentDeathAreaRoom )
	CheckInspectPoints( currentRun, CurrentDeathAreaRoom )
	StartTriggers( CurrentDeathAreaRoom, CurrentDeathAreaRoom.DistanceTriggers )

	if CurrentDeathAreaRoom.RemoveDashFireFx then
		SetWeaponProperty({ WeaponName = "RushWeapon", DestinationId = CurrentRun.Hero.ObjectId, Property = "UnblockedBlinkFx", Value = "null", ValueChangeType = "Absolute" })
	end

end

function DeathAreaSwitchRoom( source, args )

	NextHeroStartPoint = args.HeroStartPoint
	NextHeroEndPoint = args.HeroEndPoint
	LeaveDeathAreaRoomPresentation( CurrentRun, source.ObjectId )
	killTaggedThreads( RoomThreadName )

	if not GameState.Flags.InFlashback then
		SaveCheckpoint({ StartNextMap = args.Name, DevSaveName = CreateDevSaveName( CurrentRun, { StartNextMap = args.Name } ) })
	end
	SetSoundSource({ Id = AmbientMusicId }) -- Remove until new source is created in the next room

	GameplayEvent({ EventId = "Meta:Time:"..CurrentDeathAreaRoom.Name, Value = _worldTime - DeathAreaStartTime })
	LoadMap({ Name = args.Name })
end

function DeathAreaRoomTransition( source, args )

	AddInputBlock({ Name = "DeathAreaTransition" })
	CurrentDeathAreaRoom = DeathLoopData[args.Name]

	local currentRun = CurrentRun
	SetupHeroObject( currentRun )

	FadeOut({ Color = Color.Black, Duration = 0 })
	if CurrentDeathAreaRoom.CameraZoomWeights ~= nil then
		for id, weight in pairs( CurrentDeathAreaRoom.CameraZoomWeights ) do
			SetCameraZoomWeight({ Id = id, Weight = weight, ZoomSpeed = 1.0 })
		end
	end
	AdjustZoom({ Fraction = CurrentDeathAreaRoom.ZoomFraction or 1.0 })
	LockCamera({ Ids = { currentRun.Hero.ObjectId } })
	SwitchActiveUnit({ Id = currentRun.Hero.ObjectId })

	SetSoundCueValue({ Id = AmbientMusicId, Names = { "LowPass" }, Value = CurrentDeathAreaRoom.AmbientMusicLowPass, Duration = 0.5 })
	SetVolume({ Id = AmbientMusicId, Value = CurrentDeathAreaRoom.AmbientMusicVolume, Duration = 0.5 })

	local musicTargetIds = GetIdsByType({ Name = "NPC_Orpheus_01" })
	if IsEmpty( musicTargetIds ) then
		musicTargetIds = GetIdsByType({ Name = "HeroStart" })
	end
	SetSoundSource({ Id = AmbientMusicId, DestinationIds = musicTargetIds })

	ClearObjectives()
	RunUnthreadedEvents( CurrentDeathAreaRoom.StartUnthreadedEvents, CurrentDeathAreaRoom )

	if currentRun.BlockDeathAreaTransitions then
		currentRun.BlockDeathAreaTransitions = false
	else
		StartRoomPresentation( currentRun, CurrentDeathAreaRoom )
		thread( PlayVoiceLines, CurrentDeathAreaRoom.EnteredVoiceLines )
		FadeIn({ Duration = 0.5 })
	end

	SetupDeathArea( currentRun )

	RemoveInputBlock({ Name = "DeathAreaTransition" })

	if CurrentDeathAreaRoom.CheckObjectives ~= nil then
		for k, objectiveName in pairs( CurrentDeathAreaRoom.CheckObjectives ) do
			CheckObjectiveSet( objectiveName )
		end
	end

	if not args.SkipShowUI then
		ShowCombatUI()
	end

	CheckAutoObjectiveSets(currentRun, "RoomStart")
end

function UnlockDeathAreaInteractbles()

	local shopIds = { 50056 }
	local fateIds = { 50057 }

	if GetCompletedRuns() >= 2 then
		Activate({ Ids = shopIds })
	end

	if GetCompletedRuns() >= 4 then
		Activate({ Ids = fateIds })
	end

end

function StartOver()

	AddInputBlock({ Name = "StartOver" })

	PostRoomAnalytics()
	GameplayEvent({ EventId = "Meta:Time:"..CurrentDeathAreaRoom.Name, Value = _worldTime - DeathAreaStartTime })

	local currentRun = CurrentRun
	EndRun( currentRun )
	CurrentDeathAreaRoom = nil
	currentRun = StartNewRun( currentRun )
	StopSound({ Id = AmbientMusicId, Duration = 1.0 })
	AmbientMusicId = nil
	AmbientTrackName = nil
	ClearObjectives()
	killTaggedThreads( RoomThreadName )

	SetConfigOption({ Name = "FlipMapThings", Value = false })

	StartNewRunPresentation( currentRun )
	RemoveInputBlock({ Name = "StartOver" })

	-- TODO(Design) Should there be a checkpoint at the start of RoomOpening?
	--RandomSetNextInitSeed()
	--SaveCheckpoint({ StartNextMap = currentRun.CurrentRoom.Name, DevSaveName = CreateDevSaveName( currentRun ) })

	LoadMap({ Name = currentRun.CurrentRoom.Name })

end

function FlashbackLeftBedroom()
	AdvanceFlashback()
	SetCameraClamp({ Ids = { 391571, 391553, } })
	CreateCameraWalls({ })
end

function CheckGiftObjective()
	wait(1.5)
	if GameState.GiftPoints > 0 then
		CheckObjectiveSet("GiftPrompt")
	end
end

function SpawnSkelly()

	GameState.Flags.SkellyUnlocked = true
	wait(3.0)
	ActivatePrePlaced( nil, { LegalTypes = { "TrainingMelee" } } )
	wait(4.2)
	CheckConversations()

end