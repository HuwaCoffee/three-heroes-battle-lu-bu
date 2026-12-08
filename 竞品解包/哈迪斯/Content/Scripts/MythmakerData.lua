GlobalVoiceLines = GlobalVoiceLines or {}
GlobalVoiceLines.GainedMythPower =
{
	-- Time to make some changes around here.
	{ Cue = "/VO/ZagreusField_0147", PreLineWait = 0.85 },
}
GlobalVoiceLines.CannotUseMythPower =
{
	{
		BreakIfPlayed = true,
		RandomRemaining = true,
		PlayOnceThisRun = true,
		PreLineWait = 0.35,
		CooldownTime = 5,
		SkipAnim = true,

		-- I can't.
		{ Cue = "/VO/ZagreusField_0083" },
		-- Can't do that.
		{ Cue = "/VO/ZagreusField_0087" },
		-- No use.
		{ Cue = "/VO/ZagreusHome_0036" },
		-- Can't do it.
		{ Cue = "/VO/ZagreusHome_0038" },
	},
}