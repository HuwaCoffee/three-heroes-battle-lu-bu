DeathLoopData =
{
	DeathArea =
	{
		ZoomFraction = 0.75,
		ZoomLerpTime = 4.0,
		CameraZoomWeights =
		{
			[40001] = 1.0,
			[210380] = 1.2,
			[50002] = 1.3,
		},
		SoftClamp = 0.75,
		FullscreenEffectGroup = "LoungeHider_01",

		ShowResourceUIOnly = true,

		IgnoreStemMixer = true,
		AmbientMusicLowPass = 0.0,
		AmbientMusicVolume = 1.0,
		RemoveDashFireFx = true,

		ExpressiveAnimation = "ZagreusExpressiveFlip",

		DistanceTriggers =
		{
			-- Hidden Inspect Point
			{
				TriggerObjectType = "InspectPoint", WithinDistance = 300, AlphaObjectIn = "Self", Repeat = true, RemoveNotifiedIds = true,
			},
			-- Lounge Closed
			{
				TriggerGroup = "LoungeReveal_01", WithinDistance = 6000, DeleteGroup = "LoungeReveal_01",
				RequiredMinCompletedRuns = 4,
				RequiredFalseFlags = { "InFlashback", },
			},
			-- Lounge Open VO
			{
				TriggerObjectType = "HouseTableRound01", WithinDistance = 425,
				RequiredMinCompletedRuns = 4,
				RequiredFalseFlags = { "InFlashback", },
				VoiceLines =
				{
					-- Hey the lounge is open.
					PreLineWait = 0.1,
					{ Cue = "/VO/ZagreusHome_0457", PlayOnce = true },
				},
			},
			-- Top Hall Dim
			{
				TriggerGroup = "TopHallUnDim", WithinDistance = 300, FunctionName = "UnDimTopHall", Repeat = true,
			},
			{
				TriggerGroup = "TopHallDim", WithinDistance = 400, FunctionName = "DimTopHall", Repeat = true,
			},
			-- LoungeDim
			{
				TriggerGroup = "LoungeUnDim", WithinDistance = 450, FunctionName = "UnDimLounge", Repeat = true,
				RequiredMinCompletedRuns = 4,
			},
			{
				TriggerGroup = "LoungeDim", WithinDistance = 650, FunctionName = "DimLounge", Repeat = true,
				RequiredMinCompletedRuns = 4,
			},

			-- Ghosts
			{
				TriggerGroup = "Ghost3D", WithinDistance = 900, FunctionName = "GhostExpressiveEmote", Repeat = true,
			},
			-- Hades
			{
				TriggerObjectType = "NPC_Hades_01", WithinDistance = 1500, ScaleY = 0.75, RequiredCompletedRuns = 0, LockToCharacter = true,
				TriggerOnceThisRun = true, SetFlagTrue = "MetHades",
				-- Stinger = "/Music/HadesTheme",
				Stinger = "/Leftovers/World Sounds/MapZoomInShortHigh",
				VoiceLines =
				{
					-- Back already?
					{ Cue = "/VO/Hades_0087", PreLineWait = 0.35, RequiredCompletedRuns = 0, PlayOnceThisRun = true, },
				},
			},
			{
				TriggerObjectType = "NPC_Hades_01", WithinDistance = 1100, ScaleY = 0.5, RequiredMinCompletedRuns = 1,
				TriggerOnceThisRun = true,
				VoiceLines =
				{
					{
						RandomRemaining = true,
						BreakIfPlayed = true,
						RequiresRunCleared = true,
						PreLineWait = 0.35,

						-- Congratulations...!
						{ Cue = "/VO/Hades_0216" },
						-- Congratulations, boy.
						{ Cue = "/VO/Hades_0217" },
						-- He's finally returned.
						{ Cue = "/VO/Hades_0218" },
						-- Welcome home, boy!
						{ Cue = "/VO/Hades_0219" },
					},
					{
						BreakIfPlayed = true,
						RandomRemaining = true,
						PreLineWait = 0.35,

						-- <Laughter>
						{ Cue = "/VO/Hades_0072" },
						-- <Laughter>
						-- { Cue = "/VO/Hades_0073" },
						-- <Laughter>
						{ Cue = "/VO/Hades_0074" },
						-- <Laughter>
						{ Cue = "/VO/Hades_0075" },
						-- <Laughter>
						{ Cue = "/VO/Hades_0076" },
						-- <Sigh>
						{ Cue = "/VO/Hades_0077" },
						-- <Groan>
						{ Cue = "/VO/Hades_0078" },
						-- <Scoffing>
						{ Cue = "/VO/Hades_0079" },
						-- Unnngghhh...
						{ Cue = "/VO/Hades_0080" },
						-- Urrnnggghhh....
						{ Cue = "/VO/Hades_0081" },
						-- Back again, hm?
						{ Cue = "/VO/Hades_0082" },
						-- <Tsk, tsk, tsk, tsk> Too bad, boy.
						{ Cue = "/VO/Hades_0083" },
						-- Hrrnn?
						{ Cue = "/VO/Hades_0084" },
						-- Euugghh...
						{ Cue = "/VO/Hades_0085" },
						-- Back already?
						{ Cue = "/VO/Hades_0087" },
						-- Ahem.
						{ Cue = "/VO/Hades_0108" },
						-- Ahem?
						{ Cue = "/VO/Hades_0109" },
						-- Forget something again?
						{ Cue = "/VO/Hades_0110" },
						-- Such a shame.
						{ Cue = "/VO/Hades_0111" },
						-- For shame.
						{ Cue = "/VO/Hades_0112" },
						-- Disgraceful.
						{ Cue = "/VO/Hades_0113" },
						-- Had enough yet?
						{ Cue = "/VO/Hades_0114" },
						-- Ah, tough luck.
						{ Cue = "/VO/Hades_0115" },
						-- Didn't hear you come in.
						{ Cue = "/VO/Hades_0116" },
						-- Psh.
						{ Cue = "/VO/Hades_0117" },
						-- You.
						{ Cue = "/VO/Hades_0118" },
						-- You again.
						{ Cue = "/VO/Hades_0119" },
						-- Pardon the interruption, everyone.
						{ Cue = "/VO/Hades_0120" },
						-- You never learn.
						{ Cue = "/VO/Hades_0121" },
						-- Look who's back.
						{ Cue = "/VO/Hades_0122" },
						-- Oh it's only you.
						{ Cue = "/VO/Hades_0123" },
					},
				},
			},
			-- Cerberus
			{
				TriggerObjectType = "NPC_Cerberus_01", WithinDistance = 500,
				TriggerOnceThisRun = true,
				VoiceLines =
				{
					-- whine
					-- { Cue = "/VO/CerberusWhineHappy" },
				},
			},
			-- Nyx
			{
				TriggerObjectType = "NPC_Nyx_01", WithinDistance = 500, RequiredCompletedRuns = 0,
				TriggerOnceThisRun = true,
				VoiceLines =
				{
					{
						BreakIfPlayed = true,
						RandomRemaining = true,
						SuccessiveChanceToPlay = 0.33,

						-- You have come home.
						{ Cue = "/VO/Nyx_0054" },
						-- Hmm.
						{ Cue = "/VO/Nyx_0052", RequiredPlayed = { "/VO/Nyx_0054" } },
						-- You are home.
						{ Cue = "/VO/Nyx_0055", RequiredPlayed = { "/VO/Nyx_0054" } },
						-- Haaaaah.
						-- { Cue = "/VO/Nyx_0053" },
						-- A welcome sight.
						-- { Cue = "/VO/Nyx_0056" },
					}
				},
			},
			-- Nyx Missing
			{
				TriggerGroup = "NyxMissingPoints",
				WithinDistance = 375,
				RequiredCompletedRuns = 3,
				RequiredFalseFlags = { "InFlashback", },
				VoiceLines =
				{
					BreakIfPlayed = true,
					RandomRemaining = true,
					UsePlayerSource = true,

					-- Wonder where Nyx went.
					{ Cue = "/VO/ZagreusHome_0452" },
				},
			},
			-- Achilles
			{
				TriggerObjectType = "NPC_Achilles_01", WithinDistance = 700, RequiredCompletedRuns = 0,
				TriggerOnceThisRun = true,
				VoiceLines =
				{
					{
						BreakIfPlayed = true,
						RandomRemaining = true,
						SuccessiveChanceToPlay = 0.5,

						-- You've returned.
						{ Cue = "/VO/Achilles_0007" },
						-- Hey, lad.
						{ Cue = "/VO/Achilles_0005", RequiredPlayed = { "/VO/Achilles_0007" }, },
						-- You're back.
						{ Cue = "/VO/Achilles_0006", RequiredPlayed = { "/VO/Achilles_0007" }, },
						-- A moment, lad?
						{ Cue = "/VO/Achilles_0008", RequiredPlayed = { "/VO/Achilles_0007" }, },
						-- Hail.
						{ Cue = "/VO/Achilles_0009", RequiredPlayed = { "/VO/Achilles_0007" }, },
						-- Hmm.
						{ Cue = "/VO/Achilles_0059", RequiredPlayed = { "/VO/Achilles_0007" }, },
						-- Be well.
						{ Cue = "/VO/Achilles_0060", RequiredPlayed = { "/VO/Achilles_0007" }, },
						-- Be strong.
						{ Cue = "/VO/Achilles_0061", RequiredPlayed = { "/VO/Achilles_0007" }, },
						-- Prince.
						{ Cue = "/VO/Achilles_0062", RequiredPlayed = { "/VO/Achilles_0007" }, },
						-- Your Highness.
						{ Cue = "/VO/Achilles_0063", RequiredPlayed = { "/VO/Achilles_0007" }, },
					}
				},
			},
			-- Orpheus
			{
				TriggerObjectType = "NPC_Orpheus_01", WithinDistance = 350,
				TriggerOnceThisRun = true,
				VoiceLines =
				{
					{
						PlayOnce = true,
						RequiredCompletedRuns = 15,
						UsePlayerSource = true,

						-- Orpheus, he's back.
						{ Cue = "/VO/ZagreusHome_0552" },
					},
					{
						BreakIfPlayed = true,
						RandomRemaining = true,
						ChanceToPlay = 0.4,
						SuccessiveChanceToPlay = 0.33,
						RequiresNullAmbientMusicId = true,

						-- Hello...!
						{ Cue = "/VO/Orpheus_0060", RequiredPlayed = { "/VO/Orpheus_0061" }, },
						-- Hello...
						{ Cue = "/VO/Orpheus_0061" },
						-- Hmm.
						{ Cue = "/VO/Orpheus_0062", RequiredPlayed = { "/VO/Orpheus_0061" }, },
						-- Ah.
						{ Cue = "/VO/Orpheus_0063", RequiredPlayed = { "/VO/Orpheus_0061" }, },
						-- Oh, um, hello.
						{ Cue = "/VO/Orpheus_0064", RequiredPlayed = { "/VO/Orpheus_0061" }, },
						-- Hello there.
						{ Cue = "/VO/Orpheus_0065", RequiredPlayed = { "/VO/Orpheus_0061" }, },
						-- Zagreus.
						-- { Cue = "/VO/Orpheus_0091", RequiredPlayed = { "/VO/Orpheus_0061" }, },
						-- Zagreus?
						-- { Cue = "/VO/Orpheus_0092", RequiredPlayed = { "/VO/Orpheus_0061" }, },
						-- Hello my friend.
						{ Cue = "/VO/Orpheus_0093", RequiredPlayed = { "/VO/Orpheus_0061" }, },
						-- Hello friend.
						{ Cue = "/VO/Orpheus_0094", RequiredPlayed = { "/VO/Orpheus_0061" }, },
						-- Greetings.
						{ Cue = "/VO/Orpheus_0095", RequiredPlayed = { "/VO/Orpheus_0061" }, },
					},
				},
			},
			-- Meg
			{
				TriggerObjectType = "NPC_FurySister_01", WithinDistance = 500,
				TriggerOnceThisRun = true,
				VoiceLines =
				{
					{
						BreakIfPlayed = true,
						RandomRemaining = true,
						SuccessiveChanceToPlay = 0.5,

						-- Tsch...
						{ Cue = "/VO/MegaeraHome_0053" },
						-- You...
						{ Cue = "/VO/MegaeraHome_0054" },
						-- Rnnggh...
						{ Cue = "/VO/MegaeraHome_0055", RequiredFalseTextLines = { "MegaeraGift05" } },
						-- Go away.
						{ Cue = "/VO/MegaeraHome_0056", RequiredFalseTextLines = { "MegaeraGift05" } },
						-- Hmph.
						{ Cue = "/VO/MegaeraHome_0057" },
						-- Zagreus.
						{ Cue = "/VO/MegaeraHome_0058", RequiredTextLines = { "MegaeraGift05" } },
						-- You're back.
						{ Cue = "/VO/MegaeraHome_0059", RequiredTextLines = { "MegaeraGift05" } },
						-- You're back?
						{ Cue = "/VO/MegaeraHome_0060", RequiredTextLines = { "MegaeraGift05" } },
						-- Hmm.
						{ Cue = "/VO/MegaeraHome_0061", RequiredTextLines = { "MegaeraGift05" } },
					}
				},
			},
		},

		StartUnthreadedEvents =
		{
			{
				FunctionName = "ActivateRotatingNPCs",
				GameStateRequirements =
				{
					RequiredFalseFlags = { "InFlashback", },
				},
				Args =
				{
					Ids = { 370006, 393477, 393478 },
				},
			},
			-- before lounge opens
			{
				FunctionName = "ActivateRotatingNPCs",
				GameStateRequirements =
				{
					RequiredFalseFlags = { "InFlashback", },
					RequiredMaxCompletedRuns = 3,
				},
				Args =
				{
					Types =
					{
						"NPC_Hypnos_01",
						-- "NPC_Hades_01",
						"NPC_Cerberus_01",
						"NPC_Nyx_01",
						"NPC_Achilles_01",
						-- "NPC_Dusa_01",
						-- "NPC_Orpheus_01",
						"NPC_FurySister_01",
						-- "TrainingMelee",
					},
					ActivationCapMin = 3,
					ActivationCapMax = 5,
				},
			},
			-- after lounge opens, before orpheus
			{
				FunctionName = "ActivateRotatingNPCs",
				GameStateRequirements =
				{
					RequiredFalseFlags = { "InFlashback", },
					RequiredMinCompletedRuns = 4,
					RequiredMaxCompletedRuns = 6,
				},
				Args =
				{
					Types =
					{
						"NPC_Hypnos_01",
						-- "NPC_Hades_01",
						"NPC_Cerberus_01",
						"NPC_Nyx_01",
						"NPC_Achilles_01",
						"NPC_Dusa_01",
						-- "NPC_Orpheus_01",
						"NPC_FurySister_01",
						-- "TrainingMelee",
					},
					ActivationCapMin = 3,
					ActivationCapMax = 5,
				},
			},
			-- after orpheus
			{
				FunctionName = "ActivateRotatingNPCs",
				GameStateRequirements =
				{
					RequiredFalseFlags = { "InFlashback", },
					RequiredMinCompletedRuns = 7,
				},
				Args =
				{
					Types =
					{
						"NPC_Hypnos_01",
						-- "NPC_Hades_01",
						"NPC_Cerberus_01",
						"NPC_Nyx_01",
						"NPC_Achilles_01",
						"NPC_Dusa_01",
						"NPC_Orpheus_01",
						"NPC_FurySister_01",
						-- "TrainingMelee",
					},
					ActivationCapMin = 3,
					ActivationCapMax = 6,
				},
			},
			{
				FunctionName = "ActivatePrePlacedObstacles",
				Args =
				{
					Groups = { "GhostWorker", "GhostLine", "GhostPatrol", "GhostBarPatrons" },
				},
				GameStateRequirements =
				{
					RequiredFalseFlags = { "InFlashback", },
				},
			},
			{
				FunctionName = "ActivateOneOfAPrePlacedGroupSet",
				Args =
				{
					ActivationChance = 0.7,
					Groups = { "GhostEavesdropA", "GhostEavesdropB", "GhostEavesdropC", "GhostEavesdropD", "GhostEavesdropE", "GhostEavesdropF" },
				},
				GameStateRequirements =
				{
					--RequiredMinCompletedRuns = 1,
					RequiredFalseFlags = { "InFlashback", },
				},
			},
			{
				FunctionName = "UnlockDeathAreaInteractbles",
				Args = {},
			},
			{
				FunctionName = "CheckConversations",
				Args = {},
			},
			{
				FunctionName = "DisableWeapons",
				Args = {},
			},
			{
				FunctionName = "CheckDashOverride",
				Args = {},
			},
		},

		ThreadedEvents =
		{
			{
				FunctionName = "FlashbackLeftBedroom",
				Args = {},
				GameStateRequirements =
				{
					RequiredTrueFlags = { "InFlashback" },
				}
			},
			{
				-- Hallway workers
				FunctionName = "PatrolPath",
				Args =
				{
					GroupName = "GhostWorker",
					NewGroupName= "ActiveGhosts",
					RemoveFromGroup = true,
					AddToGroup = true,
					MaxPatrols = 10,
					SendPatrolInterval = 0.1,
					SpeedMin = 120,
					SpeedMax = 180,
					Loop = true,
					Path =
					{

						{ Id = 393497, OffsetRadius = 200 },
						{
							Branch =
							{
								{
									{ Id = 393491, OffsetRadius = 30, },
									{
										Branch =
										{
											{
												{ Id = 393499, OffsetRadius = 10 },
												{ Id = 393485, OffsetRadius = 10, PostArriveWait = 2, EmoteOnEnd = "StatusIconSmile" },
											},
											{
												{ Id = 393484, OffsetRadius = 100, },
												{ Id = 393483, OffsetRadius = 10, PostArriveWait = 4, EmoteOnEnd = "StatusIconSmile" },
												{ Id = 393484, OffsetRadius = 30, },
											},
											{
												{ Id = 393498, OffsetRadius = 10, PostArriveWait = 2, EmoteOnEnd = "StatusIconDisgruntled" },
											},
											{
												{ Id = 393493, OffsetRadius = 20, PostArriveWait = 2 },
											},
										},
									},
								},

								{
									{ Id = 393492, OffsetRadius = 10 },
									{
										Branch =
										{
											{
												{ Id = 393494, OffsetRadius = 10, PostArriveWait = 4 },
											},
											{
												{ Id = 393486, OffsetRadius = 50, },
												{
													Branch =
													{
														{
															{ Id = 393489, OffsetRadius = 10, PostArriveWait = 1.0 },
															{ Id = 393486, OffsetRadius = 10, PostArriveWait = 1.0 },

														},
														{
															{ Id = 393487, OffsetRadius = 10 },
															{ Id = 393488, OffsetRadius = 10, PostArriveWait = 3.0 },
															{ Id = 393487, OffsetRadius = 10 },
															{ Id = 393486, OffsetRadius = 10 },
														},
														{
															{ Id = 421074, OffsetRadius = 10 },
															{ Id = 393490, OffsetRadius = 10, PostArriveWait = 2.0 },
															{ Id = 421074, OffsetRadius = 10 },
															{ Id = 393486, OffsetRadius = 10 },
														},
														{
															{ Id = 421072, OffsetRadius = 10, PostArriveWait = 2.0, MinUseInterval = 2.0, EmoteOnEnd = "StatusIconSmile" },
															{ Id = 393486, OffsetRadius = 10 },
														},
													},
												},
											},
										},
									},
								},
							},
						},
					},
				},
			},
			{
				-- Hades line
				FunctionName = "PatrolPath",
				Args =
				{
					GroupName = "GhostLine",
					NewGroupName= "ActiveGhosts",
					RemoveFromGroup = true,
					AddToGroup = true,
					MaxPatrols = 80,
					SendPatrolInterval = 0.1,
					SpeedMin = 30,
					SpeedMax = 80,
					Loop = true,
					Path =
					{
						{ Id = 393482, OffsetRadius = 10, SpeedMin = 4, SpeedMax = 8, },
						{
							Id = 393481,
							MinUseInterval = 2.1,
							--MinUseInterval = 12,
							SpeedMin = 200,
							SpeedMax = 250,

							-- Judgement Sequence // this turns on the V/O lines, the MinUseInterval, PostArriveWait and DestroyOnEnd values need to be flipped
							-- HadesJudgement = true,
							HadesJudgementPositiveChance = 0.3,

							JudgeSummoningPreWait = 0.1,
							JudgeSummoningPostWait = 0.5,
							JudgeAddressingPreWait = 0.2,
							JudgeAddressingPostWait = 1.0,

							GhostPreCaseWait = 0.4,
							GhostCaseEmotes = { "StatusIconFear", "StatusIconDisgruntled", "StatusIconEmbarassed" },

							JudgeListeningChance = 0.3,
							JudgeListeningPreWait = 0.2,
							JudgeListeningPostWait = 1.5,

							JudgePositiveVerdictPreWait = 1.0,
							JudgePositiveVerdictPostWait = 1.0,

							JudgeNegativeVerdictPreWait = 1.0,
							JudgeNegativeVerdictPostWait = 1.0,

							PostArriveWait = 2.0,
							--PostArriveWait = 0.1,
							DestroyOnEnd = true,
						},
						--{ Id = 421083, OffsetRadius = 10, SpeedMin = 100, SpeedMax = 150, DestroyOnEnd = true },
					},
				},
			},

			{
				--FunctionName = "HiFiGhostPatrol",
				--Args = { },
				--GameStateRequirements = { },

				FunctionName = "PatrolPath",
				Args =
				{
					GroupName = "3DGhosts",
					NewGroupName= "Active3DGhosts",
					RemoveFromGroup = true,
					AddToGroup = true,
					MaxPatrols = 1,
					SendPatrolInterval = 2.0,
					SpeedMin = 40,
					SpeedMax = 80,
					Loop = true,
					Path =
					{
						{ Id = 391307, MinUseInterval = 7.0, SpeedMin = 20, SpeedMax = 20, PostArriveWait = 5.0, AnimateOnEnd = "3DGhostAltFidget", },
					},
				},
			},
		},

		UnthreadedEvents =
		{

		},

		RushMaxRangeOverride = 200,

		InspectPoints =
		{
			[391473] =
			{
				RequiredFalseFlags = { "InFlashback" },
				UseText = "UseGhostInspectPoint",
				RequiredMinCompletedRuns = 1,
			},

			-- misc inspect points
			[370016] =
			{
				PlayOnce = true,
				UseText = "UseExamineMisc",
				RequiredFalseFlags = { "InFlashback", },
				InteractTextLineSets =
				{
					InspectHouse01 =
					{
						-- You know I can hear you, old man.
						EndCue = "/VO/ZagreusHome_0339",
						EndWait = 0.3,
						{ Cue = "/VO/Storyteller_0119",
							Text = "{#DialogueItalicFormat}The House of Hades: That dark and lavishly appointed lair of the Underworld's King is home not just to him, but to his willful progeny." },
					},
				},
			},
			[421076] =
			{
				PlayOnce = true,
				UseText = "UseExamineMisc",
				RequiredFalseFlags = { "InFlashback", },
				RequiredMinCompletedRuns = 1,
				RequiredMaxCompletedRuns = 3,
				InteractTextLineSets =
				{
					InspectLoungeClosed01 =
					{
						-- Least we can look forward to the grand reopening.
						-- Cerberus destroyed the lounge again?
						EndCue = "/VO/ZagreusHome_0409",
						EndWait = 0.3,
						{ Cue = "/VO/Storyteller_0192",
							Text = "{#DialogueItalicFormat}What once was a small lounging area within the House of Hades now is sealed off, in utter shambles since the multi-headed Cerberus tore the space apart, mourning the missing Prince." },
					},
				},
			},
			[391577] =
			{
				PlayOnce = true,
				UseText = "UseExamineMisc",
				RequiredMinCompletedRuns = 3,
				RequiredFalseFlags = { "InFlashback", },
				InteractTextLineSets =
				{
					InspectShades01 =
					{
						-- I listen!
						EndCue = "/VO/ZagreusHome_0265",
						EndWait = 0.35,
						{ Cue = "/VO/Storyteller_0157",
							Text = "{#DialogueItalicFormat}Shades of the dead mill constantly within the House, complaining of their woes, and seeking audience from any who would listen." },
					},
				},
			},
			[391576] =
			{
				PlayOnce = true,
				UseText = "UseExamineMisc",
				RequiredMinCompletedRuns = 5,
				RequiredFalseFlags = { "InFlashback", },
				InteractTextLineSets =
				{
					InspectLoungeOpen01 =
					{
						-- It's better than nothing.
						EndCue = "/VO/ZagreusHome_0264",
						EndWait = 0.35,
						{ Cue = "/VO/Storyteller_0156",
							Text = "{#DialogueItalicFormat}The lounging area within the House of Hades is a dismal place to be, in spite of its intended purpose to enliven the House's grim inhabitants." },
					},
				},
			},
			[370001] =
			{
				PlayOnce = true,
				UseText = "UseExamineMisc",
				Hidden = true,
				RequiredMinCompletedRuns = 4,
				RequiredFalseFlags = { "InFlashback", },
				InteractTextLineSets =
				{
					InspectCellar01 =
					{
						{ Cue = "/VO/Storyteller_0113",
							Text = "{#DialogueItalicFormat}Lord Hades' wine cellar... few are those to have a taste of that intoxicating vintage, and fewer still know how to get inside." },
						{ Cue = "/VO/ZagreusHome_0068", Speaker = "PlayerUnit", Portrait = "Portrait_Zag_Default_01",
							Text = "Now if only I knew how to open one of these damned casks, things might get a little brighter around here." },
					},
				},
			},

			-- Flashback
			[391518] =
			{
				PlayOnce = true,
				UseText = "UseExamineMisc",
				RequiredTrueFlags = { "InFlashback", },
				RequiredTextLines = { "Flashback01" },
				InspectMoveIds =
				{
					[391553] = 391558,
					--[391571] = 391571,
				},
				InteractTextLineSets =
				{
					Flashback02 =
					{
						PlayOnce = true,
						-- I said, shut up, old man!
						EndCue = "/VO/ZagreusHome_0177",
						EndWait = 0.35,
						{ Cue = "/VO/Storyteller_0132", PostLineFunctionName = "AdvanceFlashback",
							UseableOffIds = { 391473 },
							FadeOutIds = { 391473 },
							Text = "{#DialogueItalicFormat}He ventures toward the stately throne of his Lord Father, half-expecting to be caught, but ill-expecting what he is about to find." },
					},
				},
			},
			[391542] =
			{
				PlayOnce = true,
				UseText = "UseExamineMisc",
				RequiredTrueFlags = { "InFlashback", },
				RequiredTextLines = { "Flashback02" },
				InspectMoveIds =
				{
					--[391553] = 391558,
					[391571] = 391470,
				},
				InteractTextLineSets =
				{
					Flashback03 =
					{
						PlayOnce = true,
						-- I'm not listening!
						EndCue = "/VO/ZagreusHome_0335",
						EndWait = 0.4,
						{ Cue = "/VO/Storyteller_0133", PostLineFunctionName = "AdvanceFlashback",
							Text = "{#DialogueItalicFormat}He does not know exactly what he seeks. He only knows that something always has felt off to him, that he does not belong. Who is he, really? Lord Hades never would indulge such questions. So, Prince Zagreus would find out for himself." },
					},
				},
			},
			[391517] =
			{
				PlayOnce = true,
				UseText = "UseExamineMisc",
				RequiredTrueFlags = { "InFlashback", },
				RequiredTextLines = { "Flashback03" },
				InteractTextLineSets =
				{
					Flashback04 =
					{
						PlayOnce = true,
						{ Cue = "/VO/Storyteller_0134", PostLineFunctionName = "AdvanceFlashback",
							Text = "{#DialogueItalicFormat}He rifles through his Lord Father's possessions. There is not much of any import there. Ledgers and administrative paperwork. Correspondence from Olympus which he had ignored. No trace of any reference to his son." },
					},
				},
			},
			[391544] =
			{
				PlayOnce = true,
				UseText = "UseExamineMisc",
				RequiredTrueFlags = { "InFlashback", },
				RequiredTextLines = { "Flashback04" },
				InspectMoveIds =
				{
					[391553] = 391560,
					[391571] = 420897,
				},
				InteractTextLineSets =
				{
					Flashback05 =
					{
						PlayOnce = true,
						{ Cue = "/VO/Storyteller_0135", EndSecretMusic = true, SecretMusic = "/Music/MusicHadesReset2_MC", SecretMusicSection = 0, SecretMusicActiveStems = { "Guitar", }, SecretMusicMutedStems = { "Drums", "Bass" },
							Text = "{#DialogueItalicFormat}But then, there is the note... written finely in a hand and voice the likes of which the Prince had never seen or heard." },
						{ Cue = "/VO/Persephone_0002",
							Text = "{#DialogueItalicFormat}'Hades: I can no longer tolerate my life here in this place. So, I am leaving, even if it kills me. I won't be returning to Olympus. If there is a place where I belong in this world, it must be somewhere between heaven and hell. Perhaps it's on the coast and has a little garden. Take care of Cerberus; I shall miss him.  --Persephone'" },
						{ Cue = "/VO/Storyteller_0125",
							Text = "{#DialogueItalicFormat}Thus did Prince of the Underworld Zagreus absorb the contents of this hidden letter, written in his mother's hand." },
						{ Cue = "/VO/ZagreusHome_0178", StartSound = "/Leftovers/SFX/TextReveal", Speaker = "PlayerUnit", Portrait = "Portrait_Zag_Serious_01", EndSecretMusic = true,
							Text = "His mother's hand, my mother's hand, wait, what...? You're saying this Persephone, that she's... my mother...? But, but Father always said, that Nyx was my... that liar. He lied to me, they both did. All my life!" },
						{ Cue = "/VO/Storyteller_0126ALT", PostLineFunctionName = "AdvanceFlashback", PostLineSecretMusic = "/Music/MainTheme",
							Text = "{#DialogueItalicFormat}Uhhh erm thus did the Prince discover, inadvertently, the well-kept truth about his lineage. Entirely by chance, this did occur...." },
					},
				},
			},
			[391515] =
			{
				PlayOnce = true,
				UseText = "UseExamineMisc",
				RequiredTrueFlags = { "InFlashback", },
				RequiredTextLines = { "Flashback05" },
				InspectMoveIds =
				{
					[391553] = 420900,
					[391571] = 420899,
				},
				InteractTextLineSets =
				{
					Flashback06 =
					{
						PlayOnce = true,
						{ Cue = "/VO/Storyteller_0128ALT", PostLineFunctionName = "AdvanceFlashback",
							Text = "{#DialogueItalicFormat}Persephone... the one-time Queen of all the Underworld... where had she gone, and why? Engulfed by newfound questions and his rage, the Prince decided to confront his Lord and Master." },
					},
				},
				OnUsedFunctionName = "ActivatePrePlaced",
				OnUsedFunctionArgs =
				{
					Types = { "NPC_Nyx_01", },
					CheckConversations = true,
				},
			},
		},

		ObstacleData =
		{
			[391697] =
			{
				OnUsedGameStateRequirements =
				{
					RequiredFalseFlags = { "InFlashback", },
				},
				OnUsedFunctionName = "DeathAreaSwitchRoom",
				OnUsedFunctionArgs = { Name = "DeathAreaBedroom", HeroStartPoint = 40009, HeroEndPoint = 40012, },
				InteractDistance = 100,
				AutoActivate = true,
			},
			[210075] =
			{
				UseText = "UseChair",
				UseSound = "/Leftovers/World Sounds/CaravanCreak",
				ShakeSelf = true,
				OnUsedGlobalVoiceLines = "TakeASeatVoiceLines",
				InteractDistance = 110,
				InteractOffsetY = 10,
			},
			[210353] =
			{
				UseText = "UseChair",
				UseSound = "/Leftovers/World Sounds/CaravanCreak",
				ShakeSelf = true,
				OnUsedGlobalVoiceLines = "TakeASeatVoiceLines",
				InteractDistance = 110,
				InteractOffsetY = 10,
			},

			[210029] =
			{
				-- Locked Door
				UseText = "UseLockedDoor",
				UseSound = "/Leftovers/World Sounds/CaravanJostle2",
				ShakeSelf = true,
				InteractDistance = 190,
				InteractOffsetX = 60,
				InteractOffsetY = 30,
				OnUsedGlobalVoiceLines = "LockedHouseDoorVoiceLines",
			},

			[391671] =
			{
				-- Locked Door
				UseText = "UseLockedDoor",
				UseSound = "/Leftovers/World Sounds/CaravanJostle2",
				ShakeSelf = true,
				InteractDistance = 190,
				InteractOffsetX = 60,
				InteractOffsetY = 30,
				OnUsedGlobalVoiceLines = "LockedHouseDoorVoiceLines",
			},
		}
	},

	DeathAreaBedroom =
	{
		ZoomFraction = 1.0,
		SoftClamp = 0.75,

		AmbientMusicLowPass = 1.0,
		AmbientMusicVolume = 1.0,
		MusicMutedStems = { "Drums", },
		MusicMutedStemsDuration = 0.0,

		RemoveDashFireFx = true,
		IgnoreStemMixer = true,
		IntroSequenceDuration = 0.5,
		DebugOnly = true,
		LinkedRoom = "RoomOpening",
		NoAutoEquip = true,
		ShowResourceUIOnly = true,
		FullscreenEffectGroup = "Foreground_01",

		LegalEncounters = { "Empty", },

		ReverbValue = 2.0,

		ExpressiveAnimation = "ZagreusExpressiveFlip",

		CheckObjectives = { "MetaPrompt", "BedPrompt" },

		StartUnthreadedEvents =
		{
			{ FunctionName = "ActivateConditionalItems" },
		},
		UnthreadedEvents =
		{
			{
				FunctionName = "DisableWeapons",
				Args = {},
			},
			{
				FunctionName = "RemoveLastAwardTrait",
				Args = {},
			}
		},
		ObstacleData =
		{
			[420897] =
			{
				OnUsedFunctionName = "DeathAreaSwitchRoom",
				OnUsedFunctionArgs = { Name = "RoomPreRun", HeroStartPoint = 40009, HeroEndPoint = 40012, },
				InteractDistance = 150,
				AutoActivate = true,
			},
			[390197] =
			{
				UseText = "UseExamineMisc",
			},
			[420896] =
			{
				OnUsedFunctionName = "DeathAreaSwitchRoom",
				OnUsedFunctionArgs = { Name = "DeathArea", HeroStartPoint = 390004, HeroEndPoint = 390002 },
				InteractDistance = 100,
				AutoActivate = true,
			},
			[310036] =
			{
				InteractDistance = 200,
				UseText = "UseBed",
				UseSound = "/Leftovers/World Sounds/CaravanCreak",
				ShakeSelf = true,
				OnUsedGlobalVoiceLines = "TakeASeatVoiceLines",
				OnUsedTextLineSets =
				{
					Flashback_Mother_01 =
					{
						UseableOffSource = true,
						PlayOnce = true,
						RequiredTrueFlags = { "AllowFlashback" },
						-- Mischief, me? I was just going to have a little look through Father's stuff.
						EndCue = "/VO/ZagreusHome_0175",
						EndWait = 0.35,
						{
							StartSound = "/Leftovers/Menu Sounds/EmoteExcitement", PreLineFunctionName = "SetupFlashback", FadeOutTime = 0.5, FullFadeTime = 1, SetFlagTrue = "InFlashback", PostLineFunctionName = "AdvanceFlashback",
							UseableOffIds = { 390197, 390000, 310036, 370000, 390021, 390446, 390325, 420896, 420897, 420898, 421071, 421070, 421072, 421074, 390197 },
							FadeOutIds = { 390000, 390325, 390021, 391715, 391713, 391712, 391714, 420898, 310028, 310038, 310024, 390197, 390224, 390314, 421071, 421070, 421072, 421074 },
							Cue = "/VO/Storyteller_0162", PreLineWait = 1.5,
							Text = "{#DialogueItalicFormat}It is the dead of night, or the approximation of it in the realm of Hades. Prince of the Underworld Zagreus rises from a fitful slumber, with much mischief on his mind." },
					},
				},
			},
		},

		InspectPoints =
		{
			[420898] =
			{
				PlayOnceThisRun = true,
				UseText = "UseCosmetic",
				RequiredFalseFlags = { "InFlashback" },
				RequiredHasPendingCosmeticItems = true,
				OnUsedFunctionName = "RevealPendingItems",
			},
			[390000] =
			{
				PlayOnce = true,
				UseText = "UseExamineMisc",
				RequiredFalseFlags = { "InFlashback" },
				InteractTextLineSets =
				{
					InspectBedroom01 =
					{
						PlayOnce = true,
						-- "Oh come on, it's not that bad, is it?"
						EndCue = "/VO/ZagreusHome_0066",
						EndWait = 0.3,
						{ Cue = "/VO/Storyteller_0114",
							Text = "{#DialogueItalicFormat}The bedchambers of Prince Zagreus lie in a perpetual state of utter disarray, despite his Lord and master of the House repeatedly insisting that he pick everything up." },
					},
				},
			},

			-- Trojan arms
			[421072] =
			{
				RequiredCosmeticItemVisible = "HouseDagger01",
				PlayOnce = true,
				UseText = "UseExamineMisc",
				RequiredFalseFlags = { "InFlashback" },
				InteractTextLineSets =
				{
					InspectBedroom_TrojanArms =
					{
						PlayOnce = true,
						{ Cue = "/VO/Storyteller_0191",
							Text = "{#DialogueItalicFormat}The shattered weapons of the siege of Illion are now reduced to window-dressings in the Prince's ever-cluttered lair." },
						-- Bronze weapons... made crudely, but they had the right idea.
						EndCue = "/VO/ZagreusHome_0420",
						EndWait = 0.3,
					}
				}
			},

			-- Achilles poster
			[421071] =
			{
				RequiredCosmeticItemVisible = "HousePoster01",
				PlayOnce = true,
				UseText = "UseExamineMisc",
				RequiredFalseFlags = { "InFlashback" },
				InteractTextLineSets =
				{
					InspectBedroom_AchillesPoster =
					{
						PlayOnce = true,
						{ Cue = "/VO/Storyteller_0189",
							Text = "{#DialogueItalicFormat}The valor of the great-hearted Achilles is immortalized upon the Prince's wall, as though it might stir up more courage from within." },
						-- Achilles must have been incredible back when he was alive.
						EndCue = "/VO/ZagreusHome_0418",
						EndWait = 0.3,
					}
				}
			},

			-- Aphrodite poster
			[421070] =
			{
				RequiredCosmeticItemVisible = "HousePoster02",
				PlayOnce = true,
				UseText = "UseExamineMisc",
				RequiredFalseFlags = { "InFlashback" },
				InteractTextLineSets =
				{
					InspectBedroom_AphroditePoster =
					{
						PlayOnce = true,
						{ Cue = "/VO/Storyteller_0190",
							Text = "{#DialogueItalicFormat}The visage of the goddess Aphrodite now adorns the Prince's bedchambers, perhaps to provide consolation after when next he dies." },
						-- Aphrodite herself. Wonder if I could get this signed.
						EndCue = "/VO/ZagreusHome_0419",
						EndWait = 0.3,
					}
				}
			},

			-- Scrying pool
			[421074] =
			{
				RequiredCosmeticItemVisible = "HouseWaterBowl01",
				PlayOnce = true,
				UseText = "UseExamineMisc",
				RequiredFalseFlags = { "InFlashback" },
				InteractTextLineSets =
				{
					InspectBedroom_ScryingPool =
					{
						PlayOnce = true,
						{ Cue = "/VO/Storyteller_0203",
							Text = "{#DialogueItalicFormat}A beautifully decorated, subtly enchanted bowl containing traces of the hapless Prince's past attempts to flee the Underworld now accents a particularly cluttered corner of his room." },
						-- Always wanted my own scrying pool.
						EndCue = "/VO/ZagreusHome_0421",
						EndWait = 0.3,
					}
				}
			},

			-- Flashback
			[390511] =
			{
				PlayOnce = true,
				UseText = "UseExamineMisc",
				RequiredTrueFlags = { "InFlashback", },
				RequiredTextLines = { "Flashback_Mother_01" },
				InteractTextLineSets =
				{
					Flashback01 =
					{
						PlayOnce = true,
						-- Lower your voice, old man, I'm trying to be sneaky here...!
						EndCue = "/VO/ZagreusHome_0176",
						EndWait = 0.35,
						{ Cue = "/VO/Storyteller_0131", PostLineFunctionName = "AdvanceFlashback",
							UseableOnIds = { 420896 },
							FadeInIds = { 390325 },
							Text = "{#DialogueItalicFormat}All is quiet at this time; ever-dreaming Hypnos put a spell upon the House, as willful Zagreus had asked of him. All are fast asleep, save for the Prince. It is exactly as he planned." },
					},
				},
			},
		},

		EnteredVoiceLines =
		{
			-- I'm back, Room, did you miss me?
			{ Cue = "/VO/ZagreusHome_0045", PreLineWait = 0.85, PlayOnceThisRun = true, RequiredCompletedRuns = 0 },
			-- I want to go lie down.
			{ Cue = "/VO/ZagreusHome_0266", PreLineWait = 0.85, PlayOnceThisRun = true, BreakIfPlayed = true, RequiredTextLines = { "HadesFirstMeeting" }, RequiredTrueFlags = { "AllowFlashback" } },
			{
				RandomRemaining = true,
				BreakIfPlayed = true,
				PlayOnceFromTableThisRun = true,
				RequiredMinCompletedRuns = 1,
				RequiredFalseCompletedRuns = 3,
				ChanceToPlay = 0.25,
				PreLineWait = 0.65,
				RequiredFalseFlags = { "InFlashback" },

				-- Hey Room, I'm back.
				{ Cue = "/VO/ZagreusHome_0042b" },
				-- Hey Room, I'm back.
				{ Cue = "/VO/ZagreusHome_0042a" },
				-- <Sigh.>
				{ Cue = "/VO/ZagreusHome_0043" },
				-- <Sigh...>
				{ Cue = "/VO/ZagreusHome_0104" },
				-- Hey, Room.
				{ Cue = "/VO/ZagreusHome_0044" },
				-- I'm back, Room, did you miss me?
				{ Cue = "/VO/ZagreusHome_0045", RequiredMinCompletedRuns = 12 },
				-- Gods...
				{ Cue = "/VO/ZagreusHome_0046" },
			},
		},
	},

	RoomPreRun =
	{
		InheritFrom = { "BaseTartarus" },
		SkipLastKillPresentation = true,
		CheckWeaponHistory = true,
		UseBiomeMap = true,
		BiomeMapArea = "Home",
		ZoomFraction = 0.95,
		IgnoreStemMixer = true,
		KeepsakeFreeSwap = true,
		CameraZoomWeights =
		{
			[420907] = 1.0,
			[420906] = 0.75,
		},
		SoftClamp = 0.75,

		AmbientMusicLowPass = 1.0,
		AmbientMusicVolume = 0.0,
		MusicMutedStems = { "Drums", },
		MusicMutedStemsDuration = 0.0,

		StartUnthreadedEvents =
		{
			{
				FunctionName = "AssignWeaponKits",
				Args =
				{
				},
			},
			{
				FunctionName = "ActivateRotatingNPCs",
				GameStateRequirements =
				{
					RequiredTrueFlags = { "SkellyUnlocked", },
				},
				Args =
				{
					Types =
					{
						"TrainingMelee",
					},
					ActivationCapMin = 0,
					ActivationCapMax = 1,
					SkipPresentation = true,
				},
			},
			{
				FunctionName = "CheckConversations",
				Args = {},
			},
			{
				FunctionName = "EquipLastAwardTrait",
				Args = {},
			},
			{
				FunctionName = "ActivateConditionalItems"
			},
			{
				FunctionName = "UpdateGiftRackShineStatus"
			},
		},

		ObstacleData =
		{
			[420947] =
			{
				UseText = "UseReviveDoors",
				OnUsedFunctionName = "StartOver",
				OnUsedGlobalVoiceLines = "StartNewRunVoiceLines",
			},
			[421119] =
			{
				OnUsedFunctionName = "DeathAreaSwitchRoom",
				OnUsedFunctionArgs = { Name = "DeathAreaBedroom", HeroStartPoint = 390514, HeroEndPoint = 390515 },
				InteractDistance = 140,
				AutoActivate = true,
				OnUsedVoiceLines =
				{
					PlayOnceFromTableThisRun = true,
					BreakIfPlayed = true,
					RandomRemaining = true,
					PreLineWait = 2.5,

					-- My escape route's back the other way.
					{ Cue = "/VO/ZagreusHome_0461", RequiredCompletedRuns = 0 },
					-- I can escape from the courtyard back there.
					-- { Cue = "/VO/ZagreusHome_0462", RequiredCompletedRuns = 0 },
				},
			},
		},

		EnterVoiceLines =
		{
			PlayOnceFromTableThisRun = true,
			BreakIfPlayed = true,
			RandomRemaining = true,
			PreLineWait = 1.65,
			ChanceToPlayAgain = 0.1,
			CooldownName = "SkellySpeechCooldown",
			CooldownTime = 2,

			-- OK...
			{ Cue = "/VO/ZagreusField_0258" },
			-- I should go.
			{ Cue = "/VO/ZagreusScratch_0024", RequiredPlayed = { "/VO/ZagreusField_0258" } },
		},

		DistanceTriggers =
		{
			-- Overlook
			{
				TriggerGroup = "OverlookOut", WithinDistance = 300, FunctionName = "PreRunOverlook", Repeat = true,
			},
			{
				TriggerGroup = "OverlookIn", WithinDistance = 150, FunctionName = "PreRunBackToRoom", Repeat = true,
			},
			-- NewRunDoor / Exit Door
			{
				TriggerObjectType = "NewRunDoor", WithinDistance = 1050,
				TriggerOnceThisRun = true,
				VoiceLines =
				{
					{
						-- I can escape through that pink window there.
						{ Cue = "/VO/ZagreusHome_0458", PreLineWait = 0.5, Queue = "Always", RequiredCompletedRuns = 0 },
						-- That's my way out.
						-- { Cue = "/VO/ZagreusHome_0459", PreLineWait = 0.5, Queue = "Always", RequiredCompletedRuns = 0 },
						-- There's my escape.
						-- { Cue = "/VO/ZagreusHome_0460", PreLineWait = 0.5, Queue = "Always", RequiredCompletedRuns = 0 },
					},
				},
			},
			-- Skelly
			{
				TriggerObjectType = "TrainingMelee", WithinDistance = 650,
				TriggerOnceThisRun = true,
				VoiceLines =
				{
					{
						RandomRemaining = true,
						RequiredTextLines = { "SkellyGift02" },
						UsePlayerSource = true,
						ChanceToPlayAgain =  0.1,

						-- Hey mate.
						{ Cue = "/VO/ZagreusField_0340b", RequiredPlayed = { "/VO/ZagreusField_0258" }, },
						-- Hey Skelly.
						{ Cue = "/VO/ZagreusField_0345", RequiredPlayed = { "/VO/ZagreusField_0258" }, },
					},
					{
						BreakIfPlayed = true,
						RandomRemaining = true,
						CooldownName = "SkellySpeechCooldown",
						CooldownTime = 2,

						-- What's up, boyo.
						{ Cue = "/VO/Skelly_0048" },
						-- 'Bout time you showed up!
						{ Cue = "/VO/Skelly_0122" },
						-- They always come back.
						{ Cue = "/VO/Skelly_0123" },
						-- Been waiting over here!
						{ Cue = "/VO/Skelly_0124" },
						-- Right on schedule!
						{ Cue = "/VO/Skelly_0125" },
						-- Hey!
						{ Cue = "/VO/Skelly_0126" },
						-- Been here the whole time!
						{ Cue = "/VO/Skelly_0127" },
						-- Haven't moved a muscle!
						{ Cue = "/VO/Skelly_0128" },
						-- Ready to go or what?
						{ Cue = "/VO/Skelly_0129" },
						-- There he is!
						{ Cue = "/VO/Skelly_0133" },
						-- Oh hey.
						{ Cue = "/VO/Skelly_0134" },
						-- What's the good word?
						{ Cue = "/VO/Skelly_0135" },
						-- Any luck last time?
						{ Cue = "/VO/Skelly_0136" },
						-- Looking good!
						{ Cue = "/VO/Skelly_0137" },
					}
				},
			},
		},

		Ambience = "/Leftovers/Ambience/BurningAmbience",
		Music = "/Music/MusicExploration4_MC",
		ReverbValue = 1.5,

		InspectPoints =
		{
			[390005] =
			{
				PlayOnce = true,
				RequiredMinCompletedRuns = 2,
				UseText = "UseExamineMisc",
				InteractTextLineSets =
				{
					InspectPreRun01 =
					{
						-- It's not that orderly really.
						EndCue = "/VO/ZagreusHome_0340",
						EndWait = 0.3,
						{ Cue = "/VO/Storyteller_0117",
							Text = "{#DialogueItalicFormat}The courtyard of the House of Hades is kept neat and orderly, in contrast to the terrifying sprawl that lies beyond." },
					},
				},
			},
		},
	},
}

RunRecordData =
{
	RunAttempts = "ScryingPoolMessage",
	EnemyKills = "ScryingPoolMessage_2",
}

GlobalVoiceLines = GlobalVoiceLines or {}
GlobalVoiceLines.DeathVoiceLines =
{
	Queue = "Interrupt",
	-- Unnggh!
	{ Cue = "/VO/ZagreusField_0079", RequiredCompletedRuns = 0, BreakIfPlayed = true, SkipAnim = true },
	{
		RandomRemaining = true,
		BreakIfPlayed = true,
		-- PreLineWait = 0.25,
		SkipAnim = true,

		-- No...!
		{ Cue = "/VO/ZagreusScratch_0009b"},
		-- No...
		{ Cue = "/VO/ZagreusField_0067" },
		-- Aahh!
		{ Cue = "/VO/ZagreusField_0068" },
		-- Wha--?
		{ Cue = "/VO/ZagreusField_0069" },
		-- Wha?!
		{ Cue = "/VO/ZagreusField_0070" },
		-- Again?!
		{ Cue = "/VO/ZagreusField_0071" },
		-- Anngh.
		{ Cue = "/VO/ZagreusField_0072" },
		-- Aarrgh!
		{ Cue = "/VO/ZagreusField_0073" },
		-- No, no!
		{ Cue = "/VO/ZagreusField_0074" },
		-- Ah, damn it!
		{ Cue = "/VO/ZagreusField_0075" },
		-- Why, you...!
		{ Cue = "/VO/ZagreusField_0076" },
		-- Unh, no!
		{ Cue = "/VO/ZagreusField_0077" },
		-- Wha, how?
		{ Cue = "/VO/ZagreusField_0078" },
		-- Unnggh!
		{ Cue = "/VO/ZagreusField_0079" },
		-- No, wait...!
		{ Cue = "/VO/ZagreusField_0080" },
		-- Ugh, no!
		{ Cue = "/VO/ZagreusField_0290" },
		-- Aughh!
		{ Cue = "/VO/ZagreusField_0292" },
	},
}

GlobalVoiceLines.EnteredDeathAreaVoiceLines =
{
	-- orpheus singing lines
	{
		RequiresAmbientMusicId = true,
		RandomRemaining = true,
		BreakIfPlayed = true,
		PreLineWait = 2.75,
		Queue = "Always",

		-- Is that... music?
		{ Cue = "/VO/ZagreusHome_0373", PlayOnce = true, },
		-- No way... Orpheus?
		{ Cue = "/VO/ZagreusHome_0374", PlayOnce = true, },
	},
	-- run cleared lines
	{
		RequiresRunCleared = true,
		RandomRemaining = true,
		BreakIfPlayed = true,
		PreLineWait = 2.25,
		Queue = "Always",

		-- Well that was interesting.
		{ Cue = "/VO/ZagreusHome_0367", },
		-- Showed that stupid Hydra, at least.
		{ Cue = "/VO/ZagreusHome_0368", },
		-- Thank you, thank you.
		{ Cue = "/VO/ZagreusHome_0369", },
		-- Someday I'll go even farther.
		{ Cue = "/VO/ZagreusHome_0370", },
		-- Did pretty well that time.
		{ Cue = "/VO/ZagreusHome_0371", },
		-- Think that's about as far as I can get for now.
		{ Cue = "/VO/ZagreusHome_0372", },
	},
	{
		-- Urrggh... damn it.
		{ Cue = "/VO/ZagreusScratch_0010b", PreLineWait = 2.25, Queue = "Always", RequiredCompletedRuns = 0,},
		-- I'm home.
		{ Cue = "/VO/ZagreusHome_0002a", PreLineWait = 3.0, Queue = "Always", RequiredCompletedRuns = 0, RequiredFalseFlags = { "MetHades" }, },
		-- Aha, yes, carry on, everyone, don't mind me...!
		{ Cue = "/VO/ZagreusScratch_0012b", PreLineWait = 3.0, RequiredCompletedRuns = 0, RequiredFalseFlags = { "MetHades" }, RequiredLastLinePlayed = { "/VO/ZagreusHome_0002a" }, BreakIfPlayed = true },
	},
	-- Killed in B_Wrapping
	{
		RandomRemaining = true,
		BreakIfPlayed = true,
		PreLineWait = 2.25,
		RequiredDeathRoom = "B_Wrapping01",
		RequiredMinCompletedRuns = 1,
		SuccessiveChanceToPlayAll = 0.5,
		Queue = "Always",

		-- Ungh, blasted river of flame.
		{ Cue = "/VO/ZagreusHome_0545" },
		-- Just couldn't take the heat back there.
		{ Cue = "/VO/ZagreusHome_0546" },
		-- Urgh that was not a pleasant journey.
		{ Cue = "/VO/ZagreusHome_0547" },
	},
	-- Killed by Meg
	{
		RandomRemaining = true,
		BreakIfPlayed = true,
		PreLineWait = 2.25,
		RequiredDeathRoom = "A_Boss01",
		RequiredMinCompletedRuns = 1,
		SuccessiveChanceToPlayAll = 0.5,
		Queue = "Always",

		-- OK she got me.
		{ Cue = "/VO/ZagreusHome_0392", RequiredPlayed = { "/VO/ZagreusHome_0464" } },
		-- Damn you, Meg.
		{ Cue = "/VO/ZagreusHome_0393", RequiredPlayed = { "/VO/ZagreusHome_0464" } },
		-- I'll get you for that, Meg.
		{ Cue = "/VO/ZagreusHome_0394", RequiredPlayed = { "/VO/ZagreusHome_0464" } },
		-- Urgh, you win this round, Meg.
		{ Cue = "/VO/ZagreusHome_0463", RequiredPlayed = { "/VO/ZagreusHome_0464" } },
		-- Unf, cheers for that, Meg.
		{ Cue = "/VO/ZagreusHome_0464", },
	},
	-- Killed by Tartarus Miniboss
	{
		RandomRemaining = true,
		BreakIfPlayed = true,
		PreLineWait = 2.25,
		RequiredDeathRoom = "A_MiniBoss01",
		RequiredMinCompletedRuns = 1,
		SuccessiveChanceToPlayAll = 0.5,
		Queue = "Always",

		-- Ugh. Skeletons.
		{ Cue = "/VO/ZagreusHome_0395", },
		-- Stupid skeleton twins.
		{ Cue = "/VO/ZagreusHome_0396", },
		-- Bloodless bastards got me.
		{ Cue = "/VO/ZagreusHome_0397", },
	},
	-- Killed by Hydra
	{
		RandomRemaining = true,
		BreakIfPlayed = true,
		PreLineWait = 2.25,
		RequiredDeathRoom = "B_Boss01",
		RequiredMinCompletedRuns = 1,
		SuccessiveChanceToPlayAll = 0.5,
		Queue = "Always",

		-- Ugh, that stupid Hydra...
		{ Cue = "/VO/ZagreusHome_0398", RequiredPlayed = { "/VO/ZagreusHome_0399" } },
		-- Urgh, I'll get that Hydra.
		{ Cue = "/VO/ZagreusHome_0399" },
		-- I hate that Hydra...
		{ Cue = "/VO/ZagreusHome_0400", RequiredPlayed = { "/VO/ZagreusHome_0399" } },
	},
	-- Killed by Spikes
	{
		RandomRemaining = true,
		BreakIfPlayed = true,
		PreLineWait = 2.25,
		RequiredLastKilledByUnits = { "SpikeTrap" },
		RequiredMinCompletedRuns = 1,
		SuccessiveChanceToPlayAll = 0.5,
		Queue = "Always",

		-- I've got to stop walking on spikes like that.
		{ Cue = "/VO/ZagreusHome_0473", RequiredPlayed = { "/VO/ZagreusHome_0475" } },
		-- Spikes continue to be painful.
		{ Cue = "/VO/ZagreusHome_0474", RequiredPlayed = { "/VO/ZagreusHome_0475" } },
		-- Rngh, blasted spike traps everywhere...
		{ Cue = "/VO/ZagreusHome_0475" },
	},
	-- Killed by Darts
	{
		RandomRemaining = true,
		BreakIfPlayed = true,
		PreLineWait = 2.25,
		RequiredLastKilledByUnits = { "DartTrapEmitter" },
		RequiredMinCompletedRuns = 1,
		SuccessiveChanceToPlayAll = 0.5,
		Queue = "Always",

		-- Damn dart traps shot me all to hell.
		{ Cue = "/VO/ZagreusHome_0476", RequiredPlayed = { "/VO/ZagreusHome_0477" } },
		-- Stupid dart trap, ungh.
		{ Cue = "/VO/ZagreusHome_0477" },
		-- I really shouldn't step on dart traps anymore...
		{ Cue = "/VO/ZagreusHome_0478", RequiredPlayed = { "/VO/ZagreusHome_0477" } },
	},
	-- Killed in Survival Encounter
	{
		RandomRemaining = true,
		BreakIfPlayed = true,
		PreLineWait = 2.25,
		RequiredTrueFlags = { "SurvivalEncounter" },
		RequiredFalseFlags = { "ChallengeEncounter" },
		RequiredMinCompletedRuns = 1,
		SuccessiveChanceToPlayAll = 0.5,
		Queue = "Always",

		-- Ung, damn it, Father.
		{ Cue = "/VO/ZagreusHome_0465", },
		-- You called, Father...?
		{ Cue = "/VO/ZagreusHome_0466", },
		-- All those wretches got the best of me.
		{ Cue = "/VO/ZagreusHome_0467", },
		-- Mmph, that was too much...
		{ Cue = "/VO/ZagreusHome_0468", },
	},
	-- Killed in Challenge Encounter
	{
		RandomRemaining = true,
		BreakIfPlayed = true,
		PreLineWait = 2.25,
		RequiredTrueFlags = { "ChallengeEncounter" },
		RequiredMinCompletedRuns = 1,
		SuccessiveChanceToPlayAll = 0.5,
		Queue = "Always",

		-- Got just a little greedy I suppose.
		{ Cue = "/VO/ZagreusHome_0469", },
		-- That's what I get for messing with a trove.
		{ Cue = "/VO/ZagreusHome_0470", },
		-- Rngh, that trove should've been mine.
		{ Cue = "/VO/ZagreusHome_0471", },
		-- That did not go as planned.
		{ Cue = "/VO/ZagreusHome_0472", },
	},
	{
		RandomRemaining = true,
		BreakIfPlayed = true,
		-- ChanceToPlay = 0.66,
		PreLineWait = 2.25,
		RequiredMinCompletedRuns = 1,
		Queue = "Always",

		-- How'd I do that time.
		-- { Cue = "/VO/ZagreusHome_0010b", PreLineWait = 3.0, Queue = "Always" },
		-- Ow...
		-- { Cue = "/VO/ZagreusHome_0061", },
		-- Father...?
		-- { Cue = "/VO/ZagreusHome_0004", PreLineWait = 3.0, Queue = "Always", },
		-- Buhhh....
		{ Cue = "/VO/ZagreusHome_0099", },
		-- I... can't get used to that.
		{ Cue = "/VO/ZagreusHome_0100", },
		-- Brrr...
		{ Cue = "/VO/ZagreusHome_0101", },
		-- Well...
		{ Cue = "/VO/ZagreusHome_0102", },
		-- I'm home!
		{ Cue = "/VO/ZagreusHome_0003c", },
		-- I'm back. Again.
		{ Cue = "/VO/ZagreusHome_0005a", },
		-- Uh, so, did everybody miss me...?
		{ Cue = "/VO/ZagreusHome_0006", },
		-- Back again.
		{ Cue = "/VO/ZagreusHome_0007b", },
		-- That really hurt.
		{ Cue = "/VO/ZagreusHome_0008a", },
		-- <Laugh>
		{ Cue = "/VO/ZagreusHome_0009", },
		-- Eughh...
		{ Cue = "/VO/ZagreusHome_0062", },
		-- Auggh...
		{ Cue = "/VO/ZagreusHome_0063", },
		-- Erm, all right then.
		{ Cue = "/VO/ZagreusHome_0064", },
		-- Urghh, surprise...!
		{ Cue = "/VO/ZagreusHome_0065", },
		-- Not too bad that time.
		{ Cue = "/VO/ZagreusHome_0011a", RequiredMinDepth = 10, },
		-- That could have gone better.
		{ Cue = "/VO/ZagreusHome_0012d", RequiredMaxDepth = 4, },
		-- I can do better than that.
		{ Cue = "/VO/ZagreusHome_0146", PreLineWait = 2.65 },
		-- Like to think I learned something back there.
		{ Cue = "/VO/ZagreusHome_0147", PreLineWait = 2.65 },
		-- Ouch, all right, again?
		{ Cue = "/VO/ZagreusHome_0148" },
		-- Just have to try again.
		{ Cue = "/VO/ZagreusHome_0149", PreLineWait = 2.65 },
		-- Got to keep at it.
		{ Cue = "/VO/ZagreusHome_0150", PreLineWait = 2.65 },
	},
}

GlobalVoiceLines.SecretDoorLockedVoiceLines =
{
	RandomRemaining = true,
	BreakIfPlayed = true,
	PreLineWait = 0.35,
	CooldownTime = 8,

	-- It's locked.
	{ Cue = "/VO/ZagreusHome_0037" },
	-- No use.
	{ Cue = "/VO/ZagreusHome_0036" },
	-- Can't do it.
	{ Cue = "/VO/ZagreusHome_0038" },
	-- I better not.
	{ Cue = "/VO/ZagreusHome_0039" },
	-- Won't open.
	{ Cue = "/VO/ZagreusHome_0040" },
	-- No way.
	{ Cue = "/VO/ZagreusHome_0041" },
}

GlobalVoiceLines.TakeASeatVoiceLines =
{
	RandomRemaining = true,
	BreakIfPlayed = true,
	PreLineWait = 0.3,
	CooldownTime = 12,
	RequiredFalseFlags = { "InFlashback" },

	-- No time to rest.
	{ Cue = "/VO/ZagreusHome_0077" },
	-- If I sit down I won't want to get back up.
	{ Cue = "/VO/ZagreusHome_0078" },
	-- Not as comfy as it looks.
	{ Cue = "/VO/ZagreusHome_0079" },
}

GlobalVoiceLines.LockedHouseDoorVoiceLines =
{
	{
		RandomRemaining = true,
		PreLineWait = 0.45,
		CooldownTime = 8,
		RequiredFalseFlags = { "InFlashback" },

		-- It's locked.
		{ Cue = "/VO/ZagreusHome_0037" },
		-- No use.
		{ Cue = "/VO/ZagreusHome_0036", RequiredPlayed = "/VO/ZagreusHome_0037" },
		-- Can't do it.
		{ Cue = "/VO/ZagreusHome_0038", RequiredPlayed = "/VO/ZagreusHome_0037" },
		-- I better not.
		{ Cue = "/VO/ZagreusHome_0039", RequiredPlayed = "/VO/ZagreusHome_0037" },
		-- Won't open.
		{ Cue = "/VO/ZagreusHome_0040", RequiredPlayed = "/VO/ZagreusHome_0037" },
		-- No way.
		{ Cue = "/VO/ZagreusHome_0041", RequiredPlayed = "/VO/ZagreusHome_0037" },
	},
	{
		ObjectType = "NPC_Hades_01",
		{
			BreakIfPlayed = true,
			RandomRemaining = true,
			PreLineWait = 0.4,
			CooldownTime = 8,
			RequiredFalseFlags = { "InFlashback" },
			UseOcclusion = true,

			-- That's well off limits, boy.
			{ Cue = "/VO/Hades_0040", RequiredPlayed = { "/VO/Hades_0048" } },
			-- Turn yourself around.
			{ Cue = "/VO/Hades_0042", RequiredPlayed = { "/VO/Hades_0048" } },
			-- Cease with your endless snooping.
			{ Cue = "/VO/Hades_0044", RequiredPlayed = { "/VO/Hades_0048" } },
			-- Keep out of there, I said.
			{ Cue = "/VO/Hades_0045", RequiredPlayed = { "/VO/Hades_0048" } },
			-- You stay away from there.
			{ Cue = "/VO/Hades_0046", RequiredPlayed = { "/VO/Hades_0048" } },
			-- Quit meddling back there.
			{ Cue = "/VO/Hades_0047", RequiredPlayed = { "/VO/Hades_0048" } },
			-- Stay out of there.
			{ Cue = "/VO/Hades_0048" },
		}
	}
}

GlobalVoiceLines.OpenedMetaUpgradeMenuVoiceLines =
{
	{
		PreLineWait = 1.35,
		CooldownTime = 5,
		RequiredTrueFlags = { "SubtractionEnabled" },
		RequiredFalseFlags = { "SubtractionEnabledPresentation" },
		Queue = "Always",

		-- The Mirror's grown in power.
		{ Cue = "/VO/ZagreusHome_0341", },
		-- Thank you Nyx.
		{ Cue = "/VO/ZagreusHome_0107", PreLineWait = 0.9, BreakIfPlayed = true, },
	},
	{
		SkipAnim = true,
		BreakIfPlayed = true,
		RandomRemaining = true,
		PlayOnceFromTableThisRun = true,
		PreLineWait = 0.65,
		RequiredNotPlayedThisRoom = { "/VO/ZagreusHome_0107" },
		SuccessiveChanceToPlay = 0.3,

		-- Hmm.
		-- { Cue = "/VO/ZagreusHome_0058" },
		-- Ready to face the Underworld...
		-- { Cue = "/VO/ZagreusHome_0069" },
		-- Hello handsome.
		-- { Cue = "/VO/ZagreusHome_0072" },
		-- Night and Darkness, guide me.
		{ Cue = "/VO/ZagreusHome_0105" },
		-- Let's see.
		{ Cue = "/VO/ZagreusHome_0056", RequiredPlayed = { "/VO/ZagreusHome_0105" } },
		-- Let's have a look here.
		{ Cue = "/VO/ZagreusHome_0057", RequiredPlayed = { "/VO/ZagreusHome_0105" } },
		-- How am I looking...
		{ Cue = "/VO/ZagreusHome_0070", RequiredPlayed = { "/VO/ZagreusHome_0105" } },
		-- Think I need a shave...
		{ Cue = "/VO/ZagreusHome_0071", RequiredPlayed = { "/VO/ZagreusHome_0105" }, ChanceToPlay = 0.02 },
		-- Darkness, give me strength.
		{ Cue = "/VO/ZagreusHome_0157", RequiredPlayed = { "/VO/ZagreusHome_0105" } },
		-- Night, give me strength.
		{ Cue = "/VO/ZagreusHome_0158", RequiredPlayed = { "/VO/ZagreusHome_0105" } },
		-- Darkness is power.
		{ Cue = "/VO/ZagreusHome_0159", RequiredPlayed = { "/VO/ZagreusHome_0105" } },
		-- Night and Darkness.
		{ Cue = "/VO/ZagreusHome_0160", RequiredPlayed = { "/VO/ZagreusHome_0105" } },
		-- I can do anything.
		{ Cue = "/VO/ZagreusHome_0343", RequiredPlayed = { "/VO/ZagreusHome_0105" } },
	}
}
GlobalVoiceLines.MetaUpgradeSelectedVoiceLines =
{
	BreakIfPlayed = true,
	RandomRemaining = true,
	PlayOnceFromTableThisRun = true,
	RequiredMinCompletedRuns = 0,
	PreLineWait = 0.75,

	-- There.
	{ Cue = "/VO/ZagreusHome_0106", },
	-- All right.
	{ Cue = "/VO/ZagreusHome_0108", },
	-- Now we're talking.
	{ Cue = "/VO/ZagreusHome_0049" },
	-- All right I'm ready.
	{ Cue = "/VO/ZagreusHome_0073" },
	-- All set.
	{ Cue = "/VO/ZagreusHome_0074" },
	-- Good to go.
	{ Cue = "/VO/ZagreusHome_0075" },
	-- Excellent.
	{ Cue = "/VO/ZagreusHome_0076" },
	-- Power.
	{ Cue = "/VO/ZagreusHome_0422" },
	-- My power grows.
	{ Cue = "/VO/ZagreusHome_0423" },
	-- Done.
	{ Cue = "/VO/ZagreusHome_0424" },
	-- Looking good.
	{ Cue = "/VO/ZagreusHome_0425" },
}

GlobalVoiceLines.OpenedAwardMenuVoiceLines =
{
	{
		PlayOnce = true,
		BreakIfPlayed = true,
		RandomRemaining = true,
		PlayOnceFromTableThisRun = true,
		RequiredRooms = { "A_PostBoss01", "B_PostBoss01", "C_PreBoss01" },
		CooldownTime = 200,
		CooldownName = "KeepsakesMentionedRecently",
		PreLineWait = 0.6,

		-- What's my collection doing here?
		{ Cue = "/VO/ZagreusField_0920" },
		-- Hey what's that doing here?
		-- { Cue = "/VO/ZagreusField_0921" },
	},
	{
		SkipAnim = true,
		BreakIfPlayed = true,
		RandomRemaining = true,
		SuccessiveChanceToPlayAll = 0.5,
		CooldownTime = 200,
		CooldownName = "KeepsakesMentionedRecently",
		PreLineWait = 0.6,

		-- Keepsakes hold power.
		{ Cue = "/VO/ZagreusHome_0130", },
		-- Let's see here.
		{ Cue = "/VO/ZagreusHome_0129", },
		-- Which to choose.
		{ Cue = "/VO/ZagreusHome_0132", },
		-- Which one.
		{ Cue = "/VO/ZagreusHome_0133", },
		-- My keepsakes...
		{ Cue = "/VO/ZagreusField_0922", },
		-- Won't bother asking how come all my keepsakes are here.
		{ Cue = "/VO/ZagreusField_0923", PlayOnce = true, RequiredRooms = { "A_PostBoss01", "B_PostBoss01", "C_PreBoss01" }, },
		-- Hey it's my keepsakes.
		{ Cue = "/VO/ZagreusField_0924", PlayOnce = true, RequiredRooms = { "A_PostBoss01", "B_PostBoss01", "C_PreBoss01" }, },
		-- Maybe I should switch things up.
		{ Cue = "/VO/ZagreusField_0925", RequiredMinAwardTraits = 2, },
	},
}
GlobalVoiceLines.AwardSelectedVoiceLines =
{
	BreakIfPlayed = true,
	RandomRemaining = true,
	PlayOnceFromTableThisRun = true,
	PreLineWait = 0.45,

	-- Go with that one.
	{ Cue = "/VO/ZagreusHome_0135", },
	-- All set.
	{ Cue = "/VO/ZagreusHome_0136", },
	-- Might help.
	{ Cue = "/VO/ZagreusHome_0137", },
	-- OK!
	{ Cue = "/VO/ZagreusHome_0364", },
	-- Should help.
	{ Cue = "/VO/ZagreusHome_0365", },
}
GlobalVoiceLines.AwardMenuEmpty =
{
	SkipAnim = true,
	BreakIfPlayed = true,
	RandomRemaining = true,
	PlayOnceFromTableThisRun = true,
	SuccessiveChanceToPlayAll = 0.5,
	PreLineWait = 0.4,

	-- Nothing here yet.
	{ Cue = "/VO/ZagreusHome_0131" },
	-- Empty for now.
	{ Cue = "/VO/ZagreusHome_0361" },
	-- I'll have to come back later.
	{ Cue = "/VO/ZagreusHome_0362" },
	-- No keepsakes yet.
	{ Cue = "/VO/ZagreusHome_0363" },
}
GlobalVoiceLines.AwardMenuOpenNewAvailable =
{
	SkipAnim = true,
	BreakIfPlayed = true,
	RandomRemaining = true,
	PlayOnceFromTableThisRun = true,
	PreLineWait = 0.6,

	-- One for the old collection.
	-- { Cue = "/VO/ZagreusField_0430", },
	-- Got something new to try.
	{ Cue = "/VO/ZagreusHome_0356" },
	-- Another keepsake.
	{ Cue = "/VO/ZagreusField_0429", RequiredPlayed = { "/VO/ZagreusField_0356" } },
	-- That's a new one.
	{ Cue = "/VO/ZagreusField_0431", RequiredPlayed = { "/VO/ZagreusField_0356" } },
	-- Excellent.
	{ Cue = "/VO/ZagreusField_0432", RequiredPlayed = { "/VO/ZagreusField_0356" } },
	-- A new addition to the old collection.
	{ Cue = "/VO/ZagreusHome_0134", RequiredPlayed = { "/VO/ZagreusField_0356" } },
	-- What's this one here.
	{ Cue = "/VO/ZagreusHome_0357", RequiredPlayed = { "/VO/ZagreusField_0356" } },
	-- What's that one there.
	{ Cue = "/VO/ZagreusHome_0358", RequiredPlayed = { "/VO/ZagreusField_0356" } },
	-- That one looks interesting.
	{ Cue = "/VO/ZagreusHome_0359", RequiredPlayed = { "/VO/ZagreusField_0356" } },
	-- What's this one do.
	{ Cue = "/VO/ZagreusHome_0360", RequiredPlayed = { "/VO/ZagreusField_0356" } },
}

GlobalVoiceLines.StartNewRunVoiceLines =
{
	-- Well, time to go get killed again.
	{ Cue = "/VO/ZagreusHome_0103", PreLineWait = 0.3, BreakIfPlayed = true, RequiredCompletedRuns = 0 },
	{
		BreakIfPlayed = true,
		RandomRemaining = true,
		RequiredMinCompletedRuns = 1,
		PreLineWait = 0.3,
		SuccessiveChanceToPlay = 0.75,

		-- Well, time to go get killed again.
		{ Cue = "/VO/ZagreusScratch_0021b", RequiredMinCompletedRuns = 20 },
		-- All right one more time.
		{ Cue = "/VO/ZagreusHome_0033" },
		-- Ready as I'll ever be.
		{ Cue = "/VO/ZagreusHome_0034" },
		-- Time to go.
		{ Cue = "/VO/ZagreusHome_0035" },
		-- Here we go.
		{ Cue = "/VO/ZagreusField_0356" },
		-- Let's go.
		{ Cue = "/VO/ZagreusField_0357" },
		-- One more time.
		{ Cue = "/VO/ZagreusHome_0151" },
		-- Let's go.
		{ Cue = "/VO/ZagreusHome_0152" },
		-- Here we go.
		{ Cue = "/VO/ZagreusHome_0153" },
		-- Out we go.
		{ Cue = "/VO/ZagreusHome_0154" },
		-- No turning back.
		{ Cue = "/VO/ZagreusHome_0155" },
		-- Bye, everyone.
		{ Cue = "/VO/ZagreusHome_0156" },
		-- Darkness, give me strength.
		{ Cue = "/VO/ZagreusHome_0157" },
		-- Ready.
		{ Cue = "/VO/ZagreusHome_0345" },
		-- I'm ready.
		{ Cue = "/VO/ZagreusHome_0346" },
		-- Again.
		{ Cue = "/VO/ZagreusHome_0347" },
		-- Again!
		{ Cue = "/VO/ZagreusHome_0348" },
		-- Away we go.
		{ Cue = "/VO/ZagreusHome_0349" },
		-- Off we go.
		{ Cue = "/VO/ZagreusHome_0350" },
	},
}

BiomeList = {"Home", "Tartarus", "Asphodel", "Elysium", "???"}

BiomeMapGraphics =
{
	Home =
	{
		Name = "Home",
		MapGraphic = "BiomeMapLocaleHouseOfHades",
		OffsetX = 540,
		OffsetY = 1020,
		PinOffsetX = -80,
		PinOffsetY = 0,
	},

	Tartarus =
	{
		Name = "Tartarus",
		MapGraphic = "BiomeMapLocaleTartarus",
		OffsetX = -170,
		OffsetY = 600,
		PinOffsetX = 500,
		PinOffsetY = 400,
		PinStartOffsetX = -25,
		PinStartOffsetY = 25,
		PinMoveDuration = 0.8,
	},

	Asphodel =
	{
		Name = "Asphodel",
		MapGraphic = "BiomeMapLocaleAsphodel",
		OffsetX = 23,
		OffsetY = -160,
		PinOffsetX = 0,
		PinOffsetY = 120,
		PinMoveDuration = 3.5,
	},

	Elysium =
	{
		Name = "Elysium",
		MapGraphic = "BiomeMapLocaleUnderConstruction",
		OffsetX = 0,
		OffsetY = -1550,
		PinOffsetX = 0,
		PinOffsetY = 0,
		PinMoveDuration = 3.5,
	},

	UnderConstruction =
	{
		Name = "???",
		MapGraphic = "BiomeMapLocaleUnderConstruction",
		OffsetX = 0,
		OffsetY = -1550,
		PinOffsetX = 0,
		PinOffsetY = 0,
	},
}