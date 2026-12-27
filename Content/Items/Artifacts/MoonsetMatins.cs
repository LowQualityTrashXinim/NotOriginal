using System;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Common.Elements;
using Players = NotOriginal.Common.Players;

namespace NotOriginal.Content.Items.Artifacts
{
	/// <summary>2 pieces: +80 Mastery. 4 pieces: Moonlit reactions deal 20% more, and another 40% while the weapon in your hand carries no moonlight itself.</summary>
	public class MoonsetMatins : ArtifactSet
	{
		public override int Stage => 4;

		public override void Two(ArtifactPlayer a, ElementPlayer e, Player p) => e.mastery += 80f;

		public override void Four(ArtifactPlayer a, ElementPlayer e, Player p) {
			e.moonBoost += e.Held is { Light: Light.Moon } ? 0.2f : 0.6f;
		}
	}

	public class MoonsetMatinsBloom : Artifact<MoonsetMatins>
	{
		public override Piece Piece => Piece.Bloom;
	}

	public class MoonsetMatinsPlume : Artifact<MoonsetMatins>
	{
		public override Piece Piece => Piece.Plume;
	}

	public class MoonsetMatinsHourglass : Artifact<MoonsetMatins>
	{
		public override Piece Piece => Piece.Hourglass;
	}

	public class MoonsetMatinsChalice : Artifact<MoonsetMatins>
	{
		public override Piece Piece => Piece.Chalice;
	}

	public class MoonsetMatinsCrown : Artifact<MoonsetMatins>
	{
		public override Piece Piece => Piece.Crown;
	}
}
