function CreateMetaUpgrade( metaUpgradeId, metaUpgradeName )
	local metaUpgrade = DeepCopyTable( MetaUpgradeData[metaUpgradeName] )
	local newCost = GetMetaUpgradePurchasePrice( metaUpgrade )
	metaUpgrade.Cost = newCost
	OfferedMetaUpgrades[metaUpgradeId] = metaUpgrade
	local costFontColor = Color.White
	if metaUpgrade.Cost > GameState.MetaPoints then
		costFontColor = Color.Red
		UseableOff({ Id = metaUpgradeId })
		SetColor({ Id = metaUpgradeId, Color = Color.LightGray, Duration = 0 })
	end
	CreateTextBox({ Id = metaUpgradeId, Text = metaUpgrade.Name, FontSize = 20, OffsetY = -45, Color = metaUpgrade.Color, Justification = "CENTER" })
	CreateTextBox({ Id = metaUpgradeId, Text = metaUpgrade.Cost, FontSize = 20, OffsetY = -15, Color = costFontColor, Justification = "CENTER" })
	CreateAnimation({ Name = "MetaPointIcon", DestinationId = metaUpgradeId, OffsetX = 26, OffsetY = 70, Scale = 0.44 })
end

function GetMetaUpgradePurchasePrice( metaUpgrade )
	return GetMetaUpgradePrice(metaUpgrade, GetNumMetaUpgrades( metaUpgrade.Name ))
end

function GetMetaUpgradeRefundPrice( metaUpgrade )
	local refund = GetMetaUpgradePrice(metaUpgrade, GetNumMetaUpgrades( metaUpgrade.Name ) - 1)
	return refund or 0
end

function GetMetaUpgradeTotalInvestment( metaUpgrade )
	local total = 0
	for i = 1, GetNumMetaUpgrades( metaUpgrade.Name ) do
		local price = GetMetaUpgradePrice( metaUpgrade, i - 1 )
		if price ~= nil then
			total = total + price
		end
	end
	return total
end

function GetMetaUpgradePrice( metaUpgrade, index )
	if metaUpgrade.CostTable then
		return metaUpgrade.CostTable[index + 1]
	else
		if metaUpgrade.MaxInvestment ~= nil and metaUpgrade.MaxInvestment <= index then
			return nil
		end
		local additionalCost = 0
		if metaUpgrade.CostIncreaseInterval ~= nil and metaUpgrade.CostIncreaseInterval > 0 then
			additionalCost = math.floor(index / metaUpgrade.CostIncreaseInterval) * metaUpgrade.CostIncrease
		end
		return metaUpgrade.Cost + additionalCost
	end
end

function CalculateMetaPointMultiplier()
	local totalMetaPointMultiplier = 1.0
	for key, upgradeName in pairs( CurrentRun.EnemyUpgrades ) do
		upgradeData = EnemyUpgradeData[upgradeName]
		if upgradeData.MetaPointMultiplier then
			totalMetaPointMultiplier = totalMetaPointMultiplier + (upgradeData.MetaPointMultiplier - 1)
		end
	end

	return totalMetaPointMultiplier * GetTotalHeroTraitValue("MetaPointMultiplier", {IsMultiplier = true})
end

function CalculateMythPointMultiplier()
	local mythPointMultiplier = GetTotalHeroTraitValue("MythPointMultiplier", { IsMultiplier = true })

	for key, upgradeName in pairs( CurrentRun.EnemyUpgrades ) do
		upgradeData = EnemyUpgradeData[upgradeName]
		if upgradeData.MythPointMultiplier then
			mythPointMultiplier = mythPointMultiplier + (upgradeData.MythPointMultiplier - 1)
		end
	end
	return mythPointMultiplier
end

function MetaUpgradePresentation( metaUpgrade )
	CreateAnimation({ Name = "SkillProcFeedbackFx", DestinationId = 40002, Scale = 3.0 })
end

OnUsed{ "MetaUpgradeScreen",
	function( triggerArgs )
		-- give metapoints if it's the first run and the player still has none
		if GetTotalAccumulatedMetaPoints() < 10 then
			AddMetaPoints(10 - GetTotalAccumulatedMetaPoints() )
		end

		thread( MarkObjectiveComplete, "MetaPrompt")
		UseableOff({ Id = triggerArgs.triggeredById })
		OpenMetaUpgradeMenuPrePresentation( triggerArgs.triggeredById )
		OpenMetaUpgradeMenu()
		OpenMetaUpgradeMenuPostPresentation( triggerArgs.triggeredById )
		UseableOn({ Id = triggerArgs.triggeredById })
	end
}

function OpenMetaUpgradeMenu()
	OnScreenOpened({ Flag = "MetaUpgrade", PersistCombatUI = true })
	FreezePlayerUnit()
	EnableShopGamepadCursor()
	SetConfigOption({ Name = "FreeFormSelectWrapY", Value = true })

	ScreenAnchors.LevelUpScreen = { Components = {} }
	local screen = ScreenAnchors.LevelUpScreen
	local components = screen.Components

	screen.SubjectName = "MetaUpgrades"
	components.ShopBackgroundDim = CreateScreenComponent({ Name = "rectangle01", Group = "Combat_Menu" })
	components.ShopBackgroundSplatter = CreateScreenComponent({ Name = "LevelUpBackground", Group = "Combat_Menu" })
	components.ShopBackground = CreateScreenComponent({ Name = "rectangle01", Group = "Combat_Menu" })


	SetAnimation({ DestinationId = components.ShopBackground.Id, Name = "LevelUpMirrorIn" })

	SetScale({ Id = components.ShopBackgroundDim.Id, Fraction = 4 })
	SetColor({ Id = components.ShopBackgroundDim.Id, Color = {0.090, 0.055, 0.157, 0.8} })

	PlaySound({ Name = "/SFX/Menu Sounds/MirrorMenuOpen" })

	thread( PlayVoiceLines, GlobalVoiceLines.OpenedMetaUpgradeMenuVoiceLines, true )

	-- wait for mirror animation before creating level up screen components
	wait(0.5)

	components.orbLeft = CreateScreenComponent({ Name = "rectangle01", Group = "Combat_Menu", X = 464, Y = 415 })
	components.orbRight = CreateScreenComponent({ Name = "rectangle01", Group = "Combat_Menu", X = 1446, Y = 415 })
	components.orbTopLeft = CreateScreenComponent({ Name = "rectangle01", Group = "Combat_Menu", X = 814, Y = 50 })
	components.orbTopRight = CreateScreenComponent({ Name = "rectangle01", Group = "Combat_Menu", X = 1096, Y = 50 })

	SetAnimation({ DestinationId = components.orbLeft.Id, Name = "LevelUpMirrorOrbShine"})
	SetAnimation({ DestinationId = components.orbRight.Id, Name = "LevelUpMirrorOrbShineFlipped"})
	SetAnimation({ DestinationId = components.orbTopLeft.Id, Name = "LevelUpMirrorOrbTopShine"})
	SetAnimation({ DestinationId = components.orbTopRight.Id, Name = "LevelUpMirrorOrbTopShineFlipped"})

	-- global for conditional VO on menu close
	screen.PointsAddedThisTime = 0

	local hintText = "MetaUpgradeMenu_Hint"
	if GameState.Flags.SubtractionEnabled then
		hintText = "MetaUpgradeMenu_Hint_Alt"
	end

	-- Title
	CreateTextBox({ Id = components.ShopBackground.Id, Text = "MetaUpgradeMenu", FontSize = 34, OffsetX = 0, OffsetY = -355, Color = Color.White, Font = "SpectralSCExtraLight", ShadowBlur = 0, ShadowColor = {0,0,0,1}, ShadowOffset={0, 2}, Justification = "Center" })
	CreateTextBox({ Id = components.ShopBackground.Id, Text = "MetaUpgradeMenu_Flavor", FontSize = 15, OffsetX = 0, OffsetY = -315, Width = 840, Color = Color.SubTitle, Font = "CrimsonTextItalic", ShadowBlur = 0, ShadowColor = {0,0,0,1}, ShadowOffset={0, 2}, Justification = "Center" })
	CreateTextBox({ Id = components.ShopBackground.Id, Text = hintText, FontSize = 16, OffsetX = 0, OffsetY = 380, Width = 840, Color = {240,230,255,100}, Font = "AlegreyaSansRegular", ShadowBlur = 0, ShadowColor = {0,0,0,1}, ShadowOffset={0, 2}, Justification = "Center" })

	-- Subtitle
	components.SubTitle = CreateScreenComponent({ Name = "BlankObstacle", X = ScreenCenterX, Y = ScreenCenterY, Group = "Combat_Menu" })
	Attach({ Id = components.SubTitle, DestinationId = components.ShopBackground.Id })
	CreateTextBox({ Id = components.SubTitle.Id, Text = "MetaUpgradeMenu_Subtitle", FontSize = 26, OffsetX = 334, OffsetY = -225, Width = 840, Color = Color.MetaUpgradePointsDisplay, Font = "AlegreyaSansSCBold", ShadowBlur = 0, ShadowColor = {68,68,68,255}, ShadowOffset={0, 6}, Justification = "Right", TextSymbolScale = 0.8, LuaKey = "TempTextData", LuaValue = { CurrentAmount = GameState.MetaPoints }})

	components.SubTitleKeys = CreateScreenComponent({ Name = "BlankObstacle", X = ScreenCenterX, Y = ScreenCenterY, Group = "Combat_Menu" })
	Attach({ Id = components.SubTitleKeys, DestinationId = components.ShopBackground.Id })
	CreateTextBox({ Id = components.SubTitleKeys.Id, Text = "MetaUpgradeMenu_Subtitle_Key", FontSize = 26, OffsetX = 205, OffsetY = -225, Width = 840, Color = Color.White, Font = "AlegreyaSansSCBold", ShadowBlur = 0, ShadowColor = {68,68,68,255}, ShadowOffset={0, 6}, Justification = "Right", TextSymbolScale = 0.8, LuaKey = "TempTextData", LuaValue = { CurrentAmount = GameState.LockKeys }})


	-- Close button
	components.CloseButton = CreateScreenComponent({ Name = "ButtonClose", Scale = 0.7, Group = "Combat_Menu" })
	Attach({ Id = components.CloseButton.Id, DestinationId = components.ShopBackground.Id, OffsetX = -6, OffsetY = 456 })
	components.CloseButton.OnPressedFunctionName = "CloseMetaUpgradeScreen"
	components.CloseButton.ControlHotkey = "Cancel"

	components.LevelUpStatHighlight = CreateScreenComponent({ Name = "LevelUpStatHighlight", Group = "Combat_Menu" })
	SetAlpha({ Id = components.LevelUpStatHighlight.Id, Fraction = 0.0 })
	ScreenAnchors.LevelUpStatHighlightId = components.LevelUpStatHighlight.Id

	local itemLocationX = ScreenCenterX - 40
	local itemLocationY = 400
	local firstUseable = false
	for k, upgradeName in pairs( MetaUpgradeOrder ) do
		local upgradeData = MetaUpgradeData[upgradeName]
		local itemBackingKey = "Backing"..k
		components[itemBackingKey] = CreateScreenComponent({ Name = "BlankObstacle", X = itemLocationX, Y = itemLocationY, Group = "Combat_Menu" })

		local graphicKey = "Graphic"..k
		components[graphicKey] = CreateScreenComponent({ Name = "BlankObstacle", X = itemLocationX, Y = itemLocationY, Scale = 0.7, Group = "Combat_Menu" })
		Attach({ Id = components[graphicKey].Id, DestinationId = components[itemBackingKey].Id, OffsetX = -265 - 30, OffsetY = -30 })

		if not GameState.MetaUpgradesUnlocked[upgradeName] then
			CreateTextBox({ Id = components[itemBackingKey].Id, Text = upgradeData.Name,
				FontSize = 21,
				OffsetX = LevelUpUI.TextInfoBaseX, OffsetY = -30,
				Color = Color.MetaUpgradeAttributeLocked,
				Font = "AlegreyaSansSCExtraBold",
				ShadowBlur = 0, ShadowColor = {0,0,0,0}, ShadowOffset={0, 2},
				Justification = "Left" })

			local unlockId = "Locked"..k
			local metaUpgradeNextCostKey = "UpgradeCost"..k

			CreateUnlockButton( upgradeData, { OffsetX = itemLocationX, OffsetY = itemLocationY, Index = k, IsEnabled = upgradeData.KeyCost <= GameState.LockKeys, KeyCostKey = metaUpgradeNextCostKey })

			components[metaUpgradeNextCostKey] = CreateScreenComponent({ Name = "BlankObstacle", X = ScreenCenterX, Y = itemLocationY, Group = "Combat_Menu" })
			Attach({ Id = components[metaUpgradeNextCostKey].Id, DestinationId = components[unlockId].Id })

			local color = Color.White
			if upgradeData.KeyCost > GameState.LockKeys then
				color = Color.MetaUpgradePointsInvalid
			end

			CreateTextBox({
				Id = components[metaUpgradeNextCostKey].Id, Text = "MetaUpgrade_Locked_Keys",
				LuaKey = "TempTextData", LuaValue = { Keys = tostring(upgradeData.KeyCost) },
				FontSize = 26,
				OffsetX = 160, OffsetY = 0,
				TextSymbolScale = 0.85,
				Color = color,
				Font = "AlegreyaSansSCRegular",
				ShadowBlur = 0, ShadowColor = {96,96,96,255}, ShadowOffset={0, 4},
				Justification = "Right" })

			local lockIconKey = "LockIcon"..k
			components[lockIconKey] = CreateScreenComponent({ Name = "BlankObstacle", X = ScreenCenterX, Y = itemLocationY, Group = "Combat_Menu" })
			Attach({ Id = components[lockIconKey].Id, DestinationId = components[unlockId].Id, OffsetX = -530, OffsetY = -2 })
			SetAnimation({ Name = "LockedIcon", DestinationId = components[lockIconKey].Id, Scale = 1.0 })

			-- hack: invisible textbox for autotooltips to trigger on the buttons
			SetInteractProperty({ DestinationId = components[unlockId].Id, Property = "TooltipOffsetX", Value = LevelUpUI.TooltipOffset - LevelUpUI.RightArrowOffsetX})
			CreateTextBox({ Id = components[unlockId].Id, Text = upgradeData.Name,
					FontSize = 36,
					OffsetX = LevelUpUI.TooltipInfoBaseX + LevelUpUI.RightArrowOffsetY, OffsetY = 0,
					Font = "AlegreyaSansSCExtraBold",
					Justification = "LEFT",
					Color = Color.Transparent
				})
		else
			CreateMetaUpgradeEntry( { Components = components, Data = upgradeData, Index = k, OffsetY = itemLocationY } )

			if not firstUseable then
				TeleportCursor({ OffsetX = itemLocationX + LevelUpUI.RightArrowOffsetX, OffsetY = itemLocationY + LevelUpUI.RightArrowOffsetY })
				if not GetConfigOptionValue({ Name = "UseMouse" }) then
					RunInteractMethod({ Id = components["RightArrowButton"..k].Id, Method = "HighlightOn" })
				end
				firstUseable = true
			end
		end
		itemLocationY = itemLocationY + 50
	end

	UpdateButtonStates( screen )
	if GameState.Flags.SubtractionEnabled and not GameState.Flags.SubtractionEnabledPresentation then
		GameState.Flags.SubtractionEnabledPresentation = true
		UnlockMetaupgradeSubtractionPresentation( components )
	end
	HandleScreenInput( screen )

end

function CreateMetaUpgradeEntry( args )
	local components = args.Components
	local upgradeData = args.Data
	local upgradeName = upgradeData.Name
	local k = args.Index
	local itemLocationY = args.OffsetY
	upgradeData.NextCost = GetMetaUpgradePurchasePrice( upgradeData )
	upgradeData.NextRefund = GetMetaUpgradeRefundPrice( upgradeData )

	local numUpgrades = GetNumMetaUpgrades( upgradeName )
	local metaUpgradeNumKey = "UpgradeTotal"..k
	components[metaUpgradeNumKey] = CreateScreenComponent({ Name = "BlankObstacle", X = ScreenCenterX, Y = itemLocationY, Group = "Combat_Menu" })

	if not Contains( GameState.LastUnlockedMetaUpgrades, upgradeData.Name ) and not upgradeData.Starting then

		local itemBackingKey = "Backing"..k
		CreateTextBox({ Id = components[itemBackingKey].Id, Text = "MetaUpgrade_New",
			FontSize = 21,
			OffsetX = LevelUpUI.TextInfoBaseX - 75, OffsetY = -30,
			Color = Color.White,
			Font = "AlegreyaSansSCExtraBold",
			ShadowBlur = 0, ShadowColor = {0,0,0,0}, ShadowOffset={0, 2},
			Justification = "Left" })
	end

	local metaUpgradeTotalKey = "UpgradeValueTotal"..k
	local totalStatChange = GetMetaUpgradeStatDelta(upgradeData) * numUpgrades
	components[metaUpgradeTotalKey] = CreateScreenComponent({ Name = "BlankObstacle", X = ScreenCenterX, Y = itemLocationY, Group = "Combat_Menu" })
	CreateTextBox({
		Id = components[metaUpgradeTotalKey].Id, Text = upgradeData.ShortTotal,
		LuaKey = "TempTextData", LuaValue = { Amount = totalStatChange },
		TooltipKey = upgradeData.TotalTooltip, TooltipData = {Amount = totalStatChange },
		FontSize = 26,
		OffsetX = -40, OffsetY = -32,
		Color = Color.White,
		Font = "AlegreyaSansSCBold",
		ShadowBlur = 0, ShadowColor = {96,96,96,255}, ShadowOffset={0, 4},
		Justification = "Left" })

	local metaUpgradeNextCostKey = "UpgradeCost"..k
	components[metaUpgradeNextCostKey] = CreateScreenComponent({ Name = "BlankObstacle", X = ScreenCenterX, Y = itemLocationY, Group = "Combat_Menu" })
	CreateTextBox({
		Id = components[metaUpgradeNextCostKey].Id, Text = tostring(upgradeData.NextCost),
		TooltipKey = upgradeData.TotalTooltip, TooltipData = {Amount = totalStatChange },
		FontSize = 26,
		OffsetX = 330, OffsetY = -30,
		Color = Color.DarknessPoint,
		Font = "AlegreyaSansSCMedium",
		ShadowBlur = 0, ShadowColor = {96,96,96,255}, ShadowOffset={0, 2},
		Justification = "Right" })

	local itemBackingKey = "Backing"..k
	CreateTextBox({ Id = components[itemBackingKey].Id, Text = upgradeData.Name,
		FontSize = 21,
		OffsetX = LevelUpUI.TextInfoBaseX, OffsetY = -30,
		Color = Color.MetaUpgradeAttribute,
		Font = "AlegreyaSansSCExtraBold",
		ShadowBlur = 0, ShadowColor = {0,0,0,0}, ShadowOffset={0, 2},
		Justification = "Left" })

	CreateArrowButton( k, { IsIncrease = true, IsEnabled = true})
	if GameState.Flags.SubtractionEnabled then
		CreateArrowButton( k, { IsIncrease = false, IsEnabled = true })
	end
end

function CreateUnlockButton( upgradeData, args )
	local itemBackingKey = "Backing"..args.Index
	local unlockId = "Locked"..args.Index
	local components = ScreenAnchors.LevelUpScreen.Components
	local isEnabled = args.IsEnabled
	local name = "LevelUpArrowRight"

	if not isEnabled then
		name = name.."Disabled"
	end

	if components[unlockId] ~= nil then
		Destroy({ Id = components[unlockId].Id })
	end

	components[unlockId] = CreateScreenComponent({ Name = name, Scale = 1.0, Group = "Combat_Menu" })
	Attach({ Id = components[unlockId].Id, DestinationId = components[itemBackingKey].Id, OffsetX = LevelUpUI.RightArrowOffsetX, OffsetY = -30 })
	components[unlockId].OnPressedFunctionName = "AttemptUnlock"
	components[unlockId].Data = upgradeData
	components[unlockId].ParentIndex = args.Index
	components[unlockId].OffsetY = args.OffsetY
	components[unlockId].OffsetX = args.OffsetX
	components[unlockId].HandleType = "Unlock"
	components[unlockId].KeyCost = upgradeData.KeyCost
	components[unlockId].LastEnabled = args.IsEnabled
	components[unlockId].KeyCostKey = args.KeyCostKey
end

function CreateArrowButton(index, args)
	local components = ScreenAnchors.LevelUpScreen.Components
	local upgradeData = MetaUpgradeData[MetaUpgradeOrder[index]]
	local itemBackingKey = "Backing"..index
	local metaUpgradeNumKey = "UpgradeTotal"..index
	local metaUpgradeTotalKey = "UpgradeValueTotal"..index
	local metaUpgradeNextCostKey = "UpgradeCost"..index
	local isIncrease = args.IsIncrease
	local isEnabled = args.IsEnabled

	local name = "LevelUpArrowRight"
	local offsetX = LevelUpUI.RightArrowOffsetX
	local offsetY = LevelUpUI.RightArrowOffsetY
	local key = "RightArrowButton"..index
	local handleType = "Add"
	local tooltipValue = upgradeData.IncreaseTooltip

	if not isIncrease then
		name = "LevelUpArrowLeft"
		offsetX = LevelUpUI.LeftArrowOffsetX
		offsetY = LevelUpUI.LeftArrowOffsetY
		key = "LeftArrowButton"..index
		handleType = "Remove"
		tooltipValue = upgradeData.DecreaseTooltip
	end

	if not isEnabled then
		name = name.."Disabled"
	end

	if components[key] ~= nil then
		Destroy({ Id = components[key].Id })
	end

	components[key] = CreateScreenComponent({ Name = name, Scale = 1.0, Group = "Combat_Menu" })
	Attach({ Id = components[key].Id, DestinationId = components[itemBackingKey].Id, OffsetX = offsetX, OffsetY = offsetY })
	components[key].OnPressedFunctionName = "HandleMetaUpgradeInput"
	components[key].HandleType = handleType
	components[key].TextBoxId = components[metaUpgradeNumKey].Id
	components[key].TotalTextBoxId = components[metaUpgradeTotalKey].Id
	components[key].NextCostId = components[metaUpgradeNextCostKey].Id
	components[key].Data = upgradeData
	components[key].ParentIndex = index
	components[key].LastEnabled = isEnabled
	SetInteractProperty({ DestinationId = components[key].Id, Property = "TooltipId", Value = upgradeData.IncreaseTooltip })
	AttachLua({ Id = components[key].Id, Table = upgradeData })


	-- hack: invisible textbox for autotooltips to trigger on the buttons
	SetInteractProperty({ DestinationId = components[key].Id, Property = "TooltipOffsetX", Value = LevelUpUI.TooltipOffset - offsetX })
	CreateTextBox({ Id = components[key].Id, Text = upgradeData.Name,
		FontSize = 36,
		OffsetX = LevelUpUI.TooltipInfoBaseX, OffsetY = 0,
		Font = "AlegreyaSansSCExtraBold",
		Justification = "LEFT",
		Color = Color.Transparent
		})
end

function FindMetaUpgradeButton( buttonId )
	local button = nil
	for i, component in pairs(ScreenAnchors.LevelUpScreen.Components) do
		if component.Id == buttonId then
			button = component
		end
	end
	return button
end

function UpdateSubtitle( button )
	ModifyTextBox({ Id = ScreenAnchors.LevelUpScreen.Components.SubTitle.Id, Text = "MetaUpgradeMenu_Subtitle", LuaKey = "TempTextData", LuaValue = { CurrentAmount = GameState.MetaPoints }})
end

function UpdateButtonStates( screen )
	local components = ScreenAnchors.LevelUpScreen.Components

	for i, component in pairs( components ) do
		if component.HandleType == "Add" then
			local isEnabled = component.Data.NextCost ~= nil and GameState.MetaPoints >= component.Data.NextCost
			if component.LastEnabled ~= isEnabled then
				CreateArrowButton( component.ParentIndex, { IsIncrease = true, IsEnabled = isEnabled })
			end
			if not isEnabled then
				if component.Data.NextCost ~= nil then
					ModifyTextBox({ Id = component.NextCostId, Text = "MetaUpgradeMenu_InvalidCost", LuaKey = "TempTextData", LuaValue = { Amount = component.Data.NextCost }, ColorTarget = Color.MetaUpgradePointsInvalid, ColorDuration = 0.0, ShadowAlpha = 0})
				else
					ModifyTextBox({ Id = component.NextCostId, Text = "Blank" })
				end
			else
				ModifyTextBox({ Id = component.NextCostId, Text = component.Data.NextCost .. "{!Icons.MetaPointSmall}" , ColorTarget = Color.MetaUpgradePointsDisplay, ColorDuration = 0.0, ShadowAlpha = 1})
			end
		elseif component.HandleType == "Remove" then
			local isEnabled = GetNumMetaUpgrades( component.Data.Name ) >= 1
			if component.LastEnabled ~= isEnabled then
				CreateArrowButton( component.ParentIndex, { IsIncrease = false, IsEnabled = isEnabled })
			end
		elseif component.HandleType == "Unlock" then
			local isEnabled = component.KeyCost <= GameState.LockKeys
			if component.LastEnabled ~= isEnabled then
				CreateUnlockButton( component.Data, { OffsetX = component.OffsetX, OffsetY = component.OffsetY, Index = component.ParentIndex, IsEnabled = isEnabled, KeyCostKey = "UpgradeCost"..component.ParentIndex })
			end

			if not isEnabled then
				ModifyTextBox({ Id = components[component.KeyCostKey].Id, Color = Color.MetaUpgradePointsInvalid })
			end
		end
	end
end

OnMouseOver{ "LevelUpArrowLeft LevelUpArrowLeftDisabled",
	function( triggerArgs )
		PlaySound({ Name = "/SFX/Menu Sounds/MirrorMenuToggle", Id = ScreenAnchors.LevelUpStatHighlightId })
		Teleport({ Id = ScreenAnchors.LevelUpStatHighlightId,  DestinationId = triggerArgs.triggeredById, OffsetX = -196 + 34, OffsetY = -4 })
		SetAlpha({ Id = ScreenAnchors.LevelUpStatHighlightId, Fraction = 1.0, Duration = 0.2 })
		UpdateSubtitle( FindMetaUpgradeButton( triggerArgs.triggeredById ))
	end
}

OnMouseOver{ "LevelUpArrowRight LevelUpArrowRightDisabled",
	function( triggerArgs )
		PlaySound({ Name = "/SFX/Menu Sounds/MirrorMenuToggle", Id = ScreenAnchors.LevelUpStatHighlightId })
		Teleport({ Id = ScreenAnchors.LevelUpStatHighlightId,  DestinationId = triggerArgs.triggeredById, OffsetX = -196, OffsetY = -4 })
		SetAlpha({ Id = ScreenAnchors.LevelUpStatHighlightId, Fraction = 1.0, Duration = 0.2 })
		UpdateSubtitle( FindMetaUpgradeButton( triggerArgs.triggeredById ))
	end
}

OnMouseOff{ "LevelUpArrowLeft LevelUpArrowLeftDisabled",
	function( triggerArgs )
		SetAlpha({ Id = ScreenAnchors.LevelUpStatHighlightId, Fraction = 0.0, Duration = 0.2 })
		UpdateSubtitle( FindMetaUpgradeButton( triggerArgs.triggeredById ))
	end
}

OnMouseOff{ "LevelUpArrowRight LevelUpArrowRightDisabled",
	function( triggerArgs )
		SetAlpha({ Id = ScreenAnchors.LevelUpStatHighlightId, Fraction = 0.0, Duration = 0.2 })
		UpdateSubtitle( FindMetaUpgradeButton( triggerArgs.triggeredById ))
	end
}

OnMouseOver{ "ButtonClose",
	function( triggerArgs )
		PlaySound({ Name = "/Leftovers/Menu Sounds/PageFlip", Id = ScreenAnchors.CloseButton })
	end
}

function HandleMetaUpgradeInput( screen, button )

	local buttonId = button.Id
	local upgradeData = button.Data
	local currentRun = CurrentRun
	local hasAction = false

	upgradeData.NextCost = GetMetaUpgradePurchasePrice( upgradeData )
	upgradeData.NextRefund = GetMetaUpgradeRefundPrice( upgradeData )

	if button.HandleType == "Add" then
		if upgradeData.NextCost ~= nil and GameState.MetaPoints >= upgradeData.NextCost then
			DebugPrint({ Text = "    ApplyMetaUpgrade: "..upgradeData.Name })
			PlaySound({ Name = "/SFX/Menu Sounds/MirrorMenuStatIncrease" })
			GameState.MetaPoints = GameState.MetaPoints - upgradeData.NextCost
			MetaPointSpendPresentation(upgradeData.NextCost, buttonId)

			IncrementTableValue( GameState.MetaUpgrades, upgradeData.Name )
			ApplyMetaUpgrade( upgradeData, true, GameState.MetaUpgrades[upgradeData.Name] > 1 )

			screen.PointsAddedThisTime = screen.PointsAddedThisTime + 1
			hasAction = true
		else
			thread( CannotAffordMetaupgrade, button.NextCostId )
		end
	elseif button.HandleType == "Remove" then
		if GetNumMetaUpgrades( upgradeData.Name ) > 0 then
			DebugPrint({ Text = "    RemoveMetaUpgrade: "..upgradeData.Name })
			PlaySound({ Name = "/SFX/Menu Sounds/MirrorMenuStatLower" })
			GameState.MetaPoints = GameState.MetaPoints + upgradeData.NextRefund
			MetaPointRefundPresentation(upgradeData.NextRefund, buttonId)
			DecrementTableValue( GameState.MetaUpgrades, upgradeData.Name )
			ApplyMetaUpgrade( upgradeData, true, GameState.MetaUpgrades[upgradeData.Name] <= 0, true )
			screen.PointsAddedThisTime = screen.PointsAddedThisTime - 1
			hasAction = true
		else
			thread( CannotRefundMetaupgrade, button.TotalTextBoxId )
			thread( PlayVoiceLines, HeroVoiceLines.InvalidInteractionVoiceLines, true )
		end

	end
	if not hasAction then
		return
	end

	RunLifeMethod({ Id = currentRun.Hero.ObjectId, Method = "Heal", Parameters = { GetLifeProperty({Id = CurrentRun.Hero.ObjectId, Property = "MaxHealth"}), "MetaUpgrade", true } })
	thread( UpdateHealthUI )
	upgradeData.NextCost = GetMetaUpgradePurchasePrice( upgradeData )
	upgradeData.NextRefund = GetMetaUpgradeRefundPrice( upgradeData )
	local numUpgrades = GetNumMetaUpgrades( upgradeData.Name )
	local totalStatChange = GetMetaUpgradeStatDelta(upgradeData) * numUpgrades
	ModifyTextBox({ Id = button.TextBoxId, Text = tostring( numUpgrades ) })
	ModifyTextBox({ Id = button.TotalTextBoxId, Text = upgradeData.ShortTotal, LuaKey = "TempTextData", LuaValue = { Amount = totalStatChange }, TooltipKey = upgradeData.TotalTooltip, TooltipData = {Amount =  totalStatChange}})

	UpdateButtonStates( screen )
	UpdateSubtitle( button )
	UpdateMetaPointUI(GameState.MetaPoints)
end

function AttemptUnlock( screen, button )
	local index = button.ParentIndex
	local itemBackingKey = "Backing"..index
	local unlockId = "Locked"..index
	local lockIconKey = "LockIcon"..index
	local metaUpgradeNextCostKey = "UpgradeCost"..index
	local components = ScreenAnchors.LevelUpScreen.Components

	if GameState.LockKeys >= button.Data.KeyCost then
		AddLockKeys( -button.Data.KeyCost, button.Data.Name )
		GameState.MetaUpgradesUnlocked[button.Data.Name] = true

		DestroyTextBox({Id = components[itemBackingKey].Id })
		Destroy({ Id = components[unlockId].Id })
		Destroy({ Id = components[metaUpgradeNextCostKey].Id })
		components[unlockId] = nil
		components[metaUpgradeNextCostKey] = nil
		thread( FadeAndDestroyLock, components[lockIconKey].Id )
		thread( PlayVoiceLines, HeroVoiceLines.MetaUpgradeUnlockedVoiceLines, true )
		CreateMetaUpgradeEntry( { Components = components, Data = button.Data, Index = index, OffsetY = button.OffsetY } )
		UpdateButtonStates( ScreenAnchors.LevelUpScreen )

		TeleportCursor({ OffsetX = button.OffsetX + LevelUpUI.RightArrowOffsetX, OffsetY = button.OffsetY + LevelUpUI.RightArrowOffsetY })
		if not GetConfigOptionValue({ Name = "UseMouse" }) then
			RunInteractMethod({ Id = components["RightArrowButton"..index].Id, Method = "HighlightOn" })
		end
		ModifyTextBox({ Id = ScreenAnchors.LevelUpScreen.Components.SubTitleKeys.Id, Text = "MetaUpgradeMenu_Subtitle_Key", LuaKey = "TempTextData", LuaValue = { CurrentAmount = GameState.LockKeys }})
	else

		thread( PulseAnimation, {Id = components[lockIconKey].Id, ScaleTarget = 1.4, ScaleDuration = 0.25, HoldDuration = 0, PulseBias = 0.1 })
		thread( CannotUnlockMetaupgrade, components[metaUpgradeNextCostKey].Id )
		thread( PlayVoiceLines, HeroVoiceLines.NotEnoughLockKeysVoiceLines, true )
	end
end

function CloseMetaUpgradeScreen( screen, button )
	UpdateSeenMetaUpgrades()
	DisableShopGamepadCursor()
	SetConfigOption({ Name = "FreeFormSelectWrapY", Value = false })
	SetAnimation({ DestinationId = screen.Components.ShopBackground.Id, Name = "LevelUpMirrorOut" })
	CloseScreen( GetAllIds( screen.Components ), 0.1 )
	ScreenAnchors.LevelUpScreen = nil
	UnfreezePlayerUnit()
	screen.KeepOpen = false
	OnScreenClosed({Flag = "MetaUpgrade"})

	if screen.PointsAddedThisTime > 0 then
		thread( PlayVoiceLines, GlobalVoiceLines.MetaUpgradeSelectedVoiceLines )
		PlaySound({ Name = "/SFX/Menu Sounds/MirrorCloseWithUpgrade" })
	else
		PlaySound({ Name = "/SFX/Menu Sounds/MirrorCloseNoUpgrade" })
	end
end

function FadeAndDestroyLock( lockId )
	SetAnimation({ DestinationId = lockId, Name = "LockedIconRelease"})
	wait(1)
	Destroy({Id = lockId})
end

function GetMetaUpgradeStatDelta(upgradeData)
	local topLevelTable = upgradeData;
	if topLevelTable.ChangeValue == nil then
		topLevelTable = upgradeData.PropertyChanges[1]
	end

	if topLevelTable ~= nil then
		local key = "ChangeValue"
		if not isint(topLevelTable[key]) or topLevelTable.FormatAsPercent then
			key = "ChangeValuePercentDelta"
		end
		return topLevelTable[key]
	end
	return 0
end

function UpdateSeenMetaUpgrades()
	GameState.LastUnlockedMetaUpgrades = {}
	for k, upgradeName in pairs( MetaUpgradeOrder ) do
		local upgradeData = MetaUpgradeData[upgradeName]
		--if IsGameStateEligible( CurrentRun, upgradeData ) then
		if GameState.MetaUpgradesUnlocked[upgradeName] then
			table.insert( GameState.LastUnlockedMetaUpgrades, upgradeName )
		end
	end
end