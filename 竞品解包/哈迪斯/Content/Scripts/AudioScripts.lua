-- **MINOS AUDIO**

OnAnyLoad{
	function( triggerArgs )

		if MusicName ~= nil and MusicId == nil then
			-- Out of sync (presumably from a load)
			local restoreTrackName = MusicName
			local restoreMusicSection = MusicSection
			MusicName = nil
			MusicSection = nil
			MusicPlayer( restoreTrackName )
			SetMusicSection( restoreMusicSection )
			if MusicId ~= nil then
				if MusicActiveStems ~= nil then
					SetSoundCueValue({ Names = MusicActiveStems, Id = MusicId, Value = 1 })
				end
				if MusicMutedStems ~= nil then
					SetSoundCueValue({ Names = MusicMutedStems, Id = MusicId, Value = 0 })
				end
			else
				MusicActiveStems = nil
				MusicMutedStems = nil
			end
		end

	end
}

-- **Music**
function MusicPlayer( trackName, musicInfo, destinationId )

	if trackName == nil then
		return false
	end

	if MusicName ~= nil and MusicName == trackName then
		-- Don't play an identical track that's already playing
		-- But do still update the source if it is being changed
		SetSoundSource({ Id = MusicId, DestinationId = destinationId })
		return false
	end

	if MusicId ~= nil then
		-- Quick cut any music still playing
		StopSound({ Id = MusicId, Duration = 0.25 })
		MusicId = nil
	end
	if StoppingMusicId ~= nil then
		-- Quick cut any music still fading out
		StopSound({ Id = StoppingMusicId, Duration = 0.25 })
		StoppingMusicId = nil
	end

	MusicName = trackName
	MusicId = PlaySound({ Name = MusicName, AddCallbacks = true, Id = destinationId })
	SetDefaultMusicParams( MusicName, MusicId )

	if musicInfo ~= nil then
		musicInfo.Id = MusicId
		musicInfo.Name = MusicName
	end

	if SecretMusicId ~= nil then
		-- Secret music has priority and is mutually exclusive so this must wait
		SetVolume({ Id = MusicId, Value = 0.0, Duration = 0.0 })
		PauseSound({ Id = MusicId, Duration = 0.0 })
	end

	return true

end

function SecretMusicPlayer( trackName, musicInfo )

	if trackName == nil then
		return false
	end

	if SecretMusicName == trackName then
		-- Don't play an identical track that's already playing
		return
	end

	if MusicId ~= nil then
		-- Quick cut any music still playing
		PauseMusic()
	end
	if SecretMusicId ~= nil then
		-- Quick cut any music still playing
		StopSound({ Id = SecretMusicId, Duration = 0.25 })
	end

	SecretMusicName = trackName
	SecretMusicId = PlaySound({ Name = SecretMusicName, AddCallbacks = true })
	SetDefaultMusicParams( SecretMusicName, SecretMusicId )

	if musicInfo ~= nil then
		musicInfo.Id = SecretMusicId
		musicInfo.Name = SecretMusicName
	end

	return true

end

function StopSecretMusic( trackName, musicInfo )
	if SecretMusicId ~= nil then
		-- Quick cut any music still playing
		StopSound({ Id = SecretMusicId, Duration = 0.25 })
		SecretMusicId = nil
		SecretMusicName = nil
	end
	if MusicId ~= nil then
		ResumeMusic()
	end
end

function MusicianMusic( source, args )

	if args.TrackName == AmbientTrackName then
		-- Don't play an identical track that's already playing
		-- But do still update the source if it is being changed
		SetSoundSource({ Id = AmbientMusicId, DestinationId = source.ObjectId })
		return
	end

	if AmbientMusicId ~= nil then
		-- Quick cut the previously playing id
		StopSound({ Id = AmbientMusicId, Duration = 0.25 })
		AmbientMusicId = nil
	end

	CreateAnimation({ Name = "StatusSinging", DestinationId = source.ObjectId, OffsetX = source.AnimOffsetX, OffsetZ = source.AnimOffsetZ, Group = "Combat_UI_World" })

	if source.SingingAnimation ~= nil then
		SetAnimation({ Name = source.SingingAnimation, DestinationId = source.ObjectId })
	end

	Shake({ Id = source.ObjectId, Distance = 1, Speed = 3, Duration = 9999, Angle = 0 })

	AmbientMusicId = PlaySound({ Name = args.TrackName, Id = source.ObjectId })
	SetSoundCueValue({ Names = { "Vocals", }, Id = AmbientMusicId, Value = 1 })
	AmbientTrackName = args.TrackName
	SetVolume({ Id = AmbientMusicId, Value = 0.4 })

end

function SetDefaultMusicParams( trackName, musicId )

	SetSoundCueValue({ Names = { "Keys" }, Id = musicId, Value = 1 })
	SetSoundCueValue({ Names = { "Guitar", "Drums", "Bass" }, Id = musicId, Value = 1 })
	SetMusicSection( 1, musicId )

end

function RandomStemMixer( currentRoom, musicId )
	if musicId == nil then
		return
	end
	if currentRoom.IgnoreStemMixer then
		return
	end
	local musicSetup = RandomInt(1,3)
	if musicSetup == 1 then
		-- guitar, bass, drums
		SetSoundCueValue({ Names = { "Guitar" }, Id = musicId, Value = 1, Duration = 2.5 })
		SetSoundCueValue({ Names = { "Bass" }, Id = musicId, Value = 1, Duration = 2.5 })
		SetSoundCueValue({ Names = { "Drums" }, Id = musicId, Value = 1, Duration = 0.25 })
	elseif musicSetup == 2 then
		-- drums only
		SetSoundCueValue({ Names = { "Guitar" }, Id = musicId, Value = 0, Duration = 10 })
		SetSoundCueValue({ Names = { "Bass" }, Id = musicId, Value = 0, Duration = 10 })
		SetSoundCueValue({ Names = { "Drums" }, Id = musicId, Value = 1, Duration = 0.25 })
	else
		-- bass and drums only
		SetSoundCueValue({ Names = { "Guitar" }, Id = musicId, Value = 0, Duration = 10 })
		SetSoundCueValue({ Names = { "Bass" }, Id = musicId, Value = 1, Duration = 2.5 })
		SetSoundCueValue({ Names = { "Drums" }, Id = musicId, Value = 1, Duration = 0.25 })
	end
end

function MusicMixer( mixArgs )
	if mixArgs == nil then
		return
	end

	wait( mixArgs.MusicStartDelay )

	if mixArgs.PlayBiomeMusic then
		local biomeName = CurrentRun.CurrentRoom.RoomSetName
		local biomeMusicTracks = MusicTrackData[biomeName]
		if biomeMusicTracks ~= nil then
			if BiomeMusicPlayCounts[biomeName] == nil then
				BiomeMusicPlayCounts[biomeName] = 0
			end
			local trackIndex = (BiomeMusicPlayCounts[biomeName] % #biomeMusicTracks) + 1
			local trackData = biomeMusicTracks[trackIndex]
			MusicPlayer( trackData.Name, trackData )
			BiomeMusicPlayCounts[biomeName] = BiomeMusicPlayCounts[biomeName] + 1
		end
	end

	if MusicId == nil then
		return
	end
	if mixArgs.MusicActiveStems ~= nil then
		MusicActiveStems = mixArgs.MusicActiveStems
		SetSoundCueValue({ Names = mixArgs.MusicActiveStems, Id = MusicId, Value = 1, Duration = 0.75 })
	end
	if mixArgs.MusicMutedStems ~= nil then
		MusicMutedStems = mixArgs.MusicMutedStems
		SetSoundCueValue({ Names = mixArgs.MusicMutedStems, Id = MusicId, Value = 0, Duration = mixArgs.MusicMutedStemsDuration or 0.75 })
	end
	if mixArgs.MusicSection ~= nil then
		SetMusicSection( mixArgs.MusicSection )
	end

end

function CheckMusicEvents( currentRun, musicEvents )

	if musicEvents == nil then
		return
	end

	for k, musicEvent in ipairs( musicEvents ) do

		if IsGameStateEligible( currentRun, musicEvent, musicEvent.GameStateRequirements ) then

			if musicEvent.EndMusic then
				EndMusic()
			end

			thread( MusicMixer, musicEvent )

		end

	end

end

function StartBossRoomMusic()
	SetMusicSection( 2 )
	local activeStemTable = { "Guitar", "Bass", "Drums" }
	SetSoundCueValue({ Names = activeStemTable, Id = MusicId, Value = 1, Duration = 0.75 })
end

function EndMusic( musicId, musicName, hardStopTime )
	if musicId == nil then
		musicId = MusicId
	end
	if musicName == nil then
		musicName = MusicName
	end
	if hardStopTime == nil then
		hardStopTime = 20
	end

	if musicId == nil then
		return
	end

	SetMusicSection( 10, musicId )

	if hardStopTime ~= nil then
		StopSound({ Id = musicId, Value = 0.0, Duration = hardStopTime })
		StoppingMusicId = musicId
	end

	if musicId == MusicId then
		MusicId = nil
		MusicName = nil
		MusicSection = nil
	end

end

function PauseMusic()
	PauseSound({ Id = MusicId, Duration = 0.2 })
end

function ResumeMusic( duration, delay )
	wait( delay )
	ResumeSound({ Id = MusicId, Duration = duration or 0.2 })
end

function PauseAmbientMusic()
	PauseSound({ Id = AmbientMusicId, Duration = 0.2 })
	PauseSound({ Id = SecretMusicId, Duration = 0.2 })
end

function ResumeAmbientMusic()
	ResumeSound({ Id = AmbientMusicId, Duration = 0.2 })
	SetVolume({ Id = AmbientMusicId, Value = 0.4 })
	ResumeSound({ Id = SecretMusicId, Duration = 0.2 })
end

function SetMusicSection( section, musicId )
	if section == nil then
		return
	end
	if musicId == nil then
		musicId = MusicId
	end
	SetSoundCueValue({ Names = { "Section", }, Id = musicId, Value = section })
	if musicId == MusicId then
		MusicSection = section
		MusicSectionStartDepth = CurrentRun.RunDepthCache
	end
end

function SetAdvancedTooltipMixing( value )
	value = value or 0
	SetSoundCueValue({ Id = GetMixingId({}), Names = { "Wagon" }, Value = value })
end

function IsMusicPlaying()
	if MusicId ~= nil and MusicId > 0 then
		return true
	end
	return false
end

-- Music Marker logic
OnMusicMarker{ "Marker End",
	function( triggerArgs )
		local markerName = triggerArgs.name
		if markerName == "Marker End" then
			notifyExistingWaiters( "MusicTrackEnded" )
		end
	end
}

OnMusicMarker{ "Shout",
	function( triggerArgs )

		if not AllowShout then
			return
		end

		if MusicName ~= "/Music/MusicExploration4_MC" and MusicName ~= "/Music/MusicHadesReset_MC" then
			return
		end

		if CurrentRun.Hero.LastKillTime == nil or _worldTime > CurrentRun.Hero.LastKillTime + 20 then
			return
		end

		if IsEmpty( RequiredKillEnemies ) then
			return
		end

		PlaySound({ Name = "/SFX/Shout1" })
		AllowShout = false

	end
}

-- **AMBIENCE**
function StartRoomAmbience( currentRun, currentRoom )

	local newTrackName = nil
	if currentRoom.Encounter then
		newTrackName = currentRoom.Encounter.Ambience
	end

	newTrackName = newTrackName or currentRoom.Ambience

	if newTrackName == "None" then
		-- Silence requested
		StopSound({ Id = AmbienceId, Duration = 0.5 })
		AmbienceId = nil
		AmbienceName = nil
	elseif newTrackName ~= nil then
		-- Specific track requested
		if newTrackName ~= AmbienceName then
			StopSound({ Id = AmbienceId, Duration = 0.5 })
			AmbienceId = PlaySound({ Name = newTrackName, Duration = 0.5 })
			AmbienceName = newTrackName
		end
	else
		-- Nothing requested, use default biome track
		local ambienceTrackName = nil
		local biomeAmbienceTracks = AmbienceTracks[currentRoom.RoomSetName]
		if biomeAmbienceTracks ~= nil then
			local trackIndex = (GetCompletedRuns() % #biomeAmbienceTracks) + 1
			local trackData = biomeAmbienceTracks[trackIndex]
			if trackData.Name ~= nil and trackData.Name ~= AmbienceName then
				StopSound({ Id = AmbienceId, Duration = 0.5 })
				AmbienceId = PlaySound({ Name = trackData.Name, Duration = 0.5 })
				AmbienceName = trackData.Name
			end
			if trackData.ReverbValue ~= nil then
				SetAudioEffectState({ Name = "Reverb", Value = trackData.ReverbValue })
			end
		end
	end

	if currentRoom.ReverbValue ~= nil then
		SetAudioEffectState({ Name = "Reverb", Value = currentRoom.ReverbValue })
	end

end

function EndAmbience( duration )
	StopSound({ Id = AmbienceId, Duration = duration or 0.2 })
	AmbienceId = nil
	StopSound({ Id = AmbientMusicId, Duration = duration or 0.2 })
	AmbientMusicId = nil
	AmbientTrackName = nil
end

-- **Player SFX / EMOTES**
function EmoteChargeUp( prefix, id )

	if prefix == nil then
		return
	end

	local cueSuffix = "EmoteCharging"
	local cueName = prefix..cueSuffix
	if not CheckCooldown( cueName, 0.25 ) then
		return
	end
	-- PlaySound({ Name = cueName, Id = id })
	PlaySound({ Name = "/VO/ZagreusEmotes/EmoteCharging", Id = id })
end

function EmoteAttack( prefix, id )

	if prefix == nil then
		return
	end
	local chargingCueName = prefix.."EmoteCharging"
	if not CheckCooldown( chargingCueName, 1.0 ) then
		StopSound({ Name = chargingCueName })
	end

	local cueSuffix = "EmoteAttacking"
	local cueName = prefix..cueSuffix
	-- PlaySound({ Name = cueName, Id = id })
	PlaySound({ Name = "/VO/ZagreusEmotes/EmoteAttacking", Id = id })
end

function EmotePowerAttack( prefix, id )

	if prefix == nil then
		return
	end
	local chargingCueName = prefix.."EmoteCharging"
	if not CheckCooldown( chargingCueName, 1.0 ) then
		StopSound({ Name = chargingCueName })
	end

	local cueSuffix = "EmotePowerAttacking"
	local cueName = prefix..cueSuffix
	-- PlaySound({ Name = cueName, Id = id })
	PlaySound({ Name = "/VO/ZagreusEmotes/EmotePowerAttacking", Id = id })
end

function EmoteEvade( prefix, id )

	if prefix == nil then
		return
	end

	local sprintingCueName = prefix.."EmoteSprinting"
	if not CheckCooldown( sprintingCueName, 0.5 ) then
		return
	end
	local cueSuffix = "EmoteEvading"
	local cueName = prefix..cueSuffix
	-- PlaySound({ Name = cueName, Id = id })
	PlaySound({ Name = "/VO/ZagreusEmotes/EmoteEvading", Id = id })
end

function EmoteHurt( prefix, id )

	if prefix == nil then
		return
	end

	local cueSuffix = "EmoteLanding"
	local cueName = prefix..cueSuffix
	if not CheckCooldown( cueName, 1.0 ) then
		return
	end
	wait(0.15)
	-- PlaySound({ Name = cueName, Id = id })
	PlaySound({ Name = "/VO/ZagreusEmotes/EmoteHurt", Id = id })
end

function EmoteDying( prefix, id )

	if prefix == nil then
		return
	end

	if someoneScored then
		return
	end

	wait(0.1)
	local cueSuffix = "EmoteDying"
	local cueName = prefix..cueSuffix
	PlaySound({ Name = cueName, Id = id })
end

-- **VO**
-- Minos Voice Debug
OnKeyPressed{ "Alt V", Name = "ToggleVoice",
	function( triggerArgs )
		if CurrentRun.CurrentRoom.IntroVO ~= nil then
			PlayRemainingSpeech( CurrentRun.CurrentRoom.IntroVO )
		end
	end
}

function AudioInit()

	TimedOutLines = TimedOutLines or {}
	PlayedRandomLines = PlayedRandomLines or {}
	AllowShout = true
	BiomeMusicPlayCounts = BiomeMusicPlayCounts or {}

end

function PlayRandomEligibleVoiceLines( voiceLineSets )

	while not IsEmpty( voiceLineSets ) do
		local voiceLines = RemoveRandomValue( voiceLineSets )
		local playedSomething = PlayVoiceLines( voiceLines, true )
		if playedSomething then
			return
		end
	end

end

function PlayFirstEligibleVoiceLines( voiceLineSets )

	local highestIndex = GetHighestIndex( voiceLineSets )
	for index = 1, highestIndex do
		local voiceLines = voiceLineSets[index]
		if voiceLines ~= nil then
			local playedSomething = PlayVoiceLines( voiceLines, true )
			if playedSomething then
				return
			end
		end
	end

end

function PlayVoiceLines( voiceLines, neverQueue, source )

	if voiceLines == nil then
		return
	end

	if source == nil then
		source = CurrentRun.Hero
	end

	if not IsVoiceLineEligible( CurrentRun, voiceLines ) then
		-- First check requirements of the whole set
		return
	end

	if source.PlayingVoiceLines then
		if voiceLines.Queue == "Interrupt" then
			-- Play as normal
		else
			if neverQueue then
				return
			end
			if source.QueuedVoiceLines == nil then
				source.QueuedVoiceLines = {}
			end
			table.insert( source.QueuedVoiceLines, voiceLines )
			return
		end
	end

	local playedSomething = false
	local parentLine = voiceLines

	source.PlayingVoiceLines = true
	if PlayVoiceLine( voiceLines, nil, nil, source ) then
		playedSomething = true
	end
	source.PlayingVoiceLines = false

	if not IsEmpty( source.QueuedVoiceLines ) then
		local nextVoiceLines = RemoveFirstValue( source.QueuedVoiceLines )
		if PlayVoiceLines( nextVoiceLines, false, source ) then
			playedSomething = true
		end
	end

	return playedSomething

end

function PlayVoiceLine( line, prevLine, parentLine, source, threadName, queue )

	local playedSomething = false

	if parentLine == nil then
		parentLine = line
	end

	threadName = line.ThreadName or threadName
	queue = line.Queue or queue

	if line.ObjectType ~= nil then
		local typeIds = GetIdsByType({ Name = line.ObjectType })
		local objectId = typeIds[1]
		source = ActiveEnemies[objectId]
		if source == nil then
			source = {}
			source.ObjectId = objectId
		end
	elseif line.UsePlayerSource then
		source = CurrentRun.Hero
	end

	if line.SetFlagTrue ~= nil then
		GameState.Flags[line.SetFlagTrue] = true
	end
	if line.SetFlagFalse ~= nil then
		GameState.Flags[line.SetFlagFalse] = false
	end

	-- Play this line
	if line.Cue ~= nil then

		wait( line.PreLineWait or parentLine.PreLineWait, threadName )
		local played = false
		if line.NoTarget or parentLine.NoTarget then
			played = PlaySpeech({ Name = line.Cue, Queue = line.Queue })
		elseif line.SkipAnim or parentLine.SkipAnim then
			played = PlaySpeechCueFromSource( line.Cue, source, false, queue )
		else
			played = PlaySpeechCueFromSource( line.Cue, source, true, queue )
		end
		if line.UseOcclusion then
			SetSoundCueValue({ Id = played, Names = { "VoiceOcclusion" }, Value = 1.0, Duration = 0.01 })
		end

		if played then
			prevLine = line
			LastLinePlayed = line.Cue
			table.insert( CurrentRun.CurrentRoom.VoiceLinesPlayed, line.Cue )
			playedSomething = true
			-- @refactor The SpeechRecord recording is pretty scattered / redundant
			SpeechRecord[line.Cue] = true
			CurrentRun.SpeechRecord[line.Cue] = true
			-- Intentionally leaving this on raw data for now to be wiped out on load
			line.LastPlayTime = _worldTime
			parentLine.LastPlayTime = _worldTime
			waitUntil( line.Cue )
			wait( line.PostLineWait or parentLine.PostLineWait, threadName )
			if line.BreakIfPlayed or parentLine.BreakIfPlayed then
				return playedSomething
			end
		end
	end

	-- Play sublines
	if line.RandomRemaining then
		local eligibleUnplayedLines = {}
		local allEligibleLines = {}
		for k, subLine in ipairs( line ) do
			if IsVoiceLineEligible( CurrentRun, subLine, prevLine, line ) then
				table.insert( allEligibleLines, subLine )
				if not PlayedRandomLines[subLine.Cue] then
					table.insert( eligibleUnplayedLines, subLine )
				end
			end
		end
		if not IsEmpty( allEligibleLines ) then
			local randomLine = nil
			if IsEmpty( eligibleUnplayedLines ) then
				-- All lines played, start the record over
				for k, subLine in ipairs( line ) do
					PlayedRandomLines[subLine.Cue] = nil
				end
				randomLine = GetRandomValue( allEligibleLines )
			else
				randomLine = GetRandomValue( eligibleUnplayedLines )
			end
			PlayedRandomLines[randomLine.Cue] = true
			if PlayVoiceLine( randomLine, prevLine, line, source, threadName, queue ) then
				prevLine = randomLine
				playedSomething = true
				if randomLine.BreakIfPlayed or line.BreakIfPlayed then
					return playedSomething
				end
			end
		end
	else
		for k, subLine in ipairs( line ) do
			if IsVoiceLineEligible( CurrentRun, subLine, prevLine, line ) then
				if PlayVoiceLine( subLine, prevLine, line, source, threadName, queue ) then
					prevLine = subLine
					playedSomething = true
					if subLine.BreakIfPlayed or line.BreakIfPlayed then
						return playedSomething
					end
				end
			end
		end
	end

	return playedSomething

end

function CleanUpCurrentSpeechId( cue, speechId, source, animation )
	if speechId == nil then
		return
	end
	waitUntil( cue )
	if animation ~= nil then
		StopStatusAnimation( source, animation )
		if not source.BlockStatusAnimations then
			local endAnimation = animation.."_End"
			CreateAnimation({ Name = endAnimation, DestinationId = source.ObjectId, OffsetX = source.AnimOffsetX, OffsetZ = source.AnimOffsetZ })
		end
	end
	if CurrentSpeechId == speechId then
		CurrentSpeechId = nil
	end
end

function PlaySpeechCue( cue, source, animation, queue, useSubtitles )

	if cue == nil or cue == "" then
		return
	end

	local sourceId = nil
	if source ~= nil then
		sourceId = source.ObjectId
	end

	local speechId = PlaySpeech({ Name = cue, Id = sourceId, Queue = queue, UseSubtitles = useSubtitles })
	if speechId > 0 then
		if source ~= nil and animation ~= nil then
			PlayStatusAnimation( source, animation )
		end
		CurrentSpeechId = speechId
		-- @refactor The SpeechRecord recording is pretty scattered / redundant
		SpeechRecord[cue] = true
		CurrentRun.SpeechRecord[cue] = true
		thread( CleanUpCurrentSpeechId, cue, speechId, source, animation )
	end
	return speechId

end

function PlaySpeechCueFromSource( cue, source, useDefaultAnim, queue )
	if PlayingTextLines then
		return
	end
	if source == nil then
		source = CurrentRun.Hero
	end
	if useDefaultAnim == nil then
        useDefaultAnim = true
    end
	local anim = nil
    if useDefaultAnim then
        anim = StatusAnimations.Speaking
    end
    return PlaySpeechCue( cue, source, anim, queue )
end

function IsVoiceLineEligible( currentRun, line, prevLine, parentLine )

	if line == nil then
		return false
	end

	if not IsGameStateEligible( currentRun, line ) then
		return false
	end

	if line.PlayOnceFromTableThisRun then
		for k, subLine in ipairs( line ) do
			if subLine.Cue ~= nil and currentRun.SpeechRecord[subLine.Cue] then
				return false
			end
		end
	end

	if line.SuccessiveChanceToPlay ~= nil then
		local anyLinePlayed = false
		for k, subLine in ipairs( line ) do
			if subLine.Cue ~= nil and SpeechRecord[subLine.Cue] then
				anyLinePlayed = true
				break
			end
		end
		if anyLinePlayed and not RandomChance( line.SuccessiveChanceToPlay ) then
			return false
		end
	end

	if line.SuccessiveChanceToPlayAll ~= nil then
		local allLinesPlayed = true
		for k, subLine in ipairs( line ) do
			if subLine.Cue ~= nil and not SpeechRecord[subLine.Cue] then
				allLinesPlayed = false
				break
			end
		end
		if allLinesPlayed and not RandomChance( line.SuccessiveChanceToPlayAll ) then
			return false
		end
	end

	if line.Cue ~= nil then

		if line.PlayOnce or ( parentLine ~= nil and parentLine.PlayOnce ) then
			if SpeechRecord[line.Cue] then
				return false
			end
		end

		if line.PlayOnceThisRun or ( parentLine ~= nil and parentLine.PlayOnceThisRun ) then
			if currentRun.SpeechRecord[line.Cue] then
				return false
			end
		end

		if line.CooldownTime ~= nil and not CheckCooldown( line.CooldownName or line.Cue, line.CooldownTime ) then
			return false
		end

		if TimedOutLines[line.Cue] then
			return false
		end

		local chanceToPlayAgain = line.ChanceToPlayAgain or ( parentLine ~= nil and parentLine.ChanceToPlayAgain )
		if chanceToPlayAgain and SpeechRecord[line.Cue] and not RandomChance( chanceToPlayAgain ) then
			return false
		end

		if line.PrevLineTimeout ~= nil and prevLine ~= nil then
			if prevLine.LastPlayTime ~= nil and _worldTime > prevLine.LastPlayTime + line.PrevLineTimeout then
				TimedOutLines[line.Cue] = true -- @refactor Not const correct but is probably fine...
				return false
			end
		end

	else

		if line.CooldownTime ~= nil then
			local cooldownName = line.CooldownName
			if cooldownName == nil and line[1] ~= nil then
				cooldownName = line[1].CooldownName or line[1].Cue
			end
			if cooldownName ~= nil and not CheckCooldown( cooldownName, line.CooldownTime ) then
				return false
			end
		end

	end

	return true

end

function SometimesPlayCombatResolvedVoiceLines()
	if not RandomChance( 0.25 ) then
		return
	end
	local currentHealthFraction = GetHealthFraction({ Id = CurrentRun.Hero.ObjectId })
	if currentHealthFraction >= 0.95 then
		thread( PlayVoiceLines, GlobalVoiceLines.CombatResolvedHighHealthLines, true )
	elseif currentHealthFraction >= 0.3 and currentHealthFraction < 0.95 then
		thread( PlayVoiceLines, GlobalVoiceLines.CombatResolvedMediumHealthLines, true )
	elseif currentHealthFraction < 0.3 then
		thread( PlayVoiceLines, GlobalVoiceLines.CombatResolvedLowHealthLines, true )
	end
end
