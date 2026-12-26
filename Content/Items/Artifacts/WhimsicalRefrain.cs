using System;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Common.Elements;
using Players = NotOriginal.Common.Players;

namespace NotOriginal.Content.Items.Artifacts
{
	/// <summary>2 pieces: +8% damage. 4 pieces: Every time your Bond changes: +12% damage for 6s, up to 3 times.</summary>
	public class WhimsicalRefrain : ArtifactSet
	{
		public override int Stage => 4;

		public override void Two(ArtifactPlayer a, ElementPlayer e, Player p) => p.GetDamage(DamageClass.Generic) += 0.08f;

		public override void Four(ArtifactPlayer a, ElementPlayer e, Player p) {
			p.GetDamage(DamageClass.Generic) += 0.12f * a.Stacks(this);
		}

		public override void OnBond(ArtifactPlayer a) => a.Start(this, 6f, 3);
	}

	public class WhimsicalRefrainBloom : Artifact<WhimsicalRefrain>
	{
		public override Piece Piece => Piece.Bloom;
	}

	public class WhimsicalRefrainPlume : Artifact<WhimsicalRefrain>
	{
		public override Piece Piece => Piece.Plume;
	}

	public class WhimsicalRefrainHourglass : Artifact<WhimsicalRefrain>
	{
		public override Piece Piece => Piece.Hourglass;
	}

	public class WhimsicalRefrainChalice : Artifact<WhimsicalRefrain>
	{
		public override Piece Piece => Piece.Chalice;
	}

	public class WhimsicalRefrainCrown : Artifact<WhimsicalRefrain>
	{
		public override Piece Piece => Piece.Crown;
	}
}
