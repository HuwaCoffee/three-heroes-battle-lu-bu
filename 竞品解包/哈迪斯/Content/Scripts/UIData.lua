TextFormats =
{
	-- note: 1080p livingroom recommendation font size is 28 - 32px

	-- for Boon Strings
	BaseFormat =
	{
		Font = "AlegreyaSansRegular",
		FontSize = 18,
		Color = { 160, 160, 160, 255 },
		VerticalJustification = "Top",
		TextSymbolScale = 0.7,
	},

	BoldFormat =
	{
		Font = "AlegreyaSansExtraBold",
		FontSize = 18,
		Color = { 210, 210, 210, 255 },
		VerticalJustification = "Top",
		TextSymbolScale = 0.7,
	},

	BoldFormatGraft =
	{
		Graft = true,
		UseEmphasizedFont = true,
		Color = { 230, 230, 230, 255 },
		TextSymbolScale = 0.7,
	},

	ItalicFormat =
	{
		Font = "AlegreyaSansItalic",
		Graft = true,
	},

	StatFormat =
	{
		Graft = true,
		Color = { 160, 190, 160, 255 },
		TextSymbolScale = 0.7,
	},

	AltUpgradeFormat =
	{
		Graft = true,
		Color = Color.UpgradeGreen,
	},

	AltPenaltyFormat =
	{
		Graft = true,
		Color = Color.PenaltyRed,
	},

	PropertyFormat =
	{
		Font = "AlegreyaSansRegular",
		FontSize = 20,
		Color = Color.LightGray,
		VerticalJustification = "Top",
	},

	OldFormat =
	{
		Font = "AlegreyaSansExtraBold",
		FontSize = 20,
		Color = Color.SlateGray,
		VerticalJustification = "Top",
	},

	LevelFormat =
	{
		FontSize = 25,
		Color = Color.UpgradeGreen,
		Font = "AlegreyaSansSCBold",
		ShadowBlur = 0, ShadowColor = {0,0,0,1}, ShadowOffset={0, 2},
		Justification = "Left",
	},

	--[[
	PreviousFormat =
	{
		Font = "AlegreyaSansExtraBold",
		FontSize = 20,
		Color = Color.SlateGray,
		VerticalJustification = "Top",
	},
	--]]

	UpgradeFormat =
	{
		Font = "AlegreyaSansExtraBold",
		FontSize = 20,
		Color = Color.UpgradeGreen,
		VerticalJustification = "Top",
	},

	PenaltyFormat =
	{
		Font = "AlegreyaSansExtraBold",
		FontSize = 20,
		Color = Color.PenaltyRed,
		VerticalJustification = "Top",
	},

	HighlightFormat =
	{
		Font = "AlegreyaSansExtraBold",
		FontSize = 20,
		Color = Color.Gold,
		ShadowColor = Color.Black, ShadowOffset = {3, 3}, ShadowBlur = 3,
		OutlineThickness = 2.0, OutlineColor = {0.0, 0.0, 0.0, 1.0},
		VerticalJustification = "Top",
	},

	MetaUpgradeDisplayResultFormat =
	{
		Font = "AlegreyaSansSCBold",
		FontSize = 26,
		ShadowBlur = 0,
		ShadowColor = { 68, 68, 68, 255 },
		ShadowOffset = { 0, 6 },
		Color = Color.White,
	},

	MetaUpgradeDisplayInvalidFormat =
	{
		Font = "AlegreyaSansSCBold",
		FontSize = 26,
		Color = Color.MetaUpgradePointsInvalid,
		ShadowBlur = 0,
		ShadowColor = { 95, 44, 44, 255 },
		ShadowOffset = { 0, 6 },
	},

	UpgradeTitleFormat =
	{
		Font = "SpectralSCLight",
		FontSize = 32,
		Color = Color.LimeGreen,
		ShadowBlur = 3, ShadowColor = {0.0, 0.0, 0.0, 1.0}, ShadowOffset = {0, 2},
		VerticalJustification = "Top",
	},

	-- AutoToolTip
	TooltipUpgradeFormat =
	{
		Font = "AlegreyaSansRegular",
		FontSize = 15,
		Color = Color.UpgradeGreen,
	},

	-- AwardMenu
	AwardFlavorFormat =
	{
		FontSize = 24,
		Color = Color.FlavorText,
		Font = "AlegreyaSansItalic",
		ShadowBlur = 0, ShadowColor = {0,0,0,1}, ShadowOffset={0, 4},
		Justification = "Left",
	},

	-- Misc
	CauseOfDeathFormat =
	{
		Font = "AlegreyaSansSCMedium",
		FontSize = 12,
		Color = Color.Tomato,
		ShadowBlur = 3, ShadowColor = {0.0, 0.0, 0.0, 1.0}, ShadowOffset = {0, 2},
		VerticalJustification = "Top",
	},
	OverlookFormat =
	{
		Font = "AlegreyaSansSCBold",
		FontSize = 28,
		Color = { 0.398, 0.802, 0.314, 0.6 },
	},

	-- for Dialogue
	DialogueItalicFormat =
	{
		Graft = true,
		UseEmphasizedFont = true,
		LineSpacingBottom = 4,
	},

	ChoiceFormat =
	{
		Font = "AlegreyaSansSCExtraBold",
		FontSize = 32,
		Color = Color.ChoiceText,
	},

	ChoiceBracketFormat =
	{
		Font = "AlegreyaSansSCExtraBold",
		FontSize = 32,
		Color = {33, 33, 33, 255},
	},

	-- for Codex
	-- @Gavin: adding this because {#PreviousFormat} did not work for strings such as Codex_Complete. [GK 6/14/18]
	CodexStandardFormat =
	{
		Font = "AlegreyaSansSCRegular",
		FontSize = 24,
		Color = Color.CodexTitleUnselected,
	},

	CodexBoldFormat =
	{
		Font = "AlegreyaSansExtraBold",
		FontSize = 20,
		Color = Color.CodexText,
	},

	CodexItalicFormat =
	{
		Font = "AlegreyaSansItalic",
		Graft = true,
	},

	CodexPreReqFormat =
	{
		Font = "AlegreyaSansSCBold",
		FontSize = 24,
		Color = {200, 45, 0, 255},
	},

	CodexPreReqNumberFormat =
	{
		Font = "AlegreyaSansSCBold",
		FontSize = 24,
		Color = {250, 105, 0, 255},
	},

	CodexChapterClearFormat =
	{
		Font = "AlegreyaSansSCBold",
		FontSize = 24,
		Color = {18, 230, 62, 255},
	},

	-- for WeaponKit ratings
	RareFormat =
	{
		Font = "AlegreyaSCRegular",
		FontSize = 34,
		Color = { 0.15, 0.15, 0.63, 1.0 },
	},

	NameFormat =
	{
		Font = "AlegreyaSCRegular",
		FontSize = 24,
		Color = Color.Orange,
		ShadowColor = Color.Black, ShadowOffset = {3, 3}, ShadowBlur = 3,
		OutlineThickness = 1.0, OutlineColor = {0.3, 0.29, 0.28, 1.0},
	},

	FlavorFormat =
	{
		Font = "CrimsonTextItalic",
		FontSize = 18,
		Color = Color.Crimson,
		ShadowColor = Color.Black, ShadowOffset = {3, 3}, ShadowBlur = 3,
		OutlineThickness = 1.0, OutlineColor = {0.3, 0.29, 0.28, 1.0},
	},

	BonusFormat =
	{
		Font = "CrimsonTextItalic",
		FontSize = 18,
		Color = Color.DarkOrange,
		ShadowColor = Color.Black, ShadowOffset = {3, 3}, ShadowBlur = 3,
		OutlineThickness = 1.0, OutlineColor = {0.3, 0.29, 0.28, 1.0},
	},

	ItalicFormat =
	{
		Font = "CrimsonTextItalic",
		FontSize = 18,
		Color = Color.DarkGray,
		ShadowColor = Color.Black, ShadowOffset = {3, 3}, ShadowBlur = 3,
		OutlineThickness = 1.0, OutlineColor = {0.3, 0.29, 0.28, 1.0},
	},

	PowerFormat =
	{
		Font = "Garamond",
		FontSize = 20,
		Color = Color.Red,
		ShadowColor = Color.Black, ShadowOffset = {3, 3}, ShadowBlur = 3,
		OutlineThickness = 1.0, OutlineColor = {0.3, 0.29, 0.28, 1.0},
		TextSymbolScale = 0.3
	},

	ReachFormat =
	{
		Font = "Garamond",
		FontSize = 20,
		Color = Color.Orange,
		ShadowColor = Color.Black, ShadowOffset = {3, 3}, ShadowBlur = 3,
		OutlineThickness = 1.0, OutlineColor = {0.3, 0.29, 0.28, 1.0},
		TextSymbolScale = 0.3
	},

	SpeedFormat =
	{
		Font = "Garamond",
		FontSize = 20,
		Color = Color.Teal,
		ShadowColor = Color.Black, ShadowOffset = {3, 3}, ShadowBlur = 3,
		OutlineThickness = 1.0, OutlineColor = {0.3, 0.29, 0.28, 1.0},
		TextSymbolScale = 0.3
	},

	InstructionMainFormat =
	{
		Font = "Garamond",
		FontSize = 20,
		Color = Color.Orange,
		ShadowColor = Color.Black, ShadowOffset = {3, 3}, ShadowBlur = 3,
		OutlineThickness = 3.0, OutlineColor = {0.3, 0.29, 0.28, 1.0},
		TextSymbolScale = 0.3
	},

	InstructionSubFormat =
	{
		Font = "Garamond",
		FontSize = 20,
		Color = Color.Gold,
		ShadowColor = Color.Black, ShadowOffset = {3, 3}, ShadowBlur = 3,
		OutlineThickness = 3.0, OutlineColor = {0.3, 0.29, 0.28, 1.0},
		TextSymbolScale = 0.3
	},

	RatingFormat =
	{
		Font = "Garamond",
		FontSize = 20,
		Justification = "Left",
		Color = Color.White,
		ShadowColor = Color.Black, ShadowOffset = {3, 3}, ShadowBlur = 3,
		OutlineThickness = 1.0, OutlineColor = {0.3, 0.29, 0.28, 1.0},
		TextSymbolScale = 0.3
	},

	BossCounterFormat =
	{
		Font = "SpectralSCLight",
		FontSize = 18,
		Color = Color.White,
		ShadowRed = 0.1, ShadowBlue = 0.1, ShadowGreen = 0.1,
		OutlineColor = {0.113, 0.113, 0.113, 1}, OutlineThickness = 5,
		ShadowAlpha = 1.0, ShadowBlur = 0, ShadowOffsetY = 2, ShadowOffsetX = 0,
	},

	BossDistanceFormat =
	{
		Font = "SpectralSCBold",
		FontSize = 32,
		OutlineColor = {0.113, 0.113, 0.113, 1},
		OutlineThickness = 5,
		ShadowRed = 0.1, ShadowBlue = 0.1, ShadowGreen = 0.1,
		ShadowAlpha = 1.0, ShadowBlur = 0, ShadowOffsetY = 2, ShadowOffsetX = 0,
	},

	MythmakeOptionTitleFormat =
	{
		Font = "SpectralSCBold", FontSize = 32,
		Color = Color.Title,
		Width = 460,
		ShadowRed = 0.1, ShadowBlue = 0.1, ShadowGreen = 0.1,
		ShadowAlpha = 1.0, ShadowBlur = 0, ShadowOffsetY = 2, ShadowOffsetX = 0,
	},

	DoorTextFormat =
	{
		Font = "AlegreyaSansSCBold",
		Color = Color.Crimson,
		FontSize = 96,
		OutlineColor = {0.113, 0.113, 0.113, 1},
		OutlineThickness = 2,
		Width = 460,
		ShadowRed = 0.1, ShadowBlue = 0.1, ShadowGreen = 0.1,
		ShadowAlpha = 1.0, ShadowBlur = 0, ShadowOffsetY = 2, ShadowOffsetX = 0,
	},

	LootFormat =
	{
		FontSize = 24,
		Font = "AlegreyaSansSCBold",
		ShadowColor = Color.Green,
		ShadowOffset = {0, 2},
		ShadowBlur = 0,
		TextSymbolScale = 0.1,
	},

	UseTextFormat =
	{
		ShadowBlur = 2,
		ShadowColor = {0,0,0,1},
		ShadowOffset = {0, 3},
		OutlineThickness = 3,
		OutlineColor = {0.0, 0.0, 0.0,1},
		Color = Color.White,
		Font = "AlegreyaSansExtraBold",
		FontSize = 26,
		TextSymbolScale = 0.6,
	},

	UseTextDamageFormat =
	{
		ShadowBlur = 2,
		ShadowColor = {0,0,0,1},
		ShadowOffset = {0, 3},
		OutlineThickness = 3,
		OutlineColor = {0.0, 0.0, 0.0,1},
		Color = Color.Red,
		Font = "AlegreyaSansExtraBold",
		FontSize = 26,
		TextSymbolScale = 0.6,
	},

	UseTextHealingFormat =
	{
		ShadowBlur = 2,
		ShadowColor = {0,0,0,1},
		ShadowOffset = {0, 3},
		OutlineThickness = 3,
		OutlineColor = {0.0, 0.0, 0.0,1},
		Color = Color.LimeGreen,
		Font = "AlegreyaSansExtraBold",
		FontSize = 26,
		TextSymbolScale = 0.6,
	},

	UseTextPreReqFormat =
	{
		ShadowBlur = 2,
		ShadowColor = {0,0,0,1},
		ShadowOffset = {0, 3},
		OutlineThickness = 3,
		OutlineColor = {0.0, 0.0, 0.0,1},
		Color = Color.Gold,
		Font = "AlegreyaSansSCMedium",
		FontSize = 20,
		TextSymbolScale = 0.6,
	},

	UseTextDisabledFormat =
	{
		ShadowBlur = 2,
		ShadowColor = {0,0,0,1},
		ShadowOffset = {0, 3},
		OutlineThickness = 3,
		OutlineColor = {0.0, 0.0, 0.0,1},
		Color = { 155, 155, 155, 180 },
		Font = "AlegreyaSansExtraBold",
		FontSize = 26,
		TextSymbolScale = 0.6,
	},

	UseMetaPointFormat =
	{
		ShadowBlur = 2,
		ShadowColor = {0,0,0,1},
		ShadowOffset = {0, 3},
		OutlineThickness = 3,
		OutlineColor = {0.0, 0.0, 0.0,1},
		Color = { 168, 0, 168, 255 },
		Font = "AlegreyaSansExtraBold",
		FontSize = 26,
		TextSymbolScale = 0.6,
	},

	UseGiftPointFormat =
	{
		ShadowBlur = 2,
		ShadowColor = {0,0,0,1},
		ShadowOffset = {0, 3},
		OutlineThickness = 3,
		OutlineColor = {0.0, 0.0, 0.0,1},
		Color = {1, 0.97, 0.7, 1},
		Font = "AlegreyaSansExtraBold",
		FontSize = 26,
		TextSymbolScale = 0.6,
	},

	UseLockKeyFormat =
	{
		ShadowBlur = 0,
		ShadowColor = {0,0,0,1},
		ShadowOffset = {0, 3},
		OutlineThickness = 3,
		OutlineColor = {0.0, 0.0, 0.0,1},
		Color = Color.MetaUpgradePointsDisplay,
		Font = "AlegreyaSansExtraBold",
		FontSize = 26,
		TextSymbolScale = 0.6,
	},

	MetaPointFormat =
	{
		ShadowBlur = 2,
		ShadowColor = {0,0,0,1},
		ShadowOffset = {0, 3},
		OutlineThickness = 3,
		OutlineColor = {0.0, 0.0, 0.0,1},
		Color = { 168, 0, 168, 255 },
		Font = "AlegreyaSCBold",
		FontSize = 24,
		TextSymbolScale = 0.6,
	},
}

IconData =
{
	ScoreValue =
	{
		TexturePath = "GUI\\Icons\\Pyre\\Pyre_Generic_Small",
		UseTooltip = true,
	},

	ScoreValueLarge =
	{
		TexturePath = "GUI\\Icons\\Pyre\\Pyre_Generic",
		UseTooltip = true,
	},

	Quest =
	{
		TexturePath = "GUI\\Icons\\Map\\Sub_Icon_Quest",
		UseTooltip = true,
	},

	TallyDotPlus =
	{
		TexturePath = "GUI\\Screens\\XP_Tally_Dot_Plus",
	},

	TallyDotX =
	{
		TexturePath = "GUI\\Screens\\XP_Tally_Dot_X",
	},

	RightArrow =
	{
		TexturePath = "GUI\\HUD\\tooltip_arrow",
		UseTooltip = false,
	},

	Bullet =
	{
		TexturePath = "GUI\\Icons\\Bullet",
	},

	StandingsRankInfinite =
	{
		TexturePath = "GUI\\Screens\\StandingsRankInfinite",
		UseTooltip = true,
	},

	SaveSpinner =
	{
		TexturePath = "GUI\\Icons\\Hades_Symbol_01",
	},

	Damage =
	{
		TexturePath = "GUI\\Icons\\Pyre\\Pyre_Generic_Damage_Small",
		UseTooltip = true,
	},

	Health =
	{
		TexturePath = "GUI\\Icons\\Life",
		UseTooltip = true,
	},

	Health_Small =
	{
		TexturePath = "GUI\\Icons\\Life_Small",
		UseTooltip = true,
	},

	Ammo =
	{
		TexturePath = "GUI\\Icons\\Ammo",
		UseTooltip = true,
	},

	Ammo_Small =
	{
		TexturePath = "GUI\\Icons\\Ammo_Small",
		UseTooltip = true,
	},

	Dash =
	{
		TexturePath = "GUI\\Icons\\Dash",
		UseTooltip = true,
	},

	Attack_Small =
	{
		TexturePath = "GUI\\Icons\\Attack_Small",
		UseTooltip = true,
	},


	WrathStock =
	{
		TexturePath = "GUI\\Icons\\WrathStock",
		UseTooltip = true,
	},

	Alert =
	{
		TexturePath = "GUI\\Icons\\Status\\WantsToFight",
		UseTooltip = true,
	},

	Aware =
	{
		TexturePath = "GUI\\Icons\\Status\\Aware",
		UseTooltip = true,
	},

	Startled  =
	{
		TexturePath = "GUI\\Icons\\Status\\Startled",
		UseTooltip = true,
	},

	AttackWarning =
	{
		TexturePath = "GUI\\Icons\\Status\\WantsToTalk",
		UseTooltip = true,
	},

	Super =
	{
		TexturePath = "GUI\\Icons\\Super",
		UseTooltip = true,
	},

	Currency =
	{
		TexturePath = "GUI\\Icons\\Currency",
		UseTooltip = true,
	},

	Currency_Small =
	{
		TexturePath = "GUI\\Icons\\Currency_Small",
		UseTooltip = true,
	},

	MetaPoint =
	{
		TexturePath = "GUI\\Icons\\Darkness",
		UseTooltip = true,
	},

	MetaPointSmall =
	{
		TexturePath = "GUI\\Icons\\Darkness_Small",
		UseTooltip = true,
	},

	MythPoint =
	{
		TexturePath = "GUI\\Icons\\Contract",
		UseTooltip = true,
	},

	GiftPoint =
	{
		TexturePath = "GUI\\Icons\\Gift",
		UseTooltip = true,
	},

	LockKey =
	{
		TexturePath = "GUI\\Icons\\LockKey",
		UseTooltip = true,
	},

	LockKeySmall =
	{
		TexturePath = "GUI\\Icons\\LockKey_Small",
		UseTooltip = true,
	},

	FavorPoint =
	{
		TexturePath = "GUI\\Icons\\Favor",
		UseTooltip = true,
	},

	Locked =
	{
		TexturePath = "GUI\\Icons\\Locked",
	},

	RewardLoot =
	{
		TexturePath = "GUI\\Icons\\RewardLoot",
		UseTooltip = true,
	},

	RewardStackUpgrade =
	{
		TexturePath = "GUI\\Icons\\Contract_01",
		UseTooltip = true,
	},

	RewardMetaPoint =
	{
		TexturePath = "GUI\\Icons\\RewardDarkness",
		UseTooltip = true,
	},

	RewardMetaModifier =
	{
		TexturePath = "GUI\\Icons\\RewardMetaModifier",
		UseTooltip = true,
	},

	RewardShop =
	{
		TexturePath = "GUI\\Icons\\RewardShop",
		UseTooltip = true,
	},

	RewardStory =
	{
		TexturePath = "GUI\\Icons\\RewardStory",
		UseTooltip = true,
	},

	RewardDevotion =
	{
		TexturePath = "GUI\\Icons\\RewardDevotion",
		UseTooltip = true,
	},

	RewardRandom =
	{
		TexturePath = "GUI\\Icons\\RewardRandom",
		UseTooltip = true,
	},

	RewardUnknown =
	{
		TexturePath = "GUI\\Icons\\RewardUnknown",
		UseTooltip = true,
	},

	StarFull =
	{
		TexturePath = "GUI\\Icons\\StarFull",
		UseTooltip = false,
	},

	StarEmpty =
	{
		TexturePath = "GUI\\Icons\\StarEmpty",
		UseTooltip = false,
	},

	Infinity =
	{
		TexturePath = "GUI\\HUD\\InfiniteIcon",
		UseTooltip = false,
	},

	Slash =
	{
		TexturePath = "GUI\\HUD\\Slash",
		UseTooltip = false,
	},

	Clock =
	{
		TexturePath = "GUI\\HUD\\TimeIcon",
		UseTooltip = false,
	},

	Shielded =
	{
		TexturePath = "GUI\\Icons\\Status\\Invincible"
	},

	Champion =
	{
		TexturePath = "GUI\\Icons\\Hades_Symbol_01"
	},

	Elite =
	{
		TexturePath = "GUI\\Icons\\Elite_Badge_01"
	},
}

RunIntroData =
{
	-- game intro
	{
		RequiredCompletedRuns = 0,
		Header = "hades",
		FadeOutWait = 12.25,
		VoiceLines =
		{
			-- Few tales are told of Hades, whose very name inspires fear and penitence, reminding us of the inevitable fate which we all share. I, however, mean to tell you such a tale. Listen carefully...
			{ Cue = "/VO/Scratch_0002", PreLineWait = 0.8, NoTarget = true },
		},
	},
	-- misc. runs
	{
		RemembranceAnimation = "HadesOverlay",
		RequiredMinCompletedRuns = 1,
		Header = "family",
		FadeOutWait = 6,
		RequiredTextLines = { "Flashback_Mother_01" },
		VoiceLines =
		{
			-- Family? Death is your only family. Death, and I. Best get accustomed to the both of us.
			{ Cue = "/VO/Hades_0062", PreLineWait = 0.8, NoTarget = true },
		},
	},
	{
		RequiredPlayed = { "/VO/Hades_0062" },
		RemembranceAnimation = "HadesOverlay",
		RequiredMinCompletedRuns = 1,
		Header = "death",
		FadeOutWait = 5,
		RequiredFalseTextLinesLastRun = { "Flashback_Mother_01" },
		RequiredPlayed = { "/VO/Hades_0062" },
		VoiceLines =
		{
			-- Death is inescapable. If you think otherwise... why, then, don't let me stop you.
			{ Cue = "/VO/Hades_0061", PreLineWait = 0.8, NoTarget = true },
		},
	},
	{
		RequiredPlayed = { "/VO/Hades_0062" },
		RemembranceAnimation = "HadesOverlay",
		RequiredMinCompletedRuns = 10,
		Header = "nobody",
		FadeOutWait = 6,
		VoiceLines =
		{
			-- Nobody gets out of here, boy, whether alive or dead. You think I jest? You think I haven't tried?!
			{ Cue = "/VO/Hades_0063", PreLineWait = 0.8, NoTarget = true, },
		},
	},
	{
		RequiredPlayed = { "/VO/Hades_0062" },
		RemembranceAnimation = "HadesOverlay",
		RequiredMinCompletedRuns = 10,
		Header = "dog",
		FadeOutWait = 6,
		VoiceLines =
		{
			-- That dog is not your plaything, boy! Cerberus defends our realm so that no-one gets in alive, or gets out either way.
			{ Cue = "/VO/Hades_0064", PreLineWait = 0.8, NoTarget = true },
		},
	},
	{
		RequiredPlayed = { "/VO/Hades_0062" },
		RemembranceAnimation = "HadesOverlay",
		RequiredMinCompletedRuns = 10,
		Header = "weakling",
		FadeOutWait = 6,
		VoiceLines =
		{
			-- You are a weakling, boy! Disgraceful!! Now, strike again, and make it hurt, this time!
			{ Cue = "/VO/Hades_0065", PreLineWait = 0.8, NoTarget = true },
		},
	},
	{
		RequiredPlayed = { "/VO/Hades_0062" },
		RemembranceAnimation = "HadesOverlay",
		RequiredMinCompletedRuns = 10,
		Header = "oaf",
		FadeOutWait = 6,
		VoiceLines =
		{
			-- Watch where you step, you oaf! My House is not a sty through which to track your filth!
			{ Cue = "/VO/Hades_0066", PreLineWait = 0.8, NoTarget = true },
		},
	},
	{
		RequiredPlayed = { "/VO/Hades_0062" },
		RemembranceAnimation = "HadesOverlay",
		RequiredMinCompletedRuns = 10,
		Header = "mortal",
		FadeOutWait = 4,
		VoiceLines =
		{
			-- A mortal's life is short, and fraught with pain; is that truly the life you yearn for, boy?
			{ Cue = "/VO/Hades_0067", PreLineWait = 0.8, NoTarget = true },
		},
	},
	{
		RequiredPlayed = { "/VO/Hades_0062" },
		RemembranceAnimation = "HadesOverlay",
		RequiredMinCompletedRuns = 10,
		Header = "brat",
		FadeOutWait = 6,
		VoiceLines =
		{
			-- What have I wrought, that such a witless, careless brat would be my progeny?
			{ Cue = "/VO/Hades_0068", PreLineWait = 0.8, NoTarget = true },
		},
	},
	{
		RequiredPlayed = { "/VO/Hades_0062" },
		RemembranceAnimation = "HadesOverlay",
		RequiredMinCompletedRuns = 10,
		Header = "fear",
		FadeOutWait = 4.0,
		PostLineWait = 2.0,
		VoiceLines =
		{
			-- The fear of death keeps mortals well in check. You'd best learn to fear something yourself, you hear me, boy?
			{ Cue = "/VO/Hades_0069", PreLineWait = 0.8, NoTarget = true },
		},
	},
	{
		RequiredPlayed = { "/VO/Hades_0062" },
		RemembranceAnimation = "HadesOverlay",
		RequiredMinCompletedRuns = 10,
		Header = "dare",
		FadeOutWait = 6,
		VoiceLines =
		{
			-- How dare you, boy! Learn well to shut that foolish mouth of yours, or I shall shut it for you!
			{ Cue = "/VO/Hades_0070", PreLineWait = 0.8, NoTarget = true },
		},
	},
	{
		RequiredPlayed = { "/VO/Hades_0062" },
		RemembranceAnimation = "HadesOverlay",
		RequiredMinCompletedRuns = 10,
		Header = "questions",
		FadeOutWait = 7,
		VoiceLines =
		{
			-- You have a tendency to ask too many questions, boy. Would that you had a tendency to wonder silently, instead.
			{ Cue = "/VO/Hades_0196", PreLineWait = 0.8, NoTarget = true },
		},
	},
	{
		RequiredPlayed = { "/VO/Hades_0062" },
		RemembranceAnimation = "HadesOverlay",
		RequiredMinCompletedRuns = 8,
		Header = "olympus",
		FadeOutWait = 7,
		VoiceLines =
		{
			-- You're not to speak of that accursed Mount Olympus in this household, do you hear me? Nor shall you invoke the names of its inhabitants.
			{ Cue = "/VO/Hades_0197", PreLineWait = 0.8, NoTarget = true },
		},
	},
	{
		RequiredPlayed = { "/VO/Hades_0062" },
		RemembranceAnimation = "HadesOverlay",
		RequiredMinCompletedRuns = 10,
		Header = "curse",
		FadeOutWait = 7,
		VoiceLines =
		{
			-- Say it: Blood and darkness. It's a curse, boy. Say it with me. Blood. And. Darkness. Each available in high abundance here.
			{ Cue = "/VO/Hades_0198", PreLineWait = 0.8, NoTarget = true },
		},
	},
	{
		RequiredPlayed = { "/VO/Hades_0062" },
		RemembranceAnimation = "HadesOverlay",
		RequiredMinCompletedRuns = 10,
		RequiredTextLines = { "AchillesFirstMeeting" },
		Header = "bearing",
		FadeOutWait = 7,
		VoiceLines =
		{
			-- Time you learned the bearing of the gods, and to assert yourself. For this I have employed the greatest of the Greeks, or what became of him.
			{ Cue = "/VO/Hades_0199", PreLineWait = 0.8, NoTarget = true },
		},
	},
	{
		RequiredPlayed = { "/VO/Hades_0062" },
		RemembranceAnimation = "HadesOverlay",
		RequiredMinCompletedRuns = 10,
		Header = "domain",
		FadeOutWait = 6,
		VoiceLines =
		{
			-- Where do you think you are? Who do you think you're talking to? Nobody gets out of my domain, whether alive or dead.
			{ Cue = "/VO/Hades_0200", PreLineWait = 0.8, NoTarget = true },
		},
	},
	{
		RequiredPlayed = { "/VO/Hades_0062" },
		RemembranceAnimation = "HadesOverlay",
		RequiredMinCompletedRuns = 10,
		Header = "zeus",
		RequiredTextLines = { "ZeusFirstPickUp" },
		FadeOutWait = 7,
		VoiceLines =
		{
			-- You wish to meet your uncle Zeus someday? Imagine me, with a luxurious white mane, without a modicum of self-control. That's your Zeus.
			{ Cue = "/VO/Hades_0201", PreLineWait = 0.8, NoTarget = true },
		},
	},
	{
		RequiredPlayed = { "/VO/Hades_0062" },
		RemembranceAnimation = "HadesOverlay",
		RequiredMinCompletedRuns = 10,
		Header = "place",
		FadeOutWait = 7,
		VoiceLines =
		{
			-- In my domain, you either find your place, or learn your place. There's work enough to go around, believe you me.
			{ Cue = "/VO/Hades_0202", PreLineWait = 0.8, NoTarget = true },
		},
	},
	{
		RequiredPlayed = { "/VO/Hades_0062" },
		RemembranceAnimation = "HadesOverlay",
		RequiredMinCompletedRuns = 8,
		Header = "belong",
		FadeOutWait = 8,
		VoiceLines =
		{
			-- This is where you belong. You feel out of place? Where would you even go, what would you have me do? Your place is here.
			{ Cue = "/VO/Hades_0203", PreLineWait = 0.8, NoTarget = true },
		},
	},
	{
		RequiredPlayed = { "/VO/Hades_0062" },
		RemembranceAnimation = "HadesOverlay",
		RequiredMinCompletedRuns = 8,
		RequiredAnyTextLines = { "MegaeraMeeting01", "MegaeraMeeting01_Alt" },
		Header = "fury",
		FadeOutWait = 9,
		VoiceLines =
		{
			-- One thing the mortals have on us is that they quickly become men. This is the Fury, Megaera. She shall accelerate the process in your case.
			{ Cue = "/VO/Hades_0204", PreLineWait = 0.8, NoTarget = true },
		},
	},
	{
		RequiredPlayed = { "/VO/Hades_0062" },
		RemembranceAnimation = "HadesOverlay",
		RequiredMinCompletedRuns = 10,
		RequiredRoomLastRun = "B_Intro",
		Header = "judged",
		FadeOutWait = 9,
		VoiceLines =
		{
			-- The dead are judged and sent to Asphodel, Elysium, or Tartarus. We keep the process neat and orderly. Everyone gets in, no one gets out.
			{ Cue = "/VO/Hades_0205", PreLineWait = 0.8, NoTarget = true },
		},
	},
	{
		RequiredPlayed = { "/VO/Hades_0062" },
		RemembranceAnimation = "HadesOverlay",
		RequiredMinCompletedRuns = 10,
		RequiredTextLines = { "Flashback_Mother_01", },
		Header = "you",
		FadeOutWait = 9,
		VoiceLines =
		{
			-- Your mother is the Night; your brothers, Death, and Sleep. What does that make you, I wonder. There is no god of talking back to me.
			{ Cue = "/VO/Hades_0206", PreLineWait = 0.8, NoTarget = true },
		},
	},
}

ControlComponents =
{
	"ControlsShadow",
	"ButtonA", "ButtonB", "ButtonX", "ButtonY", "ButtonLT", "ButtonRT",
	"ButtonAText", "ButtonBText", "ButtonXText", "ButtonYText", "ButtonLTText", "ButtonRTText",
	"DashControl", "MeleeControl", "RangedControl", "ShoutControl",
}

PortraitComponents =
{
	"PortraitA", "FrameA", "RespawnAnimA", "RespawnTimeA",
}

-- Multilock system to see if any menus are open
ActiveScreens =
{
}

CodexUI =
{
	SpacerX = 42,
	BaseIconOffsetX = 495
}

CombatUI =
{
	HiddenBySpeechPanel = false,
	AutoHideEnabled = true,
	HideDelay = 16,
	SmallHealthBarScale = 0.6,
	MediumHealthBarScale = 1.0,
	LargeHealthBarScale = 2.0,
	SmallHeathBarThreshold = 80,
	MediumHealthBarThreshold = 250,
	FadeDistance =
	{
		-- left ui
		Shadow = 20,
		Trait = 40,
		Health = 30,
		Super = 20,
		Ammo = 20,
		-- right ui
		MetaPoint = 40,
		Money = 30,
		GiftPoint = 20,
		LockKey = 10,
	},
	FadeDuration = 0.5,
	FadeInDuration = 0.5,
	HideThreadName = "CombatUIHide",
	Hiding = false,
	Hide = {},
}

ScreenCenterX = 1920/2
ScreenCenterY = 1080/2

ScreenWidth = 1920
ScreenHeight = 1080

UIData =
{
	BoonMenuId = "BoonMenu",
	Constants =
	{
		PENDING_REVEAL = "pending",
		VISIBLE = "visible",
	},
	AwardMenu =
	{
		CurrentPage = 0,
		ItemsPerPage = 4,
		BaseIconScale = 0.6,
		HoverIconScale = 0.73,
		AvailableTraits = {},
	},
	ZeroMouseFlags =
	{

	},

	UsePrompt =
	{
		X = 960,
		Y = 1012,
		AttractAnim = "InteractBacking",
		AttractAnimOff = "InteractBackingFade",
		--AttractFlash = { Speed = 1.25, MinFraction = 0, MaxFraction = 0.2, Color = Color.White },
		TextFormat =
		{
			Justification = "CENTER",
			ShadowBlur = 0, ShadowColor = {0,0,0,1}, ShadowOffset = {0, 5},
			OutlineThickness = 3, OutlineColor = {0.0, 0.0, 0.0,1},
			Color = Color.White,
			Font = "AlegreyaSansSCExtraBold",
			FontSize = 30,
			TextSymbolScale = 0.8,
		}
	},
}

ShopUI =
{
	ShopItemStartX = ScreenCenterX,
	ShopItemSpacerX = 820,
	ShopItemStartY = 340,
	ShopItemSpacerY = 220,
}

LevelUpUI =
{
	RightArrowOffsetX = 222,
	RightArrowOffsetY = -28,
	LeftArrowOffsetX = 188,
	LeftArrowOffsetY = -28,
	TextInfoBaseX = -280,
	TooltipInfoBaseX = -470,
	TooltipOffset = 640,
}

HealthUI =
{
	LowHealthThreshold = 0.35,
	LowHealthMaximum = 50, -- if you have a lot of max health, its only considered low heatlh below this absolute value
	LowHealthMinimum = 10, -- if you have a very low max health, any health below this absolute value is considered low health
	ShowHealingText = true,
	MajorHitThreshold = 0.1,
}

SuperUI =
{
	-- The threshold that would equate to a x scale of 1 for pips
	BaseMoveThreshold = 20,
	PipXStart = 48,
	PipXWidth = 62,
	PipY = ScreenHeight - 29,
	HasHinted = false,
	HintCooldown = 30,
}

TraitUI =
{
	StartX = 40,
	StartY = ScreenCenterY + 200,
	SpacerX = 0,
	OddSpacerX = 35,
	SpacerY = -55,
 	PipOffsetX = 12,
	PipOffsetY = 12,
	NEW_TRAIT_TOKEN = "NEW",
}

ConsumableUI =
{
	StartY = ScreenHeight - 30,
	SpacerY = 50,
	StartX = ScreenWidth - 30,
	SpacerX = 0,
	FloatingCountSpacerX = -120
}

StaminaUI =
{
	BarLength = 148,
	PipWidth = 46,
	PipStartX = -61,
	PipStartY = 19,
	HideDelay = 3,
}

AmmoUI =
{
	StartX = -20,
	StartY = 60,
	HideDelay = 3,
}

MoneyUI =
{
	HideDelay = 2.2,
	FadeDuration = 0.4,
	LastValue = 0,
	Floating = 0,
	RunningThreads = 0,
	DigitSpacer = -25,
	StartSpacer = -60
}