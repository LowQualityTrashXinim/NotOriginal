using System;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Common.Elements;
using Players = NotOriginal.Common.Players;

namespace NotOriginal.Content.Items.Artifacts
{
	/// <summary>2 pieces: +80 Mastery. 4 pieces: A reaction gives +100 Mastery and +7% damage for 8s.</summary>
	public class DreamersGilt : ArtifactSet
	{
		public override int Stage => 2;

		public override void Two(ArtifactPlayer a, ElementPlayer e, Player p) => e.mastery += 80f;

		public override void Four(ArtifactPlayer a, ElementPlayer e, Player p) {
			if (a.Time(this) <= 0) return;
			e.mastery += 100f;
			p.GetDamage(DamageClass.Generic) += 0.07f;
		}

		public override void OnReaction(ArtifactPlayer a, Reaction r, Element with, NPC n) => a.Start(this, 8f);
	}

	public class DreamersGiltBloom : Artifact<DreamersGilt>
	{
		public override Piece Piece => Piece.Bloom;
	}

	public class DreamersGiltPlume : Artifact<DreamersGilt>
	{
		public override Piece Piece => Piece.Plume;
	}

	public class DreamersGiltHourglass : Artifact<DreamersGilt>
	{
		public override Piece Piece => Piece.Hourglass;
	}

	public class DreamersGiltChalice : Artifact<DreamersGilt>
	{
		public override Piece Piece => Piece.Chalice;
	}

	public class DreamersGiltCrown : Artifact<DreamersGilt>
	{
		public override Piece Piece => Piece.Crown;
	}
}
