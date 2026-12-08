RoomDataOverrides =
{
	KioskMode =
	{
		Tartarus =
		{
			RoomSimple01 =
			{
				LinkedRoom = "A_Combat05",
			},
			A_Combat05 =
			{
				LinkedRoom = "A_Combat10",
				LegalEncounters = { "FL_Fight01" },
				RequiredCompletedRunSets = { 0 },
			},
			A_Combat10 =
			{
				LinkedRoom = "A_MiniBoss01",
				LegalEncounters = { "FL_Fight02" },
				RequiredCompletedRunSets = { 0 },
			},
			A_MiniBoss01 =
			{
				LinkedRoom = "A_MiniBoss01",
				LegalEncounters = { "MiniBossGrenadier" },
				ForceAtBiomeDepthMin = 3,
				ForceAtBiomeDepthMax = 3,
			},
			RoomPreRun =
			{
				UseBiomeMap = false,
			},
			RoomOpening =
			{
				LegalEncounters = { "OpeningEmpty", "FL_Fight03" },
			},
			A_MiniBoss01 =
			{
				--HealthGateRequirements = { Skip = true },
			},
		},
	},
}

function ProcessRoomDataOverrides()

	if GameState == nil then
		return
	end

	for overrideFlag, flagOverrideData in pairs( RoomDataOverrides ) do
		if GameState.Flags[overrideFlag] then
			for setName, overrideSetData in pairs( flagOverrideData ) do
				for roomName, overrideRoomData in pairs( overrideSetData ) do
					overrideRoomData.Name = roomName
					ProcessDirecetInheritance( overrideRoomData, RoomData[roomName] )
				end
				OverwriteTableKeys( RoomData, overrideSetData )
				OverwriteTableKeys( RoomSetData[setName], overrideSetData )
			end
		end
	end

end