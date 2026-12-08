
function PartialSuperReachedPresentation(amount)
	thread(HintSuper)
end

function FullSuperReachedPresentation()
	thread(HintSuper)
end

function PartialSuperUsedPresentation()
end

function HintSuper()
	if not SuperUI.HasHinted then
		SuperUI.HasHinted = true
		PlaySound({ Name = "/Leftovers/Menu Sounds/TeamWipe", Id = CurrentRun.Hero.ObjectId })
		thread( InCombatText, CurrentRun.Hero.ObjectId, "SuperCharged", 2.3 )
		thread( PlayVoiceLines, HeroVoiceLines.WrathStockGainedVoiceLines, true )
		wait(SuperUI.HintCooldown)
		SuperUI.HasHinted = false
	end
end

function FullSuperUsedPresentation()
end

function MoneyLossPresentation(amount, delta)
end

function MoneyGainPresentation(amount, delta)
	-- Color
	ModifyTextBox({ Id = ScreenAnchors.MoneyIcon, ScaleTarget = 1.8, ScaleDuration = 0.0, AutoSetDataProperties = false, })
	ModifyTextBox({ Id = ScreenAnchors.MoneyIcon, Color = Color.LightGold, ColorChangeSpeed = 1.0, FadeTarget = 1, FadeDuration = 0, AutoSetDataProperties = false, })
	waitScreenTime(0.05)
	ModifyTextBox({ Id = ScreenAnchors.MoneyIcon, ScaleTarget = 1.0, ScaleDuration = 1.25, Delay = 0.75, AutoSetDataProperties = false, })
	ModifyTextBox({ Id = ScreenAnchors.MoneyIcon, ColorTarget = Color.Orange, ColorDuration = 0.1, AutoSetDataProperties = false, })

	-- Pulses the money text

	waitScreenTime(0.06)
	ModifyTextBox({ Id = ScreenAnchors.MoneyIcon, ColorTarget = Color.White, ColorDuration = 2.0, AutoSetDataProperties = false, })

	local digitSpacer = string.len(CurrentRun.Money) * MoneyUI.DigitSpacer
	if ScreenAnchors.MoneyDelta ~= nil then
		if ScreenAnchors.MoneyDeltaMoveTargetId ~= nil then
			Teleport({Id = ScreenAnchors.MoneyDeltaMoveTargetId , OffsetX = ConsumableUI.StartX + MoneyUI.StartSpacer + digitSpacer, OffsetY = ConsumableUI.StartY + ConsumableUI.SpacerY * -1 })
		else
			ScreenAnchors.MoneyDeltaMoveTargetId = CreateScreenObstacle({ Name = "BlankObstacle", Group = "Combat_UI", X = ConsumableUI.StartX + MoneyUI.StartSpacer + digitSpacer, Y = ConsumableUI.StartY + ConsumableUI.SpacerY * -1 })
		end

		Move({ Id = ScreenAnchors.MoneyDelta, DestinationId = ScreenAnchors.MoneyDeltaMoveTargetId, Duration = 0.5, EaseIn = 0, EaseOut = 1 })
		ModifyTextBox({ Id = ScreenAnchors.MoneyDelta, Text = "MoneyAmount", LuaKey = "TempTextData", LuaValue = { Amount = MoneyUI.Floating }, AutoSetDataProperties = false })
	else
		ScreenAnchors.MoneyDelta = CreateScreenObstacle({ Name = "BlankObstacle", Group = "Combat_UI", X = ConsumableUI.StartX + MoneyUI.StartSpacer + digitSpacer, Y = ConsumableUI.StartY + ConsumableUI.SpacerY * -1 })

		CreateTextBox({ Id = ScreenAnchors.MoneyDelta, Text = "MoneyAmount",
				Font = "AlegreyaSansSCRegular", FontSize = 28, ShadowColor = { 0.1, 0.1, 0.1, 1.0 },
				Color = Color.White,
				OutlineColor = {0.113, 0.113, 0.113, 1}, OutlineThickness = 3,
				ShadowBlur = 0, ShadowOffset = { 0, 4 }, Justification = "Right", TextSymbolScale = 0.5,
				LuaKey = "TempTextData", LuaValue = { Amount = MoneyUI.Floating },
				AutoSetDataProperties = false,
				})
	end

	-- Color pulse
	ModifyTextBox({ Id = ScreenAnchors.MoneyDelta, Color = Color.LightGold, ColorChangeSpeed = 1.0, FadeTarget = 1, FadeDuration = 0, AutoSetDataProperties = false, })
	waitScreenTime(0.05)
	ModifyTextBox({ Id = ScreenAnchors.MoneyDelta, ColorTarget = Color.White, ColorDuration = 1.6, AutoSetDataProperties = false, })

	thread(HideMoneyAfterDelay)
end

function HideMoneyAfterDelay()
	MoneyUI.RunningThreads = MoneyUI.RunningThreads + 1

	wait(MoneyUI.HideDelay)
	ModifyTextBox({ Id = ScreenAnchors.MoneyDelta, FadeTarget = 0, FadeDuration = MoneyUI.FadeDuration, AutoSetDataProperties = false, })
	wait(MoneyUI.FadeDuration)

	MoneyUI.RunningThreads = MoneyUI.RunningThreads - 1
	if MoneyUI.RunningThreads == 0 then
		MoneyUI.Floating = 0
	end
end
function CantAffordPresentation( object )
	if object ~= nil then
		Shake({ Id = object.ObjectId, Distance = 6, Speed = 300, Duration = 0.2 })
	end
	PlaySound({ Name = "/Leftovers/SFX/OutOfAmmo" })
	thread( DoRumble, { { ScreenPreWait = 0.02, RightFraction = 0.15, Duration = 0.15 }, } )
	thread( MoneyFlashRed )
	thread( PlayVoiceLines, HeroVoiceLines.NotEnoughCurrencyVoiceLines, true )
end

function MoneyFlashRed()
	ModifyTextBox({ Id = ScreenAnchors.MoneyIcon, ScaleTarget = 1.2, ScaleDuration = 0.0, AutoSetDataProperties = false, })
	ModifyTextBox({ Id = ScreenAnchors.MoneyIcon, Color = Color.CostUnaffordable, ColorChangeSpeed = 1.0, FadeTarget = 1, FadeDuration = 0, AutoSetDataProperties = false, })
	waitScreenTime(0.05)
	ModifyTextBox({ Id = ScreenAnchors.MoneyIcon, ColorTarget = Color.CostUnaffordable, ColorDuration = 2.0, AutoSetDataProperties = false, })

	-- Pulses the money text

	waitScreenTime(0.06)
	ModifyTextBox({ Id = ScreenAnchors.MoneyIcon, ScaleTarget = 1, ScaleDuration = 0.4, AutoSetDataProperties = false, })
	ModifyTextBox({ Id = ScreenAnchors.MoneyIcon, ColorTarget = Color.White, ColorDuration = 0.4, AutoSetDataProperties = false, })
end

function MetaPointSpendPresentation(spend, buttonId)
	CreateAnimation({ Name = "MetaPointTransactionHighlight", DestinationId = buttonId, GroupName = "Overlay" })
	CreateAnimationsBetween({ Animation = "MetapointRefundStreakReverse", DestinationId = ScreenAnchors.LevelUpScreen.Components.SubTitle.Id, Id = buttonId,
		Stretch = true,
		WorldSpace = false,
		TargetXOffset = 240,
		TargetYOffset = -225,
	})
end

function MetaPointRefundPresentation(refund, buttonId)
	CreateAnimation({ Name = "MetaPointTransactionHighlight-Refund", GroupName = "Overlay", DestinationId = ScreenAnchors.LevelUpScreen.Components.SubTitle.Id, OffsetX = 240, OffsetY = -225 })
	CreateAnimationsBetween({ Animation = "MetapointRefundStreak", DestinationId = ScreenAnchors.LevelUpScreen.Components.SubTitle.Id, Id = buttonId,
		Stretch = true,
		WorldSpace = false,
		TargetXOffset = 240,
		TargetYOffset = -225,
	})
end

function MetaPointGainedPresentation(gained)
	thread(PopOverheadText, {Amount = gained, Text = "MetaPointAmount", Color = Color.DarknessPoint })
	thread(MetaPointGainedPresentationThread)
end

function MetaPointGainedPresentationThread()
	CreateAnimation({ Name = "SkillProcFeedbackFx-MetaPointsGained", DestinationId = ScreenAnchors.MetaPoint, GroupName = "Overlay" })
	ModifyTextBox({ Id = ScreenAnchors.MetaPoint, Color = {0.745, 0.420, 0.996, 1.0}, ColorChangeSpeed = 1.0, FadeTarget = 1, FadeDuration = 0 })
	wait(0.15)
	ModifyTextBox({ Id = ScreenAnchors.MetaPoint, Color = { 254, 254, 254, 255 }, ColorChangeSpeed = 1.0 })
end

function UnlockMetaupgradeSubtractionPresentation( components )
		for k, upgradeName in pairs( MetaUpgradeOrder ) do
			if GameState.MetaUpgradesUnlocked[upgradeName] then
				local buttonId = components["LeftArrowButton"..k].Id
				SetAlpha({ Id = buttonId, Fraction = 0.0, Duration = 0.0 })
				SetScale({ Id = buttonId, Fraction = 1.7, Duration = 0.0 })
			end
		end
		wait( 0.5 )
		for k, upgradeName in pairs( MetaUpgradeOrder ) do
			if GameState.MetaUpgradesUnlocked[upgradeName] then
				local buttonId = components["LeftArrowButton"..k].Id
				SetScale({ Id = buttonId, Fraction = 1.0, Duration = 0.5, EaseIn = 0, EaseOut = 0.1 })
				SetAlpha({ Id = buttonId, Fraction = 1.0, Duration = 0.3 })
				PlaySound({ Name = "/SFX/Menu Sounds/ObjectiveActivateShk", Id = buttonId })
				wait( 0.25 )
			end
		end
		wait(0.25)
end

function MetaPointRoomRewardPresentation(gained)
	thread( MetaPointRoomRewardPresentationThread, gained )
end

function MetaPointRoomRewardPresentationThread(gained)
	wait(0.5)
	thread( InCombatText, CurrentRun.Hero.ObjectId, "MetaPointGain", 1.5 , { LuaKey = "TempTextData", LuaValue = {Number = gained} })
end

function GiftPointGainedPresentation(gained)
	PlaySound({ Name = "/Leftovers/Menu Sounds/GetBallMenu" })
	thread(PopOverheadText, {Amount = gained, Text = "GiftAmount", Color = Color.BoonGift })
end

function GiftPointSpentPresentation( amount )
	DebugPrint({Text = "Spent " .. amount .. " gift points!" })
end

function LockKeyGainedPresentation( gained )
	PlaySound({ Name = "/SFX/KeyPickup" })
	thread( PopOverheadText, {Amount = gained, Text = "LockKeyAmount", Color = Color.BoonGift })
end

function LockKeySpentPresentation( amount )
	DebugPrint({ Text = "Spent " .. amount .. " lock keys!" })
end

function ReceivedGiftPresentation ( npc )
	PlaySound({ Name = "/Leftovers/SFX/StaminaRefilled" })
	if GetGiftLevel(npc.Name) == 0 then
		thread( PlayVoiceLines, HeroVoiceLines.GiftGivenVoiceLines, true )
	end
	AngleTowardTarget({ Id = CurrentRun.Hero.ObjectId, DestinationId = npc.ObjectId })
	SetAnimation({ Name = "ZagreusInteractEquip", DestinationId = CurrentRun.Hero.ObjectId })
	wait(0.30)
	thread( ReceivedGiftPresentationHearts, npc )
	wait(0.85)
end

function ReceivedGiftPresentationHearts ( npc )
	--PlayStatusAnimation( npc, StatusAnimations.Charmed )
	giftOffsetZ = 100
	if npc.AnimOffsetZ ~= nil then
		giftOffsetZ = npc.AnimOffsetZ + 80
	end
	CreateAnimation({ DestinationId = npc.ObjectId, Name = "GiftNPC", OffsetY = -giftOffsetZ })
	PlaySound({ Name = "/Leftovers/Menu Sounds/EmoteAffection", Id = npc.ObjectId })
end

function PlayerReceivedGiftPresentation( npc, giftName )
	AdjustColorGrading({ Name = "Mythmaker", Duration = 0.66 })
	AdjustColorGrading({ Name = "Off", Duration = 1.0, Delay = 1.0 })
	PlaySound({ Name = "/Leftovers/Menu Sounds/StarSelectConfirm" })

	thread( PlayVoiceLines, npc.GiftGivenVoiceLines, true )
	thread( PlayVoiceLines, CurrentRun.Hero.GiftReceivedVoiceLines, true )
	local npcName = npc.Name
	DisplayUnlockText({
		Icon = TraitData[giftName].Icon,
		TitleText = "NewTraitUnlocked_Title",
		SubtitleText = "NewTraitUnlocked_SubTitle",
		SubtitleData = { LuaKey = "TempTextData", LuaValue = { Name = npcName, Gift = giftName }}
	})

end

function MetaUpgradeUnlockedPresentation( metaUpgradeName )
	thread( PlayVoiceLines, HeroVoiceLines.MetaUpgradeUnlockedVoiceLines )
	DisplayUnlockText({
		--Icon = MetaUpgradeData[metaUpgradeName].Graphic,
		TitleText = "MetaUpgradeUnlocked_Title",
		SubtitleText = "MetaUpgradeUnlocked_Subtitle",
		SubtitleData = { LuaKey = "TempTextData", LuaValue = { Name = metaUpgradeName }}
	})
end

function WeaponUnlockedPresentation( weaponName )
	thread( DoRumble, { { ScreenPreWait = 0.02, RightFraction = 0.17, Duration = 0.4 }, } )
	DisplayUnlockText({
		TitleText = "WeaponUnlocked_Title",
		SubtitleText = "WeaponUnlocked_Subtitle",
		SubtitleData = { LuaKey = "TempTextData", LuaValue = { Name = weaponName }}
	})
end

function CheckMetaUpgradeUnlocked( previousAccumulatedMetaPoints, currentAccumulatedMetaPoints )
	for metaUpgradeName, metaUpgradeData in pairs( MetaUpgradeData ) do
		if metaUpgradeData.RequiredAccumulatedMetaPoints ~= nil and currentAccumulatedMetaPoints >= metaUpgradeData.RequiredAccumulatedMetaPoints and previousAccumulatedMetaPoints < metaUpgradeData.RequiredAccumulatedMetaPoints then
			thread( MetaUpgradeUnlockedPresentation, metaUpgradeName )
		end
	end
end

function RangedFailedNoAmmoPresentation()
	UpdateAmmoUI()
	ModifyTextBox({ Id = ScreenAnchors.AmmoIndicatorUI, ColorTarget = Color.Red, ColorDuration = 0.5, AutoSetDataProperties = false, })
	thread(PulseText, {Id = ScreenAnchors.AmmoIndicatorUI, ScaleTarget = 1.5, ScaleDuration = 0.25, HoldDuration = 0, PulseBias = 0.1 })
end

function RangedLastAmmoPresentation()
	UpdateAmmoUI()
	ModifyTextBox({ Id = ScreenAnchors.AmmoIndicatorUI, ColorTarget = Color.Red, ColorDuration = 0.5, AutoSetDataProperties = false, })
end

function AddAmmoPresentation()
	UpdateAmmoUI()
	ModifyTextBox({ Id = ScreenAnchors.AmmoIndicatorUI, ColorTarget = Color.White, ColorDuration = 0.5, AutoSetDataProperties = false, })
	if not IsInfiniteAmmoTraitActive() then
		thread(PulseText, {Id = ScreenAnchors.AmmoIndicatorUI, ScaleTarget = 1.5, ScaleDuration = 0.25, HoldDuration = 0.1})
	end
end

function RushFailedNoStaminaPresentation()
	--thread(FlashStaminaBarThread)
end

function FlashStaminaBarThread()
	SetColor({Id = ScreenAnchors.StaminaBarUI, Color = Color.Red, Duration = 0.1})
	CreateAnimation({ Name = "RushFailed", DestinationId = ScreenAnchors.StaminaBarUI, GroupName = "Combat_UI_World"})
	wait(0.1)
	SetColor({Id = ScreenAnchors.StaminaBarUI, Color = Color.White, Duration = 0.1})
end

function StaminaGainedPresentation()
	local stamina = GetStamina({ Id = CurrentRun.Hero.ObjectId })
	if ScreenAnchors.DashPips == nil or ScreenAnchors.DashPips[stamina] == nil then
		return
	end

	-- thread( PulseAnimation, { Id = ScreenAnchors.DashPips[stamina], ScaleOriginalX = GetDashPipScaleX(), ScaleTargetY = 2.8, ScaleDuration = 0.07, HoldDuration = 0.01 })
	CreateAnimation({ Name = "DashPipGained", DestinationId = ScreenAnchors.DashPips[stamina], Group = "Combat_UI_World" })
end

function StaminaSpentPresentation()
end

function AltWeaponFailedToFirePresentation()
	thread(FlashWeaponCooldown)
end

function FlashWeaponCooldown()

	if ScreenAnchors.MainWeaponCooldownDisplay == nil then
		return
	end
	SetColor({Id = ScreenAnchors.MainWeaponCooldownDisplay, Color = Color.Red, Duration = 0})

	PulseAnimation({ Id = ScreenAnchors.MainWeaponCooldownDisplay, ScaleTarget=1.1, ScaleDuration = 0.05, HoldDuration = 0.0, PulseBias = 0.01})
	wait(0.06)
	SetColor({Id = ScreenAnchors.MainWeaponCooldownDisplay, Color = Color.White, Duration = 0.02})
end

function ActivateTempInvulnerabilityPresentation()
	if CurrentRun.Hero.ShieldHitAnchor ~= nil then
		return
	end

	CurrentRun.Hero.ShieldHitAnchor = SpawnObstacle({ Name = "BlankObstacle", Group = "Combat_UI_World", DestinationId =  CurrentRun.Hero.ObjectId })
	Attach({ Id = CurrentRun.Hero.ShieldHitAnchor, DestinationId = CurrentRun.Hero.ObjectId })
	SetAnimation({ Name = "Invincibubble", DestinationId = CurrentRun.Hero.ShieldHitAnchor })
end

function DisableTempInvulnerabilityPresentation( delay )
	Shake({ Id = CurrentRun.Hero.ShieldHitAnchor, Distance = 4, Speed = 300, Duration = delay })
	wait(delay)
	SetAnimation({Name = "InvincibubbleOut", DestinationId = CurrentRun.Hero.ShieldHitAnchor })
	wait(0.1)
	Destroy({ Id = CurrentRun.Hero.ShieldHitAnchor })
	CurrentRun.Hero.ShieldHitAnchor = nil
end

function HeroDamagePresentation( args, sourceWeaponData )
	local currentHealthFraction = args.VictimHealthFraction or GetHealthFraction({ Id = CurrentRun.Hero.ObjectId })
	args.VictimHealth = args.VictimHealth or GetLifeProperty({ Id = CurrentRun.Hero.ObjectId, Property = "Health" })
	args.VictimMaxHealth = args.VictimMaxHealth or GetLifeProperty({Id = CurrentRun.Hero.ObjectId, Property = "MaxHealth"})

	local rapidDamage = false
	if sourceWeaponData ~= nil and sourceWeaponData.RapidDamageType and not CheckCooldown( "RapidDamage", 0.6 ) then
		rapidDamage = true
	end
	args.PercentMaxDealt = args.DamageAmount / args.VictimMaxHealth

	thread( DisplayPlayerDamageText, args )
	if args ~= nil then
		if currentHealthFraction <= 0 then
			thread( HeroFinalDamagePresentationThread, args, sourceWeaponData )
		elseif not rapidDamage then
			if args.PercentMaxDealt > HealthUI.MajorHitThreshold then
				thread( HeroMajorDamagePresentationThread, args, sourceWeaponData )
			elseif args.HitArmor then
				thread( HeroArmorDamagePresentationThread, args, sourceWeaponData )
			else
				thread( HeroDamagePresentationThread, args, sourceWeaponData )
			end
		end
	end

	if not rapidDamage then
		if args.VictimHealth <= GetLowHealthUIThreshold( args.VictimMaxHealth ) then
			HeroDamageLowHealthPresentation()
		else
			ModifyTextBox({ Id = ScreenAnchors.HealthBack, ColorTarget = Color.Red, ColorDuration = 0, AutoSetDataProperties = false })
			ModifyTextBox({ Id = ScreenAnchors.HealthBack, ColorTarget = Color.White, ColorDuration = 0.2, AutoSetDataProperties = false })
		end
		thread( PulseText, {Id =  ScreenAnchors.HealthBack, ScaleTarget = 1.25, ScaleDuration = 0.15, HoldDuration = 0.0, PulseBias = 0} )
	end

	local victim = args.VictimTable or CurrentRun.Hero
	local attacker = args.AttackerTable
	-- Combat text reminding you to use your wrath
	--[[
	if attacker ~= nil and args.VictimHealthFraction <= 0.25 then
		if math.floor(CurrentRun.Hero.SuperMeter/CurrentRun.Hero.ExMoveThreshold) >= 1 then
			if CheckCooldown("LastSuperReminderTime", 5) then
				thread( InCombatText, CurrentRun.Hero.ObjectId, "SuperCharged", 2.3)
			end
		end
	end
	--]]

	if not rapidDamage and victim.DamagedSound ~= nil then
		PlaySound({ Name = victim.DamagedSound, Id = victim.ObjectId })
		if CurrentRun.Hero.LowHealthVoiceLines ~= nil then
			if currentHealthFraction < (CurrentRun.Hero.LowHealthVoiceLineThreshold or 1.0) then
				thread( PlayVoiceLines, CurrentRun.Hero.LowHealthVoiceLines, true )
			end
		end
	end
end

function HeroDamagePresentationThread( args, sourceWeaponData )
	Shake({ Id = args.triggeredById, Distance = 4, Speed = 800, Duration = 0.14 })
	Flash({ Id = args.triggeredById, Speed = 2.65, MinFraction = 0.8, MaxFraction = 0.0, Color = Color.Red, Duration = 0.2, ExpireAfterCycle = true })
	CreateAnimation({ Name = "BloodFrame", UseScreenLocation = true, OffsetX = ScreenCenterX, OffsetY = ScreenCenterY, Duration = args.BloodFrameDuration or 0.3 })
	thread( DoRumble, CurrentRun.Hero.HeroHitRumbleParameters )
	if args ~= nil and sourceWeaponData ~= nil then
		thread( DoWeaponHitSimulationSlow, args )
		thread( DoWeaponScreenshake, sourceWeaponData.HitScreenshake, args.triggeredById, args.ProjectileName )
	end
end

function HeroArmorDamagePresentationThread( args, sourceWeaponData )
	Shake({ Id = args.triggeredById, Distance = 2, Speed = 800, Duration = 0.7 })
	Flash({ Id = args.triggeredById, Speed = 0.65, MinFraction = 1.0, MaxFraction = 0.0, Color = Color.Yellow, Duration = 0.2, ExpireAfterCycle = true })
	CreateAnimation({ Name = "BloodFrame", UseScreenLocation = true, OffsetX = ScreenCenterX, OffsetY = ScreenCenterY, Duration = args.BloodFrameDuration or 0.3 })
	thread( DoRumble, CurrentRun.Hero.HeroHitRumbleParameters )
	if args ~= nil and sourceWeaponData ~= nil then
		thread( DoWeaponHitSimulationSlow, args )
		thread( DoWeaponScreenshake, sourceWeaponData.HitScreenshake, args.triggeredById, args.ProjectileName )
	end
end

function HeroFinalDamagePresentationThread( args, sourceWeaponData )

end

function HeroMajorDamagePresentationThread( args, sourceWeaponData )

	args.BloodFrameDuration = 1.0
	thread(HeroDamagePresentationThread, args, sourceWeaponData)
	thread(PulseAnimation, { Id = ScreenAnchors.HealthFill, ScaleTarget = 1.1, ScaleDuration = 0.1, HoldDuration = 0.01, PulseBias = 0.1 })
	thread(PulseAnimation, { Id = ScreenAnchors.HealthBack, ScaleTarget = 1.1, ScaleDuration = 0.1, HoldDuration = 0.01, PulseBias = 0.1 })

	thread( DoRumble, CurrentRun.Hero.HeroMajorHitRumbleParameters )
end

function DisplayPlayerDamageText( args )

	if not ConfigOptionCache.ShowDamageNumbers then
		return
	end

	local objectId = args.triggeredById
	local amount = args.DamageAmount
	local isCritical = args.IsCrit
	local hitVulnerable = args.HitVulnerability
	local sourceId = args.SourceId

	local sizeAdjust = math.max( args.PercentMaxDealt / HealthUI.MajorHitThreshold * 2, 1 )
	local roundedAmount = round( amount )
	local damageTextAnchor = SpawnObstacle({ Name = "BlankObstacleNoTimeModifier", DestinationId = objectId, Group = "Overlay", OffsetX = 0, OffsetY = -180, TriggerOnSpawn = false })

	local randomFontSize = RandomInt( 170, 180 )
	if args.HitArmor then
		CreateTextBox({
			Id = damageTextAnchor,
			Text = "CombatDamageShielded",
			Justification = "CENTER",
			ShadowBlur = 2, ShadowColor = {0,0,0,1}, ShadowOffset = {0, 3},
			OutlineThickness = 3, OutlineColor = {0.0, 0.0, 0.0,1},
			Color = Color.Red,
			Font = "AlegreyaSansSCBold",
			FontSize = randomFontSize,
			OffsetY = 85,
			OffsetX = 80,
			Scale = 0.6 * sizeAdjust,
			ScaleTarget = 0.6,
			LuaKey = "TempTextData",
			LuaValue = {Amount = roundedAmount},
			AutoSetDataProperties = false,
		})
	else
		CreateTextBox({
			Id = damageTextAnchor,
			RawText = roundedAmount,
			Justification = "CENTER",
			ShadowBlur = 2, ShadowColor = {0,0,0,1}, ShadowOffset = {0, 3},
			OutlineThickness = 3, OutlineColor = {0.0, 0.0, 0.0,1},
			Color = Color.Red,
			Font = "AlegreyaSansSCBold",
			FontSize = randomFontSize,
			OffsetY = 85,
			OffsetX = 80,
			Scale = 0.6 * sizeAdjust,
			ScaleTarget = 0.6,
			AutoSetDataProperties = false,
		})
	end

	waitScreenTime(0.1)

	local randomOffsetX = RandomInt( -30, 30 )
	Shift({ Id = damageTextAnchor, OffsetX = randomOffsetX, OffsetY = -100, Duration = 0.5, EaseIn = 0.99, EaseOut = 1.0, TimeModifierFraction = 0.0 })
	ModifyTextBox({ Id = damageTextAnchor, ScaleTarget = 0.3, ScaleDuration = 0.15, ColorTarget = Color.Black, ColorDuration = 2.0, AutoSetDataProperties = false })
	waitScreenTime(0.4)
	ModifyTextBox({ Id = damageTextAnchor, FadeTarget = 0.0, FadeDuration = 0.1, AutoSetDataProperties = false })
	waitScreenTime(0.25)
	Destroy({ Ids = { damageTextAnchor } })

end

function HeroDamageLowHealthPresentation()
	thread(HeroLowHealthPresentationThread)
	thread(HeroLowHealthShroudPulseThread)
end

function StartHeroLowHealthPresentation()
	DebugPrint({Text = " entered low health state! "})
end

function HeroLowHealthPresentationThread()
	if GameState.HealthUI.LowHealthPresentation then
		return
	end
	StartHeroLowHealthPresentation()
	GameState.HealthUI.LowHealthPresentation = true

	while GetLifeProperty({ Id = CurrentRun.Hero.ObjectId, Property = "Health" }) <= GetLowHealthUIThreshold() do
		CreateAnimation({ Name = "HealthBarLowPulseA", DestinationId = ScreenAnchors.HealthFill, Group = "Overlay" })
		ModifyTextBox({ Id = ScreenAnchors.HealthBack, ColorTarget = Color.Red, ColorDuration = 0.5 })
		PulseText({Id =  ScreenAnchors.HealthBack, ScaleTarget = 1.25, ScaleDuration = 0.15, HoldDuration = 0.0, PulseBias = 0.02})
		wait(0.1)
		CreateAnimation({ Name = "HealthBarLowPulseB", DestinationId = ScreenAnchors.HealthFill, Group = "Overlay" })
		PulseText({Id =  ScreenAnchors.HealthBack, ScaleTarget = 1.15, ScaleDuration = 0.15, HoldDuration = 0.05, PulseBias = 0.3})
		wait(1.5)
	end
	ModifyTextBox({ Id = ScreenAnchors.HealthBack, ColorTarget = Color.White, ColorDuration = 0.5 })
	GameState.HealthUI.LowHealthPresentation = false
end

function HeroLowHealthShroudPulseThread()
	if GameState.HealthUI.LowHealthShouldPulsing then
		return
	end
	GameState.HealthUI.LowHealthShouldPulsing = true
	PlaySound({ Name = "/SFX/LowHealthShroudAppear" })
	while GameState.HealthUI.LowHealthPresentation and CurrentRun.Hero.IsDead == nil do
		if CurrentRun.CurrentRoom.Encounter and ( not CurrentRun.CurrentRoom.Encounter.Completed or ( CurrentRun.CurrentRoom.ChallengeEncounter ~= nil and CurrentRun.CurrentRoom.ChallengeEncounter.InProgress )) then
			CreateHealthShroud()
		else
			DestroyHealthShroud()
		end
		-- how often to check health shroud status
		wait(1)
	end
	DestroyHealthShroud()
	GameState.HealthUI.LowHealthShouldPulsing = false
end

function HitByFreezeWeaponPresentation( victim )
	if victim == nil then
		return
	end

	Shake({ Id = victim.ObjectId, Distance = 2, Speed = 100, Duration = 0.5 })
	SetColor({ Id = victim.ObjectId, Color = { 0, 050, 255, 255 }, Duration = 0.25 })
	CreateAnimation({ Name = "UnitFrozenFx", DestinationId = victim.ObjectId, Group = "Overlay" })
	PlaySound({ Name = "/Leftovers/SFX/InvincibleOnHit", Id = victim.ObjectId })

	wait(0.02)

	local notifyName = "FreezeStunExpired"

	NotifyOnEffectExpired({ Id = victim.ObjectId, Notify = notifyName, EffectName = "FreezeStun" })
	waitUntil( notifyName )

	SetColor({ Id = victim.ObjectId, Color = { 255, 255, 255, 255 }, Duration = 0.35 })
	StopAnimation({ Name = "UnitFrozenFx", DestinationId = victim.ObjectId })
	CreateAnimation({ Name = "UnitUnfrozen", DestinationId = victim.ObjectId })
	PlaySound({ Name = "/Leftovers/Menu Sounds/TalismanJewelDown", Id = victim.ObjectId })

end

function FreezeEscapeInputPresentation( victim )

	Shake({ Id = victim.ObjectId, Distance = 2, Speed = 300, Duration = 0.2 })
	PlaySound({ Name = "/Leftovers/Menu Sounds/TalismanGlassDown", Id = victim.ObjectId })

end

function DisplayFreezeEscapeHint( victim )
	if victim ~= CurrentRun.Hero then
		return
	end
	victim.TriedToFreezeEscape = false
	wait(1.5)
	if victim.TriedToFreezeEscape then
		return
	end
	thread( InCombatText, victim.ObjectId, "PlayerUnitFrozen", 1.75 )
end

function TraitAcquiredPresentation( traitAnchorId )
	thread( PulseAnimation, {Id = traitAnchorId, ScaleTarget = 1.25, ScaleDuration = 0.2, HoldDuration = 0.01, PulseBias = 0.1} )
	Flash({ Id = traitAnchorId, Speed = 2, MinFraction = 0, MaxFraction = 0.8, Color = Color.White, ExpireAfterCycle = true })
	CreateAnimation({ Name = "SkillProcFeedbackFx", DestinationId = traitAnchorId, GroupName = "Overlay" })
end

function NewTraitAcquiredPresentation( traitAnchorId )
end

function DuplicateTraitAcquiredPresentation( traitAnchorId )
end

function CannotUseDoorPresentation( door )
	local text = door.CannotUseText

	if not IsEmpty( RequiredKillEnemies ) then
		text = "ExitBlockedByEnemies"
		if door.ExitBlockedVoiceLines ~= nil then
			thread( PlayVoiceLines, door.ExitBlockedVoiceLines, true )
		else
			thread( PlayVoiceLines, HeroVoiceLines.ExitBlockedByEnemiesVoiceLines, true )
		end
	else
		local hasPlayedSpecificLine = false
		for objectId, objectTable in pairs( ActivatedObjects ) do
			if objectTable.BlockExitText ~= nil then
				text = objectTable.BlockExitText
			end
		end

		if text == nil then
			local failedRequirement = CheckSpecialDoorRequirement( door )
			if failedRequirement ~= nil then
				text = failedRequirement
				if failedRequirement == "ExitBlockedByHealthReq" or failedRequirement == "ExitBlockedByMaxHealthReq" then
					thread( PlayVoiceLines, HeroVoiceLines.ExitBlockedByHealthVoiceLines, true )
					hasPlayedSpecificLine = true
				elseif door.ExitBlockedVoiceLines ~= nil then
					thread( PlayVoiceLines, door.ExitBlockedVoiceLines, true )
					hasPlayedSpecificLine = true
				end
			end
		end

		if not hasPlayedSpecificLine then
			thread( PlayVoiceLines, HeroVoiceLines.ExitBlockedByRewardVoiceLines, true )
		end
	end

	if text == nil then
		text = "ExitNotActive"
	end

	if CheckCooldown( "DoorLocked", 1.0 ) then
		PlaySound({ Name = door.LockedUseSound or RoomData.BaseRoom.LockedUseSound, Id = door.ObjectId })
		if door.ExitBlockedVoiceLines ~= nil then
			thread( PlayVoiceLines, door.ExitBlockedVoiceLines, true )
		else
			thread( PlayVoiceLines, HeroVoiceLines.InteractionBlockedVoiceLines, true )
		end
		thread( InCombatText, CurrentRun.Hero.ObjectId, text, 1.5 )
	end
end

function CannotAffordMetaupgrade( costTextboxId )
	PlaySound({ Name = "/SFX/Menu Sounds/MirrorCannotUpgrade" })
	thread(PulseText, { Id = costTextboxId, ScaleTarget = 1.5, ScaleDuration = 0.25, HoldDuration = 0, PulseBias = 0.1 })
	thread(PulseText, { Id = ScreenAnchors.LevelUpScreen.Components.SubTitle.Id, ScaleTarget = 1.1, ScaleDuration = 0.25, HoldDuration = 0, PulseBias = 0.1 })
	thread( PlayVoiceLines, HeroVoiceLines.NotEnoughDarknessVoiceLines, true )
	ModifyTextBox({ Id = costTextboxId, ColorTarget = Color.MetaUpgradePointsInvalidPulseColor, ColorDuration = 0.0})
	ModifyTextBox({ Id = ScreenAnchors.LevelUpScreen.Components.SubTitle.Id, ColorTarget = Color.MetaUpgradePointsInvalidPulseColor, ColorDuration = 0.0})
	wait(0.1)
	ModifyTextBox({ Id = costTextboxId, ColorTarget = Color.MetaUpgradePointsInvalid, ColorDuration = 0.8})
	ModifyTextBox({ Id = ScreenAnchors.LevelUpScreen.Components.SubTitle.Id, ColorTarget = Color.MetaUpgradePointsDisplay, ColorDuration = 0.8})
end

function CannotUnlockMetaupgrade( costTextboxId )
	PlaySound({ Name = "/SFX/Menu Sounds/MirrorCannotUpgrade" })
	thread(PulseText, { Id = costTextboxId, ScaleTarget = 1.25, ScaleDuration = 0.25, HoldDuration = 0, PulseBias = 0.1 })
	thread(PulseText, { Id = ScreenAnchors.LevelUpScreen.Components.SubTitleKeys.Id, ScaleTarget = 1.25, ScaleDuration = 0.25, HoldDuration = 0, PulseBias = 0.1 })
	ModifyTextBox({ Id = costTextboxId, ColorTarget = Color.MetaUpgradePointsInvalidPulseColor, ColorDuration = 0.0})
	ModifyTextBox({ Id = ScreenAnchors.LevelUpScreen.Components.SubTitleKeys.Id, ColorTarget = Color.MetaUpgradePointsInvalidPulseColor, ColorDuration = 0.0})
	wait(0.1)
	ModifyTextBox({ Id = costTextboxId, ColorTarget = Color.MetaUpgradePointsInvalid, ColorDuration = 0.8})
	ModifyTextBox({ Id = ScreenAnchors.LevelUpScreen.Components.SubTitleKeys.Id, ColorTarget = Color.MetaUpgradePointsDisplay, ColorDuration = 0.8})
end

function CannotRefundMetaupgrade( totalTextboxId )
	PlaySound({ Name = "/SFX/Menu Sounds/MirrorCannotUpgrade" })
	thread(PulseText, { Id = totalTextboxId, ScaleTarget = 1.25, ScaleDuration = 0.25, HoldDuration = 0, PulseBias = 0.1 })
	ModifyTextBox({ Id = totalTextboxId, ColorTarget = Color.MetaUpgradePointsInvalidPulseColor, ColorDuration = 0.0})
	wait(0.1)
	ModifyTextBox({ Id = totalTextboxId, ColorTarget = Color.MetaUpgradePointsDisplay, ColorDuration = 0.8})
end

function OnPlayerHealed( args )
	CreateAnimation({ Name = "HealthSparkleShower", DestinationId = CurrentRun.Hero.ObjectId, Group = "Overlay" })
	thread(DisplayPlayerHealingText, args)
end

function DisplayPlayerHealingText( args )

	if not ConfigOptionCache.ShowDamageNumbers then
		return
	end

	local amount = args.ActualHealAmount

	local healthColor = Color.UpgradeGreen
	thread(PopOverheadText, {Amount = amount, Text = "HealingAmount", Color = healthColor })

	CreateAnimation({ Name = "HealthBarFlash", DestinationId = ScreenAnchors.HealthFlash, Group = "Overlay", OffsetY = -15, OffsetX = 30})
	SetScaleX({ Id = ScreenAnchors.HealthFlash, Fraction = GetHealthFraction({ Id = CurrentRun.Hero.ObjectId }), Duration = 0 })

	PulseText({ Id = ScreenAnchors.HealthBack, ScaleTarget = 1.25, ScaleDuration = 0.35, HoldDuration = 0.0, PulseBias = 0 })
end

function DisplayEnemyHealingText( args )
	local objectId = args.triggeredById
	local amount = args.ActualHealAmount
	local healthColor = Color.UpgradeGreen
	thread(PopOverheadText, {TargetId = objectId, Amount = amount, Text = "HealingAmount", Color = healthColor })
end

function FirstTimeWeaponPickup( targetId )
	CreateAnimation({ Name = "HitSparkA", DestinationId = targetId })
	wait( 1 )
	ShakeScreen({ Speed = 1000, Distance = 8, Duration = 0.3 })
	AdjustColorGrading({ Name = "Team02", Duration = 0.2 })
	SetAnimation({ Name = "ZagreusLanding", DestinationId = CurrentRun.Hero.ObjectId })
	CreateAnimation({ Name = "ProjectileFlareIceDeath", DestinationId = targetId, Scale = 2.0 })
	PlaySound({ Name = "/Leftovers/Menu Sounds/TextReveal3" })
	thread( DoRumble, { { ScreenPreWait = 0.02, RightFraction = 0.17, Duration = 0.2 }, } )
	wait( 0.25 )
	AdjustColorGrading({ Name = "Off", Duration = 0.5 })
end

OnAutoUseFailed{
	function( triggerArgs )
		if not triggerArgs.OnCooldown then
			AutoUseFailedPresentation( triggerArgs.TriggeredByTable, triggerArgs.UserId )
		end
	end
}

function AutoUseFailedPresentation( useTarget, userId )

	if useTarget == nil or CurrentRun.Hero.HandlingDeath then
		return
	end
	PlaySound({ Name = useTarget.CannotUseSound or "/Leftovers/SFX/OutOfAmmo" , Id = useTarget.ObjectId })
	if CheckCooldown( "AutoUseFailed", 1 ) then
		thread( InCombatText, userId, useTarget.CannotUseText, 0.75 )
	end
end

function RelationshipChangedPresentation( componentId, index, isFinal )
	thread(RelationshipChangedPresentationThread, componentId, index, isFinal )
end

function RelationshipChangedPresentationThread( componentId, index, isFinal )
	wait( 0.5 + index * 0.1 )
	local scaleTarget = 1.1
	if isFinal then
		scaleTarget = 1.25
	end
	thread( PulseAnimation, { Id = componentId, ScaleTarget= scaleTarget, ScaleDuration = 0.3, HoldDuration = 0.3 })
end

-- Utilities below

function RepulseFromObject( args )
	local id = args.Id
	CreateAnimation({ Name = "Invincibubble", DestinationId = id, OffsetZ = args.OffsetZ, Scale = args.Scale })
	CreateAnimation({ Name = "RadialNovaRepulsion", DestinationId = id, OffsetZ = args.OffsetZ, Scale = args.Scale })
	PlaySound({ Name = "/Leftovers/SFX/InvincibleOnHit", DestinationId = id })
	local playerAngle = GetPlayerAngle()
	ApplyForce({ Id = CurrentRun.Hero.ObjectId, Speed = 1700, MaxSpeed = 1700, Angle = playerAngle + 180 })
	thread( DoRumble, { { ScreenPreWait = 0.02, LeftFraction = 0.17, Duration = 0.2 }, } )
	if args.VoiceLines ~= nil then
		thread( PlayVoiceLines, args.VoiceLines, true )
	end
	-- grip change to get the feel of sudden knockback
	SetThingProperty({ Property = "Grip", Value = 7000, DestinationId = CurrentRun.Hero.ObjectId, })
	ShakeScreen({ Speed = 1000, Distance = 8, Duration = 0.12 })
	AdjustRadialBlurDistance({ Fraction = 0.2, Duration = 0.002 })
	AdjustRadialBlurStrength({ Fraction = 2, Duration = 0.002 })
	waitScreenTime( 0.1 )
	AdjustRadialBlurStrength({ Fraction = 0, Duration = 0.06 })

	if args.Text ~= nil then
		thread( InCombatText, CurrentRun.Hero.ObjectId, args.Text, 1.5 )
	end
	waitScreenTime( 0.10 )
	StopAnimation({ Name = "Invincibubble", DestinationId = id })
	SetThingProperty({ Property = "Grip", Value = "Default", DestinationId = CurrentRun.Hero.ObjectId })
end

function PopOverheadText(args)

	local objectId = args.TargetId or CurrentRun.Hero.ObjectId
	local amount = args.Amount
	local text = args.Text

	local roundedAmount = round( amount )
	local textEnd = SpawnObstacle({ Name = "InvisibleTargetNoTimeModifier", DestinationId = objectId, Group = "Overlay", OffsetX = randomOffsetX, OffsetY = -280 })
	local textAnchor = SpawnObstacle({ Name = "BlankObstacleNoTimeModifier", DestinationId = objectId, Group = "Overlay", OffsetX = 0, OffsetY = -180 })

	local randomOffsetX = RandomInt( -30, 30 )

	local randomFontSize = RandomInt( 170, 180 )
	local color = args.Color

	CreateTextBox({
		Id = textAnchor, Text = text, GroupName = "Overlay",
		Justification = "CENTER",
		ShadowBlur = 0, ShadowColor = {60,100,70,1}, ShadowOffset = {0, 5},
		OutlineThickness = 3, OutlineColor = {0.0, 0.0, 0.0,1},
		Color = color,
		Font = "AlegreyaSansSCBold",
		FontSize = randomFontSize,
		OffsetY = 85,
		OffsetX = 80,
		Scale = 0.6,
		ScaleTarget = 0.6,
		LuaKey = "TempTextData",
		LuaValue = {Amount = roundedAmount}
	})
	waitScreenTime(0.1)
	SetColor({ Id = textAnchor, Color = Color.White, Duration = 0 })
	SetColor({ Id = textAnchor, Color = color, Duration = 0.4, EaseIn=0.99, EaseOut=1.0 })
	Move({ Id = textAnchor, DestinationId = textEnd, Speed = 200, EaseIn = 0.99, EaseOut = 1.0, TimeModifierFraction = 0.0 })
	ModifyTextBox({ Id = textAnchor, ScaleTarget = 0.3, ScaleDuration = 0.15,})
	waitScreenTime(0.45)
	Move({ Id = textAnchor, Angle = 270, Speed = 40, TimeModifierFraction = 0.0 })
	waitScreenTime(0.3)
	ModifyTextBox({ Id = textAnchor, FadeTarget = 0.0, FadeDuration = 0.1 })
	waitScreenTime(0.1)
	DestroyTextBox({ DestinationId = textAnchor })
	Destroy({ Ids = { textAnchor, textEnd } })
end

function PulseText(args)
	if args.ScaleOriginal == nil then
		args.ScaleOriginal = 1
	end
	if args.PulseBias == nil then
		args.PulseBias = 0.5
	end
	ModifyTextBox({ Id = args.Id, ScaleTarget = args.ScaleTarget, ScaleDuration = args.ScaleDuration * args.PulseBias, AutoSetDataProperties = false })
	wait(args.ScaleDuration + args.HoldDuration)
	ModifyTextBox({ Id = args.Id, ScaleTarget = args.ScaleOriginal, ScaleDuration = args.ScaleDuration * (1 - args.PulseBias), AutoSetDataProperties = false })
end

function PulseAnimation(args)
	if args.PulseBias == nil then
		args.PulseBias = 0.5
	end

	if args.ScaleTarget ~= nil then
		if args.ScaleOriginal == nil then
			args.ScaleOriginal = 1
		end
		SetScale({ Id = args.Id, Fraction = args.ScaleTarget, Duration = args.ScaleDuration * args.PulseBias})
		wait(args.ScaleDuration + args.HoldDuration)
		SetScale({ Id = args.Id, Fraction = args.ScaleOriginal, Duration = args.ScaleDuration * (1 - args.PulseBias)})
	else
		if args.ScaleOriginalX == nil then
			args.ScaleOriginalX = 1
		end

		if args.ScaleTargetX == nil then
			args.ScaleTargetX = args.ScaleOriginalX
		end

		if args.ScaleOriginalY == nil then
			args.ScaleOriginalY = 1
		end

		if args.ScaleTargetY == nil then
			args.ScaleTargetY = args.ScaleTargetY
		end
		SetScaleX({ Id = args.Id, Fraction = args.ScaleTargetX, Duration = args.ScaleDuration * args.PulseBias})
		SetScaleY({ Id = args.Id, Fraction = args.ScaleTargetY, Duration = args.ScaleDuration * args.PulseBias})
		wait(args.ScaleDuration + args.HoldDuration)
		SetScaleX({ Id = args.Id, Fraction = args.ScaleOriginalX, Duration = args.ScaleDuration * (1 - args.PulseBias)})
		SetScaleY({ Id = args.Id, Fraction = args.ScaleOriginalY, Duration = args.ScaleDuration * (1 - args.PulseBias)})
	end
end

function CannotUseLootPresentation( id, table )
	RepulseFromObject({ Id = id, Text = "UseBlockedByEnemies", OffsetZ = -70, Scale = 0.65, VoiceLines = HeroVoiceLines.InteractionBlockedVoiceLines })
end

function StartedTextLinesPresentation( source, presentation )
	DialogueBackground = CreateScreenObstacle({ Name = "DialogueBackground", X = ScreenCenterX, Y = ScreenCenterY, Group = "Combat_Menu" })
end

function FinishedTextLinesPresentation( source, presentation )
	SetAnimation({ Destination = DialogueBackground, Name = "DialogueBackgroundOut"})
	wait(0.1)
	Destroy({ Id = DialogueBackground })
end