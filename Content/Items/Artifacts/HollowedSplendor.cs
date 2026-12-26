using System;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Common.Elements;
using Players = NotOriginal.Common.Players;

namespace NotOriginal.Content.Items.Artifacts
{
	/// <summary>2 pieces: +8 defense. 4 pieces: Stone hits give +4 defense and +6% Stone damage for 6s, up to 4 times (CD: 0.3s).</summary>
	public class HollowedSplendor : ArtifactSet
	{
		public override int Stage => 2;

		public override void Two(ArtifactPlayer a, ElementPlayer e, Player p) => p.statDefense += 8;

		public override void Four(ArtifactPlayer a, ElementPlayer e, Player p) {
			p.statDefense += 4 * a.Stacks(this);
			e.element[(int)Element.Stone] += 0.06f * a.Stacks(this);
		}

		public override void OnHit(ArtifactPlayer a, NPC n, ElementShot s, bool killed) {
			if (s.element == Element.Stone && a.Rested(this, 0.3f)) a.Start(this, 6f, 4);
		}
	}

	public class HollowedSplendorBloom : Artifact<HollowedSplendor>
	{
		public override Piece Piece => Piece.Bloom;
	}

	public class HollowedSplendorPlume : Artifact<HollowedSplendor>
	{
		public override Piece Piece => Piece.Plume;
	}

	public class HollowedSplendorHourglass : Artifact<HollowedSplendor>
	{
		public override Piece Piece => Piece.Hourglass;
	}

	public class HollowedSplendorChalice : Artifact<HollowedSplendor>
	{
		public override Piece Piece => Piece.Chalice;
	}

	public class HollowedSplendorCrown : Artifact<HollowedSplendor>
	{
		public override Piece Piece => Piece.Crown;
	}
}
