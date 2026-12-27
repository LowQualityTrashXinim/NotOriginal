using System;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Common.Elements;
using Players = NotOriginal.Common.Players;

namespace NotOriginal.Content.Items.Artifacts
{
	/// <summary>2 pieces: +8% damage. 4 pieces: A starlit Swirl gives +16% critical strike chance and +40% Swirl damage for 10s.</summary>
	public class RubyTestament : ArtifactSet
	{
		public override int Stage => 3;

		public override void Two(ArtifactPlayer a, ElementPlayer e, Player p) => p.GetDamage(DamageClass.Generic) += 0.08f;

		public override void Four(ArtifactPlayer a, ElementPlayer e, Player p) {
			if (a.Time(this) <= 0) return;
			p.GetCritChance(DamageClass.Generic) += 16f;
			e.reaction[(int)Reaction.Swirl] += 0.4f;
		}

		public override void OnReaction(ArtifactPlayer a, Reaction r, Element with, NPC n) {
			if (r == Reaction.Swirl && a.Player.GetModPlayer<ElementPlayer>().blessed) a.Start(this, 10f);
		}
	}

	public class RubyTestamentBloom : Artifact<RubyTestament>
	{
		public override Piece Piece => Piece.Bloom;
	}

	public class RubyTestamentPlume : Artifact<RubyTestament>
	{
		public override Piece Piece => Piece.Plume;
	}

	public class RubyTestamentHourglass : Artifact<RubyTestament>
	{
		public override Piece Piece => Piece.Hourglass;
	}

	public class RubyTestamentChalice : Artifact<RubyTestament>
	{
		public override Piece Piece => Piece.Chalice;
	}

	public class RubyTestamentCrown : Artifact<RubyTestament>
	{
		public override Piece Piece => Piece.Crown;
	}
}
