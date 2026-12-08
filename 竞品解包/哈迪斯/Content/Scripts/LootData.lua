LootData =
{
	BaseSoundPackage =
	{
		SelectionSound = "/SFX/Menu Sounds/GeneralWhooshMENU",
		ConfirmSound = "/SFX/Menu Sounds/GodBoonChoiceConfirm",
		DebugOnly = true,
	},

	BaseLoot =
	{
		UsePromptOffsetX = 75,
		UsePromptOffsetY = 44,
		GodLoot = true,
		DebugOnly = true,
	},

	-- Zeus
	ZeusUpgrade =
	{
		InheritFrom = { "BaseLoot", "BaseSoundPackage" },
		CanReceiveGift = true,
		AlwaysShowDefaultUseText = true,
		Weight = 10,
		Icon = "BoonSymbolBase",
		DoorIcon = "BoonSymbolBaseIsometric",
		Color = { 250, 250, 215, 255 },
		LightingColor = {235, 206, 87, 255},
		LootColor = {255, 255, 64, 255},
		ColorGrade = "ZeusLightning",
		RequiredMinCompletedRuns = 1,

		PriorityUpgrades = {"ZeusWeaponTrait", "ZeusSecondaryTrait", "ZeusRushTrait", "ZeusRangedTrait" },
		WeaponUpgrades = {"ZeusWeaponTrait", "ZeusRushTrait", "ZeusRangedTrait", "ZeusSecondaryTrait" },
		Traits = { "RetaliateWeaponTrait", },
		Consumables = { },
		LinkedUpgrades =
		{
			ZeusBonusBounceTrait =
			{
				OneOf = { "ZeusSecondaryTrait", "ZeusWeaponTrait", "ZeusRangedTrait"},
			},
			ZeusChargedBoltTrait =
			{
				OneOf = { "ZeusBonusBounceTrait" },
			}
		},

		Speaker = "NPC_Zeus_01",
		Portrait = "Portrait_Zeus_Default_01",
		Gender = "Male",
		SpawnSound = "/SFX/ZeusBoonThunder",
		FlavorTextIds =
		{
			"ZeusUpgrade_FlavorText01",
			"ZeusUpgrade_FlavorText02",
			"ZeusUpgrade_FlavorText03",
		},

		OnSpawnVoiceLines =
		{
			BreakIfPlayed = true,
			RandomRemaining = true,
			PlayOnceThisRun = true,
			PreLineWait = 0.85,
			ChanceToPlay = 0.33,
			RequiredTextLines = { "ZeusFirstPickUp" },
			RequiredFalseEncounters = { "DevotionTest", "DevotionTestTartarus", "DevotionTestAsphodel", "Shop" },

			-- Lord Zeus...
			{ Cue = "/VO/ZagreusField_0678" },
			-- Lord Uncle Zeus...
			{ Cue = "/VO/ZagreusField_0679" },
		},

		PriorityPickupTextLineSets =
		{
			-- about other gods
			ZeusAboutPoseidon01 =
			{
				PlayOnce = true,
				RequiredTextLines = { "ZeusFirstPickUp", "PoseidonFirstPickUp", "AthenaFirstPickUp", "AphroditeFirstPickUp", "AresFirstPickUp", "ArtemisFirstPickUp" },
				RequiredGodLoot = "PoseidonUpgrade",

				{ Cue = "/VO/Zeus_0037",
					PreLineFunctionName = "BoonInteractPresentation", PreLineWait = 1.0,
					StartSound = "/Leftovers/World Sounds/MapZoomInShort", EndSound = "/SFX/ZeusBoonThunder",
					Text = "Poseidon sought you out already, hm? My boastful brother gets on with Lord Hades even worse than I, so let me put a little spark into his storms for you!" },
			},
			ZeusAboutAthena01 =
			{
				PlayOnce = true,
				RequiredTextLines = { "ZeusFirstPickUp", "PoseidonFirstPickUp", "AthenaFirstPickUp", "AphroditeFirstPickUp", "AresFirstPickUp", "ArtemisFirstPickUp" },
				RequiredGodLoot = "AthenaUpgrade",

				{ Cue = "/VO/Zeus_0035",
					PreLineFunctionName = "BoonInteractPresentation", PreLineWait = 1.0,
					StartSound = "/Leftovers/World Sounds/MapZoomInShort", EndSound = "/SFX/ZeusBoonThunder",
					Text = "My brave daughter Athena beat me to you this time, has she? No matter, with her blessing and my own, you shall be nigh unstoppable!" },
			},
			ZeusAboutAphrodite01 =
			{
				PlayOnce = true,
				RequiredTextLines = { "ZeusFirstPickUp", "PoseidonFirstPickUp", "AthenaFirstPickUp", "AphroditeFirstPickUp", "AresFirstPickUp", "ArtemisFirstPickUp" },
				RequiredGodLoot = "AphroditeUpgrade",

				{ Cue = "/VO/Zeus_0040",
					PreLineFunctionName = "BoonInteractPresentation", PreLineWait = 1.0,
					StartSound = "/Leftovers/World Sounds/MapZoomInShort", EndSound = "/SFX/ZeusBoonThunder",
					Text = "Has lovely Aphrodite put you in a trance already, Zagreus, or might I offer you the blessing of Olympus to intensify her catastrophic power with my own?" },
			},
			ZeusAboutArtemis01 =
			{
				PlayOnce = true,
				RequiredTextLines = { "ZeusFirstPickUp", "PoseidonFirstPickUp", "AthenaFirstPickUp", "AphroditeFirstPickUp", "AresFirstPickUp", "ArtemisFirstPickUp" },
				RequiredGodLoot = "ArtemisUpgrade",

				{ Cue = "/VO/Zeus_0039",
					PreLineFunctionName = "BoonInteractPresentation", PreLineWait = 1.0,
					StartSound = "/Leftovers/World Sounds/MapZoomInShort", EndSound = "/SFX/ZeusBoonThunder",
					Text = "So my elusive Artemis has shown you favor, has she? The little scamp, she seldom shows respect to anyone, not even me! But I'll enhance her blessing nonetheless." },
			},
			ZeusAboutAres01 =
			{
				PlayOnce = true,
				RequiredTextLines = { "ZeusFirstPickUp", "PoseidonFirstPickUp", "AthenaFirstPickUp", "AphroditeFirstPickUp", "AresFirstPickUp", "ArtemisFirstPickUp" },
				RequiredGodLoot = "AresUpgrade",

				{ Cue = "/VO/Zeus_0038",
					PreLineFunctionName = "BoonInteractPresentation", PreLineWait = 1.0,
					StartSound = "/Leftovers/World Sounds/MapZoomInShort", EndSound = "/SFX/ZeusBoonThunder",
					Text = "Getting along with Ares, are you, Nephew? Would that you were my son instead of he, but no, I jest, I jest, here, take my blessing, please!" },
			},
			ZeusAboutDionysus01 =
			{
				PlayOnce = true,
				RequiredTextLines = { "ZeusFirstPickUp", "PoseidonFirstPickUp", "AthenaFirstPickUp", "AphroditeFirstPickUp", "AresFirstPickUp", "ArtemisFirstPickUp" },
				RequiredGodLoot = "DionysusUpgrade",

				{ Cue = "/VO/Zeus_0036",
					PreLineFunctionName = "BoonInteractPresentation", PreLineWait = 1.0,
					StartSound = "/Leftovers/World Sounds/MapZoomInShort", EndSound = "/SFX/ZeusBoonThunder",
					Text = "It pleases me to know, young man, that you and Dionysus have been getting on so well. He could use a level-headed friend, and you could use my blessing!" },
			},

			ZeusBackstory01 =
			{
				PlayOnce = true,
				RequiredTextLines = { "ZeusFirstPickUp", "Flashback_Mother_01" },

				{ Cue = "/VO/Zeus_0046",
					PreLineFunctionName = "BoonInteractPresentation", PreLineWait = 1.0,
					StartSound = "/Leftovers/World Sounds/MapZoomInShort", EndSound = "/SFX/ZeusBoonThunder",
					Text = "So you are son to Hades by that Nyx, the night-goddess, is that correct, Nephew...? Well I suppose she's closest to a queen as your lord father's like to find down there. I tried to match him up with some more wholesome types, but no, and here we are." },
			},
			ZeusBackstory02 =
			{
				PlayOnce = true,
				RequiredTextLines = { "ZeusBackstory01", },

				{ Cue = "/VO/Zeus_0047",
					PreLineFunctionName = "BoonInteractPresentation", PreLineWait = 1.0,
					StartSound = "/Leftovers/World Sounds/MapZoomInShort", EndSound = "/SFX/ZeusBoonThunder",
					Text = "After we learned about your plight and your existence from the goddess Nyx, all of us on Olympus rallied to assist you just as best we could. A family such as mine protects its own!" },
			},
			ZeusBackstory03 =
			{
				PlayOnce = true,
				RequiredTextLines = { "ZeusFirstPickUp", "HadesFirstMeeting", "PoseidonFirstPickUp", "Flashback_Mother_01" },

				{ Cue = "/VO/Zeus_0043",
					PreLineFunctionName = "BoonInteractPresentation", PreLineWait = 1.0,
					StartSound = "/Leftovers/World Sounds/MapZoomInShort", EndSound = "/SFX/ZeusBoonThunder",
					Text = "My brothers Hades and Poseidon once fought bravely by my side, you know that, don't you, Nephew? We prevailed against the Titans and established law upon the earth. Your father then descended to the land of death, and we've not seen much of each other since." },
			},
			ZeusBackstory04 =
			{
				PlayOnce = true,
				RequiredTextLines = { "ZeusFirstPickUp", "HadesFirstMeeting", "PoseidonFirstPickUp", "Flashback_Mother_01" },
				RequiredMinCompletedRuns = 7,

				{ Cue = "/VO/Zeus_0044",
					PreLineFunctionName = "BoonInteractPresentation", PreLineWait = 1.0,
					StartSound = "/Leftovers/World Sounds/MapZoomInShort", EndSound = "/SFX/ZeusBoonThunder",
					Text = "Your father must have told you that his governance over the Underworld is due more to the weaving of the Fates than by his choice. Admittedly he got the short end of the stick, whereas Poseidon and myself, why, we've been doing rather well indeed." },
			},
			ZeusBackstory05 =
			{
				PlayOnce = true,
				RequiredTextLines = { "ZeusFirstPickUp", "HadesFirstMeeting" },
				RequiredMinCompletedRuns = 7,

				{ Cue = "/VO/Zeus_0045",
					PreLineFunctionName = "BoonInteractPresentation", PreLineWait = 1.0,
					StartSound = "/Leftovers/World Sounds/MapZoomInShort", EndSound = "/SFX/ZeusBoonThunder",
					Text = "My brother Hades always was a lonesome man, you know. I pitied him! But I could never quite extract him from his thorny shell. Now he stews resentfully down there. You needn't bear the brunt of his frustrations." },
			},
			ZeusBackstory06 =
			{
				PlayOnce = true,
				RequiredTextLines = { "ZeusFirstPickUp", "HadesFirstMeeting" },
				RequiredRunsCleared = 1,

				{ Cue = "/VO/Zeus_0042",
					PreLineFunctionName = "BoonInteractPresentation", PreLineWait = 1.0,
					StartSound = "/Leftovers/World Sounds/MapZoomInShort", EndSound = "/SFX/ZeusBoonThunder",
					Text = "Old Hades has continued to ignore my every effort to reach out to him, young man. Ah well, but he is obstinate, indeed. You are wise to seek your family's better half." },
			},

			ZeusRunProgress01 =
			{
				PlayOnce = true,
				RequiredTextLines = { "ZeusFirstPickUp", "HadesFirstMeeting", "PoseidonFirstPickUp", "Flashback_Mother_01" },
				RequiredRoomLastRun = "B_Boss01",

				{ Cue = "/VO/Zeus_0048",
					PreLineFunctionName = "BoonInteractPresentation", PreLineWait = 1.0,
					StartSound = "/Leftovers/World Sounds/MapZoomInShort", EndSound = "/SFX/ZeusBoonThunder",
					Text = "If and when you reach the surface, Zagreus, you call upon me then and there, all right? I'll personally see to it that you'll be escorted up to Olympus, and your quest shall be complete!" },
			},

			ZeusHasWeapon01 =
			{
				PlayOnce = true,
				RequiredTextLines = { "ZeusFirstPickUp" },
				RequiredWeapon = "SpearWeapon",

				{ Cue = "/VO/Zeus_0072",
					PreLineFunctionName = "BoonInteractPresentation", PreLineWait = 1.0,
					StartSound = "/Leftovers/World Sounds/MapZoomInShort", EndSound = "/SFX/ZeusBoonThunder",
					Text = "You fight your father's legions with Varatha, the Eternal Spear? The irony must not escape him, for he long ago stood by my side against the Titans, with that thing in hand!" },
			},
			ZeusHasWeapon02 =
			{
				PlayOnce = true,
				RequiredTextLines = { "ZeusFirstPickUp" },
				RequiredWeapon = "BowWeapon",

				{ Cue = "/VO/Zeus_0073",
					PreLineFunctionName = "BoonInteractPresentation", PreLineWait = 1.0,
					StartSound = "/Leftovers/World Sounds/MapZoomInShort", EndSound = "/SFX/ZeusBoonThunder",
					Text = "It seems the bow called Coronacht is safe and sound there in your hands, young man. I've not seen that old thing in quite some time!" },
			},
			ZeusHasWeapon03 =
			{
				PlayOnce = true,
				RequiredTextLines = { "ZeusFirstPickUp" },
				RequiredWeapon = "ShieldWeapon",

				{ Cue = "/VO/Zeus_0074",
					PreLineFunctionName = "BoonInteractPresentation", PreLineWait = 1.0,
					StartSound = "/Leftovers/World Sounds/MapZoomInShort", EndSound = "/SFX/ZeusBoonThunder",
					Text = "That shield of yours, called Aegis, why, in fact, it's mine from long ago, young man! I've no more need of it, of course, though how you found it, you shall have to tell me once you're here!" },
			},

			ZeusLowHealth01 =
			{
				PlayOnce = true,
				RequiredTextLines = { "ZeusFirstPickUp" },
				RequiredMaxHealthFraction = 0.25,

				{ Cue = "/VO/Zeus_0075",
					PreLineFunctionName = "BoonInteractPresentation", PreLineWait = 1.0,
					StartSound = "/Leftovers/World Sounds/MapZoomInShort", EndSound = "/SFX/ZeusBoonThunder",
					Text = "Why you look positively dreadful, Zagreus, that place is doing you no favors I can tell! Luckily I'll do you favors aplenty!" },
			},
			ZeusLowHealth02 =
			{
				PlayOnce = true,
				RequiredTextLines = { "ZeusFirstPickUp" },
				RequiredMaxHealthFraction = 0.25,

				{ Cue = "/VO/Zeus_0076",
					PreLineFunctionName = "BoonInteractPresentation", PreLineWait = 1.0,
					StartSound = "/Leftovers/World Sounds/MapZoomInShort", EndSound = "/SFX/ZeusBoonThunder",
					Text = "You seem in dire need of some assistance, Nephew, so of course I dropped what I was doing and then sought you out as quickly as I could!" },
			},

			ZeusLegendaryPickUp01 =
			{
				PlayOnce = true,
				RequiredTextLines = { "ZeusFirstPickUp" },
				ValuableUpgradeInRoom = {
					AllAtLeastRarity = "Rare",
					HasAtLeastRarity = "Epic",
				},
				{ Cue = "/VO/Zeus_0031",
					PreLineFunctionName = "BoonInteractPresentation", PreLineWait = 1.0,
					StartSound = "/Leftovers/World Sounds/MapZoomInShort", EndSound = "/SFX/ZeusBoonThunder",
					Text = "I wonder, Nephew, whether you're prepared as yet to harness the surpassing power I shall grant you now? Don't take this blessing lightly, and may you use it well." },
			},
			ZeusLegendaryPickUp02 =
			{
				PlayOnce = true,
				RequiredTextLines = { "ZeusFirstPickUp" },
				ValuableUpgradeInRoom = {
					AllAtLeastRarity = "Rare",
					HasAtLeastRarity = "Epic",
				},
				{ Cue = "/VO/Zeus_0032",
					PreLineFunctionName = "BoonInteractPresentation", PreLineWait = 1.0,
					StartSound = "/Leftovers/World Sounds/MapZoomInShort", EndSound = "/SFX/ZeusBoonThunder",
					Text = "How about, young man, we cease with all the trifling down there and cause a real storm for once? Take now the fiercest of my powers, and you show your no-good father what you're made of!" },
			},
		},

		PrePickupTextLineSets =
		{
			ZeusFirstPickUpIntro =
			{
				PlayOnce = true,
				{ Cue = "/VO/ZagreusField_0909", Portrait = "Portrait_Zag_Default_01", Speaker = "CharProtag",
					PreLineFunctionName = "BoonInteractPresentation", PreLineWait = 1.0,
					StartSound = "/SFX/Menu Sounds/GodBoonChoiceConfirm",
					PostLineAnim = "ZagreusTalkDenialStart", PostLineAnimTarget = "Hero",
					Text = "Is this really him? OK." }
			},
		},

		PickupTextLineSets =
		{
			ZeusFirstPickUp =
			{
				PlayOnce = true,
				RequiredTextLines = { "AthenaFirstPickUp", },
				{ Cue = "/VO/ZagreusField_0776", Portrait = "Portrait_Zag_Default_01", Speaker = "CharProtag",
					PreLineThreadedFunctionName = "PowerWordPresentation", PreLineThreadedFunctionArgs = { WaitTime = 4.2 },
					PostLineAnim = "ZagreusInteractEquip", PostLineAnimTarget = "Hero", PostLineFunctionName = "BoonInteractPresentation",
					Text = "Is this really him? OK. In the name of Hades! Olympus! I accept this message." },
				{ Cue = "/VO/Zeus_0009",
					PortraitExitWait = 1.7,
					PreContentSound = "/Leftovers/Menu Sounds/TextReveal2",
					EndSound = "/SFX/ZeusBoonThunder",
					Text = "Greetings there, young man. Look, your father's always been rather difficult, and he's not so much as called in quite some time. You'll have a better home where you belong here on Olympus, and to help you on your journey, have my blessing." },
				--[[
				{ Cue = "/VO/ZagreusField_0777", Portrait = "Portrait_Zag_Default_01", Speaker = "CharProtag",
					Text = "Lord Uncle Zeus lending his support... I never thought I'd see the day. Or night. Whenever." },
					]]--
			},
			ZeusMiscPickup01 =
			{
				RequiredTextLines = { "ZeusFirstPickUp" },

				{ Cue = "/VO/Zeus_0011",
					PreLineFunctionName = "BoonInteractPresentation", PreLineWait = 1.0,
					StartSound = "/Leftovers/World Sounds/MapZoomInShort", EndSound = "/SFX/ZeusBoonThunder",
					Text = "We meet again, young man! Yours isn't my affair, I know, and yet I cannot help but take an interest in your plight. Your father cast his lot; he need not take his anger out on you." },
			},
			ZeusMiscPickup02 =
			{
				RequiredTextLines = { "ZeusFirstPickUp" },

				{ Cue = "/VO/Zeus_0012",
					PreLineFunctionName = "BoonInteractPresentation", PreLineWait = 1.0,
					StartSound = "/Leftovers/World Sounds/MapZoomInShort", EndSound = "/SFX/ZeusBoonThunder",
					Text = "Hello, young man, and might I offer you a little taste of the heavens themselves? Though, don't go telling your old sulky father I've been spoiling you rotten!" },
			},
			ZeusMiscPickup03 =
			{
				RequiredTextLines = { "ZeusFirstPickUp" },

				{ Cue = "/VO/Zeus_0010",
					PreLineFunctionName = "BoonInteractPresentation", PreLineWait = 1.0,
					StartSound = "/Leftovers/World Sounds/MapZoomInShort", EndSound = "/SFX/ZeusBoonThunder",
					Text = "I and all of us upon Olympus are anticipating your success, dear Nephew! Now let me see if I can't help spur you along." },
			},
			ZeusMiscPickup04 =
			{
				RequiredTextLines = { "ZeusFirstPickUp" },

				{ Cue = "/VO/Zeus_0013",
					PreLineFunctionName = "BoonInteractPresentation", PreLineWait = 1.0,
					StartSound = "/Leftovers/World Sounds/MapZoomInShort", EndSound = "/SFX/ZeusBoonThunder",
					Text = "Well, my nephew, you're admittedly in quite a bind down there, but what is life without its struggles, hm? You'll make it here, eventually, I'm certain." },
			},
			ZeusMiscPickup05 =
			{
				RequiredTextLines = { "ZeusFirstPickUp" },

				{ Cue = "/VO/Zeus_0014",
					PreLineFunctionName = "BoonInteractPresentation", PreLineWait = 1.0,
					StartSound = "/Leftovers/World Sounds/MapZoomInShort", EndSound = "/SFX/ZeusBoonThunder",
					Text = "I like the fire in you, Zagreus, and I have every confidence you'll someday clamber from the shadows there into the light!" },
			},
			ZeusMiscPickup06 =
			{
				RequiredTextLines = { "ZeusFirstPickUp" },

				{ Cue = "/VO/Zeus_0015",
					PreLineFunctionName = "BoonInteractPresentation", PreLineWait = 1.0,
					StartSound = "/Leftovers/World Sounds/MapZoomInShort", EndSound = "/SFX/ZeusBoonThunder",
					Text = "Here on Olympus, Nephew, we take care of one another and support each other, quite unlike how it must be there in your father's grim domain. No wonder you intend to leave!" },
			},
			ZeusMiscPickup07 =
			{
				RequiredTextLines = { "ZeusFirstPickUp" },

				{ Cue = "/VO/Zeus_0016",
					PreLineFunctionName = "BoonInteractPresentation", PreLineWait = 1.0,
					StartSound = "/Leftovers/World Sounds/MapZoomInShort", EndSound = "/SFX/ZeusBoonThunder",
					Text = "I'd ask you offer my respects to your lord father, Zagreus, but I suspect you won't have such a chance anytime soon, considering how far you'll come with my support!" },
			},
			ZeusMiscPickup08 =
			{
				RequiredTextLines = { "ZeusFirstPickUp" },

				{ Cue = "/VO/Zeus_0017",
					PreLineFunctionName = "BoonInteractPresentation", PreLineWait = 1.0,
					StartSound = "/Leftovers/World Sounds/MapZoomInShort", EndSound = "/SFX/ZeusBoonThunder",
					Text = "Remember you've as many chances as it takes, young man, to fight your way out of the dark and join us in the splendor of Olympus!" },
			},
			ZeusMiscPickup09 =
			{
				RequiredTextLines = { "ZeusFirstPickUp" },

				{ Cue = "/VO/Zeus_0018",
					PreLineFunctionName = "BoonInteractPresentation", PreLineWait = 1.0,
					StartSound = "/Leftovers/World Sounds/MapZoomInShort", EndSound = "/SFX/ZeusBoonThunder",
					Text = "Your grim-faced father's such a spoilsport, Nephew, the way he keeps impeding your escape. Ah, well, just keep at it, hm?" },
			},
			ZeusMiscPickup10 =
			{
				RequiredTextLines = { "ZeusFirstPickUp" },

				{ Cue = "/VO/Zeus_0019",
					PreLineFunctionName = "BoonInteractPresentation", PreLineWait = 1.0,
					StartSound = "/Leftovers/World Sounds/MapZoomInShort", EndSound = "/SFX/ZeusBoonThunder",
					Text = "My greetings, young Nephew, and more importantly, my blessing and my strength be with you as you journey towards your rightful home." },
			},
			ZeusMiscPickup11 =
			{
				RequiredTextLines = { "ZeusFirstPickUp" },

				{ Cue = "/VO/Zeus_0020",
					PreLineFunctionName = "BoonInteractPresentation", PreLineWait = 1.0,
					StartSound = "/Leftovers/World Sounds/MapZoomInShort", EndSound = "/SFX/ZeusBoonThunder",
					Text = "Faith and courage, Zagreus, for each and every one of us upon Olympus is behind you all the way throughout this whole affair." },
			},
			ZeusMiscPickup12 =
			{
				RequiredTextLines = { "ZeusFirstPickUp" },

				{ Cue = "/VO/Zeus_0021",
					PreLineFunctionName = "BoonInteractPresentation", PreLineWait = 1.0,
					StartSound = "/Leftovers/World Sounds/MapZoomInShort", EndSound = "/SFX/ZeusBoonThunder",
					Text = "What can I say, young man? You may not make your father very proud, but it is just the opposite with me, now go, get out of there!" },
			},
			ZeusMiscPickup13 =
			{
				RequiredTextLines = { "ZeusFirstPickUp" },

				{ Cue = "/VO/Zeus_0022",
					PreLineFunctionName = "BoonInteractPresentation", PreLineWait = 1.0,
					StartSound = "/Leftovers/World Sounds/MapZoomInShort", EndSound = "/SFX/ZeusBoonThunder",
					Text = "Now, Nephew, how about we put both of our backs into this one, and see to it that you go farther through those depths than you have ever managed yet!" },
			},
			ZeusMiscPickup14 =
			{
				RequiredTextLines = { "ZeusFirstPickUp" },

				{ Cue = "/VO/Zeus_0023",
					PreLineFunctionName = "BoonInteractPresentation", PreLineWait = 1.0,
					StartSound = "/Leftovers/World Sounds/MapZoomInShort", EndSound = "/SFX/ZeusBoonThunder",
					Text = "Know that many mortals ask me for my blessings constantly, and I mean all the time, young Nephew, but for you! You needn't ask at all!" },
			},
			ZeusMiscPickup15 =
			{
				RequiredTextLines = { "ZeusFirstPickUp" },

				{ Cue = "/VO/Zeus_0024",
					PreLineFunctionName = "BoonInteractPresentation", PreLineWait = 1.0,
					StartSound = "/Leftovers/World Sounds/MapZoomInShort", EndSound = "/SFX/ZeusBoonThunder",
					Text = "Far be it from me to raise my hand against your father, dear Nephew! Although I do suppose old Hades has it coming, doesn't he." },
			},
			ZeusMiscPickup16 =
			{
				RequiredTextLines = { "ZeusFirstPickUp" },

				{ Cue = "/VO/Zeus_0025",
					PreLineFunctionName = "BoonInteractPresentation", PreLineWait = 1.0,
					StartSound = "/Leftovers/World Sounds/MapZoomInShort", EndSound = "/SFX/ZeusBoonThunder",
					Text = "I've every confidence in you, young man, now you remember that, and take my blessing here, and fight your way on out of there for me!" },
			},
			ZeusMiscPickup16 =
			{
				RequiredTextLines = { "ZeusFirstPickUp" },

				{ Cue = "/VO/Zeus_0026",
					PreLineFunctionName = "BoonInteractPresentation", PreLineWait = 1.0,
					StartSound = "/Leftovers/World Sounds/MapZoomInShort", EndSound = "/SFX/ZeusBoonThunder",
					Text = "Nephew, I want you to go and  show that surly Hades everything you're made of! And, I've arranged for you a little bit of help along the way!" },
			},
			ZeusMiscPickup17 =
			{
				RequiredTextLines = { "ZeusFirstPickUp" },

				{ Cue = "/VO/Zeus_0027",
					PreLineFunctionName = "BoonInteractPresentation", PreLineWait = 1.0,
					StartSound = "/Leftovers/World Sounds/MapZoomInShort", EndSound = "/SFX/ZeusBoonThunder",
					Text = "How is old Hades doing, anyway, Nephew? I suspect he's every bit as prickly as ever, whereas you are nothing of the sort!" },
			},
			ZeusMiscPickup18 =
			{
				RequiredTextLines = { "ZeusFirstPickUp" },

				{ Cue = "/VO/Zeus_0028",
					PreLineFunctionName = "BoonInteractPresentation", PreLineWait = 1.0,
					StartSound = "/Leftovers/World Sounds/MapZoomInShort", EndSound = "/SFX/ZeusBoonThunder",
					Text = "I eagerly anticipate getting to meet you face-to-face someday, dear Nephew, just as soon as you can up and out of there!" },
			},
			ZeusMiscPickup19 =
			{
				RequiredTextLines = { "ZeusFirstPickUp" },

				{ Cue = "/VO/Zeus_0029",
					PreLineFunctionName = "BoonInteractPresentation", PreLineWait = 1.0,
					StartSound = "/Leftovers/World Sounds/MapZoomInShort", EndSound = "/SFX/ZeusBoonThunder",
					Text = "Good Nephew, I return once more to lend to you my power! I'd like to see your discontented father try and stop you now!" },
			},
			ZeusMiscPickup20 =
			{
				RequiredTextLines = { "ZeusFirstPickUp" },

				{ Cue = "/VO/Zeus_0030",
					PreLineFunctionName = "BoonInteractPresentation", PreLineWait = 1.0,
					StartSound = "/Leftovers/World Sounds/MapZoomInShort", EndSound = "/SFX/ZeusBoonThunder",
					Text = "It is my solemn wish, dear Zagreus, that eventually we settle up our differences with your lord father, but for now, we fight!" },
			},
			-- relationship improved
			ZeusMiscPickup21 =
			{
				RequiredTextLines = { "ZeusGift01" },

				{ Cue = "/VO/Zeus_0033",
					PreLineFunctionName = "BoonInteractPresentation", PreLineWait = 1.0,
					StartSound = "/Leftovers/World Sounds/MapZoomInShort", EndSound = "/SFX/ZeusBoonThunder",
					Text = "Ah but if it isn't my most favored nephew, striving always toward the surface of my world. Your father cannot possibly believe he can contain you, can he?" },
			},
			ZeusMiscPickup22 =
			{
				RequiredTextLines = { "ZeusGift02" },

				{ Cue = "/VO/Zeus_0034",
					PreLineFunctionName = "BoonInteractPresentation", PreLineWait = 1.0,
					StartSound = "/Leftovers/World Sounds/MapZoomInShort", EndSound = "/SFX/ZeusBoonThunder",
					Text = "Hail, my most honorable, beloved nephew, and I bring to you the blessing of Olympus, so that you might finally get out of there already!" },
			},
		},

		BoughtTextLines =
		{
			ZeusLootBought01 =
			{
				PlayOnce = true,

				{ Cue = "/VO/Zeus_0049",
					PreLineFunctionName = "BoonInteractPresentation", PreLineWait = 1.0,
					StartSound = "/Leftovers/World Sounds/MapZoomInShort", EndSound = "/SFX/ZeusBoonThunder",
					Text = "I see the boatman of the Underworld has found the means to reach you with my blessing, Nephew. Such strange alliances we forge these days!" },
			},
			ZeusLootBought02 =
			{
				PlayOnce = true,

				{ Cue = "/VO/Zeus_0050",
					PreLineFunctionName = "BoonInteractPresentation", PreLineWait = 1.0,
					StartSound = "/Leftovers/World Sounds/MapZoomInShort", EndSound = "/SFX/ZeusBoonThunder",
					Text = "Why here I am, young man, in such strange circumstances I might add! Luckily the boatman Charon is much easier to get ahold of than your father!" },
			},
		},

		RejectionTextLines =
		{
			ZeusRejection01 =
			{
				{ Cue = "/VO/Zeus_0051",
					PreLineFunctionName = "BoonInteractPresentation", PreLineWait = 1.0,
					StartSound = "/Leftovers/World Sounds/MapZoomInShort", EndSound = "/SFX/ZeusBoonThunder",
					Text = "My blessing isn't good enough for you, is that the way of it, young man? How impetuous of you. I never!" },
			},
			ZeusRejection02 =
			{
				{ Cue = "/VO/Zeus_0052",
					PreLineFunctionName = "BoonInteractPresentation", PreLineWait = 1.0,
					StartSound = "/Leftovers/World Sounds/MapZoomInShort", EndSound = "/SFX/ZeusBoonThunder",
					Text = "It isn't wise to go against me, Nephew, both in matters large and small. I am not known for being charitable to the insolent." },
			},
			ZeusRejection03 =
			{
				{ Cue = "/VO/Zeus_0053",
					PreLineFunctionName = "BoonInteractPresentation", PreLineWait = 1.0,
					StartSound = "/Leftovers/World Sounds/MapZoomInShort", EndSound = "/SFX/ZeusBoonThunder",
					Text = "Perhaps you have defied me here in jest, young man, though in such cases pertinent to my authority, you'll find I lack a sense of humor." },
			},
			ZeusRejection04 =
			{
				{ Cue = "/VO/Zeus_0054",
					PreLineFunctionName = "BoonInteractPresentation", PreLineWait = 1.0,
					StartSound = "/Leftovers/World Sounds/MapZoomInShort", EndSound = "/SFX/ZeusBoonThunder",
					Text = "Audacity runs in our family, Zagreus, but my advice to you is that you keep it carefully suppressed in your relationship with me." },
			},
			ZeusRejection05 =
			{
				{ Cue = "/VO/Zeus_0055",
					PreLineFunctionName = "BoonInteractPresentation", PreLineWait = 1.0,
					StartSound = "/Leftovers/World Sounds/MapZoomInShort", EndSound = "/SFX/ZeusBoonThunder",
					Text = "What have I done, good Nephew, to deserve such scorn? Your lapse in judgment here is not so easy to forgive, yet easily punished." },
			},
			ZeusRejection06 =
			{
				{ Cue = "/VO/Zeus_0056",
					PreLineFunctionName = "BoonInteractPresentation", PreLineWait = 1.0,
					StartSound = "/Leftovers/World Sounds/MapZoomInShort", EndSound = "/SFX/ZeusBoonThunder",
					Text = "Your father likewise turned his back on me before, Nephew, and we both know what has become of him. I'd caution you against this." },
			},
		},

		RejectionVoiceLines =
		{
			RandomRemaining = true,
			BreakIfPlayed = true,
			PreLineWait = 1.0,
			RequiredEncounters = { "DevotionTest", },
			SuccessiveChanceToPlay = 0.5,

			-- Sorry, Lord Zeus.
			{ Cue = "/VO/ZagreusField_0164" },
			-- Did what I had to do.
			{ Cue = "/VO/ZagreusField_0408", RequiredPlayed = { "/VO/ZagreusField_0164" } },
			-- He'll get over it.
			{ Cue = "/VO/ZagreusField_0409", RequiredPlayed = { "/VO/ZagreusField_0164" } },
			-- Damned either way I guess.
			{ Cue = "/VO/ZagreusField_0167", RequiredPlayed = { "/VO/ZagreusField_0164" } },
			-- So that's the way it is then.
			{ Cue = "/VO/ZagreusField_0168", RequiredPlayed = { "/VO/ZagreusField_0164" } },
		},

		MakeUpTextLines =
		{
			ZeusMakeUp01 =
			{
				{ Cue = "/VO/Zeus_0057",
					PreLineFunctionName = "BoonInteractPresentation", PreLineWait = 1.0,
					StartSound = "/Leftovers/World Sounds/MapZoomInShort", EndSound = "/SFX/ZeusBoonThunder",
					Text = "Ah very well, good show, young man, and I think I shall let you off the hook, and take you back under my wing for now." },
			},
			ZeusMakeUp02 =
			{
				{ Cue = "/VO/Zeus_0058",
					PreLineFunctionName = "BoonInteractPresentation", PreLineWait = 1.0,
					StartSound = "/Leftovers/World Sounds/MapZoomInShort", EndSound = "/SFX/ZeusBoonThunder",
					Text = "Commendable of you to live through that, and I suspect you shall think twice next time before so brazenly defying me, won't you?" },
			},
			ZeusMakeUp03 =
			{
				{ Cue = "/VO/Zeus_0059",
					PreLineFunctionName = "BoonInteractPresentation", PreLineWait = 1.0,
					StartSound = "/Leftovers/World Sounds/MapZoomInShort", EndSound = "/SFX/ZeusBoonThunder",
					Text = "Now, now, no need to hold such grudges any longer I suppose, but you just mind yourself around your Uncle Zeus." },
			},
			ZeusMakeUp04 =
			{
				{ Cue = "/VO/Zeus_0060",
					PreLineFunctionName = "BoonInteractPresentation", PreLineWait = 1.0,
					StartSound = "/Leftovers/World Sounds/MapZoomInShort", EndSound = "/SFX/ZeusBoonThunder",
					Text = "Do not spurn me again like that, do you hear me, young man? I think you do, so let's put this to bed and move along." },
			},
			ZeusMakeUp05 =
			{
				{ Cue = "/VO/Zeus_0061",
					PreLineFunctionName = "BoonInteractPresentation", PreLineWait = 1.0,
					StartSound = "/Leftovers/World Sounds/MapZoomInShort", EndSound = "/SFX/ZeusBoonThunder",
					Text = "Oh Nephew but I simply can't stay wrathful toward you, much as I might try! Though better not to tempt me, just in case." },
			},
			ZeusMakeUp06 =
			{
				{ Cue = "/VO/Zeus_0062",
					PreLineFunctionName = "BoonInteractPresentation", PreLineWait = 1.0,
					StartSound = "/Leftovers/World Sounds/MapZoomInShort", EndSound = "/SFX/ZeusBoonThunder",
					Text = "All right, all right, let's call the score between us settled up for now. Just don't go spurning me again, you understand?" },
			},
		},

		GiftTextLineSets =
		{
			-- gives gift in exchange
			ZeusGift01 =
			{
				PlayOnce = true,
				{ Cue = "/VO/ZagreusHome_0121", Portrait = "Portrait_Zag_Default_01", Speaker = "CharProtag",
					PreLineAnim = "ZagreusTalkDenialStart", PreLineAnimTarget = "Hero",
					PostLineAnim = "ZagreusTalkDenialReturnToIdle", PostLineAnimTarget = "Hero",
					PostLineFunctionName = "BoonInteractPresentation",
					Text = "Lord Zeus, erm, Uncle, please, accept this offering, and all my gratitude." },
				{ Cue = "/VO/Zeus_0068",
					PortraitExitWait = 1.0,
					StartSound = "/Leftovers/World Sounds/MapZoomInShort", EndSound = "/SFX/ZeusBoonThunder",
					Text = "Goodness, Nephew, that's an offering, indeed! I'm thankful for your piety to me, and as a show of generosity to you, in turn, I present this!" },
			},
			ZeusGift02 =
			{
				PlayOnce = true,
				RequiredTextLines = { "ZeusGift01", },
				{ Cue = "/VO/ZagreusHome_0527", Portrait = "Portrait_Zag_Default_01", Speaker = "CharProtag",
					PreLineAnim = "ZagreusTalkDenialStart", PreLineAnimTarget = "Hero",
					PostLineAnim = "ZagreusTalkDenialReturnToIdle", PostLineAnimTarget = "Hero",
					PostLineFunctionName = "BoonInteractPresentation",
					Text = "I thank you, my Lord Uncle Zeus, for your benevolence and your thunderous might." },
				{ Cue = "/VO/Zeus_0063",
					PortraitExitWait = 1.0,
					StartSound = "/Leftovers/World Sounds/MapZoomInShort", EndSound = "/SFX/ZeusBoonThunder",
					Text = "You honor me, young man, as well you should, for I am ruler of Olympus, am I not? Such courtesies are shown me constantly, yet I appreciate them all." },
			},
			ZeusGift03 =
			{
				PlayOnce = true,
				RequiredTextLines = { "ZeusGift02", },
				{ Cue = "/VO/ZagreusHome_0528", Portrait = "Portrait_Zag_Default_01", Speaker = "CharProtag",
					PreLineAnim = "ZagreusTalkDenialStart", PreLineAnimTarget = "Hero",
					PostLineAnim = "ZagreusTalkDenialReturnToIdle", PostLineAnimTarget = "Hero",
					PostLineFunctionName = "BoonInteractPresentation",
					Text = "Lord Zeus, I bid you please accept my humble offering, for all you've done for me." },
				{ Cue = "/VO/Zeus_0064",
					PortraitExitWait = 1.0,
					StartSound = "/Leftovers/World Sounds/MapZoomInShort", EndSound = "/SFX/ZeusBoonThunder",
					Text = "Why that is rather generous of you, and I am grateful for it, Nephew! How good of you to make attempts at reciprocity!" },
			},
			ZeusGift04 =
			{
				PlayOnce = true,
				RequiredTextLines = { "ZeusGift03", },
				{ Cue = "/VO/ZagreusHome_0529", Portrait = "Portrait_Zag_Default_01", Speaker = "CharProtag",
					PreLineAnim = "ZagreusTalkDenialStart", PreLineAnimTarget = "Hero",
					PostLineAnim = "ZagreusTalkDenialReturnToIdle", PostLineAnimTarget = "Hero",
					PostLineFunctionName = "BoonInteractPresentation",
					Text = "This offering is but a trifle, Uncle Zeus, for all your magnanimity." },
				{ Cue = "/VO/Zeus_0065",
					PortraitExitWait = 1.0,
					StartSound = "/Leftovers/World Sounds/MapZoomInShort", EndSound = "/SFX/ZeusBoonThunder",
					Text = "So fine a gift again, my dear Nephew? Would that my sons and daughters on Olympus here would show me such respect from time to time!" },
			},
		},

		GiftGivenVoiceLines =
		{
			BreakIfPlayed = true,
			PreLineWait = 1.0,
			PlayFromTarget = true,

			-- My thanks, Lord Uncle Zeus.
			{ Cue = "/VO/ZagreusHome_0322" },
		},
	},

	-- Ares
	AresUpgrade =
	{
		InheritFrom = { "BaseLoot", "BaseSoundPackage" },
		CanReceiveGift = true,
		AlwaysShowDefaultUseText = true,
		Weight = 10,
		Icon = "BoonSymbolAres",
		DoorIcon = "BoonSymbolAresIsometric",
		Color = { 255, 0, 0, 255 },
		LightingColor = {255, 94, 73, 255},
		LootColor = {255, 20, 0, 255},

		PriorityUpgrades = {"AresWeaponTrait", "AresSecondaryTrait", "AresRushTrait", "AresRangedTrait"},
		WeaponUpgrades = {"AresWeaponTrait", "AresRushTrait", "AresRangedTrait", "AresSecondaryTrait" },
		Traits = { "IncreasedDamageTrait", "AresRetaliateTrait" },
		Consumables = { },

		LinkedUpgrades =
		{
			AresAoETrait=
			{
				OneOf = { "AresRangedTrait", "AresRushTrait" },
			},
			AresHomingTrait =
			{
				OneOf = { "AresRangedTrait" },
			},
			AresDragTrait =
			{
				OneOf = { "AresAoETrait", "AresHomingTrait" }
			}
		},

		Speaker = "NPC_Ares_01",
		Portrait = "Portrait_Ares_Default_01",
		Gender = "Male",
		SpawnSound = "/SFX/AresBoonBattle",
		FlavorTextIds =
		{
			"AresUpgrade_FlavorText01",
			"AresUpgrade_FlavorText02",
			"AresUpgrade_FlavorText03",
		},

		OnSpawnVoiceLines =
		{
			BreakIfPlayed = true,
			RandomRemaining = true,
			PlayOnceThisRun = true,
			PreLineWait = 0.85,
			ChanceToPlay = 0.33,
			RequiredTextLines = { "AresFirstPickUp" },
			RequiredFalseEncounters = { "DevotionTest", "DevotionTestTartarus", "DevotionTestAsphodel", "Shop" },
			ThreadName = "RoomThread",

			-- Lord Ares...
			{ Cue = "/VO/ZagreusField_0688" },
			-- Hello, Lord Ares...
			{ Cue = "/VO/ZagreusField_0689" },
		},

		PriorityPickupTextLineSets =
		{
			-- about other gods
			AresAboutZeus01 =
			{
				PlayOnce = true,
				RequiredTextLines = { "ZeusFirstPickUp", "PoseidonFirstPickUp", "AthenaFirstPickUp", "AphroditeFirstPickUp", "AresFirstPickUp", "ArtemisFirstPickUp" },
				RequiredGodLoot = "ZeusUpgrade",

				{ Cue = "/VO/Ares_0031",
					PreLineFunctionName = "BoonInteractPresentation", PreLineWait = 1.0,
					StartSound = "/Leftovers/World Sounds/MapZoomInShort", EndSound = "/SFX/AresBoonBattle",
					Text = "Lord Zeus has gotten to you first, I see? My father's gifts are generous, indeed, though I think I can help in my own way." },
			},
			AresAboutPoseidon01 =
			{
				PlayOnce = true,
				RequiredTextLines = { "ZeusFirstPickUp", "PoseidonFirstPickUp", "AthenaFirstPickUp", "AphroditeFirstPickUp", "AresFirstPickUp", "ArtemisFirstPickUp" },
				RequiredGodLoot = "PoseidonUpgrade",

				{ Cue = "/VO/Ares_0032",
					PreLineFunctionName = "BoonInteractPresentation", PreLineWait = 1.0,
					StartSound = "/Leftovers/World Sounds/MapZoomInShort", EndSound = "/SFX/AresBoonBattle",
					Text = "The blessing of your uncle Lord Poseidon might have helped you to this point, but here: My gift shall see you further still." },
			},
			AresAboutAthena01 =
			{
				PlayOnce = true,
				RequiredTextLines = { "ZeusFirstPickUp", "PoseidonFirstPickUp", "AthenaFirstPickUp", "AphroditeFirstPickUp", "AresFirstPickUp", "ArtemisFirstPickUp" },
				RequiredGodLoot = "AthenaUpgrade",

				{ Cue = "/VO/Ares_0035",
					PreLineFunctionName = "BoonInteractPresentation", PreLineWait = 1.0,
					StartSound = "/Leftovers/World Sounds/MapZoomInShort", EndSound = "/SFX/AresBoonBattle",
					Text = "You bear the blessing of Athena, yes? She would protect you from your enemies, whilst I would rather that you slay them, and be done." },
			},
			AresAboutAphrodite01 =
			{
				PlayOnce = true,
				RequiredTextLines = { "ZeusFirstPickUp", "PoseidonFirstPickUp", "AthenaFirstPickUp", "AphroditeFirstPickUp", "AresFirstPickUp", "ArtemisFirstPickUp" },
				RequiredGodLoot = "AphroditeUpgrade",

				{ Cue = "/VO/Ares_0030",
					PreLineFunctionName = "BoonInteractPresentation", PreLineWait = 1.0,
					StartSound = "/Leftovers/World Sounds/MapZoomInShort", EndSound = "/SFX/AresBoonBattle",
					Text = "Hm I see you have my sister Aphrodite's blessing there already. Love and death, together, hand in hand? Sounds most agreeable to me." },
			},
			AresAboutArtemis01 =
			{
				PlayOnce = true,
				RequiredTextLines = { "ZeusFirstPickUp", "PoseidonFirstPickUp", "AthenaFirstPickUp", "AphroditeFirstPickUp", "AresFirstPickUp", "ArtemisFirstPickUp" },
				RequiredGodLoot = "ArtemisUpgrade",

				{ Cue = "/VO/Ares_0034",
					PreLineFunctionName = "BoonInteractPresentation", PreLineWait = 1.0,
					StartSound = "/Leftovers/World Sounds/MapZoomInShort", EndSound = "/SFX/AresBoonBattle",
					Text = "So Artemis my lonely half-sister got to you first? She merely helps you hunt, whilst I shall help you kill. Observe." },
			},
			AresAboutDionysus01 =
			{
				PlayOnce = true,
				RequiredTextLines = { "ZeusFirstPickUp", "PoseidonFirstPickUp", "AthenaFirstPickUp", "AphroditeFirstPickUp", "AresFirstPickUp", "ArtemisFirstPickUp" },
				RequiredGodLoot = "DionysusUpgrade",

				{ Cue = "/VO/Ares_0033",
					PreLineFunctionName = "BoonInteractPresentation", PreLineWait = 1.0,
					StartSound = "/Leftovers/World Sounds/MapZoomInShort", EndSound = "/SFX/AresBoonBattle",
					Text = "That drunkard Dionysus cannot help you near as much as I, my hell-born kin. Compare the gift he gave to what I offer you." },
			},

			AresKillProgress01 =
			{
				PlayOnce = true,
				RequiredTextLines = { "AresFirstPickUp" },
				RequiredMinTotalKills = 100,

				{ Cue = "/VO/Ares_0036",
					PreLineFunctionName = "BoonInteractPresentation", PreLineWait = 1.0,
					StartSound = "/Leftovers/World Sounds/MapZoomInShort", EndSound = "/SFX/AresBoonBattle",
					Text = "Did you happen to know, my kin, that you have slain more than a hundred foes since you began your quest? You have, for I am keeping count. And I am most impressed!" },
			},

			AresRunProgress01 =
			{
				PlayOnce = true,
				RequiredTextLines = { "AresFirstPickUp" },
				RequiredRoomLastRun = "B_Intro",

				{ Cue = "/VO/Ares_0037",
					PreLineFunctionName = "BoonInteractPresentation", PreLineWait = 1.0,
					StartSound = "/Leftovers/World Sounds/MapZoomInShort", EndSound = "/SFX/AresBoonBattle",
					Text = "You traveled rather far down there since last we met, my kin. And that means you have dealt incalculable death. I must commend you thus." },
			},

			AresBackstory01 =
			{
				PlayOnce = true,
				RequiredTextLines = { "AresFirstPickUp", "HadesPostFlashback01" },

				{ Cue = "/VO/Ares_0038",
					PreLineFunctionName = "BoonInteractPresentation", PreLineWait = 1.0,
					StartSound = "/Leftovers/World Sounds/MapZoomInShort", EndSound = "/SFX/AresBoonBattle",
					Text = "Know that I admire your Lord Father very much. For his grim work lets me continue mine. I trust that one day you shall settle your dispute." },
			},

			AresPostFlashback01 =
			{
				PlayOnce = true,
				RequiredTextLines = { "AresFirstPickUp", "Flashback_Mother_01" },

				{ Cue = "/VO/Ares_0040",
					PreLineFunctionName = "BoonInteractPresentation", PreLineWait = 1.0,
					StartSound = "/Leftovers/World Sounds/MapZoomInShort", EndSound = "/SFX/AresBoonBattle",
					Text = "You are the son of Night herself, they say? A fascinating character. Ill-liked upon Olympus, although I myself have always longed to meet her." },
			},

			AresHasWeapon01 =
			{
				PlayOnce = true,
				RequiredTextLines = { "AresFirstPickUp" },
				RequiredWeapon = "SpearWeapon",

				{ Cue = "/VO/Ares_0063",
					PreLineFunctionName = "BoonInteractPresentation", PreLineWait = 1.0,
					StartSound = "/Leftovers/World Sounds/MapZoomInShort", EndSound = "/SFX/AresBoonBattle",
					Text = "You bear Varatha, the Eternal Spear...! I thought it lost! Have you any idea how many lives it drank during your father's glory days?" },
			},
			AresHasWeapon02 =
			{
				PlayOnce = true,
				RequiredTextLines = { "AresFirstPickUp" },
				RequiredWeapon = "BowWeapon",

				{ Cue = "/VO/Ares_0064",
					PreLineFunctionName = "BoonInteractPresentation", PreLineWait = 1.0,
					StartSound = "/Leftovers/World Sounds/MapZoomInShort", EndSound = "/SFX/AresBoonBattle",
					Text = "Ah, you wield Coronacht, the Heart-Seeker. It pierced three Titans in one shot back in the war amongst our kind. Please do take care of it!" },
			},
			AresHasWeapon03 =
			{
				PlayOnce = true,
				RequiredTextLines = { "AresFirstPickUp" },
				RequiredWeapon = "ShieldWeapon",

				{ Cue = "/VO/Ares_0065",
					PreLineFunctionName = "BoonInteractPresentation", PreLineWait = 1.0,
					StartSound = "/Leftovers/World Sounds/MapZoomInShort", EndSound = "/SFX/AresBoonBattle",
					Text = "You have the Shield of Chaos, Aegis... quite unlike the one my good sister Athena likes to flash around. You have much better taste." },
			},

			AresLowHealth01 =
			{
				PlayOnce = true,
				RequiredTextLines = { "AresFirstPickUp" },
				RequiredMaxHealthFraction = 0.25,

				{ Cue = "/VO/Ares_0066",
					PreLineFunctionName = "BoonInteractPresentation", PreLineWait = 1.0,
					StartSound = "/Leftovers/World Sounds/MapZoomInShort", EndSound = "/SFX/AresBoonBattle",
					Text = "You seem to be upon the verge of death, my friend. I cannot wait to hear of it! The experience of death, time after time! You are one of a kind!" },
			},
			AresLowHealth02 =
			{
				PlayOnce = true,
				RequiredTextLines = { "AresFirstPickUp" },
				RequiredMaxHealthFraction = 0.25,

				{ Cue = "/VO/Ares_0067",
					PreLineFunctionName = "BoonInteractPresentation", PreLineWait = 1.0,
					StartSound = "/Leftovers/World Sounds/MapZoomInShort", EndSound = "/SFX/AresBoonBattle",
					Text = "Ah, my kin, but you have suffered terribly to come this far. No matter, for we soon shall pay your enemies in kind." },
			},
		},

		PickupTextLineSets =
		{
			AresFirstPickUp =
			{
				PlayOnce = true,
				RequiredTextLines = { "AthenaFirstPickUp", },
				{ Cue = "/VO/ZagreusField_0789", Portrait = "Portrait_Zag_Default_01", Speaker = "CharProtag",
					PreLineThreadedFunctionName = "PowerWordPresentation", PreLineThreadedFunctionArgs = { WaitTime = 3.48 },
					PostLineAnim = "ZagreusInteractEquip", PostLineAnimTarget = "Hero", PostLineFunctionName = "BoonInteractPresentation",
					Text = "This one was bound to show up I guess. In the name of Hades! Olympus! I accept this message." },
				{ Cue = "/VO/Ares_0002",
					PortraitExitWait = 1.7,
					PreContentSound = "/Leftovers/Menu Sounds/TextReveal2",
					EndSound = "/SFX/AresBoonBattle",
					Text = "You've got quite the fighting spirit in you there, I have to say. Most intriguing, and yet no surprise for someone born in hell itself. You come on out of there, and tell me all about it. I'm a fellow student of death, you see." },
				--[[
				{ Cue = "/VO/ZagreusField_0790", Portrait = "Portrait_Zag_Default_01", Speaker = "CharProtag",
					Text = "With your power, Lord Ares, maybe I'll get out of here yet." },
					]]--
			},
			AresMiscPickup01 =
			{
				RequiredTextLines = { "AresFirstPickUp" },

				{ Cue = "/VO/Ares_0004",
					PreLineFunctionName = "BoonInteractPresentation", PreLineWait = 1.0,
					StartSound = "/Leftovers/World Sounds/MapZoomInShort", EndSound = "/SFX/AresBoonBattle",
					Text = "I must say you deal death rather exquisitely. Though, perhaps I could be of some further assistance in such matters, yes?" },
			},
			AresMiscPickup02 =
			{
				RequiredTextLines = { "AresFirstPickUp" },

				{ Cue = "/VO/Ares_0005",
					PreLineFunctionName = "BoonInteractPresentation", PreLineWait = 1.0,
					StartSound = "/Leftovers/World Sounds/MapZoomInShort", EndSound = "/SFX/AresBoonBattle",
					Text = "Ah, I figured that you must have been the source of all that bloodshed underneath the earth. Let me see if I can make your death-dealing a little more efficient." },
			},

			AresMiscPickup03 =
			{
				RequiredTextLines = { "AresFirstPickUp" },

				{ Cue = "/VO/Ares_0006",
					PreLineFunctionName = "BoonInteractPresentation", PreLineWait = 1.0,
					StartSound = "/Leftovers/World Sounds/MapZoomInShort", EndSound = "/SFX/AresBoonBattle",
					Text = "Well, my hell-born kin, my blessing now is yours to do with as you wish; provided you inflict a little suffering for me?" },
			},
			AresMiscPickup04 =
			{
				RequiredTextLines = { "AresFirstPickUp" },

				{ Cue = "/VO/Ares_0007",
					PreLineFunctionName = "BoonInteractPresentation", PreLineWait = 1.0,
					StartSound = "/Leftovers/World Sounds/MapZoomInShort", EndSound = "/SFX/AresBoonBattle",
					Text = "I've just the thing for you this time, my friend. May I present my instruments of pain?" },
			},
			AresMiscPickup05 =
			{
				RequiredTextLines = { "AresFirstPickUp" },

				{ Cue = "/VO/Ares_0008",
					PreLineFunctionName = "BoonInteractPresentation", PreLineWait = 1.0,
					StartSound = "/Leftovers/World Sounds/MapZoomInShort", EndSound = "/SFX/AresBoonBattle",
					Text = "I surely hope your bloodshed's going well, and long that there shall be no end to it. I am, as ever, here to serve your benefit." },
			},
			AresMiscPickup06 =
			{
				RequiredTextLines = { "AresFirstPickUp" },

				{ Cue = "/VO/Ares_0009",
					PreLineFunctionName = "BoonInteractPresentation", PreLineWait = 1.0,
					StartSound = "/Leftovers/World Sounds/MapZoomInShort", EndSound = "/SFX/AresBoonBattle",
					Text = "How fares your endless war against the dead? Let it be known that I am happy to take sides in such affairs. Please, I insist!" },
			},
			AresMiscPickup07 =
			{
				RequiredTextLines = { "AresFirstPickUp" },

				{ Cue = "/VO/Ares_0010",
					PreLineFunctionName = "BoonInteractPresentation", PreLineWait = 1.0,
					StartSound = "/Leftovers/World Sounds/MapZoomInShort", EndSound = "/SFX/AresBoonBattle",
					Text = "Death rears its head in all too many forms, I'm sure you know. Though you may never find them all, I nonetheless encourage you to try." },
			},

			AresMiscPickup08 =
			{
				RequiredTextLines = { "AresFirstPickUp" },

				{ Cue = "/VO/Ares_0011",
					PreLineFunctionName = "BoonInteractPresentation", PreLineWait = 1.0,
					StartSound = "/Leftovers/World Sounds/MapZoomInShort", EndSound = "/SFX/AresBoonBattle",
					Text = "The wretched dead you face perhaps forget themselves. Go, then, remind them of the agony which brought them to your realm." },
			},
			AresMiscPickup09 =
			{
				RequiredTextLines = { "AresFirstPickUp" },

				{ Cue = "/VO/Ares_0012",
					PreLineFunctionName = "BoonInteractPresentation", PreLineWait = 1.0,
					StartSound = "/Leftovers/World Sounds/MapZoomInShort", EndSound = "/SFX/AresBoonBattle",
					Text = "Life and death are inextricable, and war is often what connects the two. Don't you agree?" },
			},
			AresMiscPickup10 =
			{
				RequiredTextLines = { "AresFirstPickUp" },

				{ Cue = "/VO/Ares_0013",
					PreLineFunctionName = "BoonInteractPresentation", PreLineWait = 1.0,
					StartSound = "/Leftovers/World Sounds/MapZoomInShort", EndSound = "/SFX/AresBoonBattle",
					Text = "This world has a limitless capacity for pain; and so, it truly is no inconvenience to help you to bring out a little more." },
			},
			AresMiscPickup11 =
			{
				RequiredTextLines = { "AresFirstPickUp" },

				{ Cue = "/VO/Ares_0014",
					PreLineFunctionName = "BoonInteractPresentation", PreLineWait = 1.0,
					StartSound = "/Leftovers/World Sounds/MapZoomInShort", EndSound = "/SFX/AresBoonBattle",
					Text = "The living and the dead alike desire what I represent. Their appetite for bloodshed cannot easily be sated. A goal to strive for, no?" },
			},
			AresMiscPickup12 =
			{
				RequiredTextLines = { "AresFirstPickUp" },

				{ Cue = "/VO/Ares_0015",
					PreLineFunctionName = "BoonInteractPresentation", PreLineWait = 1.0,
					StartSound = "/Leftovers/World Sounds/MapZoomInShort", EndSound = "/SFX/AresBoonBattle",
					Text = "Perhaps the dead you stand against have long forgotten the experience of anguish and despair. I trust that you shall soon remind them for me?" },
			},
			AresMiscPickup13 =
			{
				RequiredTextLines = { "AresFirstPickUp" },

				{ Cue = "/VO/Ares_0016",
					PreLineFunctionName = "BoonInteractPresentation", PreLineWait = 1.0,
					StartSound = "/Leftovers/World Sounds/MapZoomInShort", EndSound = "/SFX/AresBoonBattle",
					Text = "Beautiful, isn't it? The strife which follows you. You have a real knack for this, and I for one am happy to assist." },
			},
			AresMiscPickup14 =
			{
				RequiredTextLines = { "AresFirstPickUp" },

				{ Cue = "/VO/Ares_0017",
					PreLineFunctionName = "BoonInteractPresentation", PreLineWait = 1.0,
					StartSound = "/Leftovers/World Sounds/MapZoomInShort", EndSound = "/SFX/AresBoonBattle",
					Text = "Some would question the destruction which you sow, but I shall never do so. I fully understand your impulses. Allow me to indulge them." },
			},
			AresMiscPickup15 =
			{
				RequiredTextLines = { "AresFirstPickUp" },

				{ Cue = "/VO/Ares_0018",
					PreLineFunctionName = "BoonInteractPresentation", PreLineWait = 1.0,
					StartSound = "/Leftovers/World Sounds/MapZoomInShort", EndSound = "/SFX/AresBoonBattle",
					Text = "Not once has your Lord Father thanked me for delivering vast portions of his clientele. Surely you shall be more grateful for my gifts." },
			},
			AresMiscPickup16 =
			{
				RequiredTextLines = { "AresFirstPickUp" },

				{ Cue = "/VO/Ares_0019",
					PreLineFunctionName = "BoonInteractPresentation", PreLineWait = 1.0,
					StartSound = "/Leftovers/World Sounds/MapZoomInShort", EndSound = "/SFX/AresBoonBattle",
					Text = "Do you suppose the dead feel pain unlike the living? This is for me an endless fascination, so go on, and give me more to think about." },
			},
			AresMiscPickup17 =
			{
				RequiredTextLines = { "AresFirstPickUp" },

				{ Cue = "/VO/Ares_0020",
					PreLineFunctionName = "BoonInteractPresentation", PreLineWait = 1.0,
					StartSound = "/Leftovers/World Sounds/MapZoomInShort", EndSound = "/SFX/AresBoonBattle",
					Text = "As you continue waging war against the dead, I gladly lend you my support; family to family, no questions asked." },
			},
			AresMiscPickup18 =
			{
				RequiredTextLines = { "AresFirstPickUp" },

				{ Cue = "/VO/Ares_0042",
					PreLineFunctionName = "BoonInteractPresentation", PreLineWait = 1.0,
					StartSound = "/Leftovers/World Sounds/MapZoomInShort", EndSound = "/SFX/AresBoonBattle",
					Text = "It is a veritable crime your father distances himself from all the rest of us. It is fortunate that you yourself are not so disagreeable." },
			},
			-- relationship improved
			AresPostGiftPickup01 =
			{
				RequiredTextLines = { "AresGift01", },

				{ Cue = "/VO/Ares_0028",
					PreLineFunctionName = "BoonInteractPresentation", PreLineWait = 1.0,
					StartSound = "/Leftovers/World Sounds/MapZoomInShort", EndSound = "/SFX/AresBoonBattle",
					Text = "Ah, my favorite Underworld death-dealer. I so look forward to the pain you shall inflict this time around." },
			},
			AresPostGiftPickup02 =
			{
				RequiredTextLines = { "AresGift02", },

				{ Cue = "/VO/Ares_0029",
					PreLineFunctionName = "BoonInteractPresentation", PreLineWait = 1.0,
					StartSound = "/Leftovers/World Sounds/MapZoomInShort", EndSound = "/SFX/AresBoonBattle",
					Text = "Would that a sudden scourge of war would help you out of your predicament. Why, I would stir one up for you without a second thought." },
			},
		},

		BoughtTextLines =
		{
			AresLootBought01 =
			{
				PlayOnce = true,

				{ Cue = "/VO/Ares_0043",
					PreLineFunctionName = "BoonInteractPresentation", PreLineWait = 1.0,
					StartSound = "/Leftovers/World Sounds/MapZoomInShort", EndSound = "/SFX/AresBoonBattle",
					Text = "I knew that foul boatman would come through, and you would find among his wares this gift!" },
			},
			AresLootBought02 =
			{
				PlayOnce = true,

				{ Cue = "/VO/Ares_0044",
					PreLineFunctionName = "BoonInteractPresentation", PreLineWait = 1.0,
					StartSound = "/Leftovers/World Sounds/MapZoomInShort", EndSound = "/SFX/AresBoonBattle",
					Text = "I give to you this token of respect, buried though it must have been within the boatman's hoard." },
			},
		},

		RejectionTextLines =
		{
			AresRejection01 =
			{
				{ Cue = "/VO/Ares_0003",
					PreLineFunctionName = "BoonInteractPresentation", PreLineWait = 1.0,
					StartSound = "/Leftovers/World Sounds/MapZoomInShort", EndSound = "/SFX/AresBoonBattle",
					Text = "You reject my generous offering of aid? Heh. You must not know me very well. Death shall come, regardless, either to your enemies, or you." },
			},
			AresRejection02 =
			{
				{ Cue = "/VO/Ares_0045",
					PreLineFunctionName = "BoonInteractPresentation", PreLineWait = 1.0,
					StartSound = "/Leftovers/World Sounds/MapZoomInShort", EndSound = "/SFX/AresBoonBattle",
					Text = "You would deny such aid as I would offer you? How rather disappointing. You've more to learn about the art of dealing death, it seems." },
			},
			AresRejection03 =
			{
				{ Cue = "/VO/Ares_0046",
					PreLineFunctionName = "BoonInteractPresentation", PreLineWait = 1.0,
					StartSound = "/Leftovers/World Sounds/MapZoomInShort", EndSound = "/SFX/AresBoonBattle",
					Text = "An incorrect decision, there, my kin, to side against me thus. Blood needs be shed, and yours is going to suffice." },
			},
			AresRejection04 =
			{
				{ Cue = "/VO/Ares_0047",
					PreLineFunctionName = "BoonInteractPresentation", PreLineWait = 1.0,
					StartSound = "/Leftovers/World Sounds/MapZoomInShort", EndSound = "/SFX/AresBoonBattle",
					Text = "It seems unwise of you to thus dismiss my offering. Suffer, then, a while by my hand." },
			},
			AresRejection05 =
			{
				{ Cue = "/VO/Ares_0048",
					PreLineFunctionName = "BoonInteractPresentation", PreLineWait = 1.0,
					StartSound = "/Leftovers/World Sounds/MapZoomInShort", EndSound = "/SFX/AresBoonBattle",
					Text = "Your choice leaves much to be desired here, my kin. My temper I shall keep in check, but only barely so." },
			},
		},

		RejectionVoiceLines =
		{
			RandomRemaining = true,
			BreakIfPlayed = true,
			PreLineWait = 1.0,
			RequiredEncounters = { "DevotionTest", },
			SuccessiveChanceToPlay = 0.5,

			-- Apologies, Lord Ares.
			{ Cue = "/VO/ZagreusField_0405", RequiredPlayed = { "/VO/ZagreusField_0405" } },
			-- Did what I had to do.
			{ Cue = "/VO/ZagreusField_0408", RequiredPlayed = { "/VO/ZagreusField_0405" } },
			-- He'll get over it.
			{ Cue = "/VO/ZagreusField_0409", RequiredPlayed = { "/VO/ZagreusField_0405" } },
			-- Damned either way I guess.
			{ Cue = "/VO/ZagreusField_0167", RequiredPlayed = { "/VO/ZagreusField_0405" } },
			-- So that's the way it is then.
			{ Cue = "/VO/ZagreusField_0168", RequiredPlayed = { "/VO/ZagreusField_0405" } },
		},

		MakeUpTextLines =
		{
			AresMakeUp01 =
			{
				{ Cue = "/VO/Ares_0049",
					PreLineFunctionName = "BoonInteractPresentation", PreLineWait = 1.0,
					StartSound = "/Leftovers/World Sounds/MapZoomInShort", EndSound = "/SFX/AresBoonBattle",
					Text = "A sacrifice in blood is fully paid, and we are squared away. Though think you twice next time before you cross me, hm?" },
			},
			AresMakeUp02 =
			{
				{ Cue = "/VO/Ares_0050",
					PreLineFunctionName = "BoonInteractPresentation", PreLineWait = 1.0,
					StartSound = "/Leftovers/World Sounds/MapZoomInShort", EndSound = "/SFX/AresBoonBattle",
					Text = "Well haven't you withstood my murderous intent! Resilience as this deserves reward, and I am feeling rather generous." },
			},
			AresMakeUp03 =
			{
				{ Cue = "/VO/Ares_0051",
					PreLineFunctionName = "BoonInteractPresentation", PreLineWait = 1.0,
					StartSound = "/Leftovers/World Sounds/MapZoomInShort", EndSound = "/SFX/AresBoonBattle",
					Text = "It is not often I attempt to kill someone and they survive. Bravo! Our score is settled up for now, so let us carry on as friends." },
			},
			AresMakeUp04 =
			{
				{ Cue = "/VO/Ares_0052",
					PreLineFunctionName = "BoonInteractPresentation", PreLineWait = 1.0,
					StartSound = "/Leftovers/World Sounds/MapZoomInShort", EndSound = "/SFX/AresBoonBattle",
					Text = "You capably survived my wrath, and I commend you for it. Let us continue on, as friends and kin." },
			},
			AresMakeUp05 =
			{
				{ Cue = "/VO/Ares_0053",
					PreLineFunctionName = "BoonInteractPresentation", PreLineWait = 1.0,
					StartSound = "/Leftovers/World Sounds/MapZoomInShort", EndSound = "/SFX/AresBoonBattle",
					Text = "I think that we are squared away, for now. Though, do not test my patience further, hm?" },
			},
		},

		GiftTextLineSets =
		{
			-- gives gift in exchange
			AresGift01 =
			{
				PlayOnce = true,
				{ Cue = "/VO/ZagreusHome_0126", Portrait = "Portrait_Zag_Default_01", Speaker = "CharProtag",
					PreLineAnim = "ZagreusTalkDenialStart", PreLineAnimTarget = "Hero",
					PostLineAnim = "ZagreusTalkDenialReturnToIdle", PostLineAnimTarget = "Hero",
					PostLineFunctionName = "BoonInteractPresentation",
					Text = "Lord Ares, please accept this offering, for giving me such strength as necessary to succeed." },
				{ Cue = "/VO/Ares_0058",
					PortraitExitWait = 1.0,
					StartSound = "/Leftovers/World Sounds/MapZoomInShort", EndSound = "/SFX/AresBoonBattle",
					Text = "You are a flatterer, my death-inflicting kin. And I am feeling generous, as well, so here! A small token for you of my affection." },
			},
			AresGift02 =
			{
				PlayOnce = true,
				RequiredTextLines = { "AresGift01", },
				{ Cue = "/VO/ZagreusHome_0530", Portrait = "Portrait_Zag_Default_01", Speaker = "CharProtag",
					PreLineAnim = "ZagreusTalkDenialStart", PreLineAnimTarget = "Hero",
					PostLineAnim = "ZagreusTalkDenialReturnToIdle", PostLineAnimTarget = "Hero",
					PostLineFunctionName = "BoonInteractPresentation",
					Text = "Lord Ares, I honor you for all the strength you've given me to overcome my foes." },
				{ Cue = "/VO/Ares_0054",
					PortraitExitWait = 1.0,
					StartSound = "/Leftovers/World Sounds/MapZoomInShort", EndSound = "/SFX/AresBoonBattle",
					Text = "Such a splendid offering, to me! How very thoughtful, there, my kin. I am taken aback, though I accept!" },
			},
			AresGift03 =
			{
				PlayOnce = true,
				RequiredTextLines = { "AresGift02", },
				{ Cue = "/VO/ZagreusHome_0531", Portrait = "Portrait_Zag_Default_01", Speaker = "CharProtag",
					PreLineAnim = "ZagreusTalkDenialStart", PreLineAnimTarget = "Hero",
					PostLineAnim = "ZagreusTalkDenialReturnToIdle", PostLineAnimTarget = "Hero",
					PostLineFunctionName = "BoonInteractPresentation",
					Text = "Lord Ares! Please accept this token of my deep appreciation for your generous support." },
				{ Cue = "/VO/Ares_0055",
					PortraitExitWait = 1.0,
					StartSound = "/Leftovers/World Sounds/MapZoomInShort", EndSound = "/SFX/AresBoonBattle",
					Text = "An offering, for me? Indeed! How gracious that you keep me in your thoughts. Know that likewise I keep you in mine." },
			},
			AresGift04 =
			{
				PlayOnce = true,
				RequiredTextLines = { "AresGift03", },
				{ Cue = "/VO/ZagreusHome_0532", Portrait = "Portrait_Zag_Default_01", Speaker = "CharProtag",
					PreLineAnim = "ZagreusTalkDenialStart", PreLineAnimTarget = "Hero",
					PostLineAnim = "ZagreusTalkDenialReturnToIdle", PostLineAnimTarget = "Hero",
					PostLineFunctionName = "BoonInteractPresentation",
					Text = "Lord Ares, it is my privilege to have met you, and have learned your death-inflicting way." },
				{ Cue = "/VO/Ares_0056",
					PortraitExitWait = 1.0,
					StartSound = "/Leftovers/World Sounds/MapZoomInShort", EndSound = "/SFX/AresBoonBattle",
					Text = "I do appreciate this gift to me, although you really shouldn't have! The suffering which you inflict is ample compensation in itself." },
			},
		},

		GiftGivenVoiceLines =
		{
			BreakIfPlayed = true,
			PreLineWait = 1.0,
			PlayFromTarget = true,

			-- You have my thanks, Lord Ares.
			{ Cue = "/VO/ZagreusHome_0366" },
		},
	},

	-- Artemis
	ArtemisUpgrade =
	{
		InheritFrom = { "BaseLoot", "BaseSoundPackage" },
		CanReceiveGift = true,
		AlwaysShowDefaultUseText = true,
		Weight = 10,
		Icon = "BoonSymbolArtemis",
		DoorIcon = "BoonSymbolArtemisIsometric",
		Color = { 64, 224, 208, 255 },
		LightingColor = {210, 255, 97, 255},
		LootColor = {110, 255, 0, 255},
		RequiredMinCompletedRuns = 1,

		PriorityUpgrades = { "ArtemisWeaponTrait", "ArtemisSecondaryTrait", "ArtemisRushTrait", "ArtemisRangedTrait" },
		WeaponUpgrades = { "ArtemisWeaponTrait", "ArtemisRushTrait", "ArtemisRangedTrait", "ArtemisSecondaryTrait" },
		Traits = { "MoreAmmoTrait", "AmmoReclaimTrait", "CritBonusTrait" },
		Consumables = { },

		LinkedUpgrades =
		{
			ArtemisBonusProjectileTrait =
			{
				OneOf = { "ArtemisRangedTrait" },
			},
			ArtemisCriticalTrait =
			{
				OneOf = {"ArtemisWeaponTrait", "ArtemisRushTrait", "CritBonusTrait", "ArtemisSecondaryTrait"}
			},
			CriticalBufferMultiplierTrait =
			{
				OneOf = {"ArtemisWeaponTrait", "ArtemisRushTrait", "CritBonusTrait", "ArtemisSecondaryTrait"}
			},
			ArtemisSupportingFireTrait =
			{
				OneOf = {"CriticalBufferMultiplierTrait", "ArtemisCriticalTrait"},
			}
		},

		Speaker = "NPC_Artemis_01",
		Portrait = "Portrait_Artemis_Default_01",
		Gender = "Female",
		SpawnSound = "/SFX/ArtemisBoonArrow",
		FlavorTextIds =
		{
			"ArtemisUpgrade_FlavorText01",
			"ArtemisUpgrade_FlavorText02",
			"ArtemisUpgrade_FlavorText03",
		},

		OnSpawnVoiceLines =
		{
			BreakIfPlayed = true,
			RandomRemaining = true,
			PlayOnceThisRun = true,
			PreLineWait = 0.85,
			ChanceToPlay = 0.33,
			RequiredTextLines = { "ArtemisFirstPickUp" },
			RequiredFalseEncounters = { "DevotionTest", "DevotionTestTartarus", "DevotionTestAsphodel", "Shop" },

			-- Lady Artemis...
			{ Cue = "/VO/ZagreusField_0684" },
			-- You found me, Artemis...
			{ Cue = "/VO/ZagreusField_0685" },
		},

		PriorityPickupTextLineSets =
		{
			-- about other gods
			ArtemisAboutZeus01 =
			{
				PlayOnce = true,
				RequiredTextLines = { "ZeusFirstPickUp", "PoseidonFirstPickUp", "AthenaFirstPickUp", "AphroditeFirstPickUp", "AresFirstPickUp", "ArtemisFirstPickUp" },
				RequiredGodLoot = "ZeusUpgrade",

				{ Cue = "/VO/Artemis_0034",
					PreLineFunctionName = "BoonInteractPresentation", PreLineWait = 1.0,
					StartSound = "/Leftovers/World Sounds/MapZoomInShort", EndSound = "/SFX/ArtemisBoonArrow",
					Text = "Ah, good old Father Zeus, he must have blessed you with his lightning bolts, did he? Always looking out for everyone." },
			},
			ArtemisAboutPoseidon01 =
			{
				PlayOnce = true,
				RequiredTextLines = { "ZeusFirstPickUp", "PoseidonFirstPickUp", "AthenaFirstPickUp", "AphroditeFirstPickUp", "AresFirstPickUp", "ArtemisFirstPickUp" },
				RequiredGodLoot = "PoseidonUpgrade",

				{ Cue = "/VO/Artemis_0035",
					PreLineFunctionName = "BoonInteractPresentation", PreLineWait = 1.0,
					StartSound = "/Leftovers/World Sounds/MapZoomInShort", EndSound = "/SFX/ArtemisBoonArrow",
					Text = "Uncle Poseidon blessed you, didn't he. To think that big fat oaf is your own father's brother. I'm told to be respectful near him, but it's hard." },
			},
			ArtemisAboutAthena01 =
			{
				PlayOnce = true,
				RequiredTextLines = { "ZeusFirstPickUp", "PoseidonFirstPickUp", "AthenaFirstPickUp", "AphroditeFirstPickUp", "AresFirstPickUp", "ArtemisFirstPickUp" },
				RequiredGodLoot = "AthenaUpgrade",

				{ Cue = "/VO/Artemis_0033",
					PreLineFunctionName = "BoonInteractPresentation", PreLineWait = 1.0,
					StartSound = "/Leftovers/World Sounds/MapZoomInShort", EndSound = "/SFX/ArtemisBoonArrow",
					Text = "You met Athena earlier I guess? I'd never trade my bow for all that pomp and armor, but I guess to each her own." },
			},
			ArtemisAboutAres01 =
			{
				PlayOnce = true,
				RequiredTextLines = { "ZeusFirstPickUp", "PoseidonFirstPickUp", "AthenaFirstPickUp", "AphroditeFirstPickUp", "AresFirstPickUp", "ArtemisFirstPickUp" },
				RequiredGodLoot = "AresUpgrade",

				{ Cue = "/VO/Artemis_0036",
					PreLineFunctionName = "BoonInteractPresentation", PreLineWait = 1.0,
					StartSound = "/Leftovers/World Sounds/MapZoomInShort", EndSound = "/SFX/ArtemisBoonArrow",
					Text = "You're pretty close with Ares, aren't you? And here they said it couldn't be done. If I were you I'd watch myself with him." },
			},
			ArtemisAboutAphrodite01 =
			{
				PlayOnce = true,
				RequiredTextLines = { "ZeusFirstPickUp", "PoseidonFirstPickUp", "AthenaFirstPickUp", "AphroditeFirstPickUp", "AresFirstPickUp", "ArtemisFirstPickUp" },
				RequiredGodLoot = "AphroditeUpgrade",

				{ Cue = "/VO/Artemis_0037",
					PreLineFunctionName = "BoonInteractPresentation", PreLineWait = 1.0,
					StartSound = "/Leftovers/World Sounds/MapZoomInShort", EndSound = "/SFX/ArtemisBoonArrow",
					Text = "So Aphrodite reached you first, did she. Sounds exactly like something she'd do. She has a knack for trouble, so, let's just stay focused here." },
			},
			ArtemisAboutDionysus01 =
			{
				PlayOnce = true,
				RequiredTextLines = { "ZeusFirstPickUp", "PoseidonFirstPickUp", "AthenaFirstPickUp", "AphroditeFirstPickUp", "AresFirstPickUp", "ArtemisFirstPickUp" },
				RequiredGodLoot = "DionysusUpgrade",

				{ Cue = "/VO/Artemis_0038",
					PreLineFunctionName = "BoonInteractPresentation", PreLineWait = 1.0,
					StartSound = "/Leftovers/World Sounds/MapZoomInShort", EndSound = "/SFX/ArtemisBoonArrow",
					Text = "That lush and lecher, Dionysus, counts you as a friend? I'm hoping that there must be some mistake, yeah, Zagreus?" },
			},

			ArtemisBackstory01 =
			{
				PlayOnce = true,
				RequiredTextLines = { "ArtemisFirstPickUp", "Flashback_Mother_01", "ArtemisGift01", "HadesPostFlashback01" },

				{ Cue = "/VO/Artemis_0039",
					PreLineFunctionName = "BoonInteractPresentation", PreLineWait = 1.0,
					StartSound = "/Leftovers/World Sounds/MapZoomInShort", EndSound = "/SFX/ArtemisBoonArrow",
					Text = "Something’s troubled me a little, about you. You fight so desperately. At first I thought you simply lacked in patience. But now I see it’s urgency that drives you. What is it that you’re after, really...?" },
			},

			ArtemisRunProgress01 =
			{
				PlayOnce = true,
				RequiredTextLines = { "ArtemisFirstPickUp" },
				RequiredMinDepth = 8,

				{ Cue = "/VO/Artemis_0040",
					PreLineFunctionName = "BoonInteractPresentation", PreLineWait = 1.0,
					StartSound = "/Leftovers/World Sounds/MapZoomInShort", EndSound = "/SFX/ArtemisBoonArrow",
					Text = "Let's see. You blundered headlong into danger for the past six chambers or more. And you made such a racket I could almost hear it from Olympus. I have to say, your hunting skills are rather unconventional." },
			},

			ArtemisVsMeg01 =
			{
				PlayOnce = true,
				RequiredTextLines = { "ArtemisFirstPickUp" },
				ConsecutiveDeathsInRoom =
				{
				  Name = "A_Boss01",
				  Count = 2,
				},
				{ Cue = "/VO/Artemis_0041",
					PreLineFunctionName = "BoonInteractPresentation", PreLineWait = 1.0,
					StartSound = "/Leftovers/World Sounds/MapZoomInShort", EndSound = "/SFX/ArtemisBoonArrow",
					Text = "That Fury down in Tartarus has been a real problem, hasn't she. I see the huntress instinct in her. She thinks she knows your weaknesses. Don't let yourself become predictable." },
			},

			ArtemisVsAchilles01 =
			{
				PlayOnce = true,
				RequiredTextLines = { "ArtemisFirstPickUp", "AchillesGift02", },

				{ Cue = "/VO/Artemis_0042",
					PreLineFunctionName = "BoonInteractPresentation", PreLineWait = 1.0,
					StartSound = "/Leftovers/World Sounds/MapZoomInShort", EndSound = "/SFX/ArtemisBoonArrow",
					Text = "Hey, I once heard Lord Hades has in his employ the greatest hero of the Trojan War, you happen to know anything about that? I'm kind of a fan. You see Achilles, tell him he's the best for me!" },
			},
			ArtemisVsAchilles02 =
			{
				PlayOnce = true,
				RequiredTextLines = { "AchillesVsArtemis01", "AchillesMiscMeeting03" },

				{ Cue = "/VO/Artemis_0043",
					PreLineFunctionName = "BoonInteractPresentation", PreLineWait = 1.0,
					StartSound = "/Leftovers/World Sounds/MapZoomInShort", EndSound = "/SFX/ArtemisBoonArrow",
					Text = "So I have heard that Achilles himself taught you how to fight? No wonder you can hold your own down there, that is amazing...! You be sure to honor him from time to time, got it?" },
			},

			ArtemisPostFlashback01 =
			{
				PlayOnce = true,
				RequiredTextLines = { "ArtemisFirstPickUp", "Flashback_Mother_01" },

				{ Cue = "/VO/Artemis_0044",
					PreLineFunctionName = "BoonInteractPresentation", PreLineWait = 1.0,
					StartSound = "/Leftovers/World Sounds/MapZoomInShort", EndSound = "/SFX/ArtemisBoonArrow",
					Text = "Living on Olympus here, I'm surrounded by my family, but I always felt alone. I know that's not the same as your experience, but, I'm just saying I relate to what you're going through." },
			},

			ArtemisHighAffinity01 =
			{
				PlayOnce = true,
				RequiredTextLines = { "ArtemisGift03", "Flashback_Mother_01" },

				{ Cue = "/VO/Artemis_0045",
					PreLineFunctionName = "BoonInteractPresentation", PreLineWait = 1.0,
					StartSound = "/Leftovers/World Sounds/MapZoomInShort", EndSound = "/SFX/ArtemisBoonArrow",
					Text = "I think you might enjoy it on Olympus, there's... a lot of feasting here, I guess, and the air is cool and crisp, and it's much brighter than it is down there. Sounds like a dream, right?" },
			},
			ArtemisHighAffinity02 =
			{
				PlayOnce = true,
				RequiredTextLines = { "ArtemisGift04", "Flashback_Mother_01" },

				{ Cue = "/VO/Artemis_0046",
					PreLineFunctionName = "BoonInteractPresentation", PreLineWait = 1.0,
					StartSound = "/Leftovers/World Sounds/MapZoomInShort", EndSound = "/SFX/ArtemisBoonArrow",
					Text = "I hope that once you make it to Olympus we'll go hunting sometime, you and I, you know? I like being on my own and all, but it's been nice, talking to you like this." },
			},

			ArtemisHasWeapon01 =
			{
				PlayOnce = true,
				RequiredTextLines = { "ArtemisFirstPickUp" },
				RequiredWeapon = "BowWeapon",

				{ Cue = "/VO/Artemis_0070",
					PreLineFunctionName = "BoonInteractPresentation", PreLineWait = 1.0,
					StartSound = "/Leftovers/World Sounds/MapZoomInShort", EndSound = "/SFX/ArtemisBoonArrow",
					Text = "Hey how'd you get your hands on a nice bow like that? You take good care of Coronacht for me, so I can try it too once you're up here." },
			},

			ArtemisLowHealth01 =
			{
				PlayOnce = true,
				RequiredTextLines = { "ArtemisFirstPickUp" },
				RequiredMaxHealthFraction = 0.25,

				{ Cue = "/VO/Artemis_0071",
					PreLineFunctionName = "BoonInteractPresentation", PreLineWait = 1.0,
					StartSound = "/Leftovers/World Sounds/MapZoomInShort", EndSound = "/SFX/ArtemisBoonArrow",
					Text = "Hey you all right there, Zagreus? Wouldn't do to have you die on me just moments after meeting here like this." },
			},
			ArtemisLowHealth02 =
			{
				PlayOnce = true,
				RequiredTextLines = { "ArtemisFirstPickUp" },
				RequiredMaxHealthFraction = 0.25,

				{ Cue = "/VO/Artemis_0072",
					PreLineFunctionName = "BoonInteractPresentation", PreLineWait = 1.0,
					StartSound = "/Leftovers/World Sounds/MapZoomInShort", EndSound = "/SFX/ArtemisBoonArrow",
					Text = "Oh look at you, you're hurt there pretty bad, but, just stay focused on the hunt, and, it'll help to keep the pain at bay." },
			},

			ArtemisLegendaryPickUp01 =
			{
				PlayOnce = true,
				RequiredTextLines = { "ArtemisFirstPickUp" },
				ValuableUpgradeInRoom = {
					AllAtLeastRarity = "Rare",
					HasAtLeastRarity = "Epic",
				},
				{ Cue = "/VO/Artemis_0031",
					PreLineFunctionName = "BoonInteractPresentation", PreLineWait = 1.0,
					StartSound = "/Leftovers/World Sounds/MapZoomInShort", EndSound = "/SFX/ArtemisBoonArrow",
					Text = "All right get ready for this, Zagreus, because I seldom share the greatest of my hunting secrets like I am about to." },
			},
			ArtemisLegendaryPickUp02 =
			{
				PlayOnce = true,
				RequiredTextLines = { "ArtemisFirstPickUp" },
				ValuableUpgradeInRoom = {
					AllAtLeastRarity = "Rare",
					HasAtLeastRarity = "Epic",
				},
				{ Cue = "/VO/Artemis_0032",
					PreLineFunctionName = "BoonInteractPresentation", PreLineWait = 1.0,
					StartSound = "/Leftovers/World Sounds/MapZoomInShort", EndSound = "/SFX/ArtemisBoonArrow",
					Text = "All right, no need to keep on toying with your prey. Here comes one of my finest blessings, now!" },
			},
		},

		PickupTextLineSets =
		{
			ArtemisFirstPickUp =
			{
				PlayOnce = true,
				RequiredTextLines = { "AthenaFirstPickUp", },
				{ Cue = "/VO/ZagreusField_0786", Portrait = "Portrait_Zag_Default_01", Speaker = "CharProtag",
					PreLineThreadedFunctionName = "PowerWordPresentation", PreLineThreadedFunctionArgs = { WaitTime = 5.72 },
					PostLineAnim = "ZagreusInteractEquip", PostLineAnimTarget = "Hero", PostLineFunctionName = "BoonInteractPresentation",
					Text = "There's only one heavenly archer I know of. Well, several really, anyway, in the name of Hades! Olympus? I accept this message." },
				{ Cue = "/VO/Artemis_0011",
					PortraitExitWait = 1.7,
					PreContentSound = "/Leftovers/Menu Sounds/TextReveal2",
					EndSound = "/SFX/ArtemisBoonArrow",
					Text = "I heard about you. Look, I'm not like all the others on Olympus. The power of the hunt helps keep me company, so, maybe it'll help you, too." },
				--[[
				{ Cue = "/VO/ZagreusField_0787", Portrait = "Portrait_Zag_Default_01", Speaker = "CharProtag",
					Text = "I sure could use some company now that she mentions it. The power of the hunt sounds handy too!" },
					]]--
			},
			ArtemisMiscPickup01 =
			{
				RequiredTextLines = { "ArtemisFirstPickUp" },

				{ Cue = "/VO/Artemis_0012",
					PreLineFunctionName = "BoonInteractPresentation", PreLineWait = 1.0,
					StartSound = "/Leftovers/World Sounds/MapZoomInShort", EndSound = "/SFX/ArtemisBoonArrow",
					Text = "Hey. You're not alone. You're not alone down there, OK? Here, let me show you." },
			},
			ArtemisMiscPickup03 =
			{
				RequiredTextLines = { "ArtemisFirstPickUp" },

				{ Cue = "/VO/Artemis_0013",
					PreLineFunctionName = "BoonInteractPresentation", PreLineWait = 1.0,
					StartSound = "/Leftovers/World Sounds/MapZoomInShort", EndSound = "/SFX/ArtemisBoonArrow",
					Text = "The dead must make a rather easy target, wouldn't you say? Let's see what you can do to them, given your choice of these." },
			},
			ArtemisMiscPickup04 =
			{
				RequiredTextLines = { "ArtemisFirstPickUp" },

				{ Cue = "/VO/Artemis_0014",
					PreLineFunctionName = "BoonInteractPresentation", PreLineWait = 1.0,
					StartSound = "/Leftovers/World Sounds/MapZoomInShort", EndSound = "/SFX/ArtemisBoonArrow",
					Text = "You busy, Zagreus? Thought maybe I could interest you in some of these old hunting tricks of mine." },
			},
			ArtemisMiscPickup05 =
			{
				RequiredTextLines = { "ArtemisFirstPickUp" },

				{ Cue = "/VO/Artemis_0015",
					PreLineFunctionName = "BoonInteractPresentation", PreLineWait = 1.0,
					StartSound = "/Leftovers/World Sounds/MapZoomInShort", EndSound = "/SFX/ArtemisBoonArrow",
					Text = "How fares the hunt this time around, OK? I bet it could be better, so, erm, here! Maybe this'll help." },
			},
			ArtemisMiscPickup06 =
			{
				RequiredTextLines = { "ArtemisFirstPickUp" },

				{ Cue = "/VO/Artemis_0016",
					PreLineFunctionName = "BoonInteractPresentation", PreLineWait = 1.0,
					StartSound = "/Leftovers/World Sounds/MapZoomInShort", EndSound = "/SFX/ArtemisBoonArrow",
					Text = "Let's take a little hunting expedition, yeah? You'll do most of the work, but hey, I'll be with you in spirit!" },
			},
			ArtemisMiscPickup07 =
			{
				RequiredTextLines = { "ArtemisFirstPickUp" },

				{ Cue = "/VO/Artemis_0017",
					PreLineFunctionName = "BoonInteractPresentation", PreLineWait = 1.0,
					StartSound = "/Leftovers/World Sounds/MapZoomInShort", EndSound = "/SFX/ArtemisBoonArrow",
					Text = "Sorry you're still stuck down there. Sometimes I feel stuck myself, but, a good hunt always sets me straight." },
			},
			ArtemisMiscPickup08 =
			{
				RequiredTextLines = { "ArtemisFirstPickUp" },

				{ Cue = "/VO/Artemis_0018",
					PreLineFunctionName = "BoonInteractPresentation", PreLineWait = 1.0,
					StartSound = "/Leftovers/World Sounds/MapZoomInShort", EndSound = "/SFX/ArtemisBoonArrow",
					Text = "When I am on the hunt, my mind is clear, and nothing stands between me and my target. Though, have a blessing just in case you can't relate!" },
			},
			ArtemisMiscPickup09 =
			{
				RequiredTextLines = { "ArtemisFirstPickUp" },

				{ Cue = "/VO/Artemis_0019",
					PreLineFunctionName = "BoonInteractPresentation", PreLineWait = 1.0,
					StartSound = "/Leftovers/World Sounds/MapZoomInShort", EndSound = "/SFX/ArtemisBoonArrow",
					Text = "I'd love to know about your life down there. I'll try and help you live through it this time so that way you can tell me?" },
			},
			ArtemisMiscPickup10 =
			{
				RequiredTextLines = { "ArtemisFirstPickUp" },

				{ Cue = "/VO/Artemis_0020",
					PreLineFunctionName = "BoonInteractPresentation", PreLineWait = 1.0,
					StartSound = "/Leftovers/World Sounds/MapZoomInShort", EndSound = "/SFX/ArtemisBoonArrow",
					Text = "The wretches whom you face down there have died already, sometimes more than once. Should make for easy targets, right?" },
			},
			ArtemisMiscPickup11 =
			{
				RequiredTextLines = { "ArtemisFirstPickUp" },

				{ Cue = "/VO/Artemis_0021",
					PreLineFunctionName = "BoonInteractPresentation", PreLineWait = 1.0,
					StartSound = "/Leftovers/World Sounds/MapZoomInShort", EndSound = "/SFX/ArtemisBoonArrow",
					Text = "I've never come across a target I couldn't take down. I expect the same of you, you hear me? Hopefully you hear me." },
			},
			ArtemisMiscPickup12 =
			{
				RequiredTextLines = { "ArtemisFirstPickUp" },

				{ Cue = "/VO/Artemis_0022",
					PreLineFunctionName = "BoonInteractPresentation", PreLineWait = 1.0,
					StartSound = "/Leftovers/World Sounds/MapZoomInShort", EndSound = "/SFX/ArtemisBoonArrow",
					Text = "Good hunting, Zagreus; the sooner you get out of there the sooner you can save me from my insufferable relatives. Please?" },
			},
			ArtemisMiscPickup13 =
			{
				RequiredTextLines = { "ArtemisFirstPickUp" },

				{ Cue = "/VO/Artemis_0023",
					PreLineFunctionName = "BoonInteractPresentation", PreLineWait = 1.0,
					StartSound = "/Leftovers/World Sounds/MapZoomInShort", EndSound = "/SFX/ArtemisBoonArrow",
					Text = "Hey, Zagreus, good luck out there this time. I'd tell you 'may your aim be true' but I can guarantee it actually." },
			},
			ArtemisMiscPickup14 =
			{
				RequiredTextLines = { "ArtemisFirstPickUp" },

				{ Cue = "/VO/Artemis_0024",
					PreLineFunctionName = "BoonInteractPresentation", PreLineWait = 1.0,
					StartSound = "/Leftovers/World Sounds/MapZoomInShort", EndSound = "/SFX/ArtemisBoonArrow",
					Text = "The hunt requires utter concentration, so, I'll leave you to it, and... just watch your every move in silence over here...?" },
			},
			ArtemisMiscPickup15 =
			{
				RequiredTextLines = { "ArtemisFirstPickUp" },

				{ Cue = "/VO/Artemis_0025",
					PreLineFunctionName = "BoonInteractPresentation", PreLineWait = 1.0,
					StartSound = "/Leftovers/World Sounds/MapZoomInShort", EndSound = "/SFX/ArtemisBoonArrow",
					Text = "You want to make it out of there, you don't have to listen to a word I say, to be quite honest, but my huntress blessings ought to help." },
			},
			ArtemisMiscPickup16 =
			{
				RequiredTextLines = { "ArtemisFirstPickUp" },

				{ Cue = "/VO/Artemis_0026",
					PreLineFunctionName = "BoonInteractPresentation", PreLineWait = 1.0,
					StartSound = "/Leftovers/World Sounds/MapZoomInShort", EndSound = "/SFX/ArtemisBoonArrow",
					Text = "Well, Zagreus, you getting out of there this time, or am I going to have to keep on hunting by myself for the time being? Probably?" },
			},
			ArtemisMiscPickup17 =
			{
				RequiredTextLines = { "ArtemisFirstPickUp" },

				{ Cue = "/VO/Artemis_0027",
					PreLineFunctionName = "BoonInteractPresentation", PreLineWait = 1.0,
					StartSound = "/Leftovers/World Sounds/MapZoomInShort", EndSound = "/SFX/ArtemisBoonArrow",
					Text = "Looks to me like you could use a little help, so I'll just have a look in my big bag of blessings here, and, oh! Here's just the thing." },
			},
			ArtemisMiscPickup18 =
			{
				RequiredTextLines = { "ArtemisFirstPickUp" },

				{ Cue = "/VO/Artemis_0028",
					PreLineFunctionName = "BoonInteractPresentation", PreLineWait = 1.0,
					StartSound = "/Leftovers/World Sounds/MapZoomInShort", EndSound = "/SFX/ArtemisBoonArrow",
					Text = "The hunt comes down to kill-or-be-killed. Except for us immortals, who have to live with our shame, which is worse?" },
			},
			ArtemisMiscPickup19 =
			{
				RequiredTextLines = { "ArtemisFirstPickUp" },

				{ Cue = "/VO/Artemis_0029",
					PreLineFunctionName = "BoonInteractPresentation", PreLineWait = 1.0,
					StartSound = "/Leftovers/World Sounds/MapZoomInShort", EndSound = "/SFX/ArtemisBoonArrow",
					Text = "Those wretched things harassing you throughout that Underworld just won't give up, will they. Well just keep killing them I guess!" },
			},
			ArtemisMiscPickup20 =
			{
				RequiredTextLines = { "ArtemisFirstPickUp" },

				{ Cue = "/VO/Artemis_0030",
					PreLineFunctionName = "BoonInteractPresentation", PreLineWait = 1.0,
					StartSound = "/Leftovers/World Sounds/MapZoomInShort", EndSound = "/SFX/ArtemisBoonArrow",
					Text = "Need a hunting partner, Zagreus? Not that I'm able to join you myself down there, or even hear you respond for that matter, but, anyway, here." },
			},
			-- relationship improved
			ArtemisMiscPickup21 =
			{
				RequiredTextLines = { "ArtemisGift01", },

				{ Cue = "/VO/Artemis_0065",
					PreLineFunctionName = "BoonInteractPresentation", PreLineWait = 1.0,
					StartSound = "/Leftovers/World Sounds/MapZoomInShort", EndSound = "/SFX/ArtemisBoonArrow",
					Text = "Zagreus, it's me, I'm here to join the hunt with you again. Let's show them what we can do." },
			},
			ArtemisMiscPickup22 =
			{
				RequiredTextLines = { "ArtemisGift02", },

				{ Cue = "/VO/Artemis_0066",
					PreLineFunctionName = "BoonInteractPresentation", PreLineWait = 1.0,
					StartSound = "/Leftovers/World Sounds/MapZoomInShort", EndSound = "/SFX/ArtemisBoonArrow",
					Text = "Hello again, you ready for this hunt? Me I've been looking forward since last time, so, let's get on with it." },
			},
		},

		BoughtTextLines =
		{
			ArtemisLootBought01 =
			{
				PlayOnce = true,

				{ Cue = "/VO/Artemis_0047",
					PreLineFunctionName = "BoonInteractPresentation", PreLineWait = 1.0,
					StartSound = "/Leftovers/World Sounds/MapZoomInShort", EndSound = "/SFX/ArtemisBoonArrow",
					Text = "You know, one thing I'll say for Charon there, he doesn't talk too much; and since neither do you, I'm letting you have this." },
			},
			ArtemisLootBought02 =
			{
				PlayOnce = true,

				{ Cue = "/VO/Artemis_0048",
					PreLineFunctionName = "BoonInteractPresentation", PreLineWait = 1.0,
					StartSound = "/Leftovers/World Sounds/MapZoomInShort", EndSound = "/SFX/ArtemisBoonArrow",
					Text = "I guess this means you must have paid the boatman's ransom here, and whatever price he charged you, it was worth it." },
			},
		},

		RejectionTextLines =
		{
			ArtemisRejection01 =
			{
				{ Cue = "/VO/Artemis_0049",
					PreLineFunctionName = "BoonInteractPresentation", PreLineWait = 1.0,
					StartSound = "/Leftovers/World Sounds/MapZoomInShort", EndSound = "/SFX/ArtemisBoonArrow",
					Text = "Why would you side with...?! Ugh, why do I even bother with some half-god...." },
			},
			ArtemisRejection02 =
			{
				{ Cue = "/VO/Artemis_0050",
					PreLineFunctionName = "BoonInteractPresentation", PreLineWait = 1.0,
					StartSound = "/Leftovers/World Sounds/MapZoomInShort", EndSound = "/SFX/ArtemisBoonArrow",
					Text = "I thought we had an understanding, Zagreus, but this wouldn't be the first time I was wrong about someone." },
			},
			ArtemisRejection03 =
			{
				{ Cue = "/VO/Artemis_0051",
					PreLineFunctionName = "BoonInteractPresentation", PreLineWait = 1.0,
					StartSound = "/Leftovers/World Sounds/MapZoomInShort", EndSound = "/SFX/ArtemisBoonArrow",
					Text = "Huh, so that's your choice? Maybe you're more like my relatives than I'd care to admit." },
			},
			ArtemisRejection04 =
			{
				{ Cue = "/VO/Artemis_0052",
					PreLineFunctionName = "BoonInteractPresentation", PreLineWait = 1.0,
					StartSound = "/Leftovers/World Sounds/MapZoomInShort", EndSound = "/SFX/ArtemisBoonArrow",
					Text = "Good shot, there, Zagreus, I guess you got me. Now why don't you go take a shot at this." },
			},
			ArtemisRejection05 =
			{
				{ Cue = "/VO/Artemis_0053",
					PreLineFunctionName = "BoonInteractPresentation", PreLineWait = 1.0,
					StartSound = "/Leftovers/World Sounds/MapZoomInShort", EndSound = "/SFX/ArtemisBoonArrow",
					Text = "Don't be messing with my feelings, Zagreus. My loyalty's hard-won and quickly lost." },
			},
		},

		RejectionVoiceLines =
		{
			RandomRemaining = true,
			BreakIfPlayed = true,
			PreLineWait = 1.0,
			RequiredEncounters = { "DevotionTest", },
			SuccessiveChanceToPlay = 0.5,

			-- Forgive me, Lady Artemis.
			{ Cue = "/VO/ZagreusField_0406" },
			-- Did what I had to do.
			{ Cue = "/VO/ZagreusField_0408", RequiredPlayed = { "/VO/ZagreusField_0406" } },
			-- She'll get over it.
			{ Cue = "/VO/ZagreusField_0410", RequiredPlayed = { "/VO/ZagreusField_0406" } },
			-- Damned either way I guess.
			{ Cue = "/VO/ZagreusField_0167", RequiredPlayed = { "/VO/ZagreusField_0406" } },
			-- So that's the way it is then.
			{ Cue = "/VO/ZagreusField_0168", RequiredPlayed = { "/VO/ZagreusField_0406" } },
		},

		MakeUpTextLines =
		{
			ArtemisMakeUp01 =
			{
				{ Cue = "/VO/Artemis_0054",
					PreLineFunctionName = "BoonInteractPresentation", PreLineWait = 1.0,
					StartSound = "/Leftovers/World Sounds/MapZoomInShort", EndSound = "/SFX/ArtemisBoonArrow",
					Text = "Fine, I'm not angry anymore, not really anyway, but you just watch yourself with me, you got it?" },
			},
			ArtemisMakeUp02 =
			{
				{ Cue = "/VO/Artemis_0055",
					PreLineFunctionName = "BoonInteractPresentation", PreLineWait = 1.0,
					StartSound = "/Leftovers/World Sounds/MapZoomInShort", EndSound = "/SFX/ArtemisBoonArrow",
					Text = "Oh you're still there I see. Well then, all right, let's call it even for the moment and get on with this." },
			},
			ArtemisMakeUp03 =
			{
				{ Cue = "/VO/Artemis_0056",
					PreLineFunctionName = "BoonInteractPresentation", PreLineWait = 1.0,
					StartSound = "/Leftovers/World Sounds/MapZoomInShort", EndSound = "/SFX/ArtemisBoonArrow",
					Text = "All right all right I'm going to forgive you now I guess, no need to beg, you just think twice next time OK?" },
			},
			ArtemisMakeUp04 =
			{
				{ Cue = "/VO/Artemis_0057",
					PreLineFunctionName = "BoonInteractPresentation", PreLineWait = 1.0,
					StartSound = "/Leftovers/World Sounds/MapZoomInShort", EndSound = "/SFX/ArtemisBoonArrow",
					Text = "Got to say you handled yourself pretty well back there. I can't stay mad after a show like that." },
			},
			ArtemisMakeUp05 =
			{
				{ Cue = "/VO/Artemis_0058",
					PreLineFunctionName = "BoonInteractPresentation", PreLineWait = 1.0,
					StartSound = "/Leftovers/World Sounds/MapZoomInShort", EndSound = "/SFX/ArtemisBoonArrow",
					Text = "Good hunting just now, Zagreus. You passed my little test, so now we're good, just like it never happened." },
			},
		},

		GiftTextLineSets =
		{
			-- gives gift in exchange
			ArtemisGift01 =
			{
				PlayOnce = true,
				{ Cue = "/VO/ZagreusHome_0124", Portrait = "Portrait_Zag_Default_01", Speaker = "CharProtag",
					PreLineAnim = "ZagreusTalkEmpathyStart", PreLineAnimTarget = "Hero",
					PostLineAnim = "ZagreusTalkEmpathy_Return", PostLineAnimTarget = "Hero",
					PostLineFunctionName = "BoonInteractPresentation",
					Text = "Lady Artemis, I hope that you'll accept this offering, for all your kindness and support." },
				{ Cue = "/VO/Artemis_0063",
					PortraitExitWait = 1.0,
					StartSound = "/Leftovers/World Sounds/MapZoomInShort", EndSound = "/SFX/ArtemisBoonArrow",
					Text = "Hey thank you for this, really, and I've just the thing to offer in return. It's just a gift, OK?" },
			},
			ArtemisGift02 =
			{
				PlayOnce = true,
				{ Cue = "/VO/ZagreusHome_0533", Portrait = "Portrait_Zag_Default_01", Speaker = "CharProtag",
					PreLineAnim = "ZagreusTalkDenialStart", PreLineAnimTarget = "Hero",
					PostLineAnim = "ZagreusTalkDenialReturnToIdle", PostLineAnimTarget = "Hero",
					PostLineFunctionName = "BoonInteractPresentation",
					Text = "My lady Artemis! This is nothing, next to all your grace and favor." },
				{ Cue = "/VO/Artemis_0059",
					PortraitExitWait = 1.0,
					StartSound = "/Leftovers/World Sounds/MapZoomInShort", EndSound = "/SFX/ArtemisBoonArrow",
					Text = "Hey wait, this is an offering, for me? I, oh, that's very kind, though, let's back to hunting, now, OK?" },
			},
			ArtemisGift03 =
			{
				PlayOnce = true,
				{ Cue = "/VO/ZagreusHome_0534", Portrait = "Portrait_Zag_Default_01", Speaker = "CharProtag",
					PreLineAnim = "ZagreusTalkDenialStart", PreLineAnimTarget = "Hero",
					PostLineAnim = "ZagreusTalkDenialReturnToIdle", PostLineAnimTarget = "Hero",
					PostLineFunctionName = "BoonInteractPresentation",
					Text = "Lady Artemis! I am indebted to you, for the strength and cunning you have given me." },
				{ Cue = "/VO/Artemis_0060",
					PortraitExitWait = 1.0,
					StartSound = "/Leftovers/World Sounds/MapZoomInShort", EndSound = "/SFX/ArtemisBoonArrow",
					Text = "Look, Zagreus, I don't know what to say, except for thanks?" },
			},
			ArtemisGift04 =
			{
				PlayOnce = true,
				{ Cue = "/VO/ZagreusHome_0535", Portrait = "Portrait_Zag_Default_01", Speaker = "CharProtag",
					PreLineAnim = "ZagreusTalkDenialStart", PreLineAnimTarget = "Hero",
					PostLineAnim = "ZagreusTalkDenialReturnToIdle", PostLineAnimTarget = "Hero",
					PostLineFunctionName = "BoonInteractPresentation",
					Text = "My lady Artemis, your favor's been invaluable to me. No finer huntress ever walked the surface of the earth, or underneath." },
				{ Cue = "/VO/Artemis_0061",
					PortraitExitWait = 1.0,
					StartSound = "/Leftovers/World Sounds/MapZoomInShort", EndSound = "/SFX/ArtemisBoonArrow",
					Text = "You're being very nice to me, and that makes me suspicious, understand? So you want more of that, you keep this up." },
			},
		},

		GiftGivenVoiceLines =
		{
			BreakIfPlayed = true,
			PreLineWait = 1.0,
			PlayFromTarget = true,

			-- Lady Artemis, you honor me.
			{ Cue = "/VO/ZagreusHome_0326" },
		},
	},

	-- Aphrodite
	AphroditeUpgrade =
	{
		InheritFrom = { "BaseLoot", "BaseSoundPackage" },
		CanReceiveGift = true,
		AlwaysShowDefaultUseText = true,
		Weight = 10,
		Icon = "BoonSymbolAphrodite",
		DoorIcon = "BoonSymbolAphroditeIsometric",
		Color = { 255, 192, 203, 255 },
		LightingColor = {255, 196, 240, 255},
		LootColor = {255, 50, 240, 255},
		RequiredMinCompletedRuns = 1,

		PriorityUpgrades = { "AphroditeWeaponTrait", "AphroditeSecondaryTrait", "AphroditeRushTrait", "AphroditeRangedTrait" },
		WeaponUpgrades = { "AphroditeWeaponTrait", "AphroditeRushTrait", "AphroditeRangedTrait", "AphroditeSecondaryTrait" },
		Traits = { "AphroditeRetaliateTrait", "AphroditeDeathTrait", "ProximityArmorTrait" },
		Consumables = { },

		LinkedUpgrades =
		{
			AphroditeDurationTrait =
			{
				OneOf = { "AphroditeRushTrait", "AphroditeRangedTrait", "AphroditeWeaponTrait", "AphroditeSecondaryTrait" },
			},
			AphroditeWeakenTrait =
			{
				OneOf = { "AphroditeRushTrait", "AphroditeRangedTrait", "AphroditeWeaponTrait", "AphroditeSecondaryTrait" },
			},
			CharmTrait =
			{
				OneOf = { "AphroditeDurationTrait", "AphroditeWeakenTrait" },
			},
		},

		Speaker = "NPC_Aphrodite_01",
		Portrait = "Portrait_Aphrodite_Default_01",
		Gender = "Female",
		SpawnSound = "/SFX/AphroditeBoonLoveChimes",
		FlavorTextIds =
		{
			"AphroditeUpgrade_FlavorText01",
			"AphroditeUpgrade_FlavorText02",
			"AphroditeUpgrade_FlavorText03",
		},

		OnSpawnVoiceLines =
		{
			BreakIfPlayed = true,
			RandomRemaining = true,
			PlayOnceThisRun = true,
			PreLineWait = 0.85,
			ChanceToPlay = 0.33,
			RequiredTextLines = { "AphroditeFirstPickUp" },
			RequiredFalseEncounters = { "DevotionTest", "DevotionTestTartarus", "DevotionTestAsphodel", "Shop" },

			-- Lady Aphrodite...
			{ Cue = "/VO/ZagreusField_0682" },
			-- Hi, Aphrodite.
			{ Cue = "/VO/ZagreusField_0683" },
		},

		PriorityPickupTextLineSets =
		{
			-- about other gods
			AphroditeAboutZeus01 =
			{
				PlayOnce = true,
				RequiredTextLines = { "ZeusFirstPickUp", "PoseidonFirstPickUp", "AthenaFirstPickUp", "AphroditeFirstPickUp", "AresFirstPickUp", "ArtemisFirstPickUp" },
				RequiredGodLoot = "ZeusUpgrade",

				{ Cue = "/VO/Aphrodite_0044",
					PreLineFunctionName = "BoonInteractPresentation", PreLineWait = 1.0,
					StartSound = "/Leftovers/World Sounds/MapZoomInShort", EndSound = "/SFX/AphroditeBoonLoveChimes",
					Text = "Lord Zeus has made acquaintances with you? Oh I sometimes forget that he's your uncle! His favor's well worth having, I assure you." },
			},
			AphroditeAboutPoseidon01 =
			{
				PlayOnce = true,
				RequiredTextLines = { "ZeusFirstPickUp", "PoseidonFirstPickUp", "AthenaFirstPickUp", "AphroditeFirstPickUp", "AresFirstPickUp", "ArtemisFirstPickUp" },
				RequiredGodLoot = "PoseidonUpgrade",

				{ Cue = "/VO/Aphrodite_0045",
					PreLineFunctionName = "BoonInteractPresentation", PreLineWait = 1.0,
					StartSound = "/Leftovers/World Sounds/MapZoomInShort", EndSound = "/SFX/AphroditeBoonLoveChimes",
					Text = "That oaf Poseidon spoke to you already, didn't he? All bluster, muscles, and bravado, that one. I'm glad you're not the type." },
			},
			AphroditeAboutAthena01 =
			{
				PlayOnce = true,
				RequiredTextLines = { "ZeusFirstPickUp", "PoseidonFirstPickUp", "AthenaFirstPickUp", "AphroditeFirstPickUp", "AresFirstPickUp", "ArtemisFirstPickUp" },
				RequiredGodLoot = "AthenaUpgrade",

				{ Cue = "/VO/Aphrodite_0042",
					PreLineFunctionName = "BoonInteractPresentation", PreLineWait = 1.0,
					StartSound = "/Leftovers/World Sounds/MapZoomInShort", EndSound = "/SFX/AphroditeBoonLoveChimes",
					Text = "You've met Athena, dearest, so you know not all the ladies on Olympus are alike. And I, for one, am grateful to our forebears for that!" },
			},
			AphroditeAboutAres01 =
			{
				PlayOnce = true,
				RequiredTextLines = { "ZeusFirstPickUp", "PoseidonFirstPickUp", "AthenaFirstPickUp", "AphroditeFirstPickUp", "AresFirstPickUp", "ArtemisFirstPickUp" },
				RequiredGodLoot = "AresUpgrade",

				{ Cue = "/VO/Aphrodite_0046",
					PreLineFunctionName = "BoonInteractPresentation", PreLineWait = 1.0,
					StartSound = "/Leftovers/World Sounds/MapZoomInShort", EndSound = "/SFX/AphroditeBoonLoveChimes",
					Text = "I sense the mark of my lord Ares on you, love. He's poorly understood among the gods, yet surely you can see fair qualities in him, and me?" },
			},
			AphroditeAboutArtemis01 =
			{
				PlayOnce = true,
				RequiredTextLines = { "ZeusFirstPickUp", "PoseidonFirstPickUp", "AthenaFirstPickUp", "AphroditeFirstPickUp", "AresFirstPickUp", "ArtemisFirstPickUp" },
				RequiredGodLoot = "ArtemisUpgrade",

				{ Cue = "/VO/Aphrodite_0047",
					PreLineFunctionName = "BoonInteractPresentation", PreLineWait = 1.0,
					StartSound = "/Leftovers/World Sounds/MapZoomInShort", EndSound = "/SFX/AphroditeBoonLoveChimes",
					Text = "The sullen Artemis reached out to you, did she? Oh, that's adorable, dearest, just don't make any sudden movements with her, hm?" },
			},
			AphroditeAboutDionysus01 =
			{
				PlayOnce = true,
				RequiredTextLines = { "ZeusFirstPickUp", "PoseidonFirstPickUp", "AthenaFirstPickUp", "AphroditeFirstPickUp", "AresFirstPickUp", "ArtemisFirstPickUp" },
				RequiredGodLoot = "DionysusUpgrade",

				{ Cue = "/VO/Aphrodite_0048",
					PreLineFunctionName = "BoonInteractPresentation", PreLineWait = 1.0,
					StartSound = "/Leftovers/World Sounds/MapZoomInShort", EndSound = "/SFX/AphroditeBoonLoveChimes",
					Text = "You are so fortunate to have received the boon of Dionysus prior to my own! He, the most noble and important of us all, the god of wine, himself!" },
			},

			AphroditePostGiftPickup01 =
			{
				PlayOnce = true,
				RequiredTextLines = { "AphroditeGift01", },

				{ Cue = "/VO/Aphrodite_0040",
					PreLineFunctionName = "BoonInteractPresentation", PreLineWait = 1.0,
					StartSound = "/Leftovers/World Sounds/MapZoomInShort", EndSound = "/SFX/AphroditeBoonLoveChimes",
					Text = "How I love to have these unexpected little run-ins with you, love! You are just so spontaneous, and I've a liking for that sort of thing!" },
			},
			AphroditePostGiftPickup02 =
			{
				PlayOnce = true,
				RequiredTextLines = { "AphroditeGift02", },

				{ Cue = "/VO/Aphrodite_0041",
					PreLineFunctionName = "BoonInteractPresentation", PreLineWait = 1.0,
					StartSound = "/Leftovers/World Sounds/MapZoomInShort", EndSound = "/SFX/AphroditeBoonLoveChimes",
					Text = "Keep following that heart of yours, dearest! It's good enough a guide, believe you me. Mine tells me you are going to succeed!" },
			},

			AphroditePostGiftPickup04 =
			{
				PlayOnce = true,
				RequiredTextLines = { "AphroditeGift04", },

				{ Cue = "/VO/Aphrodite_0058",
					PreLineFunctionName = "BoonInteractPresentation", PreLineWait = 1.0,
					StartSound = "/Leftovers/World Sounds/MapZoomInShort", EndSound = "/SFX/AphroditeBoonLoveChimes",
					Text = "You do know that I'm married, don't you, love...? I'd forgive you if you didn't, for my husband, he is always busy with his work. I'm grateful that you're there for me to talk to!" },
			},

			AphroditePostFlashback01 =
			{
				PlayOnce = true,
				RequiredTextLines = { "AphroditeFirstPickUp", "Flashback_Mother_01", },

				{ Cue = "/VO/Aphrodite_0059",
					PreLineFunctionName = "BoonInteractPresentation", PreLineWait = 1.0,
					StartSound = "/Leftovers/World Sounds/MapZoomInShort", EndSound = "/SFX/AphroditeBoonLoveChimes",
					Text = "You're going to love it on Olympus, little godling. The air is beautiful and brisk, the gardens lush, the feasting plentiful...! Why, it must be the opposite of everything to which you are accustomed!" },
			},
			AphroditePostFlashback02 =
			{
				PlayOnce = true,
				RequiredTextLines = { "Flashback_Mother_01", "AphroditePostFlashback01", },

				{ Cue = "/VO/Aphrodite_0060",
					PreLineFunctionName = "BoonInteractPresentation", PreLineWait = 1.0,
					StartSound = "/Leftovers/World Sounds/MapZoomInShort", EndSound = "/SFX/AphroditeBoonLoveChimes",
					Text = "What shall we do here once you finally arrive? Perhaps we could go out and meet some mortals! I know all too many maidens and/or noble gentlemen who'd absolutely love to get to know you." },
			},

			AphroditeVsAchilles01 =
			{
				PlayOnce = true,
				RequiredTextLines = { "AphroditeGift01", "AchillesGift01", },
				RequiredMinCompletedRuns = 10,

				{ Cue = "/VO/Aphrodite_0056",
					PreLineFunctionName = "BoonInteractPresentation", PreLineWait = 1.0,
					StartSound = "/Leftovers/World Sounds/MapZoomInShort", EndSound = "/SFX/AphroditeBoonLoveChimes",
					Text = "A little bird once told me that the shade of the great hero called Achilles now resides within your father's residence, dearest? I always wished to meet with him someday..." },
			},
			AphroditeVsAchilles02 =
			{
				PlayOnce = true,
				RequiredTextLines = { "AphroditeVsAchilles01", "AchillesPostFlashback01" },

				{ Cue = "/VO/Aphrodite_0057",
					PreLineFunctionName = "BoonInteractPresentation", PreLineWait = 1.0,
					StartSound = "/Leftovers/World Sounds/MapZoomInShort", EndSound = "/SFX/AphroditeBoonLoveChimes",
					Text = "You met Achilles after all, godling. He was quite instrumental in a war of my design. Still he resisted my attempts to sway his actions. You tell him, simply, I admire him." },
			},

			AphroditeVsMeg01 =
			{
				PlayOnce = true,
				RequiredTextLines = { "AphroditeFirstPickUp" },
				RequiredAnyTextLines = { "FuryFirstAppearance", "FuryFirstAppearanceFirstRun" },

				{ Cue = "/VO/Aphrodite_0054",
					PreLineFunctionName = "BoonInteractPresentation", PreLineWait = 1.0,
					StartSound = "/Leftovers/World Sounds/MapZoomInShort", EndSound = "/SFX/AphroditeBoonLoveChimes",
					Text = "You've had a brush with Megaera, the Fury, haven't you? Oh I know a thing or two about that one. Though, lately we Olympians no longer mingle with those living in the Underworld. You're the only exception!" },
			},
			AphroditeVsMeg02 =
			{
				PlayOnce = true,
				RequiredTextLines = { "AphroditeFirstPickUp", "MegaeraGift06" },

				{ Cue = "/VO/Aphrodite_0055",
					PreLineFunctionName = "BoonInteractPresentation", PreLineWait = 1.0,
					StartSound = "/Leftovers/World Sounds/MapZoomInShort", EndSound = "/SFX/AphroditeBoonLoveChimes",
					Text = "A little birdy told me recently that you and Megaera the Fury, why, you've grown quite close! Now do be careful around her, and, try not to get attached, there, hm?" },
			},

			AphroditeBackstory01 =
			{
				PlayOnce = true,
				RequiredTextLines = { "AphroditeFirstPickUp", "Flashback_Mother_01" },

				{ Cue = "/VO/Aphrodite_0053",
					PreLineFunctionName = "BoonInteractPresentation", PreLineWait = 1.0,
					StartSound = "/Leftovers/World Sounds/MapZoomInShort", EndSound = "/SFX/AphroditeBoonLoveChimes",
					Text = "I cannot help but wonder, dearest, why Lord Hades would have kept your mere existence hidden from us all this time. Perhaps he knew that, once you met us, you would stop at nothing to come seek us out!" },
			},

			AphroditeLowHealth01 =
			{
				PlayOnce = true,
				RequiredTextLines = { "AphroditeFirstPickUp" },
				RequiredMaxHealthFraction = 0.25,

				{ Cue = "/VO/Aphrodite_0078",
					PreLineFunctionName = "BoonInteractPresentation", PreLineWait = 1.0,
					StartSound = "/Leftovers/World Sounds/MapZoomInShort", EndSound = "/SFX/AphroditeBoonLoveChimes",
					Text = "Oh, look at you, you poor, poor thing, you're hurt! Though, let me see if I can make it better." },
			},
			AphroditeLowHealth02 =
			{
				PlayOnce = true,
				RequiredTextLines = { "AphroditeFirstPickUp" },
				RequiredMaxHealthFraction = 0.25,

				{ Cue = "/VO/Aphrodite_0079",
					PreLineFunctionName = "BoonInteractPresentation", PreLineWait = 1.0,
					StartSound = "/Leftovers/World Sounds/MapZoomInShort", EndSound = "/SFX/AphroditeBoonLoveChimes",
					Text = "Tsk, you're in no condition for an outing with me, dearest. Though, perhaps you might recover from your hardships with my aid?" },
			},

			AphroditeLegendaryPickUp01 =
			{
				PlayOnce = true,
				RequiredTextLines = { "AphroditeFirstPickUp" },
				ValuableUpgradeInRoom = {
					AllAtLeastRarity = "Rare",
					HasAtLeastRarity = "Epic",
				},
				{ Cue = "/VO/Aphrodite_0032",
					PreLineFunctionName = "BoonInteractPresentation", PreLineWait = 1.0,
					StartSound = "/Leftovers/World Sounds/MapZoomInShort", EndSound = "/SFX/AphroditeBoonLoveChimes",
					Text = "I have been waiting for a special moment to confess my great appreciation for your deeds... this moment's special enough, isn't it?" },
			},
			AphroditeLegendaryPickUp02 =
			{
				PlayOnce = true,
				RequiredTextLines = { "AphroditeFirstPickUp" },
				ValuableUpgradeInRoom = {
					AllAtLeastRarity = "Rare",
					HasAtLeastRarity = "Epic",
				},
				{ Cue = "/VO/Aphrodite_0033",
					PreLineFunctionName = "BoonInteractPresentation", PreLineWait = 1.0,
					StartSound = "/Leftovers/World Sounds/MapZoomInShort", EndSound = "/SFX/AphroditeBoonLoveChimes",
					Text = "My loveliest of blessings is reserved only for those who've earned my deepest adoration, so, congratulations, love! And here you go!" },
			},
		},

		PickupTextLineSets =
		{
			AphroditeFirstPickUp =
			{
				PlayOnce = true,
				RequiredTextLines = { "AthenaFirstPickUp", },
				{ Cue = "/VO/ZagreusField_0782", Portrait = "Portrait_Zag_Default_01", Speaker = "CharProtag",
					PreLineThreadedFunctionName = "PowerWordPresentation", PreLineThreadedFunctionArgs = { WaitTime = 4.23 },
					PostLineAnim = "ZagreusInteractEquip", PostLineAnimTarget = "Hero", PostLineFunctionName = "BoonInteractPresentation",
					Text = "I must be a mess, let's see here. Hi there! In the name of Hades! Olympus, I accept this message." },
				{ Cue = "/VO/Aphrodite_0010",
					PortraitExitWait = 1.7,
					PreContentSound = "/Leftovers/Menu Sounds/TextReveal2",
					EndSound = "/SFX/AphroditeBoonLoveChimes",
					Text = "Why hello, hello, there, little godling. I have to say you're quite the specimen, and so, I've decided I shall aid you for the moment. You interested?" },
				--[[
				{ Cue = "/VO/ZagreusField_0783", Portrait = "Portrait_Zag_Default_01", Speaker = "CharProtag",
					Text = "Interested? In the power to break hearts? Sure, I don't see why not." },
					]]--
			},
			AphroditeMiscPickup01 =
			{
				RequiredTextLines = { "AphroditeFirstPickUp" },

				{ Cue = "/VO/Aphrodite_0011",
					PreLineFunctionName = "BoonInteractPresentation", PreLineWait = 1.0,
					StartSound = "/Leftovers/World Sounds/MapZoomInShort", EndSound = "/SFX/AphroditeBoonLoveChimes",
					Text = "Did you miss me, little godling, hm? I thought I'd steal away a bit and that together we might make up for lost time." },
			},
			AphroditeMiscPickup02 =
			{
				RequiredTextLines = { "AphroditeFirstPickUp" },

				{ Cue = "/VO/Aphrodite_0012",
					PreLineFunctionName = "BoonInteractPresentation", PreLineWait = 1.0,
					StartSound = "/Leftovers/World Sounds/MapZoomInShort", EndSound = "/SFX/AphroditeBoonLoveChimes",
					Text = "Hello again, there, little godling, let's get to it, hm? I want what you want; there's no further need for words." },
			},
			AphroditeMiscPickup03 =
			{
				RequiredTextLines = { "AphroditeFirstPickUp" },

				{ Cue = "/VO/Aphrodite_0013",
					PreLineFunctionName = "BoonInteractPresentation", PreLineWait = 1.0,
					StartSound = "/Leftovers/World Sounds/MapZoomInShort", EndSound = "/SFX/AphroditeBoonLoveChimes",
					Text = "Oh, boo, looks like you've rather got yourself into a bind, there, haven't you. Though, not to worry, dearest, I can pull some strings." },
			},
			AphroditeMiscPickup04 =
			{
				RequiredTextLines = { "AphroditeFirstPickUp" },

				{ Cue = "/VO/Aphrodite_0014",
					PreLineFunctionName = "BoonInteractPresentation", PreLineWait = 1.0,
					StartSound = "/Leftovers/World Sounds/MapZoomInShort", EndSound = "/SFX/AphroditeBoonLoveChimes",
					Text = "There, there, dearest, you'll tell me all your troubles just as soon as you arrive, so let's just get you out of there for now." },
			},
			AphroditeMiscPickup05 =
			{
				RequiredTextLines = { "AphroditeFirstPickUp" },

				{ Cue = "/VO/Aphrodite_0015",
					PreLineFunctionName = "BoonInteractPresentation", PreLineWait = 1.0,
					StartSound = "/Leftovers/World Sounds/MapZoomInShort", EndSound = "/SFX/AphroditeBoonLoveChimes",
					Text = "What is it, love, are you still having problems with the dead? I swear, you'd think they had enough of me in life!" },
			},
			AphroditeMiscPickup06 =
			{
				RequiredTextLines = { "AphroditeFirstPickUp" },

				{ Cue = "/VO/Aphrodite_0016",
					PreLineFunctionName = "BoonInteractPresentation", PreLineWait = 1.0,
					StartSound = "/Leftovers/World Sounds/MapZoomInShort", EndSound = "/SFX/AphroditeBoonLoveChimes",
					Text = "What did I miss since last time, anything of interest, hm? You'll have to fill me in once you break free, dearest." },
			},
			AphroditeMiscPickup07 =
			{
				RequiredTextLines = { "AphroditeFirstPickUp" },

				{ Cue = "/VO/Aphrodite_0017",
					PreLineFunctionName = "BoonInteractPresentation", PreLineWait = 1.0,
					StartSound = "/Leftovers/World Sounds/MapZoomInShort", EndSound = "/SFX/AphroditeBoonLoveChimes",
					Text = "Well, look at you, there, love! So well-prepared to take on any danger that may come! But, I must wonder, are you well-prepared for this?" },
			},
			AphroditeMiscPickup08 =
			{
				RequiredTextLines = { "AphroditeFirstPickUp" },

				{ Cue = "/VO/Aphrodite_0018",
					PreLineFunctionName = "BoonInteractPresentation", PreLineWait = 1.0,
					StartSound = "/Leftovers/World Sounds/MapZoomInShort", EndSound = "/SFX/AphroditeBoonLoveChimes",
					Text = "Ready yourself, dearest, because you and I? We're going to have ourselves a little outing I expect that neither one of us shall soon forget." },
			},
			AphroditeMiscPickup09 =
			{
				RequiredTextLines = { "AphroditeFirstPickUp" },

				{ Cue = "/VO/Aphrodite_0019",
					PreLineFunctionName = "BoonInteractPresentation", PreLineWait = 1.0,
					StartSound = "/Leftovers/World Sounds/MapZoomInShort", EndSound = "/SFX/AphroditeBoonLoveChimes",
					Text = "Would you by any chance have room, there, in your heart? For a most-gentle blessing from a goddess such as me?" },
			},
			AphroditeMiscPickup10 =
			{
				RequiredTextLines = { "AphroditeFirstPickUp" },

				{ Cue = "/VO/Aphrodite_0020",
					PreLineFunctionName = "BoonInteractPresentation", PreLineWait = 1.0,
					StartSound = "/Leftovers/World Sounds/MapZoomInShort", EndSound = "/SFX/AphroditeBoonLoveChimes",
					Text = "Don't lose heart, now, little godling! I won't have you giving up before you get to see me in the flesh among the gardens of Olympus here...!" },
			},
			AphroditeMiscPickup11 =
			{
				RequiredTextLines = { "AphroditeFirstPickUp" },

				{ Cue = "/VO/Aphrodite_0021",
					PreLineFunctionName = "BoonInteractPresentation", PreLineWait = 1.0,
					StartSound = "/Leftovers/World Sounds/MapZoomInShort", EndSound = "/SFX/AphroditeBoonLoveChimes",
					Text = "Dearest, I've known many gods and godlings through the ages; and, I have to say, you're quite intriguing, even for our kind." },
			},
			AphroditeMiscPickup12 =
			{
				RequiredTextLines = { "AphroditeFirstPickUp" },

				{ Cue = "/VO/Aphrodite_0022",
					PreLineFunctionName = "BoonInteractPresentation", PreLineWait = 1.0,
					StartSound = "/Leftovers/World Sounds/MapZoomInShort", EndSound = "/SFX/AphroditeBoonLoveChimes",
					Text = "Oh, dearest, I suspect we'll have ourselves a most exciting time together, you and I! Just do your best and it'll all be fine!" },
			},
			AphroditeMiscPickup13 =
			{
				RequiredTextLines = { "AphroditeFirstPickUp" },

				{ Cue = "/VO/Aphrodite_0023",
					PreLineFunctionName = "BoonInteractPresentation", PreLineWait = 1.0,
					StartSound = "/Leftovers/World Sounds/MapZoomInShort", EndSound = "/SFX/AphroditeBoonLoveChimes",
					Text = "I am always here, or close enough, to help you through whatever troubles you may face, my little godling. So do not hesitate to call upon me, hm?" },
			},
			AphroditeMiscPickup14 =
			{
				RequiredTextLines = { "AphroditeFirstPickUp" },

				{ Cue = "/VO/Aphrodite_0024",
					PreLineFunctionName = "BoonInteractPresentation", PreLineWait = 1.0,
					StartSound = "/Leftovers/World Sounds/MapZoomInShort", EndSound = "/SFX/AphroditeBoonLoveChimes",
					Text = "I'd ask you show me a good time, there, love, although I almost can't imagine a good time where you reside! So dreary, constantly!" },
			},
			AphroditeMiscPickup15 =
			{
				RequiredTextLines = { "AphroditeFirstPickUp" },

				{ Cue = "/VO/Aphrodite_0025",
					PreLineFunctionName = "BoonInteractPresentation", PreLineWait = 1.0,
					StartSound = "/Leftovers/World Sounds/MapZoomInShort", EndSound = "/SFX/AphroditeBoonLoveChimes",
					Text = "I missed you terribly, my little godling! All that I ask is that you do not die on me again, why, I don't think that I can take it anymore!" },
			},
			AphroditeMiscPickup16 =
			{
				RequiredTextLines = { "AphroditeFirstPickUp" },

				{ Cue = "/VO/Aphrodite_0026",
					PreLineFunctionName = "BoonInteractPresentation", PreLineWait = 1.0,
					StartSound = "/Leftovers/World Sounds/MapZoomInShort", EndSound = "/SFX/AphroditeBoonLoveChimes",
					Text = "How you must yearn to reach the surface, little godling! It likewise stirs in me a yearning to assist you, by all means at my disposal!" },
			},
			AphroditeMiscPickup17 =
			{
				RequiredTextLines = { "AphroditeFirstPickUp" },

				{ Cue = "/VO/Aphrodite_0027",
					PreLineFunctionName = "BoonInteractPresentation", PreLineWait = 1.0,
					StartSound = "/Leftovers/World Sounds/MapZoomInShort", EndSound = "/SFX/AphroditeBoonLoveChimes",
					Text = "No need to worry any longer, dearest! I bring you strength and comfort, and I shall be watching every step of yours most carefully." },
			},
			AphroditeMiscPickup18 =
			{
				RequiredTextLines = { "AphroditeFirstPickUp" },

				{ Cue = "/VO/Aphrodite_0028",
					PreLineFunctionName = "BoonInteractPresentation", PreLineWait = 1.0,
					StartSound = "/Leftovers/World Sounds/MapZoomInShort", EndSound = "/SFX/AphroditeBoonLoveChimes",
					Text = "Ah, how I long to see you face-to-face! Until such time, however, this old means of keeping touch shall have to do. So you take care, now, hm?" },
			},
			AphroditeMiscPickup19 =
			{
				RequiredTextLines = { "AphroditeFirstPickUp" },

				{ Cue = "/VO/Aphrodite_0029",
					PreLineFunctionName = "BoonInteractPresentation", PreLineWait = 1.0,
					StartSound = "/Leftovers/World Sounds/MapZoomInShort", EndSound = "/SFX/AphroditeBoonLoveChimes",
					Text = "You know I would do anything to have you here among us, don't you, love? Oh, I just hope my blessings are enough...!" },
			},
			AphroditeMiscPickup20 =
			{
				RequiredTextLines = { "AphroditeFirstPickUp" },

				{ Cue = "/VO/Aphrodite_0030",
					PreLineFunctionName = "BoonInteractPresentation", PreLineWait = 1.0,
					StartSound = "/Leftovers/World Sounds/MapZoomInShort", EndSound = "/SFX/AphroditeBoonLoveChimes",
					Text = "Love tends to blossom in the strangest places at the strangest times, you know that, don't you, dearest? All one can do is entertain the chance." },
			},
			AphroditeMiscPickup21 =
			{
				RequiredTextLines = { "AphroditeFirstPickUp" },

				{ Cue = "/VO/Aphrodite_0031",
					PreLineFunctionName = "BoonInteractPresentation", PreLineWait = 1.0,
					StartSound = "/Leftovers/World Sounds/MapZoomInShort", EndSound = "/SFX/AphroditeBoonLoveChimes",
					Text = "Don't work yourself too hard down there, you promise, little godling? We need you in good shape and spirits on Olympus here." },
			},
		},

		BoughtTextLines =
		{
			AphroditeLootBought01 =
			{
				PlayOnce = true,

				{ Cue = "/VO/Aphrodite_0061",
					PreLineFunctionName = "BoonInteractPresentation", PreLineWait = 1.0,
					StartSound = "/Leftovers/World Sounds/MapZoomInShort", EndSound = "/SFX/AphroditeBoonLoveChimes",
					Text = "Looks like we meet again, dearest, here among the foul detritus of the boatman's wares! You truly take me to the best of places!" },
			},
			AphroditeLootBought02 =
			{
				PlayOnce = true,

				{ Cue = "/VO/Aphrodite_0062",
					PreLineFunctionName = "BoonInteractPresentation", PreLineWait = 1.0,
					StartSound = "/Leftovers/World Sounds/MapZoomInShort", EndSound = "/SFX/AphroditeBoonLoveChimes",
					Text = "At first I didn't know how to get through to that odd river-boatman, Charon. Turns out he lusts for coin, and now I understand him well!" },
			},
		},

		RejectionTextLines =
		{
			AphroditeRejection01 =
			{
				{ Cue = "/VO/Aphrodite_0063",
					PreLineFunctionName = "BoonInteractPresentation", PreLineWait = 1.0,
					StartSound = "/Leftovers/World Sounds/MapZoomInShort", EndSound = "/SFX/AphroditeBoonLoveChimes",
					Text = "And here I was beginning to think that we had something special going, no...? Look here, little godling, let me save you lots of future suffering: I happen to be the jealous type." },
			},
			AphroditeRejection02 =
			{
				{ Cue = "/VO/Aphrodite_0064",
					PreLineFunctionName = "BoonInteractPresentation", PreLineWait = 1.0,
					StartSound = "/Leftovers/World Sounds/MapZoomInShort", EndSound = "/SFX/AphroditeBoonLoveChimes",
					Text = "You'd best not take for granted my affection, godling. Yes, I've lots of it to go around; but I can just as easily rescind such privileges." },
			},
			AphroditeRejection03 =
			{
				{ Cue = "/VO/Aphrodite_0065",
					PreLineFunctionName = "BoonInteractPresentation", PreLineWait = 1.0,
					StartSound = "/Leftovers/World Sounds/MapZoomInShort", EndSound = "/SFX/AphroditeBoonLoveChimes",
					Text = "They say a lot of things about me, dearest; and they'll tell you, in your dealings with me, ample caution is in order. Let me show you why." },
			},
			AphroditeRejection04 =
			{
				{ Cue = "/VO/Aphrodite_0066",
					PreLineFunctionName = "BoonInteractPresentation", PreLineWait = 1.0,
					StartSound = "/Leftovers/World Sounds/MapZoomInShort", EndSound = "/SFX/AphroditeBoonLoveChimes",
					Text = "Don't ever take me for some thoughtless nymph to be manipulated, dearest. I expect reciprocal devotion from you, do you understand?" },
			},
			AphroditeRejection05 =
			{
				{ Cue = "/VO/Aphrodite_0067",
					PreLineFunctionName = "BoonInteractPresentation", PreLineWait = 1.0,
					StartSound = "/Leftovers/World Sounds/MapZoomInShort", EndSound = "/SFX/AphroditeBoonLoveChimes",
					Text = "Oh really? You shall find I don't take such rejections lying down, and you shall find it out the hard way." },
			},
			AphroditeRejection06 =
			{
				{ Cue = "/VO/Aphrodite_0068",
					PreLineFunctionName = "BoonInteractPresentation", PreLineWait = 1.0,
					StartSound = "/Leftovers/World Sounds/MapZoomInShort", EndSound = "/SFX/AphroditeBoonLoveChimes",
					Text = "If it's your wish to test the limits of the fine relationship we've built, why then, I can confirm you're testing them, all right." },
			},
		},

		RejectionVoiceLines =
		{
			RandomRemaining = true,
			BreakIfPlayed = true,
			PreLineWait = 1.0,
			RequiredEncounters = { "DevotionTest", },
			SuccessiveChanceToPlay = 0.5,

			-- Forgive me, Aphrodite.
			{ Cue = "/VO/ZagreusField_0407" },
			-- Did what I had to do.
			{ Cue = "/VO/ZagreusField_0408", RequiredPlayed = { "/VO/ZagreusField_0407" } },
			-- She'll get over it.
			{ Cue = "/VO/ZagreusField_0410", RequiredPlayed = { "/VO/ZagreusField_0407" } },
			-- Damned either way I guess.
			{ Cue = "/VO/ZagreusField_0167", RequiredPlayed = { "/VO/ZagreusField_0407" } },
			-- So that's the way it is then.
			{ Cue = "/VO/ZagreusField_0168", RequiredPlayed = { "/VO/ZagreusField_0407" } },
		},

		MakeUpTextLines =
		{
			AphroditeMakeUp01 =
			{
				{ Cue = "/VO/Aphrodite_0069",
					PreLineFunctionName = "BoonInteractPresentation", PreLineWait = 1.0,
					StartSound = "/Leftovers/World Sounds/MapZoomInShort", EndSound = "/SFX/AphroditeBoonLoveChimes",
					Text = "Let's say we kissed and made up, dearest. Just, do not anger me again, or I might come on down and kill you there myself!" },
			},
			AphroditeMakeUp02 =
			{
				{ Cue = "/VO/Aphrodite_0070",
					PreLineFunctionName = "BoonInteractPresentation", PreLineWait = 1.0,
					StartSound = "/Leftovers/World Sounds/MapZoomInShort", EndSound = "/SFX/AphroditeBoonLoveChimes",
					Text = "Alas that passion sometimes drives me into vengeance, dearest! Yet, who among us isn't without vices, hm?" },
			},
			AphroditeMakeUp03 =
			{
				{ Cue = "/VO/Aphrodite_0071",
					PreLineFunctionName = "BoonInteractPresentation", PreLineWait = 1.0,
					StartSound = "/Leftovers/World Sounds/MapZoomInShort", EndSound = "/SFX/AphroditeBoonLoveChimes",
					Text = "Oh, how I hate to fight with you like this! Let's forgive each other and forget, go back to how things used to be?" },
			},
			AphroditeMakeUp04 =
			{
				{ Cue = "/VO/Aphrodite_0072",
					PreLineFunctionName = "BoonInteractPresentation", PreLineWait = 1.0,
					StartSound = "/Leftovers/World Sounds/MapZoomInShort", EndSound = "/SFX/AphroditeBoonLoveChimes",
					Text = "I'm not angry with you any longer, dearest! Though, might I suggest you take some extra steps to keep it that way, hm?" },
			},
			AphroditeMakeUp05 =
			{
				{ Cue = "/VO/Aphrodite_0073",
					PreLineFunctionName = "BoonInteractPresentation", PreLineWait = 1.0,
					StartSound = "/Leftovers/World Sounds/MapZoomInShort", EndSound = "/SFX/AphroditeBoonLoveChimes",
					Text = "A loving heart is a forgiving heart, don't you agree? So I shall let this little matter slide, and you've my loving heart to thank for it, hm-hm!" },
			},
			AphroditeMakeUp06 =
			{
				{ Cue = "/VO/Aphrodite_0074",
					PreLineFunctionName = "BoonInteractPresentation", PreLineWait = 1.0,
					StartSound = "/Leftovers/World Sounds/MapZoomInShort", EndSound = "/SFX/AphroditeBoonLoveChimes",
					Text = "The truth is I'm a lover, not a fighter, dearest. So how about we call this matter put to bed, and get on with our lives?" },
			},
		},

		GiftTextLineSets =
		{
			-- gives gift in exchange
			AphroditeGift01 =
			{
				PlayOnce = true,
				{ Cue = "/VO/ZagreusHome_0125", Portrait = "Portrait_Zag_Default_01", Speaker = "CharProtag",
					PreLineAnim = "ZagreusTalkEmpathyStart", PreLineAnimTarget = "Hero",
					PostLineAnim = "ZagreusTalkEmpathy_Return", PostLineAnimTarget = "Hero",
					PostLineFunctionName = "BoonInteractPresentation",
					Text = "Lady Aphrodite, I am truly blessed simply to have made your acquaintance, so, this is for you." },
				{ Cue = "/VO/Aphrodite_0037",
					PortraitExitWait = 1.0,
					StartSound = "/Leftovers/World Sounds/MapZoomInShort", EndSound = "/SFX/AphroditeBoonLoveChimes",
					Text = "Lasting relationships are built on reciprocity. So if you lavish me with gifts, why, what am I to do but give you something in return?" },
			},
			AphroditeGift02 =
			{
				PlayOnce = true,
				{ Cue = "/VO/ZagreusHome_0536", Portrait = "Portrait_Zag_Default_01", Speaker = "CharProtag",
					PreLineAnim = "ZagreusTalkDenialStart", PreLineAnimTarget = "Hero",
					PostLineAnim = "ZagreusTalkDenialReturnToIdle", PostLineAnimTarget = "Hero",
					PostLineFunctionName = "BoonInteractPresentation",
					Text = "My lady Aphrodite, if not for our acquaintance, I am certain that my days or nights would be much drearier indeed." },
				{ Cue = "/VO/Aphrodite_0034",
					PortraitExitWait = 1.0,
					StartSound = "/Leftovers/World Sounds/MapZoomInShort", EndSound = "/SFX/AphroditeBoonLoveChimes",
					Text = "Why, dearest, such a wonderfully thoughtful gift, for me? I love it, and I would be lying if I said you shouldn't have!" },
			},
			AphroditeGift03 =
			{
				PlayOnce = true,
				{ Cue = "/VO/ZagreusHome_0537", Portrait = "Portrait_Zag_Default_01", Speaker = "CharProtag",
					PreLineAnim = "ZagreusTalkDenialStart", PreLineAnimTarget = "Hero",
					PostLineAnim = "ZagreusTalkDenialReturnToIdle", PostLineAnimTarget = "Hero",
					PostLineFunctionName = "BoonInteractPresentation",
					Text = "Lady Aphrodite, I'm afraid there really isn't much here worthy of you, but perhaps this can suffice." },
				{ Cue = "/VO/Aphrodite_0035",
					PortraitExitWait = 1.0,
					StartSound = "/Leftovers/World Sounds/MapZoomInShort", EndSound = "/SFX/AphroditeBoonLoveChimes",
					Text = "My, but if this isn't such a treasure to behold, and I accept it as a sign of your affection! Of something even more, perhaps...?" },
			},
			AphroditeGift04 =
			{
				PlayOnce = true,
				{ Cue = "/VO/ZagreusHome_0538", Portrait = "Portrait_Zag_Default_01", Speaker = "CharProtag",
					PreLineAnim = "ZagreusTalkDenialStart", PreLineAnimTarget = "Hero",
					PostLineAnim = "ZagreusTalkDenialReturnToIdle", PostLineAnimTarget = "Hero",
					PostLineFunctionName = "BoonInteractPresentation",
					Text = "Dear Aphrodite, surely you have all the offerings you can stand, but I would ask that you accept one more." },
				{ Cue = "/VO/Aphrodite_0036",
					PortraitExitWait = 1.0,
					StartSound = "/Leftovers/World Sounds/MapZoomInShort", EndSound = "/SFX/AphroditeBoonLoveChimes",
					Text = "Ah, dearest, but it stirs my heart to know you care so deeply for our wonderful relationship! To celebrate it with such princely gifts!" },
			},
		},

		GiftGivenVoiceLines =
		{
			BreakIfPlayed = true,
			PreLineWait = 1.0,
			PlayFromTarget = true,

			-- I'm honored, Aphrodite.
			{ Cue = "/VO/ZagreusHome_0325" },
		},
	},

	-- Dionysus
	DionysusUpgrade =
	{
		InheritFrom = { "BaseLoot", "BaseSoundPackage" },
		CanReceiveGift = true,
		AlwaysShowDefaultUseText = true,
		Weight = 10,
		Icon = "BoonSymbolDionysus",
		DoorIcon = "BoonSymbolDionysusIsometric",
		Color = { 128, 0, 128, 255 },
		LootColor = {200, 0, 255, 255},
		DebugOnly = true,

		PriorityUpgrades = {"DionysusWeaponTrait", "DionysusRushTrait", "DionysusRangedTrait",},
		WeaponUpgrades = {"DionysusWeaponTrait", "DionysusRushTrait", "DionysusRangedTrait", },
		Traits = { "DoorHealTrait", "DionysusDeathTrait"},
		Consumables = { "VariableHealDrop" },

		LinkedUpgrades =
		{
			DionysusDurationTrait =
			{
				OneOf = { "DionysusRushTrait", "DionysusRangedTrait", "DionysusWeaponTrait" },
			},
			DionysusAoETrait =
			{
				OneOf = { "DionysusRushTrait", "DionysusRangedTrait", "DionysusWeaponTrait" },
			},
			DionysusSlowTrait =
			{
				OneOf = { "DionysusRushTrait", "DionysusRangedTrait", "DionysusWeaponTrait" },
			},
			ContinuousWineTrait =
			{
				OneOf = { "DionysusDurationTrait", "DionysusAoETrait" },
			}
		},

		Speaker = "NPC_Dionysus_01",
		Portrait = "Portrait_Dionysus_Default_01",
		Gender = "Male",
		SpawnSound = "/SFX/DionysusBoonWineLaugh",
		FlavorTextIds =
		{
			"DionysusUpgrade_FlavorText01",
			"DionysusUpgrade_FlavorText02",
			"DionysusUpgrade_FlavorText03",
		},
	},

	-- Athena
	AthenaUpgrade =
	{
		InheritFrom = { "BaseLoot", "BaseSoundPackage" },
		CanReceiveGift = true,
		AlwaysShowDefaultUseText = true,
		Weight = 10,
		Icon = "BoonSymbolAthena",
		DoorIcon = "BoonSymbolAthenaIsometric",
		Color = { 255, 215, 255, 255 },
		LightingColor = {253, 189, 49, 255},
		LootColor = {96, 64, 255, 255},
		ColorGrade = "Team02",
		PriorityUpgrades = {"AthenaWeaponTrait", "AthenaSecondaryTrait", "AthenaRushTrait", "AthenaRangedTrait" },
		WeaponUpgrades = {"AthenaWeaponTrait", "AthenaRushTrait", "AthenaRangedTrait", "AthenaSecondaryTrait" },
		Traits = { "TrapDamageTrait", "EnemyDamageTrait", "AthenaRetaliateTrait" },
		Consumables = { "MoneyDrop" },

		LinkedUpgrades =
		{
			AthenaShieldTrait =
			{
				OneOf = { "AthenaWeaponTrait", "AthenaRushTrait", "AthenaRetaliateTrait", "AthenaSecondaryTrait" },
			},
			ShieldHitTrait =
			{
				OneOf = { "AthenaShieldTrait" }
			}
		},

		Speaker = "NPC_Athena_01",
		Portrait = "Portrait_Athena_Default_01",
		Gender = "Female",
		SpawnSound = "/SFX/AthenaBoonHolyShield",
		FlavorTextIds =
		{
			"AthenaUpgrade_FlavorText01",
			"AthenaUpgrade_FlavorText02",
			"AthenaUpgrade_FlavorText03",
		},

		OnSpawnVoiceLines =
		{
			BreakIfPlayed = true,
			RandomRemaining = true,
			PlayOnceThisRun = true,
			PreLineWait = 0.85,
			ChanceToPlay = 0.33,
			RequiredTextLines = { "AthenaFirstPickup" },
			RequiredFalseEncounters = { "DevotionTest", "DevotionTestTartarus", "DevotionTestAsphodel", "Shop" },

			-- Lady Athena...
			{ Cue = "/VO/ZagreusField_0680" },
			-- Goddess Athena...
			{ Cue = "/VO/ZagreusField_0681" },
		},

		PriorityPickupTextLineSets =
		{
			-- about other gods
			AthenaAboutZeus01 =
			{
				PlayOnce = true,
				RequiredTextLines = { "ZeusFirstPickUp", "PoseidonFirstPickUp", "AthenaFirstPickUp", "AphroditeFirstPickUp", "AresFirstPickUp", "ArtemisFirstPickUp" },
				RequiredGodLoot = "ZeusUpgrade",

				{ Cue = "/VO/Athena_0034",
					PreLineFunctionName = "BoonInteractPresentation", PreLineWait = 1.0,
					StartSound = "/Leftovers/World Sounds/MapZoomInShort", EndSound = "/SFX/PoseidonBoonWaveCrash",
					Text = "I understand you've been in contact with my father? Your uncle Zeus, I mean. He's taken interest in your plight; you should feel honored!" },
			},
			AthenaAboutPoseidon01 =
			{
				PlayOnce = true,
				RequiredTextLines = { "ZeusFirstPickUp", "PoseidonFirstPickUp", "AthenaFirstPickUp", "AphroditeFirstPickUp", "AresFirstPickUp", "ArtemisFirstPickUp" },
				RequiredGodLoot = "AthenaUpgrade",

				{ Cue = "/VO/Athena_0035",
					PreLineFunctionName = "BoonInteractPresentation", PreLineWait = 1.0,
					StartSound = "/Leftovers/World Sounds/MapZoomInShort", EndSound = "/SFX/PoseidonBoonWaveCrash",
					Text = "You've met the master of the seas, Poseidon, haven't you. Our uncle's affable but quick to anger. Be on your guard with him, is my advice." },
			},
			AthenaAboutAphrodite01 =
			{
				PlayOnce = true,
				RequiredTextLines = { "ZeusFirstPickUp", "PoseidonFirstPickUp", "AthenaFirstPickUp", "AphroditeFirstPickUp", "AresFirstPickUp", "ArtemisFirstPickUp" },
				RequiredGodLoot = "AphroditeUpgrade",

				{ Cue = "/VO/Athena_0033",
					PreLineFunctionName = "BoonInteractPresentation", PreLineWait = 1.0,
					StartSound = "/Leftovers/World Sounds/MapZoomInShort", EndSound = "/SFX/PoseidonBoonWaveCrash",
					Text = "Cousin, you've met Aphrodite, no? She likes beguiling others with her charms; but her intentions with you I believe are pure. You'll find our strengths are complementary." },
			},
			AthenaAboutAres01 =
			{
				PlayOnce = true,
				RequiredTextLines = { "ZeusFirstPickUp", "PoseidonFirstPickUp", "AthenaFirstPickUp", "AphroditeFirstPickUp", "AresFirstPickUp", "ArtemisFirstPickUp" },
				RequiredGodLoot = "AresUpgrade",

				{ Cue = "/VO/Athena_0036",
					PreLineFunctionName = "BoonInteractPresentation", PreLineWait = 1.0,
					StartSound = "/Leftovers/World Sounds/MapZoomInShort", EndSound = "/SFX/PoseidonBoonWaveCrash",
					Text = "My warlike brother Ares reached you, didn't he. I've always found his conduct quite disturbing. At least it seems he's helping you for now." },
			},
			AthenaAboutArtemis01 =
			{
				PlayOnce = true,
				RequiredTextLines = { "ZeusFirstPickUp", "PoseidonFirstPickUp", "AthenaFirstPickUp", "AphroditeFirstPickUp", "AresFirstPickUp", "ArtemisFirstPickUp" },
				RequiredGodLoot = "ArtemisUpgrade",

				{ Cue = "/VO/Athena_0037",
					PreLineFunctionName = "BoonInteractPresentation", PreLineWait = 1.0,
					StartSound = "/Leftovers/World Sounds/MapZoomInShort", EndSound = "/SFX/PoseidonBoonWaveCrash",
					Text = "I'll tell you something, Cousin: If even Artemis is aiding you, it's proof your cause is just. She doesn't often take an interest in family affairs." },
			},
			AthenaAboutDionysus01 =
			{
				PlayOnce = true,
				RequiredTextLines = { "ZeusFirstPickUp", "PoseidonFirstPickUp", "AthenaFirstPickUp", "AphroditeFirstPickUp", "AresFirstPickUp", "ArtemisFirstPickUp" },
				RequiredGodLoot = "DionysusUpgrade",

				{ Cue = "/VO/Athena_0038",
					PreLineFunctionName = "BoonInteractPresentation", PreLineWait = 1.0,
					StartSound = "/Leftovers/World Sounds/MapZoomInShort", EndSound = "/SFX/PoseidonBoonWaveCrash",
					Text = "Did Dionysus truly visit you before? He tends to seek out revelry, not conflict. I'm pleased to know he's making himself useful here." },
			},

			AthenaPostGiftPickup01 =
			{
				PlayOnce = true,
				RequiredTextLines = { "AthenaGift01", },

				{ Cue = "/VO/Athena_0031",
					PreLineFunctionName = "BoonInteractPresentation", PreLineWait = 1.0,
					StartSound = "/Leftovers/World Sounds/MapZoomInShort", EndSound = "/SFX/AthenaBoonHolyShield",
					Text = "I so look forward to our meeting face to face amongst the gods, dear Cousin. Olympus shall be merrier and wiser once you're here." },
			},
			AthenaPostGiftPickup02 =
			{
				PlayOnce = true,
				RequiredTextLines = { "AthenaGift02", },

				{ Cue = "/VO/Athena_0032",
					PreLineFunctionName = "BoonInteractPresentation", PreLineWait = 1.0,
					StartSound = "/Leftovers/World Sounds/MapZoomInShort", EndSound = "/SFX/AthenaBoonHolyShield",
					Text = "Hail and good tidings to you, noble Cousin. May you be swift and thorough vanquishing the dead who dare oppose you." },
			},

			AthenaVsOlympians01 =
			{
				PlayOnce = true,
				RequiredTextLines = { "AthenaFirstPickUp", "PoseidonFirstPickUp", "ZeusFirstPickUp", "ArtemisFirstPickUp", "AphroditeFirstPickUp", "DionysusFirstPickUp", "AresFirstPickUp" },

				{ Cue = "/VO/Athena_0041",
					PreLineFunctionName = "BoonInteractPresentation", PreLineWait = 1.0,
					StartSound = "/Leftovers/World Sounds/MapZoomInShort", EndSound = "/SFX/AthenaBoonHolyShield",
					Text = "You've met your distant relatives by now. We don't all share the same demeanor, nor see eye to eye. Though, all of us, I think, wish you the best." },
			},

			AthenaBackstory01 =
			{
				PlayOnce = true,
				RequiredTextLines = { "AthenaFirstPickUp", "NyxFirstMeeting" },

				{ Cue = "/VO/Athena_0042",
					PreLineFunctionName = "BoonInteractPresentation", PreLineWait = 1.0,
					StartSound = "/Leftovers/World Sounds/MapZoomInShort", EndSound = "/SFX/AthenaBoonHolyShield",
					Text = "The one called Nyx... she is your mother, as I understand? We Olympians rarely consort with the chthonic gods. Though Nyx herself reached out to me about your plight, and I was spurred to act." },
			},
			--[[
			AthenaBackstory02 =
			{
				PlayOnce = true,
				RequiredTextLines = { "AthenaFirstPickUp", "NyxFirstMeeting", "Flashback_Mother_01" },

				{ Cue = "/VO/Athena_0043",
					PreLineFunctionName = "BoonInteractPresentation", PreLineWait = 1.0,
					StartSound = "/Leftovers/World Sounds/MapZoomInShort", EndSound = "/SFX/AthenaBoonHolyShield",
					Text = "Please send the goddess Nyx my kind regards. That she supports you in your effort to escape her own domain suggests a selflessness I would not have expected." },
			},
			]]--
			AthenaBackstory03 =
			{
				PlayOnce = true,
				RequiredTextLines = { "AthenaBackstory01" },

				{ Cue = "/VO/Athena_0040",
					PreLineFunctionName = "BoonInteractPresentation", PreLineWait = 1.0,
					StartSound = "/Leftovers/World Sounds/MapZoomInShort", EndSound = "/SFX/AthenaBoonHolyShield",
					Text = "It's such a cruelty that your father hid the knowledge of your birth and life from us, my Cousin. It's unacceptable." },
			},
			AthenaBackstory04 =
			{
				PlayOnce = true,
				RequiredTextLines = { "AthenaFirstPickUp", "ZeusFirstPickUp", "HadesFirstMeeting" },

				{ Cue = "/VO/Athena_0044",
					PreLineFunctionName = "BoonInteractPresentation", PreLineWait = 1.0,
					StartSound = "/Leftovers/World Sounds/MapZoomInShort", EndSound = "/SFX/AthenaBoonHolyShield",
					Text = "Your father Hades and my father Zeus have not communicated in some time, and Zeus refuses to explain. Something transpired between the two of them. Perhaps you know better than I." },
			},
			AthenaBackstory05 =
			{
				PlayOnce = true,
				RequiredTextLines = { "AthenaVsOlympians01" },

				{ Cue = "/VO/Athena_0045",
					PreLineFunctionName = "BoonInteractPresentation", PreLineWait = 1.0,
					StartSound = "/Leftovers/World Sounds/MapZoomInShort", EndSound = "/SFX/AthenaBoonHolyShield",
					Text = "There's something that I've wished to tell you, Zagreus: There is no shame in your upbringing. Many of us on Olympus, we likewise were born and raised under the strangest circumstances. Someday I'll have to tell you about mine." },
			},

			AthenaPostFlashback01 =
			{
				PlayOnce = true,
				RequiredTextLines = { "HadesPostFlashback01" },

				{ Cue = "/VO/Athena_0039",
					PreLineFunctionName = "BoonInteractPresentation", PreLineWait = 1.0,
					StartSound = "/Leftovers/World Sounds/MapZoomInShort", EndSound = "/SFX/AthenaBoonHolyShield",
					Text = "You're nothing like your father, Zagreus. I mean that as a compliment. He cut himself off from the rest of us. Many times have we attempted peace, to no avail." },
			},

			AthenaRunProgress01 =
			{
				PlayOnce = true,
				RequiredRoomLastRun = "B_Boss01",

				{ Cue = "/VO/Athena_0046",
					PreLineFunctionName = "BoonInteractPresentation", PreLineWait = 1.0,
					StartSound = "/Leftovers/World Sounds/MapZoomInShort", EndSound = "/SFX/AthenaBoonHolyShield",
					Text = "It comforts me to see how far you've come, Cousin. And I am confident that you shall make your way, eventually. I shall look forward to our conversations then." },
			},

			AthenaHasWeapon01 =
			{
				PlayOnce = true,
				RequiredTextLines = { "AthenaFirstPickUp" },
				RequiredWeapon = "SpearWeapon",

				{ Cue = "/VO/Athena_0068",
					PreLineFunctionName = "BoonInteractPresentation", PreLineWait = 1.0,
					StartSound = "/Leftovers/World Sounds/MapZoomInShort", EndSound = "/SFX/AthenaBoonHolyShield",
					Text = "You brandish the Eternal Spear we call Varatha...! So then it wasn't lost during the war. A magnificent weapon, in deserving hands." },
			},
			AthenaHasWeapon02 =
			{
				PlayOnce = true,
				RequiredTextLines = { "AthenaFirstPickUp" },
				RequiredWeapon = "BowWeapon",

				{ Cue = "/VO/Athena_0069",
					PreLineFunctionName = "BoonInteractPresentation", PreLineWait = 1.0,
					StartSound = "/Leftovers/World Sounds/MapZoomInShort", EndSound = "/SFX/AthenaBoonHolyShield",
					Text = "Why, you wield Coronacht the Heart-Seeker...! I never took you for an archer, though the power of that bow is undeniable. Use it wisely!" },
			},
			AthenaHasWeapon03 =
			{
				PlayOnce = true,
				RequiredTextLines = { "AthenaFirstPickUp" },
				RequiredWeapon = "ShieldWeapon",

				{ Cue = "/VO/Athena_0070",
					PreLineFunctionName = "BoonInteractPresentation", PreLineWait = 1.0,
					StartSound = "/Leftovers/World Sounds/MapZoomInShort", EndSound = "/SFX/AthenaBoonHolyShield",
					Text = "You bear Aegis, the original itself...! My own shield was forged much later, in its image. You'll have to tell me someday how you found it." },
			},

			AthenaLowHealth01 =
			{
				PlayOnce = true,
				RequiredTextLines = { "AthenaFirstPickUp" },
				RequiredMaxHealthFraction = 0.25,

				{ Cue = "/VO/Athena_0071",
					PreLineFunctionName = "BoonInteractPresentation", PreLineWait = 1.0,
					StartSound = "/Leftovers/World Sounds/MapZoomInShort", EndSound = "/SFX/AthenaBoonHolyShield",
					Text = "You're badly injured aren't you, Cousin. I wish that I could will the pain away, though at the least I can provide you this." },
			},
			AthenaLowHealth02 =
			{
				PlayOnce = true,
				RequiredTextLines = { "AthenaFirstPickUp" },
				RequiredMaxHealthFraction = 0.25,

				{ Cue = "/VO/Athena_0072",
					PreLineFunctionName = "BoonInteractPresentation", PreLineWait = 1.0,
					StartSound = "/Leftovers/World Sounds/MapZoomInShort", EndSound = "/SFX/AthenaBoonHolyShield",
					Text = "Look at you, Zagreus, you're barely fit to fight from all the injury that you've sustained! I'll try to keep you going for as long as possible." },
			},

			AthenaLegendaryPickUp01 =
			{
				PlayOnce = true,
				RequiredTextLines = { "AthenaFirstPickUp" },
				ValuableUpgradeInRoom = {
					AllAtLeastRarity = "Rare",
					HasAtLeastRarity = "Epic",
				},
				{ Cue = "/VO/Athena_0022",
					PreLineFunctionName = "BoonInteractPresentation", PreLineWait = 1.0,
					StartSound = "/Leftovers/World Sounds/MapZoomInShort", EndSound = "/SFX/AthenaBoonHolyShield",
					Text = "For you, my cousin Zagreus, I wish to offer the most potent of the blessings I am able to bestow. Make wise your use of this, and rise toward us!" },
			},
			AthenaLegendaryPickUp02 =
			{
				PlayOnce = true,
				RequiredTextLines = { "AthenaFirstPickUp" },
				ValuableUpgradeInRoom = {
					AllAtLeastRarity = "Rare",
					HasAtLeastRarity = "Epic",
				},
				{ Cue = "/VO/Athena_0023",
					PreLineFunctionName = "BoonInteractPresentation", PreLineWait = 1.0,
					StartSound = "/Leftovers/World Sounds/MapZoomInShort", EndSound = "/SFX/AthenaBoonHolyShield",
					Text = "The circumstances spur me now to offer you the greatest of my powers, Cousin. Take my strength, and strike the darkness down!" },
			},
		},

		PickupTextLineSets =
		{
			AthenaFirstPickUp =
			{
				PlayOnce = true,
				RequiredRoom = "RoomSimple01",
				{ Cue = "/VO/ZagreusField_0774", Portrait = "Portrait_Zag_Default_01", Speaker = "CharProtag",
					PreLineThreadedFunctionName = "PowerWordPresentation", PreLineThreadedFunctionArgs = { WaitTime = 5.7 },
					PostLineAnim = "ZagreusInteractEquip", PostLineAnimTarget = "Hero", PostLineFunctionName = "BoonInteractPresentation",
					Text = "It's got to be her. Then, here goes nothing... Ahem. In the name of Hades! Olympus, I accept this message." },
				{ Cue = "/VO/Athena_0002",
					PortraitExitWait = 1.7,
					PreContentSound = "/Leftovers/Menu Sounds/TextReveal2",
					EndSound = "/SFX/AthenaBoonHolyShield",
					Text = "Hail, noble Cousin. Now let's get you from that miserable place. I'll see that all of us upon Olympus do our part, beginning here with me." },
				--[[
				{ Cue = "/VO/ZagreusScratch_0008", Portrait = "Portrait_Zag_Default_01", Speaker = "CharProtag",
					Text = "Thank you, Goddess. Your power fused with mine... this should be good." },
					]]--
			},
			AthenaMiscPickup01 =
			{
				RequiredTextLines = { "AthenaFirstPickUp", },

				{ Cue = "/VO/Athena_0003",
					PreLineFunctionName = "BoonInteractPresentation", PreLineWait = 1.0,
					StartSound = "/Leftovers/World Sounds/MapZoomInShort", EndSound = "/SFX/AthenaBoonHolyShield",
					Text = "Keep fighting, Cousin. Fight from out of that eternal gloom. I trust that you'll be joining us upon Olympus shortly." },
			},
			AthenaMiscPickup02 =
			{
				RequiredTextLines = { "AthenaFirstPickUp", },

				{ Cue = "/VO/Athena_0004",
					PreLineFunctionName = "BoonInteractPresentation", PreLineWait = 1.0,
					StartSound = "/Leftovers/World Sounds/MapZoomInShort", EndSound = "/SFX/AthenaBoonHolyShield",
					Text = "I have your back, Cousin. Rise now to your rightful station with my blessings!" },
			},
			AthenaMiscPickup03 =
			{
				RequiredTextLines = { "AthenaFirstPickUp", },

				{ Cue = "/VO/Athena_0005",
					PreLineFunctionName = "BoonInteractPresentation", PreLineWait = 1.0,
					StartSound = "/Leftovers/World Sounds/MapZoomInShort", EndSound = "/SFX/AthenaBoonHolyShield",
					Text = "May the light and fury of Olympus guide you from the dark, Cousin. I've a token of it for you here." },
			},
			AthenaMiscPickup04 =
			{
				RequiredTextLines = { "AthenaFirstPickUp", },

				{ Cue = "/VO/Athena_0006",
					PreLineFunctionName = "BoonInteractPresentation", PreLineWait = 1.0,
					StartSound = "/Leftovers/World Sounds/MapZoomInShort", EndSound = "/SFX/AthenaBoonHolyShield",
					Text = "Push forward, noble Cousin. I shall be keen to see you circumvent the perils that the Fates arranged for you this time." },
			},
			AthenaMiscPickup05 =
			{
				RequiredTextLines = { "AthenaFirstPickUp", },

				{ Cue = "/VO/Athena_0007",
					PreLineFunctionName = "BoonInteractPresentation", PreLineWait = 1.0,
					StartSound = "/Leftovers/World Sounds/MapZoomInShort", EndSound = "/SFX/AthenaBoonHolyShield",
					Text = "Vanquish all who stand against you, noble Cousin. I and your relatives upon Olympus shall assist you in so doing." },
			},
			AthenaMiscPickup06 =
			{
				RequiredTextLines = { "AthenaFirstPickUp", },

				{ Cue = "/VO/Athena_0008",
					PreLineFunctionName = "BoonInteractPresentation", PreLineWait = 1.0,
					StartSound = "/Leftovers/World Sounds/MapZoomInShort", EndSound = "/SFX/AthenaBoonHolyShield",
					Text = "Sometimes I think about what you've endured, to have been living in that loathsome squalor, Cousin. I swear, you'll have your justice." },
			},
			AthenaMiscPickup07 =
			{
				RequiredTextLines = { "AthenaFirstPickUp", },

				{ Cue = "/VO/Athena_0009",
					PreLineFunctionName = "BoonInteractPresentation", PreLineWait = 1.0,
					StartSound = "/Leftovers/World Sounds/MapZoomInShort", EndSound = "/SFX/AthenaBoonHolyShield",
					Text = "Do not fear your father's cruel legions, Cousin! Their lives are long since forfeit, and they cannot stand against one of your birthright, nor against my power." },
			},
			AthenaMiscPickup08 =
			{
				RequiredTextLines = { "AthenaFirstPickUp", },

				{ Cue = "/VO/Athena_0010",
					PreLineFunctionName = "BoonInteractPresentation", PreLineWait = 1.0,
					StartSound = "/Leftovers/World Sounds/MapZoomInShort", EndSound = "/SFX/AthenaBoonHolyShield",
					Text = "Yours is a brazen plan of action, Zagreus, and I admire it. The boldest strategy often prevails. Especially with my support." },
			},
			AthenaMiscPickup09 =
			{
				RequiredTextLines = { "AthenaFirstPickUp", },

				{ Cue = "/VO/Athena_0011",
					PreLineFunctionName = "BoonInteractPresentation", PreLineWait = 1.0,
					StartSound = "/Leftovers/World Sounds/MapZoomInShort", EndSound = "/SFX/AthenaBoonHolyShield",
					Text = "Take heart, Cousin; for you have found me even in the suffocating darkness of the Underworld. May my power be of some assistance." },
			},
			AthenaMiscPickup10 =
			{
				RequiredTextLines = { "AthenaFirstPickUp", },

				{ Cue = "/VO/Athena_0012",
					PreLineFunctionName = "BoonInteractPresentation", PreLineWait = 1.0,
					StartSound = "/Leftovers/World Sounds/MapZoomInShort", EndSound = "/SFX/AthenaBoonHolyShield",
					Text = "Your struggles have not gone unnoticed, Cousin, so take heart. Eternity awaits you once you finally break free." },
			},
			AthenaMiscPickup11 =
			{
				RequiredTextLines = { "AthenaFirstPickUp", },

				{ Cue = "/VO/Athena_0013",
					PreLineFunctionName = "BoonInteractPresentation", PreLineWait = 1.0,
					StartSound = "/Leftovers/World Sounds/MapZoomInShort", EndSound = "/SFX/AthenaBoonHolyShield",
					Text = "Here on Olympus is the opposite of everything about that lifeless squalor you reside in, Zagreus. Fight on and come to us!" },
			},
			AthenaMiscPickup12 =
			{
				RequiredTextLines = { "AthenaFirstPickUp", },

				{ Cue = "/VO/Athena_0014",
					PreLineFunctionName = "BoonInteractPresentation", PreLineWait = 1.0,
					StartSound = "/Leftovers/World Sounds/MapZoomInShort", EndSound = "/SFX/AthenaBoonHolyShield",
					Text = "Cousin, I grow angry merely thinking of your situation. May what power I can offer be of service as you struggle towards your fate." },
			},
			AthenaMiscPickup13 =
			{
				RequiredTextLines = { "AthenaFirstPickUp", },

				{ Cue = "/VO/Athena_0015",
					PreLineFunctionName = "BoonInteractPresentation", PreLineWait = 1.0,
					StartSound = "/Leftovers/World Sounds/MapZoomInShort", EndSound = "/SFX/AthenaBoonHolyShield",
					Text = "Your father chose to sever ties with all of us, and stew alone within his land beneath the earth. But you are not beholden to his actions. Fight!" },
			},
			AthenaMiscPickup14 =
			{
				RequiredTextLines = { "AthenaFirstPickUp", },

				{ Cue = "/VO/Athena_0016",
					PreLineFunctionName = "BoonInteractPresentation", PreLineWait = 1.0,
					StartSound = "/Leftovers/World Sounds/MapZoomInShort", EndSound = "/SFX/AthenaBoonHolyShield",
					Text = "Your labors make you stronger, noble Cousin. And, the blessings I now offer ought to make you stronger still." },
			},
			AthenaMiscPickup15 =
			{
				RequiredTextLines = { "AthenaFirstPickUp", },

				{ Cue = "/VO/Athena_0017",
					PreLineFunctionName = "BoonInteractPresentation", PreLineWait = 1.0,
					StartSound = "/Leftovers/World Sounds/MapZoomInShort", EndSound = "/SFX/AthenaBoonHolyShield",
					Text = "I've found you once again, dear Cousin, and my strength is yours; so much of it as I can send there to the bowels of the earth." },
			},
			AthenaMiscPickup16 =
			{
				RequiredTextLines = { "AthenaFirstPickUp", },

				{ Cue = "/VO/Athena_0018",
					PreLineFunctionName = "BoonInteractPresentation", PreLineWait = 1.0,
					StartSound = "/Leftovers/World Sounds/MapZoomInShort", EndSound = "/SFX/AthenaBoonHolyShield",
					Text = "I'm here again to lend to you my power, my dear Cousin. Though your own strength of will is how you'll finally break free of that cruel place." },
			},
			AthenaMiscPickup17 =
			{
				RequiredTextLines = { "AthenaFirstPickUp", },

				{ Cue = "/VO/Athena_0019",
					PreLineFunctionName = "BoonInteractPresentation", PreLineWait = 1.0,
					StartSound = "/Leftovers/World Sounds/MapZoomInShort", EndSound = "/SFX/AthenaBoonHolyShield",
					Text = "I'm pleased to see your father's stubbornness is manifest in you as such determination, Zagreus. My blessing be with you." },
			},
			AthenaMiscPickup18 =
			{
				RequiredTextLines = { "AthenaFirstPickUp", },

				{ Cue = "/VO/Athena_0020",
					PreLineFunctionName = "BoonInteractPresentation", PreLineWait = 1.0,
					StartSound = "/Leftovers/World Sounds/MapZoomInShort", EndSound = "/SFX/AthenaBoonHolyShield",
					Text = "What wretched fools dare stand against you, Cousin? Punish them, so that they learn something they ought have learned in life." },
			},
			AthenaMiscPickup19 =
			{
				RequiredTextLines = { "AthenaFirstPickUp", },

				{ Cue = "/VO/Athena_0021",
					PreLineFunctionName = "BoonInteractPresentation", PreLineWait = 1.0,
					StartSound = "/Leftovers/World Sounds/MapZoomInShort", EndSound = "/SFX/AthenaBoonHolyShield",
					Text = "Hold fast to your resolve, Cousin, and climb on toward the surface. No matter how often your foothold falters, I am here." },
			},
		},

		BoughtTextLines =
		{
			AthenaLootBought01 =
			{
				PlayOnce = true,

				{ Cue = "/VO/Athena_0047",
					PreLineFunctionName = "BoonInteractPresentation", PreLineWait = 1.0,
					StartSound = "/Leftovers/World Sounds/MapZoomInShort", EndSound = "/SFX/AthenaBoonHolyShield",
					Text = "It feels unseemly to make contact from that most-unpleasant boatman's stash of ill-gotten wares. Nonetheless, this was an opportunity." },
			},
			AthenaLootBought02 =
			{
				PlayOnce = true,

				{ Cue = "/VO/Athena_0048",
					PreLineFunctionName = "BoonInteractPresentation", PreLineWait = 1.0,
					StartSound = "/Leftovers/World Sounds/MapZoomInShort", EndSound = "/SFX/AthenaBoonHolyShield",
					Text = "You're difficult to track there in the depths, Cousin; though, the boatman Charon thankfully is proving of some help." },
			},
		},

		RejectionTextLines =
		{
			AthenaRejection01 =
			{
				{ Cue = "/VO/Athena_0049",
					PreLineFunctionName = "BoonInteractPresentation", PreLineWait = 1.0,
					StartSound = "/Leftovers/World Sounds/MapZoomInShort", EndSound = "/SFX/AthenaBoonHolyShield",
					Text = "I thought we were on better terms, Cousin. I ask only for your cooperation, yet still you turn your back...?" },
			},
			AthenaRejection02 =
			{
				{ Cue = "/VO/Athena_0050",
					PreLineFunctionName = "BoonInteractPresentation", PreLineWait = 1.0,
					StartSound = "/Leftovers/World Sounds/MapZoomInShort", EndSound = "/SFX/AthenaBoonHolyShield",
					Text = "I'm disappointed you would spurn me like this, Cousin. Know that I retaliate not out of spite, but by necessity." },
			},
			AthenaRejection03 =
			{
				{ Cue = "/VO/Athena_0051",
					PreLineFunctionName = "BoonInteractPresentation", PreLineWait = 1.0,
					StartSound = "/Leftovers/World Sounds/MapZoomInShort", EndSound = "/SFX/AthenaBoonHolyShield",
					Text = "You'd side with one of my relatives, instead of me...? Though I myself was first to contact you? Alas, I must respond to you in kind." },
			},
			AthenaRejection04 =
			{
				{ Cue = "/VO/Athena_0052",
					PreLineFunctionName = "BoonInteractPresentation", PreLineWait = 1.0,
					StartSound = "/Leftovers/World Sounds/MapZoomInShort", EndSound = "/SFX/AthenaBoonHolyShield",
					Text = "Upon Olympus, I'm your closest confidant. You'd best remember this before you spurn me again." },
			},
			AthenaRejection05 =
			{
				{ Cue = "/VO/Athena_0053",
					PreLineFunctionName = "BoonInteractPresentation", PreLineWait = 1.0,
					StartSound = "/Leftovers/World Sounds/MapZoomInShort", EndSound = "/SFX/AthenaBoonHolyShield",
					Text = "We Olympians, we are a prideful family, Cousin. You cannot simply choose a favorite without spurring one of us to wrath." },
			},
		},

		RejectionVoiceLines =
		{
			RandomRemaining = true,
			BreakIfPlayed = true,
			PreLineWait = 1.0,
			RequiredEncounters = { "DevotionTest", },
			SuccessiveChanceToPlay = 0.5,

			-- Apologies, Athena.
			{ Cue = "/VO/ZagreusField_0163" },
			-- Did what I had to do.
			{ Cue = "/VO/ZagreusField_0408", RequiredPlayed = { "/VO/ZagreusField_0163" } },
			-- She'll get over it.
			{ Cue = "/VO/ZagreusField_0410", RequiredPlayed = { "/VO/ZagreusField_0163" } },
			-- Damned either way I guess.
			{ Cue = "/VO/ZagreusField_0167", RequiredPlayed = { "/VO/ZagreusField_0163" } },
			-- So that's the way it is then.
			{ Cue = "/VO/ZagreusField_0168", RequiredPlayed = { "/VO/ZagreusField_0163" } },
		},

		MakeUpTextLines =
		{
			AthenaMakeUp01 =
			{
				{ Cue = "/VO/Athena_0054",
					PreLineFunctionName = "BoonInteractPresentation", PreLineWait = 1.0,
					StartSound = "/Leftovers/World Sounds/MapZoomInShort", EndSound = "/SFX/AthenaBoonHolyShield",
					Text = "Oh let's continue on, already, Zagreus. There isn't any point in feuding, and there's much to do before your quest is done." },
			},
			AthenaMakeUp02 =
			{
				{ Cue = "/VO/Athena_0055",
					PreLineFunctionName = "BoonInteractPresentation", PreLineWait = 1.0,
					StartSound = "/Leftovers/World Sounds/MapZoomInShort", EndSound = "/SFX/AthenaBoonHolyShield",
					Text = "Now then! I hope we can move past this little incident, and keep our focus on the task at hand." },
			},
			AthenaMakeUp03 =
			{
				{ Cue = "/VO/Athena_0056",
					PreLineFunctionName = "BoonInteractPresentation", PreLineWait = 1.0,
					StartSound = "/Leftovers/World Sounds/MapZoomInShort", EndSound = "/SFX/AthenaBoonHolyShield",
					Text = "I'm satisfied we understand each other better, now, don't we. What do you say we carry on, and get you from this place?" },
			},
			AthenaMakeUp04 =
			{
				{ Cue = "/VO/Athena_0057",
					PreLineFunctionName = "BoonInteractPresentation", PreLineWait = 1.0,
					StartSound = "/Leftovers/World Sounds/MapZoomInShort", EndSound = "/SFX/AthenaBoonHolyShield",
					Text = "All is forgiven, Zagreus, and I take no offense. Exacting vengeance is just something we Olympians all do from time to time." },
			},
			AthenaMakeUp05 =
			{
				{ Cue = "/VO/Athena_0058",
					PreLineFunctionName = "BoonInteractPresentation", PreLineWait = 1.0,
					StartSound = "/Leftovers/World Sounds/MapZoomInShort", EndSound = "/SFX/AthenaBoonHolyShield",
					Text = "I'd say I've bickered with you quite enough for now, Cousin. Let us continue down a more productive path." },
			},
		},

		GiftTextLineSets =
		{
			-- gives gift in exchange
			AthenaGift01 =
			{
				PlayOnce = true,
				{ Cue = "/VO/ZagreusHome_0123", Portrait = "Portrait_Zag_Default_01", Speaker = "CharProtag",
					PreLineAnim = "ZagreusTalkDenialStart", PreLineAnimTarget = "Hero",
					PostLineAnim = "ZagreusTalkDenialReturnToIdle", PostLineAnimTarget = "Hero",
					PostLineFunctionName = "BoonInteractPresentation",
					Text = "I'm indebted to you, Goddess, for all that you and your side of the family have done for me." },
				{ Cue = "/VO/Athena_0062",
					PortraitExitWait = 1.0,
					StartSound = "/Leftovers/World Sounds/MapZoomInShort", EndSound = "/SFX/AthenaBoonHolyShield",
					Text = "Well it simply isn't in my nature to allow such offerings to go unanswered, noble Cousin. In turn, I wish for you to have this with my compliments." },
			},
			AthenaGift02 =
			{
				PlayOnce = true,
				RequiredTextLines = { "AthenaGift01", },
				{ Cue = "/VO/ZagreusHome_0539", Portrait = "Portrait_Zag_Default_01", Speaker = "CharProtag",
					PreLineAnim = "ZagreusTalkDenialStart", PreLineAnimTarget = "Hero",
					PostLineAnim = "ZagreusTalkDenialReturnToIdle", PostLineAnimTarget = "Hero",
					PostLineFunctionName = "BoonInteractPresentation",
					Text = "For you, Lady Athena, without whom I would assuredly be lost." },
				{ Cue = "/VO/Athena_0059",
					PortraitExitWait = 1.0,
					StartSound = "/Leftovers/World Sounds/MapZoomInShort", EndSound = "/SFX/AthenaBoonHolyShield",
					Text = "This is an unexpected gesture, Cousin! I do appreciate it, though please do not feel obliged. I offer you my friendship, not a loan to be repaid." },
			},
			AthenaGift03 =
			{
				PlayOnce = true,
				RequiredTextLines = { "AthenaGift02", },
				{ Cue = "/VO/ZagreusHome_0540", Portrait = "Portrait_Zag_Default_01", Speaker = "CharProtag",
					PreLineAnim = "ZagreusTalkDenialStart", PreLineAnimTarget = "Hero",
					PostLineAnim = "ZagreusTalkDenialReturnToIdle", PostLineAnimTarget = "Hero",
					PostLineFunctionName = "BoonInteractPresentation",
					Text = "I have a simple token for you, Goddess. Although it's insufficient thanks for all the aid you've given me." },
				{ Cue = "/VO/Athena_0060",
					PortraitExitWait = 1.0,
					StartSound = "/Leftovers/World Sounds/MapZoomInShort", EndSound = "/SFX/AthenaBoonHolyShield",
					Text = "You are most gracious, Cousin, to extend this offering. You honor me, yet I would ask you think of your well-being for the time, not mine." },
			},
			AthenaGift04 =
			{
				PlayOnce = true,
				RequiredTextLines = { "AthenaGift03", },
				{ Cue = "/VO/ZagreusHome_0541", Portrait = "Portrait_Zag_Default_01", Speaker = "CharProtag",
					PreLineAnim = "ZagreusTalkDenialStart", PreLineAnimTarget = "Hero",
					PostLineAnim = "ZagreusTalkDenialReturnToIdle", PostLineAnimTarget = "Hero",
					PostLineFunctionName = "BoonInteractPresentation",
					Text = "Goddess Athena, please to accept this gift. Your wisdom ever guides me toward the light." },
				{ Cue = "/VO/Athena_0061",
					PortraitExitWait = 1.0,
					StartSound = "/Leftovers/World Sounds/MapZoomInShort", EndSound = "/SFX/AthenaBoonHolyShield",
					Text = "My, how very generous of you, to offer me this gift...! I'm very grateful, though I trust I'm causing no distraction from your task...?" },
			},
		},

		GiftGivenVoiceLines =
		{
			BreakIfPlayed = true,
			PreLineWait = 1.0,
			PlayFromTarget = true,

			-- Lady Athena, thank you.
			{ Cue = "/VO/ZagreusHome_0324" },
		},
	},

	-- Poseidon
	PoseidonUpgrade =
	{
		InheritFrom = { "BaseLoot", "BaseSoundPackage" },
		CanReceiveGift = true,
		AlwaysShowDefaultUseText = true,
		Weight = 10,
		Icon = "BoonSymbolPoseidon",
		DoorIcon = "BoonSymbolPoseidonIsometric",
		Color = { 0, 191, 255, 255 },
		LightingColor = {139, 199, 253, 255},
		LootColor = {0, 50, 255, 255},

		PriorityUpgrades = {"PoseidonWeaponTrait", "PoseidonSecondaryTrait", "PoseidonRushTrait", "PoseidonRangedTrait",},
		WeaponUpgrades = {"PoseidonWeaponTrait", "PoseidonRushTrait", "PoseidonRangedTrait", "PoseidonSecondaryTrait" },
		Traits = { "RoomRewardBonusTrait" },
		Consumables = { "RandomMinorLootDrop" },

		LinkedUpgrades =
		{
			BonusCollisionTrait =
			{
				OneOf = { "PoseidonWeaponTrait", "PoseidonRushTrait", "PoseidonRangedTrait", "PoseidonSecondaryTrait" },
			},
			SlamStunTrait =
			{
				OneOf = { "PoseidonWeaponTrait", "PoseidonRushTrait", "PoseidonRangedTrait", "PoseidonSecondaryTrait" },
			},
			DoubleCollisionTrait =
			{
				OneOf = { "BonusCollisionTrait", "SlamStunTrait" },
			},
		},

		Speaker = "NPC_Poseidon_01",
		Portrait = "Portrait_Poseidon_Default_01",
		Gender = "Male",
		SpawnSound = "/SFX/PoseidonBoonWaveCrash",
		FlavorTextIds =
		{
			"PoseidonUpgrade_FlavorText01",
			"PoseidonUpgrade_FlavorText02",
			"PoseidonUpgrade_FlavorText03",
		},

		OnSpawnVoiceLines =
		{
			BreakIfPlayed = true,
			RandomRemaining = true,
			PlayOnceThisRun = true,
			PreLineWait = 0.85,
			ChanceToPlay = 0.33,
			RequiredTextLines = { "PoseidonFirstPickUp" },
			RequiredFalseEncounters = { "DevotionTest", "DevotionTestTartarus", "DevotionTestAsphodel", "Shop" },

			-- Uncle Poseidon...
			{ Cue = "/VO/ZagreusField_0686" },
			-- Lord Poseidon...
			{ Cue = "/VO/ZagreusField_0687" },
		},

		PriorityPickupTextLineSets =
		{
			-- about other gods
			PoseidonAboutZeus01 =
			{
				PlayOnce = true,
				RequiredTextLines = { "ZeusFirstPickUp", "PoseidonFirstPickUp", "AthenaFirstPickUp", "AphroditeFirstPickUp", "AresFirstPickUp", "ArtemisFirstPickUp" },
				RequiredGodLoot = "ZeusUpgrade",

				{ Cue = "/VO/Poseidon_0037",
					PreLineFunctionName = "BoonInteractPresentation", PreLineWait = 1.0,
					StartSound = "/Leftovers/World Sounds/MapZoomInShort", EndSound = "/SFX/PoseidonBoonWaveCrash",
					Text = "So, Nephew, my honored brother Zeus already has endowed you with his thunderous might? Well you shall soon forget about all that, after a taste of {#DialogueItalicFormat}this{#PreviousFormat}!" },
			},
			PoseidonAboutAthena01 =
			{
				PlayOnce = true,
				RequiredTextLines = { "ZeusFirstPickUp", "PoseidonFirstPickUp", "AthenaFirstPickUp", "AphroditeFirstPickUp", "AresFirstPickUp", "ArtemisFirstPickUp" },
				RequiredGodLoot = "AthenaUpgrade",

				{ Cue = "/VO/Poseidon_0038",
					PreLineFunctionName = "BoonInteractPresentation", PreLineWait = 1.0,
					StartSound = "/Leftovers/World Sounds/MapZoomInShort", EndSound = "/SFX/PoseidonBoonWaveCrash",
					Text = "Ah, you've received a blessing from Athena there already, little Hades! So careful all the time, that one, but here, I'll help you live a little, just in case!" },
			},
			PoseidonAboutAphrodite01 =
			{
				PlayOnce = true,
				RequiredTextLines = { "ZeusFirstPickUp", "PoseidonFirstPickUp", "AthenaFirstPickUp", "AphroditeFirstPickUp", "AresFirstPickUp", "ArtemisFirstPickUp" },
				RequiredGodLoot = "AphroditeUpgrade",

				{ Cue = "/VO/Poseidon_0039",
					PreLineFunctionName = "BoonInteractPresentation", PreLineWait = 1.0,
					StartSound = "/Leftovers/World Sounds/MapZoomInShort", EndSound = "/SFX/PoseidonBoonWaveCrash",
					Text = "Oh-hoh, so you've already heard from Aphrodite, have you, Nephew? Understandable, but first things first, now let me add a little something to all that!" },
			},
			PoseidonAboutAres01 =
			{
				PlayOnce = true,
				RequiredTextLines = { "ZeusFirstPickUp", "PoseidonFirstPickUp", "AthenaFirstPickUp", "AphroditeFirstPickUp", "AresFirstPickUp", "ArtemisFirstPickUp" },
				RequiredGodLoot = "AresUpgrade",

				{ Cue = "/VO/Poseidon_0040",
					PreLineFunctionName = "BoonInteractPresentation", PreLineWait = 1.0,
					StartSound = "/Leftovers/World Sounds/MapZoomInShort", EndSound = "/SFX/PoseidonBoonWaveCrash",
					Text = "Hoy, Nephew, it's my understanding you've been blessed already by one of my {#DialogueItalicFormat}other {#PreviousFormat}nephews, Ares! As you can see, not all of us from are cut from same cloth; and thank the Fates for that!" },
			},
			PoseidonAboutArtemis01 =
			{
				PlayOnce = true,
				RequiredTextLines = { "ZeusFirstPickUp", "PoseidonFirstPickUp", "AthenaFirstPickUp", "AphroditeFirstPickUp", "AresFirstPickUp", "ArtemisFirstPickUp" },
				RequiredGodLoot = "ArtemisUpgrade",

				{ Cue = "/VO/Poseidon_0041",
					PreLineFunctionName = "BoonInteractPresentation", PreLineWait = 1.0,
					StartSound = "/Leftovers/World Sounds/MapZoomInShort", EndSound = "/SFX/PoseidonBoonWaveCrash",
					Text = "I sense that you've been marked by the elusive Artemis, correct, Nephew?! She shies away from most of us, so if she's taken somewhat of a liking to you, great!" },
			},
			PoseidonAboutDionysus01 =
			{
				PlayOnce = true,
				RequiredTextLines = { "ZeusFirstPickUp", "PoseidonFirstPickUp", "AthenaFirstPickUp", "AphroditeFirstPickUp", "AresFirstPickUp", "ArtemisFirstPickUp" },
				RequiredGodLoot = "DionysusUpgrade",

				{ Cue = "/VO/Poseidon_0042",
					PreLineFunctionName = "BoonInteractPresentation", PreLineWait = 1.0,
					StartSound = "/Leftovers/World Sounds/MapZoomInShort", EndSound = "/SFX/PoseidonBoonWaveCrash",
					Text = "Whenever Dionysus calls a feast, I'm turning up sooner or later, hear me, Nephew? So make room for one more blessing, and, let's {#DialogueItalicFormat}go{#PreviousFormat}!" },
			},

			PoseidonVsZeus01 =
			{
				PlayOnce = true,
				RequiredTextLines = { "PoseidonFirstPickUp", "ZeusGift01" },
				RequiredMinCompletedRuns = 3,

				{ Cue = "/VO/Poseidon_0049",
					PreLineFunctionName = "BoonInteractPresentation", PreLineWait = 1.0,
					StartSound = "/Leftovers/World Sounds/MapZoomInShort", EndSound = "/SFX/PoseidonBoonWaveCrash",
					Text = "You've come to know your Uncle Zeus, by now, correct? Just want to let you know, good Zeus gets very busy on the regular, so you just stick with me, I've always time for you, Nephew!" },
			},

			PoseidonBackstory01 =
			{
				PlayOnce = true,
				RequiredTextLines = { "PoseidonFirstPickUp", "HadesFirstMeeting" },
				RequiredMinCompletedRuns = 5,

				{ Cue = "/VO/Poseidon_0043",
					PreLineFunctionName = "BoonInteractPresentation", PreLineWait = 1.0,
					StartSound = "/Leftovers/World Sounds/MapZoomInShort", EndSound = "/SFX/PoseidonBoonWaveCrash",
					Text = "Nephew, your cruel father, Hades, he's my elder brother, you know that? Not exactly the expressive type, and never was. We seldomly saw eye-to-eye on things!" },
			},
			PoseidonBackstory02 =
			{
				PlayOnce = true,
				RequiredTextLines = { "PoseidonBackstory01", "HadesFirstMeeting" },
				RequiredMinCompletedRuns = 5,

				{ Cue = "/VO/Poseidon_0044",
					PreLineFunctionName = "BoonInteractPresentation", PreLineWait = 1.0,
					StartSound = "/Leftovers/World Sounds/MapZoomInShort", EndSound = "/SFX/PoseidonBoonWaveCrash",
					Text = "I dare say, little Hades, you've some spunk in you, why, I think you take after me more than my crusty elder brother! You'll get away from that old codger yet!" },
			},
			PoseidonBackstory03 =
			{
				PlayOnce = true,
				RequiredTextLines = { "PoseidonBackstory01", "HadesPostFlashback01" },

				{ Cue = "/VO/Poseidon_0045",
					PreLineFunctionName = "BoonInteractPresentation", PreLineWait = 1.0,
					StartSound = "/Leftovers/World Sounds/MapZoomInShort", EndSound = "/SFX/PoseidonBoonWaveCrash",
					Text = "My crusty elder brother Hades must have tried to poison you against us lot, I can imagine it as clear as water, Nephew! I'm proud that you've resisted his undoubtedly most-twisted words!" },
			},

			PoseidonVsMeg01 =
			{
				PlayOnce = true,
				RequiredTextLines = { "PoseidonFirstPickUp" },
				ConsecutiveDeathsInRoom =
				{
				  Name = "A_Boss01",
				  Count = 2,
				},
				{ Cue = "/VO/Poseidon_0046",
					PreLineFunctionName = "BoonInteractPresentation", PreLineWait = 1.0,
					StartSound = "/Leftovers/World Sounds/MapZoomInShort", EndSound = "/SFX/PoseidonBoonWaveCrash",
					Text = "Ahh, it seems to me you've had yourself a spot of lady trouble, lately, isn't that correct, Nephew? I mean the Fury down in Tartarus, of course! You going to let her keep on bossing you around?!" },
			},
			PoseidonVsMeg02 =
			{
				PlayOnce = true,
				RequiredTextLines = { "PoseidonFirstPickUp", "MegaeraMeeting01", "PoseidonVsMeg01" },
				{ Cue = "/VO/Poseidon_0047",
					PreLineFunctionName = "BoonInteractPresentation", PreLineWait = 1.0,
					StartSound = "/Leftovers/World Sounds/MapZoomInShort", EndSound = "/SFX/PoseidonBoonWaveCrash",
					Text = "Hah, I heard you showed that good-for-nothing Fury after all, I knew you'd handle that old crone, Nephew! And if she troubles you again, you just remind her who's in charge down there!" },
			},

			PoseidonRunProgress01 =
			{
				PlayOnce = true,
				RequiredTextLines = { "PoseidonFirstPickUp", "PoseidonVsMeg02" },
				RequiredRoomLastRun = "B_Intro",
				{ Cue = "/VO/Poseidon_0048",
					PreLineFunctionName = "BoonInteractPresentation", PreLineWait = 1.0,
					StartSound = "/Leftovers/World Sounds/MapZoomInShort", EndSound = "/SFX/PoseidonBoonWaveCrash",
					Text = "Good tidings, Nephew, I have learned that you have managed to get all the way to Asphodel, fine work, now you just keep on going!" },
			},

			PoseidonLowHealth01 =
			{
				PlayOnce = true,
				RequiredTextLines = { "PoseidonFirstPickUp" },
				RequiredMaxHealthFraction = 0.25,

				{ Cue = "/VO/Poseidon_0073",
					PreLineFunctionName = "BoonInteractPresentation", PreLineWait = 1.0,
					StartSound = "/Leftovers/World Sounds/MapZoomInShort", EndSound = "/SFX/PoseidonBoonWaveCrash",
					Text = "Hoh you look positively in atrocious shape, there, Nephew! What's the matter, one too many run-ins with the wretched dead before I intervened?" },
			},
			PoseidonLowHealth02 =
			{
				PlayOnce = true,
				RequiredTextLines = { "PoseidonFirstPickUp" },
				RequiredMaxHealthFraction = 0.25,

				{ Cue = "/VO/Poseidon_0074",
					PreLineFunctionName = "BoonInteractPresentation", PreLineWait = 1.0,
					StartSound = "/Leftovers/World Sounds/MapZoomInShort", EndSound = "/SFX/PoseidonBoonWaveCrash",
					Text = "Seems to me that you're in dire straits, there, little Hades! Why, you're bleeding everywhere! Here, let me try and do something for that." },
			},

			PoseidonLegendaryPickUp01 =
			{
				PlayOnce = true,
				RequiredTextLines = { "PoseidonFirstPickUp" },
				ValuableUpgradeInRoom = {
					AllAtLeastRarity = "Rare",
					HasAtLeastRarity = "Epic",
				},
				{ Cue = "/VO/Poseidon_0033",
					PreLineFunctionName = "BoonInteractPresentation", PreLineWait = 1.0,
					StartSound = "/Leftovers/World Sounds/MapZoomInShort", EndSound = "/SFX/PoseidonBoonWaveCrash",
					Text = "Ohhh have I got something for you this time, little Hades! Something special I have saved for when you {#DialogueItalicFormat}really {#PreviousFormat}proved yourself!" },
			},
			PoseidonLegendaryPickUp02 =
			{
				PlayOnce = true,
				RequiredTextLines = { "PoseidonFirstPickUp" },
				ValuableUpgradeInRoom = {
					AllAtLeastRarity = "Rare",
					HasAtLeastRarity = "Epic",
				},
				{ Cue = "/VO/Poseidon_0034",
					PreLineFunctionName = "BoonInteractPresentation", PreLineWait = 1.0,
					StartSound = "/Leftovers/World Sounds/MapZoomInShort", EndSound = "/SFX/PoseidonBoonWaveCrash",
					Text = "There's nothing stronger than the sea, Nephew, neither above it nor below!! And, if you are in need of further proof, behold: The greatest of my blessings, just for you!" },
			},
		},

		PickupTextLineSets =
		{
			PoseidonFirstPickUp =
			{
				PlayOnce = true,
				RequiredTextLines = { "AthenaFirstPickUp", },

				{ Cue = "/VO/ZagreusField_0779", Portrait = "Portrait_Zag_Default_01", Speaker = "CharProtag",
					PreLineThreadedFunctionName = "PowerWordPresentation", PreLineThreadedFunctionArgs = { WaitTime = 4.85 },
					PostLineAnim = "ZagreusInteractEquip", PostLineAnimTarget = "Hero", PostLineFunctionName = "BoonInteractPresentation",
					Text = "It's uncle number two, it's got to be. Then, in the name of Hades! Olympus, I accept this message." },
				{ Cue = "/VO/Poseidon_0002",
					PortraitExitWait = 1.7,
					PreContentSound = "/Leftovers/Menu Sounds/TextReveal2",
					EndSound = "/SFX/PoseidonBoonWaveCrash",
					Text = "Hoy there, little Hades! You recognize your uncle, do you not? We've a lot of catching up to do, but first things first, you get yourself out of that dour Underworld! As for me, I'll see if I can stir things up a bit to cover your advance!" },
				--[[
				{ Cue = "/VO/ZagreusField_0780", Portrait = "Portrait_Zag_Default_01", Speaker = "CharProtag",
					Text = "Looks like I caught a big one! The power of the seas should be of help." },
					]]--
			},
			PoseidonMiscPickup01 =
			{
				RequiredTextLines = { "PoseidonFirstPickUp" },

				{ Cue = "/VO/Poseidon_0012",
					PreLineFunctionName = "BoonInteractPresentation", PreLineWait = 1.0,
					StartSound = "/Leftovers/World Sounds/MapZoomInShort", EndSound = "/SFX/PoseidonBoonWaveCrash",
					Text = "Hoy, Nephew, it's excellent to see you once again, and in good spirits, still? Then, come, let's make some waves!" },
			},
			PoseidonMiscPickup02 =
			{
				RequiredTextLines = { "PoseidonFirstPickUp" },

				{ Cue = "/VO/Poseidon_0013",
					PreLineFunctionName = "BoonInteractPresentation", PreLineWait = 1.0,
					StartSound = "/Leftovers/World Sounds/MapZoomInShort", EndSound = "/SFX/PoseidonBoonWaveCrash",
					Text = "Ahoy, little Hades, it is I! The greatest of your uncles, here to aid you in your daringest escape attempt, and I do admire your persistence!" },
			},
			PoseidonMiscPickup03 =
			{
				RequiredTextLines = { "PoseidonFirstPickUp" },

				{ Cue = "/VO/Poseidon_0014",
					PreLineFunctionName = "BoonInteractPresentation", PreLineWait = 1.0,
					StartSound = "/Leftovers/World Sounds/MapZoomInShort", EndSound = "/SFX/PoseidonBoonWaveCrash",
					Text = "Good tidings once again, there, little Nephew!! It is I, returned as ever here to make a splash against your many, many foolish enemies!" },
			},
			PoseidonMiscPickup04 =
			{
				RequiredTextLines = { "PoseidonFirstPickUp" },

				{ Cue = "/VO/Poseidon_0015",
					PreLineFunctionName = "BoonInteractPresentation", PreLineWait = 1.0,
					StartSound = "/Leftovers/World Sounds/MapZoomInShort", EndSound = "/SFX/PoseidonBoonWaveCrash",
					Text = "Ahoy, Nephew, I bet you have your hands full dealing with your enemies down there, so let me see what I can do, and I can do a lot!" },
			},
			PoseidonMiscPickup05 =
			{
				RequiredTextLines = { "PoseidonFirstPickUp" },

				{ Cue = "/VO/Poseidon_0016",
					PreLineFunctionName = "BoonInteractPresentation", PreLineWait = 1.0,
					StartSound = "/Leftovers/World Sounds/MapZoomInShort", EndSound = "/SFX/PoseidonBoonWaveCrash",
					Text = "It seems you're getting somewhere, little Nephew! Good, but here, allow your favorite Uncle to bestow a little boost!" },
			},
			PoseidonMiscPickup06 =
			{
				RequiredTextLines = { "PoseidonFirstPickUp" },

				{ Cue = "/VO/Poseidon_0017",
					PreLineFunctionName = "BoonInteractPresentation", PreLineWait = 1.0,
					StartSound = "/Leftovers/World Sounds/MapZoomInShort", EndSound = "/SFX/PoseidonBoonWaveCrash",
					Text = "Ah, hahaha! Found you down there, Nephew, now let's overwhelm your enemies in a typhoon of godly might, what do you say?" },
			},
			PoseidonMiscPickup07 =
			{
				RequiredTextLines = { "PoseidonFirstPickUp" },

				{ Cue = "/VO/Poseidon_0018",
					PreLineFunctionName = "BoonInteractPresentation", PreLineWait = 1.0,
					StartSound = "/Leftovers/World Sounds/MapZoomInShort", EndSound = "/SFX/PoseidonBoonWaveCrash",
					Text = "Little Hades, have I ever told you I detest the dead? Well, I admit it, I just cannot stand a mortal past his due, so how about we get you far away from all such filth, agreed?" },
			},
			PoseidonMiscPickup08 =
			{
				RequiredTextLines = { "PoseidonFirstPickUp" },

				{ Cue = "/VO/Poseidon_0019",
					PreLineFunctionName = "BoonInteractPresentation", PreLineWait = 1.0,
					StartSound = "/Leftovers/World Sounds/MapZoomInShort", EndSound = "/SFX/PoseidonBoonWaveCrash",
					Text = "What do you say, there, Nephew, ready to get wet, or no? Oh I suspect you are, so let's get to it, and dispense some liquid justice!" },
			},
			PoseidonMiscPickup09 =
			{
				RequiredTextLines = { "PoseidonFirstPickUp" },

				{ Cue = "/VO/Poseidon_0020",
					PreLineFunctionName = "BoonInteractPresentation", PreLineWait = 1.0,
					StartSound = "/Leftovers/World Sounds/MapZoomInShort", EndSound = "/SFX/PoseidonBoonWaveCrash",
					Text = "How fares your feud against my crusty elder brother lately, good? Big Hades, he is disagreeable with all of us, not just with you, so, don't you take it personal, and stick with me!" },
			},
			PoseidonMiscPickup10 =
			{
				RequiredTextLines = { "PoseidonFirstPickUp" },

				{ Cue = "/VO/Poseidon_0021",
					PreLineFunctionName = "BoonInteractPresentation", PreLineWait = 1.0,
					StartSound = "/Leftovers/World Sounds/MapZoomInShort", EndSound = "/SFX/PoseidonBoonWaveCrash",
					Text = "Looks like {#DialogueItalicFormat}you {#PreviousFormat}could use the power of the sea, wouldn't you say so, little Hades? Good thing I'm here, so that together, we might wash your enemies away!" },
			},
			PoseidonMiscPickup11 =
			{
				RequiredTextLines = { "PoseidonFirstPickUp" },

				{ Cue = "/VO/Poseidon_0022",
					PreLineFunctionName = "BoonInteractPresentation", PreLineWait = 1.0,
					StartSound = "/Leftovers/World Sounds/MapZoomInShort", EndSound = "/SFX/PoseidonBoonWaveCrash",
					Text = "Enough kidding around without me, Nephew! I am here, so let's go bust you out, much like a raging river through a frail little dam!" },
			},
			PoseidonMiscPickup12 =
			{
				RequiredTextLines = { "PoseidonFirstPickUp" },

				{ Cue = "/VO/Poseidon_0023",
					PreLineFunctionName = "BoonInteractPresentation", PreLineWait = 1.0,
					StartSound = "/Leftovers/World Sounds/MapZoomInShort", EndSound = "/SFX/PoseidonBoonWaveCrash",
					Text = "You're looking somewhat stronger than before, there, little Nephew, but you're much too scrawny still, to be quite blunt. So, here! Let's fatten you right up!" },
			},
			PoseidonMiscPickup13 =
			{
				RequiredTextLines = { "PoseidonFirstPickUp" },

				{ Cue = "/VO/Poseidon_0024",
					PreLineFunctionName = "BoonInteractPresentation", PreLineWait = 1.0,
					StartSound = "/Leftovers/World Sounds/MapZoomInShort", EndSound = "/SFX/PoseidonBoonWaveCrash",
					Text = "Ahoy, my Nephew, I think I have kept you waiting long enough, so then, let's {#DialogueItalicFormat}go{#PreviousFormat}, and break our enemies to pieces, like so many ships upon the shoals!" },
			},
			PoseidonMiscPickup14 =
			{
				RequiredTextLines = { "PoseidonFirstPickUp" },

				{ Cue = "/VO/Poseidon_0025",
					PreLineFunctionName = "BoonInteractPresentation", PreLineWait = 1.0,
					StartSound = "/Leftovers/World Sounds/MapZoomInShort", EndSound = "/SFX/PoseidonBoonWaveCrash",
					Text = "I'll have you know, the power of the seas themselves is yours once more, Nephew! So how about you put it to its rightful purpose, and go smash some stuff!" },
			},
			PoseidonMiscPickup15 =
			{
				RequiredTextLines = { "PoseidonFirstPickUp" },

				{ Cue = "/VO/Poseidon_0026",
					PreLineFunctionName = "BoonInteractPresentation", PreLineWait = 1.0,
					StartSound = "/Leftovers/World Sounds/MapZoomInShort", EndSound = "/SFX/PoseidonBoonWaveCrash",
					Text = "Are you perchance in need of godlike aid, Nephew? Well, excellent! Because I happen to command the sea, and I shall hereby let you take it for a whirl!" },
			},
			PoseidonMiscPickup16 =
			{
				RequiredTextLines = { "PoseidonFirstPickUp" },

				{ Cue = "/VO/Poseidon_0027",
					PreLineFunctionName = "BoonInteractPresentation", PreLineWait = 1.0,
					StartSound = "/Leftovers/World Sounds/MapZoomInShort", EndSound = "/SFX/PoseidonBoonWaveCrash",
					Text = "Who dares to mess with little Hades? You simply point me at them, Nephew, and we'll leave them shivering and sopping wet, you'll see!" },
			},
			PoseidonMiscPickup17 =
			{
				RequiredTextLines = { "PoseidonFirstPickUp" },

				{ Cue = "/VO/Poseidon_0028",
					PreLineFunctionName = "BoonInteractPresentation", PreLineWait = 1.0,
					StartSound = "/Leftovers/World Sounds/MapZoomInShort", EndSound = "/SFX/PoseidonBoonWaveCrash",
					Text = "At last I found you once again, Nephew, you eating well and getting strong, correct? I'll help you with the latter category in a moment, here!" },
			},
			PoseidonMiscPickup18 =
			{
				RequiredTextLines = { "PoseidonFirstPickUp" },

				{ Cue = "/VO/Poseidon_0029",
					PreLineFunctionName = "BoonInteractPresentation", PreLineWait = 1.0,
					StartSound = "/Leftovers/World Sounds/MapZoomInShort", EndSound = "/SFX/PoseidonBoonWaveCrash",
					Text = "The awesome bounty of the sea is yours to do with as you please, Nephew! I've mustered forth a sample, anyway!" },
			},
			PoseidonMiscPickup19 =
			{
				RequiredTextLines = { "PoseidonFirstPickUp" },

				{ Cue = "/VO/Poseidon_0030",
					PreLineFunctionName = "BoonInteractPresentation", PreLineWait = 1.0,
					StartSound = "/Leftovers/World Sounds/MapZoomInShort", EndSound = "/SFX/PoseidonBoonWaveCrash",
					Text = "Hoh, little Hades, I had heard you were preparing to rain terrible destruction on your enemies, so I got here just as quickly as I could, I'm not too late, am I?" },
			},
			PoseidonMiscPickup20 =
			{
				RequiredTextLines = { "PoseidonFirstPickUp" },

				{ Cue = "/VO/Poseidon_0031",
					PreLineFunctionName = "BoonInteractPresentation", PreLineWait = 1.0,
					StartSound = "/Leftovers/World Sounds/MapZoomInShort", EndSound = "/SFX/PoseidonBoonWaveCrash",
					Text = "All of us must sail through troubled waters now and then, correct, Nephew? Fortunately, navigation is my speciality, so let's be on our way!" },
			},
			PoseidonMiscPickup21 =
			{
				RequiredTextLines = { "PoseidonFirstPickUp" },

				{ Cue = "/VO/Poseidon_0032",
					PreLineFunctionName = "BoonInteractPresentation", PreLineWait = 1.0,
					StartSound = "/Leftovers/World Sounds/MapZoomInShort", EndSound = "/SFX/PoseidonBoonWaveCrash",
					Text = "Your victory's most certainly at hand now that I'm here, Nephew! So long as you make sure to take advantage of the absolutely awesome power I bequeath!" },
			},
			-- relationship improved
			PoseidonMiscPickup23 =
			{
				RequiredTextLines = { "PoseidonGift01" },

				{ Cue = "/VO/Poseidon_0035",
					PreLineFunctionName = "BoonInteractPresentation", PreLineWait = 1.0,
					StartSound = "/Leftovers/World Sounds/MapZoomInShort", EndSound = "/SFX/PoseidonBoonWaveCrash",
					Text = "Why, if it isn't the most favored of my nephews, stuck as ever though you may yet be! We'll get you from there, little Hades, don't despair, Uncle Poseidon's here!!" },
			},
			PoseidonMiscPickup24 =
			{
				RequiredTextLines = { "PoseidonGift02" },

				{ Cue = "/VO/Poseidon_0036",
					PreLineFunctionName = "BoonInteractPresentation", PreLineWait = 1.0,
					StartSound = "/Leftovers/World Sounds/MapZoomInShort", EndSound = "/SFX/PoseidonBoonWaveCrash",
					Text = "Good tidings, my most favored Nephew, all is relatively well I hope? But hope alone is worthless without action, is it not, so here, let's act, together!" },
			},
			PoseidonMiscPickup25 =
			{
				RequiredTextLines = { "PoseidonGift04" },

				{ Cue = "/VO/Poseidon_0050",
					PreLineFunctionName = "BoonInteractPresentation", PreLineWait = 1.0,
					StartSound = "/Leftovers/World Sounds/MapZoomInShort", EndSound = "/SFX/PoseidonBoonWaveCrash",
					Text = "Just wait until you see the seas, Nephew! My underwater realm is the most glorious of all the world's habitats. It positively teems with life, and it's much cooler there than in that sweaty Underworld of yours!" },
			},
		},

		BoughtTextLines =
		{
			PoseidonLootBought01 =
			{
				PlayOnce = true,

				{ Cue = "/VO/Poseidon_0051",
					PreLineFunctionName = "BoonInteractPresentation", PreLineWait = 1.0,
					StartSound = "/Leftovers/World Sounds/MapZoomInShort", EndSound = "/SFX/PoseidonBoonWaveCrash",
					Text = "Ah-HAH, you found me, little Nephew, strewn among the inventories of that most disturbing river-boatman! That means you win my blessing!" },
			},
			PoseidonLootBought02 =
			{
				PlayOnce = true,

				{ Cue = "/VO/Poseidon_0052",
					PreLineFunctionName = "BoonInteractPresentation", PreLineWait = 1.0,
					StartSound = "/Leftovers/World Sounds/MapZoomInShort", EndSound = "/SFX/PoseidonBoonWaveCrash",
					Text = "Well, well, my plan to get ahold of you via the boatman worked out flawlessly! Harness the might of the sea, then, why don't you?" },
			},
		},

		RejectionTextLines =
		{
			PoseidonRejection01 =
			{
				{ Cue = "/VO/Poseidon_0003",
					PreLineFunctionName = "BoonInteractPresentation", PreLineWait = 1.0,
					StartSound = "/Leftovers/World Sounds/MapZoomInShort", EndSound = "/SFX/PoseidonBoonWaveCrash",
					Text = "Whaaaa, you think that you've a chance in hell without my help, am I to understand?! You made a big mistake there, little Hades, just you watch." },
			},
			PoseidonRejection02 =
			{
				{ Cue = "/VO/Poseidon_0053",
					PreLineFunctionName = "BoonInteractPresentation", PreLineWait = 1.0,
					StartSound = "/Leftovers/World Sounds/MapZoomInShort", EndSound = "/SFX/PoseidonBoonWaveCrash",
					Text = "How bold of you to throw your lot in with my relatives instead of me, given the choice, there, little Hades. But don't you ever bet against {#DialogueItalicFormat}this {#PreviousFormat}horse!" },
			},
			PoseidonRejection03 =
			{
				{ Cue = "/VO/Poseidon_0054",
					PreLineFunctionName = "BoonInteractPresentation", PreLineWait = 1.0,
					StartSound = "/Leftovers/World Sounds/MapZoomInShort", EndSound = "/SFX/PoseidonBoonWaveCrash",
					Text = "Oh, now, it seems to me your strength outweighs your smarts, there, Nephew, if you're prone to picking other sides than mine!" },
			},
			PoseidonRejection04 =
			{
				{ Cue = "/VO/Poseidon_0055",
					PreLineFunctionName = "BoonInteractPresentation", PreLineWait = 1.0,
					StartSound = "/Leftovers/World Sounds/MapZoomInShort", EndSound = "/SFX/PoseidonBoonWaveCrash",
					Text = "A word of caution, little Nephew: Never turn your back against the sea. And, while you're at it, never take up sides against your greatest uncle!" },
			},
			PoseidonRejection05 =
			{
				{ Cue = "/VO/Poseidon_0056",
					PreLineFunctionName = "BoonInteractPresentation", PreLineWait = 1.0,
					StartSound = "/Leftovers/World Sounds/MapZoomInShort", EndSound = "/SFX/PoseidonBoonWaveCrash",
					Text = "Augh, I'm absolutely flabbergasted, Nephew!! I offer you the finest blessings of the earth and sea, and they're not good enough?" },
			},
			PoseidonRejection06 =
			{
				{ Cue = "/VO/Poseidon_0057",
					PreLineFunctionName = "BoonInteractPresentation", PreLineWait = 1.0,
					StartSound = "/Leftovers/World Sounds/MapZoomInShort", EndSound = "/SFX/PoseidonBoonWaveCrash",
					Text = "Apparently my crusty elder brother failed to teach you any manners, if you deign to thusly spurn my offerings! But I can teach you yet!" },
			},
		},

		RejectionVoiceLines =
		{
			RandomRemaining = true,
			BreakIfPlayed = true,
			PreLineWait = 1.0,
			RequiredEncounters = { "DevotionTest", },
			SuccessiveChanceToPlayAll = 0.5,

			-- I'm sorry, Uncle.
			{ Cue = "/VO/ZagreusField_0165" },
			-- Did what I had to do.
			{ Cue = "/VO/ZagreusField_0408", RequiredPlayed = { "/VO/ZagreusField_0165" } },
			-- He'll get over it.
			{ Cue = "/VO/ZagreusField_0409", RequiredPlayed = { "/VO/ZagreusField_0165" } },
			-- Damned either way I guess.
			{ Cue = "/VO/ZagreusField_0167", RequiredPlayed = { "/VO/ZagreusField_0165" } },
			-- So that's the way it is then.
			{ Cue = "/VO/ZagreusField_0168", RequiredPlayed = { "/VO/ZagreusField_0165" } },
		},

		MakeUpTextLines =
		{
			PoseidonMakeUp01 =
			{
				{ Cue = "/VO/Poseidon_0058",
					PreLineFunctionName = "BoonInteractPresentation", PreLineWait = 1.0,
					StartSound = "/Leftovers/World Sounds/MapZoomInShort", EndSound = "/SFX/PoseidonBoonWaveCrash",
					Text = "Oh, very well then, little Hades! Uncle's going to let you off the hook this time. Just mind your manners next we meet!" },
			},
			PoseidonMakeUp02 =
			{
				{ Cue = "/VO/Poseidon_0059",
					PreLineFunctionName = "BoonInteractPresentation", PreLineWait = 1.0,
					StartSound = "/Leftovers/World Sounds/MapZoomInShort", EndSound = "/SFX/PoseidonBoonWaveCrash",
					Text = "I must hand it to you, little Hades; I did not expect that you would weather such a storm! I'm mightily impressed!" },
			},
			PoseidonMakeUp03 =
			{
				{ Cue = "/VO/Poseidon_0060",
					PreLineFunctionName = "BoonInteractPresentation", PreLineWait = 1.0,
					StartSound = "/Leftovers/World Sounds/MapZoomInShort", EndSound = "/SFX/PoseidonBoonWaveCrash",
					Text = "Ah, I can't stay angry! Let us call all that unpleasantness back there water under the bridge, what say you, Nephew?" },
			},
			PoseidonMakeUp04 =
			{
				{ Cue = "/VO/Poseidon_0061",
					PreLineFunctionName = "BoonInteractPresentation", PreLineWait = 1.0,
					StartSound = "/Leftovers/World Sounds/MapZoomInShort", EndSound = "/SFX/PoseidonBoonWaveCrash",
					Text = "My, a show of strength like that deserves a commendation I should think! Although, for next time, know my favor's not a thing to trifle with!" },
			},
			PoseidonMakeUp05 =
			{
				{ Cue = "/VO/Poseidon_0062",
					PreLineFunctionName = "BoonInteractPresentation", PreLineWait = 1.0,
					StartSound = "/Leftovers/World Sounds/MapZoomInShort", EndSound = "/SFX/PoseidonBoonWaveCrash",
					Text = "All right, that's quite enough, I take it you have had about enough of that, correct? You're pretty good, so here, why don't you run along!" },
			},
			PoseidonMakeUp06 =
			{
				{ Cue = "/VO/Poseidon_0063",
					PreLineFunctionName = "BoonInteractPresentation", PreLineWait = 1.0,
					StartSound = "/Leftovers/World Sounds/MapZoomInShort", EndSound = "/SFX/PoseidonBoonWaveCrash",
					Text = "Oh, hoh-hoh, you've got some fire in you, don't you, little Hades? Here! I've just the thing to cool you down, fresh from my own domain!" },
			},
		},

		GiftTextLineSets =
		{
			-- gives gift in exchange
			PoseidonGift01 =
			{
				PlayOnce = true,
				{ Cue = "/VO/ZagreusHome_0122", Portrait = "Portrait_Zag_Default_01", Speaker = "CharProtag",
					PreLineAnim = "ZagreusTalkDenialStart", PreLineAnimTarget = "Hero",
					PostLineAnim = "ZagreusTalkDenialReturnToIdle", PostLineAnimTarget = "Hero",
					PostLineFunctionName = "BoonInteractPresentation",
					Text = "Uncle Poseidon, it's been excellent to know you, sir, so, please, this is for you." },
				{ Cue = "/VO/Poseidon_0067",
					PortraitExitWait = 1.0,
					StartSound = "/Leftovers/World Sounds/MapZoomInShort", EndSound = "/SFX/PoseidonBoonWaveCrash",
					Text = "Oh I am positively moved by your affection, little Nephew! Though, I think I have just the thing for you, in turn! Here, I shall transfer it to you!!" },
			},
			PoseidonGift02 =
			{
				PlayOnce = true,
				{ Cue = "/VO/ZagreusHome_0542", Portrait = "Portrait_Zag_Default_01", Speaker = "CharProtag",
					PreLineAnim = "ZagreusTalkDenialStart", PreLineAnimTarget = "Hero",
					PostLineAnim = "ZagreusTalkDenialReturnToIdle", PostLineAnimTarget = "Hero",
					PostLineFunctionName = "BoonInteractPresentation",
					Text = "Uncle Poseidon, this here is for you. Would that my father were as easygoing as yourself." },
				{ Cue = "/VO/Poseidon_0064",
					PortraitExitWait = 1.0,
					StartSound = "/Leftovers/World Sounds/MapZoomInShort", EndSound = "/SFX/PoseidonBoonWaveCrash",
					Text = "Ah-hah, a show of generosity from my most favored Nephew! Your gift is mightily appreciated!! I'll just go ahead and add it to the pile." },
			},
			PoseidonGift03 =
			{
				PlayOnce = true,
				{ Cue = "/VO/ZagreusHome_0543", Portrait = "Portrait_Zag_Default_01", Speaker = "CharProtag",
					PreLineAnim = "ZagreusTalkDenialStart", PreLineAnimTarget = "Hero",
					PostLineAnim = "ZagreusTalkDenialReturnToIdle", PostLineAnimTarget = "Hero",
					PostLineFunctionName = "BoonInteractPresentation",
					Text = "Mighty Poseidon, greatest of my uncles, arguably, please accept this gift!" },
				{ Cue = "/VO/Poseidon_0065",
					PortraitExitWait = 1.0,
					StartSound = "/Leftovers/World Sounds/MapZoomInShort", EndSound = "/SFX/PoseidonBoonWaveCrash",
					Text = "For all the times I'm offered gifts or sacrifices, little Nephew, I still always very much appreciate it! I mean, look! I'm grinning ear to ear!" },
			},
			PoseidonGift04 =
			{
				PlayOnce = true,
				{ Cue = "/VO/ZagreusHome_0544", Portrait = "Portrait_Zag_Default_01", Speaker = "CharProtag",
					PreLineAnim = "ZagreusTalkDenialStart", PreLineAnimTarget = "Hero",
					PostLineAnim = "ZagreusTalkDenialReturnToIdle", PostLineAnimTarget = "Hero",
					PostLineFunctionName = "BoonInteractPresentation",
					Text = "Uncle Poseidon, I have a special catch for you! Although it pales next to your sheer awesomeness." },
				{ Cue = "/VO/Poseidon_0066",
					PortraitExitWait = 1.0,
					StartSound = "/Leftovers/World Sounds/MapZoomInShort", EndSound = "/SFX/PoseidonBoonWaveCrash",
					Text = "Whaaa, now would you look at that! Is that an offering, to your most favored uncle, me? You know what, Nephew, I've decided I shall take it! Thanks!!" },
			},
		},

		GiftGivenVoiceLines =
		{
			BreakIfPlayed = true,
			PreLineWait = 1.0,
			PlayFromTarget = true,

			-- I thank you, Uncle.
			{ Cue = "/VO/ZagreusHome_0323" },
		},
	},

	HermesUpgrade =
	{
		InheritFrom = { "BaseLoot", "BaseSoundPackage" },
		CanReceiveGift = true,
		AlwaysShowDefaultUseText = true,
		Weight = 10,
		Icon = "BoonSymbolHermes",

		PriorityUpgrades = {"HermesWeaponTrait", "HermesRushTrait", "HermesRangedTrait",},
		WeaponUpgrades = {"HermesWeaponTrait", "HermesRushTrait", "HermesRangedTrait"},
		Traits = { },
		Consumables = { "MetaPointDrop"  },

		LinkedUpgrades =
		{
			HermesBonusProjectilesTrait =
			{
				OneOf = { "HermesRangedTrait" },
			},
		},

		Speaker = "NPC_Poseidon_01",
		Portrait = "Portrait_Poseidon_Default_01",
		Gender = "Male",
		DebugOnly = true,

		PickupTextLineSets =
		{
		},

		RejectionTextLines =
		{
		},

		RejectionVoiceLines =
		{
		},
	},

	DemeterUpgrade =
	{
		InheritFrom = { "BaseLoot", "BaseSoundPackage" },
		CanReceiveGift = true,
		AlwaysShowDefaultUseText = true,
		Weight = 10,
		Icon = "BoonSymbolDemeter",
		Color = { 0, 128, 0, 255 },
		LightingColor = {193, 253, 138, 255},
		LootColor = {100, 255, 0, 255},

		PriorityUpgrades = {"DemeterWeaponTrait", "DemeterRushTrait", "DemeterRangedTrait"},
		WeaponUpgrades = {"DemeterWeaponTrait", "DemeterRushTrait", "DemeterRangedTrait"},
		Traits = { "EnemyDamageTrait", "LimitGainTrait" },
		Consumables = { "BoonHealDrop", "VariableHealDrop"},

		LinkedUpgrades =
		{
			DemeterAoETrait =
			{
				OneOf = { "DemeterRushTrait", "DemeterRangedTrait" },
			},
		},

		Speaker = "NPC_Poseidon_01",
		Portrait = "Portrait_Poseidon_Default_01",
		Gender = "Female",
		DebugOnly = true,

		PickupTextLineSets =
		{
		},

		RejectionTextLines =
		{
		},

		RejectionVoiceLines =
		{
		},
	},

	-- Chaos
	TrialUpgrade =
	{
		InheritFrom = { "BaseLoot", "BaseSoundPackage" },
		CanReceiveGift = true,
		AlwaysShowDefaultUseText = true,
		Weight = 10,
		Icon = "BoonSymbolBase",
		Color = { 0, 255, 255, 255 },
		LightingColor = { 0, 255, 255, 255 },
		LootColor = {0, 255, 255, 255},
		DebugOnly = true,

		PriorityUpgrades = {},
		WeaponUpgrades = {},
		Traits = {"TroveChaosTrait", "CheapSecretTrialTrait", "DamageTrialTrait", "EnemySpawnTrialTrait", "HealthTrialTrait"},
		Consumables = {},

		Speaker = "NPC_Chaos_01",
		Portrait = "Portrait_Chaos_Default_01",
		Gender = "X",
		SpawnSound = "",
		FlavorTextIds =
		{
			"ChaosUpgrade_FlavorText01",
			"ChaosUpgrade_FlavorText02",
			"ChaosUpgrade_FlavorText03",
		},
	},

	-- StackUpgrade / Pom of Power
	StackUpgrade =
	{
		InheritFrom = { "BaseSoundPackage" },
		UsePromptOffsetX = 80,
		UsePromptOffsetY = 48,

		CanReceiveGift = false,

		PurchaseText = "Shop_UseStackUpgrade",
		UseText = "UseStackUpgrade",
		DebugOnly = true,
		GodLoot = false,
		Weight = 10,
		Icon = "StackUpgradeSymbol",
		Color = { 255, 255, 255, 255 },
		LightingColor = {255, 255, 255, 255},
		LootColor = {255, 255, 255, 255},
		StackOnly = true,
		MenuTitle = "StackUpgradeChoiceMenu_Title",
		SpawnSound = "/SFX/PomegranatePowerUpDrop",
		FlavorTextIds =
		{
			"StackUpgrade_FlavorText01",
			"StackUpgrade_FlavorText02",
			"StackUpgrade_FlavorText03",
		},

		OnSpawnVoiceLines =
		{

		},

		PickupSound = "/SFX/PomegranatePowerUpPickup",

		PickupVoiceLines =
		{
			RandomRemaining = true,
			BreakIfPlayed = true,
			PreLineWait = 0.55,
			SuccessiveChanceToPlayAll = 0.66,
			CooldownTime = 6,

			-- The power of the gods.
			{ Cue = "/VO/ZagreusField_0374", },
			-- Gods grant me strength.
			{ Cue = "/VO/ZagreusField_0375", },
			-- The power of Olympus.
			{ Cue = "/VO/ZagreusField_0376", },
			-- The might of Olympus.
			{ Cue = "/VO/ZagreusField_0377", },
			-- Good enough to eat.
			{ Cue = "/VO/ZagreusField_0378", CooldownName = "SaidGoodRecently", CooldownTime = 40, },
			-- Delicious.
			{ Cue = "/VO/ZagreusField_0379", },
		},

		SlottedVoiceLines =
		{

		},
	},

	-- WeaponUpgrade / Daedalus Hammer
	WeaponUpgrade =
	{
		InheritFrom = { "BaseLoot", "BaseSoundPackage" },
		GodLoot = false,
		CanReceiveGift = false,
		UseText = "UseWeaponUpgrade",
		PurchaseText = "Shop_UseWeaponUpgrade",
		DebugOnly = true,
		Weight = 10,
		Icon = "WeaponUpgradeSymbol",
		Color = { 255, 255, 255, 255 },
		LightingColor = {255, 255, 255, 255},
		LootColor = {255, 255, 255, 255},
		MenuTitle = "WeaponUpgradeChoiceMenu_Title",
		SpawnSound = "/SFX/WeaponUpgradeHammerDrop2",
		ConfirmSound = "/SFX/WeaponUpgradeHammerPickup",
		FlavorTextIds =
		{
			"WeaponUpgrade_FlavorText01",
			"WeaponUpgrade_FlavorText02",
			"WeaponUpgrade_FlavorText03",
		},

		PriorityUpgrades = {},
		WeaponUpgrades = {},
		Traits = {
			"SwordTwoComboTrait", "SwordSecondaryAreaDamageTrait", "SwordHeavySecondStrikeTrait", "SwordSecondaryBlinkTrait", "SwordLifestealTrait", "SwordCriticalParryTrait", "SwordHealthBufferDamageTrait", "SwordDoubleDashAttackTrait",
			"BowCloseRangeDamageTrait", "BowLongRangeDamageTrait", "BowSlowChargeDamageTrait", "BowTapFireTrait", "BowPenetrationTrait", "BowPowerShotTrait", "BowSecondaryBarrageTrait", "BowTripleShotTrait",
			"ShieldDamageReductionTrait", "ShieldDamageBarrierTrait", "ShieldThrowFastTrait", "ShieldThrowSingleTargetTrait", "ShieldThrowJumpDamageTrait", "ShieldChargeSpeedTrait", "ShieldBashDamageTrait", "ShieldSlowChargeDamage",
			"SpearReachAttack", "SpearThrowFarRangeDamage", "SpearThrowExplode", "SpearThrowBounce", "SpearThrowPenetrate", "SpearThrowCritical", "SpearSpinDamageRadius", "SpearSpinChargeLevelTime",
		},
		Consumables = {},

		BoughtTextLines =
		{

		},

		PickupTextLineSets =
		{
		},

		RejectionTextLines =
		{
		},

		RejectionVoiceLines =
		{
		},

		OnSpawnVoiceLines =
		{

		},

		PickupSound = "/SFX/WeaponUpgradeHammerDrop",

		PickupVoiceLines =
		{
			RandomRemaining = true,
			BreakIfPlayed = true,
			PreLineWait = 0.55,
			SuccessiveChanceToPlayAll = 0.66,
			CooldownTime = 6,

			-- Time to mix up my style.
			{ Cue = "/VO/ZagreusField_0710" },
			-- That's just the edge I need.
			{ Cue = "/VO/ZagreusField_0711" },
			-- Let's see what I can do with this sword.
			{ Cue = "/VO/ZagreusField_0712", RequiredWeapon = "SwordWeapon", },
			-- Time to tune up this sword.
			{ Cue = "/VO/ZagreusField_0713", RequiredWeapon = "SwordWeapon", },
			-- Now to fix up this spear.
			{ Cue = "/VO/ZagreusField_0714", RequiredWeapon = "SpearWeapon", },
			-- This spear's due for a little maintenance.
			{ Cue = "/VO/ZagreusField_0715", RequiredWeapon = "SpearWeapon", },
			-- This bow could use a little fine tuning.
			{ Cue = "/VO/ZagreusField_0716", RequiredWeapon = "BowWeapon", },
			-- Should get this bow back into tiptop shape.
			{ Cue = "/VO/ZagreusField_0717", RequiredWeapon = "BowWeapon", },
			-- This shield's about to get a whole lot stronger.
			{ Cue = "/VO/ZagreusField_0718", RequiredWeapon = "ShieldWeapon", },
			-- Should put some extra punch into this shield.
			{ Cue = "/VO/ZagreusField_0719", RequiredWeapon = "ShieldWeapon", },
		},

		UpgradePickedVoiceLines =
		{
			BreakIfPlayed = true,
			RandomRemaining = true,
			PreLineWait = 1.05,
			SuccessiveChanceToPlayAll = 0.33,

			-- Good as new.
			{ Cue = "/VO/ZagreusField_0720" },
			-- Feels lighter than before.
			{ Cue = "/VO/ZagreusField_0721" },
			-- Need all the firepower I can get.
			{ Cue = "/VO/ZagreusField_0722" },
			-- That should do it.
			{ Cue = "/VO/ZagreusField_0723" },
			-- Thanks, Daedalus.
			{ Cue = "/VO/ZagreusField_0724" },
			-- There, that's it.
			{ Cue = "/VO/ZagreusField_0725" },
			-- Done and done.
			{ Cue = "/VO/ZagreusField_0726" },
		},

		SlottedVoiceLines =
		{

		},
	},
}

GlobalVoiceLines = GlobalVoiceLines or {}
GlobalVoiceLines.LootGrantedVoiceLines =
{
	{
		BreakIfPlayed = true,
		PlayOnce = true,
		PreLineWait = 0.75,
		RequiredFalseEncounters = { "DevotionTest", },
		Queue = "Always",

		-- There she is.
		{ Cue = "/VO/ZagreusField_0772", RequiredRewardInRoom = "AthenaUpgrade" },
		-- Thunder. Is that...?
		{ Cue = "/VO/ZagreusField_0775", RequiredRewardInRoom = "ZeusUpgrade" },
		-- Crashing waves... a trident...
		{ Cue = "/VO/ZagreusField_0778", RequiredRewardInRoom = "PoseidonUpgrade" },
		-- Oh, it's her.
		{ Cue = "/VO/ZagreusField_0781", RequiredRewardInRoom = "AphroditeUpgrade" },
		-- A divine arrow...
		{ Cue = "/VO/ZagreusField_0785", RequiredRewardInRoom = "ArtemisUpgrade" },
		-- The cries of battle...
		{ Cue = "/VO/ZagreusField_0788", RequiredRewardInRoom = "AresUpgrade" },
		-- That sound...
		{ Cue = "/VO/ZagreusField_0791", RequiredRewardInRoom = "DionysusUpgrade" },
	},
	{
		BreakIfPlayed = true,
		PreLineWait = 0.75,
		ChanceToPlayAgain = 0.1,
		RequiredRewardInRoom = "StackUpgrade",

		-- A Pom of Power...
		{ Cue = "/VO/ZagreusField_0727", },
	},
	{
		BreakIfPlayed = true,
		PlayOnce = true,
		PreLineWait = 0.75,
		RequiredRewardInRoom = "WeaponUpgrade",

		-- That a Daedalus hammer?
		{ Cue = "/VO/ZagreusField_0703", PlayOnce = true },
		-- A Daedalus Hammer...
		{ Cue = "/VO/ZagreusField_0704", RequiredPlayed = { "/VO/ZagreusField_0703" } },
		-- Time for a tune-up.
		{ Cue = "/VO/ZagreusField_0705", RequiredPlayed = { "/VO/ZagreusField_0703" } },
		-- It's one of those hammers.
		{ Cue = "/VO/ZagreusField_0706", RequiredPlayed = { "/VO/ZagreusField_0703" } },
		-- Hey look at that.
		{ Cue = "/VO/ZagreusField_0707", RequiredPlayed = { "/VO/ZagreusField_0703" } },
		-- Looks like I'm due for an upgrade.
		{ Cue = "/VO/ZagreusField_0708", RequiredPlayed = { "/VO/ZagreusField_0703" } },
		-- Just what I wanted.
		{ Cue = "/VO/ZagreusField_0709", RequiredPlayed = { "/VO/ZagreusField_0703" } },
	},
	{
		BreakIfPlayed = true,
		RandomRemaining = true,
		PlayOnceThisRun = true,
		PreLineWait = 0.85,
		SuccessiveChanceToPlay = 0.33,
		RequiredFalseEncounters = { "DevotionTest", "DevotionTestTartarus", "DevotionTestAsphodel", "Shop" },

		-- Ah-hah.
		{ Cue = "/VO/ZagreusScratch_0006" },
		-- A gift.
		{ Cue = "/VO/ZagreusField_0106", },
		-- The gods have spoken.
		{ Cue = "/VO/ZagreusField_0107", RequiredFalseRewardTypesInRoom = { "WeaponUpgrade" } },
		-- You like that, you gods?
		{ Cue = "/VO/ZagreusField_0108a", },
		-- There's something.
		{ Cue = "/VO/ZagreusField_0109", },
		-- What do we have here.
		{ Cue = "/VO/ZagreusField_0110", },
		-- Thank the gods.
		{ Cue = "/VO/ZagreusField_0111", },
		-- What do we have here.
		{ Cue = "/VO/ZagreusHome_0059" },
		-- Look what I found.
		{ Cue = "/VO/ZagreusHome_0060" },
		-- Right there.
		{ Cue = "/VO/ZagreusField_0227", },
		-- Over there...
		{ Cue = "/VO/ZagreusField_0266" },
		-- All clear.
		{ Cue = "/VO/ZagreusField_0267" },
		-- OK.
		{ Cue = "/VO/ZagreusField_0268" },
		-- Whew.
		{ Cue = "/VO/ZagreusField_0269" },
		-- All set.
		{ Cue = "/VO/ZagreusField_0270" },
		-- Time to collect.
		{ Cue = "/VO/ZagreusField_0271" },
		-- Olympus calls.
		{ Cue = "/VO/ZagreusField_0675", RequiredFalseRewardTypesInRoom = { "WeaponUpgrade" } },
		-- Olympus calling.
		{ Cue = "/VO/ZagreusField_0676", RequiredFalseRewardTypesInRoom = { "WeaponUpgrade" } },
		-- A boon.
		{ Cue = "/VO/ZagreusField_0677", RequiredFalseRewardTypesInRoom = { "StackUpgrade", "WeaponUpgrade" } },
	},
}
GlobalVoiceLines.MiscRewardGrantedVoiceLines =
{
	{
		BreakIfPlayed = true,
		RandomRemaining = true,
		PlayOnceThisRun = true,
		PreLineWait = 0.85,
		SuccessiveChanceToPlay = 0.33,
		RequiredFalseEncounters = { "DevotionTest", "DevotionTestTartarus", "DevotionTestAsphodel", "Shop" },

		-- Ah-hah.
		{ Cue = "/VO/ZagreusScratch_0006" },
		-- A gift.
		{ Cue = "/VO/ZagreusField_0106", },
		-- There's something.
		{ Cue = "/VO/ZagreusField_0109", },
		-- What do we have here.
		{ Cue = "/VO/ZagreusField_0110", },
		-- Thank the gods.
		{ Cue = "/VO/ZagreusField_0111", },
		-- What do we have here.
		{ Cue = "/VO/ZagreusHome_0059" },
		-- Look what I found.
		{ Cue = "/VO/ZagreusHome_0060" },
		-- Right there.
		{ Cue = "/VO/ZagreusField_0227", },
		-- Over there...
		{ Cue = "/VO/ZagreusField_0266" },
		-- All clear.
		{ Cue = "/VO/ZagreusField_0267" },
		-- OK.
		{ Cue = "/VO/ZagreusField_0268" },
		-- Whew.
		{ Cue = "/VO/ZagreusField_0269" },
		-- All set.
		{ Cue = "/VO/ZagreusField_0270" },
		-- Time to collect.
		{ Cue = "/VO/ZagreusField_0271" },
	},
}

GlobalVoiceLines.RejectionVoiceLines =
{
	{
		RandomRemaining = true,
		BreakIfPlayed = true,
		PreLineWait = 1.0,
		RequiredEncounters = { "DevotionTest", },
		ChanceToPlayAgain = 0.25,

		-- Damned either way I guess.
		{ Cue = "/VO/ZagreusField_0167", },
		-- So that's the way it is then.
		{ Cue = "/VO/ZagreusField_0168", },
	},
}

RewardStoreData =
{
	Secrets =
	{
		{
			Name = "RoomRewardMoneyDrop",
		},
		--[[
		{
			Name = "RoomRewardHealDrop",
		},
		]]
		{
			Name = "RoomRewardMetaPointDropHard",
		},
		--[[
		{
			Name = "GiftDrop",
			GameStateRequirements =
			{
				RequiredMinCompletedRuns = 2,
			}
		},
		]]
	},

	MetaProgress =
	{
		{
			Name = "RoomRewardMetaPointDrop",
		},
		{
			Name = "RoomRewardMetaPointDrop",
		},
		{
			Name = "RoomRewardMetaPointDrop",
		},
		--[[
		{
			Name = "RoomRewardMetaPointDrop",
		},
		]]
		{
			Name = "RoomRewardMetaPointDropHard",
			GameStateRequirements =
			{
				RequiredMinBiomeDepth = 4,
				RequiredMinCompletedRuns = 1,
				RequiredMinExits = 2,
			}
		},
		{
			Name = "LockKeyDrop",
		},
		{
			Name = "LockKeyDrop",
		},
		{
			Name = "GiftDrop",
			GameStateRequirements =
			{
				RequiredMinDepth = 3,
				RequiredMinCompletedRuns = 2,
			}
		},
	},

	RunProgress =
	{
		{
			Name = "RoomRewardMaxHealthDrop",
		},
		{
			Name = "RoomRewardMaxHealthDrop",
			GameStateRequirements =
			{
				RequiredUpgradeableGodTraits = 1,
			}
		},
		{
			Name = "RoomRewardMoneyDrop",
		},
		{
			Name = "RoomRewardMoneyDrop",
			GameStateRequirements =
			{
				RequiredUpgradeableGodTraits = 1,
			}
		},
		--[[
		{
			Name = "RoomRewardMoneyDropHard",
			GameStateRequirements =
			{
				RequiredUpgradeableGodTraits = 1,
				RequiredMinBiomeDepth = 4,
			}
		},
		]]
		{
			Name = "Boon",
			AllowDuplicates = true,
		},
		{
			Name = "Boon",
			AllowDuplicates = true,
		},
		{
			Name = "StackUpgrade",
			GameStateRequirements =
			{
				RequiredUpgradeableGodTraits = 1,
			}
		},
		{
			Name = "StackUpgrade",
			GameStateRequirements =
			{
				RequiredUpgradeableGodTraits = 2,
			}
		},
		{
			Name = "WeaponUpgrade",
			GameStateRequirements =
			{
				RequiredNoWeaponUpgrade = true,
				RequiredNotInStore = "WeaponUpgradeDrop",
				RequiredMinCompletedRuns = 3,
			}
		},
		{
			Name = "Devotion",
			GameStateRequirements =
			{
				RequiredMinDepth = 5,
				RequiredMinCompletedRuns = 3,
				RequiredInteractedGodsThisRun = 2,
				RequiredMinExits = 2,
			}
		},
	},

	--[[
	SingleDoor =
	{
		{
			Name = "StackUpgrade",
			GameStateRequirements =
			{
				RequiredUpgradeableGodTraits = 1,
			}
		},
		{
			Name = "StackUpgrade",
			GameStateRequirements =
			{
				RequiredUpgradeableGodTraits = 1,
			}
		},
		{
			Name = "WeaponUpgrade",
			GameStateRequirements =
			{
				RequiredNoWeaponUpgrade = true,
				RequiredNotInStore = "WeaponUpgradeDrop",
			}
		},
		{
			Name = "RoomRewardMetaPointDrop",
		},
		{
			Name = "RoomRewardMetaPointDrop",
		},
		{
			Name = "RoomRewardMaxHealthDrop",
		},
		{
			Name = "RoomRewardMaxHealthDrop",
		},
		{
			Name = "RoomRewardHealDrop",
		},
		{
			Name = "RoomRewardHealDrop",
		},
		{
			Name = "RoomRewardMoneyDrop",
		},
		{
			Name = "RoomRewardMoneyDrop",
		},
		{
			Name = "Devotion",
			GameStateRequirements =
			{
				RequiredMinBiomeDepth = 4,
				RequiredMinCompletedRuns = 2,
				RequiredInteractedGodsThisRun = 2,
			}
		},
		{
			Name = "GiftDrop",
			GameStateRequirements =
			{
				RequiredMinBiomeDepth = 2,
				RequiredMinCompletedRuns = 2,
			}
		},
		{
			Name = "LockKeyDrop",
			GameStateRequirements =
			{
				RequiredMinCompletedRuns = 1,
				RequiredLockKeysGainedMax = 12,
			}
		},
	},

	MultiDoor =
	{
		{
			Name = "Boon",
			AllowDuplicates = true,
		},
		{
			Name = "Boon",
			AllowDuplicates = true,
		},
		{
			Name = "StackUpgrade",
			GameStateRequirements =
			{
				RequiredUpgradeableGodTraits = 1,
			},
		},
		{
			Name = "StackUpgrade",
			GameStateRequirements =
			{
				RequiredUpgradeableGodTraits = 1,
			},
		},
		{
			Name = "WeaponUpgrade",
			GameStateRequirements =
			{
				RequiredNoWeaponUpgrade = true,
				RequiredNotInStore = "WeaponUpgradeDrop",
			}
		},
		{
			Name = "RoomRewardMoneyDrop",
		},
		{
			Name = "RoomRewardMoneyDrop",
		},
		{
			Name = "RoomRewardMaxHealthDrop",
		},
		{
			Name = "RoomRewardMaxHealthDrop",
		},
		{
			Name = "Devotion",
			GameStateRequirements =
			{
				RequiredMinBiomeDepth = 3,
				RequiredMinCompletedRuns = 1,
				RequiredInteractedGodsThisRun = 2,
			},
		},
	},
	--]]
}
