using System;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Common.Elements;
using Players = NotOriginal.Common.Players;

namespace NotOriginal.Content.Items.Artifacts
{
	/// <summary>2 pieces: +15% healing from elemental weapons. 4 pieces: Healing from elemental weapons gathers as foam, which bursts around you after 3s for 8 damage per life healed, up to 800.</summary>
	public class TidalNacre : ArtifactSet
	{
		public override int Stage => 2;

		public override void Two(ArtifactPlayer a, ElementPlayer e, Player p) => e.healing += 0.15f;

		public override void OnHeal(ArtifactPlayer a, int life) => a.Fill(this, 3f, life, 100);

		public override void OnEnd(ArtifactPlayer a, int stacks) {
			if (a.Player.whoAmI == Main.myPlayer && stacks > 0) Arms.Blast(a.Player, a.Player.Center, 9f, stacks * 8, 0, 1f, Element.Water, Attack.Reaction, 6f, applies: false);
		}
	}

	public class TidalNacreBloom : Artifact<TidalNacre>
	{
		public override Piece Piece => Piece.Bloom;
	}

	public class TidalNacrePlume : Artifact<TidalNacre>
	{
		public override Piece Piece => Piece.Plume;
	}

	public class TidalNacreHourglass : Artifact<TidalNacre>
	{
		public override Piece Piece => Piece.Hourglass;
	}

	public class TidalNacreChalice : Artifact<TidalNacre>
	{
		public override Piece Piece => Piece.Chalice;
	}

	public class TidalNacreCrown : Artifact<TidalNacre>
	{
		public override Piece Piece => Piece.Crown;
	}
}
