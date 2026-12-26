using System;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Common.Elements;
using Players = NotOriginal.Common.Players;

namespace NotOriginal.Content.Items.Artifacts
{
	/// <summary>2 pieces: +12% Ice damage. 4 pieces: Elemental weapons get +15% critical strike chance against enemies with Ice on them, +25% if they are frozen.</summary>
	public class LostInSnow : ArtifactSet
	{
		public override int Stage => 2;

		public override void Two(ArtifactPlayer a, ElementPlayer e, Player p) => e.element[(int)Element.Ice] += 0.12f;

		public override void ModifyHit(ArtifactPlayer a, NPC n, ElementShot s, ref NPC.HitModifiers m) {
			ElementNPC e = ElementNPC.Of(n);
			if (e.Has(Element.Ice) && Main.rand.NextFloat() < (e.frozen > 0 ? 0.25f : 0.15f)) m.SetCrit();
		}
	}

	public class LostInSnowBloom : Artifact<LostInSnow>
	{
		public override Piece Piece => Piece.Bloom;
	}

	public class LostInSnowPlume : Artifact<LostInSnow>
	{
		public override Piece Piece => Piece.Plume;
	}

	public class LostInSnowHourglass : Artifact<LostInSnow>
	{
		public override Piece Piece => Piece.Hourglass;
	}

	public class LostInSnowChalice : Artifact<LostInSnow>
	{
		public override Piece Piece => Piece.Chalice;
	}

	public class LostInSnowCrown : Artifact<LostInSnow>
	{
		public override Piece Piece => Piece.Crown;
	}
}
