using System;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Common.Elements;
using Players = NotOriginal.Common.Players;

namespace NotOriginal.Content.Items.Artifacts
{
	/// <summary>2 pieces: +12% Stone damage. 4 pieces: Picking up a crystal shard gives +25% damage of its element for 10s.</summary>
	public class WeatheredStrata : ArtifactSet
	{
		public override int Stage => 2;

		public override void Two(ArtifactPlayer a, ElementPlayer e, Player p) => e.element[(int)Element.Stone] += 0.12f;

		public override void Four(ArtifactPlayer a, ElementPlayer e, Player p) {
			if (a.Time(this) > 0) e.element[a.Stacks(this)] += 0.25f;
		}

		// The stack count is the shard's element.
		public override void OnShard(ArtifactPlayer a, Element e) => a.Mark(this, 10f, (int)e);
	}

	public class WeatheredStrataBloom : Artifact<WeatheredStrata>
	{
		public override Piece Piece => Piece.Bloom;
	}

	public class WeatheredStrataPlume : Artifact<WeatheredStrata>
	{
		public override Piece Piece => Piece.Plume;
	}

	public class WeatheredStrataHourglass : Artifact<WeatheredStrata>
	{
		public override Piece Piece => Piece.Hourglass;
	}

	public class WeatheredStrataChalice : Artifact<WeatheredStrata>
	{
		public override Piece Piece => Piece.Chalice;
	}

	public class WeatheredStrataCrown : Artifact<WeatheredStrata>
	{
		public override Piece Piece => Piece.Crown;
	}
}
