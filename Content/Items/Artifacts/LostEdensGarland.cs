using System;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Common.Elements;
using Players = NotOriginal.Common.Players;

namespace NotOriginal.Content.Items.Artifacts
{
	/// <summary>2 pieces: +80 Mastery. 4 pieces: +40% Bloom, Hyperbloom and Burgeon damage, and +10% more for 10s each time one happens, up to 4 times.</summary>
	public class LostEdensGarland : ArtifactSet
	{
		public override int Stage => 3;

		public override void Two(ArtifactPlayer a, ElementPlayer e, Player p) => e.mastery += 80f;

		public override void Four(ArtifactPlayer a, ElementPlayer e, Player p) {
			float more = 0.4f + 0.1f * a.Stacks(this);
			e.reaction[(int)Reaction.Bloom] += more;
			e.reaction[(int)Reaction.Hyperbloom] += more;
			e.reaction[(int)Reaction.Burgeon] += more;
		}

		public override void OnReaction(ArtifactPlayer a, Reaction r, Element with, NPC n) {
			if (r is Reaction.Bloom or Reaction.Hyperbloom or Reaction.Burgeon) a.Start(this, 10f, 4);
		}
	}

	public class LostEdensGarlandBloom : Artifact<LostEdensGarland>
	{
		public override Piece Piece => Piece.Bloom;
	}

	public class LostEdensGarlandPlume : Artifact<LostEdensGarland>
	{
		public override Piece Piece => Piece.Plume;
	}

	public class LostEdensGarlandHourglass : Artifact<LostEdensGarland>
	{
		public override Piece Piece => Piece.Hourglass;
	}

	public class LostEdensGarlandChalice : Artifact<LostEdensGarland>
	{
		public override Piece Piece => Piece.Chalice;
	}

	public class LostEdensGarlandCrown : Artifact<LostEdensGarland>
	{
		public override Piece Piece => Piece.Crown;
	}
}
