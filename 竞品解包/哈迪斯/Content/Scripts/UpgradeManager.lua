function ApplyWeaponPropertyChanges( unit, weaponName, propertyChanges, reverse )

	if propertyChanges == nil then
		return
	end
	for k, propertyChange in ipairs( propertyChanges ) do

		local weaponPropertyName = weaponName
		if propertyChange.WeaponName ~= nil then
			weaponPropertyName = propertyChange.WeaponName
		end
		ApplyWeaponPropertyChange( unit, weaponPropertyName, propertyChange, reverse )

	end
end

function ApplyWeaponPropertyChange( unit, weaponName, propertyChange, reverse )

	if propertyChange.LegalWeapons ~= nil then
		if not Contains( propertyChange.LegalWeapons, weaponName ) then
			return
		end
	end

	if propertyChange.LegalWeapon ~= nil then
		if propertyChange.LegalWeapon ~= weaponName then
			return
		end
	end

	if propertyChange.LegalUnits ~= nil then
		if not Contains( propertyChange.LegalUnits, unit.Name ) then
			return
		end
	end

	local changeValue = propertyChange.ChangeValue
	if reverse then
		if propertyChange.ChangeType == "Multiply" then
			changeValue = 1 / changeValue
		elseif propertyChange.ChangeType == "Add" then
			changeValue = 0 - changeValue
		elseif type(changeValue) == "boolean" then
			changeValue = not changeValue
		else
			return
		end
	end


	if propertyChange.WeaponProperty ~= nil then
		SetWeaponProperty({ WeaponName = weaponName, DestinationId = unit.ObjectId, Property = propertyChange.WeaponProperty, Value = changeValue, ValueChangeType = propertyChange.ChangeType })
		if propertyChange.WeaponProperty == "MaxAmmo" then
			if propertyChange.ChangeType == "Add" then
				local currentWeaponInSlot = GetWeaponInSlot({ Id = CurrentRun.Hero.ObjectId, Slot = "SECONDARY" })
				RunWeaponMethod({ Id = CurrentRun.Hero.ObjectId, Weapon = currentWeaponInSlot, Method = "AddAmmo", Parameters = { math.ceil(changeValue) } })
			end
			UpdateAmmoUI()
		end
		if propertyChange.WeaponProperty == "ClipSize" then
			local currentWeaponInSlot = GetWeaponInSlot({ Id = CurrentRun.Hero.ObjectId, Slot = "PRIMARY" })
			RunWeaponMethod({ Id = CurrentRun.Hero.ObjectId, Weapon = currentWeaponInSlot, Method = "forceReload" })
		end
		if propertyChange.WeaponProperty == "ChargeTime" then
			RunWeaponMethod({ Id = CurrentRun.Hero.ObjectId, Weapon = weaponName, Method = "cancelCharge" })
		end
	end
	if propertyChange.ProjectileProperty ~= nil then
		SetProjectileProperty({ WeaponName = weaponName, ProjectileName = propertyChange.ProjectileName, DestinationId = unit.ObjectId, Property = propertyChange.ProjectileProperty, Value = changeValue, ValueChangeType = propertyChange.ChangeType })
	end
	if propertyChange.EffectProperty ~= nil then
		SetEffectProperty({ WeaponName = weaponName, EffectName = propertyChange.EffectName, DestinationId = unit.ObjectId, Property = propertyChange.EffectProperty, Value = changeValue, ValueChangeType = propertyChange.ChangeType })
	end

	local linkedWeapons = LinkedWeaponUpgrades[weaponName]
	if linkedWeapons and not propertyChange.ExcludeLinked then
		for k, linkedWeaponName in pairs( linkedWeapons ) do
			DebugPrint({ Text = "Applying linked upgrade to "..linkedWeaponName, LogOnly = true })
			ApplyWeaponPropertyChange( unit, linkedWeaponName, propertyChange, reverse )
		end
	end
end

function AddEnemyOnDeathWeapons(unit, newWeaponProperties)
	for k, newWeaponProperty in ipairs( newWeaponProperties ) do
		if newWeaponProperty.LegalUnits ~= nil then
			if not Contains( newWeaponProperty.LegalUnits, unit.Name ) then
				return
			end
		end

		if newWeaponProperty.Weapon ~= nil then
			AddOnDeathWeapon(unit, newWeaponProperty.Weapon)
		end
	end
end

function ApplyUnitPropertyChanges( unit, propertyChanges, applyLuaUpgrades, reverse )

	if propertyChanges == nil then
		return
	end

	for k, propertyChange in ipairs( propertyChanges ) do
		ApplyUnitPropertyChange( unit, propertyChange, applyLuaUpgrades, reverse )
	end
end

function ApplyUnitPropertyChange( unit, propertyChange, applyLuaUpgrades, reverse )
	if propertyChange.LegalUnits ~= nil then
		if not Contains( propertyChange.LegalUnits, unit.Name ) then
			return
		end
	end

	if propertyChange.TraitName ~= nil then
		if not HeroHasTrait(propertyChange.TraitName) then
			return
		end
	end

	local changeValue = propertyChange.ChangeValue
	if reverse then
		if propertyChange.ChangeType == "Multiply" then
			changeValue = 1 / changeValue
		elseif propertyChange.ChangeType == "Add" then
			changeValue = 0 - changeValue
		elseif type(changeValue) == "boolean" then
			changeValue = not changeValue
		else
			return
		end
	end

	if propertyChange.ThingProperty ~= nil then
		SetThingProperty({ DestinationId = unit.ObjectId, Property = propertyChange.ThingProperty, Value = changeValue, ValueChangeType = propertyChange.ChangeType })
	end
	if propertyChange.LifeProperty ~= nil then
		ApplyLifePropertyChange( unit, propertyChange, changeValue )
	end
	if propertyChange.UnitProperty ~= nil then
		SetUnitProperty({ DestinationId = unit.ObjectId, Property = propertyChange.UnitProperty, Value = changeValue, ValueChangeType = propertyChange.ChangeType })
		if propertyChange.UnitProperty == "MaxStamina" then
			if propertyChange.ChangeType == "Absolute" or propertyChange.ChangeType == "Multiply" then
				-- zero stamina and refill
				local maxStamina = GetUnitDataValue({Id = unit.ObjectId, Property = "MaxStamina"})
				GrantStamina({ Amount = maxStamina, Id = unit.ObjectId })
			else
				GrantStamina({ Amount = changeValue, Id = unit.ObjectId })
			end
			RefreshStaminaUI()
		end
	end

	if applyLuaUpgrades and propertyChange.LuaProperty ~= nil and unit[propertyChange.LuaProperty] ~= nil then
		if propertyChange.ChangeType == "Absolute" then
			unit[propertyChange.LuaProperty] = changeValue
		elseif propertyChange.ChangeType == "Multiply" then
			unit[propertyChange.LuaProperty] = unit[propertyChange.LuaProperty] * changeValue
		elseif propertyChange.ChangeType == "Add" then
			unit[propertyChange.LuaProperty] = unit[propertyChange.LuaProperty] + changeValue
		elseif type(changeValue) == "boolean" then
			unit[propertyChange.LuaProperty] = not unit[propertyChange.LuaProperty]
		end

		if propertyChange.LuaProperty == "SuperMeterLimit" or propertyChange.LuaProperty == "ExMoveThreshold" then
			DestroySuperMeter()
			--ShowSuperMeter()
		end
	end

	if propertyChange.WeaponName ~= nil then
		ApplyWeaponPropertyChange( unit, propertyChange.WeaponName, propertyChange, reverse)
	end

	if propertyChange.WeaponNames ~= nil then
		for k, weaponName in pairs( propertyChange.WeaponNames ) do
			ApplyWeaponPropertyChange( unit, weaponName, propertyChange, reverse)
		end
	end

end

function ApplyLifePropertyChange( unit, propertyChange, changeValue )
	if unit == CurrentRun.Hero and propertyChange.LifeProperty == "MaxHealth" and propertyChange.ChangeType == "Add" and unit.MaxHealthMultiplier ~= nil then
		changeValue = changeValue * unit.MaxHealthMultiplier
	end

	SetLifeProperty({ DestinationId = unit.ObjectId, Property = propertyChange.LifeProperty, Value = changeValue, ValueChangeType = propertyChange.ChangeType, DataValue = propertyChange.DataValue })
	if unit == CurrentRun.Hero then
		if propertyChange.LifeProperty == "MaxHealth" then
			if ( changeValue < 0 and propertyChange.ChangeType == "Add" ) or ( propertyChange.ChangeType == "Multiply" and changeValue < 1 ) then
				local currentHealth = GetLifeProperty({ Id = unit.ObjectId, Property = "Health" })
				local maxHealth = GetLifeProperty({Id = unit.ObjectId, Property = "MaxHealth"})
				if currentHealth ~= nil and maxHealth ~= nil and currentHealth > maxHealth then
					DamageHero( currentHealth - maxHealth, 1, true )
				end
			elseif ( changeValue > 0 and propertyChange.ChangeType == "Add" )	then
				RunLifeMethod({ Id = CurrentRun.Hero.ObjectId, Method = "Heal", Parameters = { changeValue, "MaxHealthAdditiveIncrease", true }})
			elseif ( changeValue > 1 and propertyChange.ChangeType == "Multiply" ) then
				local currentHealth = GetLifeProperty({ Id = unit.ObjectId, Property = "Health" })
				if currentHealth ~= nil then
					RunLifeMethod({ Id = CurrentRun.Hero.ObjectId, Method = "Heal", Parameters = { currentHealth * changeValue, "MaxHealthMultiplicativeIncrease", true }})
				end
			end
		end
		if propertyChange.LifeProperty == "MaxHealth" or propertyChange.LifeProperty == "Health" then
			thread(UpdateHealthUI)
		end
	end
end

function ApplyAllTraitWeapons( hero )
	for k, traitData in pairs( hero.Traits ) do
		EquipSpecialWeapons( hero, traitData )
		for weaponName, v in pairs( hero.Weapons ) do
			AddWallSlamWeapons( hero, traitData )
			AddOnDamageWeapons(hero, weaponName, traitData)
			AddOnFireWeapons(hero, weaponName, traitData)
		end
	end
end

function AddWallSlamWeapons( hero, traitData )
	if traitData.AddOnSlamWeapons == nil then
		return
	end

	if hero.OnSlamWeapons == nil then
		hero.OnSlamWeapons = {}
	end
	hero.OnSlamWeapons = MergeTables( hero.OnSlamWeapons, traitData.AddOnSlamWeapons )
end

function AddOnDamageWeapons( hero, weaponName, upgradeData )
	if upgradeData.AddOnDamageWeapons == nil then
		return
	end

	if upgradeData.LegalOnDamageWeapons == nil or Contains( upgradeData.LegalOnDamageWeapons, weaponName ) then
		for k, onDamageWeapon in pairs( upgradeData.AddOnDamageWeapons ) do
			if hero.OnDamageWeapons == nil then
				hero.OnDamageWeapons = {}
			end
			if hero.OnDamageWeapons[weaponName] == nil then
				hero.OnDamageWeapons[weaponName] = {}
			end
			if not hero.OnDamageWeapons[weaponName][onDamageWeapon] then
				hero.OnDamageWeapons[weaponName][onDamageWeapon] = upgradeData.OnDamageWeaponProperties or true
			end
		end
		local linkedWeapon = GetWeaponDataValue({ Id = hero.ObjectId, WeaponName = weaponName, Property = "PostFireWeapon" })
		if linkedWeapon ~= nil then
			AddOnDamageWeapons( hero, linkedWeapon, upgradeData )
		end
	end

	local linkedWeapons = LinkedWeaponUpgrades[weaponName]
	if linkedWeapons then
		for k, linkedWeaponName in pairs( linkedWeapons ) do
			AddOnDamageWeapons( hero, linkedWeaponName, upgradeData )
		end
	end
end

function AddOnFireWeapons( hero, weaponName, upgradeData )
	if upgradeData.AddOnFireWeapons == nil then
		return
	end

	if upgradeData.LegalOnFireWeapons ~= nil then
		if not Contains( upgradeData.LegalOnFireWeapons, weaponName ) then
			return
		end
	end

	for k, onFireWeapon in pairs( upgradeData.AddOnFireWeapons ) do
		if hero.OnFireWeapons == nil then
			hero.OnFireWeapons = {}
		end
		if hero.OnFireWeapons[weaponName] == nil then
			hero.OnFireWeapons[weaponName] = {}
		end
		if not hero.OnFireWeapons[weaponName][onFireWeapon] then
			hero.OnFireWeapons[weaponName][onFireWeapon] = true
		end
	end
	local linkedWeapon = GetWeaponDataValue({ Id = hero.ObjectId, WeaponName = weaponName, Property = "PostFireWeapon" })
	if linkedWeapon ~= nil then
		AddOnFireWeapons( hero, linkedWeapon, upgradeData )
	end

	local linkedWeapons = LinkedWeaponUpgrades[weaponName]
	if linkedWeapons then
		for k, linkedWeaponName in pairs( linkedWeapons ) do
			AddOnFireWeapons( hero, linkedWeaponName, upgradeData )
		end
	end
end

function AddOnHitWeapons( hero, upgradeData )
	if upgradeData.AddOnHitWeapons == nil then
		return
	end

	if upgradeData.AddOnHitWeapons ~= nil then
		if hero.OnHitWeapons == nil then
			hero.OnHitWeapons = {}
		end
		for k, onHitWeaponName in pairs( upgradeData.AddOnHitWeapons ) do
			hero.OnHitWeapons[onHitWeaponName] = upgradeData.OnHitWeaponProperties or true
		end
	end
end

function RemoveOnHitWeapons( hero, upgradeData )
	if upgradeData.AddOnHitWeapons == nil then
		return
	end
	if upgradeData.AddOnHitWeapons ~= nil then
		if hero.OnHitWeapons == nil then
			hero.OnHitWeapons = {}
		end
		for k, onHitWeaponName in pairs( upgradeData.AddOnHitWeapons ) do
			hero.OnHitWeapons[onHitWeaponName] = nil
		end
	end
end

function AddOnDeathWeapon( unit, weaponName )
	if weaponName == nil then
		return
	end

	if unit.OnDeathWeapons == nil then
		unit.OnDeathWeapons = {}
	end
	unit.OnDeathWeapons[weaponName] = true
end

function ApplyMetaUpgrades( hero, applyLuaUpgrades )
	local hasBeenApplied = {}
	for upgradeName, amount in pairs( GameState.MetaUpgrades ) do
		local upgradeData = MetaUpgradeData[upgradeName]
		for i = 1, amount do
			ApplyMetaUpgrade( upgradeData, applyLuaUpgrades, hasBeenApplied[upgradeName] == nil )
			hasBeenApplied[upgradeName] = true
		end
	end
end

function ReapplyWeaponSwitchMetaUpgrades( )
	local hasBeenApplied = {}
	for upgradeName, amount in pairs( GameState.MetaUpgrades ) do
		local upgradeData = MetaUpgradeData[upgradeName]
		if upgradeData.ReapplyOnWeaponSwitch then
			for i = 1, amount do
				ApplyMetaUpgrade( upgradeData, applyLuaUpgrades, hasBeenApplied[upgradeName] == nil )
				hasBeenApplied[upgradeName] = true
			end
		end
	end
end

function ApplyMetaUpgrade( upgradeData, applyLuaUpgrade, firstApplied, reverse )
	if upgradeData.OnDuplicatePropertyChanges == nil or firstApplied then
		ApplyUnitPropertyChanges( CurrentRun.Hero, upgradeData.PropertyChanges, applyLuaUpgrades, reverse )
	else
		ApplyUnitPropertyChanges( CurrentRun.Hero, upgradeData.OnDuplicatePropertyChanges, applyLuaUpgrades, reverse )
	end
end


function ApplyTraitUpgrade( unit, applyLuaUpgrades )
	local appliedTraits = {}
	for k, trait in pairs( unit.Traits ) do

		EquipReferencedWeapons( trait )

		AddOnHitWeapons( unit, trait )
		local useDuplicate = false
		for i, appliedTrait in pairs(appliedTraits) do
			if trait.OnDuplicatePropertyChanges ~= nil and AreTraitsIdentical(appliedTrait, trait) then
				useDuplicate = true
			end
		end

		if useDuplicate then
			ApplyUnitPropertyChanges( unit, trait.OnDuplicatePropertyChanges, applyLuaUpgrades )
		else
			ApplyUnitPropertyChanges( unit, trait.PropertyChanges, applyLuaUpgrades )
		end

		table.insert( appliedTraits, trait )
	end
end

function ApplyEnemyTraits( currentRun, enemy )
	for k, trait in pairs( currentRun.Hero.Traits ) do
		EquipReferencedEnemyWeapons( currentRun, trait, enemy )
	end

	for k, trait in pairs( currentRun.Hero.Traits ) do
		ApplyEnemyTrait( currentRun, trait, enemy )
	end
end

function EquipReferencedEnemyWeapons( currentRun, trait, enemy )
	if trait ~= nil and trait.AddEnemyOnDeathWeapons ~= nil then
		for i, weaponData in pairs( trait.AddEnemyOnDeathWeapons ) do
			EquipWeapon({ Name = weaponData.Weapon, DestinationId = enemy.ObjectId })
		end
	end
end

function ApplyEnemyTrait( currentRun, trait, enemy )
	if trait ~= nil and (trait.AllApplicableTargets or ( not enemy.SkipModifiers and not trait.SkipModifiersOnly ) or ( enemy.SkipModifiers and trait.SkipModifiersOnly )) then
		if trait.EnemyPropertyChanges ~= nil then
			ApplyUnitPropertyChanges( enemy, trait.EnemyPropertyChanges, true )
			ApplyWeaponPropertyChanges( enemy, enemy.WeaponName, trait.EnemyPropertyChanges )
		end
		if trait.AddEnemyOnDeathWeapons ~= nil then
			AddEnemyOnDeathWeapons(enemy, trait.AddEnemyOnDeathWeapons)
		end
	end
end

function ApplyMetaModifierHeroUpgrades( hero, applyLuaUpgrades )
	for k, upgradeName in pairs( CurrentRun.EnemyUpgrades ) do
		local upgradeData = EnemyUpgradeData[upgradeName]
		if upgradeData.HeroPropertyChanges ~= nil then
			ApplyUnitPropertyChanges( hero, upgradeData.HeroPropertyChanges, applyLuaUpgrades )
		end
	end
end

function HasMeleeWeapon( currentRun )

	for k, meleeWeaponName in pairs( HeroMeleeWeapons ) do
		if currentRun.Hero.Weapons[meleeWeaponName] then
			return true
		end
	end
	return false

end

function PermanentSwitchWeapon(args)
	local currentWeaponName = GetWeaponInSlot({ Id = CurrentRun.Hero.ObjectId, Slot = "THIRD" })
	SwapWeapon({ DestinationId = CurrentRun.Hero.ObjectId, Name = currentWeaponName, SwapWeaponName = args, StompOriginalWeapon = true })
end

function GatherAndEquipWeapons( currentRun )

	if not currentRun.CurrentRoom.NoAutoEquip and not HasMeleeWeapon( currentRun ) then
		local defaultWeaponName = currentRun.Hero.DefaultWeapon
		currentRun.Hero.Weapons[defaultWeaponName] = true
		currentRun.Hero.Weapons[WeaponData[defaultWeaponName].SecondaryWeapon] = true
		GameState.WeaponsUnlocked[defaultWeaponName] = true
		GameState.WeaponsTouched[defaultWeaponName] = true
	end

	for weaponName, v in pairs( currentRun.Hero.Weapons ) do
		EquipWeapon({ Name = weaponName, DestinationId = currentRun.Hero.ObjectId })
		local linkedWeaponNames = HeroWeaponSets[weaponName]
		if linkedWeaponNames ~= nil then
			for k, linkedWeaponName in pairs( linkedWeaponNames ) do
				EquipWeapon({ DestinationId = currentRun.Hero.ObjectId, Name = linkedWeaponName })
			end
		end
	end
end

function EquipSpecialWeapons( newEnemy, upgradeData )
	if upgradeData == nil or upgradeData.AddSpecialWeapons == nil then
		return
	end
	for weaponType, weaponName in pairs( upgradeData.AddSpecialWeapons ) do
		EquipWeapon({ Name = weaponName, DestinationId = newEnemy.ObjectId })
		SetUnitProperty({ Property = weaponType, Value = weaponName, DestinationId = newEnemy.ObjectId })
	end
end

function IsWeaponUnused(weaponName)
	if weaponName == CurrentRun.BonusDarknessWeapon then
		return true
	end
	return false
end

function GetRandomUnequippedWeapon()
	local unusedWeapons = {}
	local hasWeaponEquipped = HasMeleeWeapon( CurrentRun )
	for k, weaponName in pairs( HeroMeleeWeapons ) do
		if ( not hasWeaponEquipped and weaponName ~= CurrentRun.Hero.DefaultWeapon) or (hasWeaponEquipped and CurrentRun.Hero.Weapons[weaponName] == nil and IsWeaponEligible(CurrentRun, WeaponData[weaponName])) then
			table.insert(unusedWeapons, weaponName)
		end
	end
	return GetRandomValue(unusedWeapons)
end

function IsWeaponUntouched( weaponName )
	return GameState.WeaponsTouched[weaponName] == nil
end

function IsWeaponUnlocked( weaponName )
	return GameState.WeaponsUnlocked[weaponName]
end

function GetNumLockedWeapons()
	local numLocked = 0
	for k, weaponName in ipairs( HeroMeleeWeapons ) do
		if not IsWeaponUnlocked( weaponName ) then
			numLocked = numLocked + 1
		end
	end
	return numLocked
end

function CreatePoweredUpEnemy( newEnemy, currentRun, currentRoom )

	if newEnemy.BlockLieutenant then
		return false
	end

	currentRoom.NumLieutenants = currentRoom.NumLieutenants + 1
	return true
end

function SetHeroProperties( currentRun )

	if not currentRun.Hero.IsDead then

		local prevRoom = GetPreviousRoom( currentRun )
		local maxHealth =  GetLifeProperty({ Id = CurrentRun.Hero.ObjectId, Property = "MaxHealth" })
		if prevRoom ~= nil then
			local health = math.min( prevRoom.EndingHealth, maxHealth )
			SetLifeProperty({ Property = "Health", Value = health, DestinationId = currentRun.Hero.ObjectId, DataValue = false })
		else
			SetLifeProperty({ Property = "Health", Value = maxHealth, DestinationId = currentRun.Hero.ObjectId, DataValue = false })
		end

		SetUnitProperty({ Property = "LowSpeedThreshold", Value = 0, DestinationId = currentRun.Hero.ObjectId, DataValue = false })
	end

end

function AddEnemyUpgrade( upgradeName)

	table.insert( CurrentRun.EnemyUpgrades, upgradeName )
	local upgradeData = EnemyUpgradeData[upgradeName]
	if upgradeData.HeroPropertyChanges ~= nil then
		ApplyUnitPropertyChanges( CurrentRun.Hero, upgradeData.HeroPropertyChanges, true )
		SetHeroProperties( CurrentRun )
	end
	TraitUIAdd(upgradeData)
end

function RemoveEnemyUpgrade( upgradeName )
	RemoveValue( CurrentRun.EnemyUpgrades, upgradeName )
	local upgradeData = EnemyUpgradeData[upgradeName]
	if upgradeData.HeroPropertyChanges ~= nil then
		ApplyUnitPropertyChanges( CurrentRun.Hero, upgradeData.HeroPropertyChanges, true, true )
		SetHeroProperties( CurrentRun )
	end
	TraitUIRemove(upgradeData)
end

