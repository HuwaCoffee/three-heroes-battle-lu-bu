function StartRoomPresentation( currentRun, currentRoom, metaPointsAwarded )
	ZeroMouseTether( "StartRoomPresentation" )
	local prevRoom = GetPreviousRoom( currentRun )
	if prevRoom ~= nil and prevRoom.Flyers ~= nil then
		StopFlyers({ Name = prevRoom.Flyers })
	end
	if currentRoom.Flyers then
		StartFlyers({ Name = currentRoom.Flyers, DrawInFrontOfGroupName = "Default" })
	end

	SetConfigOption({ Name = "FullscreenEffectGroup", Value = currentRoom.FullscreenEffectGroup or "Vignette" })

	GatherRoomPresentationObjects( currentRun, currentRoom )

	if currentRoom.CameraZoomWeights ~= nil then
		for id, weight in pairs( currentRoom.CameraZoomWeights ) do
			SetCameraZoomWeight({ Id = id, Weight = weight, ZoomSpeed = 1.0 })
		end
	end
	if currentRoom.ZoomFraction then
		AdjustZoom({ Fraction = currentRoom.ZoomFraction })
	else
		AdjustZoom({ Fraction = 1.0 })
	end

	local roomIntroSequenceDuration = currentRoom.IntroSequenceDuration or 0.8
	local cameraClamps = GetIdsByType({ Name = "CameraClamp" })
	DebugAssert({ Condition = #cameraClamps ~= 1, Text = "Exactly one camera clamp on a map is non-sensical" })
	SetCameraClamp({ Ids = cameraClamps, SoftClamp = currentRoom.SoftClamp })

	if currentRoom.CameraStartPoint ~= nil and currentRoom.CameraStartPoint > 0 then
		LockCamera({ Id = currentRoom.CameraStartPoint, Duration = 0 })
	else
		LockCamera({ Id = currentRun.Hero.ObjectId })
	end
	if currentRoom.HeroStartPoint ~= nil then
		Teleport({ Id = currentRun.Hero.ObjectId, DestinationId = currentRoom.HeroStartPoint })
	end

	thread( StartRoomAmbience, currentRun, currentRoom )
	thread( StartRoomMusic, currentRun, currentRoom )

	local roomEntranceFunctionName = currentRoom.EntranceFunctionName or "RoomEntranceStandard"
	if prevRoom ~= nil and prevRoom.NextRoomEntranceFunctionName ~= nil then
		roomEntranceFunctionName = prevRoom.NextRoomEntranceFunctionName
	end
	local entranceFunction = _G[roomEntranceFunctionName]
	entranceFunction( currentRun, currentRoom )

	if metaPointsAwarded ~= nil and metaPointsAwarded > 0 then
		MetaPointRoomRewardPresentation(metaPointsAwarded)
	end

	TeleportCursor({ OffsetX = ScreenCenterX, OffsetY = ScreenCenterY })

	if not currentRoom.BlockCameraReattach then
		thread( ReattachCameraOnInput, currentRun )
	else
		UnzeroMouseTether( "StartRoomPresentation" )
	end

end

function RestoreUnlockRoomExitsPresentation( currentRun, currentRoom )
	ZeroMouseTether( "StartRoomPresentation" )

	if currentRoom.Flyers then
		StartFlyers({ Name = currentRoom.Flyers, DrawInFrontOfGroupName = "Default" })
	end

	GatherRoomPresentationObjects( currentRun, currentRoom )

	if currentRoom.CameraZoomWeights ~= nil then
		for id, weight in pairs( currentRoom.CameraZoomWeights ) do
			SetCameraZoomWeight({ Id = id, Weight = weight, ZoomSpeed = 1.0 })
		end
	end
	if currentRoom.ZoomFraction then
		AdjustZoom({ Fraction = currentRoom.ZoomFraction })
	else
		AdjustZoom({ Fraction = 1.0 })
	end

	local roomIntroSequenceDuration = currentRoom.IntroSequenceDuration or 0.8
	local cameraClamps = GetIdsByType({ Name = "CameraClamp" })
	DebugAssert({ Condition = #cameraClamps ~= 1, Text = "Exactly one camera clamp on a map is non-sensical" })
	SetCameraClamp({ Ids = cameraClamps, SoftClamp = currentRoom.SoftClamp })

	LockCamera({ Id = currentRun.Hero.ObjectId })

	--thread( StartRoomAmbience, currentRun, currentRoom )
	--thread( StartRoomMusic, currentRun, currentRoom )

	TeleportCursor({ OffsetX = ScreenCenterX, OffsetY = ScreenCenterY })

	UnzeroMouseTether( "StartRoomPresentation" )

	wait(0.2) -- Let camera transitions finish before fade in
	FadeIn({ Duration = 0.5 })

end

function RoomEntranceOpening( currentRun, currentRoom )
	PlaySound({ Name = "/Leftovers/World Sounds/MapZoomInShortHigh" })
	WindowDropEntrance( currentRun, currentRoom )
end

function WindowDropEntrance( currentRun, currentRoom )

	ZeroMouseTether( "RoomEntranceOpening" )
	wait(0.03)

	FadeIn({ Duration = 1.0 })
	SetAlpha({ Id = currentRun.Hero.ObjectId, Fraction = 0 })

	if( currentRun.Hero.AttachedLightId ~= nil ) then
		SetAlpha({ Id = currentRun.Hero.AttachedLightId, Fraction = 0 })
	end
	FullScreenFadeInAnimation()
	if currentRoom.HeroEndPoint ~= nil then
		thread( DropHeroToRoomPosition, currentRun.Hero.ObjectId, currentRun.Hero.AttachedLightId, currentRoom.HeroEndPoint, true, 1, 1.8, 50 )
	end
	AdjustZoom({ Fraction = 0.5, LerpTime = 0.02 })
	LockCamera({ Id = currentRun.Hero.ObjectId, Duration = 0.0, OffsetX = 0 })
	wait(0.02)
	AdjustZoom({ Fraction = currentRun.CurrentRoom.ZoomFraction or 0.75, LerpTime = 8.0 })
	wait(1.2)
	thread( PlayVoiceLines, currentRoom.EnterVoiceLines )
	thread( PlayVoiceLines, GlobalVoiceLines[currentRoom.EnterGlobalVoiceLines], true )
	wait(1.28)
	thread( CheckPerfectLanding )
	wait(1.22)
	UnzeroMouseTether( "RoomEntranceOpening" )
end

function CheckPerfectLanding()
	DebugPrint({ Text = "Perfect Landing Window" })
	local notifyName = "PerfectLandingInput"

	NotifyOnControlPressed({ Names = { "Rush", "Attack1", "Attack2", "Attack3" }, Notify = notifyName, Timeout = 0.14 })
	waitUntil( notifyName )
	if _eventTimeoutRecord[notifyName] then
		DebugPrint({ Text = "Perfect Landing Window Closed" })
	else
		thread( PerfectLandingFeedback )
	end
end

function PerfectLandingFeedback()
	DebugPrint({ Text = "Perfect Landing Hit" })
	SetThingProperty({ DestinationId = CurrentRun.Hero.ObjectId, Property = "TouchdownGraphic", Value = "ZagreusLanding", ValueChangeType = "ABSOLUTE" })
	thread( SendBats, { MinBats = 10, MaxBats = 20, StartX = 0, StartY = 500, MinAngle = 115, MaxAngle = 75, MinSpeed = 1200, MaxSpeed = 2200, MinInterval = 0.02, MaxInterval = 0.04, } )
	thread( InCombatText, CurrentRun.Hero.ObjectId, "PerfectLanding", 1 )
	wait(5.0)
	SetThingProperty({ DestinationId = CurrentRun.Hero.ObjectId, Property = "TouchdownGraphic", Value = "ZagreusDash", ValueChangeType = "ABSOLUTE" })
end


function DropHeroToRoomPosition( heroId, lightId, heroDestination, disableCollision, dropDelay, landDelay, speedAdjustment )
	AddInputBlock({ Name = "MoveHeroToRoomPosition" })
	wait( dropDelay )
	SetThingProperty({ DestinationId = CurrentRun.Hero.ObjectId, Property = "SuppressSounds", Value = true, DataValue = false })
	if disableCollision then
		SetUnitProperty({ DestinationId = heroId, Property = "CollideWithObstacles", Value = false })
	end
	if speedAdjustment then
		SetUnitProperty({ DestinationId = heroId, Property = "Speed", Value = speedAdjustment })
	end
	SetAlpha({ Id = heroId, Fraction = 1.0 })
	if( lightId ~= nil ) then
		SetAlpha({ Id = lightId, Fraction = 1.0 })
	end
	SetAnimation({ Name = "ZagreusOnHit", DestinationId = heroId })
	AdjustZLocation({ Id = heroId, Distance = 1500, Duration = 0 })
	wait(0.02)
	AdjustZLocation({ Id = heroId, Distance = 1500, Duration = 1.0 })
	Move({ Id = heroId, DestinationId = heroDestination, Mode = "Precise" })
	PlaySound({ Name = "/SFX/Player Sounds/ZagreusWhooshDropIn", Id = heroId, Delay = 0.5 })
	thread( DustLanding, 1.62 )
	wait( landDelay )
	Stop({ Id = heroId })
	SetThingProperty({ DestinationId = CurrentRun.Hero.ObjectId, Property = "SuppressSounds", Value = false, DataValue = false })
	if disableCollision then
		SetUnitProperty({ DestinationId = heroId, Property = "CollideWithObstacles", Value = true })
	end
	if speedAdjustment then
		SetUnitProperty({ DestinationId = heroId, Property = "Speed", Value = 540 })
	end
	thread( DoRumble, { { ScreenPreWait = 0.02, LeftFraction = 0.2, Duration = 0.15 }, } )
	RemoveInputBlock({ Name = "MoveHeroToRoomPosition" })
end

function AsphodelEnterRoomPresentation(currentRun, currentRoom)
	local roomIntroSequenceDuration = currentRoom.IntroSequenceDuration or RoomData.BaseRoom.IntroSequenceDuration or 0.8
	local boatIds = GetClosest({ Id = currentRun.Hero.ObjectId, DestinationIds = GetIdsByType({ Name = "AsphodelTerrainTomb03" }), Distance = 600 })

	AddInputBlock({ Name = "EnterRoomPresentation" })
	SetPlayerInvulnerable( "EnterRoomPresentation" )
	FadeIn({ Duration = 0.0 })
	FullScreenFadeInAnimation()
	if currentRoom.CameraEndPoint ~= nil then
		PanCamera({ Id = currentRoom.CameraEndPoint, Duration = roomIntroSequenceDuration })
	end

	local heroStartPointId = GetClosest({ Id = currentRun.Hero.ObjectId, DestinationIds = GetIdsByType({ Name = "HeroStart" }), Distance = 500 })
	local raftMovePoint = GetClosest({ Id = currentRun.Hero.ObjectId, DestinationIds = GetIdsByType({ Name = "BoatMovePoint" }), Distance = 500 })
	AngleTowardTarget({ Id = currentRun.Hero.ObjectId, DestinationId = raftMovePoint })
	Attach({ Id = currentRun.Hero.ObjectId, DestinationId = heroStartPointId })
	Move({ Id = heroStartPointId, DestinationId = raftMovePoint, Duration = 1.0 })
	Shake({ Id = raftMovePoint, Distance = 2, Speed = 100, Duration = 0.3 })
	wait(0.9)
	StopSound({ Id = AsphodelBoatSoundId, Duration = 0.2 })
	-- CreateAnimation({ Name = "TrapsDartPadPressedSmoke", DestinationId = boatIds, Group = "FX_Standing_Top" })
	AsphodelBoatSoundId = nil
	PlaySound({ Name = "/Leftovers/World Sounds/CaravanWaterBuck2", Id = raftMovePoint })
	PlaySound({ Name = "/SFX/PillarDestroyed", Id = raftMovePoint })
	Shake({ Id = boatIds, Distance = 2, Speed = 300, Duration = 0.35 })
	rumbleParams = { { ScreenPreWait = 0.02, Fraction = 0.15, Duration = 0.3 }, }
	thread( DoRumble, rumbleParams )
	--Shake({ Id = currentRun.Hero.ObjectIds, Distance = 1, Speed = 200, Duration = 0.35 })
	Unattach({ Id = currentRun.Hero.ObjectId, DestinationId = heroStartPointId })

	wait(0.03)

	if currentRoom.HeroEndPoint ~= nil then
		thread( MoveHeroToRoomPosition, currentRun.Hero.ObjectId, currentRoom.HeroEndPoint, true )
	end

	wait(0.03)

	thread( PlayVoiceLines, currentRoom.EnterVoiceLines, true )
	thread( PlayVoiceLines, GlobalVoiceLines[currentRoom.EnterGlobalVoiceLines], true )
	wait( roomIntroSequenceDuration )
	LockCamera({ Id = currentRun.Hero.ObjectId, Duration = 2.0 })

	RemoveInputBlock({ Name = "EnterRoomPresentation" })
	SetPlayerVulnerable( "EnterRoomPresentation" )
end

function AsphodelLeaveRoomPresentation( currentRun, exitDoorId )

	AddInputBlock({ Name = "LeaveRoomPresentation" })
	SetPlayerInvulnerable( "LeaveRoomPresentation" )
	HideCombatUI()

	local door = OfferedExitDoors[exitDoorId]
	local boatIds = GetClosest({ Id = currentRun.Hero.ObjectId, DestinationIds = GetIdsByType({ Name = "AsphodelTerrainTomb03" }), Distance = 600 })
	local doorObjectId = GetClosest({ Id = currentRun.Hero.ObjectId, DestinationIds = GetIdsByType({ Name = "AsphodelExitDoor" }), Distance = 600 })

	DestroyTextBox({ Id = exitDoorId })
	if door.DoorIconId ~= nil then
		Destroy({ Id = door.DoorIconId })
		RemoveFromGroup({ Name = "Standing", Id =  door.DoorIconFront })
		AddToGroup({ Name = "FX_Standing", Id = door.DoorIconFront, DrawGroup = true })
		SetAnimation({ Name = "RoomRewardShatter", DestinationId = door.DoorIconFront, Scale = 1 })
		SetAlpha({ Id = doorObjectId, Fraction = 0.0, Duration = 1.0 })
	end
	if currentRun.CurrentRoom.ExitDoorOpenAnimation ~= nil then
		SetAnimation({ DestinationId = exitDoorId, Name = currentRun.CurrentRoom.ExitDoorOpenAnimation })
	end

	Shake({ Id = boatIds, Distance = 2, Speed = 200, Duration = 0.35 })
	--Flash({ Id = boatIds, Speed = 1, MinFraction = 0, MaxFraction = 0.5, Color = Color.Orange, Duration = 0.35, ExpireAfterCycle = true })

	thread( PlayVoiceLines, GlobalVoiceLines.ExitedAsphodelRoomVoiceLines, true )
	wait( 0.5 )

	local heroExitPointId = GetClosest({ Id = currentRun.Hero.ObjectId, DestinationIds = GetIdsByType({ Name = "HeroExit" }), Distance = 600 })

	MoveHeroToRoomPosition( currentRun.Hero.ObjectId, heroExitPointId, true )
	local raftMovePoint = GetClosest({ Id = currentRun.Hero.ObjectId, DestinationIds = GetIdsByType({ Name = "BoatMovePoint" }), Distance = 500 })
	-- CreateAnimation({ Name = "TrapsDartPadPressedSmoke", DestinationId = boatIds, Group = "FX_Standing_Top" })
	Attach({ Id = currentRun.Hero.ObjectId, DestinationId = heroExitPointId })
	Move({ Id = heroExitPointId, DestinationId = raftMovePoint, Duration = 2.0, EaseIn = 0.4 })
	Shake({ Id = raftMovePoint, Distance = 4, Speed = 100, Duration = 3 })
	PlaySound({ Name = "/Leftovers/World Sounds/CaravanWaterTransform", Id = currentRun.Hero.ObjectId })
	AsphodelBoatSoundId = PlaySound({ Name = "/Leftovers/World Sounds/CaravanRiverFording" })

	if heroExitPointId > 0 then
		local angleToExit = GetAngleBetween({ Id = exitDoorId, DestinationId = raftMovePoint })
		if angleToExit < 90 or angleToExit > 270 then
			currentRun.CurrentRoom.ExitDirection = "Right"
		else
			currentRun.CurrentRoom.ExitDirection = "Left"
		end

		PanCamera({ Id = heroExitPointId, Duration = 10.0 })
		SetUnitProperty({ DestinationId = currentRun.Hero.ObjectId, Property = "CollideWithObstacles", Value = false })
		thread( MoveHeroToRoomPosition, currentRun.Hero.ObjectId, heroExitPointId )
	end

	LeaveRoomAudio( currentRun, exitDoorId )

	wait(0.2)

	if currentRun.CurrentRoom.ExitDoorCloseAnimation ~= nil then
		SetAnimation({ DestinationId = exitDoorId, Name = currentRun.CurrentRoom.ExitDoorCloseAnimation })
	end

	wait(0.2)

	FullScreenFadeOutAnimation()
	ShowInterMapComponents()

	AllowShout = false

	RemoveInputBlock({ Name = "LeaveRoomPresentation" })
	SetPlayerVulnerable( "LeaveRoomPresentation" )
end

function HeroElevator( heroId, heroDestination, disableCollision )
	AddInputBlock({ Name = "MoveHeroToRoomPosition" })
	SetUnitProperty({ DestinationId = heroId, Property = "CollideWithObstacles", Value = false })
	SetAnimation({ Name = "ZagreusOnHit", DestinationId = heroId })
	AdjustZLocation({ Id = heroId, Distance = 1500, Duration = 2.0 })
	PlaySound({ Name = "/Leftovers/World Sounds/CaravanFallWhoosh", Id = heroId, Delay = 0.5 })
	RemoveInputBlock({ Name = "MoveHeroToRoomPosition" })
end

function DustLanding( dustDelay )
	wait( dustDelay )
	CreateAnimation({ Name = "DustPuffALarge", DestinationId = CurrentRun.Hero.ObjectId })
	--PlaySound({ Name = "/SFX/PillarBoulderDestroyedSmall", Id = heroId })
	--PlaySound({ Name = "/Leftovers/SFX/CurLand", Id = heroId })
end

function RoomEntranceStandard( currentRun, currentRoom )
	local roomIntroSequenceDuration = currentRoom.IntroSequenceDuration or RoomData.BaseRoom.IntroSequenceDuration or 0.0
	wait(0.03)

	FadeIn({ Duration = 0.0 })
	FullScreenFadeInAnimation()
	FlashbackPresentation()
	if currentRoom.HeroEndPoint ~= nil then
		thread( MoveHeroToRoomPosition, currentRun.Hero.ObjectId, currentRoom.HeroEndPoint, true )
	end
	if currentRoom.CameraEndPoint ~= nil then
		PanCamera({ Id = currentRoom.CameraEndPoint, Duration = roomIntroSequenceDuration })
	end

	wait(0.03)

	thread( PlayVoiceLines, currentRoom.EnterVoiceLines, true )
	thread( PlayVoiceLines, GlobalVoiceLines[currentRoom.EnterGlobalVoiceLines], true )
	wait( roomIntroSequenceDuration )
	LockCamera({ Id = currentRun.Hero.ObjectId, Duration = 2.0 })

end

function RoomEntranceBoss( currentRun, currentRoom )
	local roomIntroSequenceDuration = currentRoom.IntroSequenceDuration or RoomData.BaseRoom.IntroSequenceDuration or 0.0
	wait(0.03)

	FadeIn({ Duration = 0.0 })
	FullScreenFadeInAnimation()
	if currentRoom.HeroEndPoint ~= nil then
		thread( MoveHeroToRoomPosition, currentRun.Hero.ObjectId, currentRoom.HeroEndPoint, true )
	end
	if currentRoom.CameraEndPoint ~= nil then
		PanCamera({ Id = currentRoom.CameraEndPoint, Duration = roomIntroSequenceDuration })
	end

	wait(0.03)

	thread( PlayVoiceLines, currentRoom.EnterVoiceLines, true )
	thread( PlayVoiceLines, GlobalVoiceLines[currentRoom.EnterGlobalVoiceLines], true )
	wait( roomIntroSequenceDuration )
	--LockCamera({ Id = currentRun.Hero.ObjectId, Duration = 2.0 })

end

function RoomEntranceBossHydra( currentRun, currentRoom )

	local roomIntroSequenceDuration = currentRoom.IntroSequenceDuration or RoomData.BaseRoom.IntroSequenceDuration or 0.8
	local boatIds = GetClosest({ Id = currentRun.Hero.ObjectId, DestinationIds = GetIdsByType({ Name = "AsphodelTerrainTomb03" }), Distance = 600 })

	for k, id in pairs(GetIds({ Name = currentRoom.ExitGroupName })) do
		local offset = CalcOffset(math.rad(-30), -1000)
		Teleport({ Id = id, DestinationId = id, OffsetX = offset.X, OffsetY = offset.Y })
	end

	AddInputBlock({ Name = "EnterRoomPresentation" })
	SetPlayerInvulnerable( "EnterRoomPresentation" )
	FadeIn({ Duration = 0.0 })
	FullScreenFadeInAnimation()
	if currentRoom.CameraEndPoint ~= nil then
		DebugPrint({ Text = roomIntroSequenceDuration })
		PanCamera({ Id = currentRoom.CameraEndPoint, Duration = roomIntroSequenceDuration })
	end

	-- Move hydra into position
	Move({ Id = 480902, DestinationId = 480903, Duration = 1.0 })

	local heroStartPointId = GetClosest({ Id = currentRun.Hero.ObjectId, DestinationIds = GetIdsByType({ Name = "HeroStart" }), Distance = 500 })
	local raftMovePoint = GetClosest({ Id = currentRun.Hero.ObjectId, DestinationIds = GetIdsByType({ Name = "BoatMovePoint" }), Distance = 500 })
	AngleTowardTarget({ Id = currentRun.Hero.ObjectId, DestinationId = raftMovePoint })
	Attach({ Id = currentRun.Hero.ObjectId, DestinationId = heroStartPointId })
	Move({ Id = heroStartPointId, DestinationId = raftMovePoint, Duration = 1.0 })
	Shake({ Id = raftMovePoint, Distance = 2, Speed = 100, Duration = 0.3 })
	wait(0.9)
	StopSound({ Id = AsphodelBoatSoundId, Duration = 0.2 })
	-- CreateAnimation({ Name = "TrapsDartPadPressedSmoke", DestinationId = boatIds, Group = "FX_Standing_Top" })
	AsphodelBoatSoundId = nil
	PlaySound({ Name = "/Leftovers/World Sounds/CaravanWaterBuck2", Id = raftMovePoint })
	PlaySound({ Name = "/SFX/PillarDestroyed", Id = raftMovePoint })
	Shake({ Id = boatIds, Distance = 2, Speed = 300, Duration = 0.35 })
	rumbleParams = { { ScreenPreWait = 0.02, Fraction = 0.15, Duration = 0.3 }, }
	thread( DoRumble, rumbleParams )
	--Shake({ Id = currentRun.Hero.ObjectIds, Distance = 1, Speed = 200, Duration = 0.35 })
	Unattach({ Id = currentRun.Hero.ObjectId, DestinationId = heroStartPointId })

	wait(0.03)

	if currentRoom.HeroEndPoint ~= nil then
		thread( MoveHeroToRoomPosition, currentRun.Hero.ObjectId, currentRoom.HeroEndPoint, true )
	end

	wait(0.03)

	thread( PlayVoiceLines, currentRoom.EnterVoiceLines, true )
	thread( PlayVoiceLines, GlobalVoiceLines[currentRoom.EnterGlobalVoiceLines], true )

	wait (3.5)

	SetAnimation({ DestinationId = 480902, Name = "EnemyHydraRoarPreAttack" })
	PlaySound({ Name = "/SFX/Enemy Sounds/HydraHead/EmoteAlerted", })

	wait( roomIntroSequenceDuration - 3.5 )

	for k, id in pairs(GetIds({ Name = currentRoom.EntranceGroupName })) do
		Destroy({ Id = id })
	end

	RemoveInputBlock({ Name = "EnterRoomPresentation" })
	SetPlayerVulnerable( "EnterRoomPresentation" )

end

function RoomEntrancePortal( currentRun, currentRoom )
	local roomIntroSequenceDuration = currentRoom.IntroSequenceDuration or RoomData.BaseRoom.IntroSequenceDuration or 0.0
	AdjustFullscreenBloom({ Name = "NewType09" })
	wait(0.03)

	if currentRoom.HeroEndPoint ~= nil then
		AngleTowardTarget({ Id = currentRun.Hero.ObjectId, DestinationId = currentRoom.HeroEndPoint })
		Teleport({ Id = currentRun.Hero.ObjectId, DestinationId = currentRoom.HeroEndPoint })
	end
	LockCamera({ Id = currentRun.Hero.ObjectId, Duration = 0 })
	AdjustZLocation({ Id = currentRun.Hero.ObjectId, Distance = 1800, Duration = 0.0 })
	wait(2.0)
	ApplyUpwardForce({ Id = currentRun.Hero.ObjectId, Speed = -100 })
	FadeIn({ Duration = 0.0 })
	FullScreenFadeInAnimation()

	wait(0.3)
	Move({ Id = currentRun.Hero.ObjectId, DestinationId = currentRoom.HeroEndPoint, Mode = "Precise" })

	SetAlpha({ Id = currentRun.Hero.ObjectId, Fraction = 1.0, Duration = 1.0 })
	SetAnimation({ DestinationId = CurrentRun.Hero.ObjectId, Name = currentRoom.EntranceAnimation or RoomData.BaseSecret.EntranceAnimation })
	AdjustFullscreenBloom({ Name = "Off", Duration = 1.0 })

	wait(0.03)

	thread( PlayVoiceLines, currentRoom.EnterVoiceLines, true )
	thread( PlayVoiceLines, GlobalVoiceLines[currentRoom.EnterGlobalVoiceLines], true )

	thread( DisplayLocationText, nil, { Text = currentRoom.LocationText, Delay = 0.65 } )

	wait( roomIntroSequenceDuration )

end

function RoomEntranceBoat( currentRun, currentRoom )
	local roomIntroSequenceDuration = currentRoom.IntroSequenceDuration or RoomData.BaseRoom.IntroSequenceDuration or 0.0
	wait(0.03)

	FadeIn({ Duration = 0.0 })
	FullScreenFadeInAnimation()
	local boatPoints = GetIdsByType({ Name = "BoatPoint"})
	if not IsEmpty(boatPoints) then
		local boatPointId = GetRandomValue(boatPoints)
		AngleTowardTarget({ Id = currentRun.Hero.ObjectId, DestinationId = boatPointId })
		Teleport({ Id = currentRun.Hero.ObjectId, DestinationId = boatPointId })
		LockCamera({ Id = currentRun.Hero.ObjectId, Duration = 0 })
	end

	wait(0.03)

	thread( PlayVoiceLines, currentRoom.EnterVoiceLines, true )
	thread( PlayVoiceLines, GlobalVoiceLines[currentRoom.EnterGlobalVoiceLines], true )
	wait( roomIntroSequenceDuration )
end

function FullScreenFadeInAnimation()
	if ScreenAnchors.Transition ~= nil then
		Destroy({Id = ScreenAnchors.Transition})
	end
	--AdjustFullscreenBloom({ Name = "Blur", Duration = 0 })
	AdjustColorGrading({ Name = "Dusk", Duration = 0 })
	AdjustFullscreenBloom({ Name = "Off", Duration = 1 })
	AdjustColorGrading({ Name = "Off", Duration = 1 })
	ScreenAnchors.Transition = CreateScreenObstacle({Name = "BlankObstacle", X = ScreenCenterX, Y = ScreenCenterY, Group = "Overlay" })
	SetAnimation({ DestinationId = ScreenAnchors.Transition, Name = "RoomTransitionOut"})
end

function FullScreenFadeOutAnimation()
	if ScreenAnchors.Transition ~= nil then
		Destroy({Id = ScreenAnchors.Transition})
	end
	--AdjustFullscreenBloom({ Name = "Blur", Duration = 1 })
	AdjustColorGrading({ Name = "Dusk", Duration = 1 })
	ScreenAnchors.Transition = CreateScreenObstacle({Name = "BlankObstacle", X = ScreenCenterX, Y = ScreenCenterY, Group = "Overlay" })
	SetAnimation({ DestinationId = ScreenAnchors.Transition, Name = "RoomTransitionIn"})
	wait(0.5)
end

function StartRoomMusic( currentRun, currentRoom )

	if currentRoom.IgnoreMusic then
		return
	end

	local musicTrackName = nil
	if currentRoom.MusicRequirements == nil or IsGameStateEligible( currentRun, currentRoom.MusicRequirements ) then
		musicTrackName = currentRoom.Music
	end
	local useRandomStems = true

	local lastRoom = GetPreviousRoom( currentRun )
	if lastRoom ~= nil then
		if lastRoom.NextRoomMusic ~= nil then
			if lastRoom.Encounter.NextRoomMusic then
				musicTrackName = lastRoom.Encounter.NextRoomMusic
			elseif lastRoom.NextRoomMusic then
				musicTrackName = lastRoom.NextRoomMusic
			end
		end
	end
	if currentRoom.StopSecretMusic and SecretMusicId ~= nil then
		StopSecretMusic()
	end

	if musicTrackName ~= nil then
		-- A custom track was requested, don't mix randomly
		useRandomStems = false
	end

	wait( currentRoom.MusicStartDelay )

	local secretMusic = currentRoom.SecretMusic
	if secretMusic == nil and currentRoom.Encounter ~= nil then
		secretMusic = currentRoom.Encounter.SecretMusic
	end
	if currentRoom.ChosenRewardType == "Shop" then
		secretMusic = "/Music/CharonShopTheme"
	end
	if secretMusic ~= nil then
		SecretMusicPlayer( secretMusic )
	else

		if musicTrackName ~= nil then
			MusicPlayer( musicTrackName )
		end

		if useRandomStems then
			thread( RandomStemMixer, currentRoom, MusicId )
		end

		thread( MusicMixer, currentRoom )

	end

	CheckMusicEvents( currentRun, RoomStartMusicEvents )

end

function ReattachCameraOnInput( currentRun )
	local notifyName = "ReattachCameraOnInput"

	NotifyOnPlayerInput({ Notify = notifyName })
	waitUntil( notifyName )
	PanCamera({ Id = currentRun.Hero.ObjectId, Duration = 2.0 })
	UnzeroMouseTether( "StartRoomPresentation" )

end

function MoveHeroToRoomPosition( heroId, heroDestination, disableCollision )
	AddInputBlock({ Name = "MoveHeroToRoomPosition" })
	if disableCollision then
		SetUnitProperty({ DestinationId = heroId, Property = "CollideWithObstacles", Value = false })
	end
	Move({ Id = heroId, DestinationId = heroDestination, Mode = "Precise" })
	local notifyName = "WithinDistance"..heroDestination

	NotifyWithinDistance({ Id = heroId, DestinationId = heroDestination, Distance = 30, Notify = notifyName, Timeout = 5.0 })
	waitUntil( notifyName )
	Stop({ Id = heroId })
	if disableCollision then
		SetUnitProperty({ DestinationId = heroId, Property = "CollideWithObstacles", Value = true })
	end
	RemoveInputBlock({ Name = "MoveHeroToRoomPosition" })
end

function MoveHeroAlongPath( heroId, path, args )

	AddInputBlock({ Name = "MoveHeroToRoomPosition" })
	if args.DisableCollision then
		SetUnitProperty({ DestinationId = heroId, Property = "CollideWithObstacles", Value = false })
	end

	for k, id in ipairs( path ) do
		Move({ Id = heroId, DestinationId = id, OffsetX = args.OffsetX, OffsetY = args.OffsetY, Mode = "Precise" })
		local notifyName = "WithinDistance"..id
		NotifyWithinDistance({ Id = heroId, DestinationId = id, Distance = args.NodeSuccessDistance, Notify = notifyName, Timeout = 5.0 })
		waitUntil( notifyName )
	end

	Stop({ Id = heroId })
	if args.DisableCollision then
		SetUnitProperty({ DestinationId = heroId, Property = "CollideWithObstacles", Value = true })
	end
	RemoveInputBlock({ Name = "MoveHeroToRoomPosition" })
end

function LeaveRoomAudio( currentRun, exitDoorId )
	if currentRun == nil then
		return
	end
	if currentRun.Hero.IsDead then
		return
	end
	if currentRun.CurrentRoom.Encounter.ExitVoiceLines ~= nil then
		thread( PlayVoiceLines, currentRun.CurrentRoom.Encounter.ExitVoiceLines, true )
	elseif currentRun.CurrentRoom.ExitVoiceLines ~= nil then
		thread( PlayVoiceLines, currentRun.CurrentRoom.ExitVoiceLines, true )
	else
		-- VO to be refactored [GK]
		if RandomChance( 0.17 ) then
			thread( PlayVoiceLines, GlobalVoiceLines.GeneralExitVoiceLines, true )

			-- health status lines
			local playerHealth = GetLifeProperty({ Id = currentRun.Hero.ObjectId, Property = "Health" })
			if playerHealth <= 50 then
				thread( PlayVoiceLines, GlobalVoiceLines.HealthStatusPostExitVoiceLines )
			end
		end
	end

	if currentRun.CurrentRoom.EndAmbienceOnExit then
		StopSound({ Id = AmbienceId, Duration = 0.5 })
		AmbienceId = nil
	end
	if currentRun.CurrentRoom.EndMusicOnExit ~= nil then
		EndMusic( MusicId, MusicName, currentRun.CurrentRoom.EndMusicOnExit)
	end
end

function LeaveRoomPresentation( currentRun, exitDoorId )

	local door = OfferedExitDoors[exitDoorId]

	AddInputBlock({ Name = "LeaveRoomPresentation" })
	ToggleControl({ Names = { "AdvancedTooltip", }, Enabled = false })

	HideCombatUI()
	HideAdvancedTooltip()

	if door ~= nil then
		Destroy({ Ids = door.AdditionalIcons })
		door.AdditionalIcons = nil

		if door.DoorIconId ~= nil then
			Destroy({ Id = door.DoorIconId })
			RemoveFromGroup({ Name = "Standing", Id =  door.DoorIconFront })
			AddToGroup({ Name = "FX_Standing", Id = door.DoorIconFront, DrawGroup = true })
			SetAnimation({ Name = "RoomRewardShatter", DestinationId = door.DoorIconFront, Scale = 1 })
		end
		if door.ExitDoorOpenAnimation ~= nil then
			SetAnimation({ DestinationId = exitDoorId, Name = door.ExitDoorOpenAnimation })
			thread( DoRumble, { { ScreenPreWait = 0.02, Fraction = 0.15, Duration = 0.4 }, } )
			wait( 0.5 )
		end
	end

	local heroExitIds = GetIdsByType({ Name = "HeroExit" })
	local heroExitPointId = GetClosest({ Id = currentRun.Hero.ObjectId, DestinationIds = heroExitIds, Distance = 600 })
	if heroExitPointId > 0 then

		local angleToExit = GetAngleBetween({ Id = exitDoorId, DestinationId = heroExitPointId })
		if angleToExit < 90 or angleToExit > 270 then
			currentRun.CurrentRoom.ExitDirection = "Right"
		else
			currentRun.CurrentRoom.ExitDirection = "Left"
		end

		PanCamera({ Id = heroExitPointId, Duration = 10.0 })
		SetUnitProperty({ DestinationId = currentRun.Hero.ObjectId, Property = "CollideWithObstacles", Value = false })
		local args = {}
		args.NodeSuccessDistance = 30
		local exitPath = {}
		if door ~= nil and door.ExitThroughCenter then
			table.insert( exitPath, door.ObjectId )
			args.OffsetX = -15
			args.OffsetY = 20
			if IsHorizontallyFlipped({ Id = door.ObjectId }) then
				args.OffsetX = args.OffsetX * -1
			end
		end
		table.insert( exitPath, heroExitPointId )
		thread( MoveHeroAlongPath, currentRun.Hero.ObjectId, exitPath, args )
	else
		if exitDoorId ~= nil then
			AngleTowardTarget({ Id = currentRun.Hero.ObjectId, DestinationId = exitDoorId })
		end
		SetAlpha({ Id = currentRun.Hero.ObjectId, Fraction = 0, Duration = 1.0 })
		SetAnimation({ DestinationId = CurrentRun.Hero.ObjectId, Name = currentRun.CurrentRoom.ExitAnimation or RoomData.BaseSecret.ExitAnimation })
		CreateAnimation({ DestinationId = CurrentRun.Hero.ObjectId, Name = currentRun.CurrentRoom.ExitVfx or RoomData.BaseSecret.ExitVfx })
	end

	LeaveRoomAudio( currentRun, exitDoorId )

	wait(0.4)

	if door ~= nil and door.ExitDoorCloseAnimation ~= nil then
		SetAnimation({ DestinationId = exitDoorId, Name = door.ExitDoorCloseAnimation })
		thread( DoRumble, { { ScreenPreWait = 0.02, Fraction = 0.15, Duration = 0.2 }, } )
	end

	wait(0.2)

	SetAlpha({ Id = currentRun.Hero.ObjectId, Fraction = 0, Duration = 0.3 })
	FullScreenFadeOutAnimation()
	ShowInterMapComponents()

	AllowShout = false

	RemoveInputBlock({ Name = "LeaveRoomPresentation" })
	ToggleControl({ Names = { "AdvancedTooltip", }, Enabled = true })
end

function LeaveDeathAreaRoomPresentation( currentRun, exitDoorId )

	AddInputBlock({ Name = "LeaveRoomPresentation" })
	ToggleControl({ Names = { "AdvancedTooltip", }, Enabled = false })

	local dashedIntoDoor = false
	if HasEffect({ Id = CurrentRun.Hero.ObjectId, EffectName = "RushWeaponDisableCancelable" }) then
		ClearEffect({ Id = CurrentRun.Hero.ObjectId, Name = "RushWeaponDisableCancelable" })
		dashedIntoDoor = true
	end

	HideCombatUI()
	HideAdvancedTooltip()

	local heroExitIds = GetIdsByType({ Name = "HeroExit" })
	local heroExitPointId = GetClosest({ Id = currentRun.Hero.ObjectId, DestinationIds = heroExitIds, Distance = 600 })
	if heroExitPointId > 0 then

		local angleToExit = GetAngleBetween({ Id = exitDoorId, DestinationId = heroExitPointId })
		if angleToExit < 90 or angleToExit > 270 then
			currentRun.CurrentRoom.ExitDirection = "Right"
		else
			currentRun.CurrentRoom.ExitDirection = "Left"
		end

		PanCamera({ Id = heroExitPointId, Duration = 10.0 })
		SetUnitProperty({ DestinationId = currentRun.Hero.ObjectId, Property = "CollideWithObstacles", Value = false })
		thread( MoveHeroToRoomPosition, currentRun.Hero.ObjectId, heroExitPointId )
	else
		if exitDoorId ~= nil then
			AngleTowardTarget({ Id = currentRun.Hero.ObjectId, DestinationId = exitDoorId })
		end
		SetAlpha({ Id = currentRun.Hero.ObjectId, Fraction = 0, Duration = 1.0 })
	end

	LeaveRoomAudio( currentRun, exitDoorId )

	if not dashedIntoDoor then
		local notifyName = "DashToSkip"
		NotifyOnControlPressed({ Names = { "Rush" }, Notify = notifyName, Timeout = 0.6 })
		waitUntil( notifyName )
		local didSkip = not _eventTimeoutRecord[notifyName]
		if didSkip then
			FireWeaponFromUnit({ Weapon = "RushWeapon", Id = CurrentRun.Hero.ObjectId })
		end
	end

	SetAlpha({ Id = currentRun.Hero.ObjectId, Fraction = 0, Duration = 0.3 })
	FullScreenFadeOutAnimation()
	ShowInterMapComponents()

	RemoveInputBlock({ Name = "LeaveRoomPresentation" })
	ToggleControl({ Names = { "AdvancedTooltip", }, Enabled = true })

end

function PlayerEnterSecretDoorPresentation( secretDoorId )
	SetAnimation({ Name = "ZagreusSecretDoorDive", DestinationId = CurrentRun.Hero.ObjectId })
	thread( DoRumble, { { ScreenPreWait = 0.02, Fraction = 0.15, Duration = 0.7 }, } )
	wait(0.7)
	SetAlpha({ Id = CurrentRun.Hero.ObjectId, Fraction = 0, Duration = 0.13 })
end

function ExitSecretRoomPresentation( currentRun, exitDoorId )

	AddInputBlock({ Name = "LeaveRoomPresentation" })
	HideCombatUI()
	LeaveRoomAudio( currentRun, exitDoorId )
	thread( PlayerEnterSecretDoorPresentation, exitDoorId )
	wait(0.2)
	FullScreenFadeOutAnimation()
	ShowInterMapComponents()

	AllowShout = false

	RemoveInputBlock({ Name = "LeaveRoomPresentation" })

end

function ExitDoorUnlockedPresentation( exitDoor )

	if exitDoor.UnlockedAnimation ~= nil then
		SetAnimation({ Name = exitDoor.UnlockedAnimation, DestinationId = exitDoor.ObjectId })
	end
	wait(0.1)
	thread( PlayVoiceLines, HeroVoiceLines.ExitsUnlockedVoiceLines )

end

function SecretDoorUsedPresentation( secretDoorId, secretDoor )

	FreezePlayerUnit("SecretDoor")
	HideCombatUI()
	AddInputBlock({ Name = "SecretDoorEnter" })

	PlaySound({ Name = "/Leftovers/SFX/GetBall" })
	ZeroMouseTether("SecretDoor")
	PanCamera({ Id = secretDoorId, Duration = 7.0 })
	FocusCamera({ Fraction = 1.05, Duration = 7.0, ZoomType = "Ease" })
	thread( PlayVoiceLines, HeroVoiceLines.SecretUnlockedVoiceLines, true )

	SetAnimation({ DestinationId = secretDoorId, Name = "SecretDoor_Revealed" })
	thread( InCombatText, secretDoorId, "SecretPassageOpened", 1 )
	local notifyName = "SecretDoorEnter"
	Move({ Id = CurrentRun.Hero.ObjectId, DestinationId = secretDoorId, Mode = "Precise" })
	NotifyWithinDistance({ Id = CurrentRun.Hero.ObjectId, DestinationId = secretDoorId, Distance = 15, Notify = notifyName, Timeout = 3 })
	waitUntil( notifyName )
	Stop({ Id = CurrentRun.Hero.ObjectId })
	wait( 1.1 )

	AdjustFullscreenBloom({ Name = "NewType09", Duration = 0.1 })
	-- @refactor Non-presentation tightly integrated into sequence
	SacrificeHealth({ SacrificeHealthMin = secretDoor.HealthCost, SacrificeHealthMax = secretDoor.HealthCost })
	UseableOff({ Id = secretDoorId })
	HideUseButton( secretDoorId, secretDoor )
	wait( 0.2 )

	AdjustFullscreenBloom({ Name = "Off", Duration = 0.3 })
	thread( PlayerEnterSecretDoorPresentation, secretDoorId )
	PlaySound({ Name = "/Leftovers/SFX/PlayerRespawn" })
	wait( 1.0 )

	PlaySound({ Name = "/Leftovers/SFX/FieldReviveSFX" })
	AdjustFullscreenBloom({ Name = "SaturatedLight", Duration = 0.8 })
	UnfreezePlayerUnit("SecretDoor")

	wait( 0.35 )
	RemoveInputBlock({ Name = "SecretDoorEnter" })
	--UnzeroMouseTether("SecretDoor")

end

function BoatUsedPresentation( boatDoorId, boatDoor )
end

function CreateDoorRewardPreview( exitDoor )

	local room = exitDoor.Room

	if exitDoor.HideRewardPreview then
		return
	end

	exitDoor.AdditionalAttractIds = exitDoor.AdditionalAttractIds or {}

	exitDoor.DoorIconId = SpawnObstacle({ Name = "BlankGeoObstacle", Group = "Standing" })
	table.insert( exitDoor.AdditionalAttractIds, exitDoor.DoorIconId )
	local doorIconOffsetZ = CurrentRun.CurrentRoom.ExitDoorIconOffzetZ or 210
	local doorIconOffsetY = CurrentRun.CurrentRoom.ExitDoorIconOffzetY or 30
	Attach({ Id = exitDoor.DoorIconId, DestinationId = exitDoor.ObjectId, OffsetZ = doorIconOffsetZ, OffsetY = doorIconOffsetY, DynamicScaleOffset = true })
	SetThingProperty({ Property = "SortMode", Value = "FromParent", DestinationId = exitDoor.DoorIconId })

	if room.ChosenRewardType == nil then
		SetAnimation({ DestinationId = exitDoor.DoorIconId, Name = "StoryPreview" })
	elseif room.ChosenRewardType == "Boon" and room.ForceLootName then
		if LootData[room.ForceLootName].DoorIcon ~= nil then
			SetAnimation({ DestinationId = exitDoor.DoorIconId, Name = LootData[room.ForceLootName].DoorIcon })
		else
			SetAnimation({ DestinationId = exitDoor.DoorIconId, Name = LootData[room.ForceLootName].Icon })
		end
	elseif room.ChosenRewardType == "Devotion" and room.Encounter.LootAName and room.Encounter.LootBName then
		exitDoor.AdditionalIcons = {}
		local doorAIconId = SpawnObstacle({ Name = "BlankGeoObstacle", Group = "Standing" })
		SetAnimation({ DestinationId = doorAIconId, Name = LootData[ room.Encounter.LootAName].DoorIcon })
		Attach({ Id = doorAIconId, DestinationId = exitDoor.DoorIconId, DynamicScaleOffset = true, OffsetY = 15, OffsetX = 15 })
		table.insert( exitDoor.AdditionalIcons, doorAIconId )
		table.insert( exitDoor.AdditionalAttractIds, doorAIconId )

		local doorBIconId = SpawnObstacle({ Name = "BlankGeoObstacle", Group = "Standing" })
		SetAnimation({ DestinationId = doorBIconId, Name = LootData[ room.Encounter.LootBName].DoorIcon })
		Attach({ Id = doorBIconId, DestinationId = exitDoor.DoorIconId, DynamicScaleOffset = true, OffsetY = -15, OffsetX = -15  })
		table.insert( exitDoor.AdditionalIcons, doorBIconId )
		table.insert( exitDoor.AdditionalAttractIds, doorBIconId )

		CreateDoorElitePreview( exitDoor, { OffsetX = -15 } )
	else
		SetAnimation({ DestinationId = exitDoor.DoorIconId, Name = room.ChosenRewardType.."Preview" })
	end


	exitDoor.DoorIconFront = SpawnObstacle({ Name = "BlankGeoObstacle", Group = "Standing" })
	table.insert( exitDoor.AdditionalAttractIds, exitDoor.DoorIconFront )
	Attach({ Id = exitDoor.DoorIconFront, DestinationId = exitDoor.ObjectId, OffsetZ = doorIconOffsetZ - 2, OffsetY = doorIconOffsetY + 2, DynamicScaleOffset = true })
	SetThingProperty({ Property = "SortMode", Value = "FromParent", DestinationId = exitDoor.DoorIconFront })

	if room.BoonRaritiesOverride ~= nil or room.RewardAmount ~= nil or room.ChosenRewardType == "RoomRewardMetaPointDropHard" or room.ChosenRewardType == "RoomRewardMoneyDropHard" then
		SetAnimation({ Name = "RoomRewardAvailable-Front_Rare", DestinationId = exitDoor.DoorIconFront, Scale = 1 })
		CreateDoorElitePreview( exitDoor )
	else
		SetAnimation({ Name = "RoomRewardAvailable-Front", DestinationId = exitDoor.DoorIconFront, Scale = 1 })
	end

	if IsHorizontallyFlipped({ Id = exitDoor.ObjectId }) then
		FlipHorizontal({ Ids = { exitDoor.DoorIconId, exitDoor.DoorIconFront }})
		FlipHorizontal({ Ids = exitDoor.AdditionalIcons })
	end
end

function CreateDoorElitePreview( exitDoor, args )
	if exitDoor.AdditionalIcons == nil then
		exitDoor.AdditionalIcons = {}
	end

	if args == nil then
		args = {}
	end

	offsetX = args.OffsetX or -10
	offsetY = args.OffsetY or 35

	local doorEliteIconId = SpawnObstacle({ Name = "BlankGeoObstacle", Group = "Standing" })
	SetAnimation({ DestinationId = doorEliteIconId, Name = "RoomElitePreview" })
	Attach({ Id = doorEliteIconId, DestinationId = exitDoor.DoorIconId, DynamicScaleOffset = true, OffsetY = offsetY, OffsetX = offsetX })
	table.insert(exitDoor.AdditionalIcons, doorEliteIconId)
end

function GetDoorTextData( exitDoor )

	local roomName = exitDoor.HelpTextId or exitDoor.Name
	local encounterName = exitDoor.Encounter.HelpTextId or exitDoor.Encounter.Name
	return { RoomName = roomName, EncounterName = encounterName }

end

function GatherRoomPresentationObjects( currentRun, currentRoom )

	if NextHeroStartPoint ~= nil and NextHeroEndPoint ~= nil then
		currentRoom.HeroStartPoint = NextHeroStartPoint
		NextHeroStartPoint = nil
		currentRoom.HeroEndPoint = NextHeroEndPoint
		NextHeroEndPoint = nil
	elseif currentRoom.HeroStartPoint == nil or currentRoom.HeroEndPoint == nil then
		local heroStartIds = GetIdsByType({ Name = "HeroStart" })
		local heroEndIds = GetIdsByType({ Name = "HeroEnd" })
		for k, startId in pairs( heroStartIds ) do
			local endId = GetClosest({ Id = startId, DestinationIds = heroEndIds })
			local entranceDirectation = nil
			local entranceAngle = GetAngleBetween({ Id = startId, DestinationId = endId })
			if entranceAngle < 90 or entranceAngle > 270 then
				entranceDirectation = "Right"
			else
				entranceDirectation = "Left"
			end
			local prevRoom = GetPreviousRoom( currentRun )
			if prevRoom == nil or prevRoom.ExitDirection == nil or prevRoom.ExitDirection == entranceDirectation then
				currentRoom.HeroStartPoint = startId
				currentRoom.HeroEndPoint = endId
				break
			end
		end
	end

	local roomCameraIntroStartIds = GetIdsByType({ Name = "CameraIntroStart" })
	currentRoom.CameraStartPoint = GetClosest({ Id = currentRoom.HeroStartPoint, DestinationIds = roomCameraIntroStartIds })

	local roomCameraIntroEndIds = GetIdsByType({ Name = "CameraIntroEnd" })
	currentRoom.CameraEndPoint = GetClosest({ Id = currentRoom.HeroStartPoint, DestinationIds = roomCameraIntroEndIds })

end

function DisplayHintMessage( text )

	ScreenAnchors.LoadHint = CreateScreenObstacle({ Name = "BlankObstacle", X = ScreenCenterX, Y = ScreenCenterY })

	CreateTextBox({ Id = ScreenAnchors.LoadHint, Text = text, OffsetX = 0, OffsetY = 300,
			Font = "SpectralSCLight", FontSize = 28, ShadowRed = 0.1, ShadowBlue = 0.1, ShadowGreen = 0.1,
			OutlineColor = {0.113, 0.113, 0.113, 1}, OutlineThickness = 5, Color = Color.White,
			ShadowAlpha = 1.0, ShadowBlur = 0, ShadowOffsetY = 2, ShadowOffsetX = 0, Justification = "Center",
			TextSymbolScale = 2.0, Group = "Overlay" })

	PlaySound({ Name = "/Leftovers/Menu Sounds/TextReveal2" })

	wait(4.5)

	ModifyTextBox({ Id = ScreenAnchors.LoadHint, FadeTarget = 0, Duration = 0.3 })
	StopSound({ Id = loopingSoundId, Duration = 0.3 })
end

function SpecialRewardText( args )
	if not args.SpecialText then
		return
	end
	thread( InCombatText, CurrentRun.Hero.ObjectId, args.SpecialText, 0.7 )
end

function DevotionTestPresentation()

	HideCombatUI()
	thread( DisplayLocationText, nil, { Text = "DevotionMessage", Delay = 0.95 } )
	PlaySound({ Name = "/Leftovers/Menu Sounds/TextReveal2" })

	AdjustColorGrading({ Name = "Team11", Duration = 1.0 })
	DevotionSoundId = PlaySound({ Name = "/Leftovers/Menu Sounds/StoryRecapTextAppear" })
	SetVolume({ Id = DevotionSoundId, Value = 0.3 })

	wait(3.5)
	AdjustColorGrading({ Name = "Off", Duration = 2.0 })

	StopSound({ Id = DevotionSoundId, Duration = 2.0 })
	wait(2.0)
	ShowCombatUI()
end

GlobalVoiceLines = GlobalVoiceLines or {}
GlobalVoiceLines.SurvivalEncounterStartVoiceLines =
{
	RandomRemaining = true,
	BreakIfPlayed = true,
	PreLineWait = 0.85,
	NoTarget = true,

	-- You truly are an idiot, aren't you.
	{ Cue = "/VO/Intercom_0057", RequiredFalseEncounters = { "SurvivalTartarus", "SurvivalAsphodel" } },
	-- Don't make me laugh.
	{ Cue = "/VO/Intercom_0060", RequiredFalseEncounters = { "SurvivalTartarus", "SurvivalAsphodel" } },
	-- Do not so much as think about it.
	{ Cue = "/VO/Intercom_0041", RequiredFalseEncounters = { "SurvivalTartarus", "SurvivalAsphodel" } },
	-- I do not think so, boy.
	{ Cue = "/VO/Intercom_0043", RequiredFalseEncounters = { "SurvivalTartarus", "SurvivalAsphodel" } },
	-- Who dares?
	{ Cue = "/VO/Intercom_0096", RequiredFalseEncounters = { "SurvivalTartarus", "SurvivalAsphodel" } },
	-- You dare?
	{ Cue = "/VO/Intercom_0097", RequiredFalseEncounters = { "SurvivalTartarus", "SurvivalAsphodel" } },
	-- Thief!
	{ Cue = "/VO/Intercom_0098", RequiredFalseEncounters = { "SurvivalTartarus", "SurvivalAsphodel" } },
	-- Interloper!
	{ Cue = "/VO/Intercom_0099" },
	-- You shall pay for that!
	{ Cue = "/VO/Intercom_0100", RequiredFalseEncounters = { "SurvivalTartarus", "SurvivalAsphodel" } },
	-- You shall regret this.
	{ Cue = "/VO/Intercom_0101", RequiredFalseEncounters = { "SurvivalTartarus", "SurvivalAsphodel" } },
	-- That is private property.
	{ Cue = "/VO/Intercom_0102", RequiredFalseEncounters = { "SurvivalTartarus", "SurvivalAsphodel" } },
	-- We have an intruder.
	{ Cue = "/VO/Intercom_0103" },
	-- Trespasser!
	{ Cue = "/VO/Intercom_0104" },
	-- Transgressions are not tolerated.
	{ Cue = "/VO/Intercom_0105", RequiredFalseEncounters = { "SurvivalTartarus", "SurvivalAsphodel" } },
	-- Consider this a warning.
	{ Cue = "/VO/Intercom_0106", RequiredFalseEncounters = { "SurvivalTartarus", "SurvivalAsphodel" } },
	-- We have a pest problem.
	{ Cue = "/VO/Intercom_0107" },
	-- Death is inescapable.
	{ Cue = "/VO/Intercom_0226", RequiredEncounters = { "SurvivalTartarus", "SurvivalAsphodel" } },
	-- You cannot escape.
	{ Cue = "/VO/Intercom_0227", RequiredEncounters = { "SurvivalTartarus", "SurvivalAsphodel" } },
	-- That is far enough.
	{ Cue = "/VO/Intercom_0228", RequiredEncounters = { "SurvivalTartarus", "SurvivalAsphodel" } },
	-- Wretches of the Underworld, this is your chance.
	{ Cue = "/VO/Intercom_0229", RequiredEncounters = { "SurvivalTartarus", "SurvivalAsphodel" } },
	-- Come forth, wretches, and stop this meddler.
	{ Cue = "/VO/Intercom_0230" },
	-- Do not presume that you escape my notice, boy.
	{ Cue = "/VO/Intercom_0231", RequiredEncounters = { "SurvivalTartarus", "SurvivalAsphodel" } },
	-- You really think you can get out of here?
	{ Cue = "/VO/Intercom_0232", RequiredEncounters = { "SurvivalTartarus", "SurvivalAsphodel" } },
	-- Let's see if you can live through this.
	{ Cue = "/VO/Intercom_0233", RequiredEncounters = { "SurvivalTartarus", "SurvivalAsphodel" } },
	-- Nobody gets out of here, whether alive or dead.
	{ Cue = "/VO/Intercom_0234", RequiredEncounters = { "SurvivalTartarus", "SurvivalAsphodel" } },
	-- You're out well past your curfew, boy.
	{ Cue = "/VO/Intercom_0235", RequiredEncounters = { "SurvivalTartarus", "SurvivalAsphodel" } },
	-- I've tolerated your impudence for long enough.
	{ Cue = "/VO/Intercom_0236", RequiredEncounters = { "SurvivalTartarus", "SurvivalAsphodel" } },
	-- I see you there.
	{ Cue = "/VO/Intercom_0237", RequiredEncounters = { "SurvivalTartarus", "SurvivalAsphodel" } },
	-- You think you can just walk away from here?
	{ Cue = "/VO/Intercom_0238", RequiredEncounters = { "SurvivalTartarus", "SurvivalAsphodel" } },
	-- If I could spare a minute of your time...
	{ Cue = "/VO/Intercom_0239", RequiredEncounters = { "SurvivalTartarus", "SurvivalAsphodel" } },
	-- Let's see your relatives upon Olympus get you out of this.
	{ Cue = "/VO/Intercom_0231", RequiredEncounters = { "SurvivalTartarus", "SurvivalAsphodel" } },
	-- Allow me, boy, to introduce some of my loyal subjects.
	{ Cue = "/VO/Intercom_0232" },
	-- You're not going anywhere.
	{ Cue = "/VO/Intercom_0232", RequiredEncounters = { "SurvivalTartarus", "SurvivalAsphodel" } },
}

GlobalVoiceLines.SurvivalEncounterSurvivedVoiceLines =
{
	RandomRemaining = true,
	BreakIfPlayed = true,
	PreLineWait = 1.35,
	NoTarget = true,

	-- Enough!
	{ Cue = "/VO/Intercom_0243" },
	-- Worthless wretches.
	{ Cue = "/VO/Intercom_0244" },
	-- Pah, useless.
	{ Cue = "/VO/Intercom_0245" },
	-- Blood and darkness.
	{ Cue = "/VO/Intercom_0246" },
	-- They had their chance.
	{ Cue = "/VO/Intercom_0247" },
	-- I shall deal with you later, then.
	{ Cue = "/VO/Intercom_0248" },
	-- You lived through all of that?
	{ Cue = "/VO/Intercom_0249" },
	-- Who is going to clean all of this up?
	{ Cue = "/VO/Intercom_0250" },
	-- Idiots!
	{ Cue = "/VO/Intercom_0251" },
	-- Worthless!
	{ Cue = "/VO/Intercom_0252" },
	-- Useless!
	{ Cue = "/VO/Intercom_0253" },
	-- Damnable fools.
	{ Cue = "/VO/Intercom_0254" },
	-- It seems I need to look for better help.
	{ Cue = "/VO/Intercom_0255" },
	-- Back to the lowest depths with them.
	{ Cue = "/VO/Intercom_0256" },
	-- Enough, I've better things to do.
	{ Cue = "/VO/Intercom_0257" },
	-- Kkh, you waste my time.
	{ Cue = "/VO/Intercom_0258" },
}

function SurvivalEncounterStartPresentation( eventSource, tollTimes )
	local survivalEncounter = eventSource

	-- used for VO
	GameState.Flags.SurvivalEncounter = true

	AdjustColorGrading({ Name = "Alert", Duration = 0 })
	ScreenAnchors.FullscreenAlertFxAnchor = CreateScreenObstacle({ Name = "BlankObstacle", Group = "Scripting", X = ScreenCenterX, Y = ScreenCenterY })

	local fullscreenAlertDisplacementFx = SpawnObstacle({ Name = "FullscreenAlertDisplace", Group = "FX_Displacement", DestinationId = ScreenAnchors.FullscreenAlertFxAnchor})
	DrawScreenRelative({ Id = fullscreenAlertDisplacementFx })

	local fullscreenAlertColorFx = SpawnObstacle({ Name = "FullscreenAlertColor", Group = "FX_Standing_Top", DestinationId = ScreenAnchors.FullscreenAlertFxAnchor})
	DrawScreenRelative({ Id = fullscreenAlertColorFx })

	PlaySound({ Name = "/Leftovers/World Sounds/ThunderHuge" })
	ShakeScreen({ Speed = 600, Distance = 6, FalloffSpeed = 2000, Duration = 0.3 })

	local hadesOverlay = CreateScreenObstacle({ Name = "rectangle01", X = ScreenCenterX - 420, Y = ScreenCenterY, Group = "Events" })
	SetScale({ Id = hadesOverlay, Fraction = 1 })
	SetAlpha({ Id = hadesOverlay, Fraction = 0.0, Duration = 0 })
	Move({ Id = hadesOverlay, Angle = 270, Speed = 5 })
	SetAnimation({ Name = "HadesOverlay", DestinationId = hadesOverlay })
	SetAlpha({ Id = hadesOverlay, Fraction = 1.0, Duration = 0 })

	wait( 0.4, RoomThreadName )

	thread( PlayVoiceLines, GlobalVoiceLines.SurvivalAboutToStartVoiceLines, true )

	wait( 1.4, RoomThreadName )
	local source = {} -- Dummy source for disembodied voice
	thread( PlayVoiceLines, GlobalVoiceLines.SurvivalEncounterStartVoiceLines, false, source )
	thread( HadesVoicelineBlur )
	for index = 1, tollTimes or 3, 1 do
		SurvivalTollPulse()
	end
	AdjustFullscreenBloom({ Name = "NewType10", Duration = 1.4 })
	PlaySound({ Name = "/SFX/SurvivalChallengeStart" })
	thread( DoRumble, { { ScreenPreWait = 0.02, Fraction = 0.17, Duration = 0.4 }, } )
	if tollTimes == 0 then
		wait( 2.4, RoomThreadName )
	else
		wait( 1.4, RoomThreadName )
	end

	local activeStemTable = { "Guitar", "Bass", "Drums" }
	SetSoundCueValue({ Names = activeStemTable, Id = MusicId, Value = 1, Duration = 0.75 })

	AdjustColorGrading({ Name = "Off", Duration = 0.45 })
	AdjustFullscreenBloom({ Name = "Off", Duration = 0.45 })
	SetAlpha({ Id = fullscreenAlertColorFx, Fraction = 0, Duration = 0.45 })
	SetAlpha({ Id = fullscreenAlertDisplacementFx, Fraction = 0, Duration = 0.45 })
	SetAlpha({ Id = hadesOverlay, Fraction = 0.0, Duration = 1 })
	wait( 1.0, RoomThreadName )
	Delete({ Id = hadesOverlay })
	Delete({ Ids = { fullscreenAlertColorFx, fullscreenAlertDisplacementFx } })
end

function HadesVoicelineBlur( args )
	wait( 0.85, RoomThreadName )
	if args == nil or not args.BlockScreenshake then
		ShakeScreen({ Speed = 900, Distance = 8, FalloffSpeed = 2000, Duration = 1.05 })
	end
	thread( DoRumble, { { ScreenPreWait = 0.02, RightFraction = 0.15, Duration = 1.1 }, } )
	AdjustRadialBlurDistance({ Fraction = 0.4, Duration = 0.2 })
	AdjustRadialBlurStrength({ Fraction = 0.4, Duration = 0.2 })
	wait( 1.3, RoomThreadName )
	AdjustRadialBlurDistance({ Fraction = 0, Duration = 0.2 })
	AdjustRadialBlurStrength({ Fraction = 0, Duration = 0.2 })
end

function SurvivalTollPulse()
	PlaySound({ Name = "/Leftovers/SFX/TeamWipedPulse" })
	ShakeScreen({ Speed = 300, Distance = 3, FalloffSpeed = 2000, Duration = 0.3 })
	AdjustColorGrading({ Name = "Alert", Duration = 0.02 })
	AdjustFullscreenBloom({ Name = "AlertBloom", Duration = 0.02 })
	thread( DoRumble, { { ScreenPreWait = 0.02, Fraction = 0.15, Duration = 0.2 }, } )
	wait( 0.02, RoomThreadName )
	AdjustColorGrading({ Name = "Alert", Duration = 1.0 })
	AdjustFullscreenBloom({ Name = "Off", Duration = 1.0 })
	wait( 1.0, RoomThreadName )
end

function SurvivalObjectivePresentation( survivalEncounter )
	local playedHurryLines = false
	local remainingTime = survivalEncounter.TimeLimit - 1

	while remainingTime >= 0 and not survivalEncounter.TimeIsUp and not survivalEncounter.Completed do
		if remainingTime <= 10 then
			if not playedHurryLines and survivalEncounter.TimeExpiringGlobalVoiceLines ~= nil then
				thread( PlayVoiceLines, GlobalVoiceLines[survivalEncounter.TimeExpiringGlobalVoiceLines], true )
				playedHurryLines = true
			end

			UpdateObjective( survivalEncounter.EncounterType, "RemainingSeconds", remainingTime, {Pulse = true } )
			PlaySound({ Name = "/Leftovers/SFX/FieldReviveSFX" })
			if remainingTime <= 3 then
				wait( 1.33, RoomThreadName )
			else
				wait( 1.0, RoomThreadName )
			end
		else
			UpdateObjective( survivalEncounter.EncounterType, "RemainingSeconds", remainingTime)
			PlaySound({ Name = "/Leftovers/SFX/PowerToggleNew" })
			wait( 1.0, RoomThreadName )
		end

		remainingTime = remainingTime - 1
	end
	UpdateObjective( survivalEncounter.EncounterType, "RemainingSeconds", 0)
end

-- some of this is in StartChallengeEncounter()
function ChallengeEncounterStartPresentation( eventSource )
	local challengeEncounter = eventSource
	local challengeSwitchId = challengeEncounter.Switch.ObjectId
	SecretMusicPlayer( "/Music/MusicExploration1_MC" )
	SetSoundCueValue({ Names = { "Section", }, Id = SecretMusicId, Value = 2 })

	-- used for VO
	GameState.Flags.ChallengeEncounter = true

	thread( PlayVoiceLines, GlobalVoiceLines.ChallengeSwitchActivatedLines, true )

	PlaySound({ Name = "/Leftovers/Menu Sounds/EmoteAnger" })
	PlaySound({ Name = "/Leftovers/Menu Sounds/TextReveal3" })
	thread( DoRumble, { { ScreenPreWait = 0.02, Fraction = 0.17, Duration = 0.4 }, } )

	SurvivalEncounterStartPresentation( challengeEncounter, 0 )
	thread( TrackChallengeProgress, challengeEncounter )
end

function TrackChallengeProgress( challengeEncounter )
	local notifyName = "RequiredKillEnemyKilled"

	wait( 3.0, RoomThreadName )
	local remainingEnemies = GetRemainingSpawns( CurrentRun, CurrentRun.CurrentRoom, challengeEncounter ) + TableLength( RequiredKillEnemies )
	if remainingEnemies <= 10 then
		UpdateObjectiveDescription("TimeChallenge", "Objective_TimeChallengeRemaining", "RemainingEnemies", remainingEnemies)
		UpdateObjective( "TimeChallenge", "RemainingEnemies", remainingEnemies )
	end

	while not challengeEncounter.Completed do
		waitUntil( notifyName )

		remainingEnemies = GetRemainingSpawns( CurrentRun, CurrentRun.CurrentRoom, challengeEncounter ) + TableLength( RequiredKillEnemies )
		if remainingEnemies == 10 then
			UpdateObjectiveDescription( "TimeChallenge", "Objective_TimeChallengeRemaining", "RemainingEnemies", remainingEnemies )
		end

		if remainingEnemies <= 10 then
			UpdateObjective( "TimeChallenge", "RemainingEnemies", remainingEnemies, {Pulse = true} )
		end
		if remainingEnemies <= 0 then
			break
		end
	end
end

function ChallengeEncounterEndPresentation( eventSource )

	thread( PlayVoiceLines, GlobalVoiceLines.SurvivalResolvedVoiceLines, true )

	PlaySound({ Name = "/Leftovers/Menu Sounds/EmoteExcitement" })

	GameState.Flags.ChallengeEncounter = nil
	GameState.Flags.SurvivalEncounter = nil

	EndMusic( SecretMusicId, SecretMusicName )
	SecretMusicId = nil
	SecretMusicName = nil

	thread( HadesSpeakingPresentation, eventSource, { VoiceLines = GlobalVoiceLines.SurvivalEncounterSurvivedVoiceLines } )
	thread( ResumeMusic, 0.2, 3.0 )
	wait(3.0)

end

function HadesSpeakingPresentation( eventSource, args )

	wait( args.StartDelay, RoomThreadName )

	AdjustColorGrading({ Name = "Alert", Duration = 0 })
	ScreenAnchors.FullscreenAlertFxAnchor = CreateScreenObstacle({ Name = "BlankObstacle", Group = "Scripting", X = ScreenCenterX, Y = ScreenCenterY })

	local fullscreenAlertDisplacementFx = SpawnObstacle({ Name = "FullscreenAlertDisplace", Group = "FX_Displacement", DestinationId = ScreenAnchors.FullscreenAlertFxAnchor})
	DrawScreenRelative({ Id = fullscreenAlertDisplacementFx })

	local fullscreenAlertColorFx = SpawnObstacle({ Name = "FullscreenAlertColor", Group = "FX_Standing_Top", DestinationId = ScreenAnchors.FullscreenAlertFxAnchor})
	DrawScreenRelative({ Id = fullscreenAlertColorFx })

	PlaySound({ Name = "/Leftovers/World Sounds/ThunderHuge" })
	if not args.BlockScreenshake then
		ShakeScreen({ Speed = 100, Distance = 2, FalloffSpeed = 2000, Duration = 0.3 })
	end

	local hadesOverlay = CreateScreenObstacle({ Name = "BlankObstacle", X = ScreenCenterX - 420, Y = ScreenCenterY, Group = "Overlay" })
	SetScale({ Id = hadesOverlay, Fraction = 1 })
	SetAlpha({ Id = hadesOverlay, Fraction = 0.0, Duration = 0 })
	Move({ Id = hadesOverlay, Angle = 270, Speed = 5 })
	SetAnimation({ Name = "HadesOverlay", DestinationId = hadesOverlay })
	SetAlpha({ Id = hadesOverlay, Fraction = 1.0, Duration = 0 })

	local source = {} -- Dummy source for disembodied voice
	thread( PlayVoiceLines, args.VoiceLines, false, eventSource )
	thread( HadesVoicelineBlur, args )
	wait( 3.0, RoomThreadName )

	AdjustFullscreenBloom({ Name = "NewType10", Duration = 1.4 })

	AdjustColorGrading({ Name = "Off", Duration = 0.45 })
	AdjustFullscreenBloom({ Name = "Off", Duration = 0.45 })
	SetAlpha({ Id = fullscreenAlertColorFx, Fraction = 0, Duration = 0.45 })
	SetAlpha({ Id = fullscreenAlertDisplacementFx, Fraction = 0, Duration = 0.45 })
	SetAlpha({ Id = hadesOverlay, Fraction = 0.0, Duration = 1 })
	wait( 1.0, RoomThreadName )
	Delete({ Id = hadesOverlay })
	Delete({ Ids = { fullscreenAlertColorFx, fullscreenAlertDisplacementFx } })

end

function WrappingEncounterStartPresentation( eventSource )
	thread(HandleWrapping, eventSource)
	-- Start wrapping the background.
	--[[local backgroundIds = GetIds({ Name = "WrappingBackground" })
	for k, id in pairs(backgroundIds) do
		SetAlpha({ Id = id, Fraction = 0.0 })
	end]]
	wait(2.0)

	ShakeScreen({ Speed = 100, Distance = 2, FalloffSpeed = 2000, Duration = 3.0 })
	PlaySound({ Name = "/Leftovers/SFX/AnnouncementThunder" })
	PlaySound({ Name = "/SFX/PillarDestroyed" })
	thread( DoRumble, { { ScreenPreWait = 0.02, Fraction = 0.17, Duration = 1.0 }, } )
	--[[for k, id in pairs(backgroundIds) do
		SetAlpha({ Id = id, Fraction = 1.0, Duration = 6.0 })
	end]]

	wait(3.0)
	SecretMusicPlayer( "/Music/MusicExploration2_MC" )
	SetSoundCueValue({ Names = { "Section", }, Id = SecretMusicId, Value = 2 })

	wait(3.0)
end

function HandleWrapping(encounter)
	local wrappingData = encounter.WrappingData
	wrappingData.StaringIds = GetIds({ Name = wrappingData.StartingGroupName })
	wrappingData.EndingIds = GetIds({ Name = wrappingData.EndingGroupName })
	wrappingData.WrappingIds = GetIds({ Name = "WrappingBackground" })

	for k, id in pairs(wrappingData.EndingIds) do
		local offset = CalcOffset(math.rad(-155), -2000)
		Teleport({ Id = id, DestinationId = id, OffsetX = offset.X, OffsetY = offset.Y })
	end

	wait(3.0)
	for k, id in pairs(wrappingData.StaringIds) do
		local offset = CalcOffset(math.rad(-155), 1000)
		Move({ Id = id, DestinationId = id, OffsetX = offset.X, OffsetY = offset.Y, Duration = 5.0, EaseIn = 0.1 })
		Destroy({ Id = id, Delay = 5.0 })
	end

	local wrapDuration = 20
	for k, id in pairs(wrappingData.WrappingIds) do
		local offset = CalcOffset(math.rad(-155), 6500)
		SetObstacleProperty({ DestinationId = id, Property = "CollidesWithObstacles", Value = false })
		Move({ Id = id, DestinationId = id, OffsetX = offset.X, OffsetY = offset.Y, Duration = wrapDuration })
		thread(WrapObstacle, id,  wrapDuration, encounter)
	end
end

function WrapObstacle(id, delay, encounter)
	wait(delay)
	if encounter.Completed then
		return
	end
	local originalOffset = CalcOffset(math.rad(-155), -6500)
	Teleport({ Id = id, DestinationId = id, OffsetX = originalOffset.X, OffsetY = originalOffset.Y })
	local offset = CalcOffset(math.rad(-155), 6500)
	Move({ Id = id, DestinationId = id, OffsetX = offset.X, OffsetY = offset.Y, Duration = delay })
	thread(WrapObstacle, id,  delay, encounter)
end

function WrappingEncounterEndPresentation( eventSource )
	ShakeScreen({ Speed = 100, Distance = 2, FalloffSpeed = 2000, Duration = 4.0 })
	thread( DoRumble, { { ScreenPreWait = 0.02, Fraction = 0.17, Duration = 1.0 }, } )
	PlaySound({ Name = "/Leftovers/SFX/AnnouncementThunder" })
	PlaySound({ Name = "/SFX/PillarDestroyed" })

	SetSoundCueValue({ Names = { "Section", }, Id = SecretMusicId, Value = 10 })
	SecretMusicId = nil
	SecretMusicName = nil

	local wrappingData = eventSource.WrappingData
	for k, id in pairs(wrappingData.WrappingIds) do
		local offset = CalcOffset(math.rad(-155), 2000)
		Move({ Id = id, DestinationId = id, OffsetX = offset.X, OffsetY = offset.Y, Duration = 3.0, EaseOut = 0.999 })
	end

	for k, id in pairs(wrappingData.EndingIds) do
		local offset = CalcOffset(math.rad(-155), 2000)
		Move({ Id = id, DestinationId = id, OffsetX = offset.X, OffsetY = offset.Y, Duration = 3.0, EaseOut = 0.999 })
	end

	wait(2.8)
	PlaySound({ Name = "/SFX/PillarDestroyed" })
	ShakeScreen({ Speed = 100, Distance = 2, FalloffSpeed = 2000, Duration = 1.0 })

	wait(0.7)
end

function MiniBossRoomPresentation( eventSource, args )
	AdjustColorGrading({ Name = "Team10", Duration = .1 })
	wait(0.8)
	AdjustColorGrading({ Name = "Off", Duration = 1.0 })
end

GlobalVoiceLines.ThanatosSpawnVoiceLines =
{
	{
		BreakIfPlayed = true,
		PreLineWait = 1.5,
		NoTarget = true,
		PlayOnce = true,

		-- Death approaches.
		{ Cue = "/VO/Thanatos_0031" },
	},
	{
		RandomRemaining = true,
		BreakIfPlayed = true,
		PreLineWait = 1.5,
		RequiredPlayed = { "/VO/Thanatos_0031" },
		NoTarget = true,

		-- Death approaches.
		{ Cue = "/VO/Thanatos_0031" },
		-- Time to die.
		{ Cue = "/VO/Thanatos_0032" },
		-- Time is up.
		{ Cue = "/VO/Thanatos_0033" },
		-- It's time.
		{ Cue = "/VO/Thanatos_0034" },
		-- This ends now.
		{ Cue = "/VO/Thanatos_0035" },
		-- Blood and darkness.
		{ Cue = "/VO/Thanatos_0036" },
		-- In the name of Hades.
		{ Cue = "/VO/Thanatos_0037" },
		-- You wretches are coming with me.
		{ Cue = "/VO/Thanatos_0038" },
		-- Death has come.
		{ Cue = "/VO/Thanatos_0039" },
		-- There is no escape.
		{ Cue = "/VO/Thanatos_0040" },
		-- You called?
		{ Cue = "/VO/Thanatos_0041" },
		-- Life and death, one and the same.
		{ Cue = "/VO/Thanatos_0042" },
		-- Say goodnight.
		{ Cue = "/VO/Thanatos_0043" },
		-- That's enough.
		{ Cue = "/VO/Thanatos_0044" },
		-- Enough.
		{ Cue = "/VO/Thanatos_0045" },
		-- I got you.
		{ Cue = "/VO/Thanatos_0046" },
		-- Stand down.
		{ Cue = "/VO/Thanatos_0047" },
		-- Life is short.
		{ Cue = "/VO/Thanatos_0048" },
		-- Back, you wretches.
		{ Cue = "/VO/Thanatos_0049" },
		-- Quite a mess you've made here, Zagreus.
		{ Cue = "/VO/Thanatos_0050" },
	},
}

function ThanatosSpawnPresentation( thanatosId )
	CreateAnimation({ Name = "MassDeathPuff", DestinationId = thanatosId })
	wait(2.5)
	--DisplayInfoPanelOnce({ Text = "Hint_EnemiesDestroyed", Duration = 4 })
	AdjustColorGrading({ Name = "Off", Duration = 3.0 })
end

function ThanatosExit()
	local thanatosIds = GetIdsByType({ Names = { "NPC_Thanatos_01", "NPC_Thanatos_Field_01" } })
	SetAnimation({ Name = "NPCThanatosExit", DestinationIds = thanatosIds })
	SetAlpha({ Ids = thanatosIds, Fraction = 0.0, Duration = 1.0 })
	AdjustColorGrading({ Name = "Team02", Duration = 0.25 })
	wait(0.5)
	AdjustColorGrading({ Name = "Off", Duration = 1.35 })
	wait(1.0)
	Destroy({ Ids = thanatosIds })
end

function DeathPresentation( currentRun, killer, killingUnitWeapon )

	AddInputBlock({ Name = "DeathPresentation" })
	ClearCameraClamp({ LerpTime = 0.4 })
	PanCamera({ Id = currentRun.Hero.ObjectId, Duration = 0.4 })
	FocusCamera({ Fraction = 1.1, Duration = 0.4 })
	ZeroMouseTether("DeathPresentation")
	DisableCombatControls()
	HideCombatUI( "Death" )

	if IsScreenOpen("Codex") then
		CloseCodexScreen()
	end

	LastKilledByUnitName = killer.Name

	CleanupEnemies()
	ExpireProjectiles({ })

	StopAmbientSound({ All = true })
	StopSound({ Id = SecretMusicId, Duration = 0.25 })
	SecretMusicId = nil
	SecretMusicName = nil

	SetThingProperty({ Property = "ElapsedTimeMultiplier", Value = 0.0, DataValue = false, DestinationNames = { "GroundEnemies", "FlyingEnemies" } })

	RemoveFromGroup({ Id = killer.ObjectId, Names = { "Standing", "GroundEnemies", "FlyingEnemies" } })
	AddToGroup({ Id = killer.ObjectId, Name = "Combat_Menu", DrawGroup = true })

	HealthUI.ShowHealingText = false
	Revive({ Id = currentRun.Hero.ObjectId })
	HealthUI.ShowHealingText = true

	SetPlayerInvulnerable( "PlayerDeath" )
	PlaySound({ Name = "/SFX/Player Sounds/PlayerDeath" })

	thread( PlayVoiceLines, GlobalVoiceLines.DeathVoiceLines )

	if killer.CauseOfDeathVoiceLines ~= nil then
		thread( PlayVoiceLines, killer.CauseOfDeathVoiceLines, nil, killer )
	elseif currentRun.CurrentRoom.Encounter.CauseOfDeathVoiceLines ~= nil then
		thread( PlayVoiceLines, currentRun.CurrentRoom.Encounter.CauseOfDeathVoiceLines )
	elseif currentRun.CurrentRoom.CauseOfDeathVoiceLines ~= nil then
		thread( PlayVoiceLines, currentRun.CurrentRoom.CauseOfDeathVoiceLines )
	end

	-- black out world
	AdjustFrame({ Color = Color.TransparentRed, Duration = 0.0, Fraction = 0 })
	ScreenAnchors.DeathBackground = CreateScreenObstacle({ Name = "rectangle01", Group = "Combat_UI", X = ScreenCenterX, Y = ScreenCenterY })
	SetScale({ Id = ScreenAnchors.DeathBackground, Fraction = 10 })
	SetColor({ Id = ScreenAnchors.DeathBackground, Color = Color.Black })
	SetAlpha({ Id = ScreenAnchors.DeathBackground, Fraction = 1.0, Duration = 0 })

	RemoveFromGroup({ Id = currentRun.Hero.ObjectId, Name = "Standing" })
	thread( DoRumble, currentRun.Hero.HeroFinalHitRumbleParameters )

	wait( 0.15 )
	SetAlpha({ Id = killer.ObjectId, Fraction = 0, Duration = 0.3 })
	thread( DisplayLocationText, nil, { Text = "DeathMessage", Delay = 0.95, Color = Color.Red, Layer = "Overlay" } )

	local criticalSlowHoldTime = 0
	FocusCamera({ Fraction = 1.0, Duration = 0.3, ZoomType = "Ease" })
	SetThingProperty({ Property = "Grip", Value = 99999, DestinationId = CurrentRun.Hero.ObjectId })
	SetThingProperty({ Property = "Graphic", Value = "ZagreusOnHitFinal", DestinationId = CurrentRun.Hero.ObjectId })
	Flash({ Id = CurrentRun.Hero.ObjectId, Speed = 1.65, MinFraction = 1.0, MaxFraction = 0.0, Color = Color.Red, Duration = 0.15, ExpireAfterCycle = true })
	thread( DeathFrameHold )

	for k, simData in ipairs( CurrentRun.Hero.FinalHitSlowParamters ) do
		if( damageVulnerability or damageCrit ) then
			if( k == 2) then
				criticalSlowHoldTime = 0.04
			end
		end
		waitScreenTime( simData.ScreenPreWait + criticalSlowHoldTime )
		AdjustSimulationSpeed({ Fraction = simData.Fraction, LerpTime = simData.LerpTime })
	end
	wait(0.15)
	SetThingProperty({ Property = "Grip", Value = "Default", DestinationId = CurrentRun.Hero.ObjectId })
	StopFlashing({ Id = CurrentRun.Hero.ObjectId })
	local zagreusDeathFlash = CreateScreenComponent({ Name = "rectangle01", Group = "Combat_Menu_Overlay" })
	SetAnimation({ DestinationId = zagreusDeathFlash.Id, Name = "ZagreusDeathFlash" })
	SetThingProperty({ Property = "Graphic", Value = "ZagreusDeathFullscreen", DestinationId = currentRun.Hero.ObjectId })

	wait( 0.3 )
	Teleport({ Id = killer.ObjectId, OffsetX = 0, OffsetY = 0 })
	ClearLootDrops( killer )
	Destroy({ Id = zagreusDeathFlash.Id })

	wait(0.55)
	PlaySound({ Name = "/Music/HadesThemeStinger" })

	if GameState.Flags.SurvivalEncounter then
		thread( HadesSpeakingPresentation, eventSource, { BlockScreenshake = true, VoiceLines = GlobalVoiceLines.HadesDeathTauntVoiceLines } )
	end

	if GameState.Flags.SubtractionEnabledPresentation and not TextLinesRecord["Flashback_Mother_01"] then
		GameState.Flags.AllowFlashback = true
	end

	wait(7.2)

	RemoveInputBlock({ Name = "DeathPresentation" })
	UnblockCombatUI("Death")
end

function DeathFrameHold()
	waitScreenTime( 0.4 )
	SetThingProperty({ Property = "ElapsedTimeMultiplier", Value = 0.0, DataValue = false, DestinationNames = { "HeroTeam" } })
	waitScreenTime( 0.3 )
	SetThingProperty({ Property = "ElapsedTimeMultiplier", Value = 1.0, DataValue = false, DestinationNames = { "HeroTeam" } })
end

function ShowKillerText( killer )
	local unitType = GetName({ Id = killer.ObjectId })
	ScreenAnchors.KillerInfo = CreateScreenObstacle({ Name = "BlankObstacle", Group = "Events", X = ScreenCenterX, Y = ScreenCenterY })
	if killer.ObjectId == nil then
		CreateTextBox({ Id = ScreenAnchors.KillerInfo, Text = "PlayerDeath", FontSize = 40, OffsetY = -455})
	else
		CreateTextBox({ Id = ScreenAnchors.KillerInfo, Text = "PlayerDeath_Reason", FontSize = 40, OffsetY = -455, LuaKey = "TempTextData", LuaValue = {Name = unitType}})
	end
	wait(2.0)
	ModifyTextBox({ Id = ScreenAnchors.DeathBackground, FadeTarget = 0, FadeDuration = 0.3 })
	ModifyTextBox({ Id = ScreenAnchors.KillerInfo, FadeTarget = 0, FadeDuration = 0.3 })
end

function StartDeathLoopPresentation( currentRun )

	AddInputBlock({ Name = "DeathWalkBlock" })
	ZeroMouseTether("DeathPresentation")
	TeleportCursor({ OffsetX = ScreenCenterX, OffsetY = ScreenCenterY })

	-- unit
	SetAlpha({ Id = currentRun.Hero.ObjectId, Fraction = 0, Duration = 0 })

	local initialSpeed = GetUnitDataValue({ Id = currentRun.Hero.ObjectId, Property = "Speed", Destination})

	SetUnitProperty({ Property = "Speed", Value = 0, DestinationId = currentRun.Hero.ObjectId })
	SetGoalAngle({ Id = currentRun.Hero.ObjectId, Angle = 45 })
	SetUnitProperty({ Property = "CollideWithObstacles", Value = false, DestinationId = currentRun.Hero.ObjectId })

	PanCamera({ Id = 391310, Duration = 0.01 })
	AdjustZoom({ Fraction = 1.0 })
	local cameraClamps = GetIdsByType({ Name = "CameraClamp" })
	DebugAssert({ Condition = #cameraClamps ~= 1, Text = "Exactly one camera clamp on a map is non-sensical" })

	local trackData = GetRandomRemainingEligibleGameState( currentRun, MusicTrackData.DeathArea )
	if trackData ~= nil then
		MusicPlayer( trackData.Name, trackData )
	end
	SetSoundCueValue({ Names = { "Drums" }, Id = MusicId, Value = 0 })

	wait(0.1)
	FadeIn({ Duration = 0.5 })

	-- audio
	local prevRoom = GetPreviousRoom( currentRun )
	if prevRoom == nil or not prevRoom.SkipEnteredDeathAreaVoiceLines then
		thread( PlayVoiceLines, GlobalVoiceLines.EnteredDeathAreaVoiceLines )
	end
	SetAudioEffectState({ Name = "Reverb", Value = 1.0 })
	if AmbienceId ~= nil then
		StopSound({ Id = AmbienceId, Duration = 0.5 })
		AmbienceId = nil
	end
	AmbienceId = PlaySound({ Name = "/Leftovers/Ambience/BurningAmbience", Duration = 5.0 })

	local heroDestination = SpawnObstacle({ Name = "InvisibleTarget", DestinationId = currentRun.Hero.ObjectId, OffsetX = 400, OffsetY = -260 })
	PanCamera({ Id = 391309, Duration = 6.0, EaseOut = 1.0 })

	if GetCompletedRuns() <= 1 then
		wait(1.0)
	else
		wait(0.7)
	end

	AdjustZoom({ Fraction = CurrentDeathAreaRoom.ZoomFraction or 1.0, LerpTime = CurrentDeathAreaRoom.ZoomLerpTime })

	SetAlpha({ Id = currentRun.Hero.ObjectId, Fraction = 1.0, Duration = 0.1, Delay = 0.1 })
	SetUnitProperty({ Property = "StartGraphic", Value = nil, DestinationId = currentRun.Hero.ObjectId })
	SetUnitProperty({ Property = "MoveGraphic", Value = "ZagreusDeadWalk", DestinationId = currentRun.Hero.ObjectId })
	--SetUnitProperty({ Property = "StopGraphic", Value = "ZagreusWalkStop", DestinationId = currentRun.Hero.ObjectId })
	SetUnitProperty({ Property = "Speed", Value = 95, DestinationId = currentRun.Hero.ObjectId })
	SetThingProperty({ Property = "Graphic", Value = "ZagreusIdle", DestinationId = currentRun.Hero.ObjectId })

	Move({ Id = currentRun.Hero.ObjectId, DestinationId = heroDestination, Mode = "Precise" })
	ToggleControl({ Names = { "Rush" }, Enabled = true })

	local notifyName = "DashToSkip"

	NotifyOnControlPressed({ Names = { "Rush" }, Notify = notifyName, Timeout = 5.22 })
	waitUntil( notifyName )
	if not _eventTimeoutRecord[notifyName] then
		FireWeaponFromUnit({ Weapon = "RushWeapon", Id = currentRun.Hero.ObjectId })
		-- Finish pan quickly
		PanCamera({ Id = 391309, Duration = 0.74, Retarget = true, FromCurrentLocation = true })
		wait(0.74)
	else
		DebugPrint({ Text = "Zag Arrived" })
		Stop({ Id = currentRun.Hero.ObjectId })
		wait(0.63)
	end
	DebugPrint({ Text = "Input Restored" })
	RemoveInputBlock({ Name = "DeathWalkBlock" })
	SetThingProperty({ Property = "Graphic", Value = "ZagreusIdle", DestinationId = currentRun.Hero.ObjectId })
	SetUnitProperty({ Property = "StartGraphic", Value = "ZagreusStart", DestinationId = currentRun.Hero.ObjectId })
	SetUnitProperty({ Property = "MoveGraphic", Value = "ZagreusRun", DestinationId = currentRun.Hero.ObjectId })
	SetUnitProperty({ Property = "StopGraphic", Value = "ZagreusStop", DestinationId = currentRun.Hero.ObjectId })
	SetThingProperty({ Property = "Graphic", Value = "ZagreusIdle", DestinationId = currentRun.Hero.ObjectId })
	SetUnitProperty({ Property = "Speed", Value = initialSpeed, DestinationId = currentRun.Hero.ObjectId })
	SetUnitProperty({ Property = "CollideWithObstacles", Value = true, DestinationId = currentRun.Hero.ObjectId })
	UnzeroMouseTether( "DeathPresentation" )
	SetCameraClamp({ Ids = cameraClamps, SoftClamp = 0.8 })

	-- if you cleared the run successfully
	if currentRun.Cleared then
		ShowRunClearedAnnouncement()
	end

	thread( DisplayLocationText, nil, { Text = "Location_Home", Delay = 0.65, Color = Color.White, FadeColor = Color.Red } )

	GameState.Flags.ChallengeEncounter = nil
	GameState.Flags.SurvivalEncounter = nil

end

function OpenMetaUpgradeMenuPrePresentation( menuObjectId )
	PlaySound({ Name = "/SFX/Menu Sounds/MirrorFlash", Id = menuObjectId })
	ZeroMouseTether("MetaupgradeMenuPresentation")
	FocusCamera({ Fraction = 1.08, Duration = 0.5 })
	AdjustColorGrading({ Name = "Team03", Duration = 0.3 })
	AdjustFullscreenBloom({ Name = "Default", Duration = 0.3 })
	PlayInteractAnimation( menuObjectId )
	wait( 0.12 )
	AdjustFullscreenBloom({ Name = "Off", Duration = 0.30 })
	AdjustColorGrading({ Name = "Off", Duration = 0.30 })
end

function OpenMetaUpgradeMenuPostPresentation( menuObjectId )
	UnzeroMouseTether("MetaupgradeMenuPresentation")
	FocusCamera({ Fraction = 1.0, Duration = 0.3 })
	AdjustColorGrading({ Name = "Off", Duration = 0.3 })
	AdjustFullscreenBloom({ Name = "Off", Duration = 0.3 })
end

function StartNewRunPresentation( currentRun )
	FadeOut({ Duration = 0.3, Color = Color.Black })
	wait(0.5)
	PlaySound({ Name = "/Leftovers/World Sounds/Caravan Interior/ChestClose" })
	wait(0.5)
	PlaySound({ Name = "/Leftovers/SFX/RobeFlutter" })
	wait(1.0)
end

function StartDemoPresentation()

	AddInputBlock({ Name = "StartDemoPresentation" })
	ToggleControl({ Names = { "Gift", "Emote", }, Enabled = false })
	MusicPlayer( "/Music/MainTheme" )

	HideCombatUI()

	local blackScreenId = CreateScreenObstacle({ Name = "rectangle01", X = ScreenCenterX, Y = ScreenCenterY })
	SetScale({ Id = blackScreenId, Fraction = 10 })
	SetColor({ Id = blackScreenId, Color = Color.Black })
	SetAlpha({ Id = blackScreenId, Fraction = 1.0, Duration = 0 })

	wait(1.0)

	FadeIn({ Duration = 0 })
	local backgroundId = CreateScreenObstacle({ Name = "rectangle01", X = ScreenCenterX, Y = ScreenCenterY })
	SetAlpha({ Id = backgroundId, Fraction = 0.0, Duration = 0 })
	SetAlpha({ Id = backgroundId, Fraction = 1.0, Duration = 0.5 })
	SetAnimation({ Name = "StartScreenLoop", DestinationId = backgroundId })

	wait(2.0)

	local promptId = CreateScreenObstacle({ Name = "BlankObstacle", X = ScreenCenterX, Y = ScreenCenterY + 350 })
	CreateTextBox({	Id = promptId, Text = "Menu_PressAnyButton", Justification = "CENTER",
			ShadowColor = {0, 0, 0, 128}, ShadowOffset = {0, 2}, ShadowBlur = 0,
			OutlineThickness = 1, OutlineColor = {1, 1, 1, 1},
			Font = "SpectralSCLightTitling", FontSize = "36", Color = {255,255,255,255},
			CharacterFadeTime = 0, CharacterFadeInterval = 0,
			})

	PlaySound({ Name = "/SFX/Menu Sounds/HadesLocationTextDisappear", Id = promptId })

	local notifyName = "StartDemoPressAnyButton"

	NotifyOnControlPressed({ Names = { "Confirm", "Rush", "Attack1", "Attack2", "Attack3", "Attack4", "MoveLeft", "MoveRight", "MoveUp", "MoveDown" }, Notify = notifyName })
	waitUntil( notifyName )

	EndMusic( MusicId, MusicName, 2.5 )

	PlaySound({ Name = "/Leftovers/Menu Sounds/TextReveal3" })

	SetAlpha({ Id = backgroundId, Fraction = 0.0, Duration = 1.0 })
	ModifyTextBox({ Id = promptId, FadeTarget = 0.0, FadeDuration = 0.25, ScaleTarget = 1.2, ScaleDuration = 7 })
	wait(1.0)

	FadeOut({ Color = Color.Black, Duration = 0.5 })
	wait(1.0)

	Destroy({ Ids = { blackScreenId, backgroundId, promptId } })

	RemoveInputBlock({ Name = "StartDemoPresentation" })
	ToggleControl({ Names = { "Gift", "Emote", }, Enabled = true })

end

GlobalVoiceLines.EndDemoVoiceLines =
{
	-- Death is inescapable. If you think otherwise... why, then, don't let me stop you.
	{ Cue = "/VO/Hades_0061", PreLineWait = 1.5, NoTarget = true },
	-- Wasn't planning on it.
	{ Cue = "/VO/ZagreusField_0002b", PreLineWait = 0.35, NoTarget = true },
}

function EndDemoPresentation()

	EndMusic( MusicId, MusicName, 1.0 )
	StopSound({ Id = AmbienceId, Duration = 1.0 })

	AddInputBlock({ Name = "EndDemoPresentation" })
	FreezePlayerUnit( "EndDemoPresentation" )
	HideCombatUI()

	local blackScreenId = CreateScreenObstacle({ Name = "rectangle01", X = ScreenCenterX, Y = ScreenCenterY })
	SetScale({ Id = blackScreenId, Fraction = 10 })
	SetColor({ Id = blackScreenId, Color = Color.Black })
	SetAlpha({ Id = blackScreenId, Fraction = 1.0, Duration = 0 })
	PlaySound({ Name = "/Leftovers/Menu Sounds/TextReveal3", Delay = 0.25 })

	thread( PlayVoiceLines, GlobalVoiceLines.EndDemoVoiceLines )

	wait(9.25)

	FadeIn({ Duration = 0 })
	local backgroundId = CreateScreenObstacle({ Name = "rectangle01", X = ScreenCenterX, Y = ScreenCenterY })
	SetAlpha({ Id = backgroundId, Fraction = 0.0, Duration = 0 })
	SetAlpha({ Id = backgroundId, Fraction = 1.0, Duration = 0.5 })
	SetAnimation({ Name = "BootImage", DestinationId = backgroundId })

	local endScreen = CreateScreenComponent({ Name = "rectangle01", Group = "Overlay" })
	SetAnimation({ Name = "EndScreen", DestinationId = endScreen.Id })

	wait(2)

	PlaySound({ Name = "/Music/DemoEndAmbience" })

	wait(5.5)

	MusicPlayer( "/Music/MusicExploration4_MC" )
	SetSoundCueValue({ Names = { "Drums" }, Id = MusicId, Value = 0 })

	-- Halt demo
	wait(99999)

end

GameOutroData =
{
	{
		RequiredRunsCleared = 0,
		Header = "zagreus",
		FadeOutWait = 25.3,
		VoiceLines =
		{
			-- Thus having stilled the deathless raging of the bone-forged Hydra, willful Zagreus now presses ever forward, upward, toward his goal: the surface, where his long-lost birthmother resides.
			{ Cue = "/VO/Storyteller_0179", PreLineWait = 0.8, NoTarget = true },
			-- The myriad of challenges and dangers that await beyond the flame-hot river shall be revealed and overcome upon a later time.
			{ Cue = "/VO/Storyteller_0180", PreLineWait = 0.9, NoTarget = true },
			-- Let us imagine that the Prince did not go far, before falling once more into his father's house....
			{ Cue = "/VO/Storyteller_0181", PreLineWait = 1.0, NoTarget = true },
		},
	},
	{
		RequiredRunsCleared = 1,
		Header = "zagreus",
		FadeOutWait = 17.2,
		VoiceLines =
		{
			-- Beyond this point, our tale of the Underworld's determined Prince cannot further continue at this time. But time does not stand still, and more, much more, shall someday be revealed....
			{ Cue = "/VO/Storyteller_0184", PreLineWait = 0.8, NoTarget = true },
			-- For now, there is no more to say or show from here, so let us say instead that Zagreus was cruelly killed, again.
			{ Cue = "/VO/Storyteller_0183", PreLineWait = 1.0, NoTarget = true },
		},
	},
	{
		RequiredRunsCleared = 2,
		Header = "zagreus",
		FadeOutWait = 12,
		VoiceLines =
		{
			-- The next stage of the Prince's journey to the surface would bring even greater peril and surprise, the likes of which shall have to be described some other time.
			{ Cue = "/VO/Storyteller_0188", PreLineWait = 0.8, NoTarget = true },
			-- Imagine, if you will, the Underworld Prince soon meets one of his typical, ignoble deaths.
			{ Cue = "/VO/Storyteller_0182", PreLineWait = 1.0, NoTarget = true },
		},
	},
	{
		RequiredMinRunsCleared = 3,
		Header = "zagreus",
		FadeOutWait = 1.75,
		VoiceLines =
		{
			-- The trials of Prince Zagreus have only just begun...
			{ Cue = "/VO/Storyteller_0185", PreLineWait = 1.0, NoTarget = true },
		},
	},
	{
		RequiredMinRunsCleared = 3,
		Header = "zagreus",
		FadeOutWait = 5,
		VoiceLines =
		{
			-- Our tale of the Underworld Prince is far from finished. But the rest of it shall have to wait until another time.
			{ Cue = "/VO/Storyteller_0186", PreLineWait = 0.8, NoTarget = true },
		},
	},
	{
		RequiredMinRunsCleared = 3,
		Header = "zagreus",
		FadeOutWait = 1.75,
		VoiceLines =
		{
			-- The tale of death-defying Zagreus shall continue at a later time.
			{ Cue = "/VO/Storyteller_0187", PreLineWait = 1.0, NoTarget = true },
		},
	},
}

function ShowRunClearedAnnouncement()
	TimesCleared = GetNumRunsCleared()
	OpenMenu({ Name = "AnnouncementScreen", MessageId = "RunCleared_Message01" })
	PlaySound({ Name = "/Music/VictoryStinger" })
end

function EndEarlyAccessPresentation()

	AddInputBlock({ Name = "EndEarlyAccessPresentation" })
	SetPlayerInvulnerable( "EndEarlyAccessPresentation" )

	local eligibleOutroData = {}
	for k, outroData in pairs( GameOutroData ) do
		if IsGameStateEligible( CurrentRun, outroData ) then
			table.insert( eligibleOutroData, outroData )
		end
	end
	local gameOutroData = GetRandomValue( eligibleOutroData )

	wait( 0.1 )
	FadeOut({ Duration = 0.375, Color = Color.Black })
	wait( 0.5 )

	RunInterstitialPresentation( gameOutroData )

	wait(1.0)
	FadeIn({ Duration = 0.5 })

	-- set current run to Cleared / victory achieved; used with GetNumRunsCleared()
	CurrentRun.Cleared = true

	-- destroy the player / back to DeathArea
	SetPlayerVulnerable( "EndEarlyAccessPresentation" )
	Destroy({ Id = CurrentRun.Hero.ObjectId })
	RemoveInputBlock({ Name = "EndEarlyAccessPresentation" })

end

function SendBats( args )
	if args == nil then
		args = {}
	end
	if not args.MinBats then
		args.MinBats = 1
	end
	if not args.MaxBats then
		args.MaxBats = 1
	end
	if not args.MinAngle then
		args.MinAngle = 45
	end
	if not args.MaxAngle then
		args.MaxAngle = 135
	end
	if not args.MinSpeed then
		args.MinSpeed = 10
	end
	if not args.MaxSpeed then
		args.MaxSpeed = 1000
	end
	if not args.MinInterval then
		args.MinInterval = 0.02
	end
	if not args.MaxInterval then
		args.MaxInterval = 0.5
	end
	if not args.BatKillTime then
		args.BatKillTime = 5.0
	end
	if not args.BatGroupName then
		args.BatGroupName = "FX_Standing_Top"
	end
	local limit = RandomInt( args.MinBats, args.MaxBats )
	for index = 1, limit, 1 do
		local startX = args.StartX or -1000
		local startY = args.StartY or -500
		local batId = SpawnObstacle({ Name = "SingleBat", DestinationId = CurrentRun.Hero.ObjectId, OffsetX = startX, OffsetY = startY, Group = args.BatGroupName })
		local moveAngle = RandomFloat( args.MinAngle, args.MaxAngle )
		local moveSpeed = RandomFloat( args.MinSpeed, args.MaxSpeed )
		--DebugPrint({ Text = tostring(moveAngle).." | "..tostring(moveSpeed) })
		SetAngle({ Id = batId, Angle = moveAngle, Speed = moveSpeed })
		Move({ Id = batId, Angle = moveAngle, Speed = moveSpeed })
		thread( KillBat, batId, args.BatKillTime )
		local nextBatWait = RandomFloat( args.MinInterval, args.MaxInterval )
		wait( nextBatWait )
	end
end

function KillBat( batId, batKillWait )
	wait( batKillWait )
	SetAlpha({ Id = batId, Fraction = 0, Duration = 0.3 })
	wait(0.35)
	Destroy({ Id = batId })
end

function SpawnBatCluster( args )
	if args == nil then
		args = {}
	end
	if not args.MinBats then
		args.MinBats = 1
	end
	if not args.MaxBats then
		args.MaxBats = 1
	end
	if not args.MinInterval then
		args.MinInterval = 0.02
	end
	if not args.MaxInterval then
		args.MaxInterval = 0.5
	end
	local limit = RandomInt( args.MinBats, args.MaxBats )
	for index = 1, limit, 1 do
		local startX = args.StartX or -1000
		local startY = args.StartY or -500
		local batCluster = SpawnObstacle({ Name = "TartarusBatCluster", DestinationName = "Player", OffsetX = startX, OffsetY = startY })
		local nextBatWait = RandomInt( args.MinInterval, args.MaxInterval )
		wait( nextBatWait )
	end
end

function PreRunOverlook()
	if not GameState.Flags.Overlook then
		GameState.Flags.Overlook = true

		SetSoundCueValue({ Id = MusicId, Names = { "LowPass" }, Value = 1.0, Duration = 0.5 })
		SetSoundCueValue({ Id = MusicId, Names = { "Keys" }, Value = 0.0, Duration = 3.0 })
		SetVolume({ Id = MusicId, Value = 0.7, Duration = 1.5 })

		PlaySound({ Name = "/Leftovers/World Sounds/MapZoomSlow" })

		thread( PlayVoiceLines, HeroVoiceLines.OverlookVoiceLines, true )
		SetCameraFocusOverride()
		HideCombatUI("Overlook")
		DisableCombatControls()

		wait( 0.6, "OverlookThread" )
		if GameState.Flags.Overlook then
			PanCamera({ Id = 420906, Duration = 12, EaseOut = 3, OffsetX = -20, OffsetY = -20, Retarget = true })
		end

		--thread( SpawnBats, { StartX = -1000, StartY = -600, MinBats = 14, MaxBats = 30,  } )
		thread( SendBats, { MinBats = 30, MaxBats = 70, StartX = -1150, StartY = 800, MinAngle = 15, MaxAngle = 85, MinSpeed = 300, MaxSpeed = 1000, MinInterval = 0.1, MaxInterval = 0.3, StartDelay = 1.5 } )

		wait( 8.2, "OverlookThread" )
		ShowOverlookText()

	end
end

function ShowOverlookText()
	ScreenAnchors.OverlookText = CreateScreenObstacle({ Name = "BlankObstacle", X = ScreenCenterX, Y = ScreenCenterY, Group = "Combat_Menu_Overlay" })
	FurthestRunProgress = math.max( CurrentRun.RunDepthCache, GetHighestPrevRunRepth() )
	CreateTextBox({ Id = ScreenAnchors.OverlookText, Text = "OverlookText", OffsetX = -900, OffsetY = 480,
			Font = "AlegreyaSansSCRegular", FontSize = 28, Justification = "Left",
			Color = { 0.698, 0.702, 0.514, 0.6 },	})
end

function MetHades()
	if not GameState.Flags.MetHades then
		GameState.Flags.MetHades = true
	end
end

function PreRunBackToRoom()
	if GameState.Flags.Overlook then
		GameState.Flags.Overlook = false
		UnblockCombatUI("Overlook")
		EnableCombatControls()
		PanCamera({ Id = CurrentRun.Hero.ObjectId, Duration = 1.5, FromCurrentLocation = true })
		FocusCamera({ Fraction = 1.0, Duration = 1.5, ZoomType = "Ease" })

		SetSoundCueValue({ Id = MusicId, Names = { "LowPass" }, Value = 0.0, Duration = 0.5 })
		SetSoundCueValue({ Id = MusicId, Names = { "Keys" }, Value = 1.0, Duration = 1.5 })
		SetVolume({ Id = MusicId, Value = 1, Duration = 1.5 })
		PlaySound({ Name = "/Leftovers/World Sounds/MapZoomInShortHigh" })
		thread( PlayVoiceLines, HeroVoiceLines.OverlookLeaveVoiceLines )
		ClearCameraFocusOverride()
		ShowCombatUI()
		ModifyTextBox({ Id = ScreenAnchors.OverlookText, FadeTarget = 0, FadeDuration = 0.2 })

		killTaggedThreads( "OverlookThread" )
	end
end


local loungeDim = false
function DimLounge()
	if not loungeDim then
		loungeDim = true
		SetAlpha({ Name = "LoungeDimmer_01", Fraction = 1.0, Duration = 0.3 })
	end
end

function UnDimLounge()
	if loungeDim then
		loungeDim = false
		SetAlpha({ Name = "LoungeDimmer_01", Fraction = 0.0, Duration = 0.3 })
	end
end

local topHallDim = false
function DimTopHall()
	if not topHallDim then
		topHallDim = true
		SetAlpha({ Name = "TopHallDimmer_01", Fraction = 1.0, Duration = 0.3 })
	end
end

function UnDimTopHall()
	if topHallDim then
		topHallDim = false
		SetAlpha({ Name = "TopHallDimmer_01", Fraction = 0.0, Duration = 0.3 })
	end
end

function BoonInteractPresentation( source, args )

	Shake({ Id = source.ObjectId, Distance = 2, Speed = 300, Duration = 3, FalloffSpeed = 3000 })

	AdjustFullscreenBloom({ Name = "Subtle", Duration = 0.6 })
	ScreenAnchors.FullscreenAlertFxAnchor = CreateScreenObstacle({ Name = "BlankObstacle", Group = "Events", X = ScreenCenterX, Y = ScreenCenterY })

	local fullscreenAlertDisplacementFx = SpawnObstacle({ Name = "FullscreenAlertDisplace", Group = "FX_Displacement", DestinationId = ScreenAnchors.FullscreenAlertFxAnchor})
	DrawScreenRelative({ Id = fullscreenAlertDisplacementFx })

	local fullscreenAlertColorFx = SpawnObstacle({ Name = "FullscreenAlertColor", Group = "FX_Standing_Top", DestinationId = ScreenAnchors.FullscreenAlertFxAnchor})
	DrawScreenRelative({ Id = fullscreenAlertColorFx })

	local boonSound = PlaySound({ Name = "/SFX/Player Sounds/ZagreusWeaponChargeup" })
	ShakeScreen({ Speed = 600, Distance = 6, FalloffSpeed = 2000, Duration = 0.3 })

	thread( DoRumble, { { ScreenPreWait = 0.02, RightFraction = 0.17, Duration = 0.5 }, } )

	wait( 0.5 )
	PlaySound({ Name = "/SFX/SurvivalChallengeStart" })
	StopSound({ Id = boonSound, Duration = 0.3 })
	PlaySound({ Name = "/Leftovers/Menu Sounds/EmoteAscended" })
	thread( DoRumble, { { ScreenPreWait = 0.02, LeftFraction = 0.17, Duration = 0.5 }, } )

	AdjustColorGrading({ Name = "Team02", Duration = 0.1 })
	AdjustFullscreenBloom({ Name = "NewType07", Duration = 0.1 })

	wait(0.06)

	AdjustColorGrading({ Name = "Off", Duration = 3.0 })
	AdjustFullscreenBloom({ Name = "Off", Duration = 3.0 })
	SetAlpha({ Id = fullscreenAlertColorFx, Fraction = 0, Duration = 0.45 })
	SetAlpha({ Id = fullscreenAlertDisplacementFx, Fraction = 0, Duration = 0.45 })
	Delete({ Ids = { fullscreenAlertColorFx, fullscreenAlertDisplacementFx }, Delay = 1.0 })

	PlaySound({ Name = "/Leftovers/Menu Sounds/EmoteAscended" })

	if args ~= nil then
		wait( args.PickupWait )
	end

end


function PowerWordPresentation( source, args, screen, line )

	wait( args.WaitTime, NarrativeThreadName )

	Flash({ Id = screen.PortraitId, Speed = 0.85, MinFraction = 0.7, MaxFraction = 0.0, Color = Color.White, Duration = 0.5, ExpireAfterCycle = true })
	Shake({ Id = screen.PortraitId, Distance = 2, Speed = 200, Duration = 1.0, Angle = 0 })

	PlaySound({ Name = "/SFX/Menu Sounds/MirrorMenuOpenREMEMBRANCE" })
	PlaySound({ Name = "/Leftovers/World Sounds/ThunderHuge" })
	AdjustColorGrading({ Name = "Mythmaker", Duration = 0.3 })
	AdjustFullscreenBloom({ Name = "NewType07", Duration = 0.1 })

	ShakeScreen({ Speed = 900, Distance = 8, FalloffSpeed = 2000, Duration = 1.05 })
	thread( DoRumble, { { ScreenPreWait = 0.02, RightFraction = 0.17, Duration = 1.0 }, } )
	wait(0.5)
	AdjustFullscreenBloom({ Name = "Off", Duration = 1.0 })
	AdjustColorGrading({ Name = "Off", Duration = 3.0 })

end

GlobalVoiceLines.SetupFlashbackVoiceLines =
{
	-- Not as comfy as it looks.
	{ Cue = "/VO/ZagreusHome_0079", PreLineWait = 0.25 },
}

function SetupFlashback()
	CurrentRun.StoredNPCInteractions = DeepCopyTable(CurrentRun.NPCInteractions)
	CurrentRun.StoredTextLinesRecord = DeepCopyTable(CurrentRun.TextLinesRecord)

	CurrentRun.NPCInteractions = {}
	CurrentRun.TextLinesRecord = {}
 	FreezePlayerUnit("FlashbackStarted")
	-- disabling for now pending other changes since it slows this down a lot [GK]
	-- SetupPlayerUnitInFlashback()
	Teleport({ Id = CurrentRun.Hero.ObjectId, DestinationId = 310036, OffsetX = -300 })
	AngleTowardTarget({ Id = CurrentRun.Hero.ObjectId, DestinationId = 390001 })
	-- SetAnimation({ DestinationId = CurrentRun.Hero.ObjectId, Name = "ZagreusTalkDenial_WeightShift2" })
	HideCombatUI( "Flashback" )
	PlaySound({ Name = "/Leftovers/World Sounds/MapZoomInShortHigh" })
	thread( PlayVoiceLines, GlobalVoiceLines.SetupFlashbackVoiceLines )
	FadeIn({ Duration = 1.25 })
	AdjustColorGrading({ Name = "Sepia", Duration = 0.0 })
	wait(0.3)
	SecretMusicPlayer( "/Music/MusicExploration3_MC" )
	thread( DisplayLocationText, nil, { Text = "FlashbackMessage", Delay = 0.5 } )
	UnfreezePlayerUnit("FlashbackStarted")
end

function AdvanceFlashback()
	CheckInspectPoints( CurrentRun, CurrentDeathAreaRoom )
end

function ConcludeFlashback()
	CurrentRun.NPCInteractions = DeepCopyTable(CurrentRun.StoredNPCInteractions)
	CurrentRun.TextLinesRecord = DeepCopyTable(CurrentRun.StoredTextLinesRecord)

	GameState.Flags.InFlashback = false
	GameState.Flags.AllowFlashback = false
	PlaySound({ Name = "/SFX/Menu Sounds/HadesTextDisappearFade" })
	StopSound({ Id = SecretMusicId, Duration = 5 })
	SecretMusicId = nil
	SecretMusicName = nil
	FullScreenFadeOutAnimation()
	wait(2.5)
	AdjustColorGrading({ Name = "Off", Duration = 0.3 })
	DestroyCameraWalls({ })
	ShowCombatUI( "Flashback" )
	LoadMap({ Name = "DeathAreaBedroom" })
	wait(0.1)
	Teleport({ Id = CurrentRun.Hero.ObjectId, DestinationId = 310036, OffsetY = 150 })
	wait(0.5)
	ResumeMusic()
	thread( PlayVoiceLines, HeroVoiceLines.FlashbackEndedVoiceLines )
end

function SetupPlayerUnitInFlashback()
	SetUnitProperty({ Property = "StartGraphic", Value = nil, DestinationId = CurrentRun.Hero.ObjectId })
	SetUnitProperty({ Property = "MoveGraphic", Value = "ZagreusWalk", DestinationId = CurrentRun.Hero.ObjectId })
	SetUnitProperty({ Property = "StopGraphic", Value = "ZagreusWalkStop", DestinationId = CurrentRun.Hero.ObjectId })
	SetUnitProperty({ Property = "Speed", Value = 110, DestinationId = CurrentRun.Hero.ObjectId })
	SetThingProperty({ Property = "Graphic", Value = "ZagreusIdle", DestinationId = CurrentRun.Hero.ObjectId })
end

function RestorePlayerUnitAfterFlashback()
	SetThingProperty({ Property = "Graphic", Value = "ZagreusIdle", DestinationId = CurrentRun.Hero.ObjectId })
	SetUnitProperty({ Property = "StartGraphic", Value = "ZagreusStart", DestinationId = CurrentRun.Hero.ObjectId })
	SetUnitProperty({ Property = "MoveGraphic", Value = "ZagreusRun", DestinationId = CurrentRun.Hero.ObjectId })
	SetUnitProperty({ Property = "StopGraphic", Value = "ZagreusStop", DestinationId = CurrentRun.Hero.ObjectId })
	SetThingProperty({ Property = "Graphic", Value = "ZagreusIdle", DestinationId = CurrentRun.Hero.ObjectId })
	SetUnitProperty({ Property = "Speed", Value = 540, DestinationId = CurrentRun.Hero.ObjectId })
end

function FlashbackPresentation()
	if GameState.Flags.InFlashback then
		HideCombatUI()
		AdjustColorGrading({ Name = "Sepia", Duration = 0.0 })
	end
end

function DoBiomePresentation()
	if not CurrentRun.CurrentRoom.UseBiomeMap then
		return
	end
	RunBiomePresentation( CurrentRun )
	wait(2.0)
	PlaySound({ Name = "/SFX/Menu Sounds/HadesTextDisappearFade" })
	FullScreenFadeOutAnimation()
	CleanupRunMapPresentation()
end

function RunBiomePresentation( currentRun )
	FullScreenFadeInAnimation()
	local runDepth = GetBiomeDepth( currentRun )

	ScreenAnchors.RunDepthDisplayAnchor = CreateScreenObstacle({ Name = "BlankObstacle", Group = "Overlay", X = ScreenCenterX, Y = ScreenCenterY })
	AdjustFullscreenBloom({ Name = "Off", Duration = 0.1 })

	local currentArea = currentRun.CurrentRoom.BiomeMapArea or currentRun.CurrentRoom.RoomSetName
	local nextArea = nil
	local cameraY = nil
	local scaleMap = 0.6

	if ScreenAnchors.BiomePresentation ~= nil then
		Destroy({Id = ScreenAnchors.BiomePresentation})
	end

	ScreenAnchors.BiomePresentation = CreateScreenObstacle({ Name = "rectangle01", Group = "Combat_UI", X = ScreenCenterX, Y = ScreenCenterY })
	SetScale({ Id = ScreenAnchors.BiomePresentation , Fraction = 10 })
	SetColor({ Id = ScreenAnchors.BiomePresentation , Color = Color.Black })
	SetAlpha({ Id = ScreenAnchors.BiomePresentation , Fraction = 1, Duration = 0 })

	CreateGroup({ Name = "MapBackgroundTexture", BlendMode = "Normal" })
	InsertGroupInFront({ Name = "MapBackgroundTexture", DestinationName = "Combat_UI" })
	CreateGroup({ Name = "MapBackground", BlendMode = "Normal" })
	InsertGroupInFront({ Name = "MapBackground", DestinationName = "MapBackgroundTexture" })
	CreateGroup({ Name = "MapLocales", BlendMode = "Normal" })
	InsertGroupInFront({ Name = "MapLocales", DestinationName = "MapBackground" })
	CreateGroup({ Name = "MapPin", BlendMode = "Normal" })
	InsertGroupInFront({ Name = "MapPin", DestinationName = "MapLocales" })

	local biomeMapBackgroundTexture = SpawnObstacle({ Name = "BiomeMapBackgroundTexture", Group = "MapBackgroundTexture", DestinationId = ScreenAnchors.RunDepthDisplayAnchor})
	local biomeMapBottom = SpawnObstacle({ Name = "BiomeMapBottom", Group = "MapBackground", DestinationId = ScreenAnchors.RunDepthDisplayAnchor})
	local biomeMapTop = SpawnObstacle({ Name = "BiomeMapTop", Group = "MapBackground", DestinationId = ScreenAnchors.RunDepthDisplayAnchor})
	local locationPin = SpawnObstacle({ Name = "BiomeMapLocationPin", Group = "MapPin", DestinationId = ScreenAnchors.RunDepthDisplayAnchor})

	DrawScreenRelative({ Id = biomeMapBackgroundTexture })
	DrawScreenRelative({ Id = biomeMapBottom })
	DrawScreenRelative({ Id = biomeMapTop })
	DrawScreenRelative({ Id = locationPin })

	SetScale({ Id = biomeMapBottom, Fraction = scaleMap })
	SetScale({ Id = biomeMapTop, Fraction = scaleMap })
	SetScale({ Id = locationPin, Fraction = scaleMap })

	Attach({ Id = biomeMapBottom, DestinationId = ScreenAnchors.RunDepthDisplayAnchor, OffsetX = 0, OffsetY = 680 * scaleMap})
	Attach({ Id = biomeMapTop, DestinationId = ScreenAnchors.RunDepthDisplayAnchor, OffsetX = 12, OffsetY = -680 * scaleMap })

	SetThingProperty({ DestinationId = biomeMapBackgroundTexture, Property = "Material", Value = "Unlit" })
	SetThingProperty({ DestinationId = biomeMapBottom, Property = "Material", Value = "Unlit" })
	SetThingProperty({ DestinationId = biomeMapTop, Property = "Material", Value = "Unlit" })
	local pinOffsetX = 0
	local pinOffsetY = 0
	local pinDestination = nil

	-- setup map art
	for index, area in pairs( BiomeMapGraphics ) do
		local mapGraphic = SpawnObstacle({ Name = area.MapGraphic, Group = "MapLocales", DestinationId = ScreenAnchors.RunDepthDisplayAnchor })
		SetScale({ Id = mapGraphic, Fraction = scaleMap })

		DrawScreenRelative({ Id = mapGraphic })
		Attach({ Id = mapGraphic, DestinationId = ScreenAnchors.RunDepthDisplayAnchor, OffsetX = area.OffsetX * scaleMap, OffsetY = area.OffsetY * scaleMap })
		SetThingProperty({ DestinationId = mapGraphic, Property = "Material", Value = "Unlit" })
		if area.Name == currentArea then
			--DebugPrint({ Text = "currentArea: " .. area.Name})

			for biomeListIndex, biomes in ipairs(BiomeList) do
				if BiomeList[biomeListIndex] == currentArea then
					nextArea = BiomeList[biomeListIndex + 1]
					--DebugPrint({ Text = "nextArea: " .. nextArea })
				end
			end

			cameraY = 540 - area.OffsetY * scaleMap + 200
 			Teleport({ Id = ScreenAnchors.RunDepthDisplayAnchor, OffsetX = 960, OffsetY = cameraY })
			Teleport({ Id = locationPin, DestinationId = mapGraphic, OffsetX = area.PinStartOffsetX * scaleMap, OffsetY = area.PinStartOffsetY * scaleMap })
		end
	end

	local pinMoveDuration = 3.5
	for index, area in pairs( BiomeMapGraphics ) do
		if area.Name == nextArea then
			pinOffsetX = area.PinOffsetX * scaleMap + area.OffsetX * scaleMap
			pinOffsetY = area.PinOffsetY * scaleMap + area.OffsetY * scaleMap
			pinMoveDuration = area.PinMoveDuration or pinMoveDuration
		end
	end

	PlaySound({ Name = "/SFX/Menu Sounds/HadesTextDisappearFade" })

	wait(0.6)
	Move({ Id = locationPin, DestinationId = ScreenAnchors.RunDepthDisplayAnchor, OffsetX = pinOffsetX, OffsetY = pinOffsetY, Duration = pinMoveDuration, EaseIn = 0, EaseOut = 1 })
	local pinMoveSoundId = PlaySound({ Name = "/Leftovers/Menu Sounds/DialogueLoop5" })
	wait(pinMoveDuration - 0.6)
	StopSound({ Id = pinMoveSoundId, Duration = 0.2 })
end

function CleanupRunMapPresentation()
	Destroy({ Ids = { ScreenAnchors.RunDepthDisplayAnchor } })
	Destroy({ Name = "Boxen" })
	Destroy({ Name = "MapBackgroundTexture" })
	Destroy({ Name = "MapBackground" })
	Destroy({ Name = "MapLocales" })
	Destroy({ Name = "MapPin" })
	Destroy({ Id = ScreenAnchors.BiomePresentation })
end

OnUsed{ "HouseBed01",
	function( triggerArgs )
		thread( MarkObjectiveComplete, "BedPrompt")
	end
}