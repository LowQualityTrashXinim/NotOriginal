using System;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Common.Elements;
using Players = NotOriginal.Common.Players;

namespace NotOriginal.Content.Items.Artifacts
{
	/// <summary>2 pieces: +8% damage. 4 pieces: +35% damage to Burning enemies with elemental weapons.</summary>
	public class UnspokenSmoulder : ArtifactSet
	{
		public override int Stage => 4;

		public override void Two(ArtifactPlayer a, ElementPlayer e, Player p) => p.GetDamage(DamageClass.Generic) += 0.08f;

		public override void ModifyHit(ArtifactPlayer a, NPC n, ElementShot s, ref NPC.HitModifiers m) {
			if (ElementNPC.Of(n).burning > 0) m.SourceDamage += 0.35f;
		}
	}

	public class UnspokenSmoulderBloom : Artifact<UnspokenSmoulder>
	{
		public override Piece Piece => Piece.Bloom;
	}

	public class UnspokenSmoulderPlume : Artifact<UnspokenSmoulder>
	{
		public override Piece Piece => Piece.Plume;
	}

	public class UnspokenSmoulderHourglass : Artifact<UnspokenSmoulder>
	{
		public override Piece Piece => Piece.Hourglass;
	}

	public class UnspokenSmoulderChalice : Artifact<UnspokenSmoulder>
	{
		public override Piece Piece => Piece.Chalice;
	}

	public class UnspokenSmoulderCrown : Artifact<UnspokenSmoulder>
	{
		public override Piece Piece => Piece.Crown;
	}
}
