using System;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Common.Elements;
using Players = NotOriginal.Common.Players;

namespace NotOriginal.Content.Items.Artifacts
{
	/// <summary>2 pieces: +35% shield strength. 4 pieces: +30% normal and charged attack damage while you have a shield from an elemental weapon.</summary>
	public class HomewardMeteor : ArtifactSet
	{
		public override int Stage => 2;

		public override void Two(ArtifactPlayer a, ElementPlayer e, Player p) => e.shieldStrength += 0.35f;

		public override void Four(ArtifactPlayer a, ElementPlayer e, Player p) {
			if (e.shield <= 0) return;
			e.attack[(int)Attack.Normal] += 0.3f;
			e.attack[(int)Attack.Charged] += 0.3f;
		}
	}

	public class HomewardMeteorBloom : Artifact<HomewardMeteor>
	{
		public override Piece Piece => Piece.Bloom;
	}

	public class HomewardMeteorPlume : Artifact<HomewardMeteor>
	{
		public override Piece Piece => Piece.Plume;
	}

	public class HomewardMeteorHourglass : Artifact<HomewardMeteor>
	{
		public override Piece Piece => Piece.Hourglass;
	}

	public class HomewardMeteorChalice : Artifact<HomewardMeteor>
	{
		public override Piece Piece => Piece.Chalice;
	}

	public class HomewardMeteorCrown : Artifact<HomewardMeteor>
	{
		public override Piece Piece => Piece.Crown;
	}
}
