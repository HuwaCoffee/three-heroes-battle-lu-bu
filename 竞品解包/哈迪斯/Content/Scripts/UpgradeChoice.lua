
function OpenUpgradeChoiceMenu( lootData )
	local upgradeName = lootData.Name
	local upgradeChoiceData = LootData[upgradeName]
	local upgradeOptions = lootData.UpgradeOptions
	if upgradeOptions == nil then
		SetTraitsOnLoot( lootData )
		upgradeOptions = lootData.UpgradeOptions
	end

	OnScreenOpened({Flag = "BoonMenu", PersistCombatUI = true })
	FreezePlayerUnit("BoonMenuOpen")
	SetPlayerInvulnerable("BoonMenuOpen")
	EnableShopGamepadCursor()

	local screen = { Components = {} }
	local components = screen.Components

	screen.SubjectName = upgradeName
	components.ShopBackgroundDim = CreateScreenComponent({ Name = "rectangle01", Group = "Combat_Menu" })
	components.ShopBackgroundSplatter = CreateScreenComponent({ Name = "BoonBackground", Group = "Combat_Menu" })
	components.ShopBackground = CreateScreenComponent({ Name = "BoonBox", Group = "Combat_Menu" })


	SetScale({ Id = components.ShopBackgroundDim.Id, Fraction = 4 })
	SetColor({ Id = components.ShopBackgroundDim.Id, Color = {0.15, 0.15, 0.15, 0.7} })

	wait(0.25)

	components.ShopFrontFx = CreateScreenComponent({ Name = "BoonSelectInFrontFx", Group = "Combat_Menu" })

	components.ShopBoonIcon = CreateScreenComponent({ Name = "rectangle01", Group = "Combat_Menu", X = 182, Y = 160 })
	SetAnimation({ DestinationId = components.ShopBoonIcon.Id, Name = upgradeChoiceData.Icon, Scale = 0.5 })

	-- components.ShopFrontHand = CreateScreenComponent({ Name = "rectangle01", Group = "Combat_Menu" })
	-- SetAnimation({ DestinationId = components.ShopFrontHand.Id, Name = "BoonSelectFrontHand" })

	components.ShopLighting = CreateScreenComponent({ Name = "BoonSelectLighting", Group = "Combat_Menu_Additive" })
	SetColor({ Id = components.ShopLighting.Id, Color = upgradeChoiceData.LightingColor })


	-- Title
	CreateTextBox({ Id = components.ShopBackground.Id, Text = upgradeChoiceData.MenuTitle or "UpgradeChoiceMenu_Title", LuaKey = "TempTextData", LuaValue = {Name = upgradeName},
		FontSize = 32,
		OffsetX = -30, OffsetY = -465,
		Color = Color.White,
		Font = "SpectralSCLightTitling",
		ShadowBlur = 0, ShadowColor = {0,0,0,1}, ShadowOffset={0, 8},
		OutlineThickness = 3,
		Justification = "Center"
	})

	RandomSynchronize()

	-- Flavor Text
	if upgradeChoiceData.FlavorTextIds ~= nil then
		local flavorText = GetRandomValue( upgradeChoiceData.FlavorTextIds )
		CreateTextBox({ Id = components.ShopBackground.Id, Text = flavorText,
				FontSize = 16,
				OffsetY = -410, Width = 840,
				Color = {0.698, 0.702, 0.514, 1.0},
				Font = "AlegreyaSansSCRegular",
				ShadowBlur = 0, ShadowColor = {0,0,0,0}, ShadowOffset={0, 3},
				Justification = "Center" })
	end


	local tooltipData = {}

	local itemLocationY = 370
	local itemLocationX = ScreenCenterX - 355
	local firstOption = true
	local buttonOffsetX = 350

	if IsEmpty( upgradeOptions ) then
		table.insert(upgradeOptions, { ItemName = "FallbackMoneyDrop", Type = "Consumable" })
	end

	if TableLength( upgradeOptions ) > 1 then
		-- Only create the "Choose One" textbox if there's something to choose
		CreateTextBox({ Id = components.ShopBackground.Id, Text = "UpgradeChoiceMenu_SubTitle",
			FontSize = 30,
			OffsetX = -340, OffsetY = -318,
			Color = Color.White,
			Font = "AlegreyaSansSCRegular",
			ShadowBlur = 0, ShadowColor = {0,0,0,1}, ShadowOffset={0, 2},
			Justification = "Center"
		})
	end

	for itemIndex, itemData in ipairs( upgradeOptions ) do
		local itemBackingKey = "Backing"..itemIndex
		components[itemBackingKey] = CreateScreenComponent({ Name = "TraitBacking", Group = "Combat_Menu", X = ScreenCenterX, Y = itemLocationY })
		SetScaleY({ Id = components[itemBackingKey].Id, Fraction = 1.25 })
		local upgradeData = nil
		local upgradeTitle = nil
		local upgradeDescription = nil
		if itemData.Type == "Trait" then
			upgradeData =  GetProcessedTraitData(CurrentRun.Hero, itemData.ItemName, lootData.Rarity[itemIndex])
			local traitNum = GetTraitCount(CurrentRun.Hero, upgradeData)
			if HeroHasTrait(itemData.ItemName) then
				upgradeTitle = "TraitLevel_Upgrade"

				upgradeData.Title = upgradeData.Name
				upgradeData.OldLevel = traitNum;
				upgradeData.NewLevel = traitNum + 1;
			else
				upgradeTitle= upgradeData.Name

				upgradeData.Title = upgradeData.Name .."_Initial"
				if not HasDisplayName({ Text = upgradeData.Title }) then
					upgradeData.Title = upgradeData.Name
				end
			end

			tooltipData = upgradeData
			SetTraitTextData( tooltipData )
			upgradeDescription = upgradeData.Title

		elseif itemData.Type == "Consumable" then
			-- TODO(Dexter) Determinism
			upgradeData = GetRampedConsumableData(ConsumableData[itemData.ItemName], lootData.Rarity[itemIndex])
			upgradeTitle = upgradeData.Name
			upgradeDescription = upgradeTitle

			if upgradeData.UseFunctionArgs ~= nil and upgradeData.UseFunctionArgs.TraitName ~= nil then
				local processedTraitData =  GetProcessedTraitData(CurrentRun.Hero, upgradeData.UseFunctionArgs.TraitName)
				SetTraitTextData( processedTraitData )
				tooltipData = MergeTables( tooltipData, processedTraitData )
			else
				tooltipData = upgradeData
			end
		end

		-- Setting button graphic based on boon type
		local purchaseButtonKey = "PurchaseButton"..itemIndex


		local iconOffsetX = -323
		local iconOffsetY = -2

		components[purchaseButtonKey] = CreateScreenComponent({ Name = "BoonSlot"..itemIndex, Group = "Combat_Menu", Scale = 1, X = itemLocationX + buttonOffsetX, Y = itemLocationY })

		if lootData.Rarity[itemIndex] ~= "Common" then
			components[purchaseButtonKey.."Patch"] = CreateScreenComponent({ Name = "BlankObstacle", Group = "Combat_Menu", X = iconOffsetX + itemLocationX + buttonOffsetX + 15, Y = iconOffsetY + itemLocationY })
			SetAnimation({ DestinationId = components[purchaseButtonKey.."Patch"].Id, Name = "BoonRarityPatch"})
			SetColor({ Id = components[purchaseButtonKey.."Patch"].Id, Color = Color["BoonPatch" .. lootData.Rarity[itemIndex]] })
		end

		if upgradeData.Icon ~= nil then
			components[purchaseButtonKey.."Icon"] = CreateScreenComponent({ Name = "BlankObstacle", Group = "Combat_Menu", X = iconOffsetX + itemLocationX + buttonOffsetX, Y = iconOffsetY + itemLocationY })
			SetAnimation({ DestinationId = components[purchaseButtonKey.."Icon"].Id, Name = upgradeData.Icon .. "_Large" })
		end

		components[purchaseButtonKey.."Frame"] = CreateScreenComponent({ Name = "BlankObstacle", Group = "Combat_Menu", X = iconOffsetX + itemLocationX + buttonOffsetX, Y = iconOffsetY + itemLocationY })
		SetAnimation({ DestinationId = components[purchaseButtonKey.."Frame"].Id, Name = "Frame_Boon_Menu_".. lootData.Rarity[itemIndex]})

		-- Button data setup
		components[purchaseButtonKey].OnPressedFunctionName = "HandleUpgradeChoiceSelection"
		components[purchaseButtonKey].Data = upgradeData
		components[purchaseButtonKey].UpgradeName = upgradeName
		components[purchaseButtonKey].Type = itemData.Type

		-- Creates upgrade slot text
		SetInteractProperty({ DestinationId = components[purchaseButtonKey].Id, Property = "TooltipOffsetX", Value = 640 })
		local selectionString = "UpgradeChoiceMenu_PermanentItem"
		local selectionStringColor = Color.Black

		if itemData.Type == "Trait" then
			local traitData = TraitData[itemData.ItemName]
			if traitData.Slot ~= nil then
				selectionString = "UpgradeChoiceMenu_"..traitData.Slot
			end
		elseif itemData.Type == "Consumable" then
			selectionString = upgradeData.UpgradeChoiceText or "UpgradeChoiceMenu_PermanentItem"
		end

		local textOffset = 135 - buttonOffsetX


		CreateTextBox({ Id = components[purchaseButtonKey].Id, Text = "Boon_"..lootData.Rarity[itemIndex] ,
			FontSize = 25,
			OffsetX = textOffset + 600, OffsetY = -60,
			Width = 720,
			Color = Color["BoonPatch" .. lootData.Rarity[itemIndex]],
			Font = "AlegreyaSansSCLight",
			ShadowBlur = 0, ShadowColor = {0,0,0,1}, ShadowOffset={0, 2},
			Justification = "Right"
		})

		CreateTextBox({ Id = components[purchaseButtonKey].Id,
			Text = upgradeTitle,
			FontSize = 25,
			OffsetX = textOffset, OffsetY = -55,
			Color = Color["BoonPatch" .. lootData.Rarity[itemIndex]],
			Font = "AlegreyaSansSCLight",
			ShadowBlur = 0, ShadowColor = {0,0,0,1}, ShadowOffset={0, 2},
			Justification = "Left",
			LuaKey = "TooltipData", LuaValue = tooltipData,
		})

		CreateTextBoxWithFormat({ Id = components[purchaseButtonKey].Id,
			Text = upgradeDescription,
			OffsetX = textOffset, OffsetY = -30,
			Width = 615,
			Justification = "Left",
			VerticalJustification = "Top",
			LineSpacingBottom = 8,
			UseDescription = true,
			LuaKey = "TooltipData", LuaValue = tooltipData,
			Format = "BaseFormat",
			VariableAutoFormat = "BoldFormatGraft",
			TextSymbolScale = 0.8,
		})


		if firstOption then
			TeleportCursor({ OffsetX = itemLocationX + buttonOffsetX, OffsetY = itemLocationY })
			firstOption = false
		end

		itemLocationY = itemLocationY + 220
	end

	HandleScreenInput( screen )

end

function GetRarityValue( rarity )
	local rarityOrdering = {"Common", "Rare", "Epic", "Legendary"}
	return GetKey(rarityOrdering, rarity)
end

function GetWeaponUpgradeChoice( traitNames )
	return GetRandomValue(GetEligibleWeaponTraits( traitNames ))
end

function GetPriorityTraits( traitNames )
	if traitNames == nil then
		return {}
	end

	local priorityOptions = {}

	local traitNames = GetEligibleWeaponTraits(traitNames)
	local heroHasPriorityTrait = false
	for index, traitName in ipairs(traitNames) do
		if not HeroHasTrait(traitName) then
			local data = { ItemName = traitName, Type = "Trait"}
			table.insert(priorityOptions, data)
		else
			heroHasPriorityTrait = true
		end
	end

	if heroHasPriorityTrait then
		return { GetRandomValue(priorityOptions) }
	end

	return priorityOptions;
end

function GetEligibleWeaponTraits( traitNames )
	local ineligibleTraits = {}

	for i, traitData in pairs( CurrentRun.Hero.Traits ) do
		local traitGod = traitData.God
		local traitSlot = traitData.Slot
		if traitGod ~= nil and traitSlot  ~= nil then
			-- If the traits overlap type and aren't the same name then that slot is taken
			for s, possibleTraitName in pairs( traitNames ) do
				local possibleTraitData = TraitData[possibleTraitName]
				if possibleTraitData ~= nil and traitGod ~= possibleTraitData.God and traitSlot == possibleTraitData.Slot then
					table.insert(ineligibleTraits, possibleTraitName)
				end
			end
		end
	end

	local eligibleTraits = {}
	for i, traitName in pairs(traitNames) do
		if not Contains(ineligibleTraits, traitName) then
			table.insert(eligibleTraits, traitName)
		end
	end
	
	while TableLength( eligibleTraits ) > 3 do
		RemoveRandomValue( eligibleTraits )
		eligibleTraits = CollapseTable( eligibleTraits )
	end
	-- Sort traits in the following order: Melee, Secondary, Rush, Range
	table.sort(eligibleTraits, function (x, y)
		local slotToInt = function( slot )
			if slot.Slot == "Melee" then
				return 0
			elseif slot.Slot == "Secondary" then
				return 1
			elseif slot.Slot == "Ranged" then
				return 2
			elseif slot.Slot == "Rush" then
				return 3
			end
			return 99
		end
		return slotToInt(TraitData[x]) < slotToInt(TraitData[y])
	end)
	return eligibleTraits
end

function GetEligibleTraitUpgrades ( lootData )
	local eligibleTraits = DeepCopyTable( lootData.Traits )

	if lootData.LinkedUpgrades == nil then
		return eligibleTraits
	end

	local linkedTraits = {}
	local orderedLinkedUpgrades = CollapseTableAsOrderedKeyValuePairs( lootData.LinkedUpgrades )
	for i, kvp in ipairs( orderedLinkedUpgrades ) do
		local traitName = kvp.Key
		local dependencyTable = kvp.Value
		local hasOneOf = false

		if dependencyTable.OneOf ~= nil then
			for j, dependentTraitName in ipairs(dependencyTable.OneOf) do
				if not hasOneOf and HeroHasTrait(dependentTraitName) then
					hasOneOf = true
				end
			end
		end


		if hasOneOf then
			table.insert( linkedTraits, traitName )
		end
	end

	return CombineTablesIPairs(eligibleTraits, linkedTraits )
end

function GetConsumableChoice( consumablesData )

	return GetRandomValue( GetEligibleConsumableNames( consumablesData ))
end

function GetEligibleConsumableNames( consumablesData )
	local eligibleConsumables = {}
	for i, consumableName in ipairs( CollapseTableOrdered(consumablesData) ) do
		if IsGameStateEligible( CurrentRun, ConsumableData[consumableName] ) then
			table.insert( eligibleConsumables, consumableName )
		end
	end
	return eligibleConsumables
end

function GetEligibleUpgrades( upgradeOptions, lootData, upgradeChoiceData )
	local eligibleUpgrades = {}

	if lootData.StackOnly then
		local upgradeableGodTraitsKVPs = CollapseTableAsOrderedKeyValuePairs(GetAllUpgradeableGodTraits())
		for i, kvp in ipairs( upgradeableGodTraitsKVPs ) do
			local traitName = kvp.Key
			table.insert(eligibleUpgrades, { ItemName = traitName, Type = "Trait"})
		end
	else
		for i, traitName in ipairs(GetEligibleWeaponTraits(upgradeChoiceData.WeaponUpgrades)) do
			local exists = false
			for s, itemData in pairs(upgradeOptions) do
				if itemData.ItemName == traitName then
					exists = true
				end
			end

			if not exists then
				table.insert(eligibleUpgrades, { ItemName = traitName, Type = "Trait"})
			end
		end

		local eligibleTraitUpgrades = GetEligibleTraitUpgrades(upgradeChoiceData) or {}

		for i, traitName in ipairs(eligibleTraitUpgrades) do
			table.insert(eligibleUpgrades, { ItemName = traitName, Type = "Trait"})
		end

		for i, consumableName in ipairs(GetEligibleConsumableNames( upgradeChoiceData.Consumables )) do
			table.insert(eligibleUpgrades, { ItemName = consumableName, Type = "Consumable" })
		end
	end

	local toRemove = {}
	for i, upgradeData in ipairs(eligibleUpgrades) do
		local data = nil
		if upgradeData.Type == "Consumable" then
			data = ConsumableData[upgradeData.ItemName]
		elseif upgradeData.Type == "Trait" then
			data = TraitData[upgradeData.ItemName]
		end

		if not lootData.StackOnly and upgradeData.Type == "Trait" and HeroHasTrait(upgradeData.ItemName) then
			table.insert(toRemove, upgradeData)
		elseif not IsGameStateEligible(CurrentRun, data) then
			table.insert(toRemove, upgradeData)
		end
	end

	for i, value in ipairs(toRemove) do
		RemoveValue(eligibleUpgrades, value )
	end
	eligibleUpgrades = CollapseTableOrdered(eligibleUpgrades)
	return eligibleUpgrades
end

function HandleUpgradeChoiceSelection( screen, button )
	local buttonId = button.Id
	local upgradeData = button.Data
	local currentRun = CurrentRun

	if button.Type == "Trait" then
		-- handle trait
		AddTraitToHero({ TraitData = upgradeData, PreProcessedForDisplay = true })
	elseif button.Type == "Consumable" then
		-- handle consumable
		local consumableName = upgradeData.Name
		local consumableId = SpawnObstacle({ Name = consumableName, DestinationId = CurrentRun.Hero.ObjectId, Group = "Standing" })
		local consumable = CreateConsumableItemFromData( consumableId, upgradeData, 0 )
	end

	CloseUpgradeChoiceScreen( screen, button )
	IncrementTableValue( GameState.LootPickups, button.UpgradeName )
	CheckCodexUnlock( "OlympianGods", button.UpgradeName )
	CheckCodexUnlock( "Items", button.UpgradeName )

	UpgradeAcquiredPresentation( button.UpgradeName, buttonId )

	wait( 0.2, RoomThreadName )
	if CheckRoomExitsReady( CurrentRun.CurrentRoom ) then
		UnlockRoomExits()
	end

end

function CloseUpgradeChoiceScreen( screen, button )
	DisableShopGamepadCursor()
	SetAnimation({ DestinationId = screen.Components.ShopBackground.Id, Name = "BoonSelectOut" })
	CloseScreen( GetAllIds( screen.Components ), 0.25 )
	if not LootData[screen.SubjectName].SelectionSound then
		PlaySound({ Name = "/SFX/Menu Sounds/GeneralWhooshMENU" })
	else
		PlaySound({ Name = LootData[screen.SubjectName].SelectionSound })
	end
	UnfreezePlayerUnit("BoonMenuOpen")
	SetPlayerVulnerable("BoonMenuOpen")
	screen.KeepOpen = false
	OnScreenClosed({Flag = "BoonMenu"})

	NotifyResultsTable[ UIData.BoonMenuId ] = screen.SubjectName
	notifyExistingWaiters( UIData.BoonMenuId )

	if CurrentRun.Hero.IsDead then
		HideCombatUI()
		return
	end

	CheckObjectiveSet("AdvancedTooltipPrompt")

	if not IsEmpty(LootObjects)  then
		for itemId, item in pairs( LootObjects ) do
			if IsAlive({ Id = itemId }) then
				SetTraitsOnLoot( item )
			end
		end
	end
end