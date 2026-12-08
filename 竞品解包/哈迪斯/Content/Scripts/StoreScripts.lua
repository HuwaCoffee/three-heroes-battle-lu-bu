
function FillInShopOptions( args )
	if args == nil then
		args = {}
	end
	local storeData = nil
	if args.StoreData ~= nil then
		storeData = args.StoreData
	else
		storeData = StoreData
	end

	local store =
	{
		StoreOptions = {}
	}

	if storeData.Traits ~= nil then
		for i, itemName in pairs(  storeData.Traits ) do
			if not Contains( storeData.GuaranteedItems, itemName) and IsTraitEligible(CurrentRun, TraitData[itemName]) then
				upgradeData = {}
				upgradeData.Name = itemName
				upgradeData.Type = "Trait"

				table.insert( store.StoreOptions, upgradeData )
			end
		end
	end

	if storeData.Consumables ~= nil then
		for i, itemName in pairs( storeData.Consumables ) do
			if not Contains( storeData.GuaranteedItems, itemName ) then
				local upgradeData = ConsumableData[itemName]
				if StoreItemEligible(upgradeData, args) then
					upgradeData = {}
					upgradeData.Name = itemName
					upgradeData.Type = "Consumable"
					table.insert ( store.StoreOptions, upgradeData )
				end
			end
		end
	end

	local cosmetics = {}
	local cosmeticOffers = 0
	if storeData.CosmeticOffers then
		cosmeticOffers = storeData.CosmeticOffers.Amount
		if cosmeticOffers == nil then
			cosmeticOffers = RandomInt( storeData.CosmeticOffers.Min, storeData.CosmeticOffers.Max )
		end
		if cosmeticOffers == nil or cosmeticOffers < 0 then
			cosmeticOffers = 0
		end
	end

	if storeData.CosmeticOffers ~= nil then
		for i, itemName in pairs( storeData.CosmeticOffers.Options ) do
			if not GameState.Cosmetics[itemName] then
				upgradeData = {}
				upgradeData.Name = itemName
				upgradeData.Type = "Cosmetic"

				table.insert ( cosmetics, upgradeData )
			end
		end

		while TableLength( cosmetics ) > cosmeticOffers do
			RemoveRandomValue( cosmetics )
		end
	end

	local healOffers = {}
	local healOfferAmount = 0

	if storeData.HealingOffers then
		healOfferAmount = storeData.HealingOffers.Amount
		if healOfferAmount == nil then
			healOfferAmount = RandomInt( storeData.HealingOffers.Min, storeData.HealingOffers.Max )
		end
		if healOfferAmount == nil or healOfferAmount < 0 then
			healOfferAmount = 0
		end
	end
	for i=1, healOfferAmount do
		local healOfferData = GetRandomValue( storeData.HealingOffers.Options )
		local upgradeData = DeepCopyTable( healOfferData )

		if upgradeData then
			table.insert( healOffers, upgradeData )
		end
	end

	local godTraits = {}
	if storeData.GodTraitOffers ~= nil then
		local godTraitNumber = RandomInt( storeData.GodTraitOffers.Min, storeData.GodTraitOffers.Max )
		local godTraitOptions = ShallowCopyTable( storeData.GodTraitOffers.Types)
		local ignoredGod = nil
		for i=1, godTraitNumber do
			local pickedGod = GetEligibleInteractedGod( ignoredGod )
			if pickedGod ~= nil then
				upgradeData = {}
				upgradeData.Name = "RandomLoot"
				upgradeData.Type = "Boon"
				upgradeData.Args = { ForceLootName = pickedGod, BoughtFromShop = true, DoesNotBlockExit = true }
				ignoredGod = pickedGod
				table.insert( godTraits, upgradeData )
			end
		end
	end



	while TableLength( store.StoreOptions ) > ( storeData.MaxOffers - TableLength( godTraits ) - healOfferAmount - cosmeticOffers ) do
		RemoveRandomValue( store.StoreOptions )
	end
	store.StoreOptions = CollapseTable( store.StoreOptions )
	store.StoreOptions = CombineTables( healOffers, store.StoreOptions )
	store.StoreOptions = CombineTables( store.StoreOptions, godTraits )
	store.StoreOptions = CombineTables( store.StoreOptions, cosmetics )

	return store
end

function StoreItemEligible( itemData, args )
	if itemData.RequiredNextMaps and (args.RoomName == nil or not Contains( itemData.RequiredNextMaps, args.RoomName )) then
		return false
	end

	if itemData.RequiredFalseNextMaps and Contains( itemData.RequiredFalseNextMaps, args.RoomName ) then
		return false
	end

	if itemData.RequireUpgradableTraits and not UpgradableGodTraitCountAtLeast( 0 )  then
		return false
	end
	return IsGameStateEligible( CurrentRun, itemData )
end

function RunShopGeneration( roomData )
	if IsWellShopEligible( CurrentRun, roomData ) then
		roomData.Store = FillInShopOptions({ StoreData = StoreData.RoomShop, RoomName = roomData.Name })
	end
	if roomData.ChosenRewardType == "Shop" then
		roomData.Store = FillInShopOptions({ RoomName = roomData.Name, StoreData = StoreData.WorldShop })
	end
end

function SkipToShop()
	ImmediatelyDoRoomSkip({ DepthSkip = GetDepthSkip( "A_Shop01" ), ForceNextRoom = "A_Shop01" })
end

function SkipToBiome()
	ImmediatelyDoRoomSkip(
		{
			NewBiomeDepth = 0,
			ForceNextRoomSet = "Asphodel",
			DepthSkip = GetDepthSkip( "A_PreBoss01" ) + 1,
		}
	)
end

function SkipToPreBoss()
	ImmediatelyDoRoomSkip({ DepthSkip = GetDepthSkip( "A_PreBoss01" ), ForceNextRoom = "A_PreBoss01" })
end

function GetDepthSkip( roomName )

	local currentBiomeDepth = GetBiomeDepth( CurrentRun )
	local roomBiomeDepth = RandomInt( math.max( currentBiomeDepth + 1, RoomData[roomName].ForceAtBiomeDepthMin ), RoomData[roomName].ForceAtBiomeDepthMax )
	local depthSkip = roomBiomeDepth - currentBiomeDepth - 1
	return depthSkip

end


function CreateSkipPoint( args )
	if not IsGameStateEligible( CurrentRun, ObstacleData.BoatGate ) then
		return
	end

	local boatPoints = GetIdsByType({ Name = "BoatPoint"})
	local boatGate = DeepCopyTable( ObstacleData.BoatGate )

	boatGate.ObjectId = SpawnObstacle({ Name = "BoatGate", Group = "Standing", DestinationId = boatPoints, AttachedTable = boatGate })
	SetupObstacle( boatGate )
	local skipPointData = ChooseNextRoomData( CurrentRun, args )
	local skipToRoom = CreateRoom( skipPointData )

	if args.ForceNextRoomSet then
		skipToRoom.DoorBiomeSkip = { args.ForceNextRoomSet }
		skipToRoom.DepthSkip = args.NewBiomeDepth
		skipToRoom.DoorDepthSkip = args.DepthSkip
	else
		skipToRoom.DepthSkip = args.DepthSkip
	end
	boatGate.UseText = "UseEnterBoat"
	boatGate.EntranceFunctionName = "RoomEntranceBoat"
	skipToRoom.OnUsedPresentationFunctionName = "BoatUsedPresentation"
	AssignRoomToExitDoor( boatGate, skipToRoom )
end

function ImmediatelyDoRoomSkip( args )
	local skipPointData = ChooseNextRoomData( CurrentRun, args )
	local skipToRoom = CreateRoom( skipPointData )

	if args.ForceNextRoomSet then
		skipToRoom.DoorBiomeSkip = { args.ForceNextRoomSet }
		skipToRoom.DepthSkip = args.NewBiomeDepth
		skipToRoom.DoorDepthSkip = args.DepthSkip
	else
		skipToRoom.DepthSkip = args.DepthSkip
	end
	skipToRoom.EntranceFunctionName = "RoomEntranceBoat"
	skipToRoom.OnUsedPresentationFunctionName = "BoatUsedPresentation"
	CloseStoreScreen( CurrentRun.CurrentRoom.Store.Screen)
	LeaveRoom( CurrentRun, skipToRoom )
end

OnUsed{ "WeaponShop",
	function( triggerArgs )
		StartUpStore()
	end
}

OnUsed{ "BoatPoint",
	function( triggerArgs )
		if not CheckRoomExitsReady( CurrentRun.CurrentRoom ) then
			thread( CannotUseLootPresentation, triggerArgs.triggeredById, triggerArgs.TriggeredByTable )
			return
		end
		CurrentRun.CurrentRoom.Store = FillInShopOptions( { StoreData = StoreData["SkipShop"], RoomName = CurrentRun.CurrentRoom.Name } )
		StartUpStore()
	end
}

function SpawnStoreItemsInWorld()
	local kitIds = GetIdsByType({ Name = "LootPoint" })
	if CurrentRun.CurrentRoom.Store == nil then
		CurrentRun.CurrentRoom.Store = FillInShopOptions({ RoomName = CurrentRun.CurrentRoom.Name, StoreData = StoreData.WorldShop })
	end

	CurrentRun.CurrentRoom.Store.SpawnedStoreItems = {}
	for i, itemData in pairs(CurrentRun.CurrentRoom.Store.StoreOptions) do
		if kitIds[i] ~= nil  then
			local spawnedItem = nil
			if itemData.Name == "StackUpgradeDrop" then
				spawnedItem = CreateStackLoot({ SpawnPoint = kitIds[i], Cost = GetProcessedValue( ConsumableData.StackUpgradeDrop.Cost ), DoesNotBlockExit = true, SuppressSpawnSounds = true, } )
			elseif itemData.Name == "WeaponUpgradeDrop" then
				spawnedItem = CreateWeaponLoot({ SpawnPoint = kitIds[i], Cost = GetProcessedValue( ConsumableData.WeaponUpgradeDrop.Cost ), DoesNotBlockExit = true, SuppressSpawnSounds = true, } )
			elseif itemData.Type == "Consumable" then
				local consumablePoint = SpawnObstacle({ Name = itemData.Name, DestinationId = kitIds[i], Group = "Standing" })
				local upgradeData =  GetRampedConsumableData( ConsumableData[itemData.Name] )
				spawnedItem = CreateConsumableItemFromData( consumablePoint, upgradeData )
			elseif itemData.Type == "Boon" then
				itemData.Args.SpawnPoint = kitIds[i]
				itemData.Args.Cost = GetProcessedValue( ConsumableData.RandomLoot.Cost )
				itemData.Args.DoesNotBlockExit = true
				itemData.Args.SuppressSpawnSounds = true
				spawnedItem = GiveLoot( itemData.Args )
				spawnedItem.CanReceiveGift = false
			end
			if spawnedItem ~= nil then
				spawnedItem.UseText = spawnedItem.PurchaseText or "Shop_UseText"
				table.insert( CurrentRun.CurrentRoom.Store.SpawnedStoreItems, spawnedItem )
			end
		end
	end
end

function UpdateCostText( object, textExists )
	textExists = textExists or false

	if object.Cost ~= nil and object.Cost > 0 then
		local costFontColor = Color.CostAffordable
		if object.Cost > CurrentRun.Money and not object.Purchased then
			costFontColor = Color.CostUnaffordable
		end

		if textExists then
			ModifyTextBox({ Id = object.ObjectId, ColorTarget = costFontColor, ColorDuration = 0.2 })
		else
			CreateTextBox({ Id = object.ObjectId, Text = "Shop_ItemCost", TextSymbolScale = 0.6, LuaKey = "TempTextData", LuaValue = { Amount = object.Cost }, FontSize = 24, OffsetY = -75, Color = costFontColor, Justification = "CENTER",
				Font="AlegreyaSansSCBold",
				FontSize=36,
				ShadowColor = {0,0,0,1},
				ShadowOffsetY=2,
				ShadowOffsetX=0,
				ShadowAlpha=1,
				ShadowBlur=0,
				OutlineColor={0,0,0,1},
				OutlineThickness=2,

			})
		end
	end
end

function ShowStoreScreen()

	local screen = { Components = {} }
	screen.Name = "Store"

	if IsScreenOpen( screen.Name ) then
		return
	end
	OnScreenOpened({ Flag = screen.Name, PersistCombatUI = true })
	FreezePlayerUnit()
	EnableShopGamepadCursor()

	PlaySound({ Name = "/SFX/Menu Sounds/DialoguePanelIn" })
	thread( PlayVoiceLines, GlobalVoiceLines.OpenedShopLines, true )

	CurrentRun.CurrentRoom.Store.Screen = screen
	local components = screen.Components

	local offeredWeaponUpgrades = {}

	components.ShopBackground = CreateScreenComponent({ Name = "ShopBackground", Group = "Combat_Menu" })
	components.CloseButton = CreateScreenComponent({ Name = "ButtonClose", Group = "Combat_Menu", Scale = 0.7 })
	Attach({ Id = components.CloseButton.Id, DestinationId = components.ShopBackground.Id, OffsetX = 0, OffsetY = 440 })
	components.CloseButton.OnPressedFunctionName = "CloseStoreScreen"
	components.CloseButton.ControlHotkey = "Cancel"

	-- Title
	CreateTextBox({ Id = components.ShopBackground.Id, Text = "Store_Title", FontSize = 32, OffsetX = -30, OffsetY = -445, Color = Color.White, Font = "SpectralSCLightTitling", ShadowBlur = 0, ShadowColor = {0,0,0,1}, ShadowOffset={0, 6}, Justification = "Center" })

	CreateTextBox({ Id = components.ShopBackground.Id, Text = "Store_Hint", FontSize = 14, OffsetX = 0, OffsetY = 380, Width = 840, Color = Color.Gray, Font = "AlegreyaSansSCBold", ShadowBlur = 0, ShadowColor = {0,0,0,1}, ShadowOffset={0, 2}, Justification = "Center" })

	-- Flavor Text
	local flavorTextOptions = { "WellShop_FlavorText01", "WellShop_FlavorText02", "WellShop_FlavorText03", }
	local flavorText = GetRandomValue( flavorTextOptions )
	CreateTextBox({ Id = components.ShopBackground.Id, Text = flavorText,
			FontSize = 16,
			OffsetY = -385, Width = 840,
			Color = {0.698, 0.702, 0.514, 1.0},
			Font = "AlegreyaSansSCRegular",
			ShadowBlur = 0, ShadowColor = {0,0,0,0}, ShadowOffset={0, 3},
			Justification = "Center" })

	-- image

	local tooltipData = {}

	local itemLocationStartY = ShopUI.ShopItemStartY
	local itemLocationYSpacer = ShopUI.ShopItemSpacerY
	local itemLocationMaxY = itemLocationStartY + 4 * itemLocationYSpacer

	local itemLocationStartX = ShopUI.ShopItemStartX
	local itemLocationXSpacer = ShopUI.ShopItemSpacerX
	local itemLocationMaxX = itemLocationStartX + 1 * itemLocationXSpacer

	local itemLocationTextBoxOffset = 380

	local itemLocationX = itemLocationStartX
	local itemLocationY = itemLocationStartY

	local numButtons = CurrentRun.CurrentRoom.Store.MaxOffers
	local firstUseable = false
	for itemIndex, upgradeData in ipairs( CurrentRun.CurrentRoom.Store.StoreOptions ) do
		if upgradeData ~= nil then
			if upgradeData.Type == "Trait" then
				upgradeData = GetProcessedTraitData( CurrentRun.Hero, upgradeData.Name )
				if upgradeData.CostIncreasePerStack ~= nil then
					upgradeData.Cost = upgradeData.Cost + GetTraitCount(CurrentRun.Hero, upgradeData) * upgradeData.CostIncreasePerStack
				end
				upgradeData.Type = "Trait"
				SetTraitTextData( upgradeData )
			elseif upgradeData.Type == "Consumable" then
				upgradeData =  GetRampedConsumableData( ConsumableData[upgradeData.Name] )
				upgradeData.Type = "Consumable"
			elseif upgradeData.Type == "Cosmetic" then
				upgradeData =  ConditionalItemData[ upgradeData.Name ]
				upgradeData.Type = "Cosmetic"
			end
			local tooltipData = upgradeData

			local discount = GetTotalHeroTraitValue("StoreCostMultiplier", {IsMultiplier = true})
			upgradeData.Cost = round( upgradeData.Cost * discount )

			local itemBackingSoldOutKey = "ItemBackingSoldOut"..itemIndex
			components[itemBackingSoldOutKey] = CreateScreenComponent({ Name = "BoonSlotInactive"..itemIndex, Group = "Combat_Menu", Scale = 1, X = itemLocationX, Y = itemLocationY })

			local purchaseButtonKey = "PurchaseButton"..itemIndex
			components[purchaseButtonKey] = CreateScreenComponent({ Name = "BoonSlot"..itemIndex, Group = "Combat_Menu", Scale = 1, X = itemLocationX, Y = itemLocationY })
			SetInteractProperty({ DestinationId = components[purchaseButtonKey].Id, Property = "TooltipOffsetX", Value = 650})

			if upgradeData.Icon ~= nil then
				local iconKey = "Icon"..itemIndex
				components[iconKey] = CreateScreenComponent({ Name = "BlankObstacle", X = itemLocationX - 323, Y = itemLocationY, Group = "Combat_Menu" })
				SetAnimation({ DestinationId = components[iconKey].Id , Name = upgradeData.Icon.."_Large" })
			end

			local itemBackingKey = "Backing"..itemIndex
			components[itemBackingKey] = CreateScreenComponent({ Name = "BlankObstacle", Group = "Combat_Menu", X = itemLocationX + itemLocationTextBoxOffset, Y = itemLocationY })
			
			local purchaseButtonTitleKey = "PurchaseButtonTitle"..itemIndex
			components[purchaseButtonTitleKey] = CreateScreenComponent({ Name = "BlankObstacle", Group = "Combat_Menu", Scale = 1, X = itemLocationX, Y = itemLocationY })
			
			CreateTextBoxWithFormat({ Id = components[purchaseButtonKey].Id, Text = upgradeData.Name,
				OffsetX = -225,
				OffsetY = -15,
				Format = "BaseFormat",
				UseDescription = true,
				VariableAutoFormat = "BoldFormatGraft",
				LuaKey = "TooltipData",
				LuaValue = tooltipData,
				Justification = "Left",
				VerticalJustification = "Top",
				Width = "615" })


			local costString = "@GUI\\Icons\\Currency"
			costString = upgradeData.Cost .. " " .. costString
			local costColor = Color.CostAffordableShop
			if CurrentRun.Money ~= nil and CurrentRun.Money < upgradeData.Cost then
				costColor = Color.CostUnaffordable
			end

			components[purchaseButtonKey].OnPressedFunctionName = "HandleWeaponMetaUpgradePurchase"
			if not firstUseable then
				TeleportCursor({ OffsetX = itemLocationX, OffsetY = itemLocationY })
				firstUseable = true
			end

			CreateTextBox({ Id = components[purchaseButtonTitleKey].Id, Text = costString, OffsetX = 410, OffsetY = -60, FontSize = 28, Color = costColor, Font = "AlegreyaSansSCRegular", Justification = "Right" })
			
			CreateTextBox({ Id = components[purchaseButtonTitleKey].Id, Text = upgradeData.Name,
				FontSize = 25,
				OffsetX = -225, OffsetY = -60,
				Width = 720,
				Color = costColor,
				Font = "AlegreyaSansSCBold",
				ShadowBlur = 0, ShadowColor = {0,0,0,1}, ShadowOffset={0, 2},
				Justification = "Left",
			})

			components[purchaseButtonKey].Data = upgradeData
			components[purchaseButtonKey].WeaponName = currentWeapon
			components[purchaseButtonKey].Index = itemIndex
			components[purchaseButtonKey].TitleId = components[purchaseButtonTitleKey].Id

			if CurrentRun.CurrentRoom.Store.Buttons == nil then
				CurrentRun.CurrentRoom.Store.Buttons = {}
			end
			table.insert(CurrentRun.CurrentRoom.Store.Buttons, components[purchaseButtonKey])
		end
		itemLocationX = itemLocationX + itemLocationXSpacer
		if itemLocationX >= itemLocationMaxX then
			itemLocationX = itemLocationStartX
			itemLocationY = itemLocationY + itemLocationYSpacer
		end
	end

	HandleScreenInput( screen )

end

function StartUpStore()
	if CurrentRun.CurrentRoom.Store == nil then
		CurrentRun.CurrentRoom.Store = FillInShopOptions({ RoomName = CurrentRun.CurrentRoom.Name, StoreData = StoreData.RoomShop })
	end
	if TableLength( CurrentRun.CurrentRoom.Store.StoreOptions ) > 0 then
		thread( PlayVoiceLines, HeroVoiceLines.WellShopUsedVoiceLines, true )
	else
		thread( PlayVoiceLines, HeroVoiceLines.WellShopSoldOutVoiceLines, true )
	end
	ShowStoreScreen()
end

function CloseStoreScreen( screen, button )
	CurrentRun.CurrentRoom.Store.StoreOptions = CollapseTable( CurrentRun.CurrentRoom.Store.StoreOptions )
	DisableShopGamepadCursor()
	CloseScreen( GetAllIds( screen.Components ) )
	CurrentRun.CurrentRoom.Store.Buttons = {}
	PlaySound({ Name = "/SFX/Menu Sounds/GeneralWhooshMENU" })
	UnfreezePlayerUnit()
	screen.KeepOpen = false
	OnScreenClosed({Flag = "Store"})
	thread( MarkObjectiveComplete, "ShopPrompt" )

	if CurrentRun.CurrentRoom.Store.CosmeticUnlocked ~= nil then
		thread( DisplayUnlockText, {
			TitleText = "Store_CosmeticUnlocked_Title",
			SubtitleText = "Store_CosmeticUnlocked_Subtitle",
			SubtitleData = { LuaKey = "TempTextData", LuaValue = { Name = CurrentRun.CurrentRoom.Store.CosmeticUnlocked }}
		})
		CurrentRun.CurrentRoom.Store.CosmeticUnlocked = nil
	end
end

function HandleWeaponMetaUpgradePurchase( screen, button )
	local upgradeData = button.Data
	local weaponData = WeaponData[button.WeaponName]

	if CurrentRun.Money == nil or CurrentRun.Money < upgradeData.Cost then
		Flash({ Id = screen.Components["PurchaseButton".. button.Index].Id, Speed = 2, MinFraction = 1, MaxFraction = 0.0, Color = Color.CostUnaffordable, ExpireAfterCycle = true })
		CantAffordPresentation()
		return
	end

	thread( InCombatText, CurrentRun.Hero.ObjectId, "Player_Purchase", 1, {LuaKey = "TempTextData", LuaValue = { Name = upgradeData.Name }})
	PlaySound({ Name = "/Leftovers/Menu Sounds/StoreSellingItem" })
	thread( PlayVoiceLines, GlobalVoiceLines.PurchasedWellShopItemVoiceLines, true )
	SpendMoney( upgradeData.Cost, upgradeData.Name or "WeaponUpgrade" )
	local values = {}
	for i, value in pairs (CurrentRun.CurrentRoom.Store.StoreOptions) do
		if value.Name == upgradeData.Name then
			CurrentRun.CurrentRoom.Store.StoreOptions[i] = nil
		end
	end

	if upgradeData.Type == "Trait" then
		AddTraitToHero({ TraitData = upgradeData })
	elseif upgradeData.Type == "Consumable" then
		local consumableName = upgradeData.Name
		local consumableId = SpawnObstacle({ Name = consumableName, DestinationId = CurrentRun.Hero.ObjectId, Group = "Standing" })
		local consumable = CreateConsumableItemFromData( consumableId, upgradeData, 0 )
	elseif upgradeData.Type == "Cosmetic" then
		GameState.Cosmetics[upgradeData.Name] = UIData.Constants.PENDING_REVEAL
		if upgradeData.Names ~= nil then
			for i, name in pairs(upgradeData.Names) do
				GameState.Cosmetics[name] = UIData.Constants.PENDING_REVEAL
			end
		end
		CurrentRun.CurrentRoom.Store.CosmeticUnlocked = upgradeData.Name
	end

	Destroy({ Id = screen.Components["PurchaseButtonTitle".. button.Index].Id })
	screen.Components["PurchaseButtonTitle".. button.Index] = nil

	Destroy({ Id = screen.Components["Backing".. button.Index].Id })
	screen.Components["Backing".. button.Index] = nil

	Destroy({ Id = screen.Components["PurchaseButton".. button.Index].Id })
	screen.Components["PurchaseButton".. button.Index] = nil

	Destroy({ Id = screen.Components["Icon".. button.Index].Id })
	screen.Components["Icon".. button.Index] = nil

	thread( PlayRandomEligibleVoiceLines, { upgradeData.PurchasedLines } )

	for i, button in pairs(CurrentRun.CurrentRoom.Store.Buttons) do
		UpdateCostButton( button )
	end
end


function UpdateCostButton(button)
	if button == nil then
		return
	end

	local upgradeData = button.Data
	local costColor = Color.CostAffordable
	if CurrentRun.Money == nil or CurrentRun.Money < upgradeData.Cost then
		costColor = Color.CostUnaffordable
	end
	ModifyTextBox({ Id = button.TitleId, Color = costColor })
end

function StoreCostSort( itemA, itemB )
	return itemA.Cost < itemB.Cost
end