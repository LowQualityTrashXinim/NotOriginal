using System;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Common.Elements;
using Players = NotOriginal.Common.Players;

namespace NotOriginal.Content.Items.Artifacts
{
	/// <summary>2 pieces: +12% Fire damage. 4 pieces: +40% Overload damage, +15% Vaporize and Melt; Using a skill gives +6% Fire damage for 10s, up to 3 times.</summary>
	public class KindledCoven : ArtifactSet
	{
		public override int Stage => 2;

		public override void Two(ArtifactPlayer a, ElementPlayer e, Player p) => e.element[(int)Element.Fire] += 0.12f;

		public override void Four(ArtifactPlayer a, ElementPlayer e, Player p) {
			e.reaction[(int)Reaction.Overload] += 0.4f;
			e.reaction[(int)Reaction.Vaporize] += 0.15f;
			e.reaction[(int)Reaction.Melt] += 0.15f;
			e.element[(int)Element.Fire] += 0.06f * a.Stacks(this);
		}

		public override void OnSkill(ArtifactPlayer a) => a.Start(this, 10f, 3);
	}

	public class KindledCovenBloom : Artifact<KindledCoven>
	{
		public override Piece Piece => Piece.Bloom;
	}

	public class KindledCovenPlume : Artifact<KindledCoven>
	{
		public override Piece Piece => Piece.Plume;
	}

	public class KindledCovenHourglass : Artifact<KindledCoven>
	{
		public override Piece Piece => Piece.Hourglass;
	}

	public class KindledCovenChalice : Artifact<KindledCoven>
	{
		public override Piece Piece => Piece.Chalice;
	}

	public class KindledCovenCrown : Artifact<KindledCoven>
	{
		public override Piece Piece => Piece.Crown;
	}
}
