RoomData = {}
RoomSetData = {}

EnemyData = {}
UnitSetData = {}

Import "WeaponSets.lua"
Import "EncounterSets.lua"
Import "EnemySets.lua"
Import "EnemyAI.lua"
Import "GiftScripts.lua"
Import "RoomEvents.lua"
Import "Interactables.lua"
Import "Objectives.lua"
Import "Powers.lua"
Import "ShoutScripts.lua"

Import "GiftData.lua"
Import "AudioData.lua"
Import "KeywordData.lua"
Import "EnemyData.lua"
Import "NPCData.lua"
Import "EncounterData.lua"
Import "RoomData.lua"
Import "RoomDataTartarus.lua"
Import "RoomDataAsphodel.lua"
Import "RoomDataElysium.lua"
Import "RoomDataSecrets.lua"
Import "RoomDataOverrides.lua"
Import "HeroData.lua"
Import "LootData.lua"
Import "MetaUpgradeData.lua"
Import "MythmakerData.lua"
Import "TraitData.lua"
Import "TraitScripts.lua"
Import "WeaponData.lua"
Import "EnemyUpgradeData.lua"
Import "ConsumableData.lua"
Import "ConditionalItemData.lua"
Import "ObstacleData.lua"
Import "UpgradeChoice.lua"
Import "MetaUpgrades.lua"
Import "ObjectiveData.lua"

Import "DeathLoopData.lua"

GlobalVoiceLines = GlobalVoiceLines or {}

function SetupRunData()

	TextLinesCache = {}

	for heroName, heroData in pairs( HeroData ) do
		heroData.Name = heroName
		ProcessDataInheritance( heroData, HeroData )
	end

	for roomName, roomData in pairs( RoomData ) do
		roomData.Name = roomName
		ProcessDataInheritance( roomData, RoomData )
		roomData.UseText = roomData.UseText or "UseLeaveRoom"
		if roomData.LegalEncounters ~= nil then
			roomData.LegalEncountersDictionary = {}
			for k, encounterName in pairs( roomData.LegalEncounters ) do
				roomData.LegalEncountersDictionary[encounterName] = true
			end
		end
		if roomData.IllegalEncounters ~= nil then
			roomData.IllegalEncountersDictionary = {}
			for k, encounterName in pairs( room.IllegalEncounters ) do
				roomData.IllegalEncountersDictionary[encounterName] = true
			end
		end
	end
	for roomSetName, roomSetData in pairs( RoomSetData ) do
		for roomName, roomData in pairs( roomSetData ) do
			roomData.RoomSetName = roomSetName
		end
	end
	ProcessRoomDataOverrides()

	for deathAreaName, deathAreaData in pairs( DeathLoopData ) do
		deathAreaData.Name = deathAreaName
	end

	for encounterName, encounterData in pairs( EncounterData ) do
		encounterData.Name = encounterName
		ProcessDataInheritance( encounterData, EncounterData )
		if encounterData.Spawns ~= nil then
			if encounterData.RequiredKills == nil then
				encounterData.RequiredKills = {}
				for k, spawnData in pairs( encounterData.Spawns ) do
					if EnemyData[spawnData.Name] ~= nil and EnemyData[spawnData.Name].AppearAfterKilled ~= nil then
						table.insert(encounterData.RequiredKills, EnemyData[spawnData.Name].AppearAfterKilled)
					end
				end
			end
		end

		if encounterData.EncounterType == nil then
			encounterData.EncounterType = "Default"
		end
	end

	for enemyName, enemyData in pairs( EnemyData ) do
		enemyData.Name = enemyName
		ProcessDataInheritance( enemyData, EnemyData )
		enemyData.UseText = enemyData.UseText or "UseGreetNPC"
		if enemyData.CharacterInteractions ~= nil then
			for interactionName, interactionData in pairs( enemyData.CharacterInteractions ) do
				interactionData.Name = interactionName
			end
		end
		ProcessTextLines( enemyData.RepeatableTextLineSets )
		ProcessTextLines( enemyData.GiftTextLineSets )
		ProcessTextLines( enemyData.InteractTextLineSets, StatusAnimations.WantsToTalk )
	end

	for traitName, traitData in pairs( TraitData ) do
		traitData.Name = traitName
		ProcessDataInheritance( traitData, TraitData )
		if traitData.PropertyChanges ~= nil then
			for k, propertyChange in pairs( traitData.PropertyChanges ) do
				AddFormattedPercentageChangeValues(propertyChange)
			end
		end
		if traitData.EnemyPropertyChanges ~= nil then
			for k, propertyChange in pairs( traitData.EnemyPropertyChanges ) do
				AddFormattedPercentageChangeValues(propertyChange)
			end
		end
		AddFormattedPercentageChangeValues(traitData)

		if not traitData.ExcludeLinked then
			traitData.LegalOnFireWeapons = AddLinkedWeapons( traitData.LegalOnFireWeapons )
			traitData.LegalOnDamageWeapons = AddLinkedWeapons( traitData.LegalOnDamageWeapons )
		end

		if traitData.HealthBufferDamageMultiplier and traitData.HealthBufferDamageMultiplier.ValidWeapons then
			traitData.HealthBufferDamageMultiplier.ValidWeapons = AddLinkedWeapons( traitData.HealthBufferDamageMultiplier.ValidWeapons )
		end
	end

	for lootName, lootData in pairs( LootData ) do
		lootData.Name = lootName
		ProcessDataInheritance( lootData, LootData )
		lootData.UseText = lootData.UseText or "UseRoomLoot"
		lootData.MythmakeUseText = lootData.MythmakeUseText or "UseRoomLoot_MythmakeAvailable"
		if lootData.PropertyChanges ~= nil then
			for k, propertyChange in pairs( lootData.PropertyChanges ) do
				AddFormattedPercentageChangeValues(propertyChange)
			end
		end

		local traitDictionary = {}
		if lootData.WeaponUpgrades ~= nil then
			for i, traitName in pairs (lootData.WeaponUpgrades) do
				traitDictionary[traitName] = true
			end
		end
		if lootData.Traits ~= nil then
			for i, traitName in pairs (lootData.Traits) do
				traitDictionary[traitName] = true
			end
		end
		if lootData.LinkedUpgrades ~= nil then
			for traitName, linkedData in pairs (lootData.LinkedUpgrades) do
				traitDictionary[traitName] = true
			end
		end
		lootData.TraitIndex = traitDictionary

		ProcessTextLines( lootData.PriorityPickupTextLineSets )
		ProcessTextLines( lootData.PickupTextLineSets )
		ProcessTextLines( lootData.RejectionTextLines )
		ProcessTextLines( lootData.MakeUpTextLines )
		ProcessTextLines( lootData.BoughtTextLines )
		ProcessTextLines( lootData.GiftTextLineSets )
	end

	for consumableName, consumableData in pairs( ConsumableData ) do
		consumableData.Name = consumableName
		ProcessDataInheritance( consumableData, ConsumableData )
		consumableData.UseText = consumableData.UseText or "UseConsumable"
		AddFormattedPercentageChangeValues(consumableData, "HealFraction")
	end

	for cosmeticName, cosmeticData in pairs( ConditionalItemData ) do
		cosmeticData.Name = cosmeticName
		ProcessDataInheritance( cosmeticData, ConditionalItemData )
	end


	for obstacleName, obstacleData in pairs( ObstacleData ) do
		obstacleData.Name = obstacleName
		ProcessDataInheritance( obstacleData, ObstacleData )
		obstacleData.UseText = obstacleData.UseText or "InGameUI_Use"

		if obstacleData.Material == nil then
			for nameFragment, material in pairs( MaterialDefaults ) do
				if string.match( obstacleName, nameFragment ) then
					obstacleData.Material = material
					break
				end
			end
		end

	end

	for upgradeName, upgradeData in pairs( MetaUpgradeData ) do
		upgradeData.Name = upgradeName
		ProcessDataInheritance( upgradeData, MetaUpgradeData )
		if upgradeData.PropertyChanges ~= nil then
			for k, propertyChange in pairs( upgradeData.PropertyChanges ) do
				AddFormattedPercentageChangeValues(propertyChange)
			end
		end
		AddFormattedPercentageChangeValues(upgradeData)
	end

	for weaponName, weaponData in pairs( WeaponData ) do
		weaponData.Name = weaponName
		ProcessDataInheritance( weaponData, WeaponData )
		if weaponData.Upgrades ~= nil then
			for upgradeName, upgradeData in pairs( weaponData.Upgrades ) do
				upgradeData.Name = upgradeName
				upgradeData.OwnerName = weaponName
			end
		end
		ObjectiveData[weaponName] = { } -- automatically generate an objective for each weapon
	end

	for projectileName, projectileData in pairs( ProjectileData ) do
		projectileData.Name = projectileName
		ProcessDataInheritance( projectileData, ProjectileData )
	end
	-- Pre-create links back as well
	for weaponName, weaponLinks in pairs( LinkedWeaponUpgrades ) do
		for k, weaponLink in pairs( weaponLinks ) do
			WeaponData[weaponLink].LinkedUpgrades = weaponName
		end
	end

	for upgradeName, upgradeData in pairs( EnemyUpgradeData ) do
		upgradeData.Name = upgradeName
		ProcessDataInheritance( upgradeData, EnemyUpgradeData )
		if upgradeData.PropertyChanges ~= nil then
			for k, propertyChange in pairs( upgradeData.PropertyChanges ) do
				AddFormattedPercentageChangeValues(propertyChange)
			end
		end
		AddFormattedPercentageChangeValues(upgradeData, "MoneyMultiplier")
		AddFormattedPercentageChangeValues(upgradeData, "MetaPointMultiplier")
		AddFormattedPercentageChangeValues(upgradeData, "MythPointMultiplier")
	end

	for objectiveSetName, objectiveSetData in pairs( ObjectiveSetData ) do
		objectiveSetData.Name = objectiveSetName
		ProcessDataInheritance( objectiveSetData, ObjectiveSetData )
	end

	for objectiveName, objectiveData in pairs( ObjectiveData ) do
		objectiveData.Name = objectiveName
		ProcessDataInheritance( objectiveData, ObjectiveData )
		if objectiveData.Description == nil then
			objectiveData.Description = "Objective_"..objectiveName
		end
	end

	for heroName, giftData in pairs( GiftData ) do
		giftData.Name = heroName
		ProcessDataInheritance( giftData, GiftData )
	end

	for k, textLineHolder in pairs( GlobalTextLines ) do
		if textLineHolder.InteractTextLineSets ~= nil then
			for textLinesName, textLines in pairs( textLineHolder.InteractTextLineSets ) do
				textLines.Name = textLinesName
			end
		end
	end

	Keywords = {}
	for k, keyword in pairs( KeywordList ) do
		Keywords[keyword] = keyword
	end

end

function AddLinkedWeapons(weaponData)
	if weaponData == nil then
		return
	end
	local output = {}
	for i, weaponName in pairs(weaponData) do
		table.insert(output, weaponName)
		if LinkedWeaponUpgrades[weaponName] ~= nil then
			for s, linkedWeaponName in pairs(LinkedWeaponUpgrades[weaponName]) do
				table.insert(output, linkedWeaponName)
			end
		end
	end
	return output
end

function AddFormattedPercentageChangeValues(table, key)
	if key == nil then
		key = "ChangeValue"
	end
	if table == nil or table[key] == nil or type(table[key]) ~= "number" then
		return
	end
	table[key.."Percent"] = round( table[key] * 100 )
	table[key.."PercentDelta"] = round((table[key] - 1) * 100)
	table[key.."NegativePercentDelta"] = -1 * round((table[key] - 1) * 100)
end

local inheritanceIgnores =
{
	"DebugOnly",
}

function ProcessDataInheritance( data, dataStore )

	if data.InheritFrom == nil then
		return
	end

	local originalValues = {}
	for k, ignoreKey in pairs( inheritanceIgnores ) do
		originalValues[ignoreKey] = data[ignoreKey]
	end

	for k, inheritFromName in ipairs( data.InheritFrom ) do
		local parentData = dataStore[inheritFromName]
		if parentData ~= nil then
			ProcessDataInheritance( parentData, dataStore )
			DeepInheritData( data, parentData )
		end
	end

	for k, ignoreKey in pairs( inheritanceIgnores ) do
		data[ignoreKey] = originalValues[ignoreKey]
	end

end

function DeepInheritData( data, parentData )

	for parentKey, parentValue in pairs( parentData ) do
		if data[parentKey] == nil then
			if type(parentValue) == "table" then
				data[parentKey] = DeepCopyTable( parentValue )
			else
				data[parentKey] = parentValue
			end
		elseif type(parentValue) == "table" and parentValue.DeepInheritance then
			DeepInheritData( data[parentKey], parentValue )
		end
	end

end

function ProcessDirecetInheritance( data, parentData )

	if parentData == nil then
		return
	end

	local originalValues = {}
	for k, ignoreKey in pairs( inheritanceIgnores ) do
		originalValues[ignoreKey] = data[ignoreKey]
	end

	for parentKey, parentValue in pairs( parentData ) do
		if data[parentKey] == nil then
			if type(parentValue) == "table" then
				data[parentKey] = DeepCopyTable( parentValue )
			else
				data[parentKey] = parentValue
			end
		end
	end

	for k, ignoreKey in pairs( inheritanceIgnores ) do
		data[ignoreKey] = originalValues[ignoreKey]
	end

end

function ProcessTextLines( textLineSet, defaultStatusAnimation )

	if textLineSet ~= nil then
		for textLinesName, textLines in pairs( textLineSet ) do
			textLines.Name = textLinesName
			TextLinesCache[textLines.Name] = textLines
			if textLines.StatusAnimation == nil then
				textLines.StatusAnimation = defaultStatusAnimation
			end
		end
	end

end

SetupRunData()