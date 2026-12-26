using System;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Common.Elements;
using Players = NotOriginal.Common.Players;

namespace NotOriginal.Content.Items.Artifacts
{
	/// <summary>2 pieces: +12% Wind damage. 4 pieces: Charged hits give +10% attack speed and +35% normal, charged and plunge damage for 15s.</summary>
	public class CaravanOfRuins : ArtifactSet
	{
		public override int Stage => 2;

		public override void Two(ArtifactPlayer a, ElementPlayer e, Player p) => e.element[(int)Element.Wind] += 0.12f;

		public override void Four(ArtifactPlayer a, ElementPlayer e, Player p) {
			if (a.Time(this) <= 0) return;
			p.GetAttackSpeed(DamageClass.Generic) += 0.1f;
			e.attack[(int)Attack.Normal] += 0.35f;
			e.attack[(int)Attack.Charged] += 0.35f;
			e.attack[(int)Attack.Plunge] += 0.35f;
		}

		public override void OnHit(ArtifactPlayer a, NPC n, ElementShot s, bool killed) {
			if (s.kind == Attack.Charged) a.Start(this, 15f);
		}
	}

	public class CaravanOfRuinsBloom : Artifact<CaravanOfRuins>
	{
		public override Piece Piece => Piece.Bloom;
	}

	public class CaravanOfRuinsPlume : Artifact<CaravanOfRuins>
	{
		public override Piece Piece => Piece.Plume;
	}

	public class CaravanOfRuinsHourglass : Artifact<CaravanOfRuins>
	{
		public override Piece Piece => Piece.Hourglass;
	}

	public class CaravanOfRuinsChalice : Artifact<CaravanOfRuins>
	{
		public override Piece Piece => Piece.Chalice;
	}

	public class CaravanOfRuinsCrown : Artifact<CaravanOfRuins>
	{
		public override Piece Piece => Piece.Crown;
	}
}
