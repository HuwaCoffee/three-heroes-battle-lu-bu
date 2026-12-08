CodexOrdering =
{
	Order = { "ChthonicGods", "OlympianGods", "OtherDenizens", "Enemies", "Weapons", "Items" },
	ChthonicGods =
	{
		Order = { "NPC_Hades_01", "NPC_Charon_01", "NPC_Nyx_01", "NPC_FurySister_01", "NPC_Hypnos_01", "PlayerUnit", },
	},
	OlympianGods =
	{
		Order = { "ZeusUpgrade", "PoseidonUpgrade", "AthenaUpgrade", "AphroditeUpgrade", "ArtemisUpgrade", "AresUpgrade" },
	},
	OtherDenizens =
	{
		Order = { "NPC_Achilles_01", "NPC_Nyx_01", "NPC_Orpheus_01", "NPC_Sisyphus_01", "NPC_Cerberus_01", "NPC_Dusa_01", "TrainingMelee", },
	},
	Enemies =
	{
		Order = { "HeavyMelee", "LightRanged", "PunchingBagUnit", "ThiefMineLayer", "Swarmer", "LightSpawner", "HeavyRanged", "ShieldRanged", "BloodlessNaked", "BloodlessGrenadier", "BloodlessSelfDestruct", "HydraHeadImmortal", },
	},
	Weapons =
	{
		Order = {"SwordWeapon", "SpearWeapon", "BowWeapon", "ShieldWeapon",}
	},
	Items =
	{
		Order = { "RoomRewardMetaPointDrop", "RoomRewardMoneyDrop", "LockKeyDrop", "RoomRewardMaxHealthDrop", "StackUpgrade", "WeaponUpgrade", "GiftDrop" }
	}
}

CodexUnlockTypes =
{
	Interact = "Interact",
	Slay = "Slay",
	Boon = "Boon",
	Wield = "Wield",
	Collect = "Collect",
	Mystery = "Mystery",
}

Codex =
{
	ChthonicGods =
	{
		UnlockType = CodexUnlockTypes.Interact,
		TitleText = "Codex_ChthonicGodsChapter",
		Entries =
		{
			PlayerUnit =
			{
				Entries =
				{
					{
						Text = "'...Take one look at him and I think any questions of his parentage are soon resolved. He never seemed to like it much, there, growing up within Lord Hades' well-appointed house. One day I took him on as a disciple, under orders from Lord Hades; the Master worried that his heir lacked any firm direction in his life. And, indeed, Zagreus took well to the martial ways, and I am proud to say now that he was my student...'"
					},
					{
						UnlockThreshold = 10,
						Text = "'...Take one look at him and I think any questions of his parentage are soon resolved. He never seemed to like it much, there, growing up within Lord Hades' well-appointed house. One day I took him on as a disciple, under orders from Lord Hades; the Master worried that his heir lacked any firm direction in his life. And, indeed, Zagreus took well to the martial ways, and I am proud to say now that he was my student. {#CodexBoldFormat}Listen, Mortal. You are not supposed to be reading this. You are most bold, or most unwise, to have been digging through these arcane texts, or to have gleaned the knowledge from someone who has. Sometimes, herein, you may find traces of the weavings of the Fates. That is true. At other times, however, your attempts to glean the future shall be thwarted. Best not to spoil the surprises that the Fates may have in store for you, if you ask me. For the Fates work in mysterious ways, and defy prediction; remember that.'"
					},
				},
				UnlockType = CodexUnlockTypes.Mystery,
				Image = "Codex_Portrait_Zagreus",
			},

			NPC_Hades_01 =
			{
				Entries =
				{
					{
						Text = "'...What else is there to say about the Master? Master not just of the House in which I work, but of the entirety of the domain beneath the earth, the place we all end up after we die. He is a god of character, I have to give him that...'"
					},
					{
						UnlockThreshold = 10,
						Text = "'...What else is there to say about the Master? Master not just of the House in which I work, but of the entirety of the domain beneath the earth, the place we all end up after we die. He is a god of character, I have to give him that. {#CodexBoldFormat}In life, I once served someone who reminded me of him a little, yet even the kingliest of mortals pales in comparison. Suffice it, then, to say that the Lord Hades takes matters of the Underworld in utmost seriousness...'"
					},
					{
						UnlockThreshold = 100,
						Text = "'...What else is there to say about the Master? Master not just of the House in which I work, but of the entirety of the domain beneath the earth, the place we all end up after we die. He is a god of character, I have to give him that. In life, I once served someone who reminded me of him a little, yet even the kingliest of mortals pales in comparison. Suffice it, then, to say that the Lord Hades takes matters of the Underworld in utmost seriousness. He is impatient with his only son. {#CodexBoldFormat}Impatient to make progress at his never-ending work, for he presides over an endless procession of the dead. The Master claims that he alone can tend to their affairs, but not-so-secretly, I think, desires that his son assisted him...'"
					},
					{
						UnlockThreshold = 999,
						Text = "'...What else is there to say about the Master? Master not just of the House in which I work, but of the entirety of the domain beneath the earth, the place we all end up after we die. He is a god of character, I have to give him that. In life, I once served someone who reminded me of him a little, yet even the kingliest of mortals pales in comparison. Suffice it, then, to say that the Lord Hades takes matters of the Underworld in utmost seriousness. He is impatient with his only son. Impatient to make progress at his never-ending work, for he presides over an endless procession of the dead. {#CodexBoldFormat}The Master claims that he alone can tend to their affairs, but not-so-secretly, I think, desires that his son assisted him. The Master may be dedicated to his work, but has no love for it, nor does he harbor any love for his own family upon Olympus, whom I think he blames for every aspect of his misery.'"
					},
					--[[
					{
						UnlockThreshold = 999,
						Text = "Perhaps you think that he is undeserving of one's sympathies; but, he has some of mine, and I am grateful to him, that he chose me, and released me from an aimless death, and into his employ.'"
					},
					]]--
				},
				Image = "Codex_Portrait_Hades",
			},

			NPC_Nyx_01 =
			{
				Entries =
				{
					{
						UnlockThreshold = 1,
						Text = "'...Mother Night, we like to call her, though rare is the occasion when she dotes on us. She has her many, many children to look after, many of whom reside now in locales well beyond my reckoning, and perhaps even beyond hers...'",
					},
					{
						UnlockThreshold = 10,
						Text = "'...Mother Night, we like to call her, though rare is the occasion when she dotes on us. She has her many, many children to look after, many of whom reside now in locales beyond my reckoning, and perhaps beyond hers. {#CodexBoldFormat}Yet, nonetheless, she toils about the Master's House, and conducts such affairs that fail to reach his notice or gain his attention...'",
					},
					{
						UnlockThreshold = 100,
						Text = "'...Mother Night, we like to call her, though rare is the occasion when she dotes on us. She has her many, many children to look after, many of whom reside now in locales beyond my reckoning, and perhaps beyond hers. Yet, nonetheless, she toils about the Master's House, and conducts such affairs that fail to reach his notice or gain his attention. {#CodexBoldFormat}She and the Master do enjoy a sort of harmony, for even as he tends personally to the dead, she watches over the domain itself. They tolerate each other, in respect of one another's power.'",
					}
				},
				Image = "Codex_Portrait_Nyx",
			},

			NPC_Hypnos_01 =
			{
				Entries =
				{
					{
						UnlockThreshold = 1,
						Text = "'...It is said that Sleep is the cousin of Death. That turns out to be not quite correct, insofar as the two, in fact, are brothers, born to Nyx herself. The former of the two, we call him Hypnos; he whiles away, half-sleeping, watching over the Pool of Styx in the foyer of the House, taking stock of those arriving in the Master's domain, or returning to it...'",
					},
					{
						UnlockThreshold = 10,
						Text = "'...It is said that Sleep is the cousin of Death. That turns out to be not quite correct, insofar as the two, in fact, are brothers, born to Nyx herself. The former of the two, we call him Hypnos; he whiles away, half-sleeping, watching over the Pool of Styx in the foyer of the House, taking stock of those arriving in the Master's domain, or returning to it. {#CodexBoldFormat}Though Hypnos may be lacking in proprietary, he brings a certain cheer, however unconventional, into the grim proceedings of the House...'",
					},
					{
						UnlockThreshold = 100,
						Text = "'...It is said that Sleep is the cousin of Death. That turns out to be not quite correct, insofar as the two, in fact, are brothers, born to Nyx herself. The former of the two, we call him Hypnos; he whiles away, half-sleeping, watching over the Pool of Styx in the foyer of the House, taking stock of those arriving in the Master's domain, or returning to it. Though Hypnos may be lacking in propriety, he brings a certain cheer, however unconventional, into the grim proceedings of the House. {#CodexBoldFormat}It is a wonder that the Master is so tolerant of this. Some say it is because the Master is oblivious to Hypnos, but it is my choice to think the Master secretly and silently enjoys the bit of levity the fellow purposely or inadvertently provides.'",
					},
				},
				Image = "Codex_Portrait_Hypnos",
			},

			NPC_FurySister_01 =
			{
				Entries =
				{
					{
						UnlockThreshold = 1,
						Text = "'...The ancient Fury Sisters deal retribution for eternity against all those whose lives unspeakably befouled the lives of others. They each seem to relish their grim work, though none so much as Megaera, the first among them...'",
					},
					{
						UnlockThreshold = 10,
						Text = "'...The ancient Fury Sisters deal retribution for eternity against all those whose lives unspeakably befouled the lives of others. They each seem to relish their grim work, though none so much as Megaera, the first among them. {#CodexBoldFormat}Her whip is very much notorious around these parts, and there are those who say she is more than my equal in the martial ways, a conjecture I see no reason to test...'",
					},
					{
						UnlockThreshold = 100,
						Text = "'...The ancient Fury Sisters deal retribution for eternity against all those whose lives unspeakably befouled the lives of others. They each seem to relish their grim work, though none so much as Megaera, the first among them. Her whip is very much notorious around these parts, and there are those who say she is more than my equal in the martial ways, a conjecture I see no reason to test. {#CodexBoldFormat}Though she by all accounts appears to lead a solitary life, she and the Master's son do have some history; although I am not privy to the details, and know much better than to ask.'",
					},
				},
				Image = "Codex_Portrait_Megaera",
			},

			NPC_Charon_01 =
			{
				Entries =
				{
					{
						UnlockThreshold = 1,
						Text = "'...The Stygian Boatman is a lot of things, although I am afraid he isn't much for conversation; I have tried, though perhaps not persuasively enough...'",
					},
					{
						UnlockThreshold = 10,
						Text = "'...The Stygian Boatman is a lot of things, although I am afraid he isn't much for conversation; I have tried, though perhaps not persuasively enough. {#CodexBoldFormat}I wonder where he finds the time to mill about as sometimes he is prone. His duty as the shepherd of the recently deceased must keep him very busy, overall, yet even still he finds the time to collect trinkets and to sell them back to us, for reasons only he could understand...'",
					},
					{
						UnlockThreshold = 100,
						Text = "'...The Stygian Boatman is a lot of things, although I am afraid he isn't much for conversation; I have tried, though perhaps not persuasively enough. I wonder where he finds the time to mill about as sometimes he is prone. His duty as the shepherd of the recently deceased must keep him very busy, overall, yet even still he finds the time to collect trinkets and to sell them back to us, for reasons only he could understand. {#CodexBoldFormat}He seems to have a certain motive of his own; but it cannot be fathomed, nor can the boatman's manner be deciphered by one such as I. I choose to think he serves a purpose higher even than the Master's own.'",
					},
				},
				Image = "Codex_Portrait_Charon",
			},
		},
	},

	OtherDenizens =
	{
		UnlockType = CodexUnlockTypes.Interact,
		TitleText = "Codex_OtherDenizensChapter",
		Entries =
		{
			NPC_Cerberus_01 =
			{
				Entries =
				{
					{
						UnlockThreshold = 1,
						Text = "'...The fearsome multi-headed hound of hell is really not so bad as his deserved reputation otherwise would lead you to believe...'",
					},
					{
						UnlockThreshold = 10,
						Text = "'...The fearsome multi-headed hound of hell is really not so bad as his deserved reputation otherwise would lead you to believe. {#CodexBoldFormat}Yes, the massive beast has feasted on no short supply of interlopers to the Underworld, or on those attempting to escape. However, tales of the number of its heads are oft exaggerated, and in his old age, his temperament has grown much more relaxed. Indeed, he seems one of the soul sources of comfort for the House's grim Master...'",
					},
					{
						UnlockThreshold = 100,
						Text = "'...The fearsome multi-headed hound of hell is really not so bad as his deserved reputation otherwise would lead you to believe. Yes, the massive beast has feasted on no short supply of interlopers to the Underworld, or on those attempting to escape. However, tales of the number of its heads are oft exaggerated, and in his old age, his temperament has grown much more relaxed. Indeed, he seems one of the soul sources of comfort for the House's grim Master. {#CodexBoldFormat}The fact that Cerberus now frequently rests at his Master's side also suggests the Underworld has new vulnerabilities, a source of some concern to the Lord Hades, who understandably takes pride in his domain's imposing reputation.'",
					},
				},
				Image = "Codex_Portrait_Cerberus",
			},

			NPC_Achilles_01 =
			{
				Entries =
				{
					{
						Text = "'...I see no reason to regale you with stories of my past. Suffice it that I fought, as bravely as I could, alongside many of the finest men the world has ever known...'",
					},
					{
						UnlockThreshold = 10,
						Text = "'...I see no reason to regale you with stories of my past. Suffice it that I fought, as bravely as I could, alongside many of the finest men the world has ever known. {#CodexBoldFormat}I buried far too many of them, and sent many others to this place, where now at last we all are peers. I am fortunate the Master of the House took pity upon me, and spared me from eternal boredom in Elysium with an existence closer to the times when I still lived, and had a job to do...'",
					},
					{
						UnlockThreshold = 100,
						Text = "'...I see no reason to regale you with stories of my past. Suffice it that I fought, as bravely as I could, alongside many of the finest men the world has ever known. I buried far too many of them, and sent many others to this place, where now at last we all are peers. I am fortunate the Master of the House took pity upon me, and spared me from eternal boredom in Elysium with an existence closer to the times when I still lived, and had a job to do. {#CodexBoldFormat}Yet, I am unmade, unwhole, here in this place; alone, without the one with whom I shared my life when we were flesh and blood. He is somewhere within this realm, yet our time, I think, is long since passed.'",
					},
				},
				Image = "Codex_Portrait_Achilles",
			},

			TrainingMelee =
			{
				Entries =
				{
					{
						UnlockThreshold = 1,
						Text = "'...The animated skeleton and I, we seldom get along. He is too talkative for me, and spouts such simple condescensions to all those in earshot, seemingly as though he were an expert in the ways of war...'",
					},
					{
						UnlockThreshold = 10,
						Text = "'...The animated skeleton and I, we seldom get along. He is too talkative for me, and spouts such simple condescensions to all those in earshot, seemingly as though he were an expert in the ways of war. {#CodexBoldFormat}I disapprove of his reckless advice, and am uncertain of who he was in life, to be so self-assured in death...'",
					},
					{
						UnlockThreshold = 100,
						Text = "'...The animated skeleton and I, we seldom get along. He is too talkative for me, and spouts such simple condescensions to all those in earshot, seemingly as though he were an expert in the ways of war. I disapprove of his reckless advice, and am uncertain of who he was in life, to be so self-assured in death. {#CodexBoldFormat}Nevertheless, I think that there is naught to fear from him, and I have to confess that I admire the determination with which he carries out his task, of simply standing there and being beaten, often mercilessly, just for sake of basic training.'",
					},
				},
				Image = "Codex_Portrait_Skelly",
			},

			NPC_Sisyphus_01 =
			{
				Entries =
				{
					{
						UnlockThreshold = 1,
						Text = "'...Most of those who earn the highest form of punishment in Tartarus committed acts I hesitate to commit to the page, though Sisyphus is an exception to the rule...'",
					},
					{
						UnlockThreshold = 10,
						Text = "'...Most of those who earn the highest form of punishment in Tartarus committed acts I hesitate to commit to the page, though Sisyphus is an exception to the rule. {#CodexBoldFormat}He earns the Furies' lashes for the crime of having once outsmarted the Lord Hades, cheated death! A reckless plan, although he executed it, and bought himself a little extra time, though now he pays for it, heaving that boulder constantly...'",
					},
					{
						UnlockThreshold = 100,
						Text = "'...Most of those who earn the highest form of punishment in Tartarus committed acts I hesitate to commit to the page, though Sisyphus is an exception to the rule. He earns the Furies' lashes for the crime of having once outsmarted the Lord Hades, cheated death! A reckless plan, although he executed it, and bought himself a little extra time, though now he pays for it, heaving that boulder constantly. {#CodexBoldFormat}The act of doing so for some interminable length of time seems to have given him a certain kind of outlook on his life, one that I may well do to study in my own ample amounts of time to spare.'",
					},
				},
				Image = "Codex_Portrait_Sisyphus",
			},

			NPC_Orpheus_01 =
			{
				Entries =
				{
					{
						UnlockThreshold = 1,
						Text = "'...No one sings a sweeter, sadder song than Orpheus, who, if I'm to understand correctly, is among the only mortals who once ventured down into the Underworld, and returned to tell the tale...'",
					},
					{
						UnlockThreshold = 10,
						Text = "'...No one sings a sweeter, sadder song than Orpheus, who, if I'm to understand correctly, is among the only mortals who once ventured down into the Underworld, and returned to tell the tale. {#CodexBoldFormat}He now resides among us permanently, ever mournful of what could have been. The Master seems to take some pity on him, though, or simply likes his songs; he serves as court musician in the House...'",
					},
					{
						UnlockThreshold = 100,
						Text = "'...No one sings a sweeter, sadder song than Orpheus, who, if I'm to understand correctly, is among the only mortals who once ventured down into the Underworld, and returned to tell the tale. He now resides among us permanently, ever mournful of what could have been. The Master seems to take some pity on him, though, or simply likes his songs; he serves as court musician in the House. {#CodexBoldFormat}I empathize with his desire for reunion with the shade of one he's loved and lost. But, sometimes, I fear that Orpheus seems to have lost more than his love. I pray that he shall find his muse eventually.'",
					},
				},
				Image = "Codex_Portrait_Orpheus",
			},

			NPC_Dusa_01 =
			{
				Entries =
				{
					{
						UnlockThreshold = 1,
						Text = "'...A splendid House such as the Master's own requires a great deal of cleaning, and the little gorgon seems forever doomed to do it all herself...'",
					},
					{
						UnlockThreshold = 10,
						Text = "'...A splendid House such as the Master's own requires a great deal of cleaning, and the little gorgon seems forever doomed to do it all herself. {#CodexBoldFormat}I sometimes try to offer my assistance, although it is here the little gorgon bares her fangs, refusing any help...'",
					},
					{
						UnlockThreshold = 100,
						Text = "'...A splendid House such as the Master's own requires a great deal of cleaning, and the little gorgon seems forever doomed to do it all herself. I sometimes try to offer my assistance, although it is here the little gorgon bares her fangs, refusing any help. {#CodexBoldFormat}She is quite proud, and if you've ever looked on your reflection in our countertops, then you'd agree she has good reason.'",
					}
				},
				Image = "Codex_Portrait_Medusa",
			},
		},
	},

	Enemies =
	{
		UnlockType = CodexUnlockTypes.Slay,
		TitleText = "Codex_EnemiesChapter",
		Entries =
		{
			Swarmer =
			{
				Entries =
				{
					{
						UnlockThreshold = 10,
						Text = "'...This is the land of death; anything that lives is likely to be rather difficult, here, and the Numbskulls certainly fit this profile.'",
					},
					{
						UnlockThreshold = 100,
						Text = "'...This is the land of death; anything that lives is likely to be rather difficult, here, and the Numbskulls certainly fit this profile. {#CodexBoldFormat}Voracious little creatures, the Lord Hades nonetheless opted not to exterminate them all since they do have a tendency to prey on foolish shades who dare to leave their station.'",
					}
				},
				Image = "Codex_Portrait_Numbskull",
			},

			LightSpawner =
			{
				Entries =
				{
					{
						UnlockThreshold = 10,
						Text = "'...The hideous appearance of this pyramid of human-looking skulls effectively deters any who wander out into the reaches of the Underworld...'",
					},
					{
						UnlockThreshold = 100,
						Text = "'...The hideous appearance of this pyramid of human-looking skulls effectively deters any who wander out into the reaches of the Underworld. {#CodexBoldFormat}Within, an endless litany of Numbskulls waits to clatter forth, mindlessly preying on what little life-essence that they are like to find.'",
					},
				},
				Image = "Codex_Portrait_Skullomat",
			},

			HeavyMelee =
			{
				Entries =
				{
					{
						UnlockThreshold = 10,
						Text = "'...The dead in Tartarus are here, in general, because they did not deserve a noble death. They were knaves, scoundrels, cutthroats -- the worst that mortals have to offer...'",
					},
					{
						UnlockThreshold = 100,
						Text = "'...The dead in Tartarus are here, in general, because they did not deserve a noble death. They were knaves, scoundrels, cutthroats -- the worst that mortals have to offer. {#CodexBoldFormat}Even now, reduced merely to shades, they are compelled by evil thoughts, and take to brandishing about crude weapons washed down by the river Styx...'",
					},
				},
				Image = "Codex_Portrait_Thug",
			},

			LightRanged =
			{
				Entries =
				{
					{
						UnlockThreshold = 10,
						Text = "'...Practictioners of foul arts, their lives inevitably were cut short, but now continue in a way within the bowels of the earth...'",
					},
					{
						UnlockThreshold = 100,
						Text = "'...Practictioners of foul arts, their lives inevitably were cut short, but now continue in a way within the bowels of the earth. {#CodexBoldFormat}Here, the sole remaining source of purpose that they have is to snuff out the final vestiges of life that find their way into this grim domain.'",
					},
				},
				Image = "Codex_Portrait_Witch",
			},

			PunchingBagUnit =
			{
				Entries =
				{
					{
						UnlockThreshold = 10,
						Text = "'...There is ample room in Tartarus even for these prodigious, boorish entities, who doubtless were intolerable even when they lived...'",
					},
					{
						UnlockThreshold = 100,
						Text = "'...There is ample room in Tartarus even for these prodigious, boorish entities, who doubtless were intolerable even when they lived. {#CodexBoldFormat}Now, having been reduced merely to their most base of negative impulses, these damnable wretches do their part to help uphold the Underworld's cruel reputation.'",
					},
				},
				Image = "Codex_Portrait_Lout",
			},

			ThiefMineLayer =
			{
				Entries =
				{
					{
						UnlockThreshold = 10,
						Text = "'...The ashes of the dead are copious within the Underworld, sometimes congealing into awful little spirits keen to cause whatever strife and mischief that they can...'",
					},
					{
						UnlockThreshold = 100,
						Text = "'...The ashes of the dead are copious within the Underworld, sometimes congealing into awful little spirits keen to cause whatever strife and mischief that they can. {#CodexBoldFormat}These wretches house themselves in long-forgotten urns, almost like underwater crabs choosing ignoble homes from derelict sea-shells.'",
					},
				},
				Image = "Codex_Portrait_Thief",
			},

			HeavyRanged =
			{
				Entries =
				{
					{
						UnlockThreshold = 10,
						Text = "'...The pressures of the lowest reaches of the Underworld forge these terrifying crystal entities, imbued with overflowing hatred from the essence of the damned, which gives them something much akin to life...'",
					},
					{
						UnlockThreshold = 100,
						Text = "'...The pressures of the lowest reaches of the Underworld forge these terrifying crystal entities, imbued with overflowing hatred from the essence of the damned, which gives them something much akin to life. {#CodexBoldFormat}Their hatred concentrates into a ray of pain that even the chthonic gods have learned to carefully avoid whenever possible.'",
					},
				},
				Image = "Codex_Portrait_Brimstone",
			},

			ShieldRanged =
			{
				Entries =
				{
					{
						UnlockThreshold = 10,
						Text = "'...The Underworld was born of nothingness; of pure, chaotic void. Vestiges of this remain within this place, crystalized into a form of something that could not rightly be called life...'",
					},
					{
						UnlockThreshold = 100,
						Text = "'...The Underworld was born of nothingness; of pure, chaotic void. Vestiges of this remain within this place, crystalized into a form of something that could not rightly be called life. {#CodexBoldFormat}These entities appear to be content to spread their entropy, encasing wretches of the damned in utter nothingness, a state in which they cannot come to further harm.'",
					},
				},
				Image = "Codex_Portrait_Shieldstone",
			},

			BloodlessNaked =
			{
				Entries =
				{
					{
						UnlockThreshold = 10,
						Text = "'...The skeletal remains of fallen warriors left with nothing but an insatiable impulse toward violence, they wander the burning fields of Asphodel, hungering for something far beyond their capacity...'",
					},
					{
						UnlockThreshold = 100,
						Text = "'...The skeletal remains of fallen warriors left with nothing but an insatiable impulse toward violence, they wander the burning fields of Asphodel, hungering for something far beyond their capacity. {#CodexBoldFormat}Once mortals who fell in battle, they were not given proper burial and now remain forever trapped in the throes of combat, their seething consciousness encased within a prison of bleached bone...'",
					},
					{
						UnlockThreshold = 1000,
						Text = "'...The skeletal remains of fallen warriors left with nothing but an insatiable impulse toward violence, they wander the burning fields of Asphodel, hungering for something far beyond their capacity. Once mortals who fell in battle, they were not given proper burial and now remain forever trapped in the throes of combat, their seething consciousness encased within a prison of bleached bone. {#CodexBoldFormat}The Bloodless seem to heed the orders of Lord Hades, and appear to recognize him as their one true master; yet, at times, they do exhibit tendencies suggesting that they may have other callings here, within the Underworld.''",
					},
				},
				Image = "Codex_Portrait_Bloodless",
			},

			BloodlessGrenadier =
			{
				Entries =
				{
					{
						UnlockThreshold = 10,
						Text = "'...As if forged bronze is insufficient in its keen ability to put an end to life, there have been those who studied the eldritch art of chemistry to fashion devastating, fiery devices known as {#CodexItalicFormat}bombs{#PreviousFormat}...'",
					},
					{
						UnlockThreshold = 100,
						Text = "'...As if forged bronze is insufficient in its keen ability to put an end to life, there have been those who studied the eldritch art of chemistry to fashion devastating, fiery devices known as {#CodexItalicFormat}bombs{#PreviousFormat}. {#CodexBoldFormat}They likely all fell victim to their own inventions. But even though they are now rightfully where they belong, their limitless desire for destruction yet keeps them intact.'",
					},
				},
				Image = "Codex_Portrait_Grenadier",
			},

			BloodlessSelfDestruct =
			{
				Entries =
				{
					{
						UnlockThreshold = 10,
						Text = "'...Marauding warriors that once lived in sin and lusted after murder, now reborn beneath the earth, eternally reliving the final violent moments of their days of war and strife...'",
					},
					{
						UnlockThreshold = 100,
						Text = "'...Marauding warriors that once lived in sin and lusted after murder, now reborn beneath the earth, eternally reliving the final violent moments of their days of war and strife. {#CodexBoldFormat}They now have nothing left except their impulse toward bloodshed, or the shedding of whatever can be torn asunder by their claws.'",
					},
				},
				Image = "Codex_Portrait_SelfDestruct",
			},

			HydraHeadImmortal =
			{
				Entries =
				{
					{
						UnlockThreshold = 1,
						Text = "'...Stripped of the flesh the hero Herakles sliced through and cauterized, the Hydra now resides within the Underworld, stewing in the scintillating tumult of the fire-river called the Phlegethon...'",
					},
					{
						UnlockThreshold = 25,
						Text = "'...Stripped of the flesh the hero Herakles sliced through and cauterized, the Hydra now resides within the Underworld, stewing in the scintillating tumult of the fire-river called the Phlegethon. {#CodexBoldFormat}It mercilessly watches over passage toward Elysium, devouring those shades who would dare seek the comforts of that hallowed place...'",
					},
				},
				Image = "Codex_Portrait_Hydra",
			},
		},
	},

	OlympianGods =
	{
		UnlockType = CodexUnlockTypes.Boon,
		TitleText = "Codex_OlympianGodsChapter",
		Entries =
		{
			ZeusUpgrade =
			{
				Entries =
				{
					{
						UnlockThreshold = 1,
						Text = "'...The Master of the Heavens, god among gods; so much of my mortal life was impacted by him. And now, even in death, I serve his brother. I do not think that I have much to say for the Lord Zeus which is not widely known, already...'",
					},
					{
						UnlockThreshold = 10,
						Text = "'...The Master of the Heavens, god among gods; so much of my mortal life was impacted by him. And now, even in death, I serve his brother. I do not think that I have much to say for the Lord Zeus which is not widely known, already. {#CodexBoldFormat}Once, he overthrew the Titans, his own ancestors, to wrest control of all the heavens and the earth. He yet presides as ruler over all...'",
					},
					{
						UnlockThreshold = 100,
						Text = "'...The Master of the Heavens, god among gods; so much of my mortal life was impacted by him. And now, even in death, I serve his brother. I do not think that I have much to say for the Lord Zeus which is not widely known, already. Once, he overthrew the Titans, his own ancestors, to wrest control of all the heavens and the earth. He yet presides as ruler over all. {#CodexBoldFormat}Lord Hades bears no love for him, for reasons I can scarce begin to contemplate; it is as though Lord Hades chooses willingly not to consort with the Olympians.'" },
				},
				Image = "Codex_Portrait_Zeus",
			},

			PoseidonUpgrade =
			{
				Entries =
				{
					{
						UnlockThreshold = 1,
						Text = "'...The Master of the Seas, the Earthshaker, Brother to Lord Hades and Lord Zeus... the Lord Poseidon. I am ever grateful that, while I was living, he was merciful to me. Down here, however, I must say I rarely feel his influence. All of us... we are beneath him, now...'",
					},
					{
						UnlockThreshold = 10,
						Text = "'...The Master of the Seas, the Earthshaker, Brother to Lord Hades and Lord Zeus... the Lord Poseidon. I am ever grateful that, while I was living, he was merciful to me. Down here, however, I must say I rarely feel his influence. All of us... we are beneath him, now. {#CodexBoldFormat}How many of my brethren did he drown during my mortal days? He comes across as affable, yet I've not forgiven him...'",
					},
					{
						UnlockThreshold = 100,
						Text = "'...The Master of the Seas, the Earthshaker, Brother to Lord Hades and Lord Zeus... the Lord Poseidon. I am ever grateful that, while I was living, he was merciful to me. Down here, however, I must say I rarely feel his influence. All of us... we are beneath him, now. How many of my brethren did he drown during my mortal days? He comes across as affable, yet I've not forgiven him. {#CodexBoldFormat}Lord Hades seems to have no love for him, either, equating him to Zeus, and shunning both alike. It's all a business best avoided by my estimation.'",
					},
				},
				Image = "Codex_Portrait_Poseidon",
			},

			AthenaUpgrade =
			{
				Entries =
				{
					{
						UnlockThreshold = 1,
						Text = "'...Of some things I am certain, and one of them is this: That there were many times, during my mortal life, when my spear found its mark thanks to Pallas Athena...'",
					},
					{
						UnlockThreshold = 10,
						Text = "'...Of some things I am certain, and one of them is this: That there were many times, during my mortal life, when my spear found its mark thanks to Pallas Athena. {#CodexBoldFormat}She favors those of dispositions such as mine, and I would like to think her efforts keep the violent lusting of Ares, her half-brother, well in check...'",
					},
					{
						UnlockThreshold = 100,
						Text = "'...Of some things I am certain, and one of them is this: That there were many times, during my mortal life, when my spear found its mark thanks to Pallas Athena. She favors those of dispositions such as mine, and I would like to think her efforts keep the violent lusting of Ares, her half-brother, well in check. {#CodexBoldFormat}If anybody on Olympus might have the capacity to mend the rift between my Master and themselves, it must be her; though, even in all her wisdom, I remain unsure if she can sway my Master's obstinance.'",
					},
				},
				Image = "Codex_Portrait_Athena",
			},

			AresUpgrade =
			{
				Entries =
				{
					{
						UnlockThreshold = 1,
						Text = "'...Although my heart has long since stopped, it yet holds love in it for all the gods, save one, the one who made and ruined me as well. I have no kind words to impart to him, except, perhaps, in form of this concession: War, much like the heavens and the sea, can be considered as a force of nature...'",
					},
					{
						UnlockThreshold = 10,
						Text = "'...Although my heart has long since stopped, it yet holds love in it for all the gods, save one, the one who made and ruined me as well. I have no kind words to impart to him, except, perhaps, in form of this concession: War, much like the heavens and the sea, can be considered as a force of nature. {#CodexBoldFormat}It keeps men down; they will never grow too plentiful, this way, or near as mighty as the gods...'",
					},
					{
						UnlockThreshold = 100,
						Text = "'...Although my heart has long since stopped, it yet holds love in it for all the gods, save one, the one who made and ruined me as well. I have no kind words to impart to him, except, perhaps, in form of this concession: War, much like the heavens and the sea, can be considered as a force of nature. It keeps men down; they will never grow too plentiful, this way, or near as mighty as the gods. {#CodexBoldFormat}And yet, men worship Ares willingly; they are so much like him. I should know. I was a warrior myself. Only in death do I begin to fully grasp my wrongs.'",
					},
				},
				Image = "Codex_Portrait_Ares",
			},

			AphroditeUpgrade =
			{
				Entries =
				{
					{
						UnlockThreshold = 1,
						Text = "'...Aphrodite wields her beauty and her charm with much the same lethality as I could wield the spear. I have seen her handiwork first-hand, and it is often not as pretty as she is...'",
					},
					{
						UnlockThreshold = 10,
						Text = "'...Aphrodite wields her beauty and her charm with much the same lethality as I could wield the spear. I have seen her handiwork first-hand, and it is often not as pretty as she is. {#CodexBoldFormat}I sometimes think that she, among all the Olympians, may be the mightiest of all. A crashing wave or thundering tempest are preferable to a broken heart...'",
					},
					{
						UnlockThreshold = 100,
						Text = "'...Aphrodite wields her beauty and her charm with much the same lethality as I could wield the spear. I have seen her handiwork first-hand, and it is often not as pretty as she is. Indeed, I often think that she, among all the Olympians, must be the deadliest of all. A crashing wave or thundering tempest are nothing to a broken heart. {#CodexBoldFormat}Yet, while love's the force that brought me and countless others low in life, it also brought me and countless others strength, beyond the bounds of normal men. Still I fear that Aphrodite's power is the most terrible in all the world.'",
					},
				},
				Image = "Codex_Portrait_Aphrodite",
			},

			ArtemisUpgrade =
			{
				Entries =
				{
					{
						UnlockThreshold = 1,
						Text = "'...The goddess of the hunt has always held my highest admiration. Unlike so many of her brethren on Olympus, she seems unconcerned with being praised at every turn by mortals, and instead she dutifully holds her station as a master of the natural world...'",
					},
					{
						UnlockThreshold = 10,
						Text = "'...The goddess of the hunt has always held my highest admiration. Unlike so many of her brethren on Olympus, she seems unconcerned with being praised at every turn by mortals, and instead she dutifully holds her station as a master of the natural world. {#CodexBoldFormat}Even Lord Hades may hold some respect for her, I think. Certainly her power is responsible for no small quantity of shades in this domain...'",
					},
					{
						UnlockThreshold = 100,
						Text = "'...The goddess of the hunt has always held my highest admiration. Unlike so many of her brethren on Olympus, she seems unconcerned with being praised at every turn by mortals, and instead she dutifully holds her station as a master of the natural world. Even Lord Hades may hold some respect for her, I think. Certainly her power is responsible for no small quantity of shades in this domain. {#CodexBoldFormat}Lord Hades and the Lady Artemis have certain traits in common, I suppose; each solitary and committed to their work. If only my Lord Hades understood that someone such as Artemis could be someone to confide in, rather than resent along with all the others on Olympus.'",
					},
				},
				Image = "Codex_Portrait_Artemis",
			},

		},
	},

	Weapons =
	{
		UnlockType = CodexUnlockTypes.Wield,
		TitleText = "Codex_WeaponsChapter",
		Entries =
		{
			SwordWeapon =
			{
				Entries =
				{
					{
						UnlockThreshold = 10,
						Text = "'...Stygius, the Blade of the Underworld, must have been among the finest weapons ever wielded, back when it was whole...'",
					},
					{
						UnlockThreshold = 250,
						Text = "'...Stygius, the Blade of the Underworld, must have been among the finest weapons ever wielded, back when it was whole. {#CodexBoldFormat}Back when the six elder gods sealed the Titans in the deepest recesses of Tartarus, that blade evidently played no small role in their success. It must have been Lord Poseidon who brandished that blade, before he opted for that trident he so likes. Now the blade lies broken, survived only by its burning soul...'",
					},
					{
						UnlockThreshold = 1500,
						Text = "'...Stygius, the Blade of the Underworld, must have been among the finest weapons ever wielded, back when it was whole. Back when the six elder gods sealed the Titans in the deepest recesses of Tartarus, that blade evidently played no small role in their success. It must have been Lord Poseidon who brandished that blade, before he opted for that trident he so likes. Now the blade lies broken, survived only by its burning soul. {#CodexBoldFormat}I knew that Master Hades would pay little heed if I provided all the shattered remnants of the thing to his own son, who naturally was able to reconstitute them into something more than functional, indeed.'",
					},
				},
				Image = "Codex_Portrait_Sword",
			},

			SpearWeapon =
			{
				Entries =
				{
					{
						UnlockThreshold = 10,
						Text = "'...It must have been a sight when Lord Hades wielded Varatha the Eternal Spear versus the Titans, driving back those fiends into the depths, together with the help of his Olympian brothers and sisters...'",
					},
					{
						UnlockThreshold = 250,
						Text = "'...It must have been a sight when Lord Hades wielded Varatha the Eternal Spear versus the Titans, driving back those fiends into the depths, together with the help of his Olympian brothers and sisters. {#CodexBoldFormat}The Master since has traded in that terrifying weapon for an even larger two-pronged fork he likes to brandish in threat, noting sometimes its superiority to the trident of Lord Poseidon, which he insists is a mere copy. Varatha, meanwhile, has seen better days -- but, it is a weapon built for war...'",
					},
					{
						UnlockThreshold = 1500,
						Text = "'...It must have been a sight when Lord Hades wielded Varatha the Eternal Spear versus the Titans, driving back those fiends into the depths, together with the help of his Olympian brothers and sisters. The Master since has traded in that terrifying weapon for an even larger two-pronged fork he likes to brandish in threat, noting sometimes its superiority to the trident of Lord Poseidon, which he insists is a mere copy. Varatha, meanwhile, has seen better days -- but, it is a weapon built for war. {#CodexBoldFormat}And war shall always find it, I suspect. After all, it now lies in the hands of the Lord Hades' heir, in whose command it much resembles the two-pronged fork Lord Hades came to favor since that time. Father and son are much alike at least in this.'",
					},
				},
				Image = "Codex_Portrait_Spear",
			},

			BowWeapon =
			{
				Entries =
				{
					{
						UnlockThreshold = 10,
						Text = "'...Coronacht, the so-called Heart-Seeker, is certainly the finest bow ever conceived, and wielded once by none other than Mistress Hera, who stood side by side with Zeus, on better terms back then, as they drove back the Titans under a storm of arrows and thunder...'",
					},
					{
						UnlockThreshold = 250,
						Text = "'...Coronacht, the so-called Heart-Seeker, is certainly the finest bow ever conceived, and wielded once by none other than Mistress Hera, who stood side by side with Zeus, on better terms back then, as they drove back the Titans under a storm of arrows and thunder. {#CodexBoldFormat}Hera since abandoned her once-warlike ways -- quite understandably, for she has greater matters to attend to now. However, Coronacht yet yearns for further bloodshed...'",
					},
					{
						UnlockThreshold = 1500,
						Text = "'...Coronacht, the so-called Heart-Seeker, is certainly the finest bow ever conceived, and wielded once by none other than Mistress Hera, who stood side by side with Zeus, on better terms back then, as they drove back the Titans under a storm of arrows and thunder. Hera since abandoned her once-warlike ways -- quite understandably, for she has greater matters to attend to now. However, Coronacht yet yearns for further bloodshed. {#CodexBoldFormat}That it shall find in the hands of Lord Hades' own son, whom I taught the ways of such weapons. I have a distate for the bow, it must be said, for it was by the bow that my own life was ended early in a manner of debatable glory. May it serve the Prince better than it served me.'",
					},
				},
				Image = "Codex_Portrait_Bow",
			},

			ShieldWeapon =
			{
				Entries =
				{
					{
						UnlockThreshold = 10,
						Text = "'...Aegis, the Shield of Chaos, predecessor to the very Aegis wielded by Lord Zeus and by Athena, his most favored daughter... the Lord of Thunder defended his brothers and sisters using that very shield when, together, they conspired to drive the Titans back into the lowest reaches of the Underworld...'",
					},
					{
						UnlockThreshold = 250,
						Text = "'...Aegis, the Shield of Chaos, predecessor to the very Aegis wielded by Lord Zeus and by Athena, his most favored daughter... the Lord of Thunder defended his brothers and sisters using that very shield when, together, they conspired to drive the Titans back into the lowest reaches of the Underworld. {#CodexBoldFormat}The shield was shattered, yet a burning effigy remains, its power still intact. A power sealed within the visage of a monstrous entity even the titans feared...'",
					},
					{
						UnlockThreshold = 1500,
						Text = "'...Aegis, the Shield of Chaos, predecessor to the very Aegis wielded by Lord Zeus and by Athena, his most favored daughter... the Lord of Thunder defended his brothers and sisters using that very shield when, together, they conspired to drive the Titans back into the lowest reaches of the Underworld. The shield was shattered, yet a burning effigy remains, its power still intact. A power sealed within the visage of a monstrous entity even the Titans feared. {#CodexBoldFormat}Its might is uncontrollable, and it scarce functions as a manner of defense. Instead, its writhing maw augments its wielder's might, shattering bone and solid rock with little effort, and considerable zeal.'",
					},
				},
				Image = "Codex_Portrait_Shield",
			},
		},
	},

	Items =
	{
		UnlockType = CodexUnlockTypes.Collect,
		TitleText = "Codex_ItemsChapter",
		Entries =
		{
			RoomRewardMetaPointDrop =
			{
				Entries =
				{
					{
						UnlockThreshold = 1,
						Text = "'...Born of Chaos, the Underworld is a domain of pure and utter darkness. Sometimes, this dark essence becomes manifest through all the raging of the dead, and all the strife that can unfold beneath the earth...'",
					},
					{
						UnlockThreshold = 100,
						Text = "'...Born of Chaos, the Underworld is a domain of pure and utter darkness. Sometimes, this dark essence becomes manifest through all the raging of the dead, and all the strife that can unfold beneath the earth. {#CodexBoldFormat}And, there are those born of this realm who can absorb that essence, gaining oneness with the Underworld, growing stronger all the while...'",
					},
					{
						UnlockThreshold = 250,
						Text = "'...Born of Chaos, the Underworld is a domain of pure and utter darkness. Sometimes, this dark essence becomes manifest through all the raging of the dead, and all the strife that can unfold beneath the earth. And, there are those born of this realm who can absorb that essence, gaining oneness with the Underworld, growing stronger all the while. {#CodexBoldFormat}That darkness, having taken root within, connects the bearer to the Underworld, makes them inseparable. Almost one and the same. Those born of darkness must remain in darkness; this is one of the Underworld's indelible laws.'",
					},
				},
				Image = "Codex_Portrait_Darkness",
			},
			WeaponUpgrade =
			{
				Entries =
				{
					{
						UnlockThreshold = 1,
						Text = "'...The master artisan called Daedalus has never known a peer, so it is little accident that the Lord Hades hand-selected him from all the shades residing in the Underworld to do his bidding for eternity, and for a hallowed place within Elysium, somewhere...",
					},
					{
						UnlockThreshold = 25,
						Text = "'...The master artisan called Daedalus has never known a peer, so it is little accident that the Lord Hades hand-selected him from all the shades residing in the Underworld to do his bidding for eternity, and for a hallowed place within Elysium, somewhere. {#CodexBoldFormat}Having designed the interlocking chambers all through Tartarus, and even the floorplan of the Lord Hades' house, Daedalus since discarded his own tools so that now others may make careful changes fitting of a genius such as he.'",
					},
				},
				Image = "Codex_Portrait_Hammer",
			},
			StackUpgrade =
			{
				Entries =
				{
					{
						UnlockThreshold = 1,
						Text = "'...There is not much to eat here in the Underworld, conventionally speaking. The pomegranate is a rare exception, having made its way down to these depths, perhaps alonside the Lord Hades, himself, when he first came to this realm aeons ago. Here, this blood-red fruit holds something of a terrifying power...'",
					},
					{
						UnlockThreshold = 25,
						Text = "'...There is not much to eat here in the Underworld, conventionally speaking. The pomegranate is a rare exception, having made its way down to these depths, perhaps alonside the Lord Hades, himself, when he first came to this realm aeons ago. Here, this blood-red fruit holds something of a terrifying power. {#CodexBoldFormat}At times it's called a window to Olympus; for in its acrid morsels we can almost see that hallowed mountaintop, and we grow closer to the gods who there reside.'",
					},
					{
						UnlockThreshold = 100,
						Text = "'...There is not much to eat here in the Underworld, conventionally speaking. The pomegranate is a rare exception, having made its way down to these depths, perhaps alonside the Lord Hades, himself, when he first came to this realm aeons ago. Here, this blood-red fruit holds something of a terrifying power. At times it's called a window to Olympus; for in its acrid morsels we can almost see that hallowed mountaintop, and we grow closer to the gods who there reside. {#CodexBoldFormat}Supposedly it is also rich in something known as {#CodexItalicFormat}antioxidants{#PreviousFormat}, whatever those are, and whatever they are for. Look, I am a warrior, not a nutritionist.'",
					},
				},
				Image = "Codex_Portrait_Pom",
			},
			LockKeyDrop =
			{
				Entries =
				{
					{
						UnlockThreshold = 1,
						Text = "'...Certain artifacts within the realm of Hades have been sealed under lock and key, to prevent tampering by those not yet prepared to harness their immeasurable might. Those keys are not so easy to procure...'",
					},
					{
						UnlockThreshold = 25,
						Text = "'...Certain artifacts within the realm of Hades have been sealed under lock and key, to prevent tampering by those not yet prepared to harness their immeasurable might. Those keys are not so easy to procure. {#CodexBoldFormat}But, there are ways. The keys lie strewn within Tartarus, perhaps beyond. True to their namesake, they crumble to dust when used; but the dust merely reforms, in time.'",
					},
				},
				Image = "Codex_Portrait_LockKey",
			},
			GiftDrop =
			{
				Entries =
				{
					{
						UnlockThreshold = 1,
						Text = "'...The food of the gods is the Underworld's number-one delicacy, and truly perhaps one of the only sources of genuine lightness here within this realm...",
					},
					{
						UnlockThreshold = 15,
						Text = "'...The food of the gods is the Underworld's number-one delicacy, and truly perhaps one of the only sources of genuine lightness here within this realm. {#CodexBoldFormat}How the substance came to be here is unclear to me, though even I have something of a taste for it by now, based on the few occasions when I've had a chance to try it for myself...",
					},
					{
						UnlockThreshold = 50,
						Text = "'...The food of the gods is the Underworld's number-one delicacy, and truly perhaps one of the only sources of genuine lightness here within this realm. How the substance came to be here is unclear to me, though even I have something of a taste for it by now, based on the few occasions when I've had a chance to try it for myself. {#CodexBoldFormat}Everyone I know in the Underworld, irrespective of their disposition, categorically enjoys the stuff. It is a prized possession, and anyone who would offer it up willingly does so genuinely as a friend.'",
					},
				},
				Image = "Codex_Portrait_Ambrosia",
			},
			RoomRewardMaxHealthDrop =
			{
				Entries =
				{
					{
						UnlockThreshold = 1,
						Text = "'...The equine Centaurs are well-known for their unlimited endurance, and although their reign has long since passed from the mortal realm above, their resolve lives on within the Underworld...'",
					},
					{
						UnlockThreshold = 50,
						Text = "'...The equine Centaurs are well-known for their unlimited endurance, and although their reign has long since passed from the mortal realm above, their resolve lives on within the Underworld. {#CodexBoldFormat}Here, their vital essence is encased in still-beating vessels, which bestow the Centaurs' power to the wielder. Whether any Centaurs yet remain alive to claim these artifacts, it is as yet unclear.'",
					},
				},
				Image = "Codex_Portrait_Heart",
			},
			RoomRewardMoneyDrop =
			{
				Entries =
				{
					{
						UnlockThreshold = 1,
						Text = "'...The Underworld is best known as the domain of death, but it is also the domain of countless wealth and riches, sent into the River Styx along with the deceased...'",
					},
					{
						UnlockThreshold = 25,
						Text = "'...The Underworld is best known as the domain of death, but it is also the domain of countless wealth and riches, sent into the River Styx along with the deceased. {#CodexBoldFormat}Here, the purpose of such coin is mostly symbolic; but there are those who value it in a manner more traditional, especially the boatman, Charon...'",
					},
					{
						UnlockThreshold = 100,
						Text = "'...The Underworld is best known as the domain of death, but it is also the domain of countless wealth and riches, sent into the River Styx along with the deceased. Here, the purpose of such coin is mostly symbolic; but there are those who value it in a manner more traditional, especially the boatman, Charon. {#CodexBoldFormat}His need of coin cannot be fully understood. He hoards the wealth, perhaps to build for himself increasingly superior river-faring craft. Fates only know what else.'",
					},
				},
				Image = "Codex_Portrait_Coin",
			},
		}
	},
}