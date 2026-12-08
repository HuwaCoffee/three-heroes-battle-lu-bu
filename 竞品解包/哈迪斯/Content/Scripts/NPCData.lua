PresetEventArgs =
{
	Sleeping =
	{
		PreTriggerVfx = "StatusSleeping",
		PostTriggerVfx = "StatusAwakened",
		PreTriggerAnimation = "HypnosSleepingLoop",
		PostTriggerAnimation = "HypnosWakeUp",
		StatusAnimation = StatusAnimations.WantsToTalk,
		ShakeSelf = true,
		WithinDistance = 350,
		VoiceLines =
		{
			BreakIfPlayed = true,
			RandomRemaining = true,
			PreLineWait = 0.15,
			SkipAnim = true,

			-- Wha--?
			{ Cue = "/VO/Hypnos_0009" },
			-- Huh?
			{ Cue = "/VO/Hypnos_0010" },
			-- Hah!
			{ Cue = "/VO/Hypnos_0011" },
			-- Oh!
			{ Cue = "/VO/Hypnos_0012" },
			-- Nuh!
			{ Cue = "/VO/Hypnos_0013" },
			-- Ah! Hah-ha.
			{ Cue = "/VO/Hypnos_0014" },
			-- Whoa!
			{ Cue = "/VO/Hypnos_0015" },
			-- Ahem!
			{ Cue = "/VO/Hypnos_0016" },
			-- I'm up! I'm up.
			{ Cue = "/VO/Hypnos_0017" },
		},
	},
	SleepingRepeatable =
	{
		PreTriggerVfx = "StatusSleeping",
		PostTriggerVfx = "StatusAwakened",
		PreTriggerAnimation = "HypnosSleepingLoop",
		PostTriggerAnimation = "HypnosWakeUp",
		ShakeSelf = true,
		WithinDistance = 350,
		VoiceLines =
		{
			BreakIfPlayed = true,
			RandomRemaining = true,
			PreLineWait = 0.15,

			-- Wha--?
			{ Cue = "/VO/Hypnos_0009" },
			-- Huh?
			{ Cue = "/VO/Hypnos_0010" },
			-- Hah!
			{ Cue = "/VO/Hypnos_0011" },
			-- Oh!
			{ Cue = "/VO/Hypnos_0012" },
			-- Nuh!
			{ Cue = "/VO/Hypnos_0013" },
			-- Ah! Hah-ha.
			{ Cue = "/VO/Hypnos_0014" },
			-- Whoa!
			{ Cue = "/VO/Hypnos_0015" },
			-- Ahem!
			{ Cue = "/VO/Hypnos_0016" },
			-- I'm up! I'm up.
			{ Cue = "/VO/Hypnos_0017" },
		},
	},
	Cleaning =
	{
		PreTriggerAnimation = "NPCMedusaIdle_Humming",
		PostTriggerAnimation = "NPCMedusaEmbarrassed",
		PostTriggerAngleTowardTarget = true,
		StatusAnimation = StatusAnimations.WantsToTalk,
		ShakeSelf = true,
		WithinDistance = 450,
		VoiceLines =
		{
			{
				BreakIfPlayed = true,
				PreLineWait = 0.15,

				-- <Gasp>
				{ Cue = "/VO/Dusa_0053" },
			},
			{
				BreakIfPlayed = true,
				PreLineWait = 0.15,
				RequiredPlayed = { "/VO/Dusa_0053" },
				-- Eek!
				{ Cue = "/VO/Dusa_0049" },
				-- Ah!
				{ Cue = "/VO/Dusa_0050" },
				-- It's him!
				{ Cue = "/VO/Dusa_0051" },
				-- Y, your Highness!
				{ Cue = "/VO/Dusa_0052" },
				-- Uh-oh!
				{ Cue = "/VO/Dusa_0054" },
				-- Oh!
				{ Cue = "/VO/Dusa_0055" },
				-- Whaa--?
				{ Cue = "/VO/Dusa_0056" },
				-- H, hi!
				{ Cue = "/VO/Dusa_0057" },
				-- B, bye!
				{ Cue = "/VO/Dusa_0058" },
				-- Hah, haha!
				{ Cue = "/VO/Dusa_0059" },
				-- Hah, haha...!
				{ Cue = "/VO/Dusa_0060" },
				-- Hah, haha...
				{ Cue = "/VO/Dusa_0061" },
			},
		},
	},

	-- for use with OnQueuedFunctionName = "MusicianMusic",
	Singing =
	{
		TrackName = "/Music/OrpheusSong1VACOUSTIC",
	},

	SisyphusBenefitChoices =
	{
		{
			ChoiceText = "{!Icons.Health}",
			{ PostLineFunction = SisyphusHealing, },
		},
		{
			ChoiceText = "{!Icons.MetaPoint}",
			{ PostLineFunction = SisyphusMetaPoints, },
		},
		{
			ChoiceText = "{!Icons.Currency}",
			{ PostLineFunction = SisyphusMoney, },
		},
	},

	NyxFlashback =
	{
		WithinDistance = 760,
		VoiceLines =
		{
			{
				-- Haaaaah.
				{ Cue = "/VO/Nyx_0053" },
			},
			{
				UsePlayerSource = true,

				-- You... why...
				{ Cue = "/VO/ZagreusHome_0375" },
			},
		},
	},

}

UnitSetData.NPCs =
{
	NPC_Neutral =
	{
		InheritFrom = { "IsNeutral" },
	},

	NPC_Giftable =
	{
		UsePromptOffsetX = 50,
		UsePromptOffsetY = -80,
		CanReceiveGift = true,
	},

	-- Hades / Lord Hades, Id = 370006
	NPC_Hades_01 =
	{
		InheritFrom = { "NPC_Neutral", "NPC_Giftable"},

		UseText = "UseTalkToHades",
		Portrait = "Portrait_Hades_Default_01",
		AnimOffsetZ = 100,
		AnimOffsetX = 50,
		Groups = { "NPCs" },

		InteractTextLineSets =
		{
			HadesFirstMeeting =
			{
				PlayOnce = true,
				{ Cue = "/VO/Hades_0088",
					Text = "Stupid boy. I told you nobody gets out of here, whether alive or dead. Though, how was your wanton ransacking of my domain?" },
				{ Portrait = "Portrait_Zag_Serious_01", Speaker = "CharProtag", Cue = "/VO/ZagreusScratch_0017",
					PreLineAnim = "ZagreusTalkDenialStart", PreLineAnimTarget = "Hero", PreLineWait = 0.35,
					Text = "Greetings, Father. My ransacking was a delight, thank you for asking. So, I'll just be on my way, again." },
				{ Cue = "/VO/Hades_0089",
					PreLineAnim = "ZagreusTalkDenialReturnToIdle", PreLineAnimTarget = "Hero",
					Text = "Be on your way, indeed. What do I care? You shall never reach the surface. Go, see for yourself." },
			},
			HadesFirstMeetingCont1 =
			{
				PlayOnce = true,
				RequiredTextLinesThisRun = "HadesFirstMeeting",
				{ Cue = "/VO/Hades_0006",
					Text = "What is it, now? I've a mountain of infernal paperwork." },
			},
			HadesFirstMeetingCont2 =
			{
				PlayOnce = true,
				UseableOffSource = true,
				RequiredTextLinesThisRun = "HadesFirstMeetingCont1",
				-- Nothing for me here.
				EndCue = "/VO/ZagreusScratch_0023",
				EndWait = 0.5,
				{ Cue = "/VO/Hades_0213",
					Text = "Out of my sight, now, go." },
			},

			HadesLoungeClosed01 =
			{
				Priority = true,
				PlayOnce = true,
				RequiredTextLines = { "HadesFirstMeeting", "InspectLoungeClosed01" },
				RequiredMaxCompletedRuns = 3,
				UseableOffSource = true,
				{ Cue = "/VO/ZagreusHome_0403", Portrait = "Portrait_Zag_Serious_01", Speaker = "CharProtag",
					PreLineAnim = "ZagreusTalkDenialStart", PreLineAnimTarget = "Hero",
					Text = "Father, what happened to the lounge? The only place for anyone to have a little fun around here, and you seal it shut." },
				{ Cue = "/VO/Hades_0224",
					Text = "Oh, I had little choice about that, boy. You see, after you fled the first time, Cerberus, why he was very much upset. Utterly tore the place to shreds. It's now under repair. All thanks to you." },
				{ Cue = "/VO/ZagreusHome_0404", Portrait = "Portrait_Zag_Serious_01", Speaker = "CharProtag",
					PreLineAnim = "ZagreusTalkDenialReturnToIdle", PreLineAnimTarget = "Hero",
					Text = "You're really blaming me for not minding the dog while I was out, and while you all were here?" },
				{ Cue = "/VO/Hades_0225",
					Text = "I lay the blame entirely upon you, yes. Who else? It's fortunate that Cerberus has calmed himself since then. Come to his senses, I should say. May you yet come to yours." },
			},

			HadesMiscMeeting01 =
			{
				RequiredMinCompletedRuns = 1,
				PlayOnce = true,
				UseableOffSource = true,
				-- Good talk...? Good talk.
				EndCue = "/VO/ZagreusHome_0014",
				EndWait = 0.65,
				{ Cue = "/VO/Hades_0004",
					Text = "I see you've decided to come home. Changed your mind yet, or looking for more pain and suffering?" },
				{ Portrait = "Portrait_Zag_Serious_01", Speaker = "CharProtag", Cue = "/VO/ZagreusHome_0013a",
					PreLineAnim = "ZagreusTalkDenialStart", PreLineAnimTarget = "Hero",
					Text = "More pain and suffering, for sure. After all, you taught me to appreciate the finer things." },
				{ Cue = "/VO/Hades_0005",
					PreLineAnim = "ZagreusTalkDenialReturnToIdle", PreLineAnimTarget = "Hero",
					Text = "You keep telling yourself that, boy. But, mark you my words, sooner or later, this life that you have chosen for yourself shall teach you I was right." },
			},

			HadesMiscMeeting02 =
			{
				RequiredMinCompletedRuns = 1,
				PlayOnce = true,
				UseableOffSource = true,
				RequiredMaxDepth = 8,
				{ Cue = "/VO/Hades_0008",
					Text = "Well that was quick. What news, boy, ready to give up, or no?" },
				{ Portrait = "Portrait_Zag_Default_01", Speaker = "CharProtag", Cue = "/VO/ZagreusHome_0015",
					PreLineAnim = "ZagreusTalkDenialStart", PreLineAnimTarget = "Hero",
					Text = "You'd like that, wouldn't you? Lucky I've got other family who believe in me." },
				{ Cue = "/VO/Hades_0009",
					PreLineAnim = "ZagreusTalkDenialReturnToIdle", PreLineAnimTarget = "Hero",
					Text = "Be careful whom you give your trust. My brothers frolick on Olympus while we work. While I work! You're just like them. No wonder they like you." },
			},

			HadesMiscMeeting03 =
			{
				RequiredMinCompletedRuns = 1,
				PlayOnce = true,
				UseableOffSource = true,
				IsIdAlive = 370007,
				-- Oh, I will.
				-- EndCue = "/VO/ZagreusHome_0018",
				-- EndWait = 1.05,
				{ Cue = "/VO/Hades_0010",
					Text = "So, how did it go? How did you die ignobly this time, pray tell? Cerberus and I can't wait to hear the tale." },
				{ Portrait = "Portrait_Zag_Default_01", Speaker = "CharProtag", Cue = "/VO/ZagreusHome_0017",
					PreLineAnim = "ZagreusTalkDenialStart", PreLineAnimTarget = "Hero",
				Text = "In that case, I'll spare you the details." },
				{ Cue = "/VO/Hades_0214",
					PreLineAnim = "ZagreusTalkDenialReturnToIdle", PreLineAnimTarget = "Hero",
					Text = "Fine. Your failure is quite easily imagined. How often it recurs! Almost as though my realm is built to keep you here. You, and every single soul that's ever lived. But, by all means, continue struggling." },
			},

			HadesMiscMeeting04 =
			{
				RequiredMinCompletedRuns = 10,
				PlayOnce = true,
				UseableOffSource = true,
				-- You've taught me everything I know. Other than how to fend for myself, I owe Achilles that.
				-- EndCue = "/VO/ZagreusHome_020",
				-- EndWait = 1.05,
				{ Cue = "/VO/Hades_0012",
					Text = "Welcome home, boy. You're late for dinner... or, breakfast, or whatever blasted meal's next." },
				{ Portrait = "Portrait_Zag_Serious_01", Speaker = "CharProtag", Cue = "/VO/ZagreusHome_0019",
					PreLineAnim = "ZagreusTalkDenialStart", PreLineAnimTarget = "Hero",
					Text = "That's all right, Father, I'm not feeling very hungry at the moment." },
				{ Cue = "/VO/Hades_0013",
					PreLineAnim = "ZagreusTalkDenialReturnToIdle", PreLineAnimTarget = "Hero", PortraitExitWait = 0.35,
					Text = "...I've asked repeatedly for the construction of a sundial, but everytime, they tell me no, can you believe it? Your impertinence with me inspires all." },
			},

			HadesMiscMeeting05 =
			{
				RequiredMinCompletedRuns = 3,
				PlayOnce = true,
				UseableOffSource = true,
				{ Cue = "/VO/Hades_0014",
					Text = "Tremors and darkness, but this place is falling apart... nobody works an honest day down here." },
				{ Portrait = "Portrait_Zag_Serious_01", Speaker = "CharProtag", Cue = "/VO/ZagreusHome_0021a",
					PreLineAnim = "ZagreusTalkDenialStart", PreLineAnimTarget = "Hero",
					Text = "Father, everybody's dead. Give them a break." },
				{ Cue = "/VO/Hades_0015",
					PreLineAnim = "ZagreusTalkDenialReturnToIdle", PreLineAnimTarget = "Hero",
					Text = "What would you even know of honest work? At least the wretched dead yet honor me as Lord. I cannot say the same for you." },
			},

			HadesMiscMeeting06 =
			{
				RequiredRoomThisRun = "A_Boss01",
				PlayOnce = true,
				UseableOffSource = true,
				-- Wish I could be there to see your face.
				EndCue = "/VO/ZagreusHome_0023",
				EndWait = 0.35,
				{ Cue = "/VO/Hades_0016",
					Text = "Have you yet satisfied your foolish urges? Perhaps a lashing from the Furies' whips would set you straight." },
				{ Portrait = "Portrait_Zag_Serious_01", Speaker = "CharProtag", Cue = "/VO/ZagreusHome_0022",
					PreLineAnim = "ZagreusTalkDenialStart", PreLineAnimTarget = "Hero",
					Text = "I had it out with them already, thanks." },
				{ Cue = "/VO/Hades_0017",
					PreLineAnim = "ZagreusTalkDenialReturnToIdle", PreLineAnimTarget = "Hero",
					Text = "Such nonsense. First you defy me openly, and now you lie. On my next meeting with the Furies, we'll have a word about all this, you rest assured." },
			},

			HadesMiscMeeting07 =
			{
				RequiredMinCompletedRuns = 2,
				PlayOnce = true,
				UseableOffSource = true,
				IsIdAlive = 370007,
				{ Cue = "/VO/Hades_0018",
					Text = "Why, I can scarce believe my eyes, is that you, boy?! Cerberus, look who it is, he's back!" },
				{ Cue = "/VO/Storyteller_0136", Portrait = "Portrait_Cerberus_Default_01", Speaker = "NPC_Cerberus_01",
					PreLineWait = 1.0, StartSound = "/VO/CerberusWhineSad", IsNarration = true,
					PostLineAnim = "ZagreusTalkEmpathy_Return", PostLineAnimTarget = "Hero",
					Text = "{#DialogueItalicFormat}Cerberus looks mournfully toward the Prince.", },
				{ Portrait = "Portrait_Zag_Serious_01", Speaker = "CharProtag", Cue = "/VO/ZagreusHome_0024b",
					PreLineAnim = "ZagreusTalkDenialStart", PreLineAnimTarget = "Hero",
					Text = "No need to drag the dog into this, Father." },
				{ Cue = "/VO/Hades_0019",
					PreLineAnim = "ZagreusTalkDenialReturnToIdle", PreLineAnimTarget = "Hero",
					Text = "Anything you say to me, you say in front of Cerberus! You might even learn a thing or two from him of listening, and of obedience!" },
			},

			HadesMiscMeeting08 =
			{
				RequiredMinCompletedRuns = 2,
				PlayOnce = true,
				-- At least he likes the dog.
				-- EndCue = "/VO/ZagreusHome_0026",
				-- EndWait = 1.05,
				UseableOffSource = true,
				IsIdAlive = 370007,
				{ Cue = "/VO/Hades_0020",
					Text = "He's back already, Cerberus. Just as I indicated." },
				{ Portrait = "Portrait_Zag_Serious_01", Speaker = "CharProtag", Cue = "/VO/ZagreusHome_0025b",
					PreLineWait = 0.7, StartSound = "/VO/CerberusWhine",
					PreLineAnim = "ZagreusTalkDenialStart", PreLineAnimTarget = "Hero",
					Text = "I'm standing right here, Father." },
				{ Cue = "/VO/Hades_0021",
					PreLineAnim = "ZagreusTalkDenialReturnToIdle", PreLineAnimTarget = "Hero",
					Text = "I'm sorry he disturbed your rest again, Cerberus, you've done a good job. The realm is well defended still, to the high standard that you set." },
			},

			HadesMiscMeeting09 =
			{
				RequiredMinCompletedRuns = 5,
				PlayOnce = true,
				-- At least he likes the dog.
				-- EndCue = "/VO/ZagreusHome_0026",
				-- EndWait = 1.05,
				UseableOffSource = true,
				{ Cue = "/VO/Hades_0022",
					Text = "What did I tell you, boy? Ever wasteful of your time, and mine. How fares my underworld, hm?" },
				{ Portrait = "Portrait_Zag_Serious_01", Speaker = "CharProtag", Cue = "/VO/ZagreusHome_0027",
					PreLineAnim = "ZagreusTalkDenialStart", PreLineAnimTarget = "Hero",
					Text = "I don't know how you can stand it." },
				{ Cue = "/VO/Hades_0023",
					PreLineAnim = "ZagreusTalkDenialReturnToIdle", PreLineAnimTarget = "Hero",
					Text = "Well, at least some things are running smoothly still. Next you go to die again, do give the tortured souls out there my warm regards." },
			},

			HadesMiscMeeting10 =
			{
				RequiredMinCompletedRuns = 5,
				RequiredMinDepth = 14,
				PlayOnce = true,
				UseableOffSource = true,
				{ Cue = "/VO/Hades_0024",
					Text = "Ah, for shame, boy. I thought perhaps you'd finally made it out." },
				{ Cue = "/VO/ZagreusHome_0028", Portrait = "Portrait_Zag_Serious_01", Speaker = "CharProtag",
					PreLineAnim = "ZagreusTalkDenialStart", PreLineAnimTarget = "Hero",
					Text = "Really...? I mean, oh, wait, you're not serious. That famous sense of humor shining through." },
				{ Cue = "/VO/Hades_0025",
					PreLineAnim = "ZagreusTalkDenialReturnToIdle", PreLineAnimTarget = "Hero",
					Text = "I jest, of course. You'll never make it out, as I keep telling you to no avail. But you've gone farther than expected, so, who knows...." },
			},

			HadesMiscMeeting11 =
			{
				RequiredMinCompletedRuns = 5,
				RequiredMinDepth = 11,
				RequiredTextLines = { "Flashback_Mother_01" },
				PlayOnce = true,
				UseableOffSource = true,
				{ Cue = "/VO/Hades_0026",
					Text = "...You've been gone awhile..." },
				{ Portrait = "Portrait_Zag_Serious_01", Speaker = "CharProtag", Cue = "/VO/ZagreusHome_0029",
					PreLineAnim = "ZagreusTalkDenialStart", PreLineAnimTarget = "Hero",
					Text = "I'm going to find Mother. No matter how long it takes me." },
				{ Cue = "/VO/Hades_0027",
					PreLineAnim = "ZagreusTalkDenialReturnToIdle", PreLineAnimTarget = "Hero",
					Text = "For the last time, you're not to speak about that woman in my House. You want to know of her so much, you go find her, indeed." },
			},

			HadesPostFlashback01 =
			{
				RequiredTextLines = { "HadesFirstMeeting", "Flashback_Mother_01", "NyxPostFlashback02" },
				PlayOnce = true,
				UseableOffSource = true,
				-- Pleasure doing business, then.
				EndCue = "/VO/ZagreusHome_0286",
				EndWait = 0.4,
				{ Cue = "/VO/Hades_0211",
					Text = "I know that Nyx has been abetting you. You wish to take advantage of her pity? I care not. Her powers have their limits, anyway." },
				{ Cue = "/VO/ZagreusHome_0285", Portrait = "Portrait_Zag_Serious_01", Speaker = "CharProtag",
					PreLineAnim = "ZagreusTalkDenialStart", PreLineAnimTarget = "Hero",
					Text = "How can you... Nyx is the night itself, and can do as she pleases, isn't that correct, Father? You think I asked she get involved in all this business?" },
				{ Cue = "/VO/Hades_0212",
					PreLineAnim = "ZagreusTalkDenialReturnToIdle", PreLineAnimTarget = "Hero",
					Text = "You, boy, have already dragged this entire household, not to mention my fool relatives, into this mess which you've created. Which you dare call business." },
			},

			HadesRunProgress01 =
			{
				RequiredTextLines = { "HadesFirstMeeting" },
				RequiredRoomThisRun = "B_Intro",
				RequiredKillsThisRun = { "Harpy"},
				PlayOnce = true,
				UseableOffSource = true,
				-- That's strangely comforting to know.
				EndCue = "/VO/ZagreusHome_0282",
				EndWait = 0.4,
				{ Cue = "/VO/Hades_0207",
					Text = "Megaera tells me that you surpassed her while out there. How utterly embarrassing for her, to say the least." },
				{ Cue = "/VO/ZagreusHome_0281", Portrait = "Portrait_Zag_Serious_01", Speaker = "CharProtag",
					PreLineAnim = "ZagreusTalkDenialStart", PreLineAnimTarget = "Hero",
					Text = "I suppose you're going to punish her in some cruel fashion, then?" },
				{ Cue = "/VO/Hades_0208",
					PreLineAnim = "ZagreusTalkDenialReturnToIdle", PreLineAnimTarget = "Hero",
					Text = "Oh, I've already seen to that, of course. You think she volunteered to deal with you? Nobody did. That's how ignoble a task it is." },
			},

			HadesRunProgress02 =
			{
				RequiredTextLines = { "HadesFirstMeeting" },
				RequiredRoomThisRun = "B_Boss01",
				PlayOnce = true,
				UseableOffSource = true,
				-- Looking forward to it.
				EndCue = "/VO/ZagreusHome_0284",
				EndWait = 0.4,
				{ Cue = "/VO/Hades_0209",
					Text = "Tell me something, boy, did you enjoy the searing heat of Asphodel? You must have thought that you'd be more resilient to it." },
				{ Cue = "/VO/ZagreusHome_0283", Portrait = "Portrait_Zag_Serious_01", Speaker = "CharProtag",
					PreLineAnim = "ZagreusTalkDenialStart", PreLineAnimTarget = "Hero",
					Text = "I'm open to a change of climate. Even if it gets a bit uncomfortable." },
				{ Cue = "/VO/Hades_0210",
					PreLineAnim = "ZagreusTalkDenialReturnToIdle", PreLineAnimTarget = "Hero",
					Text = "You know nothing of discomfort, yet. Making it out of Tartarus is nothing in comparison to what lies ahead for you." },
			},

			HadesRunCleared01 =
			{
				Priority = true,
				RequiredTextLines = { "HadesFirstMeeting" },
				RequiredRoomThisRun = "B_Boss01",
				RequiresRunCleared = true,
				PlayOnce = true,
				UseableOffSource = true,
				-- Looking forward to it.
				-- EndCue = "/VO/ZagreusHome_0284",
				-- EndWait = 0.3,
				{ Cue = "/VO/Hades_0220",
					Text = "So you were able to dispatch my Hydra, boy. Right down to the last hateful head. It's an accomplishment I felt was certainly beyond your talent set. Though, here you are again, nevertheless." },
				{ Cue = "/VO/ZagreusHome_0401", Portrait = "Portrait_Zag_Serious_01", Speaker = "CharProtag",
					PreLineAnim = "ZagreusTalkDenialStart", PreLineAnimTarget = "Hero",
					Text = "You cheated me. There wasn't anywhere that I could go! I could have gone much farther. All the way to Mother!" },
				{ Cue = "/VO/Hades_0221",
					PreLineAnim = "ZagreusTalkDenialReturnToIdle", PreLineAnimTarget = "Hero",
					Text = "You shall do no such thing. Besides, if you were any help to me, you'd know vast portions of my realm are presently still under renovation. You won't be getting farther than you have." },
				{ Cue = "/VO/ZagreusHome_0402", Portrait = "Portrait_Zag_Serious_01", Speaker = "CharProtag",
					PreLineAnim = "ZagreusTalkEmpathyStart", PreLineAnimTarget = "Hero",
					Text = "I can wait. You can't just keep this place on lockdown for eternity. The mortals up there wouldn't stand for it." },
				{ Cue = "/VO/Hades_0222",
					PreLineAnim  = "ZagreusTalkEmpathy_Return", PreLineAnimTarget = "Hero",
					Text = "They have no patience, yes. The same as you. Then wait, with all the rest of them. It matters not to me. For I have other work to do." },
			},
			HadesRunCleared01FollowUp =
			{
				PlayOnce = true,
				RequiredTextLinesThisRun = "HadesRunCleared01",
				UseableOffSource = true,
				-- That's not a bad idea.
				EndCue = "/VO/ZagreusHome_0384",
				EndWait = 0.5,
				{ Cue = "/VO/Hades_0223",
					Text = "Now you begone from here, get yourself killed some more for all I care." },
			},

			NyxWithHades01 =
			{
				PlayOnce = true,
				UseableOffSource = true,
				GiftableOffSource = true,
				Skip = true,
			},
			NyxWithHades02 =
			{
				PlayOnce = true,
				UseableOffSource = true,
				GiftableOffSource = true,
				Skip = true,
			},
			MegaeraWithHades01 =
			{
				PlayOnce = true,
				UseableOffSource = true,
				GiftableOffSource = true,
				Skip = true,
			},
			OrpheusWithHades01 =
			{
				PlayOnce = true,
				UseableOffSource = true,
				GiftableOffSource = true,
				Skip = true,
			},
			OrpheusWithHades02 =
			{
				PlayOnce = true,
				UseableOffSource = true,
				GiftableOffSource = true,
				Skip = true,
			},
		},

		RepeatableTextLineSets =
		{
			HadesChat01 =
			{
				UseableOffSource = true,
				{ Cue = "/VO/Hades_0124",
					Text = "Whatever you may wish to say, I do not wish to hear it." },
			},
			HadesChat02 =
			{
				UseableOffSource = true,
				{ Cue = "/VO/Hades_0125",
					Text = "You're interrupting me during my time at work." },
			},
			HadesChat03 =
			{
				UseableOffSource = true,
				{ Cue = "/VO/Hades_0126",
					Text = "I think I've heard more than enough from you lately." },
			},
			HadesChat04 =
			{
				UseableOffSource = true,
				{ Cue = "/VO/Hades_0127",
					Text = "You're willfully wasting my time, aren't you." },
			},
			HadesChat05 =
			{
				UseableOffSource = true,
				{ Cue = "/VO/Hades_0128",
					Text = "Go, get out. Don't let me stop you." },
			},
			HadesChat06 =
			{
				UseableOffSource = true,
				{ Cue = "/VO/Hades_0129",
					Text = "Shouldn't you be getting skewered by the dead?" },
			},
			HadesChat07 =
			{
				UseableOffSource = true,
				{ Cue = "/VO/Hades_0130",
					Text = "Go to your room, or anywhere but here." },
			},
			HadesChat08 =
			{
				UseableOffSource = true,
				{ Cue = "/VO/Hades_0131",
					Text = "Blood and darkness, what is it with you." },
			},
			HadesChat09 =
			{
				UseableOffSource = true,
				{ Cue = "/VO/Hades_0132",
					Text = "Have you come up with more impertinence to spout at me?" },
			},
			HadesChat10 =
			{
				UseableOffSource = true,
				{ Cue = "/VO/Hades_0133",
					Text = "I'll not be bothered with your disrespect." },
			},
			HadesChat11 =
			{
				UseableOffSource = true,
				{ Cue = "/VO/Hades_0134",
					Text = "Has it occurred to you that I'm preoccupied?" },
			},
			HadesChat12 =
			{
				UseableOffSource = true,
				{ Cue = "/VO/Hades_0135",
					Text = "I am uninterested in conversing with you, boy." },
			},
			HadesChat13 =
			{
				UseableOffSource = true,
				{ Cue = "/VO/Hades_0136",
					Text = "Your presence is no longer welcome here." },
			},
			HadesChat14 =
			{
				UseableOffSource = true,
				{ Cue = "/VO/Hades_0137",
					Text = "How possibly could I have given the impression that I wished to talk?" },
			},
			HadesChat15 =
			{
				UseableOffSource = true,
				RequiredMinCompletedRuns = 20,
				{ Cue = "/VO/Hades_0138",
					Text = "You realize just how much property of mine you have defaced?" },
			},
			HadesChat16 =
			{
				UseableOffSource = true,
				{ Cue = "/VO/Hades_0139",
					Text = "Fail all you like, you're never getting out of here." },
			},
			HadesChat17 =
			{
				UseableOffSource = true,
				{ Cue = "/VO/Hades_0140",
					Text = "You'll learn your place, the hard way evidently." },
			},
			HadesChat18 =
			{
				UseableOffSource = true,
				{ Cue = "/VO/Hades_0141",
					Text = "To suffer such indignity, from my own kin." },
			},
			HadesChat19 =
			{
				UseableOffSource = true,
				{ Cue = "/VO/Hades_0142",
					Text = "Such foolishness as yours I scarce can comprehend." },
			},
			HadesChat20 =
			{
				UseableOffSource = true,
				{ Cue = "/VO/Hades_0143",
					Text = "We've nothing left now to discuss between us." },
			},
		},

		GiftTextLineSets =
		{
			HadesGift01 =
			{
				PlayOnce = true,
				UseableOffSource = true,
				-- You're welcome, Father.
				EndCue = "/VO/ZagreusHome_0314",
				EndWait = 1.0,
				{ Cue = "/VO/ZagreusHome_0113", Portrait = "Portrait_Zag_Serious_01", Speaker = "CharProtag",
					PreLineAnim = "ZagreusTalkEmpathyStart", PreLineAnimTarget = "Hero",
					Text = "Hey, uh, Father. I thought, maybe, you know, here." },
				{ Cue = "/VO/Hades_0090",
					PreLineAnim  = "ZagreusTalkEmpathy_Return", PreLineAnimTarget = "Hero",
					Text = "Where did you get this...? You think you can butter me up with such trifles? Give me that, and then get out of here." },
			},
		},

		RepulseOnNearbyInvulnerableHit = 250,
		OnHitVoiceLines =
		{
			RandomRemaining = true,
			BreakIfPlayed = true,
			PreLineWait = 0.25,
			PlayFromTarget = true,
			CooldownTime = 7,

			-- Pathetic.
			{ Cue = "/VO/Hades_0050" },
			-- Useless.
			{ Cue = "/VO/Hades_0051" },
			-- Not a chance.
			{ Cue = "/VO/Hades_0052" },
			-- That almost tickled.
			{ Cue = "/VO/Hades_0053" },
			-- Was that supposed to be some sort of joke?
			{ Cue = "/VO/Hades_0054" },
			-- What is it that you're trying now to do?
			{ Cue = "/VO/Hades_0055" },
			-- Bugger off already, boy.
			{ Cue = "/VO/Hades_0056" },
			-- You truly are an idiot, aren't you.
			{ Cue = "/VO/Hades_0057" },
			-- To suffer such indignity, from my own kin.
			-- { Cue = "/VO/Hades_0058" },
			-- A pitiful attempt.
			{ Cue = "/VO/Hades_0059" },
			-- Don't make me laugh.
			{ Cue = "/VO/Hades_0060" },
			-- Do not so much as think about it.
			{ Cue = "/VO/Hades_0041" },
			-- I do not think so, boy.
			{ Cue = "/VO/Hades_0043" },
		},

		JudgeSummoningVoiceLines =
		{
			RandomRemaining = true,
			BreakIfPlayed = true,
			PreLineWait = 0.25,
			PlayFromTarget = true,

			-- Next.
			{ Cue = "/VO/Hades_0144" },
			-- Next...
			{ Cue = "/VO/Hades_0145" },
			-- Next!
			{ Cue = "/VO/Hades_0146" },
			-- Next...?
			{ Cue = "/VO/Hades_0147" },
			-- Next!
			{ Cue = "/VO/Hades_0148" },
			-- Who is next.
			{ Cue = "/VO/Hades_0149" },
			-- Who is next?
			{ Cue = "/VO/Hades_0150" },
			-- Keep it moving.
			{ Cue = "/VO/Hades_0151" },
			-- Come forth.
			{ Cue = "/VO/Hades_0152" },
			-- Come forth!
			{ Cue = "/VO/Hades_0153" },
		},
		JudgeAddressingVoiceLines =
		{
			RandomRemaining = true,
			BreakIfPlayed = true,
			PreLineWait = 0.25,
			PlayFromTarget = true,

			-- State your business.
			{ Cue = "/VO/Hades_0154" },
			-- State your purpose.
			{ Cue = "/VO/Hades_0155" },
			-- State your case.
			{ Cue = "/VO/Hades_0156" },
			-- Make your claim.
			{ Cue = "/VO/Hades_0157" },
			-- What is it.
			{ Cue = "/VO/Hades_0158" },
			-- Make it quick.
			{ Cue = "/VO/Hades_0159" },
			-- What.
			{ Cue = "/VO/Hades_0160" },
			-- Well?
			{ Cue = "/VO/Hades_0161" },
			-- Why are you here.
			{ Cue = "/VO/Hades_0162" },
			-- Your business?
			{ Cue = "/VO/Hades_0163" },
		},
		JudgeListeningVoiceLines =
		{
			RandomRemaining = true,
			BreakIfPlayed = true,
			PreLineWait = 0.25,
			PlayFromTarget = true,
			--ChanceToPlay = 0.66, -- this is done in the 'chance to listen' in GhostScripts.lua

			-- Hmm.
			{ Cue = "/VO/Hades_0164" },
			-- Mmm-hm.
			{ Cue = "/VO/Hades_0165" },
			-- Mmm.
			{ Cue = "/VO/Hades_0166" },
			-- Hmph.
			{ Cue = "/VO/Hades_0167" },
			-- Go on.
			{ Cue = "/VO/Hades_0168" },
			-- Indeed.
			{ Cue = "/VO/Hades_0169" },
			-- Indeed?
			{ Cue = "/VO/Hades_0170" },
			-- What else.
			{ Cue = "/VO/Hades_0171" },
			-- Really.
			{ Cue = "/VO/Hades_0172" },
			-- I see.
			{ Cue = "/VO/Hades_0173" },
		},
		JudgePositiveVerdictVoiceLines =
		{
			RandomRemaining = true,
			BreakIfPlayed = true,
			PreLineWait = 0.25,
			PlayFromTarget = true,

			-- Granted.
			{ Cue = "/VO/Hades_0174" },
			-- Granted!
			{ Cue = "/VO/Hades_0175" },
			-- Granted...
			{ Cue = "/VO/Hades_0176" },
			-- Claim granted.
			{ Cue = "/VO/Hades_0177" },
			-- Your claim is granted.
			{ Cue = "/VO/Hades_0178" },
			-- Fair point. Granted.
			{ Cue = "/VO/Hades_0179" },
			-- Very well. Claim granted.
			{ Cue = "/VO/Hades_0180" },
			-- Enough, granted.
			{ Cue = "/VO/Hades_0181" },
			-- Fine, granted.
			{ Cue = "/VO/Hades_0182" },
			-- Granted. This time.
			{ Cue = "/VO/Hades_0183" },
		},
		JudgeNegativeVerdictVoiceLines =
		{
			RandomRemaining = true,
			BreakIfPlayed = true,
			PreLineWait = 0.25,
			PlayFromTarget = true,

			-- Denied.
			{ Cue = "/VO/Hades_0184" },
			-- Denied!
			{ Cue = "/VO/Hades_0185" },
			-- Denied...
			{ Cue = "/VO/Hades_0186" },
			-- Claim denied.
			{ Cue = "/VO/Hades_0187" },
			-- Your claim is denied.
			{ Cue = "/VO/Hades_0188" },
			-- Not a chance. Denied.
			{ Cue = "/VO/Hades_0189" },
			-- Laughable. Denied.
			{ Cue = "/VO/Hades_0190" },
			-- Waste of time. Denied.
			{ Cue = "/VO/Hades_0191" },
			-- Certainly not. Denied.
			{ Cue = "/VO/Hades_0192" },
			-- Most certainly denied.
			{ Cue = "/VO/Hades_0193" },
			-- Absurd. Denied.
			{ Cue = "/VO/Hades_0194" },
			-- Denied, and out with you.
			{ Cue = "/VO/Hades_0195" },
		},
	},

	-- Cerberus, Id = 370007
	NPC_Cerberus_01 =
	{
		InheritFrom = { "NPC_Neutral", "NPC_Giftable" },

		UseText = "UseTalkToCerberus",
		Portrait = "Portrait_Cerberus_Default_01",
		AnimOffsetZ = 70,
		Groups = { "NPCs" },

		InteractTextLineSets =
		{
			CerberusMiscMeeting01 =
			{
				PlayOnce = true,
				UseableOffSource = true,
				{ Cue = "/VO/Storyteller_0163", PreLineWait = 1.0, StartSound = "/VO/CerberusWhineHappy",
					PreLineAnim = "ZagreusTalkEmpathyStart", PreLineAnimTarget = "Hero", IsNarration = true,
					Text = "{#DialogueItalicFormat}Infernal watch-dog Cerberus regards the Underworld Prince with mixed emotions, from purest joy to deepest melancholy.", },
				{ Portrait = "Portrait_Zag_Serious_01", Speaker = "CharProtag", Cue = "/VO/ZagreusScratch_0018",
					PostLineAnim = "ZagreusTalkEmpathy_Return", PostLineAnimTarget = "Hero",
					Text = "You watch over things for me, won't you, boy? You know I'd take you if I could." },
			},
			CerberusMiscMeeting02 =
			{
				PlayOnce = true,
				RequiredTextLines = { "CerberusMiscMeeting01", },
				UseableOffSource = true,
				{ Cue = "/VO/ZagreusHome_0277", Portrait = "Portrait_Zag_Serious_01", Speaker = "CharProtag",
					PreLineAnim = "ZagreusTalkEmpathyStart", PreLineAnimTarget = "Hero",
					Text = "How you holding up, boy, eating well lately? All three mouths full and happy?" },
				{ Cue = "/VO/Storyteller_0164", PreLineWait = 1.0, StartSound = "/VO/CerberusWhineSad",
					PostLineAnim = "ZagreusTalkEmpathy_Return", PostLineAnimTarget = "Hero", IsNarration = true,
					Text = "{#DialogueItalicFormat}Each terrifying maw of the infernal watch-dog Cerberus responds affirmatively, one after the next, as if to reassure the ever-doubting Prince.", },
			},
			CerberusMiscMeeting03 =
			{
				PlayOnce = true,
				RequiredTextLines = { "CerberusMiscMeeting02", },
				UseableOffSource = true,
				{ Portrait = "Portrait_Zag_Serious_01", Speaker = "CharProtag", Cue = "/VO/ZagreusHome_0032",
					PreLineWait = 1.0, StartSound = "/VO/CerberusWhineSad",
					PreLineAnim = "ZagreusTalkEmpathyStart", PreLineAnimTarget = "Hero",
					Text = "Take it easy, boy, I'll probably be back here in no time." },
				{ Cue = "/VO/Storyteller_0148", IsNarration = true,
					PostLineAnim = "ZagreusTalkEmpathy_Return", PostLineAnimTarget = "Hero",
					Text = "{#DialogueItalicFormat}The watch-dog Cerberus merely sulks upon his supple bedroll.", },
			},
			CerberusMiscMeeting04 =
			{
				PlayOnce = true,
				RequiredTextLines = { "CerberusMiscMeeting02", },
				UseableOffSource = true,
				{ Portrait = "Portrait_Zag_Serious_01", Speaker = "CharProtag", Cue = "/VO/ZagreusHome_0031b",
					PreLineAnim = "ZagreusTalkEmpathyStart", PreLineAnimTarget = "Hero",
					Text = "You keep an eye on Father for me, boy. Don't let him sour up everyone's mood." },
				{ Cue = "/VO/Storyteller_0147", PreLineWait = 1.0, StartSound = "/VO/CerberusWhine",
					PostLineAnim = "ZagreusTalkEmpathy_Return", PostLineAnimTarget = "Hero", IsNarration = true,
					Text = "{#DialogueItalicFormat}Cerberus promises to do exactly that, in his own way.", },
			},
			CerberusMiscMeeting05 =
			{
				PlayOnce = true,
				RequiredTextLines = { "CerberusMiscMeeting02", },
				UseableOffSource = true,
				{ Cue = "/VO/ZagreusHome_0280", Portrait = "Portrait_Zag_Serious_01", Speaker = "CharProtag",
					PreLineAnim = "ZagreusTalkEmpathyStart", PreLineAnimTarget = "Hero",
					Text = "How's everything been going lately, boy, what's the good word?" },
				{ Cue = "/VO/Storyteller_0167", PreLineWait = 1.0, StartSound = "/VO/CerberusWhineSad",
					PostLineAnim = "ZagreusTalkEmpathy_Return", PostLineAnimTarget = "Hero", IsNarration = true,
					Text = "{#DialogueItalicFormat}The Underworld Prince's casual inquiry serves but to frustrate the infernal hound, as none of his three heads possess the gift and curse of speech.", },
			},
			CerberusRunProgress01 =
			{
				PlayOnce = true,
				RequiredTextLines = { "CerberusMiscMeeting02", },
				RequiredRoomThisRun = "A_Boss01",
				UseableOffSource = true,
				{ Cue = "/VO/ZagreusHome_0278", Portrait = "Portrait_Zag_Serious_01", Speaker = "CharProtag",
					PreLineAnim = "ZagreusTalkEmpathyStart", PreLineAnimTarget = "Hero",
					Text = "Hey, boy, just me again. Here to report it's pretty dangerous out there even without you on guard duty all the time." },
				{ Cue = "/VO/Storyteller_0165", PreLineWait = 1.0, StartSound = "/VO/CerberusWhineSad",
					PostLineAnim = "ZagreusTalkEmpathy_Return", PostLineAnimTarget = "Hero", IsNarration = true,
					Text = "{#DialogueItalicFormat}The venerable hound of hell barely acknowledges the softly-spoken Prince's platitude, knowing full well the Underworld is not as vigilantly guarded as in ages past.", },
			},
			CerberusRunProgress02 =
			{
				PlayOnce = true,
				RequiredRoomThisRun = "B_Intro",
				UseableOffSource = true,
				{ Cue = "/VO/ZagreusHome_0279", Portrait = "Portrait_Zag_Serious_01", Speaker = "CharProtag",
					PreLineAnim = "ZagreusTalkEmpathyStart", PreLineAnimTarget = "Hero",
					Text = "Guess what, boy, made it all the way to Asphodel last time! I fully understand how come you never liked it there. Now to trek on back, I guess, take care!" },
				{ Cue = "/VO/Storyteller_0166", PreLineWait = 1.0, StartSound = "/VO/CerberusWhineSad",
					PostLineAnim = "ZagreusTalkEmpathy_Return", PostLineAnimTarget = "Hero", IsNarration = true,
					Text = "{#DialogueItalicFormat}Despite the Underworld Prince's optimism, his old companion Cerberus, the multi-headed hound, maintains a somewhat sulky attitude for now.", },
			},

			CerberusLoungeClosed01 =
			{
				Priority = true,
				PlayOnce = true,
				RequiredAnyTextLines = { "InspectPointLoungeClosed01", "HadesLoungeClosed01" },
				RequiredMaxCompletedRuns = 3,
				UseableOffSource = true,
				-- Cheer up, boy, it'll be all right.
				EndCue = "/VO/ZagreusHome_0436",
				EndWait = 0.35,
				{ Cue = "/VO/ZagreusHome_0405", Portrait = "Portrait_Zag_Serious_01", Speaker = "CharProtag",
					PreLineAnim = "ZagreusTalkEmpathyStart", PreLineAnimTarget = "Hero",
					Text = "You really ripped the lounge to pieces, boy? I hope you didn't get yourself in too much trouble. I'm sorry to have worried you like that." },
				{ Cue = "/VO/Storyteller_0193", PortraitExitWait = 1.0, StartSound = "/VO/CerberusWhineSad",
					PostLineAnim = "ZagreusTalkEmpathy_Return", PostLineAnimTarget = "Hero", IsNarration = true,
					Text = "{#DialogueItalicFormat}The guilt-wracked monster Cerberus admits to committing the crime, expressing some remorse for having implicated the incendiary Prince.", },
			},
			CerberusLoungeOpen01 =
			{
				PlayOnce = true,
				RequiredTextLines = { "DusaFirstMeeting", },
				RequiredPlayed = { "/VO/ZagreusHome_0406" },
				RequiredMinCompletedRuns = 4,
				RequiredMaxCompletedRuns = 8,
				UseableOffSource = true,
				-- Don't even think about it, boy.
				EndCue = "/VO/ZagreusHome_0437",
				EndWait = 0.35,
				{ Cue = "/VO/ZagreusHome_0406", Portrait = "Portrait_Zag_Serious_01", Speaker = "CharProtag",
					PreLineAnim = "ZagreusTalkEmpathyStart", PreLineAnimTarget = "Hero",
					Text = "Hey, did you see, boy? The old lounge is good as new again, you ought to check it out! Just, don't annihilate it like you did last time." },
				{ Cue = "/VO/Storyteller_0194", PortraitExitWait = 1.0, StartSound = "/VO/CerberusWhineHappy",
					PostLineAnim = "ZagreusTalkEmpathy_Return", PostLineAnimTarget = "Hero", IsNarration = true,
					Text = "{#DialogueItalicFormat}Each savage countenance of Cerberus lights up to hear the news, doubtless beginning to assemble strategems for ravaging the lounging area once more.", },
			},
		},

		RepeatableTextLineSets =
		{
			CerberusChat01 =
			{
				UseableOffSource = true,
				{ Cue = "/VO/Storyteller_0136", PreLineWait = 1.0, StartSound = "/VO/CerberusWhineSad", IsNarration = true,
					Text = "{#DialogueItalicFormat}Cerberus looks mournfully toward the Prince.", },
			},
			CerberusChat02 =
			{
				UseableOffSource = true,
				{ Cue = "/VO/Storyteller_0137", PreLineWait = 1.0, StartSound = "/VO/CerberusWhine", IsNarration = true,
					Text = "{#DialogueItalicFormat}The Prince and Cerberus exchange a look.", },
			},
			CerberusChat03 =
			{
				UseableOffSource = true,
				{ Cue = "/VO/Storyteller_0138", PreLineWait = 1.0, StartSound = "/VO/CerberusWhine", IsNarration = true,
					Text = "{#DialogueItalicFormat}The watch-dog Cerberus observes the Prince.", },
			},
			CerberusChat04 =
			{
				UseableOffSource = true,
				{ Cue = "/VO/Storyteller_0139", PreLineWait = 1.0, StartSound = "/VO/CerberusWhineSad", IsNarration = true,
					Text = "{#DialogueItalicFormat}Cerberus cannot be bothered at this time.", },
			},
			CerberusChat05 =
			{
				UseableOffSource = true,
				{ Cue = "/VO/Storyteller_0140", PreLineWait = 1.0, StartSound = "/VO/CerberusWhineHappy", IsNarration = true,
					Text = "{#DialogueItalicFormat}Cerberus is comfortably at rest, observing all.", },
			},
			CerberusChat06 =
			{
				UseableOffSource = true,
				{ Cue = "/VO/Storyteller_0141", PreLineWait = 1.0, StartSound = "/VO/CerberusWhine", IsNarration = true,
					Text = "{#DialogueItalicFormat}Cerberus lies as ever at the foot of his Lord Master's throne.", },
			},
			CerberusChat07 =
			{
				UseableOffSource = true,
				{ Cue = "/VO/Storyteller_0142", PreLineWait = 1.0, StartSound = "/VO/CerberusWhineSad", IsNarration = true,
					Text = "{#DialogueItalicFormat}Cerberus makes no attempt to move.", },
			},
			CerberusChat08 =
			{
				UseableOffSource = true,
				{ Cue = "/VO/Storyteller_0143", PreLineWait = 1.0, StartSound = "/VO/CerberusWhineHappy", IsNarration = true,
					Text = "{#DialogueItalicFormat}Cerberus is busily considering upon what else to gnaw.", },
			},
			CerberusChat09 =
			{
				UseableOffSource = true,
				{ Cue = "/VO/Storyteller_0144", PreLineWait = 1.0, StartSound = "/VO/CerberusWhineHappy", IsNarration = true,
					Text = "{#DialogueItalicFormat}Cerberus goes about his business: gnawing, in this case.", },
			},
			CerberusChat10 =
			{
				UseableOffSource = true,
				{ Cue = "/VO/Storyteller_0145", PreLineWait = 1.0, StartSound = "/VO/CerberusWhineHappy", IsNarration = true,
					Text = "{#DialogueItalicFormat}Cerberus is preoccupied with scratching and biting at himself.", },
			},
			CerberusChat11 =
			{
				UseableOffSource = true,
				{ Cue = "/VO/Storyteller_0146", PreLineWait = 1.0, StartSound = "/VO/CerberusWhine", IsNarration = true,
					Text = "{#DialogueItalicFormat}Cerberus is uninterested in conversing at this time.", },
			},
			CerberusChat12 =
			{
				UseableOffSource = true,
				{ Cue = "/VO/Storyteller_0168", PreLineWait = 1.0, StartSound = "/VO/CerberusWhine", IsNarration = true,
					Text = "{#DialogueItalicFormat}The hound of hell rests peacefully upon his favored spot.", },
			},
			CerberusChat13 =
			{
				UseableOffSource = true,
				{ Cue = "/VO/Storyteller_0169", PreLineWait = 1.0, StartSound = "/VO/CerberusWhineHappy", IsNarration = true,
					Text = "{#DialogueItalicFormat}All three of Cerberus the watch-dog's terrifying countenances greet the Prince.", },
			},
			CerberusChat14 =
			{
				UseableOffSource = true,
				{ Cue = "/VO/Storyteller_0170", PreLineWait = 1.0, StartSound = "/VO/CerberusWhineHappy", IsNarration = true,
					Text = "{#DialogueItalicFormat}The vicious three-faced guard-hound of the gates of death barks out a brief hello.", },
			},
			CerberusChat15 =
			{
				UseableOffSource = true,
				{ Cue = "/VO/Storyteller_0171", PreLineWait = 1.0, StartSound = "/VO/CerberusWhine", IsNarration = true,
					Text = "{#DialogueItalicFormat}The ever-faithful Cerberus remains resting steadfastly in his spot.", },
			},
			CerberusChat16 =
			{
				UseableOffSource = true,
				{ Cue = "/VO/Storyteller_0172", PreLineWait = 1.0, StartSound = "/VO/CerberusWhine", IsNarration = true,
					Text = "{#DialogueItalicFormat}Notoriously vicious Cerberus is watching quietly his Master's court.", },
			},
			CerberusChat17 =
			{
				UseableOffSource = true,
				{ Cue = "/VO/Storyteller_0173", PreLineWait = 1.0, StartSound = "/VO/CerberusWhine", IsNarration = true,
					Text = "{#DialogueItalicFormat}One of the frightful maws of Cerberus busily grooms the other two.", },
			},
			CerberusChat18 =
			{
				UseableOffSource = true,
				{ Cue = "/VO/Storyteller_0174", PreLineWait = 1.0, StartSound = "/VO/CerberusWhine", IsNarration = true,
					Text = "{#DialogueItalicFormat}The triple-headed monster Cerberus is dutifully sitting there as ever.", },
			},
			CerberusChat19 =
			{
				UseableOffSource = true,
				{ Cue = "/VO/Storyteller_0175", PreLineWait = 1.0, StartSound = "/VO/CerberusWhineHappy", IsNarration = true,
					Text = "{#DialogueItalicFormat}The many-headed Cerberus is busy thinking of his next savory meal.", },
			},
			CerberusChat20 =
			{
				UseableOffSource = true,
				{ Cue = "/VO/Storyteller_0176", PreLineWait = 1.0, StartSound = "/VO/CerberusWhineHappy", IsNarration = true,
					Text = "{#DialogueItalicFormat}Cerberus acknowledges the Prince with an affection tempered well with time.", },
			},
			CerberusChat21 =
			{
				UseableOffSource = true,
				{ Cue = "/VO/Storyteller_0177", PreLineWait = 1.0, StartSound = "/VO/CerberusWhine", IsNarration = true,
					Text = "{#DialogueItalicFormat}The hellish watch-dog snarls at the listless Shades crowding about the court.", },
			},
			CerberusChat21 =
			{
				UseableOffSource = true,
				{ Cue = "/VO/Storyteller_0177", PreLineWait = 1.0, StartSound = "/VO/CerberusWhine", IsNarration = true,
					Text = "{#DialogueItalicFormat}The hellish watch-dog snarls at the listless Shades crowding about the court.", },
			},
			CerberusChat22 =
			{
				UseableOffSource = true,
				{ Cue = "/VO/Storyteller_0178", PreLineWait = 1.0, StartSound = "/VO/CerberusWhineSad", IsNarration = true,
					Text = "{#DialogueItalicFormat}The much-feared Cerberus licks endlessly at something on the floor.", },
			},
		},

		GiftTextLineSets =
		{
			-- grants a gift
			CerberusGift01 =
			{
				PlayOnce = true,
				{ Cue = "/VO/ZagreusHome_0112", Portrait = "Portrait_Zag_Default_01", Speaker = "CharProtag",
					PreLineAnim = "ZagreusTalkEmpathyStart", PreLineAnimTarget = "Hero",
					Text = "Look what I got for you, boy...!" },
				{ Cue = "/VO/Storyteller_0152", PreLineWait = 1.0, StartSound = "/VO/CerberusWhineHappy",
					PostLineAnim = "ZagreusTalkEmpathy_Return", PostLineAnimTarget = "Hero", IsNarration = true,
					Text = "{#DialogueItalicFormat}As one of Cerberus' heads receives the Prince's gift, another muzzles something back into his hand.", },
			},
			CerberusGift02 =
			{
				PlayOnce = true,
				RequiredTextLines = { "CerberusGift01", },
				{ Cue = "/VO/Storyteller_0149", PreLineWait = 1.0, StartSound = "/VO/CerberusWhineHappy",
					PreLineAnim = "ZagreusTalkEmpathyStart", PreLineAnimTarget = "Hero", IsNarration = true,
					Text = "{#DialogueItalicFormat}Cerberus is overjoyed to have received such a delicious treat.", },
				{ Cue = "/VO/ZagreusHome_0185", Portrait = "Portrait_Zag_Default_01", Speaker = "CharProtag", PreLineWait = 1.0, StartSound = "/VO/CerberusWhineHappy",
					PostLineAnim = "ZagreusTalkEmpathy_Return", PostLineAnimTarget = "Hero",
					Text = "There's a good boy... thought you'd like that!" },
			},
			CerberusGift03 =
			{
				PlayOnce = true,
				RequiredTextLines = { "CerberusGift02", },
				{ Cue = "/VO/Storyteller_0150", PreLineWait = 1.0, StartSound = "/VO/CerberusWhineHappy", IsNarration = true,
					PreLineAnim = "ZagreusTalkEmpathyStart", PreLineAnimTarget = "Hero",
					Text = "{#DialogueItalicFormat}Cerberus yawlps in merriment upon receiving such a generous offering.", },
				{ Cue = "/VO/ZagreusHome_0186", Portrait = "Portrait_Zag_Default_01", Speaker = "CharProtag",
					PostLineAnim = "ZagreusTalkEmpathy_Return", PostLineAnimTarget = "Hero",
					Text = "Only the very best treats for my best friend, right, boy?" },
			},
			CerberusGift04 =
			{
				PlayOnce = true,
				RequiredTextLines = { "CerberusGift03", },
				{ Cue = "/VO/Storyteller_0151", PreLineWait = 1.0, StartSound = "/VO/CerberusWhineHappy", IsNarration = true,
					PreLineAnim = "ZagreusTalkEmpathyStart", PreLineAnimTarget = "Hero",
					Text = "{#DialogueItalicFormat}Knowing the watch-dog's never-ending appetite for treats, the Prince obliges him.", },
				{ Cue = "/VO/ZagreusHome_0515", Portrait = "Portrait_Zag_Default_01", Speaker = "CharProtag",
					PreLineAnim = "ZagreusTalkEmpathy_Return", PreLineAnimTarget = "Hero",
					Text = "It is my humble duty to oblige my favorite boy with all the treats as I am able to procure." },
			},
		},

		MissingDistanceTrigger =
		{
			WithinDistance = 160,
			RequiredFalseFlags = { "InFlashback", },
			VoiceLines =
			{
				BreakIfPlayed = true,
				RandomRemaining = true,
				UsePlayerSource = true,
				SuccessiveChanceToPlayAll = 0.33,

				-- Where's Cerberus?
				{ Cue = "/VO/ZagreusHome_0438" },
				-- Cerberus must be asleep somewhere.
				{ Cue = "/VO/ZagreusHome_0439" },
				-- No sign of Cerberus for now.
				{ Cue = "/VO/ZagreusHome_0440" },
			},
		},

		GiftGivenVoiceLines =
		{
			BreakIfPlayed = true,
			PreLineWait = 1.0,
			PlayFromTarget = true,

			-- Thank you, boy!
			{ Cue = "/VO/ZagreusHome_0311" },
		},
	},

	-- Achilles, Id = 370009
	NPC_Achilles_01 =
	{
		InheritFrom = { "NPC_Neutral", "NPC_Giftable" },

		UseText = "UseTalkToMaleGhost",
		Portrait = "Portrait_MaleGhost_Default_01",
		AnimOffsetZ = 35,
		Groups = { "NPCs" },

		ActivateRequirements =
		{
			-- RequiredMinCompletedRuns = 1,
		},
		InteractTextLineSets =
		{
			TestArgument =
			{
				PlayOnce = true,
				RequiredRoom = "TestNPCs",
				TeleportToId = 390040,
				TeleportOffsetX = -100,
				TeleportOffsetY = -100,
				AngleTowardTarget = 390040,
				UseableOffSource = true,
				{ Portrait = "Portrait_Skelly_Default_01", Speaker = "NPC_Skelly_01", Cue = "",
					Text = "...I mean, I don't wanna bust your chops or nothing, there, pal, but I'm just saying, personally, *I* never took a shot to the ankle, back when I was alive, so..." },

				{ Portrait = "Portrait_MaleGhost_Default_01", Speaker = "NPC_Achilles_01", Cue = "",
					Text = "Hm. It sounds as though you must have been quite the warrior in your mortal days...." },

				{ Portrait = "Portrait_Skelly_Default_01", Speaker = "NPC_Skelly_01", Cue = "",
					Text = "Oh I was something else, all right, you should've seen it! I could take anybody on the isle." },

				{ Portrait = "Portrait_Zag_Serious_01", Speaker = "CharProtag", Cue = "",
					Text = "...Looks like these two are at it again. I'd better stay out of this." },
			},
			AchillesFirstMeeting =
			{
				PlayOnce = true,
				UseableOffSource = true,
				{ Cue = "/VO/Scratch_0004",
					Text = "Good to see you, lad, despite the circumstances. Remember your training out there. The pain of death is but another obstacle." },

				{ Cue = "/VO/ZagreusScratch_0019", Portrait = "Portrait_Zag_Default_01", Speaker = "CharProtag",
					PreLineAnim = "ZagreusTalkEmpathyStart", PreLineAnimTarget = "Hero",
					PostLineAnim = "ZagreusTalkEmpathy_Return", PostLineAnimTarget = "Hero",
					Text = "And fear is for the weak. Take care, Achilles." },
			},
			AchillesGrantsCodex =
			{
				PlayOnce = true,
				RequiredTextLines = { "AchillesFirstMeeting" },
				-- TeleportToId = 391464,
				UseableOffSource = true,
				RequiredMinCompletedRuns = 2,
				{ Cue = "/VO/Achilles_0002",
					Text = "You'll get the hang of it out there, lad. For all our sparring practice, there's no teacher like the real thing. Now then, I have something for you." },
				{ Cue = "/VO/ZagreusHome_0080", Portrait = "Portrait_Zag_Serious_01", Speaker = "CharProtag",
					PreLineAnim = "ZagreusTalkEmpathyStart", PreLineAnimTarget = "Hero",
					PostLineAnim = "ZagreusTalkEmpathy_Return", PostLineAnimTarget = "Hero",
					Text = "What, wait, you're giving me your Codex? I can't accept something like this." },
				{ Cue = "/VO/Achilles_0003", PostLineThreadedFunction = EnableCodex,
					Text = "Please, I insist. I want your love of history to grow, not just your love of warfare. Besides, maybe you can finish out the rest of it." },

			},
			AchillesLoungeClosed01 =
			{
				RequiredTextLines = { "InspectLoungeClosed01" },
				PlayOnce = true,
				UseableOffSource = true,
				RequiredMaxCompletedRuns = 3,
				{ Cue = "/VO/ZagreusHome_0415", Portrait = "Portrait_Zag_Serious_01", Speaker = "CharProtag",
					PreLineAnim = "ZagreusTalkEmpathyStart", PreLineAnimTarget = "Hero",
					Text = "Achilles, is it really true that Cerberus ripped the lounge up right after I left? He must have gotten in a lot of trouble." },
				{ Cue = "/VO/Achilles_0088",
					Text = "I only wish you could have seen it, lad. The place looked like a vineyard after a typhoon! Your lord father was livid. But he never gets so angry with the dog. Poor Dusa, though, she's picking the place up." },
				{ Cue = "/VO/ZagreusHome_0416", Portrait = "Portrait_Zag_Serious_01", Speaker = "CharProtag",
					PreLineAnim = "ZagreusTalkEmpathy_Return", PreLineAnimTarget = "Hero",
					Text = "Oh no, I wondered what became of Dusa. She's always worried Father's going to fire her even without something like this." },
			},
			AchillesMiscMeeting01 =
			{
				PlayOnce = true,
				RequiredTextLines = { "AchillesFirstMeeting" },
				UseableOffSource = true,
				{ Cue = "/VO/Achilles_0004",
					Text = "Keep at it, lad. I've known great men throughout my life, and I can always tell when someone's better than their circumstances. Fight like I'd fight out there." },

				{ Cue = "/VO/ZagreusHome_0088", Portrait = "Portrait_Zag_Serious_01", Speaker = "CharProtag",
					Text = "I'll give them hell as you once did, Achilles. Though, doubtless many of the shades who stand against me first arrived in Tartarus because of you." },
			},
			AchillesMiscMeeting02 =
			{
				PlayOnce = true,
				UseableOffSource = true,
				RequiredTextLines = { "AchillesGrantsCodex", },
				RequiredMinCompletedRuns = 4,
				{ Cue = "/VO/ZagreusHome_0226", Portrait = "Portrait_Zag_Default_01", Speaker = "CharProtag",
					Text = "Happen to know whom I should thank for the new weapons just outside my chambers, Achilles?" },
				{ Cue = "/VO/Achilles_0010",
					Text = "I'm sure I wouldn't, lad. Though if I happen to run into them, I'll let them know." },
			},
			AchillesMiscMeeting03 =
			{
				PlayOnce = true,
				UseableOffSource = true,
				RequiredTextLines = { "AchillesGrantsCodex", },
				RequiredMinCompletedRuns = 4,
				{ Cue = "/VO/Achilles_0083",
					Text = "Your enemy is not the wretched dead, and not your father, lad. It is the Underworld itself. It has been fashioned to prevent escape. You must have seen by now how all the chambers seem to rearrange themselves." },
				{ Cue = "/VO/ZagreusHome_0257", Portrait = "Portrait_Zag_Default_01", Speaker = "CharProtag",
					Text = "The Underworld itself, my enemy... I'll do my best anticipating its surprises, sir." },
			},
			AchillesMiscMeeting04 =
			{
				PlayOnce = true,
				UseableOffSource = true,
				RequiredTextLines = { "AchillesMiscMeeting02", "ZeusFirstPickUp", "PoseidonFirstPickUp" },
				RequiredMinCompletedRuns = 6,
				{ Cue = "/VO/Achilles_0086",
					Text = "The sealed weapons by your chambers; your father won't observe their absence, I don't think. They remind him of a time he stood together with his brothers and sisters. He wants nothing more to do with any of that. I think it's fitting you've inherited their power." },
				{ Cue = "/VO/ZagreusHome_0259", Portrait = "Portrait_Zag_Default_01", Speaker = "CharProtag",
					Text = "A power that once sealed away the Titans... maybe it's a power than can break me out of here. Thank you for helping me, Achilles." },
			},

			AchillesPostFlashback01 =
			{
				PlayOnce = true,
				UseableOffSource = true,
				RequiredTextLines = { "AchillesFirstMeeting", "Flashback_Mother_01" },
				RequiredMinCompletedRuns = 4,
				{ Cue = "/VO/Achilles_0084",
					Text = "Your extended family, the Olympians. They wish to help you from this place, don't they. I just hope that their intentions are as pure as they appear. They don't get on well with your father." },
				{ Cue = "/VO/ZagreusHome_0256", Portrait = "Portrait_Zag_Default_01", Speaker = "CharProtag",
					PreLineAnim = "ZagreusTalkDenialStart", PreLineAnimTarget = "Hero",
					Text = "Neither do I, last time I checked. I'll take all the help I can get trying to break out of here." },
				{ Cue = "/VO/Achilles_0085",
					PreLineAnim = "ZagreusTalkDenialReturnToIdle", PreLineAnimTarget = "Hero",
					Text = "I'm pleased to hear you say that. I have known too many far too proud to accept help, even when it was sorely needed. You just be careful, lad." },
			},

			AchillesVsHades01 =
			{
				PlayOnce = true,
				UseableOffSource = true,
				RequiredTextLines = { "AchillesGift05", "AchillesMiscMeeting04" },
				-- I hope you're right.
				EndCue = "/VO/ZagreusHome_0261",
				EndWait = 0.35,
				{ Cue = "/VO/ZagreusHome_0260", Portrait = "Portrait_Zag_Default_01", Speaker = "CharProtag",
					Text = "Achilles, I... sometimes I fear that Father, if he learns that you've been aiding me, that he will... not be generous with you." },
				{ Cue = "/VO/Achilles_0075",
					Text = "Don't worry about me, lad. Your father's still getting caught up with work that I created for him in my mortal days. Besides... there's nothing he can take from me. We have a mutual arrangement, he and I." },
			},

			AchillesVsAphrodite01 =
			{
				Priority = true,
				PlayOnce = true,
				UseableOffSource = true,
				RequiredTextLines = { "AphroditeVsAchilles02" },
				{ Cue = "/VO/ZagreusHome_0255", Portrait = "Portrait_Zag_Default_01", Speaker = "CharProtag",
					PostLineAnim = "ZagreusTalkEmpathyStart", PostLineAnimTarget = "Hero",
					Text = "Wanted to say, the Lady Aphrodite asked that I relay a message to you, sir. She said that she admires you. Mentioned a certain war." },
				{ Cue = "/VO/Achilles_0082",
					PostLineAnim = "ZagreusTalkEmpathy_Return", PostLineAnimTarget = "Hero",
					Text = "Admires me, does she? Sometimes, lad, I think that Aphrodite is the mightiest of all the gods. Her power is what spurs us all to action. Whether to love or war. Or sometimes both the two. I'm grateful for the message." },
			},

			AchillesVsArtemis01 =
			{
				PlayOnce = true,
				UseableOffSource = true,
				RequiredTextLines = { "ArtemisVsAchilles01" },
				{ Cue = "/VO/ZagreusHome_0254", Portrait = "Portrait_Zag_Default_01", Speaker = "CharProtag",
					PostLineAnim = "ZagreusTalkEmpathyStart", PostLineAnimTarget = "Hero",
					Text = "Hey Achilles, I heard from Lady Artemis out there. It seems you have a bit of a fan in her. She wanted me to tell you you're the best! She's not mistaken, by the way." },
				{ Cue = "/VO/Achilles_0081",
					PostLineAnim = "ZagreusTalkEmpathy_Return", PostLineAnimTarget = "Hero",
					Text = "The goddess of the hunt herself said that? That's very flattering to hear. Good thing she doesn't know I'm all washed up by now. Her memory is of my glory days." },
			},

			AchillesRunProgress01 =
			{
				PlayOnce = true,
				UseableOffSource = true,
				RequiredRoomThisRun = "B_Intro",
				RequiredKillsThisRun = { "Harpy"},
				{ Cue = "/VO/Achilles_0011",
					Text = "I understand you've made it all the way to Asphodel of late, haven't you, lad?" },
				{ Cue = "/VO/ZagreusHome_0227", Portrait = "Portrait_Zag_Default_01", Speaker = "CharProtag",
					Text = "I guess word travels faster than I do. Why do you ask, Achilles?" },
				{ Cue = "/VO/Achilles_0012", PreLineWait = 0.35,
					Text = "...No reason in particular. Just that it brings me joy to hear of your progress." },
			},

			AchillesCodexProgress01 =
			{
				PlayOnce = true,
				UseableOffSource = true,
				RequiredTextLines = { "AchillesGrantsCodex" },
				RequiredCodexEntry =
				{
				  EntryName = "NPC_FurySister_01",
				  EntryIndex = 2
				},
				{ Cue = "/VO/Achilles_0087",
					Text = "You're getting somewhere with that Codex, lad. I'm pleased to see it. My duties to the House have meant that, lately, I can't travel quite as much as once I did." },
				{ Cue = "/VO/ZagreusHome_0417", Portrait = "Portrait_Zag_Default_01", Speaker = "CharProtag",
					Text = "I'll try to travel for the both of us, Achilles. I've seen so little other than these walls." },
			},
			AchillesCodexProgress02 =
			{
				PlayOnce = true,
				UseableOffSource = true,
				RequiredTextLines = { "AchillesCodexProgress01" },
				RequiredCodexEntry =
				{
				  EntryName = "RoomRewardMetaPointDrop",
				  EntryIndex = 2
				},
				{ Cue = "/VO/Achilles_0090",
					Text = "Well look at you, lad, with that Codex brimming with our history. I knew I could rely on you to fill it out. Back when I was alive, why, no one would have ever believed what goes on down here." },
				{ Cue = "/VO/ZagreusHome_0483", Portrait = "Portrait_Zag_Default_01", Speaker = "CharProtag",
					Text = "The mortals must have had their stories, though. About what happens to them once they die, and once they end up in this place." },
				{ Cue = "/VO/Achilles_0091",
					Text = "They have their stories, definitely so. They fear your father, understandably. They also fear your dog. But most of them know precious little else. Even their fears, I think, are born of ignorance. As most fears tend to be." },
			},

			AchillesMysteryDoor01 =
			{
				PlayOnce = true,
				UseableOffSource = true,
				RequiredTextLines = { "HypnosPostFlashback01" },
				-- Understood, sir.
				EndCue = "/VO/ZagreusHome_0482",
				EndWait = 0.35,
				{ Cue = "/VO/ZagreusHome_0481", Portrait = "Portrait_Zag_Default_01", Speaker = "CharProtag",
					PostLineAnim = "ZagreusTalkEmpathyStart", PostLineAnimTarget = "Hero",
					Text = "Hey, Achilles? My father's hall back there, I don't suppose you'll let me have myself a look? Lots for me to rummage through I'm sure." },
				{ Cue = "/VO/Achilles_0089",
					PreLineAnim = "ZagreusTalkEmpathy_Return", PreLineAnimTarget = "Hero",
					Text = "You know I'd do just about anything to aid you, lad. But my ability to do so hinges on me sticking to my post. Though if I do catch wind of anything back there requiring attention, you shall know." },
			},

			AchillesDrinking01 =
			{
				PlayOnce = true,
				RequiredMinCompletedRuns = 6,
				UseableOffSource = true,
				TeleportToId = 391469,
				{ Cue = "/VO/Achilles_0013",
					Text = "I'd ask you join me for a drink, lad, but I know you've a task ahead of you, and liquor dulls the senses. Fortunately so, under most circumstances except yours. Leave me to it, will you, and I'll have one for the both of us." },
				{ Cue = "/VO/ZagreusHome_0228", Portrait = "Portrait_Zag_Serious_01", Speaker = "CharProtag",
					Text = "Some other time, Achilles. Just checking in on you, but I'll be on my way again shortly." },
			},

			AchillesBackstory01 =
			{
				PlayOnce = true,
				UseableOffSource = true,
				RequiredTextLines = { "AchillesGift09", },
				{ Cue = "/VO/ZagreusHome_0262", Portrait = "Portrait_Zag_Serious_01", Speaker = "CharProtag",
					Text = "Achilles, would you... tell me something more of Patroclus? You mentioned you were very close." },
				{ Cue = "/VO/Achilles_0076",
					Text = "We could have been no closer. The ashes of our bodies yet mingle together somewhere on the surface there. What can I tell you, lad? I loved him with all my heart. And he left me too soon." },
				{ Cue = "/VO/ZagreusHome_0263", Portrait = "Portrait_Zag_Serious_01", Speaker = "CharProtag",
					Text = "Then, surely he must be in the Underworld, somewhere... have you not tried to seek him out? Or asked my father?" },
				{ Cue = "/VO/Achilles_0077",
					Text = "Hah, haha. I tried, lad, I have tried. On both accounts. What you propose is not that simple, it turns out. You've seen what it is like out there... it's difficult to find one's way. But I shall tell you what. If you see Patroclus among the countless shades, you tell him I said hi." },
			},

			AchillesAboutOrpheus01 =
			{
				PlayOnce = true,
				UseableOffSource = true,
				RequiredMinCompletedRuns = 11,
				RequiredMaxCompletedRuns = 14,
				{ Cue = "/VO/ZagreusHome_0549", Portrait = "Portrait_Zag_Default_01", Speaker = "CharProtag",
					PreLineAnim = "ZagreusTalkEmpathyStart", PreLineAnimTarget = "Hero",
					Text = "Say, I was wondering, Achilles. Any news of Orpheus of late? I've not seen him around here in some time. He still paying his dues?" },
				{ Cue = "/VO/Achilles_0092",
					Text = "That I believe he is, lad. Your father, he was none too pleased with him last time I saw him here. I tried my best to simmer down the situation, but... you know how it goes. I hope your father cuts his sentence short." },
				{ Cue = "/VO/ZagreusHome_0550", Portrait = "Portrait_Zag_Default_01", Speaker = "CharProtag",
					PreLineAnim = "ZagreusTalkEmpathy_Return", PreLineAnimTarget = "Hero",
					Text = "I hope so, too. If you do see him, tell him I said hi." },
			},
			AchillesAboutOrpheus02 =
			{
				PlayOnce = true,
				UseableOffSource = true,
				RequiredTextLines = { "OrpheusFirstMeeting" },
				RequiredFalseTextLines = { "OrpheusSingsAgain01" },
				RequiredMaxCompletedRuns = 20,
				-- Interesting.
				EndCue = "/VO/ZagreusField_0201",
				EndWait = 0.3,
				{ Cue = "/VO/ZagreusHome_0551", Portrait = "Portrait_Zag_Default_01", Speaker = "CharProtag",
					PreLineAnim = "ZagreusTalkEmpathyStart", PreLineAnimTarget = "Hero",
					Text = "Good to see old Orpheus is back with us. He hasn't changed a bit. Was he always like this?" },
				{ Cue = "/VO/Achilles_0093",
					PreLineAnim = "ZagreusTalkEmpathy_Return", PreLineAnimTarget = "Hero",
					Text = "I'm guessing not. Never knew him when we were alive, but since we met he's always been the melancholy sort. The few times I heard him sing, though...? It was beautiful. I'm not surprised your father's kept him here." },
			},

			NyxWithAchilles01 =
			{
				PlayOnce = true,
				UseableOffSource = true,
				GiftableOffSource = true,
				Skip = true,
			},

			OrpheusWithAchilles01 =
			{
				PlayOnce = true,
				UseableOffSource = true,
				GiftableOffSource = true,
				Skip = true,
			},
		},

		RepeatableTextLineSets =
		{
			AchillesChat01 =
			{
				UseableOffSource = true,
				{ Cue = "/VO/Achilles_0017",
					Text = "Remember your training, lad." },
			},
			AchillesChat02 =
			{
				UseableOffSource = true,
				{ Cue = "/VO/Achilles_0018",
					Text = "I've not the faintest doubt that you can do this." },
			},
			AchillesChat03 =
			{
				UseableOffSource = true,
				{ Cue = "/VO/Achilles_0019",
					Text = "Go forth, lad, and do as you must." },
			},
			AchillesChat04 =
			{
				UseableOffSource = true,
				{ Cue = "/VO/Achilles_0020",
					Text = "I'll keep an eye on things while you're away." },
			},
			AchillesChat05 =
			{
				UseableOffSource = true,
				{ Cue = "/VO/Achilles_0021",
					Text = "Don't tarry longer than you need to, lad." },
			},
			AchillesChat06 =
			{
				UseableOffSource = true,
				{ Cue = "/VO/Achilles_0022",
					Text = "I've nothing left to teach you, lad." },
			},
			AchillesChat07 =
			{
				UseableOffSource = true,
				{ Cue = "/VO/Achilles_0023",
					Text = "Fight as though you've but one life to live." },
			},
			AchillesChat08 =
			{
				UseableOffSource = true,
				{ Cue = "/VO/Achilles_0024",
					Text = "Fight like I'd fight out there." },
			},
			AchillesChat09 =
			{
				UseableOffSource = true,
				{ Cue = "/VO/Achilles_0025",
					Text = "Don't come back anytime soon if you can help it, lad." },
			},
			AchillesChat10 =
			{
				UseableOffSource = true,
				{ Cue = "/VO/Achilles_0026",
					Text = "Let your instincts take over while you're out there." },
			},
			AchillesChat11 =
			{
				UseableOffSource = true,
				{ Cue = "/VO/Achilles_0027",
					Text = "The House is secure, lad. Go." },
			},
			AchillesChat12 =
			{
				UseableOffSource = true,
				{ Cue = "/VO/Achilles_0028",
					Text = "Experience is the greatest teacher, lad." },
			},
			AchillesChat13 =
			{
				UseableOffSource = true,
				{ Cue = "/VO/Achilles_0029",
					Text = "Get back out and finish what you started, lad." },
			},
			AchillesChat14 =
			{
				UseableOffSource = true,
				{ Cue = "/VO/Achilles_0030",
					Text = "Nyx and I have matters here under control." },
			},
			AchillesChat15 =
			{
				UseableOffSource = true,
				{ Cue = "/VO/Achilles_0031",
					Text = "Mistakes are opportunities for learning, lad." },
			},
			AchillesChat16 =
			{
				UseableOffSource = true,
				{ Cue = "/VO/Achilles_0032",
					Text = "Go to your room, Zagreus." },
			},
			AchillesChat17 =
			{
				UseableOffSource = true,
				{ Cue = "/VO/Achilles_0033",
					Text = "I have your back. No matter what." },
			},
			AchillesChat18 =
			{
				UseableOffSource = true,
				{ Cue = "/VO/Achilles_0034",
					Text = "Ready yourself, lad, and give it another attempt." },
			},
			AchillesChat19 =
			{
				UseableOffSource = true,
				{ Cue = "/VO/Achilles_0035",
					Text = "There's no such thing as lesser gods, lad." },
			},
			-- relationship improved
			AchillesChat20 =
			{
				UseableOffSource = true,
				RequiredTextLines = { "AchillesGift05", },
				{ Cue = "/VO/Achilles_0036",
					Text = "If ever there is something I can do, you need but ask." },
			},
			AchillesChat21 =
			{
				UseableOffSource = true,
				RequiredTextLines = { "AchillesGift05", },
				{ Cue = "/VO/Achilles_0037",
					Text = "There's nothing you cannot achieve, I'm sure of it." },
			},
			AchillesChat22 =
			{
				UseableOffSource = true,
				RequiredTextLines = { "AchillesGift05", },
				{ Cue = "/VO/Achilles_0038",
					Text = "Do not throw away your life as I did mine, lad." },
			},
			AchillesChat23 =
			{
				UseableOffSource = true,
				RequiredTextLines = { "AchillesGift05", },
				{ Cue = "/VO/Achilles_0039",
					Text = "It brings me joy knowing you've found something worth fighting for." },
			},
			AchillesChat24 =
			{
				UseableOffSource = true,
				RequiredTextLines = { "AchillesGift05", },
				{ Cue = "/VO/Achilles_0040",
					Text = "You have this, lad. The Fates be damned." },
			},
			AchillesChat25 =
			{
				UseableOffSource = true,
				RequiredTextLines = { "AchillesGift05", },
				{ Cue = "/VO/Achilles_0041",
					Text = "You have a good heart, lad. Keep listening to it." },
			},
		},

		GiftTextLineSets =
		{
			-- grants a gift
			AchillesGift01 =
			{
				PlayOnce = true,
				{ Cue = "/VO/ZagreusHome_0119", Portrait = "Portrait_Zag_Default_01", Speaker = "CharProtag",
					PreLineAnim = "ZagreusTalkEmpathyStart", PreLineAnimTarget = "Hero",
					PostLineAnim = "ZagreusTalkEmpathy_Return", PostLineAnimTarget = "Hero",
					Text = "Hey Achilles, look this really isn't much, but, here." },
				{ Cue = "/VO/Achilles_0072",
					Text = "This really is for me? You beat me to it, then, as I had meant to give you this when next we spoke. Please, take it." },
			},
			AchillesGift02 =
			{
				PlayOnce = true,
				RequiredTextLines = { "AchillesGift01", },
				{ Cue = "/VO/Achilles_0016",
					Text = "No, this is for me? You really shouldn't have, you're spoiling me rotten...!" },
				{ Cue = "/VO/ZagreusHome_0231", Portrait = "Portrait_Zag_Default_01", Speaker = "CharProtag",
					Text = "I just happen to think you deserve better than you've got down here, Achilles." },
			},
			AchillesGift03 =
			{
				PlayOnce = true,
				RequiredTextLines = { "AchillesGift02", },
				{ Cue = "/VO/Achilles_0014",
					Text = "What, for me...? I can't accept something like this, lad, you know that." },
				{ Cue = "/VO/ZagreusHome_0229", Portrait = "Portrait_Zag_Default_01", Speaker = "CharProtag",
					Text = "Come on, Achilles, live a little... such as you're able. I won't tell if you won't tell." },
			},
			AchillesGift04 =
			{
				PlayOnce = true,
				RequiredTextLines = { "AchillesGift03", },
				{ Cue = "/VO/Achilles_0015",
					Text = "My word. How very kind of you to think of me with that there, lad." },
				{ Cue = "/VO/ZagreusHome_0230", Portrait = "Portrait_Zag_Default_01", Speaker = "CharProtag",
					Text = "Least I can do for all your guidance, sir." },
			},
			AchillesGift05 =
			{
				PlayOnce = true,
				RequiredTextLines = { "AchillesGift04", },
				{ Cue = "/VO/Achilles_0064",
					Text = "Ah, now this is something, lad. I'd hate to think that you've returned to bring me this just for my sake. Though I am grateful, really." },
				{ Cue = "/VO/ZagreusHome_0250", Portrait = "Portrait_Zag_Default_01", Speaker = "CharProtag",
					Text = "I just happen to think you deserve better than you've got down here, Achilles." },
			},
			AchillesGift06 =
			{
				PlayOnce = true,
				RequiredTextLines = { "AchillesGift05", },
				{ Cue = "/VO/Achilles_0065",
					PostLineAnim = "ZagreusTalkEmpathyStart", PostLineAnimTarget = "Hero",
					Text = "Lad, all this generosity, I... don't want you to get the wrong idea. I am alone, yes, but my heart belongs to another. Ever since I was alive. I hope you understand." },
				{ Cue = "/VO/ZagreusHome_0249", Portrait = "Portrait_Zag_Default_01", Speaker = "CharProtag",
					PostLineAnim = "ZagreusTalkEmpathy_Return", PostLineAnimTarget = "Hero",
					Text = "I... somehow knew that was the case, Achilles. I wanted you to have this, anyway, just... don't drown your sorrows, as they seem to make you stronger." },
				{ Cue = "/VO/Achilles_0066",
					Text = "Thank you, then, and do not worry about me. I am long since past my sorrow, and the rage I felt when first my heart was broken. Now it's but another scar. They say it's our scars that give us character." },
			},
			AchillesGift07 =
			{
				PlayOnce = true,
				RequiredTextLines = { "AchillesGift06", },
				{ Cue = "/VO/Achilles_0067",
					Text = "I'm going to be the envy of the House with this, I thank you, lad. I hope you wouldn't mind if I shared some of it around?" },
				{ Cue = "/VO/ZagreusHome_0251", Portrait = "Portrait_Zag_Default_01", Speaker = "CharProtag",
					Text = "It's yours, Achilles! Though not only do I hope you'll share it, why, I practically insist." },
			},
			AchillesGift08 =
			{
				-- cutaway scene
				PlayOnce = true,
				RequiredTextLines = { "AchillesGift07", },
				{ Cue = "/VO/ZagreusHome_0252", Portrait = "Portrait_Zag_Default_01", Speaker = "CharProtag",
					PostLineAnim = "ZagreusTalkEmpathyStart", PostLineAnimTarget = "Hero",
					Text = "Achilles, I was wondering if you'd split this with me at the lounge. A small excuse for both ourselves to take a break." },
				{ Cue = "/VO/Achilles_0068",
					Text = "Are you most certain you have time for me now, lad...? Though, how could I decline. I'll see you there." },
				{ Cue = "/VO/Achilles_0069", PreLineWait = 0.35, FadeOutTime = 0.5, FullFadeTime = 0.1, TeleportToId = 391545, TeleportHeroToId = 391469, AngleHeroTowardTargetId = 391546, FadeInTime = 0.5, PostLineAnim = "ZagreusTalkEmpathy_Return", PostLineAnimTarget = "Hero",
					Text = "...I was a fool, you see. The gods promised me eternal glory beyond death. I could have stayed out of the war. Stayed home with Patroclus. I threw everything away. And sent so very many to this place." },
				{ Cue = "/VO/ZagreusHome_0253", Portrait = "Portrait_Zag_Default_01", Speaker = "CharProtag",
					Text = "What's done is done, sir. In my mind you're the greatest warrior who ever lived. So is it glory you still seek, or is it Patroclus?" },
				{ Cue = "/VO/Achilles_0070",
					Text = "It isn't glory anymore, lad. I am sure of that. Patroclus, however, I... fear he's gone to me, forever. Although his shade might yet reside within this realm, we left on terms I'd not forgive if I were him. Though... I had better get back to my post now, I think." },
				{ Cue = "/VO/Achilles_0071", PreLineWait = 0.35, FadeOutTime = 0.5, FullFadeTime = 0.1, TeleportToId = 391565, TeleportHeroToId = 391570, AngleHeroTowardTargetId = 391546, FadeInTime = 0.5,
					Text = "...I hope I didn't cast a greater pall over this place back there. I'm very thankful that we had this chance to get caught up. Now you had best be off! Take care out there." },
			},
		},

		MissingDistanceTrigger =
		{
			WithinDistance = 400,
			RequiredFalseFlags = { "InFlashback", },
			VoiceLines =
			{
				BreakIfPlayed = true,
				RandomRemaining = true,
				UsePlayerSource = true,
				SuccessiveChanceToPlayAll = 0.33,

				-- Achilles is off duty.
				{ Cue = "/VO/ZagreusHome_0444" },
				-- Must have missed Achilles.
				{ Cue = "/VO/ZagreusHome_0445" },
				-- Achilles on break I guess.
				{ Cue = "/VO/ZagreusHome_0446" },
			},
		},

		GiftGivenVoiceLines =
		{
			BreakIfPlayed = true,
			PreLineWait = 1.0,
			PlayFromTarget = true,

			-- Thanks so much, sir.
			{ Cue = "/VO/ZagreusHome_0313" },
		},
	},

	-- Nyx, Id = 370010
	NPC_Nyx_01 =
	{
		InheritFrom = { "NPC_Neutral", "NPC_Giftable" },

		UseText = "UseTalkToFemaleGhost",
		Portrait = "Portrait_Nyx_Default_01",
		AnimOffsetZ = 100,
		Groups = { "NPCs" },

		ActivateRequirements =
		{
			RequiredMinCompletedRuns = 0,
			RequiredFalseCompletedRuns = 3,
			RequiredTextLines = { "AthenaFirstPickUp" },
		},

		InteractTextLineSets =
		{
			NyxFirstMeeting =
			{
				PlayOnce = true,
				UseableOffSource = true,
				RequiredFalseFlags = { "InFlashback", },
				{ Cue = "/VO/Nyx_0090",
					Text = "Do not despair and hold to your resolve, child. Tell me something; has the goddess Athena thus been true to her word, in her willingness to lend you her support?" },
				{ Cue = "/VO/ZagreusHome_0189", Portrait = "Portrait_Zag_Serious_01", Speaker = "CharProtag",
					PreLineAnim = "ZagreusTalkEmpathyStart", PreLineAnimTarget = "Hero",
					PostLineAnim = "ZagreusTalkEmpathy_Return", PostLineAnimTarget = "Hero",
					Text = "She has, Nyx. I am grateful that you put us into contact, and explained to her the situation that I'm in." },
				{ Cue = "/VO/Nyx_0068",
					Text = "It gladdens me to hear it. Seldom do Olympians consort with those born of the Underworld, yet your circumstances seemed due cause for an exception. She shall make a powerful ally." },
			},
			NyxGrantsRespec =
			{
				Priority = true,
				PlayOnce = true,
				RequiredTextLines = { "NyxFirstMeeting" },
				RequiredFalseFlags = { "InFlashback", },
				UseableOffSource = true,
				RequiredAccumulatedMetaPoints = 100,
				-- Appreciate that.
				EndCue = "/VO/ZagreusHome_0331",
				EndWait = 0.4,
				{ Cue = "/VO/Nyx_0060",
					Text = "I trust that the Mirror in your bedchamber has proved satisfactory, dear child...?" },
				{ Cue = "/VO/ZagreusHome_0407", Portrait = "Portrait_Zag_Default_01", Speaker = "CharProtag",
					PreLineAnim = "ZagreusTalkEmpathyStart", PreLineAnimTarget = "Hero",
					PostLineAnim = "ZagreusTalkEmpathy_Return", PostLineAnimTarget = "Hero",
					Text = "Better than I could have possibly imagined, Nyx. You mentioned there was something more that it could do, once I had grown accustomed. I think I'm ready for that now." },
				{ Cue = "/VO/Nyx_0039", PostLineThreadedFunction = EnableRespec,
					PreLineThreadedFunctionName = "PowerWordPresentation", PreLineThreadedFunctionArgs = { WaitTime = 1.8 },
					Text = "It shall be as you wish." },
			},
			NyxMiscMeeting02 =
			{
				PlayOnce = true,
				RequiredTextLines = { "NyxFirstMeeting" },
				RequiredFalseTextLines = { "HadesGift05" },
				RequiredMinCompletedRuns = 8,
				RequiredFalseFlags = { "InFlashback", },
				UseableOffSource = true,
				-- There isn't much for us to talk about.
				EndCue = "/VO/ZagreusHome_0505",
				EndWait = 0.4,
				{ Cue = "/VO/Nyx_0064",
					Text = "Before you go, my child... your father's mood is rather difficult right now. Perhaps just leave him be." },
			},
			NyxMiscMeeting03 =
			{
				PlayOnce = true,
				RequiredTextLines = { "NyxFirstMeeting" },
				RequiredMinCompletedRuns = 3,
				RequiredFalseFlags = { "InFlashback", },
				UseableOffSource = true,
				-- Likewise, Nyx.
				EndCue = "/VO/ZagreusHome_0506",
				EndWait = 0.3,
				{ Cue = "/VO/Nyx_0059",
					Text = "Though your journeys take you elsewhere, still it pleases me to see you, child." },
			},
			NyxMiscMeeting04 =
			{
				PlayOnce = true,
				RequiredTextLines = { "NyxFirstMeeting" },
				RequiredMinCompletedRuns = 12,
				RequiredFalseFlags = { "InFlashback", },
				UseableOffSource = true,
				{ Cue = "/VO/ZagreusHome_0195", Portrait = "Portrait_Zag_Default_01", Speaker = "CharProtag",
					PreLineAnim = "ZagreusTalkEmpathyStart", PreLineAnimTarget = "Hero",
					Text = "Nyx, this may be an odd question, but... do you know what the Fates may have in store for me? They are your daughters, right?" },
				{ Cue = "/VO/Nyx_0089",
					PostLineAnim = "ZagreusTalkEmpathy_Return", PostLineAnimTarget = "Hero",
					Text = "The three Fates are my daughters, yes, my child. However, I am no more privy to their workings than the naive mortals living up above. Not even the Olympians can know the weavings of the Fates." },
			},
			NyxMiscMeeting05 =
			{
				PlayOnce = true,
				RequiredTextLines = { "NyxFirstMeeting" },
				UseableOffSource = true,
				RequiredFalseFlags = { "InFlashback", },
				{ Cue = "/VO/Nyx_0002",
					Text = "Darkness guide you, child. You have outgrown this House, of that I am now certain. Should you return again here, I shall keep you safe." },
				{ Portrait = "Portrait_Zag_Serious_01", Speaker = "CharProtag", Cue = "/VO/ZagreusScratch_0014",
					Text = "I won't forget you, Nyx. I swear it." },
			},

			NyxDarknessProgress01 =
			{
				PlayOnce = true,
				RequiredTextLines = { "NyxFirstMeeting" },
				RequiredAccumulatedMetaPoints = 300,
				RequiredFalseFlags = { "InFlashback", },
				UseableOffSource = true,
				-- Your faith in me means a lot, Nyx.
				EndCue = "/VO/ZagreusHome_0507",
				EndWait = 0.4,
				{ Cue = "/VO/Nyx_0061",
					Text = "You appear to have grown stronger since when last we interacted, child. Your bedroom mirror may appear to be the cause... but then of course the real cause is you." },
			},
			NyxDarknessProgress02 =
			{
				PlayOnce = true,
				RequiredTextLines = { "NyxFirstMeeting" },
				RequiredAccumulatedMetaPoints = 600,
				RequiredFalseFlags = { "InFlashback", },
				UseableOffSource = true,
				-- I'm getting somewhere, I guess.
				EndCue = "/VO/ZagreusHome_0508",
				EndWait = 0.3,
				{ Cue = "/VO/Nyx_0062",
					Text = "I sense the growing darkness in you, child. I am so very proud of you. You always have been capable, yet now, you seem to radiate with new-found power." },
			},
			NyxDarknessProgress03 =
			{
				PlayOnce = true,
				RequiredTextLines = { "NyxFirstMeeting" },
				RequiredAccumulatedMetaPoints = 1000,
				RequiredFalseFlags = { "InFlashback", },
				UseableOffSource = true,
				-- Thank you, though I've much to learn as yet.
				EndCue = "/VO/ZagreusHome_0509",
				EndWait = 0.35,
				{ Cue = "/VO/Nyx_0063",
					Text = "The unfathomable power of the Underworld thrives within you, child. Your godliness has grown since last we spoke; you have learned much of harnessing the dark." },
			},

			NyxPostFlashback01 =
			{
				PlayOnce = true,
				RequiredTextLines = { "NyxFirstMeeting", "Flashback_Mother_01" },
				RequiredFalseFlags = { "InFlashback", },
				UseableOffSource = true,
				-- I think I turned out OK.
				EndCue = "/VO/ZagreusHome_0510",
				EndWait = 0.35,
				{ Cue = "/VO/ZagreusHome_0188", Portrait = "Portrait_Zag_Serious_01", Speaker = "CharProtag",
					PreLineAnim = "ZagreusTalkEmpathyStart", PreLineAnimTarget = "Hero",
					Text = "Nyx... I have to ask you something, are you certain that my search isn't in vain? My mother, what if... what if she's gone?" },
				{ Cue = "/VO/Nyx_0066",
					PostLineAnim = "ZagreusTalkEmpathy_Return", PostLineAnimTarget = "Hero",
					Text = "Your mother yet lives. There can be no other explanation. For, if she did not, she would be with us, here.... She was a good woman. Stately, kind. I wished to raise you as I thought she would have." },
			},
			NyxPostFlashback02 =
			{
				PlayOnce = true,
				RequiredTextLines = { "AthenaFirstPickUp", "ZeusFirstPickUp", "PoseidonFirstPickUp", "AphroditeFirstPickUp", "ArtemisFirstPickUp", "AresFirstPickUp" },
				RequiredFalseFlags = { "InFlashback", },
				UseableOffSource = true,
				-- I can't imagine him otherwise.
				EndCue = "/VO/ZagreusHome_0511",
				EndWait = 0.35,
				{ Cue = "/VO/ZagreusHome_0194", Portrait = "Portrait_Zag_Serious_01", Speaker = "CharProtag",
					PreLineAnim = "ZagreusTalkEmpathyStart", PreLineAnimTarget = "Hero",
					Text = "Nyx, sometimes I get the impression the Olympians look down on those of us born of the Underworld. Is that my imagination, or, what do you make of it?" },
				{ Cue = "/VO/Nyx_0084",
					PostLineAnim = "ZagreusTalkEmpathy_Return", PostLineAnimTarget = "Hero",
					Text = "The gods of Mount Olympus tend to think themselves above us, child. Or so your father often likes to say. He alone was relegated to this realm, and grew resentful of his relatives on high." },
			},

			NyxRunProgress01 =
			{
				PlayOnce = true,
				RequiredTextLines = { "NyxFirstMeeting" },
				RequiredRoomThisRun = "B_Intro",
				RequiredFalseFlags = { "InFlashback", },
				RequiredMinCompletedRuns = 10,
				UseableOffSource = true,
				-- They'd better beware of me.
				EndCue = "/VO/ZagreusHome_0512",
				EndWait = 0.35,
				{ Cue = "/VO/Nyx_0069",
					Text = "You have encountered setbacks within Asphodel, have you not, child? The Bloodless shades residing there are eager to bring death to any form of life. Beware of their infernal power." },
			},

			NyxMetThanatos01 =
			{
				PlayOnce = true,
				RequiredTextLines = { "NyxFirstMeeting", "ThanatosFieldFirstMeeting", },
				RequiredFalseFlags = { "InFlashback", },
				UseableOffSource = true,
				{ Cue = "/VO/ZagreusHome_0248", Portrait = "Portrait_Zag_Default_01", Speaker = "CharProtag",
					Text = "Nyx... I ran into Thanatos out there. He aided me, although I think he's rather upset. That I took off like this." },
				{ Cue = "/VO/Nyx_0086",
					Text = "He took you for his brother since your birth. The truth that you are not his blood is painful to him. Please, give him time to heal." },
			},

			NyxAboutHypnos01 =
			{
				PlayOnce = true,
				RequiredTextLines = { "NyxFirstMeeting", "HypnosFirstMeeting", "HypnosGift01" },
				RequiredFalseFlags = { "InFlashback", },
				RequiredMinCompletedRuns = 8,
				UseableOffSource = true,
				{ Cue = "/VO/Nyx_0088",
					PreLineAnim = "ZagreusTalkEmpathyStart", PreLineAnimTarget = "Hero",
					Text = "Alas, you have seen much of Hypnos lately, child. I hope you find his disposition somewhat tolerable? Please tell me plain if this is not the case." },
				{ Cue = "/VO/ZagreusHome_0391", Portrait = "Portrait_Zag_Serious_01", Speaker = "CharProtag",
					PreLineAnim = "ZagreusTalkEmpathy_Return", PreLineAnimTarget = "Hero",
					Text = "Oh, he's not so bad, Nyx. Be proud of your sleepy, cheerful son! Who else among us is able to muster that kind of enthusiasm?" },
			},

			NyxMegDefeated01 =
			{
				PlayOnce = true,
				RequiredTextLines = { "NyxFirstMeeting", },
				RequiredFalseFlags = { "InFlashback", },
				RequiredKillsThisRun = { "Harpy"},
				IsIdAlive = 390082,
				UseableOffSource = true,
				{ Cue = "/VO/Nyx_0078",
					PreLineAnim = "ZagreusTalkEmpathyStart", PreLineAnimTarget = "Hero",
					Text = "You must have vanquished Megaera, my child, for she has been sulking in the lounge for quite some time. You are safe here from her whip, but not her words." },
				{ Cue = "/VO/ZagreusHome_0390", Portrait = "Portrait_Zag_Serious_01", Speaker = "CharProtag",
					PreLineAnim = "ZagreusTalkEmpathy_Return", PreLineAnimTarget = "Hero",
					Text = "I'd better talk to her. Thank you for the heads-up, Nyx. See you later, I'm sure." },
			},
			NyxAboutMeg01 =
			{
				PlayOnce = true,
				RequiredTextLines = { "NyxFirstMeeting", "FuryEncounter03" },
				RequiredFalseFlags = { "InFlashback", },
				UseableOffSource = true,
				{ Cue = "/VO/Nyx_0077",
					PreLineAnim = "ZagreusTalkEmpathyStart", PreLineAnimTarget = "Hero",
					Text = "The Fury Megaera is under orders to prevent your passage out of Tartarus, my child. Conflict between the two of you is unavoidable. It brings me pain to have to see you fight." },
				{ Cue = "/VO/ZagreusHome_0435", Portrait = "Portrait_Zag_Serious_01", Speaker = "CharProtag",
					PreLineAnim = "ZagreusTalkEmpathy_Return", PreLineAnimTarget = "Hero",
					Text = "Don't say that, Nyx. Besides! Conflict between Megaera and me has always put the spark in our relationship. We're going to be fine." },
			},
			NyxAboutMeg02 =
			{
				PlayOnce = true,
				RequiredTextLines = { "NyxFirstMeeting", "MegaeraGift03", "NyxGift03", "Flashback_Mother_01" },
				RequiredFalseFlags = { "InFlashback", },
				UseableOffSource = true,
				{ Cue = "/VO/ZagreusHome_0193", Portrait = "Portrait_Zag_Default_01", Speaker = "CharProtag",
					PreLineAnim = "ZagreusTalkEmpathyStart", PreLineAnimTarget = "Hero",
					Text = "Nyx, this may be awkward, but, is Megaera your real daughter...? I was just, kind of wondering." },
				{ Cue = "/VO/Nyx_0079",
					PostLineAnim = "ZagreusTalkEmpathy_Return", PostLineAnimTarget = "Hero",
					Text = "Hah, haha. She is a daughter to me, as you are my child, child. I am the night itself. Past that, I am unable to explain. Though I am pleased to see the two of you on better terms of late." },
			},

			NyxFlashback01 =
			{
				PlayOnce = true,
				RequiredTrueFlags = { "InFlashback", },
				TeleportToId = 391567,
				AngleTowardTargetId = 392231,
				TeleportOffsetX = -10,
				TeleportOffsetY = 50,
				UseableOffSource = true,
				{ Cue = "/VO/ZagreusHome_0187", Portrait = "Portrait_Zag_Serious_01", Speaker = "CharProtag",
					Text = "You... you're... Nyx, you're not my mother. All this time, you and my father, you... you lied to me?" },
				{ Cue = "/VO/Nyx_0065", PostLineFunction = ConcludeFlashback,
					Text = "Oh, my dear child... so now you know...? So now you know. But only half the truth, I can explain the rest, so, please.... It never was my wish to hurt you." },

				OnQueuedFunctionName = "CheckDistanceTriggerThread",
				OnQueuedFunctionArgs = PresetEventArgs.NyxFlashback,
			},

			NyxWithHades01 =
			{
				Partner = "NPC_Hades_01",
				RequiredTextLines = { "NyxFirstMeeting", "HadesFirstMeeting", "Flashback_Mother_01", "ZeusFirstPickUp", "PoseidonFirstPickUp" },
				RequiredMinCompletedRuns = 10,
				PlayOnce = true,
				UseText = "UseListenNPC",
				BlockDistanceTriggers = true,
				UseableOffSource = true,
				GiftableOffSource = true,
				TeleportToId = 370006,
				TeleportOffsetX = -360,
				TeleportOffsetY = 450,
				AngleTowardTargetId = 370006,
				-- I hate it when they fight.
				EndCue = "/VO/ZagreusHome_0484",
				EndWait = 0.5,
				{ Cue = "/VO/Hades_0092", Portrait = "Portrait_Hades_Default_01", PreLineWait = 0.35, Speaker = "NPC_Hades_01",
					Text = "...You are not to aid him in these matters, Nyx; his foolishness is to be scorned and reprimanded, not indulged. Do we have an understanding?" },
				{ Cue = "/VO/Nyx_0081",
					Text = "We have an understanding, Lord. I am committed to this realm, and to this House. And I remain, as ever, in your debt." },
				{ Cue = "/VO/Hades_0215", Portrait = "Portrait_Hades_Default_01", Speaker = "NPC_Hades_01",
					Text = "It is not necessary to remind me. Surely all those who once defied my brothers and myself would much prefer a post within my House over eternity within the lowest depths of Tartarus. Not that the darkness there would trouble you." },
			},
			NyxWithHades02 =
			{
				Partner = "NPC_Hades_01",
				RequiredTextLines = { "NyxWithHades02" },
				RequiredMinCompletedRuns = 20,
				PlayOnce = true,
				UseText = "UseListenNPC",
				BlockDistanceTriggers = true,
				UseableOffSource = true,
				GiftableOffSource = true,
				TeleportToId = 370006,
				TeleportOffsetX = -360,
				TeleportOffsetY = 450,
				AngleTowardTargetId = 370006,
				-- They're at it again... because of me.
				EndCue = "/VO/ZagreusHome_0485",
				EndWait = 0.5,
				{ Cue = "/VO/Hades_0093", Portrait = "Portrait_Hades_Default_01", PreLineWait = 0.35, Speaker = "NPC_Hades_01",
					Text = "...It is plain to me that you are helping him; in spite of my insistence you do not. What do you expect that I should do about this, Nyx? What would you do, in my position? Deception, in my very house and home...! Answer me." },
				{ Cue = "/VO/Nyx_0082",
					Text = "My relationship with him remains unchanged, my Lord. He has my full support, and always will. You must know this. He wishes now to leave. I shall make no attempt to stop him." },
				{ Cue = "/VO/Hades_0094", Portrait = "Portrait_Hades_Default_01", Speaker = "NPC_Hades_01",
					Text = "Tsch. What good is any one of you. He's not even your son; and yet you coddle him. You know as well as I that he cannot succeed. You fill his mind with harmful delusions. If that is what you want for him, then, please! Proceed at pace." },
			},
			NyxWithAchilles01 =
			{
				Partner = "NPC_Achilles_01",
				RequiredTextLines = { "NyxFirstMeeting", "AchillesFirstMeeting", "NyxGift01", "AchillesGift01" },
				RequiredMinCompletedRuns = 6,
				PlayOnce = true,
				UseText = "UseListenNPC",
				BlockDistanceTriggers = true,
				UseableOffSource = true,
				GiftableOffSource = true,
				TeleportToId = 370009,
				TeleportOffsetX = 200,
				TeleportOffsetY = 60,
				AngleTowardTargetId = 370009,
				-- My faith is prone to shakiness at times.
				EndCue = "/VO/ZagreusHome_0486",
				EndWait = 0.5,
				{ Cue = "/VO/Achilles_0078", Portrait = "Portrait_MaleGhost_Default_01", PreLineWait = 0.35, Speaker = "NPC_Achilles_01",
					Text = "...I've done the best I could, preparing him. Though, I am fearful it was not enough. No one ever has escaped this place." },
				{ Cue = "/VO/Nyx_0083",
					Text = "Your expertise has readied him, Achilles. Yet I sense it is your confidence in him which spurs him on. Do not lose faith in yourself now, lest soon he do the same." },
			},

			MegaeraWithNyx01 =
			{
				PlayOnce = true,
				UseableOffSource = true,
				Skip = true,
			},
			MegaeraWithNyx02 =
			{
				PlayOnce = true,
				UseableOffSource = true,
				Skip = true,
			},
			DusaWithNyx01 =
			{
				PlayOnce = true,
				UseableOffSource = true,
				GiftableOffSource = true,
				Skip = true,
			},
			DusaWithNyx02 =
			{
				PlayOnce = true,
				UseableOffSource = true,
				GiftableOffSource = true,
				Skip = true,
			},
		},

		RepeatableTextLineSets =
		{
			NyxChat01 =
			{
				UseableOffSource = true,
				{ Cue = "/VO/Nyx_0003",
					Text = "Darkness guide you, child." },
			},
			--[[
			NyxChat02 =
			{
				UseableOffSource = true,
				{ Cue = "/VO/Nyx_9999",
					Text = "Your true home may be elsewhere though you are always welcome here with me, dear child." },
			},
			]]--
			NyxChat03 =
			{
				UseableOffSource = true,
				{ Cue = "/VO/Nyx_0004",
					Text = "Take care of yourself, child." },
			},
			NyxChat04 =
			{
				UseableOffSource = true,
				{ Cue = "/VO/Nyx_0005",
					Text = "I shall be watching over you, and our House alike." },
			},
			NyxChat05 =
			{
				UseableOffSource = true,
				{ Cue = "/VO/Nyx_0006",
					Text = "Do not concern yourself about your father. I shall be watching him." },
			},
			NyxChat06 =
			{
				UseableOffSource = true,
				{ Cue = "/VO/Nyx_0007",
					Text = "Fear not for Cerberus. He is well taken care of in your absence, and well-fed." },
			},
			NyxChat07 =
			{
				UseableOffSource = true,
				{ Cue = "/VO/Nyx_0008",
					Text = "Go, fulfill your purpose, child." },
			},
			NyxChat08 =
			{
				UseableOffSource = true,
				{ Cue = "/VO/Nyx_0009",
					Text = "Your fate lies somewhere past these walls, child." },
			},
			NyxChat09 =
			{
				UseableOffSource = true,
				{ Cue = "/VO/Nyx_0010",
					Text = "You are always welcome in my company, child." },
			},
			NyxChat10 =
			{
				UseableOffSource = true,
				{ Cue = "/VO/Nyx_0011",
					Text = "Do not despair and hold to your resolve, child." },
			},
			NyxChat11 =
			{
				UseableOffSource = true,
				{ Cue = "/VO/Nyx_0012",
					Text = "Remember there are those who love you, child." },
			},
			NyxChat12 =
			{
				UseableOffSource = true,
				{ Cue = "/VO/Nyx_0013",
					Text = "Do not let circumstances rattle your resolve, child." },
			},
			NyxChat13 =
			{
				UseableOffSource = true,
				{ Cue = "/VO/Nyx_0014",
					Text = "Thank you for visiting me, child." },
			},
			NyxChat14 =
			{
				UseableOffSource = true,
				{ Cue = "/VO/Nyx_0015",
					Text = "Such brief exchanges gladden me, my child." },
			},
			NyxChat15 =
			{
				UseableOffSource = true,
				{ Cue = "/VO/Nyx_0016",
					Text = "Your father is the same as ever, child." },
			},
			NyxChat16 =
			{
				UseableOffSource = true,
				{ Cue = "/VO/Nyx_0017",
					Text = "Someday you shall achieve your heart's desire, child." },
			},
			NyxChat17 =
			{
				UseableOffSource = true,
				{ Cue = "/VO/Nyx_0018",
					Text = "The life the Fates apportioned to you lies ahead, my child." },
			},
			NyxChat18 =
			{
				UseableOffSource = true,
				{ Cue = "/VO/Nyx_0019",
					Text = "May you discover what you seek, my child." },
			},
			NyxChat19 =
			{
				UseableOffSource = true,
				{ Cue = "/VO/Nyx_0020",
					Text = "I shall keep you safe during your stay here, child." },
			},
			NyxChat20 =
			{
				UseableOffSource = true,
				{ Cue = "/VO/Nyx_0021",
					Text = "I am well, though thank you for your remembering me, child." },
			},
			NyxChat21 =
			{
				UseableOffSource = true,
				{ Cue = "/VO/Nyx_0022",
					Text = "I am filled with joy to see you whole, my child." },
			},
			-- relationship improved
			NyxChat22 =
			{
				UseableOffSource = true,
				RequiredTextLines = { "NyxGift03", },
				{ Cue = "/VO/Nyx_0023",
					Text = "Always am I grateful for your company, my child." },
			},
			NyxChat23 =
			{
				UseableOffSource = true,
				RequiredTextLines = { "NyxGift03", },
				{ Cue = "/VO/Nyx_0024",
					Text = "You are most generous to visit with me, child." },
			},
			NyxChat24 =
			{
				UseableOffSource = true,
				RequiredTextLines = { "NyxGift03", },
				{ Cue = "/VO/Nyx_0025",
					Text = "You look rather well on this occasion, child." },
			},
			NyxChat25 =
			{
				UseableOffSource = true,
				RequiredTextLines = { "NyxGift03", },
				{ Cue = "/VO/Nyx_0026",
					Text = "It pleases me having these brief exchanges, child." },
			},
			NyxChat26 =
			{
				UseableOffSource = true,
				RequiredTextLines = { "NyxGift03", },
				{ Cue = "/VO/Nyx_0027",
					Text = "My faith in you has never faltered, child." },
			},
		},

		GiftTextLineSets =
		{
			-- grants a gift
			NyxGift01 =
			{
				PlayOnce = true,
				{ Cue = "/VO/ZagreusHome_0118", Portrait = "Portrait_Zag_Default_01", Speaker = "CharProtag",
					PreLineAnim = "ZagreusTalkEmpathyStart", PreLineAnimTarget = "Hero",
					PostLineAnim = "ZagreusTalkEmpathy_Return", PostLineAnimTarget = "Hero",
					Text = "Um, Nyx? You've done so much for me, I, thought you might like this." },
				{ Cue = "/VO/Nyx_0049",
					Text = "A gift as beautiful as this requires reciprocity, dear child. I wished, regardless, to provide to you a token of my love." },
			},
			NyxGift02 =
			{
				PlayOnce = true,
				RequiredTextLines = { "NyxGift01", },
				{ Cue = "/VO/Nyx_0045",
					Text = "How can I possibly accept such generosity, my child? Surely others whom you know are more deserving of such offerings." },
				{ Cue = "/VO/ZagreusHome_0196", Portrait = "Portrait_Zag_Default_01", Speaker = "CharProtag",
					Text = "Nonsense, Nyx. I want you to have it. You've always cared for me. I can't ever repay you for that." },
			},
			NyxGift03 =
			{
				PlayOnce = true,
				RequiredTextLines = { "NyxGift02", },
				{ Cue = "/VO/Nyx_0046",
					Text = "Your kindness toward me is unnecessary, child. You know I have no expectation of such gifts, from you or anyone." },
				{ Cue = "/VO/ZagreusHome_0197", Portrait = "Portrait_Zag_Default_01", Speaker = "CharProtag",
					Text = "I think of you always, Nyx. You raised me as your own, and I am grateful for it." },
			},
			NyxGift04 =
			{
				PlayOnce = true,
				RequiredTextLines = { "NyxGift03", },
				{ Cue = "/VO/Nyx_0047",
					Text = "You honor me, my child; although I dread that I am not deserving of such generosity. There is no need to flatter me like this." },
				{ Cue = "/VO/ZagreusHome_0198", Portrait = "Portrait_Zag_Default_01", Speaker = "CharProtag",
					Text = "Be that as it may, Nyx! I would still like for you to have it, with my compliments." },
			},
			NyxGift05 =
			{
				PlayOnce = true,
				RequiredTextLines = { "NyxGift04", },
				-- It's nothing, Nyx. Really.
				EndCue = "/VO/ZagreusHome_0516",
				EndWait = 0.35,
				{ Cue = "/VO/Nyx_0048",
					Text = "No gift which you could bring me can exceed the value of our kinship, child. Though, it moves me to receive this offering." },
			},
		},

		MissingDistanceTrigger =
		{
			WithinDistance = 375,
			RequiredFalseFlags = { "InFlashback", },
			VoiceLines =
			{
				BreakIfPlayed = true,
				RandomRemaining = true,
				UsePlayerSource = true,
				SuccessiveChanceToPlayAll = 0.33,

				-- Nyx isn't around.
				{ Cue = "/VO/ZagreusHome_0450" },
				-- Nyx must be someplace else.
				{ Cue = "/VO/ZagreusHome_0451" },
				-- Wonder where Nyx went.
				{ Cue = "/VO/ZagreusHome_0452", RequiredMinCompletedRuns = 10 },
			},
		},

		GiftGivenVoiceLines =
		{
			BreakIfPlayed = true,
			PreLineWait = 1.0,
			PlayFromTarget = true,

			-- I'm very grateful, Nyx.
			{ Cue = "/VO/ZagreusHome_0312" },
		},
	},

	-- Hypnos, Id = 370024
	NPC_Hypnos_01 =
	{
		InheritFrom = { "NPC_Neutral", "NPC_Giftable" },

		UseText = "UseTalkToChildGhost",
		Portrait = "Portrait_ChildGhost_Default_01",
		AnimOffsetZ = 33,
		Groups = { "NPCs" },

		ActivateRequirements =
		{
			-- RequiredMinCompletedRuns = 9999,
			RequiredFalseFlags = { "KioskMode" },
		},

		InteractTextLineSets =
		{
			HypnosFirstMeeting =
			{
				PlayOnce = true,
				UseableOffSource = true,
				{ Cue = "/VO/Hypnos_0002",
					Text = "Welcome to the House of Hades, where... wait I know you, I guess that means you died out there, huh? Well don't be sad, though, pretty much everybody dies sometime!" },
				{ Cue = "/VO/ZagreusScratch_0013", Portrait = "Portrait_Zag_Default_01", Speaker = "CharProtag",
					Text = "Some of us more than others." },

				OnQueuedFunctionName = "CheckDistanceTriggerThread",
				OnQueuedFunctionArgs = PresetEventArgs.Sleeping,
				StatusAnimation = false,
			},
			HypnosMiscMeeting01 =
			{
				PlayOnce = true,
				UseableOffSource = true,
				RequiredTextLines = { "HypnosFirstMeeting", },
				-- Cheers.
				EndCue = "/VO/ZagreusHome_0495",
				EndWait = 0.35,
				{ Cue = "/VO/Hypnos_0003",
					Text = "Oh! Hi. I'd ask you how it went, but since you're here again, I guess I know already, huh. Oh well, just come on in." },

				OnQueuedFunctionName = "CheckDistanceTriggerThread",
				OnQueuedFunctionArgs = PresetEventArgs.SleepingRepeatable,
				StatusAnimation = false,
			},
			HypnosMiscMeeting02 =
			{
				PlayOnce = true,
				UseableOffSource = true,
				RequiredTextLines = { "HypnosMiscMeeting01", },
				RequiredMinCompletedRuns = 4,
				RequiredMaxDepth = 8,
				-- Indeed.
				EndCue = "/VO/ZagreusHome_0496",
				EndWait = 0.35,
				{ Cue = "/VO/Hypnos_0004",
					Text = "Ah, good, you're back already, huh. A few of us, we had a bet, about how long you'd take this time, and... anyway, be seeing you around!" },

				OnQueuedFunctionName = "CheckDistanceTriggerThread",
				OnQueuedFunctionArgs = PresetEventArgs.SleepingRepeatable,
				StatusAnimation = false,
			},
			HypnosMiscMeeting03 =
			{
				PlayOnce = true,
				UseableOffSource = true,
				RequiredTextLines = { "HypnosMiscMeeting02", },
				RequiredMinCompletedRuns = 4,
				-- He usually is.
				EndCue = "/VO/ZagreusHome_0497",
				EndWait = 0.35,
				{ Cue = "/VO/Hypnos_0005",
					Text = "Oh! Hi. Um, welcome home, again, go right ahead, I think your father's mad about something or other, though." },

				OnQueuedFunctionName = "CheckDistanceTriggerThread",
				OnQueuedFunctionArgs = PresetEventArgs.SleepingRepeatable,
				StatusAnimation = false,
			},
			HypnosMiscMeeting04 =
			{
				PlayOnce = true,
				UseableOffSource = true,
				RequiredMinCompletedRuns = 4,
				RequiredMaxCompletedRuns = 8,
				{ Cue = "/VO/Hypnos_0081",
					Text = "Wow, you've died at least five times so far, I think? Dying's good for the whole ecosystem down here, so, uh, thanks! You're helping make the Underworld a better place!" },
				{ Cue = "/VO/ZagreusHome_0236", Portrait = "Portrait_Zag_Default_01", Speaker = "CharProtag",
					Text = "Great! Just keep dying over and over and everything will be fine." },

				OnQueuedFunctionName = "CheckDistanceTriggerThread",
				OnQueuedFunctionArgs = PresetEventArgs.SleepingRepeatable,
				StatusAnimation = false,
			},
			HypnosMiscMeeting05 =
			{
				PlayOnce = true,
				UseableOffSource = true,
				RequiredTextLines = { "HypnosMiscMeeting02", },
				-- Well sign me in, then.
				EndCue = "/VO/ZagreusHome_0498",
				EndWait = 0.35,
				{ Cue = "/VO/Hypnos_0069",
					Text = "It's fun watching the Pool of Styx, you know? The ripples in the blood and everything! And, sometimes, somebody pops out of there, like you! House staff and guests of honor, no one else. I sign them in, and help make sure they have a pleasant stay!" },

				OnQueuedFunctionName = "CheckDistanceTriggerThread",
				OnQueuedFunctionArgs = PresetEventArgs.SleepingRepeatable,
				StatusAnimation = false,
			},
			HypnosMiscMeeting06 =
			{
				PlayOnce = true,
				UseableOffSource = true,
				RequiredTextLines = { "HypnosFirstMeeting", },
				RequiredRoomThisRun = "B_Intro",
				-- I guess so!
				EndCue = "/VO/ZagreusHome_0499",
				EndWait = 0.3,
				{ Cue = "/VO/Hypnos_0079",
					Text = "Ooh why you made it all the way to Asphodel that time, that's pretty neat! Still died and everything but not as quickly as you used to, so, that's progress, right?" },

				OnQueuedFunctionName = "CheckDistanceTriggerThread",
				OnQueuedFunctionArgs = PresetEventArgs.SleepingRepeatable,
				StatusAnimation = false,
			},

			HypnosMegDefeated01 =
			{
				Priority = true,
				PlayOnce = true,
				UseableOffSource = true,
				RequiredTextLines = { "HypnosFirstMeeting", },
				RequiredKillsThisRun = { "Harpy"},
				IsIdAlive = 390082,
				RequiredMinCompletedRuns = 1,
				-- Glad to keep things interesting.
				EndCue = "/VO/ZagreusHome_0500",
				EndWait = 0.4,
				{ Cue = "/VO/Hypnos_0083",
					Text = "It's usually pretty quiet, keeping watch over the Pool of Styx back there. But it's sure been busy lately! Why, somebody else came through just earlier! You should have seen the look on my face when it wasn't you!" },
			},

			HypnosAboutThanatos01 =
			{
				PlayOnce = true,
				UseableOffSource = true,
				RequiredTextLines = { "ThanatosFieldFirstMeeting", },
				{ Cue = "/VO/Hypnos_0082",
					Text = "Hey did you see, my brother, he's come back, he's here, somewhere I think! Good old Thanatos. He's so busy all the time he never talks to me! Kind of like your Dad with you I guess!" },
				OnQueuedFunctionName = "CheckDistanceTriggerThread",
				OnQueuedFunctionArgs = PresetEventArgs.SleepingRepeatable,
				StatusAnimation = false,
			},

			DusaWithHypnos01 =
			{
				PlayOnce = true,
				UseableOffSource = true,
				GiftableOffSource = true,
				Skip = true,
			},

			HypnosPostFlashback01 =
			{
				PlayOnce = true,
				UseableOffSource = true,
				RequiredTextLines = { "Flashback_Mother_01", },
				-- Nothing for me back there anyway.
				EndCue = "/VO/ZagreusHome_0233",
				EndWait = 0.4,
				{ Cue = "/VO/ZagreusHome_0232", Portrait = "Portrait_Zag_Default_01", Speaker = "CharProtag",
					Text = "Hey, Hypnos, what would it take for you to let me through the locked door down the hall?" },
				{ Cue = "/VO/Hypnos_0070",
					Text = "Oh, hahaha, that's a good one, you know I can't let you enter your Dad's private chambers anymore, since you betrayed his trust and tried to run away from home! Sorry, Master's orders!" },
				OnQueuedFunctionName = "CheckDistanceTriggerThread",
				OnQueuedFunctionArgs = PresetEventArgs.SleepingRepeatable,
				StatusAnimation = false,
			},

			HypnosConsolation01 =
			{
				Priority = true,
				PlayOnce = true,
				UseableOffSource = true,
				RequiredLastKilledByUnits = { "HeavyMelee", "HeavyMeleeElite", },
				RequiredTextLines = { "HypnosFirstMeeting", },
				-- I haven't, no!
				EndCue = "/VO/ZagreusHome_0383",
				EndWait = 0.3,
				{ Cue = "/VO/Hypnos_0071",
					Text = "Hoh, says here one of the Wretched Thugs got you, too bad! They're slow but they hit pretty hard I guess. Have you tried moving out of the way?" },
				OnQueuedFunctionName = "CheckDistanceTriggerThread",
				OnQueuedFunctionArgs = PresetEventArgs.SleepingRepeatable,
				StatusAnimation = false,
			},
			HypnosConsolation01_B =
			{
				Priority = true,
				PlayOnce = true,
				UseableOffSource = true,
				RequiredLastKilledByUnits = { "HeavyMelee", "HeavyMeleeElite", },
				RequiredTextLines = { "HypnosConsolation01", },
				-- Indeed.
				EndCue = "/VO/ZagreusHome_0496",
				EndWait = 0.3,
				{ Cue = "/VO/Hypnos_0102",
					Text = "According to my list here, why, you must've just got clobbered all the way back home by one of those Wretched Thugs again! The old moving-out-the-way trick didn't work, huh...?" },
				OnQueuedFunctionName = "CheckDistanceTriggerThread",
				OnQueuedFunctionArgs = PresetEventArgs.SleepingRepeatable,
				StatusAnimation = false,
			},
			HypnosConsolation02 =
			{
				Priority = true,
				PlayOnce = true,
				UseableOffSource = true,
				RequiredLastKilledByUnits = { "LightRanged", "LightRangedElite" },
				RequiredTextLines = { "HypnosFirstMeeting", },
				-- I haven't!
				EndCue = "/VO/ZagreusHome_0379",
				EndWait = 0.3,
				{ Cue = "/VO/Hypnos_0072",
					Text = "Looks like one of the Wretched Witches shot you dead last time, sorry to hear that, huh? Have you tried shooting them first?" },
				OnQueuedFunctionName = "CheckDistanceTriggerThread",
				OnQueuedFunctionArgs = PresetEventArgs.SleepingRepeatable,
				StatusAnimation = false,
			},
			HypnosConsolation03 =
			{
				Priority = true,
				PlayOnce = true,
				UseableOffSource = true,
				RequiredLastKilledByUnits = { "ThiefMineLayer" },
				RequiredTextLines = { "HypnosFirstMeeting", },
				-- I have not.
				EndCue = "/VO/ZagreusHome_0380",
				EndWait = 0.3,
				{ Cue = "/VO/Hypnos_0073",
					Text = "Aw looks like you died from one of those nasty booby traps left by a Wretched Thief, little guys who look like urns? Have you tried avoiding them maybe?" },
				OnQueuedFunctionName = "CheckDistanceTriggerThread",
				OnQueuedFunctionArgs = PresetEventArgs.SleepingRepeatable,
				StatusAnimation = false,
			},
			HypnosConsolation04 =
			{
				Priority = true,
				PlayOnce = true,
				UseableOffSource = true,
				RequiredLastKilledByUnits = { "Harpy", },
				RequiredTextLines = { "HypnosFirstMeeting", },
				-- Yeah I hope so too.
				EndCue = "/VO/ZagreusHome_0501",
				EndWait = 0.3,
				{ Cue = "/VO/Hypnos_0074",
					Text = "Ooh wow so Megaera herself got you last time, that must have been intense! She's fast, and strong, and beautiful, and... um... anyway, I hope the Fates are nicer to you next time!" },
				OnQueuedFunctionName = "CheckDistanceTriggerThread",
				OnQueuedFunctionArgs = PresetEventArgs.SleepingRepeatable,
				StatusAnimation = false,
			},
			HypnosConsolation05 =
			{
				Priority = true,
				PlayOnce = true,
				UseableOffSource = true,
				RequiredLastKilledByUnits = { "SpikeTrap", },
				RequiredTextLines = { "HypnosFirstMeeting", },
				-- OK!
				EndCue = "/VO/ZagreusHome_0385",
				EndWait = 0.3,
				{ Cue = "/VO/Hypnos_0075",
					Text = "So you got skewered by a Spike Trap out there, huh, well that's too bad! Have you tried not standing there, like, when the spikes come out?" },
				OnQueuedFunctionName = "CheckDistanceTriggerThread",
				OnQueuedFunctionArgs = PresetEventArgs.SleepingRepeatable,
				StatusAnimation = false,
			},
			HypnosConsolation06 =
			{
				Priority = true,
				PlayOnce = true,
				UseableOffSource = true,
				RequiredLastKilledByUnits = { "DartTrapEmitter", },
				RequiredTextLines = { "HypnosFirstMeeting", },
				-- I haven't!
				EndCue = "/VO/ZagreusHome_0379",
				EndWait = 0.3,
				{ Cue = "/VO/Hypnos_0076",
					Text = "Ooh looks like one of those Dart Traps killed you last time, bet that must have hurt! Have you tried getting behind something?" },
				OnQueuedFunctionName = "CheckDistanceTriggerThread",
				OnQueuedFunctionArgs = PresetEventArgs.SleepingRepeatable,
				StatusAnimation = false,
			},
			HypnosConsolation07 =
			{
				Priority = true,
				PlayOnce = true,
				UseableOffSource = true,
				RequiredLastKilledByUnits = { "BlastCubeFused", },
				RequiredTextLines = { "HypnosFirstMeeting", },
				-- Noted.
				EndCue = "/VO/ZagreusHome_0378",
				EndWait = 0.3,
				{ Cue = "/VO/Hypnos_0077",
					Text = "Ow looks like you got blasted to bits by an explosive urn last time! We keep some really nasty shades all bottled up in those, but if you so much as touch them, BOOM! Hah-ha." },
				OnQueuedFunctionName = "CheckDistanceTriggerThread",
				OnQueuedFunctionArgs = PresetEventArgs.SleepingRepeatable,
				StatusAnimation = false,
			},
			HypnosConsolation08 =
			{
				Priority = true,
				PlayOnce = true,
				UseableOffSource = true,
				RequiredLastKilledByUnits = { "BloodlessGrenadier", "BloodlessGrenadierElite", },
				RequiredTextLines = { "HypnosFirstMeeting", },
				-- OK!
				EndCue = "/VO/ZagreusHome_0385",
				EndWait = 0.3,
				{ Cue = "/VO/Hypnos_0096",
					Text = "Whoaaa, you got killed by one of those Bloodless Inferno Bomber skeleton type guys, nice! I always wondered what would happen if you just kind of stood around while all their bombs went off!" },
				OnQueuedFunctionName = "CheckDistanceTriggerThread",
				OnQueuedFunctionArgs = PresetEventArgs.SleepingRepeatable,
				StatusAnimation = false,
			},
			HypnosConsolation09 =
			{
				Priority = true,
				PlayOnce = true,
				UseableOffSource = true,
				RequiredLastKilledByUnits = { "HydraHeadImmortal", "HydraHeadMelee", "HydraHeadRanged", "HydraHeadSupport" },
				RequiredTextLines = { "HypnosFirstMeeting", },
				-- It was unpleasant yes.
				EndCue = "/VO/ZagreusHome_0502",
				EndWait = 0.3,
				{ Cue = "/VO/Hypnos_0080",
					Text = "Owie looks like the Bone Hydra of Asphodel just stomped you that time, huh... I hear each of its heads has its own nasty tricks, that must be tough!" },
				OnQueuedFunctionName = "CheckDistanceTriggerThread",
				OnQueuedFunctionArgs = PresetEventArgs.SleepingRepeatable,
				StatusAnimation = false,
			},
			HypnosConsolation10 =
			{
				Priority = true,
				PlayOnce = true,
				UseableOffSource = true,
				RequiredLastKilledByUnits = { "PunchingBagUnit", "PunchingBagUnitElite" },
				RequiredTextLines = { "HypnosFirstMeeting", },
				-- Right.
				EndCue = "/VO/ZagreusHome_0382",
				EndWait = 0.3,
				{ Cue = "/VO/Hypnos_0090",
					Text = "Daw, one of those Wretched Louts just killed you dead that time, those mean old slappy guys? Maybe try killing them beforehand, I don't know." },
				OnQueuedFunctionName = "CheckDistanceTriggerThread",
				OnQueuedFunctionArgs = PresetEventArgs.SleepingRepeatable,
				StatusAnimation = false,
			},
			HypnosConsolation10_B =
			{
				Priority = true,
				PlayOnce = true,
				UseableOffSource = true,
				RequiredLastKilledByUnits = { "PunchingBagUnit", "PunchingBagUnitElite" },
				RequiredTextLines = { "HypnosConsolation10", },
				-- You know, I haven't.
				EndCue = "/VO/ZagreusHome_0381",
				EndWait = 0.3,
				{ Cue = "/VO/Hypnos_0100",
					Text = "Ooh, says here a Wretched Lout slapped you to death again, that's a tough break! Have you tried talking it out or something, I don't know?" },
				OnQueuedFunctionName = "CheckDistanceTriggerThread",
				OnQueuedFunctionArgs = PresetEventArgs.SleepingRepeatable,
				StatusAnimation = false,
			},
			HypnosConsolation11 =
			{
				Priority = true,
				PlayOnce = true,
				UseableOffSource = true,
				RequiredLastKilledByUnits = { "Grenadier", },
				RequiredTextLines = { "HypnosFirstMeeting", },
				-- That's not a bad idea.
				EndCue = "/VO/ZagreusHome_0384",
				EndWait = 0.3,
				{ Cue = "/VO/Hypnos_0091",
					Text = "Hoh, says here that a Wretched Sorceress, why, she just _boom_! Blew you to bits! Might want to maybe not just stand there next time when she tosses you one of those bomby things." },
				OnQueuedFunctionName = "CheckDistanceTriggerThread",
				OnQueuedFunctionArgs = PresetEventArgs.SleepingRepeatable,
				StatusAnimation = false,
			},
			HypnosConsolation11 =
			{
				Priority = true,
				PlayOnce = true,
				UseableOffSource = true,
				RequiredLastKilledByUnits = { "HeavyRanged", },
				RequiredTextLines = { "HypnosFirstMeeting", },
				-- That's not a bad idea.
				EndCue = "/VO/ZagreusHome_0384",
				EndWait = 0.3,
				{ Cue = "/VO/Hypnos_0092",
					Text = "Hey you got turned to ashes by those floating Brimstone crystally type things! Next time one's turning you to charcoal with those beams of theirs, how about you step on over to the side?" },
				OnQueuedFunctionName = "CheckDistanceTriggerThread",
				OnQueuedFunctionArgs = PresetEventArgs.SleepingRepeatable,
				StatusAnimation = false,
			},
			HypnosConsolation12 =
			{
				Priority = true,
				PlayOnce = true,
				UseableOffSource = true,
				RequiredLastKilledByUnits = { "BloodlessArcher", "BloodlessArcherElite" },
				RequiredTextLines = { "HypnosFirstMeeting", },
				-- Brilliant.
				EndCue = "/VO/ZagreusHome_0377",
				EndWait = 0.3,
				{ Cue = "/VO/Hypnos_0093",
					Text = "So one of those big old Bloodless Snipers shot you dead, it says right here. Those guys are pretty accurate I guess! Now you be sure to not just stand there when they shoot at you, OK?" },
				OnQueuedFunctionName = "CheckDistanceTriggerThread",
				OnQueuedFunctionArgs = PresetEventArgs.SleepingRepeatable,
				StatusAnimation = false,
			},
			HypnosConsolation13 =
			{
				Priority = true,
				PlayOnce = true,
				UseableOffSource = true,
				RequiredLastKilledByUnits = { "BloodlessBlademaster", "BloodlessBlademasterElite" },
				RequiredTextLines = { "HypnosFirstMeeting", },
				-- Noted.
				EndCue = "/VO/ZagreusHome_0378",
				EndWait = 0.3,
				{ Cue = "/VO/Hypnos_0094",
					Text = "Why you got absolutely chopped to ribbons by a Bloodless Blademaster, didn't you, there? Next time they're slicing you to pieces, remember, that's you're signal to be someplace else instead!" },
				OnQueuedFunctionName = "CheckDistanceTriggerThread",
				OnQueuedFunctionArgs = PresetEventArgs.SleepingRepeatable,
				StatusAnimation = false,
			},
			HypnosConsolation14 =
			{
				Priority = true,
				PlayOnce = true,
				UseableOffSource = true,
				RequiredLastKilledByUnits = { "LavaTile", "LavaTileTriangle01", "LavaTileTriangle02" },
				RequiredTextLines = { "HypnosFirstMeeting", },
				-- Right.
				EndCue = "/VO/ZagreusHome_0382",
				EndWait = 0.3,
				{ Cue = "/VO/Hypnos_0088",
					Text = "Ooh, ow, so you got burned down to a crisp out there, standing in lava, right? I know you've got your burning feet and all, but standing in lava, why, I'm not so sure that's a good idea!" },
				OnQueuedFunctionName = "CheckDistanceTriggerThread",
				OnQueuedFunctionArgs = PresetEventArgs.SleepingRepeatable,
				StatusAnimation = false,
			},
			HypnosConsolation15 =
			{
				Priority = true,
				PlayOnce = true,
				UseableOffSource = true,
				RequiredLastKilledByUnits = { "LavaSplash" },
				RequiredTextLines = { "HypnosFirstMeeting", },
				-- You cool off.
				EndCue = "/VO/ZagreusHome_0503",
				EndWait = 0.3,
				{ Cue = "/VO/Hypnos_0089",
					Text = "Huh, so you walked straight into a burning lava spout, is that what got you this time? Bet if you waited long enough it'd cool off, instead of killing you!" },
				OnQueuedFunctionName = "CheckDistanceTriggerThread",
				OnQueuedFunctionArgs = PresetEventArgs.SleepingRepeatable,
				StatusAnimation = false,
			},
			HypnosConsolation16 =
			{
				Priority = true,
				PlayOnce = true,
				UseableOffSource = true,
				RequiredLastKilledByUnits = { "Swarmer", "SwarmerElite" },
				RequiredTextLines = { "HypnosFirstMeeting", },
				-- OK!
				EndCue = "/VO/ZagreusHome_0385",
				EndWait = 0.3,
				{ Cue = "/VO/Hypnos_0095",
					Text = "Hooh looks like one of those little Numbskulls took a big old bite right out of you back there, I guess they got you, huh! Maybe if you weren't quite so tasty, they'd leave you alone! And so would I!" },
				OnQueuedFunctionName = "CheckDistanceTriggerThread",
				OnQueuedFunctionArgs = PresetEventArgs.SleepingRepeatable,
				StatusAnimation = false,
			},
			HypnosConsolation16_B =
			{
				Priority = true,
				PlayOnce = true,
				UseableOffSource = true,
				RequiredLastKilledByUnits = { "Swarmer", "SwarmerElite" },
				RequiredTextLines = { "HypnosConsolation16", },
				-- Wonderful.
				EndCue = "/VO/ZagreusField_1062",
				EndWait = 0.3,
				{ Cue = "/VO/Hypnos_0101",
					Text = "Did you just get chomped by one those little Numbskulls, again?! Oh, that is definitely rough, I guess you must have done something to make the Fates real mad!" },
				OnQueuedFunctionName = "CheckDistanceTriggerThread",
				OnQueuedFunctionArgs = PresetEventArgs.SleepingRepeatable,
				StatusAnimation = false,
			},
			HypnosConsolation16 =
			{
				Priority = true,
				PlayOnce = true,
				UseableOffSource = true,
				RequiredLastKilledByUnits = { "BloodlessSelfDestruct", "BloodlessSelfDestructElite" },
				RequiredTextLines = { "HypnosFirstMeeting", },
				-- Um... thanks.
				EndCue = "/VO/ZagreusHome_0504",
				EndWait = 0.3,
				{ Cue = "/VO/Hypnos_0098",
					Text = "Oh hohoh, you got blown up by a Slam-Dancer, I can see it on your face! It also says it on my list, got everybody's cause of death right here. Some real morbid stuff from time to time! So anyway, take care!" },
				OnQueuedFunctionName = "CheckDistanceTriggerThread",
				OnQueuedFunctionArgs = PresetEventArgs.SleepingRepeatable,
				StatusAnimation = false,
			},
			HypnosConsolation17 =
			{
				Priority = true,
				PlayOnce = true,
				UseableOffSource = true,
				RequiredLastKilledByUnits = { "BloodlessNaked", "BloodlessNakedElite" },
				RequiredTextLines = { "HypnosFirstMeeting", },
				-- Right.
				EndCue = "/VO/ZagreusHome_0382",
				EndWait = 0.3,
				{ Cue = "/VO/Hypnos_0099",
					Text = "Why you look like someone who just got beaten silly by a dirty skeleton! Beaten well beyond the brink of death, I ought to say! And, sure enough, according to my list, you did! Those Bloodless sure are tough!" },
				OnQueuedFunctionName = "CheckDistanceTriggerThread",
				OnQueuedFunctionArgs = PresetEventArgs.SleepingRepeatable,
				StatusAnimation = false,
			},
		},

		RepeatableTextLineSets =
		{
			HypnosChat01 =
			{
				UseableOffSource = true,
				{ Cue = "/VO/Hypnos_0024",
					Text = "Welcome to the House of Hades! Glory in Death!" },

				OnQueuedFunctionName = "CheckDistanceTriggerThread",
				OnQueuedFunctionArgs = PresetEventArgs.SleepingRepeatable,
				StatusAnimation = false,
			},
			HypnosChat02 =
			{
				UseableOffSource = true,
				{ Cue = "/VO/Hypnos_0025",
					Text = "Welcome to the House of Hades, where death is our life!" },

				OnQueuedFunctionName = "CheckDistanceTriggerThread",
				OnQueuedFunctionArgs = PresetEventArgs.SleepingRepeatable,
				StatusAnimation = false,
			},
			HypnosChat03 =
			{
				UseableOffSource = true,
				{ Cue = "/VO/Hypnos_0026",
					Text = "Welcome to the House of Hades, where death is our business!" },

				OnQueuedFunctionName = "CheckDistanceTriggerThread",
				OnQueuedFunctionArgs = PresetEventArgs.SleepingRepeatable,
				StatusAnimation = false,
			},
			HypnosChat04 =
			{
				UseableOffSource = true,
				{ Cue = "/VO/Hypnos_0027",
					Text = "Welcome to the House of Hades, and thanks for dying!" },

				OnQueuedFunctionName = "CheckDistanceTriggerThread",
				OnQueuedFunctionArgs = PresetEventArgs.SleepingRepeatable,
				StatusAnimation = false,
			},
			HypnosChat05 =
			{
				UseableOffSource = true,
				{ Cue = "/VO/Hypnos_0028",
					Text = "Just keeping watch over the Pool of Styx, there, same as always!" },

				OnQueuedFunctionName = "CheckDistanceTriggerThread",
				OnQueuedFunctionArgs = PresetEventArgs.SleepingRepeatable,
				StatusAnimation = false,
			},
			HypnosChat06 =
			{
				UseableOffSource = true,
				{ Cue = "/VO/Hypnos_0029",
					Text = "They won't catch me sleeping on the job again!" },

				OnQueuedFunctionName = "CheckDistanceTriggerThread",
				OnQueuedFunctionArgs = PresetEventArgs.SleepingRepeatable,
				StatusAnimation = false,
			},
			HypnosChat07 =
			{
				UseableOffSource = true,
				{ Cue = "/VO/Hypnos_0030",
					Text = "Oh, hey, I didn't see you come in, um, welcome back!" },

				OnQueuedFunctionName = "CheckDistanceTriggerThread",
				OnQueuedFunctionArgs = PresetEventArgs.SleepingRepeatable,
				StatusAnimation = false,
			},
			HypnosChat08 =
			{
				UseableOffSource = true,
				{ Cue = "/VO/Hypnos_0031",
					Text = "Whoa, I guess you must have died out there again, huh." },

				OnQueuedFunctionName = "CheckDistanceTriggerThread",
				OnQueuedFunctionArgs = PresetEventArgs.SleepingRepeatable,
				StatusAnimation = false,
			},
			HypnosChat09 =
			{
				UseableOffSource = true,
				{ Cue = "/VO/Hypnos_0032",
					Text = "Oh, whoa, you're back already, that's too bad!" },

				OnQueuedFunctionName = "CheckDistanceTriggerThread",
				OnQueuedFunctionArgs = PresetEventArgs.SleepingRepeatable,
				StatusAnimation = false,
			},
			HypnosChat10 =
			{
				UseableOffSource = true,
				{ Cue = "/VO/Hypnos_0033",
					Text = "Oh, hi, um, you're welcome! Just, go right ahead, I guess!" },

				OnQueuedFunctionName = "CheckDistanceTriggerThread",
				OnQueuedFunctionArgs = PresetEventArgs.SleepingRepeatable,
				StatusAnimation = false,
			},
			HypnosChat11 =
			{
				UseableOffSource = true,
				{ Cue = "/VO/Hypnos_0034",
					Text = "Um, I was just resting my eyes... you won't tell anybody, right?" },

				OnQueuedFunctionName = "CheckDistanceTriggerThread",
				OnQueuedFunctionArgs = PresetEventArgs.SleepingRepeatable,
				StatusAnimation = false,
			},
			HypnosChat12 =
			{
				UseableOffSource = true,
				{ Cue = "/VO/Hypnos_0035",
					Text = "Well, you know what they say: There is no escape!" },

				OnQueuedFunctionName = "CheckDistanceTriggerThread",
				OnQueuedFunctionArgs = PresetEventArgs.SleepingRepeatable,
				StatusAnimation = false,
			},
			HypnosChat13 =
			{
				UseableOffSource = true,
				{ Cue = "/VO/Hypnos_0036",
					Text = "Hey you look like you could use some sleep!" },

				OnQueuedFunctionName = "CheckDistanceTriggerThread",
				OnQueuedFunctionArgs = PresetEventArgs.SleepingRepeatable,
				StatusAnimation = false,
			},
			HypnosChat14 =
			{
				UseableOffSource = true,
				{ Cue = "/VO/Hypnos_0037",
					Text = "Oh, it's you, just, come on in, you're on the list!" },

				OnQueuedFunctionName = "CheckDistanceTriggerThread",
				OnQueuedFunctionArgs = PresetEventArgs.SleepingRepeatable,
				StatusAnimation = false,
			},
			HypnosChat15 =
			{
				UseableOffSource = true,
				{ Cue = "/VO/Hypnos_0038",
					Text = "You're back, huh? That was pretty soon I guess!" },

				OnQueuedFunctionName = "CheckDistanceTriggerThread",
				OnQueuedFunctionArgs = PresetEventArgs.SleepingRepeatable,
				StatusAnimation = false,
			},
			HypnosChat16 =
			{
				UseableOffSource = true,
				{ Cue = "/VO/Hypnos_0039",
					Text = "You must be pretty used to dying like this huh." },

				OnQueuedFunctionName = "CheckDistanceTriggerThread",
				OnQueuedFunctionArgs = PresetEventArgs.SleepingRepeatable,
				StatusAnimation = false,
			},
			HypnosChat18 =
			{
				UseableOffSource = true,
				{ Cue = "/VO/Hypnos_0040",
					Text = "The Fates are pretty mean to keep on doing this to you!" },

				OnQueuedFunctionName = "CheckDistanceTriggerThread",
				OnQueuedFunctionArgs = PresetEventArgs.SleepingRepeatable,
				StatusAnimation = false,
			},
			-- relationship improved
			HypnosChat19 =
			{
				RequiredTextLines = { "HypnosGift06", },
				UseableOffSource = true,
				{ Cue = "/VO/Hypnos_0041",
					Text = "Thanks for dying, nice to see you here again!" },

				OnQueuedFunctionName = "CheckDistanceTriggerThread",
				OnQueuedFunctionArgs = PresetEventArgs.SleepingRepeatable,
				StatusAnimation = false,
			},
			HypnosChat20 =
			{
				RequiredTextLines = { "HypnosGift06", },
				UseableOffSource = true,
				{ Cue = "/VO/Hypnos_0042",
					Text = "Go right ahead, I'll get you all signed in!" },

				OnQueuedFunctionName = "CheckDistanceTriggerThread",
				OnQueuedFunctionArgs = PresetEventArgs.SleepingRepeatable,
				StatusAnimation = false,
			},
			HypnosChat21 =
			{
				RequiredTextLines = { "HypnosGift06", },
				UseableOffSource = true,
				{ Cue = "/VO/Hypnos_0043",
					Text = "Good thing you're basically immortal huh." },

				OnQueuedFunctionName = "CheckDistanceTriggerThread",
				OnQueuedFunctionArgs = PresetEventArgs.SleepingRepeatable,
				StatusAnimation = false,
			},
			HypnosChat22 =
			{
				RequiredTextLines = { "HypnosGift06", },
				UseableOffSource = true,
				{ Cue = "/VO/Hypnos_0044",
					Text = "Guess you're here to stay, hah-ha!" },

				OnQueuedFunctionName = "CheckDistanceTriggerThread",
				OnQueuedFunctionArgs = PresetEventArgs.SleepingRepeatable,
				StatusAnimation = false,
			},
			HypnosChat23 =
			{
				RequiredTextLines = { "HypnosGift06", },
				UseableOffSource = true,
				{ Cue = "/VO/Hypnos_0045",
					Text = "There's always next time, isn't there?" },

				OnQueuedFunctionName = "CheckDistanceTriggerThread",
				OnQueuedFunctionArgs = PresetEventArgs.SleepingRepeatable,
				StatusAnimation = false,
			},
		},

		GiftTextLineSets =
		{
			-- grants a gift
			HypnosGift01 =
			{
				PlayOnce = true,
				{ Cue = "/VO/ZagreusHome_0114", Portrait = "Portrait_Zag_Default_01", Speaker = "CharProtag",
					PreLineAnim = "ZagreusTalkDenialStart", PreLineAnimTarget = "Hero",
					PreLineAnim = "ZagreusTalkDenialReturnToIdle", PreLineAnimTarget = "Hero",
					Text = "Surprise, Hypnos! I got you this." },
				{ Cue = "/VO/Hypnos_0067",
					Text = "Whoa whoa whoa you can't bring that in here! Hah, just kidding, thanks! But wait, I'll trade you, look!" },
			},
			HypnosGift02 =
			{
				PlayOnce = true,
				RequiredTextLines = { "HypnosGift01", },
				{ Cue = "/VO/Hypnos_0062",
					Text = "Oh! Wow! Thanks! This is real nice of you, hah! I sure am glad you died out there just now!" },

				{ Cue = "/VO/ZagreusHome_0234", Portrait = "Portrait_Zag_Default_01", Speaker = "CharProtag",
					Text = "I'm glad I died, as well, Hypnos! I'm glad I died, as well." },
			},
			HypnosGift03 =
			{
				PlayOnce = true,
				RequiredTextLines = { "HypnosGift02", },
				{ Cue = "/VO/Hypnos_0063",
					Text = "Oh, neat, um, thanks!! It's not so bad that you keep coming back like this, is it? At least for me it isn't!" },

				{ Cue = "/VO/ZagreusHome_0235", Portrait = "Portrait_Zag_Default_01", Speaker = "CharProtag",
					Text = "I'm getting used to it. Though I don't think I'd feel particularly welcome anymore if not for you, Hypnos." },
			},
			HypnosGift04 =
			{
				PlayOnce = true,
				RequiredTextLines = { "HypnosGift03", },
				{ Cue = "/VO/Hypnos_0064",
					Text = "Whoaaa you must've really gotten pretty far out there if you could get me one of these, so, wow, and thanks for stopping by!" },
				{ Cue = "/VO/ZagreusHome_0517", Portrait = "Portrait_Zag_Default_01", Speaker = "CharProtag",
					Text = "You lighten up my numerous untimely deaths, Hypnos." },
			},
			HypnosGift05 =
			{
				PlayOnce = true,
				RequiredTextLines = { "HypnosGift04", },
				{ Cue = "/VO/Hypnos_0065",
					Text = "Hah, well this is like a dream come true, I mean, how come you're always being so darn nice to me? But anyway, um, thanks!" },
				{ Cue = "/VO/ZagreusHome_0518", Portrait = "Portrait_Zag_Default_01", Speaker = "CharProtag",
					Text = "Sure thing, Hypnos! Knock yourself out." },
			},
			HypnosGift06 =
			{
				RequiredTextLines = { "HypnosGift05", },
				PlayOnce = true,
				GiftableOffSource = true,
				{ Cue = "/VO/Hypnos_0066",
					Text = "Oh you are just the best, I bet you died on purpose just to get this back to me, didn't you! Didn't you?" },
				{ Cue = "/VO/ZagreusHome_0519", Portrait = "Portrait_Zag_Default_01", Speaker = "CharProtag",
					Text = "I have a secret, Hypnos. I've died on purpose every single time, just to see you." },
			},
		},

		MissingDistanceTrigger =
		{
			WithinDistance = 375,
			RequiredFalseFlags = { "InFlashback", },
			VoiceLines =
			{
				BreakIfPlayed = true,
				RandomRemaining = true,
				UsePlayerSource = true,
				SuccessiveChanceToPlayAll = 0.33,

				-- Hey where's Hypnos?
				{ Cue = "/VO/ZagreusHome_0441" },
				-- Hypnos must be on break.
				{ Cue = "/VO/ZagreusHome_0442" },
				-- What happened to Hypnos?
				{ Cue = "/VO/ZagreusHome_0443" },
			},
		},

		GiftGivenVoiceLines =
		{
			BreakIfPlayed = true,
			PreLineWait = 1.0,
			PlayFromTarget = true,

			-- Cheers, Hypnos!
			{ Cue = "/VO/ZagreusHome_0310" },
		},
	},

	-- Skelly [[obsolete in favor of TrainingMelee enemy]]
	NPC_Skelly_01 =
	{
		InheritFrom = { "NPC_Neutral", "NPC_Giftable" },

		UseText = "UseTalkToSkelly",
		Portrait = "Portrait_Skelly_Default_01",
		AnimOffsetZ = 30,
		Groups = { "NPCs" },

		ActivateRequirements =
		{
			RequiredMinCompletedRuns = 1,
		},

		InteractTextLineSets =
		{
			TestArgument =
			{
				PlayOnce = true,
				AngleTowardTarget = 390036,
				UseableOffSource = true,
			},
		},
	},

	-- Dusa, Id = 390080
	-- Dusa Alt Spawn Points: { 421080 [nw hall], 421078 [nw lounge], 421081 [w hall mid], 421079 [e lounge], 421082 [e hall near bedroom], }
	NPC_Dusa_01 =
	{
		InheritFrom = { "NPC_Neutral", "NPC_Giftable" },

		UseText = "UseTalkToDusa",
		Portrait = "Portrait_Dusa_Default_01",
		AnimOffsetZ = -70,
		UsePromptOffsetY = 30,
		Groups = { "NPCs" },

		ActivateRequirements =
		{
			RequiredMinCompletedRuns = 4,
		},

		InteractTextLineSets =
		{
			DusaFirstMeeting =
			{
				PlayOnce = true,
				RequiredFalseTextLines = { "DusaFirstMeeting_Alt", },
				UseableOffSource = true,
				GiftableOffSource = true,
				-- Thanks for all your hard work...!
				EndCue = "/VO/ZagreusHome_0241",
				EndWait = 0.5,
				{ Cue = "/VO/Dusa_0002", StartSound = "/SFX/DusaRattle",
					Text = "Oh! The prince himself, you, want to talk to me...? Me?! Oh, wow, oh wow!!", PreLineAnim = "NPCMedusaEmbarrassed", },
				{ Portrait = "Portrait_Zag_Serious_01", Speaker = "CharProtag", Cue = "/VO/ZagreusHome_0410",
					PreLineAnim = "ZagreusTalkDenialStart", PreLineAnimTarget = "Hero",
					PostLineAnim = "ZagreusTalkDenialReturnToIdle", PostLineAnimTarget = "Hero",
					Text = "I, uh, just wanted to say, the lounge looks wonderful, as good as new. Better! Hope it's not been too much trouble patching up." },
				{ Cue = "/VO/Dusa_0004", PostLineFunctionArgs = { Animation = "NPCMedusaHiding", }, PostLineFunctionName = "SetAnimationState",
					Text = "I, I, I, I, aahh, I have to clean the rafters, I--!" },
				OnQueuedFunctionName = "CheckDistanceTriggerThread",
				OnQueuedFunctionArgs = PresetEventArgs.Cleaning,
				StatusAnimation = false,
			},
			-- alt Dusa intro if you didn't engage with the closed lounge
			DusaFirstMeeting_Alt =
			{
				PlayOnce = true,
				RequiredFalseTextLines = { "DusaFirstMeeting", },
				UseableOffSource = true,
				GiftableOffSource = true,
				-- Thanks for all your hard work...!
				EndCue = "/VO/ZagreusHome_0241",
				EndWait = 0.5,
				{ Cue = "/VO/Dusa_0002", StartSound = "/SFX/DusaRattle",
					Text = "Oh! The prince himself, you, want to talk to me...? Me?! Oh, wow, oh wow!!", PreLineAnim = "NPCMedusaEmbarrassed", },
				{ Portrait = "Portrait_Zag_Serious_01", Speaker = "CharProtag", Cue = "/VO/ZagreusScratch_0015b",
					PreLineAnim = "ZagreusTalkDenialStart", PreLineAnimTarget = "Hero",
					PostLineAnim = "ZagreusTalkDenialReturnToIdle", PostLineAnimTarget = "Hero",
					Text = "I, uh, just wanted to say, don't bother picking up my room today. I'm headed out for awhile." },
				{ Cue = "/VO/Dusa_0004", PostLineFunctionArgs = { Animation = "NPCMedusaHiding", }, PostLineFunctionName = "SetAnimationState",
					Text = "I, I, I, I, aahh, I have to clean the rafters, I--!" },
				OnQueuedFunctionName = "CheckDistanceTriggerThread",
				OnQueuedFunctionArgs = PresetEventArgs.Cleaning,
				StatusAnimation = false,
			},
			DusaMiscMeeting01 =
			{
				PlayOnce = true,
				UseableOffSource = true,
				GiftableOffSource = true,
				-- [location: east lounge]
				TeleportToId = 421079,
				TeleportOffsetX = -10,
				TeleportOffsetY = -60,
				AngleTowardTargetId = 421079,
				RequiredAnyTextLines = { "DusaFirstMeeting", "DusaFirstMeeting_Alt" },
				-- Bye for now.
				EndCue = "/VO/ZagreusHome_0276",
				EndWait = 0.5,
				{ Cue = "/VO/Dusa_0003", PreLineAnim = "NPCMedusaEmbarrassed", PreLineWait = 0.35, PostLineFunctionArgs = { Animation = "NPCMedusaHiding", }, PostLineFunctionName = "SetAnimationState", StartSound = "/SFX/DusaRattle",
					Text = "Um, I, I, I, I'm sorry, I, I better get back to my cleaning...!" },
				OnQueuedFunctionName = "CheckDistanceTriggerThread",
				OnQueuedFunctionArgs = PresetEventArgs.Cleaning,
				StatusAnimation = false,

			},
			DusaMiscMeeting02 =
			{
				PlayOnce = true,
				UseableOffSource = true,
				GiftableOffSource = true,
				-- [location: near bedroom]
				TeleportToId = 421082,
				TeleportOffsetX = -20,
				TeleportOffsetY = 60,
				AngleTowardTargetId = 421082,
				RequiredTextLines = { "DusaMiscMeeting01" },
				-- And, there she goes again....
				EndCue = "/VO/ZagreusHome_0242",
				EndWait = 0.45,
				{ Cue = "/VO/Dusa_0069", PreLineAnim = "NPCMedusaEmbarrassed", PreLineWait = 0.35, PostLineFunctionArgs = { Animation = "NPCMedusaHiding", }, PostLineFunctionName = "SetAnimationState", StartSound = "/SFX/DusaRattle",
					Text = "I, ah, hope you're having a nice stay! Even though you don't want to live here anymore, Your Highness!" },
				OnQueuedFunctionName = "CheckDistanceTriggerThread",
				OnQueuedFunctionArgs = PresetEventArgs.Cleaning,
				StatusAnimation = false,
			},
			DusaMiscMeeting03 =
			{
				PlayOnce = true,
				UseableOffSource = true,
				GiftableOffSource = true,
				-- [location: west hall between doors]
				TeleportToId = 421081,
				TeleportOffsetX = 30,
				TeleportOffsetY = 80,
				AngleTowardTargetId = 421081,
				RequiredTextLines = { "DusaMiscMeeting02", },
				{ Cue = "/VO/Dusa_0068", PreLineAnim = "NPCMedusaEmbarrassed", PreLineWait = 0.35, StartSound = "/SFX/DusaRattle",
					Text = "Um, Prince, your Father, I, I think he's pretty steamed right now, about something, so, maybe you could stay away from him? Or I could tell him you're not here?" },
				{ Cue = "/VO/ZagreusHome_0245", Portrait = "Portrait_Zag_Default_01", Speaker = "CharProtag",
					Text = "That's quite all right, Dusa. I'm not afraid of him, and neither should you be. You're the best help he's ever found." },
				{ Cue = "/VO/Dusa_0017", PreLineAnim = "NPCMedusaEmbarrassed", PreLineWait = 0.35, PostLineFunctionArgs = { Animation = "NPCMedusaHiding", }, PostLineFunctionName = "SetAnimationState",
					Text = "Just, ah, just doing my job, here, Prince...!" },
				OnQueuedFunctionName = "CheckDistanceTriggerThread",
				OnQueuedFunctionArgs = PresetEventArgs.Cleaning,
				StatusAnimation = false,

			},
			DusaMiscMeeting04 =
			{
				RequiredTextLines = { "DusaMiscMeeting03", "DusaGift01" },
				PlayOnce = true,
				UseableOffSource = true,
				GiftableOffSource = true,
				-- [location: lounge northwest]
				TeleportToId = 421078,
				TeleportOffsetX = 30,
				TeleportOffsetY = 80,
				AngleTowardTargetId = 421078,
				-- Dusa...?
				EndCue = "/VO/ZagreusHome_0244",
				EndWait = 0.45,
				{ Cue = "/VO/Dusa_0066", PreLineAnim = "NPCMedusaEmbarrassed", PreLineWait = 0.35, StartSound = "/SFX/DusaRattle",
					Text = "Oh um so hi Prince, so, is there anything I can get you, or maybe tidy up some more, or, I just thought maybe you'd like something to drink? Sometime?" },
				{ Cue = "/VO/ZagreusHome_0243", Portrait = "Portrait_Zag_Default_01", Speaker = "CharProtag",
					Text = "Oh! A drink sometime sounds wonderful, Dusa, maybe tomorrow assuming I'm not getting out of here by then...?" },
				{ Cue = "/VO/Dusa_0067", PreLineAnim = "NPCMedusaEmbarrassed", PreLineWait = 0.35,
					PostLineFunctionArgs = { Animation = "NPCMedusaHiding", }, PostLineFunctionName = "SetAnimationState",
					Text = "Whaa, I mean, it's no big deal, I mean, forget I asked, or anything, I'm sorry, bye!" },
				OnQueuedFunctionName = "CheckDistanceTriggerThread",
				OnQueuedFunctionArgs = PresetEventArgs.Cleaning,
				StatusAnimation = false,
			},
			DusaMiscMeeting05 =
			{
				PlayOnce = true,
				UseableOffSource = true,
				GiftableOffSource = true,
				-- [location: west hall north corner]
				TeleportToId = 421080,
				TeleportOffsetX = 30,
				TeleportOffsetY = 80,
				AngleTowardTargetId = 421080,
				RequiredTextLines = { "DusaMiscMeeting04", },
				{ Cue = "/VO/Dusa_0064", PreLineAnim = "NPCMedusaEmbarrassed", PreLineWait = 0.35, StartSound = "/SFX/DusaRattle",
					Text = "Uhhh um I just, wanted to apologize, because, I think maybe I didn't act very appropriately last time you spoke to me? But I just really really like this job, and promise I will always do my very best, so, I just hope I'll have another chance?" },
				{ Cue = "/VO/ZagreusHome_0200", Portrait = "Portrait_Zag_Serious_01", Speaker = "CharProtag",
					PreLineAnim = "ZagreusTalkEmpathyStart", PreLineAnimTarget = "Hero",
					Text = "Dusa, please, there's no need to apologize! You've been doing a wonderful job, really!" },
				{ Cue = "/VO/Dusa_0065", PreLineAnim = "NPCMedusaEmbarrassed", PreLineWait = 0.35, PostLineFunctionArgs = { Animation = "NPCMedusaHiding", }, PostLineFunctionName = "SetAnimationState",
					Text = "I, what, you really mean it, Prince, I-- thank you, thanks so much!!" },
				OnQueuedFunctionName = "CheckDistanceTriggerThread",
				OnQueuedFunctionArgs = PresetEventArgs.Cleaning,
				StatusAnimation = false,
			},

			DusaDate01 =
			{
				-- cutaway scene
				PlayOnce = true,
				UseableOffSource = true,
				GiftableOffSource = true,
				-- [location: west hall north corner]
				TeleportToId = 421081,
				TeleportOffsetX = 30,
				TeleportOffsetY = 80,
				AngleTowardTargetId = 421081,
				RequiredTextLines = { "DusaMiscMeeting05", "DusaGift03" },
				-- Bye for now.
				EndCue = "/VO/ZagreusHome_0276",
				EndWait = 0.5,
				{ Cue = "/VO/ZagreusHome_0201", Portrait = "Portrait_Zag_Serious_01", Speaker = "CharProtag",
					PreLineAnim = "ZagreusTalkEmpathyStart", PreLineAnimTarget = "Hero",
					Text = "Um, Ms. Dusa, I wanted to, uh, cordially invite you to an outing in the lounge? Remember when you asked me about a drink?" },
				{ Cue = "/VO/Dusa_0043", PreLineAnim = "NPCMedusaEmbarrassed", PortraitExitWait = 0.35, StartSound = "/SFX/DusaRattle",
					Text = "{#DialogueItalicFormat}Aaah! {#PreviousFormat}Oh, oh, oh, really, what you mean, right now, you're... I... I guess I'm overdue to take a break..." },
				{ Cue = "/VO/Dusa_0044", FadeOutTime = 0.5, FullFadeTime = 0.1, TeleportToId = 391545, AngleTowardTargetId = 391469, TeleportHeroToId = 391469, AngleHeroTowardTargetId = 391545, FadeInTime = 0.5, PostLineAnim = "ZagreusTalkEmpathy_Return", PostLineAnimTarget = "Hero",
					Text = "...And, well, since I don't exactly fit the mold of your traditional gorgon, I mean, I have no body for example, I had trouble finding work! That is until Lord Hades took me in, and then, I met you, and, well, I just love this job!!" },
				{ Cue = "/VO/Dusa_0045", FadeOutTime = 0.5, FullFadeTime = 0.1, TeleportToId = 421081, AngleTowardTargetId = 421122, TeleportHeroToId = 421122, AngleHeroTowardTargetId = 421081, FadeInTime = 0.5, PreLineAnim = "NPCMedusaEmbarrassed", PreLineWait = 0.35, PostLineFunctionArgs = { Animation = "NPCMedusaHiding", }, PostLineFunctionName = "SetAnimationState",
					Text = "{#DialogueItalicFormat}<Sigh> {#PreviousFormat}I, I, I, thanks, Your Highness. Prince. Prince Zagreus!" },
				OnQueuedFunctionName = "CheckDistanceTriggerThread",
				OnQueuedFunctionArgs = PresetEventArgs.Cleaning,
				StatusAnimation = false,
			},

			DusaPostFlashback01 =
			{
				PlayOnce = true,
				UseableOffSource = true,
				GiftableOffSource = true,
				-- [location: near bedroom]
				TeleportToId = 421082,
				TeleportOffsetX = -20,
				TeleportOffsetY = 60,
				AngleTowardTargetId = 421082,
				RequiredAnyTextLines = { "DusaFirstMeeting", "DusaFirstMeeting_Alt" },
				RequiredTextLines = { "Flashback_Mother_01" },
				-- Um. Thanks.
				EndCue = "/VO/ZagreusHome_0504",
				EndWait = 0.5,
				{ Cue = "/VO/Dusa_0070", PreLineAnim = "NPCMedusaEmbarrassed", PreLineWait = 0.35, PostLineFunctionArgs = { Animation = "NPCMedusaHiding", }, PostLineFunctionName = "SetAnimationState", StartSound = "/SFX/DusaRattle",
					Text = "Oh, um, hi, Your Highness? I, just wanted you to know, that if you do get out, I, we are going to miss you. Around here. OK? So, bye...!" },
				OnQueuedFunctionName = "CheckDistanceTriggerThread",
				OnQueuedFunctionArgs = PresetEventArgs.Cleaning,
				StatusAnimation = false,
			},
			DusaWithHypnos01 =
			{
				Partner = "NPC_Hypnos_01",
				UseText = "UseListenNPC",
				BlockDistanceTriggers = true,
				PlayOnce = true,
				UseText = "UseListenNPC",
				BlockDistanceTriggers = true,
				UseableOffSource = true,
				GiftableOffSource = true,
				TeleportToId = 370024,
				TeleportOffsetX = 100,
				TeleportOffsetY = 60,
				AngleTowardTargetId = 370024,
				RequiredAnyTextLines = { "DusaFirstMeeting", "DusaFirstMeeting_Alt", },
				RequiredTextLines = { "HypnosFirstMeeting" },
				RequiredMinCompletedRuns = 5,
				-- Get on it, Hypnos.
				EndCue = "/VO/ZagreusHome_0487",
				EndWait = 0.6,
				{ Cue = "/VO/Dusa_0075", StartSound = "/SFX/DusaRattle",
					Text = "Um, Mister Hypnos, do you... maybe think that you could, you know, keep an eye on the procession line before Lord Hades, like you were supposed to...?" },
				{ Cue = "/VO/Hypnos_0085", Portrait = "Portrait_ChildGhost_Default_01", Speaker = "NPC_Hypnos_01",
					Text = "Oh! Um, that's no problem, I can definitely do that, I'll just add it to the list!" },
				{ Cue = "/VO/Dusa_0076", PostLineFunctionArgs = { Animation = "NPCMedusaHiding", }, PostLineFunctionName = "SetAnimationState",
					Text = "Um, good, then, glad we had a chance to chat, now, maybe get some sleep or something, you look pretty beat..." },
			},
			DusaWithNyx01 =
			{
				Partner = "NPC_Nyx_01",
				PlayOnce = true,
				RequiredMinCompletedRuns = 8,
				UseText = "UseListenNPC",
				BlockDistanceTriggers = true,
				UseableOffSource = true,
				GiftableOffSource = true,
				TeleportToId = 370010,
				TeleportOffsetX = -90,
				TeleportOffsetY = 120,
				AngleTowardTargetId = 370010,
				RequiredAnyTextLines = { "DusaFirstMeeting", "DusaFirstMeeting_Alt", },
				RequiredTextLines = { "NyxFirstMeeting", "DusaGift02" },
				-- Poor Dusa....
				EndCue = "/VO/ZagreusHome_0488",
				EndWait = 0.6,
				{ Cue = "/VO/Nyx_0080", PreLineWait = 0.35, Portrait = "Portrait_Nyx_Default_01", Speaker = "NPC_Nyx_01",
					Text = "...And after that, Dusa, you are to clean the rafters once again, and prune the gardens thoroughly. By then it should be time to tend the kitchens, and sweep the lounging area a second time..." },
				{ Cue = "/VO/Dusa_0030", PostLineFunctionArgs = { Animation = "NPCMedusaHiding", }, PostLineFunctionName = "SetAnimationState", StartSound = "/SFX/DusaRattle",
					Text = "Y, yes, right away!" },
			},
			DusaWithNyx02 =
			{
				Partner = "NPC_Nyx_01",
				PlayOnce = true,
				RequiredMinCompletedRuns = 12,
				UseText = "UseListenNPC",
				BlockDistanceTriggers = true,
				UseableOffSource = true,
				GiftableOffSource = true,
				TeleportToId = 370010,
				TeleportOffsetX = -90,
				TeleportOffsetY = 120,
				AngleTowardTargetId = 370010,
				RequiredTextLines = { "DusaWithNyx01", "DusaGift04" },
				-- Oh no...
				EndCue = "/VO/ZagreusHome_0489",
				EndWait = 0.6,
				{ Cue = "/VO/Nyx_0087", PreLineWait = 0.35, Portrait = "Portrait_Nyx_Default_01", Speaker = "NPC_Nyx_01",
					Text = "...Lastly, Dusa, you are not permitted to address the Prince, unless first spoken to. You are invisible to him. Now, are we understood?" },
				{ Cue = "/VO/Dusa_0074", PostLineFunctionArgs = { Animation = "NPCMedusaHiding", }, PostLineFunctionName = "SetAnimationState", StartSound = "/SFX/DusaRattle",
					Text = "Yes, Miss Nyx, we're understood, I mean... I understand. I, I'll be going, then." },
			},
			DusaWithMegaera01 =
			{
				Partner = "NPC_FurySister_01",
				PlayOnce = true,
				UseText = "UseListenNPC",
				BlockDistanceTriggers = true,
				UseableOffSource = true,
				GiftableOffSource = true,
				TeleportToId = 390082,
				TeleportOffsetX = -100,
				TeleportOffsetY = 50,
				AngleTowardTargetId = 390082,
				RequiredAnyTextLines = { "DusaFirstMeeting", "DusaFirstMeeting_Alt", },
				RequiredTextLines = { "MegaeraMeeting03", },
				-- Ladies night I guess. Or day? I don't know.
				EndCue = "/VO/ZagreusHome_0490",
				EndWait = 0.6,
				{ Cue = "/VO/MegaeraHome_0014", PreLineWait = 0.35, Portrait = "Portrait_FurySister01_Default_01", Speaker = "NPC_FurySister_01",
					Text = "...And then, all seven of those wretches tried cutting to the front of the procession line, can you believe the nerve? As though they'd get an audience that way." },
				{ Cue = "/VO/Dusa_0072", StartSound = "/SFX/DusaRattle",
					Text = "Ha, hahaha, what a bunch of dummies! What were they even thinking, cutting the line, I mean, in front of {#DialogueItalicFormat}you{#PreviousFormat}?" },
				{ Cue = "/VO/MegaeraHome_0015", PreLineWait = 0.35, Portrait = "Portrait_FurySister01_Default_01", Speaker = "NPC_FurySister_01",
					Text = "Let's just say, if they still have any complaints for our Lord Hades, they'll be waiting for a long, long time before they get the chance to bring them up." },
			},
			DusaWithMegaera02 =
			{
				Partner = "NPC_FurySister_01",
				PlayOnce = true,
				UseText = "UseListenNPC",
				BlockDistanceTriggers = true,
				UseableOffSource = true,
				GiftableOffSource = true,
				TeleportToId = 390082,
				TeleportOffsetX = -100,
				TeleportOffsetY = 50,
				AngleTowardTargetId = 390082,
				RequiredTextLines = { "DusaWithMegaera01", },
				-- They get along at least.
				EndCue = "/VO/ZagreusHome_0491",
				EndWait = 0.6,
				{ Cue = "/VO/MegaeraHome_0016", PreLineWait = 0.35, Portrait = "Portrait_FurySister01_Default_01", Speaker = "NPC_FurySister_01",
					Text = "...I swear you're right that one is such an idiot...! Though anyway, I'd best get back to work. Next round's on me, Dusa, and you take care." },
				{ Cue = "/VO/Dusa_0073", PostLineFunctionArgs = { Animation = "NPCMedusaHiding", }, PostLineFunctionName = "SetAnimationState", StartSound = "/SFX/DusaRattle",
					Text = "You take care, too, Miss Meg, thanks for the drink! Bye now...!" },
			},
		},

		RepeatableTextLineSets =
		{
			DusaChat01 =
			{
				-- [location: near bedroom]
				TeleportToId = 421082,
				TeleportOffsetX = -20,
				TeleportOffsetY = 60,
				AngleTowardTargetId = 421082,
				RequiredFalseTextLines = { "DusaGift06", },
				UseableOffSource = true,
				GiftableOffSource = true,
				{ Cue = "/VO/Dusa_0005", PostLineFunctionArgs = { Animation = "NPCMedusaHiding", }, PostLineFunctionName = "SetAnimationState", StartSound = "/SFX/DusaRattle",
					Text = "I, I, I, oh no, I, just forgot something, I have to go!" },
				OnQueuedFunctionName = "CheckDistanceTriggerThread",
				OnQueuedFunctionArgs = PresetEventArgs.Cleaning,
				StatusAnimation = false,
			},
			DusaChat02 =
			{
				-- [location: east lounge]
				TeleportToId = 421079,
				TeleportOffsetX = -10,
				TeleportOffsetY = -60,
				AngleTowardTargetId = 421079,
				RequiredFalseTextLines = { "DusaGift06", },
				UseableOffSource = true,
				GiftableOffSource = true,
				{ Cue = "/VO/Dusa_0006", PostLineFunctionArgs = { Animation = "NPCMedusaHiding", }, PostLineFunctionName = "SetAnimationState", StartSound = "/SFX/DusaRattle",
					Text = "Oh, um, Your Highness, I was just, making the rounds again!!" },
				OnQueuedFunctionName = "CheckDistanceTriggerThread",
				OnQueuedFunctionArgs = PresetEventArgs.Cleaning,
				StatusAnimation = false,
			},
			DusaChat03 =
			{
				RequiredFalseTextLines = { "DusaGift06", },
				UseableOffSource = true,
				GiftableOffSource = true,
				{ Cue = "/VO/Dusa_0007", PostLineFunctionArgs = { Animation = "NPCMedusaHiding", }, PostLineFunctionName = "SetAnimationState", StartSound = "/SFX/DusaRattle",
					Text = "Um, everything is spick and span like always, Your Highness!!" },
			},
			DusaChat04 =
			{
				-- [location: west hall north corner]
				TeleportToId = 421080,
				TeleportOffsetX = 30,
				TeleportOffsetY = 80,
				AngleTowardTargetId = 421080,
				RequiredFalseTextLines = { "DusaGift06", },
				UseableOffSource = true,
				GiftableOffSource = true,
				{ Cue = "/VO/Dusa_0008", PostLineFunctionArgs = { Animation = "NPCMedusaHiding", }, PostLineFunctionName = "SetAnimationState", StartSound = "/SFX/DusaRattle",
					Text = "Y-you'd tell me if I did anything wrong, wouldn't you, Prince?" },
			},
			DusaChat05 =
			{
				-- [location: east lounge]
				TeleportToId = 421079,
				TeleportOffsetX = -10,
				TeleportOffsetY = -60,
				AngleTowardTargetId = 421079,
				RequiredFalseTextLines = { "DusaGift06", },
				UseableOffSource = true,
				{ Cue = "/VO/Dusa_0009", StartSound = "/SFX/DusaRattle",
					Text = "...dusted the halls, dusted the library, dusted the sconces, dusted the doorknobs, dusted the chairs..." },
			},
			DusaChat06 =
			{
				-- [location: near bedroom]
				TeleportToId = 421082,
				TeleportOffsetX = -20,
				TeleportOffsetY = 60,
				AngleTowardTargetId = 421082,
				RequiredFalseTextLines = { "DusaGift06", },
				UseableOffSource = true,
				{ Cue = "/VO/Dusa_0010", StartSound = "/SFX/DusaRattle",
					Text = "...let's see, I cleaned the mantle, cleaned the rafters, cleaned the skulls, cleaned the bar-room..." },
			},
			DusaChat07 =
			{
				RequiredFalseTextLines = { "DusaGift06", },
				UseableOffSource = true,
				GiftableOffSource = true,
				{ Cue = "/VO/Dusa_0011", PostLineFunctionArgs = { Animation = "NPCMedusaHiding", }, PostLineFunctionName = "SetAnimationState",
					Text = "Oh, um, hi! Hello, Your Highness, nice to see you! Thanks!" },
			},
			DusaChat08 =
			{
				-- [location: lounge northwest]
				TeleportToId = 421078,
				TeleportOffsetX = 30,
				TeleportOffsetY = 80,
				AngleTowardTargetId = 421078,
				RequiredFalseTextLines = { "DusaGift06", },
				UseableOffSource = true,
				GiftableOffSource = true,
				{ Cue = "/VO/Dusa_0012", PostLineFunctionArgs = { Animation = "NPCMedusaHiding", }, PostLineFunctionName = "SetAnimationState", StartSound = "/SFX/DusaRattle",
					Text = "Working hard, Your Highness! Always working!" },
			},
			DusaChat08 =
			{
				RequiredFalseTextLines = { "DusaGift06", },
				UseableOffSource = true,
				{ Cue = "/VO/Dusa_0013",
					Text = "I'll make sure everything is taken care of!" },
			},
			DusaChat09 =
			{
				RequiredFalseTextLines = { "DusaGift06", },
				UseableOffSource = true,
				GiftableOffSource = true,
				{ Cue = "/VO/Dusa_0014", PostLineFunctionArgs = { Animation = "NPCMedusaHiding", }, PostLineFunctionName = "SetAnimationState", StartSound = "/SFX/DusaRattle",
					Text = "Oh, hahaha, thanks for talking to me, Prince, I have to go!" },
				OnQueuedFunctionName = "CheckDistanceTriggerThread",
				OnQueuedFunctionArgs = PresetEventArgs.Cleaning,
				StatusAnimation = false,
			},
			DusaChat10 =
			{
				-- [location: west hall north corner]
				TeleportToId = 421080,
				TeleportOffsetX = 30,
				TeleportOffsetY = 80,
				AngleTowardTargetId = 421080,
				RequiredFalseTextLines = { "DusaGift06", },
				UseableOffSource = true,
				{ Cue = "/VO/Dusa_0015", PostLineFunctionArgs = { Animation = "NPCMedusaHiding", }, PostLineFunctionName = "SetAnimationState", StartSound = "/SFX/DusaRattle",
					Text = "Hi Prince, I fed Cerberus already, all three heads!" },
			},
			DusaChat11 =
			{
				-- [location: west hall between doors]
				TeleportToId = 421081,
				TeleportOffsetX = 30,
				TeleportOffsetY = 80,
				AngleTowardTargetId = 421081,
				RequiredFalseTextLines = { "DusaGift06", },
				UseableOffSource = true,
				{ Cue = "/VO/Dusa_0016", StartSound = "/SFX/DusaRattle",
					Text = "Wha, hah-haha, oh, you startled me, Your Highness...!" },
				OnQueuedFunctionName = "CheckDistanceTriggerThread",
				OnQueuedFunctionArgs = PresetEventArgs.Cleaning,
				StatusAnimation = false,
			},
			DusaChat12 =
			{
				RequiredFalseTextLines = { "DusaGift06", },
				UseableOffSource = true,
				{ Cue = "/VO/Dusa_0017", StartSound = "/SFX/DusaRattle",
					Text = "Just, ah, just doing my job, here, Prince...!" },
			},
			DusaChat13 =
			{
				-- [location: lounge northwest]
				TeleportToId = 421078,
				TeleportOffsetX = 30,
				TeleportOffsetY = 80,
				AngleTowardTargetId = 421078,
				UseableOffSource = true,
				{ Cue = "/VO/Dusa_0018", StartSound = "/SFX/DusaRattle",
					Text = "I, I, I, I'm sorry that you died again out there, Your Highness...!" },
			},
			-- relationship improved
			DusaChat14 =
			{
				-- [location: east lounge]
				TeleportToId = 421079,
				TeleportOffsetX = -10,
				TeleportOffsetY = -60,
				AngleTowardTargetId = 421079,
				RequiredTextLines = { "DusaGift06", },
				UseableOffSource = true,
				{ Cue = "/VO/Dusa_0019", StartSound = "/SFX/DusaRattle",
					Text = "Oh, um, hi, is... everything all right, there, Prince?" },
			},
			DusaChat15 =
			{
				-- [location: near bedroom]
				TeleportToId = 421082,
				TeleportOffsetX = -20,
				TeleportOffsetY = 60,
				AngleTowardTargetId = 421082,
				RequiredTextLines = { "DusaGift06", },
				UseableOffSource = true,
				{ Cue = "/VO/Dusa_0020", StartSound = "/SFX/DusaRattle",
					Text = "Nothing gets dirty around here while I am on the job, Your Highness...!" },
			},
			DusaChat16 =
			{
				RequiredTextLines = { "DusaGift06", },
				UseableOffSource = true,
				{ Cue = "/VO/Dusa_0021", StartSound = "/SFX/DusaRattle",
					Text = "Don't worry, Prince, I'll keep an eye on things!" },
			},
			DusaChat17 =
			{
				-- [location: west hall between doors]
				TeleportToId = 421081,
				TeleportOffsetX = 30,
				TeleportOffsetY = 80,
				AngleTowardTargetId = 421081,
				RequiredTextLines = { "DusaGift06", },
				UseableOffSource = true,
				{ Cue = "/VO/Dusa_0022", StartSound = "/SFX/DusaRattle",
					Text = "You can count on me, Your Highness!" },
			},
			DusaChat18 =
			{
				-- [location: west hall north corner]
				TeleportToId = 421080,
				TeleportOffsetX = 30,
				TeleportOffsetY = 80,
				AngleTowardTargetId = 421080,
				RequiredTextLines = { "DusaGift06", },
				UseableOffSource = true,
				{ Cue = "/VO/Dusa_0023", StartSound = "/SFX/DusaRattle",
					Text = "Anything I can do for you right now, or, maybe later...?" },
			},
		},

		GiftTextLineSets =
		{
			-- grants a gift
			DusaGift01 =
			{
				PlayOnce = true,
				{ Cue = "/VO/ZagreusHome_0111", Portrait = "Portrait_Zag_Default_01", Speaker = "CharProtag",
					PreLineAnim = "ZagreusTalkEmpathyStart", PreLineAnimTarget = "Hero",
					PostLineAnim = "ZagreusTalkEmpathy_Return", PostLineAnimTarget = "Hero",
					Text = "Um, Ms. Dusa? I wanted you to have this, it's nothing really, just, for your hard work." },
				{ Cue = "/VO/Dusa_0046", PreLineAnim = "NPCMedusaEmbarrassed", PreLineWait = 0.35, StartSound = "/SFX/DusaRattle",
					Text = "P-Prince, I'm really grateful for this, really, and I thought, I, kind of got something for you...?" },
			},
			DusaGift02 =
			{
				PlayOnce = true,
				RequiredTextLines = { "DusaGift01", },
				{ Cue = "/VO/Dusa_0039", PreLineAnim = "NPCMedusaEmbarrassed", PreLineWait = 0.35, StartSound = "/SFX/DusaRattle",
					Text = "Wh-whaaaa, b-but, there must be some mistake, I, Prince, you're giving this to {#DialogueItalicFormat}me{#PreviousFormat}..?!" },
				{ Cue = "/VO/ZagreusHome_0386", Portrait = "Portrait_Zag_Default_01", Speaker = "CharProtag",
					Text = "I want you to know we all appreciate you, Dusa. Don't work yourself too hard on my account, OK...?" },
			},
			DusaGift03 =
			{
				PlayOnce = true,
				RequiredTextLines = { "DusaGift02", },
				{ Cue = "/VO/Dusa_0040", PreLineAnim = "NPCMedusaEmbarrassed", PreLineWait = 0.35, StartSound = "/SFX/DusaRattle",
					Text = "Ohh, oh, oh, oh my, Your Highness, are you... are you really sure you want me to have {#DialogueItalicFormat}this{#PreviousFormat}?" },
				{ Cue = "/VO/ZagreusHome_0387", Portrait = "Portrait_Zag_Default_01", Speaker = "CharProtag",
					Text = "I really am, Dusa. I hope you enjoy it." },
			},
			DusaGift04 =
			{
				PlayOnce = true,
				RequiredTextLines = { "DusaGift03", },
				{ Cue = "/VO/Dusa_0041", PreLineAnim = "NPCMedusaEmbarrassed", PreLineWait = 0.35, StartSound = "/SFX/DusaRattle",
					Text = "B-b-but, Prince, I, don't know what to say, I... are you joking around with me, maybe...?" },
				{ Cue = "/VO/ZagreusHome_0388", Portrait = "Portrait_Zag_Default_01", Speaker = "CharProtag",
					Text = "Oh I am deadly serious, Dusa, honest. It's for you." },
			},
			DusaGift05 =
			{
				PlayOnce = true,
				RequiredTextLines = { "DusaGift04", },
				{ Cue = "/VO/Dusa_0042", PreLineAnim = "NPCMedusaEmbarrassed", PreLineWait = 0.35, StartSound = "/SFX/DusaRattle",
					Text = "Oh no, no no no no, Your Highness, are you, really giving this to me?" },
				{ Cue = "/VO/ZagreusHome_0389", Portrait = "Portrait_Zag_Default_01", Speaker = "CharProtag",
					Text = "Yes, yes I am, Ms. Dusa, and I hope you enjoy it. Be seeing you, OK?" },
			},
		},

		MissingDistanceTrigger =
		{
			WithinDistance = 500,
			RequiredFalseFlags = { "InFlashback", },
			VoiceLines =
			{
				BreakIfPlayed = true,
				RandomRemaining = true,
				UsePlayerSource = true,
				SuccessiveChanceToPlayAll = 0.33,

				-- No sign of Dusa.
				{ Cue = "/VO/ZagreusHome_0447" },
				-- Dusa's probably cleaning the rafters.
				{ Cue = "/VO/ZagreusHome_0448" },
				-- Dusa's not here.
				{ Cue = "/VO/ZagreusHome_0449" },
			},
		},

		GiftGivenVoiceLines =
		{
			BreakIfPlayed = true,
			PreLineWait = 1.0,
			PlayFromTarget = true,

			-- Thanks, Ms. Dusa.
			{ Cue = "/VO/ZagreusHome_0316" },
		},
	},

	-- Charon
	NPC_Charon_01 =
	{
		InheritFrom = { "NPC_Neutral", "NPC_Giftable" },

		UseText = "UseTalkToCharon",
		Portrait = "Portrait_Charon_Default_01",
		Groups = { "NPCs" },
		RequiresRoomCleared = true,
		AnimOffsetZ = 100,
		IdActivateRequirements =
		{
			-- RoomOpening
			[410142] =
			{
				RequiredMinCompletedRuns = 1,
				RequiredAccumulatedMetaPoints = 320,
			},
		},

		InteractTextLineSets =
		{
			CharonFirstMeeting =
			{
				PlayOnce = true,
				UseableOffSource = true,
				RequiredPurchasedWorldItemCountMax = 0,
				RequiredFalseTextLines = { "CharonFirstMeeting_Alt" },
				{ Cue = "/VO/Charon_0003",
					Text = "Gguhhhhhh...." },

				{ Cue = "/VO/ZagreusField_0498", Portrait = "Portrait_Zag_Default_01", Speaker = "CharProtag",
					Text = "Why good to see you, Charon mate! Just minding my own business, taking in the sights, and, hey what's that you got, some sort of wares for sale? Then, I'll just have a look around." },
			},
			CharonFirstMeeting_Alt =
			{
				PlayOnce = true,
				UseableOffSource = true,
				RequiredPurchasedWorldItemCountMin = 1,
				RequiredFalseTextLines = { "CharonFirstMeeting" },
				{ Cue = "/VO/Charon_0003",
					Text = "Gguhhhhhh...." },

				{ Cue = "/VO/ZagreusField_0740", Portrait = "Portrait_Zag_Default_01", Speaker = "CharProtag",
					Text = "Why good to see you, Charon mate! Just minding my own business, taking in the sights, and, sure is awfully convenient to be running into you like this! I'd all this coin I wanted to get rid of." },
			},
			CharonNoFastTravel01 =
			{
				PlayOnce = true,
				RequiredMinCompletedRuns = 1,
				RequiredFalseRooms = { "RoomOpening" },
				RequiredAnyTextLines = { "CharonFirstMeeting", "CharonFirstMeeting_Alt" },
				UseableOffSource = true,
				-- I'll take that as a no.
				EndCue = "/VO/ZagreusField_0741",
				EndWait = 0.6,
				{ Cue = "/VO/ZagreusField_0138", Portrait = "Portrait_Zag_Default_01", Speaker = "CharProtag",
					Text = "Erm, Charon, mate...? I don't suppose you've given any further thought to my proposal to, just, you know... ferry me up to the surface? Seeing as it's not out of your way." },
				{ Cue = "/VO/Charon_0002",
					Text = "Rhhuuuuggggghhhhhh...." },
			},
			CharonShopMeeting01 =
			{
				PlayOnce = true,
				RequiredMinCompletedRuns = 1,
				RequiredFalseRooms = { "RoomOpening" },
				RequiredAnyTextLines = { "CharonFirstMeeting", "CharonFirstMeeting_Alt" },
				UseableOffSource = true,
				{ Cue = "/VO/ZagreusField_0499", Portrait = "Portrait_Zag_Default_01", Speaker = "CharProtag",
					Text = "Got to say, you are a sight for sore eyes, there, Charon! So, uh... looks like you're selling, is that it? You come to help me out?" },
				{ Cue = "/VO/Charon_0003",
					Text = "Uunngggghhhh...." },
			},
			CharonShopMeeting02 =
			{
				PlayOnce = true,
				RequiredMinCompletedRuns = 1,
				RequiredFalseRooms = { "RoomOpening" },
				RequiredAnyTextLines = { "CharonFirstMeeting", "CharonFirstMeeting_Alt" },
				UseableOffSource = true,
				{ Cue = "/VO/ZagreusField_0500", Portrait = "Portrait_Zag_Default_01", Speaker = "CharProtag",
					Text = "Hey good to see you out here, mate, and looks as though you've got some fine wares up for sale, don't you!" },
				{ Cue = "/VO/Charon_0004",
					Text = "Urrrnngghhhhh...." },
			},
			CharonShopMeeting03 =
			{
				PlayOnce = true,
				RequiredMinCompletedRuns = 1,
				RequiredFalseRooms = { "RoomOpening" },
				RequiredAnyTextLines = { "CharonFirstMeeting", "CharonFirstMeeting_Alt" },
				UseableOffSource = true,
				{ Cue = "/VO/Charon_0005",
					Text = "Haaahhhhhhhhh...." },
				{ Cue = "/VO/ZagreusField_0501", Portrait = "Portrait_Zag_Default_01", Speaker = "CharProtag",
					Text = "Fine day to you as well, there, mate! Now let's have a look at your supply, shall we?" },
			},
			CharonShopMeeting04 =
			{
				PlayOnce = true,
				RequiredMinCompletedRuns = 1,
				RequiredRoomThisRun = "B_Intro",
				RequiredAnyTextLines = { "CharonFirstMeeting", "CharonFirstMeeting_Alt" },
				UseableOffSource = true,
				-- I'll just have a look around.
				EndCue = "/VO/ZagreusField_0752",
				EndWait = 0.5,
				{ Cue = "/VO/ZagreusField_0742", Portrait = "Portrait_Zag_Default_01", Speaker = "CharProtag",
					Text = "You must have a lot of stops around these parts, don't you, Charon mate. Most of the dead are here in Asphodel, correct?" },
				{ Cue = "/VO/Charon_0018",
					Text = "Nnnnrrrrrhhh...." },
			},
			CharonShopMeeting04 =
			{
				PlayOnce = true,
				RequiredRoomThisRun = "B_Intro",
				RequiredAnyTextLines = { "CharonFirstMeeting", "CharonFirstMeeting_Alt" },
				UseableOffSource = true,
				-- Couldn't agree more, mate.
				EndCue = "/VO/ZagreusField_0750",
				EndWait = 0.5,
				{ Cue = "/VO/ZagreusField_0744", Portrait = "Portrait_Zag_Default_01", Speaker = "CharProtag",
					Text = "Hey, Charon, I am in Asphodel now, aren't I? I'd always heard this was some flower-covered meadow type of place, not such a... terrifying hellscape." },
				{ Cue = "/VO/Charon_0006",
					Text = "Hhhhaaaaaaahhh...." },
			},
			CharonPreBossMeeting01 =
			{
				PlayOnce = true,
				RequiredRoom = "A_PreBoss01",
				RequiredAnyTextLines = { "CharonFirstMeeting", "CharonFirstMeeting_Alt" },
				UseableOffSource = true,
				-- Great.
				EndCue = "/VO/ZagreusField_0747",
				EndWait = 0.5,
				{ Cue = "/VO/ZagreusField_0746", Portrait = "Portrait_Zag_Default_01", Speaker = "CharProtag",
					Text = "Hey, Charon, if there happens to be something really horrible awaiting me beyond that door there, then... give me a sign, won't you?" },
				{ Cue = "/VO/Charon_0007",
					Text = "Hhshaaaaaaahhh...." },
			},
			CharonPreBossMeeting02 =
			{
				PlayOnce = true,
				RequiredRoom = "B_PreBoss01",
				RequiredAnyTextLines = { "CharonFirstMeeting", "CharonFirstMeeting_Alt" },
				UseableOffSource = true,
				-- That bad, huh.
				EndCue = "/VO/ZagreusField_0749",
				EndWait = 0.5,
				{ Cue = "/VO/ZagreusField_0748", Portrait = "Portrait_Zag_Default_01", Speaker = "CharProtag",
					Text = "Care to provide me any insights as to just what sort of hideous monstrosity awaits me over on the next infernal island, Charon mate?" },
				{ Cue = "/VO/Charon_0014",
					Text = "Heeehhhhhhh...." },
			},
		},

		RepeatableTextLineSets =
		{
			CharonChat01 =
			{
				UseableOffSource = true,
				{ Cue = "/VO/Charon_0010",
					Text = "Haaahhhhh...." },
			},
			CharonChat02 =
			{
				-- Hello to you as well, mate!
				EndCue = "/VO/ZagreusField_0751",
				EndWait = 0.4,
				UseableOffSource = true,
				{ Cue = "/VO/Charon_0011",
					Text = "Mmmrrrrnnn...." },
			},
			CharonChat03 =
			{
				UseableOffSource = true,
				{ Cue = "/VO/Charon_0012",
					Text = "Hrrnmmmm...." },
			},
			CharonChat04 =
			{
				-- Fine day or night to you as well, Charon.
				EndCue = "/VO/ZagreusField_0753",
				EndWait = 0.3,
				UseableOffSource = true,
				{ Cue = "/VO/Charon_0013",
					Text = "Khhhrrrrr...." },
			},
			CharonChat05 =
			{
				UseableOffSource = true,
				{ Cue = "/VO/Charon_0014",
					Text = "Heeehhhhhhh...." },
			},
			CharonChat06 =
			{
				UseableOffSource = true,
				{ Cue = "/VO/Charon_0015",
					Text = "Hhrrrrnneehhhh...." },
			},
			CharonChat07 =
			{
				-- Couldn't have said it better myself.
				EndCue = "/VO/ZagreusField_0756",
				EndWait = 0.3,
				UseableOffSource = true,
				{ Cue = "/VO/Charon_0016",
					Text = "Urrrrrrgggghhh..." },
			},
			CharonChat08 =
			{
				-- Oh I'm just fine thank you for asking, mate.
				EndCue = "/VO/ZagreusField_0757",
				EndWait = 0.3,
				UseableOffSource = true,
				{ Cue = "/VO/Charon_0017",
					Text = "Hrrrnnnhh...." },
			},
			CharonChat09 =
			{
				-- It's good to see you too, mate.
				EndCue = "/VO/ZagreusField_0758",
				EndWait = 0.3,
				UseableOffSource = true,
				{ Cue = "/VO/Charon_0018",
					Text = "Nnnnrrrrrhhh...." },
			},
			CharonChat10 =
			{
				-- Always a pleasure, Charon.
				EndCue = "/VO/ZagreusField_0759",
				EndWait = 0.3,
				UseableOffSource = true,
				{ Cue = "/VO/Charon_0019",
					Text = "Hnnnggghhhh...." },
			},
		},

		GiftTextLineSets =
		{
			-- grants a gift
			CharonGift01 =
			{
				PlayOnce = true,
				{ Cue = "/VO/ZagreusHome_0287", Portrait = "Portrait_Zag_Default_01", Speaker = "CharProtag",
					Text = "Charon, you've been such a reassuring sight, I thought I'd offer you a token of my gratitude." },
				{ Cue = "/VO/Charon_0025",
					Text = "Hrrr hhrooooh hnnnn...." },
				{ Cue = "/VO/ZagreusHome_0288", Portrait = "Portrait_Zag_Default_01", Speaker = "CharProtag",
					Text = "Wait, you don't have to give me something in return, it was a gift! Though, you're insisting, aren't you." },
			},
			CharonGift02 =
			{
				PlayOnce = true,
				RequiredTextLines = { "CharonGift01", },
				{ Cue = "/VO/Charon_0020",
					Text = "Hohhhh...." },
				{ Cue = "/VO/ZagreusField_0502", Portrait = "Portrait_Zag_Default_01", Speaker = "CharProtag",
					Text = "Glad you like it, mate. Thank you for helping me out with your supply. Even if you fleece me with those prices!" },
			},
			CharonGift03 =
			{
				PlayOnce = true,
				RequiredTextLines = { "CharonGift02", },
				{ Cue = "/VO/Charon_0021",
					Text = "Hrrrnnnn...?" },
				{ Cue = "/VO/ZagreusField_0503", Portrait = "Portrait_Zag_Default_01", Speaker = "CharProtag",
					Text = "You enjoy that, mate! And, when it comes time to reconsider your price structure, hope you think of me!" },
			},
			CharonGift04 =
			{
				PlayOnce = true,
				RequiredTextLines = { "CharonGift03", },
				{ Cue = "/VO/Charon_0022",
					Text = "Hrrrn, hhmmm hmmmm...." },
				{ Cue = "/VO/ZagreusField_0504", Portrait = "Portrait_Zag_Default_01", Speaker = "CharProtag",
					Text = "Enjoy it, Charon mate, and don't go thinking I'm just being kind to get you to lower your prices for me. That would be unconscionable!" },
			},
			CharonGift05 =
			{
				PlayOnce = true,
				RequiredTextLines = { "CharonGift04", },
				{ Cue = "/VO/Charon_0023",
					Text = "Hrrooooohhh...." },
				{ Cue = "/VO/ZagreusHome_0520", Portrait = "Portrait_Zag_Default_01", Speaker = "CharProtag",
					Text = "You know, I thought you'd say that, Charon mate, but I insist you take it and enjoy, all right?" },
			},
			CharonGift06 =
			{
				PlayOnce = true,
				RequiredTextLines = { "CharonGift05", },
				{ Cue = "/VO/Charon_0024",
					Text = "Haarrrrrhhh..." },
				{ Cue = "/VO/ZagreusHome_0521", Portrait = "Portrait_Zag_Default_01", Speaker = "CharProtag",
					Text = "I'm pleased to have you as a friend as well, Charon. The pleasure's mine." },
			},
		},

		GiftGivenVoiceLines =
		{
			BreakIfPlayed = true,
			PreLineWait = 1.0,
			PlayFromTarget = true,

			-- I don't know what to say, mate.
			{ Cue = "/VO/ZagreusHome_0319" },
		},

		RepulseOnNearbyInvulnerableHit = 250,
		OnHitVoiceLines =
		{
			RandomRemaining = true,
			BreakIfPlayed = true,
			PreLineWait = 0.25,
			PlayFromTarget = true,
			CooldownTime = 7,

			-- Harrhh...!
			{ Cue = "/VO/Charon_0028" },
			-- Hrraahh...!
			{ Cue = "/VO/Charon_0029" },
			-- Hrrrr...!
			{ Cue = "/VO/Charon_0030" },
			-- Nrrrrhhh...!
			{ Cue = "/VO/Charon_0031" },
			-- Hmmmm....!
			{ Cue = "/VO/Charon_0032" },
			-- Guuhhhh...
			{ Cue = "/VO/Charon_0033" },
			-- Heehhhh...
			{ Cue = "/VO/Charon_0034" },
			-- Mrrrrnnn....
			{ Cue = "/VO/Charon_0035" },
		},
	},

	-- Orpheus, Id = 390000
	NPC_Orpheus_01 =
	{
		InheritFrom = { "NPC_Neutral", "NPC_Giftable" },

		UseText = "UseTalkToMusician",
		Portrait = "Portrait_Musician_Default_01",
		AnimOffsetZ = 43,
		SingingAnimation = "OrpheusPlaying",
		Groups = { "NPCs" },

		ActivateRequirements =
		{
			RequiredMinCompletedRuns = 15,
		},

		InteractTextLineSets =
		{
			OrpheusWithHades01 =
			{
				Priority = true,
				Partner = "NPC_Hades_01",
				RequiredMinCompletedRuns = 15,
				PlayOnce = true,
				UseText = "UseListenNPC",
				BlockDistanceTriggers = true,
				UseableOffSource = true,
				GiftableOffSource = true,
				TeleportToId = 370006,
				TeleportOffsetX = -380,
				TeleportOffsetY = 260,
				AngleTowardTargetId = 421162,
				-- He's in trouble.
				EndCue = "/VO/ZagreusHome_0553",
				EndWait = 0.6,
				{ Cue = "/VO/Orpheus_0096", PreLineWait = 0.3,
					Text = "...You called upon your humble court musician, as I understand, Lord Hades sir? Referring to myself of course?" },
				{ Cue = "/VO/Hades_0281", Portrait = "Portrait_Hades_Default_01", PreLineWait = 0.35, Speaker = "NPC_Hades_01",
					Text = "Well, Orpheus... if you're quite finished with your little stint within the depths of Tartarus, I'd like to ask again: Play us a song, already. Or else next time I'll not be quite so charitable with your punishment." },
				{ Cue = "/VO/Orpheus_0097",
					Text = "Oh, that. I must apologize, again, Lord Hades sir. For I'm afraid that I've no wish to sing as yet. In spite of your persuasiveness even. And, that, um, is my final word upon the subject. At this time." },
				{ Cue = "/VO/Hades_0282", Portrait = "Portrait_Hades_Default_01", Speaker = "NPC_Hades_01",
					Text = "Is that so...? Why, then, I'll go ahead and wait. I've all the patience in the world." },
			},

			OrpheusFirstMeeting =
			{
				PlayOnce = true,
				UseableOffSource = true,
				{ Cue = "/VO/Orpheus_0002",
					PreLineAnim = "ZagreusTalkEmpathyStart", PreLineAnimTarget = "Hero",
					PostLineAnim = "ZagreusTalkEmpathy_Return", PostLineAnimTarget = "Hero",
					PauseAmbientMusicVocals = true,
					Text = "Sorry things've not been going quite so nicely for you, Zagreus. But if you've come to ask me for a song, why, I'm afraid I must stand firm about my answer." },
				{  Cue = "/VO/ZagreusHome_0413", Portrait = "Portrait_Zag_Serious_01", Speaker = "CharProtag",
					ResumeAmbientMusicVocals = true,
					Text = "Orpheus, you're back! I guess you've heard the latest with me, then. But I'm all right, just, might be gone a while, sorting some things out. So take care, and don't worry, mate. Father can't make you sing if you don't want to." },
				-- OnQueuedFunctionName = "MusicianMusic",
				-- OnQueuedFunctionArgs = PresetEventArgs.Singing,
			},
			OrpheusMiscMeeting01 =
			{
				PlayOnce = true,
				UseableOffSource = true,
				RequiredTextLines = { "OrpheusFirstMeeting" },
				{ Cue = "/VO/Orpheus_0066",
					PreLineAnim = "ZagreusTalkEmpathyStart", PreLineAnimTarget = "Hero",
					PostLineAnim = "ZagreusTalkEmpathy_Return", PostLineAnimTarget = "Hero",
					Text = "Oh hello Zagreus, I was just wondering if you had ever heard of any other court musicians who had lost the will to sing? Your father's asked me to explain myself and honestly it has been rather difficult." },
				{  Cue = "/VO/ZagreusHome_0414", Portrait = "Portrait_Zag_Serious_01", Speaker = "CharProtag",
					Text = "If it's any consolation, mate, I'm certain every single undead court musician serving in the throne room of the God of Death has been through everything you're going through." },
			},
			OrpheusMiscMeeting02 =
			{
				PlayOnce = true,
				UseableOffSource = true,
				RequiredTextLines = { "OrpheusFirstMeeting" },
				{ Cue = "/VO/Orpheus_0067",
					PreLineAnim = "ZagreusTalkEmpathyStart", PreLineAnimTarget = "Hero",
					PostLineAnim = "ZagreusTalkEmpathy_Return", PostLineAnimTarget = "Hero",
					Text = "It's awfully quiet here, you know, when you're out and about? Makes me a bit self-conscious, truth be told, seeing as ostensibly I'm the musician of this court." },
			},
			OrpheusMiscMeeting03 =
			{
				PlayOnce = true,
				UseableOffSource = true,
				RequiredTextLines = { "OrpheusFirstMeeting" },
				{ Cue = "/VO/Orpheus_0068",
					Text = "Oh hello Zagreus, you look a little down, and so, I was just wondering, would you perchance fancy a song right now?" },
				{
					Text = "{#DialogueItalicFormat}Orpheus wishes to know your choice of music.",
					Choices =
					{
						{
							ChoiceText = "The Ballad of Eurydice",
							{ Cue = "/VO/Orpheus_0069",
								Text = "Oh, fancy that one do you. Alas, I've not the heart to sing it anymore. I'm glad you like it though." },
						},
						{
							ChoiceText = "The Dirge of Hades",
							{ Cue = "/VO/Orpheus_0069",
								Text = "Oh, fancy that one do you. Alas, I've not the heart to sing it anymore. I'm glad you like it though." },
						},
						{
							ChoiceText = "The Song of Achilles",
							{ Cue = "/VO/Orpheus_0069",
								Text = "Oh, fancy that one do you. Alas, I've not the heart to sing it anymore. I'm glad you like it though." },
						},
					},
				},
			},
			OrpheusMiscMeeting04 =
			{
				PlayOnce = true,
				UseableOffSource = true,
				RequiredTextLines = { "OrpheusMiscMeeting02", "OrpheusMiscMeeting03" },
				{  Cue = "/VO/ZagreusHome_0203", Portrait = "Portrait_Zag_Serious_01", Speaker = "CharProtag",
					PreLineAnim = "ZagreusTalkEmpathyStart", PreLineAnimTarget = "Hero",
					Text = "Look, Orpheus, forgive my bluntness here, but I have to ask. Why won't you sing? You were a legend, mate. Our court musician!" },
				{ Cue = "/VO/Orpheus_0070",
					Text = "Why, it's that I have lost my muse, my friend. It isn't harder to explain than that. Have you not had such moments in your life, where you had lost the will to chase your passions?" },
				{  Cue = "/VO/ZagreusHome_0204", Portrait = "Portrait_Zag_Serious_01", Speaker = "CharProtag",
					PostLineAnim = "ZagreusTalkEmpathy_Return", PostLineAnimTarget = "Hero",
					Text = "I, I suppose I have, yeah. But recently I found my drive again, and that's why I have to get out of here." },
				{ Cue = "/VO/Orpheus_0071",
					Text = "And I am truly happy for you, friend. Alas, I've had no luck in my own search, not that I'm searching any longer, so, I'll just be over here, OK?" },
			},
			OrpheusMiscMeeting05 =
			{
				PlayOnce = true,
				UseableOffSource = true,
				RequiredTextLines = { "OrpheusMiscMeeting04" },
				{  Cue = "/VO/ZagreusHome_0205", Portrait = "Portrait_Zag_Serious_01", Speaker = "CharProtag",
					PreLineAnim = "ZagreusTalkEmpathyStart", PreLineAnimTarget = "Hero",
					Text = "Anything I can do to help you find your muse, mate?" },
				{ Cue = "/VO/Orpheus_0072",
					Text = "I fear my muse is long since lost to me, my friend, though truly thanks for asking. I suppose she must be out there somewhere still, since I once traveled 'cross this land in search of her, and found her then. But that was quite a while back." },
				{  Cue = "/VO/ZagreusHome_0206", Portrait = "Portrait_Zag_Serious_01", Speaker = "CharProtag",
					Text = "Wait, you found her? What happened?" },
				{ Cue = "/VO/Orpheus_0073",
					Text = "Well, this was back when I was still alive, you understand. Your father, why, he doesn't care for anyone to leave this realm, and, basically now I'm stuck here as well! Not seen her since, and, I'm not much for travel anymore." },
				{  Cue = "/VO/ZagreusHome_0207", Portrait = "Portrait_Zag_Serious_01", Speaker = "CharProtag",
					PostLineAnim = "ZagreusTalkEmpathy_Return", PostLineAnimTarget = "Hero",
					Text = "That's... I'm sorry to hear that. Thank you for letting me know. She sounds truly wonderful." },
				{ Cue = "/VO/Orpheus_0074",
					Text = "I appreciate the sentiment, my friend, though please don't worry about her or me. I mean, we're dead! We're fine." },
			},
			OrpheusMiscMeeting06 =
			{
				PlayOnce = true,
				UseableOffSource = true,
				RequiredTextLines = { "OrpheusMiscMeeting05" },
				{  Cue = "/VO/ZagreusHome_0208", Portrait = "Portrait_Zag_Serious_01", Speaker = "CharProtag",
					PreLineAnim = "ZagreusTalkEmpathyStart", PreLineAnimTarget = "Hero",
					Text = "Mate, if you don't mind, I'd love it if you told me more about your muse. Eurydice." },
				{ Cue = "/VO/Orpheus_0075",
					Text = "Never has there been someone as splendrous as my Eurydice...! She was so gentle, beautiful, and true, that it would make your heart ache just to think on it, and she inspired roughly seven hundred and eleven songs of mine." },
				{  Cue = "/VO/ZagreusHome_0209", Portrait = "Portrait_Zag_Serious_01", Speaker = "CharProtag",
					Text = "That's quite a few. She sounds like she was a real catch all right. I'm sorry for your loss. Thank you for sharing your memory of her with me." },
				{ Cue = "/VO/Orpheus_0076",
					Text = "Thank you for listening, my friend. Eurydice, she likewise used to listen to me all the time...." },
			},
			OrpheusMiscMeeting07 =
			{
				PlayOnce = true,
				UseableOffSource = true,
				RequiredTextLines = { "OrpheusMiscMeeting05" },
				RequiredRoomThisRun = "B_Intro",

				{ Cue = "/VO/Orpheus_0077",
					PreLineAnim = "ZagreusTalkEmpathyStart", PreLineAnimTarget = "Hero",
					Text = "I understand you've journeyed well beyond the pits of Tartarus, my friend? Another most heroic feat of yours, and truth be told I find it quite inspiring." },
				{  Cue = "/VO/ZagreusHome_0210", Portrait = "Portrait_Zag_Serious_01", Speaker = "CharProtag",
					PostLineAnim = "ZagreusTalkEmpathy_Return", PostLineAnimTarget = "Hero",
					Text = "Inspiring enough to make you want to sing again?" },
				{ Cue = "/VO/Orpheus_0078",
					Text = "Oh that's a rather bold insinuation, Zagreus, I don't know that I've the will for that, I... just, I need some time to think, is that all right?" },
			},

			--[[
			singing prereqs: OrpheusMiscMeeting07, OrpheusGift05
			]]--
			OrpheusSingsAgain01 =
			{
				PlayOnce = true,
				UseableOffSource = true,
				RequiresAmbientMusicId = true,
				RequiredTextLines = { "OrpheusMiscMeeting07", "OrpheusGift05" },
				RequiredFalseTextLines = { "OrpheusMetEurydice01" },

				{ Cue = "/VO/Orpheus_0088",
					PauseAmbientMusicVocals = true,
					PreLineAnim = "ZagreusTalkEmpathyStart", PreLineAnimTarget = "Hero",
					Text = "I've decided I should give this singing thing another shot for now, my friend. I hope you like it." },
				{ Cue = "/VO/ZagreusHome_0219", Portrait = "Portrait_Zag_Serious_01", Speaker = "CharProtag",
					Text = "This is amazing, mate. So does this mean you found your muse?" },
				{ Cue = "/VO/Orpheus_0089",
					PostLineAnim = "ZagreusTalkEmpathy_Return", PostLineAnimTarget = "Hero",
					Text = "Oh no, I never found my muse, my friend, it's just... seeing you carrying on like this time after time, I was reminded I ought to get on with my life, too, such as it is right now." },
				OnQueuedFunctionName = "MusicianMusic",
				OnQueuedFunctionArgs = PresetEventArgs.Singing,
			},

			OrpheusWithHades02 =
			{
				Priority = true,
				Partner = "NPC_Hades_01",
				RequiredTextLines = { "OrpheusFirstMeeting" },
				RequiredFalseTextLines = { "OrpheusGift05" },
				RequiredMinCompletedRuns = 19,
				PlayOnce = true,
				UseText = "UseListenNPC",
				BlockDistanceTriggers = true,
				UseableOffSource = true,
				GiftableOffSource = true,
				TeleportToId = 370006,
				TeleportOffsetX = -380,
				TeleportOffsetY = 260,
				AngleTowardTargetId = 421162,
				-- Poor Orpheus.
				EndCue = "/VO/ZagreusHome_0554",
				EndWait = 0.6,
				{ Cue = "/VO/Hades_0283", Portrait = "Portrait_Hades_Default_01", PreLineWait = 0.35, Speaker = "NPC_Hades_01",
					Text = "Help me to understand something here, Orpheus. Why do I bother keeping such a worthless shadow of a court musician in my House? You prattle ceaselessly, yet I can't get even a single note out of you?" },
				{ Cue = "/VO/Orpheus_0098",
					Text = "If I may be so bold, my lord? Perhaps the merest sight of me still stirs in you a memory of my performances of yore. It gladdens me you used to like my songs." },
				{ Cue = "/VO/Hades_0284", Portrait = "Portrait_Hades_Default_01", Speaker = "NPC_Hades_01",
					Text = "I used to tolerate your insolence. We're finished here. You find your voice. Immediately! You have one hundred years, and not a moment more." },
			},

			OrpheusWithAchilles01 =
			{
				PlayOnce = true,
				UseableOffSource = true,
				GiftableOffSource = true,
				RequiredTextLines = { "AchillesFirstMeeting", "OrpheusFirstMeeting" },
				TeleportToId = 370009,
				TeleportOffsetX = 40,
				TeleportOffsetY = 100,
				AngleTowardTargetId = 370009,
				-- What can I say, I try.
				EndCue = "/VO/ZagreusHome_0258",
				EndWait = 0.4,

				{ Cue = "/VO/Orpheus_0090", PreLineWait = 0.3,
					Text = "...You're much too modest, Lord Achilles, for someone with such a number of heroic deeds and glorious decapitations to his name! You ought be more like ever-boastful Zagreus, and talk it up some more!" },
				{ Cue = "/VO/Achilles_0080", Portrait = "Portrait_MaleGhost_Default_01", Speaker = "NPC_Achilles_01",
					Text = "Oh, fear not, Orpheus, I was quite boastful in my day. And would you look at where it got me? Besides, I've not the imagination to come up with tales as tall as those of our Prince Zagreus." },
			},
		},

		RepeatableTextLineSets =
		{
			OrpheusChat01 =
			{
				UseableOffSource = true,
				RequiredFalseTextLines = { "OrpheusMiscMeeting07", "OrpheusGift05", },
				{ Cue = "/VO/Orpheus_0003",
					Text = "I'm sorry I've no will for singing, Zagreus." },
			},
			OrpheusChat02 =
			{
				UseableOffSource = true,
				RequiredFalseTextLines = { "OrpheusMiscMeeting07", "OrpheusGift05", },
				{ Cue = "/VO/Orpheus_0004",
					Text = "I feel a bit self-conscious seeing as I must refuse to sing...!" },
			},
			OrpheusChat03 =
			{
				UseableOffSource = true,
				RequiresNullAmbientMusicId = true,
				{ Cue = "/VO/Orpheus_0005",
					Text = "I remain your humble court musician, Zagreus." },
			},
			OrpheusChat04 =
			{
				UseableOffSource = true,
				RequiresNullAmbientMusicId = true,
				{ Cue = "/VO/Orpheus_0006",
					Text = "I'm truly pleased to see you, Zagreus." },
			},
			OrpheusChat05 =
			{
				UseableOffSource = true,
				RequiresNullAmbientMusicId = true,
				{ Cue = "/VO/Orpheus_0007",
					Text = "Would that I could aid you in some way, my friend." },
			},
			OrpheusChat06 =
			{
				UseableOffSource = true,
				RequiresNullAmbientMusicId = true,
				{ Cue = "/VO/Orpheus_0008",
					Text = "It's awfully quiet whilst you're not around. Still rather quiet now!" },
			},
			OrpheusChat07 =
			{
				UseableOffSource = true,
				RequiresNullAmbientMusicId = true,
				{ Cue = "/VO/Orpheus_0009",
					Text = "Nice speaking with you, Zagreus." },
			},
			OrpheusChat08 =
			{
				UseableOffSource = true,
				RequiresNullAmbientMusicId = true,
				{ Cue = "/VO/Orpheus_0010",
					Text = "I'm afraid I haven't much to say on this occasion, Zagreus." },
			},
			OrpheusChat09 =
			{
				UseableOffSource = true,
				RequiresNullAmbientMusicId = true,
				{ Cue = "/VO/Orpheus_0011",
					Text = "I hope your day or night I guess is going nicely, Zagreus." },
			},
			OrpheusChat10 =
			{
				UseableOffSource = true,
				RequiresNullAmbientMusicId = true,
				{ Cue = "/VO/Orpheus_0012",
					Text = "Please do be careful out there, Zagreus." },
			},
			OrpheusChat11 =
			{
				UseableOffSource = true,
				RequiredFalseTextLines = { "OrpheusMiscMeeting07", "OrpheusGift05", },
				{ Cue = "/VO/Orpheus_0013",
					Text = "I wish I could direct you towards a much more lively court musician." },
			},
			OrpheusChat12 =
			{
				UseableOffSource = true,
				RequiredFalseTextLines = { "OrpheusMiscMeeting07", "OrpheusGift05", },
				{ Cue = "/VO/Orpheus_0014",
					Text = "Normally I'd offer up a song for such occasions, Zagreus." },
			},
			OrpheusChat13 =
			{
				UseableOffSource = true,
				RequiresNullAmbientMusicId = true,
				{ Cue = "/VO/Orpheus_0015",
					Text = "Be strong out there, my friend, OK?" },
			},
			OrpheusChat14 =
			{
				UseableOffSource = true,
				RequiresNullAmbientMusicId = true,
				{ Cue = "/VO/Orpheus_0016",
					Text = "I'm cheering for you all the way, my friend." },
			},
			OrpheusChat15 =
			{
				UseableOffSource = true,
				RequiresNullAmbientMusicId = true,
				{ Cue = "/VO/Orpheus_0017",
					Text = "Good luck to you out in that deadly hellscape, Zagreus." },
			},
			OrpheusChat16 =
			{
				UseableOffSource = true,
				RequiresNullAmbientMusicId = true,
				{ Cue = "/VO/Orpheus_0018",
					Text = "Thank you for checking up on me, my friend, although I'm quite all right." },
			},
			OrpheusChat17 =
			{
				UseableOffSource = true,
				RequiredFalseTextLines = { "OrpheusMiscMeeting07", "OrpheusGift05", },
				{ Cue = "/VO/Orpheus_0019",
					Text = "I'm still fresh out of songs or will to sing them, Zagreus." },
			},
			OrpheusChat18 =
			{
				UseableOffSource = true,
				RequiredFalseTextLines = { "OrpheusMiscMeeting07", "OrpheusGift05", },
				{ Cue = "/VO/Orpheus_0020",
					Text = "I'd ask if you remember what it's like to feel inspired, my friend, but I don't want to know." },
			},
			OrpheusChat19 =
			{
				UseableOffSource = true,
				RequiresNullAmbientMusicId = true,
				{ Cue = "/VO/Orpheus_0021",
					Text = "Oh, hello, Zagreus...." },
			},
			OrpheusChat20 =
			{
				UseableOffSource = true,
				RequiresAmbientMusicId = true,
				PauseAmbientMusicVocals = true,
				RequiredTextLines = { "OrpheusGift03" },
				{ Cue = "/VO/Orpheus_0027",
					Text = "Wishing you a pleasant day or night as ever, my good friend...!" },
			},

			-- singing
			OrpheusChat20 =
			{
				UseableOffSource = true,
				RequiresAmbientMusicId = true,
				PauseAmbientMusicVocals = true,
				{ Cue = "/VO/Orpheus_0028",
					Text = "I'm in the middle of a song my friend...!" },
				OnQueuedFunctionName = "MusicianMusic",
				OnQueuedFunctionArgs = PresetEventArgs.Singing,
			},
			OrpheusChat21 =
			{
				UseableOffSource = true,
				RequiresAmbientMusicId = true,
				PauseAmbientMusicVocals = true,
				{ Cue = "/VO/Orpheus_0029",
					Text = "I'd best get back to singing, Zagreus." },
				OnQueuedFunctionName = "MusicianMusic",
				OnQueuedFunctionArgs = PresetEventArgs.Singing,
			},
			OrpheusChat22 =
			{
				UseableOffSource = true,
				RequiresAmbientMusicId = true,
				PauseAmbientMusicVocals = true,
				{ Cue = "/VO/Orpheus_0030",
					Text = "Let's talk when I'm not singing, Zagreus?" },
				OnQueuedFunctionName = "MusicianMusic",
				OnQueuedFunctionArgs = PresetEventArgs.Singing,
			},
			OrpheusChat23 =
			{
				UseableOffSource = true,
				RequiresAmbientMusicId = true,
				PauseAmbientMusicVocals = true,
				{ Cue = "/VO/Orpheus_0031",
					Text = "Hello, my friend, let's get back to my song?" },
				OnQueuedFunctionName = "MusicianMusic",
				OnQueuedFunctionArgs = PresetEventArgs.Singing,
			},
			OrpheusChat24 =
			{
				UseableOffSource = true,
				RequiresAmbientMusicId = true,
				PauseAmbientMusicVocals = true,
				{ Cue = "/VO/Orpheus_0032",
					Text = "I'm kind of singing at the moment, Zagreus." },
				OnQueuedFunctionName = "MusicianMusic",
				OnQueuedFunctionArgs = PresetEventArgs.Singing,
			},
			OrpheusChat25 =
			{
				UseableOffSource = true,
				RequiresAmbientMusicId = true,
				PauseAmbientMusicVocals = true,
				{ Cue = "/VO/Orpheus_0033",
					Text = "Terribly sorry I can't speak with you right now." },
				OnQueuedFunctionName = "MusicianMusic",
				OnQueuedFunctionArgs = PresetEventArgs.Singing,
			},
			OrpheusChat26 =
			{
				UseableOffSource = true,
				RequiresAmbientMusicId = true,
				PauseAmbientMusicVocals = true,
				{ Cue = "/VO/Orpheus_0022",
					Text = "I thought I'd lost even the gift of music, Zagreus, so, thanks again for helping find that one for me!" },
				OnQueuedFunctionName = "MusicianMusic",
				OnQueuedFunctionArgs = PresetEventArgs.Singing,
			},
			OrpheusChat27 =
			{
				UseableOffSource = true,
				RequiresAmbientMusicId = true,
				PauseAmbientMusicVocals = true,
				{ Cue = "/VO/Orpheus_0023",
					Text = "I must say it's nice having some music in my life again, and hopefully in yours!" },
				OnQueuedFunctionName = "MusicianMusic",
				OnQueuedFunctionArgs = PresetEventArgs.Singing,
			},
			OrpheusChat28 =
			{
				UseableOffSource = true,
				RequiresAmbientMusicId = true,
				PauseAmbientMusicVocals = true,
				{ Cue = "/VO/Orpheus_0024",
					Text = "We all could use a little song from time to time, isn't that so?" },
				OnQueuedFunctionName = "MusicianMusic",
				OnQueuedFunctionArgs = PresetEventArgs.Singing,
			},
			OrpheusChat29 =
			{
				UseableOffSource = true,
				RequiresAmbientMusicId = true,
				PauseAmbientMusicVocals = true,
				{ Cue = "/VO/Orpheus_0025",
					Text = "It's nice that I no longer have to live and breathe and can be focused purely on my song...!" },
				OnQueuedFunctionName = "MusicianMusic",
				OnQueuedFunctionArgs = PresetEventArgs.Singing,
			},
			OrpheusChat30 =
			{
				UseableOffSource = true,
				RequiresAmbientMusicId = true,
				PauseAmbientMusicVocals = true,
				{ Cue = "/VO/Orpheus_0026",
					Text = "You rescued me from an eternity of not getting to sing, my friend." },
				OnQueuedFunctionName = "MusicianMusic",
				OnQueuedFunctionArgs = PresetEventArgs.Singing,
			},
		},

		GiftTextLineSets =
		{
			-- grants a gift
			OrpheusGift01 =
			{
				PlayOnce = true,
				{ Cue = "/VO/ZagreusHome_0115", Portrait = "Portrait_Zag_Default_01", Speaker = "CharProtag",
					PreLineAnim = "ZagreusTalkDenialStart", PreLineAnimTarget = "Hero",
					PostLineAnim = "ZagreusTalkDenialReturnToIdle", PostLineAnimTarget = "Hero",
					Text = "Hey, mate, here, I got this for my favorite court musician." },
				{ Cue = "/VO/Orpheus_0057",
					Text = "Oh, my, but you can't simply be this kind to me without retaliation on my part, my friend! And so, in turn, I have a gift for you!" },
			},
			OrpheusGift02 =
			{
				PlayOnce = true,
				RequiredTextLines = { "OrpheusGift01", },
				{ Cue = "/VO/Orpheus_0051",
					Text = "Why this is absolutely splendid, Zagreus, is this really for me? It's absolutely very kind of you to think of me like this." },
				{ Cue = "/VO/ZagreusHome_0239", Portrait = "Portrait_Zag_Default_01", Speaker = "CharProtag",
					Text = "I want you to have it, Orpheus. You've brightened up our lives down here more than you know. I only wish that you could see that." },
			},
			OrpheusGift03 =
			{
				PlayOnce = true,
				RequiredTextLines = { "OrpheusGift02", },
				{ Cue = "/VO/Orpheus_0055",
					Text = "Oh, why, I'm very much obliged that you have thought of me again, for such a wonderfully thoughtful gift, for me?" },
				{ Cue = "/VO/ZagreusHome_0240", Portrait = "Portrait_Zag_Default_01", Speaker = "CharProtag",
					Text = "It's nothing, Orpheus. Thank you for all the inspiration through your song. I love your work, mate." },
			},
			OrpheusGift04 =
			{
				PlayOnce = true,
				RequiredTextLines = { "OrpheusGift03", },
				{ Cue = "/VO/Orpheus_0056",
					Text = "You're always much too kind, you know, my friend? Now typically I would express my gratitude through song, except, you understand, don't you?" },
				{ Cue = "/VO/ZagreusHome_0522", Portrait = "Portrait_Zag_Default_01", Speaker = "CharProtag",
					Text = "I understand completely, Orpheus. I think we'll both get through this rough patch in due time." },
			},
			OrpheusGift05 =
			{
				-- cutaway scene
				PlayOnce = true,
				RequiredTextLines = { "OrpheusGift04", },
				{ Cue = "/VO/ZagreusHome_0202", Portrait = "Portrait_Zag_Default_01", PreLineAnim = "ZagreusTalkDenialStart", PreLineAnimTarget = "Hero", PreLineWait = 0.35, Speaker = "CharProtag", PostLineAnim = "ZagreusTalkDenialReturnToIdle", PostLineAnimTarget = "Hero",
					Text = "Hey, mate, what do you say we share this over in the lounge?" },
				{ Cue = "/VO/Orpheus_0052", PostLineAnim = "ZagreusTalkEmpathyStart", PostLineAnimTarget = "Hero",
					Text = "Oh, I, certainly, why, I don't see why not, I mean, it's not as though I've got something to do that isn't that...!" },
				{ Cue = "/VO/Orpheus_0053", FadeOutTime = 0.5, FullFadeTime = 0.1, TeleportToId = 391545, TeleportHeroToId = 391469, AngleHeroTowardTargetId = 391546, FadeInTime = 0.5, PostLineAnim = "ZagreusTalkEmpathy_Return", PostLineAnimTarget = "Hero",
					Text = "...And, anyways, I oughtn't have looked back, I mean, the moral of the story is to not look back when you are told not to look back, you understand, don't you, my friend?" },
				{ Cue = "/VO/Orpheus_0054", FadeOutTime = 0.5, FullFadeTime = 0.1, TeleportToId = 391546, TeleportHeroToId = 391547, AngleHeroTowardTargetId = 391546, FadeInTime = 0.5,
					Text = "I quite enjoyed our outing, Zagreus, so, I suppose I shall be seeing you around?" },
			},
		},

		GiftGivenVoiceLines =
		{
			BreakIfPlayed = true,
			PreLineWait = 1.0,
			PlayFromTarget = true,

			-- You're too kind, mate.
			{ Cue = "/VO/ZagreusHome_0321" },
		},
	},

	-- Megaera, Id = 390082
	NPC_FurySister_01 =
	{
		InheritFrom = { "NPC_Neutral", "NPC_Giftable" },

		UseText = "UseTalkToFury",
		Portrait = "Portrait_FurySister01_Default_01",
		AnimOffsetZ = 65,
		Groups = { "NPCs" },

		ActivateRequirements =
		{
			-- Force = true,
			RequiredKillsThisRun = { "Harpy"},
			-- RequiredMinCompletedRuns = 2,
		},

		InteractTextLineSets =
		{
			MegaeraMeeting01 =
			{
				PlayOnce = true,
				UseableOffSource = true,
				RequiredMinCompletedRuns = 4,
				RequiredFalseTextLines = { "MegaeraMeeting01_Alt" },
				{ Cue = "/VO/MegaeraHome_0002",
					Text = "Tsch. The prodigal son returns.... Everyone's saying I went easy on you, Zag." },

				{ Portrait = "Portrait_Zag_Serious_01", Speaker = "CharProtag", Cue = "/VO/ZagreusHome_0084",
					Text = "Don't worry, Meg, I eventually managed to get home the painful way after all." },

				{ Cue = "/VO/MegaeraHome_0003",
					Text = "Look, I've a reputation to uphold. You get past me again like that, you best go all the way. Now, leave me be, and don't think you're going to be so lucky next we meet out there." },
			},
			MegaeraMeeting01_Alt =
			{
				PlayOnce = true,
				UseableOffSource = true,
				RequiredMaxCompletedRuns = 3,
				RequiredFalseTextLines = { "MegaeraMeeting01" },
				TeleportToId = 421077,
				{ Cue = "/VO/MegaeraHome_0002",
					Text = "Tsch. The prodigal son returns.... Everyone's saying I went easy on you, Zag." },

				{ Portrait = "Portrait_Zag_Serious_01", Speaker = "CharProtag", Cue = "/VO/ZagreusHome_0084",
					Text = "Don't worry, Meg, I eventually managed to get home the painful way after all." },

				{ Cue = "/VO/MegaeraHome_0003",
					Text = "Look, I've a reputation to uphold. You get past me again like that, you best go all the way. Now, leave me be, and don't think you're going to be so lucky next we meet out there." },
			},
			MegaeraMeeting02 =
			{
				PlayOnce = true,
				UseableOffSource = true,
				RequiredMinCompletedRuns = 4,
				RequiredAnyTextLines = { "MegaeraMeeting01", "MegaeraMeeting01_Alt" },
				{ Cue = "/VO/ZagreusHome_0179", Portrait = "Portrait_Zag_Default_01", Speaker = "CharProtag",
					PreLineAnim = "ZagreusTalkEmpathyStart", PreLineAnimTarget = "Hero",
					Text = "Hey, uh, what's that you're drinking, Meg, anything good?" },
				{ Cue = "/VO/MegaeraHome_0004",
					PostLineAnim = "ZagreusTalkEmpathy_Return", PostLineAnimTarget = "Hero",
					Text = "Whatever it is, it's weak. Enough to be mistaken for your blood." },
				{ Cue = "/VO/ZagreusHome_0180", Portrait = "Portrait_Zag_Serious_01", Speaker = "CharProtag",
					Text = "Nice. Well, I'll just leave you to it, then." },
			},
			MegaeraMeeting02Cont =
			{
				PlayOnce = true,
				RequiredTextLinesThisRun = "MegaeraMeeting02",
				{ Cue = "/VO/MegaeraHome_0065",
					Text = "I'll tear you limb from limb out there next time, you mark my words." },
			},
			MegaeraMeeting03 =
			{
				PlayOnce = true,
				UseableOffSource = true,
				RequiredMinCompletedRuns = 4,
				RequiredAnyTextLines = { "MegaeraMeeting01", "MegaeraMeeting01_Alt" },
				RequiredFalseTextLines = { "MegaeraMeeting03_Alt" },
				{ Cue = "/VO/ZagreusHome_0181", Portrait = "Portrait_Zag_Default_01", Speaker = "CharProtag",
					PreLineAnim = "ZagreusTalkEmpathyStart", PreLineAnimTarget = "Hero",
					PostLineAnim = "ZagreusTalkEmpathy_Return", PostLineAnimTarget = "Hero",
					Text = "What are your sisters up to these days, Meg? I've not seen them around." },
				{ Cue = "/VO/MegaeraHome_0005",
					Text = "We're stretched a little thin, as you can see. Some kind of war up there meant lots of business here. I'm left to hold the line. And deal with you." },
			},
			MegaeraMeeting03_Alt =
			{
				PlayOnce = true,
				UseableOffSource = true,
				RequiredMaxCompletedRuns = 3,
				RequiredFalseTextLines = { "MegaeraMeeting03" },
				TeleportToId = 421077,
				RequiredAnyTextLines = { "MegaeraMeeting01", "MegaeraMeeting01_Alt" },
				{ Cue = "/VO/ZagreusHome_0181", Portrait = "Portrait_Zag_Default_01", Speaker = "CharProtag",
					PreLineAnim = "ZagreusTalkEmpathyStart", PreLineAnimTarget = "Hero",
					PostLineAnim = "ZagreusTalkEmpathy_Return", PostLineAnimTarget = "Hero",
					Text = "What are your sisters up to these days, Meg? I've not seen them around." },
				{ Cue = "/VO/MegaeraHome_0005",
					Text = "We're stretched a little thin, as you can see. Some kind of war up there meant lots of business here. I'm left to hold the line. And deal with you." },
			},
			MegaeraMeeting04 =
			{
				PlayOnce = true,
				UseableOffSource = true,
				RequiredAnyTextLines = { "MegaeraMeeting03", "MegaeraMeeting03_Alt" },
				{ Cue = "/VO/MegaeraHome_0006",
					Text = "What do you want from me, leave me alone. We've nothing to discuss here anymore." },
				{ Cue = "/VO/ZagreusHome_0182", Portrait = "Portrait_Zag_Default_01", Speaker = "CharProtag",
					PreLineAnim = "ZagreusTalkEmpathyStart", PreLineAnimTarget = "Hero",
					PostLineAnim = "ZagreusTalkEmpathy_Return", PostLineAnimTarget = "Hero",
					Text = "I was just checking up on you, just... let me know if you wanted to talk, for any reason." },
				{ Cue = "/VO/MegaeraHome_0007",
					Text = "I am not interested in having company, especially from you. You stay the hell away while I'm off duty." },
			},
			MegaeraMeeting04Cont =
			{
				PlayOnce = true,
				RequiredTextLinesThisRun = "MegaeraMeeting04",
				{ Cue = "/VO/MegaeraHome_0062",
					Text = "I told you to back off." },
			},
			MegaeraMeeting04_Alt =
			{
				PlayOnce = true,
				UseableOffSource = true,
				RequiredTextLines = { "MegaeraMeeting03", },
				RequiredMaxCompletedRuns = 3,
				RequiredFalseTextLines = { "MegaeraMeeting04" },
				{ Cue = "/VO/MegaeraHome_0006",
					Text = "What do you want from me, leave me alone. We've nothing to discuss here anymore." },
				{ Cue = "/VO/ZagreusHome_0182", Portrait = "Portrait_Zag_Default_01", Speaker = "CharProtag",
					PreLineAnim = "ZagreusTalkEmpathyStart", PreLineAnimTarget = "Hero",
					PostLineAnim = "ZagreusTalkEmpathy_Return", PostLineAnimTarget = "Hero",
					Text = "I was just checking up on you, just... let me know if you wanted to talk, for any reason." },
				{ Cue = "/VO/MegaeraHome_0007",
					Text = "I am not interested in having company, especially from you. You stay the hell away while I'm off duty." },
			},
			MegaeraMeeting04Cont_Alt =
			{
				PlayOnce = true,
				RequiredTextLinesThisRun = "MegaeraMeeting04_Alt",
				RequiredMaxCompletedRuns = 3,
				RequiredFalseTextLines = { "MegaeraMeeting04Cont" },
				{ Cue = "/VO/MegaeraHome_0062",
					Text = "I told you to back off." },
			},
			MegaeraMeeting05 =
			{
				PlayOnce = true,
				UseableOffSource = true,
				RequiredAnyTextLines = { "MegaeraMeeting04", "MegaeraMeeting04_Alt" },
				{ Cue = "/VO/MegaeraHome_0008",
					Text = "Excuse me, is there something I can do for you, Prince Zagreus?" },
				{ Cue = "/VO/ZagreusHome_0183", Portrait = "Portrait_Zag_Default_01", Speaker = "CharProtag",
					PreLineAnim = "ZagreusTalkEmpathyStart", PreLineAnimTarget = "Hero",
					PostLineAnim = "ZagreusTalkEmpathy_Return", PostLineAnimTarget = "Hero",
					Text = "It's nothing, I just thought I'd say, that was well fought back there." },
				{ Cue = "/VO/MegaeraHome_0009",
					Text = "There's no returning to the way things used to be, Zag. Now can I offer you some words of advice? Get over yourself. And get ready to die out there next time we meet." },
			},

			MegaeraWithHades01 =
			{
				Partner = "NPC_Hades_01",
				RequiredTextLines = { "HadesFirstMeeting", "MegaeraMeeting01", "NyxWithHades01", },
				PlayOnce = true,
				RequiredMinCompletedRuns = 15,
				UseText = "UseListenNPC",
				BlockDistanceTriggers = true,
				UseableOffSource = true,
				GiftableOffSource = true,
				TeleportToId = 370006,
				TeleportOffsetX = -360,
				TeleportOffsetY = 450,
				AngleTowardTargetId = 370006,
				-- That's probably bad news for me.
				EndCue = "/VO/ZagreusHome_0492",
				EndWait = 0.4,
				{ Cue = "/VO/Hades_0091", Portrait = "Portrait_Hades_Default_01", PreLineWait = 0.35, Speaker = "NPC_Hades_01",
					Text = "...Make certain of it, Megaera. I am finding, lately, that the help within this House is much more lacking than it used to be. I trust that you shall set it back on course." },
				{ Cue = "/VO/MegaeraHome_0019", PreLineWait = 0.35,
					Text = "...If that is your will, Lord Hades, then it will be done. To the fullest limits of my capability." },
			},
			MegaeraWithNyx01 =
			{
				Partner = "NPC_Nyx_01",
				RequiredTextLines = { "NyxFirstMeeting", "MegaeraMeeting01", "Flashback_Mother_01", "HadesRunProgress01" },
				PlayOnce = true,
				UseText = "UseListenNPC",
				BlockDistanceTriggers = true,
				UseableOffSource = true,
				TeleportToId = 370010,
				TeleportOffsetX = -85,
				TeleportOffsetY = 50,
				AngleTowardTargetId = 370010,
				-- What was that about.
				EndCue = "/VO/ZagreusHome_0493",
				EndWait = 0.6,
				{ Cue = "/VO/Nyx_0074", Portrait = "Portrait_Nyx_Default_01", Speaker = "NPC_Nyx_01",
					Text = "We each have our commitments to this House, daughter. There is no shame in yours. And whilst your sisters are away, you bear their burden of responsibility, as well." },
				{ Cue = "/VO/MegaeraHome_0011",
					Text = "I understand, it's just... am I supposed to keep pretending nothing's changed? This House is cracking at the seams, and no one's going to admit it?" },
				{ Cue = "/VO/Nyx_0075", Portrait = "Portrait_Nyx_Default_01", Speaker = "NPC_Nyx_01",
					Text = "The House shall stand eternally, although in what condition, it is ours to decide. Our obligation is to keep the House in order." },
				{ Cue = "/VO/MegaeraHome_0012",
					Text = "I know. You're right of course, you're right... I'll do my best. I'll do my best for both our sakes, Nyx." },
			},
			MegaeraWithNyx02 =
			{
				Partner = "NPC_Nyx_01",
				RequiredTextLines = { "NyxFirstMeeting", "MegaeraMeeting01", "MegaeraGift03", "NyxGift01" },
				PlayOnce = true,
				UseText = "UseListenNPC",
				BlockDistanceTriggers = true,
				UseableOffSource = true,
				TeleportToId = 370010,
				TeleportOffsetX = -85,
				TeleportOffsetY = 50,
				AngleTowardTargetId = 370010,
				-- Not my business.
				EndCue = "/VO/ZagreusHome_0494",
				EndWait = 0.6,
				{ Cue = "/VO/Nyx_0076", PreLineWait = 0.35, Portrait = "Portrait_Nyx_Default_01", Speaker = "NPC_Nyx_01",
					Text = "...and so, who else is there to be depended on...? Although, I urge you also to look inwardly, daughter. How you approach your work is vital to the end result." },
				{ Cue = "/VO/MegaeraHome_0013", PreLineWait = 0.35,
					Text = "...Thank you for the advice, Nyx. I don't know what I'd do without you. Or what this House would be if not for you." },
			},

			DusaWithMegaera01 =
			{
				PlayOnce = true,
				UseableOffSource = true,
				GiftableOffSource = true,
				Skip = true,
			},
			DusaWithMegaera02 =
			{
				PlayOnce = true,
				UseableOffSource = true,
				GiftableOffSource = true,
				Skip = true,
			},
		},

		RepeatableTextLineSets =
		{
			MegChat01 =
			{
				RequiredFalseTextLines = { "MegaeraGift06", },
				UseableOffSource = true,
				RequiredMinCompletedRuns = 4,
				{ Cue = "/VO/MegaeraHome_0021",
					Text = "Can't you see I'm busy now with more important things than you?" },
			},
			MegChat02 =
			{
				RequiredFalseTextLines = { "MegaeraGift06", },
				UseableOffSource = true,
				RequiredMinCompletedRuns = 4,
				{ Cue = "/VO/MegaeraHome_0022",
					Text = "May I help you somehow, Zagreus, because if not, why don't you leave me be?" },
			},
			MegChat02_Alt =
			{
				UseableOffSource = true,
				RequiredMaxCompletedRuns = 3,
				TeleportToId = 421077,
				{ Cue = "/VO/MegaeraHome_0022",
					Text = "May I help you somehow, Zagreus, because if not, why don't you leave me be?" },
			},
			MegChat03 =
			{
				RequiredFalseTextLines = { "MegaeraGift06", },
				UseableOffSource = true,
				RequiredMinCompletedRuns = 4,
				{ Cue = "/VO/MegaeraHome_0023",
					Text = "Do I look like I'm in the mood to chat?" },
			},
			MegChat03_Alt =
			{
				RequiredFalseTextLines = { "MegaeraGift06", },
				UseableOffSource = true,
				RequiredMaxCompletedRuns = 3,
				TeleportToId = 421077,
				{ Cue = "/VO/MegaeraHome_0023",
					Text = "Do I look like I'm in the mood to chat?" },
			},
			MegChat04 =
			{
				RequiredFalseTextLines = { "MegaeraGift06", },
				UseableOffSource = true,
				RequiredMinCompletedRuns = 4,
				{ Cue = "/VO/MegaeraHome_0024",
					Text = "You've come to gloat I guess? Too bad I can't just kill you where you stand, within this blasted House." },
			},
			MegChat05 =
			{
				RequiredFalseTextLines = { "MegaeraGift06", },
				UseableOffSource = true,
				RequiredMinCompletedRuns = 4,
				{ Cue = "/VO/MegaeraHome_0025",
					Text = "Have I somehow created the impression that I wish to speak with you? Because if so, there's been a terrible mistake." },
			},
			MegChat06 =
			{
				RequiredFalseTextLines = { "MegaeraGift06", },
				UseableOffSource = true,
				RequiredMinCompletedRuns = 4,
				{ Cue = "/VO/MegaeraHome_0026",
					Text = "There must be someone else whose time you could be wasting, Zagreus." },
			},
			MegChat07 =
			{
				RequiredFalseTextLines = { "MegaeraGift06", },
				UseableOffSource = true,
				RequiredMinCompletedRuns = 4,
				{ Cue = "/VO/MegaeraHome_0027",
					Text = "It's embarrassing enough having returned here, much less to be seen talking to you." },
			},
			MegChat08 =
			{
				RequiredFalseTextLines = { "MegaeraGift06", },
				UseableOffSource = true,
				RequiredMinCompletedRuns = 4,
				{ Cue = "/VO/MegaeraHome_0028",
					Text = "Sooner or later when we meet out there again, I'll kill you, Zagreus." },
			},
			MegChat09 =
			{
				RequiredFalseTextLines = { "MegaeraGift06", },
				UseableOffSource = true,
				RequiredMinCompletedRuns = 4,
				{ Cue = "/VO/MegaeraHome_0030",
					Text = "If I have something I decide I wish to tell you, Zagreus, I'll make it clear. Leave me alone." },
			},
			MegChat10 =
			{
				RequiredFalseTextLines = { "MegaeraGift06", },
				UseableOffSource = true,
				RequiredMinCompletedRuns = 4,
				{ Cue = "/VO/MegaeraHome_0031",
					Text = "Your father's absolutely right about you, Zag. You are and always will be an insufferable brat." },
			},
			MegChat11 =
			{
				RequiredFalseTextLines = { "MegaeraGift06", },
				UseableOffSource = true,
				RequiredMinCompletedRuns = 4,
				{ Cue = "/VO/MegaeraHome_0032",
					Text = "Don't test me any further, Zagreus. You know the rules, no violence in the House." },
			},
			MegChat12 =
			{
				RequiredFalseTextLines = { "MegaeraGift06", },
				UseableOffSource = true,
				RequiredMinCompletedRuns = 4,
				{ Cue = "/VO/MegaeraHome_0033",
					Text = "Blood and darkness, leave me be, damn you. I've better things to do than occupy your time." },
			},
			-- relationship improved
			MegChat13 =
			{
				RequiredTextLines = { "MegaeraGift06", },
				UseableOffSource = true,
				{ Cue = "/VO/MegaeraHome_0034",
					Text = "I have to hand it to you, Zag, you've gotten strong. Sending me all the way back here like this." },
			},
			MegChat14 =
			{
				RequiredTextLines = { "MegaeraGift06", },
				UseableOffSource = true,
				{ Cue = "/VO/MegaeraHome_0035",
					Text = "Nyx must be worried, seeing us like this. Lately always at each other's throats." },
			},
			MegChat15 =
			{
				RequiredTextLines = { "MegaeraGift06", },
				UseableOffSource = true,
				{ Cue = "/VO/MegaeraHome_0036",
					Text = "Oh don't worry I'll be back in fighting shape in no time, Zag." },
			},
			MegChat16 =
			{
				RequiredTextLines = { "MegaeraGift03", },
				UseableOffSource = true,
				{ Cue = "/VO/MegaeraHome_0037",
					Text = "Your father's not been very pleased with my performance lately as you might have guessed." },
			},
			MegChat17 =
			{
				RequiredTextLines = { "MegaeraGift05", },
				UseableOffSource = true,
				{ Cue = "/VO/MegaeraHome_0038",
					Text = "Sometimes, Zagreus, I'm almost not detested by the sight and smell of you." },
			},
			MegChat18 =
			{
				RequiredTextLines = { "MegaeraGift03", },
				UseableOffSource = true,
				{ Cue = "/VO/MegaeraHome_0039",
					Text = "I shouldn't be back here right now. No thanks to you, of course." },
			},
			MegChat19 =
			{
				RequiredTextLines = { "MegaeraGift04", },
				UseableOffSource = true,
				{ Cue = "/VO/MegaeraHome_0040",
					Text = "I'm keeping careful track of all the times you've sent me home like this." },
			},
			MegChat20 =
			{
				RequiredTextLines = { "MegaeraGift04", },
				UseableOffSource = true,
				{ Cue = "/VO/MegaeraHome_0041",
					Text = "At least the House seems well enough in order since I saw it last." },
			},
			MegChat21 =
			{
				RequiredTextLines = { "MegaeraGift06", },
				UseableOffSource = true,
				{ Cue = "/VO/MegaeraHome_0042",
					Text = "We keep on running into one another lately, don't we Zag." },
			},
			MegChat22 =
			{
				RequiredTextLines = { "MegaeraGift06", },
				UseableOffSource = true,
				{ Cue = "/VO/MegaeraHome_0043",
					Text = "You got me fair and square last time. Though I'm a little bitter anyway." },
			},
			MegChat23 =
			{
				RequiredTextLines = { "MegaeraGift06", },
				UseableOffSource = true,
				{ Cue = "/VO/MegaeraHome_0044",
					Text = "You know we can't be seen together like this, Zagreus." },
			},
			MegChat24 =
			{
				RequiredFalseTextLines = { "MegaeraGift03", },
				UseableOffSource = true,
				{ Cue = "/VO/MegaeraHome_0029",
					Text = "I should be whipping Sisyphus' lazy hide right now instead of standing here." },
			},
		},

		GiftTextLineSets =
		{
			-- grants a gift
			MegaeraGift01 =
			{
				PlayOnce = true,
				{ Cue = "/VO/ZagreusHome_0289", Portrait = "Portrait_Zag_Serious_01", Speaker = "CharProtag",
					PreLineAnim = "ZagreusTalkEmpathyStart", PreLineAnimTarget = "Hero",
					PostLineAnim = "ZagreusTalkEmpathy_Return", PostLineAnimTarget = "Hero",
					Text = "Hey, uh, Meg? Look, I know you're just doing your job out there, and, anyway, found this, thought of you, and all that, so, here." },
				{ Cue = "/VO/MegaeraHome_0051",
					Text = "I... I'll see to it this contraband is put away at once. Now, take your finder's fee and go about your business." },
			},
			MegaeraGift02 =
			{
				PlayOnce = true,
				RequiredTextLines = { "MegaeraGift01", },
				{ Cue = "/VO/ZagreusHome_0117", Portrait = "Portrait_Zag_Serious_01", Speaker = "CharProtag",
					PreLineAnim = "ZagreusTalkEmpathyStart", PreLineAnimTarget = "Hero",
					Text = "Hey, Meg, I, uh, thought I'd better hand this over." },
				{ Cue = "/VO/MegaeraHome_0045",
					PreLineAnim = "ZagreusTalkEmpathy_Return", PreLineAnimTarget = "Hero",
					Text = "I'll confiscate that if you really want. Although, I'm warning you, I'm not susceptible to bribes. Many have tried." },
				{ Cue = "/VO/ZagreusHome_0290", Portrait = "Portrait_Zag_Serious_01", Speaker = "CharProtag",
					Text = "Hey I'm just handing over contraband to the appropriate authorities, think nothing of it, Meg. Just doing our jobs, right?" },
			},
			MegaeraGift03 =
			{
				PlayOnce = true,
				RequiredTextLines = { "MegaeraGift02", },
				{ Cue = "/VO/MegaeraHome_0046",
					Text = "Tsch. You're serious. You're really giving that to me. I mean, I'll take it off your hands if that is really what you want." },
				{ Cue = "/VO/ZagreusHome_0291", Portrait = "Portrait_Zag_Serious_01", Speaker = "CharProtag",
					Text = "It's really what I want. And, I sincerely hope we can move past our differences. Not that turning in this contraband has anything to do with that." },
			},
			MegaeraGift04 =
			{
				PlayOnce = true,
				RequiredTextLines = { "MegaeraGift03", },
				{ Cue = "/VO/MegaeraHome_0047",
					Text = "Such gifts won't stay my whip when next we meet out there, you realize that, right?" },
				{ Cue = "/VO/ZagreusHome_0292", Portrait = "Portrait_Zag_Serious_01", Speaker = "CharProtag",
					Text = "I realize it. And I hope you never change, Meg." },
			},
			MegaeraGift05 =
			{
				PlayOnce = true,
				RequiredTextLines = { "MegaeraGift04", },
				{ Cue = "/VO/MegaeraHome_0048",
					Text = "Flattery won't get you anywhere. We can't go back to how things used to be." },
				{ Cue = "/VO/ZagreusHome_0293", Portrait = "Portrait_Zag_Serious_01", Speaker = "CharProtag",
					Text = "Flattery never got me anywhere with you to begin with, Meg. Doesn't mean I won't keep trying. Like you've said, I'm pretty stubborn." },
			},
			MegaeraGift06 =
			{
				PlayOnce = true,
				RequiredTextLines = { "MegaeraGift05", },
				{ Cue = "/VO/ZagreusHome_0294", Portrait = "Portrait_Zag_Serious_01", Speaker = "CharProtag",
					PreLineAnim = "ZagreusTalkEmpathyStart", PreLineAnimTarget = "Hero",
					Text = "Got you some more of that contraband you like. Don't suppose I could help you put it away or anything...?" },
				{ Cue = "/VO/MegaeraHome_0049",
					PreLineAnim = "ZagreusTalkEmpathy_Return", PreLineAnimTarget = "Hero",
					Text = "Look at me, Zag.... You think that all these gifts will make things go back to the way they were? They won't. It isn't possible. We may be immortals but we're older now." },
				{ Cue = "/VO/ZagreusHome_0295", Portrait = "Portrait_Zag_Serious_01", Speaker = "CharProtag",
					Text = "I'd hope we're wiser too." },
			},
		},

		GiftGivenVoiceLines =
		{
			BreakIfPlayed = true,
			PreLineWait = 1.0,
			PlayFromTarget = true,

			-- I, uh, thanks.
			{ Cue = "/VO/ZagreusHome_0317" },
		},
	},

	-- Sisyphus
	NPC_Sisyphus_01 =
	{
		InheritFrom = { "NPC_Neutral", "NPC_Giftable" },

		UseText = "UseTalkToSisyphus",
		AnimOffsetZ = 35,
		Portrait = "Portrait_Sisyphus_Default_01",
		Groups = { "NPCs" },

		MetaPointMin = 15,
		MetaPointMax = 25,

		MoneyMin = 70,
		MoneyMax = 90,

		InteractTextLineSets =
		{
			SisyphusFirstMeeting =
			{
				PlayOnce = true,
				UseableOffSource = true,
				{ Cue = "/VO/Sisyphus_0129",
					Text = "Hey, Prince Z. Must look like I'm slacking off with the old boulder, here, but... I was just getting back on my feet. The Fury Sisters don't often leave me be. Where'd they go, anyway? And... what are you doing here?" },

				{ Cue = "/VO/ZagreusField_0522", Portrait = "Portrait_Zag_Default_01", Speaker = "CharProtag",
					PreLineAnim = "ZagreusTalkEmpathyStart", PreLineAnimTarget = "Hero",
					Text = "Oh, you know, just out on a little stroll is all. Do me a favor, though, you see the Fury Sisters, let them know I was headed down the way I came from, will you...?" },

				{ Cue = "/VO/Sisyphus_0130",
					PostLineAnim = "ZagreusTalkEmpathy_Return", PostLineAnimTarget = "Hero",
					Text = "Oh I'll let them know, all right, I hear you loud and clear, Your Highness. I'll just go about my business now, and you take care." },
				{
					Text = "{#DialogueItalicFormat}Sisyphus furtively offers a choice of benefits.",
					Choices = PresetEventArgs.SisyphusBenefitChoices,
					PreLineFunctionName = "ShowUIForDecision",
				},
			},
			SisyphusMeeting02 =
			{
				PlayOnce = true,
				UseableOffSource = true,
				RequiredTextLines = { "SisyphusFirstMeeting", },
				{ Cue = "/VO/Sisyphus_0131",
					Text = "If I may be so bold, Your Highness... I was wondering, what brings you back around this way again...? Same story as last time?" },
				{ Cue = "/VO/ZagreusField_0465", Portrait = "Portrait_Zag_Serious_01", Speaker = "CharProtag",
					PreLineAnim = "ZagreusTalkEmpathyStart", PreLineAnimTarget = "Hero",
					Text = "Look I have to level with you, Sisyphus. I'm leaving the house. I've had quite enough. You understand I'm sure. I'm going to the surface." },
				{ Cue = "/VO/Sisyphus_0133",
					PostLineAnim = "ZagreusTalkEmpathy_Return", PostLineAnimTarget = "Hero",
					Text = "Hoh that is quite an undertaking, Prince. If it wasn't you yourself proposing it, I'd like to call it madness, truth be told. Though you're just mad enough to pull it off! Well hey, I hope you make it, good fortune out there!" },
				{
					Text = "{#DialogueItalicFormat}Sisyphus furtively offers a choice of benefits.",
					Choices = PresetEventArgs.SisyphusBenefitChoices,
					PreLineFunctionName = "ShowUIForDecision",
				},
			},
			SisyphusMeeting03 =
			{
				PlayOnce = true,
				UseableOffSource = true,
				RequiredTextLines = { "SisyphusMeeting02", },
				{ Cue = "/VO/Sisyphus_0134",
					Text = "Hey Prince how goes the old escape plan, any luck?" },

				{ Cue = "/VO/ZagreusField_0143", Portrait = "Portrait_Zag_Serious_01", Speaker = "CharProtag",
					PreLineAnim = "ZagreusTalkEmpathyStart", PreLineAnimTarget = "Hero",
					Text = "You know it's been all right, all things considered. Dying now and then, and it's been hard, but hey, what can you do." },

				{ Cue = "/VO/Sisyphus_0135",
					PostLineAnim = "ZagreusTalkEmpathy_Return", PostLineAnimTarget = "Hero",
					Text = "Ah, well, keep your chin up. Me, why I quit trying to get out of here a while back, but, if I was a fire-stepping youngster like yourself, perhaps I would have stuck to it." },
				{
					Text = "{#DialogueItalicFormat}Sisyphus furtively offers a choice of benefits.",
					Choices = PresetEventArgs.SisyphusBenefitChoices,
					PreLineFunctionName = "ShowUIForDecision",
				},
			},
			SisyphusMeeting04 =
			{
				PlayOnce = true,
				UseableOffSource = true,
				RequiredTextLines = { "SisyphusMeeting03", },
				{ Cue = "/VO/Sisyphus_0136",
					Text = "Hey, Your Highness, anything the matter, or just passing through? Happy that we get to chat like this of late, of course." },

				{ Cue = "/VO/ZagreusField_0466", Portrait = "Portrait_Zag_Default_01", Speaker = "CharProtag",
					PreLineAnim = "ZagreusTalkEmpathyStart", PreLineAnimTarget = "Hero",
					Text = "Sisyphus, don't take this the wrong way, but... why are you helping me? My father's stuck you here for an eternity of torment and even still, you greet me with a smile, time after time?" },

				{ Cue = "/VO/Sisyphus_0137",
					PostLineAnim = "ZagreusTalkEmpathy_Return", PostLineAnimTarget = "Hero",
					Text = "Hah, come now, Prince Z., that's just the way I am! Besides, you're not your father, thank the gods! You always seemed a decent lad to me, and if you're saying you want out of here, why, I suppose I can relate, is all." },
				{
					Text = "{#DialogueItalicFormat}Sisyphus furtively offers a choice of benefits.",
					Choices = PresetEventArgs.SisyphusBenefitChoices,
					PreLineFunctionName = "ShowUIForDecision",
				},
			},
			SisyphusMeeting05 =
			{
				PlayOnce = true,
				UseableOffSource = true,
				RequiredTextLines = { "SisyphusMeeting04", },
				{ Cue = "/VO/ZagreusField_0472", Portrait = "Portrait_Zag_Default_01", Speaker = "CharProtag",
					PreLineAnim = "ZagreusTalkEmpathyStart", PreLineAnimTarget = "Hero",
					Text = "Hey, quick question, Sisyphus, you seen the other Fury Sisters lately?" },
				{ Cue = "/VO/Sisyphus_0143",
					PostLineAnim = "ZagreusTalkEmpathy_Return", PostLineAnimTarget = "Hero",
					Text = "Not seen the other Fury Sisters in some time now that you mention it! Just Megaera, the kindly one, and she is quite a handful on her own. I'll keep an eye out for the other two!" },
				{
					Text = "{#DialogueItalicFormat}Sisyphus furtively offers a choice of benefits.",
					Choices = PresetEventArgs.SisyphusBenefitChoices,
					PreLineFunctionName = "ShowUIForDecision",
				},
			},
			SisyphusMeeting06 =
			{
				PlayOnce = true,
				UseableOffSource = true,
				RequiredTextLines = { "SisyphusMeeting05", },
				{ Cue = "/VO/ZagreusField_0473", Portrait = "Portrait_Zag_Default_01", Speaker = "CharProtag",
					PreLineAnim = "ZagreusTalkEmpathyStart", PreLineAnimTarget = "Hero",
					Text = "Sisyphus, how can you stand it, being here like this? You always seem in such good spirits, though." },
				{ Cue = "/VO/Sisyphus_0148",
					PostLineAnim = "ZagreusTalkEmpathy_Return", PostLineAnimTarget = "Hero",
					Text = "You push old Bouldy here sufficient times, and you might get a different outlook on things, too. With the Furies all preoccupied and with my running into you from time to time, I'm positively doing great lately. I like to take what pleasures I can get!" },
				{
					Text = "{#DialogueItalicFormat}Sisyphus furtively offers a choice of benefits.",
					Choices = PresetEventArgs.SisyphusBenefitChoices,
					PreLineFunctionName = "ShowUIForDecision",
				},
			},
			SisyphusMeeting07 =
			{
				PlayOnce = true,
				UseableOffSource = true,
				RequiredTextLines = { "SisyphusMeeting06", },
				{ Cue = "/VO/Sisyphus_0149",
					Text = "Look here, Bouldy, Prince Z. himself has come to visit us!" },
				{ Cue = "/VO/ZagreusField_0474", Portrait = "Portrait_Zag_Default_01", Speaker = "CharProtag",
					PreLineAnim = "ZagreusTalkEmpathyStart", PreLineAnimTarget = "Hero",
					Text = "Does Bouldy really keep you company? Personally I would resent a giant boulder that keeps tumbling back down a hill after I push it all the way up there." },
				{ Cue = "/VO/Sisyphus_0150",
					PostLineAnim = "ZagreusTalkEmpathy_Return", PostLineAnimTarget = "Hero",
					Text = "Oh, Bouldy's not so bad, I mean, he's a good listener, a good shoulder to lean on, doesn't wield a whip... I rightly can't complain! Good having company down here." },
				{
					Text = "{#DialogueItalicFormat}Sisyphus furtively offers a choice of benefits.",
					Choices = PresetEventArgs.SisyphusBenefitChoices,
					PreLineFunctionName = "ShowUIForDecision",
				},
			},
			SisyphusMeeting08 =
			{
				PlayOnce = true,
				UseableOffSource = true,
				RequiredTextLines = { "SisyphusMeeting07", },
				{ Cue = "/VO/Sisyphus_0147",
					PostLineAnim = "ZagreusTalkEmpathyStart", PostLineAnimTarget = "Hero",
					Text = "Look, Prince, I don't hold grudges, you know that. Push this boulder long as I have, you move past the petty stuff. So, just want you to know, in case you make it out this time, it's been a real pleasure." },
				{ Cue = "/VO/ZagreusField_0521", Portrait = "Portrait_Zag_Default_01", Speaker = "CharProtag",
					PreLineAnim = "ZagreusTalkEmpathy_Return", PreLineAnimTarget = "Hero",
					Text = "Feeling's mutual, sir. Someday you'll have to tell me all about how you tricked Father. I might learn a thing or two." },
				{
					Text = "{#DialogueItalicFormat}Sisyphus furtively offers a choice of benefits.",
					Choices = PresetEventArgs.SisyphusBenefitChoices,
					PreLineFunctionName = "ShowUIForDecision",
				},
			},
			SisyphusBackstory01 =
			{
				PlayOnce = true,
				UseableOffSource = true,
				RequiredTextLines = { "SisyphusMeeting06", "Flashback_Mother_01" },
				{ Cue = "/VO/Sisyphus_0151",
					Text = "Say, tell me something, Prince, if you don't mind. How come you're so intent on getting out of here? I mean, what happens when you do?" },
				{ Cue = "/VO/ZagreusField_0475", Portrait = "Portrait_Zag_Default_01", Speaker = "CharProtag",
					PreLineAnim = "ZagreusTalkEmpathyStart", PreLineAnimTarget = "Hero",
					Text = "Sisyphus, you ever lose somebody dear to you? There's someone out there whom I need to find. That's... all that I can say right now." },
				{ Cue = "/VO/Sisyphus_0152",
					PostLineAnim = "ZagreusTalkEmpathy_Return", PostLineAnimTarget = "Hero",
					Text = "I get it, Highness, and I didn't mean to pry, it's just... I can't remember what it's like to want something so bad, you know? Whoever's out there, I hope you find them soon." },
				{
					Text = "{#DialogueItalicFormat}Sisyphus furtively offers a choice of benefits.",
					Choices = PresetEventArgs.SisyphusBenefitChoices,
					PreLineFunctionName = "ShowUIForDecision",
				},
			},
			SisyphusBackstory02 =
			{
				PlayOnce = true,
				UseableOffSource = true,
				RequiredTextLines = { "SisyphusMeeting06", "SisyphusGift04" },
				{ Cue = "/VO/ZagreusField_0470", Portrait = "Portrait_Zag_Default_01", Speaker = "CharProtag",
					PreLineAnim = "ZagreusTalkEmpathyStart", PreLineAnimTarget = "Hero",
					Text = "Hey sir, I've always wondered, what were you like back when you were alive? Were you always this wise?" },
				{ Cue = "/VO/Sisyphus_0141",
					Text = "Might surprise you, Highness, I've a bit of royalty in me, myself. Not on your level, mind, but I was very much a king. Though I'll be honest, I... I wasn't much of a good man..." },
				{ Cue = "/VO/ZagreusField_0471", Portrait = "Portrait_Zag_Default_01", Speaker = "CharProtag",
					PostLineAnim = "ZagreusTalkEmpathy_Return", PostLineAnimTarget = "Hero",
					Text = "Huh! I thought I sensed the royalty in you! Although, I can't imagine you as anything besides the gentleman I know you for, my friend." },
				{ Cue = "/VO/Sisyphus_0142",
					Text = "Well that is awful kind of you to say, though I would like to think my punishment here wasn't without warrant. At least I've had a lot of time to think it through!" },
				{
					Text = "{#DialogueItalicFormat}Sisyphus furtively offers a choice of benefits.",
					Choices = PresetEventArgs.SisyphusBenefitChoices,
					PreLineFunctionName = "ShowUIForDecision",
				},
			},
			SisyphusMeeting_FuryVictorious01 =
			{
				PlayOnce = true,
				UseableOffSource = true,
				ConsecutiveDeathsInRoom =
				{
				  Name = "A_Boss01",
				  Count = 3,
				},
				{ Cue = "/VO/Sisyphus_0146",
					Text = "I heard straight from the source the Fury Megaera's been giving you a time, there, hasn't she. Trust me I know the feeling, so, I'm grateful that you're here and that she's not. You give her hell for me next time, won't you?" },
				{ Cue = "/VO/ZagreusField_0919", Portrait = "Portrait_Zag_Default_01", Speaker = "CharProtag",
					PreLineAnim = "ZagreusTalkEmpathyStart", PreLineAnimTarget = "Hero",
					PostLineAnim = "ZagreusTalkEmpathy_Return", PostLineAnimTarget = "Hero",
					Text = "Oh I'll get her for the both of us one of these days. Nights? Whenever." },
				{
					Text = "{#DialogueItalicFormat}Sisyphus furtively offers a choice of benefits.",
					Choices = PresetEventArgs.SisyphusBenefitChoices,
					PreLineFunctionName = "ShowUIForDecision",
				},
			},
			SisyphusMeeting_FuryDefeated01 =
			{
				PlayOnce = true,
				UseableOffSource = true,
				RequiredAnyTextLines = { "MegaeraMeeting01", "MegaeraMeeting01_Alt" },
				RequiredRoomLastRun = "B_Intro",
				{ Cue = "/VO/Sisyphus_0144",
					Text = "Hey Prince, I heard you showed that Fury Sister the what-for, is that the truth? Might explain why I've been left here to my own devices for a change." },
				{ Cue = "/VO/ZagreusField_0523", Portrait = "Portrait_Zag_Default_01", Speaker = "CharProtag",
					PreLineAnim = "ZagreusTalkEmpathyStart", PreLineAnimTarget = "Hero",
					PostLineAnim = "ZagreusTalkEmpathy_Return", PostLineAnimTarget = "Hero",
					Text = "I don't think she'll be out of commission for very long. She'd best find you minding that boulder, though at least you managed to catch a break for now. Be seeing you, Sisyphus." },
				{
					Text = "{#DialogueItalicFormat}Sisyphus furtively offers a choice of benefits.",
					Choices = PresetEventArgs.SisyphusBenefitChoices,
					PreLineFunctionName = "ShowUIForDecision",
				},
			},
			SisyphusMeeting_FuryDefeated02 =
			{
				PlayOnce = true,
				UseableOffSource = true,
				RequiredTextLines = { "MegaeraMeeting02", },
				{ Cue = "/VO/Sisyphus_0145",
					Text = "Now you be careful out there, Highness. The kindly Megaera is out for blood. She kept on groaning 'bout the last exchange between the two of you, you must have showed her good!" },
				{ Cue = "/VO/ZagreusField_0525", Portrait = "Portrait_Zag_Default_01", Speaker = "CharProtag",
					Text = "I think I might have gotten lucky. " },
				{
					Text = "{#DialogueItalicFormat}Sisyphus furtively offers a choice of benefits.",
					Choices = PresetEventArgs.SisyphusBenefitChoices,
					PreLineFunctionName = "ShowUIForDecision",
				},
			},
			SisyphusMeeting_FuryDefeated03 =
			{
				PlayOnce = true,
				UseableOffSource = true,
				RequiredTextLines = { "MegaeraMeeting9999", },
				-- this line wasn't recorded
				{ Cue = "",
					Text = "You know, Prince, it's been good not having to see those Fury Sisters quite as much lately. The main one, what's her name, she's on your case now, isn't she." },

				{ Cue = "/VO/ZagreusField_0524", Portrait = "Portrait_Zag_Serious_01", Speaker = "CharProtag",
					Text = "You mean Megaera. She's on my case all right. Under strict orders not to let me out of Tartarus. I guess that means you've got yourself a break! About damn time they gave one to you, Sir." },
				{
					Text = "{#DialogueItalicFormat}Sisyphus furtively offers a choice of benefits.",
					Choices = PresetEventArgs.SisyphusBenefitChoices,
					PreLineFunctionName = "ShowUIForDecision",
				},
			},
		},

		RepeatableTextLineSets =
		{
			SisyphusChat01 =
			{
				UseableOffSource = true,
				{ Cue = "/VO/Sisyphus_0002",
					Text = "Good to see you in one piece, Prince Z.!" },
				{
					Text = "{#DialogueItalicFormat}Sisyphus furtively offers a choice of benefits.",
					Choices = PresetEventArgs.SisyphusBenefitChoices,
					PreLineFunctionName = "ShowUIForDecision",
				},
			},
			SisyphusChat02 =
			{
				UseableOffSource = true,
				{ Cue = "/VO/Sisyphus_0003",
					Text = "Life treating you all right, I take it, Prince?" },
				{
					Text = "{#DialogueItalicFormat}Sisyphus furtively offers a choice of benefits.",
					Choices = PresetEventArgs.SisyphusBenefitChoices,
					PreLineFunctionName = "ShowUIForDecision",
				},
			},
			SisyphusChat03 =
			{
				UseableOffSource = true,
				{ Cue = "/VO/Sisyphus_0004",
					Text = "Oh I'm hanging in there, thanks for asking, Prince!" },
				{
					Text = "{#DialogueItalicFormat}Sisyphus furtively offers a choice of benefits.",
					Choices = PresetEventArgs.SisyphusBenefitChoices,
					PreLineFunctionName = "ShowUIForDecision",
				},
			},
			SisyphusChat04 =
			{
				UseableOffSource = true,
				{ Cue = "/VO/Sisyphus_0005",
					Text = "You'll make it out of here, I've no doubt about it!" },
				{
					Text = "{#DialogueItalicFormat}Sisyphus furtively offers a choice of benefits.",
					Choices = PresetEventArgs.SisyphusBenefitChoices,
					PreLineFunctionName = "ShowUIForDecision",
				},
			},
			SisyphusChat05 =
			{
				UseableOffSource = true,
				{ Cue = "/VO/Sisyphus_0006",
					Text = "Nice of you to drop in for a bit!" },
				{
					Text = "{#DialogueItalicFormat}Sisyphus furtively offers a choice of benefits.",
					Choices = PresetEventArgs.SisyphusBenefitChoices,
					PreLineFunctionName = "ShowUIForDecision",
				},
			},
			SisyphusChat06 =
			{
				UseableOffSource = true,
				{ Cue = "/VO/Sisyphus_0007",
					Text = "You are a sight for sore eyes, Prince!" },
				{
					Text = "{#DialogueItalicFormat}Sisyphus furtively offers a choice of benefits.",
					Choices = PresetEventArgs.SisyphusBenefitChoices,
					PreLineFunctionName = "ShowUIForDecision",
				},
			},
			SisyphusChat07 =
			{
				UseableOffSource = true,
				{ Cue = "/VO/Sisyphus_0008",
					Text = "Now you be careful out there, won't you, Prince?" },
				{
					Text = "{#DialogueItalicFormat}Sisyphus furtively offers a choice of benefits.",
					Choices = PresetEventArgs.SisyphusBenefitChoices,
					PreLineFunctionName = "ShowUIForDecision",
				},
			},
			SisyphusChat08 =
			{
				UseableOffSource = true,
				{ Cue = "/VO/Sisyphus_0009",
					Text = "You give them hell for me, all right, Prince Z.?" },
				{
					Text = "{#DialogueItalicFormat}Sisyphus furtively offers a choice of benefits.",
					Choices = PresetEventArgs.SisyphusBenefitChoices,
					PreLineFunctionName = "ShowUIForDecision",
				},

			},
			SisyphusChat09 =
			{
				UseableOffSource = true,
				{ Cue = "/VO/Sisyphus_0010",
					Text = "Go get them for me, Prince!" },
				{
					Text = "{#DialogueItalicFormat}Sisyphus furtively offers a choice of benefits.",
					Choices = PresetEventArgs.SisyphusBenefitChoices,
					PreLineFunctionName = "ShowUIForDecision",
				},
			},
			SisyphusChat10 =
			{
				UseableOffSource = true,
				{ Cue = "/VO/Sisyphus_0011",
					Text = "Got just the thing for you here, Prince!" },
				{
					Text = "{#DialogueItalicFormat}Sisyphus furtively offers a choice of benefits.",
					Choices = PresetEventArgs.SisyphusBenefitChoices,
					PreLineFunctionName = "ShowUIForDecision",
				},
			},
			SisyphusChat11 =
			{
				UseableOffSource = true,
				{ Cue = "/VO/Sisyphus_0012",
					Text = "It's always good to see you, Prince!" },
				{
					Text = "{#DialogueItalicFormat}Sisyphus furtively offers a choice of benefits.",
					Choices = PresetEventArgs.SisyphusBenefitChoices,
					PreLineFunctionName = "ShowUIForDecision",
				},
			},
			SisyphusChat12 =
			{
				UseableOffSource = true,
				{ Cue = "/VO/Sisyphus_0013",
					Text = "You keep your chin up, Prince!" },
				{
					Text = "{#DialogueItalicFormat}Sisyphus furtively offers a choice of benefits.",
					Choices = PresetEventArgs.SisyphusBenefitChoices,
					PreLineFunctionName = "ShowUIForDecision",
				},
			},
			SisyphusChat13 =
			{
				UseableOffSource = true,
				{ Cue = "/VO/Sisyphus_0014",
					Text = "Keep fighting the good fight, there, Prince!" },
				{
					Text = "{#DialogueItalicFormat}Sisyphus furtively offers a choice of benefits.",
					Choices = PresetEventArgs.SisyphusBenefitChoices,
					PreLineFunctionName = "ShowUIForDecision",
				},
			},
			SisyphusChat14 =
			{
				UseableOffSource = true,
				{ Cue = "/VO/Sisyphus_0015",
					Text = "Hey you take care, you hear me, Prince?" },
				{
					Text = "{#DialogueItalicFormat}Sisyphus furtively offers a choice of benefits.",
					Choices = PresetEventArgs.SisyphusBenefitChoices,
					PreLineFunctionName = "ShowUIForDecision",
				},

			},
			SisyphusChat15 =
			{
				UseableOffSource = true,
				{ Cue = "/VO/Sisyphus_0016",
					Text = "Let's both of us keep going, that a deal?" },
				{
					Text = "{#DialogueItalicFormat}Sisyphus furtively offers a choice of benefits.",
					Choices = PresetEventArgs.SisyphusBenefitChoices,
					PreLineFunctionName = "ShowUIForDecision",
				},

			},
			SisyphusChat16 =
			{
				UseableOffSource = true,
				{ Cue = "/VO/Sisyphus_0017",
					Text = "It's good of you to visit me like this!" },
				{
					Text = "{#DialogueItalicFormat}Sisyphus furtively offers a choice of benefits.",
					Choices = PresetEventArgs.SisyphusBenefitChoices,
					PreLineFunctionName = "ShowUIForDecision",
				},

			},
			SisyphusChat17 =
			{
				UseableOffSource = true,
				{ Cue = "/VO/Sisyphus_0018",
					Text = "Hope everything's been well enough of late." },
				{
					Text = "{#DialogueItalicFormat}Sisyphus furtively offers a choice of benefits.",
					Choices = PresetEventArgs.SisyphusBenefitChoices,
					PreLineFunctionName = "ShowUIForDecision",
				},

			},
			SisyphusChat18 =
			{
				UseableOffSource = true,
				{ Cue = "/VO/Sisyphus_0019",
					Text = "You watch your step out there, all right, Prince Z.?" },
				{
					Text = "{#DialogueItalicFormat}Sisyphus furtively offers a choice of benefits.",
					Choices = PresetEventArgs.SisyphusBenefitChoices,
					PreLineFunctionName = "ShowUIForDecision",
				},

			},
			SisyphusChat19 =
			{
				UseableOffSource = true,
				{ Cue = "/VO/Sisyphus_0020",
					Text = "Hullo Highness, you're looking well enough!" },
				{
					Text = "{#DialogueItalicFormat}Sisyphus furtively offers a choice of benefits.",
					Choices = PresetEventArgs.SisyphusBenefitChoices,
					PreLineFunctionName = "ShowUIForDecision",
				},

			},
			SisyphusChat20 =
			{
				UseableOffSource = true,
				RequiredTextLines = { "SisyphusGift06", },
				{ Cue = "/VO/Sisyphus_0021",
					Text = "Hey, Your Highness, how goes it, how is everything?" },
				{
					Text = "{#DialogueItalicFormat}Sisyphus furtively offers a choice of benefits.",
					Choices = PresetEventArgs.SisyphusBenefitChoices,
					PreLineFunctionName = "ShowUIForDecision",
				},

			},
			SisyphusChat21 =
			{
				UseableOffSource = true,
				RequiredTextLines = { "SisyphusGift06", },
				{ Cue = "/VO/Sisyphus_0022",
					Text = "I have to say it's good to see a friendly face!" },
				{
					Text = "{#DialogueItalicFormat}Sisyphus furtively offers a choice of benefits.",
					Choices = PresetEventArgs.SisyphusBenefitChoices,
					PreLineFunctionName = "ShowUIForDecision",
				},

			},
			SisyphusChat22 =
			{
				UseableOffSource = true,
				RequiredTextLines = { "SisyphusGift06", },
				{ Cue = "/VO/Sisyphus_0023",
					Text = "Always a pleasure, Highness, you take care out there." },
				{
					Text = "{#DialogueItalicFormat}Sisyphus furtively offers a choice of benefits.",
					Choices = PresetEventArgs.SisyphusBenefitChoices,
					PreLineFunctionName = "ShowUIForDecision",
				},

			},
			SisyphusChat23 =
			{
				UseableOffSource = true,
				RequiredTextLines = { "SisyphusGift06", },
				{ Cue = "/VO/Sisyphus_0024",
					Text = "Here's my best friend in all the Underworld, how goes it, Prince?" },
				{
					Text = "{#DialogueItalicFormat}Sisyphus furtively offers a choice of benefits.",
					Choices = PresetEventArgs.SisyphusBenefitChoices,
					PreLineFunctionName = "ShowUIForDecision",
				},

			},
			SisyphusChat24 =
			{
				UseableOffSource = true,
				RequiredTextLines = { "SisyphusGift06", },
				{ Cue = "/VO/Sisyphus_0025",
					Text = "Glad you made it all this way, Prince Z." },
				{
					Text = "{#DialogueItalicFormat}Sisyphus furtively offers a choice of benefits.",
					Choices = PresetEventArgs.SisyphusBenefitChoices,
					PreLineFunctionName = "ShowUIForDecision",
				},

			},
		},

		GiftTextLineSets =
		{
			SisyphusGift01 =
			{
				PlayOnce = true,
				{ Cue = "/VO/ZagreusHome_0120", Portrait = "Portrait_Zag_Default_01", Speaker = "CharProtag",
					PreLineAnim = "ZagreusTalkDenialStart", PreLineAnimTarget = "Hero",
					Text = "Hey, sir, thought that this might ease your burden for a while." },
				{ Cue = "/VO/Sisyphus_0160",
					PreLineAnim = "ZagreusTalkDenialReturnToIdle", PreLineAnimTarget = "Hero",
					Text = "Now hold a moment, Highness, I cannot accept something like this -- not without giving back a little something in return, that is!" },
			},
			SisyphusGift02 =
			{
				PlayOnce = true,
				RequiredTextLines = { "SisyphusGift01", },
				{ Cue = "/VO/Sisyphus_0153",
					Text = "Oh, my, you're really giving that to me, there, Prince? But, I'm just, why would you...?" },
				{ Cue = "/VO/ZagreusField_0526", Portrait = "Portrait_Zag_Default_01", Speaker = "CharProtag",
					Text = "You better believe it, sir. Now you take care, be seeing you around." },
			},
			SisyphusGift03 =
			{
				PlayOnce = true,
				RequiredTextLines = { "SisyphusGift02", },
				{ Cue = "/VO/Sisyphus_0154",
					Text = "Why, Prince, you being serious right now, is that for me?" },
				{ Cue = "/VO/ZagreusField_0527", Portrait = "Portrait_Zag_Default_01", Speaker = "CharProtag",
					Text = "You deserve better, Sisyphus. This really isn't much, but maybe it'll help you while away the days. Nights. Whatever time it is." },
			},
			SisyphusGift04 =
			{
				PlayOnce = true,
				RequiredTextLines = { "SisyphusGift03", },
				{ Cue = "/VO/Sisyphus_0155",
					Text = "Wow, Your Highness, you, you really shouldn't have. Thank you for not forgetting about me." },
				{ Cue = "/VO/ZagreusField_0528", Portrait = "Portrait_Zag_Default_01", Speaker = "CharProtag",
					Text = "You're always a sight for sore eyes out here, Sisyphus. Thanks for always believing in me." },
			},
			SisyphusGift05=
			{
				PlayOnce = true,
				RequiredTextLines = { "SisyphusGift04", },
				{ Cue = "/VO/Sisyphus_0156",
					Text = "I'm really very flattered, Highness! You didn't have to get me anything, I mean, your company's more than enough for me!" },
				{ Cue = "/VO/ZagreusHome_0523", Portrait = "Portrait_Zag_Default_01", Speaker = "CharProtag",
					Text = "I figured you could do with something more than that this time around, good sir." },
			},
			SisyphusGift06 =
			{
				PlayOnce = true,
				RequiredTextLines = { "SisyphusGift05", },
				{ Cue = "/VO/Sisyphus_0157",
					Text = "Oh but this is just too much for me, Your Highness, thank you, really. I don't know how I can ever repay you." },
				{ Cue = "/VO/ZagreusHome_0524", Portrait = "Portrait_Zag_Default_01", Speaker = "CharProtag",
					Text = "How about you keep on helping me not die as quickly as I might have otherwise, deal?" },
			},
			SisyphusGift07 =
			{
				PlayOnce = true,
				RequiredTextLines = { "SisyphusGift06", },
				{ Cue = "/VO/Sisyphus_0158",
					Text = "Wait, really, this, this is for me, you mean it, Prince? I mean, I won't say no, I can't say no to such a thing, so, thank you! Thank you kindly." },
				{ Cue = "/VO/ZagreusHome_0525", Portrait = "Portrait_Zag_Default_01", Speaker = "CharProtag",
					Text = "You're more than welcome, sir. For all you've done for me, it's the least I could do." },
			},
			SisyphusGift08 =
			{
				PlayOnce = true,
				RequiredTextLines = { "SisyphusGift07", },
				{ Cue = "/VO/Sisyphus_0159", PreLineWait = 0.35,
					Text = "...I'm really rather speechless, Your Highness. I'm just a shade doing my time. I don't deserve your generosity." },
				{ Cue = "/VO/ZagreusHome_0526", Portrait = "Portrait_Zag_Default_01", Speaker = "CharProtag",
					Text = "Come on, sir, what's a priceless bottle of the nectar of the gods between friends?" },
			},
		},

		GiftGivenVoiceLines =
		{
			BreakIfPlayed = true,
			PreLineWait = 1.0,
			PlayFromTarget = true,

			-- Thanks for that, sir.
			{ Cue = "/VO/ZagreusHome_0320" },
		},

		CharacterInteractions =
		{
			Rescue =
			{
				VoiceLines =
				{
					BreakIfPlayed = true,
					RandomRemaining = true,
					PreLineWait = 0.4,

					-- Sure thing!
					{ Cue = "/VO/Sisyphus_0038" },
					-- You got it.
					{ Cue = "/VO/Sisyphus_0039" },
					-- Say no more!
					{ Cue = "/VO/Sisyphus_0040" },
					-- Easy does it!
					{ Cue = "/VO/Sisyphus_0041" },
					-- Good choice!
					{ Cue = "/VO/Sisyphus_0042" },
					-- A fine selection there!
					{ Cue = "/VO/Sisyphus_0043" },
					-- It's all yours!
					{ Cue = "/VO/Sisyphus_0044" },
					-- Sure, here you go!
					{ Cue = "/VO/Sisyphus_0045" },
					-- Good idea!
					{ Cue = "/VO/Sisyphus_0046" },
					-- Makes sense to me!
					{ Cue = "/VO/Sisyphus_0047" },
					-- Most excellent!
					{ Cue = "/VO/Sisyphus_0048" },
					-- Not to worry!
					{ Cue = "/VO/Sisyphus_0049" },
				},
			},
		},

		RepulseOnNearbyInvulnerableHit = 250,
		OnHitVoiceLines =
		{
			RandomRemaining = true,
			BreakIfPlayed = true,
			PreLineWait = 0.25,
			PlayFromTarget = true,
			CooldownTime = 7,

			-- Uh, Prince?
			{ Cue = "/VO/Sisyphus_0064" },
			-- Nice try, there!
			{ Cue = "/VO/Sisyphus_0065" },
			-- No use in that.
			{ Cue = "/VO/Sisyphus_0066" },
			-- Already dead here, Prince.
			{ Cue = "/VO/Sisyphus_0067" },
			-- Don't bother, Prince.
			{ Cue = "/VO/Sisyphus_0068" },
			-- Come on, now.
			{ Cue = "/VO/Sisyphus_0069" },
			-- Oh come now.
			{ Cue = "/VO/Sisyphus_0070" },
			-- Why bother.
			{ Cue = "/VO/Sisyphus_0071" },
			-- Try all you like!
			{ Cue = "/VO/Sisyphus_0072" },
			-- Very funny, Prince.
			{ Cue = "/VO/Sisyphus_0073" },
			-- Oof, got me good there!
			{ Cue = "/VO/Sisyphus_0074" },
			-- Nope, can't feel a thing.
			{ Cue = "/VO/Sisyphus_0075" },
			-- That's it, let all out.
			{ Cue = "/VO/Sisyphus_0076" },
		},
	},

	NPC_3DGhostAlt =
	{
		InheritFrom = { "NPC_Neutral" },

		--UseText = "UseTalkToChildGhost",
		Groups = { "NPCS", "3DGhosts" },

		ActivateRequirements =
		{
			RequiredFalseFlags = { "KioskMode", "InFlashback" },
			--RequiredMinCompletedRuns = 1,
		},

		InteractTextLineSets = { }
	}
}

OverwriteTableKeys( EnemyData, UnitSetData.NPCs )