function IsChaosRoom( roomName )

	local prefix = "RoomSecret"
	return roomName:sub(1, #prefix) == prefix

end

local checkShadows = false
function DoChaosRoomShadows( currentRun )
	local shadowIds = GetIds({ Name = "PlayerShadows" })
	local heroId = currentRun.Hero.ObjectId

	local inShadow = "InShadow"
	local outOfShadow = "OutOfShadow"
	checkShadows = true
	while( checkShadows ) do

		NotifyOnCollide({ Id = heroId, DestinationIds = shadowIds, Notify = inShadow })
		waitUntil( inShadow )
		SetThingProperty({ Property = "Material", Value = "Shadowed", DestinationId = currentRun.Hero.ObjectId })

		if checkShadows then
			NotifyNotColliding({ Id = heroId, DestinationIds = shadowIds, Notify = outOfShadow })
			waitUntil( outOfShadow )
			SetThingProperty({ Property = "Material", Value = "Unlit", DestinationId = currentRun.Hero.ObjectId })
		end

	end
end

function SetupRoomArt( currentRun, currentRoom )
	if IsChaosRoom( currentRoom.Name ) then
		thread( DoChaosRoomShadows, currentRun )
		CreateAnimation({ Name = "ReflectionBlob", DestinationId = currentRun.Hero.ObjectId, OffsetY = 100, Scale = 1 })
	end

	if currentRoom.FootstepAnimationL ~= nil then
		SwapAnimation({ Name = "FireFootstepL-Spawner", DestinationName = currentRoom.FootstepAnimationL })
	end
	if currentRoom.FootstepAnimationR ~= nil then
		SwapAnimation({ Name = "FireFootstepR-Spawner", DestinationName = currentRoom.FootstepAnimationR })
	end

	if currentRoom.SwapSounds ~= nil then
		for fromSound, toSound in pairs( currentRoom.SwapSounds ) do
			SwapSound({ Name = fromSound, DestinationName = toSound })
		end
	end

end

function TeardownRoomArt( currentRun, currentRoom )
	checkShadows = false
	SetThingProperty({ Property = "Material", Value = "Unlit", DestinationId = currentRun.Hero.ObjectId })
end