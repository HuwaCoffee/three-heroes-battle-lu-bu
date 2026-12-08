function CreateHealthBar( newEnemy )

	if newEnemy == nil then
		return
	end
	if newEnemy.HideHealthBar or newEnemy.HasHealthBar then
		return
	end
	newEnemy.HasHealthBar = true

	if newEnemy.UseBossHealthBar then
		return
	end

	local offsetY = -155
	if newEnemy.Scale ~= nil then
		offsetY = offsetY * newEnemy.Scale
	end
	if newEnemy.HealthBarOffsetY then
		offsetY = newEnemy.HealthBarOffsetY
	end

	local backingId = SpawnObstacle({ Name = "EnemyHealthBar", Group = "Combat_UI_World_Backing", DestinationId = newEnemy.ObjectId, OffsetY = offsetY, TriggerOnSpawn = false })
	Attach({ Id = backingId, DestinationId = newEnemy.ObjectId, OffsetY = offsetY })
	SetScaleY({ Id = backingId, Fraction = 1.8 })
	EnemyHealthDisplayAnchors[newEnemy.ObjectId.."back"] = backingId

	-- red health bar
	local screenId = SpawnObstacle({ Name = "EnemyHealthBarFill", Group = "Combat_UI_World", DestinationId = newEnemy.ObjectId, OffsetY = offsetY, TriggerOnSpawn = false })
	Attach({ Id = screenId, DestinationId = newEnemy.ObjectId, OffsetY = offsetY })
	SetScaleY({ Id = screenId, Fraction = 2.5 })
	EnemyHealthDisplayAnchors[newEnemy.ObjectId] = screenId

	local maxHealth = GetLifeProperty({ Id = newEnemy.ObjectId, Property = "MaxHealth" })
	if newEnemy.HealthBuffer and newEnemy.HealthBuffer > 0 then
		newEnemy.MaxHealthBuffer = newEnemy.HealthBuffer
	end

	newEnemy.DisplayedHealthFraction = 1

	newEnemy.BarXScale = 1
	if newEnemy.HealthBarScale ~= nil then
		newEnemy.BarXScale = newEnemy.HealthBarScale
	elseif newEnemy.HealthBarType ~= nil then
		if newEnemy.HealthBarType == "Small" then
			newEnemy.BarXScale = CombatUI.SmallHealthBarScale
		elseif newEnemy.HealthBarType == "Medium" then
			newEnemy.BarXScale = CombatUI.MediumHealthBarScale
		else
			newEnemy.BarXScale = CombatUI.LargeHealthBarScale
		end
	else
		if maxHealth <= CombatUI.SmallHeathBarThreshold then
			newEnemy.BarXScale = CombatUI.SmallHealthBarScale
		elseif maxHealth <= CombatUI.MediumHealthBarThreshold then
			newEnemy.BarXScale = CombatUI.MediumHealthBarScale
		else
			newEnemy.BarXScale = CombatUI.LargeHealthBarScale
		end
	end

	local healthBarLength = newEnemy.BarXScale * 98

	if newEnemy.EliteIcon then
		Destroy({ Id = EnemyHealthDisplayAnchors[newEnemy.ObjectId.."elitebadge"] })
		local eliteBadgeId = SpawnObstacle({ Name = "HealthElite", Group = "Combat_UI_World_Backing", TriggerOnSpawn = false })
		Attach({ Id = eliteBadgeId, DestinationId = screenId, OffsetX = -1 * healthBarLength/2 - 20, OffsetY = 0})
		EnemyHealthDisplayAnchors[newEnemy.ObjectId.."elitebadge"] = eliteBadgeId
	end

	EnemyHealthDisplayAnchors[newEnemy.ObjectId.."scale"] = newEnemy.BarXScale
	SetScaleX({ Id = screenId, Fraction = newEnemy.BarXScale })
	SetScaleX({ Id = backingId, Fraction = newEnemy.BarXScale })
	SetScaleX({ Id = bufferId, Fraction = newEnemy.BarXScale })

	UpdateHealthBarIcons( newEnemy )
end

function UpdateHealthBarIcons( enemy )
	local healthBarLength = 98 * enemy.BarXScale

	if enemy.HealthBuffer and enemy.HealthBuffer > 0 then
		local barPipId = SpawnObstacle({ Name = "BlankObstacle", Group = "Combat_UI_World", TriggerOnSpawn = false })
		SetThingProperty({ Property = "SortMode", Value = "Id", DestinationId = barPipId })
		Attach({ Id = barPipId, DestinationId = EnemyHealthDisplayAnchors[enemy.ObjectId], OffsetX = -healthBarLength/2 + 5, OffsetY = -15})
		SetScale({ Id = barPipId, Fraction = 1 })
		SetAnimation({ Name = "HealthArmored", DestinationId = barPipId })
		EnemyHealthDisplayAnchors[enemy.ObjectId.."armorIcon"] = barPipId
	else
		Destroy({ Id = EnemyHealthDisplayAnchors[enemy.ObjectId.."armorIcon"] })
	end
end

function UpdateHealthBar( enemy, damageAmount, damageEventArgs )
	if damageAmount == nil then
		damageAmount = 0
	end
	local objectId = enemy.ObjectId
	local screenId = EnemyHealthDisplayAnchors[objectId]
	if screenId == nil then
		return
	end

	if (damageEventArgs ~= nil and damageEventArgs.VictimHealth <= 0) or not IsAlive({ Id = objectId }) then
		SetAnimationFrameTarget({ Name = enemy.HealthBarFill or "EnemyHealthBarFill", Fraction = 1, DestinationId = screenId })
		return
	end

	local maxHealth = nil
	local currentHealth = nil
	if damageEventArgs ~= nil then
		maxHealth = round( damageEventArgs.VictimMaxHealth )
		currentHealth = round( damageEventArgs.VictimHealth )
	else
		maxHealth = round(GetLifeProperty({ Id = objectId, Property = "MaxHealth" }))
		currentHealth = round(GetLifeProperty({ Id = objectId, Property = "Health" }))
	end

	if enemy.UseBossHealthBar then
		SetAnimationFrameTarget({ Name = enemy.HealthBarFill or "EnemyHealthBarFill", Fraction = 1 - ( currentHealth / maxHealth ), DestinationId = screenId })
		return
	end

	local displayedHealthPercent = 1
	if enemy.HealthBuffer ~= nil and enemy.HealthBuffer > 0 then
		SetColor({Id = screenId, Color = Color.HealthBuffer })
		displayedHealthPercent = enemy.HealthBuffer / enemy.MaxHealthBuffer
	else
		SetColor({Id = screenId, Color = Color.Red })
		displayedHealthPercent = currentHealth / maxHealth
	end

	local newBar = false
	if enemy.DisplayedHealthFraction < displayedHealthPercent then
		UpdateHealthBarIcons( enemy )
		newBar = true
	end
	enemy.DisplayedHealthFraction = displayedHealthPercent
	SetAnimationFrameTarget({ Name = enemy.HealthBarFill or "EnemyHealthBarFill", Fraction = 1 - displayedHealthPercent, DestinationId = screenId, Instant = newBar })
end

function EnemyHealthBarLost( enemy, targetId )
	local healthBarId = EnemyHealthDisplayAnchors[enemy.ObjectId]
	local target = SpawnObstacle({ Name = "BlankObstacle", Group = "Combat_UI_World" })
	Attach({ Id = target, DestinationId = targetId })
	CreateAnimation({ Name = "SkillProcFeedbackFx", DestinationId = target, GroupName = "Overlay" })
	wait(0.25)
	Destroy({ Id = target })
end

function EnemyHealthBarGained( enemy, targetId )
	local healthBarId = EnemyHealthDisplayAnchors[enemy.ObjectId]
	local target = SpawnObstacle({ Name = "BlankObstacle", Group = "Combat_UI_World" })
	Attach({ Id = target, DestinationId = targetId })
	CreateAnimation({ Name = "SkillProcFeedbackFx", DestinationId = target, GroupName = "Overlay" })
	wait(0.25)
	Destroy({ Id = target })
end

function RemoveEnemyUI( enemyId )
	thread( RemoveEnemyText, enemyId )
	thread( RemoveEnemyHealthBar, enemyId )
end

function RemoveEnemyText( enemyId )
	if EnemyDisplayAnchors[enemyId] then
		local fadeDuration = 0.25
		ModifyTextBox({ Id = EnemyDisplayAnchors[enemyId], FadeTarget = 0.0, FadeDuration = fadeDuration, AutoSetDataProperties = false })
		wait(fadeDuration)
		Destroy({ Id = EnemyDisplayAnchors[enemyId] })
		EnemyDisplayAnchors[enemyId] = nil
	end
end

function RemoveEnemyHealthBar( enemyId )
	if EnemyHealthDisplayAnchors[enemyId.."elitebadge"] then
		Destroy({ Id = EnemyHealthDisplayAnchors[enemyId.."elitebadge"]})
	end

	if EnemyHealthDisplayAnchors[enemyId] then
		local toDestroy = {}
		table.insert( toDestroy, EnemyHealthDisplayAnchors[enemyId] )
		table.insert( toDestroy, EnemyHealthDisplayAnchors[enemyId.."back"] )
		table.insert( toDestroy, EnemyHealthDisplayAnchors[enemyId.."health"] )
		table.insert( toDestroy, EnemyHealthDisplayAnchors[enemyId.."armorIcon"] )

		if EnemyHealthDisplayAnchors[enemyId.."storedAmmo"] ~= nil then
			for k, v in pairs( EnemyHealthDisplayAnchors[enemyId.."storedAmmo"] ) do
				table.insert( toDestroy, v )
			end
		end
		SetScaleY({ Ids = toDestroy, Fraction = 0, Duration = 0.15 })
		if EnemyHealthDisplayAnchors[enemyId.."health"] ~= nil then
			SetScaleX({ Id = EnemyHealthDisplayAnchors[enemyId.."health"], Fraction = 0, Duration = 0.0 })
		end
		if EnemyHealthDisplayAnchors[enemyId.."back"] ~= nil and EnemyHealthDisplayAnchors[enemyId.."scale"] ~= nil then
			SetScaleX({ Id = EnemyHealthDisplayAnchors[enemyId.."back"], Fraction = EnemyHealthDisplayAnchors[enemyId.."scale"] * 1.4, Duration = 0.15 })
		end
		wait(0.15)
		Destroy({ Ids = toDestroy, TriggerOnDestroy = false })
	end
end

function ArmorBreakPresentation( enemy )
	local enemyId = enemy.ObjectId
	local offsetY = -155
	if enemy.Scale ~= nil then
		offsetY = offsetY * enemy.Scale
	end
	if enemy.HealthBarOffsetY then
		offsetY = enemy.HealthBarOffsetY - 18
	end

	CreateAnimation({ Name = "StatusIconVulnerableArmorShatter", DestinationId = enemyId, OffsetX = -50, OffsetY = offsetY })
	CreateAnimation({ Name = "HealthBarArmorShatter", DestinationId = enemyId, OffsetY = offsetY - 35 })
	CreateAnimation({ Name = "ArmorBreak", DestinationId = enemyId })

	local promptId = SpawnObstacle({ Name = "BlankObstacle", Group = "Combat_UI_World", DestinationId = enemyId, OffsetY = offsetY })
	SetThingProperty({ Property = "SortMode", Value = "Id", DestinationId = promptId})
	Attach({ Id = promptId, DestinationId = enemyId, OffsetY = offsetY })
	PlaySound({ Name = "/SFX/Menu Sounds/WeaponUnlockPoof", Id = enemy.ObjectId })
	CreateTextBox({	Id = promptId, Text = "ArmorBreak", Justification = "CENTER",
		ShadowColor = {0, 0, 0, 240}, ShadowOffset = {0, 3}, ShadowBlur = 0,
		OutlineThickness = 0, OutlineColor = {1, 1, 1, 1},
		Font = "AlegreyaSansExtraBoldItalic", FontSize = 16, Color = {255,255,255,255},
		CharacterFadeTime = 0, CharacterFadeInterval = 0, Group = "Combat_UI_World",
		AutoSetDataProperties = false,
		})
	ModifyTextBox({ Id = promptId, ScaleTarget = 6.2, ScaleDuration = 10, AutoSetDataProperties = false })
	Move({ Id = promptId, Distance = 100, Angle = 0, Duration = 1, EaseOut = 1 })

	wait(0.5)
	ModifyTextBox({ Id = promptId, FadeTarget = 0.0, FadeDuration = 0.4, ColorTarget = {1, 0, 0, 1}, ColorDuration = 0.5, AutoSetDataProperties = false })
	wait(1.0)
	DestroyTextBox({ Id = promptId })

end

function PlayerLastStandPresentation( args )
	CombatSlow = true
	wait( 0.06 )
	thread( InCombatText, CurrentRun.Hero.ObjectId, "Hint_ExtraChance", 1.5 )
	if args and args.VictimHealth then
		thread( PlayerLastStandHealingText, args )
	end
	thread( PlayVoiceLines, HeroVoiceLines.LastStandVoiceLines, true )

	local secondChanceFxInTime = 0.08
	local secondChanceFxOutTime = 0.4

	AdjustRadialBlurDistance({ Fraction = 0.25, Duration = 0 })
	AdjustRadialBlurStrength({ Fraction = 0.85, Duration = secondChanceFxInTime  })
	AdjustFrame({ Color = {0,0,0}, Duration = 0, Fraction = 0 })
	AdjustFrame({ Duration = lastKillFxInTime, Fraction = 1.25 })
	AdjustFullscreenBloom({ Name = "DesaturatedLight", Duration = 0 })
	AdjustSimulationSpeed({ Fraction = 0.3, LerpTime = secondChanceFxInTime  })
	PlaySound({ Name = "/SFX/Menu Sounds/GodBoonChoiceConfirm", Id = CurrentRun.Hero.ObjectId })

	waitScreenTime( 1.5 )

	CombatSlow = false
	AdjustRadialBlurStrength({ Fraction = 0, Duration = secondChanceFxOutTime  })
	AdjustFrame({ Duration = secondChanceFxOutTime, Fraction = 0 })
	AdjustFullscreenBloom({ Name = "Off", Duration = secondChanceFxOutTime })
	AdjustSimulationSpeed({ Fraction = 1.0, LerpTime = secondChanceFxOutTime })
	--FocusCamera({  Fraction = CurrentRun.CurrentRoom.ZoomFraction, Duration = secondChanceFxOutTime })
end

function PlayerLastStandHealingText( args )
	waitScreenTime(0.1)
	OnPlayerHealed({ ActualHealAmount = args.VictimHealth })
end

function LowHealthCombatTextPresentation( unitId, text )
	local lowHealthFxInTime = 0.4
	local lowHealthFxOutTime = 0.4

	AdjustRadialBlurDistance({ Fraction = 0.25, Duration = 0 })
	AdjustRadialBlurStrength({ Fraction = 0.85, Duration = lowHealthFxInTime  })
	AdjustFullscreenBloom({ Name = "DesaturatedLight", Duration = 0 })

	thread( InCombatText, unitId, text, 1.75 )
	waitScreenTime( 0.75 )

	AdjustRadialBlurStrength({ Fraction = 0, Duration = lowHealthFxOutTime  })
	AdjustFullscreenBloom({ Name = "Off", Duration = lowHealthFxOutTime })
end

function ArmorRestoredPresentation( enemy )
	local enemyId = enemy.ObjectId
	local offsetY = -155
	if enemy.Scale ~= nil then
		offsetY = offsetY * enemy.Scale
	end
	if enemy.HealthBarOffsetY then
		offsetY = enemy.HealthBarOffsetY
	end

	SetAnimation({ Name = "HealthBarArmorIcon", DestinationId = EnemyHealthDisplayAnchors[enemyId.."armor"] })
	local promptId = SpawnObstacle({ Name = "BlankObstacle", Group = "Combat_UI_World", DestinationId = enemyId, OffsetY = offsetY })
	SetThingProperty({ Property = "SortMode", Value = "Id", DestinationId = promptId})
	Attach({ Id = promptId, DestinationId = enemyId, OffsetY = offsetY })
	CreateTextBox({	Id = promptId, Text = "ARMOR RESTORED!!", Justification = "CENTER",
		ShadowColor = {0, 0, 0, 240}, ShadowOffset = {0, 3}, ShadowBlur = 0,
		OutlineThickness = 0, OutlineColor = {1, 1, 1, 1},
		Font = "CrimsonTextBoldItalic", FontSize = "40", Color = {255,255,255,255},
		CharacterFadeTime = 0, CharacterFadeInterval = 0, Group = "Combat_UI_World",
		AutoSetDataProperties = false
		})
	ModifyTextBox({ Id = promptId, ScaleTarget = 6.2, ScaleDuration = 10, AutoSetDataProperties = false })
	Move({ Id = promptId, Distance = 100, Angle = 0, Duration = 1, EaseOut = 1 })

	wait(0.25)
	ModifyTextBox({ Id = promptId, FadeTarget = 0.0, FadeDuration = 1.5, ColorTarget = {1, 0, 0, 1}, ColorDuration = 0.5, AutoSetDataProperties = false })
	wait(1.5)

	DestroyTextBox({ Id = promptId })
end

EnemyDisplayAnchors = { }
function CreateLevelDisplay( newEnemy, currentRun )

	if newEnemy.HideLevelDisplay or newEnemy.HasLevelDisplay then
		return
	end
	newEnemy.HasLevelDisplay = true

	local offsetY = -150
	if newEnemy.Scale ~= nil then
		offsetY = offsetY * newEnemy.Scale
	end
	if newEnemy.HealthBarOffsetY then
		offsetY = newEnemy.HealthBarOffsetY
	end

	local textBoxAnchor = SpawnObstacle({ Name = "BlankObstacle", Group = "Combat_UI_World", DestinationId = newEnemy.ObjectId, OffsetY = offsetY })
	Attach({ Id = textBoxAnchor, DestinationId = newEnemy.ObjectId, OffsetY = offsetY - 20 })

	local blessings = GetDisplayName({ Text = newEnemy.Nameplate or "" })

	if newEnemy.LevelText ~= nil then
		CreateTextBox({ Id = textBoxAnchor, Text = newEnemy.LevelText, FontSize = 16, Font = "AlegreyaSansSCBold",
			ShadowOffset = {0, 2}, ShadowBlur = 0, ShadowColor = {0,0,0,1}, ShadowOffset = {0, 4}, OutlineThickness = 2, OutlineColor = {0.0, 0.0, 0.0,1}, AutoSetDataProperties = false })
	else
		CreateTextBox({ Id = textBoxAnchor, Text = blessings, FontSize = 16, Font = "AlegreyaSansSCBold",
			ShadowOffset = {0, 2}, ShadowBlur = 0, ShadowColor = {0,0,0,1}, ShadowOffset = {0, 6}, OutlineThickness = 5, OutlineColor = {0.0, 0.0, 0.0,1}, AutoSetDataProperties = false })
	end
	EnemyDisplayAnchors[newEnemy.ObjectId] = textBoxAnchor

	if newEnemy.EliteIcon or ( newEnemy.HealthBuffer ~= nil and newEnemy.HealthBuffer > 0 ) then
		CreateHealthBar( newEnemy )
		UpdateHealthBar( newEnemy )
		newEnemy.Outline.Id = newEnemy.ObjectId
		AddOutline( newEnemy.Outline )
	end
end

OnDestroyAny{ "EnemyTeam",
	function(triggerArgs)
		RemoveEnemyUI( triggerArgs.triggeredById )
	end
}

DamageTextRecord = {}

function DisplayDamageText( victim, triggerArgs )

	if not ConfigOptionCache.ShowDamageNumbers then
		return
	end

	local amount = triggerArgs.DamageAmount
	local isCritical = triggerArgs.IsCrit
	local isTagCombo = triggerArgs.UsedTag
	local hitVulnerable = triggerArgs.HitVulnerability and triggerArgs.VulnerabilityMultiplier > 1
	local sourceId = triggerArgs.SourceId

	if victim == nil then
		return
	end
	if victim.SkipDamageText then
		return
	end
	if victim.BlockSelfDamageNumbers and sourceId == victim.ObjectId then
		return
	end

	local roundedAmount = round( amount )
	local wallHit = false
	local damageSourceName = triggerArgs.SourceName
	if sourceId ~= nil and EnemyData[damageSourceName] == nil and sourceId ~= CurrentRun.Hero.ObjectId and sourceId ~= -1 then
		-- The enemy was damaged by something other than the player or another enemy, can probably assume it was the environment
		wallHit = true
	end
	local offsetY = victim.HealthBarOffsetY or -180
	local damageTextAnchor = SpawnObstacle({ Name = "BlankObstacleNoTimeModifier", DestinationId = victim.ObjectId, Group = "Combat_UI_World", OffsetX = 0, OffsetY = offsetY, TriggerOnSpawn = false, })
	local isSpecialDamage = isCritical or hitVulnerable or wallHit or isTagCombo
	if isSpecialDamage then
		-- enemy takes critical / backstab / wall slam damage
		local randomFontSize = RandomInt( 88, 96 )
		CreateTextBox({
			Id = damageTextAnchor,
			RawText = roundedAmount.."!",
			Justification = "CENTER",
			ShadowBlur = 2, ShadowColor = {0,0,0,1}, ShadowOffset = {2, 2},
			OutlineThickness = 1, OutlineColor = {0.0, 0.0, 0.0,1},
			Color = Color.White,
			Font = "AlegreyaSansSCExtraBold",
			FontSize = randomFontSize,
			AutoSetDataProperties = false,
		})
	else
		-- enemy is damaged
		local randomFontSize = RandomInt( 40, 45 )
		CreateTextBox({
			Id = damageTextAnchor,
			RawText = roundedAmount,
			Justification = "CENTER",
			ShadowBlur = 0, ShadowColor = {0,0,0,1}, ShadowOffset = {2, 2},
			OutlineThickness = 1, OutlineColor = {0,0,0},
			Color = {1,1,1},
			Font = "AlegreyaSansSCExtraBold",
			FontSize = randomFontSize,
			AutoSetDataProperties = false,
		})
	end
	waitScreenTime(0.2)
	local randomDuration = RandomInt( 1.25, 0.5 )
	local randomOffsetX = RandomInt( -120, 120 )
	if wallHit then
		CreateAnimation({ Name = "CriticalHitWallSlam", DestinationId = victim.ObjectId })
	end
	if isSpecialDamage then
		PlaySound({ Name = "/SFX/CriticalHit", Id = victim.ObjectId })
		Shift({ Id = damageTextAnchor, OffsetX = randomOffsetX, OffsetY = -100, Duration = randomDuration * 2, EaseIn = 0.99, EaseOut = 0.1, TimeModifierFraction = 1.0 })
		waitScreenTime(0.1)
		ModifyTextBox({ Id = damageTextAnchor, ScaleTarget = 0.5, ScaleDuration = 0.15, ColorTarget = Color.Yellow, ColorDuration = 0.5, AutoSetDataProperties = false })
	else
		Shift({ Id = damageTextAnchor, OffsetX = randomOffsetX, OffsetY = -100, Duration = randomDuration, EaseIn = 0.99, EaseOut = 0.1, TimeModifierFraction = 1.0 })
		waitScreenTime(0.1)
		ModifyTextBox({ Id = damageTextAnchor, ScaleTarget = 0.75, ScaleDuration = 0.4, ColorTarget = {0,0,0}, ColorDuration = 0.4, AutoSetDataProperties = false })
	end
	if isSpecialDamage then
		waitScreenTime(0.45)
	else
		waitScreenTime(0.2)
	end
	ModifyTextBox({ Id = damageTextAnchor, FadeTarget = 0.0, FadeDuration = 0.25, AutoSetDataProperties = false })
	waitScreenTime(0.25)
	Destroy({ Ids = { damageTextAnchor } })

end

function ParryAttackPresentation( unitId )
	if unitId ~= CurrentRun.Hero.ObjectId then
		return
	end
	PlaySound({ Name = "/Leftovers/Menu Sounds/LevelUpFlash", Id = unitId })
	PlaySound({ Name = "/VO/ZagreusEmotes/EmotePowerAttacking", Id = unitId })
	Flash({ Id = unitId, Speed = 0.85, MinFraction = 0.7, MaxFraction = 0.0, Color = Color.White, Duration = 0.15, ExpireAfterCycle = true })
	thread( InCombatText, unitId, "ParryHit" )
end

-- |COMBAT FEEDBACK| --

function DashSlowCam( unitId )
	if slowCam then
		return
	end
	slowCam = true

	local panTime = 0.003

	AdjustRadialBlurDistance({ Fraction = 0.8, Duration = 0 })
	AdjustRadialBlurStrength({ Fraction = 0.8, Duration = 0 })

	--local collideSimSpeed = 0.005
	local collideSimSpeed = 0.01
	AdjustSimulationSpeed({ Fraction = collideSimSpeed, LerpTime = 0.0 })

	--local collideSimResumeLerp = 0.18
	local collideSimResumeLerp = 0.05
	AdjustSimulationSpeed({ Fraction = 1, LerpTime = collideSimResumeLerp })
	waitScreenTime(0.1)
	slowCam = false
	AdjustRadialBlurDistance({ Fraction = 0.0, Duration = panTime })
	AdjustRadialBlurStrength({ Fraction = 0.0, Duration = panTime })

end

function HitSlow( unitId, damageValueAmount, damageWeapon, damageCrit, damageVulnerability )
	local weaponData = WeaponData[damageWeapon]
	if weaponData == nil or weaponData.HitSimSpeed == nil then
		return
	end
	local hitSimSpeed = weaponData.HitSimSpeed
	local hitSimLerpTime = weaponData.HitSimLerpTime
	local hitSimWait = weaponData.HitSimWait

	if damageCrit then
		hitSimSpeed = hitSimSpeed * 0.8
	end
	if damageVulnerability then
		hitSimSpeed = hitSimSpeed * 0.5
	end

	if slowCam then
		return
	end
	--DebugPrint({ Text = "Hit Slow: "..damageWeapon })
	slowCam = true
	AdjustSimulationSpeed({ Fraction = hitSimSpeed, LerpTime = 0.0 })
	waitScreenTime( hitSimWait )
	AdjustSimulationSpeed({ Fraction = 1, LerpTime = hitSimLerpTime })
	waitScreenTime( weaponData.HitSimLerpTime + 0.02 )
	slowCam = false
end

function ArmorDamagePresentation( args )
	Flash({ Id = EnemyHealthDisplayAnchors[args.triggeredById.."armor"], Speed = 3, MinFraction = 1, MaxFraction = 0, Color = Color.White, Duration = 0.15, ExpireAfterCycle = true })
	Shake({ Id = args.triggeredById, Distance = 10, Speed = 650, Duration = 0.15, Angle = angle })
	Flash({ Id = args.triggeredById, Speed = 2, MinFraction = 1.0, MaxFraction = 0.0, Color = Color.ArmorFlashGold, Duration = 0.24, ExpireAfterCycle = true })
	CreateAnimation({ Name = "HitSparkArmor", DestinationId = args.triggeredById, Scale = 1, OffsetZ = 0 })

	local weaponData = WeaponData[args.SourceWeapon]
	if weaponData ~= nil then
		thread( DoWeaponHitSimulationSlow, args )
		thread( DoWeaponScreenshake, weaponData.HitScreenshake, args.SourceId, args.ProjectileName )
		thread( DoCameraMotion, weaponData.HitCameraMotion )
		thread( DoWeaponHitRumble, weaponData )
	end
end

function DamagePresentation( args )
	Shake({ Id = args.triggeredById, Distance = 20, Speed = 650, Duration = 0.15, Angle = angle })
	Flash({ Id = args.triggeredById, Speed = 0.85, MinFraction = 1.0, MaxFraction = 0.0, Color = Color.Red, Duration = 0.03, ExpireAfterCycle = true })
	local weaponData = WeaponData[args.SourceWeapon]
	if weaponData ~= nil then
		thread( DoWeaponHitSimulationSlow, args )
		thread( DoWeaponScreenshake, weaponData.HitScreenshake, args.SourceId, args.ProjectileName )
		thread( DoCameraMotion, weaponData.HitCameraMotion )
		thread( DoWeaponHitRumble, weaponData )
	end
end

function SpecialHitPresentation( triggerArgs )
	local unitId = triggerArgs.triggeredById
	local unit = triggerArgs.TriggeredByTable
	local isCritical = triggerArgs.IsCrit
	local isTagCombo = triggerArgs.UsedTag
	local hitVulnerable = triggerArgs.HitVulnerability
	local vulnerabilityMultiplier = triggerArgs.VulnerabilityMultiplier
	if isCritical then
		thread( InCombatText, unitId, "CriticalHit", nil, {OffsetY = unit.HealthBarOffsetY} )
		wait(0.3)
	end
	if isTagCombo then
		thread( InCombatText, unitId, "ComboHit", nil, {OffsetY = unit.HealthBarOffsetY} )
		wait(0.3)
	end
	if vulnerabilityMultiplier > 1 and hitVulnerable then
		thread( InCombatText, unitId, "BackstabHit", nil, {OffsetY = unit.HealthBarOffsetY} )
	end
end

function WallHitPresentation( victim, triggerArgs )
	if triggerArgs.SourceId == nil then
		return
	end
	local attacker = triggerArgs.AttackerTable

	if attacker ~= nil and attacker.HitText ~= nil then
		thread( InCombatText, victim.ObjectId, attacker.HitText )
		return
	end

	if triggerArgs.SourceWeapon and WeaponData[triggerArgs.SourceWeapon] and WeaponData[triggerArgs.SourceWeapon].HitText then
		local combatText = WeaponData[triggerArgs.SourceWeapon].HitText
		if not IsAlive({ Id = victim.ObjectId }) then
			thread( PlayVoiceLines, WeaponData[triggerArgs.SourceWeapon].OnDestroyVoiceLines, true )
			if WeaponData[triggerArgs.SourceWeapon].KillText then
				combatText = WeaponData[triggerArgs.SourceWeapon].KillText
			end
			thread( InCombatText, victim.ObjectId, combatText )
		end
		-- thread( InCombatText, victim.ObjectId, combatText )
	else
		local damageSourceName = triggerArgs.SourceName
		if EnemyData[damageSourceName] == nil and triggerArgs.SourceId ~= CurrentRun.Hero.ObjectId then
			-- The enemy was damaged by something other than the player or another enemy, can probably assume it was the environment
			thread( InCombatText, victim.ObjectId, "WallSlamHit" )
		end
	end

	local sourceWeaponData = nil
	if triggerArgs.SourceWeapon ~= nil then
		sourceWeaponData =  WeaponData[triggerArgs.SourceWeapon]
	end

	if sourceWeaponData == nil or not sourceWeaponData.RumbleOnlyOnPlayerHit or ( sourceWeaponData ~= nil and sourceWeaponData.RumbleOnlyOnPlayerHit and victim.ObjectId == CurrentRun.Hero.ObjectId ) then
		local wallHitRumbleParameters =
		{
			{ ScreenPreWait = 0.0, LeftFraction = 0.19, Duration = 0.19 },
		}
		thread( DoRumble, wallHitRumbleParameters )
	end
end

--[[
args are additional arguments held within a table, which can be
ImagePath, Group, LuaKey, LuaValue
]]--
function InCombatText( targetId, combatText, textDuration, args)
	if args == nil then
		args = {}
	end
	args.TargetId = targetId
	args.Text = combatText
	args.Duration = textDuration
	InCombatTextArgs(args)
end

function InCombatTextArgs( args )

	if args.Cooldown ~= nil and not CheckCooldown( args.Text, args.Cooldown ) then
		return
	end

	if args.Duration == nil then
		args.Duration = 0.4
	end
	if args.Group == nil then
		args.Group = "Combat_UI_World"
	end

	wait( args.PreDelay )

	local feedbackRiser = SpawnObstacle({ Name = "BlankObstacleNoTimeModifier", Group = args.Group, DestinationId = args.TargetId, OffsetY = args.OffsetY or -140 , TriggerOnSpawn = false })

	if args.SkipRise then
		Attach({ Id = feedbackRiser, DestinationId = args.TargetId, OffsetY = args.OffsetY or 55 })
	end
	CreateAnimation({  Name = "SkillProcFeedbackFx", DestinationId = feedbackRiser, OffsetY = -10, Scale = 1.0 })

	local textJustification = "CENTER"
	local textOffsetX = 0
	if args.ImagePath ~= nil then
		args.Text = "@"..args.ImagePath.." "..args.Text
		textJustification = "LEFT"
		textOffsetX = -100
	end

	CreateTextBox({
		Id = feedbackRiser, Text = args.Text,
		Justification = textJustification,
		OffsetX = textOffsetX,
		OutlineThickness = 6.0,
		OutlineColor = {0.0, 0.0, 0.0, 1.0},
		Color = {0.95, 0.95, 0.95, 1},
		Font = "AlegreyaSansSCExtraBold",
		FontSize = args.FontSize or 24,
		TextSymbolScale = 0.8,
		LuaKey = args.LuaKey,
		LuaValue = args.LuaValue,
		ShadowOffsetY = 8,
		ShadowOffsetX = 0,
		ShadowBlur = 0,
		ShadowAlpha = 1,
		ShadowColor = {0,0,0,1},
		AutoSetDataProperties = false,
		})

	if not args.SkipRise then
		Move({ Id = feedbackRiser, Angle = 90, Speed = 75 })
	end

	waitScreenTime( args.Duration )
	ModifyTextBox({ Id = feedbackRiser, FadeTarget = 0, FadeDuration = 0.3, AutoSetDataProperties = false, })
	waitScreenTime(0.41)
	Delete({ Id = feedbackRiser })

end

OnWeaponFailedToFire{ "RangedWeapon",
	function( triggerArgs)
		if GetWeaponProperty({ Id = CurrentRun.Hero.ObjectId, WeaponName = "RangedWeapon", Property = "Ammo" }) == 0 then
			RangedFailedNoAmmoPresentation()
		end
	end
}

OnEffectCanceled{
	function( triggerArgs)
		local cancelingWeaponName = triggerArgs.name
		local cancelingWeaponData = WeaponData[cancelingWeaponName]
		local canceledEffectNames = triggerArgs.EffectNames
		if cancelingWeaponData == nil then
			return
		end
		if cancelingWeaponData.CancelEffectSimSlowParameters and IsCancelSimEffectAllowed( cancelingWeaponData, canceledEffectNames ) then
			thread( DoWeaponCancelEffectSimulationSlow, cancelingWeaponData )
		end
		if cancelingWeaponData.Sounds ~= nil then
			DoWeaponSounds( cancelingWeaponData.Sounds.CancelEffectSounds, triggerArgs.TriggeredByTable )
		end
	end
}

function IsCancelSimEffectAllowed( cancelingWeaponData, canceledEffectNames )
	local ignoreEffects = cancelingWeaponData.IgnoreCancelSimOnEffects
	if ignoreEffects == nil then
		return true
	end
	if ContainsAny( ignoreEffects, canceledEffectNames ) then
		return false
	end
	return true
end

OnFreshWeaponFire{
	function( triggerArgs )
		local weaponData = WeaponData[triggerArgs.name]
		if weaponData == nil then
			return
		end

		if weaponData.Sounds ~= nil then
			DoWeaponSounds( weaponData.Sounds.FreshFireSounds, triggerArgs.OwnerTable )
		end
		StopWeaponSounds( "FreshFire", weaponData.Sounds, triggerArgs.OwnerTable )

	end
}

OnWeaponCharging{
	function( triggerArgs )
		local weaponData = WeaponData[triggerArgs.name]
		if weaponData == nil then
			return
		end
		thread( DoCameraMotion, weaponData.ChargeCameraMotion )
		thread( DoWeaponScreenshake, weaponData.ChargeScreenshake, CurrentRun.Hero.ObjectId, triggerArgs.ProjectileName )

		if weaponData.Sounds ~= nil then
			DoWeaponSounds( weaponData.Sounds.ChargeSounds, triggerArgs.OwnerTable )
		end
		StopWeaponSounds( "Charge", weaponData.Sounds, triggerArgs.OwnerTable )
	end
}

OnWeaponTriggerRelease{
		function( triggerArgs )
		local weaponData = WeaponData[triggerArgs.name]
		if weaponData == nil then
			return
		end

		StopWeaponSounds( "TriggerRelease", weaponData.Sounds, triggerArgs.OwnerTable )
	end
}

function DoWeaponScreenshake( screenshakeData, attackerId, projectileName )
	if screenshakeData == nil then
		return
	end

	if projectileName and ProjectileData[projectileName] and ProjectileData[projectileName].CancelCameraShake == true then
		return
	end
	if wrathPresentation then
		return
	end

	if screenshakeData.DynamicAngleOffset then
		screenshakeData.Angle = GetPlayerAngle() + screenshakeData.DynamicAngleOffset
	end
	ShakeScreen( screenshakeData )
end

function DoWeaponSounds( soundData , parentTable )
	if soundData == nil or parentTable == nil then
		return
	end

	for _, soundDatum in pairs(soundData) do
		local inCooldown = soundDatum.Cooldown and not CheckCooldown( soundDatum.Name, soundDatum.Cooldown )
		if not inCooldown and soundDatum.Name ~= nil then
			local soundId = PlaySound({ Name = soundDatum.Name, Id = parentTable.ObjectId })
			-- We only need to store a soundId if they need to be stopped elsewhere
			if soundDatum.StoppedBy ~= nil then
				if parentTable.PlayingSounds == nil then
					parentTable.PlayingSounds = {}
				end
				local soundKey = soundDatum.Name
				if soundDatum.Key ~= nil then
					soundKey = soundDatum.Key
				end
				parentTable.PlayingSounds[soundKey] = soundId
			end
		end
	end
end

function StopWeaponSounds(soundEvent, soundData, parentTable )
	if soundData == nil or parentTable == nil or parentTable.PlayingSounds == nil then
		return
	end
	for _, soundCategory in pairs(soundData) do
		for index, soundElement in pairs(soundCategory) do
			if Contains(soundElement.StoppedBy, soundEvent) then
				local soundKey = soundElement.Name
				if soundElement.Key ~= nil then
					soundKey = soundElement.Key
				end
				StopSound({ Id = parentTable.PlayingSounds[soundKey], Duration = 0.2 })
			end
		end
	end
end

function DoCameraMotion( cameraData )
	if cameraData == nil then
		return
	end
	local defaultZoom = CurrentRun.CurrentRoom.ZoomFraction or 1.0
	local relativeCameraData = ShallowCopyTable( cameraData )
	if relativeCameraData.Fraction ~= nil then
		relativeCameraData.Fraction = relativeCameraData.Fraction * defaultZoom
	end
	waitScreenTime( relativeCameraData.ScreenPreWait )
	if relativeCameraData.ZoomType ~= nil then
		FocusCamera( relativeCameraData )
	else
		PanCamera( relativeCameraData )
	end
	local additionalCameraWait = relativeCameraData.HoldDuration or 0
	if relativeCameraData.RestoreDefaultDuration then
		wait( relativeCameraData.Duration + additionalCameraWait )
		FocusCamera({ Fraction = defaultZoom, Duration = relativeCameraData.RestoreDefaultDuration })
	end
end

function DoWeaponFireSimulationSlow( weaponData )
	if weaponData == nil or weaponData.FireSimSlowParameters == nil then
		return
	end
	if slowCam then
		return
	end
	for k, simData in ipairs( weaponData.FireSimSlowParameters ) do
		waitScreenTime( simData.ScreenPreWait )
		AdjustSimulationSpeed({ Fraction = simData.Fraction, LerpTime = simData.LerpTime })
	end
end

function DoWeaponNearbyEnemyFireSimulationSlow( weaponData, ownerTable )
	if weaponData == nil or weaponData.NearbyEnemyFireSimSlowParameters == nil then
		return
	end
	local nearbyEnemyUnit = GetClosest({ Id = CurrentRun.Hero.ObjectId, DestinationNames = { "GroundEnemies", "FlyingEnemies" }, Distance = weaponData.NearbyEnemyFireSimSlowDistance })
	if nearbyEnemyUnit == 0 then
		return
	end
	if weaponData.Sounds then
		thread( DoWeaponSounds, weaponData.Sounds.NearbyEnemyFireSounds, ownerTable )
	end
	if weaponData.SimSlowBlur then
		thread( DoWeaponRadialBlur, weaponData.SimSlowBlur )
	end
	if slowCam then
		return
	end
	for k, simData in ipairs( weaponData.NearbyEnemyFireSimSlowParameters ) do
		waitScreenTime( simData.ScreenPreWait )
		AdjustSimulationSpeed({ Fraction = simData.Fraction, LerpTime = simData.LerpTime })
	end
end

function DoWeaponCancelEffectSimulationSlow( weaponData )
	if weaponData == nil or weaponData.CancelEffectSimSlowParameters == nil then
		return
	end
	if slowCam then
		return
	end
	for k, simData in ipairs( weaponData.CancelEffectSimSlowParameters ) do
		waitScreenTime( simData.ScreenPreWait )
		AdjustSimulationSpeed({ Fraction = simData.Fraction, LerpTime = simData.LerpTime })
	end
end

function DoWeaponHitSimulationSlow( args )
	local attackerId = args.SourceId
	local defenderId = args.DefenderId
	local weaponData = WeaponData[args.SourceWeapon]
	local damageCrit = args.IsCrit
	local damageVulnerability = args.IsVulnerability
	local defenderData = args.VictimTable
	local projectileData = nil

	if args.ProjectileName ~= nil then
		projectileData = ProjectileData[args.ProjectileName]
	end

	if CombatSlow or weaponData == nil or weaponData.HitSimSlowParameters == nil or ( projectileData and projectileData.CancelSlowFrames == true ) then
		return
	end
	if ( defenderData ~= nil and not defenderData.SimulationSlowOnHit and defenderData.ObjectId ~= CurrentRun.Hero.ObjectId ) then
		return
	end

	CombatSlow = true
	local criticalSlowHoldTime = 0

	for k, simData in ipairs( weaponData.HitSimSlowParameters ) do
		if IncreasePlayerHitPause( args ) then
			if( k == 2) then
				criticalSlowHoldTime = 0.04
			end
		end
		waitScreenTime( simData.ScreenPreWait + criticalSlowHoldTime )
		AdjustSimulationSpeed({ Fraction = simData.Fraction, LerpTime = simData.LerpTime })
	end
	CombatSlow = false
end

function IncreasePlayerHitPause( args )
	if args.IsCrit then
		return true
	end
	if args.IsVulnerability then
		-- return true -- don't increase hit pause for backstabs
	end
	if args.VictimTable ~= nil and args.VictimHealth <= 0 then
		return true
	end

	return false
end

function DoWeaponRadialBlur( blurInfo )
	AdjustRadialBlurDistance({ Fraction = blurInfo.Distance, Duration = blurInfo.FXInTime })
	AdjustRadialBlurStrength({ Fraction = blurInfo.Strength, Duration = blurInfo.FXInTime })
	waitScreenTime( blurInfo.FXHoldTime )
	AdjustRadialBlurDistance({ Fraction = 0, Duration = blurInfo.FXOutTime })
	AdjustRadialBlurStrength({ Fraction = 0, Duration = blurInfo.FXOutTime })
end

function LastKillPresentation( unitId )
	DebugPrint({ Text = "Last Kill Playing" })

	HideCombatUI()
	SetPlayerInvulnerable( "LastKill" )
	waitScreenTime( 0.15 )
	AddInputBlock({ Name = "LastKill" })

	SetThingProperty({ Property = "ElapsedTimeMultiplier", Value = 0.0, DataValue = false, DestinationNames = { "HeroTeam" } })
	thread( LastAttackHold, 0.5 )

	local lastKillFxInTime = 0.08
	local lastKillFxOutTime = 0.4

	AdjustRadialBlurDistance({ Fraction = 0.25, Duration = 0 })
	AdjustRadialBlurStrength({ Fraction = 0.85, Duration = lastKillFxInTime  })
	-- AdjustFrame({ Color = {0,0,0}, Duration = 0, Fraction = 0 })
	AdjustFrame({ Duration = lastKillFxInTime, Fraction = 1.25 })
	AdjustFullscreenBloom({ Name = "LastKillBloom", Duration = 0 })
	AdjustSimulationSpeed({ Fraction = 0.35, LerpTime = lastKillFxInTime  })
	SetInvulnerable({ Id = CurrentRun.Hero.ObjectId })
	--PanCamera({ Id = unitId, Duration = lastKillFxInTime  })
	--FocusCamera({ Fraction = 1.0, ZoomType = "Ease", Duration = lastKillFxInTime * 6  })
	PlaySound({ Name = "/Leftovers/Menu Sounds/PlayerKilledLong_Medium", Id = unitId })

	waitScreenTime( 0.6 )

	AdjustRadialBlurStrength({ Fraction = 0, Duration = lastKillFxOutTime  })
	AdjustFrame({ Duration = lastKillFxOutTime, Fraction = 0 })
	AdjustFullscreenBloom({ Name = "Off", Duration = lastKillFxOutTime })
	AdjustSimulationSpeed({ Fraction = 1.0, LerpTime = lastKillFxOutTime })
	SetPlayerVulnerable( "LastKill" )
	--PanCamera({ Id = CurrentRun.Hero.ObjectId, Duration = 2 })
	--FocusCamera({ Fraction = 1.0, ZoomType = "Ease", Duration = 2 })

	waitScreenTime( 0.2 )
	ShowCombatUI()
end

function LastAttackHold( holdDuration )
	waitScreenTime( holdDuration )
	SetThingProperty({ Property = "ElapsedTimeMultiplier", Value = 1.0, DataValue = false, DestinationNames = { "HeroTeam" } })
	RemoveInputBlock({ Name = "LastKill" })
end

function LastKillPresentationBoss( unitId )
	DebugPrint({ Text = "Boss Kill Presentation" })
end

function HarpyKillPresentation( unit, args )
	DebugPrint({ Text = "Harpy Kill Presentation: " })
	local killerId = CurrentRun.Hero.ObjectId
	local victimId = unit.ObjectId
	local deathPanSettings = args

	AddInputBlock({ Name = "HarpyKillPresentation" })
	ClearCameraClamp({ LerpTime = 0 })
	local cameraPanTime = 1.5
	if deathPanSettings.StartPanTime then
		cameraPanTime = deathPanSettings.StartPanTime
	end
	PanCamera({ Id = victimId, Duration = cameraPanTime })
	FocusCamera({ Fraction = 1.1, Duration = cameraPanTime })
	ZeroMouseTether("HarpyKillPresentation")
	DisableCombatControls()
	HideCombatUI()

	PlaySound({ Name = "/Leftovers/Menu Sounds/EmoteAscended" })

	if IsScreenOpen("Codex") then
		CloseCodexScreen()
	end

	ExpireProjectiles({ })

	if deathPanSettings.StartSound then
		PlaySound({ Name = deathPanSettings.StartSound })
	else
		PlaySound({ Name = "/Leftovers/Menu Sounds/EmoteShocked" })
	end
	SetMusicSection( 10, MusicId )

	SetThingProperty({ Property = "ElapsedTimeMultiplier", Value = 0.0, DataValue = false, DestinationId = killerId })
	SetThingProperty({ Property = "Grip", Value = 99999, DestinationId = victimId })
	thread( VictimDeathHold, victimId, 0.02, 0.5 )
	Flash({ Id = victimId, Speed = 0.01, MinFraction = 1.0, MaxFraction = 1.0, Color = Color.Red, Duration = 0.5, ExpireAfterCycle = true })

	RemoveFromGroup({ Id = killerId, Names = { "Standing" } })
	AddToGroup({ Id = killerId, Name = "Events", DrawGroup = true })
	RemoveFromGroup({ Id = victimId, Name = "Standing" })
	--AddToGroup({ Id = victimId, Name = "Events", DrawGroup = true })

	if deathPanSettings.EndAngle then
		SetGoalAngle({ Id = victimId, Angle = deathPanSettings.EndAngle })
	end

	SetPlayerInvulnerable( "HarpyKillPresentation" )

	-- black out world
	AdjustFrame({ Color = Color.TransparentRed, Duration = 0.0, Fraction = 0 })
	ScreenAnchors.DeathBackground = CreateScreenObstacle({ Name = "rectangle01", Group = "Scripting", X = ScreenCenterX, Y = ScreenCenterY })
	SetScale({ Id = ScreenAnchors.DeathBackground, Fraction = 10 })
	SetColor({ Id = ScreenAnchors.DeathBackground, Color = Color.Black })
	SetAlpha({ Id = ScreenAnchors.DeathBackground, Fraction = 1.0, Duration = 0 })

	thread( DoRumble, { { ScreenPreWait = 0.04, RightFraction = 0.17, Duration = 0.65 }, { ScreenPreWait = 2.8, LeftFraction = 0.3, Duration = 0.6 } } )

	thread( BossDeathFlash, 0.52, 0.3 )

	wait( 0.15 )
	SetAlpha({ Id = killerId, Fraction = 0, Duration = 0.3 })

	wait( cameraPanTime )

	thread( DisplayLocationText, nil, { Text = deathPanSettings.Message or "BiomeClearedMessage", Delay = 0.95, Color = Color.White, FadeColor = Color.LocationTextGold } )

	if deathPanSettings.BatsAfterDeath then
		thread( SendBats, { MinBats = 80, MaxBats = 90, StartX = 0, StartY = 300, MinAngle = 75, MaxAngle = 115, MinSpeed = 400, MaxSpeed = 2000, MinInterval = 0.03, MaxInterval = 0.1, BatGroupName = "CrazyDeathBats" } )
	end

	if deathPanSettings.EndPanTime then
		wait( deathPanSettings.EndPanTime )
	else
		wait( 5.5 )
	end

	SetAlpha({ Id = ScreenAnchors.DeathBackground, Fraction = 0.0, Duration = 0.3 })

	SetThingProperty({ Property = "ElapsedTimeMultiplier", Value = 1.0, DataValue = false, DestinationId = killerId })
	SetAlpha({ Id = killerId, Fraction = 1.00, Duration = 0.3 })
	RemoveFromGroup({ Id = killerId, Names = { "Events" } })
	AddToGroup({ Id = killerId, Name = "Standing", DrawGroup = true })

	PanCamera({ Id = CurrentRun.Hero.ObjectId, Duration = 3.0, EaseOut = 0.5 })
	FocusCamera({ Fraction = CurrentRun.CurrentRoom.ZoomFraction or 1.0, Duration = 3.0, ZoomType = "Ease" })

	PlaySound({ Name = "/SFX/Menu Sounds/HadesTextDisappearFadeLOCATION" })
	SetVolume({ Id = MusicId, Value = 1, Duration = 0.5 })

	wait( 1.0 )
	RemoveInputBlock({ Name = "HarpyKillPresentation" })
	SetPlayerVulnerable( "HarpyKillPresentation" )
	ShowCombatUI()
	EnableCombatControls()
end

function BossDeathFlash( startDelay, stopDelay )
	wait( startDelay )
	local zagreusDeathFlash = CreateScreenComponent({ Name = "rectangle01", Group = "Combat_Menu_Overlay" })
	SetAnimation({ DestinationId = zagreusDeathFlash.Id, Name = "ZagreusDeathFlash" })
	wait( stopDelay )
	Destroy({ Id = zagreusDeathFlash.Id })
end

function HydraKillPresentation( unit, args )
	local currentRoom = CurrentRun.CurrentRoom

	PlaySound({ Name = "/SFX/StabSplatterEndSequence" })

	PlaySound({ Name = "/SFX/Enemy Sounds/HydraHead/EmoteFinalDying1", Id = unit.ObjectId })
	HarpyKillPresentation( unit, args )

	for k, id in pairs( GetIds({ Name = currentRoom.ExitGroupName }) ) do
		local offset = CalcOffset(math.rad(-30), 1000)
		Move({ Id = id, DestinationId = id, OffsetX = offset.X, OffsetY = offset.Y, Duration = 2.5, EaseOut = 0.8 })
	end
end

function VictimDeathHold( victimId, startDelay, endDelay )
	wait( startDelay )
	SetThingProperty({ Property = "ElapsedTimeMultiplier", Value = 0.0, DataValue = false, DestinationId = victimId })
	wait( endDelay )
	SetThingProperty({ Property = "ElapsedTimeMultiplier", Value = 1.0, DataValue = false, DestinationId = victimId })
end

function StartWavePresentation( encounter )
	local totalWaveCount = TableLength(encounter.SpawnWaves)
	if encounter.CurrentWaveNum == totalWaveCount and totalWaveCount >= 4 then
		thread( PlayVoiceLines, HeroVoiceLines.FinalWaveVoiceLines, true )
	elseif encounter.CurrentWaveNum > 1 then
		thread( PlayVoiceLines, HeroVoiceLines.NextWaveVoiceLines, true )
	end
end

function DoImpactSound( args )
	local attackerWeaponName = args.SourceWeapon
	local attackerProjectileName = args.SourceProjectile
	local victim = args.VictimTable
	local victimName = args.name
	local victimId = args.triggeredById
	local victimIsInvulnerable = args.IsInvulnerable

	local sourceData = nil
	
	if attackerProjectileName ~= nil then
		sourceData = ProjectileData[attackerProjectileName]
	end

	if sourceData == nil or sourceData.Sounds == nil or sourceData.Sounds.ImpactSounds == nil and attackerWeaponName ~= nil then
		sourceData = WeaponData[attackerWeaponName]
	end
	
	if sourceData == nil or sourceData.Sounds == nil or sourceData.Sounds.ImpactSounds == nil then
		return
	end
	local soundData = sourceData.Sounds.ImpactSounds

	if victim ~= nil then

		local impactSound = nil
		if victimIsInvulnerable then
			impactSound = soundData.Invulnerable
		elseif victim.HealthBuffer ~= nil and victim.HealthBuffer > 0 then
			impactSound = soundData.Armored
		end
		if impactSound == nil and victim.Material ~= nil then
			impactSound = soundData[victim.Material]
		end
		if impactSound == nil then
			impactSound = soundData.Default
		end
		if impactSound ~= nil then
			PlaySound({ Name = impactSound, Id = victim.ObjectId })
		end
		return

	end
	local hasDefault = false
	for nameFragment, material in pairs( MaterialDefaults ) do
		if string.match( victimName, nameFragment ) then
			local impactSound = soundData[material]
			if impactSound ~= nil then
				PlaySound({ Name = impactSound, Id = victimId })
				return
			end
		end
	end

	local impactSound = soundData.Default
	if impactSound ~= nil then
		PlaySound({ Name = impactSound, Id = victimId })
	end

end

function CheckAllyKillHelpText( killingUnit, victim )
	if victim ~= nil and victim.AllyKillHelpText and victim.ObjectId ~= CurrentRun.Hero.ObjectId then
		thread( InCombatText, killingUnit, victim.AllyKillHelpText, 0.8 )
	end
end

function HitByPoisonGasWeaponPresentation( victim )

	local threadName = "PoisonGasThread"
	local clearDelay = 0.5

	if SetThreadWait( threadName, clearDelay ) then
		return
	end

	if victim.ChokingSound ~= nil then
		PlaySound({ Name = victim.ChokingSound, Id = victim.ObjectId })
	end

	AdjustFullscreenBloom({ Name = "Blurry", Duration = 4.5 })
	AdjustColorGrading({ Name = "SmokeTrap", Duration = 4.5 })
	wait( clearDelay, threadName )
	AdjustColorGrading({ Name = "Off", Duration = 0.3 })
	AdjustFullscreenBloom({ Name = "Off", Duration = 0.3 })

end

function PreWrathBurstPresentation()
	--FocusCamera({ Fraction = 1.3, Duration = 0.006 })
	SetAnimation({ Name = "ZagreusWrath", DestinationId = CurrentRun.Hero.ObjectId })
	AdjustFullscreenBloom({ Name = "FairviewFloat", Duration = 0.002 })
	thread( PlayVoiceLines, GlobalVoiceLines.WrathTestVoiceLines, true )
	Stop({ Id = CurrentRun.Hero.ObjectId })
	Halt({ Id = CurrentRun.Hero.ObjectId })
	SetThingProperty({ Property = "Grip", Value = 12500, DestinationId = CurrentRun.Hero.ObjectId })
end

function PostWrathBurstPresentation()
	waitScreenTime( 1.25 )
	StopAnimation({ Name = "HealthWrath", DestinationId = CurrentRun.Hero.ObjectId })
	--FocusCamera({ Fraction = 1.0, Duration = 0.25 })
	SetThingProperty({ Property = "Grip", Value = 2000, DestinationId = CurrentRun.Hero.ObjectId })
	AdjustFullscreenBloom({ Name = "Off", Duration = 0.15 })
end

function ShoutFailedPresentation( attacker )
	thread( InCombatTextArgs, { TargetId = attacker.ObjectId, Text = "SuperNotCharged", Cooldown = 2.0 } )
	thread( PlayVoiceLines, HeroVoiceLines.NotReadyVoiceLines, true )
	PlaySound({ Name = "/Leftovers/SFX/OutOfAmmo2", Id = attacker.ObjectId })
	CreateAnimation({ Name = "ProjectileFlareIceDeath", DestinationId = attacker.ObjectId, Scale = 0.5, OffsetZ = 60 })
end

function DoSuperPresentation( currentRun, superData )
	AddInputBlock({ Name = "SuperPresentation" })
	HideCombatUI()
	Rumble({ RightFraction = 0.7, Duration = 0.3 })
	AdjustFullscreenBloom({ Name = "NewType06", Duration = 0.2 })
	AdjustFullscreenBloom({ Name = "Off", Duration = 0.0, Delay = 0.22 })
	SetThingProperty({ Property = "TimeModifierFraction", Value = 0.0, DestinationId = currentRun.Hero.ObjectId, DataValue = false })

	SetSoundCueValue({ Id = GetMixingId({}), Names = { "LowPass" }, Value = 1.0, Duration = 0.25 })
	PlaySound({ Name = "/Leftovers/SFX/MeteorStrikeShort" })
	PlaySound({ Name = "/Leftovers/Menu Sounds/TextReveal2" })
	thread( PlayVoiceLines, HeroVoiceLines.SuperActivatedVoiceLines )

	local godImage = SpawnObstacle({ Name = "BlankObstacle", DestinationId = currentRun.Hero.ObjectId, Group = "Scripting" })
	local playerImage = SpawnObstacle({ Name = "BlankObstacle", DestinationId = currentRun.Hero.ObjectId, Group = "Scripting" })

	Teleport({ Id = playerImage, OffsetX = (1920/2) + 1500, OffsetY = 1080/2 })
	Teleport({ Id = godImage, OffsetX = (1920/2) - 1500, OffsetY = 1080/2 })
	DrawScreenRelative({ Ids = { playerImage, godImage } })

	if superData.Portrait then
		CreateAnimation({ Name = superData.Portrait, DestinationId = godImage })
	end
	CreateAnimation({ Name = "ZagreusFull", DestinationId = playerImage })

	Move({ Id = playerImage, Angle = 180, Speed = 4500, TimeModifierFraction = 0 })
	Move({ Id = godImage, Angle = 0, Speed = 4500, TimeModifierFraction = 0 })

	if superData.DisplayName then
		thread( ShowSuperName, superData )
	else
		thread( ShowSuperName, "Divine Wrath" )
	end

	waitScreenTime( 0.3 )
	Move({ Id = playerImage, Angle = 180, Speed = 50, TimeModifierFraction = 0 })
	Move({ Id = godImage, Angle = 0, Speed = 50, TimeModifierFraction = 0 })

	waitScreenTime( 1.3 )
	Move({ Id = playerImage, Angle = 180, Speed = 7000, TimeModifierFraction = 0 })
	Move({ Id = godImage, Angle = 0, Speed = 7000, TimeModifierFraction = 0 })

	SetThingProperty({ Property = "TimeModifierFraction", Value = 0.0, DestinationId = currentRun.Hero.ObjectId, DataValue = false })
	waitScreenTime( 0.3 )

	PlaySound({ Name = "/Leftovers/Menu Sounds/TextReveal3" })
	SuperSoundId = PlaySound({ Name = "/Leftovers/SFX/ImpCrowdChantLoop_1" })

	StopAnimation({ DestinationIds = { playerImage, godImage } })
	Destroy({ Ids = { playerImage, godImage } })
	ShowCombatUI()
	RemoveInputBlock({ Name = "SuperPresentation" })
end

function ShowSuperName( superData )
	ScreenAnchors.SuperName = SpawnObstacle({ Name = "BlankObstacle", DestinationName = "Player" })
	Teleport({ Id = ScreenAnchors.SuperName, OffsetX = 1920/2, OffsetY = 1080/2 })
	DrawScreenRelative({ Id = ScreenAnchors.SuperName })
	local godName = superData.DisplayName
	if godName == nil then
		godName = "ShoutWeapon"
	end
	CreateTextBox({ Id = ScreenAnchors.SuperName, Text = godName, OffsetY = 0, FontSize = 100, Color = superData.Color, Font = "SpectralSCBold", Justification = "Center", CharFadeTime = 0.3, TimeModifierFraction = 0 })
	wait( 1.6 )
	ModifyTextBox({ Id = ScreenAnchors.SuperName, FadeTarget = 0.0, FadeDuration = 0.1 })
	ScreenAnchors.SuperName = nil
end

function ActivateFusePresentation( enemy )
	if enemy.FuseAnimation ~= nil then
		SetAnimation({ DestinationId = enemy.ObjectId, Name = enemy.FuseAnimation })
	end
	Flash({ Id = enemy.ObjectId, Speed = 3, MinFraction = 0, MaxFraction = 0.5, Color = Color.Yellow, Duration = enemy.FuseDuration })
	if enemy.FuseWarningAnimation ~= nil and enemy.FuseWarningWeapon ~= nil then
		local damageRadius = GetProjectileProperty({ Id = enemy.ObjectId, WeaponName = enemy.FuseWarningWeapon, Property = "DamageRadius" })
		CreateAnimation({ Name = enemy.FuseWarningAnimation, DestinationId = enemy.ObjectId, ScaleRadius = damageRadius })
	end
	enemy.FuseSoundId = PlaySound({ Name = "/SFX/BombFusePreExplode", Id = enemy.ObjectId })
end

function PostActivatFusePresentation( enemy )
	if enemy.FuseWarningAnimation then
		StopAnimation({ Name = enemy.FuseWarningAnimation, DestinationId = enemy.ObjectId })
	end
	if enemy.FuseSoundId ~= nil then
		StopSound({ Id = enemy.FuseSoundId })
	end
end

function UpgradeAcquiredPresentation( upgradeName, buttonId )
	local upgradeData = LootData[upgradeName]
	CreateAnimation({ Name = "HitSparkA", DestinationId = buttonId })
	if not upgradeData.ConfirmSound then
		PlaySound({ Name = "/SFX/Menu Sounds/GodBoonChoiceConfirm" })
	else
		PlaySound({ Name = upgradeData.ConfirmSound })
	end
	thread( PlayFirstEligibleVoiceLines, { upgradeData.UpgradePickedVoiceLines, HeroVoiceLines.UpgradePickedVoiceLines, HeroVoiceLines.GenericUpgradePickedVoiceLines } )
	wait( 0.02 )
	ShakeScreen({ Speed = 1000, Distance = 8, Duration = 0.3 })
	thread( DoRumble, { { ScreenPreWait = 0.02, LeftFraction = 0.3, Duration = 0.3 }, } )
	AdjustColorGrading({ Name = upgradeData.ColorGrade or "Team02", Duration = 0.2 })
	SetAnimation({ Name = "ZagreusLanding", DestinationId = CurrentRun.Hero.ObjectId })
	CreateAnimation({ Name = "ProjectileFlareIceDeath", DestinationId = CurrentRun.Hero.ObjectId, Scale = 2.0 })
	wait( 0.25 )
	AdjustColorGrading({ Name = "Off", Duration = 0.5 })
end

-- Vibration

function DoWeaponFireRumble( weaponData )

	if weaponData == nil then
		return
	end
	if weaponData.FireRumbleParameters then
		DoRumble( weaponData.FireRumbleParameters )
	end
end

function DoWeaponHitRumble( weaponData )
	if weaponData == nil then
		return
	end
	if weaponData.HitRumbleParameters then
		DoRumble( weaponData.HitRumbleParameters )
	end
end

function DoWeaponChargeRumble( weaponData )
	if weaponData == nil then
		return
	end
	if weaponData.ChargeRumbleParameters then
		DoRumble( weaponData.ChargeRumbleParameters )
	end
end

RumbleThreadName = "RumbleThread"

function DoRumble( args )
	if args == nil then
		return
	end
	--[[
	if HasThread( RumbleThreadName ) then
		return
	end
	]]
	for k, rumbleData in ipairs( args ) do
		--waitScreenTime( rumbleData.ScreenPreWait, RumbleThreadName )
		waitScreenTime( rumbleData.ScreenPreWait )
		if rumbleData.Fraction then
			Rumble({ Fraction = rumbleData.Fraction, Duration = rumbleData.Duration })
		else
			Rumble({ LeftFraction = rumbleData.LeftFraction, RightFraction = rumbleData.RightFraction, Duration = rumbleData.Duration })
		end
	end
end