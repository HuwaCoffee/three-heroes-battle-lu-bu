--[[ **CREDITS** ]]

OnLoad
{
	function( triggerArgs )
		Credits =
		{

		"InGameCredits_Header_Supergiant",

		"InGameCredits_Craft_Amir",
		"InGameCredits_Name_Amir",
		"InGameCredits_Craft_Gavin",
		"InGameCredits_Name_Gavin",
		"InGameCredits_Craft_Greg",
		"InGameCredits_Name_Greg",
		"InGameCredits_Craft_Andrew",
		"InGameCredits_Name_Andrew",
		"InGameCredits_Craft_Darren",
		"InGameCredits_Name_Darren",
		"InGameCredits_Craft_Jen",
		"InGameCredits_Name_Jen",
		"InGameCredits_Craft_Logan",
		"InGameCredits_Name_Logan",
		"InGameCredits_Craft_Michael",
		"InGameCredits_Name_Michael",
		"InGameCredits_Craft_Chris",
		"InGameCredits_Name_Chris",
		"InGameCredits_Craft_Camilo",
		"InGameCredits_Name_Camilo",
		"InGameCredits_Craft_Josh",
		"InGameCredits_Name_Josh",
		"InGameCredits_Craft_Morgan",
		"InGameCredits_Name_Morgan",

		"InGameCredits_AdditionalCraft_Ashley",
		"InGameCredits_AdditionalName_Ashley",

		"InGameCredits_AdditionalCraft_Cliff",
		"InGameCredits_AdditionalName_Cliff",

		"InGameCredits_AdditionalCraft_Earbash",
		"InGameCredits_AdditionalName_Earbash",

		"InGameCredits_AdditionalCraft_TRC",
		"InGameCredits_AdditionalName_TRC",
		"InGameCredits_AdditionalName_TRC_01",
		"InGameCredits_AdditionalName_TRC_02",
		"InGameCredits_AdditionalName_TRC_03",
		"InGameCredits_AdditionalName_TRC_04",
		"InGameCredits_AdditionalName_TRC_05",

		"InGameCredits_AdditionalCraft_SDL",
		"InGameCredits_AdditionalName_SDL",

		"InGameCredits_SectionHead_VoiceActors",
		"InGameCredits_SpecialThanks_Voice_01",
		"InGameCredits_SpecialThanks_Voice_03",
		"InGameCredits_SpecialThanks_Voice_02",

		"InGameCredits_SectionHead_SpecialThanks",

		"InGameCredits_SpecialThanks_01",
		"InGameCredits_SpecialThanks_02",
		"InGameCredits_SpecialThanks_03",
		"InGameCredits_SpecialThanks_04",
		"InGameCredits_SpecialThanks_05",
		"InGameCredits_SpecialThanks_06",
		"InGameCredits_SpecialThanks_07",
		"InGameCredits_SpecialThanks_08",
		"InGameCredits_SpecialThanks_09",
		"InGameCredits_SpecialThanks_11",
		"InGameCredits_SpecialThanks_10",
		"InGameCredits_SpecialThanks_12",
		"InGameCredits_SpecialThanks_13",
		"InGameCredits_SpecialThanks_14",
		"InGameCredits_SpecialThanks_15",
		"InGameCredits_SpecialThanks_16",
		"InGameCredits_SpecialThanks_17",
		"InGameCredits_SpecialThanks_18",
		"InGameCredits_SpecialThanks_19",
		"InGameCredits_SpecialThanks_20",
		"InGameCredits_SpecialThanks_21",
		"InGameCredits_SpecialThanks_22",
		"InGameCredits_SpecialThanks_23",

		"InGameCredits_SectionHead_Friends_Family",

		"InGameCredits_Dedication_01",
		"InGameCredits_Dedication_02",

		"InGameCredits_SpecialThanks_FF_02",
		"InGameCredits_SpecialThanks_FF_03",
		"InGameCredits_SpecialThanks_FF_04",
		"InGameCredits_SpecialThanks_FF_05",
		"InGameCredits_SpecialThanks_FF_24",
		"InGameCredits_SpecialThanks_FF_06",
		"InGameCredits_SpecialThanks_FF_07",
		"InGameCredits_SpecialThanks_FF_08",
		"InGameCredits_SpecialThanks_FF_09",
		"InGameCredits_SpecialThanks_FF_10",
		"InGameCredits_SpecialThanks_FF_11",
		"InGameCredits_SpecialThanks_FF_12",
		"InGameCredits_SpecialThanks_FF_13",
		"InGameCredits_SpecialThanks_FF_14",
		"InGameCredits_SpecialThanks_FF_15",
		"InGameCredits_SpecialThanks_FF_16",
		"InGameCredits_SpecialThanks_FF_17",
		"InGameCredits_SpecialThanks_FF_18",
		"InGameCredits_SpecialThanks_FF_19",
		"InGameCredits_SpecialThanks_FF_20",
		"InGameCredits_SpecialThanks_FF_21",
		"InGameCredits_SpecialThanks_FF_22",
		"InGameCredits_SpecialThanks_FF_23",
	--	"InGameCredits_SpecialThanks_FF_24",

		"InGameCredits_Legal_FMOD",

		"InGameCredits_Legal_Xamarin_01",
		"InGameCredits_Legal_Xamarin_02",

		"InGameCredits_Legal_Supergiant_01",
	--	"InGameCredits_Legal_Supergiant_02",


	--	"InGameCredits_ThankYou",


		}

		function SetupCredits(creditCenter)

			creditScreenCenterOffsetX = 520

			if creditCenter == nil then
				creditsAnchor = SpawnObstacle({ Name = "InvisibleTarget", Group = "CreditsHelpers", DestinationName = "Player", OffsetX = creditScreenCenterOffsetX })
				creditsDestination = SpawnObstacle({ Name = "InvisibleTarget", Group = "CreditsHelpers", DestinationName = "Player", OffsetY = -8000, OffsetX = creditScreenCenterOffsetX })
			else
				creditsAnchor = SpawnObstacle({ Name = "InvisibleTarget", Group = "CreditsHelpers", DestinationId = creditCenter, OffsetX = creditScreenCenterOffsetX })
				creditsDestination = SpawnObstacle({ Name = "InvisibleTarget", Group = "CreditsHelpers", DestinationId = creditCenter, OffsetY = -8000, OffsetX = creditScreenCenterOffsetX })
			end

		end

		creditsOpeningFadeInterval = 0.4
		creditsScrollSpeed = 105

		function StartCredits()

			creditOffsetX = -200
			creditOffsetY = -400

			creditNameCraftBuffer = 40
			creditTeamFadeDuration = 0.6

			for k, creditString in pairs(Credits) do

				-- fade by column for Supergiant only
				if creditString == "InGameCredits_Craft_Greg" or creditString == "InGameCredits_Craft_Darren" or creditString == "InGameCredits_Craft_Logan" or creditString == "InGameCredits_Craft_Chris" or creditString == "InGameCredits_Craft_Josh" then
					wait(creditTeamFadeDuration)
				end

				-- special case Supergiant Credits
				if creditString == "InGameCredits_Header_Supergiant" then
					DisplayHeaderText(creditString, 0, creditOffsetY)
					creditOffsetY = creditOffsetY + 85
					wait(creditTeamFadeDuration)
				end

				if string.match(creditString, "^InGameCredits_Craft_") then
					if creditString == "InGameCredits_Craft_Amir" then
						DisplayCraftText(creditString, creditOffsetX, creditOffsetY)
					else
						CreditBuffer("Team")
						DisplayCraftText(creditString, creditOffsetX, creditOffsetY)
					end
				end

				if string.match(creditString, "^InGameCredits_Name") then
					DisplayNameText(creditString, creditOffsetX, creditOffsetY + creditNameCraftBuffer)
				end



				-- space out additional credits
				if creditString == "InGameCredits_Name_Morgan" then
					creditOffsetY = creditOffsetY + 180
				end

				-- single-file rest of credits
				if string.match(creditString, "^InGameCredits_SectionHead") then
					creditOffsetY = creditOffsetY + 300
					DisplayHeaderText(creditString, 0, creditOffsetY)
					CreditBuffer("Header")
				end

				if string.match(creditString, "^InGameCredits_Dedication") then
					creditOffsetY = creditOffsetY + 30
					DisplayDedicationText(creditString, 0, creditOffsetY)
				end

				if string.match(creditString, "^InGameCredits_AdditionalCraft") then
					CreditBuffer("Additional")
					DisplayCraftText(creditString, 0, creditOffsetY)
				end

				if string.match(creditString, "^InGameCredits_AdditionalName") then
					DisplayNameText(creditString, 0, creditOffsetY + creditNameCraftBuffer)
					if string.match(creditString, "^InGameCredits_AdditionalName_TRC") and not string.match(creditString, "InGameCredits_AdditionalName_TRC_05") then
						CreditBuffer("Special")
					end
				end

				if string.match(creditString, "^InGameCredits_SpecialThanks") then
					CreditBuffer("Special")
					DisplayNameText(creditString, 0, creditOffsetY + creditNameCraftBuffer)
				end

				-- space out legal
				if creditString == "InGameCredits_Legal_FMOD" then
					creditOffsetY = creditOffsetY + 150
				end
				if string.match(creditString, "^InGameCredits_Legal") then
					CreditBuffer("Legal")
					DisplayLegalText(creditString, 0, creditOffsetY + creditNameCraftBuffer)
				end

				if string.match(creditString, "^InGameCredits_ThankYou") then
					creditOffsetY = creditOffsetY + 300
					DisplayHeaderText(creditString, 0, creditOffsetY + creditNameCraftBuffer)
				end
			end

			wait(8.2)
			Move({ Id = creditsAnchor, DestinationId = creditsDestination, Speed = creditsScrollSpeed })

		end

		CreditYOffsetsTeam = { }

		function CreditBuffer(creditBufferType)

			if creditBufferType == "Team" then

				-- allow same offset Y once
				if CreditYOffsetsTeam[creditOffsetY] == nil then
					CreditYOffsetsTeam[creditOffsetY] = 1
				elseif CreditYOffsetsTeam[creditOffsetY] == 1 then
					CreditYOffsetsTeam[creditOffsetY] = 2
					creditOffsetY = creditOffsetY + 120
				end

				-- flip the column sides
				creditOffsetX = -creditOffsetX

			elseif creditBufferType == "Header" then
				creditOffsetY = creditOffsetY + 30
			elseif creditBufferType == "Additional" then
				creditOffsetY = creditOffsetY + 120
			elseif creditBufferType == "Special" then
				creditOffsetY = creditOffsetY + 60
			elseif creditBufferType == "Legal" then
				creditOffsetY = creditOffsetY + 20
			end

		end

		function DisplayHeaderText(creditString, creditOffsetX, creditOffsetY)

			CreateTextBox({
			Text = creditString, Id = creditsAnchor, OffsetX = creditOffsetX, OffsetY = creditOffsetY,
			Font="SpectralSCExtraLight",
			Justification = "Center",
			Scale = 0.85,
			Color = Color.White,
			ShadowColor = {0,0,0,1.0},
			OutlineColor = {0,0,0,0},
			ShadowOffset={0,0}
			})

		end

		function DisplayCraftText(creditString, creditOffsetX, creditOffsetY)

			CreateTextBox({
			Text = creditString, Id = creditsAnchor, OffsetX = creditOffsetX, OffsetY = creditOffsetY,
			Font="AlegreyaSansExtraBold",
			Justification = "Center",
			Scale = 0.8,
			Color = Color.White,
			ShadowColor = {0,0,0,1.0},
			OutlineColor = {0,0,0,0},
			ShadowOffset={0,0}
			})

		end

		function DisplayDedicationText(creditString, creditOffsetX, creditOffsetY)

			CreateTextBox({
			Text = creditString, Id = creditsAnchor, OffsetX = creditOffsetX, OffsetY = creditOffsetY,
			Font="AlegreyaSansExtraBold",
			Justification = "Center",
			Scale = 0.7,
			Color = Color.White,
			ShadowColor = {0,0,0,1.0},
			OutlineColor = {0,0,0,0},
			ShadowOffset={0,0}
			})

		end

		function DisplayNameText(creditString, creditOffsetX, creditOffsetY)

			CreateTextBox({
			Text = creditString, Id = creditsAnchor, OffsetX = creditOffsetX, OffsetY = creditOffsetY,
			Font="AlegreyaSansExtraBold",
			Justification = "Center",
			Scale = 0.8,
			Color = Color.White,
			ShadowColor = {0,0,0,1.0},
			OutlineColor = {0,0,0,0},
			ShadowOffset={0,0}
			})

		end

		function DisplayLegalText(creditString, creditOffsetX, creditOffsetY)

			CreateTextBox({
			Text = creditString, Id = creditsAnchor, OffsetX = creditOffsetX, OffsetY = creditOffsetY,
			Font="UbuntuMono16",
			Justification = "Center",
			Scale = 0.72,
			Color = Color.White,
			ShadowColor = {0,0,0,0},
			OutlineColor = {0,0,0,0},
			ShadowOffset={0,0}
			})

		end
	end
}
