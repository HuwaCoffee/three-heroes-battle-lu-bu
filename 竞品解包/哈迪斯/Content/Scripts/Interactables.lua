-- Interactables

OnUsed{ "WeaponKit01",
	function( triggerArgs )

		local weaponKit = triggerArgs.AttachedTable
		if IsWeaponUnlocked( weaponKit.Name ) then
			PickupWeaponKit( weaponKit )
			wait( 0.3 )
			CheckAutoObjectiveSets( CurrentRun, "WeaponPickup" )
		else
			if GameState.LockKeys >= weaponKit.KeyCost then
				AddInputBlock({ Name = "UnlockingWeaponKit" })
				thread(MarkObjectiveComplete, "UnlockWeapon")
				HideUseButton( weaponKit.ObjectId, weaponKit )
				SetAnimation({ DestinationId = weaponKit.TextAnchorId, Name = "LockedIconRelease" })
				Shake({ Id = triggerArgs.triggeredById, Distance = 3, Speed = 500, Duration = 0.65 })
				thread( PlayVoiceLines, HeroVoiceLines.WeaponKitUnlockedVoiceLines, true )
				AddLockKeys( -weaponKit.KeyCost, weaponKit.Name )
				PlayInteractAnimation( weaponKit.ObjectId )
				DestroyTextBox({Id = weaponKit.TextAnchorId})
				wait(0.8)
				for k, enemy in pairs( ActiveEnemies ) do
					if enemy.WeaponUnlockReactionVoiceLines ~= nil then
						thread( PlayVoiceLines, enemy.WeaponUnlockReactionVoiceLines, true, enemy )
					end
				end
				PlaySound({ Name = "/SFX/Menu Sounds/WeaponUnlockPoof", Id = triggerArgs.triggeredById  })
				thread( WeaponUnlockedPresentation, weaponKit.Name )
				PickupWeaponKit( weaponKit )
				RemoveInputBlock({ Name = "UnlockingWeaponKit" })
				wait( 1.8 )
				CheckAutoObjectiveSets( CurrentRun, "WeaponPickup" )
			else
				PlaySound({ Name = "/Leftovers/SFX/OutOfAmmo", Id = triggerArgs.triggeredById })
				Flash({ Id =  weaponKit.TextAnchorId, Speed = 2, MinFraction = 1, MaxFraction = 0.0, Color = Color.CostUnaffordable, ExpireAfterCycle = true })
				Shake({ Id = triggerArgs.triggeredById, Distance = 6, Speed = 300, Duration = 0.2 })
				Shake({ Id = weaponKit.TextAnchorId, Distance = 6, Speed = 300, Duration = 0.2 })
				thread( PlayVoiceLines, HeroVoiceLines.NotEnoughLockKeysVoiceLines, true )
			end
		end
	end
}

function PickupWeaponKit( weaponKit )

	ClearObjectives()
	PlayWeaponEquipAnimation( weaponKit.ObjectId )
	if IsWeaponUntouched( weaponKit.Name ) then
		FirstTimeWeaponPickup( weaponKit.ObjectId )
	end
	EquipPlayerWeapon( weaponKit )
	thread( UpdateWeaponKits )
	thread( SpawnSkelly )

end

function PlayWeaponEquipAnimation( interactableObjectId )
	AddInputBlock({ Name = "ZagreusInteractEquip" })
	SetAnimation({ Name = "ZagreusInteractEquip", DestinationId = CurrentRun.Hero.ObjectId })
	AngleTowardTarget({ Id = CurrentRun.Hero.ObjectId, DestinationId = interactableObjectId })
	thread( DoRumble, { { ScreenPreWait = 0.02, RightFraction = 0.17, Duration = 0.2 }, } )
	if interactableObjectId then
		wait( 0.08 )
		CreateAnimation({ Name = "ProjectileFlareIceDeath", DestinationId = interactableObjectId, Scale = 1.0 })
	end
	thread( RemoveInteractAnimationInputBlock )
	wait( 0.08 )
end

function PlayInteractAnimation( interactableObjectId )
	AddInputBlock({ Name = "ZagreusInteractEquip" })
	SetAnimation({ Name = "ZagreusInteractEquip", DestinationId = CurrentRun.Hero.ObjectId })
	AngleTowardTarget({ Id = CurrentRun.Hero.ObjectId, DestinationId = interactableObjectId })
	thread( DoRumble, { { ScreenPreWait = 0.02, RightFraction = 0.17, Duration = 0.1 }, } )
	if interactableObjectId then
		wait( 0.08 )
	end
	thread( RemoveInteractAnimationInputBlock )
	wait( 0.08 )
end

function RemoveInteractAnimationInputBlock()
	wait( 0.25 )
	RemoveInputBlock({ Name = "ZagreusInteractEquip" })
end

function UpdateWeaponKits()

	if CurrentRun.CurrentRoom.WeaponKits == nil then
		return
	end

	local fadeTime = 0.4
	for kitId, weaponData in pairs( CurrentRun.CurrentRoom.WeaponKits ) do
		if weaponData ~= nil then
			if CurrentRun.Hero.Weapons[weaponData.Name] ~= nil then
				-- Equipped
				UseableOff({ Id = kitId })
				if weaponData.EquippedKitAnimation ~= nil then
					SetAnimation({ Name = weaponData.EquippedKitAnimation, DestinationId = kitId })
				end
				ModifyTextBox({ Id = kitId, FadeTarget = 0.5, Duration = fadeTime })
				if IsWeaponUnused( weaponData.Name ) then
					weaponData.MetaPointPercentBonus = (TraitData.UnusedWeaponBonusTrait.MetaPointMultiplier - 1) * 100
					weaponData.UseText = "UseWeaponKit_MetaPointBonus"
				else
					weaponData.UseText = "UseWeaponKit"
				end
			elseif not IsWeaponUnlocked( weaponData.Name ) then
				if GameState.LockKeys >= weaponData.KeyCost then
					weaponData.UseText = weaponData.UnlockUseText or "UseWeaponKit_LockedHasKey"
					SetAnimation({ Name="LockedIconHasKey", DestinationId = weaponData.TextAnchorId })
				else
					weaponData.UseText = weaponData.LockedUseText or "UseWeaponKit_LockedNoKey"
					SetAnimation({ Name="LockedIconNoKey", DestinationId = weaponData.TextAnchorId })
				end
				local costColor = Color.CostAffordable
				if GameState.LockKeys < weaponData.KeyCost then
					costColor = Color.CostUnaffordable
				end

				CreateTextBox({ Id = weaponData.TextAnchorId, Text = "WeaponLockKeyRequirement", TextSymbolScale = 0.6, LuaKey = "TempTextData", LuaValue = { CurrentAmount = weaponData.KeyCost }, FontSize = 24, OffsetY = weaponData.LockKeyTextOffsetY or -75, Color = costColor, Justification = "CENTER",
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
			else
				if IsWeaponUnused( weaponData.Name ) then
					weaponData.MetaPointPercentBonus = (TraitData.UnusedWeaponBonusTrait.MetaPointMultiplier - 1) * 100
					weaponData.UseText = "UseWeaponKit_MetaPointBonus"
				else
					weaponData.UseText = "UseWeaponKit"
				end
			end
		end
	end

	wait( 1.1, RoomThreadName )

	for kitId, weaponData in pairs( CurrentRun.CurrentRoom.WeaponKits ) do
		if weaponData ~= nil then
			if CurrentRun.Hero.Weapons[weaponData.Name] == nil then
				-- Unequipped
				UseableOn({ Id = kitId })

				if IsWeaponUnused( weaponData.Name ) and weaponData.BonusUnequippedKitAnimation ~= nil then
					SetAnimation({ Name = weaponData.BonusUnequippedKitAnimation, DestinationId = kitId })
				else
					if weaponData.UnequippedKitAnimation ~= nil then
						SetAnimation({ Name = weaponData.UnequippedKitAnimation, DestinationId = kitId })
					end
				end
				ModifyTextBox({ Id = kitId, FadeTarget = 1.0, Duration = fadeTime })
			end
		end
	end

end

OnUsed{ "NPCs",
	function( triggerArgs )

		if not CurrentRun.Hero.IsDead and triggerArgs.TriggeredByTable ~= nil and triggerArgs.TriggeredByTable.RequiresRoomCleared and not CheckRoomExitsReady( CurrentRun.CurrentRoom ) then
			thread( CannotUseLootPresentation, triggerArgs.triggeredById, triggerArgs.TriggeredByTable )
			return
		end

		AngleTowardTarget({ Id = triggerArgs.UserId, DestinationId = triggerArgs.triggeredById })
		local npc = triggerArgs.AttachedTable
		if npc ~= nil then
			npc.UserObjectId = triggerArgs.UserId
			CurrentRun.NPCInteractions[npc.Name] = true

			if ForceEvent ~= nil and ForcePlayTextLines( npc, ForceEvent ) then
				DebugPrint({ Text = "ForcedEvent: "..ForceEvent })
				return
			end

			if npc.NextInteractLines ~= nil then
				-- Cancel all partner conversations immediately
				local source = npc
				local partner = nil
				local textLinesToPlay = npc.NextInteractLines
				for id, unit in pairs( ActiveEnemies ) do
					if unit ~= npc and unit.NextInteractLines ~= nil and unit.NextInteractLines.Name == npc.NextInteractLines.Name then
						if textLinesToPlay[1] == nil and unit.NextInteractLines[1] ~= nil then
							-- Actually lines are contained on the partner
							textLinesToPlay = unit.NextInteractLines
							source = unit
							partner = npc
						else
							partner = unit
						end
						break
					end
				end
				if partner ~= nil then
					StopStatusAnimation( partner, StatusAnimations.WantsToTalk )
				end

				if partner == nil and not IsTextLineEligible( CurrentRun, textLinesToPlay ) then
					npc.NextInteractLines = nil
					CheckAvailableTextLines( npc )
					textLinesToPlay = npc.NextInteractLines
				end

				thread( TemporaryDisableUse, 0.75 )
				PlayTextLines( source, textLinesToPlay )
				npc.NextInteractLines = nil
				CheckAvailableTextLines( npc )
				if partner ~= nil then
					partner.NextInteractLines = nil
					CheckAvailableTextLines( partner )
					StopStatusAnimation( partner, StatusAnimations.WantsToTalk )
				end

				ChooseCharacterInteraction( source )
				if partner == nil then
					if source.GenusName ~= nil then
						IncrementTableValue( GameState.NPCInteractions, source.GenusName )

						CheckCodexUnlock( "ChthonicGods", source.GenusName )
						CheckCodexUnlock( "OtherDenizens", source.GenusName )
						CheckCodexUnlock( "Enemies", source.GenusName )
					end

					IncrementTableValue( GameState.NPCInteractions, source.Name )

					CheckCodexUnlock( "ChthonicGods", source.Name )
					CheckCodexUnlock( "OtherDenizens", source.Name )
					CheckCodexUnlock( "Enemies", source.Name )
				end

				SetAvailableUseText( npc )
				if partner ~= nil then
					SetAvailableUseText( partner )
				end
			end
		end
	end
}

OnUsed{ "InspectPoint",
	function( triggerArgs )
		AngleTowardTarget({ Id = CurrentRun.Hero.ObjectId, DestinationId = triggerArgs.triggeredById })
		UseableOff({ Id = triggerArgs.triggeredById })
		SetAlpha({ Id = triggerArgs.triggeredById, Fraction = 0.0, Duration = 0.25 })
		BlockVfx({ DestinationId = triggerArgs.triggeredById })
		local inspectPointData = triggerArgs.AttachedTable
		PlayFirstEligibleTextLines( inspectPointData, inspectPointData.InteractTextLineSets )

		local usee = triggerArgs.AttachedTable
		if usee ~= nil and usee.InspectMoveIds ~= nil then
			for id, destinationId in pairs( usee.InspectMoveIds ) do
				Move({ Id = id, DestinationId = destinationId, Duration = 3.0, SmoothStep = true })
			end
		end

	end
}

OnUsed{ "BiomeMap",
	function( triggerArgs )
		UseableOff({ Id = triggerArgs.triggeredById })
		thread( PlayVoiceLines, HeroVoiceLines.ExamineVoiceLines, true )
		DoBiomePresentation()
		UseableOn({ Id = triggerArgs.triggeredById })
	end
}

OnUsed{ "ChallengeSwitchBase",
	function( triggerArgs )

		local challengeSwitchId = triggerArgs.triggeredById
		local challengeSwitch = triggerArgs.TriggeredByTable

		-- Same requirements as exit doors
		if not challengeSwitch.ReadyToUse or not CheckRoomExitsReady( CurrentRun.CurrentRoom ) then
			thread( CannotUseDoorPresentation, challengeSwitch )
			return
		end

		local interactionBlocked = false
		if challengeSwitch.BlockDuringChallenge and CurrentRun.CurrentRoom.ChallengeEncounter ~= nil then
			if CurrentRun.CurrentRoom.ChallengeEncounter.InProgress then
				interactionBlocked = true
			end
		end

		if interactionBlocked then
			local userTable = triggerArgs.TriggeredByTable
			if userTable.CannotUseText then
				thread( RepulseFromObject, { Id = triggerArgs.triggeredById, Text = userTable.CannotUseText, OffsetZ = -70, Scale = 0.65, VoiceLines = HeroVoiceLines.InteractionBlockedVoiceLines })
			else
				thread( CannotUseLootPresentation, triggerArgs.triggeredById, userTable )
			end
			CreateAnimation({ Name = "ShoutFlare", DestinationId = triggerArgs.triggeredById })
			return
		end

		if challengeSwitch.ChallengeSwitchUseFunctionName ~= nil then
			local func = _G[challengeSwitch.ChallengeSwitchUseFunctionName]
			func( challengeSwitch, challengeSwitchId )
		end

	end
}

function UseChallengeSwitch( challengeSwitch, challengeSwitchId )
	if CurrentRun.CurrentRoom.ChallengeEncounter == nil then
		challengeSwitch.ReadyToUse = false
		PlayInteractAnimation( challengeSwitchId )
		StartChallengeEncounter( challengeSwitch )
	else
		if not challengeSwitch.IsOpen then
			PlayInteractAnimation( challengeSwitchId )
			HandleChallengeLoot( challengeSwitch, CurrentRun.CurrentRoom.ChallengeEncounter )
			challengeSwitch.IsOpen = true
			thread( MarkObjectiveComplete, "TimeChallengeReward" )
		end
	end
end

function UseWellShop( challengeSwitch, challengeSwitchId )
	PlayInteractAnimation( challengeSwitchId )
	StartUpStore()
end

function HasUsed( id )

	if UseRecord == nil then
		UseRecord = {}
	end
	local mapName = GetMapName({ })
	if UseRecord[mapName] == nil then
		UseRecord[mapName] = {}
	end
	return UseRecord[mapName][id]

end

function HasUsedThisRun( id )

	local mapName = GetMapName({ })
	if CurrentRun.UseRecord[mapName] == nil then
		CurrentRun.UseRecord[mapName] = {}
	end
	return CurrentRun.UseRecord[mapName][id]

end

function RecordUse( id )

	if UseRecord == nil then
		UseRecord = {}
	end
	local mapName = GetMapName({ })
	if UseRecord[mapName] == nil then
		UseRecord[mapName] = {}
	end
	UseRecord[mapName][id] = true

	if CurrentRun.UseRecord[mapName] == nil then
		CurrentRun.UseRecord[mapName] = {}
	end
	CurrentRun.UseRecord[mapName][id] = true

end

OnUsed{
	function( triggerArgs )
		RecordUse( triggerArgs.triggeredById )
		local usee = triggerArgs.AttachedTable
		if usee ~= nil and (usee.OnUsedGameStateRequirements == nil or IsGameStateEligible( CurrentRun, usee, usee.OnUsedGameStateRequirements ) ) then

			if usee.UseSound ~= nil then
				PlaySound({ Name = usee.UseSound, Id = triggerArgs.triggeredById })
			end
			if usee.ShakeSelf ~= nil then
				Shake({ Id = triggerArgs.triggeredById, Distance = 2, Speed = 300, Duration = 0.15 })
			end
			if usee.OnUsedVoiceLines ~= nil then
				thread( PlayVoiceLines, usee.OnUsedVoiceLines, true )
			end
			if usee.OnUsedGlobalVoiceLines ~= nil then
				thread( PlayVoiceLines, GlobalVoiceLines[usee.OnUsedGlobalVoiceLines], true )
			end
			if usee.OnUsedFunctionName ~= nil then
				local onUsedFunction = _G[triggerArgs.AttachedTable.OnUsedFunctionName]
				if onUsedFunction ~= nil then
					onUsedFunction( usee, usee.OnUsedFunctionArgs )
				end
			end
			if usee.OnUsedTextLineSets ~= nil then
				PlayFirstEligibleTextLines( usee, usee.OnUsedTextLineSets )
			end
			if usee.OnUsedClampIds ~= nil then
				SetCameraClamp({ Ids = usee.OnUsedClampIds })
			end
			if usee.OnUsedMoveIds ~= nil then
				for id, destinationId in pairs( usee.OnUsedMoveIds ) do
					Move({ Id = id, DestinationId = destinationId, Duration = 3.0, SmoothStep = true })
				end
			end
			if usee.OnUsedSpawnUnit ~= nil then
				local enemyData = EnemyData[usee.OnUsedSpawnUnit]
				local newEnemy = DeepCopyTable( enemyData )
				newEnemy.ObjectId = SpawnUnit({ Name = enemyData.Name, Group = "Standing", DestinationId = usee.OnUsedSpawnOnId or triggerArgs.triggeredById })
				SetupEnemyObject( newEnemy, CurrentRun )
			end
			if usee.NotifyName ~= nil then
				notifyExistingWaiters( usee.NotifyName )
			end
		end
	end
}

function ChooseCharacterInteraction( npc )
	if npc == nil then
		return
	end
	local heroId = CurrentRun.Hero.ObjectId

	local interactionName = npc.CharacterInteraction
	local interaction = nil
	if npc.CharacterInteractions ~= nil then
		interactionName = GetRandomKey( npc.CharacterInteractions )
		interaction = npc.CharacterInteractions[interactionName]
	end
	DoCharacterInteraction( npc, interactionName, interaction )
end

function DoCharacterInteraction( npc, interactionName, interaction )

	local heroId = CurrentRun.Hero.ObjectId

	if interactionName ~= nil then
		if interactionName == "Greet" then
			GreetCharacterPresentation( heroId, npc, interaction )
		elseif interactionName == "Rescue" then
			RescueCharacterPresentation( heroId, npc, interaction )
		elseif interactionName == "Mourn" then
			MournCharacterPresentation( heroId, npc, interaction )
		elseif interactionName == "Examine" then
			ExamineCharacterPresentation( heroId, npc, interaction )
		end
	end
	if interaction ~= nil then
		if interaction.BlockEncountersForRun ~= nil then
			for k, encounterName in pairs( interaction.BlockEncountersForRun ) do
				CurrentRun.BlockedEncounters[encounterName] = true
			end
		end
	end
	ActivatedObjects[npc.ObjectId] = nil

	wait( 0.2, RoomThreadName )
	if CheckRoomExitsReady( CurrentRun.CurrentRoom ) then
		UnlockRoomExits()
	end

end

function GreetCharacterPresentation( heroId, npc, interaction )
	FreezePlayerUnit()
	HideCombatUI()
	AngleTowardTarget({ Id = heroId, DestinationId = npc.ObjectId })
	if npc.TalkedToAnimation ~= nil then
		SetAnimation({ Name = npc.TalkedToAnimation, DestinationId = npc.ObjectId })
	end
	wait(0.25)
	SetAnimation({ Name = "HeroGreeting", DestinationId = heroId })
	-- CreateAnimation({ Name = "StatusIconSpeaking", DestinationId = heroId })
	if npc.GreetedVoiceLines ~= nil then
		thread( PlayVoiceLines, npc.GreetedVoiceLines )
	elseif CurrentRun.CurrentRoom.Encounter.GreetedVoiceLines ~= nil then
		thread( PlayVoiceLines, CurrentRun.CurrentRoom.Encounter.GreetedVoiceLines )
	elseif CurrentRun.CurrentRoom.GreetedVoiceLines ~= nil then
		thread( PlayVoiceLines, CurrentRun.CurrentRoom.GreetedVoiceLines )
	end
	wait(2.5)
	SetAnimation({ Name = "ZagreusIdle", DestinationId = heroId })
	wait(0.25)
	if npc.TalkingAnimation ~= nil then
		SetAnimation({ Name = npc.TalkingAnimation, DestinationId = npc.ObjectId })
	end
	CreateAnimation({ Name = "StatusIconSpeaking", DestinationId = npc.ObjectId })
	if npc.Quip ~= nil then
		PlaySound({ Name = npc.Quip, Id = npc.ObjectId })
	end
	wait(2.5)
	UnfreezePlayerUnit()
	if not CurrentRun.CurrentRoom.DisableWeapons then
		ShowCombatUI()
	end
	wait(0.85)
	CheckCodexUnlock("ChthonicGods", npc.Name, GameState.NPCInteractions[npc.Name], true )
	CheckCodexUnlock("OtherDenizens", npc.Name, GameState.NPCInteractions[npc.Name], true )
	wait(0.85)
	if npc.FinishedTalkingAnimation ~= nil then
		SetAnimation({ Name = npc.FinishedTalkingAnimation, DestinationId = npc.ObjectId })
	end
	if npc.ActivateAfterInteract ~= nil then
		local thingIds = GetInactiveIdsByType({ Name = npc.ActivateAfterInteract })
		Activate({ Id = thingIds })
		LockCamera({ Id = thingIds, Duration = 2.0 })
		for k, thingId in pairs( thingIds ) do
			ActivatedObjects[thingId] = {}
		end
	end
end

function ExamineCharacterPresentation( heroId, npc, interaction )
	FreezePlayerUnit()
	HideCombatUI()
	AngleTowardTarget({ Id = heroId, DestinationId = npc.ObjectId })
	wait(0.25)
	-- CreateAnimation({ Name = "StatusIconSpeaking", DestinationId = heroId })
	SetAnimation({ Name = "HeroGreeting", DestinationId = heroId })
	wait(0.5)
	AdjustRadialBlurDistance({ Fraction = 0.8, Duration = 0 })
	AdjustRadialBlurStrength({ Fraction = 0.0, Duration = 3 })

	if npc.GreetedVoiceLines ~= nil then
		thread( PlayVoiceLines, npc.GreetedVoiceLines )
	elseif CurrentRun.CurrentRoom.Encounter.GreetedVoiceLines ~= nil then
		thread( PlayVoiceLines, CurrentRun.CurrentRoom.Encounter.GreetedVoiceLines )
	end
	wait(0.75)
	PlaySound({ Name = "/Leftovers/Menu Sounds/EmoteThoughtful" })
	thread( InCombatText, npc.ObjectId, "CharacterUnresponsive", 3 )
	SetAnimation({ Name = "ZagreusIdle", DestinationId = heroId })
	wait(2.0)
	ShowCombatUI()
	wait(0.1)
	UnfreezePlayerUnit()
	wait(0.75)
	CheckCodexUnlock("ChthonicGods", npc.Name, GameState.NPCInteractions[npc.Name], true )
	CheckCodexUnlock("OtherDenizens", npc.Name, GameState.NPCInteractions[npc.Name], true )
end

function RescueCharacterPresentation( heroId, npc, interaction )
	FreezePlayerUnit()
	AngleTowardTarget({ Id = heroId, DestinationId = npc.ObjectId })
	wait(0.25)
	SetAnimation({ Name = "ZagreusInteractEquip", DestinationId = heroId })
	-- CreateAnimation({ Name = "StatusIconSpeaking", DestinationId = heroId })
	if interaction.VoiceLines ~= nil then
		thread( PlayVoiceLines, interaction.VoiceLines, true, npc )
	elseif CurrentRun.CurrentRoom.Encounter.GreetedVoiceLines ~= nil then
		thread( PlayVoiceLines, CurrentRun.CurrentRoom.Encounter.GreetedVoiceLines )
	elseif CurrentRun.CurrentRoom.GreetedVoiceLines ~= nil then
		thread( PlayVoiceLines, CurrentRun.CurrentRoom.GreetedVoiceLines )
	end
	if interaction.Animation ~= nil then
		SetAnimation({ Name = interaction.Animation, DestinationId = npc.ObjectId })
		PlaySound({ Name = "/Leftovers/Menu Sounds/RobesInteract", DestinationId = npc.ObjectId })
		Shake({ Id = npc, Distance = 3, Speed = 900, Duration = 0.15 })
	end
	wait(0.25)
	thread( PlayVoiceLines, HeroVoiceLines.ThankingCharacterVoiceLines, true )
	StopStatusAnimation( npc, StatusAnimations.WantsToTalk )
	PlaySound({ Name = "/Leftovers/Menu Sounds/EmoteExcitement" })
	thread( InCombatText, npc.ObjectId, "CharacterRescued", 3 )
	CreateAnimation({ Name = "StatusIconNPCRescued", DestinationId = npc.ObjectId })
	-- SetAlpha({ Id = npc.ObjectId, Fraction = 0.0, Duration = 1.25 })
	-- PlaySound({ Name = "/Leftovers/World Sounds/MapZoomInShortHigh", Id = npc.ObjectId })

	SetAnimation({ Name = "ZagreusIdle", DestinationId = heroId })
	wait(0.1)
	UnfreezePlayerUnit()
	wait(0.75)
	CheckCodexUnlock("ChthonicGods", npc.Name, GameState.NPCInteractions[npc.Name], true )
	CheckCodexUnlock("OtherDenizens", npc.Name, GameState.NPCInteractions[npc.Name], true )
end

function MournCharacterPresentation( heroId, npc, interaction )
	FreezePlayerUnit()
	HideCombatUI()
	AngleTowardTarget({ Id = heroId, DestinationId = npc.ObjectId })
	wait(0.25)
	SetAnimation({ Name = "HeroKneeling", DestinationId = heroId })
	CreateAnimation({ Name = "StatusIconSpeaking", DestinationId = heroId })
	wait(0.5)
	AdjustRadialBlurDistance({ Fraction = 0.8, Duration = 0 })
	AdjustRadialBlurStrength({ Fraction = 0.8, Duration = 0 })
	if interaction.VoiceLines ~= nil then
		thread( PlayVoiceLines, interaction.VoiceLines )
	elseif CurrentRun.CurrentRoom.Encounter.GreetedVoiceLines ~= nil then
		thread( PlayVoiceLines, CurrentRun.CurrentRoom.Encounter.GreetedVoiceLines )
	elseif CurrentRun.CurrentRoom.GreetedVoiceLines ~= nil then
		thread( PlayVoiceLines, CurrentRun.CurrentRoom.GreetedVoiceLines )
	end
	wait(0.5)
	if interaction.Animation ~= nil then
		SetAnimation({ Name = interaction.Animation, DestinationId = npc.ObjectId })
		PlaySound({ Name = "/Leftovers/SFX/BallLand", DestinationId = npc.ObjectId })
		Shake({ Id = npc.ObjectId, Distance = 3, Speed = 900, Duration = 0.15 })
	end
	wait(0.25)
	SetAlpha({ Id = npc.ObjectId, Fraction = 0.0, Duration = 5 })
	Destroy({ Id = npc.ObjectId, Delay = 5 })
	PlaySound({ Name = "/Leftovers/Menu Sounds/EmoteDepressed" })
	thread( InCombatText, npc.ObjectId, "CharacterDeceased", 3 )
	AdjustRadialBlurDistance({ Fraction = 0.0, Duration = 2.75 })
	AdjustRadialBlurStrength({ Fraction = 0.0, Duration = 2.75 })
	wait(2.75)
	ShowCombatUI()
	SetAnimation({ Name = "ZagreusIdle", DestinationId = heroId })
	wait(0.1)
	UnfreezePlayerUnit()
	wait(0.75)
	CheckCodexUnlock("ChthonicGods", npc.Name, GameState.NPCInteractions[npc.Name], true )
	CheckCodexUnlock("OtherDenizens", npc.Name, GameState.NPCInteractions[npc.Name], true )
end

function SisyphusHealing()
	DropHealth( "RoomRewardHealDrop", CurrentRun.Hero.ObjectId, 130, 0 )
end

function SisyphusMetaPoints()
	local npcData = UnitSetData.NPCs.NPC_Sisyphus_01
	local depth = GetRunDepth( CurrentRun )
	local amount = RandomInt( npcData.MetaPointMin, npcData.MetaPointMax )
	DropMetaPoints({ Amount = amount, Speed = 300, UpwardSpeed = 700, Angle = 0 })
end

function SisyphusMoney()
	local npcData = UnitSetData.NPCs.NPC_Sisyphus_01
	local depth = GetRunDepth( CurrentRun )
	local amount = RandomInt(  npcData.MoneyMin, npcData.MoneyMax )
	thread( GushMoney, { Amount = amount, LocationId = CurrentRun.Hero.ObjectId, Radius = 100, Source = "Sisyphus", } )
end

OnUsed{ "Loot",
    function( triggerArgs )
		local interactionBlocked = false
		if not CurrentRun.CurrentRoom.AlwaysAllowLootInteraction then
			for enemyId, enemy in pairs( ActiveEnemies ) do
				if enemy.BlocksLootInteraction and IsAlive({ Id = enemyId }) then
					interactionBlocked = true
				end
			end
		end

		if interactionBlocked then
			local userTable = triggerArgs.TriggeredByTable
			thread( CannotUseLootPresentation, triggerArgs.triggeredById, userTable )
			CreateAnimation({ Name = "ShoutFlare", DestinationId = triggerArgs.triggeredById })
        elseif not IsScreenOpen("BoonMenu") then

			if triggerArgs.AttachedTable.Cost ~= nil and triggerArgs.AttachedTable.Cost > CurrentRun.Money then
				CantAffordPresentation( triggerArgs.AttachedTable )
				return
			end
			if triggerArgs.AttachedTable.Cost ~= nil and triggerArgs.AttachedTable.Cost > 0 then
				triggerArgs.AttachedTable.Purchased = true
				SpendMoney( triggerArgs.AttachedTable.Cost, triggerArgs.AttachedTable.Name or "Loot" )
				PlaySound({ Name = "/Leftovers/Menu Sounds/StoreBuyingItem" })
				thread( PlayVoiceLines, GlobalVoiceLines.PurchasedConsumableVoiceLines, true )
			end

			PlayInteractAnimation( triggerArgs.triggeredById )
            HandleLootPickup( CurrentRun, triggerArgs.AttachedTable )
        end
    end
}

function HandleLootPickup( currentRun, loot )

	AddInputBlock({ Name = "HandleLootPickup" })
	SetPlayerInvulnerable( "HandleLootPickup" )

	local lootId = loot.ObjectId

	CurrentLootData = loot
	ActivatedObjects[lootId] = nil

	PlaySound({ Name = loot.PickupSound or "/SFX/Menu Sounds/GodBoonInteract" })
	thread( PlayVoiceLines, loot.PickupVoiceLines, true )

	if ForceEvent ~= nil and ForcePlayTextLines( loot, ForceEvent ) then
		-- Skip normal lines
	elseif loot.BoughtFromShop and loot.BoughtTextLines then
		PlayRandomRemainingTextLinesOnceThisRun( loot, loot.BoughtTextLines )
	elseif CurrentRun.RejectedLootData ~= nil and CurrentRun.RejectedLootData.Name == loot.Name then
		PlayRandomRemainingTextLines( loot, loot.MakeUpTextLines )
		CurrentRun.RejectedLootData = nil
	elseif not HasPlayedAnyTextLines( CurrentRun, loot.PriorityPickupTextLineSets ) and not HasPlayedAnyTextLines( CurrentRun, loot.PickupTextLineSets ) then
		if not PlayRandomRemainingTextLines( loot, loot.PriorityPickupTextLineSets ) then
			PlayRandomRemainingTextLines( loot, loot.PickupTextLineSets )
		end
	else
		thread( PlayVoiceLines, GlobalVoiceLines.BoonUsedVoiceLines, true )
		BoonInteractPresentation( loot, { PickupWait = 1.15 } )
	end
	if CurrentRun.LootTypeHistory[loot.Name] == nil then
		CurrentRun.LootTypeHistory[loot.Name] = 0
	end
	currentRun.LootTypeHistory[loot.Name] = currentRun.LootTypeHistory[loot.Name] + 1

	if loot.RespawnAfterUse then
		local newLoot = CreateLoot({ LootData = loot, SpawnPoint = lootId })
		newLoot.UpgradeOptions = nil
	end
	if loot.WipeRecordsAfterUse then
		TextLinesRecord = {}
		CurrentRun.TextLinesRecord = {}
	end
	Destroy({ Id = lootId })

	RemoveInputBlock({ Name = "HandleLootPickup" })

	OpenUpgradeChoiceMenu( loot )

	SetPlayerVulnerable( "HandleLootPickup" )

end

function ProcessLoot( currentRun, lootName, weaponName )

	AddHeroWeaponUpgrade(weaponName, lootName)

	DebugPrint({ Text = "    ApplyWeaponUpgrade: "..lootName.." to "..weaponName })

	local lootData = LootData[lootName]
	AddOnDamageWeapons( currentRun.Hero, weaponName, lootData )
	ApplyWeaponPropertyChanges( currentRun.Hero, weaponName, lootData.PropertyChanges )
	PlaySound({ Name = lootData.PurchaseSound or "/Leftovers/SFX/StaminaSkillProc", Id = lootId })
	thread( ReplenishAllStamina, currentRun ) -- for +stamina upgradess
	thread( PlayVoiceLines, lootData.SlottedVoiceLines, true )

end

local weaponSlotTypes = { "PRIMARY", "SECONDARY", "THIRD", "FOURTH" }
function CheckLootSlotStatus( currentRun, lootName )
	local lootSlotStatus = nil
	for k, slotType in pairs( weaponSlotTypes ) do
		local weaponName = GetWeaponInSlot({ Id = currentRun.Hero.ObjectId, Slot = slotType })
		local weaponUpgradeName = GetUpgradeNameInWeaponSlot( currentRun, weaponName )
		if lootName == weaponUpgradeName then
			lootSlotStatus = weaponName
		end
	end

	return lootSlotStatus
end

OnUsed{ "HealthFountain",
	function( triggerArgs )

		local used = triggerArgs.AttachedTable

		UseableOff({ Id = triggerArgs.triggeredById })
		PlayInteractAnimation( triggerArgs.triggeredById )

		if used.HealingSpentAnimation then
			SetAnimation({ Name = used.HealingSpentAnimation, DestinationId = used.ObjectId })
		end

		ActivatedObjects[triggerArgs.triggeredById] = nil

		wait(0.4)

		PlaySound({ Name = "/Leftovers/SFX/StaminaRefilled", Id = CurrentRun.Hero.ObjectId })

		if used.UsedText ~= nil then
			thread( InCombatText, CurrentRun.Hero.ObjectId, used.UsedText, 2.5, {Group = "Overlay" })
		end

		RunLifeMethod({ Id = CurrentRun.Hero.ObjectId, Method = "HealFraction", Parameters = { used.HealFraction, "HealthFountain" } })
		thread(UpdateHealthUI)

		wait( 0.2, RoomThreadName )
		if CheckRoomExitsReady( CurrentRun.CurrentRoom ) then
			UnlockRoomExits()
		end

	end
}


OnUsed{ "TreasureDoors",
	function( triggerArgs )
		UseableOff({ Id = triggerArgs.triggeredById })

		local totalTreasureValue = 0
		for i, upgradeName in pairs(CurrentRun.EnemyUpgrades) do
			local upgradeData = EnemyUpgradeData[upgradeName]
			if upgradeData.TreasureValue ~= nil then
				totalTreasureValue = totalTreasureValue + upgradeData.TreasureValue
			end
		end

		local treasureRequirement = 1
		if totalTreasureValue >= treasureRequirement then
			Destroy({ Id = triggerArgs.triggeredById })
			Destroy({ Name = "TreasureWalls" })
			PlaySound({ Name = "/Leftovers/Menu Sounds/TextReveal3" })
			thread( InCombatText, triggerArgs.triggeredById, "TreasureDoor_Unlocked", 3, {LuaKey = "TempTextData", LuaValue = {ModifiersActive = totalTreasureValue}})
			thread( PlayVoiceLines, GlobalVoiceLines.LootGrantedVoiceLines )
		else
			thread( InCombatText, triggerArgs.triggeredById, "TreasureDoor_Locked", 3, {LuaKey = "TempTextData", LuaValue = {ModifiersRequired = treasureRequirement}})
			thread( PlayVoiceLines, GlobalVoiceLines.SecretDoorLockedVoiceLines )
			wait(3)
			UseableOn({ Id = triggerArgs.triggeredById })
		end

	end
}

OnUsed{ "DeathAltar",
	function( triggerArgs )
		AddInputBlock({ Name = "DeathAltarBlock" })
		PlaySound({ Name = "/Leftovers/World Sounds/Thunder" })
		PlaySound({ Name = "/Leftovers/Menu Sounds/SkillUpgradeConfirm" })
		ShakeScreen({ Distance = 10, Speed = 600, Duration = 2.0 })
		FadeOut({ Color = Color.Red, Duration = 1.0, Delay = 1.0 })
		AdjustFullscreenBloom({ Name = "Default", Duration = 2.0 })
		wait(2.0)
		Destroy({ Id = CurrentRun.Hero.ObjectId })
		RemoveInputBlock({ Name = "DeathAltarBlock" })
	end
}

function CreateConsumableItem( consumableId, consumableName, costOverride )
	if consumableName == nil then
		return
	end

	local consumableData = ConsumableData[consumableName]
	if consumableData == nil then
		DebugAssert({ Condition = consumableData ~= nil, Text = "Missing ConsumableData for "..consumableName })
		return
	end
	local consumableItem = GetRampedConsumableData( consumableData )
	return CreateConsumableItemFromData( consumableId, consumableItem, costOverride )
end

function CreateConsumableItemFromData( consumableId, consumableItem, costOverride, args )
	consumableItem.ObjectId = consumableId
	AttachLua({ Id = consumableId, Table = consumableItem })
	AddToGroup({ Id = consumableId, Name = "ConsumableItems" })

	if args ~= nil and args.HideWorldTextOverride ~= nil then
		consumableItem.HideWorldText = args.HideWorldTextOverride
	end

	if not consumableItem.HideWorldText then
		CreateTextBox({ Id = consumableId, Text = consumableItem.Name, FontSize = 20, OffsetY = 50, Color = Color.White, Justification = "CENTER" })
	end

	if costOverride then
		consumableItem.Cost = costOverride
	end

	UpdateCostText( consumableItem )

	return consumableItem
end

OnUsed{ "ConsumableItems",
	function( triggerArgs )
		local currentRun = CurrentRun
		if currentRun.Hero.HandlingDeath then
			return
		end

		local consumableItem = triggerArgs.AttachedTable

		if consumableItem.Cost ~= nil and consumableItem.Cost > CurrentRun.Money then
			CantAffordPresentation( consumableItem )
			return
		end
		if consumableItem.OnConsumedGlobalVoiceLines ~= nil then
			thread( PlayVoiceLines, GlobalVoiceLines[consumableItem.OnConsumedGlobalVoiceLines], true )
		end
		if consumableItem.PlayInteract then
			PlayInteractAnimation( triggerArgs.triggeredById )
		end
		if consumableItem.Cost ~= nil and consumableItem.Cost > 0 then
			PlaySound({ Name = "/Leftovers/Menu Sounds/StoreBuyingItem" })
			if consumableItem.PurchasedVoiceLines ~= nil then
				thread( PlayVoiceLines, consumableItem.PurchasedVoiceLines, true )
			else
				thread( PlayVoiceLines, GlobalVoiceLines.PurchasedConsumableVoiceLines, true )
			end
		end
		if consumableItem.AcquireText then
			thread( InCombatText, triggerArgs.triggeredById, consumableItem.AcquireText )
		end

		if consumableItem.Name ~= nil then
			IncrementTableValue( GameState.ItemInteractions, consumableItem.Name )
			CheckCodexUnlock( "Items", consumableItem.Name )
		end
		PurchaseConsumableItem( currentRun, consumableItem, triggerArgs.triggeredById )
	end
}

function PurchaseConsumableItem( currentRun, consumableItem, consumableId )

	PlaySound({ Name = consumableItem.ConsumeSound or "/SFX/GyroHealthPickupMunch", Id = lootId })
	thread( PlayVoiceLines, consumableItem.ConsumedVoiceLines, true )

	SpendMoney( consumableItem.Cost, consumableItem.Name or "Item" )

	if consumableItem.AddAmmo ~= nil then
		local currentWeaponInSlot = GetWeaponInSlot({ Id = CurrentRun.Hero.ObjectId, Slot = "SECONDARY" })
		RunWeaponMethod({ Id = CurrentRun.Hero.ObjectId, Weapon = currentWeaponInSlot, Method = "AddAmmo", Parameters = { consumableItem.AddAmmo } })
		AddAmmoPresentation()
	end

	if consumableItem.AddMeter ~= nil then
		BuildSuperMeter( currentRun, consumableItem.AddMeter )
	end

	if consumableItem.HealFraction ~= nil then
		RunLifeMethod({ Id = CurrentRun.Hero.ObjectId, Method = "HealFraction", Parameters = { consumableItem.HealFraction, consumableItem.Name or "Item" } })
		thread(UpdateHealthUI)
	end

	if consumableItem.AddMoney ~= nil then
		AddMoney( consumableItem.AddMoney, consumableItem.Name or "Item" )
	end

	if consumableItem.DropMoney ~= nil then
		thread( GushMoney, { Amount = consumableItem.DropMoney, LocationId = consumableId, Source = consumableItem.Name } )
	end

	if consumableItem.AddGiftPoints ~= nil then
		AddGiftPoints( consumableItem.AddGiftPoints, consumableItem.Name or "Item" )
	end

	if consumableItem.AddLockKeys ~= nil then
		AddLockKeys( consumableItem.AddLockKeys, consumableItem.Name or "Item" )
	end

	if consumableItem.AddMetaPoints ~= nil then
		AddMetaPoints(consumableItem.AddMetaPoints, false, consumableItem.ApplyMetaPointMultiplier, true )
	end

	if consumableItem.DropMetaPointBonusSeparately ~= nil then
		local additionalPoints = 0
		if consumableItem.BaseMetaPoints then
			additionalPoints = round( consumableItem.BaseMetaPoints * ( CalculateMetaPointMultiplier() - 1 ))
		else
			additionalPoints = round( consumableItem.AddMetaPoints * ( CalculateMetaPointMultiplier() - 1 ))
		end
		for i = 1, additionalPoints do
			DropMetaPoints({ Amount = 1, MinSpeed = 200, MaxSpeed = 280 })
		end
		if HeroHasTrait( "UnusedWeaponBonusTrait" ) then
			thread( InCombatText, CurrentRun.Hero.ObjectId, "UnusedWeaponBonusTrait", 1.3 )
		end
	end

	if consumableItem.GiveObjectiveSet ~= nil then
		CheckObjectiveSet( consumableItem.GiveObjectiveSet )
	end

	if consumableItem.UseFunctionName ~= nil then
		_G[consumableItem.UseFunctionName]( consumableItem.UseFunctionArgs )
	end

	if consumableItem.UseFunctionNames ~= nil then
		for i, functionName in ipairs(consumableItem.UseFunctionNames) do
			_G[functionName]( consumableItem.UseFunctionArgs[i] )
		end
	end

	ActivatedObjects[consumableId] = nil

	Destroy({ Id = consumableId })

	wait( 0.2, RoomThreadName )
	if CheckRoomExitsReady( CurrentRun.CurrentRoom ) then
		UnlockRoomExits()
	end

end

function GushMetaPoints( args )
	local metaPoints = round( args.Amount )
	local generatedSpawnId = nil
	if args.LocationId then
		generatedSpawnId = SpawnObstacle({ Name = "BlankObstacle", DestinationId = args.LocationId, Group = "Standing" })
		args.LocationId = generatedSpawnId
	end
	local minDrop = math.max( 1, metaPoints / 15 )
	local maxDrop = math.max( 1, metaPoints / 5)
	while metaPoints > 0 do
		local metaPointsDropped = RandomInt( math.min( metaPoints, minDrop ), math.min( metaPoints, maxDrop ) )
		args.Amount = metaPointsDropped
		DropMetaPoints(args)
		metaPoints = metaPoints - metaPointsDropped
		wait( RandomFloat( 0.03, 0.07 ) )
	end

	if generatedSpawnId then
		Destroy({ Id = generatedSpawnId })
	end
end

function GushMoney( args )
	-- source might be destroyed after this is called so we create a target
	local money = round( args.Amount )
	if args.Radius == nil then
		args.Radius = 100
	end
	local generatedSpawnId = nil
	if args.LocationId then
		generatedSpawnId = SpawnObstacle({ Name = "BlankObstacle", DestinationId = args.LocationId, Group = "Standing" })
		args.LocationId = generatedSpawnId
	end
	local minDrop = math.max( 5, money / 10 )
	local maxDrop = math.max( 25, money / 4)
	while money > 0 do
		local moneyDrop = RandomInt( math.min( money, minDrop ), math.min( money, maxDrop ) )
		DropMoney( moneyDrop, args )
		money = money - moneyDrop
		wait( RandomFloat( 0.03, 0.07 ) )
	end

	if generatedSpawnId then
		Destroy({ Id = generatedSpawnId })
	end
end



function GetSecretDoorCost()
	local multiplier = 1
	local traitEffects = GetHeroTraitValues("SecretDoorCostMultiplier")
	for i, value in pairs(traitEffects) do
		multiplier = multiplier * value
	end
	local costBase = CurrentRun.Hero.SecretDoorCostBase or 10
	local costScalar = CurrentRun.Hero.SecretDoorCostDepthScalar or 0.5
	local costRamp = GetRunDepth( CurrentRun ) * costScalar
	return math.ceil( multiplier * ( costBase + costRamp ) )
end

function GetBoatCost( distance )
	local perRoomCost = 10
	local baseCost = 10
	return math.ceil( distance * perRoomCost + baseCost)
end

OnUsed{ "MythDropSpecial",
	function( triggerArgs )
		HideCombatUI()
		DisplayInfoPanelText({ Name = "Mythmaker_Acquired", Duration = 5 })
		PlaySound({ Name = "/Leftovers/Menu Sounds/TextReveal2" })

		thread( PlayVoiceLines, GlobalVoiceLines.GainedMythPower )

		AdjustColorGrading({ Name = "Team11", Duration = 1.0 })
		local loopingSoundId = PlaySound({ Name = "/Leftovers/Menu Sounds/StoryRecapTextAppear" })
		SetVolume({ Id = MythmakeSoundId, Value = 0.3 })

		wait(4.5)

		ShowCombatUI()
		AdjustColorGrading({ Name = "Off", Duration = 1.0 })
		StopSound({ Id = loopingSoundId, Duration = 0.3 })

	end
}

function GetRampedConsumableData( consumableData, rarity )
	-- TODO(Dexter) Determinism?
	local rampedData = DeepCopyTable( consumableData )
	local rarityMultiplier = 1
	if rarity ~= nil and rampedData.RarityLevels[rarity] then
		local rarityData = rampedData.RarityLevels[rarity]
		rarityMultiplier = RandomFloat(rarityData.MinMultiplier, rarityData.MaxMultiplier)
	end

	for key, value in pairs( rampedData ) do
		rampedData[key] = GetProcessedValue(value, false, rarityMultiplier)
	end
	if rampedData.UseFunctionArgs ~= nil then
		for key, value in pairs( rampedData.UseFunctionArgs ) do
			rampedData.UseFunctionArgs[key] = GetProcessedValue(value, false, rarityMultiplier)
		end
	end

	ExtractValues( CurrentRun.Hero, rampedData, rampedData )
	if rampedData.HealCostPerPercent ~= nil then
		rampedData.Cost = round(rampedData.HealCostPerPercent * rampedData.HealFraction * 100)
	end
	if rampedData.CostPerMetaPoint ~= nil then
		rampedData.Cost = round(rampedData.CostPerMetaPoint * rampedData.AddMetaPoints)
	end

	if rampedData.UseFunctionArgs ~= nil then
		if rampedData.UseFunctionName ~= nil then
			if rampedData.UseFunctionArgs.TraitName ~= nil then
				local processedTraitData =  GetProcessedTraitData(CurrentRun.Hero, rampedData.UseFunctionArgs.TraitName)
				SetTraitTextData( processedTraitData )
				rampedData.TraitData = processedTraitData
			end
		end
		if rampedData.UseFunctionNames ~= nil then
			for i, data in pairs(rampedData.UseFunctionArgs) do
				if data.TraitName ~= nil then
					local processedTraitData =  GetProcessedTraitData(CurrentRun.Hero, data.TraitName)
					SetTraitTextData( processedTraitData )
					rampedData.TraitData = processedTraitData
				end
			end
		end
	end

	return rampedData
end

function SacrificeHealth( args )
	EquipWeapon({ Name = "SelfSacrificeWeapon", DestinationId = CurrentRun.Hero.ObjectId })
	FireWeaponFromUnit({ Weapon = "SelfSacrificeWeapon", Id = CurrentRun.Hero.ObjectId, DestinationId = CurrentRun.Hero.ObjectId })

	local randomDamageValue = RandomInt( args.SacrificeHealthMin, args.SacrificeHealthMax )
	DamageHero( randomDamageValue, args.MinHealth )
	return randomDamageValue
end

function SacrificeHealthAndHeal( args )
	local healAmount = math.ceil(SacrificeHealth( args ) * args.HealMultiplier)
	wait(1.5)
	local currentHealthFraction = GetHealthFraction({ Id = CurrentRun.Hero.ObjectId })
	if currentHealthFraction < 1.0 then
		RunLifeMethod({ Id = CurrentRun.Hero.ObjectId, Method = "Heal", Parameters = { healAmount, "SacrificeHealthAndHeal", false } })
		thread( InCombatText, CurrentRun.Hero.ObjectId, "PlayerHealed_Amount", 1.5 , { LuaKey = "TempTextData", LuaValue = {Amount = healAmount} })
		thread(UpdateHealthUI)
	end
end

function SacrificeDoubleBoon( args )
	SacrificeHealth( args )
	wait(1.0)
	GiveLoot({ OffsetX = 0 })
	GiveLoot({ OffsetX = 100 })
end