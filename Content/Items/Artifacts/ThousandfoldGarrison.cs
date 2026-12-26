using System;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Common.Elements;
using Players = NotOriginal.Common.Players;

namespace NotOriginal.Content.Items.Artifacts
{
	/// <summary>2 pieces: +10% max life. 4 pieces: Skill hits give +10% damage and +30% shield strength for 3s.</summary>
	public class ThousandfoldGarrison : ArtifactSet
	{
		public override int Stage => 3;

		public override void Two(ArtifactPlayer a, ElementPlayer e, Player p) => p.statLifeMax2 += p.statLifeMax / 10;

		public override void Four(ArtifactPlayer a, ElementPlayer e, Player p) {
			if (a.Time(this) <= 0) return;
			p.GetDamage(DamageClass.Generic) += 0.1f;
			e.shieldStrength += 0.3f;
		}

		public override void OnHit(ArtifactPlayer a, NPC n, ElementShot s, bool killed) {
			if (s.kind == Attack.Skill) a.Start(this, 3f);
		}
	}

	public class ThousandfoldGarrisonBloom : Artifact<ThousandfoldGarrison>
	{
		public override Piece Piece => Piece.Bloom;
	}

	public class ThousandfoldGarrisonPlume : Artifact<ThousandfoldGarrison>
	{
		public override Piece Piece => Piece.Plume;
	}

	public class ThousandfoldGarrisonHourglass : Artifact<ThousandfoldGarrison>
	{
		public override Piece Piece => Piece.Hourglass;
	}

	public class ThousandfoldGarrisonChalice : Artifact<ThousandfoldGarrison>
	{
		public override Piece Piece => Piece.Chalice;
	}

	public class ThousandfoldGarrisonCrown : Artifact<ThousandfoldGarrison>
	{
		public override Piece Piece => Piece.Crown;
	}
}
