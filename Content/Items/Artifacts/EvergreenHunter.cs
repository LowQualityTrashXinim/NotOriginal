using System;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Common.Elements;
using Players = NotOriginal.Common.Players;

namespace NotOriginal.Content.Items.Artifacts
{
	/// <summary>2 pieces: +12% Wind damage. 4 pieces: +60% Swirl damage; Swirled enemies take x1.25 damage of the swirled element for 10s.</summary>
	public class EvergreenHunter : ArtifactSet
	{
		public override int Stage => 1;

		public override void Two(ArtifactPlayer a, ElementPlayer e, Player p) => e.element[(int)Element.Wind] += 0.12f;

		public override void Four(ArtifactPlayer a, ElementPlayer e, Player p) {
			e.reaction[(int)Reaction.Swirl] += 0.6f;
		}

		public override void OnReaction(ArtifactPlayer a, Reaction r, Element with, NPC n) {
			if (r != Reaction.Swirl) return;
			foreach (NPC t in Players.SpellGearPlayer.Near(n.Center, 7f)) {
				ElementNPC e = ElementNPC.Of(t);
				e.weak = with;
				e.weakTime = 600;
			}
		}
	}

	public class EvergreenHunterBloom : Artifact<EvergreenHunter>
	{
		public override Piece Piece => Piece.Bloom;
	}

	public class EvergreenHunterPlume : Artifact<EvergreenHunter>
	{
		public override Piece Piece => Piece.Plume;
	}

	public class EvergreenHunterHourglass : Artifact<EvergreenHunter>
	{
		public override Piece Piece => Piece.Hourglass;
	}

	public class EvergreenHunterChalice : Artifact<EvergreenHunter>
	{
		public override Piece Piece => Piece.Chalice;
	}

	public class EvergreenHunterCrown : Artifact<EvergreenHunter>
	{
		public override Piece Piece => Piece.Crown;
	}
}
