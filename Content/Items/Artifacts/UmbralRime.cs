using System;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Common.Elements;
using Players = NotOriginal.Common.Players;

namespace NotOriginal.Content.Items.Artifacts
{
	/// <summary>2 pieces: +8% damage. 4 pieces: +80% Superconduct damage; Elemental weapons get +16% critical strike chance against enemies with halved defense, as Superconduct leaves them.</summary>
	public class UmbralRime : ArtifactSet
	{
		public override int Stage => 2;

		public override void Two(ArtifactPlayer a, ElementPlayer e, Player p) => p.GetDamage(DamageClass.Generic) += 0.08f;

		public override void Four(ArtifactPlayer a, ElementPlayer e, Player p) {
			e.reaction[(int)Reaction.Superconduct] += 0.8f;
		}

		public override void ModifyHit(ArtifactPlayer a, NPC n, ElementShot s, ref NPC.HitModifiers m) {
			if (ElementNPC.Of(n).brittle > 0 && Main.rand.NextFloat() < 0.16f) m.SetCrit();
		}
	}

	public class UmbralRimeBloom : Artifact<UmbralRime>
	{
		public override Piece Piece => Piece.Bloom;
	}

	public class UmbralRimePlume : Artifact<UmbralRime>
	{
		public override Piece Piece => Piece.Plume;
	}

	public class UmbralRimeHourglass : Artifact<UmbralRime>
	{
		public override Piece Piece => Piece.Hourglass;
	}

	public class UmbralRimeChalice : Artifact<UmbralRime>
	{
		public override Piece Piece => Piece.Chalice;
	}

	public class UmbralRimeCrown : Artifact<UmbralRime>
	{
		public override Piece Piece => Piece.Crown;
	}
}
