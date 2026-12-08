function CheckAutoObjectiveSets( currentRun, checkTrigger )
	local setToShow = nil
	for objectiveSetName, objectiveSetInfo in pairs( ObjectiveSetData ) do
		local showSet = true
		if showSet and objectiveSetInfo.ManualActivationOnly then
			showSet = false
		end
		if showSet and not IsGameStateEligible( currentRun, objectiveSetInfo ) then
			showSet = false
		end
		if showSet and not IsObjectiveSetEligible( objectiveSetName, objectiveSetInfo, checkTrigger ) then
			showSet = false
		end

		if showSet then
			if setToShow ~= nil and ObjectiveSetData[setToShow].PriorityLevel ~= nil and objectiveSetInfo.PriorityLevel ~= nil then
				if objectiveSetInfo.PriorityLevel < ObjectiveSetData[setToShow].PriorityLevel then
					setToShow = objectiveSetName
				end
			else
				setToShow = objectiveSetName
			end
		end
	end

	if setToShow ~= nil then
		thread(ShowObjectiveSet, setToShow )
	end
end

function CheckObjectiveSet( objectiveSetName, checkTrigger )
	local objectiveSetInfo = ObjectiveSetData[objectiveSetName]
	if objectiveSetInfo == nil then
		--DebugPrint({ Text = "Objective Name: "..objectiveSetName.."does not exist!" })
		return
	end

	if GameState.ActiveObjectiveSet ~= nil and not objectiveSetInfo.OverrideExistingObjective then
		return
	end

	if not IsGameStateEligible( CurrentRun, objectiveSetInfo ) then
		return
	end
	if not IsObjectiveSetEligible( objectiveSetName, objectiveSetInfo, checkTrigger ) then
		return
	end

	thread( ShowObjectiveSet, objectiveSetName )
end

function IsObjectiveSetEligible( objectiveSetName, objectiveSetInfo, checkTrigger )
	if GameState.CompletedObjectiveSets[objectiveSetName] and not objectiveSetInfo.AllowRepeat then
		return false
	end
	if objectiveSetInfo.RequiredFalseObjectiveTriggers and Contains( objectiveSetInfo.RequiredFalseObjectiveTriggers, checkTrigger ) then
		return false
	end
	return true
end

function ShowObjectiveSet( objectiveSetName )
	ClearObjectives()

	local objectiveSetData = ObjectiveSetData[objectiveSetName]
	if objectiveSetData == nil then
		return
	end

	if objectiveSetData.StartDelay ~= nil and objectiveSetData.ObjectiveIndex == nil then
		objectiveSetData.IsDelaying = true
		wait( objectiveSetData.StartDelay, RoomThreadName )
		objectiveSetData.IsDelaying = false
		if not IsObjectiveSetEligible(objectiveSetName, objectiveSetData) or not IsGameStateEligible(CurrentRun, objectiveSetData) then
			return
		end
	end

	if objectiveSetData.ObjectiveIndex == nil then
		objectiveSetData.ObjectiveIndex = 1
	end

	DebugPrint({ Text = "Serving Objective Set: "..objectiveSetData.Name.." Step "..objectiveSetData.ObjectiveIndex })

	GameState.ActiveObjectiveSet = objectiveSetName
	for k, objectiveName in pairs( objectiveSetData.Objectives[objectiveSetData.ObjectiveIndex] ) do
		AddActiveObjective( objectiveName )
	end
	CreateObjectiveUI()
end

function ClearObjectives()
	ScreenAnchors.Objectives = nil
	HideObjectivesUI()
	CurrentRun.ActiveObjectives = {}
	GameState.ActiveObjectiveSet = nil
end

function AddActiveObjective( objectiveName, objectiveSetName )
	local objectiveData = ObjectiveData[objectiveName]
	objectiveData.Status = "Active"
	CurrentRun.ActiveObjectives[objectiveName] = objectiveData
end

function ShowObjective( objectiveData, objectId )
	local stringColor = Color.White
	if objectiveData.Status == "Complete" then
		stringColor = Color.DarkGray
	end

	local objectiveDistance = 690
	Teleport({ Id = objectId, UseCurrentLocation = true, DestinationIsScreenRelative = true, OffsetX = objectiveDistance })
	PlaySound({ Name = "/SFX/Menu Sounds/ObjectiveActivateShk", Id = objectId })
	CreateTextBox({ Id = objectId, Text = objectiveData.Description, OffsetX = 30, Color = Color.Yellow, FadeOpacity = 0.0,
					Font = "AlegreyaSansSCExtraBold", FontSize = 64, ShadowRed = 0, ShadowBlue = 0, ShadowGreen = 0,
					OutlineColor = {0, 0, 0, 1}, OutlineThickness = 3,
					LuaKey = objectiveData.LuaKey, LuaValue = objectiveData.StartingLuaValue,
					ShadowAlpha = 1.0, ShadowBlur = 0, ShadowOffsetY = 3, ShadowOffsetX = 0, Justification = "Left", TextSymbolScale = 1.05 })
	wait( 0.2, RoomThreadName )
	ModifyTextBox({ Id = objectId, ScaleTarget = 0.4, ScaleDuration = 0.65, ColorTarget = stringColor, ColorDuration = 0.5, FadeOpacity = 1.0 })
	wait( 1.3, RoomThreadName )
	PlaySound({ Name = "/SFX/Menu Sounds/ObjectiveActivateShk2", Id = objectId, Delay = 0.25 })
	Move({ Id = objectId, Distance = objectiveDistance, Angle = 180, Duration = 0.425 })

end

function UpdateObjective( objectiveName, luaKey, luaValue, args )
	args = args or {}
	local objectiveData = ObjectiveData[objectiveName]
	ModifyTextBox({ Id = objectiveData.ObjectId, LuaKey = luaKey, LuaValue = luaValue, })

	if args.Pulse then
		ModifyTextBox({ Id = objectiveData.ObjectId, ColorTarget = {1, 0.8, 0, 1}, ColorDuration = 0.2 })
		ModifyTextBox({ Id = objectiveData.ObjectId, ColorTarget = {1, 1, 1, 1}, ColorDuration = 0.5, Delay = 0.2 })
		thread(PulseText, {Id = objectiveData.ObjectId, ScaleOriginal = 0.4, ScaleTarget = 0.55, ScaleDuration = 0.5, HoldDuration = 0.0})
	end
end

function UpdateObjectiveDescription(objectiveName, newDescription, luaKey, startingLuaValue)
	local objectiveData = ObjectiveData[objectiveName]
	ModifyTextBox({ Id = objectiveData.ObjectId, Text = newDescription, LuaKey = luaKey, LuaValue = luaValue, })
end

function CreateObjectiveUI()
	if ScreenAnchors.Objectives == nil then
		ScreenAnchors.Objectives = {}
	end

	local startOffsetY = 790
	local k = 1
	local objectiveSet = ObjectiveSetData[GameState.ActiveObjectiveSet]
	for k, objectiveName in ipairs( objectiveSet.Objectives[objectiveSet.ObjectiveIndex] ) do
		local objectiveData = CurrentRun.ActiveObjectives[objectiveName]
		if ScreenAnchors.Objectives == nil or CurrentRun.ActiveObjectives[objectiveName] == nil then
			-- Requested hidden mid-loop
			break
		end
		if objectiveData.Status ~= nil and objectiveData.Status ~= "Complete" then
			startOffsetY = startOffsetY + 45
			ScreenAnchors.Objectives[k] = CreateScreenObstacle({ Name = "BlankObstacle", Group = "Events", X = 40, Y = startOffsetY })
			objectiveData.ObjectId = ScreenAnchors.Objectives[k]

			if objectiveData.Status == "Active" then
				SetAnimation({ DestinationId = ScreenAnchors.Objectives[k], Name = "RadioButton_Unselected" })
				CreateAnimation({ DestinationId = ScreenAnchors.Objectives[k], Name = "BoonOrbSpawn2" })
			else
				SetAnimation({ DestinationId = ScreenAnchors.Objectives[k], Name = "RadioButton_Selected" })
			end
			thread( ShowObjective, objectiveData, ScreenAnchors.Objectives[k] )
			wait( 0.2, RoomThreadName )
			k = k + 1
		end
	end
end

function MarkObjectiveComplete( objectiveName )
	local objectiveData = CurrentRun.ActiveObjectives[objectiveName]
	if objectiveData == nil then
		return
	end

	if objectiveData.Status == "Active" then
		--DebugPrint({ Text = "Let's complete "..objectiveData.Name })
		objectiveData.Status = "Complete"
		SetAnimation({ DestinationId = objectiveData.ObjectId, Name = "RadioButton_Selected" })
		PlaySound({ Name = "/SFX/Menu Sounds/ObjectiveCompletedSparkles", Id = objectiveData.ObjectId })
		ModifyTextBox({ Id = objectiveData.ObjectId, ScaleTarget = 0.65, ScaleDuration = 0.15, ColorTarget = Color.Gold, ColorDuration = 0.15 })
		wait( 0.5, RoomThreadName )
		ModifyTextBox({ Id = objectiveData.ObjectId, ScaleTarget = 0.4, ScaleDuration = 1.25, ColorTarget = Color.DarkOliveGreen, ColorDuration = 1.25 })
	end
	wait( 0.52, RoomThreadName )
	CheckActiveObjectivesStatus()
end

function MarkObjectiveFailed( objectiveName )
	local objectiveData = CurrentRun.ActiveObjectives[objectiveName]
	if objectiveData == nil then
		return
	end

	if objectiveData.Status == "Active" then
		--DebugPrint({ Text = "Let's complete "..objectiveData.Name })
		objectiveData.Status = "Complete"
		SetAnimation({ DestinationId = objectiveData.ObjectId, Name = "RadioButton_Selected" })
		PlaySound({ Name = "/SFX/Menu Sounds/ObjectiveCompletedSparkles", Id = objectiveData.ObjectId })
		ModifyTextBox({ Id = objectiveData.ObjectId, ScaleTarget = 0.65, ScaleDuration = 0.15, ColorTarget = Color.Red, ColorDuration = 0.15 })
		wait( 0.5, RoomThreadName )
		ModifyTextBox({ Id = objectiveData.ObjectId, ScaleTarget = 0.45, ScaleDuration = 1.25, ColorTarget = Color.DarkSlateGray, ColorDuration = 1.25 })
	end
	wait( 0.52, RoomThreadName )
	CheckActiveObjectivesStatus()
end

function CheckActiveObjectivesStatus()
	local currentCompletedObjectives = 0
	local totalActiveObjectives = TableLength( CurrentRun.ActiveObjectives )
	for objectId, objectiveData in pairs( CurrentRun.ActiveObjectives ) do
		if objectiveData.Status == "Complete" then
			currentCompletedObjectives = currentCompletedObjectives + 1
		end
	end

	if currentCompletedObjectives == totalActiveObjectives then
		local objectiveSetName = GameState.ActiveObjectiveSet
		local objectiveSetData = ObjectiveSetData[objectiveSetName]
		if objectiveSetData == nil then
			ClearObjectives()
			return
		end
		if objectiveSetData.IsDelaying then
			return
		end
		ClearObjectives()
		if objectiveSetData.ObjectiveIndex == nil then
			objectiveSetData.ObjectiveIndex = 1
		end
		objectiveSetData.ObjectiveIndex = objectiveSetData.ObjectiveIndex + 1
		if objectiveSetData.ObjectiveIndex <= TableLength(objectiveSetData.Objectives) then
			ShowObjectiveSet(objectiveSetName)
		else
			GameState.CompletedObjectiveSets[objectiveSetName] = true
			if objectiveSetData.AllowRepeat then
				objectiveSetData.ObjectiveIndex = 1
			end
		end
	end
end

function HideObjectivesUI()
	for objectiveName, objectiveData in pairs( CurrentRun.ActiveObjectives ) do
		SetAlpha({ Id = objectiveData.ObjectId, Fraction = 0, Duration = 0.3 })
		ModifyTextBox({ Id = objectiveData.ObjectId, FadeTarget = 0, FadeDuration = 0.3 })
	end
end

function ShowObjectivesUI()
	for objectiveName, objectiveData in pairs( CurrentRun.ActiveObjectives ) do
		SetAlpha({ Id = objectiveData.ObjectId, Fraction = 1, Duration = 0.3 })
		ModifyTextBox({ Id = objectiveData.ObjectId, FadeTarget = 1, FadeDuration = 0.3 })
	end
end