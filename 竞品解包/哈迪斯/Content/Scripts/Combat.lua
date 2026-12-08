OnProjectileReflect{
	function( triggerArgs )
		FireWeaponFromUnit({ Weapon = "ParryAttack", AutoEquip = true, Id = unitId, DestinationId = CurrentRun.Hero.ObjectId })
		thread( ParryAttackPresentation, triggerArgs.triggeredById )

		local reflectRumble =
		{
			{ ScreenPreWait = 0, Fraction = 0.25, Duration = 0.2 },
		}
		thread( DoRumble, reflectRumble )
	end
}

OnWeaponFired{ "RangedWeapon",
	function( triggerArgs )
		if IsInfiniteAmmoTraitActive() then
			RunWeaponMethod({ Id = CurrentRun.Hero.ObjectId, Weapon = "RangedWeapon", Method = "RefillAmmo" })
		end

		if RandomChance( GetTotalHeroTraitValue("ReturnAmmoChance") ) then
			RunWeaponMethod({ Id = CurrentRun.Hero.ObjectId, Weapon = "RangedWeapon", Method = "AddAmmo", Parameters = { 1 } })
			thread( InCombatText, CurrentRun.Hero.ObjectId, "GainedAmmo" )
		end

		local ammo = GetWeaponProperty({ Id = CurrentRun.Hero.ObjectId, WeaponName = "RangedWeapon", Property = "Ammo" })
		if ammo == 0 then
			RangedLastAmmoPresentation()
		end
		UpdateAmmoUI()
	end
}

OnDamaged{ "EnemyTeam",
	function( triggerArgs )

		local sourceWeaponData = WeaponData[triggerArgs.SourceWeapon]
		local victim = triggerArgs.VictimTable
		local attacker = triggerArgs.AttackerTable

		thread( CheckWallSlamPowers, victim, triggerArgs )
		thread( CheckOnDamagedPowers, victim, attacker, triggerArgs )

		CreateHealthBar( victim )

		ProcessHealthBuffer(victim, triggerArgs.DamageAmount, triggerArgs)
		thread( UpdateHealthBar, victim, triggerArgs.DamageAmount, triggerArgs )

		if not victim.SkipDamageText then
			thread( DisplayDamageText, victim, triggerArgs )

			if victim.HealthBuffer and victim.HealthBuffer > 0 then
				thread( ArmorDamagePresentation, triggerArgs )
			else
				thread( DamagePresentation, triggerArgs )
			end
			thread( SpecialHitPresentation, triggerArgs )
			thread( WallHitPresentation, victim, triggerArgs )
		end

		if triggerArgs.DamageAmount ~= nil and triggerArgs.SourceId == CurrentRun.Hero.ObjectId then
			if CurrentRun.Hero.RallyHealth.Store > 0 then
				local rallyHeal = triggerArgs.DamageAmount * CurrentRun.Hero.RallyHealth.DamageDealtHeal
				rallyHeal = math.min(rallyHeal, CurrentRun.Hero.RallyHealth.Store)
				if rallyHeal > CurrentRun.Hero.RallyHealth.MaxRallyHealthPerHit then
					rallyHeal = CurrentRun.Hero.RallyHealth.MaxRallyHealthPerHit
				end
				CurrentRun.Hero.RallyHealth.Store = CurrentRun.Hero.RallyHealth.Store - rallyHeal
				RunLifeMethod({ Id = CurrentRun.Hero.ObjectId, Method = "Heal", Parameters = { rallyHeal, "RallyHeal", true }})
				thread(UpdateHealthUI)
			end
		end

		if sourceWeaponData ~= nil and sourceWeaponData.DamageVoiceLines ~= nil then
			thread( PlayVoiceLines, sourceWeaponData.DamageVoiceLines, true )
		end

		local currentHealthFraction = triggerArgs.VictimHealthFraction
		if victim.LowHealthVoiceLines ~= nil then
			if currentHealthFraction < (victim.LowHealthVoiceLineThreshold or 1.0) then
				thread( PlayVoiceLines, victim.LowHealthVoiceLines, nil, victim )
			end
		end
		if victim.CriticalHealthVoiceLines ~= nil then
			if currentHealthFraction < (victim.CriticalHealthVoiceLineThreshold or 1.0) then
				thread( PlayVoiceLines, victim.CriticalHealthVoiceLines, nil, victim )
			end
		end

		if triggerArgs.Killed and triggerArgs.ImpactAngle >= 0 and victim.DeathForce ~= nil  then
			ApplyForce({ Id = victim.ObjectId, Speed = victim.DeathForce, Angle = triggerArgs.ImpactAngle })
		end

		if sourceWeaponData ~= nil and sourceWeaponData.CauseLeap then
			victim.NeedsRetreatLeap = true
		elseif victim.DefaultAIData ~= nil then
			if victim.DefaultAIData.LeapRetreatAtHealthPercent and currentHealthFraction <= victim.DefaultAIData.LeapRetreatAtHealthPercent then
				victim.NeedsRetreatLeap = true
			elseif victim.DefaultAIData.RetreatLeapWhenHitChance and RandomChance(victim.DefaultAIData.RetreatLeapWhenHitChance) and triggerArgs.SourceId == CurrentRun.Hero.ObjectId then
				victim.NeedsRetreatLeap = true
			elseif victim.DefaultAIData.FlankLeapWhenHit and triggerArgs.SourceId == CurrentRun.Hero.ObjectId then
				victim.NeedsFlankLeap = true
			end
		end

		if victim.AggroSpawnsOnHit then
			local spawnIds = GetIds({ Name = "Spawner"..victim.ObjectId })
			for k, id in pairs(spawnIds) do
				if ActiveEnemies[id] ~= nil and IsAlive({ Id = id }) then
					AggroUnit(ActiveEnemies[id])
				end
			end
		end

		if victim.OnDamagedFunctionName ~= nil then
			local onDamagedFunction = _G[victim.OnDamagedFunctionName]
			onDamagedFunction( victim )
		end

		if victim.OnFinalDamageFunctionName ~= nil and triggerArgs.VictimHealth <= 0 then
			local onFinalDamagedFunction = _G[victim.OnFinalDamageFunctionName]
			onFinalDamagedFunction( victim )
		end

	end
}

function DrainRallyHealth()
	if CurrentRun.Hero.RallyHealth.RallyDecayRateSeconds <= 0 then
		CurrentRun.Hero.RallyHealth.Store = 0
		return
	end
	local initialEnterState = CurrentRun.Hero.RallyHealth.State
	CurrentRun.Hero.RallyHealth.State = "Wait"
	if initialEnterState ~= nil and initialEnterState ~= "Idle" then
		return
	end

	local tickRate = 0.1
	local drainRate = 0
	while CurrentRun.Hero.RallyHealth.Store >= 0 do
		if CurrentRun.Hero.RallyHealth.State == nil or CurrentRun.Hero.RallyHealth.State =="Wait" then
			wait(CurrentRun.Hero.RallyHealth.RallyDecayHold)
			 CurrentRun.Hero.RallyHealth.State = "Draining"
			drainRate = tickRate * CurrentRun.Hero.RallyHealth.Store / CurrentRun.Hero.RallyHealth.RallyDecayRateSeconds
		elseif  CurrentRun.Hero.RallyHealth.State == "Draining" then
			CurrentRun.Hero.RallyHealth.Store = CurrentRun.Hero.RallyHealth.Store - drainRate
			thread(UpdateRallyHealthUI)
		end
		wait(tickRate)
	end
	CurrentRun.Hero.RallyHealth.State = "Idle"
end

function RemoveRallyHealth()
	CurrentRun.Hero.RallyHealth.Store = 0
	CurrentRun.Hero.RallyHealth.State = "Idle"
end

function ProcessHealthBuffer( enemy, damageAmount, damageEventArgs )
	if enemy.HealthBuffer ~= nil and enemy.HealthBuffer > 0 then
		local healthBufferDamageMultiplier = 1

		for i, data in pairs(GetHeroTraitValues("HealthBufferDamageMultiplier")) do
			if data.ValidWeapons == nil or Contains( data.ValidWeapons, damageEventArgs.SourceWeapon ) then
				healthBufferDamageMultiplier = healthBufferDamageMultiplier + data.Multiplier - 1
			end
		end

		if damageEventArgs.IsCrit then
			healthBufferDamageMultiplier = healthBufferDamageMultiplier + GetTotalHeroTraitValue( "CriticalHealthBufferMultiplier", { IsMultiplier = true }) - 1
		end

		damageAmount = damageAmount * healthBufferDamageMultiplier
		if (damageAmount - enemy.HealthBuffer) < 0 then
			enemy.HealthBuffer = enemy.HealthBuffer - damageAmount
			SetLifeProperty({ Property = "Health", Value = damageEventArgs.VictimMaxHealth, DestinationId = enemy.ObjectId, DataValue = false })
			damageEventArgs.VictimHealth = damageEventArgs.VictimMaxHealth
		else
			local prevHealthBuffer = enemy.HealthBuffer
			local leftOverDamage = (damageAmount - enemy.HealthBuffer) / healthBufferDamageMultiplier
			SetLifeProperty({ Property = "Health", Value = damageEventArgs.VictimMaxHealth - leftOverDamage, DestinationId = enemy.ObjectId, DataValue = false })
			damageEventArgs.VictimHealth = damageEventArgs.VictimMaxHealth - leftOverDamage
			enemy.HealthBuffer = 0
			DoEnemyHealthBufferDeplete( enemy )
			thread( ArmorBreakPresentation, enemy )
			damageAmount = leftOverDamage + prevHealthBuffer
			SetLifeProperty({ Property = "UseHitFx", Value = true, DestinationId = enemy.ObjectId })
		end
		if damageEventArgs.VictimHealth > 0 then
			damageEventArgs.Killed = false
		end
		damageEventArgs.DamageAmount = damageAmount
	end
end

function DoEnemyHealthBuffered( enemy )
	if enemy.OnHealthBufferedFunctionName ~= nil then
		_G[enemy.OnHealthBufferedFunctionName]( enemy )
	end
	SetUnitProperty({ Property = "ImmuneToStun", Value = true, DestinationId = enemy.ObjectId })
	--SetThingProperty({ Property = "Grip", Value = enemy.HealthBufferedGripBonus, DestinationId = enemy.ObjectId, ValueChangeType = "Add"})
end

function DoEnemyHealthBufferDeplete( enemy )
	if enemy.OnHealthBufferDepleteFunctionName ~= nil then
		_G[enemy.OnHealthBufferDepleteFunctionName]( enemy )
	end
	RemoveOutline({ Id = enemy.ObjectId })
	SetUnitProperty({ Property = "ImmuneToStun", Value = false, DestinationId = enemy.ObjectId })
	--SetThingProperty({ Property = "Grip", Value = -enemy.HealthBufferedGripBonus, DestinationId = enemy.ObjectId, ValueChangeType = "Add"})
end

OnHealed{ "_PlayerUnit",
	function( triggerArgs )
		local healAmount = triggerArgs.HealAmount
		local actualHealAmount = triggerArgs.ActualHealAmount
		local healingSource = triggerArgs.HealingSource
		HealthRecord[healingSource] = (HealthRecord[healingSource] or 0) + actualHealAmount
		CurrentRun.HealthRecord[healingSource] = (CurrentRun.HealthRecord[healingSource] or 0) + healAmount
		CurrentRun.ActualHealthRecord[healingSource] = (CurrentRun.ActualHealthRecord[healingSource] or 0) + actualHealAmount

		if HealthUI.ShowHealingText and actualHealAmount > 0 and not triggerArgs.Silent then
			OnPlayerHealed( triggerArgs )
			thread( UpdateHealthUI, triggerArgs )
		end
	end
}

OnHealed{ "EnemyTeam",
	function( triggerArgs )
		UpdateHealthBar( triggerArgs.TargetTable, -1 * triggerArgs.ActualHealAmount)
		if triggerArgs.ActualHealAmount > 0 and not triggerArgs.Silent then
			DisplayEnemyHealingText( triggerArgs )
		end
	end
}

OnDirectHealthReduction{ "_PlayerUnit",
	function( triggerArgs )
		thread( UpdateHealthUI, triggerArgs )
	end
}
OnDamaged{ "_PlayerUnit",
	function( triggerArgs )

		local sourceWeaponData = WeaponData[triggerArgs.SourceWeapon]
		local victim = triggerArgs.VictimTable
		local attacker = triggerArgs.AttackerTable

		thread( CheckOnDamagedPowers, victim, attacker, triggerArgs )
		local currentHealth = triggerArgs.VictimHealth

		thread( CheckInvulnerabilityFrameTrigger, victim, triggerArgs.DamageAmount )

		if attacker ~= nil and attacker.PlayerInjuredVoiceLines ~= nil then
			local currentHealthFraction = triggerArgs.VictimHealthFraction
			if currentHealthFraction < (victim.PlayerInjuredVoiceLineThreshold or 1.0) then
				thread( PlayVoiceLines, attacker.PlayerInjuredVoiceLines, nil, attacker )
			end
		end

		if triggerArgs.DamageAmount ~= nil then
			local adjustedDamageAmount = triggerArgs.DamageAmount
			if CurrentRun.Hero.RallyHealth.HitsDrainRallyHealthMultiplier then
				CurrentRun.Hero.RallyHealth.Store = CurrentRun.Hero.RallyHealth.Store * CurrentRun.Hero.RallyHealth.HitsDrainRallyHealthMultiplier
			end
			CurrentRun.Hero.RallyHealth.Store = CurrentRun.Hero.RallyHealth.Store + adjustedDamageAmount * CurrentRun.Hero.RallyHealth.ConversionPercent

			local attackerName = triggerArgs.SourceName
			if attackerName ~= nil then
				DamageRecord[attackerName] = (DamageRecord[attackerName] or 0) + adjustedDamageAmount
				CurrentRun.DamageRecord[attackerName] = (CurrentRun.DamageRecord[attackerName] or 0) + adjustedDamageAmount
				GameState.EnemyDamage[attackerName] = (GameState.EnemyDamage[attackerName] or 0) + adjustedDamageAmount
			end
			thread(DrainRallyHealth)
		end

		-- Must be last so changes can be made to triggerArgs
		if math.ceil(currentHealth) ~= math.ceil(currentHealth + triggerArgs.DamageAmount) then
			triggerArgs.DamageAmount = math.ceil(currentHealth + triggerArgs.DamageAmount) - math.ceil(currentHealth)
			HeroDamagePresentation( triggerArgs, sourceWeaponData )
		end


	for i, thresholdData in pairs(GetHeroTraitValues("LowHealthThresholdText")) do
		if triggerArgs.VictimHealthFraction < thresholdData.Threshold and (currentHealth + triggerArgs.DamageAmount) / ( triggerArgs.VictimMaxHealth) >= thresholdData.Threshold then
			thread( LowHealthCombatTextPresentation, victim.ObjectId, thresholdData.Text )
		end
	end

		if not CurrentRun.CurrentRoom.CheckpointInvalidated then
			CurrentRun.CurrentRoom.CheckpointInvalidated = true
			SetConfigOption({ Name = "ValidCheckpoint", Value = false })
			SaveProfile({ ShowSaveSpinner = false })
		end

	end
}

function CheckInvulnerabilityFrameTrigger( victim, damage )
	if damage ~= nil and damage >= victim.InvulnerableFrameThreshold then
		SetPlayerInvulnerable( "Frame" )
		wait( victim.InvulnerableFrameDuration )
		if not victim.IsDead then
			SetPlayerVulnerable( "Frame" )
		end
	end
end

function SetPlayerInvulnerable( flag )
	if flag == nil then
		flag = "Generic"
	end

	CurrentRun.InvulnerableFlags[flag] = true
	SetInvulnerable({ Id = CurrentRun.Hero.ObjectId })
end

function SetPlayerVulnerable( flag )
	if flag == nil then
		flag = "Generic"
	end

	CurrentRun.InvulnerableFlags[flag] = nil
	if IsEmpty( CurrentRun.InvulnerableFlags ) then
		SetVulnerable({ Id = CurrentRun.Hero.ObjectId })
	end
end

function SetPlayerPhasing( flag )
	if HasHeroTraitValue("PermanentNoUnitCollision") then
		return
	end

	if flag == nil then
		flag = "Generic"
	end

	CurrentRun.PhasingFlags[flag] = true
	SetUnitProperty({ DestinationId = CurrentRun.Hero.ObjectId, Property = "CollideWithUnits", Value = false })
end

function SetPlayerUnphasing( flag )
	if HasHeroTraitValue("PermanentNoUnitCollision") then
		return
	end

	if flag == nil then
		flag = "Generic"
	end

	CurrentRun.PhasingFlags[flag] = nil
	if IsEmpty( CurrentRun.PhasingFlags ) then
		SetUnitProperty({ DestinationId = CurrentRun.Hero.ObjectId, Property = "CollideWithUnits", Value = true })
	end
end

function ReactivateLastStand()
	SetLifeProperty({ Property = "LastStandEnabled", Value = true, DestinationId = CurrentRun.Hero.ObjectId})
end

function VulnerableAfterDelay( delay )
	thread( DisableTempInvulnerabilityPresentation, delay )
	wait( delay )
	SetPlayerVulnerable( "TraitInvulnerability" )
end

function ReactivateInvulnerability()
	thread( ActivateTempInvulnerabilityPresentation )
	SetPlayerInvulnerable( "TraitInvulnerability" )
end

function EquipLastStandWeapon()
		local reincarnationTrait = nil
		for k, currentTrait in pairs( CurrentRun.Hero.Traits ) do
			if  currentTrait.Name == "ReincarnationTrait" then
				reincarnationTrait = currentTrait
			end
		end

		local traitData = nil
		if HeroHasTrait("MetaUpgradeLastStandTrait") then
			traitData = TraitData.MetaUpgradeLastStandTrait
		elseif HeroHasTrait("LastStandTrait") then
			traitData = TraitData.LastStandTrait
		elseif reincarnationTrait ~= nil and IsTraitActive(reincarnationTrait) then
			traitData = reincarnationTrait
		end

		local weaponName = nil
		local lastStandHealth = 1
		if traitData ~= nil then
			weaponName = traitData.LastStandWeapon
			for i, propertyChange in pairs(traitData.PropertyChanges) do
				if propertyChange.LifeProperty == "LastStandHealth" then
					lastStandHealth = propertyChange.ChangeValue
				end
			end
		end

		if weaponName ~= nil then
			EquipWeapon({ Name = weaponName, DestinationId = CurrentRun.Hero.ObjectId })
			SetLifeProperty({ Property = "LastStandHealth", Value = lastStandHealth, DestinationId = CurrentRun.Hero.ObjectId })
			SetUnitProperty({ Property = "LastStandWeapon", Value = weaponName, DestinationId = CurrentRun.Hero.ObjectId })
		end
end

OnPreLastStand{ "_PlayerUnit" ,
	function(triggerArgs)
		EquipLastStandWeapon()
	end
}

OnLastStand{ "_PlayerUnit",
	function( triggerArgs )
		if HeroHasTrait("MetaUpgradeLastStandTrait") then
			UseTrait(CurrentRun.Hero, "MetaUpgradeLastStandTrait")
		elseif HeroHasTrait("LastStandTrait") then
			UseTrait(CurrentRun.Hero, "LastStandTrait")
		elseif HeroHasTrait("ReincarnationTrait") then
			UseTrait(CurrentRun.Hero, "ReincarnationTrait")
		end

		thread(PlayerLastStandPresentation, triggerArgs)

		-- If we have any other last stand weapons keep last stand eligibility true
		local hasLastStand = false
		for k, trait in pairs( CurrentRun.Hero.Traits ) do
			if trait.LastStandWeapon ~= nil and IsTraitActive(trait) then
				hasLastStand = true
			end
		end

		if not hasLastStand then

			thread( InCombatText, CurrentRun.Hero.ObjectId, "Hint_LastChance", 1.5, { PreDelay = 0.5 })
			SetLifeProperty({ Property = "LastStandEnabled", Value = false, DestinationId = CurrentRun.Hero.ObjectId})
		else
			SetLifeProperty({ Property = "LastStandEnabled", Value = true, DestinationId = CurrentRun.Hero.ObjectId})
		end
		thread(UpdateHealthUI, triggerArgs)
	end
}

OnCollisionReaction{
	function( triggerArgs )
		local collider = triggerArgs.TriggeredByTable
		local collidee = triggerArgs.CollideeTable
		if collidee ~= nil then
			DoReaction( collidee, collidee.ImpactReaction )
		end
	end
}

OnObstacleCollision{
	function( triggerArgs )
		local collider = triggerArgs.TriggeredByTable
		local collidee = triggerArgs.CollideeTable
		if collider ~= nil and collider.CollisionReaction then
			if collider.CollisionReaction.MinVelocity == nil or triggerArgs.Velocity >= collider.CollisionReaction.MinVelocity then
				DoReaction( collider, collider.CollisionReaction )
			end
		end
	end
}

OnMovementReaction{
	function( triggerArgs )
		local mover = triggerArgs.TriggeredByTable
		local observer = triggerArgs.ObserverTable
		if observer ~= nil then
			DoReaction( observer, observer.MovementReaction )
		end
	end
}

function DoReaction( victim, reaction )

	if victim == nil or reaction == nil then
		return
	end

	if reaction.CausesOcclusion ~= nil then
		SetThingProperty({ Property = "CausesOcclusion", Value = reaction.CausesOcclusion, DestinationId = victim.ObjectId })
	end

	if reaction.Animation ~= nil then
		SetAnimation({ DestinationId = victim.ObjectId, Name = reaction.Animation })
		RecordObjectState( CurrentRun.CurrentRoom, victim.ObjectId, "Animation", reaction.Animation )
	end

	if reaction.ReactionSound ~= nil then
		PlaySound({ Name = reaction.ReactionSound, Id = victim.ObjectId })
	end

	if reaction.Weapon ~= nil then
		if reaction.FireFromSelf then
			FireWeaponFromUnit({ Weapon = reaction.Weapon, AutoEquip = true, Id = victim.ObjectId, DestinationId = victim.ObjectId })
		else
			FireWeaponFromUnit({ Weapon = reaction.Weapon, AutoEquip = true, Id = CurrentRun.Hero.ObjectId, DestinationId = victim.ObjectId })
		end
	end

	if reaction.DropMoney ~= nil then
		CheckMoneyDrop(CurrentRun, CurrentRun.CurrentRoom, victim, reaction.DropMoney)
	end

	if reaction.SpawnObstacle ~= nil or reaction.SpawnRandomObstacle ~= nil then
		thread( SpawnImpactReactionObstacles, victim )
	end

	if reaction.GlobalVoiceLines ~= nil then
		thread( PlayVoiceLines, GlobalVoiceLines[reaction.GlobalVoiceLines], true )
	end

	if reaction.ShakeScreenSpeed then
		ShakeScreen({ Speed = reaction.ShakeScreenSpeed, Distance = reaction.ShakeScreenDistance, FalloffSpeed = reaction.ShakeScreenFalloffSpeed, Duration = reaction.ShakeScreenDuration, })
	end

	if reaction.SwapData ~= nil then
		local newData = ObstacleData[reaction.SwapData]
		local newObject = DeepCopyTable( newData )
		newObject.ObjectId = victim.ObjectId
		AttachLua({ Id = victim.ObjectId, Table = newObject })
		if newObject.SpawnPropertyChanges ~= nil then
			ApplyUnitPropertyChanges( newObject, newObject.SpawnPropertyChanges, true )
		end
		RecordObjectState( CurrentRun.CurrentRoom, victim.ObjectId, "SwapData", reaction.SwapData )
	end

	if reaction.DisappearDuration ~= nil then
		SetAlpha({ Id = victim.ObjectId, Fraction = 0.0, Duration = 0.0 })
		wait( reaction.DisappearDuration, RoomThreadName )
		if victim.ReappearSound ~= nil then
			PlaySound({ Name = victim.ReappearSound, Id = victim.ObjectId })
		end
		SetAlpha({ Id = victim.ObjectId, Fraction = 1.0, Duration = 1.0 })
	end

end

function SpawnImpactReactionObstacles( victim )
	local limit = victim.ImpactReaction.SpawnAmount or 1
	for index = 1, limit, 1 do
		SpawnImpactReactionObstacle( victim )
		local waitTime = RandomFloat( 0.04, 0.08 )
		wait( waitTime )
	end
end

function SpawnImpactReactionObstacle( victim )
	local offsetX = RandomFloat( victim.ImpactReaction.SpawnOffsetXMin, victim.ImpactReaction.SpawnOffsetXMax )
	if CoinFlip() then
		offsetX = offsetX * -1
	end
	local offsetY = RandomFloat( victim.ImpactReaction.SpawnOffsetYMin, victim.ImpactReaction.SpawnOffsetYMax )
	if CoinFlip() then
		offsetY = offsetY * -1
	end

	local obstacleName = victim.ImpactReaction.SpawnObstacle or GetRandomValue( victim.ImpactReaction.SpawnRandomObstacle )
	local obstacleId = SpawnObstacle({ Name = obstacleName, DestinationId = victim.ObjectId, OffsetX = offsetX, OffsetY = offsetY, ForceToValidLocation = true, Group = "Standing", })
	AddToGroup({ Id = obstacleId, Name = "DestructibleGeo"})
	local spawnScale = victim.ImpactReaction.SpawnScale
	if victim.ImpactReaction.SpawnScaleMin ~= nil and victim.ImpactReaction.SpawnScaleMax ~= nil then
		spawnScale = RandomFloat( victim.ImpactReaction.SpawnScaleMin, victim.ImpactReaction.SpawnScaleMax )
	end
	if spawnScale ~= nil then
		SetScale({ Id = obstacleId, Fraction = spawnScale })
	end
	if CoinFlip() then
		FlipHorizontal({ Id = obstacleId })
	end
	if victim.ImpactReaction.SpawnOffsetZ ~= nil then
		AdjustZLocation({ Id = obstacleId, Distance = victim.ImpactReaction.SpawnOffsetZ })
	end
	if victim.ImpactReaction.FallForce ~= nil then
		ApplyUpwardForce({ Id = obstacleId, Speed = -victim.ImpactReaction.FallForce })
	end
end

OnTouchdown{
	function( triggerArgs )

		local touchdowner = triggerArgs.TriggeredByTable
		if touchdowner ~= nil and touchdowner.OnTouchdown ~= nil and touchdowner.OnTouchdown.Weapon ~= nil then
			FireWeaponFromUnit({ Weapon = touchdowner.OnTouchdown.Weapon, AutoEquip = true, Id = CurrentRun.Hero.ObjectId, DestinationId = touchdowner.ObjectId })
		end

	end
}

OnDestroyAny{ "EnemyTeam",
	function( triggerArgs )
		local killer = triggerArgs.KillerTable
		local victim = triggerArgs.VictimTable
		local killingWeapon = triggerArgs.name
		local killedUnitId = triggerArgs.triggeredById
		local killedUnit = triggerArgs.TriggeredByTable

		if killer == nil then
			-- the player was, probably, responsible
			killer = CurrentRun.Hero
		end

		if killer == CurrentRun.Hero  then
			killer.LastKillTime = _worldTime
			if victim ~= nil and victim.RequiredKill then
				AllowShout = true
			end
		end

		local currentRoom = CurrentRun.CurrentRoom
		local challengeEncounter = currentRoom.ChallengeEncounter

		if killedUnit.DestroySpawnsOnDeath then
			local destroyInterval = killedUnit.DestroySpawnsInterval or 0.3
			local spawns = GetIds({ Name = "Spawner"..killedUnitId })
			for k, spawnId in pairs(spawns) do
				Destroy({ Id = spawnId })
				wait( destroyInterval )
			end
		end

		if killedUnit.FuseSpawnsOnDeath then
			local fuseInterval = killedUnit.FuseSpawnsInterval or 0.3
			local spawns = killedUnit.Spawns
			if spawns ~= nil then
				for id, spawn in pairs(spawns) do
					thread(ActivateFuse, spawn)
					wait( fuseInterval )
				end
			end
		end

		if killedUnit.WipeEnemiesOnKill then
			DestroyRequiredKills(true)
		end

		if victim.TraitAnimationAnchors ~= nil then
			for i, anchorId in pairs(victim.TraitAnimationAnchors) do
				Destroy({Id = anchorId})
			end
		end

		StopStatusAnimation( killedUnit )

		if killedUnit.AIAimLine then
			StopUnattachedAnimations({ Id = killedUnitId, Animation = killedUnit.AIAimLine })
		end
		if killedUnit.AttackWarningAnimation ~= nil then
			StopAnimation({ Name = killedUnit.AttackWarningAnimation, DestinationId = killedUnit.AttackWarningDestinationId })
			Destroy({ Id = killedUnit.AttackWarningDestinationId })
		end

		thread( CheckOnDeathPowers, victim, killer, killingWeapon)
		if killedUnit.Name ~= nil then
			IncrementTableValue( GameState.EnemyKills, killedUnit.Name )
			CheckCodexUnlock("Enemies", killedUnit.Name )
			if killedUnit.GenusName and killedUnit.GenusName ~= killedUnit.Name then
				IncrementTableValue( GameState.EnemyKills, killedUnit.GenusName )
				CheckCodexUnlock("Enemies", killedUnit.GenusName )
			end
		end

		if killedUnit.DeathVoiceLines ~= nil then
			thread( PlayVoiceLines, killedUnit.DeathVoiceLines, nil, killedUnit )
		end

		if RequiredKillEnemies[killedUnit.ObjectId] ~= nil and TableLength( RequiredKillEnemies ) > 1 then
			if LastKilledByUnitName ~= nil and LastKilledByUnitName == killedUnit.Name then
				thread( PlayVoiceLines, GlobalVoiceLines.RevengeKillingEnemyVoiceLines, true )
			else
				thread( PlayVoiceLines, GlobalVoiceLines.KillingEnemyVoiceLines, true )
			end
		end

	end
}

function CalculateMeterGain( damageAmount, sourceWeaponData, victim )
	if sourceWeaponData ~= nil and sourceWeaponData.BlockWrathGain then
		return 0
	end
	local meterAmount = damageAmount * CurrentRun.Hero.SuperDamageDealtMultiplier
	if victim == CurrentRun.Hero then
		meterAmount = ( damageAmount / GetLifeProperty({Id = CurrentRun.Hero.ObjectId, Property = "MaxHealth"}) ) * CurrentRun.Hero.SuperDamageTakenMultiplier
	else
		meterAmount = GetNumMetaUpgrades("LimitMetaUpgrade") * meterAmount * MetaUpgradeData.LimitMetaUpgrade.ChangeValue
		meterAmount = meterAmount * GetTotalHeroTraitValue("LimitGainMultiplier", { IsMultiplier = true })
		if victim.MeterMultiplier then
			thread( MarkObjectiveComplete, "BuildSuper" )
			meterAmount = meterAmount * victim.MeterMultiplier
		end
	end
	return meterAmount
end

function DamageHero( amount, minHealth, silent )
	if amount <= 0 then
		return
	end

	if minHealth == nil then
		minHealth = 0
	end

	RunLifeMethod({ Id = CurrentRun.Hero.ObjectId, Method = "ReduceHealth", Parameters = { amount, minHealth, true } })
	if not silent then
		HeroDamagePresentation({ triggeredById = CurrentRun.Hero.ObjectId, DamageAmount = amount })
	end
end

OnWeaponFailedToFire{
	function( triggerArgs )
		local attacker = triggerArgs.TriggeredByTable
		local weaponData = WeaponData[triggerArgs.name]
		if weaponData == nil then
			return
		end

		if attacker ~= nil and not weaponData.SkipAttackNotReadySounds then
			if CheckCountInWindow( "AttackNotReady", 1.0, 5 ) then
				if not Contains(HeroMeleeWeapons, weaponData.Name ) then
					if weaponData.NotReadyText ~= nil and GetWeaponDataValue({ Id = CurrentRun.Hero.ObjectId, WeaponName = weaponData.Name, Property = "Enabled" }) then
						thread( InCombatTextArgs, { TargetId = attacker.ObjectId, Text = weaponData.NotReadyText, SkipRise = true, PreDelay = 0.35, Duration = 1.25, OffsetY = 80, Cooldown = 2.0 } )
					end

				end
				if CurrentDeathAreaRoom ~= nil and CurrentDeathAreaRoom.ExpressiveAnimation ~= nil then
					thread( PlayVoiceLines, HeroVoiceLines.GoofingOffVoiceLines, true )
				else
					thread( PlayVoiceLines, HeroVoiceLines.NotReadyVoiceLines, true )
				end
			end
		end

		if weaponData.NotReadyPulseStoredAmmo then
			for enemyId, enemy in pairs( ActiveEnemies ) do
				if EnemyHealthDisplayAnchors[enemy.ObjectId.."storedAmmo"] ~= nil then
					for k, pipId in pairs( EnemyHealthDisplayAnchors[enemy.ObjectId.."storedAmmo"] ) do
						Flash({ Id = pipId, Speed = 4, MinFraction = 0.5, MaxFraction = 0.6, Color = Color.White, Duration = 0.3 })
						if CheckCountInWindow( "AmmoInEnemy", 1.0, 3 ) then
							thread( InCombatTextArgs, { TargetId = enemyId, Text = weaponData.NotReadyAmmoInEnemyText, SkipRise = true, PreDelay = 0.35, Duration = 2, Cooldown = 3.0 } )
						end
					end
				end
			end
		end

		if weaponData.NotReadyAmmoPackText ~= nil then
			if CheckCountInWindow( "AmmoNotRetrieved", 2.0, 6 ) then
				local ammoIds = GetIdsByType({ Name = "AmmoPack" })
				for k, ammoId in pairs( ammoIds ) do
					thread( InCombatTextArgs, { TargetId = ammoId, Text = weaponData.NotReadyAmmoPackText, SkipRise = true, PreDelay = 0.35, Duration = 2, OffsetY = 140, Cooldown = 3.0 } )
				end
			end
		end

		if CurrentDeathAreaRoom ~= nil and CurrentDeathAreaRoom.ExpressiveAnimation ~= nil then
			if not weaponData.NoExpressiveAnim and CheckCooldown( CurrentDeathAreaRoom.ExpressiveAnimation, 0.8 ) then
				SetAnimation({ Name = CurrentDeathAreaRoom.ExpressiveAnimation, DestinationId = CurrentRun.Hero.ObjectId })
			end
		else
			if weaponData.NotReadySound ~= nil then
				PlaySound({ Name = weaponData.NotReadySound, Id = triggerArgs.triggeredById })
			end
		end

	end
}

function DropStoredAmmo( enemy, weaponData )
	local ammoDelay = weaponData.AmmoDropDelay or 12
	local ammoDivisor = GetTotalHeroTraitValue( "AmmoReclaimTimeDivisor" )
	if ammoDivisor == 0 then
		ammoDivisor = 1
	end
	ammoDelay = math.max(0.1, ammoDelay / ammoDivisor)

	wait( ammoDelay, RoomThreadName )
	if enemy.StoredAmmo ~= nil and enemy.StoredAmmo.Count > 0 then
		enemy.StoredAmmo.ForceMin = 75
		enemy.StoredAmmo.ForceMax = 200
		enemy.StoredAmmo.UpwardForceMin = 500
		enemy.StoredAmmo.UpwardForceMax = 700
		enemy.StoredAmmo.Angle = nil
		CheckAmmoDrop( CurrentRun, enemy.ObjectId, enemy.StoredAmmo, 1 )
		local ammoAnchors = EnemyHealthDisplayAnchors[enemy.ObjectId.."storedAmmo"]
		if ammoAnchors ~= nil and ammoAnchors[#ammoAnchors] ~= nil then
			Destroy({ Id = ammoAnchors[#ammoAnchors] })
			ammoAnchors[#ammoAnchors] = nil
		end
	end
end


OnWeaponCharging{
    function( triggerArgs )

        if triggerArgs.OwnerTable.ObjectId == CurrentRun.Hero.ObjectId then
            CheckPlayerOnFirePowers(triggerArgs.name)
        end
		local weaponData = WeaponData[triggerArgs.name]
		if weaponData == nil then
			return
		end
		if weaponData.RushOverride then
			for i, rushWeaponName in pairs(HeroRushWeapons) do
				SetWeaponProperty({ WeaponName = rushWeaponName, DestinationId = CurrentRun.Hero.ObjectId, Property = "Enabled", Value = false })
			end
		end
		thread( DoWeaponChargeRumble, weaponData )
    end
}

OnWeaponChargeCanceled{
	function( triggerArgs )
		local weaponData = WeaponData[triggerArgs.name]
		if weaponData == nil then
			return
		end

		if weaponData.RushOverride then
			for i, rushWeaponName in pairs(HeroRushWeapons) do
				SetWeaponProperty({ WeaponName = rushWeaponName, DestinationId = CurrentRun.Hero.ObjectId, Property = "Enabled", Value = true })
			end
		end

		StopWeaponSounds( "ChargeCancel", weaponData.Sounds, triggerArgs.OwnerTable )
	end
}

OnPerfectChargeWindowEntered{
	function( triggerArgs )

		Flash({ Id = triggerArgs.OwnerTable.ObjectId, Speed = 0.85, MinFraction = 0.7, MaxFraction = 0.0, Color = Color.White, Duration = 0.2 })
		PlaySound({ Name = "/SFX/Player Sounds/ZagreusBowCriticalTimingFlash", Id = triggerArgs.OwnerTable.ObjectId })

		local weaponData = WeaponData[triggerArgs.name]
		if weaponData == nil then
			return
		end

	end
}

OnWeaponFired{
	function( triggerArgs )
		local weaponData = WeaponData[triggerArgs.name]
		if weaponData == nil then
			return
		end
		if weaponData.RushOverride then
			for i, rushWeaponName in pairs(HeroRushWeapons) do
				SetWeaponProperty({ WeaponName = rushWeaponName, DestinationId = CurrentRun.Hero.ObjectId, Property = "Enabled", Value = true })
			end
		end
		RemoveCritWeapons( triggerArgs.name)
		thread( DoCameraMotion, weaponData.FireCameraMotion )
		thread( DoWeaponScreenshake, weaponData.FireScreenshake, CurrentRun.Hero.ObjectId, triggerArgs.ProjectileName )
		if weaponData.Sounds ~= nil and weaponData.Sounds.FireSounds ~= nil then
			if triggerArgs.IsPerfectCharge then
				CreateAnimation({ Name = "PerfectShotShroud", UseScreenLocation = true, OffsetX = ScreenCenterX, OffsetY = ScreenCenterY })
				DoWeaponSounds( weaponData.Sounds.FireSounds.PerfectChargeSounds, triggerArgs.OwnerTable )
			else
				DoWeaponSounds( weaponData.Sounds.FireSounds.ImperfectChargeSounds, triggerArgs.OwnerTable )
			end
			DoWeaponSounds( weaponData.Sounds.FireSounds, triggerArgs.OwnerTable )
		end
		StopWeaponSounds( "Fired", weaponData.Sounds, triggerArgs.OwnerTable )

		thread( DoWeaponFireSimulationSlow, weaponData )
		thread( DoWeaponNearbyEnemyFireSimulationSlow, weaponData, triggerArgs.OwnerTable )
		thread( DoWeaponFireRumble, weaponData )

		thread( MarkObjectiveComplete, weaponData.CompleteObjectiveOnFire or triggerArgs.name )

		if triggerArgs.IsPerfectCharge then
			thread(MarkObjectiveComplete, "PerfectCharge")
		end
	end
}



function GetPlayerAngle()
	local playerAngleDegrees = GetAngle({ Id = CurrentRun.Hero.ObjectId })
	return playerAngleDegrees
end



OnWeaponCharging{ "SpearWeaponSpin",
	function( triggerArgs )
		DoSpearCharge()
	end
}

function DoSpearCharge()
	local spearDisplayOffsetY = -240
	Rumble({ LeftFraction = 0.45, Duration = 0.3 })

	local spearWeaponStages =
	{
		{ OverrideFire = "SpearWeaponSpin2", Wait = 0.33 },
		{ OverrideFire = "SpearWeaponSpin3", Wait = 0.66 },
	}

	if HeroHasTrait( "SpearSpinChargeLevelTime" ) then
		spearWeaponStages =
			{
				{ OverrideFire = "SpearWeaponSpin2", Wait = 0.2 },
				{ OverrideFire = "SpearWeaponSpin3", Wait = 0.4 },
			}
	end

	local notifyName = "EmptySpearCharge"
	local stageReached = 0
	local maxStage = #spearWeaponStages
	for stage = 1, maxStage do
		local stageData = spearWeaponStages[stage]

		NotifyOnWeaponCharge({ Id = CurrentRun.Hero.ObjectId, Notify = notifyName, WeaponName = "SpearWeaponSpin", ChargeFraction = 0.0, Comparison = "<=", Timeout = stageData.Wait })
		waitUntil( notifyName )
		if not _eventTimeoutRecord[notifyName] then
			EmptySpearCharge( stageReached )
			return
		end

		PlaySound({ Name = "/Leftovers/SFX/AuraOnLoud" })
		Flash({ Id = CurrentRun.Hero.ObjectId, Speed = 4, MinFraction = 0.5, MaxFraction = 0.6, Color = Color.White, Duration = 0.3 })
		local updateString = tostring(stage + 1)
		if stage == maxStage then
			WeaponData.SpearWeaponSpin.MaxChargeText.TargetId = CurrentRun.Hero.ObjectId
			thread( InCombatTextArgs, WeaponData.SpearWeaponSpin.MaxChargeText )
		end
		Rumble({ LeftFraction = 0.45, Duration = 0.3 })

		OverrideWeaponFire({ Id = CurrentRun.Hero.ObjectId, InitialWeaponName = "SpearWeaponSpin", OverrideWeaponName = stageData.OverrideFire })
		stageReached = stage
	end

	NotifyOnWeaponCharge({ Id = CurrentRun.Hero.ObjectId, Notify = notifyName, WeaponName = "SpearWeaponSpin", ChargeFraction = 0.0, Comparison = "<=" })
	waitUntil( notifyName )

	EmptySpearCharge( stageReached )

end

function EmptySpearCharge( stageReached )
	if stageReached >= 1 then
		Rumble({ RightFraction = 0.7, Duration = 0.3 })
	end
	OverrideWeaponFire({ Id = CurrentRun.Hero.ObjectId, InitialWeaponName = "SpearWeaponSpin", OverrideWeaponName = nil })
end

-- Enemy --

function PostFiendPanel( currentRun )
	local notifyName = "ContinueAfterFiendKill"

	NotifyOnPlayerInput({ Notify = notifyName })
	waitUntil( notifyName )
	Delete({ Ids = { ScreenAnchors.FinalBossBackground, ScreenAnchors.FinalBossAnchor } })
	FadeIn({ Duration = 0.5 })
	AdjustFullscreenBloom({ Name = "Off", Duration = 0.5 })
	PanCamera({ Id = CurrentRun.Hero.ObjectId, Duration = 0 })
	FocusCamera({ Duration = 1.0, ZoomType = "Ease", Fraction = 1.0 })
end

function CleanupEnemies()
	for enemyId, enemy in pairs( ActiveEnemies ) do
		CleanupEnemy( enemy )
	end
	ActiveEnemies = {}
	RequiredKillEnemies = {}
	ActiveGroupAIs = {}
	SurroundEnemiesAttacking = {}
	LeapPointsOccupied = {}
	for obstacleId, obstacle in pairs( ActiveObstacles ) do
		if obstacle.AIThreadName ~= nil then
			killTaggedThreads( obstacle.AIThreadName )
		end
		if obstacle.AINotifyName ~= nil then
			killWaitUntilThreads( obstacle.AINotifyName )
		end
	end
end

function CleanupEnemy( enemy )
	killTaggedThreads( enemy.AIThreadName )
	killWaitUntilThreads( enemy.AINotifyName )
	CleanupAimLines( enemy )
	if enemy.DisplayAttackTimer and enemy.AttackTimerId ~= nil then
		Destroy({ Id = enemy.AttackTimerId })
	end
	if enemy.ReloadSoundId ~= nil then
		StopSound({ Id = enemy.ReloadSoundId, Duration = 0.2 })
	end
	RemoveEnemyUI( enemy.ObjectId )
	if enemy.UseBossHealthBar then
		DestroyTextBox({ Id = ScreenAnchors.BossHealthTitle })
		if ScreenAnchors.BossHealthBarPips ~= nil then
			for k, pipId in pairs( ScreenAnchors.BossHealthBarPips ) do
				Destroy({ Id = pipId })
			end
		end
	end
	SurroundEnemiesAttacking[enemy.ObjectId] = nil
end

OnHit{
	function( triggerArgs )
		local attacker = triggerArgs.AttackerTable
		local attackerId = triggerArgs.AttackerId
		local attackerName = triggerArgs.AttackerName
		local attackerWeaponName = triggerArgs.SourceWeapon
		local attackerWeaponData = WeaponData[attackerWeaponName]
		local victim = triggerArgs.VictimTable
		local victimName = triggerArgs.name
		local victimId = triggerArgs.triggeredById

		if victim ~= nil then

			if victim.UseableOnHit then
				UseableOn({ Id = victimId })
			end
			if victim.OnHitAnimation ~= nil then
				SetAnimation({ DestinationId = victimId, Name = victim.OnHitAnimation })
			end
			if victim.FirstOnHitSound ~= nil and victim.FirstOnHitSoundPlayed == nil then
				PlaySound({ Name = victim.FirstOnHitSound, Id = victimId })
				victim.FirstOnHitSoundPlayed = true
			end

			if victim.OnHitShake then
				victim.OnHitShake.Id = victim.ObjectId
				Shake( victim.OnHitShake )
			end

			if CheckImpactReaction( attackerWeaponData, victim ) then
				DoReaction( victim, victim.ImpactReaction )
			end

			thread( CheckOnHitPowers, victim, attacker, triggerArgs )

			if triggerArgs.IsInvulnerable and victim.HitInvulnerableText and victim ~= nil and victim.AIBehavior ~= nil and attackerWeaponData ~= nil and not attackerWeaponData.NoHitInvulnerableText then
				-- Enemy must be fully spawned and active
				thread( InCombatText, victimId, victim.HitInvulnerableText )
			end

			if triggerArgs.IsInvulnerable then
				if victim.InvulnerableVoiceLines then
					thread( PlayVoiceLines, victim.InvulnerableVoiceLines, nil, victim )
				end
				if victim.InvulnerableHitSound ~= nil then
					PlaySound({ Name = victim.InvulnerableHitSound, Id = victim.ObjectId })
				end
				if victim.RepulseOnNearbyInvulnerableHit then
					local distanceToPlayer = GetDistance({ Id = victim.ObjectId, DestinationId = CurrentRun.Hero.ObjectId })
					if distanceToPlayer < victim.RepulseOnNearbyInvulnerableHit then
						RepulseFromObject({ Id = victim.ObjectId })
					end
				end
			end

			if victim.OnHitVoiceLines ~= nil or (victim.OnHitByWeaponVoiceLines ~= nil and victim.OnHitByWeaponVoiceLines[attackerWeaponName] ~= nil) then
				thread( QueueOnHitVoiceLines, victim, attackerWeaponName )
			end

			if victim.TetherIds ~= nil then
				for k, tetherId in ipairs( victim.TetherIds ) do
					if victim.Tethers[k] ~= nil and victim.Tethers[k].OwnerHitVelocity ~= nil then
						ApplyForce({ Id = tetherId, Speed = victim.Tethers[k].OwnerHitVelocity, Angle = RandomFloat( 0, 360 ) })
					end
				end
			end

			if victim == CurrentRun.Hero then
				-- Player hit
				local tempInvulnerabilityTrait = nil
				for k, currentTrait in pairs( CurrentRun.Hero.Traits ) do
					if  currentTrait.Name == "ShieldHitTrait" then
						tempInvulnerabilityTrait = currentTrait
					end
				end

				if tempInvulnerabilityTrait ~= nil and IsTraitActive( tempInvulnerabilityTrait ) then
					PutTraitOnCooldown( tempInvulnerabilityTrait )
					thread( VulnerableAfterDelay, 1 )
				end
			else
				-- Enemy hit
				if victim.CanBeAggroed and victim.IsAggroed == false and attackerId == CurrentRun.Hero.ObjectId then
					AggroUnit( victim )
				end
			end

		end

		DoImpactSound( triggerArgs )

		if attackerWeaponData ~= nil and attackerWeaponData.OnHitFunctionNames ~= nil then
			for k, functionName in pairs( attackerWeaponData.OnHitFunctionNames ) do
				local onHitFunction = _G[functionName]
				thread( onHitFunction, victim, victimId )
			end
		end

	end
}

function QueueOnHitVoiceLines( victim, attackerWeaponName )

	local threadName = "OnHitVO"..victim.ObjectId
	if victim.OnHitVoiceLinesQueueDelay ~= nil and SetThreadWait( threadName, victim.OnHitVoiceLinesQueueDelay ) then
		return
	end
	wait( victim.OnHitVoiceLinesQueueDelay, threadName )

	if not IsAlive({ Id = victim.ObjectId }) then
		return
	end

	if victim.OnHitByWeaponVoiceLines ~= nil and victim.OnHitByWeaponVoiceLines[attackerWeaponName] ~= nil then
		PlayVoiceLines( victim.OnHitByWeaponVoiceLines[attackerWeaponName], true, victim )
	elseif victim.OnHitVoiceLines ~= nil then
		PlayVoiceLines( victim.OnHitVoiceLines, true, victim )
	end

end

OnProjectileDeath{
	function( triggerArgs )

		local victimId = triggerArgs.triggeredById
		local victim = triggerArgs.TriggeredByTable
		local weaponData = WeaponData[triggerArgs.WeaponName]
		local projectileData = ProjectileData[triggerArgs.name]

		if weaponData ~= nil then

			local storeInUnit = victim
			local storeInUnitId = victimId
			if storeInUnit == nil and projectileData ~= nil and projectileData.StoreAmmoInLastHit and triggerArgs.LastHitTable ~= nil then
				storeInUnit = triggerArgs.LastHitTable
				storeInUnitId = storeInUnit.ObjectId
			end

			if weaponData.StoreAmmoOnHit ~= nil and triggerArgs.FireIndex == 0 and ( projectileData == nil or not projectileData.NeverStore ) then
				local storedAmmo = nil
				if storeInUnit == nil then
					storedAmmo = {}
				else
					if storeInUnit.StoredAmmo == nil then
						storeInUnit.StoredAmmo = {}
					end
					storedAmmo = storeInUnit.StoredAmmo
				end

				storedAmmo.Count = storedAmmo.Count or 0
				storedAmmo.Count = storedAmmo.Count + weaponData.StoreAmmoOnHit

				if storeInUnit == nil or IsInvulnerable({ Id = storeInUnit.ObjectId }) or not IsAlive({ Id = storeInUnit.ObjectId }) then
					-- Drop immediately if no victim to store this on or victim can never be killed or already was
					storedAmmo.LocationX = triggerArgs.LocationX
					storedAmmo.LocationY = triggerArgs.LocationY
					if projectileData ~= nil then
						if triggerArgs.KilledVictim then
							storedAmmo.ForceMin = projectileData.AmmoDropKillForceMin
							storedAmmo.ForceMax = projectileData.AmmoDropKillForceMax
						else
							storedAmmo.ForceMin = projectileData.AmmoDropForceMin
							storedAmmo.ForceMax = projectileData.AmmoDropForceMax
						end
					end
					if projectileData ~= nil then
						if triggerArgs.KilledVictim then
							storedAmmo.UpwardForceMin = projectileData.AmmoDropKillUpwardForceMin
							storedAmmo.UpwardForceMax = projectileData.AmmoDropKillUpwardForceMax
						else
							storedAmmo.UpwardForceMin = projectileData.AmmoDropUpwardForceMin
							storedAmmo.UpwardForceMax = projectileData.AmmoDropUpwardForceMax
						end
					end
					storedAmmo.Angle = triggerArgs.Angle
					CheckAmmoDrop( CurrentRun, storeInUnitId, storedAmmo, 1 )
				else
					-- Stored in the victim for later extraction or dropped on death
					local screenId = nil
					local offsetX = 45
					local offsetY = -30
					if storeInUnit.UseBossHealthBar then
						screenId = CreateScreenObstacle({ Name = "BlankObstacle", Group = "Combat_UI_Menu", DestinationId = EnemyHealthDisplayAnchors[storeInUnit.ObjectId] })
						offsetX = 330
						offsetY = -45
					else
						screenId = SpawnObstacle({ Name = "BlankObstacle", Group = "Combat_UI_World", DestinationId = EnemyHealthDisplayAnchors[storeInUnit.ObjectId], TriggerOnSpawn = false, })
					end
					-- Show storage location in enemy health bar
					SetThingProperty({ Property = "SortMode", Value = "Id", DestinationId = screenId })
					EnemyHealthDisplayAnchors[storeInUnit.ObjectId.."storedAmmo"] = EnemyHealthDisplayAnchors[storeInUnit.ObjectId.."storedAmmo"] or {}
					offsetX = offsetX - ( #EnemyHealthDisplayAnchors[storeInUnit.ObjectId.."storedAmmo"] * 22 )
					table.insert( EnemyHealthDisplayAnchors[storeInUnit.ObjectId.."storedAmmo"], screenId )
					Attach({ Id = screenId, DestinationId = EnemyHealthDisplayAnchors[storeInUnit.ObjectId], OffsetX = offsetX, OffsetY = offsetY })
					SetAnimation({ Name = "AmmoIndicatorIcon", DestinationId = screenId })

					thread( DropStoredAmmo, storeInUnit, weaponData )
				end
			end
		end

	end
}

function CheckImpactReaction( attackerWeaponData, victim )
	if attackerWeaponData == nil then
		return false
	end
	local victimImpactReactionData = victim.ImpactReaction
	if victimImpactReactionData == nil then
		return false
	end
	if victim.HitsTaken == nil then
		victim.HitsTaken = 0
	end
	if attackerWeaponData.ImpactReactionHitsOverride then
		victim.HitsTaken = victim.HitsTaken + attackerWeaponData.ImpactReactionHitsOverride
	else
		victim.HitsTaken = victim.HitsTaken + 1
	end
	if victimImpactReactionData.RequiredHitsForImpactReaction and victim.HitsTaken < victimImpactReactionData.RequiredHitsForImpactReaction then
		return false
	end
	return true
end



function GetMaterial( objectName, object )

	if object ~= nil and object.Material ~= nil then
		return object.Material
	end

	for nameFragment, material in pairs( MaterialDefaults ) do
		if string.match( objectName, nameFragment ) then
			return material
		end
	end

	return nil

end

OnDestroyAny{
	function( triggerArgs )

		local victimName = triggerArgs.VictimName
		local destroyerId = triggerArgs.KillerId
		local killingWeaponName = triggerArgs.name
		local currentRoom = CurrentRun.CurrentRoom

		local victim = triggerArgs.VictimTable

		if CurrentRun.Hero.HandlingDeath then
			-- No credit / certain feedback for kills after death
		else
			-- Kill Tracker

			currentRoom.Kills = currentRoom.Kills or {}
			currentRoom.Kills[victimName] = currentRoom.Kills[victimName] or 0
			currentRoom.Kills[victimName] = currentRoom.Kills[victimName] + 1

			if currentRoom.RequiredKillsObject == victimName then
				if currentRoom.Kills[victimName] == currentRoom.RequiredKillsCount then
					if currentRoom.RequiredKillsWeapons == nil or Contains( currentRoom.RequiredKillsWeapons, triggerArgs.name ) then
						thread( PlayVoiceLines, currentRoom.RequiredKillVoiceLines or GlobalVoiceLines[victim.OnKillGlobalVoiceLines], true )
					end
				end
			end

			if victim ~= nil and victim.OnKillGlobalVoiceLines ~= nil then
				if currentRoom.Kills[victimName] >= victim.KillsRequiredForVoiceLines then
					thread( PlayVoiceLines, GlobalVoiceLines[victim.OnKillGlobalVoiceLines], true )
				end
			end

			if killingWeaponName ~= nil and EnemyData[victimName] ~= nil and not victim.SkipModifiers then
				IncrementTableValue( GameState.WeaponKills, killingWeaponName )
				CheckCodexUnlock( "Weapons", killingWeaponName )
				if WeaponData[killingWeaponName] and WeaponData[killingWeaponName].CodexWeaponName and WeaponData[killingWeaponName].CodexWeaponName ~= killingWeaponName then
					local codexName = WeaponData[killingWeaponName].CodexWeaponName
					IncrementTableValue( GameState.WeaponKills, codexName )
					CheckCodexUnlock( "Weapons", codexName )
				end
			end

			CheckAllyKillHelpText( destroyerId, victim )
			CheckOnKillWeaponUpgrades( destroyerId, victim, killingWeaponName )

		end

		if CurrentRun.CurrentRoom.DeathLinks ~= nil then
			local linkedGroup = CurrentRun.CurrentRoom.DeathLinks[triggerArgs.triggeredById]
			Destroy({ Name = linkedGroup })
		end

		if victim ~= nil then

			if ActiveEnemies[victim.ObjectId] ~= nil then
				RecordObjectState( CurrentRun.CurrentRoom, victim.ObjectId, "Destroyed", true )
				LastEnemyKilled = victim
				CleanupEnemy( victim )
			end

			CheckMoneyDrop( CurrentRun, currentRoom, victim, victim.MoneyDropOnDeath )

			if victim.HealDropOnDeath ~= nil and RandomChance(victim.HealDropOnDeath.Chance) then
				DropHealth( victim.HealDropOnDeath.Name, victim.ObjectId, victim.HealDropOnDeath.Radius or 130, 0 )
			end

			if victim.StoredAmmo ~= nil then
				victim.StoredAmmo.ForceMin = 75
				victim.StoredAmmo.ForceMax = 200
				victim.StoredAmmo.UpwardForceMin = 500
				victim.StoredAmmo.UpwardForceMax = 700
				victim.StoredAmmo.Angle = nil
				CheckAmmoDrop( CurrentRun, victim.ObjectId, victim.StoredAmmo )
			end
			CheckMetaPointDrop( currentRoom.Encounter, victim )

			if victim.ReloadSoundId ~= nil then
				StopSound({ Id = victim.ReloadSoundId, Duration = 0.2 })
			end

			if victim.OnDeathShakeScreenSpeed ~= nil then
				local distanceToPlayer = GetDistance({ Id = triggerArgs.triggeredById, DestinationId = CurrentRun.Hero.ObjectId })
				local shakeSpeed = victim.OnDeathShakeScreenSpeed or 0
				local shakeDistance = victim.OnDeathShakeScreenDistance or 0
				local shakeDuration = victim.OnDeathShakeScreenDuration or 0
				if distanceToPlayer > 500 and distanceToPlayer <= 1000 then
					shakeSpeed = shakeSpeed * 0.75
					shakeDistance = shakeDistance * 0.75
					shakeDuration = shakeDuration * 0.75
				elseif distanceToPlayer > 1000 then
					shakeSpeed = shakeSpeed * 0.5
					shakeDistance = shakeDistance * 0.5
					shakeDuration = shakeDuration * 0.5
				end
				ShakeScreen({ Speed = shakeSpeed, Distance = shakeDistance, Duration = shakeDuration, FalloffSpeed = victim.OnDeathShakeScreenFalloff })
			end

			if victim.RespawnInPlaceOnDeath then
				thread( RespawnVictim, victim.Name, victim.ObjectId, victim.RespawnDelay )
			end

			if victim.RespawnAtIdOnDeath then
				thread( RespawnVictim, victim.Name, victim.RespawnAtIdOnDeath, victim.RespawnDelay )
			end

			if victim.SpawnedUnitAnimation ~= nil then
				StopAnimation({ Name = victim.SpawnedUnitAnimation, DestinationId = victim.ObjectId })
			end

			if victim.FuseWarningAnimation then
				StopAnimation({ Name = victim.FuseWarningAnimation, DestinationId = victim.ObjectId })
			end

			thread( HandleTetherParentDeath, victim )

			if victim.SpawnObstacleOnDeath ~= nil then
				local spawnId = SpawnObstacle({ Name = victim.SpawnObstacleOnDeath, Group = "Standing", DestinationId = victim.ObjectId })
				if victim.OnDeathUpwardForce > 0 then
					SetThingProperty({ Property = "OffsetZ", Value = 0, DestinationId = spawnId })
					SetThingProperty({ Property = "StopsProjectiles", Value = true, DestinationId = spawnId })
					SetThingProperty({ Property = "StopsUnits", Value = true, DestinationId = spawnId })
					ApplyUpwardForce({ Id = spawnId, Speed = victim.OnDeathUpwardForce })
					ApplyForce({ Id = spawnId, Speed = RandomFloat( victim.OnDeathRandomForceMin, victim.OnDeathRandomForceMax ), Angle = RandomFloat( 0, 360 ) })
				end
			end

			if victim.GroupAI ~= nil and ActiveGroupAIs[victim.GroupAI] ~= nil then
				RemoveValueAndCollapse( ActiveGroupAIs[victim.GroupAI], victim )
			end

			if victim.OnDeathVoiceLines then
				thread( PlayVoiceLines, victim.OnDeathVoiceLines, nil, victim )
			end

			if victim.OnDeathFunctionName ~= nil then
				local onDeathFunction = _G[victim.OnDeathFunctionName]
				onDeathFunction( victim, victim.OnDeathFunctionArgs )
			end

		end

		ActiveObstacles[triggerArgs.triggeredById] = nil
		ActiveEnemies[triggerArgs.triggeredById] = nil
		if RequiredKillEnemies[triggerArgs.triggeredById] ~= nil then
			RequiredKillEnemies[triggerArgs.triggeredById] = nil
			IncrementTableValue( GameState, "TotalRequiredEnemyKills" )
			notifyExistingWaiters( "RequiredKillEnemyKilled" )
			if IsEmpty( RequiredKillEnemies ) then
				notifyExistingWaiters( "AllRequiredKillEnemiesDead" )
			end
		end

	end
}

function HandleTetherParentDeath( victim )

	if victim.TetherIds == nil then
		return
	end

	for k, id in ipairs( victim.TetherIds ) do
		if victim.OnDeathUpwardForce ~= nil then
			SetThingProperty({ Property = "OffsetZ", Value = 0, DestinationId = id })
			SetThingProperty({ Property = "StopsProjectiles", Value = true, DestinationId = id })
			SetThingProperty({ Property = "StopsUnits", Value = true, DestinationId = id })
			ApplyUpwardForce({ Id = id, Speed = victim.OnDeathUpwardForce })
			ApplyForce({ Id = id, Speed = RandomFloat( victim.OnDeathRandomForceMin, victim.OnDeathRandomForceMax ), Angle = RandomFloat( 0, 360 ) })
		end
		if victim.DestroyTethersOnDeath then
			Destroy({ Id = id })
		end
		if victim.Tethers[k] ~= nil and victim.Tethers[k].ParentDeathAnimation ~= nil then
			SetAnimation({ DestinationId = id, Name = victim.Tethers[k].ParentDeathAnimation })
		end
		wait( 0.04, RoomThreadName )
	end
end

function RespawnVictim( victimName, location, delay )
	wait( delay or 1.0, RoomThreadName )
	DebugPrint({ Text = "Reviving "..victimName })
	local enemyData = EnemyData[victimName]
	local newEnemy = DeepCopyTable( enemyData )
	newEnemy.ObjectId = SpawnUnit({ Name = enemyData.Name, Group = "Standing", DestinationId = location, OffsetX = 0, OffsetY = 0 })
	SetupEnemyObject( newEnemy, CurrentRun )
	thread( PlayVoiceLines, newEnemy.OnRespawnVoiceLines, nil, newEnemy )
end

function CheckOnKillWeaponUpgrades( killerId, victim, killingWeapon )

	local weaponData = WeaponData[killingWeapon]
	if weaponData == nil or victim == nil then
		return
	end

	local totalChance = 0
	local dropCap = {}
	local dropChance = {}
	for i, dropData in pairs(GetHeroTraitValues("DropOnKill")) do
		local checkValidLifeOnKill = ( dropData.ValidEnemies == nil and victim.DropItemsOnDeath ) or (dropData.ValidEnemies ~= nil and Contains( dropData.ValidEnemies, victim.GenusName ) or Contains( dropData.ValidEnemies, victim.Name ))
		if checkValidLifeOnKill then
			IncrementTableValue(dropChance, dropData.Name, dropData.Chance)
			if dropData.DropCap then
				IncrementTableValue(dropCap, dropData.Name, dropData.DropCap)
			else
				-- arbitrarily high value if there's no cap
				IncrementTableValue(dropCap, dropData.Name, 1000)
			end
		end
	end

	for key, dropChances in pairs(dropChance) do
		while dropChances > 0 do
			local validDrop = true
			if LifeOnKillRecord[key] ~= nil and LifeOnKillRecord[key] >= dropCap[key] then
				validDrop = false
				dropChances = 0
			end
			if RandomChance(dropChances) and validDrop then
				local id = SpawnObstacle({ Name = key, DestinationId = victim.ObjectId, Group = "Standing" })
				CreateConsumableItem( id, key, 0)
				ApplyUpwardForce({ Id = id, Speed = RandomFloat( 500, 700 ) })
				ApplyForce({ Id = id, Speed = RandomFloat( 75, 260 ), Angle = RandomFloat( 0, 360 ) })
				PlaySound({ Name = "/Leftovers/Menu Sounds/CoinFlash", Id = id })

				IncrementTableValue( LifeOnKillRecord, key)
			end
			dropChances = dropChances - 1
		end
	end

	if weaponData.LinkedUpgrades ~= nil then
		CheckOnKillWeaponUpgrades( killerId, victim, weaponData.LinkedUpgrades )
	end

end

function DropHealth( healthObjectName, targetId, radius, angle )
	if healValue == nil then
		healValue = 1
	end
	if targetId == nil then
		targetId = CurrentRun.Hero.ObjectId
	end

	local offset = CalcOffset( angle or RandomFloat( 0, 360 ), radius or 5 )
	local healDropId = SpawnObstacle({ Name = healthObjectName, DestinationId = targetId, OffsetX = offset.X, OffsetY = offset.Y, Group = "Standing" })
	local consumableData = ConsumableData[healthObjectName]
	local consumable = GetRampedConsumableData( consumableData )
	consumable.Cost = 0
	AddToGroup({ Id = healDropId, Name = "ConsumableItems" })
	AttachLua({ Id = healDropId, Table = consumable })
	ApplyUpwardForce({ Id = healDropId, Speed = RandomFloat( 500, 700 ) })
	ApplyForce({ Id = healDropId, Speed = RandomFloat( 75, 260 ), Angle = RandomFloat( 0, 360 ) })
	PlaySound({ Name = "/Leftovers/Menu Sounds/CoinFlash", Id = healDropId })
end

OnEffectApply{
	function( triggerArgs )
		for i, traitData in pairs( GetHeroTraitValues("AddOnEffectWeapons")) do
			if triggerArgs.EffectName == traitData.EffectName and (traitData.AffectChance == nil or RandomChance(traitData.AffectChance)) then

				local enemyIsValid = true
				if triggerArgs.TriggeredByTable ~= nil and triggerArgs.TriggeredByTable.Name ~= nil then
					if traitData.IgnoreEnemies ~= nil and ( Contains(traitData.IgnoreEnemies, triggerArgs.TriggeredByTable.Name) or Contains(traitData.IgnoreEnemies, triggerArgs.TriggeredByTable.GenusName)) then
						enemyIsValid = false
					end
				end

				if enemyIsValid then
					FireWeaponFromUnit({ Weapon = traitData.Weapon, Id = CurrentRun.Hero.ObjectId, DestinationId = triggerArgs.triggeredById, AutoEquip = true })
				end
			end
		end
	end
}

function ActivateFuse( enemy )
	if enemy.FuseActivated or not IsAlive({ Id = enemy.ObjectId }) then
		return
	end
	enemy.FuseActivated = true
	ActivateFusePresentation( enemy )
	wait( enemy.FuseDuration )
	if enemy.RespawnInPlaceOnDeath then
		enemy.LastKnownLocationId = SpawnObstacle({ Name = "InvisibleTarget", DestinationId = enemy.ObjectId, Group = "Standing" })
		thread( RespawnBlastCube, enemy.Name, enemy.LastKnownLocationId )
	end
	PostActivatFusePresentation( enemy )
	Destroy({ Id = enemy.ObjectId })
end

function RespawnBlastCube( name, locationId )
	local enemyData = EnemyData[name]
	local newEnemy = DeepCopyTable( enemyData )
	wait( enemyData.RespawnDuration )
	newEnemy.ObjectId = SpawnUnit({ Name = enemyData.Name, Group = "Standing", DestinationId = locationId, OffsetX = 0, OffsetY = 0 })
	SetupEnemyObject( newEnemy, CurrentRun )
	Delete({ Id = locationId })
end

function CheckDashOverride( source )
	if source.RushMaxRangeOverride ~= nil then
		DebugPrint({ Text = "Overriding Rush Weapon in "..source.Name })
		SetWeaponProperty({ WeaponName = "RushWeapon", DestinationId = CurrentRun.Hero.ObjectId, Property = "BlinkMaxRange", Value = source.RushMaxRangeOverride, ValueChangeType = "Absolute" })
	else
		DebugPrint({ Text = "Setting Default Rush Weapon" })
		SetWeaponProperty({ WeaponName = "RushWeapon", DestinationId = CurrentRun.Hero.ObjectId, Property = "BlinkMaxRange", Value = CurrentRun.Hero.RushWeaponMaxRange, ValueChangeType = "Absolute" })
	end
end

function EquipPlayerWeapon( weaponData, args )

	GameState.WeaponsUnlocked[weaponData.Name] = true
	GameState.WeaponsTouched[weaponData.Name] = true

	local heroId = CurrentRun.Hero.ObjectId
	if CurrentRun.CurrentRoom.WeaponKitVoiceLines ~= nil then
		thread( PlayVoiceLines, CurrentRun.CurrentRoom.WeaponKitVoiceLines )
	end
	local newWeaponEquipped = false
	if not CurrentRun.Hero.Weapons[weaponData.Name] then
		newWeaponEquipped = true
	end
	CurrentRun.Hero.Weapons[weaponData.Name] = true
	if weaponData.SecondaryWeapon then
		CurrentRun.Hero.Weapons[weaponData.SecondaryWeapon] = true
	end

	EquipWeapon({ DestinationId = heroId, Name = weaponData.Name })
	local weaponNames = HeroWeaponSets[weaponData.Name]
	if weaponNames ~= nil then
		for k, linkedWeaponName in pairs( weaponNames ) do
			EquipWeapon({ DestinationId = heroId, Name = linkedWeaponName })
		end
	end

	if args ~= nil and args.PreLoadBinks then
		PreLoadBinks({ Names = weaponData.Binks })
	end

	PlaySound({ Name = "/SFX/Menu Sounds/WeaponEquipChunk", Id = heroId })

	for k, weaponName in pairs( HeroMeleeWeapons ) do
		if weaponName ~= weaponData.Name then
			CurrentRun.Hero.Weapons[weaponName] = nil
			if WeaponData[weaponName].SecondaryWeapon then
				CurrentRun.Hero.Weapons[WeaponData[weaponName].SecondaryWeapon] = nil
			end
			UnequipWeapon({ DestinationId = CurrentRun.Hero.ObjectId, Name = weaponName })
			weaponSetNames = HeroWeaponSets[weaponName]
			if weaponSetNames ~= nil then
				for k, linkedWeaponName in pairs( weaponSetNames ) do
					UnequipWeapon({ DestinationId = heroId, Name = linkedWeaponName })
				end
			end
		end
	end

	for k, enemy in pairs( ActiveEnemies ) do
		if enemy.WeaponEquipReactionVoiceLines ~= nil then
			thread( PlayVoiceLines, enemy.WeaponEquipReactionVoiceLines, true, enemy )
		end
	end

	thread( PlayVoiceLines, weaponData.EquipVoiceLines, true )

	if newWeaponEquipped then
		ReapplyWeaponSwitchMetaUpgrades()

		RemoveTrait( CurrentRun.Hero, "UnusedWeaponBonusTrait" )
		if IsWeaponUnused(weaponData.Name) then
			AddTraitToHero({TraitName = "UnusedWeaponBonusTrait"})
		end
	end
end

function FreezeEscape( victim )

	if victim == nil then
		return
	end

	wait(0.1)
	local freezeEscapes = 0
	while GetEffectTimeRemaining({ Id = victim.ObjectId, EffectName = "FreezeStun" }) > 0.0 do

		if victim == CurrentRun.Hero then
			local notifyName = "FreezeEscape"

			NotifyOnControlPressed({ Names = { "Rush", "Shout", "Attack2", "Attack1", "Attack3", "AutoLock" }, Notify = notifyName })
			waitUntil( notifyName )
			freezeEscapes = freezeEscapes + 1
		else
			-- Simulate enemies trying to break free every on an interval
			wait(0.5)
		end

		if freezeEscapes >= 3 then
			victim.TriedToFreezeEscape = true
		end
		ModifyEffect({ Id = victim.ObjectId, Names = { "FreezeStun" }, AddTime = -(victim.FreezeTimeReductionPerInput or 0.5) })
		FreezeEscapeInputPresentation( victim )

		wait(0.1)

	end
end

OnAnyLoad
{
	function( triggerArgs )

		ActiveEnemies = {}
		RequiredKillEnemies = {}
		ActiveGroupAIs = {}
		SurroundEnemiesAttacking = {}
		ActiveObstacles = {}
		ActivatedObjects = {}
		LootObjects = {}

		GlobalCooldowns = {}
		GlobalCounts = {}

	end
}
