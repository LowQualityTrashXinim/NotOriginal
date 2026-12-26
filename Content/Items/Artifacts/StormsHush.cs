using System;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Common.Elements;
using Players = NotOriginal.Common.Players;

namespace NotOriginal.Content.Items.Artifacts
{
	/// <summary>2 pieces: +6 defense and immunity to Electrified. 4 pieces: +25% damage to enemies with Lightning on them.</summary>
	public class StormsHush : ArtifactSet
	{
		public override int Stage => 0;

		public override void Two(ArtifactPlayer a, ElementPlayer e, Player p) => Guard(p, BuffID.Electrified);

		public override void ModifyHit(ArtifactPlayer a, NPC n, ElementShot s, ref NPC.HitModifiers m) {
			if (ElementNPC.Of(n).Has(Element.Lightning)) m.SourceDamage += 0.25f;
		}

		static void Guard(Player p, int buff) {
			p.statDefense += 6;
			p.buffImmune[buff] = true;
		}
	}

	public class StormsHushBloom : Artifact<StormsHush>
	{
		public override Piece Piece => Piece.Bloom;
	}

	public class StormsHushPlume : Artifact<StormsHush>
	{
		public override Piece Piece => Piece.Plume;
	}

	public class StormsHushHourglass : Artifact<StormsHush>
	{
		public override Piece Piece => Piece.Hourglass;
	}

	public class StormsHushChalice : Artifact<StormsHush>
	{
		public override Piece Piece => Piece.Chalice;
	}

	public class StormsHushCrown : Artifact<StormsHush>
	{
		public override Piece Piece => Piece.Crown;
	}
}
