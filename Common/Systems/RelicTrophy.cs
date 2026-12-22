using Terraria.ID;
using Terraria.ModLoader;
using Pl = NotOriginal.Content.Items.Placeable;

namespace NotOriginal.Common.Systems
{
	/// <summary>Every trophy a Relic weapon can take, roughly in progression order.</summary>
	public enum Trophy
	{
		KingSlime, Rootwarden, EyeOfCthulhu, Burrowmother, Gloomcap, EaterOfWorlds, BrainOfCthulhu, Matriarch, Lanternkeeper,
		QueenBee, Skeletron, Deerclops, Cinderbell, Colossus,
		WallOfFlesh, QueenSlime, Cantor, Mirrin, Refractor,
		Destroyer, Retinazer, Spazmatism, SkeletronPrime, Clockwork, Rimeheart,
		Plantera, Archivist, Heartbloom, Golem, Sovereign, Herald, DukeFishron, EmpressOfLight,
		LunaticCultist, Penumbra,
		MoonLord, Cartographer, Mimesis, Original, Unwritten,
		Count
	}

	public static class RelicTrophies
	{
		/// <summary>The trophy item for each Trophy.</summary>
		public static int Item(Trophy t) => t switch {
			Trophy.KingSlime => ItemID.KingSlimeTrophy,
			Trophy.EyeOfCthulhu => ItemID.EyeofCthulhuTrophy,
			Trophy.EaterOfWorlds => ItemID.EaterofWorldsTrophy,
			Trophy.BrainOfCthulhu => ItemID.BrainofCthulhuTrophy,
			Trophy.QueenBee => ItemID.QueenBeeTrophy,
			Trophy.Skeletron => ItemID.SkeletronTrophy,
			Trophy.Deerclops => ItemID.DeerclopsTrophy,
			Trophy.WallOfFlesh => ItemID.WallofFleshTrophy,
			Trophy.QueenSlime => ItemID.QueenSlimeTrophy,
			Trophy.Destroyer => ItemID.DestroyerTrophy,
			Trophy.Retinazer => ItemID.RetinazerTrophy,
			Trophy.Spazmatism => ItemID.SpazmatismTrophy,
			Trophy.SkeletronPrime => ItemID.SkeletronPrimeTrophy,
			Trophy.Plantera => ItemID.PlanteraTrophy,
			Trophy.Golem => ItemID.GolemTrophy,
			Trophy.DukeFishron => ItemID.DukeFishronTrophy,
			Trophy.EmpressOfLight => ItemID.FairyQueenTrophy,
			Trophy.LunaticCultist => ItemID.AncientCultistTrophy,
			Trophy.MoonLord => ItemID.MoonLordTrophy,
			Trophy.Rootwarden => ModContent.ItemType<Pl.RootwardenTrophyItem>(),
			Trophy.Burrowmother => ModContent.ItemType<Pl.BurrowmotherTrophyItem>(),
			Trophy.Gloomcap => ModContent.ItemType<Pl.GloomcapTrophyItem>(),
			Trophy.Matriarch => ModContent.ItemType<Pl.MatriarchTrophyItem>(),
			Trophy.Lanternkeeper => ModContent.ItemType<Pl.LanternkeeperTrophyItem>(),
			Trophy.Cinderbell => ModContent.ItemType<Pl.CinderbellTrophyItem>(),
			Trophy.Colossus => ModContent.ItemType<Pl.ColossusTrophyItem>(),
			Trophy.Cantor => ModContent.ItemType<Pl.CantorTrophyItem>(),
			Trophy.Mirrin => ModContent.ItemType<Pl.MirrinTrophyItem>(),
			Trophy.Refractor => ModContent.ItemType<Pl.RefractorTrophyItem>(),
			Trophy.Clockwork => ModContent.ItemType<Pl.ClockworkTrophyItem>(),
			Trophy.Rimeheart => ModContent.ItemType<Pl.RimeheartTrophyItem>(),
			Trophy.Archivist => ModContent.ItemType<Pl.ArchivistTrophyItem>(),
			Trophy.Heartbloom => ModContent.ItemType<Pl.HeartbloomTrophyItem>(),
			Trophy.Sovereign => ModContent.ItemType<Pl.SovereignTrophyItem>(),
			Trophy.Herald => ModContent.ItemType<Pl.HeraldTrophyItem>(),
			Trophy.Penumbra => ModContent.ItemType<Pl.PenumbraTrophyItem>(),
			Trophy.Cartographer => ModContent.ItemType<Pl.CartographerTrophyItem>(),
			Trophy.Mimesis => ModContent.ItemType<Pl.MimesisTrophyItem>(),
			Trophy.Original => ModContent.ItemType<Pl.OriginalTrophyItem>(),
			Trophy.Unwritten => ModContent.ItemType<Pl.UnwrittenTrophyItem>(),
			_ => 0,
		};

		/// <summary>Base damage each trophy adds, by when its boss is beaten.</summary>
		public static int Power(Trophy t) => t switch {
			< Trophy.WallOfFlesh => 3,
			< Trophy.Destroyer => 5,
			< Trophy.Plantera => 7,
			< Trophy.LunaticCultist => 9,
			< Trophy.MoonLord => 12,
			_ => 16,
		};
	}
}
