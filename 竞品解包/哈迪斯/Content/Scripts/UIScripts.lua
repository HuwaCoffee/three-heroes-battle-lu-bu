--[[ * UI LIBRARY * ]]

Import "UIData.lua"

Using "ClickPoof"
Using "FullscreenFadeIn"
Using "FullscreenFadeInFast"
Using "FullscreenFadeOut"
Using "FullscreenFadeOutFast"
Using "Vignette"
Using "VignetteTintable"
Using "RemBGIntro"
Using "RemBG"
Using "RemBG_Overlay"
Using "LowHealthShroud"


OnPreThingCreation
{
	function( triggerArgs )
		-- References survive to objects that cannot survive a load
		ScreenAnchors = {}
		EnemyHealthDisplayAnchors = {}
		--ActiveToasts = {}
		DisableShopGamepadCursor()
	end
}

OnAnyLoad
{
	function( triggerArgs )
		FormatContainerIds = {}
		for formatName, formatTable in pairs( TextFormats ) do
			FormatContainerIds[formatName] = SpawnObstacle({ Name = "BlankObstacle" })
			formatTable.Name = formatName
			formatTable.Id = FormatContainerIds[formatName]
			CreateTextBox( formatTable )
		end
	end
}

function AddIcon( word, texturePath, useTooltip )
	Icons[word] = texturePath
	IconTooltips[word] = useTooltip
end

if IconTooltips == nil then
	IconTooltips = {}
end

if Icons == nil then
	Icons = {}
end

for iconName, iconData in pairs( IconData ) do
	Icons[iconName] = iconData.TexturePath
	IconTooltips[iconName] = iconData.UseTooltip
end

OnMenuOpened{ "PauseScreen",
	function( triggerArgs )

		if BootMenu then
			return
		end

		PauseSpeech({  })

	end
}

OnMenuCloseFinished{ "PauseScreen",
	function( triggerArgs )
		OnPauseScreenClosed()
	end
}

function OnPauseScreenClosed()
	if not SuppressVOResume then
		ResumeSpeech({  })
	else
		SuppressVOResume = false
	end
end

ViewedTooltips = ViewedTooltips or {}

function FadeObstacleIn( args )
	local id = args.Id
	local duration = args.Duration
	local direction = args.Direction
	local distance = args.Distance
	local includeText = args.IncludeText

	if direction ~= nil and distance ~= nil and distance ~= 0 then
		Move({ Id = id, Distance = distance, Angle = direction, Duration = duration, SmoothStep = true })
	end

	SetAlpha({ Id = id, Fraction = 0, Duration = 0.0 })
	SetAlpha({ Id = id, Fraction = 1, Duration = duration })
	if includeText then
		ModifyTextBox({ Id = id, FadeTarget = 0, Duration = 0 })
		ModifyTextBox({ Id = id, FadeTarget = 1, Duration = duration })
	end
end

function UnblockCombatUI( flag )
	-- Don't want to show, just want to re-enable the option
	if flag == nil then
		flag = "Generic"
	end
	CombatUI.Hide[flag] = nil
end

function ShowCombatUI( flag )
	UnblockCombatUI( flag )
	if not IsEmpty(CombatUI.Hide) then
		return
	end

	UnzeroMouseTether("AutoHide")

	if CombatUI.Hiding then
		DestroyCombatUI(nil, {IgnoreFlag = true})
	end

	-- Global needed to manage some UI states [GK 1/24/18]
	ShowingCombatUI = true

	if CurrentDeathAreaRoom == nil or not CurrentDeathAreaRoom.ShowResourceUIOnly then
		ShowTraitUI()
		ShowHealthUI()
		--ShowSuperMeter()
		ShowAmmoUI()
	end

	ShowResourceUIs()
	ShowObjectivesUI()

	thread(HideAfterDelay)
end

function ShowUIForDecision()
	ShowHealthUI()
	ShowResourceUIs()
	killTaggedThreads( CombatUI.HideThreadName )
end

function ShowResourceUIs()
	if GameState.MetaPoints > 0 then
		ShowMetaPointUI()
	end
	if CurrentRun.Money > 0 then
		ShowMoneyUI()
	end
	if GameState.GiftPoints > 0 then
		ShowGiftPointUI()
	end
	if GameState.LockKeys > 0 then
		ShowLockKeyUI()
	end
end

OnPlayerMoved{
	function ( args )
		StartHideAfterDelayThread()
	end
}

OnControlPressed{ "Rush Attack1 Attack2 Attack3 AutoLock Shout",
	function ( args )
		StartHideAfterDelayThread()
	end
}

function StartHideAfterDelayThread()
	thread(HideAfterDelay)

	-- Only show if there's nothing else hiding the UI
	if IsEmpty(CombatUI.Hide) and not ShowingCombatUI then
		ShowCombatUI()
	end
end

function HideAfterDelay()
	if not CombatUI.AutoHideEnabled then
		return
	end

	if SetThreadWait( CombatUI.HideThreadName, CombatUI.HideDelay ) then
		return
	end

	wait( CombatUI.HideDelay, CombatUI.HideThreadName )

	if CombatUI.AutoHideEnabled and not CombatUI.ShowingTraitDescription then
		HideCombatUI(nil, {IgnoreFlag = true})
		ZeroMouseTether("AutoHide")
	end
end

function HideCombatUI( flag, args )
	if args == nil or not args.IgnoreFlag then
		if flag == nil then
			flag = "Generic"
		end
		CombatUI.Hide[flag] = true
	end

	ShowingCombatUI = nil

	thread(HideCombatUIShadow)
	thread(HideTraitUI)
	if CombatUI.ShowingTraitDescription then
		HideAdvancedTooltip()
	end
	thread(HideMoneyUI)
	thread(HideMetaPointUI)
	thread(HideGiftPointUI)
	thread(HideLockKeyUI)
	--thread(HideSuperMeter)
	thread(HideObjectivesUI)
	thread(HideHealthUI)
	thread(HideStaminaUI)
	thread(HideAmmoUI)

	thread(MarkCombatUIHiding)
end

function MarkCombatUIHiding()
	CombatUI.Hiding = true
	wait (CombatUI.FadeDuration + 0.1)
	CombatUI.Hiding = false
end

function DestroyCombatUI( flag, args )
	if args == nil or not args.IgnoreFlag then
		if flag == nil then
			flag = "Generic"
		end
		CombatUI.Hide[flag] = true
	end
	ShowingCombatUI = nil
	DestroyTraitUI()
	DestroyMoneyUI()
	DestroyMetaPointUI()
	DestroyGiftPointUI()
	DestroyLockKeyUI()
	--DestroySuperMeter()
	DestroyHealthUI()
	DestroyAmmoUI()
	CombatUI.Hiding = false
end

function ResetUI()
	if CurrentRun then
		MoneyUI.LastValue = CurrentRun.Money
	end
	ResetHealthUI()
	--ResetSuperUI()
	ResetStaminaUI()
	ResetAmmoUI()
	CreateVignette()
	ActiveScreens = {}
end

function HideCombatUIShadow()
	if ScreenAnchors.Shadow== nil then
		return
	end

	Move({ Id = ScreenAnchors.Shadow, Distance = CombatUI.FadeDistance.Shadow, Angle = 180, Duration = CombatUI.FadeDuration, SmoothStep = true })
	SetAlpha({ Id = ScreenAnchors.Shadow, Fraction = 0, Duration = CombatUI.FadeDuration })

	wait ( CombatUI.FadeDuration)
	if ShowingCombatUI ~= nil then
		return
	end
	DestroyCombatUIShadow()
end

function DestroyCombatUIShadow()
	Destroy({ Id = ScreenAnchors.Shadow })
	ScreenAnchors.Shadow = nil
end

function ResetHealthUI()
	if GameState.HealthUI == nil then
		GameState.HealthUI = {}
	end
	GameState.HealthUI.LowHealthPresentation = false
	ClearHealthShroud()
end

function GetLowHealthUIThreshold( maxHealth )
	maxHealth = maxHealth or GetLifeProperty({Id = CurrentRun.Hero.ObjectId, Property = "MaxHealth"})
	local healthThreshold = maxHealth * HealthUI.LowHealthThreshold
	if HealthUI.LowHealthMaximum ~= nil then
		healthThreshold = math.min( healthThreshold, HealthUI.LowHealthMaximum )
	end
	if HealthUI.LowHealthMinimum ~= nil then
		healthThreshold = math.max( healthThreshold, HealthUI.LowHealthMinimum )
	end
	return healthThreshold
end

function ShowHealthUI()
	if ScreenAnchors.HealthBack ~= nil then
		return
	end

	if ScreenAnchors.Shadow == nil then
		ScreenAnchors.Shadow = CreateScreenObstacle({ Name = "BlankObstacle", Group = "Combat_UI", X = 0, Y = ScreenHeight })
		SetAnimation({ Name = "BarShadow", DestinationId = ScreenAnchors.Shadow })
	end

	ScreenAnchors.HealthBack = CreateScreenObstacle({Name = "BlankObstacle", Group = "Combat_UI", X = 10 - CombatUI.FadeDistance.Health, Y = ScreenHeight - 50})
	ScreenAnchors.HealthRally = CreateScreenObstacle({Name = "BlankObstacle", Group = "Combat_UI", X = 10 - CombatUI.FadeDistance.Health, Y = ScreenHeight - 50})
	ScreenAnchors.HealthFill = CreateScreenObstacle({Name = "BlankObstacle", Group = "Combat_UI", X = 10 - CombatUI.FadeDistance.Health, Y = ScreenHeight - 50})
	ScreenAnchors.HealthFlash =  CreateScreenObstacle({Name = "BlankObstacle", Group = "Combat_UI", X = 10 - CombatUI.FadeDistance.Health, Y = ScreenHeight - 50})

	CreateTextBox({ Id = ScreenAnchors.HealthBack, OffsetX = 366 + 8, OffsetY = -13,
			Font = "AlegreyaSansSCBold", FontSize = 24, ShadowRed = 0.1, ShadowBlue = 0.1, ShadowGreen = 0.1,
			OutlineColor = {0.113, 0.113, 0.113, 1}, OutlineThickness = 1,
			ShadowAlpha = 1.0, ShadowBlur = 0, ShadowOffsetY = 2, ShadowOffsetX = 0, Justification = "Left" })

	SetAnimation({ Name = "HealthBar", DestinationId = ScreenAnchors.HealthBack })

	SetAnimation({ Name = "HealthBarFill", DestinationId = ScreenAnchors.HealthFill })
	SetAnimationFrameTarget({ Name = "HealthBarFill", Fraction =  1 - GetHealthFraction({ Id = CurrentRun.Hero.ObjectId }), DestinationId = ScreenAnchors.HealthFill, Instant = true})
	SetColor({Id = ScreenAnchors.HealthFill, Color = Color.Black})

	SetAnimation({ Name = "HealthBarFillWhite", DestinationId = ScreenAnchors.HealthRally })
	SetAnimationFrameTarget({ Name = "HealthBarFillWhite", Fraction = 1 - GetHealthFraction({ Id = CurrentRun.Hero.ObjectId }), DestinationId = ScreenAnchors.HealthRally, Instant = true})
	SetColor({Id = ScreenAnchors.HealthRally, Color = Color.RallyHealth})

	thread(UpdateHealthUI)

	FadeObstacleIn({ Id = ScreenAnchors.HealthBack, Duration = CombatUI.FadeInDuration, IncludeText = true, Distance = CombatUI.FadeDistance.Health, Direction = 0 })
	FadeObstacleIn({ Id = ScreenAnchors.HealthRally, Duration = CombatUI.FadeInDuration, IncludeText = false, Distance = CombatUI.FadeDistance.Health, Direction = 0 })
	FadeObstacleIn({ Id = ScreenAnchors.HealthFill, Duration = CombatUI.FadeInDuration, IncludeText = false, Distance = CombatUI.FadeDistance.Health, Direction = 0 })
	FadeObstacleIn({ Id = ScreenAnchors.HealthFlash, Duration = CombatUI.FadeInDuration, IncludeText = false, Distance = CombatUI.FadeDistance.Health, Direction = 0 })
end

function UpdateHealthUI( damageEventArgs )
	local unit = CurrentRun.Hero
	local currentHealth = nil
	local maxHealth = nil
	if damageEventArgs ~= nil then
		currentHealth = damageEventArgs.VictimHealth
		maxHealth = damageEventArgs.VictimMaxHealth
	else
		currentHealth = GetLifeProperty({ Id = unit.ObjectId, Property = "Health" })
		maxHealth = GetLifeProperty({Id = unit.ObjectId, Property = "MaxHealth"})
	end
	if currentHealth == nil or maxHealth == nil then
		return
	end
	local rallyHealth = CurrentRun.Hero.RallyHealth.Store
	ModifyTextBox({ Id = ScreenAnchors.HealthBack, Text = "UI_PlayerHealth", LuaKey = "TempTextData", LuaValue = { Current = math.ceil(currentHealth), Maximum = math.ceil(maxHealth) }, AutoSetDataProperties = false })

	SetAnimationFrameTarget({ Name = "HealthBarFill", Fraction = 1 - (currentHealth) / maxHealth, DestinationId = ScreenAnchors.HealthFill })
	SetAnimationFrameTarget({ Name = "HealthBarFillWhite", Fraction = 1 - (currentHealth + rallyHealth) / maxHealth, DestinationId = ScreenAnchors.HealthRally })
	CurrentRun.Hero.RallyHealth.Cache =
	{
		CurrentHealth = currentHealth,
		MaxHealth = maxHealth
	}
end

function UpdateRallyHealthUI( )
	local unit = CurrentRun.Hero
	local rallyHealth = CurrentRun.Hero.RallyHealth.Store
	local currentHealth = nil
	local maxHealth = nil
	if CurrentRun.Hero.RallyHealth.Cache ~= nil then
		currentHealth = CurrentRun.Hero.RallyHealth.Cache.CurrentHealth
		maxHealth = CurrentRun.Hero.RallyHealth.Cache.MaxHealth
	else
		currentHealth = GetLifeProperty({ Id = unit.ObjectId, Property = "Health" })
		maxHealth = GetLifeProperty({Id = unit.ObjectId, Property = "MaxHealth"})
	end

	SetAnimationFrameTarget({ Name = "HealthBarFillWhite", Fraction = 1 - (currentHealth + rallyHealth) / maxHealth, DestinationId = ScreenAnchors.HealthRally })
end

function HideHealthUI()
	if ScreenAnchors.HealthBack == nil then
		return
	end
	local healthIds = {"HealthBack", "HealthFill", "HealthFlash", "HealthRally" }
	for i, id in pairs(healthIds) do
		Move({ Id = ScreenAnchors[id], Distance = CombatUI.FadeDistance.Health, Angle = 180, Duration = CombatUI.FadeDuration, SmoothStep = true })
		SetAlpha({ Id = ScreenAnchors[id], Fraction = 0, Duration = CombatUI.FadeDuration })
		ModifyTextBox({ Id = ScreenAnchors[id], FadeTarget = 0, Duration = CombatUI.FadeDuration, AutoSetDataProperties = false, })
	end

	wait ( CombatUI.FadeDuration)
	if ShowingCombatUI ~= nil then
		return
	end
	DestroyHealthUI()
end


function DestroyHealthUI ()
	Destroy({ Ids = {ScreenAnchors.HealthBack, ScreenAnchors.HealthFill, ScreenAnchors.HealthRally, ScreenAnchors.HealthFlash } })
	ModifyTextBox({ Id = ScreenAnchors.HealthBack, FadeTarget = 0, FadeDuration = 0, AutoSetDataProperties = false, })
	ScreenAnchors.HealthBack = nil
	ScreenAnchors.HealthFill = nil
	ScreenAnchors.HealthFlash = nil
	ScreenAnchors.HealthRally = nil
end

function ShowMetaPointUI()
	if ScreenAnchors.MetaPoint ~= nil then
		-- Already visible
		return
	end

	ScreenAnchors.MetaPoint = CreateScreenObstacle({ Name = "BlankObstacle", Group = "Combat_UI", X = ConsumableUI.StartX + ConsumableUI.SpacerX * 2  + CombatUI.FadeDistance.MetaPoint, Y = ConsumableUI.StartY + ConsumableUI.SpacerY * 0 })

	SetAnimation({ Name = "MetaPointIcon", DestinationId = ScreenAnchors.MetaPoint })
	SetScale({ Id = ScreenAnchors.MetaPoint, Fraction = 0.5, Duration = 0})

	CreateTextBox({ Id = ScreenAnchors.MetaPoint, Text = GameState.MetaPoints, OffsetX = -30, OffsetY = -2,
			Font = "AlegreyaSansSCBold", FontSize = 28, ShadowRed = 0.1, ShadowBlue = 0.1, ShadowGreen = 0.1,
			OutlineColor = {0.113, 0.113, 0.113, 1}, OutlineThickness = 3,
			ShadowAlpha = 1.0, ShadowBlur = 0, ShadowOffsetY = 2, ShadowOffsetX = 0, Justification = "Right" })

	FadeObstacleIn({ Id = ScreenAnchors.MetaPoint, Duration = CombatUI.FadeInDuration, IncludeText = true, Distance = CombatUI.FadeDistance.MetaPoint, Direction = 180 })
end

function HideMetaPointUI()
	if ScreenAnchors.MetaPoint == nil then
		return
	end
	Move({ Id = ScreenAnchors.MetaPoint, Distance = CombatUI.FadeDistance.MetaPoint, Angle = 0, Duration = CombatUI.FadeDuration, SmoothStep = true })
	SetAlpha({ Id = ScreenAnchors.MetaPoint, Fraction = 0, Duration = CombatUI.FadeDuration })
	ModifyTextBox({ Id = ScreenAnchors.MetaPoint, FadeTarget = 0, Duration = CombatUI.FadeDuration, AutoSetDataProperties = false, })

	wait( CombatUI.FadeDuration )
	if ShowingCombatUI ~= nil then
		return
	end
	DestroyMetaPointUI()
end

function DestroyMetaPointUI()
	Destroy({ Id = ScreenAnchors.MetaPoint })
	ModifyTextBox({ Id = ScreenAnchors.MetaPoint, FadeTarget = 0, FadeDuration = 0, AutoSetDataProperties = false, })
	ScreenAnchors.MetaPoint = nil
end

function UpdateMetaPointUI( newValue )
	ModifyTextBox({ Id = ScreenAnchors.MetaPoint, Text = newValue, AutoSetDataProperties = false, })
end

function ShowMoneyUI()
	if ScreenAnchors.MoneyIcon ~= nil then
		-- Already visible
		return
	end

	ScreenAnchors.MoneyIcon = CreateScreenObstacle({ Name = "BlankObstacle", Group = "Combat_UI", X = ConsumableUI.StartX + CombatUI.FadeDistance.Money, Y = ConsumableUI.StartY + ConsumableUI.SpacerY * -1 })

	SetAnimation({ Name = "CurrencyIcon", DestinationId = ScreenAnchors.MoneyIcon })
	SetScale({ Id = ScreenAnchors.MoneyIcon, Fraction = 0.5, Duration = 0})

	CreateTextBox({ Id = ScreenAnchors.MoneyIcon, Text = CurrentRun.Money, OffsetX = -30, OffsetY = -2,
			Font = "AlegreyaSansSCBold", FontSize = 28, ShadowRed = 0.1, ShadowBlue = 0.1, ShadowGreen = 0.1,
			OutlineColor = {0.113, 0.113, 0.113, 1}, OutlineThickness = 3,
			ShadowAlpha = 1.0, ShadowBlur = 0, ShadowOffsetY = 2, ShadowOffsetX = 0, Justification = "Right" })

	FadeObstacleIn({ Id = ScreenAnchors.MoneyIcon, Duration = CombatUI.FadeInDuration, IncludeText = true, Distance = CombatUI.FadeDistance.Money, Direction = 180 })

end

function HideMoneyUI()
	if ScreenAnchors.MoneyIcon == nil then
		return
	end

	Move({ Id = ScreenAnchors.MoneyIcon, Distance = CombatUI.FadeDistance.Money, Angle = 0, Duration = CombatUI.FadeDuration, SmoothStep = true })
	SetAlpha({ Id = ScreenAnchors.MoneyIcon, Fraction = 0, Duration = CombatUI.FadeDuration })
	ModifyTextBox({ Id = ScreenAnchors.MoneyIcon, FadeTarget = 0, Duration = CombatUI.FadeDuration, AutoSetDataProperties = false, })

	wait ( CombatUI.FadeDuration)
	if ShowingCombatUI ~= nil then
		return
	end
	DestroyMoneyUI()
end

function DestroyMoneyUI()
	Destroy({ Ids = { ScreenAnchors.MoneyIcon, ScreenAnchors.MoneyDelta, ScreenAnchors.MoneyDeltaMoveTargetId }})
	ModifyTextBox({ Id = ScreenAnchors.MoneyIcon, FadeTarget = 0, FadeDuration = 0, AutoSetDataProperties = false, })
	ModifyTextBox({ Id = ScreenAnchors.MoneyDelta, FadeTarget = 0, FadeDuration = 0, AutoSetDataProperties = false, })
	ScreenAnchors.MoneyIcon = nil
	ScreenAnchors.MoneyDelta = nil
	ScreenAnchors.MoneyDeltaMoveTargetId = nil
end

function UpdateMoneyUI( newValue )
	local valueDelta = newValue - MoneyUI.LastValue
	MoneyUI.LastValue = newValue
	MoneyUI.Floating = math.max(MoneyUI.Floating + valueDelta, 0)


	if valueDelta > 0 then
		thread(MoneyGainPresentation, newValue, valueDelta)
	elseif valueDelta < 0 then
		thread(MoneyLossPresentation, newValue, valueDelta)
	end

	if CurrentRun.CurrentRoom.Store ~= nil and CurrentRun.CurrentRoom.Store.SpawnedStoreItems ~= nil then
		for i, item in pairs(CurrentRun.CurrentRoom.Store.SpawnedStoreItems) do
			UpdateCostText( item, true )
		end
	end

	ModifyTextBox({ Id = ScreenAnchors.MoneyIcon, Text = CurrentRun.Money, AutoSetDataProperties = false, })

	if ScreenAnchors.MoneyIcon == nil then
		return
	end
end

function ResetStaminaUI()
	if true then
		return
	end
	if GameState.StaminaUI == nil then
		GameState.StaminaUI = {RunningThreads = 0}
	end
end

function ShowStaminaUI()
	if true then
		return
	end
	if ScreenAnchors.StaminaBarUI ~= nil then
		return
	end

	ScreenAnchors.StaminaBarUI = SpawnObstacle({ Name = "BlankObstacle", Group = "Combat_UI_World_Backing", DestinationId = CurrentRun.Hero.ObjectId })
	Attach({ Id = ScreenAnchors.StaminaBarUI, DestinationId = CurrentRun.Hero.ObjectId })
	SetAnimation({ Name = "DashBar", DestinationId = ScreenAnchors.StaminaBarUI })

	local maxPips = GetUnitDataValue({ Id = CurrentRun.Hero.ObjectId, Property = "MaxStamina" })
	local filledPips = GetStamina({ Id = CurrentRun.Hero.ObjectId})
	local scaleX = GetDashPipScaleX()
	local spacerX = 0
	if maxPips > 0 then
		spacerX = StaminaUI.BarLength / maxPips
	end
	local startX = StaminaUI.PipStartX + spacerX / 2

	ScreenAnchors.DashPips = {}
	for i = 1, maxPips do
		ScreenAnchors.DashPips[i] = SpawnObstacle({ Name = "BlankObstacle", Group = "Combat_UI_World", DestinationId = CurrentRun.Hero.ObjectId })
		Attach({ Id = ScreenAnchors.DashPips[i], DestinationId = CurrentRun.Hero.ObjectId, OffsetX = startX + spacerX * (i - 1), OffsetY = StaminaUI.PipStartY })
		UpdateDashPip( i, i <= filledPips )
		SetScaleX({ Id = ScreenAnchors.DashPips[i], Fraction = scaleX, Duration = 0 })
	end

	thread(HideIfStaminaBarFull)
end

function GetDashPipScaleX()
	if true then
		return
	end
	return StaminaUI.BarLength / (StaminaUI.PipWidth * GetUnitDataValue({ Id = CurrentRun.Hero.ObjectId, Property = "MaxStamina" }))
end

function RefreshStaminaUI()
	if true then
		return
	end
	if ScreenAnchors.StaminaBarUI ~= nil then
		HideStaminaUI()
		ShowStaminaUI()
	end
end

function HideStaminaUI()
	if true then
		return
	end
	Destroy({ Id = ScreenAnchors.StaminaBarUI })
	Destroy({ Ids =  ScreenAnchors.DashPips })
	ScreenAnchors.StaminaBarUI = nil
end

function UpdateDashPip(index, filled)
	if true then
		return
	end
	local maxPips = GetUnitDataValue({ Id = CurrentRun.Hero.ObjectId, Property = "MaxStamina" })
	local spacerX = 0
	if maxPips > 0 then
		spacerX = StaminaUI.BarLength / maxPips
	end
	local startX = StaminaUI.PipStartX + spacerX / 2
	local animationName = "DashPipEmpty"
	if filled then
		animationName = "DashPipFilled"
	end

	SetAnimation({ Name = animationName, DestinationId = ScreenAnchors.DashPips[index]})
end

function UpdateStaminaBar()
	if true then
		return
	end
	if ScreenAnchors.StaminaBarUI == nil then
		if ShowingCombatUI == nil then
			return
		end
		ShowStaminaUI()
	end

	local maxPips = GetUnitDataValue({ Id = CurrentRun.Hero.ObjectId, Property = "MaxStamina" })
	if maxPips == nil then
		return
	end

	for index = 1, maxPips do
		UpdateDashPip( index, index <= GetStamina({ Id = CurrentRun.Hero.ObjectId }) )
	end

	thread(HideIfStaminaBarFull)
end

function HideIfStaminaBarFull()
	if true then
		return
	end
	if not IsStaminaFull({Id = CurrentRun.Hero.ObjectId}) then
		return
	end
	GameState.StaminaUI.RunningThreads = GameState.StaminaUI.RunningThreads + 1
	wait(StaminaUI.HideDelay)
	GameState.StaminaUI.RunningThreads = GameState.StaminaUI.RunningThreads - 1
	if IsStaminaFull({Id = CurrentRun.Hero.ObjectId}) and GameState.StaminaUI.RunningThreads == 0 then
		HideStaminaUI()
	end
end

function ResetAmmoUI()
	GameState.AmmoUI = {
		RunningThreads = 0
	}
end

function ShowAmmoUI()
	if ScreenAnchors.AmmoIndicatorUI ~= nil then
		return
	end
	ScreenAnchors.AmmoIndicatorUI = CreateScreenObstacle({ Name = "BlankObstacle", Group = "Combat_UI", X = 512, Y = ScreenHeight - 62 })
	CreateAnimation({ Name = "AmmoIndicatorIcon", DestinationId = ScreenAnchors.AmmoIndicatorUI})
	CreateTextBox({ Id = ScreenAnchors.AmmoIndicatorUI, OffsetX = 17, OffsetY = -2,
			Font = "AlegreyaSansSCBold", FontSize = 24, ShadowRed = 0.1, ShadowBlue = 0.1, ShadowGreen = 0.1,
			OutlineColor = {0.113, 0.113, 0.113, 1}, OutlineThickness = 1,
			ShadowAlpha = 1.0, ShadowBlur = 0, ShadowOffsetY = 2, ShadowOffsetX = 0, Justification = "Left" })
	UpdateAmmoText()

	FadeObstacleIn({ Id = ScreenAnchors.AmmoIndicatorUI, Duration = CombatUI.FadeInDuration, IncludeText = true, Distance = CombatUI.FadeDistance.Ammo, Direction = 0 })
end

function UpdateAmmoUI()
	UpdateAmmoText()

end

function UpdateAmmoText()
	local ammoData = {
		Current = GetWeaponProperty({ Id = CurrentRun.Hero.ObjectId, WeaponName = "RangedWeapon", Property = "Ammo" }),
		Maximum = GetWeaponMaxAmmo({ Id = CurrentRun.Hero.ObjectId, WeaponName = "RangedWeapon" })
	}

	if IsInfiniteAmmoTraitActive() then
		ModifyTextBox({ Id = ScreenAnchors.AmmoIndicatorUI, Text = "UI_Infinity", OffsetY = -2, AutoSetDataProperties = false, })
	else
		ModifyTextBox({ Id = ScreenAnchors.AmmoIndicatorUI, Text = "UI_AmmoText", OffsetY = -2, LuaKey = "TempTextData", LuaValue = ammoData, AutoSetDataProperties = false, })
	end
end

function HideAmmoUI()
	if ScreenAnchors.AmmoIndicatorUI == nil then
		return
	end

	Move({ Id = ScreenAnchors.AmmoIndicatorUI, Distance = CombatUI.FadeDistance.Ammo, Angle = 180, Duration = CombatUI.FadeDuration, SmoothStep = true })
	SetAlpha({ Id = ScreenAnchors.AmmoIndicatorUI, Fraction = 0, Duration = CombatUI.FadeDuration })
	ModifyTextBox({ Id = ScreenAnchors.AmmoIndicatorUI, FadeTarget = 0, Duration = CombatUI.FadeDuration, AutoSetDataProperties = false, })

	wait( CombatUI.FadeDuration)
	if ShowingCombatUI ~= nil then
		return
	end
	DestroyAmmoUI()
end

function DestroyAmmoUI()
	Destroy({ Id = ScreenAnchors.AmmoIndicatorUI })
	ModifyTextBox({ Id = ScreenAnchors.AmmoIndicatorUI, FadeTarget = 0, FadeDuration = 0, AutoSetDataProperties = false, })
	ScreenAnchors.AmmoIndicatorUI = nil
end

function ShowGiftPointUI()
	if ScreenAnchors.GiftPointIndicatorUI ~= nil then
		return
	end
	ScreenAnchors.GiftPointIndicatorUI = CreateScreenObstacle({ Name = "BlankObstacle", Group = "Combat_UI", X = ConsumableUI.StartX + ConsumableUI.SpacerX * 2  + CombatUI.FadeDistance.GiftPoint, Y = ConsumableUI.StartY + ConsumableUI.SpacerY * -2 })
	SetAnimation({ Name = "GiftIcon", DestinationId = ScreenAnchors.GiftPointIndicatorUI})
	SetScale({ Id = ScreenAnchors.GiftPointIndicatorUI, Fraction = 0.5, Duration = 0})

	CreateTextBox({ Id = ScreenAnchors.GiftPointIndicatorUI, Text = GameState.UI_GiftPoint, OffsetX = -30, OffsetY = -2,
			Font = "AlegreyaSansSCBold", FontSize = 28, ShadowRed = 0.1, ShadowBlue = 0.1, ShadowGreen = 0.1,
			OutlineColor = {0.113, 0.113, 0.113, 1}, OutlineThickness = 3,
			ShadowAlpha = 1.0, ShadowBlur = 0, ShadowOffsetY = 2, ShadowOffsetX = 0, Justification = "Right",  LuaKey = "TempTextData", LuaValue = { Amount = GameState.GiftPoints } })
	UpdateGiftPointUI()

	FadeObstacleIn({ Id = ScreenAnchors.GiftPointIndicatorUI, Duration = CombatUI.FadeInDuration, IncludeText = true, Distance = CombatUI.FadeDistance.GiftPoint, Direction = 180 })
end

function UpdateGiftPointUI()
	ModifyTextBox({ Id = ScreenAnchors.GiftPointIndicatorUI, Text = "UI_GiftPoint", OffsetY = 0, LuaKey = "TempTextData", LuaValue = { Amount = GameState.GiftPoints }, AutoSetDataProperties = false, })
end

function HideGiftPointUI()
	if ScreenAnchors.GiftPointIndicatorUI == nil then
		return
	end

	Move({ Id = ScreenAnchors.GiftPointIndicatorUI, Distance = CombatUI.FadeDistance.GiftPoint, Angle = 0, Duration = CombatUI.FadeDuration, SmoothStep = true })
	SetAlpha({ Id = ScreenAnchors.GiftPointIndicatorUI, Fraction = 0, Duration = CombatUI.FadeDuration })
	ModifyTextBox({ Id = ScreenAnchors.GiftPointIndicatorUI, FadeTarget = 0, Duration = CombatUI.FadeDuration, AutoSetDataProperties = false, })

	wait( CombatUI.FadeDuration )
	if ShowingCombatUI ~= nil then
		return
	end
	DestroyGiftPointUI()
end

function DestroyGiftPointUI()
	Destroy({ Id = ScreenAnchors.GiftPointIndicatorUI })
	ModifyTextBox({ Id = ScreenAnchors.GiftPointIndicatorUI, FadeTarget = 0, FadeDuration = 0, AutoSetDataProperties = false, })
	ScreenAnchors.GiftPointIndicatorUI = nil
end

function ShowLockKeyUI()
	if ScreenAnchors.LockKeyIndicatorUI ~= nil then
		return
	end
	ScreenAnchors.LockKeyIndicatorUI = CreateScreenObstacle({ Name = "BlankObstacle", Group = "Combat_UI", X = ConsumableUI.StartX + ConsumableUI.SpacerX * 2  + CombatUI.FadeDistance.LockKey, Y = ConsumableUI.StartY + ConsumableUI.SpacerY * -3 })
	SetAnimation({ Name = "LockKeyIcon", DestinationId = ScreenAnchors.LockKeyIndicatorUI})
	SetScale({ Id = ScreenAnchors.LockKeyIndicatorUI, Fraction = 0.5, Duration = 0})

	CreateTextBox({ Id = ScreenAnchors.LockKeyIndicatorUI, Text = GameState.UI_LockKey, OffsetX = -30, OffsetY = -2,
			Font = "AlegreyaSansSCBold", FontSize = 28, ShadowRed = 0.1, ShadowBlue = 0.1, ShadowGreen = 0.1,
			OutlineColor = {0.113, 0.113, 0.113, 1}, OutlineThickness = 3,
			ShadowAlpha = 1.0, ShadowBlur = 0, ShadowOffsetY = 2, ShadowOffsetX = 0, Justification = "Right",  LuaKey = "TempTextData", LuaValue = { Amount = GameState.LockKeys } })
	UpdateLockKeyUI()

	FadeObstacleIn({ Id = ScreenAnchors.LockKeyIndicatorUI, Duration = CombatUI.FadeInDuration, IncludeText = true, Distance = CombatUI.FadeDistance.LockKey, Direction = 180 })
end

function UpdateLockKeyUI()
	ModifyTextBox({ Id = ScreenAnchors.LockKeyIndicatorUI, Text = "UI_LockKey", OffsetY = 0, LuaKey = "TempTextData", LuaValue = { Amount = GameState.LockKeys } })
end

function HideLockKeyUI()
	if ScreenAnchors.LockKeyIndicatorUI == nil then
		return
	end

	Move({ Id = ScreenAnchors.LockKeyIndicatorUI, Distance = CombatUI.FadeDistance.LockKey, Angle = 0, Duration = CombatUI.FadeDuration, SmoothStep = true })
	SetAlpha({ Id = ScreenAnchors.LockKeyIndicatorUI, Fraction = 0, Duration = CombatUI.FadeDuration })
	ModifyTextBox({ Id = ScreenAnchors.LockKeyIndicatorUI, FadeTarget = 0, Duration = CombatUI.FadeDuration })

	wait( CombatUI.FadeDuration)
	if ShowingCombatUI ~= nil then
		return
	end
	DestroyLockKeyUI()
end

function DestroyLockKeyUI()
	Destroy({ Id = ScreenAnchors.LockKeyIndicatorUI })
	ModifyTextBox({ Id = ScreenAnchors.LockKeyIndicatorUI, FadeTarget = 0, FadeDuration = 0 })
	ScreenAnchors.LockKeyIndicatorUI = nil
end


function ResetSuperUI()
	GameState.SuperUI = {
		LastUIValue = 0,
	}
end

function ShowSuperMeter()

	if ScreenAnchors.SuperMeterIcon ~= nil then
		-- Already visible
		return
	end

	ScreenAnchors.SuperMeterIcon = CreateScreenObstacle({ Name = "BlankObstacle", Group = "Combat_UI", X = 10 - CombatUI.FadeDistance.Super, Y = ScreenHeight - 10})

	SetAnimation({ Name = "WrathBar", DestinationId = ScreenAnchors.SuperMeterIcon })

	local superMeterPoints = CurrentRun.Hero.SuperMeter
	if superMeterPoints == nil then
		superMeterPoints = 0
	end

	CreateTextBox({ Id = ScreenAnchors.SuperMeterIcon, OffsetX = 366 + 8, OffsetY = -15,
			Font = "AlegreyaSansSCBold", FontSize = 24, ShadowRed = 0.1, ShadowBlue = 0.1, ShadowGreen = 0.1,
			OutlineColor = {0.113, 0.113, 0.113, 1}, OutlineThickness = 1,
			ShadowAlpha = 1.0, ShadowBlur = 0, ShadowOffsetY = 2, ShadowOffsetX = 0, Justification = "Left" })

	ScreenAnchors.SuperPipBackingIds = {}
	ScreenAnchors.SuperPipIds = {}
	local pipXSize = SuperUI.PipXWidth * CurrentRun.Hero.ExMoveThreshold/SuperUI.BaseMoveThreshold
	for i = 1, CurrentRun.Hero.SuperMeterLimit / CurrentRun.Hero.ExMoveThreshold do
		table.insert( ScreenAnchors.SuperPipBackingIds, CreateScreenObstacle({ Name = "BlankObstacle", Group = "Combat_UI", X = SuperUI.PipXStart + ( i - 1 ) * pipXSize - CombatUI.FadeDistance.Super, Y = SuperUI.PipY}) )
		table.insert( ScreenAnchors.SuperPipIds, CreateScreenObstacle({ Name = "BlankObstacle", Group = "Combat_UI", X = SuperUI.PipXStart + ( i - 1 ) * pipXSize - CombatUI.FadeDistance.Super, Y = SuperUI.PipY}) )
		local fillPercent = 0
		if superMeterPoints > (i - 1) * CurrentRun.Hero.ExMoveThreshold then
			fillPercent = math.min(1, (superMeterPoints - (i - 1) * CurrentRun.Hero.ExMoveThreshold) / CurrentRun.Hero.ExMoveThreshold )
		end
		UpdateSuperUIComponent(i, fillPercent )
	end

	UpdateSuperMeterUI()

	FadeObstacleIn({ Id = ScreenAnchors.SuperMeterIcon, Duration = CombatUI.FadeInDuration, IncludeText = true, Distance = CombatUI.FadeDistance.Super, Direction = 0 })
	for i, pipId in pairs(ScreenAnchors.SuperPipIds) do
		FadeObstacleIn({ Id = pipId, Duration = CombatUI.FadeInDuration, IncludeText = false, Distance = CombatUI.FadeDistance.Super, Direction = 0 })
	end
	for i, pipId in pairs(ScreenAnchors.SuperPipBackingIds) do
		FadeObstacleIn({ Id = pipId, Duration = CombatUI.FadeInDuration, IncludeText = false, Distance = CombatUI.FadeDistance.Super, Direction = 0 })
	end
end

function HideSuperMeter()
	if ScreenAnchors.SuperMeterIcon == nil then
		-- Already hidden
		return
	end

	Move({ Id = ScreenAnchors.SuperMeterIcon, Distance = CombatUI.FadeDistance.Super, Angle = 180, Duration = CombatUI.FadeDuration, SmoothStep = true })
	SetAlpha({ Id = ScreenAnchors.SuperMeterIcon, Fraction = 0, Duration = CombatUI.FadeDuration })
	ModifyTextBox({ Id = ScreenAnchors.SuperMeterIcon, FadeTarget = 0, Duration = CombatUI.FadeDuration })

	for i, pipId in pairs(ScreenAnchors.SuperPipIds) do
		Move({ Id = pipId, Distance = CombatUI.FadeDistance.Super, Angle = 180, Duration = CombatUI.FadeDuration, SmoothStep = true })
		SetAlpha({ Id = pipId, Fraction = 0, Duration = CombatUI.FadeDuration })
	end

	for i, pipId in pairs(ScreenAnchors.SuperPipBackingIds) do
		Move({ Id = pipId, Distance = CombatUI.FadeDistance.Super, Angle = 180, Duration = CombatUI.FadeDuration, SmoothStep = true })
		SetAlpha({ Id = pipId, Fraction = 0, Duration = CombatUI.FadeDuration })
	end

	wait (CombatUI.FadeDuration)
	if ShowingCombatUI ~= nil then
		return
	end
	DestroySuperMeter()
end

function DestroySuperMeter()
	Destroy({ Id = ScreenAnchors.SuperMeterIcon })
	Destroy({ Ids =  ScreenAnchors.SuperPipIds })
	Destroy({ Ids =  ScreenAnchors.SuperPipBackingIds })
	ModifyTextBox({ Id = ScreenAnchors.SuperMeterIcon, FadeTarget = 0, FadeDuration = 0 })
	ScreenAnchors.SuperMeterIcon = nil
	ScreenAnchors.SuperPipIds = nil
	ScreenAnchors.SuperPipBackingIds = nil
	-- LastUIValue is the last value the UI has updated to display, so we zero it out when destroying the UI
	GameState.SuperUI.LastUIValue = 0
end

function UpdateSuperUIComponent( index , filled )
	local animationName = "WrathPipEmpty"
	if filled > 0 then
		animationName = "WrathPipFull"
	end
	local baseFraction = CurrentRun.Hero.ExMoveThreshold/SuperUI.BaseMoveThreshold * 1.0
	SetAnimation({ Name = "WrathPipEmpty", DestinationId = ScreenAnchors.SuperPipBackingIds[index] })
	SetScaleX({ Id = ScreenAnchors.SuperPipBackingIds[index], Fraction = baseFraction, Duration = 0})

	SetAnimation({ Name = animationName, DestinationId = ScreenAnchors.SuperPipIds[index] })
	SetScaleX({ Id = ScreenAnchors.SuperPipIds[index], Fraction = baseFraction * filled , Duration = 0})
end

function UpdateSuperMeterUI()
	if ScreenAnchors.SuperMeterIcon == nil then
		return
	end

	local superMeterPoints = CurrentRun.Hero.SuperMeter
	if superMeterPoints == nil then
		superMeterPoints = 0
	end

	for i = 1, CurrentRun.Hero.SuperMeterLimit / CurrentRun.Hero.ExMoveThreshold do
		local fillPercent = 0
		if superMeterPoints > (i - 1) * CurrentRun.Hero.ExMoveThreshold then
			fillPercent = math.min(1, (superMeterPoints - (i - 1) * CurrentRun.Hero.ExMoveThreshold) / CurrentRun.Hero.ExMoveThreshold )
		end
		UpdateSuperUIComponent(i, fillPercent )
	end

	ModifyTextBox({ Id = ScreenAnchors.SuperMeterIcon, Text = "UI_SuperText", LuaKey = "TempTextData", LuaValue = { Current = math.floor(superMeterPoints), Maximum = CurrentRun.Hero.SuperMeterLimit } })
	GameState.SuperUI.LastUIValue = superMeterPoints
end

function SuperMeterFeedback( currentRun, full )
	local newValue = currentRun.Hero.SuperMeter
	if full then
		if not SuperMeterFull then
			-- global variable used for meter feedback
			SuperMeterFull = true
			UpdateSuperMeterUI()
			ModifyTextBox({ Id = ScreenAnchors.SuperMeterIcon, ColorTarget = Color.Orange, ColorDuration = 0.25, ScaleTarget = 2.15, ScaleDuration = 0.25 })
			ModifyTextBox({ Id = ScreenAnchors.SuperMeterIcon, ColorTarget = Color.White, ColorDuration = 0.35, ScaleTarget = 1.0, ScaleDuration = 0.35, Delay = 0.25 })
			PlaySound({ Name = "/Leftovers/SFX/FieldReviveSFX", Id = ScreenAnchors.SuperMeterIcon })
			PlaySound({ Name = "/Leftovers/SFX/AuraOff", Id = ScreenAnchors.SuperMeterIcon })
			while currentRun.Hero.SuperMeter == currentRun.Hero.SuperMeterLimit do
				ModifyTextBox({ Id = ScreenAnchors.SuperMeterIcon, ColorTarget = Color.White, ColorDuration = 0.15, ScaleTarget = 1.65, ScaleDuration = 0.15 })
				wait(0.15)
				ModifyTextBox({ Id = ScreenAnchors.SuperMeterIcon, ColorTarget = Color.Orange, ColorDuration = 0.25, ScaleTarget = 1.0, ScaleDuration = 0.25 })
				wait(0.25)
				ModifyTextBox({ Id = ScreenAnchors.SuperMeterIcon, ColorTarget = Color.White, ColorDuration = 1.5, ScaleTarget = 2.0, ScaleDuration = 1.5 })
				wait(0.15)
				ModifyTextBox({ Id = ScreenAnchors.SuperMeterIcon, ColorTarget = Color.Orange, ColorDuration = 0.25, ScaleTarget = 1.0, ScaleDuration = 2.0 })
				wait(2.0)
			end
		end
	else
		UpdateSuperMeterUI()
		if currentRun.Hero.SuperMeter >= ( currentRun.Hero.SuperMeterLimit * 0.75 ) then
			-- nearly full
			ModifyTextBox({ Id = ScreenAnchors.SuperMeterIcon, ColorTarget = Color.Orange, ColorDuration = 0.15, ScaleTarget = 1.65, ScaleDuration = 0.15 })
			ModifyTextBox({ Id = ScreenAnchors.SuperMeterIcon, ColorTarget = Color.White, ColorDuration = 0.35, ScaleTarget = 1.0, ScaleDuration = 0.35, Delay = 0.15 })
		elseif currentRun.Hero.SuperMeter >= ( currentRun.Hero.SuperMeterLimit * 0.25 ) and currentRun.Hero.SuperMeter < ( currentRun.Hero.SuperMeterLimit * 0.75 ) then
			-- half full
			ModifyTextBox({ Id = ScreenAnchors.SuperMeterIcon, ColorTarget = Color.Orange, ColorDuration = 0.15, ScaleTarget = 1.45, ScaleDuration = 0.15 })
			ModifyTextBox({ Id = ScreenAnchors.SuperMeterIcon, ColorTarget = Color.White, ColorDuration = 0.35, ScaleTarget = 1.0, ScaleDuration = 0.35, Delay = 0.15 })
		else
			-- otherwise
			ModifyTextBox({ Id = ScreenAnchors.SuperMeterIcon, ColorTarget = Color.Orange, ColorDuration = 0.15, ScaleTarget = 1.25, ScaleDuration = 0.15 })
			ModifyTextBox({ Id = ScreenAnchors.SuperMeterIcon, ColorTarget = Color.White, ColorDuration = 0.35, ScaleTarget = 1.0, ScaleDuration = 0.35, Delay = 0.15 })
		end
	end
end

function UpdateSuperMeter( currentRun )
	--[[
	local newValue = currentRun.Hero.SuperMeter
	if newValue == currentRun.Hero.SuperMeterLimit then
		thread( SuperMeterFeedback, currentRun, true )
	else
		thread( SuperMeterFeedback, currentRun )
	end
	wait(0.15)
	--]]
end

function ShowTraitUI()
	if ScreenAnchors.TraitAnchorIds ~= nil then
		-- Already visible
		return
	end

	ScreenAnchors.TraitAnchorIds = {}

	local locationY = TraitUI.StartY
	for k, trait in pairs( CurrentRun.Hero.Traits ) do
		TraitUIAdd( trait, true )
	end

	for k, upgradeName in pairs( CurrentRun.EnemyUpgrades ) do
		local upgradeData = EnemyUpgradeData[upgradeName]
		TraitUIAdd( upgradeData, true )
	end

	if CombatUI.ShowingTraitDescription then
		TraitUICreateTraitText()
	end
end

function TraitUIAdd( trait, useFade )
	if ScreenAnchors.TraitAnchorIds == nil or trait.Hidden then
		return
	end

	local updatedTrait = IsExistingTraitShown( trait )
	UpdateTraitNumber( trait )

	if not updatedTrait then
		local locationY = TraitUI.StartY + (#ScreenAnchors.TraitAnchorIds * TraitUI.SpacerY)
		TraitUICreateComponent( trait, TraitUI.StartX + (#ScreenAnchors.TraitAnchorIds % 2) * TraitUI.OddSpacerX, locationY, useFade )
		if not useFade then
			NewTraitAcquiredPresentation(trait.AnchorId)
		end
	else
		trait = GetExistingUITrait( trait )
		if not useFade then
			DuplicateTraitAcquiredPresentation(trait.AnchorId)
		end
	end
	if not useFade then
		TraitAcquiredPresentation(trait.AnchorId)
	end

	if useFade then
		FadeObstacleIn({ Id = trait.AnchorId, Duration = CombatUI.FadeInDuration, IncludeText = true, Direction = 0, Distance = CombatUI.FadeDistance.Trait})
		if trait.TraitIconOverlay ~= nil then
			FadeObstacleIn({ Id = trait.TraitIconOverlay, Duration = CombatUI.FadeInDuration, IncludeText = false, Direction = 0, Distance = CombatUI.FadeDistance.Trait })
		end
	end
end

function IsExistingTraitShown( trait )
	for k, existingTrait in pairs( CurrentRun.Hero.Traits ) do
		if existingTrait.AnchorId ~= nil and AreTraitsIdentical(trait, existingTrait) then
			return true
		end
	end
	return false
end

function GetExistingUITrait( trait )
	for k, existingTrait in pairs( CurrentRun.Hero.Traits ) do
		if AreTraitsIdentical(trait, existingTrait) then
			if existingTrait.AnchorId ~= nil then
				return existingTrait
			end
		end
	end
	return nil
end

function UpdateTraitNumber( trait )
	local existingTraitData = GetExistingUITrait( trait )
	if existingTraitData ~= nil then
		DestroyTextBox({ Id = existingTraitData.AnchorId })
		TraitUICreateText( existingTraitData )
	end
end

function TraitUICreateText( trait )
	local xOffset = 40
	local traitCount = GetTraitCount(CurrentRun.Hero, trait)
	if traitCount > 1 then
		CreateTextBox({ Id = trait.AnchorId, Text = "UI_TraitLevel", Font = "AlegreyaSansSCBold", ShadowBlur = 0, ShadowColor = {0,0,0,1}, ShadowOffset={1, 2}, FontSize = 18, OffsetX = xOffset, OffsetY = 0 , Justification = "Left", LuaKey = "TempTextData", LuaValue = { Amount = traitCount } })
		xOffset = xOffset + 45
	end

	if trait.RemainingRooms ~= nil or ( trait.UsesAsRooms and trait.RemainingUses ~= nil ) then
		local time = trait.RemainingRooms or trait.RemainingUses or 1
		CreateTextBox({ Id = trait.AnchorId, Text = "UI_Time", Font = "AlegreyaSCBold", ShadowBlur = 0, ShadowColor = {0,0,0,1}, ShadowOffset={1, 2}, FontSize = 18, OffsetX = xOffset, OffsetY = 0 , Justification = "Left", LuaKey = "TempTextData", LuaValue = { Time = math.floor(time)} })
		xOffset = xOffset + 40
	end

	local traitName = trait.Name
	if not IsTraitActive( trait ) then
		traitName = trait.Name .. "_Inactive"
	end
end

function TraitUICreateTraitText()
	if not ShowingCombatUI then
		return
	end

	killTaggedThreads( "DestroyTrait" )
	local noVisibleTraits = true

	for i, trait in pairs(CurrentRun.Hero.Traits) do
		local existingTrait = GetExistingUITrait( trait )
		if existingTrait ~= nil then
			if not existingTrait.Hidden then
				noVisibleTraits = false
			end

			if existingTrait.AdditionalDataAnchorId == nil then
				existingTrait.AdditionalDataAnchorId = CreateScreenObstacle({ Name = "BlankObstacle", Group="Combat_Menu_Overlay" })
				SetAnimation({ Name = "TraitDescriptionBacking", DestinationId = existingTrait.AdditionalDataAnchorId, OffsetX = 40 })
				SetScaleX({ Id = existingTrait.AdditionalDataAnchorId, Fraction = 1 })
				SetColor({ Id = existingTrait.AdditionalDataAnchorId })
				Attach({ Id = existingTrait.AdditionalDataAnchorId, DestinationId = existingTrait.AnchorId })
			end

			SetAlpha({ Id = existingTrait.AdditionalDataAnchorId, Fraction = 0, Duration = 0.0 })
			SetAlpha({ Id = existingTrait.AdditionalDataAnchorId, Fraction = 1, Duration = 0.15 })

			SetTraitTextData( existingTrait, {OldOnly = true })
			DestroyTextBox({ Id = existingTrait.AdditionalDataAnchorId })

			local xOffset = 40
			local traitCount = GetTraitCount(CurrentRun.Hero, trait)
			if traitCount > 1 then
				CreateTextBox({ Id = existingTrait.AdditionalDataAnchorId, Text = "UI_TraitLevel", Font = "AlegreyaSansSCBold", ShadowBlur = 0, ShadowColor = {0,0,0,1}, ShadowOffset={1, 2}, FontSize = 18, OffsetX = xOffset, OffsetY = 0 , Justification = "Left", LuaKey = "TempTextData", LuaValue = { Amount = traitCount } })
				xOffset = xOffset + 45
			end
			if trait.RemainingRooms ~= nil or ( trait.UsesAsRooms and trait.RemainingUses ~= nil ) then
				local time = trait.RemainingRooms or trait.RemainingUses or 1
				CreateTextBox({ Id = existingTrait.AdditionalDataAnchorId, Text = "UI_Time", Font = "AlegreyaSCBold", ShadowBlur = 0, ShadowColor = {0,0,0,1}, ShadowOffset={1, 2}, FontSize = 18, OffsetX = xOffset, OffsetY = 0 , Justification = "Left", LuaKey = "TempTextData", LuaValue = { Time = math.floor(time)} })
				xOffset = xOffset + 40
			end

			local traitName = trait.Name
			if not IsTraitActive( trait ) then
				traitName = trait.Name .. "_Inactive"
			end
			local traitString = traitName .. "_Tray"
			CreateTextBox({ Id = existingTrait.AdditionalDataAnchorId, Text = traitString, ShadowBlur = 0, ShadowColor = {0,0,0,1}, ShadowOffset={1, 2}, Font = "AlegreyaSansRegular", FontSize = 18, OffsetX = xOffset, OffsetY = 0 , Justification = "Left", LuaKey = "TooltipData", LuaValue = existingTrait })
			ModifyTextBox({ Id = existingTrait.AdditionalDataAnchorId, FadeTarget = 1, FadeDuration = 0.1})

			-- recreating icon above blackout
			if existingTrait.AdvancedTooltipIcon == nil then
				existingTrait.AdvancedTooltipIcon = CreateScreenObstacle({ Name = "BlankObstacle", Group= "Combat_Menu_Overlay" })
				Attach({ Id = existingTrait.AdvancedTooltipIcon, DestinationId = existingTrait.AnchorId})
			end
			SetAnimation({ Name = GetTraitIcon(existingTrait), DestinationId = existingTrait.AdvancedTooltipIcon, Group = "Combat_Menu_Overlay"  })

			if existingTrait.AdvancedTooltipFrame == nil then
				existingTrait.AdvancedTooltipFrame = CreateScreenObstacle({ Name = "BlankObstacle", Group = "Combat_Menu_Overlay", DestinationId = existingTrait.AnchorId  })
				Attach({ Id = existingTrait.AdvancedTooltipFrame, DestinationId = existingTrait.AnchorId})
				Attach({ Id = existingTrait.AdvancedTooltipFrame, DestinationId = existingTrait.AdvancedTooltipIcon })
			end

			if existingTrait.Rarity ~= nil then
				SetAnimation({ Name = "BoonIcon_Frame_"..existingTrait.Rarity, DestinationId = existingTrait.AdvancedTooltipFrame })
			elseif existingTrait.Frame ~= nil then
				SetAnimation({ Name = "BoonIcon_Frame_"..existingTrait.Frame, DestinationId = existingTrait.AdvancedTooltipFrame })
			else
				SetAnimation({ Name = "BoonIcon_Frame_Common", DestinationId = existingTrait.AdvancedTooltipFrame })
			end
		end
	end

	if noVisibleTraits then
		if ScreenAnchors.EmptyTray == nil then
			ScreenAnchors.EmptyTray = 	CreateScreenObstacle({ Name = "BlankObstacle", X = TraitUI.StartX, Y = TraitUI.StartY, Group = "Combat_Menu_Overlay" })
		end
		CreateTextBox({ Id = ScreenAnchors.EmptyTray, Text = "NoTraitsToShow", ShadowBlur = 0, ShadowColor = {0,0,0,1}, ShadowOffset={1, 2}, Font = "AlegreyaSansRegular", FontSize = 18, OffsetX = xOffset, OffsetY = 0 , Justification = "Left", LuaKey = "TooltipData", LuaValue = existingTrait })
		ModifyTextBox({ Id = ScreenAnchors.EmptyTray, FadeTarget = 0, FadeDuration = 0.0})
		ModifyTextBox({ Id = ScreenAnchors.EmptyTray, FadeTarget = 1, FadeDuration = 0.1})
	else
		Destroy({ Id = ScreenAnchors.EmptyTray })
		ScreenAnchors.EmptyTray = nil
	end
end

function TraitUIDestroyTraitText()
	local traitData = {}
	for i, trait in pairs(CurrentRun.Hero.Traits) do
		local existingTrait = GetExistingUITrait( trait )
		if existingTrait ~= nil and existingTrait.AdditionalDataAnchorId ~= nil then
			ModifyTextBox({ Id = existingTrait.AdditionalDataAnchorId , FadeTarget = 0, FadeDuration = 0.1 })
			SetAlpha({ Id = existingTrait.AdditionalDataAnchorId, Fraction = 0, Duration = 0.1 })
			table.insert(traitData, existingTrait)
			Destroy({ Ids = { existingTrait.AdvancedTooltipFrame, existingTrait.AdvancedTooltipIcon }})
			existingTrait.AdvancedTooltipFrame = nil
			existingTrait.AdvancedTooltipIcon = nil
		end
	end
	ModifyTextBox({ Id = ScreenAnchors.EmptyTray, FadeTarget = 0, FadeDuration = 0.1})

	wait( 0.2, "DestroyTrait" )
	for i, trait in pairs(traitData) do
		DestroyTextBox({ Id = trait.AdditionalDataAnchorId })
		Destroy({ Id = trait.AdditionalDataAnchorId })
		trait.AdditionalDataAnchorId = nil
	end
	DestroyTextBox({ Id = ScreenAnchors.EmptyTray })
	Destroy({ Id = ScreenAnchors.EmptyTray })
	ScreenAnchors.EmptyTray = nil
end
function TraitUICreateComponent( trait, locationX, locationY, useFade )

	local offsetX = 0
	if useFade then
		offsetX = CombatUI.FadeDistance.Trait
	end

	trait.AnchorId = CreateScreenObstacle({ Name = "BlankObstacle", X = locationX - offsetX, Y = locationY, Group = "Combat_UI" })
	TraitUICreateText( trait )
	SetAnimation({ Name = GetTraitIcon(trait), DestinationId = trait.AnchorId })

	local traitFrameId = CreateScreenObstacle({ Name = "BlankObstacle", Group = "Combat_UI"  })
	Attach({ Id = traitFrameId, DestinationId = trait.AnchorId })

	if trait.Rarity ~= nil then
		SetAnimation({ Name = "BoonIcon_Frame_"..trait.Rarity, DestinationId = traitFrameId })
	elseif trait.Frame ~= nil then
		SetAnimation({ Name = "BoonIcon_Frame_"..trait.Frame, DestinationId = traitFrameId })
	else
		SetAnimation({ Name = "BoonIcon_Frame_Common", DestinationId = traitFrameId })
	end
	trait.TraitIconOverlay = traitFrameId

	AttachLua({ Id = trait.AnchorId, Table = trait })
	table.insert( ScreenAnchors.TraitAnchorIds, trait.AnchorId )

end

function TraitUIUpdateText( trait )
	if trait.AnchorId then
		DestroyTextBox({ Id = trait.AnchorId })
		TraitUICreateText( trait )
	end
end

function GetTraitIcon( trait )
	if trait.Icon ~= nil then
		return trait.Icon.."_Small"
	end
	if trait.Slot ~= nil then
		if trait.Slot == "Melee" then
			return "BoonIconMelee"
		elseif trait.Slot == "Ranged" then
			return "BoonIconRanged"
		elseif trait.Slot == "Rush" then
			return "BoonIconDash"
		elseif trait.Slot == "Shout" then
			return "BoonIconWrath"
		else
			return "BoonIconBlessing"
		end
	end

	if trait.RemainingRooms ~= nil then
		return "BoonIconBlessingTemporary"
	end

	return "BoonIconBlessing"
end

function GetGodPipIcon( godName )
	return "BoonIcon"..godName
end

function TraitUIRemove( trait )
	if ScreenAnchors.TraitAnchorIds == nil then
		return
	end

	-- if a trait has RemainingUses or RemainingRooms, it was likely removed because those hit zero
	-- previously, it'd be grouped with ones with RemainingUses/Rooms set to 1, so this sets those values

	if trait.RemainingRooms ~= nil and trait.RemainingRooms < 1 then
		trait.RemainingRooms = 1
	end

	if trait.RemainingUses ~= nil and trait.RemainingUses < 1 then
		trait.RemainingUses = 1
	end

	local updatedTrait = IsExistingTraitShown( trait )
	if not updatedTrait and trait.AnchorId ~= nil and GetTraitCount(CurrentRun.Hero, trait) > 0 then
		-- The removed trait was actually the attached to the UI
		-- We have to find a current trait on the player and give it an AnchorId
		for k, existingTrait in pairs( CurrentRun.Hero.Traits ) do
			if existingTrait.AnchorId == nil and AreTraitsIdentical(trait, existingTrait) then
				existingTrait.AnchorId = trait.AnchorId
				existingTrait.TraitIconOverlay = trait.TraitIconOverlay
				DestroyTextBox({ Id = existingTrait.AnchorId })
				TraitUICreateText( existingTrait )
				updatedTrait = true
			end
		end
	else
		UpdateTraitNumber( trait )
	end

	local locationTargetsId = {}

	if not updatedTrait then
		local shift = false
		for k, anchorId in ipairs( ScreenAnchors.TraitAnchorIds ) do
			if anchorId == trait.AnchorId then
				shift = true
			elseif shift and ScreenAnchors.TraitAnchorIds[k - 1] then
				local locationY = TraitUI.StartY + ( k - 2 ) * TraitUI.SpacerY
				local locationX = TraitUI.StartX + (( k - 2 ) % 2) * TraitUI.OddSpacerX

				local obstacleId = CreateScreenObstacle({ Name = "BlankObstacle", DestinationId = anchorId, Group = "Combat_Menu" })
				Teleport({ Id = obstacleId, OffsetX = locationX, OffsetY = locationY })
				Move({ Id = anchorId, DestinationId = obstacleId, Duration = 0.5, SmoothStep = true })

				table.insert( locationTargetsId, obstacleId )
			end
		end

		Destroy({ Id = trait.TraitIconOverlay })
		Destroy({ Id = trait.AnchorId })
		RemoveValueAndCollapse( ScreenAnchors.TraitAnchorIds, trait.AnchorId )
	end

	Destroy({ Ids = locationTargetsId })
end

function HideTraitUI()
	if ScreenAnchors.TraitAnchorIds == nil then
		return
	end

	for k, trait in pairs( CurrentRun.Hero.Traits ) do
		Move({ Id = trait.AnchorId, Distance = CombatUI.FadeDistance.Trait, Angle = 180, Duration = CombatUI.FadeDuration, SmoothStep = true })
		SetAlpha({ Id = trait.AnchorId, Fraction = 0, Duration = CombatUI.FadeDuration })
		ModifyTextBox({ Id = trait.AnchorId, FadeTarget = 0, Duration = CombatUI.FadeDuration })
		if trait.TraitIconOverlay ~= nil then
			SetAlpha({ Id = trait.TraitIconOverlay, Fraction = 0, Duration = CombatUI.FadeDuration })
		end
	end
	wait( CombatUI.FadeDuration )
	if ShowingCombatUI ~= nil then
		return
	end
	DestroyTraitUI()
end

function DestroyTraitUI()

	for k, trait in pairs( CurrentRun.Hero.Traits ) do
		trait.AnchorId = nil
		if trait.TraitIconOverlay ~= nil then
			Destroy({Id = trait.TraitIconOverlay})
		end
	end

	if ScreenAnchors.TraitAnchorIds ~= nil then
		Destroy({ Ids = ScreenAnchors.TraitAnchorIds })
		ScreenAnchors.TraitAnchorIds = nil
	end

end

function ShowInterMapComponents()
	DoBiomePresentation()
end

function CheckHintsEligible()
	local currentRoom = CurrentRun.CurrentRoom

	if currentRoom.LoadHints == nil then
		return false
	end

	if IsEmpty( currentRoom.LoadHints ) then
		return false
	end

	if currentRoom.BlockLoadHints then
		return false
	end

	if CurrentRun.Hero.IsDead then
		return false
	end

	local eligibleHints = 0
	for k, hintName in pairs(currentRoom.LoadHints) do
		if not Contains(GameState.HintsShown, hintName) then
			eligibleHints = eligibleHints + 1
		end
	end
	if eligibleHints == 0 then
		return false
	end

	return true
end

function ShowLoadHints()
	local currentRoom = CurrentRun.CurrentRoom
	for k, hintName in pairs(currentRoom.LoadHints) do
		if not Contains(GameState.HintsShown, hintName) then
			DisplayHintMessage(hintName)
			table.insert(GameState.HintsShown, hintName)
		end
	end
end

function HideObjectiveLog()

	if IsEmpty( ActiveObjectives ) then
		return
	end

	objectiveLogVisible = false

	for objectiveName, activeObjective in pairs( ActiveObjectives ) do
		ModifyTextBox({ Id = activeObjective.AnchorId, FadeTarget = 0.35 })
		StopAnimation({ DestinationId = activeObjective.AnchorId })
	end
end

function ShowObjectiveLog()

	if IsEmpty( ActiveObjectives ) then
		return
	end

	if objectiveLogVisible then
		return
	end

	objectiveLogVisible = true

	for objectiveName, activeObjective in pairs( ActiveObjectives ) do
		ModifyTextBox({ Id = activeObjective.AnchorId, FadeTarget = 1.0 })
		DisplayObjectiveBacking( activeObjective.AnchorId )
	end

	if ProppedObjectiveQueue ~= nil then
		for objectiveName, v in pairs( ProppedObjectiveQueue ) do
			wait(0.3)
			DisplayObjective( objectiveName )
			wait(0.3)
		end
	end
	ProppedObjectiveQueue = { }

	if CompletedObjectiveQueue ~= nil then
		for objectiveName, v in pairs( CompletedObjectiveQueue ) do
			wait(0.3)
			MarkObjectiveComplete( objectiveName )
			wait(0.3)
		end
	end
	CompletedObjectiveQueue = { }
end



function ShowRunIntro()

	-- skip this except for every fourth run since the last remembrance, starting after Flashback
	local completedRuns = GetCompletedRuns()
	if completedRuns > 0 and not TextLinesRecord["Flashback_Mother_01"] then
		return
	end
	if GameState.LastRemembranceCompletedRunCount ~= nil then
		if completedRuns - GameState.LastRemembranceCompletedRunCount < 4 then
			return
		end
	else
		-- proceed
	end

	local currentRun = CurrentRun
	local eligibleRunIntroData = {}
	for index, entryData in pairs( RunIntroData ) do
		if IsGameStateEligible( currentRun, entryData ) then
			table.insert( eligibleRunIntroData, entryData )
		end
	end

	if IsEmpty( eligibleRunIntroData ) then
		return
	end

	local runIntroData = GetRandomValue( eligibleRunIntroData )
	RunInterstitialPresentation( runIntroData )
	GameState.LastRemembranceCompletedRunCount = completedRuns

end

function Toast( toastData )

	if not GetConfigOptionValue({ Name = "ShowUIAnimations" }) then
		return
	end

	table.insert( ActiveToasts, toastData )

	local toastYOffset = 70
	local chunkSize = 4

	local numActiveToasts = TableLength( ActiveToasts )
	local chunkNumber = math.ceil(numActiveToasts / chunkSize)
	local chunkIndex = (numActiveToasts - 1) % chunkSize
	local toastAdditionalYOffset = chunkIndex * toastYOffset

	local toastWait = (numActiveToasts * 0.45) + ( (chunkNumber - 1) * 4.0 )
	if toastWait ~= nil and toastWait > 0 then
		wait( toastWait )
	end

	wait(0.5)

	local toastAnchor = CreateScreenObstacle({ Name = "ButtonDefault", X = 100, Y = 700 + toastAdditionalYOffset })

	if toastData.Animation ~= nil then
		CreateAnimation({
			Name = toastData.Animation,
			DestinationId = toastAnchor,
			OffsetX = 0,
			OffsetY = 0,
			Scale = 1.0,
		})
	end

	if toastData.Message ~= nil then
		CreateTextBox({
			Id = toastAnchor,
			Text = toastData.Message,
			Group = "ScreenOverlay",
			Justification = "Left",
			TooltipKey = tooltipKey,
			LuaKey = "ToastData",
			LuaData = toastData,
			ShadowBlur = 1,
			ShadowColor = {0.113, 0.113, 0.113, 1},
			ShadowOffset = {0, 1},
			OutlineThickness = 2,
			OutlineColor = {0.113, 0.113, 0.113, 1},
			Color = textColor,
			Font="AlegreyaSCBold",
			FontSize = 40,
			CharFadeTime = 0.02,
			CharFadeInterval = .002,
			CharFadeColor = Color.Gold,
			CharFadeColorLag = 0.25,
			OffsetX = -140,
			OffsetY = 0,
		})
	end

	local toastSpeed = 500

	Move({ Id = toastAnchor, Angle = 0, Speed = toastSpeed })
	PlaySound({ Name = "/Leftovers/SFX/PerfectTiming" })

	wait(0.5)
	Stop({ Id = toastAnchor })

	wait( 2.7 )

	RemoveValueAndCollapse( ActiveToasts, toastData )

	PlaySound({ Name = "/Leftovers/Menu Sounds/StarSelectConfirmReverseShort" })
	Move({ Id = toastAnchor, Speed = toastSpeed * 5, Angle = 180 })

end



function ClearHealthShroud()
	Destroy({ Id = ScreenAnchors.HealthShroudAnchor })
	ScreenAnchors.HealthShroudAnchor = nil
end

function CreateHealthShroud()
	if ScreenAnchors.HealthShroudAnchor ~= nil then
		return
	end
	ScreenAnchors.HealthShroudAnchor = CreateScreenObstacle({Name = "BlankObstacle", X = ScreenCenterX, Y = ScreenCenterY, Group = "Combat_UI_World" })
	SetAnimation({ DestinationId = ScreenAnchors.HealthShroudAnchor, Name = "LowHealthShroud"})
end

function DestroyHealthShroud()
	if ScreenAnchors.HealthShroudAnchor == nil then
		return
	end
	Destroy({ Id = ScreenAnchors.HealthShroudAnchor })
	ScreenAnchors.HealthShroudAnchor = nil
end

OnActiveUseTarget{
	function( triggerArgs )
		if triggerArgs.AutoActivate then
			return
		end
		ShowUseButton( triggerArgs.triggeredById, triggerArgs.AttachedTable )
	end
}

OnActiveUseTargetLost{
	function( triggerArgs )
		if triggerArgs.AutoActivate then
			return
		end
		HideUseButton( triggerArgs.triggeredById, triggerArgs.AttachedTable )
	end
}

DefaultUseText = "InGameUI_Use"

function GetUseText( useTarget )

	if useTarget == nil then
		return DefaultUseText
	end

	local useText = useTarget.UseText or DefaultUseText
	if useTarget.AddAmmo ~= nil and useTarget.AddAmmo > 0 and IsWeaponAmmoFull({ Id = CurrentRun.Hero.ObjectId, WeaponName = "RangedWeapon" }) and useTarget.UseTextFull ~= nil then
		useText = useTarget.UseTextFull
	end

	if useTarget.UnlockedUseText ~= nil and OfferedExitDoors[useTarget.ObjectId] ~= nil then
		if CheckRoomExitsReady( CurrentRun.CurrentRoom ) and CheckSpecialDoorRequirement( useTarget ) == nil then
			useText = useTarget.UnlockedUseText
		end
	end
	if useTarget.LockedUseText ~= nil and OfferedExitDoors[useTarget.ObjectId] ~= nil then
		if CheckRoomExitsReady( CurrentRun.CurrentRoom ) and CheckSpecialDoorRequirement( useTarget ) ~= nil then
			useText = useTarget.LockedUseText
		end
	end

	if useTarget.CanReceiveGift then
		useText = "NPCInteractText"
	end

	return useText

end

function GetUseData( useTarget )

	if useTarget.CanReceiveGift then
		local data = {}

		if  useTarget.AlwaysShowDefaultUseText or useTarget.NextInteractLines ~= nil then
			data.BaseUseText = useTarget.UseText
		else
			data.BaseUseText = "Blank"
		end

		if GameState.GiftPoints > 0 and CanReceiveGift(useTarget) then
			data.GiftAvailable = "GiftUseText"
		else
			data.GiftAvailable = "Blank"
		end
		return data
	end

	if not IsEmpty(GetExtractData( useTarget )) then
		ExtractValues( CurrentRun.Hero, useTarget, useTarget)
	end
	return useTarget

end

function ShowUseButton( objectId, useTarget )

	if ScreenAnchors.UsePrompts == nil then
		ScreenAnchors.UsePrompts = {}
	end

	if useTarget == nil then
		return
	end

	if ScreenAnchors.UsePrompts[objectId] ~= nil then
		return
	end

	if not IsEmpty( ActiveScreens ) then
		return
	end

	if not IsAlive({ Id = objectId }) then
		return
	end

	local offset = {}
	offset.X = useTarget.UsePromptOffsetX or 0
	offset.Y = useTarget.UsePromptOffsetY or 0
	--ScreenAnchors.UsePrompts[objectId] = SpawnObstacle({ Name = "BlankObstacle", DestinationId = objectId, Group = "Scripting", TriggerOnSpawn = false })
	--Attach({ Id = ScreenAnchors.UsePrompts[objectId], DestinationId = objectId, OffsetX = offset.X, OffsetY = offset.Y })
	ScreenAnchors.UsePrompts[objectId] = CreateScreenObstacle({ Name = "BlankObstacle", Group = "Combat_Menu", X = UIData.UsePrompt.X, Y = UIData.UsePrompt.Y })
	if UIData.UsePrompt.AttractAnim ~= nil then
		SetAnimation({ Name = UIData.UsePrompt.AttractAnim, DestinationId = ScreenAnchors.UsePrompts[objectId], OffsetX = 0, OffsetY = 0 })
	end
	if UIData.UsePrompt.AttractFlash ~= nil then
		UIData.UsePrompt.AttractFlash.Ids = useTarget.AdditionalAttractIds or {}
		table.insert( UIData.UsePrompt.AttractFlash.Ids, objectId  )
		Flash( UIData.UsePrompt.AttractFlash )
	end

	local useText = DefaultUseText
	local useData = {}

	if useTarget ~= nil then
		useText = GetUseText( useTarget )
		useData = GetUseData( useTarget )
	end

	local textBox = ShallowCopyTable( UIData.UsePrompt.TextFormat )
	textBox.Id = ScreenAnchors.UsePrompts[objectId]
	textBox.Text = useText
	textBox.LuaKey = "TempTextData"
	textBox.LuaValue = useData
	textBox.AutoSetDataProperties = false
	CreateTextBox( textBox )

end

function HideUseButton( objectId, useTarget, fadeDuration )

	if ScreenAnchors.UsePrompts == nil then
		return
	end

	if ScreenAnchors.UsePrompts[objectId] == nil then
		return
	end

	local anchorId = ScreenAnchors.UsePrompts[objectId]
	ScreenAnchors.UsePrompts[objectId] = nil

	fadeDuration = fadeDuration or 0.25
	ModifyTextBox({ Id = anchorId, FadeTarget = 0.0, FadeDuration = fadeDuration, AutoSetDataProperties = false, })
	if UIData.UsePrompt.AttractAnimOff ~= nil then
		SetAnimation({ Name = UIData.UsePrompt.AttractAnimOff, DestinationId = anchorId })
	end
	if UIData.UsePrompt.AttractFlash ~= nil then
		local ids = {}
		if useTarget ~= nil then
			ids = useTarget.AdditionalAttractIds or ids
		end
		table.insert( ids, objectId )
		StopFlashing({ Id = ids })
	end
	wait( fadeDuration )

	Destroy({ Id = anchorId })

end

function RefreshUseButton( objectId, useTarget )
	if ScreenAnchors ~= nil and ScreenAnchors.UsePrompts~= nil and ScreenAnchors.UsePrompts[objectId] ~= nil then
		HideUseButton( objectId, useTarget, 0 )
		ShowUseButton( objectId, useTarget )
	end
end

function CreateScreenComponent( params )
	local component = {}
	component.Id = CreateScreenObstacle( params )
	return component
end

function GetButtonIds( components )
	local buttonIds = {}
	for k, component in pairs( components ) do
		if component.OnPressedFunctionName ~= nil then
			table.insert( buttonIds, component.Id )
		end
	end
	return buttonIds
end

function GetAllIds( components )
	local componentIds = {}
	for k, component in pairs( components ) do
		table.insert( componentIds, component.Id )
	end
	return componentIds
end

function GetComponentById( components, id )
	for k, component in pairs( components ) do
		if component.Id == id then
			return component
		end
	end
	return nil
end

function GetComponentByHotkey( components, hotkey )
	for k, component in pairs( components ) do
		if component.ControlHotkey == hotkey then
			return component
		end
	end
	return nil
end

function CreateScreenObstacle( params )

	if params.Group == nil then
		params.Group = "Events"
	end
	if params.X == nil and params.Y == nil then
		params.X = ScreenCenterX
		params.Y = ScreenCenterY
	end
	if params.Scale == nil then
		params.Scale = 1.0
	end

	local obstacleId = SpawnObstacle({ Name = params.Name, Group = params.Group })
	Teleport({ Id = obstacleId, OffsetX = params.X, OffsetY = params.Y })
	DrawScreenRelative({ Id = obstacleId })
	SetScale({ Id = obstacleId, Fraction = params.Scale })
	SetThingProperty({ Property = "SortMode", Value = "Id", DestinationId = obstacleId })

	return obstacleId

end

function DisableWeapons()
	for k, weaponName in pairs( HeroPhysicalWeapons ) do
		SetWeaponProperty({ WeaponName = weaponName, DestinationId = CurrentRun.Hero.ObjectId, Property = "Enabled", Value = false })
		local weaponNames = HeroWeaponSets[weaponName]
		if weaponNames ~= nil then
			for k, linkedWeaponName in pairs( weaponNames ) do
				SetWeaponProperty({ WeaponName = linkedWeaponName, DestinationId = CurrentRun.Hero.ObjectId, Property = "Enabled", Value = false })
			end
		end
	end
	for k, weaponName in pairs( HeroNonPhysicalWeapons ) do
		SetWeaponProperty({ WeaponName = weaponName, DestinationId = CurrentRun.Hero.ObjectId, Property = "Enabled", Value = false })
		local weaponNames = HeroWeaponSets[weaponName]
		if weaponNames ~= nil then
			for k, linkedWeaponName in pairs( weaponNames ) do
				SetWeaponProperty({ WeaponName = linkedWeaponName, DestinationId = CurrentRun.Hero.ObjectId, Property = "Enabled", Value = false })
			end
		end
	end
end

function DisableCombatControls()
	ToggleControl({ Names = { "Rush", "Shout", "Attack2", "Attack1", "Attack3", "AutoLock" }, Enabled = false })
end

function EnableCombatControls()
	ToggleControl({ Names = { "Rush", "Shout", "Attack2", "Attack1", "Attack3", "AutoLock" }, Enabled = true })
end

function OnScreenOpened( args )

	local flag = args.Flag
	if flag == nil then
		flag = "Generic"
	end

	ActiveScreens[flag] = { PersistCombatUI = args.PersistCombatUI }
	if args.PersistCombatUI then
		ShowCombatUI()
		CombatUI.AutoHideEnabled = false
	end

	ZeroMouseTether(flag)
end

function IsScreenOpen( flag )
	return ActiveScreens[flag] ~= nil
end

function OnScreenClosed( args )
	local flag = args.Flag
	if flag == nil then
		flag = "Generic"
	end

	if ActiveScreens[flag].PersistCombatUI then
		CombatUI.AutoHideEnabled = true
		StartHideAfterDelayThread()
	end

	ActiveScreens[flag] = nil
	UnzeroMouseTether(flag)
end

function IsPauseBlocked()

	if CurrentRun ~= nil and CurrentRun.Hero.HandlingDeath then
		return true
	end

	local blockingScreens = { "Codex", "MetaUpgrade", "Store", "AwardMenu" }
	for k, name in pairs( blockingScreens ) do
		if ActiveScreens[name] then
			return true
		end
	end
	return false

end

function SetCameraFocusOverride()
	UIData.CameraFocusOverride = true
	SetConfigOption({ Name = "ZeroMouseTether", Value = false })
end

function ClearCameraFocusOverride()
	UIData.CameraFocusOverride = false
	SetConfigOption({ Name = "ZeroMouseTether", Value = false })
	if not IsEmpty(UIData.ZeroMouseFlags) then
		SetConfigOption({ Name = "ZeroMouseTether", Value = true })
	end
end

function ZeroMouseTether( flag )
	if flag == nil then
		flag = "Generic"
	end

	UIData.ZeroMouseFlags[flag] = true
	if not UIData.CameraFocusOverride then
		SetConfigOption({ Name = "ZeroMouseTether", Value = true })
	end
end

function UnzeroMouseTether( flag )
	if flag == nil then
		flag = "Generic"
	end

	UIData.ZeroMouseFlags[flag] = nil
	if IsEmpty(UIData.ZeroMouseFlags) then
		SetConfigOption({ Name = "ZeroMouseTether", Value = false })
	end
end

function AreScreensActive( flag )
	if flag == nil then
		return not IsEmpty(ActiveScreens)
	end
	return ActiveScreens[flag] ~= nil
end

function FreezePlayerUnit(flag)
	if flag == nil then
		flag = "Generic"
	end

	CurrentRun.Hero.FreezeInputKeys[flag] = true

	Stop({ Id = CurrentRun.Hero.ObjectId })
	ToggleControl({ Names = { "Use", "Move", "Rush", "Shout", "Attack1", "Attack2", "Attack3", "AutoLock", "Gift", "Emote", }, Enabled = false })
end

function UnfreezePlayerUnit(flag)
	if flag == nil then
		flag = "Generic"
	end
	CurrentRun.Hero.FreezeInputKeys[flag] = nil

	if IsEmpty( CurrentRun.Hero.FreezeInputKeys ) then
		if CurrentRun.CurrentRoom.DisableWeapons then
			ToggleControl({ Names = { "Use", "Move", "Rush", "Gift", "Emote" }, Enabled = true })
		else
			ToggleControl({ Names = { "Use", "Move", "Rush", "Shout", "Attack1", "Attack2", "Attack3", "AutoLock", "Gift", "Emote", }, Enabled = true })
		end
	end
end

function TemporaryDisableUse( waitDuration )
	ToggleControl({ Names = { "Use"}, Enabled = false })
	waitDuration = waitDuration or 0.5
	wait(waitDuration)
	ToggleControl({ Names = { "Use"}, Enabled = true })
end

function HandleScreenInput( screen )
	screen.KeepOpen = true
	while screen.KeepOpen do
		local notifyName = "ScreenInput"
		if screen.Name ~= nil then
			notifyName = notifyName..screen.Name
		end

		local buttonIds = {}
		local hotkeyControls = {}
		for k, component in pairs( screen.Components ) do
			if component.OnPressedFunctionName ~= nil then
				table.insert( buttonIds, component.Id )
			end
			if component.ControlHotkey ~= nil then
				table.insert( hotkeyControls, component.ControlHotkey )
			end
		end
		NotifyOnInteract({ Ids = buttonIds, Notify = notifyName })
		NotifyOnControlPressed({ Names = hotkeyControls, Notify = notifyName })
		waitUntil( notifyName )
		local inputResult = NotifyResultsTable[notifyName]
		local button = nil
		if type(inputResult) == "string" then
			button = GetComponentByHotkey( screen.Components, inputResult )
		else
			button = GetComponentById( screen.Components, inputResult )
		end
		if button ~= nil and button.OnPressedFunctionName ~= nil then
			local onPressedFunction = _G[button.OnPressedFunctionName]
			if onPressedFunction ~= nil then
				onPressedFunction( screen, button )
			end
			if button.Sound ~= nil then
				PlaySound({ Name = button.Sound })
			end
		end
		wait(0.01)
	end
end

function CloseScreen( componentIds, delay )
	HideTopMenuScreenTooltips( {Ids = componentIds} )
	ModifyTextBox({ Ids = componentIds, BlockTooltip = true })
	if delay ~= nil and delay > 0 then
		wait( delay )
	end
	local fadeOutTime = 0.1
	SetAlpha({ Ids = componentIds, Fraction = 0, Duration = fadeOutTime })
	ModifyTextBox({ Ids = componentIds, FadeTarget = 0, FadeDuration = fadeOutTime })
	wait(fadeOutTime)
	Destroy({ Ids = componentIds })
end

function EnableShopGamepadCursor()
	SetConfigOption({ Name = "GamepadCursorControl", Value = true })
end

function DisableShopGamepadCursor()
	SetConfigOption({ Name = "GamepadCursorControl", Value = false })
end

function CreateTextBoxWithFormat( args )

	local format = TextFormats[args.Format]
	DebugAssert({ Condition = format ~= nil, Text = "Asking for non-existent TextFormat ("..args.Format..")!" })
	local textBoxParams = MergeTables( format, args )
	CreateTextBox( textBoxParams )
	HotLoadInfo.TextBoxCache = HotLoadInfo.TextBoxCache or {}
	HotLoadInfo.TextBoxCache[args.Id] = args.Format

end

function CreateBossHealthBar( boss )
	ScreenAnchors.BossHealthTitle = CreateScreenObstacle({Name = "BlankObstacle", Group = "Combat_UI", X = ScreenCenterX, Y = 50, Scale = 6})
	ScreenAnchors.BossHealthBack = CreateScreenObstacle({Name = "BlankObstacle", Group = "Combat_UI", X = ScreenCenterX, Y = 90, Scale = 1})
	ScreenAnchors.BossHealthFill = CreateScreenObstacle({Name = "BlankObstacle", Group = "Combat_UI", X = ScreenCenterX, Y = 92, Scale = 1})

	CreateTextBox({ Id = ScreenAnchors.BossHealthTitle, Text = boss.HealthBarTextId or boss.Name,
			Font = "AlegreyaSansSCBold", FontSize = 32, ShadowRed = 0, ShadowBlue = 0, ShadowGreen = 0,
			OutlineColor = {0, 0, 0, 1}, OutlineThickness = 2,
			ShadowAlpha = 1.0, ShadowBlur = 0, ShadowOffsetY = 3, ShadowOffsetX = 0, Justification = "Center" })
	SetAlpha({ Id = ScreenAnchors.BossHealthTitle, Fraction = 0.01, Duration = 0.0 })
	SetAlpha({ Id = ScreenAnchors.BossHealthTitle, Fraction = 1, Duration = 2.0 })

	SetAnimation({ Name = "EnemyHealthBarBoss", DestinationId = ScreenAnchors.BossHealthBack })
	SetAlpha({ Id = ScreenAnchors.BossHealthBack, Fraction = 0.01, Duration = 0.0 })
	SetAlpha({ Id = ScreenAnchors.BossHealthBack, Fraction = 1, Duration = 2.0 })
	EnemyHealthDisplayAnchors[boss.ObjectId.."back"] = ScreenAnchors.BossHealthBack

	boss.HealthBarFill = "EnemyHealthBarFillBoss"
	SetAnimation({ Name = "EnemyHealthBarFillBoss", DestinationId = ScreenAnchors.BossHealthFill })
	SetAnimationFrameTarget({ Name = "EnemyHealthBarFillBoss", Fraction = 1, DestinationId = screenId })
	SetAlpha({ Id = ScreenAnchors.BossHealthFill, Fraction = 0.01, Duration = 0.0 })
	SetAlpha({ Id = ScreenAnchors.BossHealthFill, Fraction = 1, Duration = 2.0 })
	EnemyHealthDisplayAnchors[boss.ObjectId] = ScreenAnchors.BossHealthFill

	-- This is super hacky temp, replace with final assets
	--[[
	ScreenAnchors.BossHealthBarPips = {}
	local stageCount = TableLength(boss.AIStages)
	for i=1, stageCount-1 do
		local pipId = CreateScreenObstacle({ Name = "BlankObstacle", Group = "Combat_UI", X = ScreenCenterX + ((i - stageCount/2) * (160 - stageCount * stageCount)), Y = 81, Scale = 2.1})
		SetScaleX({ Id = pipId, Fraction = 0.05, Duration = 0 })
		SetAnimation({ Name = "DashPipEmpty", DestinationId = pipId })
		table.insert( ScreenAnchors.BossHealthBarPips, pipId )
	end
	]]
	thread( BossHealthBarPresentation, boss )
end

function BossHealthBarPresentation( boss )
	local screenId = EnemyHealthDisplayAnchors[boss.ObjectId]
	local healthFraction = 0
	SetColor({ Id = screenId, Color = Color.Red })
	local bossHealthBarSoundId = PlaySound({ Name = "/SFX/Enemy Sounds/Megaera/MegaeraHealthFillUp", Id = screenId })
	while healthFraction < 1 do
		healthFraction = healthFraction + 0.01
		SetAnimationFrameTarget({ Name = "EnemyHealthBarFillBoss", Fraction = 1 - healthFraction, DestinationId = screenId })
		wait(0.005)
	end
	StopSound({ Id = bossHealthBarSoundId, Duration = 0.25 })
	thread( UpdateHealthBar, boss )
end

OnControlPressed{ "AdvancedTooltip",
	function( triggerArgs )
		ShowAdvancedTooltip()
	end
}
OnControlReleased{ "AdvancedTooltip",
	function( triggerArgs )
		HideAdvancedTooltip()
		thread(MarkObjectiveComplete, "AdvancedTooltipPrompt")
	end
}

function ShowAdvancedTooltip()

	if GameState.Flags.InFlashback then
		return
	end

	if not CombatUI.ShowingTraitDescription then
		ShowCombatUI()
		if not IsEmpty(CombatUI.Hide) then
			return
		end
		CombatUI.ShowingTraitDescription = true
		ScreenAnchors.TraitTrayBackground = CreateScreenObstacle({ Name = "rectangle01", X = ScreenCenterX, Y = ScreenCenterY, Group = "Combat_Menu_Overlay" })
		SetScale({ Id = ScreenAnchors.TraitTrayBackground, Fraction = 5.0 })
		SetColor({ Id = ScreenAnchors.TraitTrayBackground, Color = Color.Black })
		if AreScreensActive() then
			SetAlpha({ Id = ScreenAnchors.TraitTrayBackground, Fraction = 0.8 })
		else
			SetAlpha({ Id = ScreenAnchors.TraitTrayBackground, Fraction = 0.4 })
		end
		SetAdvancedTooltipMixing( 1 )
		PlaySound({ Name = "/Leftovers/World Sounds/MapZoomInShortHigh" })
		TraitUICreateTraitText()
	end
end

function HideAdvancedTooltip()
	if CombatUI.ShowingTraitDescription then
		SetAlpha({ Id = ScreenAnchors.TraitTrayBackground, Fraction = 0, Duration = 0.1 })
		SetAdvancedTooltipMixing( 0 )
		PlaySound({ Name = "/Leftovers/World Sounds/MapZoomInShortHigh" })
		CombatUI.ShowingTraitDescription = false
		thread(TraitUIDestroyTraitText)
		StartHideAfterDelayThread()
	end
end