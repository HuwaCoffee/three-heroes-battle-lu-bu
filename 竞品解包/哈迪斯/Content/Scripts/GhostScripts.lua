OnUsed{ "GhostInspectPoint",
	function( triggerArgs )
		UseableOff({ Id = triggerArgs.triggeredById })
		SetAlpha({ Id = triggerArgs.triggeredById, Fraction = 0.0, Duration = 0.25 })
		BlockVfx({ DestinationId = triggerArgs.triggeredById })
		thread( PlayVoiceLines, HeroVoiceLines.ShadeEavesdropVoiceLines )
		local closestEnemyIds = GetClosestIds({Id = CurrentRun.Hero.ObjectId, Distance = 200, MaximumCount = 1, DestinationNames = {"Ghost3D", "GhostEavesdropA", "GhostEavesdropB", "GhostEavesdropC", "GhostEavesdropD", "GhostEavesdropF"}, IgnoreSelf = true })
		if TableLength(closestEnemyIds) > 0 then
			PlaySound({ Name = "/Leftovers/World Sounds/Caravan Interior/TarotCardSpecialInteract", Id = closestEnemyIds[1] })
			PlayCauseOfDeath( closestEnemyIds[1])
		end
	end
}


OnCollisionEnd{
	function( triggerArgs )
		local collidee = triggerArgs.CollideeTable
		if collidee ~= nil and collidee.EmoteReactionOnCollide then
			if RandomChance( 0.1 ) and ( CurrentDeathAreaRoom ~= nil and CurrentDeathAreaRoom.Name == "DeathArea" ) then
				PlaySound({ Name = "/Leftovers/World Sounds/Caravan Interior/CandleBlow", Id = triggerArgs.triggeredById })
				PlayEmote( collidee.ObjectId, "StatusIconDisgruntled" )
			end
		end
	end
}

function PlayEmote( targetId, animation )
	wait( RandomFloat( 0.1, 0.4 ))
	CreateAnimation({ Name = animation, DestinationId = targetId, Group = "Combat_UI_World" })
	wait( RandomFloat( 1, 2 ))
	StopAnimation({ Name = animation, DestinationId = targetId, Group = "Combat_UI_World" })
	CreateAnimation({ Name = animation.."_End", DestinationId = targetId, Group = "Combat_UI_World" })
end

function PickQuote()
	local eligibleGhostLines = {}
	local unheardAndEligibleGhostLines = {}
	for i, data in pairs(GhostData) do
		if IsGameStateEligible(CurrentRun, data) then
			if GameState.HeardGhostLines[data.Quote] == nil then
				table.insert( unheardAndEligibleGhostLines, data )
			end
			table.insert( eligibleGhostLines, data )
		end
	end
	if TableLength(unheardAndEligibleGhostLines) == 0 then
		unheardAndEligibleGhostLines = eligibleGhostLines
		ClearHeardGhosts()
	end
	return GetRandomValue( unheardAndEligibleGhostLines )
end

function ClearHeardGhosts()
	GameState.HeardGhostLines = {}
end

function PlayCauseOfDeath( targetId )
	local deathData = PickQuote()
	local quote = deathData.Quote
	local cause = deathData.Cause

	local fadeInDuration = 0.5
	local fadeOutDuration = 0.5
	local holdDuration = 3.5

	local speechbubble = SpawnObstacle({ Name = "BlankObstacle", Group = "Combat_UI_World_Backing", DestinationId = targetId, OffsetY = -150 })
	SetAnimation({ Name = "GhostDialogue", DestinationId = speechbubble, Scale = 1.3 })
	CreateTextBox({ Id = speechbubble, Text = quote, FontSize = 18, Width = 270, OffsetX = -140, OffsetY = -5, Justification = "Left", Font = "AlegreyaSansRegular", Color = White, OutlineColor = {0.113, 0.113, 0.113, 1}, OutlineThickness = 2 })

	local causeOfDeath = SpawnObstacle({ Name = "BlankObstacle", Group = "Combat_UI_World", DestinationId = targetId, OffsetY = 0 })
	Attach({Id = causeOfDeath, DestinationId = speechbubble })
	CreateTextBox({ Id = causeOfDeath, Text = "GhostCauseOfDeath", FontSize = 12, Width = 250, OffsetX = 125, OffsetY = 33, Justification = "Right", Font = "AlegreyaSansSCMedium", Color = White, LuaKey = "TempTextData", LuaValue= { Cause = cause }, OutlineColor = {0.113, 0.113, 0.113, 1}, OutlineThickness = 2 })

	Move({Id = speechbubble, Angle = 90, Distance = 30, Duration = fadeInDuration, SmoothStep = true })
	wait(fadeInDuration)

	wait(holdDuration)

	if deathData.Reactions ~= nil then	
		local numReactions = 0
		local closestEnemyIds = GetClosestIds({Id = targetId, Distance = 300, MaximumCount = TableLength(deathData.Reactions),  DestinationNames = {"Ghost3D", "GhostEavesdropA", "GhostEavesdropB", "GhostEavesdropC", "GhostEavesdropD", "GhostEavesdropF", "GhostPatrol", "ActiveGhosts"}, IgnoreSelf = true })

		for i, reaction in pairs(deathData.Reactions) do
			if closestEnemyIds[i] ~= nil then
				thread( PlayEmote, closestEnemyIds[i], reaction )
			end
		end
	end

	SetAlpha({ Id = speechbubble, Fraction = 0.0, Duration = fadeOutDuration })
	Move({Id = speechbubble, Angle = 90, Distance = 30, Duration = fadeOutDuration, EaseOut = 1 })
	ModifyTextBox({ Id = speechbubble, FadeTarget = 0, FadeDuration = fadeOutDuration})
	ModifyTextBox({ Id = causeOfDeath, FadeTarget = 0, FadeDuration = fadeOutDuration})
	wait(fadeOutDuration)
	Destroy({ Ids = {speechbubble, causeOfDeath}})
end


function PatrolPath( source, args )

	local numPatrols = 0
	while args.MaxPatrols == nil or numPatrols < args.MaxPatrols do
		local availableIds = GetIds({ Name = args.GroupName })
		if IsEmpty( availableIds ) then
			return
		end
		wait( args.SendPatrolInterval, RoomThreadName )
		local moverId = RemoveRandomValue( availableIds )
		if args.RemoveFromGroup then
			RemoveFromGroup({ Id = moverId, Name = args.GroupName })
		end
		if args.AddToGroup then
			AddToGroup({ Id = moverId, Name = args.NewGroupName })
		end

		local mover = ActiveObstacles[moverId]
		if mover ~= nil then

			-- Take over from MapThing angle
			local mapAngle = GetAngle({ Id = mover.ObjectId })
			SetAngle({ Id = mover.ObjectId, Angle = 0, Duration = 0.0 })
			SetGoalAngle({ Id = mover.ObjectId, Angle = mapAngle, Duration = 0.0 })

			mover.Speed = RandomFloat( args.SpeedMin, args.SpeedMax )
			mover.AIThreadName = "MoverAIThread"..mover.ObjectId
			thread( FollowPath, mover, args.Path, true )
			numPatrols = numPatrols + 1

		end
	end

end

function FollowPath( mover, path, loop )

	for index, node in ipairs( path ) do

		if node.MinUseInterval == nil or node.LastUsedTime == nil or _worldTime > node.LastUsedTime + node.MinUseInterval then

			node.LastUsedTime = _worldTime

			if node.Id ~= nil then

				if not IsAlive({ Id = mover.ObjectId }) then
					return
				end

				local source = UnitSetData.NPCs.NPC_Hades_01
				if node.HadesJudgement then
					wait( node.JudgeSummoningPreWait or 0.02, mover.AIThreadName )
					thread( PlayVoiceLines, source.JudgeSummoningVoiceLines, nil, source )
					wait( node.JudgeSummoningPostWait, mover.AIThreadName )
				end

				local offset = {}
				if node.OffsetRadius ~= nil then
					offset = CalcOffset( RandomFloat( 0.0, math.pi * 2 ), node.OffsetRadius )
				end
				local speed = mover.Speed
				if node.SpeedMin ~= nil and node.SpeedMax ~= nil then
					speed = RandomFloat( node.SpeedMin, node.SpeedMax )
				end
				AngleTowardTarget({ Id = mover.ObjectId, DestinationId = node.Id, Duration = 0.3, SmoothStep = true })
				Move({ Id = mover.ObjectId, DestinationId = node.Id, OffsetX = offset.X, OffsetY = offset.Y, Speed = speed, EaseIn = node.EaseIn or 0.01, EaseOut = node.EaseOut or 1.0, })

				mover.AINotifyName = "OnStopped"..mover.ObjectId
				wait( 0.1, mover.AIThreadName )

				NotifyOnStopped({ Id = mover.ObjectId, Notify = mover.AINotifyName })
				waitUntil( mover.AINotifyName )

				if node.AngleTowardIdOnStop then
					AngleTowardTarget({ Id = mover.ObjectId, DestinationId = node.AngleTowardIdOnStop, Duration = 0.3, SmoothStep = true })
					wait( 0.3, mover.AIThreadName )
				end

				wait( node.PostArriveWait or 0.1, mover.AIThreadName )

				if node.HadesJudgement then
					wait( node.JudgeAddressingPreWait or 0.02, mover.AIThreadName )
					thread( PlayVoiceLines, source.JudgeAddressingVoiceLines, nil, source )
					wait( node.JudgeAddressingPostWait or 0.02, mover.AIThreadName )

					wait( node.GhostPreCaseWait or 0.02, mover.AIThreadName )
					local randomEmote = GetRandomValue( node.GhostCaseEmotes )
					PlayEmote( mover.ObjectId, randomEmote )
					if RandomChance( node.JudgeListeningChance ) then
						wait( node.JudgeListeningPreWait or 0.02, mover.AIThreadName )
						thread( PlayVoiceLines, source.JudgeListeningVoiceLines, nil, source )
						wait( node.JudgeListeningPostWait or 0.02, mover.AIThreadName )
					end

					if RandomChance( node.HadesJudgementPositiveChance ) then
						wait( node.JudgePositiveVerdictPreWait or 0.02, mover.AIThreadName )
						thread( PlayVoiceLines, source.JudgePositiveVerdictVoiceLines, nil, source )
						wait( node.JudgePositiveVerdictPostWait or 0.02, mover.AIThreadName )
						PlayEmote( mover.ObjectId, "StatusIconSmile" )
					else
						wait( node.JudgeNegativeVerdictPreWait or 0.02, mover.AIThreadName )
						thread( PlayVoiceLines, source.JudgeNegativeVerdictVoiceLines, nil, source )
						wait( node.JudgeNegativeVerdictPostWait or 0.02, mover.AIThreadName )
						PlayEmote( mover.ObjectId, "StatusIconGrief" )
						Destroy({ Id = mover.ObjectId })
					end
				end

				if node.EmoteOnEnd then
					PlayEmote( mover.ObjectId, node.EmoteOnEnd )
				end

				if node.DestroyOnEnd then
					Destroy({ Id = mover.ObjectId })
					return
				end

			end

			if node.Branch ~= nil then
				local randomBranchPath = GetRandomValue( node.Branch )
				FollowPath( mover, randomBranchPath )
			end

		end

	end

	if loop and IsAlive({ Id = mover.ObjectId }) then
		return FollowPath( mover, path, loop )
	end

end

function GhostExpressiveEmote( )
	local legalEmotes = {
		"StatusIconEmbarassed",
		"StatusIconDisgruntled",
		"StatusIconEmbarassed",
		"StatusIconEyeRoll",
		"StatusIconFear",
		"StatusIconGrief",
		"StatusIconOhBoy",
		"StatusIconSmile",
	}
	local closestGhosts = GetClosestIds({ Id = CurrentRun.Hero.ObjectId, DestinationName = "Ghost3D", Distance = 1000 })
	local closestGhostInspectPoint = GetClosest({ Ids = closestGhosts, DestinationName = "GhostInspectPoint", Distance = 300 })
	if closestGhostInspectPoint ~= nil and closestGhostInspectPoint > 0 then
		AngleTowardTarget({ Ids = closestGhosts, DestinationId = closestGhostInspectPoint })
	else
		AngleTowardTarget({ Ids = closestGhosts, DestinationId = CurrentRun.Hero.ObjectId })
	end

	local ghostReactionTime = RandomFloat( 0.3, 3.0 )
	wait( ghostReactionTime )
	SetAnimation({ DestinationIds = closestGhosts, Name = "3DGhostAltFidget" })
	wait( 1.0 )
	local randomEmote = GetRandomValue( legalEmotes )
	PlayEmote( closestGhost, randomEmote )
end
