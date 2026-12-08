Import "Color.lua"
Import "UIPresentation.lua"
Import "UIScripts.lua"
Import "EventPresentation.lua"
Import "AudioScripts.lua"
Import "Narrative.lua"
Import "CodexData.lua"
Import "GiftData.lua"
Import "StoreData.lua"
Import "GhostData.lua"
Import "CodexScripts.lua"
Import "UtilityScripts.lua"
Import "DebugScripts.lua"
Import "PlayerAIData.lua"

Import "Art.lua"
Import "EnemyAI.lua"
Import "UpgradeManager.lua"
Import "AwardMenuScripts.lua"
Import "StoreScripts.lua"
Import "RoomPresentation.lua"
Import "RunData.lua"
Import "RunManager.lua"
Import "Combat.lua"
Import "CombatPresentation.lua"
Import "GhostScripts.lua"

-- Spawned Objects
Using "BlackScreen"
Using "BaseLoot"
Using "BloodFrame"
Using "ChallengeSwitchBase"
Using "ChallengeSwitchLocked"
Using "ChallengeSwitchOpen"
Using "SecretDoor_Closed"
Using "SecretDoor_Revealed"
Using "HealthGate_Closed"
Using "HealthGate_Revealed"
Using "InteractBacking"

-- Hot-swapped Art
Using "BreakableIdle1"
Using "BreakableIdle2"
Using "BreakableIdle3"
Using "BreakableHighValueIdle"
Using "TartarusWallPillar01"
Using "TartarusWallMural01"

-- Non-Binked Traps
Using "SpikeTrapIdle"
Using "SpikeTrapPressed"
Using "SpikeTrapPreFire"
Using "SpikeTrapDeactivated"
Using "DartTrapPressed"
Using "DartTrapPreFire"
Using "DartTrapDeactivated"
Using "ReflectionBlob"
Using "TrapFissureDisabled"
Using "GasTrapIdle"
Using "GasTrapActivated"
Using "GasTrapCloud"

-- Non-Binked Enemies
Using "Swarmer"
Using "LightSpawner"
Using "HeavyRanged"
Using "ShieldRanged"
Using "EnemyWretchThiefIdle"
Using "Projectile_BloodlessGrenadier"
Using "Projectile_BloodlessGrenadierActivate"
Using "Projectile_BloodlessGrenadierToss"

RoomThreadName = "RoomThread"

OnPreThingCreation
{
	function( triggerArgs )

		DoPatches()
		UpdateConfigOptionCache()
		RandomInit()
		SetupMap()
		AudioInit()
		NarrativeInit()
		CodexInit()


		LifeOnKillRecord = {}
		DamageRecord = {}
		HealthRecord = {}
		SpawnRecord = {}
		LockKeyRecord = {}
		GiftPointRecord = {}
		OfferedExitDoors = {}

		local mapName = GetMapName({ })
		if RoomData[mapName] == nil then
			return
		end

		if GameState == nil then
			StartNewGame()
		end

		ResetUI()

		if RandomChance(0.5) then
			local thingsToSwap = GetMapThings({ Name = "RandomSwaps" })
			for swapId, currentName in pairs( thingsToSwap ) do
				if ObstacleData[currentName] ~= nil and ObstacleData[currentName].RandomSwaps ~= nil then
					local randomSwapName = GetRandomValue( ObstacleData[currentName].RandomSwaps )
					SwapName({ DestinationId = swapId, Name = randomSwapName })
				end
			end
		end

		if CurrentRun.CurrentRoom ~= nil then
			RunUnthreadedEvents( CurrentRun.CurrentRoom.PreThingCreationUnthreadedEvents, CurrentRun.CurrentRoom )
		end

		if CurrentRun ~= nil and CurrentRun.CurrentRoom.Flipped ~= nil and CurrentRun.CurrentRoom.Name == GetMapName({ }) then
			SetConfigOption({ Name = "FlipMapThings", Value = CurrentRun.CurrentRoom.Flipped })
		end

	end
}

OnAnyLoad
{
	function( triggerArgs )

		local mapName = triggerArgs.name
		if RoomData[mapName] ~= nil then
			if CurrentRun.CurrentRoom.ExitsUnlocked then
				RestoreUnlockRoomExits( CurrentRun, CurrentRun.CurrentRoom )
			else
				StartRoom( CurrentRun, CurrentRun.CurrentRoom )
			end
		end

	end
}

Import "DeathLoop.lua"

function DoPatches()

	if GameState ~= nil then
		GameState.Flags = GameState.Flags or {}
		GameState.ReturnedRandomEligibleSourceNames = GameState.ReturnedRandomEligibleSourceNames or {}
		GameState.HeardGhostLines = GameState.HeardGhostLines or {}
		GameState.LastUnlockedMetaUpgrades = GameState.LastUnlockedMetaUpgrades or {}
		GameState.MetaUpgradesUnlocked = GameState.MetaUpgradesUnlocked or {}
		for metaUpgradeName, metaUpgradeData in pairs( MetaUpgradeData ) do
			if metaUpgradeData.Starting then
				GameState.MetaUpgradesUnlocked[metaUpgradeName] = true
			end
			if not GameState.MetaUpgradesUnlocked[metaUpgradeName] or MetaUpgradeData[metaUpgradeName].Skip then
				local metaPointRefund = GetMetaUpgradeTotalInvestment( metaUpgradeData )
				if metaPointRefund > 0 then
					GameState.MetaPoints = GameState.MetaPoints + metaPointRefund
				end
				GameState.MetaUpgrades[metaUpgradeName] = nil
			end
			local condemnedKeys = {}
			for key, value in pairs(GameState.MetaUpgrades) do
				if type(value) == "string" then
					IncrementTableValue( GameState.MetaUpgrades, value )
					table.insert( condemnedKeys, key )
				end
			end
			for i, key in pairs(condemnedKeys) do
				GameState.MetaUpgrades[key] = nil
			end

			if GameState.MetaUpgrades[metaUpgradeName] ~= nil and metaUpgradeData.CostTable ~= nil then
				-- Refund MetaUpgrades that have had their cap lowered
				if GameState.MetaUpgrades[metaUpgradeName] > TableLength( metaUpgradeData.CostTable ) then
					local metaPointRefund = GetMetaUpgradeTotalInvestment( metaUpgradeData )
					if metaPointRefund > 0 then
						DebugPrint({ Text = metaUpgradeData.Name.." Refunded: "..metaPointRefund })
						GameState.MetaPoints = GameState.MetaPoints + metaPointRefund
					end
					GameState.MetaUpgrades[metaUpgradeName] = nil
				end
			end

		end

		GameState.WeaponsTouched = GameState.WeaponsTouched or {}
		GameState.WeaponsUnlocked = GameState.WeaponsUnlocked or {}
		GameState.LockKeys = GameState.LockKeys or 0
		GameState.LockKeysGained = GameState.LockKeysGained or 0
		GameState.Cosmetics = GameState.Cosmetics or {}
		GameState.ItemInteractions = GameState.ItemInteractions or {}
		GameState.EnemySpawns = GameState.EnemySpawns or {}
		GameState.EnemyDamage = GameState.EnemyDamage or {}

		if TableLength(GameState.WeaponsUnlocked) > 1 then
			GameState.CompletedObjectiveSets["UnlockWeapon"] = true
		end

		for k, prevRun in pairs( GameState.RunHistory ) do
			prevRun.ActivationRecord = prevRun.ActivationRecord or {}
			UpdateRunHistoryCache( prevRun )
		end

		for cosmeticName, data in pairs( GameState.Cosmetics ) do
			if type(data) ~= "string" then
				GameState.Cosmetics[cosmeticName] = UIData.Constants.VISIBLE
			end
		end

		GameState.CompletedRunsCache = GetCompletedRuns()
		GameState.AccumulatedMetaPointsCache = GetTotalAccumulatedMetaPoints()

	end

	if CodexStatus ~= nil then
		if CodexStatus.OtherDenizens ~= nil then
			local patchCodexNames =
			{
				NPC_Skelly_01 = "TrainingMelee",
				NPC_MaleGhost_01 = "NPC_Achilles_01",
				NPC_FemaleGhost_01 = "NPC_Nyx_01",
				NPC_Musician_01 = "NPC_Orpheus_01",
			}
			for oldName, newName in pairs(patchCodexNames) do
				if CodexStatus.OtherDenizens[oldName] and not CodexStatus.OtherDenizens[newName] then
					CodexStatus.OtherDenizens[newName] = DeepCopyTable( CodexStatus.OtherDenizens[oldName] )
				end
				if GameState.Gift[oldName] and not GameState.Gift[newName] then
					GameState.Gift[newName] = DeepCopyTable( GameState.Gift[oldName] )
				end
			end
		end
		if CodexStatus.ChthonicGods ~= nil then
			local patchCodexNames =
			{
				NPC_BoatMan_01 = "NPC_Charon_01",
				NPC_ChildGhost_01 = "NPC_Hypnos_01",
				NPC_FemaleGhost_01 = "NPC_Nyx_01",
			}
			for oldName, newName in pairs(patchCodexNames) do
				if CodexStatus.ChthonicGods[oldName] and not CodexStatus.ChthonicGods[newName] then
					CodexStatus.ChthonicGods[newName] = DeepCopyTable( CodexStatus.ChthonicGods[oldName] )
				end
				if GameState.Gift[oldName] and not GameState.Gift[newName] then
					GameState.Gift[newName] = DeepCopyTable( GameState.Gift[oldName] )
				end
			end
		end
	end

	if CurrentRun ~= nil then

		UpdateRunHistoryCache( CurrentRun )

		CurrentRun.AnimationState = CurrentRun.AnimationState or {}
		CurrentRun.NPCInteractions = CurrentRun.NPCInteractions or {}
		CurrentRun.ActivationRecord = CurrentRun.ActivationRecord or {}
		CurrentRun.MoneySpent = CurrentRun.MoneySpent or 0
		CurrentRun.RoomCreations = CurrentRun.RoomCreations or {}
		CurrentRun.InvulnerableFlags = CurrentRun.InvulnerableFlags or {}
		CurrentRun.PhasingFlags = CurrentRun.PhasingFlags or {}
		CurrentRun.HealthRecord = CurrentRun.HealthRecord or {}
		CurrentRun.ActualHealthRecord = CurrentRun.ActualHealthRecord or {}
		CurrentRun.DamageRecord = CurrentRun.DamageRecord or {}

		if CurrentRun.CurrentRoom ~= nil then
			CurrentRun.CurrentRoom.VoiceLinesPlayed = CurrentRun.CurrentRoom.VoiceLinesPlayed or {}
			if CurrentRun.CurrentRoom.Store ~= nil and CurrentRun.CurrentRoom.Store.StoreOptions ~= nil then
				local giftDropIndex = nil
				for i, storeOption in pairs( CurrentRun.CurrentRoom.Store.StoreOptions ) do
					if not storeOption.Name then
						storeOption.Name = "HealDropRange"
						storeOption.Type = "Consumable"
					elseif storeOption.Name == "StoreGiftDrop" then
						giftDropIndex = i
					end
				end
				if giftDropIndex ~= nil then
					CurrentRun.CurrentRoom.Store.StoreOptions[giftDropIndex] = GetRampedConsumableData( ConsumableData.GiftDrop )
					CurrentRun.CurrentRoom.Store.StoreOptions[giftDropIndex].Type = "Consumable"
				end
			end
		end

		if CurrentRun.RewardStores == nil then
			InitializeRewardStores( CurrentRun )
		else
			for storeName, storeData in pairs( RewardStoreData ) do
				if CurrentRun.RewardStores[storeName] == nil then
					CurrentRun.RewardStores[storeName] = DeepCopyTable( storeData )
				end
			end
		end

		if CurrentRun.Hero ~= nil then
			CurrentRun.Hero.EnemyMoneyDropBaseValue = CurrentRun.Hero.EnemyMoneyDropBaseValue or 1.0

			CurrentRun.Hero.GuaranteedCrit = {}
			if CurrentRun.Hero.GuaranteedCritWeapons == nil then
				CurrentRun.Hero.GuaranteedCritWeapons = {}
			end

			if CurrentRun.Hero.SuperTempHealthGain ~= nil then
				CurrentRun.Hero.SuperTempHealthGain = nil
			end

			for weaponName in pairs( CurrentRun.Hero.Weapons ) do
				if WeaponData[weaponName].SecondaryWeapon and not CurrentRun.Hero.Weapons[WeaponData[weaponName].SecondaryWeapon] then
					CurrentRun.Hero.Weapons[WeaponData[weaponName].SecondaryWeapon] = true
				end
			end

			CurrentRun.Hero.DefaultWeapon = CurrentRun.Hero.DefaultWeapon or HeroData.DefaultHero.DefaultWeapon
			CurrentRun.Hero.RoomRewardMoney = CurrentRun.Hero.RoomRewardMoney or HeroData.DefaultHero.RoomRewardMoney
			CurrentRun.Hero.LeaveRoomAmmoMangetismSpeed = CurrentRun.Hero.LeaveRoomAmmoMangetismSpeed or HeroData.DefaultHero.LeaveRoomAmmoMangetismSpeed
			CurrentRun.Hero.DashManeuverTimeThreshold = CurrentRun.Hero.DashManeuverTimeThreshold or HeroData.DefaultHero.DashManeuverTimeThreshold

			if CurrentRun.Hero.RallyHealth == nil then
				CurrentRun.Hero.RallyHealth = ShallowCopyTable(HeroData.DefaultHero.RallyHealth)
			else
				if CurrentRun.Hero.RallyHealth.RallyDecayRateSeconds == nil then
					CurrentRun.Hero.RallyHealth.RallyDecayRateSeconds = HeroData.DefaultHero.RallyHealth.RallyDecayRateSeconds
				end
				if CurrentRun.Hero.RallyHealth.RallyDecayHold == nil then
					CurrentRun.Hero.RallyHealth.RallyDecayHold = HeroData.DefaultHero.RallyHealth.RallyDecayHold
				end
				if CurrentRun.Hero.RallyHealth.State == nil then
					CurrentRun.Hero.RallyHealth.State = HeroData.DefaultHero.RallyHealth.State
				end
				if CurrentRun.Hero.RallyHealth.MaxRallyHealthPerHit == nil then
					CurrentRun.Hero.RallyHealth.MaxRallyHealthPerHit = HeroData.DefaultHero.RallyHealth.MaxRallyHealthPerHit
				end
			end
			CurrentRun.Hero.HandlingDeath = false

			if CurrentRun.Hero.IsDead and CurrentRun.CurrentRoom and RoomSetData.Secrets[CurrentRun.CurrentRoom.Name] and CurrentDeathAreaRoom == nil then
				CurrentRun.Hero.IsDead = false
			end

			if CurrentRun.Hero.StackData == nil then
				CurrentRun.Hero.StackData = ShallowCopyTable(HeroData.DefaultHero.StackData)
			end

			local traitsToAdd = {}
			for i, trait in pairs(CurrentRun.Hero.Traits) do
				ExtractValues( CurrentRun.Hero, trait, trait )
				if trait.Name == "ArtemisRushTrait" and trait.AddRush == nil then
					IncrementTableValue(traitsToAdd, trait.Name)
				end
				if trait.Name == "MaxHealthKeepsakeTrait" and TableLength(trait.PropertyChanges) ~= TableLength(TraitData[trait.Name].PropertyChanges) then
					IncrementTableValue(traitsToAdd, trait.Name)
				end
				if trait.Name == "PoseidonRushTrait" and TableLength(trait.PropertyChanges) ~= TableLength(TraitData[trait.Name].PropertyChanges) then
					IncrementTableValue(traitsToAdd, trait.Name)
				end
				if trait.Name == "AresRushTrait" then
					for i, propertyChange in pairs( trait.PropertyChanges ) do
						if propertyChange.WeaponProperty == "ScaleFireGraphicRadius" then
							IncrementTableValue(traitsToAdd, trait.Name)
							break;
						end
					end
				end
			end

			for traitName, traitNumber in pairs(traitsToAdd) do
				for i=1, traitNumber do
					RemoveTrait( CurrentRun.Hero, traitName )
				end
				for i=1, traitNumber do
					AddTraitToHero({ TraitName = traitName })
				end
			end

			CurrentRun.Hero.TargetMetaRewardsRatio = CurrentRun.Hero.TargetMetaRewardsRatio or HeroData.DefaultHero.TargetMetaRewardsRatio
			CurrentRun.Hero.TargetMetaRewardsAdjustSpeed = CurrentRun.Hero.TargetMetaRewardsAdjustSpeed or HeroData.DefaultHero.TargetMetaRewardsAdjustSpeed

		end

		if CurrentRun.CurrentRoom ~= nil then
			if CurrentRun.CurrentRoom.ChosenRewardType == "Health" then
				CurrentRun.CurrentRoom.ChosenRewardType = "RoomRewardMaxHealthDrop"
			elseif CurrentRun.CurrentRoom.ChosenRewardType == "Money" then
				CurrentRun.CurrentRoom.ChosenRewardType = "RoomRewardMoneyDrop"
			elseif CurrentRun.CurrentRoom.ChosenRewardType == "MetaPoints" then
				CurrentRun.CurrentRoom.ChosenRewardType = "RoomRewardMetaPointDrop"
			elseif CurrentRun.CurrentRoom.ChosenRewardType == "Gift" then
				CurrentRun.CurrentRoom.ChosenRewardType = "GiftDrop"
			elseif CurrentRun.CurrentRoom.ChosenRewardType == "LockKey" then
				CurrentRun.CurrentRoom.ChosenRewardType = "LockKeyDrop"
			end

			if CurrentRun.CurrentRoom.ChallengeEncounterName == "TimeChallengeEncounterTartarus" then
				CurrentRun.CurrentRoom.ChallengeEncounterName = "TimeChallengeTartarus"
			end
			if CurrentRun.CurrentRoom.ChallengeEncounterName == "TimeChallengeEncounterAsphodel" then
				CurrentRun.CurrentRoom.ChallengeEncounterName = "TimeChallengeAsphodel"
			end

			if CurrentRun.CurrentRoom.Name == "B_Boss01" then
				CurrentRun.CurrentRoom.ZoomFraction = RoomSetData.Asphodel.B_Boss01.ZoomFraction
				CurrentRun.CurrentRoom.CameraZoomWeights = RoomSetData.Asphodel.B_Boss01.CameraZoomWeights

			end
		end

		if CurrentRun.CurrentRoom.Encounter ~= nil then
			if CurrentRun.CurrentRoom.Encounter.WrappingData ~= nil and CurrentRun.CurrentRoom.Encounter.WrappingData.ObstacleOptions ~= nil then
				if type(GetFirstValue(CurrentRun.CurrentRoom.Encounter.WrappingData.ObstacleOptions)) == "string" then
					CurrentRun.CurrentRoom.Encounter.WrappingData = EncounterData.WrappingAsphodel.WrappingData
				end
			end

			if CurrentRun.CurrentRoom.Encounter.Name == "WrappingAsphodel" then
				CurrentRun.CurrentRoom.Encounter.UnthreadedEvents = EncounterEventsWrapping
			end

			if CurrentRun.CurrentRoom.Encounter.InheritFrom ~= nil and Contains(CurrentRun.CurrentRoom.Encounter.InheritFrom, "BaseIntroEncounter") then
				CurrentRun.CurrentRoom.Encounter.DistanceTriggers = EncounterData[CurrentRun.CurrentRoom.Encounter.Name].DistanceTriggers
			end
		end

		CurrentRun.MoneyRecord = CurrentRun.MoneyRecord or {}

		if TextLinesRecord.NyxMiscMeeting01 or TextLinesRecord.NyxGrantsRespec then
			GameState.Flags.SubtractionEnabled = true
		end
	end

end

function SetupMap()

	CreateGroup({ Name = "Standing" })

	CreateGroup({ Name = "FX_Terrain", BlendMode = "Normal" })
	InsertGroupBehind({ Name = "FX_Terrain", DestinationName = "Standing" })

	CreateGroup({ Name = "FX_Terrain_Liquid", BlendMode = "Normal" })
	InsertGroupBehind({ Name = "FX_Terrain_Liquid", DestinationName = "FX_Terrain" })

	CreateGroup({ Name = "FX_Terrain_Add", BlendMode = "Additive" })
	InsertGroupInFront({ Name = "FX_Terrain_Add", DestinationName = "FX_Terrain" })

	CreateGroup({ Name = "FX_Displacement", BlendMode = "DisplacementMerge" })
	InsertGroupInFront({ Name = "FX_Displacement", DestinationName = "Standing" })

	CreateGroup({ Name = "FX_Standing_Add", BlendMode = "AdditiveMerge" })
	InsertGroupInFront({ Name = "FX_Standing_Add", DestinationName = "FX_Displacement" })

	CreateGroup({ Name = "FX_Dark", BlendMode = "Normal" })
	InsertGroupBehind({ Name = "FX_Dark", DestinationName = "Standing" })

	CreateGroup({ Name = "Shadows" })
	InsertGroupBehind({ Name = "Shadows", DestinationName = "Standing" })

	CreateGroup({ Name = "FX_Standing_Top", BlendMode = "Normal" })
	InsertGroupInFront({ Name = "FX_Standing_Top", DestinationName = "FX_Standing_Add" })

	CreateGroup({ Name = "Vignette", BlendMode = "Overlay" })
	InsertGroupInFront({ Name = "Vignette", DestinationName = "FX_Standing_Top" })

	CreateGroup({Name = "Combat_UI_World_Backing"})
	CreateGroup({Name = "Combat_UI_World"})
	CreateGroup({Name = "Combat_UI"})
	CreateGroup({Name = "Combat_Menu"})
	CreateGroup({Name = "Combat_Menu_Additive", BlendMode = "Additive"})
	CreateGroup({Name = "Combat_Menu_Overlay"})

	InsertGroupInFront({ Name = "Combat_UI_World", DestinationName = "Combat_UI_World_Backing" })
	InsertGroupInFront({ Name = "Combat_UI", DestinationName = "Combat_UI_World" })
	InsertGroupInFront({ Name = "Combat_Menu", DestinationName = "Combat_UI" })
	InsertGroupInFront({ Name = "Combat_Menu_Additive", DestinationName = "Combat_Menu"})
	InsertGroupInFront({ Name = "Combat_Menu_Overlay", DestinationName = "Combat_Menu_Additive"})

end

function IsRecordRunDepth( currentRun )

	local highestRunDepth = GetHighestPrevRunRepth( currentRun )

	local currentDepth = GetRunDepth( currentRun )
	if currentDepth >= highestRunDepth then
		return true
	end

	return false

end

function GetHighestPrevRunRepth( currentRun )
	local highestRunDepth = 0
	for k, prevRun in pairs( GameState.RunHistory ) do
		local prevRunDepth = GetRunDepth( prevRun )
		if prevRunDepth > highestRunDepth then
			highestRunDepth = prevRunDepth
		end
	end
	return highestRunDepth
end

OnUsed{ "ExitDoors",
	function( triggerArgs )
		AttemptUseDoor( triggerArgs.TriggeredByTable )
	end
}

function AttemptUseDoor( door )

	if not door.ReadyToUse or not CheckRoomExitsReady( CurrentRun.CurrentRoom ) or CheckSpecialDoorRequirement( door ) ~= nil then
		thread( CannotUseDoorPresentation, door )
		return
	end

	if door.Cost ~= nil then
		SpendMoney( door.Cost, door.Name or "Door" )
	end

	if door.DoorDepthSkip then
		CurrentRun.CurrentRoom.DepthSkip = door.DoorDepthSkip
	end

	if door.DoorBiomeSkip then
		CurrentRun.CurrentRoom.NextRoomSet = door.DoorBiomeSkip
	end

	if door.OnUsedPresentationFunctionName then
		_G[door.OnUsedPresentationFunctionName]( door.ObjectId, door )
	end

	DoorUsed( door )

end

function CheckSpecialDoorRequirement( door )

	if door == nil then
		return "ExitNotActive"
	end

	if door.HealthCost ~= nil and GetLifeProperty({ Id = CurrentRun.Hero.ObjectId, Property = "Health" }) <= door.HealthCost then
		return "ExitBlockedByHealthReq"
	end

	if door.Cost ~= nil and CurrentRun.Money < door.Cost then
		return "ExitBlockedByMoneyReq"
	end

	if door.RequireFullHealth ~= nil then
		if HasHeroTraitValue( "FreeHealthGates" ) then
			return nil
		end

		if not GetLifeProperty({ Id = CurrentRun.Hero.ObjectId, Property = "IsAtMaxHealth" }) then
			return "ExitBlockedByMaxHealthReq"
		end
	end

	return nil

end

function DoorUsed( door )
	PlaySound({ Name = door.UnlockedUseSound or RoomData.BaseRoom.UnlockedUseSound })
	LeaveRoom( CurrentRun, door )
end

function ReplenishAllStamina( currentRun )
	--GrantStamina({ Amount = 99, DestinationId = currentRun.Hero.ObjectId })
	SetUnitProperty({ Property = "StaminaRegen", Value = 999, DestinationId = CurrentRun.Hero.ObjectId })
	wait( 1.0 )
	SetUnitProperty({ Property = "StaminaRegen", Value = 0, DestinationId = CurrentRun.Hero.ObjectId })
end

function CheckDoorHealTrait( currentRun )
	local maxHealth = GetLifeProperty({ Id = currentRun.Hero.ObjectId , Property = "MaxHealth" })
	local healAmount = 0
	local roomHealFraction = GetTotalHeroTraitValue("DoorHeal")
	UseHeroTraitsWithValue("DoorHeal")

	healAmount = roomHealFraction * maxHealth

	healAmount = healAmount + GetNumMetaUpgrades("DoorHealMetaUpgrade") * MetaUpgradeData.DoorHealMetaUpgrade.ChangeValue
	if healAmount > 0 then
		RunLifeMethod({ Id = currentRun.Hero.ObjectId, Method = "Heal", Parameters = { healAmount, "DoorHeal" } })
	end

	thread( UpdateHealthUI )
end

function CheckInspectPoints( currentRun, source )
	if source.InspectPoints == nil then
		return
	end
	for id, inspectPointData in pairs( source.InspectPoints ) do
		ProcessTextLines( inspectPointData.InteractTextLineSets )
		inspectPointData.ObjectId = id
		if IsInspectPointEligible( currentRun, source, inspectPointData ) then
			Activate({ Id = id })
			AttachLua({ Id = id, Table = inspectPointData })
			if inspectPointData.Hidden ~= nil then
				SetAlpha({ Id = id, Fraction = 0.0 })
			end
		end

	end
end

function StartRoom( currentRun, currentRoom )

	currentRun.RunDepthCache = currentRun.RunDepthCache or GetRunDepth( currentRun )
	currentRun.BiomeDepthCache = currentRun.BiomeDepthCache or GetBiomeDepth( currentRun )

	DebugAssert({ Condition = not currentRun.Hero.IsDead, Text = "Starting a room with a dead hero!" })

	local currentArea = currentRun.CurrentRoom.RoomSetName
	ProgressionStart({ Progression1 = currentArea, Progression2 = currentRoom.Name })

	LifeOnKillRecord = {}
	DamageRecord = {}
	SpawnRecord = {}
	HealthRecord = {}
	LockKeyRecord = {}
	GiftPointRecord = {}

	DebugPrint({ Text = "StartRoom: "..currentRoom.Name.." (RunDepth = "..currentRun.RunDepthCache..")".." (BiomeDepth = "..currentRun.BiomeDepthCache..")".." (Seed = "..GetGlobalRng().seed..")" })

	local previousRoom = GetPreviousRoom(currentRun)
	if previousRoom ~= nil and previousRoom.StartTime ~= nil then
		local timeInPrev = _worldTime - previousRoom.StartTime
		DebugPrint({ Text = "Time in previous: "..timeInPrev.." seconds" })
	end

	if currentRoom.CameraWalls then
		CreateCameraWalls({ })
	end

	if currentRoom.BreakableOptions ~= nil then
		RandomizeBreakables( currentRoom )
	end

	AddInputBlock({ Name = "StartRoom" })
	local firstRoomOfRun = IsEmpty( currentRun.RoomHistory )
	SetupHeroObject( currentRun, firstRoomOfRun )
	currentRoom.StartTime = _worldTime

	local prevRoom = GetPreviousRoom( currentRun )
	if prevRoom ~= nil and prevRoom.CheckWeaponHistory then
		UpdateWeaponHistory(currentRun)
	end

	SwitchActiveUnit({ Id = currentRun.Hero.ObjectId })

	SetupPreActivatedEnemies( currentRun )

	LoadSpawnPackages( currentRoom.Encounter )
	local resetBinks = false
	if previousRoom == nil or previousRoom.ResetBinks then
		resetBinks = true
	end
	StartRoomPreLoadBinks( currentRun, currentRoom.Encounter, resetBinks )

	HandleSecretSpawns( currentRun )

	if currentRoom.BreakableValueOptions ~= nil then
		HandleBreakableSwap( currentRoom )
	end

	-- Active ExitDoors
	local exitDoorIds = GetInactiveIds({ Name = "ExitDoors" })
	local firstDoor = true
	while not IsEmpty( exitDoorIds ) do
		local doorId = RemoveRandomValue( exitDoorIds )
		if firstDoor or RandomChance( currentRun.CurrentRoom.ExtraDoorActivateChance or 1.0 ) then
			Activate({ Id = doorId })
			firstDoor = false
		end
	end

	FadeOut({ Color =  Color.Black, Duration = 0 })

	RunUnthreadedEvents( currentRoom.StartUnthreadedEvents, currentRoom )
	RunUnthreadedEvents( currentRoom.Encounter.StartRoomUnthreadedEvents, currentRoom )

	local darknessEarned = 0
	for i, traitData in pairs(GetHeroTraitValues( "DarknessPerRoom" )) do
		darknessEarned = darknessEarned + traitData.Base + round(traitData.DepthMult * GetRunDepth( currentRun ))
	end

	AddMetaPoints( darknessEarned, true )

	SetupRoomArt( currentRun, currentRoom )

	StartRoomPresentation( currentRun, currentRoom, darknessEarned )

	RemoveInputBlock({ Name = "StartRoom" })

	StartTriggers( currentRoom, currentRoom.DistanceTriggers )
	RunEvents( currentRoom )
	RunTraitThreads( currentRun.Hero )

	CheckAutoObjectiveSets( currentRun, "RoomStart" )

	if currentRoom.Encounter.SpawnDelay ~= nil then
		wait( currentRoom.Encounter.SpawnDelay )
	end

	if currentRoom.DisableWeapons then
		DisableCombatControls()
	else
		EnableCombatControls()
	end

	if not currentRoom.HideCombatUI then
		ShowCombatUI()
	end

	CheckDashOverride( currentRoom )

	-- Take the room's StartTriggerDistance, otherwise the encounter's
	local startTriggerDistance = currentRoom.OverrideStartTriggerDistance or currentRoom.Encounter.StartTriggerDistance
	if startTriggerDistance ~= nil and startTriggerDistance > 0 then
		local encounterStartIds = GetIdsByType({ Name = "EncounterStartPoint" })
		if not IsEmpty( encounterStartIds ) then
			local notifyName = "EncounterStartDistance"

			NotifyWithinDistanceAny({ Id = currentRun.Hero.ObjectId, DestinationIds = encounterStartIds, Distance = startTriggerDistance, Notify = notifyName })
			waitUntil( notifyName )
		end
	end

	StartEncounter( currentRun, currentRoom, currentRoom.Encounter )

	CheckInspectPoints( currentRun, currentRoom, currentRoom.Encounter )

	StartTriggers( currentRoom, currentRoom.PostCombatDistanceTriggers )

end

function RestoreUnlockRoomExits( currentRun, currentRoom )

	LifeOnKillRecord = {}
	DamageRecord = {}
	SpawnRecord = {}
	HealthRecord = {}
	LockKeyRecord = {}
	GiftPointRecord = {}

	DebugPrint({ Text = "RestoreUnlockRoomExits: "..currentRoom.Name.." (RunDepth = "..currentRun.RunDepthCache..")".." (BiomeDepth = "..currentRun.BiomeDepthCache..")".." (Seed = "..GetGlobalRng().seed..")" })

	if currentRoom.CameraWalls then
		CreateCameraWalls({ })
	end

	AddInputBlock({ Name = "RestoreUnlockRoomExits" })
	SetupHeroObject( currentRun )

	SwitchActiveUnit({ Id = currentRun.Hero.ObjectId })

	SetupPreActivatedEnemies( currentRun )
	DisableRoomTraps()

	StartRoomPreLoadBinks( currentRun, currentRoom.Encounter )

	HandleSecretSpawns( currentRun )

	RestoreObjectStates( currentRoom )

	-- Active ExitDoors
	local exitDoorIds = GetInactiveIds({ Name = "ExitDoors" })
	local firstDoor = true
	while not IsEmpty( exitDoorIds ) do
		local doorId = RemoveRandomValue( exitDoorIds )
		if firstDoor or RandomChance( currentRun.CurrentRoom.ExtraDoorActivateChance or 1.0 ) then
			Activate({ Id = doorId })
			firstDoor = false
		end
	end

	FadeOut({ Color =  Color.Black, Duration = 0 })

	SetupRoomArt( currentRun, currentRoom )

	CheckDashOverride( currentRoom )

	DestroyTraitUI()

	wait(0.6) -- Let object restoration transitions finish before fade in

	RestoreUnlockRoomExitsPresentation( currentRun, currentRoom )

	--StartTriggers( currentRoom, currentRoom.DistanceTriggers )
	--RunEvents( currentRoom )
	--RunTraitThreads( currentRun.Hero )

	CheckInspectPoints( currentRun, currentRoom, currentRoom.Encounter )

	StartTriggers( currentRoom, currentRoom.PostCombatDistanceTriggers )

	wait(0.1)

	DoUnlockRoomExits()

	wait(0.1)

	RemoveInputBlock({ Name = "RestoreUnlockRoomExits" })

	if currentRoom.DisableWeapons then
		DisableCombatControls()
	else
		EnableCombatControls()
	end

	if not currentRoom.HideCombatUI then
		ShowCombatUI()
	end

end

function LoadSpawnPackages( encounter )

	if encounter.Spawns == nil then
		return
	end

	for k, spawnData in pairs( encounter.Spawns ) do
		LoadPackages({ Name = spawnData.Name })
	end

end

function SetupPreActivatedEnemies( currentRun )

	for enemyName, enemyData in pairs( EnemyData ) do
		local ids = GetIdsByType({ Name = enemyName })
		for k, id in pairs( ids ) do
			local newEnemy = DeepCopyTable( enemyData )
			newEnemy.ObjectId = id
			SetupEnemyObject( newEnemy, currentRun )
		end
	end

end

function SetupHeroObject( currentRun, applyLuaUpgrades )

	local heroIds = GetIdsByType({ Name = "_PlayerUnit" })
	DebugAssert({ Condition = #heroIds <= 1, Text = "Too many _PlayerUnit objects on map!" })
	currentRun.Hero.ObjectId = heroIds[1]
	AttachLua({ Id = currentRun.Hero.ObjectId, Table = currentRun.Hero})

	AddToGroup({ Id = currentRun.Hero.ObjectId, Name = "HeroTeam" })

	GatherAndEquipWeapons( currentRun )

	-- Laurel Crown VFX
	if currentRun.Hero.AttachedAnimationName ~= nil then
		CreateAnimation({ Name = currentRun.Hero.AttachedAnimationName, DestinationId = currentRun.Hero.ObjectId })
	end

	-- Hero Light
	if currentRun.Hero.AttachedLightName ~= nil and not currentRun.CurrentRoom.BlockHeroLight then
		local heroGroup = GetGroupName({ Id = currentRun.Hero.ObjectId, DrawGroup = true })
		local heroLightGroup = "HeroLight"
		local heroLightId = SpawnObstacle({ Name = currentRun.Hero.AttachedLightName, DestinationId = currentRun.Hero.ObjectId, Group = heroLightGroup })
		InsertGroupBehind({ Name = heroLightGroup, DestinationName = heroGroup })
		SetScale({ Id = heroLightId, Fraction = currentRun.Hero.AttachedLightScale })
		SetColor({ Id = heroLightId, Color = currentRun.Hero.AttachedLightColor })
		Attach({ Id = heroLightId, DestinationId = currentRun.Hero.ObjectId })
		currentRun.Hero.AttachedLightId = heroLightId
	end

	-- Clear per-room state dictionaries
	CurrentRun.InvulnerableFlags = {}
	CurrentRun.PhasingFlags = {}

	-- Build all upgrades.
	UpdateHeroTraitDictionary()
	ApplyMetaUpgrades( currentRun.Hero, applyLuaUpgrades )
	ApplyTraitAutoRamp( currentRun.Hero )
	ApplyTraitUpgrade( currentRun.Hero, applyLuaUpgrades )
	ApplyTraitSetupFunctions( currentRun.Hero )
	ApplyMetaModifierHeroUpgrades( currentRun.Hero, applyLuaUpgrades )
	ApplyAllTraitWeapons( currentRun.Hero )

	for k, trait in pairs( currentRun.Hero.Traits ) do
		IncrementTraitCooldown( trait )
	end
	-- Completes setup
	SetHeroProperties( currentRun )

	GrantStamina({ Amount = GetUnitDataValue({Id = currentRun.Hero.ObjectId, Property = "MaxStamina"}), Id = currentRun.Hero.ObjectId })

	currentRun.Hero.PlayingVoiceLines = false
	currentRun.Hero.QueuedVoiceLines = {}
	currentRun.Hero.LastKillTime = nil
	currentRun.Hero.StatusAnimation = nil
	currentRun.Hero.PrevStatusAnimation = nil
	currentRun.Hero.BlockStatusAnimations = nil
	currentRun.Hero.FreezeInputKeys = {}

end

function StartRoomPreLoadBinks( currentRun, currentEncounter, resetBinks )

	local room = currentRun.CurrentRoom
	local binksToPreload =
	{
		"ZagreusIdle_Bink",
		"ZagreusOnHit_Bink",
		"ZagreusStart_Bink",
		"ZagreusStop_Bink",
		"ZagreusRun_Bink",
	}
	local preloadedEnemyTypes = {}
	local enemyName = nil

	-- Enemy binks
	if currentEncounter ~= nil then
		if currentEncounter.EnemySet ~= nil then
			-- Due to challenge encounters, all Biome enemies must currently be loaded at all times
			for k, enemyName in pairs( currentEncounter.EnemySet ) do
				local enemy = EnemyData[enemyName]
				if enemy ~= nil and preloadedEnemyTypes[enemyName] == nil then
					if enemy.Binks ~= nil then
						for i, binkName in ipairs( enemy.Binks ) do
							table.insert( binksToPreload, binkName )
						end
					end
					preloadedEnemyTypes[enemyName] = true
				end
			end
		end
		if currentEncounter.SpawnWaves ~= nil then
			for waveIndex, wave in pairs( currentEncounter.SpawnWaves ) do
				for k, spawnEnemyArgs in pairs( wave.Spawns ) do
					enemyName = spawnEnemyArgs.Name or k or "?"
					local enemy = EnemyData[enemyName]
					if enemy ~= nil and preloadedEnemyTypes[enemyName] == nil then
						if enemy.Binks ~= nil then
							for i, binkName in ipairs( enemy.Binks ) do
								table.insert( binksToPreload, binkName )
							end
						end
						preloadedEnemyTypes[enemyName] = true
					end
				end
			end
		end
	end

	-- Zagreus weapon binks
	for weaponName, equipped in pairs( currentRun.Hero.Weapons ) do
		if preloadedEnemyTypes[weaponName] == nil then
			local weaponData = WeaponData[weaponName]
			local heroWeaponSetData = HeroWeaponSets[weaponName]
			if equipped and weaponData ~= nil and weaponData.Binks ~= nil then
				for i, binkName in ipairs(weaponData.Binks) do
					if not Contains( binksToPreload, binkName ) then
						table.insert(binksToPreload, binkName)
					end
				end
			end
			if heroWeaponSetData ~= nil then
				for i, weaponNameFromWeaponSet in ipairs(heroWeaponSetData) do
					local weaponData2 = WeaponData[weaponNameFromWeaponSet]
					if weaponData2 ~= nil and weaponData2.Binks ~= nil then
						for j, binkName in ipairs(weaponData2.Binks) do
							if not Contains( binksToPreload, binkName ) then
								table.insert( binksToPreload, binkName )
							end
						end
					end
				end
			end
			preloadedEnemyTypes[weaponName] = true
		end
	end

	--for i, name in pairs(binksToPreload) do
	--	DebugPrint({ Text = "preloading: "..name })
	--end

	PreLoadBinks({ Names = binksToPreload, Reset = resetBinks })
end

function StartEncounter( currentRun, currentRoom, currentEncounter )

	DebugPrint({ Text = "    StartEncounter: "..currentEncounter.Name })

	if currentEncounter.DifficultyRating ~= nil and currentEncounter.EncounterType == "Default" then
		DebugPrint({ Text = "    Encounter Difficulty = "..currentEncounter.DifficultyRating })
		for waveIndex, wave in pairs(currentEncounter.SpawnWaves) do
			DebugPrint({ Text = "        Wave #"..waveIndex })
			if wave.DifficultyRating ~= nil then
				DebugPrint({ Text = "        Wave Difficulty = "..wave.DifficultyRating })
			end

			for k, spawnEnemyArgs in pairs(wave.Spawns) do
				enemyName = spawnEnemyArgs.Name or k or "?"
				local enemyCount = spawnEnemyArgs.TotalCount or spawnEnemyArgs.CountMax or "?"
				DebugPrint({ Text = "            "..enemyName.." "..enemyCount })
			end
		end
	end

	currentEncounter.Completed = false
	currentEncounter.InProgress = true
	if GetHealthFraction({ Id = CurrentRun.Hero.ObjectId }) <= HealthUI.LowHealthThreshold then
		HeroDamageLowHealthPresentation()
	end

	StartTriggers( currentEncounter, currentEncounter.DistanceTriggers )

	if currentEncounter.UnthreadedEvents == nil then
		-- Event set for hand made encounters
		currentEncounter.UnthreadedEvents = EncounterEventsDefault
	end
	RunEvents( currentEncounter )

	StartTriggers( currentEncounter, currentEncounter.PostCombatDistanceTriggers )

	-- Check for encounter-end effects
	EndEncounterEffects( currentRun, currentRoom, currentEncounter )
	DisableRoomTraps()

	currentEncounter.Completed = true
	if currentRun.EncountersCompletedCache[currentEncounter.Name] == nil then
		currentRun.EncountersCompletedCache[currentEncounter.Name] = 0
	end
	currentRun.EncountersCompletedCache[currentEncounter.Name] = currentRun.EncountersCompletedCache[currentEncounter.Name] + 1

	if currentEncounter ~= nil and currentEncounter.RemoveUpgradeOnEnd ~= nil then
		RemoveEnemyUpgrade(currentEncounter.RemoveUpgradeOnEnd, CurrentRun)
	end

	-- Check for encoutner complete exit
	wait( 0.2, RoomThreadName )
	if CheckRoomExitsReady( currentRoom ) then
		UnlockRoomExits()
	end

end

function StartRandomConsumableThread( args )
	thread( GiveRandomConsumables, args )
end

function GiveRandomConsumables( args )
	if args.Delay then
		wait(args.Delay)
	end

	local range = 150
	for i, lootData in pairs(args.LootOptions) do
		if lootData.Chance ~= nil and RandomChance(lootData.Chance) then
			local consumableId = SpawnObstacle({ Name = lootData.Name, DestinationId = CurrentRun.Hero.ObjectId, Group = "Standing", OffsetX = RandomFloat(-1 * range, range), OffsetY = RandomFloat(-1 * range, range) })
			CreateConsumableItem( consumableId, lootData.Name, 0 )
			ApplyUpwardForce({ Id = consumableId, Speed = RandomFloat( 500, 700 ) })
			ApplyForce({ Id = consumableId, Speed = RandomFloat( 75, 560 ), Angle = RandomFloat( 0, 360 ), SelfApplied = true })

		elseif lootData.MinAmount ~= nil and lootData.MaxAmount ~= nil then
			local amount = RandomInt(lootData.MinAmount, lootData.MaxAmount)
			if lootData.Name == "Money" then
				thread( GushMoney, { Amount = amount, LocationId = CurrentRun.Hero.ObjectId, Source = "GiveRandomConsumables" } )
			else
				for i = 1, amount do
					local consumableId = SpawnObstacle({ Name = lootData.Name, DestinationId = CurrentRun.Hero.ObjectId, Group = "Standing", OffsetX = RandomFloat(-1 * range, range), OffsetY = RandomFloat(-1 * range, range) })
					CreateConsumableItem( consumableId, lootData.Name, 0 )
					ApplyUpwardForce({ Id = consumableId, Speed = RandomFloat( 500, 700 ) })
					ApplyForce({ Id = consumableId, Speed = RandomFloat( 75, 560 ), Angle = RandomFloat( 0, 360 ), SelfApplied = true })
				end
			end
		end
	end
end

function GiveLoot( args )
	local lootData = ChooseLoot( args.ExcludeLootName, args.ForceLootName )
	if lootData ~= nil then
		local loot = CreateLoot(MergeTables({ Name = lootData.Name }, args))
        return loot
	end
end

function CreateStackLoot( args )
	args = args or {}
	return CreateLoot( MergeTables( args, { Name = "StackUpgrade" } ) )
end

function CreateWeaponLoot( args )
	args = args or {}
	return CreateLoot( MergeTables( args, { Name = "WeaponUpgrade" } ) )
end

function IsRarityForcedCommon( name )
	if CurrentRun.CurrentRoom.ForceCommonLootFirstRun and GetCompletedRuns() == 0 then
		return true
	end

	local referencedTable = "BoonData"
	if name == "StackUpgrade" then
		referencedTable = "StackData"
	elseif name == "WeaponUpgrade" then
		referencedTable = "WeaponData"
	end

	if CurrentRun.Hero[referencedTable] == nil or CurrentRun.Hero[referencedTable].ForceCommon then
		return true
	end

	return false
end

function GetRarityChances( name )
	local referencedTable = "BoonData"
	if name == "StackUpgrade" then
		referencedTable = "StackData"
	elseif name == "WeaponUpgrade" then
		referencedTable = "WeaponData"
	end

	local legendaryRoll = CurrentRun.Hero[referencedTable].LegendaryChance or 0
	local epicRoll = CurrentRun.Hero[referencedTable].EpicChance or 0
	local rareRoll = CurrentRun.Hero[referencedTable].RareChance or 0

	if CurrentRun.CurrentRoom.BoonRaritiesOverride then
		legendaryRoll = CurrentRun.CurrentRoom.BoonRaritiesOverride.LegendaryChance or legendaryRoll
		epicRoll = CurrentRun.CurrentRoom.BoonRaritiesOverride.EpicChance or epicRoll
		rareRoll =  CurrentRun.CurrentRoom.BoonRaritiesOverride.RareChance or rareRoll
	end

	local metaupgradeRareBoost = GetNumMetaUpgrades( "RareBoonDropMetaUpgrade" ) * ( MetaUpgradeData.RareBoonDropMetaUpgrade.ChangeValue - 1 )
	local metaupgradeEpicBoost = GetNumMetaUpgrades( "EpicBoonDropMetaUpgrade" ) * ( MetaUpgradeData.EpicBoonDropMetaUpgrade.ChangeValue - 1 )
	rareRoll = rareRoll + metaupgradeRareBoost
	epicRoll = epicRoll + metaupgradeEpicBoost

	local rarityTraits = GetHeroTraitValues("RarityBonus")
	for i, rarityTraitData in pairs(rarityTraits) do
		if rarityTraitData.RequiredGod == nil or rarityTraitData.RequiredGod == name then
			if rarityTraitData.RareBonus then
				rareRoll = rareRoll + rarityTraitData.RareBonus
			end
			if rarityTraitData.EpicBonus then
				epicRoll = epicRoll + rarityTraitData.EpicBonus
			end
			if rarityTraitData.LegendaryBonus then
				legendaryRoll = legendaryRoll + rarityTraitData.LegendaryBonus
			end
		end
	end
	return
	{
		Rare = rareRoll,
		Epic = epicRoll,
		Legendary = legendaryRoll,
	}
end

function AllAtLeastRarity( loot, baseRarity )
	if loot.Rarity == nil then
		return false
	end
	for i, rarity in pairs( loot.Rarity ) do
		if GetRarityValue( rarity ) < GetRarityValue( baseRarity ) then
			return false
		end
	end
	return true
end

function HasAtLeastRarity( loot, baseRarity )
	if loot.Rarity == nil then
		return false
	end
	for i, rarity in pairs( loot.Rarity ) do
		if GetRarityValue( rarity ) >= GetRarityValue( baseRarity ) then
			return true
		end
	end
	return false
end

function CreateLoot( args )
	local lootPoint = args.SpawnPoint or SelectLootSpawnPoint(CurrentRun.CurrentRoom)
	if lootPoint == nil then
		DebugAssert({ Text = "GiveLoot: trying to give loot but there are no eligible LootPoint objects in room." })
	end
	local lootData = args.LootData or LootData[args.Name]
	local loot = DeepCopyTable( lootData )
	local lootId = SpawnObstacle({ Name = lootData.Name, DestinationId = lootPoint, Group = "Standing", OffsetX = args.OffsetX, OffsetY = args.OffsetY })
	loot.ObjectId = lootId
	loot.BlockExitText = "ExitBlockedByBoon"
	loot.BoughtFromShop = args.BoughtFromShop
	if IsRarityForcedCommon( args.Name ) then
		loot.RarityChances = {}
	else
		RandomSynchronize()
		loot.RarityChances = GetRarityChances( args.Name )
		UseHeroTraitsWithValue("RarityBonus")
	end

	SetTraitsOnLoot( loot )

	AddToGroup({ Id = lootId, Name = "Loot" })
	loot.MenuNotify = UIData.BoonMenuId
	if not args.DoesNotBlockExit then
		ActivatedObjects[lootId] = loot
	end
	LootObjects[lootId] = loot

	local lootId = loot.ObjectId
	AttachLua({ Id = lootId, Table = loot })
	SetColor({ Id = lootId, Color = loot.LootColor, Duration = 0 })
	if not args.SuppressSpawnSounds then
		thread( PlayRandomEligibleVoiceLines, { loot.OnSpawnVoiceLines, GlobalVoiceLines.LootGrantedVoiceLines } )
		PlaySound({ Name = loot.SpawnSound or "/Leftovers/SFX/AnnouncementPing4", Id = lootId })
	end

	if args.Cost ~= nil and args.Cost > 0 then
		loot.Cost = args.Cost
		UpdateCostText( loot )
	end
	return loot
end

function SelectLootSpawnPoint(currentRoom)
	if currentRoom.SpawnPoints.Loot == nil or IsEmpty(currentRoom.SpawnPoints.Loot) then
		currentRoom.SpawnPoints.Loot = GetIdsByType({ Name = "LootPoint" })
	end

	if currentRoom.SpawnPoints.Loot == nil or IsEmpty(currentRoom.SpawnPoints.Loot) then
		return SelectRoomRewardSpawnPoint( currentRoom )
	end

	return RemoveRandomValue(currentRoom.SpawnPoints.Loot)
end

function SelectRoomRewardSpawnPoint( currentRoom )
	if currentRoom.SpawnRewardOnId then
		return currentRoom.SpawnRewardOnId
	end

	local spawnPointId = GetClosest({ Id = CurrentRun.Hero.ObjectId, DestinationNames = "SpawnPoints" })
	if spawnPointId <= 0 then
		if currentRoom.SpawnPoints.Loot == nil or IsEmpty(currentRoom.SpawnPoints.Loot) then
			currentRoom.SpawnPoints.Loot = GetIdsByType({ Name = "LootPoint" })
		end
		spawnPointId = RemoveRandomValue(currentRoom.SpawnPoints.Loot) or -1
	end
	DebugAssert({ Condition = spawnPointId > 0, Text = "No spawn point found for RoomReward!" })
	return spawnPointId
end

function CheckMoneyDrop( currentRun, currentRoom, enemy, moneyDropData )

	if enemy == nil or moneyDropData == nil then
		return
	end

	if enemy.CharacterInteraction ~= nil or enemy.CharacterInteractions ~= nil then
		return
	end

	if moneyDropData.Chance == nil or not RandomChance( moneyDropData.Chance ) then
		return
	end

	local moneyMultiplier = GetTotalHeroTraitValue( "MoneyMultiplier", { IsMultiplier = true } )
	for key, upgradeName in pairs( CurrentRun.EnemyUpgrades ) do
		upgradeData = EnemyUpgradeData[upgradeName]
		if upgradeData.MoneyMultiplierDelta then
			moneyMultiplier = moneyMultiplier + (upgradeData.MoneyMultiplier - 1)
		end
	end

	local currentEncounter = currentRoom.Encounter
	if currentEncounter ~= nil and currentEncounter.MoneyDropStore and not moneyDropData.IgnoreRoomMoneyStore then
		if moneyDropData.MinParcels and moneyDropData.MaxParcels then
			local numDrops = RandomInt( moneyDropData.MinParcels, moneyDropData.MaxParcels )
			while( currentEncounter.MoneyDropStore > 0 and numDrops > 0 ) do
				local amount = RandomInt( moneyDropData.MinValue, moneyDropData.MaxValue ) or 1
				amount = amount * moneyMultiplier
				amount = round( amount )
				if amount <= 0 then
					amount = 1
				end
				DropMoney( amount, { LocationId = enemy.ObjectId, Radius = moneyDropData.Radius, Source = enemy.Name } )
				numDrops = numDrops - amount
				currentEncounter.MoneyDropStore = currentEncounter.MoneyDropStore - amount
				--DebugPrint({ Text = "Money Store: "..tostring( currentEncounter.MoneyDropStore ) })
				if currentEncounter.MoneyDropStore <= 0 then
					DebugPrint({ Text = "Money Store Maxed!" })
				end
			end
		end
	else
		local numDropParcels = RandomInt( moneyDropData.MinParcels, moneyDropData.MaxParcels )
		for index = 1, numDropParcels, 1 do

			local amount = RandomInt( moneyDropData.MinValue, moneyDropData.MaxValue ) or 1
			amount = amount * moneyMultiplier
			amount = round( amount )

			DropMoney( amount, { LocationId = enemy.ObjectId, Radius = moneyDropData.Radius, Source = enemy.Name } )
			--DebugPrint({ Text = "Money Other: "..tostring( amount ) })
		end
	end

end

function CheckMetaPointDrop( currentEncounter, enemy )
	if currentEncounter and currentEncounter.MetaPointStore and currentEncounter.MetaPointStore > 0 then
		local numDrops = 0
		local traitBonusDrops = 0
		local metaPointDropData = enemy.MetaPointDropOnDeath
		if metaPointDropData ~= nil and RandomChance(metaPointDropData.Chance) then
			if metaPointDropData.MinParcels and metaPointDropData.MaxParcels then
				numDrops = RandomInt( metaPointDropData.MinParcels, metaPointDropData.MaxParcels )
			end
			if ( currentEncounter.MetaPointStore - numDrops >= 1 ) and RandomChance( GetTotalHeroTraitValue("BonusMetaPointDropOnKillChance") ) then
				traitBonusDrops = traitBonusDrops + 1
				numDrops = numDrops + 1
			end
		end

		while(currentEncounter.MetaPointStore > 0 and numDrops > 0 ) do
			local amountDropped = 1
			DropMetaPoints({ Amount = amountDropped, TargetId = enemy.ObjectId } )
			numDrops = numDrops - amountDropped
			currentEncounter.MetaPointStore = currentEncounter.MetaPointStore - 1
		end

		if traitBonusDrops > 0 then
			thread( InCombatText, CurrentRun.Hero.ObjectId, "BonusCombatMetapoint" )
		end
	end
end

function DropMetaPoints( args )
	if args == nil then
		args = {}
	end
	local amount = args.Amount or 1
	local targetId = args.TargetId or CurrentRun.Hero.ObjectId

	local consumableId = SpawnObstacle({ Name = "MinorMetaPointDrop", DestinationId = targetId, Group = "Standing" })
	local consumable = CreateConsumableItem( consumableId, "MinorMetaPointDrop" )
	ApplyUpwardForce({ Id = consumableId, Speed = args.UpwardSpeed or RandomFloat( 500, 700 ) })

	local speed = args.Speed or RandomFloat( 75, 560 )
	if args.MinSpeed and args.MaxSpeed then
		speed = RandomFloat( args.MinSpeed, args.MaxSpeed )
	end
	ApplyForce({ Id = consumableId, Speed = speed, Angle = args.Angle or RandomFloat( 0, 360 ), SelfApplied = true })
	consumable.AddMetaPoints = amount
end

function CheckAmmoDrop( currentRun, targetId, ammoDropData, numDrops )
	if ammoDropData == nil then
		return
	end

	if ammoDropData.Count == nil or ammoDropData.Count <= 0 then
		return
	end

	if ammoDropData.Chance ~= nil and not RandomChance( ammoDropData.Chance ) then
		return
	end

	if ammoDropData.LocationX ~= nil then
		targetId = nil
	end

	if numDrops == nil then
		numDrops = ammoDropData.Count
	end

	local consumableName = "AmmoPack"
	for i = 1, numDrops do
		local consumableId = SpawnObstacle({ Name = consumableName, DestinationId = targetId, LocationX = ammoDropData.LocationX, LocationY = ammoDropData.LocationY, Group = "Standing" })
		local consumable = CreateConsumableItem( consumableId, consumableName )
		consumable.AddAmmo = 1
		ApplyUpwardForce({ Id = consumableId, Speed = RandomFloat( ammoDropData.UpwardForceMin or 500, ammoDropData.UpwardForceMax or 700 ) })
		if ammoDropData.ForceMax ~= nil then
			ApplyForce({ Id = consumableId, Speed = RandomFloat( ammoDropData.ForceMin, ammoDropData.ForceMax ), Angle = ammoDropData.Angle or RandomFloat( 0, 360 ), SelfApplied = true })
		end
		ammoDropData.Count = ammoDropData.Count - 1
		thread( EscalateMagnetism, consumable )
	end
end

function EscalateMagnetism( consumable )

	if consumable.MagnetismEscalateDelay == nil then
		return
	end

	wait( consumable.MagnetismEscalateDelay, RoomThreadName )
	SetObstacleProperty({ Property = "Magnetism", Value = consumable.MagnetismEscalateAmount, DestinationId = consumable.ObjectId })

end

function RecordObjectState( room, id, property, value )
	if room.ObjectStates == nil then
		room.ObjectStates = {}
	end
	if room.ObjectStates[id] == nil then
		room.ObjectStates[id] = {}
	end
	room.ObjectStates[id][property] = value
end

function RestoreObjectStates( room )

	if room.ObjectStates == nil then
		return
	end

	for id, objectState in pairs( room.ObjectStates ) do

		local unit = ActiveEnemies[id]
		if unit ~= nil then
			for property, value in pairs( objectState ) do
				unit[property] = value
			end
		end

		if objectState.Animation ~= nil then
			SetAnimation({ DestinationId = id, Name = objectState.Animation })
		end
		if objectState.FlipHorizontal then
			FlipHorizontal({ Id = id })
		end
		if objectState.Location ~= nil then
			Teleport({ Id = id, OffsetX = objectState.Location.X, OffsetY = objectState.Location.Y })
		end
		if objectState.Angle ~= nil then
			SetGoalAngle({ Id = id, Angle = objectState.Angle, CompleteAngle = true })
		end

		if objectState.Destroyed then
			SetThingProperty({ DestinationId = id, Property = "SuppressSounds", Value = true, DataValue = false })
			Destroy({ Id = id })
		else
			if objectState.Health ~= nil then
				SetLifeProperty({ Property = "Health", Value = objectState.Health, DestinationId = id, DataValue = false })
			end
			if objectState.SwapData then
				local newData = ObstacleData[objectState.SwapData]
				local newObject = DeepCopyTable( newData )
				newObject.ObjectId = id
				AttachLua({ Id = id, Table = newObject })
				if newObject.SpawnPropertyChanges ~= nil then
					ApplyUnitPropertyChanges( newObject, newObject.SpawnPropertyChanges, true )
				end
			end
		end

	end

end

function RandomizeBreakables( currentRoom )
	local breakableIds = GetIds({ Name = "Breakables" })
	for k, id in pairs( breakableIds ) do
		local breakableName = GetRandomValue(currentRoom.BreakableOptions)
		SetAnimation({ DestinationId = id, Name = breakableName })
		RecordObjectState( currentRoom, id, "Animation", breakableName )
		if CoinFlip() then
			FlipHorizontal({ Id = id })
			RecordObjectState( currentRoom, id, "FlipHorizontal", true )
		end
	end
end

function HandleBreakableSwap( currentRoom )
	local roomBreakableData = currentRoom.BreakableValueOptions
	local legalBreakables = FindAllSwappableBreakables()
	local highValueLimit = roomBreakableData.MaxHighValueBreakables or 1
	if IsEmpty( legalBreakables ) then
		return
	end
	if TableLength( legalBreakables ) < highValueLimit then
		highValueLimit = TableLength( legalBreakables )
	end
	for index = 0, highValueLimit, 1 do
		local breakableData = RemoveRandomValue( legalBreakables )
		if breakableData == nil then
			return
		end
		local valueOptions = breakableData.ValueOptions
		for k, swapOption in ipairs( valueOptions ) do
			if RandomChance( swapOption.Chance ) then
				SetAnimation({ DestinationId = breakableData.ObjectId, Name = swapOption.Animation })
				RecordObjectState( currentRoom, breakableData.ObjectId, "Animation", swapOption.Animation )
				breakableData.MoneyDropOnDeath = swapOption.MoneyDropOnDeath
				RecordObjectState( currentRoom, breakableData.ObjectId, "MoneyDropOnDeath", breakableData.MoneyDropOnDeath )
				DebugPrint({ Text = "HandleBreakableSwap: an up-valued breakable has spawned somewhere in this room." })
				if swapOption.Chance <= 0.01 then
					DebugPrint({ Text = "HandleBreakableSwap: a rare breakable has spawned somewhere in this room." })
				end
				break
			end
		end
	end
end

function FindAllSwappableBreakables()
	local legalBreakables = { }
	for id, enemy in pairs( ActiveEnemies ) do
		if enemy.ValueOptions ~= nil then
			legalBreakables[id] = enemy
		end
	end
	return legalBreakables
end

function CheckTreasureImpSpawn(currentRun, currentRoom)
	local ammoIds = GetIdsByType({ Name = "AmmoPack" })
	local ammoCount = TableLength(ammoIds)
	local ammoCountRequirement = EnemyData.TreasureImp.AmmoCountRequirement or 3

	if not IsGameStateEligible(currentRun, EnemyData.TreasureImp) then
		return
	end

	if ammoCount < ammoCountRequirement then
		return
	end

	if currentRoom.SpawnedTreasureImp then
		return
	end

	if currentRoom.BlockTreasureImps then
		return
	end

	local spawnChance = EnemyData.TreasureImp.SpawnChanceOnAmmoDrop or 0.5

	-- Spawn Treasure Imp
	local newUnit = DeepCopyTable( EnemyData.TreasureImp )
	local spawnPointIds = GetIds({Name = "SpawnPoints"})
	local spawnPointId = GetClosest({ Id = CurrentRun.Hero.ObjectId, DestinationIds = spawnPointIds, Distance = 1000 })
	if spawnPointId ~= nil then
		newUnit.ObjectId = SpawnUnit({ Name = "TreasureImp", Group = "Standing", DestinationId = spawnPointId })
		SetupEnemyObject( newUnit, CurrentRun)
		currentRoom.SpawnedTreasureImp = true
		thread( InCombatText, newUnit.ObjectId, "TreasureImpEngage", 4 )
	end
end

function CalculateChallengeMoneyDrop( currentRoom, challengeEncounter )
	local moneyDropData = challengeEncounter.MoneyDropData
	local runDepth = GetRunDepth( CurrentRun )
	local baseValue = moneyDropData.BaseValue + runDepth
	local amountVariance = RandomFloat(0.8, 1.2)
	local amount = baseValue * amountVariance

	if moneyDropData.ValueMultiplier then
		amount = amount * moneyDropData.ValueMultiplier
	end
	amount = round(amount)
	return amount
end

MoneyObjects = { }
function DropMoney( amount, args )
	if amount == nil then
		return
	end
	if args.LocationId == nil then
		args.LocationId = CurrentRun.Hero.ObjectId
	end
	args.Radius = args.Radius or 25
	local offset = CalcOffset( RandomFloat( 0, 360 ), args.Radius )
	if args.Offset ~= nil then
		offset.X = offset.X + args.Offset.X
		offset.Y = offset.Y + args.Offset.Y
	end
	local moneySize = "MoneySmall"
	if amount < 10 then
		moneySize = "MoneySmall"
	elseif amount < 25 then
		moneySize = "MoneyMedium"
	else
		moneySize = "MoneyLarge"
	end
	local moneyDropId = SpawnObstacle({ Name = moneySize, DestinationId = args.LocationId, OffsetX = offset.X, OffsetY = offset.Y, Group = "Standing", TriggerOnSpawn = false, })
	MoneyObjects[moneyDropId] = { Amount = amount, Source = args.Source }
	PlaySound({ Name = "/Leftovers/Menu Sounds/CoinFlash", Id = moneyDropId })
end

OnUsed{ "Money MoneySmall MoneyMedium MoneyLarge",
	function( triggerArgs )
		if MoneyObjects[triggerArgs.triggeredById] == nil then
			DebugAssert({ Condition = false, "Picked up money with no source!" })
		end
		local money = MoneyObjects[triggerArgs.triggeredById]
		AddMoney( money.Amount, money.Source )
		MoneyObjects[triggerArgs.triggeredById] = nil
	end
}

function SpendMoney( amount, source )

	if amount == nil or amount <= 0 then
		return
	end

	CurrentRun.Money = CurrentRun.Money - amount
	CurrentRun.MoneySpent = CurrentRun.MoneySpent + amount

	CurrentRun.MoneyRecord[source] = (CurrentRun.MoneyRecord[source] or 0) - amount

	thread( UpdateMoneyUI, CurrentRun.Money )

end

function ZeroSuperMeter()
	CurrentRun.Hero.SuperMeter = 0
end

function ZeroMoney()
	CurrentRun.Money = 0
	thread( UpdateMoneyUI, CurrentRun.Money )
end

function ClearUpgrades()
	CurrentRun.Hero.Traits = {}
	CurrentRun.Hero.OnFireWeapons = {}
	CurrentRun.Hero.OnSlamWeapons = {}
	CurrentRun.Hero.OnDamageWeapons = {}
	CurrentRun.Hero.OnKillWeapons = {}
end

function AddMoney( amount, source )
	if amount == nil or amount <= 0 then
		return
	end
	if CurrentRun.Money == nil then
		CurrentRun.Money = 0
	end
	PlaySound({ Name = "/SFX/GoldCoinPickup" })
	-- CreateAnimation({ Name = "AmbrosiaPickupFx", DestinationId = CurrentRun.Hero.ObjectId, Group = "Standing", OffsetY = -50 })
	CurrentRun.Money = CurrentRun.Money + amount
	CurrentRun.MoneyRecord[source] = (CurrentRun.MoneyRecord[source] or 0) + amount
	ShowMoneyUI()
	UpdateMoneyUI( CurrentRun.Money )
end


function CalculateMetaPointsForRoom( currentRun )

	local roomNum = GetRunDepth( currentRun )
	local output = roomNum + 1 -- this is to increase the meta points in the early rooms

	if output < 0 then
		output = 0
	end

	local metaPointRoomThreshold = currentRun.Hero.MetaPointRoomThreshold or 4
	if output >= metaPointRoomThreshold then
		local pointScalar = currentRun.Hero.MetaPointRoomScalar or 5
		output = metaPointRoomThreshold + math.ceil( (roomNum - metaPointRoomThreshold ) / pointScalar )
	end

	output = output + GetTotalHeroTraitValue("MetaPointBonus")

	return output
end

function AddMetaPoints( amount, silent, applyMultiplier )
	if amount == nil or amount <= 0 then
		return
	end
	if applyMultiplier == nil then
		applyMultiplier = true
	end

	if GameState.MetaPoints == nil then
		GameState.MetaPoints = 0
	end
	if applyMultiplier then
		GameState.MetaPoints = GameState.MetaPoints + round( amount * CalculateMetaPointMultiplier() )
	else
		GameState.MetaPoints = GameState.MetaPoints + amount
	end
	if not silent then
		MetaPointGainedPresentation( amount )
	end
	ShowMetaPointUI()
	UpdateMetaPointUI(GameState.MetaPoints)

	GameState.AccumulatedMetaPointsCache = GetTotalAccumulatedMetaPoints()

end

function AddGiftPoints( amount, source )
	if amount == nil or amount == 0 then
		return
	end

	if GameState.GiftPoints == nil then
		GameState.GiftPoints = 0
	end

	GameState.GiftPoints = GameState.GiftPoints + amount
	GiftPointRecord[source] = (GiftPointRecord[source] or 0) + amount
	if amount > 0 then
		ShowGiftPointUI()
		GiftPointGainedPresentation( amount )
	else
		GiftPointSpentPresentation( math.abs(amount) )
	end
	UpdateGiftPointUI()

end

function AddLockKeys( amount, source )
	if amount == nil or amount == 0 then
		return
	end

	GameState.LockKeys = GameState.LockKeys + amount
	LockKeyRecord[source] = (LockKeyRecord[source] or 0) + amount
	if amount > 0 then
		ShowLockKeyUI()
		LockKeyGainedPresentation( amount )
		thread( UpdateWeaponKits )
		GameState.LockKeysGained = GameState.LockKeysGained + amount
	else
		LockKeySpentPresentation( math.abs(amount) )
	end
	UpdateLockKeyUI()

end

function EndEncounterEffects( currentRun, currentRoom, currentEncounter )
	if currentEncounter ~= nil and currentEncounter == currentRoom.Encounter and currentEncounter.EncounterType ~= "NonCombat" then

		local heroHealth = GetLifeProperty({ Id = CurrentRun.Hero.ObjectId, Property = "Health" })
		local maxHealth = GetLifeProperty({ Id = CurrentRun.Hero.ObjectId, Property = "MaxHealth" })
		local roomHealFraction = GetTotalHeroTraitValue("CombatEncounterHeal")
		local encounterHealAmount = maxHealth * roomHealFraction


		local healthFloor = GetNumMetaUpgrades("HealthEncounterEndRegenMetaUpgrade") * MetaUpgradeData.HealthEncounterEndRegenMetaUpgrade.ChangeValue
		if (heroHealth + encounterHealAmount) < healthFloor then
			encounterHealAmount = healthFloor - heroHealth
		end

		RunLifeMethod({ Id = CurrentRun.Hero.ObjectId, Method = "Heal", Parameters = { encounterHealAmount, "EncounterHeal", false }})

		local traitsToRemove = {}
		for k, trait in pairs( currentRun.Hero.Traits ) do
			if trait.RemainingRooms ~= nil then
				if trait.HoldRemainingRooms ~= nil and trait.HoldRemainingRooms > 0 then
					trait.HoldRemainingRooms = trait.HoldRemainingRooms - 1
				else
					trait.RemainingRooms = trait.RemainingRooms - 1
					if trait.RemainingRooms <= 0 then
						table.insert( traitsToRemove, trait.Name )
					end
				end
				TraitUIUpdateText( trait )
			end
		end
		for k, traitName in pairs( traitsToRemove ) do
			RemoveTrait( currentRun.Hero, traitName )
		end

	end
end

function CheckRoomExitsReady( currentRoom )

	if CurrentRun.Hero.IsDead then
		return
	end

	if not IsEmpty( ActivatedObjects ) then
		return false
	end

	if not currentRoom.Encounter.Completed then
		return false
	end

	return true

end

function GetRemainingSpawns( currentRun, currentRoom, currentEncounter )

	if currentEncounter.Completed then
		return 0
	end

	if currentEncounter.CancelSpawnsOnKill ~= nil then
		if currentRoom.Kills ~= nil and currentRoom.Kills[currentEncounter.CancelSpawnsOnKill] ~= nil and currentRoom.Kills[currentEncounter.CancelSpawnsOnKill] >= 1 then
			return 0
		end
	end

	local remainingSpawns = 0
	if currentEncounter.Spawns ~= nil then
		for k, spawnInfo in pairs( currentEncounter.Spawns ) do
			if spawnInfo.RemainingSpawns == nil then
				-- Spawn totals have not been generated yet. Somewhat of an ambiguous case, unsure how to best handle yet.
				remainingSpawns = remainingSpawns + 1
			else
				remainingSpawns = remainingSpawns + spawnInfo.RemainingSpawns
			end
		end
	end
	return remainingSpawns

end

function GetNextSpawn( currentEncounter )

	local forcedSpawn = nil
	local remainingSpawnInfo = {}
	for k, spawnInfo in orderedPairs( currentEncounter.Spawns ) do
		if spawnInfo.InfiniteSpawns or spawnInfo.RemainingSpawns > 0 then
			local enemyData = EnemyData[spawnInfo.Name]
			if enemyData.GeneratorData ~= nil and enemyData.GeneratorData.MaxCount ~= nil then
				local enemyIds = GetIdsByType({ Name = enemyData.Name })
				local enemyCount = 0
				for k, enemyId in orderedPairs(enemyIds) do
					if IsAlive({ Id = enemyId }) then
						enemyCount = enemyCount + 1
					end
				end
				if enemyCount < enemyData.GeneratorData.MaxCount then
					table.insert( remainingSpawnInfo, spawnInfo )
				end
			else
				table.insert( remainingSpawnInfo, spawnInfo )
			end

			if spawnInfo.ForceFirst then
				forcedSpawn = spawnInfo
			end
		end
	end

	if forcedSpawn ~= nil then
		return forcedSpawn
	end

	local randomSpawnInfo = GetRandomValue( remainingSpawnInfo )
	return randomSpawnInfo

end

function SetupEnemyObject( newEnemy, currentRun, args )

	local currentRoom = currentRun.CurrentRoom
	local skipModifiers = newEnemy.SkipModifiers

	AddToGroup({ Id = newEnemy.ObjectId, Name = "EnemyTeam" })
	if newEnemy.Groups ~= nil then
		for k, groupName in pairs( newEnemy.Groups ) do
			AddToGroup({ Id = newEnemy.ObjectId, Name = groupName })
		end
	end

	newEnemy.WeaponHistory = newEnemy.WeaponHistory or {}

	if newEnemy.WeaponOptions ~= nil then
		newEnemy.WeaponName = GetRandomValue( newEnemy.WeaponOptions )
		EquipWeapon({ Name = newEnemy.WeaponName, DestinationId = newEnemy.ObjectId })
	end

	if not skipModifiers then
		ApplyEnemyModifiers( newEnemy, currentRun, args )
	end
	if newEnemy.AlwaysTraitor then
		SwitchAllegiance({ Id = newEnemy.ObjectId })
	end

	ApplyEnemyTraits( currentRun, newEnemy )

	if newEnemy.HealthBuffer ~= nil and newEnemy.HealthBuffer > 0 then
		DoEnemyHealthBuffered( newEnemy )
	end

	if args ~= nil and args.IgnoreAI then
		newEnemy.SkipAISetupOnActivate = true
	end

	if newEnemy.HealthBuffer ~= nil then
		SetLifeProperty({ Property = "UseHitFx", Value = false, DestinationId = newEnemy.ObjectId })
	end

	if newEnemy.SpeedMin ~= nil and newEnemy.SpeedMax ~= nil then
		newEnemy.MoveSpeed = RandomInt( newEnemy.SpeedMin, newEnemy.SpeedMax )
		SetUnitProperty({ Property = "Speed", Value = newEnemy.MoveSpeed, DestinationId = newEnemy.ObjectId })
	end

	if newEnemy.ScaleMin and newEnemy.ScaleMax then
		newEnemy.Scale = RandomFloat( newEnemy.ScaleMin, newEnemy.ScaleMax )
		SetScale({ Fraction = newEnemy.Scale, Id = newEnemy.ObjectId })
	end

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

	if newEnemy.RequiredKill then
		RequiredKillEnemies[newEnemy.ObjectId] = newEnemy
	end

	if newEnemy.MoneyDropOnDeath and newEnemy.MoneyDropOnDeath.ValuePerDifficulty and newEnemy.MoneyDropOnDeath.ValuePerDifficulty > 0 then
		if newEnemy.GeneratorData ~= nil then
			newEnemy.MoneyDropOnDeath.MinValue = newEnemy.MoneyDropOnDeath.ValuePerDifficulty * newEnemy.GeneratorData.DifficultyRating
			newEnemy.MoneyDropOnDeath.MaxValue = newEnemy.MoneyDropOnDeath.ValuePerDifficulty * newEnemy.GeneratorData.DifficultyRating * newEnemy.MoneyDropOnDeath.ValuePerDifficultyMaxValueVariance
		else
			newEnemy.MoneyDropOnDeath.MinValue = 1
			newEnemy.MoneyDropOnDeath.MaxValue = 1
		end
	end

	local backstabUpgrades = GetNumMetaUpgrades("BackstabMetaUpgrade")
	-- Metaupgrades are expressed as values of 1.05, 1.1, etc.
	local baseMetaUpgradeChangeValue = (MetaUpgradeData.BackstabMetaUpgrade.ChangeValue - 1)

	enemyVulnerability = 1.0 + ( backstabUpgrades * ( baseMetaUpgradeChangeValue ))
	collisionVulnerability = 1.0 * GetTotalHeroTraitValue("BonusCollisionVulnerability", { IsMultiplier = true })

	SetLifeProperty({ Property = "VulnerabilityDamageMultiplier", Value = enemyVulnerability, DestinationId = newEnemy.ObjectId, DataValue = false })
	SetLifeProperty({ Property = "CollisionDamageMultiplier", Value = collisionVulnerability, DestinationId = newEnemy.ObjectId, DataValue = false })

	if newEnemy.CharacterInteractions ~= nil then
		ActivatedObjects[newEnemy.ObjectId] = newEnemy
	end

	if newEnemy.DistanceTriggers ~= nil then
		for k, trigger in ipairs( newEnemy.DistanceTriggers ) do
			thread( CheckDistanceTrigger, trigger, newEnemy )
		end
	end

	ActiveEnemies[newEnemy.ObjectId] = newEnemy
	AttachLua({ Id = newEnemy.ObjectId, Table = newEnemy })

	SpawnRecord[newEnemy.Name] = (SpawnRecord[newEnemy.Name] or 0) + 1
	GameState.EnemySpawns[newEnemy.Name] = (GameState.EnemySpawns[newEnemy.Name] or 0) + 1
	thread( PlayVoiceLines, newEnemy.OnSpawnVoiceLines, nil, newEnemy )

	if args ~= nil and args.PreLoadBinks then
		LoadEnemyBinks( newEnemy )
	end

end

function LoadEnemyBinks( enemy )

	if enemy.Binks ~= nil then
		PreLoadBinks({ Names = enemy.Binks })
	end
	if enemy.OtherEnemyBinks ~= nil then
		for k, otherEnemyName in pairs( enemy.OtherEnemyBinks ) do
			local enemyData = EnemyData[otherEnemyName]
			if enemyData ~= nil then
				LoadEnemyBinks( enemyData )
			end
		end
	end

end

function CreateTethers( newEnemy )

	if newEnemy == nil or newEnemy.Tethers == nil or newEnemy.TetherIds ~= nil then
		return
	end

	newEnemy.TetherIds = {}
	local prevTetherId = newEnemy.ObjectId
	for k, tether in ipairs( newEnemy.Tethers ) do
		local count = tether.Count or 1
		for i = 1, count do
			local offsetX = nil
			local offsetY = nil
			if tether.SpawnRadius ~= nil then
				offsetX = RandomFloat( -tether.SpawnRadius, tether.SpawnRadius )
				offsetY = RandomFloat( -tether.SpawnRadius, tether.SpawnRadius )
			end
			local tetherId = SpawnObstacle({ Name = tether.Name, DestinationId = newEnemy.ObjectId, Group = tether.GroupName or "Standing", OffsetX = offsetX, offsetY = offsetY })
			SetAlpha({ Id = tetherId, Fraction = 0 })
			SetAlpha({ Id = tetherId, Fraction = 1.0, Duration = 0.3 })
			if tether.Elasticity ~= nil then
				Attach({ Id = tetherId, DestinationId = newEnemy.ObjectId, TetherDistance = tether.Distance, TetherElasticity = tether.Elasticity })
			else
				Attach({ Id = prevTetherId, DestinationId = tetherId, TetherDistance = tether.Distance, TetherRetractSpeed = tether.RetractSpeed, TetherTrackZRatio = tether.TrackZRatio })
			end
			table.insert( newEnemy.TetherIds, tetherId )
			if newEnemy.EliteIcon or ( newEnemy.HealthBuffer ~= nil and newEnemy.HealthBuffer > 0 ) then
				newEnemy.Outline.Id = tetherId
				AddOutline( newEnemy.Outline )
			end
			prevTetherId = tetherId
		end
	end

end

OnActivationFinished{
	function( triggerArgs )
		local unit = triggerArgs.TriggeredByTable
		if unit ~= nil and IsAlive({ Id = unit.ObjectId }) then
			if not unit.SkipAISetupOnActivate then
				SetupAI( CurrentRun, unit )
			end
			CreateLevelDisplay( unit, CurrentRun )
			CreateTethers( unit )
		end
	end
}

function ApplyEnemyModifiers(newEnemy, currentRun, args )
	newEnemy.PoweredUp = false
	if CreatePoweredUpEnemy( newEnemy, currentRun, currentRun.CurrentRoom ) then
		newEnemy.PoweredUp = true
		--[[
		if newEnemy.MoneyDropOnDeath ~= nil then
			newEnemy.MoneyDropOnDeath.Chance = 1
			if newEnemy.MoneyDropOnDeath.MinParcels ~= nil then
				newEnemy.MoneyDropOnDeath.MinParcels = round(newEnemy.MoneyDropOnDeath.MinParcels * 3)
			end
			if newEnemy.MoneyDropOnDeath.MaxParcels ~= nil then
				newEnemy.MoneyDropOnDeath.MaxParcels = round(newEnemy.MoneyDropOnDeath.MaxParcels * 3)
			end
			if newEnemy.MoneyDropOnDeath.ValueMultiplier ~= nil then
				newEnemy.MoneyDropOnDeath.ValueMultiplier = round(newEnemy.MoneyDropOnDeath.ValueMultiplier * 0.5)
			end
		else


		end
		]]
	end

	EquipSpecialWeapons( newEnemy, newEnemy )
	for k, enemyUpgradeName in pairs( CurrentRun.EnemyUpgrades ) do
		local upgradeData = EnemyUpgradeData[enemyUpgradeName]
		if ( newEnemy.PoweredUp and upgradeData.LieutenantsOnly ) or not upgradeData.LieutenantsOnly then
			if upgradeData.AddSpecialWeapons then
				EquipSpecialWeapons( newEnemy, upgradeData )
			end
			if upgradeData.AddEnemyOnDeathWeapons then
				AddEnemyOnDeathWeapons( newEnemy, upgradeData.AddEnemyOnDeathWeapons )
			end
			ApplyUnitPropertyChanges( newEnemy, upgradeData.PropertyChanges, true )
		end
	end

	-- for enemy on spawn traits
	for i, traitData in pairs( GetHeroTraitValues("AddOnEnemySpawnWeapon")) do
		if traitData.AffectChance == nil or RandomChance(traitData.AffectChance) then
			FireWeaponFromUnit({ Weapon = traitData.Weapon, Id = currentRun.Hero.ObjectId, DestinationId = newEnemy.ObjectId, AutoEquip = true })
		end
	end
end

function SetupAI( currentRun, enemy )

	if enemy.GroupAI ~= nil then
		if ActiveGroupAIs[enemy.GroupAI] == nil then
			ActiveGroupAIs[enemy.GroupAI] = {}
		end
		table.insert( ActiveGroupAIs[enemy.GroupAI], enemy )

		-- Start the thread for the first one found
		if #ActiveGroupAIs[enemy.GroupAI] == 1 then
			local groupAIFunction = _G[enemy.GroupAI]
			thread( groupAIFunction, ActiveGroupAIs[enemy.GroupAI], currentRun )
		end

		return
	end

	if enemy.AIStages ~= nil then
		enemy.AIThreadName = "EnemyAIThread"..enemy.ObjectId
		thread( StagedAI, enemy, currentRun )
		return
	end

	local aiBehavior = PickEnemyAI( currentRun, enemy )
	if aiBehavior ~= nil then
		enemy.AIThreadName = "EnemyAIThread"..enemy.ObjectId
		thread( SetAI, aiBehavior, enemy, currentRun )
	end

end

function CheckAvailableTextLines( source, args )

	if source.InteractTextLineSets == nil then
		return
	end

	if source.NextInteractLines == nil then
		local interactLines = GetRandomEligibleTextLines( source, source.InteractTextLineSets, args )
		if interactLines == "UseableOffSource" then
			-- Queue nothing
		elseif interactLines ~= nil then
			SetNextInteractLines( source, interactLines )
		else
			local repeatableLines = GetRandomEligibleTextLines( source, source.RepeatableTextLineSets, args )
			if repeatableLines == "UseableOffSource" then
				-- Queue nothing
			elseif repeatableLines ~= nil then
				SetNextInteractLines( source, repeatableLines )
			end
		end
	else
		if source.NextInteractLines.StatusAnimation then
			PlayStatusAnimation( source, source.NextInteractLines.StatusAnimation )
		end
	end
end

function SetAvailableUseText( source )
	local canGift = GetTextLinesUseableStatus( source, source.GiftTextLineSets ) and CanReceiveGift( source ) and GameState.GiftPoints > 0
	if source.NextInteractLines ~= nil or canGift then
		UseableOn({ Id = source.ObjectId })
		RefreshUseButton( source.ObjectId, source )
	else
		UseableOff({ Id = source.ObjectId })
	end
end

function SetNextInteractLines( source, textLines )
	if textLines == nil then
		return
	end

	source.NextInteractLines = textLines

	if source.NextInteractLines.UseText ~= nil then
		source.UseText = source.NextInteractLines.UseText
	end

	if textLines.TeleportToId ~= nil then
		Teleport({ Id = source.ObjectId, DestinationId = textLines.TeleportToId, OffsetX = textLines.TeleportOffsetX, OffsetY = textLines.TeleportOffsetY, })
	end
	if textLines.AngleTowardTargetId ~= nil then
		AngleTowardTarget({ Id = source.ObjectId, DestinationId = textLines.AngleTowardTargetId })
	end
	if not CurrentRun.NPCInteractions[source.Name] then
		-- Only do first conversation this run -- should be data option
		if textLines.OnQueuedFunctionName ~= nil then
			local onQueuedFunction = _G[textLines.OnQueuedFunctionName]
			onQueuedFunction( source, textLines.OnQueuedFunctionArgs )
		end
		if textLines.StatusAnimation then
			PlayStatusAnimation( source, textLines.StatusAnimation )
		end
	end

end

function CheckConversations()
	-- Check partner conversations first
	local sortedUnits = CollapseTableOrdered( ActiveEnemies )
	for id, unit in ipairs( sortedUnits ) do
		CheckAvailableTextLines( unit, { RequirePartner = true } )
		if CheckPartnerConversations( unit ) then
			break
		end
	end
	-- Then normal conversations
	for id, unit in ipairs( sortedUnits ) do
		CheckAvailableTextLines( unit, { RequireNoPartner = true } )
		SetAvailableUseText( unit )
	end
end

function CheckPartnerConversations( unit )

	if unit.NextInteractLines == nil then
		return false
	end

	for partnerId, partnerUnit in pairs( ActiveEnemies ) do
		if partnerUnit.Name == unit.NextInteractLines.Partner then
			for partnerTextLinesName, partnerTextLines in pairs( partnerUnit.InteractTextLineSets ) do
				-- Partner conversation overrides any other conversation chosen
				if partnerTextLinesName == unit.NextInteractLines.Name then
					SetNextInteractLines( partnerUnit, partnerTextLines )
					if unit.NextInteractLines.UseText ~= nil then
						partnerUnit.UseText = unit.NextInteractLines.UseText
					end
					if unit.NextInteractLines.BlockDistanceTriggers ~= nil then
						partnerUnit.NextInteractLines.BlockDistanceTriggers = unit.NextInteractLines.BlockDistanceTriggers
					end
					partnerUnit.CanReceiveGift = false
					unit.CanReceiveGift = false
					return true
				end
			end
		end
	end

	return false

end

function GetRandomEligibleTextLines( source, textLineSets, args )

	if textLineSets == nil then
		return nil
	end

	local useable = true
	local priorityTextLines = {}
	local availableTextLines = {}
	for textLineSetName, textLineSet in pairs( textLineSets ) do

		if CurrentRun.TextLinesRecord[textLineSet.Name] then
			-- Conversation completed
			if textLineSet.UseableOffSource then
				return "UseableOffSource"
			end
		elseif IsTextLineEligible( CurrentRun, textLineSet, nil, nil, args ) then
			-- Conversation available
			table.insert( availableTextLines, textLineSet )
			if textLineSet.Priority then
				table.insert( priorityTextLines, textLineSet )
			end
		end

	end

	if not useable then
		return nil
	end

	if not IsEmpty( priorityTextLines ) then
		return GetRandomValue( priorityTextLines )
	end

	return GetRandomValue( availableTextLines )

end

function GetTextLinesUseableStatus( source, textLineSets )
	if textLineSets == nil then
		return false
	end

	local useable = true
	local conversationAvailable = false
	for k, textLineSet in pairs( textLineSets ) do
		if CurrentRun.TextLinesRecord[textLineSet.Name] then
			-- Conversation completed
			if textLineSet.UseableOffSource then
				useable = false
			end
		elseif IsTextLineEligible( CurrentRun, textLineSet ) then
			-- Conversation available
			conversationAvailable = true
		end
	end
	return conversationAvailable and useable
end

function CalcTotalSpawns( currentRun, currentRoom, currentEncounter, spawnInfo )

	if spawnInfo.InfiniteSpawns then
		return 1
	end

	if spawnInfo.TotalCount == nil and (spawnInfo.CountMin == nil or spawnInfo.CountMax == nil) then
		return 0
	end

	local totalSpawns = spawnInfo.TotalCount or RandomInt( spawnInfo.CountMin, spawnInfo.CountMax )
	if currentEncounter.EnemyCountDepthRamp ~= nil then
		totalSpawns = totalSpawns * ( 1.0 + ( (GetRunDepth( currentRun ) - 1) * currentEncounter.EnemyCountDepthRamp ) )
	end
	if currentEncounter.EnemyCountRunRamp ~= nil then
		totalSpawns = totalSpawns * ( 1.0 + ( GetCompletedRuns() * currentEncounter.EnemyCountRunRamp ) )
	end

	totalSpawns = totalSpawns * GetTotalHeroTraitValue("SpawnMultiplier", { IsMultiplier = true })

	return totalSpawns

end

function PickEnemyAI( currentRun, newEnemy )
	local aiOption = nil

	-- Use the room's individual overrides
	if currentRun.CurrentRoom.AIOverride ~= nil then
		aiOption = currentRun.CurrentRoom.AIOverride[newEnemy.Name]
	end

	-- Otherwise, use the room's full override
	if aiOption == nil and currentRun.CurrentRoom.AIFullOverrideName ~= nil and newEnemy.AIOptions ~= nil then
		aiOption = _G[currentRun.CurrentRoom.AIFullOverrideName]
	end

	-- Otherwise use the encounter's overrides
	if aiOption == nil and currentRun.CurrentRoom.Encounter ~= nil and currentRun.CurrentRoom.Encounter.Spawns ~= nil then
		if currentRun.CurrentRoom.Encounter.Spawns[newEnemy.Name] ~= nil then
			aiOption = currentRun.CurrentRoom.Encounter.Spawns[newEnemy.Name].AIOverride
		end
	end

	-- Otherwise pick from the enemy's available AI
	if aiOption == nil then
		aiOption = GetRandomValue( newEnemy.AIOptions )
	end

	return aiOption
end

function UnlockRoomExits()

	if IsEmpty( OfferedExitDoors ) then
		return
	end

	if CurrentRun.CurrentRoom.ExitsUnlocked then
		return
	end
	CurrentRun.CurrentRoom.ExitsUnlocked = true

	wait(0.9) -- Must wait for all money pickups to complete

	local heroLocation = GetLocation({ Id = CurrentRun.Hero.ObjectId })
	RecordObjectState( CurrentRun.CurrentRoom, CurrentRun.Hero.ObjectId, "Location", heroLocation )
	local heroAngle = GetAngle({ Id = CurrentRun.Hero.ObjectId })
	RecordObjectState( CurrentRun.CurrentRoom, CurrentRun.Hero.ObjectId, "Angle", heroAngle )
	local health = GetLifeProperty({ Id = CurrentRun.Hero.ObjectId, Property = "Health" })
	RecordObjectState( CurrentRun.CurrentRoom, CurrentRun.Hero.ObjectId, "Health", health )

	if CurrentRun.CurrentRoom.Encounter ~= nil and CurrentRun.CurrentRoom.Encounter.EncounterType ~= "NonCombat" then
		CurrentRun.CurrentRoom.CheckpointInvalidated = false
		SetConfigOption({ Name = "ValidCheckpoint", Value = true })
		SaveProfile({ ShowSaveSpinner = true })
		SaveCheckpoint({ SaveName = "_Temp", DevSaveName = CreateDevSaveName( CurrentRun, { PostReward = true } ) })
	end

	wait(0.02)

	DoUnlockRoomExits()

end

function DoUnlockRoomExits()

	-- Synchronize the RNG to its initial state. Makes room reward choices deterministic on save/load
	RandomSynchronize()

	local rewardsChosen = {}
	local rewardStoreName = nil

	local numRewardsNeeded = 0
	for index, door in pairs( OfferedExitDoors ) do
		if door.Room == nil then
			numRewardsNeeded = numRewardsNeeded + 1
		end
	end
	--DebugPrint({ Text = "numRewardsNeeded = "..numRewardsNeeded })

	local metaProgressChance = CurrentRun.Hero.TargetMetaRewardsRatio
	local currentMetaProgressRatio = CalcMetaProgressRatio( CurrentRun )
	if currentMetaProgressRatio ~= nil then
		metaProgressChance = metaProgressChance + (CurrentRun.Hero.TargetMetaRewardsAdjustSpeed * (CurrentRun.Hero.TargetMetaRewardsRatio - currentMetaProgressRatio))
	end
	DebugPrint({ Text = "metaProgressChance = "..metaProgressChance })
	if numRewardsNeeded <= 2 and RandomChance( metaProgressChance ) then
		rewardStoreName = "MetaProgress"
	else
		rewardStoreName = "RunProgress"
	end
	DebugPrint({ Text = "rewardStoreName = "..rewardStoreName })

	local exitDoorsIPairs = CollapseTable( OfferedExitDoors )
	for index, door in ipairs( exitDoorsIPairs ) do
		if door.Room == nil then
			local roomForDoor = nil
			if not IsEmpty( CurrentRun.RoomsAhead ) and ForceNextRoom == nil then
				roomForDoor = RemoveFirstIndexValue( CurrentRun.RoomsAhead )
			else
				local roomForDoorData = ChooseNextRoomData( CurrentRun, {} )
				roomForDoor = CreateRoom( roomForDoorData, { SkipChooseReward = true, SkipChooseEncounter = true, })
			end

			if roomForDoor.ForcedRewardStore ~= nil then
				rewardStoreName = roomForDoor.ForcedRewardStore
			end
			roomForDoor.NeedsReward = true
			door.Room = roomForDoor
		end
	end

	for index, door in ipairs( exitDoorsIPairs ) do

		local room = door.Room
		if room ~= nil and room.NeedsReward then

			room.RewardStoreName = rewardStoreName
			room.ChosenRewardType = ChooseRoomReward( CurrentRun, room, rewardStoreName, rewardsChosen )
			SetupRoomReward( CurrentRun, room, rewardsChosen )
			table.insert( rewardsChosen, { RewardType = room.ChosenRewardType, ForceLootName = room.ForceLootName })
			room.NeedsReward = false

			AssignRoomToExitDoor( door, room )

		end

		CreateDoorRewardPreview( door )
		thread( ExitDoorUnlockedPresentation, door )
		door.ReadyToUse = true

	end

	if CurrentRun.CurrentRoom.ChallengeSwitch ~= nil then
		CurrentRun.CurrentRoom.ChallengeSwitch.ReadyToUse = true
		CurrentRun.CurrentRoom.ChallengeSwitch.UseText = CurrentRun.CurrentRoom.ChallengeSwitch.ChallengeAvailableUseText
		SetAnimation({ Name = "ChallengeSwitchUnlocked", DestinationId = CurrentRun.CurrentRoom.ChallengeSwitch.ObjectId })
		PlaySound({ Name = "/SFX/WeaponUnlock", Id = CurrentRun.CurrentRoom.ChallengeSwitch.ObjectId })
	end
	if CurrentRun.CurrentRoom.WellShop ~= nil then
		CurrentRun.CurrentRoom.WellShop.ReadyToUse = true
		CurrentRun.CurrentRoom.WellShop.UseText = CurrentRun.CurrentRoom.WellShop.AvailableUseText
		SetAnimation({ Name = "WellShopUnlocked", DestinationId = CurrentRun.CurrentRoom.WellShop.ObjectId })
		PlaySound({ Name = "/SFX/WeaponUnlock", Id = CurrentRun.CurrentRoom.WellShop.ObjectId })
	end

	StartTriggers( CurrentRun.CurrentRoom, CurrentRun.CurrentRoom.ExitsUnlockedDistanceTriggers )

end

function AssignRoomToExitDoor( door, room )

	door.Room = room
	OfferedExitDoors[door.ObjectId] = door

	AddToGroup({ Id = door.ObjectId, Name = "ExitDoors" })

	CurrentRun.CurrentRoom.OfferedRewards = CurrentRun.CurrentRoom.OfferedRewards or {}
	if room.ChosenRewardType ~= nil then
		CurrentRun.CurrentRoom.OfferedRewards[door.ObjectId] = room.ChosenRewardType
	end

end

function PostRoomAnalytics()

	for source, damage in pairs( DamageRecord ) do
		ResourceEvent({ Currency = "Health", Amount = -damage, Type = "Damage", ItemId = source })
	end
	DamageRecord = {}

	for spawn, count in pairs( SpawnRecord ) do
		GameplayEvent({ EventId = "Spawned:"..spawn, Value = count })
	end
	SpawnRecord = {}

	for source, amount in pairs( HealthRecord ) do
		ResourceEvent({ Currency = "Health", Amount = amount, Type = "Heal", ItemId = source })
	end
	HealthRecord = {}

	for source, amount in pairs( CurrentRun.MoneyRecord ) do
		local type = "Earn"
		if amount < 0 then
			type = "Spend"
		end
		ResourceEvent({ Currency = "Money", Amount = amount, Type = type, ItemId = source })
	end

	for source, amount in pairs( GiftPointRecord ) do
		local type = "Earn"
		if amount < 0 then
			type = "Spend"
		end
		ResourceEvent({ Currency = "GiftPoints", Amount = amount, Type = type, ItemId = source })
	end
	GiftPointRecord = {}

	for source, amount in pairs( LockKeyRecord ) do
		local type = "Earn"
		if amount < 0 then
			type = "Spend"
		end
		ResourceEvent({ Currency = "LockKeys", Amount = amount, Type = type, ItemId = source })
	end
	LockKeyRecord = {}

end

function LeaveRoom( currentRun, door )

	local nextRoom = door.Room

	StopCurrentStatusAnimation( currentRun.Hero )
	currentRun.Hero.BlockStatusAnimations = true

	local ammoIds = GetIdsByType({ Name = "AmmoPack" })
	SetObstacleProperty({ Property = "Magnetism", Value = 3000, DestinationIds = ammoIds })
	SetObstacleProperty({ Property = "MagnetismSpeedMax", Value = currentRun.Hero.LeaveRoomAmmoMangetismSpeed, DestinationIds = ammoIds })

	RunUnthreadedEvents( currentRun.CurrentRoom.LeaveUnthreadedEvents, currentRun.CurrentRoom )

	if IsRecordRunDepth( currentRun ) then
		thread( PlayVoiceLines, GlobalVoiceLines.RecordRunDepthVoiceLines )
	end

	ClearObjectives()

	if currentRun.CurrentRoom.ChallengeEncounter ~= nil and currentRun.CurrentRoom.ChallengeEncounter.InProgress then
		currentRun.CurrentRoom.ChallengeEncounter.InProgress = false
	end

	RemoveRallyHealth()
	CheckDoorHealTrait( currentRun )
	thread( ReplenishAllStamina, currentRun )

	TeardownRoomArt( currentRun, currentRoom )
	CleanupEnemies()
	killTaggedThreads( RoomThreadName )
	killWaitUntilThreads( "RequiredKillEnemyKilled" )
	killWaitUntilThreads( "AllRequiredKillEnemiesDead" ) -- Can exist for a TimeChallenge encounter

	local exitFunctionName = currentRun.CurrentRoom.ExitFunctionName or door.ExitFunctionName or "LeaveRoomPresentation"
	local exitFunction = _G[exitFunctionName]
	exitFunction( currentRun, door.ObjectId )

	if currentRun.CurrentRoom.SkipLoadNextMap then
		return
	end

	MoneyObjects = {}
	OfferedExitDoors = {}

	local flipMap = false
	if currentRun.CurrentRoom.ExitDirection ~= nil and nextRoom.EntranceDirection ~= nil and nextRoom.EntranceDirection ~= "LeftRight" then
		flipMap = nextRoom.EntranceDirection ~= currentRun.CurrentRoom.ExitDirection
	else
		flipMap = RandomChance( nextRoom.FlipHorizontalChance or 0.5 )
	end
	nextRoom.Flipped = flipMap

	PostRoomAnalytics()

	GameplayEvent({ EventId = "Meta:Time:"..currentRun.CurrentRoom.Name, Value = _worldTime - currentRun.CurrentRoom.StartTime })

	local currentArea = currentRun.CurrentRoom.RoomSetName
	ProgressionComplete({ Progression1 = currentArea, Progression2 = currentRun.CurrentRoom.Name, Score = GetRunDepth( currentRun ) })

	if nextRoom.Encounter == nil then
		nextRoom.Encounter = ChooseEncounter( CurrentRun, nextRoom )
		RecordEncounter( CurrentRun, nextRoom.Encounter )
	end

	currentRun.CurrentRoom.EndingHealth = GetLifeProperty({ Id = currentRun.Hero.ObjectId, Property = "Health" })
	currentRun.CurrentRoom.EndingAmmo = GetWeaponProperty({ Id = currentRun.Hero.ObjectId, WeaponName = "RangedWeapon", Property = "Ammo" })
	table.insert( currentRun.RoomHistory, currentRun.CurrentRoom )
	UpdateRunHistoryCache( currentRun, currentRun.CurrentRoom )
	currentRun.CurrentRoom = nextRoom

	RunShopGeneration( currentRun.CurrentRoom )

	GameState.LocationName = nextRoom.LocationText
	RandomSetNextInitSeed()
	SetConfigOption({ Name = "ValidCheckpoint", Value = true })
	SaveProfile({ ShowSaveSpinner = true })
	SaveCheckpoint({ StartNextMap = nextRoom.Name, SaveName = "_Temp", DevSaveName = CreateDevSaveName( currentRun ) })

	RemoveInputBlock({ Name = "MoveHeroToRoomPosition" })

	LoadMap({ Name = nextRoom.Name })

end


function RecordEncounter( run, encounter )

	if run.EncountersOccuredCache[encounter.Name] == nil then
		run.EncountersOccuredCache[encounter.Name] = 0
	end
	run.EncountersOccuredCache[encounter.Name] = run.EncountersOccuredCache[encounter.Name] + 1

	if run.EncountersOccuredBiomeCache[encounter.Name] == nil then
		run.EncountersOccuredBiomeCache[encounter.Name] = 0
	end
	run.EncountersOccuredBiomeCache[encounter.Name] = run.EncountersOccuredBiomeCache[encounter.Name] + 1

	run.EncountersDepthCache[encounter.Name] = run.RunDepthCache

end

function StartTriggers( triggerSource, triggers )

	if triggerSource == nil or triggers == nil then
		return
	end

	for k, trigger in ipairs( triggers ) do
		thread( CheckDistanceTrigger, trigger, triggerSource )
	end

end

function RunEvents( eventSource )

	RunThreadedEvents( eventSource.ThreadedEvents, eventSource )
	RunUnthreadedEvents( eventSource.PreUnthreadedEvents, eventSource )
	RunUnthreadedEvents( eventSource.UnthreadedEvents, eventSource )
	RunUnthreadedEvents( eventSource.PostUnthreadedEvents, eventSource )

end

function RunThreadedEvents( events, eventSource )

	if events == nil then
		return
	end

	for k, event in ipairs( events ) do
		if type(event) == "table" then
			if event.GameStateRequirements == nil or IsGameStateEligible( CurrentRun, event.GameStateRequirements ) then
				if event.FunctionName ~= nil then
					local eventFunction = _G[event.FunctionName]
					DebugAssert({ Condition = eventFunction ~= nil, Text = "Unthreaded event function '"..event.FunctionName.."' is not defined.'" })
					if eventFunction ~= nil then
						manualFunctionCall( event.FunctionName, event.Args )
						thread( eventFunction, eventSource, event.Args )
					end
				elseif event.Function ~= nil then
					thread( event.Function, eventSource, event.Args )
				end
			end
		else
			thread( event, eventSource )
		end
	end

end

function RunUnthreadedEvents( events, eventSource )

	if events == nil then
		return
	end

	for k, event in ipairs( events, eventSource ) do
		if type(event) == "table" then
			if event.GameStateRequirements == nil or IsGameStateEligible( CurrentRun, event.GameStateRequirements ) then
				if event.FunctionName ~= nil then
					manualFunctionCall( event.FunctionName, event.Args )
					local eventFunction = _G[event.FunctionName]
					DebugAssert({ Condition = eventFunction ~= nil, Text = "Unthreaded event function '"..event.FunctionName.."' is not defined.'" })
					if eventFunction ~= nil then
						eventFunction( eventSource, event.Args )
					end
				elseif event.Function ~= nil then
					event.Function( eventSource, event.Args )
				end
			end
		else
			event( eventSource )
		end
	end

end

function CheckDistanceTriggerThread( source, args )
	thread( CheckDistanceTrigger, args, source )
end

function CheckDistanceTrigger( trigger, triggerSource )

	local currentRun = CurrentRun

	trigger.Name = trigger.Name or triggerSource.Name..(triggerSource.ObjectId or trigger.TriggerGroup or trigger.TriggerObjectType)

	local triggerIds = nil
	if triggerSource.ObjectId ~= nil then
		triggerIds = { triggerSource.ObjectId }
	end
	if trigger.TriggerGroup ~= nil then
		triggerIds = GetIds({ Name = trigger.TriggerGroup })
	elseif trigger.TriggerObjectType ~= nil then
		triggerIds = GetIdsByType({ Name = trigger.TriggerObjectType })
	end
	local actualSource = nil
	if triggerIds ~= nil then
		triggerId = triggerIds[1]
		actualSource = ActiveEnemies[triggerId] -- @refactor Return the actual table from the notify. Need to change so the real source comes through to begin with
	end

	if actualSource ~= nil and actualSource.NextInteractLines ~= nil and actualSource.NextInteractLines.BlockDistanceTriggers then
		return
	end

	if not IsDistanceTriggerEligible( currentRun, trigger, trigger.GameStateRequirements ) then
		return
	end

	if trigger.PreTriggerVfx ~= nil then
		CreateAnimation({ Name = trigger.PreTriggerVfx, DestinationId = triggerSource.ObjectId, OffsetX = triggerSource.AnimOffsetX, OffsetZ = triggerSource.AnimOffsetZ, Group = "Combat_UI_World" })
	end

	if trigger.PreTriggerAnimation ~= nil then
		SetAnimation({ Name = trigger.PreTriggerAnimation, DestinationId = triggerSource.ObjectId })
	end

	if trigger.PreTriggerSound ~= nil then
		triggerSource.PreTriggerSoundId = PlaySound({ Name = trigger.PreTriggerSound, Id = triggerSource.ObjectId })
	end

	if trigger.PreTriggerFunctionName ~= nil then
		local preTriggerFunction = _G[trigger.PreTriggerFunctionName]
		preTriggerFunction( triggerSource, trigger.PreTriggerFunctionArgs )
	end

	local notifiedIds = {}

	local triggeredOnce = false
	while not triggeredOnce or trigger.Repeat do

		triggeredOnce = true

		if triggerSource.ObjectId ~= nil then
			triggerIds = { triggerSource.ObjectId }
		end
		if trigger.TriggerGroup ~= nil then
			triggerIds = GetIds({ Name = trigger.TriggerGroup })
		elseif trigger.TriggerObjectType ~= nil then
			triggerIds = GetIdsByType({ Name = trigger.TriggerObjectType })
		end

		if trigger.RemoveNotifiedIds then
			for id, v in pairs( notifiedIds ) do
				RemoveValueAndCollapse( triggerIds, id )
			end
		end

		local notifiedById = nil
		if trigger.OutsideDistance ~= nil then
			local notifyName = "OutsideDistance"..trigger.Name

			NotifyOutsideDistanceAll({ Id = currentRun.Hero.ObjectId, DestinationNames = trigger.TriggerGroup, DestinationIds = triggerIds, Distance = trigger.OutsideDistance, ScaleY = trigger.ScaleY or 1.0, Notify = notifyName })
			waitUntil( notifyName )
			notifiedById = NotifyResultsTable[notifyName]
		end

		if trigger.WithinDistance ~= nil then
			local notifyName = "WithinDistance"..trigger.Name

			NotifyWithinDistanceAny({ Id = currentRun.Hero.ObjectId, DestinationNames = trigger.TriggerGroup, DestinationIds = triggerIds, Distance = trigger.WithinDistance, ScaleY = trigger.ScaleY or 1.0, Notify = notifyName })
			waitUntil( notifyName )
			notifiedById = NotifyResultsTable[notifyName]
		end

		currentRun.TriggerRecord[trigger.Name] = true
		notifiedIds[notifiedById] = true

		if trigger.ActivateGroup ~= nil then
			Activate({ Name = trigger.ActivateGroup })
			local ids = GetIds({ Name = trigger.ActivateGroup })
			for k, id in pairs( ids ) do
				local name = GetName({ Id = id })
				local enemyData = EnemyData[name]
				if enemyData ~= nil then
					local newEnemy = DeepCopyTable( enemyData )
					newEnemy.ObjectId = id
					SetupEnemyObject( newEnemy, currentRun )
				end
			end
		end

		if trigger.DeleteGroup ~= nil then
			Delete({ Name = trigger.DeleteGroup })
		end

		local triggerId = nil
		local triggerTable = nil
		if triggerIds ~= nil then
			triggerId = triggerIds[1]
			triggerTable = ActiveEnemies[triggerId] -- @refactor Return the actual table from the notify
		end

		if trigger.VoiceLines ~= nil then
			thread( PlayVoiceLines, trigger.VoiceLines, nil, triggerTable )
		end

		if trigger.GlobalVoiceLines ~= nil then
			thread( PlayVoiceLines, GlobalVoiceLines[trigger.GlobalVoiceLines], nil, triggerTable )
		end

		if trigger.Stinger ~= nil then
			PlaySound({ Name = trigger.Stinger, Delay = 0.5 })
		end

		if trigger.LockToCharacter ~= nil then
			for k, id in pairs( triggerIds ) do
				local name = GetName({ Id = id })
				local npcData = EnemyData[name]
				if npcData.Quip ~= nil then
					PlaySound({ Name = npcData.Quip, Id = id })
				end
				if npcData.HailAnimation ~= nil then
					SetAnimation({ Name = npcData.HailAnimation, DestinationId = id })
				end
				thread( PanToTargetAndBack, id )
			end
		end

		if trigger.SetFlagTrue ~= nil then
			GameState.Flags[trigger.SetFlagTrue] = true
		end
		if trigger.SetFlagFalse ~= nil then
			GameState.Flags[trigger.SetFlagFalse] = false
		end

		if trigger.FunctionName ~= nil then
			local triggerFunction = _G[trigger.FunctionName]
			manualFunctionCall( trigger.FunctionName, trigger.Args )
			thread( triggerFunction, triggerSource, trigger.Args )
		elseif trigger.Function ~= nil then
			thread( trigger.Function, triggerSource, trigger.Args )
		end
		if trigger.PresentDevotionChoice ~= nil then
			thread( DevotionTestPresentation )
		end
		-- AlphaObjectOut/In are for a visual prototype & should be replaced; used in DOF experiment in RoomStoryOutside_01
		if trigger.AlphaObjectOut ~= nil then
			SetAlpha({ Id = trigger.AlphaObjectOut, Fraction = 0.0, Duration = 1.0 })
		end
		if trigger.AlphaObjectIn ~= nil then
			if trigger.AlphaObjectIn == "Self" then
				SetAlpha({ Id = notifiedById, Fraction = 1.0, Duration = 1.0 })
			else
				SetAlpha({ Id = trigger.AlphaObjectIn, Fraction = 1.0, Duration = 1.0 })
			end
		end

		if trigger.ShakeSelf ~= nil then
			Flash({ Id = triggerSource.ObjectId, Speed = 1, MinFraction = 0.8, MaxFraction = 0.0, Color = Color.White, ExpireAfterCycle = true })
			Shake({ Id = triggerSource.ObjectId, Distance = 3, Speed = 150, Duration = 0.65 })
		end

		if trigger.PostTriggerVfx ~= nil then
			CreateAnimation({ Name = trigger.PostTriggerVfx, DestinationId = triggerSource.ObjectId, OffsetX = triggerSource.AnimOffsetX, OffsetZ = triggerSource.AnimOffsetZ, Group = "Combat_UI_World" })
		end

		if trigger.PostTriggerAnimation ~= nil then
			SetAnimation({ Name = trigger.PostTriggerAnimation, DestinationId = triggerSource.ObjectId })
		end

		if trigger.PostTriggerAngleTowardTarget ~= nil then
			AngleTowardTarget({ Id = triggerSource.ObjectId, DestinationId = CurrentRun.Hero.ObjectId })
		end

		if trigger.PreTriggerVfx ~= nil then
			StopAnimation({ Name = trigger.PreTriggerVfx, DestinationId = triggerSource.ObjectId })
		end

		if trigger.PreTriggerSound ~= nil then
			StopSound({ Id = triggerSource.PreTriggerSoundId, Duration = 0.2 })
		end

		if trigger.InCombatText ~= nil then
			trigger.InCombatText.TargetId = triggerSource.ObjectId
			thread( InCombatTextArgs, trigger.InCombatText )
		end

		if trigger.StatusAnimation ~= nil then
			PlayStatusAnimation( triggerSource, trigger.StatusAnimation )
		end

		if trigger.PostTriggerFunctionName ~= nil then
			local postTriggerFunction = _G[trigger.PostTriggerFunctionName]
			postTriggerFunction( triggerSource, trigger.PostTriggerFunctionArgs )
		end

		if trigger.Repeat then

			wait(0.01)

			local repeatBufferDistance = 10
			if trigger.OutsideDistance ~= nil then
				local notifyName = "OutsideDistanceRepeatBuffer"..(trigger.TriggerGroup or trigger.TriggerObjectType)
				NotifyWithinDistanceAny({ Id = currentRun.Hero.ObjectId, DestinationNames = trigger.TriggerGroup, DestinationIds = triggerIds, Distance = trigger.OutsideDistance - repeatBufferDistance, Notify = notifyName })
				waitUntil( notifyName )
			end
			if trigger.WithinDistance ~= nil then
				local notifyName = "WithinDistanceRepeatBuffer"..(trigger.TriggerGroup or trigger.TriggerObjectType)
				NotifyOutsideDistanceAll({ Id = currentRun.Hero.ObjectId, DestinationNames = trigger.TriggerGroup, DestinationIds = triggerIds, Distance = trigger.WithinDistance + repeatBufferDistance, Notify = notifyName })
				waitUntil( notifyName )
 			end

			wait(0.01)

		elseif trigger.LeaveDistanceBuffer ~= nil then

			if trigger.OutsideDistance ~= nil then
				local notifyName = "OutsideDistanceRepeatBuffer"..(trigger.TriggerGroup or trigger.TriggerObjectType)
				NotifyWithinDistanceAny({ Id = currentRun.Hero.ObjectId, DestinationNames = trigger.TriggerGroup, DestinationIds = triggerIds, Distance = trigger.OutsideDistance - trigger.LeaveDistanceBuffer, Notify = notifyName })
				waitUntil( notifyName )
			end
			if trigger.WithinDistance ~= nil then
				local notifyName = "WithinDistanceRepeatBuffer"..(trigger.TriggerGroup or trigger.TriggerObjectType)
				NotifyOutsideDistanceAll({ Id = currentRun.Hero.ObjectId, DestinationNames = trigger.TriggerGroup, DestinationIds = triggerIds, Distance = trigger.WithinDistance + trigger.LeaveDistanceBuffer, Notify = notifyName })
				waitUntil( notifyName )
 			end

			thread( PlayVoiceLines, trigger.LeaveVoiceLines, nil, triggerTable )
		end

	end

end

function IsDistanceTriggerEligible( currentRun, trigger, requirements )

	if not IsGameStateEligible( currentRun, trigger, requirements ) then
		return false
	end

	if trigger.TriggerOnceThisRun and currentRun.TriggerRecord[trigger.Name] then
		return false
	end

	return true

end

function PanToTargetAndBack( targetId )
	PanCamera({ Ids = { targetId, CurrentRun.Hero.ObjectId }, Duration = 1.5, EaseIn = 0.05, EaseOut = 0.3 })
	wait(3.0)
	LockCamera({ Id = CurrentRun.Hero.ObjectId, Duration = 1.25 })
end

function AssignObstacles( eventSource )

	if eventSource.ObstacleData == nil then
		return
	end

	for id, obstacleData in pairs( eventSource.ObstacleData ) do
		local obstacle = DeepCopyTable( obstacleData )
		obstacle.ObjectId = id
		SetupObstacle( obstacle )
	end

end

function PlayStatusAnimation( source, animation )

	if source.BlockStatusAnimations then
		return
	end

	if animation == source.StatusAnimation then
		-- Already playing this
		return
	end

	if not IsAlive({ Id = source.ObjectId }) then
		return
	end

	if source.StatusAnimation ~= nil then
		StopAnimation({ Name = source.StatusAnimation, DestinationId = source.ObjectId })
	end

	source.PrevStatusAnimation = source.StatusAnimation
	source.StatusAnimation = animation
	CreateAnimation({ Name = animation, DestinationId = source.ObjectId, OffsetX = source.AnimOffsetX, OffsetZ = source.AnimOffsetZ, Group = "Combat_UI_World" })

end

function StopCurrentStatusAnimation( source )
	if source.StatusAnimation ~= nil then
		StopAnimation({ Name = source.StatusAnimation, DestinationId = source.ObjectId })
		source.StatusAnimation = nil
	end
end

function StopStatusAnimation( source, animation )
	if animation == nil then
		animation = source.StatusAnimation
	end

	if animation ~= nil then
		StopAnimation({ Name = animation, DestinationId = source.ObjectId })
	end
	source.StatusAnimation = nil

	if source.PrevStatusAnimation ~= nil and source.PrevStatusAnimation ~= source.StatusAnimation then
		source.StatusAnimation = source.PrevStatusAnimation
		if IsAlive({ Id = source.ObjectId }) then
			CreateAnimation({ Name = source.PrevStatusAnimation, DestinationId = source.ObjectId, OffsetX = source.AnimOffsetX, OffsetZ = source.AnimOffsetZ, Group = "Combat_UI_World" })
			source.PrevStatusAnimation = nil
		end
	end

end


function HandleSecretSpawns( currentRun )

	local currentRoom = currentRun.CurrentRoom

	RandomSynchronize( 13 )

	local secretPointIds = GetIdsByType({ Name = "SecretPoint" })

	--SpawnHealthGate( currentRun, currentRoom )

	-- Secret Door
	if not IsEmpty( secretPointIds ) and IsSecretDoorEligible( currentRun, currentRoom ) then
		currentRoom.ForceSecretDoor = true
		local secretRoomData = ChooseNextRoomData( currentRun, { RoomDataSet = RoomSetData.Secrets } )
		if secretRoomData ~= nil then
			local secretPointId = RemoveRandomValue( secretPointIds )
			local secretDoor = DeepCopyTable( ObstacleData.SecretDoor )
			secretDoor.ObjectId = SpawnObstacle({ Name = "SecretDoor", Group = "FX_Terrain", DestinationId = secretPointId, AttachedTable = secretDoor })
			SetupObstacle( secretDoor )
			secretDoor.HealthCost = GetSecretDoorCost()
			local secretRoom = CreateRoom( secretRoomData )
			AssignRoomToExitDoor( secretDoor, secretRoom )
			secretDoor.OnUsedPresentationFunctionName = "SecretDoorUsedPresentation"
			currentRun.LastSecretDepth = GetRunDepth( currentRun )
		end
	end

	local challengeBaseIds = GetIdsByType({ Name = "ChallengeSwitchBase" })

	-- Challenge Switch
	if not IsEmpty( challengeBaseIds ) and IsChallengeSwitchEligible( currentRoom, TableLength( challengeBaseIds )) then
		currentRoom.ForceChallengeSwitch = true
		local challengeBaseId = RemoveRandomValue( challengeBaseIds )
		currentRoom.ChallengeSwitch = DeepCopyTable( ObstacleData.ChallengeSwitch )
		currentRoom.ChallengeSwitch.ObjectId = challengeBaseId
		SetupObstacle( currentRoom.ChallengeSwitch )
		SetAnimation({ DestinationId = currentRoom.ChallengeSwitch.ObjectId, Name = "ChallengeSwitchLocked" })
		UseableOn({ Id = currentRoom.ChallengeSwitch.ObjectId })
		currentRun.LastChallengeDepth = currentRun.RunDepthCache
		challengeBaseId = nil
	end

	-- Well Shop
	if not IsEmpty( challengeBaseIds ) and IsWellShopEligible( currentRun, currentRoom ) then
		currentRoom.ForceWellShop = true
		local challengeBaseId = RemoveRandomValue( challengeBaseIds )
		currentRoom.WellShop = DeepCopyTable( ObstacleData.WellShop )
		currentRoom.WellShop.ObjectId = challengeBaseId
		SetupObstacle( currentRoom.WellShop )
		SetAnimation({ DestinationId = currentRoom.WellShop.ObjectId, Name = "WellShopLocked" })
		UseableOn({ Id = currentRoom.WellShop.ObjectId })
		currentRun.LastWellShopDepth = currentRun.RunDepthCache
		challengeBaseId = nil
	end


end

function IsSecretDoorEligible( currentRun, currentRoom )

	if currentRoom.ForceSecretDoor then
		return true
	end

	if HasHeroTraitValue( "ForceSecretDoor" ) then
		return true
	end

	if not currentRoom.SecretChanceSuccess then
		return false
	end

	local currentDepth = currentRun.RunDepthCache
	local secretDoorMinDepth = currentRoom.SecretMinDepth or RoomData.BaseRoom.SecretMinDepth
	local secretDoorMinInterval = currentRoom.SecretMinInterval or RoomData.BaseRoom.SecretMinInterval

	if currentDepth < secretDoorMinDepth then
		return false
	end
	if currentRun.LastSecretDepth ~= nil and currentRun.LastSecretDepth ~= currentDepth and currentRun.LastSecretDepth + secretDoorMinInterval >= currentDepth then
		return false
	end

	return true

end

function IsChallengeSwitchEligible( currentRoom, numPedestals )

	if currentRoom.ForceWellShop and numPedestals ~= nil and numPedestals == 1 then
		return false
	end

	if currentRoom.ForceChallengeSwitch then
		return true
	end

	if HasHeroTraitValue("ForceChallengeSwitch") then
		return true
	end

	if not currentRoom.ChallengeChanceSuccess then
		return false
	end

	local currentDepth = CurrentRun.RunDepthCache
	local challengeSwitchMinDepth = currentRoom.ChallengeMinDepth or RoomData.BaseRoom.ChallengeMinDepth
	if currentDepth < challengeSwitchMinDepth then
		return false
	end

	local challengeSwitchMinInterval = currentRoom.ChallengeMinInterval or RoomData.BaseRoom.ChallengeMinInterval
	if CurrentRun.LastChallengeDepth ~= nil and CurrentRun.LastChallengeDepth ~= currentDepth and CurrentRun.LastChallengeDepth + challengeSwitchMinInterval >= currentDepth then
		return false
	end

	return true

end

function IsWellShopEligible( currentRun, currentRoom )

	if currentRoom.ForceWellShop then
		return true
	end

	if not IsGameStateEligible( currentRun, currentRoom.WellShopRequirements ) then
		return false
	end

	if not currentRoom.WellShopChanceSuccess then
		return false
	end

	return true

end

function IsHealthGateEligible( currentRun, currentRoom )

	if currentRoom.HealthGateRequirements == nil then
		return false
	end

	return IsGameStateEligible( currentRun, currentRoom.HealthGateRequirements )

end

function SpawnHealthGate( currentRun, currentRoom )

	if not IsHealthGateEligible( currentRun, currentRoom ) then
		return false
	end

	local healthGate = DeepCopyTable( ObstacleData.HealthGate )
	healthGate.ObjectId = SpawnObstacle({ Name = "HealthGate", Group = "FX_Terrain", DestinationId = destinationId, AttachedTable = healthGate })
	SetupObstacle( healthGate )
	local gatedRoomData = ChooseNextRoomData( CurrentRun, { RoomDataSet = RoomSetData.HealthGated } )
	if gatedRoomData ~= nil then
		local gatedRoom = CreateRoom( gatedRoomData )
		AssignRoomToExitDoor( healthGate, gatedRoom )
	end
end

function CreateVignette()
	ScreenAnchors.Vignette = CreateScreenObstacle({ Name = "BlankObstacle", X = ScreenCenterX, Y = ScreenCenterY, Group = "Vignette" })
	SetAnimation({ Name = "VignetteOverlay", DestinationId = ScreenAnchors.Vignette })
end

function DestroyRequiredKills( blockLoot, destroyInterval )
	local destroyIds = {}
	for k, enemy in pairs( ActiveEnemies ) do
		if enemy.RequiredKill then
			if blockLoot then
				enemy.MoneyDropOnDeath = nil
				enemy.AmmoDropOnDeath = nil
				enemy.MetaPointDropOnDeath = nil
			end
			table.insert(destroyIds, enemy.ObjectId)
		end
	end

	if destroyInterval then
		for k, id in pairs(destroyIds) do
			Destroy({ Id = id })
			wait(destroyInterval)
		end
		DestroyRequiredKills(blockLoot) -- Call again w/ no interval in case something spawned while waiting (from spawners)
	else
		Destroy({ Ids = destroyIds })
	end
end

function DisableRoomTraps( )
	for enemyId, enemy in pairs( ActiveEnemies ) do
		if enemy.ToggleTrap then
			enemy.DisableAIWhenReady = true
			if enemy.DisabledAnimation ~= nil then
				SetAnimation({ DestinationId = enemyId, Name = enemy.DisabledAnimation })
			end
		elseif enemy.DestroyOnTrapDisable then
			Destroy({ Id = enemyId })
		end
	end
	ExpireProjectiles({ Name = "PoisonGasWeapon" })
end
function EnableRoomTraps( )
	for enemyId, enemy in pairs( ActiveEnemies ) do
		if enemy.ToggleTrap and enemy.AIDisabled then
			enemy.AIDisabled = false
			thread(SetAI, GetRandomValue(enemy.AIOptions), enemy, CurrentRun)
		elseif enemy.DisableAIWhenReady then
			if enemy.IdleAnimation ~= nil then
				SetAnimation({ Name = enemy.IdleAnimation, DestinationId = enemy.ObjectId })
			end
			enemy.DisableAIWhenReady = false
		end
	end
end