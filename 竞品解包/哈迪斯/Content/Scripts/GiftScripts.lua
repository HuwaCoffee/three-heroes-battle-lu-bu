function InitializeGiftData()
	GameState.Gift = {}
	for key, value in pairs(GiftData) do
		GameState.Gift[key] = {}
		GameState.Gift[key].Locked = GiftData[key].Locked
		GameState.Gift[key].Maximum = GiftData[key].Maximum
		GameState.Gift[key].Value = GiftData[key].Value
	end
end

OnControlPressed{ "Gift",
	function( triggerArgs )
		AttemptGift( CurrentRun, triggerArgs.UseTarget )
	end
}

function AttemptGift( CurrentRun, target )
	if target == nil then
		-- thread( PlayVoiceLines, HeroVoiceLines.NotReadyVoiceLines, true )
		return
	end

	if GameState.GiftPoints <= 0 then
		-- thread( PlayVoiceLines, HeroVoiceLines.NotReadyVoiceLines, true )
		return
	end
	if CanReceiveGift( target ) then
		AddGiftPoints( -1, target.Name )
		thread(MarkObjectiveComplete, "GiftPrompt")
		IncrementGiftMeter( target.Name )
		CurrentRun.GiftRecord[target.Name] = true
		ReceivedGiftPresentation( target )
		PlayFirstEligibleTextLines( target, target.GiftTextLineSets )
		SelectCodexEntry( target.Name )

		IncrementTableValue( GameState.NPCInteractions, target.Name )
		
		CheckCodexUnlock("ChthonicGods", target.Name )
		CheckCodexUnlock("OtherDenizens", target.Name )

		if GetGiftLevelData(target.Name) ~= nil and GetGiftLevelData(target.Name).Gift ~= nil then
			if GameState.Gift[target.Name].NewTraits == nil then
				GameState.Gift[target.Name].NewTraits = {}
			end
			table.insert( GameState.Gift[target.Name].NewTraits, GetGiftLevelData(target.Name).Gift )

			PlayerReceivedGiftPresentation( target, GetGiftLevelData(target.Name).Gift )
		end
		RefreshUseButton( target.ObjectId, target )
		thread( ShowCodexUpdate )
	end
end

function GetGiftLevel( npcName )
	if GameState.Gift[npcName] == nil then
		return 0
	end

	return GameState.Gift[npcName].Value
end

function GetGiftLevelData( npcName, level )
	if GiftData[npcName] == nil then
		return
	end

	if level == nil then
		level = GetGiftLevel( npcName )
	end

	local giftLevel = "Level" .. level
	return GiftData[npcName][giftLevel]
end

function CanReceiveGift( npcData )
	local textLineSets = npcData.InteractTextLineSets or {}
	local repeatableLineSets = npcData.RepeatableTextLineSets or {}
	textLineSets = CombineTables( textLineSets, repeatableLineSets )
	if GameState.Flags.InFlashback then
		return false
	end
	for k, textLineSet in pairs( textLineSets ) do
		if CurrentRun.TextLinesRecord[textLineSet.Name] and textLineSet.GiftableOffSource then
			return false
		end
	end

	return ( GameState.NPCInteractions[npcData.Name] ~= nil or GameState.LootPickups [npcData.Name] ~= nil ) and npcData.CanReceiveGift and (GetGiftLevel(npcData.Name) + 1) <= GetMaxGiftLevel(npcData.Name) and not CurrentRun.GiftRecord[npcData.Name]
end

function GetMaxGiftLevel( npcName )
	if GameState.Gift[npcName] == nil then
		return 0
	end
	if GameState.Gift[npcName].Locked == nil then
		return GameState.Gift[npcName].Maximum
	end
	-- Subtract one from Locked since it's the index at which the pips start being locked
	return math.min(GameState.Gift[npcName].Maximum, GameState.Gift[npcName].Locked - 1)
end

function IncrementGiftMeter( npcName, amount)
	if amount == nil then
		amount = 1
	end

	GameState.Gift[npcName].Value = GameState.Gift[npcName].Value + amount
end