TartarusEncountersDefault =
{
	"GeneratedTartarus", "GeneratedTartarus", "GeneratedTartarus", "SurvivalTartarus"
}

TartarusEncountersNoSurvival =
{
	"GeneratedTartarus"
}

EncounterEventsGenerated =
{
	{ FunctionName = "EncounterAudio" },
	{ FunctionName = "HandleCoverSpawns" },
	{ FunctionName = "HandleEnemySpawns" },
	-- { FunctionName = "HandleThanatosSpawn" },
	{ FunctionName = "CheckForAllEnemiesDead" },
	{ FunctionName = "PostCombatAudio" },
	{ FunctionName = "SpawnRoomReward" },
}

EncounterEventsDefault =
{
	{ FunctionName = "EncounterAudio" },
	{ FunctionName = "HandleCoverSpawns" },
	{ FunctionName = "HandleEnemySpawns" },
	-- { FunctionName = "HandleThanatosSpawn" },
	{ FunctionName = "CheckForAllEnemiesDead" },
	{ FunctionName = "PostCombatAudio" },
	{ FunctionName = "SpawnRoomReward" },
}

EncounterEventsSurvival =
{
	{ FunctionName = "SurvivalEncounterStartPresentation" },
	{ FunctionName = "EncounterAudio" },
	{ FunctionName = "HandleTimedSpawns" },
	{ FunctionName = "CheckForAllEnemiesDead" },
	{ FunctionName = "PostCombatAudio" },
	{ FunctionName = "SpawnRoomReward" },
}

EncounterEventsWrapping =
{
	{ FunctionName = "WrappingEncounterStartPresentation" },
	{ FunctionName = "EncounterAudio" },
	{ FunctionName = "HandleEnemySpawns" },
	{ FunctionName = "CheckForAllEnemiesDead" },
	{ FunctionName = "DisableRoomTraps" },
	{ FunctionName = "PostCombatAudio" },
	{ FunctionName = "WrappingEncounterEndPresentation" },
	{ FunctionName = "SpawnRoomReward" },
}

EncounterEventsChampions =
{
	{ FunctionName = "EncounterAudio" },
	{ FunctionName = "HandleChampionSpawns" },
	{ FunctionName = "HandleEnemySpawns" },
	-- { FunctionName = "HandleThanatosSpawn" },
	{ FunctionName = "CheckForAllEnemiesDead" },
	{ FunctionName = "PostCombatAudio" },
	{ FunctionName = "SpawnRoomReward" },
}

EncounterEventsTimeChallenge =
{
	{ FunctionName = "ChallengeEncounterStartPresentation" },
	{ FunctionName = "EncounterAudio" },
	{ FunctionName = "HandleEnemySpawns" },
	{ FunctionName = "CheckForAllEnemiesDead" },
	{ FunctionName = "PostCombatAudio" },
	{ FunctionName = "EndChallengeEncounter" },
}

EncounterEventsHydraPhase =
{
	{ FunctionName = "HandleEnemySpawns" },
	{ FunctionName = "CheckForEncounterEnemiesDead" },
}

EncounterEventsNonCombat =
{
	{ FunctionName = "CheckConversations" },
}