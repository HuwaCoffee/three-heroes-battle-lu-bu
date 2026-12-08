--[[ **LOCALIZATION SCRIPTS** ]]

-- Localization Ids used for localization lookups
LocId_Story_Friend = 1
LocId_Story_Badass = 2
LocId_Story_Joker = 3
LocId_Story_Psycho = 4
LocId_Story_Mascot = 5
LocId_Story_Knight = 6
LocId_Story_Vamp = 7
LocId_Story_Doc = 8
LocId_Story_Diva = 9
LocId_Story_Coach = 10

LocalizationData = {}

--[[ ** English Defaults ** ]]
-- individual languages should override in language specific files.

local GenderData =
{
	Male = {
		Gender = "Char_Gender_Male",
		PronounSub = "Char_PronounSub_Male",
		PronounObj = "Char_PronounObj_Male",
		PronounPos = "Char_PronounPos_Male",
		PronounPos2 = "Char_PronounPos2_Male",
		PronounSubC = "Char_PronounSubC_Male",
		PronounObjC = "Char_PronounObjC_Male",
		PronounPosC = "Char_PronounPosC_Male",
		PronounPos2C = "Char_PronounPos2C_Male",
		PronounToBe = "Char_PronounToBeSingular",
		PronounToBePast = "Char_PronounToBePastSingular",
		PronounMark = "Char_PronounMarkSingular",
		PronounSubContraction = "Char_PronounSubContractionSingular",
		VerbPresentKnow = "Char_VerbToKnowPresentSingular",
		Lineage = "Lineage_Male",
		Parentage = "Parentage_Male",
		SiblingStatus = "Sibling_Male",
		MiscHonorific = "Misc_Honorific_Male",
		YouthName = "YouthName_Male",
		FormalTitle = "FormalTitle_Male",
	},

	Female = {
		Gender = "Char_Gender_Female",
		PronounSub = "Char_PronounSub_Female",
		PronounObj = "Char_PronounObj_Female",
		PronounPos = "Char_PronounPos_Female",
		PronounPos2 = "Char_PronounPos2_Female",
		PronounSubC = "Char_PronounSubC_Female",
		PronounObjC = "Char_PronounObjC_Female",
		PronounPosC = "Char_PronounPosC_Female",
		PronounPos2C = "Char_PronounPos2C_Female",
		PronounToBe = "Char_PronounToBeSingular",
		PronounToBePast = "Char_PronounToBePastSingular",
		PronounMark = "Char_PronounMarkSingular",
		PronounSubContraction = "Char_PronounSubContractionSingular",
		VerbPresentKnow = "Char_VerbToKnowPresentSingular",
		Lineage = "Lineage_Female",
		Parentage = "Parentage_Female",
		SiblingStatus = "Sibling_Female",
		MiscHonorific = "Misc_Honorific_Female",
		YouthName = "YouthName_Female",
		FormalTitle = "FormalTitle_Female",
	},

	Neuter = {
		Gender = "Char_Gender_X",
		PronounSub = "Char_PronounSub_X",
		PronounObj = "Char_PronounObj_X",
		PronounPos = "Char_PronounPos_X",
		PronounPos2 = "Char_PronounPos2_X",
		PronounSubC = "Char_PronounSubC_X",
		PronounObjC = "Char_PronounObjC_X",
		PronounPosC = "Char_PronounPosC_X",
		PronounPos2C = "Char_PronounPos2C_X",
		PronounToBe = "Char_PronounToBePlural",
		PronounToBePast = "Char_PronounToBePastPlural",
		PronounMark = "Char_PronounMarkPlural",
		PronounSubContraction = "Char_PronounSubContractionPlural",
		VerbPresentKnow = "Char_VerbToKnowPresentPlural",
		Lineage = "Lineage_X",
		Parentage = "Parentage_X",
		SiblingStatus = "Sibling_X",
		MiscHonorific = "Misc_Honorific_X",
		YouthName = "YouthName_X",
		FormalTitle = "FormalTitle_X",
	}
}

LocalizationData[LocId_Story_Friend] = GenderData.Male
LocalizationData[LocId_Story_Badass] = GenderData.Female
LocalizationData[LocId_Story_Joker] = GenderData.Male
LocalizationData[LocId_Story_Psycho] = GenderData.Female
LocalizationData[LocId_Story_Mascot] = GenderData.Male
LocalizationData[LocId_Story_Knight] = GenderData.Male
LocalizationData[LocId_Story_Vamp] = GenderData.Female
LocalizationData[LocId_Story_Doc] = GenderData.Male
LocalizationData[LocId_Story_Diva] = GenderData.Female

function SetupCoachGender( gender )

	if gender == "m" then
		LocalizationData[LocId_Story_Coach] = GenderData.Male
	elseif gender == "n" then
		LocalizationData[LocId_Story_Coach] = GenderData.Neuter
	elseif gender == "f" then
		LocalizationData[LocId_Story_Coach] = GenderData.Female
	else
		DebugPrint({ Text = "Invalide gender, defaulting to female" })
		LocalizationData[LocId_Story_Coach] = GenderData.Female
	end

end

function ToggleGender()
	if not clickedGenderTooltipOnce and Coach.Gender ~= "Char_Gender_X" then
		clickedGenderTooltipOnce = true
		if Coach.Gender == "Char_Gender_Male" then
			rolledMale = true
			SetCoachFemale()
		elseif Coach.Gender == "Char_Gender_Female" then
			rolledFemale = true
			SetCoachMale()
		end
	elseif clickedGenderTooltipOnce and not clickedGenderTooltipTwice and Coach.Gender ~= "Char_Gender_X" then
		clickedGenderTooltipTwice = true
		SetCoachNeutral()
	else
		if rolledFemale then
			if Coach.Gender == "Char_Gender_X" then
				SetCoachFemale()
			elseif Coach.Gender == "Char_Gender_Female" then
				SetCoachMale()
			elseif Coach.Gender == "Char_Gender_Male" then
				SetCoachNeutral()
			end
		else
			if Coach.Gender == "Char_Gender_X" then
				SetCoachMale()
			elseif Coach.Gender == "Char_Gender_Male" then
				SetCoachFemale()
			elseif Coach.Gender == "Char_Gender_Female" then
				SetCoachNeutral()
			end
		end
	end

end

function SetCoachFemale()
	Coach.Gender = "Char_Gender_Female"
	SetConfigOption({ Name = "CoachGender", Value = Coach.Gender })
	Coach.JokerNickName = "Coach_JokerNickName_Alt"
	Coach.PsychoNickName = "Coach_PsychoNickname_Female"
	Coach.DocNickName = "Coach_DocNickname_Female"
	Coach.BardNickName = "Coach_BardNickname_Female"
	SetFemalePronouns( Coach )
	introRukeyComment = "JokerIntroComment01"
	SetupCoachGender( "f" )
end

function SetCoachMale()
	Coach.Gender = "Char_Gender_Male"
	SetConfigOption({ Name = "CoachGender", Value = Coach.Gender })
	Coach.JokerNickName = "Coach_JokerNickName"
	Coach.PsychoNickName = "Coach_PsychoNickname_Male"
	Coach.DocNickName = "Coach_DocNickname_Male"
	Coach.BardNickName = "Coach_BardNickname_Male"
	SetMalePronouns( Coach )
	introRukeyComment = "JokerIntroComment01"
	SetupCoachGender( "m" )
end

function SetCoachNeutral()
	Coach.Gender = "Char_Gender_X"
	SetConfigOption({ Name = "CoachGender", Value = Coach.Gender })
	Coach.JokerNickName = "Coach_JokerNickName"
	Coach.PsychoNickName = "Coach_PsychoNickname_X"
	Coach.DocNickName = "Coach_DocNickname_X"
	Coach.BardNickName = "Coach_BardNickname_X"
	SetNeutralPronouns( Coach )
	introRukeyComment = "JokerIntroComment02"
	SetupCoachGender( "n" )
end

function SetMalePronouns( character )
	character.PronounSub = "Char_PronounSub_Male"
	character.PronounObj = "Char_PronounObj_Male"
	character.PronounPos = "Char_PronounPos_Male"
	character.PronounPos2 = "Char_PronounPos2_Male"
	character.PronounSubC = "Char_PronounSubC_Male"
	character.PronounObjC = "Char_PronounObjC_Male"
	character.PronounPosC = "Char_PronounPosC_Male"
	character.PronounPos2C = "Char_PronounPos2C_Male"
	character.PronounToBe = "Char_PronounToBeSingular"
	character.PronounToBePast = "Char_PronounToBePastSingular"
	character.PronounMark = "Char_PronounMarkSingular"
	character.PronounSubContraction = "Char_PronounSubContractionSingular"
	character.VerbPresentKnow = "Char_VerbToKnowPresentSingular"
	character.Lineage = "Lineage_Male"
	character.Parentage = "Parentage_Male"
	character.SiblingStatus = "Sibling_Male"
	character.YouthName = "YouthName_Male"
	character.FormalTitle = "FormalTitle_Male"
	character.MiscHonorific = "Misc_Honorific_Male"
end

function SetFemalePronouns( character )
	character.PronounSub = "Char_PronounSub_Female"
	character.PronounObj = "Char_PronounObj_Female"
	character.PronounPos = "Char_PronounPos_Female"
	character.PronounPos2 = "Char_PronounPos2_Female"
	character.PronounSubC = "Char_PronounSubC_Female"
	character.PronounObjC = "Char_PronounObjC_Female"
	character.PronounPosC = "Char_PronounPosC_Female"
	character.PronounPos2C = "Char_PronounPos2C_Female"
	character.PronounToBe = "Char_PronounToBeSingular"
	character.PronounToBePast = "Char_PronounToBePastSingular"
	character.PronounMark = "Char_PronounMarkSingular"
	character.PronounSubContraction = "Char_PronounSubContractionSingular"
	character.VerbPresentKnow = "Char_VerbToKnowPresentSingular"
	character.Lineage = "Lineage_Female"
	character.Parentage = "Parentage_Female"
	character.SiblingStatus = "Sibling_Female"
	character.YouthName = "YouthName_Female"
	character.FormalTitle = "FormalTitle_Female"
	character.MiscHonorific = "Misc_Honorific_Female"
end

function SetNeutralPronouns( character )
	character.PronounSub = "Char_PronounSub_X"
	character.PronounObj = "Char_PronounObj_X"
	character.PronounPos = "Char_PronounPos_X"
	character.PronounPos2 = "Char_PronounPos2_X"
	character.PronounSubC = "Char_PronounSubC_X"
	character.PronounObjC = "Char_PronounObjC_X"
	character.PronounPosC = "Char_PronounPosC_X"
	character.PronounPos2C = "Char_PronounPos2C_X"
	character.PronounToBe = "Char_PronounToBePlural"
	character.PronounToBePast = "Char_PronounToBePastPlural"
	character.PronounMark = "Char_PronounMarkPlural"
	character.PronounSubContraction = "Char_PronounSubContractionPlural"
	character.VerbPresentKnow = "Char_VerbToKnowPresentPlural"
	character.Lineage = "Lineage_X"
	character.Parentage = "Parentage_X"
	character.SiblingStatus = "Sibling_X"
	character.YouthName = "YouthName_X"
	character.FormalTitle = "FormalTitle_X"
	character.MiscHonorific = "Misc_Honorific_X"
end

function ReloadLocalizationData()

	if LocalizationData[LocId_Story_Coach] == nil and Coach ~= nil then

		local savedGender = GetConfigOptionValue({ Name = "CoachGender" })
		if savedGender ~= nil and savedGender ~= "" then
			Coach.Gender = savedGender
		end

		if Coach.Gender == "Char_Gender_Male" then
			SetCoachMale()
		elseif Coach.Gender == "Char_Gender_X" then
			SetCoachNeutral()
		elseif Coach.Gender == "Char_Gender_Female" then
			SetCoachFemale()
		else
			DebugPrint({ Text = "No gender set for coach, defaulting to female" })
			SetCoachFemale()
		end

	end

end