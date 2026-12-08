GiftData =
{
	DefaultGiftData =
	{
		Value = 0,
		Locked = 5,
		Maximum = 10,
	},

	DefaultGodGiftData =
	{
		Value = 0,
		Locked = 3,
		Maximum = 5,
	},

	NPC_Achilles_01 =
	{
		Locked = 9,
		InheritFrom = {"DefaultGiftData"},
		Level1 = { Gift = "DirectionalArmorTrait" },
	},

	TrainingMelee =
	{
		InheritFrom = {"DefaultGiftData"},
		Level1 = { Gift = "ReincarnationTrait" },
	},

	NPC_Sisyphus_01 =
	{
		Locked = 9,
		InheritFrom = {"DefaultGiftData"},
		Level1 = { Gift = "MegaRubbleTrait" },
	},

	NPC_Orpheus_01 =
	{
		InheritFrom = {"DefaultGiftData"},
		Level1 = { Gift = "DistanceDamageTrait" },
	},

	NPC_NymphGhost_01 =
	{
		InheritFrom = {"DefaultGiftData"},
	},

	NPC_Hades_01 =
	{
		InheritFrom = {"DefaultGiftData"},
		Locked = 2,
	},

	NPC_Nyx_01 =
	{
		InheritFrom = {"DefaultGiftData"},
		Level1 = { Gift = "NoCollisionTrait" },
	},

	NPC_Hypnos_01 =
	{
		Locked = 7,
		InheritFrom = {"DefaultGiftData"},
		Level1 = { Gift = "RetainMoneyOnDeathTrait" },
	},

	NPC_Thanatos_Field_01 =
	{
		InheritFrom = {"DefaultGiftData"},
	},

	NPC_Dusa_01 =
	{
		Locked = 7,
		InheritFrom = {"DefaultGiftData"},
		Level1 = { Gift = "LifeOnUrnTrait" },
	},

	NPC_FurySister_01 =
	{
		Locked = 7,
		InheritFrom = {"DefaultGiftData"},
		Level1 = { Gift = "LowHealthDamageTrait" },
	},

	NPC_Charon_01 =
	{
		Locked = 7,
		InheritFrom = {"DefaultGiftData"},
		Level1 = { Gift = "ShopDurationTrait" },
	},

	NPC_Chaos_01 =
	{
		InheritFrom = {"DefaultGiftData"},
	},

	NPC_Cerberus_01 =
	{
		Value = 5,
		Locked = 9,
		Maximum = 10,
		Level6 = { Gift = "MaxHealthKeepsakeTrait" },
	},

	ZeusUpgrade =
	{
		InheritFrom = {"DefaultGodGiftData"},
		Level1 = { Gift = "ForceZeusBoonTrait" },
	},

	PoseidonUpgrade =
	{
		InheritFrom = {"DefaultGodGiftData"},
		Level1 = { Gift = "ForcePoseidonBoonTrait" },
	},

	AthenaUpgrade =
	{
		InheritFrom = {"DefaultGodGiftData"},
		Level1 = { Gift = "ForceAthenaBoonTrait" },
	},

	AresUpgrade =
	{
		InheritFrom = {"DefaultGodGiftData"},
		Level1 = { Gift = "ForceAresBoonTrait" },
	},

	DionysusUpgrade =
	{
		InheritFrom = {"DefaultGodGiftData"},
		--Level1 = { Gift = "ForceDionysusBoonTrait" },
	},

	AphroditeUpgrade =
	{
		InheritFrom = {"DefaultGodGiftData"},
		Level1 = { Gift = "ForceAphroditeBoonTrait" },
	},

	ArtemisUpgrade =
	{
		InheritFrom = {"DefaultGodGiftData"},
		Level1 = { Gift = "ForceArtemisBoonTrait" },
	},

	TrialUpgrade =
	{
		InheritFrom = {"DefaultGodGiftData"}
	},
}