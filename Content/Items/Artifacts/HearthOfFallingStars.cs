using System;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Common.Elements;
using Players = NotOriginal.Common.Players;

namespace NotOriginal.Content.Items.Artifacts
{
	/// <summary>2 pieces: +8% damage. 4 pieces: Starlit reactions deal 50% more, and give +10% damage for 12s.</summary>
	public class HearthOfFallingStars : ArtifactSet
	{
		public override int Stage => 3;

		public override void Two(ArtifactPlayer a, ElementPlayer e, Player p) => p.GetDamage(DamageClass.Generic) += 0.08f;

		public override void Four(ArtifactPlayer a, ElementPlayer e, Player p) {
			e.starBoost += 0.5f;
			if (a.Time(this) > 0) p.GetDamage(DamageClass.Generic) += 0.1f;
		}

		public override void OnReaction(ArtifactPlayer a, Reaction r, Element with, NPC n) {
			if (r is Reaction.Superconduct or Reaction.Swirl && a.Player.GetModPlayer<ElementPlayer>().blessed) a.Start(this, 12f);
		}
	}

	public class HearthOfFallingStarsBloom : Artifact<HearthOfFallingStars>
	{
		public override Piece Piece => Piece.Bloom;
	}

	public class HearthOfFallingStarsPlume : Artifact<HearthOfFallingStars>
	{
		public override Piece Piece => Piece.Plume;
	}

	public class HearthOfFallingStarsHourglass : Artifact<HearthOfFallingStars>
	{
		public override Piece Piece => Piece.Hourglass;
	}

	public class HearthOfFallingStarsChalice : Artifact<HearthOfFallingStars>
	{
		public override Piece Piece => Piece.Chalice;
	}

	public class HearthOfFallingStarsCrown : Artifact<HearthOfFallingStars>
	{
		public override Piece Piece => Piece.Crown;
	}
}
