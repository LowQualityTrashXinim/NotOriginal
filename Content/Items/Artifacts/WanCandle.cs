using System;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Common.Elements;
using Players = NotOriginal.Common.Players;

namespace NotOriginal.Content.Items.Artifacts
{
	/// <summary>2 pieces: +20% plain damage with elemental weapons. 4 pieces: Skill hits give +6% damage for 7s, up to 2 times (CD: 0.3s); At 2, the plain damage bonus is doubled.</summary>
	public class WanCandle : ArtifactSet
	{
		public override int Stage => 3;

		public override void Two(ArtifactPlayer a, ElementPlayer e, Player p) => e.element[(int)Element.None] += 0.2f;

		public override void Four(ArtifactPlayer a, ElementPlayer e, Player p) {
			p.GetDamage(DamageClass.Generic) += 0.06f * a.Stacks(this);
			if (a.Stacks(this) >= 2) e.element[(int)Element.None] += 0.2f;
		}

		public override void OnHit(ArtifactPlayer a, NPC n, ElementShot s, bool killed) {
			if (s.kind == Attack.Skill && a.Rested(this, 0.3f)) a.Start(this, 7f, 2);
		}
	}

	public class WanCandleBloom : Artifact<WanCandle>
	{
		public override Piece Piece => Piece.Bloom;
	}

	public class WanCandlePlume : Artifact<WanCandle>
	{
		public override Piece Piece => Piece.Plume;
	}

	public class WanCandleHourglass : Artifact<WanCandle>
	{
		public override Piece Piece => Piece.Hourglass;
	}

	public class WanCandleChalice : Artifact<WanCandle>
	{
		public override Piece Piece => Piece.Chalice;
	}

	public class WanCandleCrown : Artifact<WanCandle>
	{
		public override Piece Piece => Piece.Crown;
	}
}
