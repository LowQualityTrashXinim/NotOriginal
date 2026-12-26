using System;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Common.Elements;
using Players = NotOriginal.Common.Players;

namespace NotOriginal.Content.Items.Artifacts
{
	/// <summary>2 pieces: +8% damage. 4 pieces: Using a burst gives +8% damage for 16s, and +10% more each time you lose life during it, up to 4 times.</summary>
	public class CinnabarAscent : ArtifactSet
	{
		public override int Stage => 3;

		public override void Two(ArtifactPlayer a, ElementPlayer e, Player p) => p.GetDamage(DamageClass.Generic) += 0.08f;

		public override void Four(ArtifactPlayer a, ElementPlayer e, Player p) {
			if (a.Time(this) > 0) p.GetDamage(DamageClass.Generic) += 0.08f + 0.1f * (a.Stacks(this) - 1);
		}

		public override void OnBurst(ArtifactPlayer a) => a.Mark(this, 16f, 1);
		public override void OnLife(ArtifactPlayer a, int change) {
			if (change < 0 && a.Time(this) > 0 && a.Rested(this, 0.8f)) a.Mark(this, a.Time(this) / 60f, Math.Min(5, a.Stacks(this) + 1));
		}
	}

	public class CinnabarAscentBloom : Artifact<CinnabarAscent>
	{
		public override Piece Piece => Piece.Bloom;
	}

	public class CinnabarAscentPlume : Artifact<CinnabarAscent>
	{
		public override Piece Piece => Piece.Plume;
	}

	public class CinnabarAscentHourglass : Artifact<CinnabarAscent>
	{
		public override Piece Piece => Piece.Hourglass;
	}

	public class CinnabarAscentChalice : Artifact<CinnabarAscent>
	{
		public override Piece Piece => Piece.Chalice;
	}

	public class CinnabarAscentCrown : Artifact<CinnabarAscent>
	{
		public override Piece Piece => Piece.Crown;
	}
}
