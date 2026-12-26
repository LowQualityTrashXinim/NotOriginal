using System;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Common.Elements;
using Players = NotOriginal.Common.Players;

namespace NotOriginal.Content.Items.Artifacts
{
	/// <summary>2 pieces: +20% skill damage. 4 pieces: +25% skill damage, and +25% more while no normal, charged or plunge hit of yours has landed for 2s.</summary>
	public class GildedEnsemble : ArtifactSet
	{
		public override int Stage => 3;

		public override void Two(ArtifactPlayer a, ElementPlayer e, Player p) => e.attack[(int)Attack.Skill] += 0.2f;

		public override void Four(ArtifactPlayer a, ElementPlayer e, Player p) {
			e.attack[(int)Attack.Skill] += a.Time(this) > 0 ? 0.25f : 0.5f;
		}

		public override void OnHit(ArtifactPlayer a, NPC n, ElementShot s, bool killed) {
			if (s.kind is Attack.Normal or Attack.Charged or Attack.Plunge) a.Start(this, 2f);
		}
	}

	public class GildedEnsembleBloom : Artifact<GildedEnsemble>
	{
		public override Piece Piece => Piece.Bloom;
	}

	public class GildedEnsemblePlume : Artifact<GildedEnsemble>
	{
		public override Piece Piece => Piece.Plume;
	}

	public class GildedEnsembleHourglass : Artifact<GildedEnsemble>
	{
		public override Piece Piece => Piece.Hourglass;
	}

	public class GildedEnsembleChalice : Artifact<GildedEnsemble>
	{
		public override Piece Piece => Piece.Chalice;
	}

	public class GildedEnsembleCrown : Artifact<GildedEnsemble>
	{
		public override Piece Piece => Piece.Crown;
	}
}
