using System;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Common.Elements;
using Players = NotOriginal.Common.Players;

namespace NotOriginal.Content.Items.Artifacts
{
	/// <summary>2 pieces: +12% Lightning damage. 4 pieces: +40% Overload, Electrocharge and Superconduct damage; These reactions also take 1s off your skill's cooldown (CD: 0.8s).</summary>
	public class TempestsIre : ArtifactSet
	{
		public override int Stage => 1;

		public override void Two(ArtifactPlayer a, ElementPlayer e, Player p) => e.element[(int)Element.Lightning] += 0.12f;

		public override void Four(ArtifactPlayer a, ElementPlayer e, Player p) {
			foreach (Reaction r in Loud) e.reaction[(int)r] += 0.4f;
		}

		static readonly Reaction[] Loud = { Reaction.Overload, Reaction.Electrocharge, Reaction.Superconduct };

		public override void OnReaction(ArtifactPlayer a, Reaction r, Element with, NPC n) {
			ElementPlayer e = a.Player.GetModPlayer<ElementPlayer>();
			if (Array.IndexOf(Loud, r) < 0 || e.Held == null || !a.Rested(this, 0.8f)) return;
			ArmState s = e.State(e.Held.Type);
			s.skill = s.skill > 60 ? s.skill - 60 : Math.Min(s.skill, 1);
		}
	}

	public class TempestsIreBloom : Artifact<TempestsIre>
	{
		public override Piece Piece => Piece.Bloom;
	}

	public class TempestsIrePlume : Artifact<TempestsIre>
	{
		public override Piece Piece => Piece.Plume;
	}

	public class TempestsIreHourglass : Artifact<TempestsIre>
	{
		public override Piece Piece => Piece.Hourglass;
	}

	public class TempestsIreChalice : Artifact<TempestsIre>
	{
		public override Piece Piece => Piece.Chalice;
	}

	public class TempestsIreCrown : Artifact<TempestsIre>
	{
		public override Piece Piece => Piece.Crown;
	}
}
