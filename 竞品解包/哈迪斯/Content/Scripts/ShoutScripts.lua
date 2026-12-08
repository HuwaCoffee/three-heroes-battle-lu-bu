
-- |SHOUT WEAPONS| --
function BuildSuperMeter( currentRun, meterAmount )
	if CurrentRun.Hero.SuperActive then
		return
	end
	local lastSuperMeter = currentRun.Hero.SuperMeter
	currentRun.Hero.SuperMeter = currentRun.Hero.SuperMeter + meterAmount

	if currentRun.Hero.SuperMeter >= currentRun.Hero.SuperMeterLimit then
		currentRun.Hero.SuperMeter = currentRun.Hero.SuperMeterLimit
	end

	if math.floor(lastSuperMeter/CurrentRun.Hero.ExMoveThreshold) ~= math.floor(currentRun.Hero.SuperMeter/CurrentRun.Hero.ExMoveThreshold) then
		UpdateSuperDamageBonus()
		PartialSuperReachedPresentation(math.floor(currentRun.Hero.SuperMeter/CurrentRun.Hero.ExMoveThreshold))
	end
	if lastSuperMeter ~= currentRun.Hero.SuperMeter and currentRun.Hero.SuperMeter == currentRun.Hero.SuperMeterLimit then
		FullSuperReachedPresentation()
	end
	UpdateSuperMeter( currentRun )
end

OnWeaponFailedToFire{ "ShoutWeapon",
	function( triggerArgs )
		if CurrentRun.Hero.SuperActive then
			return
		end

		local attacker = triggerArgs.TriggeredByTable
		if attacker.SuperMeter < CurrentRun.Hero.ExMoveThreshold then
			ShoutFailedPresentation( attacker )
		end
	end
}

OnWeaponFired{ "ShoutWeapon",
	function( triggerArgs )
		if CurrentRun.Hero.SuperActive then
			return
		end

		local attacker = triggerArgs.TriggeredByTable
		if IsSuperAvailable( attacker ) then
			PartialSuperUsedPresentation()
			CommenceSuperMove( false )
			UpdateSuperDamageBonus()
			thread( MarkObjectiveComplete, "EXMove" )
		else
			ShoutFailedPresentation( attacker )
		end

	end
}

function IsSuperAvailable( attacker )

	if attacker.SuperMeter < attacker.ExMoveThreshold then
		return false
	end

	return true

end

function CommenceSuperMove( fullSuper )

	CurrentRun.Hero.SuperActive = true

	local currentRun = CurrentRun
	SetPlayerInvulnerable( "SuperMove" )
	local shoutEffects = { }

	for i, shoutData in pairs(GetHeroTraitValues("AddShout")) do
		table.insert(shoutEffects, shoutData)
	end

	if fullSuper then
		FireWeaponFromUnit({ Weapon = "SuperMoveRadialStun", Id = currentRun.Hero.ObjectId, DestinationId = currentRun.Hero.ObjectId, AutoEquip = true })
		if IsEmpty(shoutEffects) then
			DoSuperPresentation( currentRun, {} )
		else
			DoSuperPresentation( currentRun, shoutEffects[1] )
		end
	else
		PlaySound({ Name = "/Leftovers/SFX/MeteorStrikeShort" })
		PlaySound({ Name = "/VO/ZagreusEmotes/EmoteRanged", Id = currentRun.Hero.ObjectId })
	end

	ShoutEffectSoundId = PlaySound({ Name = "/Leftovers/SFX/AscensionUpTheWaterfallSFX", Id = CurrentRun.Hero.ObjectId })

	if IsEmpty(shoutEffects) then
		thread( FireShoutEffects, nil )
	else
		for i, shoutData in pairs(shoutEffects) do
			thread( FireShoutEffects, shoutData.FunctionName )
		end
	end

	local superMeterDecrement = CurrentRun.Hero.ExMoveThreshold
	local superMeterDuration = CurrentRun.Hero.SuperDuration
	if fullSuper then
		superMeterDecrement = CurrentRun.Hero.SuperMeterLimit
		superMeterDuration = CurrentRun.Hero.SuperDuration * (CurrentRun.Hero.SuperMeterLimit / CurrentRun.Hero.ExMoveThreshold + CurrentRun.Hero.FullSuperBonus)
	end
	DecrementSuperMeter( currentRun, superMeterDecrement, superMeterDuration)

	SetPlayerVulnerable( "SuperMove" )
	CurrentRun.Hero.SuperActive = false

	StopSound({ Id = ShoutEffectSoundId, Duration = 0.2 })
end

function DecrementSuperMeter( currentRun, superMeterDecrement, superMeterDuration )
	local elapsedTime = 0
	local totalDecrement = 0
	local tickInterval = superMeterDuration / superMeterDecrement

	-- global variable used for meter feedback
	SuperMeterFull = nil
	EquipWeapon({ Name = "BasicSuperMove", DestinationId = currentRun.Hero.ObjectId })
	SetEffectProperty({ WeaponName = "BasicSuperMove", EffectName = "SuperMoveSpeed", DestinationId = currentRun.Hero.ObjectId, Property = "Duration", Value = superMeterDuration, ValueChangeType = "Absolute" })
	SetEffectProperty({ WeaponName = "BasicSuperMove", EffectName = "ArtemisSuperMoveDamage", DestinationId = currentRun.Hero.ObjectId, Property = "Duration", Value = superMeterDuration, ValueChangeType = "Absolute" })
	SetEffectProperty({ WeaponName = "BasicSuperMove", EffectName = "SuperMoveReflection", DestinationId = currentRun.Hero.ObjectId, Property = "Duration", Value = superMeterDuration, ValueChangeType = "Absolute" })
	SetEffectProperty({ WeaponName = "BasicSuperMove", EffectName = "SuperMoveInvulnerability", DestinationId = currentRun.Hero.ObjectId, Property = "Duration", Value = superMeterDuration, ValueChangeType = "Absolute" })

	thread( WrathBurst )

	while totalDecrement < superMeterDecrement do
		while elapsedTime >= superMeterDuration / superMeterDecrement do
			elapsedTime = elapsedTime - superMeterDuration / superMeterDecrement

			totalDecrement = totalDecrement + 1
			currentRun.Hero.SuperMeter = currentRun.Hero.SuperMeter - 1
			if currentRun.Hero.SuperMeter <= 0 then
				currentRun.Hero.SuperMeter = 0
			end
		end
		UpdateSuperMeterUI()
		elapsedTime = elapsedTime + tickInterval
		wait(tickInterval)
	end

	StopSound({ Id = SuperSoundId, Duration = 0.45 })
	SuperSoundId = nil
	SetSoundCueValue({ Id = GetMixingId({}), Names = { "LowPass" }, Value = 0.0, Duration = 0.25 })
	-- PlaySound({ Name = "/Leftovers/SFX/ImpCrowdCheer" })

end

function FireShoutEffects( superName )

	if superName == nil then
		thread( DefaultShout )
	else
		local shoutFunction = _G[superName]
		if shoutFunction ~= nil then
			thread( shoutFunction )
		end
	end
end

function DefaultShout()
end

function ZeusShout()

	EquipWeapon({ Name = "LightningStrikeX", DestinationId = CurrentRun.Hero.ObjectId })
	AdjustColorGrading({ Name = "ZeusLightning", Duration = 0.2 })

	while CurrentRun.Hero.SuperActive do
		local targetId = nil
		local randomLightningTargetOffsetX = RandomFloat(-300, 300)
		local randomLightningTargetOffsetY = RandomFloat(-300, 300)
		local randomStrikePoint = SpawnObstacle({ Name = "InvisibleTarget", Group = "Scripting", DestinationId = CurrentRun.Hero.ObjectId, OffsetX = randomLightningTargetOffsetX, OffsetY = randomLightningTargetOffsetY })
		local nearestEnemyTarget = GetClosest({ Id = CurrentRun.Hero.ObjectId, DestinationName = "EnemyTeam", Distance = 1000 })
		if nearestEnemyTarget == 0 then
			targetId = randomStrikePoint
		else
			targetId = nearestEnemyTarget
		end
		FireWeaponFromUnit({ Weapon = "LightningStrikeX", Id = CurrentRun.Hero.ObjectId, DestinationId = targetId })
		waitScreenTime(0.1)
	end

	AdjustColorGrading({ Name = "Off", Duration = 0.5 })
end

function AresShout()
	EquipWeapon({ Name = "AresShoutWeapon", DestinationId = CurrentRun.Hero.ObjectId })
	while CurrentRun.Hero.SuperActive do
		local randomLightningTargetOffsetX = RandomFloat(-600, 600)
		local randomLightningTargetOffsetY = RandomFloat(-600, 600)
		local randomStrikePoint = SpawnObstacle({ Name = "InvisibleTarget", Group = "Scripting", DestinationId = CurrentRun.Hero.ObjectId, OffsetX = 0, OffsetY = 0 })
		FireWeaponFromUnit({ Weapon = "AresShoutWeapon", Id = CurrentRun.Hero.ObjectId, DestinationId = randomStrikePoint })
		wait(1.1)
	end
end

function AthenaShout()
	EquipWeapon({ Name = "AthenaShoutWeapon", DestinationId = CurrentRun.Hero.ObjectId })
	while CurrentRun.Hero.SuperActive do
		FireWeaponFromUnit({ Weapon = "AthenaShoutWeapon", Id = CurrentRun.Hero.ObjectId, DestinationId = CurrentRun.Hero.ObjectId })
		wait(5.0)
	end
end

function ArtemisShout()
	EquipWeapon({ Name = "ArtemisShoutWeapon", DestinationId = CurrentRun.Hero.ObjectId })
	while CurrentRun.Hero.SuperActive do
		FireWeaponFromUnit({ Weapon = "ArtemisShoutWeapon", Id = CurrentRun.Hero.ObjectId, DestinationId = CurrentRun.Hero.ObjectId })
		wait(2.2)
	end
end

function AphroditeShout()
	EquipWeapon({ Name = "AphroditeShoutWeapon", DestinationId = CurrentRun.Hero.ObjectId })
	while CurrentRun.Hero.SuperActive do
		FireWeaponFromUnit({ Weapon = "AphroditeShoutWeapon", Id = CurrentRun.Hero.ObjectId, DestinationId = CurrentRun.Hero.ObjectId })
		wait(1.0)
	end
end

function DemeterShout()

end


function PoseidonShout()
	EquipWeapon({ Name = "PoseidonShoutWeapon", DestinationId = CurrentRun.Hero.ObjectId })
	while CurrentRun.Hero.SuperActive do
		FireWeaponFromUnit({ Weapon = "PoseidonShoutWeapon", Id = CurrentRun.Hero.ObjectId, DestinationId = CurrentRun.Hero.ObjectId })
		wait(5.0)
	end
end

function DionysusShout()
	EquipWeapon({ Name = "DionysusShoutWeapon", DestinationId = CurrentRun.Hero.ObjectId })
	while CurrentRun.Hero.SuperActive do
		FireWeaponFromUnit({ Weapon = "DionysusShoutWeapon", Id = CurrentRun.Hero.ObjectId, DestinationId = CurrentRun.Hero.ObjectId })
		wait(5.0)
	end
end

function WrathBurst()
	AddInputBlock({ Name = "Shout" })
	PreWrathBurstPresentation()
	EquipWeapon({ Name = "WrathBlast", DestinationId = CurrentRun.Hero.ObjectId })
	FireWeaponFromUnit({ Weapon = "WrathBlast", Id = CurrentRun.Hero.ObjectId, DestinationId = CurrentRun.Hero.ObjectId })
	PostWrathBurstPresentation()
	RemoveInputBlock({ Name = "Shout" })
end