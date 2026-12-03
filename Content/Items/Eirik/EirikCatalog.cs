using System.Collections.Generic;
using Terraria.ID;

namespace EcosDoAbismo.Content.Items.Eirik
{
	internal enum WareEffect {
		Material, Food, Mead, AgedMead, Light, Heal, ReturnToEirik, ReturnToCamp, Wind, Campfire,
		ExplorerMap, RealmCompass, Defense, MoveSpeed, Resistance, Weapon, Tool, Fishing, Fury,
		Life, Feather, Banner, MeleeDamage, RealmKey, Endurance, Damage, Critical, Chest,
		Ward, HerbBag, Luck, Invisibility, Identify, Repair, Fish, ExpandedBag, Blueprint, OdinFeather
	}

	internal sealed record EirikStock(string Id, string Title, string English, int Tier, int Price,
		WareEffect Effect, int Power = 0, int Vanilla = 0, int Seconds = 0, string AlternateId = null);

	internal static class EirikCatalog
	{
		// Prices are expressed in copper. Powers are percentages or flat amounts, and durations are in seconds.
		internal static readonly EirikStock[] All = {
			new("PaoNordico", "Pão Nórdico", "Nordic Bread", 1, 1500, WareEffect.Food, BuffID.WellFed, Seconds: 300),
			new("HidromelDoViajante", "Hidromel do Viajante", "Traveler's Mead", 1, 5000, WareEffect.Mead, 10, Seconds: 300, AlternateId: "TravelersMead"),
			new("LanternaDoNorte", "Lanterna do Norte", "Northern Lantern", 1, 10000, WareEffect.Light, 1, AlternateId: "NorthernLantern"),
			new("PocaoDeCuraRunica", "Poção de Cura Rúnica", "Runic Healing Potion", 1, 3000, WareEffect.Heal, 50),
			new("PedraDeRetorno", "Pedra de Retorno", "Return Stone", 1, 7500, WareEffect.ReturnToEirik, AlternateId: "RunicReturnStone"),
			new("CarneDefumada", "Carne Defumada", "Smoked Meat", 1, 2500, WareEffect.Food, BuffID.WellFed2, Seconds: 360),
			new("RunasDeViagem", "Runas de Viagem", "Travel Runes", 1, 2500, WareEffect.ReturnToCamp, Vanilla: ItemID.RecallPotion),
			new("BolsaDeErvas", "Bolsa de Ervas", "Herb Pouch", 1, 3500, WareEffect.HerbBag),
			new("EssenciaRunica", "Essência Rúnica", "Runic Essence", 2, 5000, WareEffect.Material, AlternateId: "RunicEssence"),
			new("PocaoDoVento", "Poção do Vento", "Wind Potion", 2, 10000, WareEffect.Wind, 15, Seconds: 300, AlternateId: "WindPotion"),
			new("FogueiraNordica", "Fogueira Nórdica", "Nordic Campfire", 2, 20000, WareEffect.Campfire, AlternateId: "NordicCampfire"),
			new("MapaDoExplorador", "Mapa do Explorador", "Explorer's Map", 2, 20000, WareEffect.ExplorerMap, 100, AlternateId: "ExplorersMap"),
			new("RunaDaProtecao", "Runa da Proteção", "Rune of Protection", 2, 30000, WareEffect.Defense, 2),
			new("PedraDeVigia", "Pedra de Vigia", "Ward Stone", 2, 18000, WareEffect.Ward, 8, Seconds: 45),
			new("HidromelEnvelhecido", "Hidromel Envelhecido", "Aged Mead", 2, 10000, WareEffect.AgedMead, 13, Seconds: 180),
			new("MachadoDoLenhador", "Machado do Lenhador", "Woodcutter's Axe", 3, 50000, WareEffect.Tool, 65, ItemID.GoldAxe, AlternateId: "NordicLumberjackAxe"),
			new("VaraNordica", "Vara Nórdica", "Nordic Fishing Rod", 3, 40000, WareEffect.Fishing, 30, ItemID.ReinforcedFishingPole, AlternateId: "NordicFishingRod"),
			new("ExpandedRunicBag", "Bolsa Expandida", "Expanded Runic Bag", 3, 100000, WareEffect.ExpandedBag),
			new("BotasDoViajante", "Botas do Viajante", "Traveler's Boots", 3, 60000, WareEffect.MoveSpeed, 10),
			new("CapaDoNorte", "Capa do Norte", "Northern Cloak", 3, 80000, WareEffect.Defense, 3),
			new("BussolaDosReinos", "Bússola dos Reinos", "Compass of the Realms", 3, 50000, WareEffect.RealmCompass, AlternateId: "RealmCompass"),
			new("PocaoDaResistencia", "Poção da Resistência", "Resistance Potion", 3, 10000, WareEffect.Resistance, 4, Seconds: 300, AlternateId: "RunicResistancePotion"),
			new("MedalhaoDaSorte", "Medalhão da Sorte", "Medallion of Fortune", 3, 80000, WareEffect.Luck, 10),
			new("PocaoDaInvisibilidade", "Poção da Invisibilidade", "Invisibility Potion", 3, 20000, WareEffect.Invisibility, Seconds: 30),
			new("PeixeDourado", "Peixe Dourado", "Gilded Fish", 3, 60000, WareEffect.Fish),
			new("MachadoRunico", "Machado Rúnico", "Runic Axe", 4, 120000, WareEffect.Weapon, 24, ItemID.GoldAxe),
			new("MarteloAncestral", "Martelo Ancestral", "Ancestral Hammer", 4, 150000, WareEffect.Weapon, 28, ItemID.GoldHammer),
			new("LancaDoNorte", "Lança do Norte", "Northern Spear", 4, 120000, WareEffect.Weapon, 22, ItemID.Spear),
			new("ArcoRunico", "Arco Rúnico", "Runic Bow", 4, 140000, WareEffect.Weapon, 23, ItemID.GoldBow),
			new("PicaretaRunica", "Picareta Rúnica", "Runic Pickaxe", 4, 100000, WareEffect.Tool, 60, ItemID.GoldPickaxe, AlternateId: "RunicPickaxe"),
			new("NordicBlueprint", "Projeto Nórdico", "Nordic Blueprint", 4, 80000, WareEffect.Blueprint),
			new("GrimorioAncestral", "Grimório Ancestral", "Ancestral Grimoire", 4, 150000, WareEffect.Weapon, 25, ItemID.BookofSkulls),
			new("EscudoNordico", "Escudo Nórdico", "Nordic Shield", 4, 100000, WareEffect.Defense, 3),
			new("PocaoDaFuria", "Poção da Fúria", "Fury Potion", 4, 20000, WareEffect.Fury, 10, Seconds: 300, AlternateId: "NordicFuryPotion"),
			new("PergaminhoDeIdentificacao", "Pergaminho de Identificação", "Scroll of Identification", 4, 12500, WareEffect.Identify),
			new("KitDeReparoRunico", "Kit de Reparo Rúnico", "Runic Repair Kit", 4, 15000, WareEffect.Repair),
			new("AmuletoDoGuardiao", "Amuleto do Guardião", "Guardian's Amulet", 5, 250000, WareEffect.Life, 20, AlternateId: "GuardianAmulet"),
			new("PenaAncestral", "Pena Ancestral", "Ancestral Feather", 5, 200000, WareEffect.Feather, 8),
			new("EstandarteNordico", "Estandarte Nórdico", "Nordic Standard", 5, 150000, WareEffect.Banner, 5, Seconds: 90, AlternateId: "NordicWarBanner"),
			new("RunaDeFenrir", "Runa de Fenrir", "Fenrir's Rune", 5, 300000, WareEffect.MeleeDamage, 8),
			new("ArmaduraDoGuardiao", "Armadura do Guardião", "Guardian's Armor", 5, 500000, WareEffect.Defense, 5),
			new("CristalAncestral", "Cristal Ancestral", "Ancestral Crystal", 5, 50000, WareEffect.Material),
			new("ChaveDosReinos", "Chave dos Reinos", "Key of the Realms", 6, 500000, WareEffect.RealmKey),
			new("EssenciaDivina", "Essência Divina", "Divine Essence", 6, 100000, WareEffect.Material),
			new("PocaoDaImortalidade", "Poção da Imortalidade", "Potion of Immortality", 6, 80000, WareEffect.Endurance, 10, Seconds: 180),
			new("ColarDeYggdrasil", "Colar de Yggdrasil", "Yggdrasil's Necklace", 6, 750000, WareEffect.Life, 40),
			new("RunaDosNoveReinos", "Runa dos Nove Reinos", "Rune of the Nine Realms", 6, 500000, WareEffect.Damage, 10),
			new("BauAncestral", "Baú Ancestral", "Ancestral Chest", 6, 250000, WareEffect.Chest),
			new("OdinsFeather", "Pena de Odin", "Odin's Feather", 6, 400000, WareEffect.OdinFeather, 15),
			new("CoroaDosNoveReinos", "Coroa dos Nove Reinos", "Crown of the Nine Realms", 7, 2000000, WareEffect.Damage, 15),
			new("LagrimaDeYggdrasil", "Lágrima de Yggdrasil", "Yggdrasil's Tear", 7, 1000000, WareEffect.Material),
			new("MedalhaoDaEternidade", "Medalhão da Eternidade", "Medallion of Eternity", 7, 2000000, WareEffect.Life, 60),
			new("RunaDoDestino", "Runa do Destino", "Rune of Destiny", 7, 1000000, WareEffect.Critical, 10),
			new("CapaOriginalDeEirik", "Capa Original de Eirik", "Eirik's Original Cloak", 7, 3000000, WareEffect.Defense, 7),
			new("ReliquiaDoPaiDeTodos", "Relíquia do Pai de Todos", "Relic of the Allfather", 7, 5000000, WareEffect.Material),

			new("FragmentoRunico", "Fragmento Rúnico", "Runic Fragment", 0, 0, WareEffect.Material),
			new("CoracaoDeFenrir", "Coração de Fenrir", "Fenrir's Heart", 0, 0, WareEffect.Material),
			new("ChaveAncestral", "Chave Ancestral", "Ancestral Key", 0, 0, WareEffect.Material),
			new("AmuletoDoViajante", "Amuleto do Viajante", "Traveler's Amulet", 0, 0, WareEffect.Life, 10),
			new("ReliquiaSelada", "Relíquia Selada", "Sealed Relic", 0, 0, WareEffect.Material),
		};
	}
}
