using System;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Common.Elements;
using Players = NotOriginal.Common.Players;

namespace NotOriginal.Content.Items.Artifacts
{
	/// <summary>2 pieces: +6 defense and immunity to On Fire!. 4 pieces: +25% damage to enemies with Fire on them.</summary>
	public class AshenPilgrim : ArtifactSet
	{
		public override int Stage => 0;

		public override void Two(ArtifactPlayer a, ElementPlayer e, Player p) => Guard(p, BuffID.OnFire);

		public override void ModifyHit(ArtifactPlayer a, NPC n, ElementShot s, ref NPC.HitModifiers m) {
			if (ElementNPC.Of(n).Has(Element.Fire)) m.SourceDamage += 0.25f;
		}

		static void Guard(Player p, int buff) {
			p.statDefense += 6;
			p.buffImmune[buff] = true;
		}
	}

	public class AshenPilgrimBloom : Artifact<AshenPilgrim>
	{
		public override Piece Piece => Piece.Bloom;
	}

	public class AshenPilgrimPlume : Artifact<AshenPilgrim>
	{
		public override Piece Piece => Piece.Plume;
	}

	public class AshenPilgrimHourglass : Artifact<AshenPilgrim>
	{
		public override Piece Piece => Piece.Hourglass;
	}

	public class AshenPilgrimChalice : Artifact<AshenPilgrim>
	{
		public override Piece Piece => Piece.Chalice;
	}

	public class AshenPilgrimCrown : Artifact<AshenPilgrim>
	{
		public override Piece Piece => Piece.Crown;
	}
}
