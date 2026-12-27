using System;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Common.Elements;
using Players = NotOriginal.Common.Players;

namespace NotOriginal.Content.Items.Artifacts
{
	/// <summary>2 pieces: +8% damage. 4 pieces: Hits with elemental weapons give +12% damage for 6s. A reaction during that time adds +12% critical strike chance until it ends.</summary>
	public class PastoralGale : ArtifactSet
	{
		public override int Stage => 2;

		public override void Two(ArtifactPlayer a, ElementPlayer e, Player p) => p.GetDamage(DamageClass.Generic) += 0.08f;

		// 2 stacks: a reaction happened too.
		public override void Four(ArtifactPlayer a, ElementPlayer e, Player p) {
			if (a.Time(this) <= 0) return;
			p.GetDamage(DamageClass.Generic) += 0.12f;
			if (a.Stacks(this) >= 2) p.GetCritChance(DamageClass.Generic) += 12f;
		}

		public override void OnHit(ArtifactPlayer a, NPC n, ElementShot s, bool killed) {
			if (s.kind != Attack.Reaction) a.Mark(this, 6f, Math.Max(1, a.Stacks(this)));
		}

		public override void OnReaction(ArtifactPlayer a, Reaction r, Element with, NPC n) {
			if (a.Time(this) > 0) a.Mark(this, 6f, 2);
		}
	}

	public class PastoralGaleBloom : Artifact<PastoralGale>
	{
		public override Piece Piece => Piece.Bloom;
	}

	public class PastoralGalePlume : Artifact<PastoralGale>
	{
		public override Piece Piece => Piece.Plume;
	}

	public class PastoralGaleHourglass : Artifact<PastoralGale>
	{
		public override Piece Piece => Piece.Hourglass;
	}

	public class PastoralGaleChalice : Artifact<PastoralGale>
	{
		public override Piece Piece => Piece.Chalice;
	}

	public class PastoralGaleCrown : Artifact<PastoralGale>
	{
		public override Piece Piece => Piece.Crown;
	}
}
