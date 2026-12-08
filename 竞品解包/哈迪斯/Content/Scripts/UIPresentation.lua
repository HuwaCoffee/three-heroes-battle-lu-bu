function DisplayLocationText( eventSource, args )

	if not GetConfigOptionValue({ Name = "ShowUIAnimations" }) then
		-- don't show this in Trailer Mode (normally this option is true)
		return
	end

	if args.Delay == nil then
		args.Delay = 2.0
	end

	wait( args.Delay )
	local layer = "Combat_UI"
	if args.Layer then
		layer = args.Layer
	end

	local locationTextBG = CreateScreenObstacle({ Name = "BlankObstacle", X = ScreenCenterX, Y = ScreenCenterY - 280, Group = layer, })
	SetThingProperty({ Property = "SortMode", Value = "Id", DestinationId = locationTextBG })
	SetAnimation({ Name = "LocationTextBG", DestinationId = locationTextBG })
	SetColor({ Id = locationTextBG, Color = args.FadeColor or Color.Red })

	CreateTextBox({	Id = locationTextBG, Text = args.Text, Justification = "CENTER",
		ShadowColor = {0, 0, 0, 240}, ShadowOffset = {0, 3}, ShadowBlur = 0,
		OutlineThickness = 0, OutlineColor = {1, 1, 1, 1},
		Font = "SpectralSCLightTitling", FontSize = "40", Color = args.Color or Color.White,
		CharacterFadeTime = 0, CharacterFadeInterval = 0,
		GroupName = layer
		})
	ModifyTextBox({ Id = locationTextBG, ScaleTarget = 1.2, ScaleDuration = 70 })


	PlaySound({ Name = "/SFX/Menu Sounds/HadesLocationTextDisappear", Id = locationTextBG })
	wait(2.75)
	PlaySound({ Name = "/SFX/Menu Sounds/HadesTextDisappearFadeLOCATION" })

	ModifyTextBox({ Id = locationTextBG, FadeTarget = 0.0, FadeDuration = 0.5, ColorTarget = args.FadeColor or {1, 0, 0, 1}, ColorDuration = 0.5 })
	wait(1.0)

	DestroyTextBox({ Id = locationTextBG })
	Destroy({ Id = locationTextBG })
	Destroy({ Id = blackScreenId })

end

function DisplayUnlockText( args )
	local color = Color.LocationTextGold

	if args.Delay == nil then
		args.Delay = 0.25
	end

	if args.SubtitleData == nil then
		args.SubtitleData = {}
	end

	wait( args.Delay )

	local textYOffset = -16
	local subtitleYOffset = 45

	local locationTextBG = CreateScreenObstacle({ Name = "BlankObstacle", X = ScreenCenterX, Y = ScreenCenterY - 280, Group = "Combat_Menu_Overlay", })
	SetAnimation({ Name = "UnlockTextBG", DestinationId = locationTextBG })
	SetColor({ Id = locationTextBG, Color = color})

	CreateTextBox({	Id = locationTextBG, Text = args.TitleText, Justification = "CENTER",
		ShadowColor = {0, 0, 0, 240}, ShadowOffset = {0, 3}, ShadowBlur = 0,
		OutlineThickness = 0, OutlineColor = {1, 1, 1, 1},
		Font = "SpectralSCLight", FontSize = "38", Color = {255,255,255,255},
		CharacterFadeTime = 0, CharacterFadeInterval = 0,
		})

	local iconBackingId = CreateScreenObstacle({ Name = "BlankObstacle", X = ScreenCenterX, Y = ScreenCenterY - 260 + textYOffset + subtitleYOffset, Group = "Combat_Menu_Overlay", })
	local iconId = CreateScreenObstacle({ Name = "BlankObstacle", X = ScreenCenterX, Y = ScreenCenterY - 260 + textYOffset + subtitleYOffset, Group = "Combat_Menu_Overlay", })
	if args.Icon then
		SetAnimation({ Name = "Keepsake_Backing", DestinationId = iconBackingId, OffsetY = 120 })
		Move({ Id = iconBackingId, Speed = 1, Angle = 0, Duration = 6, EaseOut = 1 })
		SetAnimation({ Name = args.Icon, DestinationId = iconId, OffsetY = 120 })
		Move({ Id = iconId, Speed = 2, Angle = 0, Duration = 6, EaseOut = 1 })
	end
	CreateTextBox({	Id = iconId, Text = args.SubtitleText, Justification = "CENTER",
		ShadowColor = {0, 0, 0, 240}, ShadowOffset = {0, 3}, ShadowBlur = 0,
		OutlineThickness = 0, OutlineColor = {1, 1, 1, 1},
		Font = "SpectralSCMedium", FontSize = "28", Color = Color.Gold,
		CharacterFadeTime = 0, CharacterFadeInterval = 0,
		LuaKey = args.SubtitleData.LuaKey, LuaValue = args.SubtitleData.LuaValue,
		})

	PlaySound({ Name = "/SFX/Menu Sounds/HadesLocationTextDisappear", Id = promptId })
	-- to make Duration work properly, the UnlockTextBG anim needs to be split up
	wait( args.Duration or 3.0 )
	PlaySound({ Name = "/SFX/Menu Sounds/HadesTextDisappearFadeLOCATION" })

	SetAlpha({ Id = iconId, Fraction = 0.0, Duration = 0.5 })
	SetAlpha({ Id = iconBackingId, Fraction = 0.0, Duration = 0.5 })
	ModifyTextBox({ Id = promptId, FadeTarget = 0.0, FadeDuration = 0.5, ColorTarget = Color.LocationTextGold, ColorDuration = 0.5 })
	ModifyTextBox({ Id = iconId, FadeTarget = 0.0, FadeDuration = 0.5, ColorTarget = Color.LocationTextGold, ColorDuration = 0.5 })
	ModifyTextBox({ Id = locationTextBG, FadeTarget = 0.0, FadeDuration = 0.5 })
	wait(1.0)

	DestroyTextBox({ Id = promptId })
	Destroy({ Ids = { promptId, locationTextBG, iconId, iconBackingId }})

end

function RunInterstitialPresentation( data )

	if data == nil then
		return
	end

	AddInputBlock({ Name = "ShowingInterstitial" })
	HideAdvancedTooltip()
	ToggleControl({ Names = { "AdvancedTooltip", }, Enabled = false })

	HideCombatUI("ShowingInterstitial")
	PauseMusic()

	local text = data.Header
	local color = Color.White

	local blackScreenId = CreateScreenObstacle({ Name = "rectangle01", X = ScreenCenterX, Y = ScreenCenterY })
	SetScale({ Id = blackScreenId, Fraction = 10 })
	SetColor({ Id = blackScreenId, Color = Color.Black })
	SetAlpha({ Id = blackScreenId, Fraction = 1.0, Duration = 0 })

	wait(0.25)

	thread( PlayVoiceLines, data.VoiceLines )
	FadeIn({ Duration = 0 })

	local introAmbienceId = PlaySound({ Name = "/Ambience/RemembranceScreenAmbience2" })

	local remBG = CreateScreenObstacle({ Name = "rectangle01", X = ScreenCenterX, Y = ScreenCenterY })
	SetScale({ Id = remBG, Fraction = 1 })
	SetAlpha({ Id = remBG, Fraction = 1.0, Duration = 0 })
	SetAnimation({ Name = "RemBGIntro", DestinationId = remBG })

	local hadesOverlay = nil
	if data.RemembranceAnimation ~= nil then
		hadesOverlay = CreateScreenObstacle({ Name = "rectangle01", X = ScreenCenterX - 420, Y = ScreenCenterY })
		SetScale({ Id = hadesOverlay, Fraction = 1 })
		SetAlpha({ Id = hadesOverlay, Fraction = 0.0, Duration = 0 })
		Move({ Id = hadesOverlay, Angle = 270, Speed = 5 })
		SetAnimation({ Name = data.RemembranceAnimation, DestinationId = hadesOverlay })
		SetAlpha({ Id = hadesOverlay, Fraction = 1.0, Duration = 0 })
	end

	wait(2.2)
	StopSound({ Id = introAmbienceId, Duration = 15.8 })

	local promptId = CreateScreenObstacle({ Name = "BlankObstacle", X = ScreenCenterX , Y = ScreenCenterY + 270 })
	CreateTextBox({	Id = promptId, Text = text, Justification = "CENTER",
			ShadowColor = {0, 0, 0, 128}, ShadowOffset = {0, 2}, ShadowBlur = 0,
			OutlineThickness = 0, OutlineColor = {1, 1, 1, 1},
			Font = "SpectralSCLightTitling", FontSize = "86", Color = {0.529,0.502,0.431,165},
			CharacterFadeTime = 0, CharacterFadeInterval = 0,
			})
	ModifyTextBox({ Id = promptId, ScaleTarget = 1.2, ScaleDuration = 70 })

	local remBG_Overlay = CreateScreenObstacle({ Name = "rectangle01", X = ScreenCenterX, Y = ScreenCenterY + 280 })
	SetAnimation({ Name = "RemBG_Overlay", DestinationId = remBG_Overlay })

	PlaySound({ Name = "/Leftovers/World Sounds/MapText", Id = promptId })

	wait(data.FadeOutWait or 5)

	ModifyTextBox({ Id = promptId, FadeTarget = 0.0, FadeDuration = 1.0, ColorTarget = {1,0,0,1}, ColorDuration=0.5 })
	local fadeSoundId = PlaySound({ Name = "/SFX/Menu Sounds/HadesTextDisappearFade", Id = promptId })

	SetAlpha({ Id = hadesOverlay, Fraction = 0.0, Duration = 1, Delay = 1 })

	SetVolume({ Id = fadeSoundId, Value = 0.3 })
	wait(data.PostLineWait or 2.0)
	FadeOut({ Color = Color.Black, Duration = 1.0 })
	wait(2.2)
	DestroyTextBox({ Id = promptId })
	Destroy({ Id = promptId })
	Destroy({ Id = remBG })
	Destroy({ Id = remBG_Overlay })
	Destroy({ Id = hadesOverlay })
	Destroy({ Id = blackScreenId })

	ResumeMusic()

	ToggleControl({ Names = { "AdvancedTooltip", }, Enabled = true })
	RemoveInputBlock({ Name = "ShowingInterstitial" })
	UnblockCombatUI("ShowingInterstitial")
end

function ShowInputDisabledPresentation( type )
	if not GetConfigOptionValue({ Name = "ShowUIAnimations" }) then
		return
	end

	if showBlackBars then
		return
	end

	local blackBarDestination = ballId
	if blackBarDestination == nil then
		blackBarDestination = realOvermapUnit
	end

	showBlackBars = true

	local blackBarEntranceSpeed = 350
	local barSpeed = blackBarEntranceSpeed
	local barDelay = 0.5

	-- hide this in Trailer Mode (normally this option is true)
	if GetConfigOptionValue({ Name = "ShowUIAnimations" }) then

		blackBarTop = SpawnObstacle({ Name = "Letterbox01", DestinationId = blackBarDestination, Group = "Overlay" })
		blackBarBottom = SpawnObstacle({ Name = "Letterbox01", DestinationId = blackBarDestination, Group = "Overlay" })
		blackBars = { blackBarTop, blackBarBottom }
		SetScale({ Ids = blackBarTop, Fraction = -1 })
		SetScale({ Ids = blackBarBottom, Fraction = 1 })
		local barStartOffsetY = 0
		Teleport({ Id = blackBarTop, OffsetX = 1920/2, OffsetY = -130 })
		Teleport({ Id = blackBarBottom, OffsetX = 1920/2, OffsetY = 1216 })
		DrawScreenRelative({ Ids = blackBars })

		local blackBarDistance = 170
		local blackBarDistance2 = 635
		local blackBarDuration = 0.5

		blackBarTopDestinationPoint = SpawnObstacle({ Name = "InvisibleTarget", DestinationId = blackBarDestination, Group = "Overlay" })
		blackBarBottomDestinationPoint = SpawnObstacle({ Name = "InvisibleTarget", DestinationId = blackBarDestination, Group = "Overlay" })

		blackBarTopArrivalPoint = SpawnObstacle({ Name = "InvisibleTarget", DestinationId = blackBarDestination, Group = "Overlay" })
		blackBarBottomArrivalPoint = SpawnObstacle({ Name = "InvisibleTarget", DestinationId = blackBarDestination, Group = "Overlay" })

		blackBarTopArrivalPoint2 = SpawnObstacle({ Name = "InvisibleTarget", DestinationId = blackBarDestination, Group = "Overlay" })
		blackBarBottomArrivalPoint2 = SpawnObstacle({ Name = "InvisibleTarget", DestinationId = blackBarDestination, Group = "Overlay" })

		blackBarHelpers = { blackBarTopArrivalPoint, blackBarBottomArrivalPoint, blackBarTopDestinationPoint, blackBarBottomDestinationPoint, blackBarTopArrivalPoint2, blackBarBottomArrivalPoint2 }

		Teleport({ Id = blackBarTopDestinationPoint, OffsetX = 1920/2, OffsetY = -130 })
		Teleport({ Id = blackBarBottomDestinationPoint, OffsetX = 1920/2, OffsetY = 1216 })

		Teleport({ Id = blackBarTopArrivalPoint, OffsetX = 1920/2, OffsetY = -130 + blackBarDistance })
		Teleport({ Id = blackBarBottomArrivalPoint, OffsetX = 1920/2, OffsetY = 1216 - blackBarDistance })

		Teleport({ Id = blackBarTopArrivalPoint2, OffsetX = 1920/2, OffsetY = -130 + blackBarDistance2 })
		Teleport({ Id = blackBarBottomArrivalPoint2, OffsetX = 1920/2, OffsetY = 1216 - blackBarDistance2 })

		DrawScreenRelative({ Ids = blackBarHelpers })

		if type == "StartBlindsClosed" then
			thread( CloseBlinds, nil, 0.01 )
		else
			Move({ Id = blackBarTop, DestinationId = blackBarTopArrivalPoint, Duration = blackBarDuration, SmoothStep = true })
			Move({ Id = blackBarBottom, DestinationId = blackBarBottomArrivalPoint, Duration = blackBarDuration, SmoothStep = true })
		end
	end

	if initialUIShown and GetMapName({ }) ~= "Campaign" then
		thread(HideMatchUI)
	end

end

function CloseBlinds( startDelay, blackBarDuration )
	if startDelay ~= nil and startDelay > 0 then
		wait(startDelay)
	end

	if blackBarDuration == nil then
		blackBarDuration = 3.0
	end
	Move({ Id = blackBarTop, DestinationId = blackBarTopArrivalPoint2, Duration = blackBarDuration, SmoothStep = true })
	Move({ Id = blackBarBottom, DestinationId = blackBarBottomArrivalPoint2, Duration = blackBarDuration, SmoothStep = true })

	PlaySound({ Name = "/SFX/World Sounds/MapText" })
end

function OpenBlinds( startDelay )
	if startDelay ~= nil and startDelay > 0 then
		wait(startDelay)
	end

	local blackBarDuration = 2.0
	Move({ Id = blackBarTop, DestinationId = blackBarTopArrivalPoint, Duration = blackBarDuration, SmoothStep = true })
	Move({ Id = blackBarBottom, DestinationId = blackBarBottomArrivalPoint, Duration = blackBarDuration, SmoothStep = true })

	PlaySound({ Name = "/Leftovers/Menu Sounds/BlindsCloseOpen" })
end

function HideInputDisabledPresentation( type )
	showBlackBars = false

	local blackBarDuration = 0.5
	Move({ Id = blackBarTop, DestinationId = blackBarTopDestinationPoint, Duration = blackBarDuration, SmoothStep = true })
	Move({ Id = blackBarBottom, DestinationId = blackBarBottomDestinationPoint, Duration = blackBarDuration, SmoothStep = true })

	wait( blackBarDuration + 0.05 )
	Destroy({ Ids = blackBars })
	Destroy({ Ids = blackBarHelpers })

end

-- Fades
function FullscreenFadeOut( speed, layer )
	if layer == nil then
		layer = "ScreenOverlay"
	end
	if fadePlaying then
		return
	end

	fadePlaying = true
	local fadeAnchor = SpawnObstacle({ Name = "InvisibleTarget", DestinationName = "Player", Group = layer })
	Teleport({ Id = fadeAnchor, OffsetX = 1920/2, OffsetY = 1080/2 })
	DrawScreenRelative({ Id = fadeAnchor })

	local fadeAnimation = nil
	if speed == nil or speed == "Normal" then
		fadeAnimation = "FullscreenFadeIn"
		fadeDuration = 2.0
		fadeOutDelay = 1.8
		fadeOutDuration = 0.2
	else
		fadeAnimation = "FullscreenFadeInFast"
		fadeDuration = 1.0
		fadeOutDelay = 0.9
		fadeOutDuration = 0.1
	end
	CreateAnimation({ Name = fadeAnimation, DestinationId = fadeAnchor, Scale = 1.03 })
	PlaySound({ Name = "/SFX/World Sounds/MapZoomSlow" })
	wait(fadeOutDelay)
	FadeOut({ Color = Color.Black, Duration = fadeOutDuration })
	wait(fadeDuration - fadeOutDelay)
	fadePlaying = false
	if queuedFadeInSpeed ~= nil then
		FullscreenFadeIn( queuedFadeInSpeed, layer )
		queuedFadeInSpeed = nil
	end
end

function ShowCodexUpdate()

	if not GetConfigOptionValue({ Name = "ShowUIAnimations" }) then
		return
	end
	if not CodexStatus.Enabled then
		return
	end

	wait(0.5)

	if ShowingCodexUpdateAnimation then
		return
	end
	ShowingCodexUpdateAnimation = true

	local toastAnchor = CreateScreenObstacle({ Name = "BlankObstacle", X = ScreenCenterX, Y = 870 })
	SetAnimation({ Name = "CodexUpdateIn", DestinationId = toastAnchor })
	PlaySound({ Name = "/SFX/Menu Sounds/CodexUpdatedShk", Id = toastAnchor })

	CreateTextBox({
		Id = toastAnchor,
		Text = "Codex_EntryUnlocked",
		Group = "ScreenOverlay",
		Justification = "Center",
		ShadowColor = {0,0,0,1},
		ShadowOffset = {0, 1},
		OutlineThickness = 2,
		OutlineColor = {0.113, 0.113, 0.113, 1},
		Color = Color.White,
		Font="AlegreyaSansSCExtraBold",
		TextSymbolScale = 1,
		FontSize = 28,
		CharFadeTime = 0.02,
		CharFadeInterval = .002,
		CharFadeColor = Color.White,
		CharFadeColorLag = 0.25,
		OffsetX = 0,
		OffsetY = 80,
	})

	wait(1.0)

	ModifyTextBox({ Id = toastAnchor, ColorTarget = Color.White, ColorDuration = 2.0 })

	wait(2.0)

	ModifyTextBox({ Id = toastAnchor, FadeTarget = 0.0, FadeDuration = 1.0 })

	wait(1.0)

	Destroy({ Id = toastAnchor })
	ShowingCodexUpdateAnimation = false

end

function FullscreenFadeIn( speed, layer )
	if layer == nil then
		layer = "ScreenOverlay"
	end
	if fadePlaying then
		queuedFadeInSpeed = speed
		return
	end

	fadePlaying = true
	local fadeAnchor = SpawnObstacle({ Name = "InvisibleTarget", DestinationName = "Player", Group = layer })
	Teleport({ Id = fadeAnchor, OffsetX = 1920/2, OffsetY = 1080/2 })
	DrawScreenRelative({ Id = fadeAnchor })

	local fadeAnimation = nil
	if speed == nil or speed == "Normal" then
		fadeAnimation = "FullscreenFadeOut"
		fadeDuration = 2.0
		fadeInDuration = 0.1
	else
		fadeAnimation = "FullscreenFadeOutFast"
		fadeDuration = 1.0
		fadeInDuration = 0.1
	end
	FadeIn({ Duration = fadeInDuration })
	CreateAnimation({ Name = fadeAnimation, DestinationId = fadeAnchor, Scale = 1.03 })
	PlaySound({ Name = "/SFX/World Sounds/MapText" })
	wait(fadeDuration)
	fadePlaying = false
end