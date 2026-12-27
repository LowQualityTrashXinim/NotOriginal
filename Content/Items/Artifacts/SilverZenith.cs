using System;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Common.Elements;
using Players = NotOriginal.Common.Players;

namespace NotOriginal.Content.Items.Artifacts
{
	/// <summary>2 pieces: +80 Mastery. 4 pieces: A moonlit reaction gives +20% critical strike chance for 4s; Moonlit reactions deal 10% more.</summary>
	public class SilverZenith : ArtifactSet
	{
		public override int Stage => 4;

		public override void Two(ArtifactPlayer a, ElementPlayer e, Player p) => e.mastery += 80f;

		public override void Four(ArtifactPlayer a, ElementPlayer e, Player p) {
			e.moonBoost += 0.1f;
			if (a.Time(this) > 0) p.GetCritChance(DamageClass.Generic) += 20f;
		}

		public override void OnReaction(ArtifactPlayer a, Reaction r, Element with, NPC n) {
			if (r is Reaction.Electrocharge or Reaction.Bloom or Reaction.Crystallize && a.Player.GetModPlayer<ElementPlayer>().blessed) a.Start(this, 4f);
		}
	}

	public class SilverZenithBloom : Artifact<SilverZenith>
	{
		public override Piece Piece => Piece.Bloom;
	}

	public class SilverZenithPlume : Artifact<SilverZenith>
	{
		public override Piece Piece => Piece.Plume;
	}

	public class SilverZenithHourglass : Artifact<SilverZenith>
	{
		public override Piece Piece => Piece.Hourglass;
	}

	public class SilverZenithChalice : Artifact<SilverZenith>
	{
		public override Piece Piece => Piece.Chalice;
	}

	public class SilverZenithCrown : Artifact<SilverZenith>
	{
		public override Piece Piece => Piece.Crown;
	}
}
