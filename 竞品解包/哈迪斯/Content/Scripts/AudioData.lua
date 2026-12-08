MusicTrackData =
{
	DeathArea =
	{
		 { Name = "/Music/MusicExploration4_MC", },
	},
	Tartarus =
	{
		{ Name = "/Music/MusicHadesReset_MC", },
		{ Name = "/Music/MusicHadesReset2_MC", },
		{ Name = "/Music/MusicHadesReset3_MC", },
	},
	Asphodel =
	{
		{ Name = "/Music/MusicAsphodel1_MC", },
		{ Name = "/Music/MusicAsphodel2_MC", },
	},
}

RoomStartMusicEvents =
{
	{
		GameStateRequirements =
		{
			RequiresInRun = true,
			RequiredRunDepth = 2,
		},
		MusicSection = 2,
	},
	{
		GameStateRequirements =
		{
			RequiresInRun = true,
			RequiredRunDepth = 3,
		},
		MusicSection = 3,
	},
	{
		GameStateRequirements =
		{
			RequiresInRun = true,
			RequiredRunDepth = 4,
		},
		PlayBiomeMusic = true,
		MusicSection = 0,
	},
	{
		GameStateRequirements =
		{
			RequiresInRun = true,
			RequiredMusicSection = 0,
			RequiredMusicSectionRoomDuration = 2,
		},
		MusicSection = 1,
	},
	{
		GameStateRequirements =
		{
			RequiresInRun = true,
			RequiredAnyPrevRoom = { "A_MiniBoss01", "C_MiniBoss01", "B_Wrapping01" },
		},
		PlayBiomeMusic = true,
		MusicSection = 0,
	},
}

CombatOverMusicEvents =
{
	{
		GameStateRequirements =
		{
			RequiredRunDepth = 3,
		},
		EndMusic = true,
	},
	{
		GameStateRequirements =
		{
			-- Always
		},
		MusicMutedStems = { "Drums", },
	},
}

AmbienceTracks =
{
	Tartarus =
	{
		{ Name = "/Leftovers/Object Ambiences/EvilLairAmbienceMatchSiteE", ReverbValue = 2.0 },
	},
	Asphodel =
	{
		{ Name = "/Leftovers/Object Ambiences/LavaAmbience_MatchSiteB", ReverbValue = 1.0 },
	},
}

-- **VO: Misc. Global Voice Lines**
GlobalVoiceLines = GlobalVoiceLines or {}
GlobalVoiceLines.ResumePreviousRunLines_Old =
{
	{
		RandomRemaining = true,

		-- Let us continue then our tale from before.
		{ Cue = "/VO/Storyteller_0111", PreLineWait = 0.8 },

		-- Let us sing more then of the champion of the gods.
		{ Cue = "/VO/Storyteller_0112", PreLineWait = 0.8 },
	},
}
GlobalVoiceLines.CombatBeginsVoiceLines =
{
	BreakIfPlayed = true,
	RandomRemaining = true,
	PlayOnceThisRun = true,
	RequiredFalseEncounters = { "DevotionTest", "Boss01", "BossHydra", "EnemyIntroFight01" },
	RequiredEncounterActiveEnemyCapMin = 2,
	CooldownName = "CombatBeginsLinesPlayedRecently",
	CooldownTime = 200,
	ChanceToPlay = 0.33,
	PreLineWait = 2.0,

	-- Stand aside.
	{ Cue = "/VO/ZagreusField_0014" },
	-- Damn you.
	{ Cue = "/VO/ZagreusField_0016" },
	-- You want to die again?
	{ Cue = "/VO/ZagreusField_0018" },
	-- Out of my way.
	{ Cue = "/VO/ZagreusField_0020" },
	-- Come try me.
	{ Cue = "/VO/ZagreusField_0022" },
	-- Stand down, or suffer.
	{ Cue = "/VO/ZagreusField_0024" },
	-- Come on, then.
	{ Cue = "/VO/ZagreusField_0026" },
	-- How do you do.
	{ Cue = "/VO/ZagreusField_0028" },
	-- You again.
	{ Cue = "/VO/ZagreusField_0030", RequiredMinCompletedRuns = 1 },
	-- What now.
	{ Cue = "/VO/ZagreusField_0316" },
	-- Look who.
	{ Cue = "/VO/ZagreusField_0318" },
	-- Hello mates.
	{ Cue = "/VO/ZagreusField_0320" },
	-- Surprise.
	{ Cue = "/VO/ZagreusField_0322" },
	--Come and get it.
	{ Cue = "/VO/ZagreusField_0571" },
	-- You wretches.
	{ Cue = "/VO/ZagreusField_0573" },
	-- What is it now.
	{ Cue = "/VO/ZagreusField_0575" },
	-- Oh hello.
	{ Cue = "/VO/ZagreusField_0577" },
	-- May I help you?
	{ Cue = "/VO/ZagreusField_0579" },
	-- Want to fight?
	{ Cue = "/VO/ZagreusField_0581" },
	-- Do not mess with me right now.
	{ Cue = "/VO/ZagreusField_0583" },
	-- Am I interrupting something?
	{ Cue = "/VO/ZagreusField_0585" },
	-- Now let's be reasonable, no...?
	{ Cue = "/VO/ZagreusField_0587" },
	-- You can't stop me.
	{ Cue = "/VO/ZagreusField_0589" },
	-- Come.
	{ Cue = "/VO/ZagreusField_0591" },
}
GlobalVoiceLines.CombatResolvedVoiceLines =
{
	BreakIfPlayed = true,
	RandomRemaining = true,
	PlayOnceThisRun = true,
	PreLineWait = 1.0,
	RequiredFalseRooms = { "RoomSimple01" },
	ThreadName = "RoomThread",

	-- You should've listened.
	{ Cue = "/VO/ZagreusField_0015", RequiredPlayedThisRoom = { "/VO/ZagreusField_0014" }, },
	-- Don't cross me again.
	{ Cue = "/VO/ZagreusField_0017", RequiredPlayedThisRoom = { "/VO/ZagreusField_0016" }, },
	-- You had it coming.
	{ Cue = "/VO/ZagreusField_0019", RequiredPlayedThisRoom = { "/VO/ZagreusField_0018" }, },
	-- You can't stop me.
	{ Cue = "/VO/ZagreusField_0021", RequiredPlayedThisRoom = { "/VO/ZagreusField_0020" }, },
	-- Stupid fools.
	{ Cue = "/VO/ZagreusField_0023", RequiredPlayedThisRoom = { "/VO/ZagreusField_0022" }, },
	-- You shouldn'tve crossed me.
	{ Cue = "/VO/ZagreusField_0025", RequiredPlayedThisRoom = { "/VO/ZagreusField_0024" }, },
	-- Pathetic.
	{ Cue = "/VO/ZagreusField_0027", RequiredPlayedThisRoom = { "/VO/ZagreusField_0026" }, },
	-- Nice meeting you.
	{ Cue = "/VO/ZagreusField_0029", RequiredPlayedThisRoom = { "/VO/ZagreusField_0028" }, },
	-- Enough.
	{ Cue = "/VO/ZagreusField_0317", RequiredPlayedThisRoom = { "/VO/ZagreusField_0316" }, },
	-- Always a pleasure.
	{ Cue = "/VO/ZagreusField_0319", RequiredPlayedThisRoom = { "/VO/ZagreusField_0318" }, },
	-- Have a nice death.
	{ Cue = "/VO/ZagreusField_0321", RequiredPlayedThisRoom = { "/VO/ZagreusField_0320" }, },
	-- So much for them.
	{ Cue = "/VO/ZagreusField_0323", RequiredPlayedThisRoom = { "/VO/ZagreusField_0322" }, },
	-- So much for them.
	{ Cue = "/VO/ZagreusField_0323", RequiredPlayedThisRoom = { "/VO/ZagreusField_0322" }, },
	-- Satisfied?
	{ Cue = "/VO/ZagreusField_0572", RequiredPlayedThisRoom = { "/VO/ZagreusField_0571" }, },
	-- Suffer in darkness.
	{ Cue = "/VO/ZagreusField_0574", RequiredPlayedThisRoom = { "/VO/ZagreusField_0573" }, },
	-- Will that be all?
	{ Cue = "/VO/ZagreusField_0576", RequiredPlayedThisRoom = { "/VO/ZagreusField_0575" }, },
	-- Good-bye for now.
	{ Cue = "/VO/ZagreusField_0578", RequiredPlayedThisRoom = { "/VO/ZagreusField_0577" }, },
	-- Good riddance.
	{ Cue = "/VO/ZagreusField_0580", RequiredPlayedThisRoom = { "/VO/ZagreusField_0579" }, CooldownName = "SaidGoodRecently", CooldownTime = 40, },
	-- That's settled, then.
	{ Cue = "/VO/ZagreusField_0582", RequiredPlayedThisRoom = { "/VO/ZagreusField_0581" }, },
	-- I warned you.
	{ Cue = "/VO/ZagreusField_0584", RequiredPlayedThisRoom = { "/VO/ZagreusField_0583" }, },
	-- Didn't think so.
	{ Cue = "/VO/ZagreusField_0586", RequiredPlayedThisRoom = { "/VO/ZagreusField_0585" }, },
	-- Was that really necessary?
	{ Cue = "/VO/ZagreusField_0588", RequiredPlayedThisRoom = { "/VO/ZagreusField_0587" }, },
	-- What did I tell you.
	{ Cue = "/VO/ZagreusField_0590", RequiredPlayedThisRoom = { "/VO/ZagreusField_0589" }, },
	-- Simple.
	{ Cue = "/VO/ZagreusField_0592", RequiredPlayedThisRoom = { "/VO/ZagreusField_0591" }, },
}
GlobalVoiceLines.CombatResolvedLowHealthVoiceLines =
{
	BreakIfPlayed = true,
	RandomRemaining = true,
	PlayOnceFromTableThisRun = true,
	ChanceToPlay = 0.33,
	PreLineWait = 1.0,
	RequiredFalseRooms = { "RoomSimple01" },

	-- That was close.
	{ Cue = "/VO/ZagreusField_0652" },
	-- I should keep going.
	{ Cue = "/VO/ZagreusField_0031" },
	-- I should press on.
	{ Cue = "/VO/ZagreusField_0032" },
	-- I should go.
	{ Cue = "/VO/ZagreusField_0033a" },
	-- Nothing left here.
	{ Cue = "/VO/ZagreusField_0034" },
	-- Need to press on.
	{ Cue = "/VO/ZagreusField_0666" },
	-- Took a bite out of me there.
	{ Cue = "/VO/ZagreusField_0667" },
	-- Nearly got me.
	{ Cue = "/VO/ZagreusField_0668" },
	-- Uh that hurt.
	{ Cue = "/VO/ZagreusField_0669" },
	-- Almost had me.
	{ Cue = "/VO/ZagreusField_0670" },
	-- Barely made it.
	{ Cue = "/VO/ZagreusField_0671" },
	-- Barely got through.
	{ Cue = "/VO/ZagreusField_0672" },
	-- Unghh...
	{ Cue = "/VO/ZagreusField_0673" },
}

-- item interaction lines
GlobalVoiceLines.UsedHealDropVoiceLines =
{
	RandomRemaining = true,
	BreakIfPlayed = true,
	PreLineWait = 0.55,
	-- That's better.
	{ Cue = "/VO/ZagreusField_0133", },
	-- Hmm.
	{ Cue = "/VO/ZagreusField_0134", },
	-- Good.
	{ Cue = "/VO/ZagreusField_0135", CooldownName = "SaidGoodRecently", CooldownTime = 40, },
	-- That's a relief.
	{ Cue = "/VO/ZagreusField_0299", },
	-- Much better.
	{ Cue = "/VO/ZagreusField_0300", },
	-- Mmph.
	{ Cue = "/VO/ZagreusField_0302", },
	-- Whew...
	{ Cue = "/VO/ZagreusField_0303", },
	-- Mmm.
	{ Cue = "/VO/ZagreusField_0370", },
	-- Mm-hmm.
	{ Cue = "/VO/ZagreusField_0371", },
	-- Hit the spot.
	{ Cue = "/VO/ZagreusField_0372", },
	-- Yum.
	{ Cue = "/VO/ZagreusField_0373", },
}
GlobalVoiceLines.UsedMoneyDropVoiceLines =
{
	RandomRemaining = true,
	BreakIfPlayed = true,
	PreLineWait = 0.65,
	SuccessiveChanceToPlay = 0.5,

	-- I bet Charon's going to want all this.
	{ Cue = "/VO/ZagreusField_0739", },
	-- Nice.
	{ Cue = "/VO/ZagreusField_0229", },
	-- Excellent.
	{ Cue = "/VO/ZagreusField_0230", },
	-- Good enough.
	{ Cue = "/VO/ZagreusField_0231", },
	-- I'll take it.
	{ Cue = "/VO/ZagreusField_0232", },
	-- I'm rich!
	{ Cue = "/VO/ZagreusField_0659", },
	-- Vast riches.
	{ Cue = "/VO/ZagreusField_0660", },
	-- Coin for Charon.
	{ Cue = "/VO/ZagreusField_0661", },
	-- Should fetch me something.
	{ Cue = "/VO/ZagreusField_0662", },
	-- I'll just take that.
	{ Cue = "/VO/ZagreusField_0663", },
	-- Father won't miss a couple coins.
	{ Cue = "/VO/ZagreusField_0664", },
	-- Shiny.
	{ Cue = "/VO/ZagreusField_0665", },
}
GlobalVoiceLines.PurchasedConsumableVoiceLines =
{
	RandomRemaining = true,
	PreLineWait = 0.45,
	CooldownTime = 30,

	-- Thank you, mate.
	{ Cue = "/VO/ZagreusField_0179" },
	-- Always a pleasure, Charon.
	{ Cue = "/VO/ZagreusField_0180", CooldownName = "MentionedCharon", CooldownTime = 40 },
	-- Don't spend it all in one place, mate.
	{ Cue = "/VO/ZagreusField_0181" },
	-- Pleasure doing business.
	{ Cue = "/VO/ZagreusField_0182" },
	-- Should come in useful.
	{ Cue = "/VO/ZagreusField_0483" },
	-- I could use this.
	{ Cue = "/VO/ZagreusField_0484" },
	-- Cheers, mate.
	{ Cue = "/VO/ZagreusField_0485" },
	-- I'll take it.
	{ Cue = "/VO/ZagreusField_0486" },
	-- Why not.
	{ Cue = "/VO/ZagreusField_0487" },
	-- Here's the fee.
	{ Cue = "/VO/ZagreusField_0488" },
	-- Just what I need.
	{ Cue = "/VO/ZagreusField_0489" },
	-- Should be useful.
	{ Cue = "/VO/ZagreusField_0871" },
	-- I'll pay for that.
	{ Cue = "/VO/ZagreusField_0874" },
	-- Should help keep me going.
	{ Cue = "/VO/ZagreusField_0875" },
	-- I'll take this one.
	{ Cue = "/VO/ZagreusField_0877" },
}
GlobalVoiceLines.PurchasedWellShopItemVoiceLines =
{
	RandomRemaining = true,
	PreLineWait = 0.45,
	CooldownTime = 30,

	-- Should come in useful.
	{ Cue = "/VO/ZagreusField_0483" },
	-- I could use this.
	{ Cue = "/VO/ZagreusField_0484" },
	-- I'll take it.
	{ Cue = "/VO/ZagreusField_0486" },
	-- Why not.
	{ Cue = "/VO/ZagreusField_0487" },
	-- Just what I need.
	{ Cue = "/VO/ZagreusField_0489" },
	-- Should be useful.
	{ Cue = "/VO/ZagreusField_0871" },
	-- I'll just take this one.
	{ Cue = "/VO/ZagreusField_0872" },
	-- Coin goes in, that comes out.
	{ Cue = "/VO/ZagreusField_0873" },
	-- I'll pay for that.
	{ Cue = "/VO/ZagreusField_0874" },
	-- Should help keep me going.
	{ Cue = "/VO/ZagreusField_0875" },
	-- Payment in full.
	{ Cue = "/VO/ZagreusField_0876" },
	-- I'll take this one.
	{ Cue = "/VO/ZagreusField_0877" },
}

GlobalVoiceLines.KillingEnemyVoiceLines =
{
	BreakIfPlayed = true,
	RandomRemaining = true,
	PlayOnceThisRun = true,
	PreLineWait = 0.35,
	ChanceToPlay = 0.085,
	CooldownTime = 50,
	CooldownName = "ZagQuipped",

	-- There.
	{ Cue = "/VO/ZagreusField_0035", },
	-- There!
	{ Cue = "/VO/ZagreusField_0036", },
	-- Hah.
	{ Cue = "/VO/ZagreusField_0037", },
	-- T'heh.
	{ Cue = "/VO/ZagreusField_0038", },
	-- Hmph.
	{ Cue = "/VO/ZagreusField_0039", },
	-- He-heh.
	{ Cue = "/VO/ZagreusField_0040", },
	-- Heh.
	{ Cue = "/VO/ZagreusField_0041", },
	-- Got 'em.
	{ Cue = "/VO/ZagreusField_0042", },
	-- Next.
	{ Cue = "/VO/ZagreusField_0043", },
	-- Next?
	{ Cue = "/VO/ZagreusField_0044", },
	-- Tsch.
	{ Cue = "/VO/ZagreusField_0045", },
	-- Pff.
	{ Cue = "/VO/ZagreusField_0046", },
	-- Idiot.
	{ Cue = "/VO/ZagreusField_0047", },
	-- Easy.
	{ Cue = "/VO/ZagreusField_0048", },
	-- Nice try.
	{ Cue = "/VO/ZagreusField_0049", },
	-- Good night.
	{ Cue = "/VO/ZagreusField_0050", },
	-- You're dead.
	{ Cue = "/VO/ZagreusField_0051", },
	-- See you.
	{ Cue = "/VO/ZagreusField_0052", },
	-- Dead.
	{ Cue = "/VO/ZagreusField_0053", },
	-- Farewell.
	{ Cue = "/VO/ZagreusField_0054", },
	-- Die.
	{ Cue = "/VO/ZagreusField_0304", },
	-- Die!
	{ Cue = "/VO/ZagreusField_0305", },
	-- Out.
	{ Cue = "/VO/ZagreusField_0306", },
	-- Fool.
	{ Cue = "/VO/ZagreusField_0307", },
	-- Useless.
	{ Cue = "/VO/ZagreusField_0308", },
	-- What now!
	{ Cue = "/VO/ZagreusField_0309", },
	-- Like that?
	{ Cue = "/VO/ZagreusField_0310", },
	-- Suffer.
	{ Cue = "/VO/ZagreusField_0311", },
	-- You're mine.
	{ Cue = "/VO/ZagreusField_0312", },
	-- Weak.
	{ Cue = "/VO/ZagreusField_0313", },
	-- Weak!
	{ Cue = "/VO/ZagreusField_0314", },
	-- Wretch.
	{ Cue = "/VO/ZagreusField_0315", },
	-- Got you.
	{ Cue = "/VO/ZagreusField_0593", },
	-- Got you!
	{ Cue = "/VO/ZagreusField_0594", },
	-- Back.
	{ Cue = "/VO/ZagreusField_0595", },
	-- You're dust.
	{ Cue = "/VO/ZagreusField_0596", },
	-- You're gone.
	{ Cue = "/VO/ZagreusField_0597", },
	-- Worthless.
	{ Cue = "/VO/ZagreusField_0598", },
	-- Get out.
	{ Cue = "/VO/ZagreusField_0599", },
	-- Easy.
	{ Cue = "/VO/ZagreusField_0600", },
	-- Who else.
	{ Cue = "/VO/ZagreusField_0601", },
	-- Who else?
	{ Cue = "/VO/ZagreusField_0602", },
	-- What else.
	{ Cue = "/VO/ZagreusField_0603", },
	-- What else?
	{ Cue = "/VO/ZagreusField_0604", },
	-- Well?
	{ Cue = "/VO/ZagreusField_0605", },
	-- Not a chance.
	{ Cue = "/VO/ZagreusField_0606", },
	-- Stay dead.
	{ Cue = "/VO/ZagreusField_0607", },
	-- Stay dead!
	{ Cue = "/VO/ZagreusField_0608", },
	-- Stay dead next time.
	{ Cue = "/VO/ZagreusField_0609", },
	-- Out of my sight.
	{ Cue = "/VO/ZagreusField_0610", },
	-- You're done.
	{ Cue = "/VO/ZagreusField_0611", },
	-- You're done!
	{ Cue = "/VO/ZagreusField_0612", },
	-- Pop.
	{ Cue = "/VO/ZagreusField_0613", },
	-- Don't come back.
	{ Cue = "/VO/ZagreusField_0614", },
	-- And don't come back!
	{ Cue = "/VO/ZagreusField_0615", },
	-- Bye now.
	{ Cue = "/VO/ZagreusField_0616", },
	-- Pest.
	{ Cue = "/VO/ZagreusField_0617", },
	-- Out.
	{ Cue = "/VO/ZagreusField_1000", },
	-- Back.
	{ Cue = "/VO/ZagreusField_1001", },
	-- Burn.
	{ Cue = "/VO/ZagreusField_1002", },
	-- Hah.
	{ Cue = "/VO/ZagreusField_1003", },
	-- Heh!
	{ Cue = "/VO/ZagreusField_1004", },
	-- Hmph.
	{ Cue = "/VO/ZagreusField_1005", },
	-- He-heh.
	{ Cue = "/VO/ZagreusField_1006", },
	-- Hm-hm.
	{ Cue = "/VO/ZagreusField_1007", },
	-- No you don't.
	{ Cue = "/VO/ZagreusField_1008", },
	-- No.
	{ Cue = "/VO/ZagreusField_1009", },
	-- Really?
	{ Cue = "/VO/ZagreusField_1010", },
	-- Rot.
	{ Cue = "/VO/ZagreusField_1011", },
	-- Give it up.
	{ Cue = "/VO/ZagreusField_1012", },
	-- I think not.
	{ Cue = "/VO/ZagreusField_1013", },
	-- Vermin.
	{ Cue = "/VO/ZagreusField_1014", },
	-- Die again.
	-- { Cue = "/VO/ZagreusField_0618", },
}
GlobalVoiceLines.RevengeKillingEnemyVoiceLines =
{
	BreakIfPlayed = true,
	RandomRemaining = true,
	PlayOnceFromTableThisRun = true,
	PreLineWait = 0.45,
	CooldownName = "ZagQuipped",
	CooldownTime = 3,
	RequiredFalseRooms = { "A_Boss01", "B_Boss01", "C_Boss01" },

	-- That's for last time.
	{ Cue = "/VO/ZagreusField_0976", },
	-- That was for last time.
	{ Cue = "/VO/ZagreusField_0977", },
	-- I always come back.
	{ Cue = "/VO/ZagreusField_0978", },
	-- That's what you get.
	{ Cue = "/VO/ZagreusField_0979", },
	-- Payback.
	{ Cue = "/VO/ZagreusField_0980", },
	-- Got you back.
	{ Cue = "/VO/ZagreusField_0981", },
	-- You kill me, I kill you.
	{ Cue = "/VO/ZagreusField_0982", },
	-- Let's call it even.
	{ Cue = "/VO/ZagreusField_0983", },
}

GlobalVoiceLines.SpentMythPointVoiceLines =
{
	RandomRemaining = true,
	BreakIfPlayed = true,
	PreLineWait = 0.75,
	SkipAnim = true,

	-- Time for a change.
	{ Cue = "/VO/ZagreusField_0177" },
	-- My fate is mine.
	{ Cue = "/VO/ZagreusField_0129" },
	-- I won't have it.
	{ Cue = "/VO/ZagreusField_0130" },
	-- I have a better idea.
	{ Cue = "/VO/ZagreusField_0131" },
	-- Whatever, let's try it.
	{ Cue = "/VO/ZagreusHome_0052" },
}
GlobalVoiceLines.MadeMythChoiceVoiceLines =
{
	RandomRemaining = true,
	BreakIfPlayed = true,
	PreLineWait = 0.75,
	SkipAnim = true,

	-- In the name of Hades.
	{ Cue = "/VO/ZagreusField_0176" },
	-- Hear me, on my authority.
	{ Cue = "/VO/ZagreusField_0178" },
	-- Let's try this instead.
	{ Cue = "/VO/ZagreusField_0132" },
}
GlobalVoiceLines.BoonUsedVoiceLines =
{
	RandomRemaining = true,
	BreakIfPlayed = true,
	PreLineWait = 0.15,
	SkipAnim = true,

	-- In the name of Hades.
	{ Cue = "/VO/ZagreusField_0176" },
	-- Hear me, on my authority.
	{ Cue = "/VO/ZagreusField_0178" },
	-- In the name of Hades!
	{ Cue = "/VO/ZagreusExtra_0002" },
	-- In the name of Hades!
	{ Cue = "/VO/ZagreusExtra_0004" },
	-- In the name of Hades!
	{ Cue = "/VO/ZagreusExtra_0006" },
	-- In the name of Hades!
	{ Cue = "/VO/ZagreusExtra_0008" },
	-- Olympus! I accept this message!
	{ Cue = "/VO/ZagreusExtra_0003" },
	-- Olympus! I accept this message!
	{ Cue = "/VO/ZagreusExtra_0005" },
	-- Olympus! I accept this message!
	{ Cue = "/VO/ZagreusExtra_0007" },
	-- Olympus! I accept this message!
	{ Cue = "/VO/ZagreusExtra_0009" },
	-- In the name of Hades!
	{ Cue = "/VO/ZagreusField_0984" },
	-- In the name of Hades.
	{ Cue = "/VO/ZagreusField_0985" },
	-- In the name of Hades...!
	{ Cue = "/VO/ZagreusField_0986" },
	-- Olympus! I accept this message!
	{ Cue = "/VO/ZagreusField_0987" },
	-- Olympus, I accept this message.
	{ Cue = "/VO/ZagreusField_0988" },
	-- Olympus? I accept this message...!
	{ Cue = "/VO/ZagreusField_0989" },
}
-- Lieutenant / Devotion Scripts
GlobalVoiceLines.DevotionChoicePresentedVoiceLines =
{
	BreakIfPlayed = true,
	RandomRemaining = true,
	PreLineWait = 0.65,

	-- Looks like I've a choice to make.
	{ Cue = "/VO/ZagreusField_0160", },
	-- The gods want me to pick a favorite?
	{ Cue = "/VO/ZagreusField_0161", },
	-- The gods want me to choose.
	{ Cue = "/VO/ZagreusField_0162", },
	-- Time to pick sides.
	{ Cue = "/VO/ZagreusField_0336", },
	-- They're making me choose.
	{ Cue = "/VO/ZagreusField_0337", },
	-- One of them's going to be mad.
	{ Cue = "/VO/ZagreusField_0338", },
	-- One of them's not going to like this.
	{ Cue = "/VO/ZagreusField_0339", },
	-- Whose favor to choose?
	{ Cue = "/VO/ZagreusField_0401", },
	-- One god or the other...
	{ Cue = "/VO/ZagreusField_0402", },
	-- I have to pick a side.
	{ Cue = "/VO/ZagreusField_0403", },
	-- Whichever god I don't pick won't be pleased.
	{ Cue = "/VO/ZagreusField_0404", },
}
GlobalVoiceLines.ForkingPathVoiceLines =
{
	RequiredMinOfferedRewardTypes = 2,
	{
		BreakIfPlayed = true,
		PlayOnce = true,
		RequiredKillEnemiesNotFound = true,

		-- Each exit has its own reward.
		{ Cue = "/VO/ZagreusField_0366" },
	},
	{
		RandomRemaining = true,
		BreakIfPlayed = true,
		RequiredKillEnemiesNotFound = true,
		ChanceToPlay = 0.25,
		RequiredPlayed = "/VO/ZagreusField_0366",

		-- Let me see...
		{ Cue = "/VO/ZagreusField_0100",  },
		-- Where now...?
		{ Cue = "/VO/ZagreusField_0101a" },
		-- Where now...
		{ Cue = "/VO/ZagreusField_0101b" },
		-- Which way...
		{ Cue = "/VO/ZagreusField_0102" },
		-- Now what...
		{ Cue = "/VO/ZagreusField_0367" },
		-- Where to...
		{ Cue = "/VO/ZagreusField_0368" },
		-- Which path...
		{ Cue = "/VO/ZagreusField_0369" },
	},
}
GlobalVoiceLines.BreakingStuffVoiceLines =
{
	{
		RandomRemaining = true,
		BreakIfPlayed = true,
		PreLineWait = 0.85,
		CooldownTime = 8,
		RequiredRoom = "RoomOpening",
		RequiredKillEnemiesNotFound = true,
		SuccessiveChanceToPlay = 0.5,

		-- Whoops.
		{ Cue = "/VO/ZagreusHome_0090" },
		-- How'd that happen?
		{ Cue = "/VO/ZagreusField_0947", RequiredPlayed = { "/VO/ZagreusHome_0090" } },
		-- Fixed that for you.
		{ Cue = "/VO/ZagreusField_0948", RequiredPlayed = { "/VO/ZagreusHome_0090" } },
		-- How careless of me.
		{ Cue = "/VO/ZagreusField_0949", RequiredPlayed = { "/VO/ZagreusHome_0090" } },
		-- Who keeps fixing that?
		{ Cue = "/VO/ZagreusField_0950", RequiredPlayed = { "/VO/ZagreusHome_0090" } },
		-- Whoops!
		-- { Cue = "/VO/ZagreusHome_0091" },
		-- Erm sorry...!
		-- { Cue = "/VO/ZagreusHome_0092" },
		-- Oh must've slipped.
		-- { Cue = "/VO/ZagreusHome_0093" },
	},
}
GlobalVoiceLines.SkellyKilledVoiceLines =
{
	PreLineWait = 1.3,
	UsePlayerSource = true,
	PlayOnce = true,

	-- Whoops!
	{ Cue = "/VO/ZagreusHome_0091" },
}
GlobalVoiceLines.ShadeKilledVoiceLines =
{
	RandomRemaining = true,
	BreakIfPlayed = true,
	PreLineWait = 0.35,
	CooldownTime = 10,
	PlayOnceFromTableThisRun = true,
	RequiresInRun = true,
	RequiredFalseRooms = { "A_Story01" },

	-- Go away.
	{ Cue = "/VO/ZagreusHome_0094" },
	-- Out of my way.
	{ Cue = "/VO/ZagreusHome_0095" },
	-- Shoo already.
	{ Cue = "/VO/ZagreusHome_0096", RequiredMinCompletedRuns = 2 },
	-- Out of my sight.
	{ Cue = "/VO/ZagreusHome_0097" },
	-- Piss off.
	{ Cue = "/VO/ZagreusHome_0098" },
	-- Get out.
	{ Cue = "/VO/ZagreusField_1049" },
	-- Out!
	{ Cue = "/VO/ZagreusField_1050" },
	-- Go sulk someplace else.
	{ Cue = "/VO/ZagreusField_1051" },
	-- Get out of here.
	{ Cue = "/VO/ZagreusField_1052" },
	-- Disappear.
	{ Cue = "/VO/ZagreusField_1053" },
	-- Shoo.
	{ Cue = "/VO/ZagreusField_1054" },
	-- Shoo!
	{ Cue = "/VO/ZagreusField_1055" },
	-- Wretches.
	{ Cue = "/VO/ZagreusField_1056" },
	-- You're in my way.
	{ Cue = "/VO/ZagreusField_1057" },
}
GlobalVoiceLines.BreakableDestroyedVoiceLines =
{
	{
		RandomRemaining = true,
		BreakIfPlayed = true,
		PreLineWait = 0.35,
		CooldownTime = 20,
		RequiresInRun = true,
		RequiredUnitAlive = "NPC_Charon_01",

		-- Don't mind me, Charon.
		{ Cue = "/VO/ZagreusField_0884", CooldownName = "MentionedCharon", CooldownTime = 40 },
		-- Just tidying up a bit.
		{ Cue = "/VO/ZagreusField_0885" },
		-- Must have slipped.
		{ Cue = "/VO/ZagreusField_0886" },
	},
	{
		ObjectType = "NPC_Sisyphus_01",
		RequiredUnitAlive = "NPC_Sisyphus_01",
		RandomRemaining = true,
		BreakIfPlayed = true,
		PreLineWait = 0.25,
		PlayFromTarget = true,
		CooldownTime = 7,

		-- Erm, Prince...?
		{ Cue = "/VO/Sisyphus_0088" },
	},
}
GlobalVoiceLines.BreakableHighValueDestroyedVoiceLines =
{
	RandomRemaining = true,
	BreakIfPlayed = true,
	PreLineWait = 1.25,
	CooldownTime = 20,
	RequiredKillEnemiesNotFound = true,

	-- I'm rich!
	{ Cue = "/VO/ZagreusField_0659", },
	-- Shiny.
	{ Cue = "/VO/ZagreusField_0665", },
	-- That's a lot of coin.
	{ Cue = "/VO/ZagreusField_0941", },
	-- Look at all that coin.
	{ Cue = "/VO/ZagreusField_0942", },
	-- Hey, money!
	{ Cue = "/VO/ZagreusField_0943", },
	-- Lucky find!
	{ Cue = "/VO/ZagreusField_0944", },
	-- Hello, coin!
	{ Cue = "/VO/ZagreusField_0945", },
	-- Lots of coin there.
	{ Cue = "/VO/ZagreusField_0946", },
}
GlobalVoiceLines.SurvivalAboutToStartVoiceLines =
{
	RandomRemaining = true,
	BreakIfPlayed = true,
	PreLineWait = 1.0,
	PlayOnceFromTableThisRun = true,

	-- Oh, no.
	{ Cue = "/VO/ZagreusField_0962" },
	-- Uh oh...
	{ Cue = "/VO/ZagreusField_0159", RequiredPlayed = { "/VO/ZagreusField_0962" } },
	-- Here we go again.
	{ Cue = "/VO/ZagreusField_0959", RequiredPlayed = { "/VO/ZagreusField_0962" } },
	-- Blood and darkness...
	{ Cue = "/VO/ZagreusField_0960", RequiredPlayed = { "/VO/ZagreusField_0962" } },
	-- What is it now.
	{ Cue = "/VO/ZagreusField_0961", RequiredPlayed = { "/VO/ZagreusField_0962" } },
	-- Oh, gods.
	{ Cue = "/VO/ZagreusField_0963", RequiredPlayed = { "/VO/ZagreusField_0962" } },
	-- What...
	{ Cue = "/VO/ZagreusField_0964", RequiredPlayed = { "/VO/ZagreusField_0962" } },
}
GlobalVoiceLines.SurvivalStartVoiceLines =
{
	RandomRemaining = true,
	BreakIfPlayed = true,
	PreLineWait = 1.85,
	PlayOnceFromTableThisRun = true,

	-- I'm trapped...!
	{ Cue = "/VO/ZagreusField_0185" },
	-- Then, here we go...
	{ Cue = "/VO/ZagreusField_0186" },
	-- Think you got me, do you?
	{ Cue = "/VO/ZagreusField_0187" },
	-- Come on, then.
	{ Cue = "/VO/ZagreusField_0114", },
	-- Whoops.
	{ Cue = "/VO/ZagreusField_0545", },
	-- I'm in for it.
	{ Cue = "/VO/ZagreusField_0546", },
	-- Found me, huh?
	{ Cue = "/VO/ZagreusField_0547", },
	-- Got their attention.
	{ Cue = "/VO/ZagreusField_0548", },
	-- OK.
	{ Cue = "/VO/ZagreusField_0549", },
	-- Father.
	{ Cue = "/VO/ZagreusField_0550", },
	-- Father...!
	{ Cue = "/VO/ZagreusField_0551", },
	-- Made them mad.
	{ Cue = "/VO/ZagreusField_0552", },
	-- Surrounded...!
	{ Cue = "/VO/ZagreusField_0397", },
	-- Caught out...!
	{ Cue = "/VO/ZagreusField_0398", },
	-- Caught me...!
	{ Cue = "/VO/ZagreusField_0399", },
	-- Damn it...!
	{ Cue = "/VO/ZagreusField_0400", RequiredMaxHealthFraction = 0.5, },
}
GlobalVoiceLines.SurvivalExpiringVoiceLines =
{
	RandomRemaining = true,
	BreakIfPlayed = true,
	PreLineWait = 0.55,

	-- Almost there...
	{ Cue = "/VO/ZagreusField_0188" },
	-- Few more moments...
	{ Cue = "/VO/ZagreusField_0189" },
	-- Got to hold on...
	{ Cue = "/VO/ZagreusField_0190" },
	-- Almost...!
	{ Cue = "/VO/ZagreusField_0553" },
	-- Just a bit longer...!
	{ Cue = "/VO/ZagreusField_0554" },
	-- So close...!
	{ Cue = "/VO/ZagreusField_0555" },
	-- Nearly made it...!
	{ Cue = "/VO/ZagreusField_0556" },
}
GlobalVoiceLines.SurvivalResolvedVoiceLines =
{
	RandomRemaining = true,
	BreakIfPlayed = true,
	PreLineWait = 3.65,

	-- Well that's better!
	{ Cue = "/VO/ZagreusField_0191" },
	-- There we are.
	{ Cue = "/VO/ZagreusField_0192" },
	-- Peace and quiet.
	{ Cue = "/VO/ZagreusField_0193" },
	-- Finally.
	{ Cue = "/VO/ZagreusField_0220" },
	-- That's that.
	{ Cue = "/VO/ZagreusField_0221" },
	-- There we go.
	{ Cue = "/VO/ZagreusField_0224" },
	-- Now to collect.
	{ Cue = "/VO/ZagreusField_0222", },
	-- There.
	{ Cue = "/VO/ZagreusField_0226", },
}
GlobalVoiceLines.RecordRunDepthVoiceLines =
{
	RandomRemaining = true,
	BreakIfPlayed = true,
	PlayOnceFromTableThisRun = true,
	RequiredMinCompletedRuns = 1,
	PreLineWait = 0.35,
	RequiredFalseRoomSet = "Secrets",
	RequiredFalseRooms = { "A_PreBoss01", "A_Boss01", "B_Intro", "B_PreBoss01", "B_Boss01", "C_Intro", "C_PreBoss01", "C_Boss01" },

	-- Farthest I've come.
	{ Cue = "/VO/ZagreusField_0183" },
	-- Never gone this far.
	{ Cue = "/VO/ZagreusField_0184" },
	-- Don't think I've gone this far.
	{ Cue = "/VO/ZagreusField_0331" },
	-- This the farthest I've come?
	{ Cue = "/VO/ZagreusField_0332" },
	-- Made it this far.
	{ Cue = "/VO/ZagreusField_0333" },
	-- Long way from home.
	{ Cue = "/VO/ZagreusField_0334" },
	-- Never been this far.
	{ Cue = "/VO/ZagreusField_0335" },
}
GlobalVoiceLines.EnteredReprieveRoomVoiceLines =
{
	RandomRemaining = true,
	BreakIfPlayed = true,
	PreLineWait = 2.65,

	-- Peace and quiet.
	{ Cue = "/VO/ZagreusField_0193" },
	-- Looks clear.
	{ Cue = "/VO/ZagreusField_0764" },
	-- Anyone there...?
	{ Cue = "/VO/ZagreusField_0765" },
	-- A fountain chamber.
	{ Cue = "/VO/ZagreusField_0766" },
	-- The Fates are being kind I guess
	{ Cue = "/VO/ZagreusField_0767" },
	-- Guess I get a break.
	{ Cue = "/VO/ZagreusField_0768" },
	-- A welcome sight.
	{ Cue = "/VO/ZagreusField_0769" },
	-- Clear for now.
	{ Cue = "/VO/ZagreusField_0770" },
	-- Whew.
	{ Cue = "/VO/ZagreusField_0771" },
}
GlobalVoiceLines.ExitedAsphodelRoomVoiceLines =
{
	RandomRemaining = true,
	BreakIfPlayed = true,
	PreLineWait = 0.35,
	ChanceToPlay = 0.5,

	-- Let's get out of here.
	{ Cue = "/VO/ZagreusField_0892" },
	-- On to the next one.
	{ Cue = "/VO/ZagreusField_0893" },
	-- All aboard.
	{ Cue = "/VO/ZagreusField_0894" },
	-- Onward.
	{ Cue = "/VO/ZagreusField_0895" },
	-- Course is set.
	{ Cue = "/VO/ZagreusField_0896" },
	-- Get me out of here.
	{ Cue = "/VO/ZagreusField_0897" },
	-- Next island.
	{ Cue = "/VO/ZagreusField_0898" },
}
GlobalVoiceLines.ChallengeSwitchOpenedVoiceLines =
{
	RandomRemaining = true,
	BreakIfPlayed = true,
	PreLineWait = 0.45,

	-- Very nice.
	{ Cue = "/VO/ZagreusField_0228", },
	-- Nice.
	{ Cue = "/VO/ZagreusField_0229", },
	-- Excellent.
	{ Cue = "/VO/ZagreusField_0230", },
	-- Good enough.
	{ Cue = "/VO/ZagreusField_0231", },
	-- I'll take it.
	{ Cue = "/VO/ZagreusField_0232", },
	-- All mine.
	{ Cue = "/VO/ZagreusField_0233", },
	-- Thank you Father.
	{ Cue = "/VO/ZagreusField_0234", },
	-- I'll just help myself.
	{ Cue = "/VO/ZagreusField_0235", },
	-- Cheers.
	{ Cue = "/VO/ZagreusField_0236", },
}

GlobalVoiceLines.CurseTestVoiceLines =
{
	{
		BreakIfPlayed = true,
		RandomRemaining = true,
		CooldownTime = 2.0,
		PreLineWait = 0.15,

		-- You asked for this!
		{ Cue = "/VO/ZagreusField_0093", RequiredKillEnemiesFound = true, },
		-- You had your chance!
		{ Cue = "/VO/ZagreusField_0094", RequiredKillEnemiesFound = true, },
		-- Enough of this crap!
		{ Cue = "/VO/ZagreusField_0095", RequiredKillEnemiesFound = true, },
		-- All right that's it!
		{ Cue = "/VO/ZagreusField_0096", RequiredKillEnemiesFound = true, },
		-- That does it!
		{ Cue = "/VO/ZagreusField_0097", RequiredKillEnemiesFound = true, },
		-- Get out of my WAY!
		{ Cue = "/VO/ZagreusField_0098a", RequiredKillEnemiesFound = true, RequiredMinCompletedRuns = 1, },
		-- You know who you're dealing with?
		{ Cue = "/VO/ZagreusField_0099b", RequiredKillEnemiesFound = true, RequiredMinCompletedRuns = 1, },

		-- I should keep going.
		{ Cue = "/VO/ZagreusField_0031", RequiredKillEnemiesNotFound = true, RequiresNotInRun = true, },
		-- I should press on.
		{ Cue = "/VO/ZagreusField_0032", RequiredKillEnemiesNotFound = true, RequiresNotInRun = true, },
		-- I should go.
		{ Cue = "/VO/ZagreusField_0033a", RequiredKillEnemiesNotFound = true, RequiresNotInRun = true, },
		-- Nothing left here.
		{ Cue = "/VO/ZagreusField_0034", RequiredKillEnemiesNotFound = true, RequiresNotInRun = true, },

		-- Go away.
		{ Cue = "/VO/ZagreusHome_0094", RequiresInRun = true, },
		-- Out of my way.
		{ Cue = "/VO/ZagreusHome_0095", RequiresInRun = true, },
		-- Shoo already.
		{ Cue = "/VO/ZagreusHome_0096", RequiresInRun = true, },
		-- Out of my sight.
		{ Cue = "/VO/ZagreusHome_0097", RequiresInRun = true, },
		-- Piss off.
		{ Cue = "/VO/ZagreusHome_0098", RequiresInRun = true, },

	},
}

GlobalVoiceLines.WrathTestVoiceLines =
{
	{
		BreakIfPlayed = true,
		RandomRemaining = true,
		CooldownTime = 2.0,
		PreLineWait = 0,

		-- You asked for this!
		{ Cue = "/VO/ZagreusField_0093", RequiredKillEnemiesFound = true, },
		-- You had your chance!
		{ Cue = "/VO/ZagreusField_0094", RequiredKillEnemiesFound = true, },
		-- Enough of this crap!
		{ Cue = "/VO/ZagreusField_0095", RequiredKillEnemiesFound = true, },
		-- All right that's it!
		{ Cue = "/VO/ZagreusField_0096", RequiredKillEnemiesFound = true, },
		-- That does it!
		{ Cue = "/VO/ZagreusField_0097", RequiredKillEnemiesFound = true, },
		-- Get out of my WAY!
		{ Cue = "/VO/ZagreusField_0098a", RequiredKillEnemiesFound = true, },
		-- You know who you're dealing with?
		{ Cue = "/VO/ZagreusField_0099b", RequiredKillEnemiesFound = true, },
	},
}

GlobalVoiceLines.MiniBossEncounterStartVoiceLines =
{
	BreakIfPlayed = true,
	RandomRemaining = true,
	PreLineWait = 2.5,
	SuccessiveChanceToPlayAll = 0.75,

	-- Uh oh...
	{ Cue = "/VO/ZagreusField_0159", PreLineWait = 1.25, },
	-- Hey, lads.
	{ Cue = "/VO/ZagreusField_0645", RequiredPlayed = { "/VO/ZagreusField_0159" } },
	-- Let's go, lads.
	{ Cue = "/VO/ZagreusField_0646", RequiredPlayed = { "/VO/ZagreusField_0159" } },
	-- Ready, lads?
	{ Cue = "/VO/ZagreusField_0647", RequiredPlayed = { "/VO/ZagreusField_0159" } },
	-- You lads again huh.
	{ Cue = "/VO/ZagreusField_0648", RequiredPlayed = { "/VO/ZagreusField_0159" } },
	-- You and me.
	{ Cue = "/VO/ZagreusField_0649", RequiredPlayed = { "/VO/ZagreusField_0159" } },
	-- Oh this place.
	{ Cue = "/VO/ZagreusField_0650", PreLineWait = 1.0, RequiredPlayed = { "/VO/ZagreusField_0159" } },
}

GlobalVoiceLines.FoundShopVoiceLines =
{
	-- Think I hear the river.
	{ Cue = "/VO/ZagreusField_0482", PreLineWait = 1.6, PlayOnce = true, BreakIfPlayed = true, RequiredRoom = "A_Shop01" },
	{
		BreakIfPlayed = true,
		RandomRemaining = true,
		PreLineWait = 2.2,
		SuccessiveChanceToPlay = 0.5,

		-- Something's here.
		{ Cue = "/VO/ZagreusField_0126" },
		-- Better stock up.
		{ Cue = "/VO/ZagreusField_0256" },
		-- Must be something I can use.
		{ Cue = "/VO/ZagreusField_0257" },
		-- Charon must be nearby.
		{ Cue = "/VO/ZagreusField_0903" },
		-- I'm at the docks.
		{ Cue = "/VO/ZagreusField_0904" },
		-- Let's see what's up for sale.
		{ Cue = "/VO/ZagreusField_0905" },
		-- Sounds like Charon's breathing up ahead.
		{ Cue = "/VO/ZagreusField_0481", PreLineWait = 1.6, RequiredRoom = "A_Shop01", CooldownName = "MentionedCharon", CooldownTime = 40 },
	},
}

GlobalVoiceLines.CosmeticUnlockedVoiceLines =
{
	BreakIfPlayed = true,
	RandomRemaining = true,
	PreLineWait = 0.65,

	-- Some new decor.
	{ Cue = "/VO/ZagreusHome_0306" },
	-- Should liven things a bit.
	{ Cue = "/VO/ZagreusHome_0307" },
	-- I'll just set that there.
	{ Cue = "/VO/ZagreusHome_0308" },
	-- Looks good I guess.
	{ Cue = "/VO/ZagreusHome_0309" },
}

-- Global Hades Lines
GlobalVoiceLines.HadesDeathTauntVoiceLines =
{
	RandomRemaining = true,
	BreakIfPlayed = true,
	PreLineWait = 1.95,
	NoTarget = true,

	-- What did I tell you?
	{ Cue = "/VO/Hades_0259" },
	-- What did I tell you.
	{ Cue = "/VO/Hades_0260" },
	-- What did you expect?
	{ Cue = "/VO/Hades_0261" },
	-- What did you expect.
	{ Cue = "/VO/Hades_0262" },
	-- Surely you could have avoided that.
	{ Cue = "/VO/Hades_0263" },
	-- That was inevitable.
	{ Cue = "/VO/Hades_0264" },
	-- I'll see you back at home.
	{ Cue = "/VO/Hades_0265" },
	-- You are a weakling, boy.
	{ Cue = "/VO/Hades_0266" },
	-- Was that truly your best?
	{ Cue = "/VO/Hades_0267" },
	-- Die, like a mere mortal.
	{ Cue = "/VO/Hades_0268" },
	-- Oh, that was it?
	{ Cue = "/VO/Hades_0269" },
	-- <Laughter>
	{ Cue = "/VO/Hades_0270" },
	-- <Laughter>
	{ Cue = "/VO/Hades_0271" },
	-- <Laughter>
	{ Cue = "/VO/Hades_0272" },
}

GlobalVoiceLines.HadesPostBossVoiceLines =
{
	RandomRemaining = true,
	BreakIfPlayed = true,
	PreLineWait = 1.35,
	NoTarget = true,

	-- You wouldn't dare.
	{ Cue = "/VO/Intercom_0273", RequiredPlayed = { "/VO/Intercom_0274" }, },
	-- How did you... grrr.
	{ Cue = "/VO/Intercom_0274" },
	-- Go on and try.
	{ Cue = "/VO/Intercom_0275", RequiredPlayed = { "/VO/Intercom_0274" }, },
	-- You're going nowhere, boy.
	{ Cue = "/VO/Intercom_0276", RequiredPlayed = { "/VO/Intercom_0274" }, },
	-- You won't be anything at all.
	{ Cue = "/VO/Intercom_0277", RequiredPlayed = { "/VO/Intercom_0274" }, },
	-- Megaera failed again?
	{ Cue = "/VO/Intercom_0278", RequiredRoom = "A_PostBoss01", RequiredRoomLastRun = "A_PostBoss01", RequiredPlayed = { "/VO/Intercom_0274" }, },
	-- You're not permitted to leave Tartarus...!
	{ Cue = "/VO/Intercom_0278", RequiredRoom = "A_PostBoss01", RequiredPlayed = { "/VO/Intercom_0274" }, },
	-- It seems the Fury failed to do her job.
	{ Cue = "/VO/Intercom_0279", RequiredRoom = "A_PostBoss01", RequiredPlayed = { "/VO/Intercom_0274" }, },
}