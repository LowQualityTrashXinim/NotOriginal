using System;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Common.Elements;
using Players = NotOriginal.Common.Players;

namespace NotOriginal.Content.Items.Artifacts
{
	/// <summary>2 pieces: +12% Water damage. 4 pieces: Using a skill gives +30% normal and charged attack damage for 15s.</summary>
	public class AbyssalMariner : ArtifactSet
	{
		public override int Stage => 3;

		public override void Two(ArtifactPlayer a, ElementPlayer e, Player p) => e.element[(int)Element.Water] += 0.12f;

		public override void Four(ArtifactPlayer a, ElementPlayer e, Player p) {
			if (a.Time(this) <= 0) return;
			e.attack[(int)Attack.Normal] += 0.3f;
			e.attack[(int)Attack.Charged] += 0.3f;
		}

		public override void OnSkill(ArtifactPlayer a) => a.Start(this, 15f);
	}

	public class AbyssalMarinerBloom : Artifact<AbyssalMariner>
	{
		public override Piece Piece => Piece.Bloom;
	}

	public class AbyssalMarinerPlume : Artifact<AbyssalMariner>
	{
		public override Piece Piece => Piece.Plume;
	}

	public class AbyssalMarinerHourglass : Artifact<AbyssalMariner>
	{
		public override Piece Piece => Piece.Hourglass;
	}

	public class AbyssalMarinerChalice : Artifact<AbyssalMariner>
	{
		public override Piece Piece => Piece.Chalice;
	}

	public class AbyssalMarinerCrown : Artifact<AbyssalMariner>
	{
		public override Piece Piece => Piece.Crown;
	}
}
