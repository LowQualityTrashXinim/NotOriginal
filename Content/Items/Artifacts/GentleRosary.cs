using System;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Common.Elements;
using Players = NotOriginal.Common.Players;

namespace NotOriginal.Content.Items.Artifacts
{
	/// <summary>2 pieces: +15% healing from elemental weapons. 4 pieces: Using a skill or burst gives +25% more and +4 life regeneration per second for 10s.</summary>
	public class GentleRosary : ArtifactSet
	{
		public override int Stage => 0;

		public override void Two(ArtifactPlayer a, ElementPlayer e, Player p) => e.healing += 0.15f;

		public override void Four(ArtifactPlayer a, ElementPlayer e, Player p) {
			if (a.Time(this) <= 0) return;
			e.healing += 0.25f;
			p.lifeRegen += 8;
		}

		public override void OnSkill(ArtifactPlayer a) => a.Start(this, 10f);
		public override void OnBurst(ArtifactPlayer a) => a.Start(this, 10f);
	}

	public class GentleRosaryBloom : Artifact<GentleRosary>
	{
		public override Piece Piece => Piece.Bloom;
	}

	public class GentleRosaryPlume : Artifact<GentleRosary>
	{
		public override Piece Piece => Piece.Plume;
	}

	public class GentleRosaryHourglass : Artifact<GentleRosary>
	{
		public override Piece Piece => Piece.Hourglass;
	}

	public class GentleRosaryChalice : Artifact<GentleRosary>
	{
		public override Piece Piece => Piece.Chalice;
	}

	public class GentleRosaryCrown : Artifact<GentleRosary>
	{
		public override Piece Piece => Piece.Crown;
	}
}
