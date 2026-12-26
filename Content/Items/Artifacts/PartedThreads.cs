using System;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Common.Elements;
using Players = NotOriginal.Common.Players;

namespace NotOriginal.Content.Items.Artifacts
{
	/// <summary>2 pieces: +50 max mana and faster mana regeneration. 4 pieces: +1% burst damage for every 8 max mana, up to +60%.</summary>
	public class PartedThreads : ArtifactSet
	{
		public override int Stage => 4;

		public override void Two(ArtifactPlayer a, ElementPlayer e, Player p) => Mana(p);

		public override void Four(ArtifactPlayer a, ElementPlayer e, Player p) {
			e.attack[(int)Attack.Burst] += Math.Min(0.6f, p.statManaMax2 / 8 * 0.01f);
		}

		static void Mana(Player p) {
			p.statManaMax2 += 50;
			p.manaRegenBonus += 20;
		}
	}

	public class PartedThreadsBloom : Artifact<PartedThreads>
	{
		public override Piece Piece => Piece.Bloom;
	}

	public class PartedThreadsPlume : Artifact<PartedThreads>
	{
		public override Piece Piece => Piece.Plume;
	}

	public class PartedThreadsHourglass : Artifact<PartedThreads>
	{
		public override Piece Piece => Piece.Hourglass;
	}

	public class PartedThreadsChalice : Artifact<PartedThreads>
	{
		public override Piece Piece => Piece.Chalice;
	}

	public class PartedThreadsCrown : Artifact<PartedThreads>
	{
		public override Piece Piece => Piece.Crown;
	}
}
