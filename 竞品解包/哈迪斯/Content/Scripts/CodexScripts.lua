function CodexInit()
	CodexStatus = CodexStatus or {}
	CodexStatus.SelectedChapterName = CodexStatus.SelectedChapterName or "Loot"
	CodexStatus.SelectedEntryNames = {}
	UnlockExistingEntries()
end

local updatedUnselectedColor = Color.CodexUnread
local selectedColor = Color.White
local unselectedColor = Color.CodexTitleUnselected
local lockedColor = Color.Gray

local selectedFont = "AlegreyaSansSCBold"
local unselectedFont = "AlegreyaSansSCRegular"

function IncrementCodexValue( chapterName, entryName )
	if not CodexStatus.Enabled then
		return
	end

	if Codex[chapterName] == nil or Codex[chapterName].Entries[entryName] == nil then
		return
	end

	if chapterName == nil or entryName == nil then
		return
	end
	if CodexStatus[chapterName] == nil then
		CodexStatus[chapterName] = {}
	end
	if CodexStatus[chapterName][entryName] == nil then
		CodexStatus[chapterName][entryName] = {}
	end

	IncrementTableValue(CodexStatus[chapterName][entryName], "Amount")
end

function CheckCodexUnlock( chapterName, entryName, skipIncrement )
	if Codex[chapterName] == nil or Codex[chapterName].Entries[entryName] == nil then
		return
	end

	if not skipIncrement then
		IncrementCodexValue( chapterName, entryName )
	end

	if Codex[chapterName].Entries[entryName] ~= nil then
		local threshold = 0
		for index, entry in ipairs( Codex[chapterName].Entries[entryName].Entries ) do
			local nextThreshold = entry.UnlockThreshold or 0
			threshold = threshold + nextThreshold
			if entry.UnlockThreshold == nil or GetCodexEntryAmount( chapterName, entryName ) >= threshold then
				UnlockCodexEntry( chapterName, entryName, index, skipToast )
			end
		end
	end
end

function GetCodexEntryAmount( chapterName, entryName )
	if chapterName == nil or entryName == nil then
		return
	end
	if CodexStatus[chapterName] == nil then
		CodexStatus[chapterName] = {}
	end
	if CodexStatus[chapterName][entryName] == nil then
		CodexStatus[chapterName][entryName] = {}
	end
	return CodexStatus[chapterName][entryName].Amount or 0
end

function UnlockExistingEntries()
	for chapterName, chapterData in pairs(Codex) do
		for entryName, entryData in pairs(Codex[chapterName].Entries) do
			if entryData.Entries[1].UnlockThreshold == nil then
				UnlockCodexEntry(chapterName, entryName, 1, true )
			end
		end
	end
end

function UnlockCodexEntry( chapterName, entryName, entryIndex, skipToast )

	if chapterName == nil or entryName == nil then
		return
	end

	if CodexStatus[chapterName] == nil then
		CodexStatus[chapterName] = {}
	end
	if CodexStatus[chapterName][entryName] == nil then
		CodexStatus[chapterName][entryName] = {}
	end

	if CodexStatus[chapterName][entryName][entryIndex] == nil then
		CodexStatus[chapterName][entryName][entryIndex] = {}
	end

	if CodexStatus[chapterName][entryName][entryIndex].Unlocked then
		-- Already unlocked
		return
	end

	CodexStatus[chapterName][entryName][entryIndex].Unlocked = true

	-- Auto-select
	CodexStatus.SelectedChapterName = chapterName
	CodexStatus.SelectedEntryNames[chapterName] = entryName

	-- New Status
	CodexStatus[chapterName].New = true
	CodexStatus[chapterName][entryName].New = true

	local entryData = Codex[chapterName].Entries[entryName]
	entryData.Message = entryData.UnlockMessage or "Codex_EntryUnlocked"
	if not skipToast and CodexStatus.Enabled then
		thread( ShowCodexUpdate )
		-- thread( Toast, entryData )
	end

end

function SelectCodexEntry( selectedEntryName )
	if not CodexStatus.Enabled then
		return
	end

	for chapterName, chapterData in pairs(Codex) do
		for entryName, entryData in pairs(chapterData.Entries) do
			if entryName == selectedEntryName then
				CodexStatus.SelectedChapterName = chapterName
				if CodexStatus.SelectedEntryNames == nil then
					CodexStatus.SelectedEntryNames = {}
				end
				CodexStatus.SelectedEntryNames[chapterName] = entryName
				return
			end
		end
	end
end

function GetSortedCodex()
	local sortedCodex = {}
	local orphans = {}
	for key in pairs(Codex) do
		if GetKey(CodexOrdering.Order, key) ~= nil then
			sortedCodex[GetKey(CodexOrdering.Order, key)] = key
		else
			table.insert(orphans, key)
		end
	end
	table.sort(orphans)
	for _, key in pairs(orphans) do
		table.insert(sortedCodex, key)
	end
	return sortedCodex
end

function HasNewEntries()
	for chapterName, chapterData in pairs(Codex) do
		for entryName in pairs(Codex[chapterName].Entries) do
			if chapterData.Entries[entryName].New then
				return true
			end
		end
	end
	return false
end

function SelectNearbyUnlockedEntry()
	local nearbyId = GetClosest({ Id = CurrentRun.Hero.ObjectId, DestinationNames = { "NPCs", "ConsumableItems", "Loot", "EnemyTeam" }, Distance = 600 })
	local nearbyName = GetName({ Id = nearbyId })
	if nearbyName ~= nil then
		for chapterName, chapterData in pairs(Codex) do
			for entryName in pairs(Codex[chapterName].Entries) do
				if entryName == nearbyName and CodexStatus[chapterName] and CodexStatus[chapterName][entryName] and CodexStatus[chapterName][entryName][1] and CodexStatus[chapterName][entryName][1].Unlocked then
					CodexStatus.SelectedChapterName = chapterName
					CodexStatus.SelectedEntryNames[chapterName] = nearbyName
					return
				end
			end
		end
	end
end

--[[
Due to slight differences in organization between chapters and entries
a separate function was created to sort entries. Bug Alice to sweep this up.
]]--
function GetSortedCodexSubcategory(subcategory)
	local sortedSubcategory = {}
	local orphans = {}
	for key in pairs(Codex[subcategory].Entries) do
		if GetKey(CodexOrdering[subcategory].Order, key) ~= nil then
			sortedSubcategory[GetKey(CodexOrdering[subcategory].Order, key)] = key
		else
			table.insert(orphans, key)
		end
	end
	table.sort(orphans)
	for _, key in pairs(orphans) do
		table.insert(sortedSubcategory, key)
	end
	return sortedSubcategory
end

function OpenCodexScreen()
	if not CodexStatus.Enabled then
		return
	end
	if IsScreenOpen("Codex") then
		return
	end

	OnScreenOpened({Flag = "Codex"})
	
	CancelOpeningCodex()

	FreezePlayerUnit()
	EnableShopGamepadCursor()
	SetConfigOption({ Name = "GamepadCursorFreeFormSelect", Value = false })
	HideCombatUI()

	if not HasNewEntries() then
		SelectNearbyUnlockedEntry()
	end

	CodexUI.Screen = { Components = {} }

	local screen = CodexUI.Screen
	local components = screen.Components

	components.BackgroundTint = CreateScreenComponent({ Name = "rectangle01", X = ScreenCenterX, Y = ScreenCenterY, Group = "Combat_Menu" })
	SetScale({ Id = components.BackgroundTint.Id, Fraction = 10 })
	SetColor({ Id = components.BackgroundTint.Id, Color = Color.Black })
	SetAlpha({ Id = components.BackgroundTint.Id, Fraction = 0.5, Duration = 0 })


	components.Background = CreateScreenComponent({ Name = "CodexBackground", X = ScreenCenterX, Y = ScreenCenterY, Group = "Combat_Menu" })
	wait(0.25)
	components.CloseButton = CreateScreenComponent({ Name = "ButtonClose", Scale = 0.7, Sound = "/SFX/Menu Sounds/GodBoonMenuClose", Group = "Combat_Menu" })
	Attach({ Id = components.CloseButton.Id, DestinationId = components.Background.Id, OffsetX = 800, OffsetY = -460 })
	components.CloseButton.OnPressedFunctionName = "CloseCodexScreen"
	components.CloseButton.ControlHotkey = "Cancel"

	PlaySound({ Name = "/Leftovers/Menu Sounds/EmoteExcitement" })

	-- Title
	CreateTextBox({ Id = components.Background.Id, Text = "Codex_Title",
			Font = "SpectralSCLightTitling", FontSize = "32", Color = Color.White,
			OffsetX = -45, OffsetY = -460, Justification = "Center" })

	local chapterSpacing = 205
	local chapterX = 480
	local chapterY = 205

	local sortedCodex = GetSortedCodex( Codex )
	screen.ChapterButtonIds = {}
	for index=1, #sortedCodex do
		local chapterName = sortedCodex[index]
		local chapterData = Codex[chapterName]
		components[chapterName] = CreateScreenComponent({ Name = "ButtonCodexTab", X = chapterX, Y = chapterY, Sound = "/SFX/Menu Sounds/GeneralWhooshMENU", Group = "Combat_Menu" })
		components[chapterName].ChapterName = chapterName
		components[chapterName].ChapterData = chapterData
		components[chapterName].ChapterXLocation = chapterX
		components[chapterName].ChapterYLocation = chapterY
		components[chapterName].OnPressedFunctionName = "CodexOpenChapter"
		table.insert( screen.ChapterButtonIds, components[chapterName].Id )
		SetAlpha({ Id = components[chapterName].Id, Fraction = 0.01})

		local textColor = unselectedColor
		local textFont = unselectedFont
		if chapterName == CodexStatus.SelectedChapterName then
			textColor = selectedColor
			textFont = selectedFont
			CodexOpenChapter( screen, components[chapterName], true )
			TeleportCursor({ OffsetX = chapterX, OffsetY = chapterY })
		end
		if chapterData.New then
			textColor = updatedUnselectedColor
		end

		CreateTextBox({
			Id = components[chapterName].Id,
			Text = chapterData.TitleText,
			FontSize = 22,
			Color = textColor,
			Font = textFont,
			ShadowBlur = 0,
			ShadowColor = {0,0,0,1},
			ShadowOffset = {3, 3},
		})

		chapterX = chapterX + chapterSpacing

	end

	screen.KeepOpen = true
	thread( HandleChapterTabInput, screen )
	thread( HandleEntryTabInput, screen )
	HandleScreenInput( screen )

end

function CodexOpenChapter( screen, button, firstOpen )

	if button.ChapterName == CodexStatus.SelectedChapterName and not firstOpen then
		-- Already open
		return
	end
	CodexCloseChapter( screen, CodexStatus.SelectedChapterName, Codex[CodexStatus.SelectedChapterName] )
	CodexStatus.SelectedChapterName = button.ChapterName

	ModifyTextBox({ Id = screen.Components[button.ChapterName].Id, Color = selectedColor, Font = selectedFont })
	PlaySound({ Name = "/SFX/Menu Sounds/GeneralWhooshMENU", Id = button.Id })

	local entryX = 510
	local startingEntryY = 160
	local entryY = 120

	button.EntryButtonIds = {}
	local sortedCategory = GetSortedCodexSubcategory( button.ChapterName )
	for index, entryName in pairs(sortedCategory) do
		local entryData = button.ChapterData.Entries[entryName]
		screen.Components[entryName] = CreateScreenComponent({ Name = "ButtonCodexTab", X = entryX, Y = startingEntryY + entryY, Scale = 0.8, Sound = "/SFX/Menu Sounds/GeneralWhooshMENU", Group = "Combat_Menu" })
		screen.Components[entryName].ChapterName = button.ChapterName
		screen.Components[entryName].EntryName = entryName
		screen.Components[entryName].EntryData = entryData
		screen.Components[entryName].OnPressedFunctionName = "CodexOpenEntry"
		screen.Components[entryName].Sound = "/SFX/Menu Sounds/GeneralWhooshMENU"
		screen.Components[entryName].EntryXLocation = entryX
		screen.Components[entryName].EntryYLocation = startingEntryY + entryY
		table.insert( button.EntryButtonIds, screen.Components[entryName].Id )

		SetAlpha({ Id = screen.Components[entryName].Id, Fraction = 0.01 })

		local textColor = unselectedColor
		local textFont = unselectedFont

		if entryName == CodexStatus.SelectedEntryNames[button.ChapterName] then
			entryData.New = nil
			CodexOpenEntry( screen, screen.Components[entryName] )
			textColor = selectedColor
			textFont = unselectedFont
		end

		local chapterStatus = CodexStatus[button.ChapterName]
		local text = nil
		-- If one entry is unlocked, then the button is clickable
		for index, unlockPortion in pairs(entryData.Entries) do
			if text == nil and chapterStatus ~= nil and
				chapterStatus[entryName] ~= nil and
				chapterStatus[entryName][index] ~= nil and
				chapterStatus[entryName][index].Unlocked then
					text = entryName
			end
		end

		if chapterStatus == nil or chapterStatus[entryName] == nil or text == nil then
			text = "Codex_EntryLocked"
			textColor = lockedColor
			UseableOff({ Id = screen.Components[entryName].Id })
		else
			if chapterStatus[entryName].New then
				screen.Components[entryName].UnreadStarId = CreateScreenObstacle({ Name = "CodexUnreadStar", X = entryX + 10, Y = startingEntryY + entryY, Group = "Combat_Menu" })
				textColor = updatedUnselectedColor
			end
			if CodexStatus.SelectedEntryNames == nil then
				CodexStatus.SelectedEntryNames = {}
			end
			if chapterStatus[entryName][1].Unlocked and CodexStatus.SelectedEntryNames[button.ChapterName] == nil then
				CodexOpenEntry( screen, screen.Components[entryName] )
			end
		end

		CreateTextBox({
			Id = screen.Components[entryName].Id,
			Text = text,
			FontSize = 20,
			Color = textColor,
			Font = textFont,
			ShadowBlur = 0,
			ShadowColor = {0,0,0,1},
			ShadowOffset = {3, 3},
			Justification = "Right"
		})

		entryY = entryY + 50

	end


	UpdateChapterEntryArrows( screen )
end

function CodexOpenEntry( screen, button )

	if button.EntryName == CodexStatus.SelectedEntryNames[button.ChapterName] and screen.Components.EntryText ~= nil then
		-- Already open
		return
	end
	CodexCloseEntry( screen, CodexStatus.SelectedEntryNames[button.ChapterName] )
	CodexStatus.SelectedEntryNames[button.ChapterName] = button.EntryName

	local chapterStatus = CodexStatus[button.ChapterName]
	chapterStatus[button.EntryName].New = false
	Destroy({ Id = screen.Components[button.EntryName].UnreadStarId })
	screen.Components[button.EntryName].UnreadStarId = nil

	ModifyTextBox({ Id = screen.Components[button.EntryName].Id, Color = selectedColor, Font = selectedFont })

	screen.Components.Image = CreateScreenComponent({ Name = "BlankObstacle", X = 680, Y = 596, Scale = 1.0, Group = "Combat_Menu" })
	SetAlpha({ Id = screen.Components.Image.Id, Fraction = 1 })
	if button.EntryData.Image ~= nil then
		SetAnimation({ DestinationId = screen.Components.Image.Id, Name = button.EntryData.Image })
	end

	screen.Components.EntryTitle = CreateScreenComponent({ Name = "BlankObstacle", X = 620, Y = 290, Group = "Combat_Menu" })
	screen.Components.EntryText = CreateScreenComponent({ Name = "BlankObstacle", X = 780, Y = 350, Group = "Combat_Menu" })
	CreateRelationshipBar( screen, button.EntryName )
	HandleRelationshipChanged( screen, button.ChapterName, button.EntryName )

	local text = ""
	local complete = true
	local threshold = 0
	local nextThreshold = true
	local currentUnlockAmount = GetCodexEntryAmount( button.ChapterName, button.EntryName ) or 0
	for index, unlockPortion in ipairs(button.EntryData.Entries) do
		if chapterStatus ~= nil and
			chapterStatus[button.EntryName] ~= nil and
			chapterStatus[button.EntryName][index] ~= nil then
				if chapterStatus[button.EntryName][index].Unlocked then
					text = GetDisplayName({ Text = unlockPortion.Text }) .. " "
					if Codex[button.ChapterName].Entries[button.EntryName].Entries[index].UnlockThreshold then
						currentUnlockAmount = currentUnlockAmount - Codex[button.ChapterName].Entries[button.EntryName].Entries[index].UnlockThreshold
					end
				end
		else
			-- displays next unlock threshold rather than final unlock threshold
			if nextThreshold and Codex[button.ChapterName].Entries[button.EntryName].Entries[index].UnlockThreshold then
				threshold = Codex[button.ChapterName].Entries[button.EntryName].Entries[index].UnlockThreshold - currentUnlockAmount
				complete = false
				nextThreshold = false
			end
		end
	end

	if complete then
		text = text .. " \\n " .. GetDisplayName({Text = "Codex_Complete"})
	else
		local unlockType = Codex[button.ChapterName].Entries[button.EntryName].UnlockType
		if unlockType == nil then
			unlockType = Codex[button.ChapterName].UnlockType
		end
		text = text .. " \\n " .. GetDisplayName({Text = "Codex_"..tostring(unlockType).."_Locked"})
	end

	CreateTextBox({
		Id = screen.Components.EntryText.Id,
		Text = text,
		Color = Color.CodexText,
		Font = "AlegreyaSansRegular",
		FontSize = 20,
		LuaKey = "TempTextData",
		LuaValue = { Amount = threshold, Name = button.EntryName},
		ShadowBlur = 0,
		ShadowColor = {0,0,0,1},
		ShadowOffset = {0, 2},
		Justification = "Left",
		VerticalJustification = "Top",
		Width = 820,
		LineSpacingBottom = 10,
	})

	CreateTextBox({
		Id = screen.Components.EntryTitle.Id,
		Text = button.EntryName,
		FontSize = 38,
		Color = Color.Black,
		Font = "AlegreyaSansSCLight",
		ShadowColor = {0,0,0,0},
		Justification = "LEFT",
	})

	UpdateChapterEntryArrows( screen )
end

function CodexCloseChapter( screen, chapterName, chapterData )

	for entryName, entryData in pairs( chapterData.Entries ) do
		if screen.Components[entryName] ~= nil then
			if screen.Components[entryName].UnreadStarId then
				Destroy({ Id = screen.Components[entryName].UnreadStarId })
				screen.Components[entryName].UnreadStarId = nil
			end
			Destroy({ Id = screen.Components[entryName].Id })
			screen.Components[entryName] = nil
		end
	end

	ModifyTextBox({ Id = screen.Components[chapterName].Id, Color = unselectedColor, Font = unselectedFont })

	CodexCloseEntry( screen )

end

function CodexCloseEntry( screen, entryName )

	if screen.Components.EntryText ~= nil then
		Destroy({ Id = screen.Components.EntryText.Id })
		screen.Components.EntryText = nil
	end

	if screen.Components.EntryTitle ~= nil then
		Destroy({ Id = screen.Components.EntryTitle.Id })
		screen.Components.EntryText = nil
	end

	if screen.RelationshipBar ~= nil then
		Destroy({ Id = screen.Components.RelationshipBar.Id })
		screen.Components.RelationshipBar = nil
	end

	if screen.Components.RelationshipIcons then
		for i, componentId in pairs(screen.Components.RelationshipIcons) do
			Destroy({Id = componentId })
		end
		screen.Components.RelationshipIcons = nil
	end

	if screen.Components.Image ~= nil then
		Destroy({ Id = screen.Components.Image.Id })
		screen.Components.Image = nil
	end

	if entryName ~= nil and screen.Components[entryName] ~= nil then
		ModifyTextBox({ Id = screen.Components[entryName].Id, Color = unselectedColor, Font = unselectedFont })
	end

end

function CloseCodexScreen( screen, button )
	if screen == nil then
		screen = CodexUI.Screen
	end

	Destroy({ Id = CodexUI.ChapterArrowId })
	CodexUI.ChapterArrowId = nil
	Destroy({ Id = CodexUI.EntryArrowId })
	CodexUI.EntryArrowId = nil

	CodexCloseChapter(screen, CodexStatus.SelectedChapterName, Codex[CodexStatus.SelectedChapterName] )

	SetAnimation({ DestinationId = screen.Components.Background.Id, Name = "CodexBackgroundOut"})

	wait(0.125)

	DisableShopGamepadCursor()
	SetConfigOption({ Name = "GamepadCursorFreeFormSelect", Value = true })
	CloseScreen( GetAllIds( screen.Components ) )

	PlaySound({ Name = "/SFX/Menu Sounds/GeneralWhooshMENU" })
	UnfreezePlayerUnit()
	ShowCombatUI()
	screen.KeepOpen = false
	CodexUI.Screen = nil
	OnScreenClosed({Flag = "Codex"})
end

function UpdateChapterEntryArrows( screen )
	if CodexStatus.SelectedChapterName == nil or CodexStatus.SelectedEntryNames[CodexStatus.SelectedChapterName] == nil then
		return
	end

	if CodexUI.ChapterArrowId == nil then
		CodexUI.ChapterArrowId = CreateScreenObstacle({ Name = "BlankObstacle", X = -100, Y = -100, Group = "Combat_Menu" })
		SetAnimation({ DestinationId = CodexUI.ChapterArrowId, Name = "CodexChapterArrow"})
	end

	if CodexUI.EntryArrowId == nil then
		CodexUI.EntryArrowId = CreateScreenObstacle({ Name = "BlankObstacle", X = -100, Y = -100, Group = "Combat_Menu" })
		SetAnimation({ DestinationId = CodexUI.EntryArrowId, Name = "CodexEntryArrow"})
	end

	if CodexStatus.SelectedChapterName == nil then
		return
	end

	Teleport({Id = CodexUI.ChapterArrowId, OffsetX = screen.Components[CodexStatus.SelectedChapterName].ChapterXLocation, OffsetY = screen.Components[CodexStatus.SelectedChapterName].ChapterYLocation + 20})

	local entry = screen.Components[CodexStatus.SelectedEntryNames[CodexStatus.SelectedChapterName]]
	Teleport({Id = CodexUI.EntryArrowId, OffsetX = entry.EntryXLocation + 40, OffsetY = entry.EntryYLocation})

end

function HandleChapterTabInput( screen )

	while screen.KeepOpen do
		local notifyName = "ChapterTabInput"

		NotifyOnControlPressed({ Names = { "Left", "Right" }, Notify = notifyName })
		waitUntil( notifyName )
		local angle = 0
		local direction = NotifyResultsTable[notifyName]
		if direction == "Left" then
			angle = 180
		end
		CursorSelectInDirection({ Id = screen.Components[CodexStatus.SelectedChapterName].Id, DestinationIds = screen.ChapterButtonIds, Angle = angle })
		wait(0.01)
	end

end


function HandleEntryTabInput( screen )

	while screen.KeepOpen do
		local notifyName = "EntryTabInput"

		NotifyOnControlPressed({ Names = { "Up", "Down" }, Notify = notifyName })
		waitUntil( notifyName )
		local angle = 90
		local direction = NotifyResultsTable[notifyName]
		if direction == "Down" then
			angle = 270
		end
		local chapterButton = screen.Components[CodexStatus.SelectedChapterName]
		local currentEntryButton = screen.Components[CodexStatus.SelectedEntryNames[CodexStatus.SelectedChapterName]]
		if chapterButton ~= nil and currentEntryButton ~= nil then
			CursorSelectInDirection({ Id = currentEntryButton.Id, DestinationIds = chapterButton.EntryButtonIds, Angle = angle })
		end
		wait(0.01)
	end
end

function CreateRelationshipBar( screen, entryName )
	if GameState.Gift[entryName] == nil then
		return
	end
	if screen.Components.RelationshipBar == nil then
		screen.Components.RelationshipBar = CreateScreenComponent({ Name = "BlankObstacle", X = 1100, Y = 290, Group = "Combat_Menu" })
	end

	screen.Components.RelationshipIcons = {}

	local locked = false
	local iconXSpacer = CodexUI.SpacerX
	local barOffsetX = -1 * GameState.Gift[entryName].Maximum * iconXSpacer
	local baseOffsetX = CodexUI.BaseIconOffsetX
	for i = 1, GameState.Gift[entryName].Maximum do
		local key = "Level" .. i
		local name = "FilledHeartWithGiftIcon"
		if GameState.Gift[entryName].Value >= i then
			if GiftData[entryName][key] ~= nil and GiftData[entryName][key].Gift  ~= nil then
				name = "FilledHeartWithGiftIcon"
			else
				name = "FilledHeartIcon"
			end
		elseif GameState.Gift[entryName].Locked == nil or i < GameState.Gift[entryName].Locked then
			if GiftData[entryName][key] ~= nil and GiftData[entryName][key].Gift ~= nil then
				name = "EmptyHeartWithGiftIcon"
			else
				name = "EmptyHeartIcon"
			end
		else
			name = "LockedHeartIcon"
		end
		local newIconId = CreateScreenComponent({ Name = "BlankObstacle", Group = "Combat_Menu" }).Id
		table.insert(screen.Components.RelationshipIcons, newIconId)
		Attach({ Id = newIconId, DestinationId = screen.Components.RelationshipBar.Id })
		local offsetY = 0
		SetAnimation({ Name = name, DestinationId = newIconId, Scale = 0.5, OffsetY = offsetY, OffsetX = baseOffsetX + barOffsetX + i * iconXSpacer})
	end
end

function HandleRelationshipChanged( screen, chapterName, entryName )
	if GameState.Gift[entryName] == nil then
		return
	end

	local currentGiftLevel = GameState.Gift[entryName].Value
	local previousGiftLevel = CodexStatus[chapterName][entryName].LastCodexGiftLevel or 0
	if currentGiftLevel ~= previousGiftLevel then
		for i, componentId in pairs(screen.Components.RelationshipIcons) do
			if i <= currentGiftLevel then
				RelationshipChangedPresentation( componentId, i, i == currentGiftLevel )
			end
		end
	end
	CodexStatus[chapterName][entryName].LastCodexGiftLevel = GameState.Gift[entryName].Value
end

local codexHeld = false
local codexOpenAnims = { "PortraitRespawnFillHalfSec", "PortraitRespawnComplete" }
function BeginOpeningCodex()

	if not CodexStatus.Enabled then
		return
	end
	if codexHeld then
		return
	end

	codexHeld = true
	local codexTicks = 0
	local codexDisplayOffsetY = -190

	ScreenAnchors.CodexDisplayId = SpawnObstacle({ Name = "BlankObstacle", Group = "Events", DestinationId = CurrentRun.Hero.ObjectId })
	Attach({ Id = ScreenAnchors.CodexDisplayId, DestinationId = CurrentRun.Hero.ObjectId })

	while codexHeld and not AreScreensActive() do

		codexTicks = codexTicks + 1
		if codexTicks == 1 then
			CreateAnimation({ Name = "PortraitRespawnFillHalfSec", DestinationId = ScreenAnchors.CodexDisplayId, OffsetX = 0, OffsetY = codexDisplayOffsetY, Scale = 0.5 })

			CreateTextBox({ Id = ScreenAnchors.CodexDisplayId, Text = "Codex_Opening", FontSize = 16, OffsetX = 0, OffsetY = codexDisplayOffsetY + 40, Color = Color.Gold, Font = "AlegreyaSCRegular", ShadowBlur = 0, ShadowColor = {0,0,0,1}, ShadowOffset={0, 2}, Justification = "Center" })

			PlaySound({ Name = "/Leftovers/Menu Sounds/RobesInteract", Id = ScreenAnchors.CodexDisplayId })

	elseif codexTicks == 7 then

			PlaySound({ Name = "/SFX/Menu Sounds/ObjectiveActivateShk2", Id = ScreenAnchors.CodexDisplayId })
			CreateAnimation({ Name = "PortraitRespawnComplete", DestinationId = ScreenAnchors.CodexDisplayId, Scale = 1.0, OffsetX = 0, OffsetY = codexDisplayOffsetY, Scale = 0.5 })

			wait(0.32)

			OpenCodexScreen()

			break
		end

		wait(0.1)
	end
end

function CancelOpeningCodex()
	if codexHeld then
		codexHeld = false
		StopAnimation({ DestinationId = ScreenAnchors.CodexDisplayId, Names = codexOpenAnims, PreventChain = true })
		ModifyTextBox({ Ids = ScreenAnchors.CodexDisplayId, FadeTarget = 0.0, Duration = 0.25 })
		ScreenAnchors.CodexDisplayId = nil
	end
end

OnControlPressed{ "Codex",
	function( triggerArgs )
		BeginOpeningCodex()
	end
}

OnControlReleased{ "Codex",
	function( triggerArgs )
		CancelOpeningCodex()
	end
}