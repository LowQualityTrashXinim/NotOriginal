using System;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Common.Elements;
using Players = NotOriginal.Common.Players;

namespace NotOriginal.Content.Items.Artifacts
{
	/// <summary>2 pieces: +15% normal and charged attack damage. 4 pieces: Every time your life goes up or down by 1% or more at once: +8% critical strike chance for 5s, up to 3 times.</summary>
	public class GrandTribunal : ArtifactSet
	{
		public override int Stage => 3;

		public override void Two(ArtifactPlayer a, ElementPlayer e, Player p) => Blows(e);

		public override void Four(ArtifactPlayer a, ElementPlayer e, Player p) {
			p.GetCritChance(DamageClass.Generic) += 8f * a.Stacks(this);
		}

		static void Blows(ElementPlayer e) {
			e.attack[(int)Attack.Normal] += 0.15f;
			e.attack[(int)Attack.Charged] += 0.15f;
		}

		public override void OnLife(ArtifactPlayer a, int change) => a.Start(this, 5f, 3);
	}

	public class GrandTribunalBloom : Artifact<GrandTribunal>
	{
		public override Piece Piece => Piece.Bloom;
	}

	public class GrandTribunalPlume : Artifact<GrandTribunal>
	{
		public override Piece Piece => Piece.Plume;
	}

	public class GrandTribunalHourglass : Artifact<GrandTribunal>
	{
		public override Piece Piece => Piece.Hourglass;
	}

	public class GrandTribunalChalice : Artifact<GrandTribunal>
	{
		public override Piece Piece => Piece.Chalice;
	}

	public class GrandTribunalCrown : Artifact<GrandTribunal>
	{
		public override Piece Piece => Piece.Crown;
	}
}
