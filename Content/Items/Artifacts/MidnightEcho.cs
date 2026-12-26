using System;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Common.Elements;
using Players = NotOriginal.Common.Players;

namespace NotOriginal.Content.Items.Artifacts
{
	/// <summary>2 pieces: +8% damage. 4 pieces: Using a skill gives +20% Stone damage for 10s, +50% instead while you have a shield from an elemental weapon.</summary>
	public class MidnightEcho : ArtifactSet
	{
		public override int Stage => 4;

		public override void Two(ArtifactPlayer a, ElementPlayer e, Player p) => p.GetDamage(DamageClass.Generic) += 0.08f;

		public override void Four(ArtifactPlayer a, ElementPlayer e, Player p) {
			if (a.Time(this) > 0) e.element[(int)Element.Stone] += e.shield > 0 ? 0.5f : 0.2f;
		}

		public override void OnSkill(ArtifactPlayer a) => a.Start(this, 10f);
	}

	public class MidnightEchoBloom : Artifact<MidnightEcho>
	{
		public override Piece Piece => Piece.Bloom;
	}

	public class MidnightEchoPlume : Artifact<MidnightEcho>
	{
		public override Piece Piece => Piece.Plume;
	}

	public class MidnightEchoHourglass : Artifact<MidnightEcho>
	{
		public override Piece Piece => Piece.Hourglass;
	}

	public class MidnightEchoChalice : Artifact<MidnightEcho>
	{
		public override Piece Piece => Piece.Chalice;
	}

	public class MidnightEchoCrown : Artifact<MidnightEcho>
	{
		public override Piece Piece => Piece.Crown;
	}
}
