HeroData =
{
	DefaultHero =
	{
		DefaultWeapon = "SwordWeapon",
		MaxHealthMultiplier = 1,
		StaminaRecoveryTime = 1.8,
		UnusedWeaponThreshold = 3,
		FullSuperBonus = 1,
		DashManeuverTimeThreshold = 0.4,
		SuperDuration = 0.5,
		SuperActive = false,
		SuperDamageDealtMultiplier = 0.004,
		SuperDamageTakenMultiplier = 20,
		ExMoveThreshold = 50,
		RallyHealth =
		{
			HitsDrainRallyHealthMultiplier = 0.5,	-- Whether getting hit changes the amount of rally health already stored. 0 = completely zero it out, 1 = keep all rally health.
			ConversionPercent = 0.0,		-- Percent of taken damage that can be rallied back from
			DamageDealtHeal = 0.10,			-- Lifesteal amount
			MaxRallyHealthPerHit = 2,		 -- Absolute Heal per Hit
			RallyDecayHold = 0.04,				-- Seconds rally health does not decay after a hit
			RallyDecayRateSeconds = 1.3,		-- How long after a hit rally health lasts
			Store = 0,						-- Data variable
			State = "Idle",					-- Data variable
		},
		GuaranteedCrit = {},
		GuaranteedCritWeapons = {},
		InvulnerableFrameThreshold = 9,
		InvulnerableFrameDuration = 0.15,
		FreezeTimeReductionPerInput = 0.75,

		TargetMetaRewardsRatio = 0.45,
		TargetMetaRewardsAdjustSpeed = 2.0,

		MetaPointRoomThreshold = 5,
		MetaPointRoomScalar = 3,

		MetaPointsPerDepth = 1.5,
		MetaPointsByRunDepthTable =
		{
			-- Tartarus
			10, 10, 10, 10, 10, 10, 10, 10, 10, 10, 10, 10,
			-- Asphodel
			10, 10, 10, 10, 10, 10, 10, 10, 10, 10, 10, 10,
			-- Elysium
			10, 10, 10, 10, 10, 10, 10, 10, 10, 10, 10, 10,
		},
		MetaPointsDefault = 15,
		RoomRewardMoney = 75,

		SecretDoorCostBase = 8,
		SecretDoorCostDepthScalar = 0.5,

		LeaveRoomAmmoMangetismSpeed = 2000,

		DamagedSound = "/VO/ZagreusEmotes/EmoteHurt",
		ChokingSound = "/VO/ZagreusEmotes/EmoteChoking",

		FinalHitSlowParamters =
		{
			{ ScreenPreWait = 0.01, Fraction = 0.00001, LerpTime = 0 },
			--{ ScreenPreWait = 0.80, Fraction = 0.30, LerpTime = 0 },
			{ ScreenPreWait = 0.6, Fraction = 1.0, LerpTime = 0.1 },
		},

		HeroHitRumbleParameters =
		{
			{ ScreenPreWait = 0.0, LeftFraction = 0.2, Duration = 0.2 },
		},

		HeroMajorHitRumbleParameters =
		{
			{ ScreenPreWait = 0.0, RightFraction = 0.4, Duration = 0.35 },
		},

		HeroFinalHitRumbleParameters =
		{
			{ ScreenPreWait = 0.02, RightFraction = 0.4, Duration = 0.6 },
			{ ScreenPreWait = 0.85, RightFraction = 0.4, Duration = 0.5 },
			{ ScreenPreWait = 2.45, LeftFraction = 0.4, Duration = 0.5 },
		},

		EnemyMoneyDropBaseValue = 1.0,

		Weapons =
		{
			RushWeapon = true,
			--ShoutWeapon = true,
			RangedWeapon = true,
		},

		BoonData =
		{
			ForceCommon = false,
			RareChance = 0.10,
			EpicChance = 0.05,
			LegendaryChance = 0.35,
		},
		StackData =
		{
			ForceCommon = true,
		},
		WeaponData =
		{
			ForceCommon = true,
		},
		RushWeaponMaxRange = 400,

		AttachedAnimationName = "LaurelCindersSpawner",
		AttachedLightName = "LightCharacterEllipse01",
		AttachedLightScale = 1.2,
		AttachedLightColor = { 232, 131, 0, 255 },
		LowHealthVoiceLineThreshold = 0.35,
		LowHealthVoiceLines =
		{
			BreakIfPlayed = true,
			RandomRemaining = true,
			PlayOnceFromTableThisRun = true,
			PreLineWait = 0.35,

			-- I'm hurt.
			-- { Cue = "/VO/ZagreusField_0055", },
			-- Ungh got me.
			-- { Cue = "/VO/ZagreusField_0058", },
			-- My spirit's fading.
			-- { Cue = "/VO/ZagreusField_0065", },
			-- Not dead yet!
			-- { Cue = "/VO/ZagreusField_0294", },
			-- No no no!
			{ Cue = "/VO/ZagreusField_0293", },
			-- Got me good.
			{ Cue = "/VO/ZagreusField_0056b", },
			-- Damn this smarts.
			{ Cue = "/VO/ZagreusField_0057b", },
			-- Can't take much more.
			{ Cue = "/VO/ZagreusField_0059", },
			-- Ungh, damn it.
			{ Cue = "/VO/ZagreusField_0060", },
			-- OK that hurt.
			{ Cue = "/VO/ZagreusField_0061", },
			-- Oh this isn't good.
			{ Cue = "/VO/ZagreusField_0062", },
			-- Am I dead or what?
			{ Cue = "/VO/ZagreusField_0064", },
			-- I'm fading!
			{ Cue = "/VO/ZagreusField_0289", },
			-- Not good!
			{ Cue = "/VO/ZagreusField_0291", },
			-- Dah...!
			{ Cue = "/VO/ZagreusField_0620", },
			-- Augh, ow.
			{ Cue = "/VO/ZagreusField_0621", },
			-- Why you...
			{ Cue = "/VO/ZagreusField_0622", },
			-- Not again.
			{ Cue = "/VO/ZagreusField_0623", RequiredMinCompletedRuns = 1 },
			-- Not good.
			{ Cue = "/VO/ZagreusField_0624", },
			-- Ow...
			{ Cue = "/VO/ZagreusField_0625", },
			-- Can't keep this up.
			{ Cue = "/VO/ZagreusField_0626", },
			-- Got to hang on.
			{ Cue = "/VO/ZagreusField_0627", },
			-- Ungh, no.
			{ Cue = "/VO/ZagreusField_0628", },
			-- Damn you.
			{ Cue = "/VO/ZagreusField_0629", },
			-- Left myself open.
			{ Cue = "/VO/ZagreusField_0630", },
		},
	},
}

HeroVoiceLines =
{
	NotReadyVoiceLines =
	{
		BreakIfPlayed = true,
		RandomRemaining = true,
		PreLineWait = 0.15,
		CooldownTime = 5,

		-- I'm out.
		{ Cue = "/VO/ZagreusField_0081", RequiredKillEnemiesNotFound = true, },
		-- I can't.
		{ Cue = "/VO/ZagreusField_0083", RequiredKillEnemiesNotFound = true, },
		-- I'm empty.
		{ Cue = "/VO/ZagreusField_0085", RequiredKillEnemiesNotFound = true, },
		-- Can't do that.
		{ Cue = "/VO/ZagreusField_0087", RequiredKillEnemiesNotFound = true, },
		-- Not now.
		{ Cue = "/VO/ZagreusField_0089", RequiredKillEnemiesNotFound = true, },
		-- Not yet.
		{ Cue = "/VO/ZagreusField_0238", RequiredKillEnemiesNotFound = true, },

		-- I'm out!
		{ Cue = "/VO/ZagreusField_0082", RequiredKillEnemiesFound = true, },
		-- I can't!
		{ Cue = "/VO/ZagreusField_0084", RequiredKillEnemiesFound = true, },
		-- I'm empty!
		{ Cue = "/VO/ZagreusField_0086", RequiredKillEnemiesFound = true, },
		-- Can't do that!
		{ Cue = "/VO/ZagreusField_0088", RequiredKillEnemiesFound = true, },
		-- Not now!
		{ Cue = "/VO/ZagreusField_0090", RequiredKillEnemiesFound = true, },
		-- Not yet!
		{ Cue = "/VO/ZagreusField_0239", RequiredKillEnemiesFound = true, },
	},

	InteractionBlockedVoiceLines =
	{
		{
			BreakIfPlayed = true,
			RandomRemaining = true,
			PreLineWait = 0.25,
			CooldownTime = 5,
			CooldownName = "InteractBlockedRecently",
			RequiredFalseRooms = { "A_Reprieve01", "A_PostBoss01", "B_PostBoss01", "C_PostBoss01" },
			RequiredMaxHealthFraction = 0.3,
			RequiredKillEnemiesNotFound = true,

			-- Are you serious?
			{ Cue = "/VO/ZagreusField_1058" },
			-- This can't be happening.
			{ Cue = "/VO/ZagreusField_1059" },
			-- Oh great.
			{ Cue = "/VO/ZagreusField_1060" },
			-- This is perfect.
			{ Cue = "/VO/ZagreusField_1061" },
			-- Wonderful.
			{ Cue = "/VO/ZagreusField_1062" },
			-- That's unfortunate.
			{ Cue = "/VO/ZagreusField_1063" },
			-- I am not amused.
			{ Cue = "/VO/ZagreusField_1064" },
			-- What, seriously?
			{ Cue = "/VO/ZagreusField_1065" },
			-- Oh come on.
			{ Cue = "/VO/ZagreusField_1066" },
			-- Ah really?
			{ Cue = "/VO/ZagreusField_1067" },
		},
		{
			BreakIfPlayed = true,
			RandomRemaining = true,
			PreLineWait = 0.25,
			CooldownTime = 5,
			CooldownName = "InteractBlockedRecently",

			-- I can't.
			{ Cue = "/VO/ZagreusField_0390", RequiredKillEnemiesNotFound = true, },
			-- Can't do that.
			{ Cue = "/VO/ZagreusField_0391", RequiredKillEnemiesNotFound = true, },
			-- It's no use.
			{ Cue = "/VO/ZagreusField_0392", RequiredKillEnemiesNotFound = true, },
			-- No use.
			{ Cue = "/VO/ZagreusField_0393", RequiredKillEnemiesNotFound = true, },
			-- No way.
			{ Cue = "/VO/ZagreusField_0394", RequiredKillEnemiesNotFound = true, },
			-- Not now.
			{ Cue = "/VO/ZagreusField_0395", RequiredKillEnemiesNotFound = true, },
			-- Not yet.
			{ Cue = "/VO/ZagreusField_0238", RequiredKillEnemiesNotFound = true, },

			-- I can't!
			{ Cue = "/VO/ZagreusField_0084", RequiredKillEnemiesFound = true, },
			-- Can't do that!
			{ Cue = "/VO/ZagreusField_0088", RequiredKillEnemiesFound = true, },
			-- Not now!
			{ Cue = "/VO/ZagreusField_0090", RequiredKillEnemiesFound = true, },
			-- Not yet!
			{ Cue = "/VO/ZagreusField_0239", RequiredKillEnemiesFound = true, },
			-- Got to fight!
			{ Cue = "/VO/ZagreusField_0246", RequiredKillEnemiesFound = true, },
		},
	},
	NotEnoughCurrencyVoiceLines =
	{
		BreakIfPlayed = true,
		RandomRemaining = true,
		PreLineWait = 0.25,
		CooldownTime = 6,

		-- Can't afford that.
		{ Cue = "/VO/ZagreusField_0490" },
		-- Not enough coin.
		{ Cue = "/VO/ZagreusField_0491" },
		-- I'm short of coin.
		{ Cue = "/VO/ZagreusField_0492" },
		-- Can't buy that.
		{ Cue = "/VO/ZagreusField_0493" },
		-- Poor me.
		{ Cue = "/VO/ZagreusField_0494" },
		-- No way.
		{ Cue = "/VO/ZagreusField_0394" },
		-- I can't.
		{ Cue = "/VO/ZagreusField_0390" },

	},
	NotEnoughDarknessVoiceLines =
	{
		BreakIfPlayed = true,
		RandomRemaining = true,
		PreLineWait = 0.25,
		CooldownTime = 6,

		-- I've no more Darkness.
		{ Cue = "/VO/ZagreusHome_0426" },
		-- I need more Darkness.
		{ Cue = "/VO/ZagreusHome_0427" },
		-- That's beyond my means.
		{ Cue = "/VO/ZagreusHome_0428" },
		-- I can't do that yet.
		{ Cue = "/VO/ZagreusHome_0429" },
		-- Can't afford that.
		{ Cue = "/VO/ZagreusField_0490" },
		-- No way.
		{ Cue = "/VO/ZagreusField_0394" },
		-- I can't.
		{ Cue = "/VO/ZagreusField_0390" },
	},
	InvalidInteractionVoiceLines =
	{
		BreakIfPlayed = true,
		RandomRemaining = true,
		PreLineWait = 0.25,
		CooldownTime = 6,

		-- I can't.
		{ Cue = "/VO/ZagreusField_0390" },
		-- Can't do that.
		{ Cue = "/VO/ZagreusField_0391" },
		-- It's no use.
		{ Cue = "/VO/ZagreusField_0392" },
		-- No use.
		{ Cue = "/VO/ZagreusField_0393" },
		-- No good.
		{ Cue = "/VO/ZagreusHome_0430" },
		-- Not possible.
		{ Cue = "/VO/ZagreusHome_0431" },
		-- Nothing happened.
		{ Cue = "/VO/ZagreusHome_0432" },
		-- Didn't work.
		{ Cue = "/VO/ZagreusHome_0433" },
		-- Nothing.
		{ Cue = "/VO/ZagreusHome_0434" },

	},
	ExitBlockedByEnemiesVoiceLines =
	{
		BreakIfPlayed = true,
		RandomRemaining = true,
		PreLineWait = 0.25,
		CooldownTime = 5,

		-- Not yet.
		{ Cue = "/VO/ZagreusField_0238", RequiredKillEnemiesNotFound = true, },
		-- Oh right.
		{ Cue = "/VO/ZagreusField_0250", PreLineWait = 0.55, RequiredKillEnemiesNotFound = true, },
		-- Forgot something.
		{ Cue = "/VO/ZagreusField_0251", RequiredKillEnemiesNotFound = true, },
		-- Still shut.
		{ Cue = "/VO/ZagreusField_0252", RequiredKillEnemiesNotFound = true, },
		-- Still shut?
		{ Cue = "/VO/ZagreusField_0253", RequiredKillEnemiesNotFound = true, },
		-- What now.
		{ Cue = "/VO/ZagreusField_0254", RequiredKillEnemiesNotFound = true, },
		-- What now?
		{ Cue = "/VO/ZagreusField_0255", RequiredKillEnemiesNotFound = true, },

		-- I can't!
		{ Cue = "/VO/ZagreusField_0084", RequiredKillEnemiesFound = true, },
		-- Can't do that!
		{ Cue = "/VO/ZagreusField_0088", RequiredKillEnemiesFound = true, },
		-- Not now!
		{ Cue = "/VO/ZagreusField_0090", RequiredKillEnemiesFound = true, },
		-- Can't escape!
		{ Cue = "/VO/ZagreusField_0244", RequiredKillEnemiesFound = true, },
		-- No escape!
		{ Cue = "/VO/ZagreusField_0245", RequiredKillEnemiesFound = true, },
		-- Got to fight!
		{ Cue = "/VO/ZagreusField_0246", RequiredKillEnemiesFound = true, },
		-- Stuck!
		{ Cue = "/VO/ZagreusField_0247", RequiredKillEnemiesFound = true, },
		-- No use!
		{ Cue = "/VO/ZagreusField_0248", RequiredKillEnemiesFound = true, },
		-- It's no use!
		{ Cue = "/VO/ZagreusField_0249", RequiredKillEnemiesFound = true, },
	},
	ExitBlockedByRewardVoiceLines =
	{
	},
	ExitBlockedByHealthVoiceLines =
	{
		BreakIfPlayed = true,
		RandomRemaining = true,
		PreLineWait = 0.25,
		CooldownTime = 7,

		-- I'm in no shape.
		{ Cue = "/VO/ZagreusField_0207" },
		-- I'm too scratched up.
		{ Cue = "/VO/ZagreusField_0208" },
		-- Took a beating I guess.
		{ Cue = "/VO/ZagreusField_0209" },
		-- Not letting me in.
		{ Cue = "/VO/ZagreusField_0210" },
		-- Seriously?
		{ Cue = "/VO/ZagreusField_0211" },
		-- Ahh heaven.
		-- { Cue = "/VO/ZagreusField_0212" },
	},

	SecretUnlockedVoiceLines =
	{
		RandomRemaining = true,
		PreLineWait = 0.35,

		-- Whatever, let's try it.
		-- { Cue = "/VO/ZagreusHome_0052" },
		-- Sure, why not.
		-- { Cue = "/VO/ZagreusHome_0053" },
		-- How bad could it be?
		-- { Cue = "/VO/ZagreusHome_0054" },
		-- Eh, might as well.
		-- { Cue = "/VO/ZagreusHome_0055" },

		-- Let me have it.
		{ Cue = "/VO/ZagreusField_0194" },
		-- Going in.
		{ Cue = "/VO/ZagreusField_0195" },
		-- Hit me.
		{ Cue = "/VO/ZagreusField_0196" },
		-- I can take it.
		{ Cue = "/VO/ZagreusField_0197" },
		-- Might as well.
		{ Cue = "/VO/ZagreusField_0198" },
		-- All right.
		{ Cue = "/VO/ZagreusField_0199" },
	},

	LastStandVoiceLines =
	{
		BreakIfPlayed = true,
		RandomRemaining = true,
		PreLineWait = 0.15,
		CooldownTime = 20,

		-- Where's all my blood huh?
		-- { Cue = "/VO/ZagreusField_0066", },
		-- I'm near death.
		{ Cue = "/VO/ZagreusField_0063", },
		-- Oh no you don't.
		{ Cue = "/VO/ZagreusField_0619", },
		-- My fate is mine.
		{ Cue = "/VO/ZagreusField_0129" },
		-- I won't have it.
		{ Cue = "/VO/ZagreusField_0130" },
		-- I have a better idea.
		{ Cue = "/VO/ZagreusField_0131" },
		-- No you don't.
		{ Cue = "/VO/ZagreusField_0951" },
		-- Not. Yet.
		{ Cue = "/VO/ZagreusField_0952" },
		-- We're not finished.
		{ Cue = "/VO/ZagreusField_0953" },
		-- Never.
		{ Cue = "/VO/ZagreusField_0954" },
		-- Hrrrrr!!
		{ Cue = "/VO/ZagreusField_0955" },
		-- Not so fast!
		{ Cue = "/VO/ZagreusField_0956" },
		-- I don't think so.
		{ Cue = "/VO/ZagreusField_0957" },
		-- Damn it.
		{ Cue = "/VO/ZagreusField_0958" },
	},

	ExitsUnlockedVoiceLines =
	{
		{
			RandomRemaining = true,
			BreakIfPlayed = true,
			PreLineWait = 3.15,
			RequiredMaxHealthFraction = 0.6,
			PlayOnceFromTableThisRun = true,
			RequiredMaxCompletedRuns = 2,
			PlayOnce = true,

			-- They got me. No way to patch up. Got to keep going.
			{ Cue = "/VO/ZagreusField_0906", RequiredPlayed = { "/VO/ZagreusField_0907" } },
			-- I'm hurt. Can't heal myself. But I can fight.
			{ Cue = "/VO/ZagreusField_0907" },
			-- Nngh, what I wouldn't give for, say, a healing flask of some sort.
			{ Cue = "/VO/ZagreusField_0908", RequiredPlayed = { "/VO/ZagreusField_0906", "/VO/ZagreusField_0907" } },
		},
		{
			RandomRemaining = true,
			BreakIfPlayed = true,
			PreLineWait = 3.55,
			ChanceToPlay = 0.5,
			RequiredMaxHealthFraction = 0.3,
			PlayOnceFromTableThisRun = true,
			RequiredMinCompletedRuns = 3,
			-- these lines are only meant to play after combat in standard rooms so the following is for safety
			RequiredFalseRooms = { "A_Boss01", "B_Boss01", "C_Boss01", "A_PreBoss01", "B_PreBoss01", "A_Reprieve01", "B_Reprieve01",
				"A_Story01", "A_Shop01", "B_Shop01" },

			-- Still alive.
			{ Cue = "/VO/ZagreusField_0965" },
			-- Have to keep going.
			{ Cue = "/VO/ZagreusField_0966" },
			-- Not dead yet.
			{ Cue = "/VO/ZagreusField_0967" },
			-- One more chamber?
			{ Cue = "/VO/ZagreusField_0968" },
			-- Not finished yet.
			{ Cue = "/VO/ZagreusField_0969" },
			-- I can still fight.
			{ Cue = "/VO/ZagreusField_0970" },
			-- Here goes nothing.
			{ Cue = "/VO/ZagreusField_0971" },
			-- Got to keep pushing.
			{ Cue = "/VO/ZagreusField_0972" },
			-- Can't give up yet.
			{ Cue = "/VO/ZagreusField_0973" },
			-- I can do this.
			{ Cue = "/VO/ZagreusField_0974" },
			-- Got to focus.
			{ Cue = "/VO/ZagreusField_0975" },
		},
	},

	ExamineVoiceLines =
	{
		RandomRemaining = true,
		CooldownTime = 5,
		PreLineWait = 0.45,

		-- Let's see.
		{ Cue = "/VO/ZagreusHome_0056" },
		-- Let's have a look here.
		{ Cue = "/VO/ZagreusHome_0057" },
		-- Hmm.
		{ Cue = "/VO/ZagreusHome_0058" },
	},
	WrathStockGainedVoiceLines =
	{
		BreakIfPlayed = true,
		RandomRemaining = true,
		-- PlayOnceFromTableThisRun = true,
		PreLineWait = 0.35,

		-- Now...
		{ Cue = "/VO/ZagreusField_0091", },
		-- There it is.
		{ Cue = "/VO/ZagreusField_0092", RequiredMinCompletedRuns = 1 },
		-- Ha, hah...
		{ Cue = "/VO/ZagreusField_0295", },
		-- Now we're talking.
		{ Cue = "/VO/ZagreusField_0297", },
		-- Fired up.
		{ Cue = "/VO/ZagreusField_0298", },
	},
	SuperActivatedVoiceLines =
	{
		BreakIfPlayed = true,
		RandomRemaining = true,
		PlayOnceThisRun = true,
		PreLineWait = 0.35,
		NoTarget = true,

		-- You asked for this!
		{ Cue = "/VO/ZagreusField_0093", },
		-- You had your chance!
		{ Cue = "/VO/ZagreusField_0094", },
		-- Enough of this crap!
		{ Cue = "/VO/ZagreusField_0095", },
		-- All right that's it!
		{ Cue = "/VO/ZagreusField_0096", },
		-- That does it!
		{ Cue = "/VO/ZagreusField_0097", },
		-- Get out of my WAY!
		{ Cue = "/VO/ZagreusField_0098a", },
		-- You know who you're dealing with?
		{ Cue = "/VO/ZagreusField_0099b", RequiredMinCompletedRuns = 1 },
	},
	NextWaveVoiceLines =
	{
		BreakIfPlayed = true,
		RandomRemaining = true,
		RequiredFalseEncounters = { "DevotionTest", },
		CooldownTime = 60,
		CooldownName = "ZagQuipped",
		PreLineWait = 2.15,

		-- Hello mates.
		{ Cue = "/VO/ZagreusField_0320" },
		-- You want to die again?
		{ Cue = "/VO/ZagreusField_0018" },
		-- Look who.
		{ Cue = "/VO/ZagreusField_0318" },
		-- Surprise.
		{ Cue = "/VO/ZagreusField_0322" },
		-- Come try me.
		{ Cue = "/VO/ZagreusField_0022" },
		-- Come on, then.
		{ Cue = "/VO/ZagreusField_0026" },
		-- Who's next.
		{ Cue = "/VO/ZagreusField_0360" },
		-- Next!
		{ Cue = "/VO/ZagreusField_0361" },
		-- More?
		{ Cue = "/VO/ZagreusField_0631" },
		-- More.
		{ Cue = "/VO/ZagreusField_0632" },
		-- More, huh.
		{ Cue = "/VO/ZagreusField_0633" },
		-- More coming.
		{ Cue = "/VO/ZagreusField_0634" },
		-- Next up.
		{ Cue = "/VO/ZagreusField_0635" },
		-- You're just in time.
		{ Cue = "/VO/ZagreusField_0636" },
		-- You're late.
		{ Cue = "/VO/ZagreusField_0637" },
		-- Don't keep me waiting.
		{ Cue = "/VO/ZagreusField_0638" },
		-- Oh good.
		{ Cue = "/VO/ZagreusField_0639" },
		-- Come on in.
		{ Cue = "/VO/ZagreusField_0640" },
		-- Just getting started huh.
		{ Cue = "/VO/ZagreusField_0641" },
		-- Good, come on in.
		{ Cue = "/VO/ZagreusField_0642" },
		-- Show yourselves.
		{ Cue = "/VO/ZagreusField_0643" },
		-- How many now?
		{ Cue = "/VO/ZagreusField_0644" },
		-- Just getting warmed up.
		{ Cue = "/VO/ZagreusField_0296", },
		-- Just in time.
		{ Cue = "/VO/ZagreusField_1015", },
		-- Welcome.
		{ Cue = "/VO/ZagreusField_1016", },
		-- Come, wretches.
		{ Cue = "/VO/ZagreusField_1017", },
		-- Come die again.
		{ Cue = "/VO/ZagreusField_1018", },
		-- Think you can stop me?
		{ Cue = "/VO/ZagreusField_1019", },
		-- Right on cue.
		{ Cue = "/VO/ZagreusField_1020", },
		-- You want a go?
		{ Cue = "/VO/ZagreusField_1021", },
		-- This won't end well for you.
		{ Cue = "/VO/ZagreusField_1022", },
		-- Do your worst.
		{ Cue = "/VO/ZagreusField_1023", },
		-- Who dies next?
		{ Cue = "/VO/ZagreusField_1024", },
		-- Let's deal some death.
		{ Cue = "/VO/ZagreusField_1025", },
		-- More souls for Stygius.
		{ Cue = "/VO/ZagreusField_1026", RequiredWeapon = "SwordWeapon", },
		-- Come meet my blade.
		{ Cue = "/VO/ZagreusField_1027", RequiredWeapon = "SwordWeapon", },
		-- Come get shot.
		{ Cue = "/VO/ZagreusField_1028", RequiredWeapon = "BowWeapon", },
		-- Coronacht will find you.
		{ Cue = "/VO/ZagreusField_1029", RequiredWeapon = "BowWeapon", },
		-- Ready, Aegis?
		{ Cue = "/VO/ZagreusField_1030", RequiredWeapon = "ShieldWeapon", },
		-- A feast for Aegis.
		{ Cue = "/VO/ZagreusField_1031", RequiredWeapon = "ShieldWeapon", },
		-- Die by Varatha.
		{ Cue = "/VO/ZagreusField_1032", RequiredWeapon = "SpearWeapon", },
		-- I'll run you through.
		{ Cue = "/VO/ZagreusField_1033", RequiredWeapon = "SpearWeapon", },
		-- May I help you?
		{ Cue = "/VO/ZagreusField_1034", },

	},
	FinalWaveVoiceLines =
	{
		RandomRemaining = true,
		BreakIfPlayed = true,
		RequiredFalseEncounters = { "DevotionTest", },
		CooldownTime = 60,
		PreLineWait = 2.0,

		-- Almost there...
		{ Cue = "/VO/ZagreusField_0188" },
		-- Got to hold on...
		{ Cue = "/VO/ZagreusField_0190" },
		-- Just a bit longer...!
		{ Cue = "/VO/ZagreusField_0554" },
		-- So close...!
		{ Cue = "/VO/ZagreusField_0555" },
		-- Nearly made it...!
		{ Cue = "/VO/ZagreusField_0556" },
	},

	UpgradePickedVoiceLines =
	{
		{
			RandomRemaining = true,
			BreakIfPlayed = true,
			SuccessiveChanceToPlayAll = 0.5,
			PreLineWait = 0.65,

			-- Athena's power...
			{ Cue = "/VO/ZagreusField_0794", RequiredLastGodLoot = "AthenaUpgrade", RequiredPlayed = { "/VO/ZagreusScratch_0008" } },
			-- The shield of light.
			{ Cue = "/VO/ZagreusField_0795", RequiredLastGodLoot = "AthenaUpgrade", RequiredPlayed = { "/VO/ZagreusScratch_0008" } },
			-- The wisdom of Athena.
			{ Cue = "/VO/ZagreusField_0796", RequiredLastGodLoot = "AthenaUpgrade", RequiredPlayed = { "/VO/ZagreusScratch_0008" } },
			-- Divine protection.
			{ Cue = "/VO/ZagreusField_0797", RequiredLastGodLoot = "AthenaUpgrade", RequiredPlayed = { "/VO/ZagreusScratch_0008" } },
			-- The might of Athena.
			{ Cue = "/VO/ZagreusField_0798", RequiredLastGodLoot = "AthenaUpgrade", RequiredPlayed = { "/VO/ZagreusScratch_0008" } },
			-- Strength of the goddess.
			{ Cue = "/VO/ZagreusField_0799", RequiredLastGodLoot = "AthenaUpgrade", RequiredPlayed = { "/VO/ZagreusScratch_0008" } },
			-- Thank you, Goddess. Your power fused with mine... this should be good.
			{ Cue = "/VO/ZagreusScratch_0008", RequiredLastGodLoot = "AthenaUpgrade", PlayOnce = true },

			-- Lord Zeus's strength.
			{ Cue = "/VO/ZagreusField_0800", RequiredLastGodLoot = "ZeusUpgrade", RequiredPlayed = { "/VO/ZagreusField_0777" } },
			-- The thunder-god's might.
			{ Cue = "/VO/ZagreusField_0801", RequiredLastGodLoot = "ZeusUpgrade", RequiredPlayed = { "/VO/ZagreusField_0777" } },
			-- Thunder and lightning.
			{ Cue = "/VO/ZagreusField_0802", RequiredLastGodLoot = "ZeusUpgrade", RequiredPlayed = { "/VO/ZagreusField_0777" } },
			-- Thunder time.
			{ Cue = "/VO/ZagreusField_0803", RequiredLastGodLoot = "ZeusUpgrade", RequiredPlayed = { "/VO/ZagreusField_0777" } },
			-- I feel all tingly.
			{ Cue = "/VO/ZagreusField_0804", RequiredLastGodLoot = "ZeusUpgrade", RequiredPlayed = { "/VO/ZagreusField_0777" } },
			-- Is my hair sticking up?
			{ Cue = "/VO/ZagreusField_0805", RequiredLastGodLoot = "ZeusUpgrade", RequiredPlayed = { "/VO/ZagreusField_0777" } },
			-- Lord Uncle Zeus lending his support... I never thought I'd see the day. Or night. Whenever.
			{ Cue = "/VO/ZagreusField_0777", RequiredLastGodLoot = "ZeusUpgrade", PlayOnce = true },

			-- Let's make some waves, right, Uncle?
			{ Cue = "/VO/ZagreusField_0806", RequiredLastGodLoot = "PoseidonUpgrade", RequiredPlayed = { "/VO/ZagreusField_0780" } },
			-- Let's make some waves.
			{ Cue = "/VO/ZagreusField_0807", RequiredLastGodLoot = "PoseidonUpgrade", RequiredPlayed = { "/VO/ZagreusField_0780" } },
			-- The power of the sea.
			{ Cue = "/VO/ZagreusField_0808", RequiredLastGodLoot = "PoseidonUpgrade", RequiredPlayed = { "/VO/ZagreusField_0780" } },
			-- The ocean's fury.
			{ Cue = "/VO/ZagreusField_0809", RequiredLastGodLoot = "PoseidonUpgrade", RequiredPlayed = { "/VO/ZagreusField_0780" } },
			-- The sea-god's might.
			{ Cue = "/VO/ZagreusField_0810", RequiredLastGodLoot = "PoseidonUpgrade", RequiredPlayed = { "/VO/ZagreusField_0780" } },
			-- It's high tide.
			{ Cue = "/VO/ZagreusField_0811", RequiredLastGodLoot = "PoseidonUpgrade", RequiredPlayed = { "/VO/ZagreusField_0780" } },
			-- Looks like I caught a big one! The power of the seas should be of help.
			{ Cue = "/VO/ZagreusField_0780", RequiredLastGodLoot = "PoseidonUpgrade", PlayOnce = true },

			-- Love and loss.
			{ Cue = "/VO/ZagreusField_0812", RequiredLastGodLoot = "AphroditeUpgrade", RequiredPlayed = { "/VO/ZagreusField_0783" } },
			-- Strength and beauty.
			{ Cue = "/VO/ZagreusField_0813", RequiredLastGodLoot = "AphroditeUpgrade", RequiredPlayed = { "/VO/ZagreusField_0783" } },
			-- Heartbreak time.
			{ Cue = "/VO/ZagreusField_0814", RequiredLastGodLoot = "AphroditeUpgrade", RequiredPlayed = { "/VO/ZagreusField_0783" } },
			-- No love without pain.
			{ Cue = "/VO/ZagreusField_0815", RequiredLastGodLoot = "AphroditeUpgrade", RequiredPlayed = { "/VO/ZagreusField_0783" } },
			-- Let's break some hearts.
			{ Cue = "/VO/ZagreusField_0816", RequiredLastGodLoot = "AphroditeUpgrade", RequiredPlayed = { "/VO/ZagreusField_0783" } },
			-- I feel fabulous.
			{ Cue = "/VO/ZagreusField_0817", RequiredLastGodLoot = "AphroditeUpgrade", RequiredPlayed = { "/VO/ZagreusField_0783" } },
			-- Interested? In the power to break hearts? Sure, I don't see why not.
			{ Cue = "/VO/ZagreusField_0783", RequiredLastGodLoot = "AphroditeUpgrade", PlayOnce = true },

			-- The might of the huntress.
			{ Cue = "/VO/ZagreusField_0818", RequiredLastGodLoot = "ArtemisUpgrade", RequiredPlayed = { "/VO/ZagreusField_0787" } },
			-- Time to hunt.
			{ Cue = "/VO/ZagreusField_0819", RequiredLastGodLoot = "ArtemisUpgrade", RequiredPlayed = { "/VO/ZagreusField_0787" } },
			-- My senses sharpen.
			{ Cue = "/VO/ZagreusField_0820", RequiredLastGodLoot = "ArtemisUpgrade", RequiredPlayed = { "/VO/ZagreusField_0787" } },
			-- The dead had better hide.
			{ Cue = "/VO/ZagreusField_0821", RequiredLastGodLoot = "ArtemisUpgrade", RequiredPlayed = { "/VO/ZagreusField_0787" } },
			-- Artemis guide my hand.
			{ Cue = "/VO/ZagreusField_0822", RequiredLastGodLoot = "ArtemisUpgrade", RequiredPlayed = { "/VO/ZagreusField_0787" } },
			-- I'll make every strike count.
			{ Cue = "/VO/ZagreusField_0823", RequiredLastGodLoot = "ArtemisUpgrade", RequiredPlayed = { "/VO/ZagreusField_0787" } },
			-- I sure could use some company now that she mentions it. The power of the hunt sounds handy too!
			{ Cue = "/VO/ZagreusField_0787", RequiredLastGodLoot = "ArtemisUpgrade", PlayOnce = true, },

			-- The war-god's power.
			{ Cue = "/VO/ZagreusField_0824", RequiredLastGodLoot = "AresUpgrade", RequiredPlayed = { "/VO/ZagreusField_0790" } },
			-- The will to fight.
			{ Cue = "/VO/ZagreusField_0825", RequiredLastGodLoot = "AresUpgrade", RequiredPlayed = { "/VO/ZagreusField_0790" } },
			-- I will keep fighting.
			{ Cue = "/VO/ZagreusField_0826", RequiredLastGodLoot = "AresUpgrade", RequiredPlayed = { "/VO/ZagreusField_0790" } },
			-- Violence...
			{ Cue = "/VO/ZagreusField_0827", RequiredLastGodLoot = "AresUpgrade", RequiredPlayed = { "/VO/ZagreusField_0790" } },
			-- It's me or them.
			{ Cue = "/VO/ZagreusField_0828", RequiredLastGodLoot = "AresUpgrade", RequiredPlayed = { "/VO/ZagreusField_0790" } },
			-- This means war.
			{ Cue = "/VO/ZagreusField_0829", RequiredLastGodLoot = "AresUpgrade", RequiredPlayed = { "/VO/ZagreusField_0790" } },
			-- With your power, Lord Ares, maybe I'll get out of here yet.
			{ Cue = "/VO/ZagreusField_0790", RequiredLastGodLoot = "AresUpgrade", PlayOnce = true },

			-- To my health.
			{ Cue = "/VO/ZagreusField_0830", RequiredLastGodLoot = "DionysusUpgrade", RequiredPlayed = { "/VO/ZagreusField_0833" } },
			-- Let's liven things up.
			{ Cue = "/VO/ZagreusField_0831", RequiredLastGodLoot = "DionysusUpgrade", RequiredPlayed = { "/VO/ZagreusField_0833" } },
			-- Time to feast.
			{ Cue = "/VO/ZagreusField_0832", RequiredLastGodLoot = "DionysusUpgrade", RequiredPlayed = { "/VO/ZagreusField_0833" } },
			-- Cheers to that.
			{ Cue = "/VO/ZagreusField_0833", RequiredLastGodLoot = "DionysusUpgrade" },
			-- Strong stuff.
			{ Cue = "/VO/ZagreusField_0834", RequiredLastGodLoot = "DionysusUpgrade", RequiredPlayed = { "/VO/ZagreusField_0833" } },
			-- How about another?
			{ Cue = "/VO/ZagreusField_0835", RequiredLastGodLoot = "DionysusUpgrade", RequiredPlayed = { "/VO/ZagreusField_0833" } },

			-- They must have lots of these upon Olympus.
			{ Cue = "/VO/ZagreusField_0728", RequiredLastGodLoot = "StackUpgrade", ChanceToPlayAgain = 0.05 },
		},
	},
	GenericUpgradePickedVoiceLines =
	{
		BreakIfPlayed = true,
		RandomRemaining = true,
		PreLineWait = 1.05,
		RequiredFalseEncounters = { "DevotionTest", },
		SuccessiveChanceToPlayAll = 0.75,

		-- I feel stronger.
		{ Cue = "/VO/ZagreusField_0112", },
		-- I accept this gift.
		{ Cue = "/VO/ZagreusField_0113", RequiredPlayed = { "/VO/ZagreusField_0112" }, },
		-- Very good.
		{ Cue = "/VO/ZagreusField_0115", RequiredPlayed = { "/VO/ZagreusField_0112" }, CooldownName = "SaidGoodRecently", CooldownTime = 40, },
		-- Better.
		{ Cue = "/VO/ZagreusField_0116", RequiredPlayed = { "/VO/ZagreusField_0112" }, },
		-- Good.
		{ Cue = "/VO/ZagreusField_0117", RequiredPlayed = { "/VO/ZagreusField_0112" }, CooldownName = "SaidGoodRecently", CooldownTime = 40, },
		-- Excellent.
		{ Cue = "/VO/ZagreusField_0230", RequiredPlayed = { "/VO/ZagreusField_0112" }, },
		-- Cheers.
		{ Cue = "/VO/ZagreusField_0236", RequiredPlayed = { "/VO/ZagreusField_0112" }, },
		-- Much appreciated.
		{ Cue = "/VO/ZagreusHome_0050", RequiredPlayed = { "/VO/ZagreusField_0112" }, RequiredMinCompletedRuns = 1 },
		-- Thank you, gods.
		{ Cue = "/VO/ZagreusHome_0051", RequiredPlayed = { "/VO/ZagreusField_0112" }, RequiredMinCompletedRuns = 1 },
		-- Thank the gods.
		{ Cue = "/VO/ZagreusScratch_0007", RequiredPlayed = { "/VO/ZagreusField_0112" }, RequiredMinCompletedRuns = 1 },
		-- I'll earn your favor yet.
		{ Cue = "/VO/ZagreusHome_0048", RequiredPlayed = { "/VO/ZagreusField_0112" }, RequiredMinCompletedRuns = 1 },
		-- I grow stronger.
		{ Cue = "/VO/ZagreusField_0692", RequiredPlayed = { "/VO/ZagreusField_0112" }, },
		-- You honor me.
		{ Cue = "/VO/ZagreusField_0693", RequiredPlayed = { "/VO/ZagreusField_0112" }, },
		-- I'm honored.
		{ Cue = "/VO/ZagreusField_0694", RequiredPlayed = { "/VO/ZagreusField_0112" }, },
		-- Thank you for your support.
		{ Cue = "/VO/ZagreusField_0695", RequiredPlayed = { "/VO/ZagreusField_0112" }, },
		-- I'm grateful for this.
		{ Cue = "/VO/ZagreusField_0696", RequiredPlayed = { "/VO/ZagreusField_0112" }, },
		-- Thank you, Goddess.
		{ Cue = "/VO/ZagreusScratch_0008_ALT", RequiredPlayed = { "/VO/ZagreusField_0112" }, RequiredLastGodGender = "Female", },
	},

	OverlookVoiceLines =
	{
		{
			PlayOnce = true,
			PreLineWait = 1.05,

			-- ...I can do this.
			{ Cue = "/VO/ZagreusField_0349", PreLineWait = 2.0, RequiredTrueFlags = { "Overlook" }, SetFlagTrue = "OverlookSpeech" },
			-- First, get past the wretched shades of Tartarus.
			{ Cue = "/VO/ZagreusField_0350", RequiredTrueFlags = { "Overlook" }, RequiredPlayedThisRoom = { "/VO/ZagreusField_0349" } },
			-- Easier said than done, and doubtless I'll be running into Meg.
			{ Cue = "/VO/ZagreusField_0351", RequiredTrueFlags = { "Overlook" }, RequiredPlayedThisRoom = { "/VO/ZagreusField_0350" } },
			-- The river of flame ought to be just beyond.
			{ Cue = "/VO/ZagreusField_0352", RequiredTrueFlags = { "Overlook" }, RequiredPlayedThisRoom = { "/VO/ZagreusField_0351" } },
			-- Find a way up to Elysium from there, and after that...
			{ Cue = "/VO/ZagreusField_0353", RequiredTrueFlags = { "Overlook" }, RequiredPlayedThisRoom = { "/VO/ZagreusField_0352" } },
			-- ...All right, let's give it another shot.
			{ Cue = "/VO/ZagreusField_0354", RequiredTrueFlags = { "Overlook" }, RequiredPlayedThisRoom = { "/VO/ZagreusField_0352" }, PreLineWait = 1.35, SetFlagFalse = "OverlookSpeech" },
		},
		{
			BreakIfPlayed = true,
			RandomRemaining = true,
			PreLineWait = 2.35,
			PlayOnceFromTableThisRun = true,
			RequiredNotPlayedThisRoom = { "/VO/ZagreusField_0349", "/VO/ZagreusField_0350", "/VO/ZagreusField_0351", "/VO/ZagreusField_0352", "/VO/ZagreusField_0353", "/VO/ZagreusField_0354" },

			-- Another day in Tartarus. Or night, I have no idea.
			{ Cue = "/VO/ZagreusField_0348", RequiredTrueFlags = { "Overlook" }, },
			-- Tartarus... I won't be stuck here all my life.
			{ Cue = "/VO/ZagreusField_0926", RequiredTrueFlags = { "Overlook" }, },
			-- Just need to get from here across all that.
			{ Cue = "/VO/ZagreusField_0927", RequiredTrueFlags = { "Overlook" }, },
			-- I've gone farther than I can see from here.
			{ Cue = "/VO/ZagreusField_0928", RequiredTrueFlags = { "Overlook" }, RequiredRoomThisRun = "B_Intro" },
			-- The chambers of Tartarus have probably all rearranged themselves by now.
			{ Cue = "/VO/ZagreusField_0929", RequiredTrueFlags = { "Overlook" }, },
			-- I'm going to get through all this.
			{ Cue = "/VO/ZagreusField_0930", RequiredTrueFlags = { "Overlook" }, },
			-- Long way to go. Think I'm ready.
			{ Cue = "/VO/ZagreusField_0362", RequiredTrueFlags = { "Overlook" }, },
			-- The path toward the surface lies somewhere beyond all that.
			{ Cue = "/VO/ZagreusField_0363", RequiredTrueFlags = { "Overlook" }, },
			-- I can do this. I can do this. I can do this.
			{ Cue = "/VO/ZagreusField_0364", RequiredTrueFlags = { "Overlook" }, },
			-- Through all that... the way to the surface...
			{ Cue = "/VO/ZagreusField_0365", RequiredTrueFlags = { "Overlook" }, },
			-- Wretches of the damned, beware. I'm coming back.
			{ Cue = "/VO/ZagreusField_0990", RequiredTrueFlags = { "Overlook" }, },
			-- Tartarus... strong enough to seal away the Titans. But not me.
			{ Cue = "/VO/ZagreusField_0991", RequiredTrueFlags = { "Overlook" }, },
			-- Fine day or whenever to get me out of here.
			{ Cue = "/VO/ZagreusField_0992", RequiredTrueFlags = { "Overlook" }, },
			-- I won't back down. Not now or ever.
			{ Cue = "/VO/ZagreusField_0993", RequiredTrueFlags = { "Overlook" }, },
			-- I know you're out there, Mother.
			{ Cue = "/VO/ZagreusField_0994", RequiredTextLines = { "Flashback_Mother_01" }, RequiredTrueFlags = { "Overlook" }, },
		}
	},
	OverlookLeaveVoiceLines =
	{
		PlayOnce = true,
		Queue = "Interrupt",
		PreLineWait = 1.05,

		-- Eh I'll figure something out.
		{ Cue = "/VO/ZagreusField_0355", Queue = "Interrupt", RequiredTrueFlags = { "OverlookSpeech" }, SetFlagFalse = "OverlookSpeech" },
	},
	RunAttemptsVoiceLines =
	{
		BreakIfPlayed = true,
		RandomRemaining = true,
		PreLineWait = 0.6,
		PlayOnceFromTableThisRun = true,
		SuccessiveChanceToPlay = 0.33,

		-- How many times has it been?
		{ Cue = "/VO/ZagreusHome_0301", RequiredMinCompletedRuns = 5 },
		-- How many times has it been now?
		{ Cue = "/VO/ZagreusHome_0302", RequiredMinCompletedRuns = 15 },
		-- As many chances as it takes.
		{ Cue = "/VO/ZagreusHome_0303", },
		-- Just need to keep at it.
		{ Cue = "/VO/ZagreusHome_0304", },
		-- That many tries so far?
		{ Cue = "/VO/ZagreusHome_0305", RequiredMinCompletedRuns = 20 },
	},
	GiftGivenVoiceLines =
	{
		BreakIfPlayed = true,
		RandomRemaining = true,
		PreLineWait = 0.15,

		-- Hey mate.
		{ Cue = "/VO/ZagreusField_0340", },
		-- How's it going?
		{ Cue = "/VO/ZagreusField_0342", },
		-- Hey there.
		{ Cue = "/VO/ZagreusField_0344", },
	},

	WellShopUsedVoiceLines =
	{
		BreakIfPlayed = true,
		RandomRemaining = true,
		CooldownTime = 60,
		SuccessiveChanceToPlay = 0.75,
		PreLineWait = 0.65,
		SkipAnim = true,

		-- What's on offer.
		{ Cue = "/VO/ZagreusField_0417" },
		-- Let's see what's in here.
		{ Cue = "/VO/ZagreusField_0418" },
		-- Something I can use?
		{ Cue = "/VO/ZagreusField_0419" },
		-- Should be something useful here.
		{ Cue = "/VO/ZagreusField_0420" },
		-- Some of Charon's wares.
		{ Cue = "/VO/ZagreusField_0421" },
		-- What's for sale.
		{ Cue = "/VO/ZagreusField_0422" },
		-- What's for sale?
		{ Cue = "/VO/ZagreusField_0423" },
		-- Let's see...
		{ Cue = "/VO/ZagreusField_0203" },
		-- Let's see.
		{ Cue = "/VO/ZagreusHome_0056" },
		-- Let's have a look here.
		{ Cue = "/VO/ZagreusHome_0057" },
		-- Hmm.
		{ Cue = "/VO/ZagreusHome_0058" },
	},
	WellShopSoldOutVoiceLines =
	{
		BreakIfPlayed = true,
		RandomRemaining = true,
		CooldownTime = 60,
		PreLineWait = 0.65,
		SkipAnim = true,

		-- Sold out.
		{ Cue = "/VO/ZagreusField_0878" },
		-- Out of stock.
		{ Cue = "/VO/ZagreusField_0879" },
		-- They're fresh out.
		{ Cue = "/VO/ZagreusField_0880" },
		-- Bought them out.
		{ Cue = "/VO/ZagreusField_0881" },
		-- Nothing left.
		{ Cue = "/VO/ZagreusField_0882" },
		-- Bought it all up.
		{ Cue = "/VO/ZagreusField_0883" },
	},

	-- Home Events
	FlashbackEndedVoiceLines =
	{
		BreakIfPlayed = true,
		RandomRemaining = true,
		PreLineWait = 0.15,

		-- Mother... I wonder... will you even remember me?
		{ Cue = "/VO/ZagreusHome_0067", },
	},
	ShadeEavesdropVoiceLines =
	{
		BreakIfPlayed = true,
		RandomRemaining = true,
		PreLineWait = 0.45,
		CooldownTime = 30,

		-- What's the good word.
		{ Cue = "/VO/ZagreusHome_0267", },
		-- What are those shades muttering about.
		{ Cue = "/VO/ZagreusHome_0268", },
		-- Moaning and groaning.
		{ Cue = "/VO/ZagreusHome_0269", },
		-- Those shades are always milling about.
		{ Cue = "/VO/ZagreusHome_0270", },
		-- Let's just have a listen.
		{ Cue = "/VO/ZagreusHome_0453", },
		-- What are they on about now.
		{ Cue = "/VO/ZagreusHome_0454", },
		-- What are these shades up to now?
		{ Cue = "/VO/ZagreusHome_0455", },
		-- What do these shades have to say for themselves.
		{ Cue = "/VO/ZagreusHome_0456", },
		-- What news, Spirit?
		{ Cue = "/VO/ZagreusField_0104", },
	},

	GoofingOffVoiceLines =
	{
		BreakIfPlayed = true,
		RandomRemaining = true,
		PreLineWait = 0.65,
		CooldownTime = 20,

		-- T'heh.
		{ Cue = "/VO/ZagreusField_0038", },
		-- Just minding my own business.
		{ Cue = "/VO/ZagreusHome_0296", },
		-- Cheer up, everybody.
		{ Cue = "/VO/ZagreusHome_0297" },
		-- Dum-de-dum...
		{ Cue = "/VO/ZagreusHome_0298", },
		-- La-di-dah...
		{ Cue = "/VO/ZagreusHome_0299", },
		-- Hm-hmm-hmmm.
		{ Cue = "/VO/ZagreusHome_0300", },
	},

	-- Interaction Events
	NotEnoughLockKeysVoiceLines =
	{
		BreakIfPlayed = true,
		RandomRemaining = true,
		PreLineWait = 0.35,
		CooldownTime = 5,

		-- Need to find a key.
		{ Cue = "/VO/ZagreusHome_0138" },
		-- Need a key.
		{ Cue = "/VO/ZagreusHome_0139" },
		-- It's sealed shut.
		{ Cue = "/VO/ZagreusHome_0140" },
		-- Can't open this yet.
		{ Cue = "/VO/ZagreusHome_0141" },
		-- Locked.
		{ Cue = "/VO/ZagreusHome_0142" },
		-- Need more of those keys.
		{ Cue = "/VO/ZagreusField_0910" },
		-- This needs more keys to open.
		{ Cue = "/VO/ZagreusField_0911" },
		-- Don't have enough keys.
		{ Cue = "/VO/ZagreusField_0912" },
		-- That's going to take more keys.
		{ Cue = "/VO/ZagreusField_0913" },
		-- Need more keys.
		{ Cue = "/VO/ZagreusField_0914" },
	},
	WeaponKitUnlockedVoiceLines =
	{
		BreakIfPlayed = true,
		RandomRemaining = true,
		PreLineWait = 0.35,
		CooldownTime = 5,

		-- There we go!
		{ Cue = "/VO/ZagreusHome_0143" },
		-- Open up.
		{ Cue = "/VO/ZagreusHome_0144" },
		-- Let's see what's in here.
		{ Cue = "/VO/ZagreusHome_0355" },
	},
	MetaUpgradeUnlockedVoiceLines =
	{
		BreakIfPlayed = true,
		RandomRemaining = true,
		PreLineWait = 0.35,
		CooldownTime = 5,

		-- Something for the Mirror.
		-- { Cue = "/VO/ZagreusField_0433" },
		-- A facet for the Mirror.
		-- { Cue = "/VO/ZagreusField_0434" },
		-- That's for the Mirror.
		-- { Cue = "/VO/ZagreusField_0435" },
		-- The Mirror's grown in power.
		{ Cue = "/VO/ZagreusHome_0341", },
		-- The Mirror's even stronger.
		{ Cue = "/VO/ZagreusHome_0342", RequiredPlayed = { "/VO/ZagreusHome_0341" } },
		-- More ways to grow my strength.
		{ Cue = "/VO/ZagreusHome_0344", RequiredPlayed = { "/VO/ZagreusHome_0341" } },
		-- And, click.
		{ Cue = "/VO/ZagreusHome_0351", RequiredPlayed = { "/VO/ZagreusHome_0341" } },
		-- That should do it.
		{ Cue = "/VO/ZagreusHome_0145", RequiredPlayed = { "/VO/ZagreusHome_0341" } },
		-- Let's try it.
		{ Cue = "/VO/ZagreusHome_0352", RequiredPlayed = { "/VO/ZagreusHome_0341" } },
		-- This one, why not.
		{ Cue = "/VO/ZagreusHome_0353", RequiredPlayed = { "/VO/ZagreusHome_0341" } },
		-- This one then.
		{ Cue = "/VO/ZagreusHome_0354", RequiredPlayed = { "/VO/ZagreusHome_0341" } },
	},

	ThankingCharacterVoiceLines =
	{
		BreakIfPlayed = true,
		RandomRemaining = true,
		PreLineWait = 1.65,
		CooldownTime = 5,

		-- Cheers, mate.
		{ Cue = "/VO/ZagreusField_0485" },
		-- Thank you, mate.
		{ Cue = "/VO/ZagreusField_0179" },
	},

	-- Field Events
	ThanatosSpawningVoiceLines =
	{
		BreakIfPlayed = true,
		RandomRemaining = true,
		PreLineWait = 0.35,

		-- I hear something.
		{ Cue = "/VO/ZagreusField_0124", },
		-- Something's off...
		{ Cue = "/VO/ZagreusField_0157", },
		-- Something's amiss...
		{ Cue = "/VO/ZagreusField_0158", },
		-- What the...?
		{ Cue = "/VO/ZagreusField_0396", },
	},
}