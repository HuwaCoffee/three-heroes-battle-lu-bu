OnUsed{ "GiftRack",
	function( triggerArgs )
		PlayInteractAnimation( triggerArgs.triggeredById )
		StartUpAwardMenu()
	end
}

function UpdateGiftRackShineStatus ( )
	Destroy({ Id = UIData.AwardMenu.SparkleId })
	local id = GetIdsByType({ Name = "GiftRack" })[1]
	if id ~= nil and HasNewTraits() then
		UIData.AwardMenu.SparkleId = SpawnObstacle({ Name = "BlankObstacle", Group = "FX_Standing"})
		SetThingProperty({ Property = "SortMode", Value = "Id", DestinationId = UIData.AwardMenu.SparkleId })
		Attach({ Id = UIData.AwardMenu.SparkleId , DestinationId = id })
		SetAnimation({ Name = "GiftRackGlean", DestinationId = UIData.AwardMenu.SparkleId })
	end
end

function EquipLastAwardTrait( eventSource, hero )
	hero = CurrentRun.Hero or hero
	if GameState.LastAwardTrait ~= nil then
		AddTrait( hero, GameState.LastAwardTrait )
	end
end

function RemoveLastAwardTrait( eventSource )
	if GameState.LastAwardTrait ~= nil then
		RemoveTrait( CurrentRun.Hero, GameState.LastAwardTrait )
	end
end

function HasNewTraits()
	for npcName, giftData in pairs(GameState.Gift) do
		for s = 1, GetMaxGiftLevel( npcName ) do
			local data = GetGiftLevelData( npcName, s )
			if data ~= nil then
				local new = Contains(GameState.Gift[npcName].NewTraits, data.Gift)
				if new then
					return true
				end
			end
		end
	end
	return false
end

function GetAvailableTraits()
	local gifts = {}
	for npcName, giftData in pairs(GameState.Gift) do
		for s = 1, GetMaxGiftLevel( npcName ) do
			local data = GetGiftLevelData( npcName, s )
			if data ~= nil then
				local new = Contains(GameState.Gift[npcName].NewTraits, data.Gift)
				table.insert(gifts, { New = new, Gift = data.Gift, Level = s, NPC = npcName, Unlocked = (s <= GetGiftLevel(npcName)) })
			end
		end
	end
	table.sort( gifts, AwardMenuSort )
	return gifts
end

function AwardMenuSort( itemA, itemB )
	if itemA.NPC ~= itemB.NPC then
		return itemA.NPC < itemB.NPC
	end

	return itemA.Level < itemB.Level
end

function StartUpAwardMenu()
	UIData.AwardMenu.AvailableTraits = GetAvailableTraits()
	ShowAwardMenu()

	if GameState.LastAwardTrait ~= nil then
		thread(MarkObjectiveComplete, "GiftRackPrompt")
	end
end

function ShowAwardMenu()
	if IsScreenOpen("AwardMenu") then
		return
	end

	OnScreenOpened({Flag = "AwardMenu", PersistCombatUI = true })
	FreezePlayerUnit()
	EnableShopGamepadCursor()
	HideCombatUI()

	ScreenAnchors.AwardMenuScreen = { Components = {} }
	local components = ScreenAnchors.AwardMenuScreen.Components

	components.ShopBackgroundDim = CreateScreenComponent({ Name = "rectangle01", Group = "Combat_Menu" })
	SetScale({ Id = components.ShopBackgroundDim.Id, Fraction = 4 })
	SetColor({ Id = components.ShopBackgroundDim.Id, Color = {0.15, 0.15, 0.15, 0.7} })

	components.ShopBackground = CreateScreenComponent({ Name = "AwardMenuBackground", Group = "Combat_Menu", OffsetX = 0, OffsetY = 190 })

	components.CloseButton = CreateScreenComponent({ Name = "ButtonClose", Scale = 0.7, Group = "Combat_Menu" })
	Attach({ Id = components.CloseButton.Id, DestinationId = components.ShopBackground.Id, OffsetX = 0, OffsetY = 315 })
	components.CloseButton.OnPressedFunctionName = "CloseUpgradeScreen"
	components.CloseButton.ControlHotkey = "Cancel"

	PlaySound({ Name = "/SFX/Menu Sounds/GeneralWhooshMENU" })

	-- Title
	CreateTextBox({ Id = components.ShopBackground.Id, Text = "AwardMenu_Title", FontSize = 40, OffsetX = 0, OffsetY = -460, Color = Color.White, Font = "SpectralSCLightTitling", ShadowBlur = 0, ShadowColor = {0,0,0,1}, ShadowOffset={0, 2}, Justification = "Center" })
	CreateTextBox({ Id = components.ShopBackground.Id, Text = "AwardMenu_SubTitle", FontSize = 18, OffsetX = 0, OffsetY = -410, Width = 840, Color = Color.SubTitle, Font = "CrimsonTextItalic", ShadowBlur = 0, ShadowColor = {0,0,0,1}, ShadowOffset={0, 2}, Justification = "Center" })
	-- CreateTextBox({ Id = components.ShopBackground.Id, Text = "AwardMenu_Hint", FontSize = 14, OffsetX = 0, OffsetY = 420, Width = 840, Color = Color.Gray, Font = "CrimsonTextBoldItalic", ShadowBlur = 0, ShadowColor = {0,0,0,1}, ShadowOffset={0, 2}, Justification = "Center" })

	components.EquipSubtitle = CreateScreenComponent({ Name = "BlankObstacle", X = ScreenCenterX, Y = 850, Group = "Combat_Menu" })

	-- Description box
	local descriptionStartX = 1330
	local descriptionStartY = 75
	local descriptionTextOffsetX = 0
	local descriptionTextOffsetY = 200
	components.InfoBackground = CreateScreenComponent({ Name = "BlankObstacle", X = descriptionStartX, Y = descriptionStartY, Group = "Combat_Menu" })
	SetScaleY({ Id = components.InfoBackground.Id, Fraction = 1.4 })
	CreateTextBox({ Id = components.InfoBackground.Id, OffsetX = descriptionTextOffsetX, OffsetY = descriptionTextOffsetY,
		FontSize = 36,
		Color = Color.Title2,
		Font = "AlegreyaSansSCBold",
		ShadowBlur = 0, ShadowColor = {0,0,0,1}, ShadowOffset={0, 4},
		Justification = "Left",
	})
	components.InfoBackgroundDescription = CreateScreenComponent({ Name = "BlankObstacle", X = descriptionStartX, Y = descriptionStartY, Group = "Combat_Menu" })
	CreateTextBox({ Id = components.InfoBackgroundDescription.Id, FontSize = 24, OffsetX = descriptionTextOffsetX, OffsetY = descriptionTextOffsetY + 50, Color = Color.DefaultText,
		Width = 450,
		Justification = "Left",
		VerticalJustification = "Top",
		LineSpacingBottom = 8,
		UseDescription = true,
		Font = "AlegreyaSansRegular",
		Format = "BaseFormat",
		VariableAutoFormat = "BoldFormatGraft", UseDescription = true,
	})

	ScreenAnchors.AwardMenuScreen.LastTrait = GameState.LastAwardTrait

	local spacerX = 118
	local spacerY = 220
	local startX = 415
	local startY = 320
	local rowMax = 10
	local rowMin = math.ceil(rowMax/2)
	local hasUnlocked = false
	local hasNew = false
	local firstUsable = false
	for itemIndex, upgradeData in ipairs(UIData.AwardMenu.AvailableTraits) do
		local localx = 0
		local localy = 0
		localx = startX - spacerX * rowMin/2 + ((itemIndex - 1) % rowMax + 0.5) * spacerX
		localy = startY + math.floor( (itemIndex - 1) / rowMax)* 2 * (spacerY / 2)

		local buttonKey = "UpgradeToggle"..itemIndex
		components[buttonKey.."Frame"] = CreateScreenComponent({ Name = "BlankObstacle", X = localx, Y = localy, Group = "Combat_Menu" })
		SetAnimation({ DestinationId = components[buttonKey.."Frame"].Id , Name = "Keepsake_BackingMenu" })
		SetScaleX({ Id = components[buttonKey.."Frame"].Id, Fraction = 0.78 })

		components[buttonKey] = CreateScreenComponent({ Name = "RadioButton", Scale = UIData.AwardMenu.BaseIconScale, X = localx, Y = localy, Group = "Combat_Menu" })
		components[buttonKey].TitleTextBoxId = components.InfoBackground.Id
		components[buttonKey].DescriptionTextBoxId = components.InfoBackgroundDescription.Id
		components[buttonKey].Data = upgradeData
		components[buttonKey].FrameId = components[buttonKey.."Frame"].Id

		local traitData = DeepCopyTable( TraitData[upgradeData.Gift] )
		components[buttonKey].TraitData = traitData
		SetTraitTextData(components[buttonKey].TraitData)

		components[buttonKey].OnPressedFunctionName = "HandleUpgradeToggle"
		ScreenAnchors.AwardMenuScreen[components[buttonKey].Id] = components[buttonKey]
		if TraitData[upgradeData.Gift].Icon and upgradeData.Unlocked then
			SetAnimation({ DestinationId = components[buttonKey].Id, Name = TraitData[upgradeData.Gift].Icon })
			if not CanFreeSwapKeepsakes() and Contains(CurrentRun.BlockedKeepsakes, upgradeData.Gift) then
				components[buttonKey.."Lock"] = CreateScreenComponent({ Name = "BlankObstacle", X = localx, Y = localy, Group = "Combat_Menu" })
				SetAnimation({ DestinationId = components[buttonKey.."Lock"].Id , Name = "LockedKeepsakeIcon" })
				SetColor({ Id = components[buttonKey].Id, Color = Color.DarkSlateGray })
				components[buttonKey].OnPressedFunctionName = nil
				components[buttonKey].Blocked = true
			elseif not firstUsable and ScreenAnchors.AwardMenuScreen.LastTrait == nil then
				SetCursorFrame( components[buttonKey] )
				TeleportCursor({ OffsetX = localx, OffsetY = localy })
				firstUsable = true
			elseif ScreenAnchors.AwardMenuScreen.LastTrait == upgradeData.Gift then
				SetSelectedFrame( components[buttonKey] )
				SetCursorFrame( components[buttonKey] )
				TeleportCursor({ OffsetX = localx, OffsetY = localy })
			end
		else
			SetAnimation({ DestinationId = components[buttonKey].Id, Name = "Keepsake_Unknown" })
		end

		if not upgradeData.Unlocked then
			SetColor({ Id = components[buttonKey].Id, Color = Color.DarkSlateGray })
		else
			hasUnlocked = true
		end

		if upgradeData.New then
			hasNew = true
			CreateTextBox({ Id = components[buttonKey].Id, Text = "NewGiftPrefix", OffsetX = 0, OffsetY = -70,
				FontSize = 18,
				Color = Color.Title,
				Font = "AlegreyaSansSCBold",
				ShadowBlur = 0, ShadowColor = {0,0,0,1}, ShadowOffset={0, 2},
				Justification = "Center",
			})
		end

	end

	if not hasUnlocked then
		if components["UpgradeToggle1"] ~= nil then
			SetCursorFrame( components["UpgradeToggle1"] )
			TeleportCursor({ OffsetX = startX - spacerX * rowMin/2, OffsetY = startY})
		end
		thread( PlayVoiceLines, GlobalVoiceLines.AwardMenuEmpty, false )
	elseif hasNew then
		thread( PlayVoiceLines, GlobalVoiceLines.AwardMenuOpenNewAvailable, false )
	else
		thread( PlayVoiceLines, GlobalVoiceLines.OpenedAwardMenuVoiceLines, false )
	end

	HandleScreenInput( ScreenAnchors.AwardMenuScreen )

end

OnMouseOver{ "RadioButton",
	function( triggerArgs )
		if triggerArgs.triggeredById == nil or not IsScreenOpen("AwardMenu") or ScreenAnchors.AwardMenuScreen == nil or ScreenAnchors.AwardMenuScreen[triggerArgs.triggeredById] == nil then
			return
		end
		local button = ScreenAnchors.AwardMenuScreen[triggerArgs.triggeredById]
		PlaySound({ Name = "/SFX/Menu Sounds/DialoguePanelOut", Id = button.TitleTextBoxId })
		SetCursorFrame( button )
		if not button.Blocked then
			SetScale({ Id = button.Id, Fraction = UIData.AwardMenu.HoverIconScale, Duration = 0.1, EaseIn = 0, EaseOut = 1 })
			if button.Data.Unlocked then
				local upgradeName = button.Data.Gift
				ModifyTextBox({ Id = button.TitleTextBoxId, Text = button.Data.Gift })
				ModifyTextBox({ Id = button.DescriptionTextBoxId, Text = button.Data.Gift, UseDescription = true, LuaKey = "TooltipData", LuaValue = button.TraitData })
				if not HeroHasTrait( upgradeName ) then
					CreateTextBox({ Id = ScreenAnchors.AwardMenuScreen.Components.EquipSubtitle.Id, Text = "UnEquipped_Subtitle", FontSize = 24, OffsetX = 600, OffsetY = -130, Width = 840, Color = Color.White, Font = "AlegreyaSansRegular", ShadowBlur = 0, ShadowColor = {0,0,0,1}, ShadowOffset={0, 2}, Justification = "Center" })
				else
					CreateTextBox({ Id = ScreenAnchors.AwardMenuScreen.Components.EquipSubtitle.Id, Text = "Equipped_Subtitle", FontSize = 24, OffsetX = 600, OffsetY = -130, Width = 840, Color = Color.Gold, Font = "AlegreyaSansRegular", ShadowBlur = 0, ShadowColor = {0,0,0,1}, ShadowOffset={0, 2}, Justification = "Center" })
				end
				DestroyTextBox({ Id = button.Id })

				RemoveValue(GameState.Gift[button.Data.NPC].NewTraits, upgradeName)
			else
				ModifyTextBox({ Id = button.TitleTextBoxId, Text = "UnknownAward" })
				ModifyTextBox({ Id = button.DescriptionTextBoxId, Text = "UnknownAward", UseDescription = true })
				DestroyTextBox({ Id = ScreenAnchors.AwardMenuScreen.Components.EquipSubtitle.Id })
			end
		else
			local upgradeName = button.Data.Gift
			ModifyTextBox({ Id = button.TitleTextBoxId, Text = button.Data.Gift })
			ModifyTextBox({ Id = button.DescriptionTextBoxId, Text = button.Data.Gift, UseDescription = true, LuaKey = "TooltipData", LuaValue = button.TraitData })
			CreateTextBox({ Id = ScreenAnchors.AwardMenuScreen.Components.EquipSubtitle.Id, Text = "Keepsake_Blocked_Subtitle", FontSize = 24, OffsetX = 600, OffsetY = -130, Width = 840, Color = Color.LightSlateGray, Font = "AlegreyaSansRegular", ShadowBlur = 0, ShadowColor = {0,0,0,1}, ShadowOffset={0, 2}, Justification = "Center" })
		end
	end
}

OnMouseOff{ "RadioButton",
	function( triggerArgs )
		if IsScreenOpen("AwardMenu") then
			local button = ScreenAnchors.AwardMenuScreen[triggerArgs.triggeredById]
			if not button.Blocked then
				DestroyCursorFrame( )
				SetScale({ Id = button.Id, Fraction = UIData.AwardMenu.BaseIconScale, Duration = 0.1, EaseIn = 0, EaseOut = 1 })
			end
			DestroyTextBox({ Id = ScreenAnchors.AwardMenuScreen.Components.EquipSubtitle.Id })
		end
	end
}

function SetCursorFrame( button )
	if ScreenAnchors.AwardMenuScreen.HoverFrame == nil then
		ScreenAnchors.AwardMenuScreen.HoverFrame = CreateScreenObstacle({ Name = "BlankObstacle", Group = "Combat_Menu" })
		SetAnimation({ Name = "AwardMenuCursorHighlight", DestinationId = ScreenAnchors.AwardMenuScreen.HoverFrame })
		-- SetScale({ Id = ScreenAnchors.AwardMenuScreen.HoverFrame, Fraction = 1.4})
	end
	Teleport({ Id = ScreenAnchors.AwardMenuScreen.HoverFrame, DestinationId = button.Id})
end

function DestroyCursorFrame()
	if ScreenAnchors.AwardMenuScreen ~= nil then
		Destroy({ Id = ScreenAnchors.AwardMenuScreen.HoverFrame })
		ScreenAnchors.AwardMenuScreen.HoverFrame = nil
	end
end

function SetSelectedFrame( button )
	if ScreenAnchors.AwardMenuScreen.SelectedFrame == nil then
		ScreenAnchors.AwardMenuScreen.SelectedFrame = CreateScreenObstacle({ Name = "BlankObstacle", Group = "Combat_Menu" })
		SetAnimation({ Name = "AwardMenuItemEquipped", DestinationId = ScreenAnchors.AwardMenuScreen.SelectedFrame })
		-- SetScale({ Id = ScreenAnchors.AwardMenuScreen.SelectedFrame, Fraction = 1.4})
	end
	Teleport({ Id = ScreenAnchors.AwardMenuScreen.SelectedFrame, DestinationId = button.Id})
end

function DestroySelectedFrame()
	Destroy({ Id = ScreenAnchors.AwardMenuScreen.SelectedFrame })
	ScreenAnchors.AwardMenuScreen.SelectedFrame = nil
end

function CanFreeSwapKeepsakes()
	return ( CurrentDeathAreaRoom ~= nil and CurrentDeathAreaRoom.KeepsakeFreeSwap ) or CurrentRun.CurrentRoom.KeepsakeFreeSwap
end

function CloseUpgradeScreen( screen, button )
	PlaySound({ Name = "/SFX/Menu Sounds/GeneralWhooshMENULoudLow" })
	if ScreenAnchors.AwardMenuScreen.LastTrait ~= GameState.LastAwardTrait then
		if not CanFreeSwapKeepsakes() then
			if CurrentRun.BlockedKeepsakes == nil then
				CurrentRun.BlockedKeepsakes = {}
			end
			table.insert(CurrentRun.BlockedKeepsakes, ScreenAnchors.AwardMenuScreen.LastTrait )
		end
		thread( PlayVoiceLines, GlobalVoiceLines.AwardSelectedVoiceLines, false )
	end
	DestroySelectedFrame()
	DestroyCursorFrame()
	DisableShopGamepadCursor()
	CloseScreen ( GetAllIds( screen.Components ) )
	ScreenAnchors.AwardMenuScreen = nil

	UnfreezePlayerUnit()
	screen.KeepOpen = false
	OnScreenClosed({Flag = "AwardMenu"})
	ShowCombatUI()
	UpdateGiftRackShineStatus()
end

function HandleUpgradeToggle( screen, button )
	local upgradeName = button.Data.Gift
	local buttonId = button.Id
	local components = screen.Components
	if not button.Data.Unlocked then
		return
	end

	if not HeroHasTrait( upgradeName ) then
		-- remove any previous traits
		for i, traitData in pairs(UIData.AwardMenu.AvailableTraits) do
			RemoveTrait( CurrentRun.Hero, traitData.Gift)
		end
		SetSelectedFrame( button )
		AddTraitToHero({ TraitName = upgradeName })
		GameState.LastAwardTrait = upgradeName
		ModifyTextBox({ Id = ScreenAnchors.AwardMenuScreen.Components.EquipSubtitle.Id, Text = "Equipped_Subtitle", ColorTarget = Color.White, ColorDuration = 0.0, ScaleTarget = 1.4, ScaleDuration = 0.1 })
		ModifyTextBox({ Id = ScreenAnchors.AwardMenuScreen.Components.EquipSubtitle.Id, Text = "Equipped_Subtitle", ColorTarget = Color.Gold, ColorDuration = 0.35, ScaleTarget = 1, ScaleDuration = 0.25, Delay = 0.1 })
		PlaySound({ Name = "/Leftovers/Menu Sounds/TalismanPowderDownLEGENDARY" })
		RemoveValue(GameState.Gift[button.Data.NPC].NewTraits, upgradeName)
	end
end