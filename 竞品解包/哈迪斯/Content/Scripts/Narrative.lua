function NarrativeInit()

	PlayingTextLines = false
	TextLinesRecord = TextLinesRecord or {} -- Sets of lines
	TextRecord = TextRecord or {} -- Individual lines
	QueuedTextLines = QueuedTextLines or {}
	TimedOutTextLines = TimedOutTextLines or {}
	PlayedRandomTextLines = PlayedRandomTextLines or {}

end

function PlayTextLines( source, textLines )

	if textLines == nil then
		return
	end

	if not IsTextLineEligible( CurrentRun, textLines ) then
		-- First check requirements of the whole set
		return
	end

	if PlayingTextLines then
		table.insert( QueuedTextLines, textLines )
		return
	end

	if GetConfigOptionValue({ Name = "EditingMode" }) then
		waitUntil( "EditingModeOff" )
	end

	local playedSomething = false
	local parentLine = textLines


	UnblockCombatUI("Speech")
	CombatUI.HiddenBySpeechPanel = false
	AddInputBlock({ Name = "PlayTextLines" })
	FreezePlayerUnit("PlayTextLines")
	StartedTextLinesPresentation( source, textLines )
	PlayingTextLines = true
	OnScreenOpened({Flag = "Dialog"})
	local screen = {}
	if PlayTextLine( screen, textLines, nil, nil, source ) then
		playedSomething = true
	end
	if screen.CurrentPortrait ~= nil then
		SetAnimation({ DestinationId = screen.PortraitId, Name = screen.CurrentPortrait.."_Exit" })
		wait(0.3)
		Destroy({ Id = screen.PortraitId })
	end
	OnScreenClosed({Flag = "Dialog"})
	FinishedTextLinesPresentation( source, textLines )
	RemoveInputBlock({ Name = "PlayTextLines" })
	UnfreezePlayerUnit("PlayTextLines")
	PlayingTextLines = false

	if textLines.UseableOffSource then
		UseableOff({ Id = source.ObjectId })
	end

	if CombatUI.HiddenBySpeechPanel then
		ShowCombatUI("Speech")
	end

	wait( textLines.EndWait )

	if textLines.EndCue ~= nli then
		-- These EndCue lines should not repeat per run
		if not CurrentRun.SpeechRecord[textLines.EndCue] then
			-- EndCue always plays from the player
			--PlaySpeechCueFromSource( textLines.EndCue, CurrentRun.Hero, true )
			thread( PlayVoiceLines, { Cue = textLines.EndCue } )
		end
	end

	if not IsEmpty( QueuedTextLines ) then
		local nextTextLines = RemoveFirstValue( QueuedTextLines )
		if PlayTextLines( source, nextTextLines ) then
			playedSomething = true
		end
	end

	return playedSomething
end

function PlayTextLine( screen, textLines, prevLine, parentLine, source )

	DebugAssert({ Condition = textLines.Name ~= nil, Text = "TextLines being played without a name!" })
	if textLines.Name ~= nil then
		TextLinesRecord[textLines.Name] = true
		CurrentRun.TextLinesRecord[textLines.Name] = true
	end

	local playedSomething = false

	HotLoadInfo.CurrentTextLines = textLines

	local lineIndex = 0
	while HotLoadInfo ~= nil and HotLoadInfo.CurrentTextLines ~= nil do

		lineIndex = lineIndex + 1
		local line = HotLoadInfo.CurrentTextLines[lineIndex]
		if line == nil then
			break
		end

		local prevLine = nil
		if lineIndex >= 2 then
			prevLine = textLines[lineIndex - 1]
		end
		if IsTextLineEligible( CurrentRun, line, prevLine, parentLine ) then
			local playLine = line
			if line.SetFlagTrue ~= nil then
				GameState.Flags[line.SetFlagTrue] = true
			end
			if line.SetFlagFalse ~= nil then
				GameState.Flags[line.SetFlagFalse] = false
			end
			if line.PauseMusic ~= nil then
				PauseAmbientMusic()
			end
			if line.PauseAmbientMusicVocals ~= nil then
				SetSoundCueValue({ Names = { "Vocals", }, Id = AmbientMusicId, Value = 0 })
			end
			if line.ResumeMusic ~= nil then
				ResumeAmbientMusic()
			end
			if line.ResumeAmbientMusicVocals ~= nil then
				SetSoundCueValue({ Names = { "Vocals", }, Id = AmbientMusicId, Value = 1, Duration = 0.25 })
			end
			if line.EndSecretMusic ~= nil and SecretMusicId ~= nil then
				StopSound({ Id = SecretMusicId, Duration = 0.25 })
				SecretMusicId = nil
				SecretMusicName = nil
			end
			if line.SecretMusic ~= nil then
				SecretMusicPlayer( line.SecretMusic )
			end
			if line.SecretMusicSection ~= nil then
				SetSoundCueValue({ Names = { "Section", }, Id = SecretMusicId, Value = line.SecretMusicSection })
			end
			if line.SecretMusicActiveStems ~= nil then
				SetSoundCueValue({ Names = line.SecretMusicActiveStems, Id = SecretMusicId, Value = 1 })
			end
			if line.SecretMusicMutedStems ~= nil then
				SetSoundCueValue({ Names = line.SecretMusicMutedStems, Id = SecretMusicId, Value = 0 })
			end
			if line.StartSound ~= nil then
				PlaySound({ Name = line.StartSound })
			end
			if line.FadeOutTime ~= nil then
				FadeOut({ Color = Color.Black, Duration = line.FadeOutTime })
				wait( line.FadeOutTime )
			end
			if line.LoadMap ~= nil then
				CurrentRun.BlockDeathAreaTransitions = true -- @refactor
				screen.PortraitId = nil
				LoadMap({ Name = line.LoadMap })
				wait(0.1)
			end
			if line.UseableOffIds ~= nil then
				UseableOff({ Ids = line.UseableOffIds })
			end
			if line.FadeOutIds ~= nil then
				SetAlpha({ Ids = line.FadeOutIds, Fraction = 0.0, Duration = 0.3, })
			end
			if line.UseableOnIds ~= nil then
				UseableOn({ Ids = line.UseableOnIds })
			end
			if line.FadeInIds ~= nil then
				SetAlpha({ Ids = line.FadeInIds, Fraction = 1.0, Duration = 0.3, })
			end
			if source ~= nil then
				if line.TeleportToId ~= nil then
					Teleport({ Id = source.ObjectId, DestinationId = line.TeleportToId, OffsetX = line.TeleportOffsetX, OffsetY = line.TeleportOffsetY, })
				end
				if line.SpawnOnId ~= nil then
					source.ObjectId = SpawnUnit({ Name = source.Name, Group = "Standing", DestinationId = line.SpawnOnId })
					SetupEnemyObject( source, CurrentRun )
				end
				if line.AngleTowardTargetId ~= nil then
					AngleTowardTarget({ Id = source.ObjectId, DestinationId = line.AngleTowardTargetId })
				end
			end
			if CurrentRun.Hero ~= nil then
				if line.TeleportHeroToId ~= nil then
					Teleport({ Id = CurrentRun.Hero.ObjectId, DestinationId = line.TeleportHeroToId, OffsetX = line.TeleportHeroOffsetX, OffsetY = line.TeleportHeroOffsetY, })
				end
				if line.AngleHeroTowardTargetId ~= nil then
					AngleTowardTarget({ Id = CurrentRun.Hero.ObjectId, DestinationId = line.AngleHeroTowardTargetId })
				end
			end
			wait( line.FullFadeTime )
			if line.FadeInTime ~= nil then
				FadeIn({ Duration = line.FadeInTime })
				wait( line.FadeInTime )
			end
			if line.RandomRemaining then
				parentLine = line
				local eligibleUnplayedLines = {}
				local allEligibleLines = {}
				for k, subLine in ipairs( line ) do
					if IsTextLineEligible( CurrentRun, subLine, prevLine, line ) then
						table.insert( allEligibleLines, subLine )
						if not PlayedRandomTextLines[subLine.Text] then
							table.insert( eligibleUnplayedLines, subLine )
						end
					end
				end
				if not IsEmpty( allEligibleLines ) then
					if IsEmpty( eligibleUnplayedLines ) then
						-- All lines played, start the record over
						for k, subLine in ipairs( line ) do
							PlayedRandomTextLines[subLine.Text] = nil
						end
						playLine = GetRandomValue( allEligibleLines )
					else
						playLine = GetRandomValue( eligibleUnplayedLines )
					end
					PlayedRandomTextLines[playLine.Text] = true
				end
			end

			if playLine.Text ~= nil then

				wait( 0.1 )
				StopStatusAnimation( source, StatusAnimations.WantsToTalk )

				if playLine.PreLineThreadedFunctionName ~= nil then
					local preLineThreadedFunction = _G[playLine.PreLineThreadedFunctionName]
					thread( preLineThreadedFunction, source, playLine.PreLineThreadedFunctionArgs, screen, line )
				end
				if playLine.PreLineFunctionName ~= nil then
					local preLineFunction = _G[playLine.PreLineFunctionName]
					preLineFunction( source, playLine.PreLineFunctionArgs )
				end
				if playLine.PreLineFunction ~= nil then
					playLine.PreLineFunction( source, playLine.PreLineFunctionArgs )
				end
				if playLine.PreLineAnim ~= nil then
					local targetId = playLine.PreLineAnimTarget or source.ObjectId
					if playLine.PreLineAnimTarget == "Hero" then
						targetId = CurrentRun.Hero.ObjectId
					end
					SetAnimation({ Name = playLine.PreLineAnim, DestinationId = targetId })
				end

				wait( playLine.PreLineWait )
				if ShowingCombatUI then
					HideCombatUI("Speech")
					CombatUI.HiddenBySpeechPanel = true
				end

				local played = DisplayTextLine( screen, source, playLine, textLines )
				if played then
					playedSomething = true
					TextRecord[playLine.Text] = true
					CurrentRun.TextRecord[playLine.Text] = true
					-- Intentionally leaving this on raw data for now to be wiped out on load
					playLine.LastPlayTime = _worldTime

					wait( playLine.PostLineWait or 0.1 )

					if playLine.BreakIfPlayed or (parentLine ~= nil and parentLine.BreakIfPlayed) then
						break
					end
					if playLine.PostLineAnim ~= nil then
						local targetId = playLine.PostLineAnimTarget or source.ObjectId
						if playLine.PostLineAnimTarget == "Hero" then
							targetId = CurrentRun.Hero.ObjectId
						end
						SetAnimation({ Name = playLine.PostLineAnim, DestinationId = targetId })
					end
				end
				if playLine.EndSound ~= nil then
					PlaySound({ Name = playLine.EndSound })
				end
				if playLine.PauseMusic ~= nil then
					ResumeAmbientMusic()
				end
				if line.PauseAmbientMusicVocals ~= nil then
					SetSoundCueValue({ Names = { "Vocals", }, Id = AmbientMusicId, Value = 1, Duration = 0.25 })
				end
				if line.PostLineSecretMusic ~= nil then
					SecretMusicPlayer( line.PostLineSecretMusic )
				end
			end

			if playLine.PostLineFunctionName ~= nil then
				local postLineFunction = _G[playLine.PostLineFunctionName]
				postLineFunction( source, playLine.PostLineFunctionArgs )
			end
			if playLine.PostLineFunction ~= nil then
				playLine.PostLineFunction( source, playLine.PostLineFunctionArgs )
			end
			if playLine.PostLineThreadedFunction ~= nil then
				thread( playLine.PostLineThreadedFunction, source, playLine.PostLineFunctionArgs )
			end
		end
	end

	return playedSomething

end

function IsTextLineEligible( currentRun, line, prevLine, parentLine, args )

	if line == nil then
		return false
	end

	if not IsGameStateEligible( currentRun, line ) then
		return false
	end

	if args ~= nil then
		if args.RequirePartner and line.Partner == nil then
			return false
		end
		if args.RequireNoPartner and line.Partner ~= nil then
			return false
		end
	end

	if line.Partner ~= nil then
		local typeIds = GetIdsByType({ Name = line.Partner })
		if IsEmpty( typeIds ) then
			return false
		end
	end

	if line.Name ~= nil then
		if line.PlayOnce or ( parentLine ~= nil and parentLine.PlayOnce ) then
			if TextLinesRecord[line.Name] then
				return false
			end
		end
		if line.PlayOnceThisRun or ( parentLine ~= nil and parentLine.PlayOnceThisRun ) then
			if currentRun.TextLinesRecord[line.Name] then
				return false
			end
		end

		if TimedOutTextLines[line.Name] then
			return false
		end
		if line.PrevLineTimeout ~= nil and prevLine ~= nil then
			if prevLine.LastPlayTime ~= nil and _worldTime > prevLine.LastPlayTime + line.PrevLineTimeout then
				TimedOutTextLines[line.Name] = true -- @refactor Not const correct but is probably fine...
				return false
			end
		end
	end

	return true

end

function DisplayTextLine( screen, source, line, parentLine )

	local text = line.Text
	local cue = line.Cue
	local portrait = line.Portrait
	local speaker = line.Speaker or source.Speaker

	if CurrentSpeechId then
		StopSound({ Id = CurrentSpeechId, Duration = 0.15 })
	end

	StopStatusAnimation( source, StatusAnimations.WantsToTalk )

	local anchorId = nil
	local textColor = nil
	local narrationTextOffsetX = 0
	local narrationTextOffsetY = 0
	local narrationBoxOffsetX = 0
	local exitAnimation = nil
	local textShadowColor = {0.890, 0.871, 0.851, 1.0}

	local speechSource = source

	if portrait ~= nil or source.Portrait ~= nil then
		-- Dialogue with portrait
		if screen.PortraitId == nil then
			screen.PortraitId = CreateScreenObstacle({ Name = "BlankObstacle", X = ScreenCenterX - 490, Y = ScreenCenterY + 105, Group = "Combat_Menu" })
		end
		local newPortrait = portrait or source.Portrait
		if screen.CurrentPortrait ~= nil and screen.CurrentPortrait ~= newPortrait then
			SetAnimation({ DestinationId = screen.PortraitId, Name = screen.CurrentPortrait.."_Exit" })
			wait( line.PortraitExitWait or 0.3 )
		end
		screen.CurrentPortrait = newPortrait
		SetAnimation({ DestinationId = screen.PortraitId, Name = screen.CurrentPortrait })
		speechSource = { Name = source.Name, ObjectId = screen.PortraitId }
		narrationBoxOffsetX = 227
	end

	if line.PreContentSound ~= nil then
		PlaySound({ Name = line.PreContentSound })
	end

	local speakerNameId = nil
	local promptOffsetY = 400

	if (portrait ~= nil or source.Portrait ~= nil) and not (line.IsNarration or parentLine.IsNarration) then
		-- Speech bubble
		anchorId = CreateScreenObstacle({ Name = "DialogueSpeechBubble", X = ScreenCenterX + narrationBoxOffsetX, Y = ScreenCenterY + 264, Group = "Combat_Menu" })
		exitAnimation = "DialogueSpeechBubbleOut"
		textColor = Color.DialogueText

		speakerNameId = CreateScreenObstacle({ Name = "BlankObstacle", X = ScreenCenterX - 46, Y = ScreenCenterY + 123, Group = "Combat_Menu" })

		CreateTextBox({
			Id = speakerNameId,
			Text = speaker or source.Name,
			FontSize = 34,
			OffsetY = 5,
			Font = "AlegreyaSansSCBold",
			Color = Color.DialogueSpeakerName,
			Justification = "CENTER",
		})

		CreateTextBox({
			Id = speakerNameId,
			Text = speaker or source.Name,
			FontSize = 18,
			OffsetY = 34,
			Font = "AlegreyaSansSCMedium",
			Color = Color.Crimson,
			UseDescription = true,
		})

	else
		-- Narration
		anchorId = CreateScreenObstacle({ Name = "NarrationBubble", X = ScreenCenterX + narrationBoxOffsetX, Y = ScreenCenterY + 304, Group = "Combat_Menu" })
		exitAnimation = "NarrationBubbleOut"
		textColor = Color.NarrationText
		textShadowColor = {0,0,0, 1.0}
		narrationTextOffsetX = 0
		narrationTextOffsetY = -20
		promptOffsetY = 440
	end

	CreateTextBox({
		Id = anchorId,
		Text = text,
		Width = 790,
		OffsetX = -395 + narrationTextOffsetX,
		OffsetY = 50 + narrationTextOffsetY,
		Font = "AlegreyaSansExtraBold",
		FontSize = 27,
		Justification = "LEFT",
		VerticalJustification = "CENTER",
		Color = textColor,
		LineSpacingBottom = 4,
		ShadowColor = textShadowColor,
		ShadowBlur = 0,
		ShadowOffsetX = 0,
		ShadowOffsetY = 4,
	})

	local anchorIds = { anchorId, speakerNameId }
	screen.PromptId = CreateScreenObstacle({ Name = "BlankObstacle", X = ScreenCenterX + 390 + narrationBoxOffsetX, Y = ScreenCenterY + promptOffsetY, Group = "Combat_Menu" })
	table.insert( anchorIds, screen.PromptId )

	local speechId = PlaySpeechCue( cue, nil, nil, "Interrupt", false )
	if source.SpeakingAnimation ~= nil and line.Portrait == nil and speechId ~= nil and speechId > 0 then
		SetAnimation({ DestinationId = screen.PortraitId, Name = source.SpeakingAnimation, SoundId = speechId })
		thread( CancelSpeakingAnimation, screen, source, cue )
	end
	thread( ShowContinueArrow, screen, source, cue )

	--[[
	local hurryNotifyName = "HurryNarrativeLine"
	thread( CheckHurryTextLine, anchorId, hurryNotifyName )
	local notifyName = "NarrativeLineDoneTyping"
	NotifyOnTextBoxComplete({ Ids = anchorId, Notify = notifyName })
	waitUntil( notifyName )
	killWaitUntilThreads( hurryNotifyName )
	--]]

	wait(0.01)

	local selectedChoice = nil
	local choiceMap = {}
	local choiceBackground = nil

	if line.Choices ~= nil then

		DestroyTextBox({ Ids = { anchorId, speakerNameId } })

		choiceBackground = CreateScreenObstacle({ Name = "DialogueChoiceBubble", X = ScreenCenterX + narrationBoxOffsetX + 8, Y = ScreenCenterY + 280, Group = "Combat_Menu" })

		CreateTextBox({
			Id = choiceBackground,
			Text = text,
			Width = 755,
			OffsetX = -400,
			OffsetY = -133,
			Font = "AlegreyaSansExtraBold",
			FontSize = 28,
			Justification = "LEFT",
			VerticalJustification = "TOP",
			Color = Color.White,
		})

		SetAlpha({ Id = anchorId, Fraction = 0 })
		local choiceLocationX = ScreenCenterX - 120
		local choiceLocationY = 820
		local firstChoice = false
		for k, choice in ipairs( line.Choices ) do
			if IsTextLineEligible( CurrentRun, choice, line, line ) then
				local choiceButtonId = CreateScreenObstacle({ Name = "ButtonDialogueChoice", X = choiceLocationX, Y = choiceLocationY, Group = "Combat_Menu" })
				choiceMap[choiceButtonId] = choice
				table.insert( anchorIds, choiceButtonId )
				CreateTextBox({
					Id = choiceButtonId,
					Text = "{#ChoiceBracketFormat}[ {#ChoiceFormat}" .. choice.ChoiceText .. " {#ChoiceBracketFormat}]",
					Color = Color.NarrationText,
					Width = 755,
					OffsetX = -10,
					OffsetY = -4,
					Font = "AlegreyaSansSCExtraBold",
					FontSize = 28,
					Justification = "LEFT",
					VerticalJustification = "CENTER",
				})
				CreateTextBox({
					Id = choiceButtonId,
					Text = choice.ChoiceDescription,
					Color = Color.Black,
					Width = 755,
					OffsetX = -140,
					OffsetY = -4,
					Font = "AlegreyaSansSCExtraBold",
					FontSize = 28,
					Justification = "LEFT",
					VerticalJustification = "CENTER",
				})
				SetInteractProperty({ DestinationId = choiceButtonId, Property = "TooltipOffsetX", Value = 800})
				if not firstChoice then
					TeleportCursor({ OffsetX = choiceLocationX, OffsetY = choiceLocationY })
					firstChoice = true
				end
				choiceLocationY = choiceLocationY + 60
			end
		end

	end

	if IsEmpty( choiceMap ) then
		notifyName = "NarrativeLineNextInput"
		NotifyOnControlPressed({ Names = { "Confirm", "Select", "ContinueText", "Use", }, Notify = notifyName })
		waitUntil( notifyName )
	else
		RemoveInputBlock({ Name = "PlayTextLines" })
		EnableShopGamepadCursor()
		notifyName = "NarrativeLineChoiceInput"
		NotifyOnInteract({ Ids = GetAllKeys( choiceMap ), Notify = notifyName })
		--NotifyOnControlPressed({ Names = hotkeyControls, Notify = notifyName })
		waitUntil( notifyName )
		local selectedId = NotifyResultsTable[notifyName]
		selectedChoice = choiceMap[selectedId]
		AddInputBlock({ Name = "PlayTextLines" })
		DisableShopGamepadCursor()
	end

	killTaggedThreads( NarrativeThreadName )

	DestroyTextBox({ Ids = anchorIds })

	SetAnimation({ DestinationId = anchorId, Name = exitAnimation })

	wait(0.12)
	Destroy({ Ids = anchorIds })
	Destroy({ Id = choiceBackground })

	StopSound({ Id = speechId, Duration = 0.15 })

	if selectedChoice ~= nil then
		selectedChoice.Name = parentLine.Name..selectedChoice.ChoiceText
		PlayTextLine( screen, selectedChoice, line, line, source )
	end

	return true

end

NarrativeThreadName = "NarrativeThreadName"

function CheckHurryTextLine( anchorId, notifyName )

	NotifyOnControlPressed({ Names = { "Confirm", "Select", "ContinueText", "Use", }, Notify = notifyName })
	waitUntil( notifyName, hurryThreadName )

	ModifyTextBox({
		Id = anchorId,
		CharacterFadeTime = 0.01,
		CharacterFadeInterval = 0.001,
		CommaFadeInterval = 0.001,
		PeriodFadeInterval = 0.001,
		RepeatPeriodFadeInterval = 0.001,
		QuestionFadeInterval = 0.001,
		ExclamationFadeInterval = 0.001,
	})

end

function PlayFirstEligibleTextLines( source, textLineSets )

	if textLineSets == nil then
		return
	end

	for textLinesName, textLines in pairs( textLineSets ) do
		local playedSomething = PlayTextLines( source, textLines )
		if playedSomething then
			return
		end
	end

end

function PlayRandomRemainingTextLinesOnceThisRun( source, textLineSets )

	if textLineSets == nil then
		return false
	end

	if HasPlayedAnyTextLines( CurrentRun, textLineSet ) then
		return false
	end

	return PlayRandomRemainingTextLines( source, textLineSets )

end

function HasPlayedAnyTextLines( run, textLineSets )

	if textLineSets == nil then
		return
	end

	for textLinesName, textLines in pairs( textLineSets ) do
		if run.TextLinesRecord[textLinesName] then
			return true
		end
	end

	return false

end

function PlayRandomRemainingTextLines( source, textLineSets )

	if textLineSets == nil then
		return false
	end

	local eligibleUnplayedLines = {}
	local allEligibleLines = {}
	for textLinesName, textLines in pairs( textLineSets ) do
		if IsTextLineEligible( CurrentRun, textLines ) then
			table.insert( allEligibleLines, textLines )
			if not PlayedRandomTextLines[textLinesName] then
				table.insert( eligibleUnplayedLines, textLines )
			end
		end
	end

	if IsEmpty( allEligibleLines ) then
		return false
	end

	local randomLines = nil
	if IsEmpty( eligibleUnplayedLines ) then
		-- All lines played, start the record over
		for textLinesName, textLines in pairs( textLineSets ) do
			PlayedRandomTextLines[textLinesName] = nil
		end
		randomLines = GetRandomValue( allEligibleLines )
	else
		randomLines = GetRandomValue( eligibleUnplayedLines )
	end
	PlayedRandomTextLines[randomLines.Name] = true
	PlayTextLines( source, randomLines )
	return true

end

function CancelSpeakingAnimation( screen, source, cue )
	if cue ~= nil then
		waitUntil( cue )
	end
	SetAnimation({ DestinationId = screen.PortraitId, Name = source.Portrait })
end

function ShowContinueArrow( screen, source, cue )
	if cue ~= nil then
		waitUntil( cue )
	end
	SetAnimation({ DestinationId = screen.PromptId, Name = "DialogueContinueArrowIn" })

end
