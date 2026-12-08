Using "PortraitRespawnFill"
Using "PortraitRespawnFill_Goal"
Using "PortraitRespawnComplete"
Using "StarConnector"

-- |MELEE & RANGED WEAPONS| --

function CheckPlayerOnFirePowers(firedWeaponName)
	if CurrentRun.Hero.OnFireWeapons == nil then
		return
	end

	if CurrentRun.Hero.OnFireWeapons[firedWeaponName] ~= nil then
		for weaponName, v in pairs( CurrentRun.Hero.OnFireWeapons[firedWeaponName] ) do
			FireWeaponFromUnit({ Weapon = weaponName, Id = CurrentRun.Hero.ObjectId, DestinationId = CurrentRun.Hero.ObjectId, AutoEquip = true})
		end
	end
end

function CheckWallSlamPowers( victim, triggerArgs )
	if CurrentRun.Hero.OnSlamWeapons == nil then
		return
	end

	local damageSourceName = triggerArgs.SourceName
	if EnemyData[damageSourceName] == nil and triggerArgs.SourceId ~= CurrentRun.Hero.ObjectId then
		for i, weaponName in pairs( CurrentRun.Hero.OnSlamWeapons ) do
			FireWeaponFromUnit({ Weapon = weaponName, Id = CurrentRun.Hero.ObjectId, DestinationId = victim.ObjectId, AutoEquip = true})
		end
	end
end

function CheckOnHitPowers( victim, attacker, args )
	if victim ~= nil and victim.OnHitWeapons ~= nil then
		local attackerId = nil
		if attacker ~= nil then
			attackerId = attacker.ObjectId
		end

		if attackerId == nil or attacker.TriggersOnHitEffects then
			for onHitWeaponName, onHitWeaponData in pairs( victim.OnHitWeapons ) do
				if type(onHitWeaponData) == "table" then
					if not args.IsInvulnerable or (onHitWeaponData.AllowInvulnerable and args.IsInvulnerable) then
						FireWeaponFromUnit({ Weapon = onHitWeaponName, AutoEquip = true, Id = victim.ObjectId, DestinationId = attackerId })	
					end
				elseif not args.IsInvulnerable then
					FireWeaponFromUnit({ Weapon = onHitWeaponName, AutoEquip = true, Id = victim.ObjectId, DestinationId = attackerId })
				end
			end
		end
	end
end

function CheckOnDamagedPowers( victim, attacker, args )
	local isCrit = args.IsCrit
	local weaponName = args.SourceWeapon
	local currentRun = CurrentRun

	if attacker ~= nil and attacker.OnDamageWeapons ~= nil and ( victim == nil or victim.TriggersOnDamageEffects ) then
		local victimId = nil
		if victim ~= nil then
			victimId = victim.ObjectId
		end

		if attacker.OnDamageWeapons[weaponName] ~= nil then
			for weaponName, weaponData in pairs( attacker.OnDamageWeapons[weaponName] ) do
				if type(weaponData) == "table" then
					if (weaponData.CritOnly and isCrit) or (weaponData.FirstHitOnly and args.FirstInVolley ) then
						FireWeaponFromUnit({ Weapon = weaponName, AutoEquip = true, Id = attacker.ObjectId, DestinationId = victimId, FireFromTarget = weaponData.FireFromVictimLocation})
					elseif not weaponData.CritOnly and not weaponData.FirstHitOnly then
						FireWeaponFromUnit({ Weapon = weaponName, AutoEquip = true, Id = attacker.ObjectId, DestinationId = victimId, FireFromTarget = weaponData.FireFromVictimLocation})
					end
				elseif weaponData then
					FireWeaponFromUnit({ Weapon = weaponName, AutoEquip = true, Id = attacker.ObjectId, DestinationId = victimId })
				end
			end
		end
	end
end

function CheckOnDeathPowers( victim, attacker, weaponName )
	if attacker ~= nil and attacker.OnKillWeapons ~= nil then
		if attacker.OnKillWeapons[weaponName] ~= nil then
			for weaponName, v in pairs( attacker.OnKillWeapons[weaponName] ) do
				FireWeaponFromUnit({ Weapon = weaponName, AutoEquip = true, Id = attacker.ObjectId, DestinationId = victim.ObjectId })
			end
		end
	end

	local attackerId = nil
	if attacker ~= nil then
		attackerId = attacker.ObjectId
	end

	if victim ~= nil and victim.OnDeathWeapons ~= nil then
		for onDeathWeaponName, v in pairs( victim.OnDeathWeapons ) do
			FireWeaponFromUnit({ Weapon = onDeathWeaponName, AutoEquip = true, Id = victim.ObjectId, DestinationId = attackerId})
		end
	end

end


-- |DASH WEAPONS| --
OnWeaponFired{ "ShieldWeaponRush", 
	function(triggerArgs)
		SetPlayerPhasing("ShieldWeaponRush")
	end
}

OnComeToRest{ "_PlayerUnit",
	function( triggerArgs )
		SetPlayerUnphasing("ShieldWeaponRush")
	end
}

OnWeaponFired{ "RamWeapon",
	function(triggerArgs)
		SetPlayerPhasing("RamWeapon")
		ToggleControl({ Names = { "Rush" }, Enabled = false })
		DashManeuver( GetWeaponDataValue({ Id = CurrentRun.Hero.ObjectId, WeaponName = "RamWeapon", Property = "Duration" }) + CurrentRun.Hero.DashManeuverTimeThreshold )
		SetThingProperty({ DestinationId = CurrentRun.Hero.ObjectId, Property = "ImmuneToForce", Value = true })
		SetUnitProperty({ DestinationId = CurrentRun.Hero.ObjectId, Property = "ImmuneToStun", Value = true })
	end
}

OnRamWeaponComplete{ "RamWeapon",
	function(triggerArgs)
		SetPlayerUnphasing("RamWeapon")
		ToggleControl({ Names = { "Rush" }, Enabled = true })
		SetThingProperty({ DestinationId = CurrentRun.Hero.ObjectId, Property = "ImmuneToForce", Value = false })
		SetUnitProperty({ DestinationId = CurrentRun.Hero.ObjectId, Property = "ImmuneToStun", Value = false })
		for i, dashData in pairs(GetHeroTraitValues("DashProperties")) do
			PostProcessDashProperties( dashData )
		end
	end
}

function SetupRamWeapon()
	local hasBeenApplied = false
	for i=1, GetNumMetaUpgrades("StaminaMetaUpgrade") do
		local upgradeData = MetaUpgradeData.StaminaMetaUpgrade
		ApplyMetaUpgrade( upgradeData, true, hasBeenApplied )
		hasBeenApplied = true
	end
end

OnWeaponFired{ "RushWeapon RamWeapon",
	function(triggerArgs)
		for i, dashData in pairs(GetHeroTraitValues("AddRush")) do
			local dashFunction = _G[dashData.FunctionName]
			if dashFunction ~= nil then
				thread( dashFunction )
			end
		end
	end
}

OnWeaponFired{ "RushWeapon RamWeapon",
	function(triggerArgs)
		for i, dashData in pairs(GetHeroTraitValues("DashProperties")) do
			ProcessDashProperties( dashData )
		end
		for i, dashData in pairs(GetHeroTraitValues("DashChargeProperties")) do
			PostProcessDashProperties( dashData )
		end
	end
}


-- for charged dashes
OnWeaponCharging{ "RushWeapon",
	function( triggerArgs )
		for i, dashData in pairs(GetHeroTraitValues("DashChargeProperties")) do
			ProcessDashProperties( dashData )
		end
	end
}

OnWeaponChargeCanceled{ "RushWeapon",
	function(triggerArgs)
		for i, dashData in pairs(GetHeroTraitValues("DashChargeProperties")) do
			PostProcessDashProperties( dashData )
		end
	end
}

function ProcessDashProperties( args )
	if args == nil then
		return
	end
	if args.MoveGraphic then
		SetUnitProperty({ Property = "MoveGraphic", Value = args.MoveGraphic, DestinationId = CurrentRun.Hero.ObjectId })
	end
	if args.StopGraphic then
		SetUnitProperty({ Property = "StopGraphic", Value = args.StopGraphic, DestinationId = CurrentRun.Hero.ObjectId })
	end
	if args.CosmeticRotationSpeed then
		SetUnitProperty({ Property = "CosmeticRotationSpeed", Value = args.CosmeticRotationSpeed, DestinationId = CurrentRun.Hero.ObjectId, DataValue = false })
	end
	if args.ColorGrade then
		AdjustColorGrading({ Name = args.ColorGrade, Duration = args.ColorGradeStartDuration or 0 })
	end
	if args.RadialBlurStrength then
		AdjustRadialBlurStrength({ Fraction = args.RadialBlurStrength, Duration = args.RadialBlurStartDuration or 0 })
	end
	if args.RadialBlurDistance then
		AdjustRadialBlurStrength({ Fraction = args.RadialBlurDistance, Duration = args.RadialBlurStartDuration or 0 })
	end
	if args.FullscreenBloom then
		AdjustFullscreenBloom({ Name = args.FullscreenBloom, Duration = args.FullscreenBloodStartDuration or 0 })
	end
	if args.PauseAudioFilter then
		SetSoundCueValue({ Id = GetMixingId({}), Names = { "Pause" }, Value = 1.0 })
	end
	if args.ElapsedTimeMultiplier then
		SetThingProperty({ Property = "ElapsedTimeMultiplier", Value = args.ElapsedTimeMultiplier, DataValue = false, DestinationNames = { "EnemyTeam" } })
	end
	if args.TimeModifierFraction then
		SetThingProperty({ Property = "TimeModifierFraction", Value = args.TimeModifierFraction, DestinationId = CurrentRun.Hero.ObjectId, DataValue = false })
	end
	if args.SimulationSlowSpeed then
		slowCam = true
		CombatSlow = true
		AdjustSimulationSpeed({ Fraction = args.SimulationSlowSpeed, LerpTime = args.SimulationSlowSpeedLerp or 0 })
	end
end

function PostProcessDashProperties( args )
	if args == nil then
		return
	end
	if args.MoveGraphic then
		SetUnitProperty({ Property = "MoveGraphic", Value = "ZagreusRun", DestinationId = CurrentRun.Hero.ObjectId })
	end
	if args.StopGraphic then
		SetUnitProperty({ Property = "StopGraphic", Value = "ZagreusStop", DestinationId = CurrentRun.Hero.ObjectId })
	end
	if args.CosmeticRotationSpeed then
		SetUnitProperty({ Property = "CosmeticRotationSpeed", Value = 1340, DestinationId = CurrentRun.Hero.ObjectId, DataValue = false })
	end
	if args.ColorGrade then
		AdjustColorGrading({ Name = "Off", Duration = 0.1 })
	end
	if args.FullscreenBloom then
		AdjustFullscreenBloom({ Name = "Off", Duration = 0.1 })
	end
	if args.RadialBlurStrength then
		AdjustRadialBlurStrength({ Fraction = 0, Duration = 0.1 })
	end
	if args.RadialBlurDistance then
		AdjustRadialBlurStrength({ Fraction = 0, Duration = 0.1 })
	end
	if args.PauseAudioFilter then
		SetSoundCueValue({ Id = GetMixingId({}), Names = { "Pause" }, Value = 0.0 })
	end
	if args.ElapsedTimeMultiplier then
		SetThingProperty({ Property = "ElapsedTimeMultiplier", Value = 1.0, DataValue = false, DestinationNames = { "EnemyTeam" } })
	end
	if args.TimeModifierFraction then
		SetThingProperty({ Property = "TimeModifierFraction", Value = 1.0, DestinationId = CurrentRun.Hero.ObjectId, DataValue = false })
	end
	if args.SimulationSlowSpeed then
		slowCam = false
		CombatSlow = false
		AdjustSimulationSpeed({ Fraction = 1.0, LerpTime = args.SimulationSlowSpeedRestoreLerp or 0 })
	end
end

function WalkingRetaliate()
	AddTraitToHero({ TraitName = "AphroditeWalkingRetaliateTrait" })
end

function ZeusDash()
		local targetId = nil
		local range = 500
		local nearestEnemyTarget = GetClosest({ Id = CurrentRun.Hero.ObjectId, DestinationName = "EnemyTeam", IgnoreHomingIneligible = true, Distance = range })
		if nearestEnemyTarget == 0 then
			local randomLightningTargetOffsetX = RandomFloat(-1 * range/2, range/2)
			local randomLightningTargetOffsetY = RandomFloat(-1 * range/2, range/2)
			targetId = SpawnObstacle({ Name = "InvisibleTarget", Group = "Scripting", DestinationId = CurrentRun.Hero.ObjectId, OffsetX = randomLightningTargetOffsetX, OffsetY = randomLightningTargetOffsetY })
		else
			targetId = nearestEnemyTarget
		end
		FireWeaponFromUnit({ Weapon = "LightningDash", Id = CurrentRun.Hero.ObjectId, DestinationId = targetId })
end

function AphroditeDash()
	SetThingProperty({ Property = "ElapsedTimeMultiplier", Value = 0, DataValue = false, DestinationNames = { "EnemyTeam" } })
	SetThingProperty({ Property = "TimeModifierFraction", Value = 0, DestinationId = CurrentRun.Hero.ObjectId, DataValue = false })
	slowCam = true
	CombatSlow = true
	AdjustSimulationSpeed({ Fraction = 0.5, LerpTime = 0 })

	SetUnitProperty({ Property = "Speed", Value = 0.1, ValueChangeType = "Multiply", DestinationId = CurrentRun.Hero.ObjectId })

	waitScreenTime(0.1)	FireWeaponFromUnit({ Weapon = "AphroditeDashMini", AutoEquip = true, Id = CurrentRun.Hero.ObjectId, DestinationId = CurrentRun.Hero.ObjectId })
	waitScreenTime(0.35)
	FireWeaponFromUnit({ Weapon = "AphroditeDashMini", AutoEquip = true, Id = CurrentRun.Hero.ObjectId, DestinationId = CurrentRun.Hero.ObjectId })
	waitScreenTime(0.35)
	FireWeaponFromUnit({ Weapon = "AphroditeDashMini", AutoEquip = true, Id = CurrentRun.Hero.ObjectId, DestinationId = CurrentRun.Hero.ObjectId })
	waitScreenTime(0.35)
	SetUnitProperty({ Property = "Speed", Value = 10, ValueChangeType = "Multiply", DestinationId = CurrentRun.Hero.ObjectId })

	SetThingProperty({ Property = "ElapsedTimeMultiplier", Value = 1.0, DataValue = false, DestinationNames = { "EnemyTeam" } })
	SetThingProperty({ Property = "TimeModifierFraction", Value = 1.0, DestinationId = CurrentRun.Hero.ObjectId, DataValue = false })
	slowCam = false
	CombatSlow = false
	AdjustSimulationSpeed({ Fraction = 1.0, LerpTime = 0 })
end

function ArtemisDash()
	local amount = GetTotalHeroTraitValue("GuaranteedMeleeCrit" )
	AddCritWeapons( amount, "DashDamageIncrease" )
end

function AddCritWeapons( amount, effectName )
	for weaponName, v in pairs( CurrentRun.Hero.Weapons ) do
		if Contains(HeroMeleeWeapons, weaponName) then
			RunWeaponMethod({ Id = CurrentRun.Hero.ObjectId, Weapon = weaponName, Method = "SetGuaranteedCrits", Parameters = { amount } })
			local linkedWeaponNames = LinkedWeaponUpgrades[weaponName]
			if linkedWeaponNames ~= nil then
				for k, linkedWeaponName in pairs( linkedWeaponNames ) do
					RunWeaponMethod({ Id = CurrentRun.Hero.ObjectId, Weapon = linkedWeaponName, Method = "SetGuaranteedCrits", Parameters = { amount } })
				end
			end
			CurrentRun.Hero.GuaranteedCrit[ effectName ] = amount
			CurrentRun.Hero.GuaranteedCritWeapons = ConcatTableValues({ weaponName }, linkedWeaponNames)
		end
	end
	NotifyOnEffectExpired({ Id = CurrentRun.Hero.ObjectId, Notify = effectName.."Expired", EffectName = effectName })
	waitUntil( effectName.."Expired" )
	CurrentRun.Hero.GuaranteedCrit[ effectName ] = nil
	CheckCritWeaponsExpired()
end

function RemoveCritWeapons( firedWeaponName )
	if not IsEmpty(CurrentRun.Hero.GuaranteedCrit) and Contains(CurrentRun.Hero.GuaranteedCritWeapons, firedWeaponName) then
		local key = GetFirstKey(CurrentRun.Hero.GuaranteedCrit)
		CurrentRun.Hero.GuaranteedCrit[key] = CurrentRun.Hero.GuaranteedCrit[key] - 1
		for i, weaponName in pairs(CurrentRun.Hero.GuaranteedCritWeapons) do
			RunWeaponMethod({ Id = CurrentRun.Hero.ObjectId, Weapon = weaponName, Method = "SetGuaranteedCrits", Parameters = { 1 } })
		end
	end
	for effectName, amount in pairs( CurrentRun.Hero.GuaranteedCrit ) do
		if amount <= 0 then
			ClearEffect({Id = CurrentRun.Hero.ObjectId, Name = effectName })
			CurrentRun.Hero.GuaranteedCrit[effectName] = nil
		end
	end
end

function CheckCritWeaponsExpired()
	if IsEmpty(CurrentRun.Hero.GuaranteedCrit) then
		for i, weaponName in pairs(CurrentRun.Hero.GuaranteedCritWeapons) do
			RunWeaponMethod({ Id = CurrentRun.Hero.ObjectId, Weapon = weaponName, Method = "SetGuaranteedCrits", Parameters = { 0 } })
		end
	end
end

function PoseidonDash()
	EquipWeapon({ Name = "WaterBlastDash", DestinationId = CurrentRun.Hero.ObjectId })
	--FireWeaponFromUnit({ Weapon = "WaterBlastDash", Id = CurrentRun.Hero.ObjectId, DestinationId = CurrentRun.Hero.ObjectId })
	wait(0.07)
	FireWeaponFromUnit({ Weapon = "WaterBlastDash", Id = CurrentRun.Hero.ObjectId, DestinationId = CurrentRun.Hero.ObjectId })
end

function HermesDash()
		AddTraitToHero( {TraitName = "HermesBonusSpeedTrait" })
end

OnWeaponFired{ "RushWeapon",
	function( triggerArgs )
		DashManeuver()
	end
}

OnWeaponFired{ "SwordParry",
	function( triggerArgs )
		if HeroHasTrait("SwordCriticalParryTrait") then
			AddCritWeapons( 1000, "SwordPostParryCritical" )
		end
	end
}

function DashManeuver( duration )
	duration = duration or CurrentRun.Hero.DashManeuverTimeThreshold
	local currentWeaponInSlot = GetWeaponInSlot({ Id = CurrentRun.Hero.ObjectId, Slot = "THIRD" })

	local weaponData = WeaponData[currentWeaponInSlot]
	if not weaponData.DashWeapon then
		return
	end

	local dashWeapon = weaponData.DashWeapon
	if weaponData.ExpireDashWeaponOnDash then
		ExpireProjectiles({WeaponName = dashWeapon})
	end

	for i, replaceWeapons in pairs (GetHeroTraitValues("ReplaceMeleeWeapon")) do
		weaponData = WeaponData[replaceWeapons]
	end
	SetWeaponProperty({ WeaponName = dashWeapon, DestinationId = CurrentRun.Hero.ObjectId, Property = "ControlWindow", Value = duration })
	SwapWeapon({ Name = weaponData.Name, SwapWeaponName = dashWeapon, DestinationId = CurrentRun.Hero.ObjectId, RequireCurrentControl = true })
end
