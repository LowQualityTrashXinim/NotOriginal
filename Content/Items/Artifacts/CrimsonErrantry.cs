using System;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Common.Elements;
using Players = NotOriginal.Common.Players;

namespace NotOriginal.Content.Items.Artifacts
{
	/// <summary>2 pieces: +20% plain damage with elemental weapons. 4 pieces: A kill with an elemental weapon makes charged attacks free and deal +40% damage for 10s.</summary>
	public class CrimsonErrantry : ArtifactSet
	{
		public override int Stage => 2;

		public override void Two(ArtifactPlayer a, ElementPlayer e, Player p) => e.element[(int)Element.None] += 0.2f;

		public override void Four(ArtifactPlayer a, ElementPlayer e, Player p) {
			if (a.Time(this) <= 0) return;
			e.freeCharge = true;
			e.attack[(int)Attack.Charged] += 0.4f;
		}

		public override void OnHit(ArtifactPlayer a, NPC n, ElementShot s, bool killed) {
			if (killed) a.Start(this, 10f);
		}
	}

	public class CrimsonErrantryBloom : Artifact<CrimsonErrantry>
	{
		public override Piece Piece => Piece.Bloom;
	}

	public class CrimsonErrantryPlume : Artifact<CrimsonErrantry>
	{
		public override Piece Piece => Piece.Plume;
	}

	public class CrimsonErrantryHourglass : Artifact<CrimsonErrantry>
	{
		public override Piece Piece => Piece.Hourglass;
	}

	public class CrimsonErrantryChalice : Artifact<CrimsonErrantry>
	{
		public override Piece Piece => Piece.Chalice;
	}

	public class CrimsonErrantryCrown : Artifact<CrimsonErrantry>
	{
		public override Piece Piece => Piece.Crown;
	}
}
