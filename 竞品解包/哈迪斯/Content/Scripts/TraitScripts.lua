
function RunTraitThreads(source)
	for index, trait in pairs(CurrentRun.Hero.Traits) do
		if trait.DumbFireWeapons ~= nil then
			thread(DumbFireWeapon, source, trait.Name, trait.DumbFireWeapons)
		end
	end
end

function DumbFireWeapon(source, traitName, args)
	while UseTrait( CurrentRun.Hero, traitName ) do
		local randomStrikePointId = SpawnObstacle({ Name = "InvisibleTarget", Group = "Scripting", DestinationId = CurrentRun.Hero.ObjectId, OffsetX = RandomFloat(-1 * args.Radius, args.Radius), OffsetY = RandomFloat(-1 * args.Radius, args.Radius )})
		FireWeaponFromUnit({ Weapon = args.Weapon,  AutoEquip = true, Id = source.ObjectId, DestinationId = randomStrikePointId, })
		Destroy({Id = randomSTrikePointId})
		wait(RandomFloat(args.IntervalMin, args.IntervalMax))
	end
end

function GetProcessedTraitData(unit, traitName, rarity )
	local traitData = ProcessTraitData(unit, traitName, rarity )
	ReplaceDerivedValues(traitData)
	return traitData
end

function ReplaceDerivedValues(traitData)
	local changes = {}
	if traitData.PropertyChanges ~= nil then
		table.insert( changes, "PropertyChanges" )
	end
	if traitData.EnemyPropertyChanges ~= nil then
		table.insert( changes, "EnemyPropertyChanges" )
	end

	for i, changeKey in pairs(changes) do
		for s, propertyChange in pairs(traitData[changeKey]) do
			if propertyChange.DeriveValueFrom ~= nil then
				local referencedPropertyValue = nil
				for w, otherChangeKey in pairs ( changes ) do
					for t, otherPropertyChange in pairs(traitData[otherChangeKey]) do
						if referencedPropertyValue == nil then
							for key, value in pairs(otherPropertyChange) do
								if value == propertyChange.DeriveValueFrom then
									referencedPropertyValue = otherPropertyChange
								end
							end
						end
					end
				end
				assert(referencedPropertyValue ~= nil, "UseValue " .. propertyChange.DeriveValueFrom .. " not found on trait " .. traitData.Name )
				propertyChange.ChangeValue = referencedPropertyValue.ChangeValue
				if propertyChange.ChangeType == nil then
					propertyChange.ChangeType = referencedPropertyValue.ChangeType
				end
			end
		end
	end

	return traitData
end

function ApplyTraitAutoRamp( unit )
	for s, traitData in pairs(unit.Traits) do
		local changes = {}
		if traitData.PropertyChanges ~= nil then
			table.insert( changes, "PropertyChanges" )
		end
		if traitData.EnemyPropertyChanges ~= nil then
			table.insert( changes, "EnemyPropertyChanges" )
		end
		for i, changeKey in pairs(changes) do
			for s, propertyChange in pairs(traitData[changeKey]) do
				if propertyChange.AutoRamp then
					propertyChange.ChangeValue = GetProcessedValue(propertyChange)
				end
			end
		end
		ReplaceDerivedValues(traitData)
	end
end

function ProcessTraitData(unit, traitName, rarity )
	local traitData = DeepCopyTable(TraitData[traitName])
	local hasIdentical = GetTraitCount( unit, traitData ) >= 1
	local rarityMultiplier = 1
	if rarity ~= nil and traitData.RarityLevels ~= nil and traitData.RarityLevels[rarity] ~= nil then
		local rarityData = traitData.RarityLevels[rarity]
		rarityMultiplier = RandomFloat(rarityData.MinMultiplier, rarityData.MaxMultiplier)
		traitData.Rarity = rarity
	end

	-- NOTE(Dexter) GetProcessedValue makes calls to the RNG. For determinism, we must iterate in sorted order.
	local traitDataKVPs = CollapseTableAsOrderedKeyValuePairs(traitData)
	for i, kvp in ipairs( traitDataKVPs ) do
		local key = kvp.Key
		local value = kvp.Value
		traitData[key] = GetProcessedValue(value, hasIdentical, rarityMultiplier)
	end

	if traitData.PropertyChanges == nil and traitData.EnemyPropertyChanges == nil then
		return traitData
	end

	local changes = {}
	if traitData.PropertyChanges ~= nil then
		table.insert( changes, "PropertyChanges" )
	end
	if traitData.EnemyPropertyChanges ~= nil then
		table.insert( changes, "EnemyPropertyChanges" )
	end

	for i, changeKey in ipairs(changes) do
		local sortedTraitDataAtChangeKey = CollapseTableOrdered(traitData[changeKey])
		for s, propertyChange in ipairs(sortedTraitDataAtChangeKey) do
			if propertyChange.BaseMin ~= nil or propertyChange.BaseValue ~= nil then
				local newValue = GetProcessedValue(propertyChange, hasIdentical, rarityMultiplier)
				propertyChange.ChangeValue = newValue
				propertyChange.BaseValue = newValue
				if propertyChange.ChangeType == nil then
					if hasIdentical then
						propertyChange.ChangeType = "Add"
					else
						propertyChange.ChangeType = "Absolute"
					end
				end
			end
		end
	end
	return traitData
end

function GetProcessedValue( valueToRamp, hasIdentical, rarityMultiplier )
	if type( valueToRamp ) ~= "table" then
		return valueToRamp
	end

	rarityMultiplier = rarityMultiplier or 1
	hasIdentical = hasIdentical or false
	local depth = GetRunDepth( CurrentRun )
	if valueToRamp.BaseMin ~= nil or valueToRamp.BaseValue ~= nil then
		local depthMultiplier = 1
		if valueToRamp.DepthMult ~= nil then
			depthMultiplier = 1 + depth * valueToRamp.DepthMult
		end

		local value = 0
		if valueToRamp.BaseValue ~= nil then
			value = valueToRamp.BaseValue * depthMultiplier
		else
			value = RandomFloat(valueToRamp.BaseMin, valueToRamp.BaseMax) * depthMultiplier
		end

		if valueToRamp.SourceIsMultiplier then
			local delta = value - 1
			value = 1 + delta * rarityMultiplier
		else
			value = value * rarityMultiplier
		end

		if hasIdentical and valueToRamp.IdenticalMultiplier ~= nil then
			if valueToRamp.SourceIsMultiplier then
				local delta = value - 1
				value = 1 + delta * (1 + valueToRamp.IdenticalMultiplier.Value)
			else
				value = value * ( 1 + valueToRamp.IdenticalMultiplier.Value )
			end
		end
		if valueToRamp.MultipliedByHeroValue then
			value = value * GetTotalHeroTraitValue( valueToRamp.MultipliedByHeroValue, { IsMultiplier = true })
		end

		if valueToRamp.AsInt then
			return round(value)
		else
			-- otherwise round to the nearest percent
			return round(value, 2)
		end
	else
		return valueToRamp
	end
end

function GetTotalHeroTraitValue(propertyName, args)
	local offset = 0
	local output = 0

	if args ~= nil and args.IsMultiplier then
		offset = 1
		output = 1
	end

	for k, trait in pairs( CurrentRun.Hero.Traits ) do
		if trait[propertyName] ~= nil then
			output = output + (trait[propertyName] - offset)
		end
	end
	return output
end

function GetHeroTraitValues(propertyName, hero)
	hero = hero or CurrentRun.Hero
	local output = {}
	for k, trait in pairs( hero.Traits ) do
		if trait ~= nil and trait[propertyName] ~= nil then
			table.insert(output, trait[propertyName])
		end
	end
	return output
end

function HasHeroTraitValue( propertyName )
	for k, trait in pairs( CurrentRun.Hero.Traits ) do
		if trait ~= nil and trait[propertyName] ~= nil then
			return true
		end
	end
	return false
end

function UseHeroTraitsWithValue( propertyName )
	for k, trait in pairs( CurrentRun.Hero.Traits ) do
		if trait ~= nil and trait[propertyName] ~= nil then
			UseTrait(CurrentRun.Hero, trait.Name)
		end
	end
end

function AddTraitToHero(args)
	local traitData = args.TraitData
	if traitData == nil then
		traitData = GetProcessedTraitData( CurrentRun.Hero, args.TraitName )
	end

	if not args.PreProcessedForDisplay then
		ExtractValues(CurrentRun.Hero, traitData, traitData)
	end

	-- traits may have information that acts on weapons, so we must first equip all associated weapons to the player
	EquipReferencedWeapons( traitData )
	AddTraitData( CurrentRun.Hero, traitData )

	EquipSpecialWeapons( CurrentRun.Hero, traitData )
	for weaponName, v in pairs( CurrentRun.Hero.Weapons ) do
		AddWallSlamWeapons( CurrentRun.Hero, traitData )
		AddOnDamageWeapons(CurrentRun.Hero, weaponName, traitData)
		AddOnFireWeapons(CurrentRun.Hero, weaponName, traitData)
		if traitData.UpgradeHeroWeapon ~= nil and Contains(traitData.UpgradeHeroWeapon.WeaponNames, weaponName) then
			AddHeroWeaponUpgrade(weaponName, traitData.UpgradeHeroWeapon.UpgradeName)
		end
	end

	if traitData.EnemyPropertyChanges or traitData.AddEnemyOnDeathWeapons then
		for enemyId, enemy in pairs( ActiveEnemies ) do
			EquipReferencedEnemyWeapons( currentRun, traitData, enemy )
			ApplyEnemyTrait( CurrentRun, traitData, enemy )
		end
	end
end

function HeroHasTrait( traitName )
	if traitName == nil then
		return false
	end
	DebugAssert({ Condition = (TraitData[traitName] ~= nil), Text = "TraitData is missing value for '"..traitName.."'" })
	for i, trait in pairs( CurrentRun.Hero.Traits ) do
		if trait.Name == traitName then
			return true
		end
	end
	return false
end

function GetTotalTraitCount( unit )
	if unit.Traits == nil then
		return 0
	end
	local num = 0
	for k, currentTrait in pairs( unit.Traits ) do
		if not currentTrait.Hidden then
            num = num + 1
        end
	end
	return num
end

function GetTraitCount( unit, trait )
	if unit.Traits == nil then
		return 0
	end

	if unit.TraitDictionary then
		if unit.TraitDictionary[trait.Name] == nil then
			return 0
		end

		local num = 0
		if trait.RemainingRooms == nil and trait.RemainingUses == nil then
			return TableLength( unit.TraitDictionary[trait.Name] )
		else
			for k, currentTrait in pairs( unit.TraitDictionary[trait.Name]) do
				if AreTraitsIdentical( trait, currentTrait ) then
					num = num + 1
				end
			end
		end
		return num
	end

	local num = 0
	for k, currentTrait in pairs( unit.Traits ) do
		if AreTraitsIdentical(trait, currentTrait) then
			num = num + 1
		end
	end
	return num
end

function AreTraitsIdentical( traitA, traitB )
	return traitB.Name == traitA.Name and traitB.RemainingRooms == traitA.RemainingRooms and traitB.RemainingUses == traitA.RemainingUses
end

function UpdateHeroTraitDictionary( )
	if IsEmpty(CurrentRun.Hero.Traits) then
		return
	end
	
	local cache = {}
	for i, trait in pairs(CurrentRun.Hero.Traits) do
		if cache[trait.Name] == nil then
			cache[trait.Name] = {}
		end
		table.insert( cache[trait.Name], trait )
	end

	CurrentRun.Hero.TraitDictionary = cache
end

function AddTrait( unit, traitName )
	local traitData = GetProcessedTraitData(unit, traitName)	
	ExtractValues( unit, traitData, traitData )
	AddTraitData( unit, traitData )
end

function AddTraitData( unit, traitData )
	local isDuplicate = false
	local newTrait = DeepCopyTable( traitData )
	local traitName = newTrait.Name
	if not IsEmpty( unit.Traits ) and ( newTrait.RemainingRooms ~= nil or newTrait.RemainingUses ~= nil ) then
		for i, data in pairs( GetHeroTraitValues( "TraitDurationIncrease", unit ) ) do
			if data.ValidTraits == nil or Contains( data.ValidTraits, traitName ) then
				if newTrait.RemainingRooms ~= nil then
					newTrait.RemainingRooms = newTrait.RemainingRooms + data.Amount
				end
				if newTrait.RemainingUses ~= nil then
					newTrait.RemainingUses = newTrait.RemainingUses + data.Amount
				end
			end
		end
	end
	if unit.Traits == nil then
		unit.Traits = {}
	end
	if unit.TraitAnimationAnchors == nil then
		unit.TraitAnimationAnchors = {}
	end

	table.insert( unit.Traits, newTrait )
	AddOnHitWeapons( unit, newTrait )

	if GetTraitCount( unit, newTrait ) > 1 and newTrait.OnDuplicatePropertyChanges ~= nil then
		ApplyUnitPropertyChanges( unit, traitData.OnDuplicatePropertyChanges, true )
		isDuplicate = true
	else
		ApplyUnitPropertyChanges( unit, traitData.PropertyChanges, true )
		if GetTraitCount( unit, newTrait ) <= 1 and traitData.AnimationName ~= nil then
			unit.TraitAnimationAnchors[traitName] = SpawnObstacle({ Name = "BlankObstacle", Group = "Events", DestinationId = unit.ObjectId })
			Attach({ Id = unit.TraitAnimationAnchors[traitName], DestinationId = unit.ObjectId })
			SetAnimation({ Name = traitData.AnimationName, DestinationId = unit.TraitAnimationAnchors[traitName]})
		end
	end

	ApplyLinkedTraitPropertyChanges(unit, newTrait )
	if newTrait.SetupFunction ~= nil and (not newTrait.SetupFunction.RunOnce or not isDuplicate) then
		_G[newTrait.SetupFunction.Name](newTrait.SetupFunction.Args)
	end

	if unit == CurrentRun.Hero then
		UpdateHeroTraitDictionary()
		TraitUIAdd( newTrait )
		GameplayEvent({ EventId = "Traits:"..traitName..":Add" })
	end
	if (traitData.Duration ~= nil) then
		thread(RemoveTraitAfterDuration, unit, traitName, traitData.Duration)
	end
end

function RemoveTraitAfterDuration(unit, traitName, duration)
	wait(duration)
	RemoveTrait(unit, traitName)
end

function RemoveTrait( unit, traitName )
	for k, trait in pairs( unit.Traits ) do
		if trait.Name == traitName then
			RemoveValue( unit.Traits, trait )
			if GetTraitCount( unit, trait ) >= 1 and trait.OnDuplicatePropertyChanges ~= nil then
				ApplyUnitPropertyChanges( unit, trait.OnDuplicatePropertyChanges, true, true )
			else
				ApplyUnitPropertyChanges( unit, trait.PropertyChanges, true, true )
				if GetTraitCount( unit, trait ) <= 0 then
					Destroy({ Id = unit.TraitAnimationAnchors[traitName]})
				end
			end
			if unit == CurrentRun.Hero then
				UpdateHeroTraitDictionary()
				GameplayEvent({ EventId = "Traits:"..traitName..":Remove" })
			end
			TraitUIRemove( trait )
			RemoveOnHitWeapons( unit, trait )

			if trait.OnExpire ~= nil then
				local expiringActions = trait.OnExpire
				if expiringActions.Traits then
					for i, onExpireTraitName in pairs(expiringActions.Traits) do
						AddTrait(unit, onExpireTraitName)
					end
				end
				-- Act on properties after properties have changed
				if expiringActions.HealAmount ~= nil then
					RunLifeMethod({ Id = unit.ObjectId, Method = "Heal", Parameters = { expiringActions.HealAmount, traitName.."Expire", true } })
					thread(UpdateHealthUI)
				end
			end
			return
		end
	end

end

function UseTrait( unit, traitName )
	for k, trait in pairs( unit.Traits ) do
		if trait.Name == traitName then
			if trait.AffectChance ~= nil and RandomChance( trait.AffectChance ) then
				return trait
			elseif trait.RemainingUses ~= nil then
				trait.RemainingUses = trait.RemainingUses - 1
				if trait.RemainingUses <= 0 then
					RemoveTrait( unit, traitName )
				end
				return trait
			end
		end
	end
	return nil
end

function PutTraitOnCooldown( traitData )
	DebugAssert({ Condition = traitData.CurrentCooldown ~= nil and traitData.RoomCooldown ~= nil, Text = "Putting on cooldown a trait (" .. traitData.Name ..") that has no cooldown data!"})
	traitData.CurrentCooldown = 0
	TraitUIUpdateText(traitData)
end

function IsTraitActive( traitData )
	
	if traitData.Uses ~= nil and traitData.Uses <= 0 then
		return false
	end

	if traitData.CurrentCooldown == nil or traitData.RoomCooldown == nil then
		return true
	end

	return traitData.CurrentCooldown >= traitData.RoomCooldown
end

function IncrementTraitCooldown( traitData )
	if traitData.CurrentCooldown == nil or traitData.RoomCooldown == nil then
		return
	end

	local wasActive = traitData.CurrentCooldown == traitData.RoomCooldown
	traitData.CurrentCooldown = math.min(traitData.CurrentCooldown + 1, traitData.RoomCooldown)
	local nowActive = traitData.CurrentCooldown == traitData.RoomCooldown

	if nowActive and not wasActive and traitData.ReactivateFunction ~= nil then
		_G[traitData.ReactivateFunction]()
		TraitUIUpdateText(traitData)
	end
end

function ApplyLinkedTraitPropertyChanges(unit, newTraitData )
	if not Contains( unit.Traits, newTraitData ) then
		DebugPrint({Text = "Warning! ApplyLinkedTraitPropertyChanges only works for traits have already been applied!"})
	end

	for i, traitData in pairs( unit.Traits ) do
		if traitData ~= newTraitData and traitData.PropertyChanges ~= nil then
			for s, propertyChange in pairs(traitData.PropertyChanges) do
				if propertyChange.TraitName == newTraitData.Name then
					ApplyUnitPropertyChange( unit, propertyChange, true )
				end
			end
		end
	end
end

function IsInfiniteAmmoTraitActive()
	for k, trait in pairs( CurrentRun.Hero.Traits ) do
		if trait.InfiniteAmmo then
			return true
		end
	end
	return false
end

function SetupSuperDamageBonus()
	CurrentRun.Hero.LastSuperDamageBonus = 0
	UpdateSuperDamageBonus()
end

function UpdateSuperDamageBonus()
	local bonus = GetTotalHeroTraitValue("DamagePerSuperStock") * math.floor(CurrentRun.Hero.SuperMeter/CurrentRun.Hero.ExMoveThreshold)
	if CurrentRun.Hero.LastSuperDamageBonus == nil then
		CurrentRun.Hero.LastSuperDamageBonus = 0
	end

	SetUnitProperty({ DestinationId = CurrentRun.Hero.ObjectId, Property = "DamageOutputMultiplier", Value = bonus - CurrentRun.Hero.LastSuperDamageBonus, ValueChangeType = "Add" })
	CurrentRun.Hero.LastSuperDamageBonus = bonus
end

function CreateSkellyBuddy()
	local newEnemy = DeepCopyTable( EnemyData["Swarmer"] )
	local currentRun = CurrentRun

	newEnemy.BlocksLootInteraction = false

	newEnemy.ObjectId = SpawnUnit({
			Name = "SkellyHead",
			Group = "Standing",
			DestinationId = CurrentRun.Hero.ObjectId,
			DoActivatePresentation = false })
	SwitchAllegiance({ Id = newEnemy.ObjectId })
	newEnemy.WeaponHistory = {}
	if newEnemy.WeaponOptions ~= nil then
		newEnemy.WeaponName = GetRandomValue( newEnemy.WeaponOptions )
		EquipWeapon({ Name = newEnemy.WeaponName, DestinationId = newEnemy.ObjectId })
	end

	local skellyLevel = math.floor(GetRunDepth(currentRun) / 5)

	local attackSpeedMultiplier = 1 - skellyLevel * 0.1
	if newEnemy.PreAttackDuration then
		newEnemy.PreAttackDuration = newEnemy.PreAttackDuration * attackSpeedMultiplier
	end
	if newEnemy.PostAttackDuration then
		newEnemy.PostAttackDuration = newEnemy.PostAttackDuration * attackSpeedMultiplier
	end
	if newEnemy.PreAttackCancelDuration then
		newEnemy.PreAttackCancelDuration = newEnemy.PreAttackCancelDuration * attackSpeedMultiplier
	end

	local speed = RandomInt( newEnemy.SpeedMin, newEnemy.SpeedMax )
	SetUnitProperty({ Property = "Speed", Value = speed, DestinationId = newEnemy.ObjectId })


	if newEnemy.Color ~= nil then
		SetColor({ Id = newEnemy.ObjectId, Color = newEnemy.Color, MultiplyBase = true })
	end

	if newEnemy.MaskHue and newEnemy.MaskHue2 then
		SetPlayerUnitProperty({ DestinationId = newEnemy.ObjectId, Name = "MaskHue", Value = newEnemy.MaskHue })
		SetPlayerUnitProperty({ DestinationId = newEnemy.ObjectId, Name = "MaskHue2", Value = newEnemy.MaskHue2 })
		SetPlayerUnitProperty({ DestinationId = newEnemy.ObjectId, Name = "MaskSaturationAddition", Value = newEnemy.MaskSaturationAddition })
		SetPlayerUnitProperty({ DestinationId = newEnemy.ObjectId, Name = "MaskSaturationAddition2", Value = newEnemy.MaskSaturationAddition2 })
		SetPlayerUnitProperty({ DestinationId = newEnemy.ObjectId, Name = "MaskValueAddition", Value = newEnemy.MaskValueAddition })
		SetPlayerUnitProperty({ DestinationId = newEnemy.ObjectId, Name = "MaskValueAddition2", Value = newEnemy.MaskValueAddition2 })
	end

	AttachLua({ Id = newEnemy.ObjectId, Table = newEnemy })
end

function EquipReferencedWeapons( traitData )
	local weaponKeys = {"PreEquipWeapons", "AddOnHitWeapons", "AddOnDamageWeapons", "AddOnSlamWeapons", "AddOnFireWeapons" }
	for i, weaponKey in pairs(weaponKeys) do
		if traitData[weaponKey] ~= nil then
			for i, weaponName in pairs(traitData[weaponKey]) do
				EquipWeapon({ Name = weaponName, DestinationId = CurrentRun.Hero.ObjectId })
			end
		end
	end

	local weaponTableKeys = { "AddOnEnemySpawnWeapon", "AddOnEffectWeapons" }
	for i, weaponTableKey in pairs(weaponTableKeys) do
		if traitData[weaponTableKey] ~= nil then
			EquipWeapon({ Name = traitData[weaponTableKey].Weapon, DestinationId = CurrentRun.Hero.ObjectId })
		end
	end
end

function ApplyTraitSetupFunctions( unit )
	local appliedFunctionNames = {}
	for i, traitData in pairs( unit.Traits ) do
		if traitData.SetupFunction ~= nil and ( not traitData.SetupFunction.RunOnce or appliedFunctionNames[traitData.SetupFunction.Name] == nil ) then
			_G[traitData.SetupFunction.Name]( traitData.SetupFunction.Args)
			appliedFunctionNames[traitData.SetupFunction.Name] = true
		end
	end
end

function IsGodTrait( traitName )
	for i, god in pairs(LootData) do
		if god.GodLoot and not god.DebugOnly and god.TraitIndex[traitName] then
			return true
		end
	end

	return false
end

function IsBoonFromGodAvailable( god )
	local hero = CurrentRun.Hero
	for k, traitData in pairs( hero.Traits ) do
		if traitData.God == god then
			return true
		end
	end
	return false
end

function GetRandomGodTraitName()
	local lootNames = GetEligibleLootNames()
	local newLootName = GetRandomValue( lootNames )
	local upgradeChoiceData = LootData[newLootName]
	local traitsNames = {}
	traitsNames = CombineTables( traitsNames, GetEligibleWeaponTraits( upgradeChoiceData.WeaponUpgrades ))
	traitsNames = CombineTables( traitsNames, GetEligibleTraitUpgrades( upgradeChoiceData ))
	return GetRandomValue( traitsNames )
end

function GetUpgradableGodTraitName()
	return GetRandomKey( GetAllUpgradeableGodTraits() )
end

function UpgradableGodTraitCountAtLeast( num )
	local count = 0
	local traitNames = {}
	for i, trait in pairs( CurrentRun.Hero.Traits ) do
		if trait.RemainingUses == nil and trait.RemainingRooms == nil and IsGodTrait(trait.Name) then
			count = count + 1
			if count >= num then
				return true
			end
		end
	end
	return false
end

function GetAllUpgradeableGodTraits()
	local traitNames = {}
	for i, trait in pairs( CurrentRun.Hero.Traits ) do
		if trait.RemainingUses == nil and trait.RemainingRooms == nil and IsGodTrait(trait.Name) then
			traitNames[trait.Name] = true
		end
	end
	return traitNames
end

function SetTraitsOnLoot( lootData )
	local upgradeName = lootData.Name
	local upgradeChoiceData = LootData[upgradeName]
	local upgradeOptions = {}
	if CurrentRun.CurrentRoom.ForceLootTableFirstRun and GetCompletedRuns() == 0 then
		upgradeOptions = GetPriorityTraits( CurrentRun.CurrentRoom.ForceLootTableFirstRun )	
	else
		upgradeOptions = GetPriorityTraits(lootData.PriorityUpgrades)
	end

	local eligibleOptions = {}

	if TableLength( upgradeOptions ) < 3 then
		-- don't bother with this expensive calculation if we've filled up on priority traits
		eligibleOptions = GetEligibleUpgrades(upgradeOptions, lootData, upgradeChoiceData)
	end
	
	-- build legal rarity table
	local rarityTable = 
	{
		Common = {},
		Rare = {},
		Epic = {},
		Legendary = {},
	}

	for s, options in pairs({ upgradeOptions, eligibleOptions }) do
		for i, upgradeData in pairs(options) do
			local rarityLevels = nil
			if upgradeData.Type == "Trait" then
				rarityLevels = TraitData[upgradeData.ItemName].RarityLevels
			end
			if upgradeData.Type == "Consumable" then
				rarityLevels = ConsumableData[upgradeData.ItemName].RarityLevels
			end

			if rarityLevels == nil then
				rarityLevels = { Common = true }
			end
			if rarityLevels.Common ~= nil then
				rarityTable.Common[upgradeData.ItemName] = upgradeData
			end
			if rarityLevels.Rare ~= nil then
				rarityTable.Rare[upgradeData.ItemName] = upgradeData
			end
			if rarityLevels.Epic ~= nil then
				rarityTable.Epic[upgradeData.ItemName] = upgradeData
			end
			if rarityLevels.Legendary ~= nil then
				rarityTable.Legendary[upgradeData.ItemName] = upgradeData
			end
		end
	end

	lootData.Rarity = {}
	-- process priority traits. priority traits determine rarity instead of the other way around
	for i, upgradeData in ipairs(upgradeOptions) do
		if rarityTable.Legendary[upgradeData.ItemName] and lootData.RarityChances.Legendary and RandomChance( lootData.RarityChances.Legendary ) then
			lootData.Rarity[i] = "Legendary"
		elseif rarityTable.Epic[upgradeData.ItemName] and lootData.RarityChances.Epic and RandomChance( lootData.RarityChances.Epic ) then
			lootData.Rarity[i] = "Epic"
		elseif rarityTable.Rare[upgradeData.ItemName] and lootData.RarityChances.Rare and RandomChance( lootData.RarityChances.Rare ) then
			lootData.Rarity[i] = "Rare"
		else
			lootData.Rarity[i] = "Common"
		end
		rarityTable.Legendary[upgradeData.ItemName] = nil
		rarityTable.Epic[upgradeData.ItemName] = nil
		rarityTable.Rare[upgradeData.ItemName] = nil
		rarityTable.Common[upgradeData.ItemName] = nil
	end

	-- fill rest with eligible traits
	for i = TableLength(upgradeOptions), 2 do
		local validRarities = 
		{
			Rare = not IsEmpty(rarityTable.Rare),
			Epic = not IsEmpty(rarityTable.Epic),
			Legendary = not IsEmpty(rarityTable.Legendary),
		}

		local chosenUpgrade = nil
		if validRarities.Legendary and lootData.RarityChances.Legendary and RandomChance( lootData.RarityChances.Legendary ) then
			lootData.Rarity[i + 1] = "Legendary"		
			chosenUpgrade = GetRandomValue( rarityTable.Legendary )
		elseif validRarities.Epic and lootData.RarityChances.Epic and RandomChance( lootData.RarityChances.Epic ) then
			lootData.Rarity[i + 1] = "Epic"
			chosenUpgrade = GetRandomValue( rarityTable.Epic )
		elseif validRarities.Rare and lootData.RarityChances.Rare and RandomChance( lootData.RarityChances.Rare ) then
			lootData.Rarity[i + 1] = "Rare"
			chosenUpgrade = GetRandomValue( rarityTable.Rare )
		else
			lootData.Rarity[i + 1] = "Common"
			chosenUpgrade = GetRandomValue( rarityTable.Common )
		end

		if chosenUpgrade then
			table.insert(upgradeOptions, chosenUpgrade)
			rarityTable.Legendary[chosenUpgrade.ItemName] = nil
			rarityTable.Epic[chosenUpgrade.ItemName] = nil
			rarityTable.Rare[chosenUpgrade.ItemName] = nil
			rarityTable.Common[chosenUpgrade.ItemName] = nil
		end
	end
	lootData.UpgradeOptions = upgradeOptions
end

function ExtractValues( unit, topLevelTable, table )
	local mergeBackValues = false
	if topLevelTable == table then
		topLevelTable = {}
		mergeBackValues = true
	end

	if table.ExtractValues ~= nil then
		for i, extractData in pairs(table.ExtractValues) do
			ExtractValue(unit, topLevelTable, table, extractData)
		end
	end

	if table.ExtractValue ~= nil then
		ExtractValue( unit, topLevelTable, table )
	end

	for key, value in pairs( table ) do
		if type( value ) == "table" then
			ExtractValues(unit, topLevelTable, value )
		end
	end

	if mergeBackValues then
		for key, value in pairs(topLevelTable) do
			table[key] = value
		end
	end
end

function ExtractValue( unit, extractToTable, table, extractData)
	if extractData == nil then
		if table.ExtractValue == nil then
			return
		end
		extractData = table.ExtractValue
	end
	local value = nil

	if extractData.External then
		DebugAssert({Condition = extractData.BaseType ~= nil, Text = "Extracting a PercentOfBase value without valid type reference (Projectile, Weapon, or WeaponEffect)" })
		DebugAssert({Condition = extractData.BaseName ~= nil, Text = "Extracting a PercentOfBase value without a name." })
		DebugAssert({Condition = extractData.BaseProperty ~= nil, Text = "Extracting a PercentOfBase value without a property." })
		if extractData.BaseType == "Projectile" then
			value = GetProjectileProperty({ Id = CurrentRun.Hero.ObjectId, WeaponName = extractData.BaseName, Property = extractData.BaseProperty })
		else
			DebugAssert({Condition = false, Text = "Trying to find an external value on unsupported type " .. extractData.BaseType})
		end
	else
		if extractData.Key == nil then
			extractData.Key = "ChangeValue"
		end
		local keyToExtract = extractData.Key
		if table[keyToExtract] == nil then
			DebugPrint({Text = "Attempting to extract nonexistent key"})
			return
		end
		value = table[keyToExtract]
	end

	if value ~= nil then
		extractToTable[extractData.ExtractAs] = FormatExtractedValue(value, extractData)
	end
end

function ExtractTotalValues(unit, newTraitData )
	local isOnUnit = Contains(unit.Traits, newTraitData)
	local heroHasIdenticalTrait = HeroHasTrait( newTraitData.Name )
	local extractedData = GetExtractData(newTraitData)
	newTraitData.NewTotals = {}

	for i, data in pairs(extractedData) do
		local key = data.ExtractAs
		local total = 0
		local incrementedTotal = 0
		if data.Format == "NegativePercentDelta" then
			total = 1
			for s, traitData in pairs(CurrentRun.Hero.Traits) do
				if AreTraitsIdentical(traitData, newTraitData) then
					total = total * (1 - traitData[key]/100.0)
				end
			end
			newTraitData[data.ExtractAs.."Total"] = FormatExtractedValue(total, data)
			if not isOnUnit then
				incrementedTotal = total * (1 - newTraitData[key]/100.0)
				newTraitData[data.ExtractAs.."NewTotal"] = FormatExtractedValue(incrementedTotal, data)
			end
		elseif data.Format == "AmmoDelayDivisor" then
			total = 0
			for s, traitData in pairs(CurrentRun.Hero.Traits) do
				if AreTraitsIdentical(traitData, newTraitData) then
					total = total + WeaponData.RangedWeapon.AmmoDropDelay / traitData[key]
				end
			end
			if total ~= 0 then
				newTraitData[data.ExtractAs.."Total"] = FormatExtractedValue(total, data)
			else
				newTraitData[data.ExtractAs.."Total"] = FormatExtractedValue(1, data)
			end

			if not isOnUnit then
				incrementedTotal = total + WeaponData.RangedWeapon.AmmoDropDelay/newTraitData[key]
				if incrementedTotal ~= 0 then
					newTraitData[data.ExtractAs.."NewTotal"] = FormatExtractedValue(incrementedTotal, data)
				end
			end
		else
			for s, traitData in pairs(CurrentRun.Hero.Traits) do
				if AreTraitsIdentical(traitData, newTraitData) then
					total = total + traitData[key]
				end
			end
			newTraitData[data.ExtractAs.."Total"] = total
			if not isOnUnit then
				incrementedTotal = total + newTraitData[key]
				newTraitData[data.ExtractAs.."NewTotal"] = incrementedTotal
			end
		end

		if not isOnUnit then
			if  not heroHasIdenticalTrait then
				newTraitData[data.ExtractAs.."TotalPercentIncrease"] = TraitUI.NEW_TRAIT_TOKEN
			else
				newTraitData[data.ExtractAs.."TotalPercentIncrease"] = round((newTraitData[data.ExtractAs.."NewTotal"] - newTraitData[data.ExtractAs.."Total"])/newTraitData[data.ExtractAs.."Total"] * 100)
			end
		end
	end
end

function FormatExtractedValue(value, extractData)
	if extractData.Format ~= nil then
		if extractData.Format == "PercentOfBase" then
			DebugAssert({Condition = extractData.BaseType ~= nil, Text = "Extracting a PercentOfBase value without valid type reference (Projectile, Weapon, or WeaponEffect)" })
			DebugAssert({Condition = extractData.BaseName ~= nil, Text = "Extracting a PercentOfBase value without a name." })
			DebugAssert({Condition = extractData.BaseProperty ~= nil, Text = "Extracting a PercentOfBase value without a property." })
			local baseDataValue = GetBaseDataValue({Type = extractData.BaseType, Name = extractData.BaseName, Property = extractData.BaseProperty })
			value = (value / baseDataValue) * 100
		elseif extractData.Format == "Percent" then
			-- eg 0.5 becomes "50"
			value = value * 100
		elseif extractData.Format == "AmmoDelayDivisor" then
			DebugAssert({ Condition = value ~= 0, Text = "A divisor formatted value is zero!" .. value .. " " .. tostring(extractData.Key) })
			value = WeaponData.RangedWeapon.AmmoDropDelay / value
		elseif extractData.Format == "PercentDelta" then
			-- eg 1.3 becomes "30"
			value = (value - 1) * 100
		elseif extractData.Format == "NegativePercentDelta" then
			-- eg. 0.7 becomes "-30"
			value = (1 - value) * 100
		elseif extractData.Format == "PercentPlayerHealth" then
			if CurrentRun.Hero ~= nil then
				local maxLife = GetLifeProperty({ Id = CurrentRun.Hero.ObjectId, Property = "MaxHealth" })
				if maxLife == nil then
					return 0
				else
					value = maxLife * value
				end
			else
				value = value * 100 .. "%"
			end
		-- Special cases for metapoint exchange drop to show derived heal amount. Sorry Gavin. @alice
		elseif extractData.Format == "HealExchangeRateMetaPoint" then
			local currentHealth = GetLifeProperty({ Id = CurrentRun.Hero.ObjectId, Property = "Health" })
			local maxHealth = GetLifeProperty({Id = CurrentRun.Hero.ObjectId, Property = "MaxHealth"})
			local missingHealth = maxHealth - currentHealth

			local metaPoints = math.min( GameState.MetaPoints, math.ceil( missingHealth / value ))
			value = metaPoints
		elseif extractData.Format == "HealExchangeRateHeal" then
			local currentHealth = GetLifeProperty({ Id = CurrentRun.Hero.ObjectId, Property = "Health" })
			local maxHealth = GetLifeProperty({Id = CurrentRun.Hero.ObjectId, Property = "MaxHealth"})
			local missingHealth = maxHealth - currentHealth

			local metaPoints = math.min( GameState.MetaPoints, math.ceil( missingHealth / value ))
			value = metaPoints * value
		end
	end

	local precision = 0
	if extractData.DecimalPlaces ~= nil then
		precision = extractData.DecimalPlaces
	end
	return round( value, precision )
end

function GetExtractData(newTraitData, includeExternal)
	local extractedData = {}
	if newTraitData.ExtractValues ~= nil then
		for i, extractData in pairs(newTraitData.ExtractValues) do
			if (includeExternal or not extractData.External) then
				table.insert(extractedData, extractData)
			end
		end
	end

	local changes = {}
	if newTraitData.PropertyChanges ~= nil then
		table.insert( changes, "PropertyChanges" )
	end
	if newTraitData.EnemyPropertyChanges ~= nil then
		table.insert( changes, "EnemyPropertyChanges" )
	end

	for i, changeKey in pairs(changes) do
		for i, propertyChange in pairs(newTraitData[changeKey]) do
			local extractData = propertyChange.ExtractValue
			if extractData ~= nil and (includeExternal or not extractData.External) then
				table.insert(extractedData, extractData)
			end
		end
	end

	return extractedData
end

function SetTraitTextData ( traitData, args )
	if args == nil then
		args = {}
	end

	ExtractValues( CurrentRun.Hero, traitData, traitData )
	ExtractTotalValues( CurrentRun.Hero, traitData)

	local extractedData = GetExtractData( traitData )
	-- needs to be ordered properly @alice
	traitData.Additional = {}
	traitData.OldTotal = {}
	traitData.NewTotal = {}
	traitData.PercentIncrease = {}
	for i, data in pairs(extractedData) do
		local key = data.ExtractAs
		traitData.Additional[i] = traitData[key]
		traitData.OldTotal[i] = traitData[key.."Total"]
		traitData.NewTotal[i] = traitData[key.."NewTotal"]
		traitData.PercentIncrease[i] = traitData[key.."TotalPercentIncrease"]
		traitData["DisplayDelta"..tostring(i)] = "Increase"..tostring(i)

		if data.Format ~= nil and Contains({ "Percent", "PercentDelta", "NegativePercentDelta", "PercentOfBase", "Divisor"}, data.Format ) then
			traitData["OldTotal"..tostring(i)] = "PercentOldTotal"..tostring(i)
			traitData["Increase"..tostring(i)] = "PercentIncrease"..tostring(i)
			traitData["NewTotal"..tostring(i)] = "PercentNewTotal"..tostring(i)
			if args.OldOnly then
				traitData["NewTotal"..tostring(i)] = "PercentTotal"..tostring(i)
				traitData["DisplayDelta"..tostring(i)] = "PercentTotal"..tostring(i)
			end
		else
			traitData["Increase"..tostring(i)] = "Increase"..tostring(i)
			traitData["OldTotal"..tostring(i)] = "OldTotal"..tostring(i)
			traitData["NewTotal"..tostring(i)] = "NewTotal"..tostring(i)
			if args.OldOnly then
				traitData["NewTotal"..tostring(i)] = "Total"..tostring(i)
				traitData["DisplayDelta"..tostring(i)] = "Total"..tostring(i)
			end
		end

		if traitData[key.."TotalPercentIncrease"] == TraitUI.NEW_TRAIT_TOKEN then
			traitData["TotalPercentIncrease"..tostring(i)] = "NewTraitPrefix"
		else
			traitData["TotalPercentIncrease"..tostring(i)] = "TotalPercentIncrease"..tostring(i)
		end
	end
end