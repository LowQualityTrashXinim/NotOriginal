using System;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Common.Elements;
using Players = NotOriginal.Common.Players;

namespace NotOriginal.Content.Items.Artifacts
{
	/// <summary>2 pieces: +20% burst damage. 4 pieces: Using a burst gives +12% damage for 12s.</summary>
	public class CourtlyEtiquette : ArtifactSet
	{
		public override int Stage => 1;

		public override void Two(ArtifactPlayer a, ElementPlayer e, Player p) => e.attack[(int)Attack.Burst] += 0.2f;

		public override void Four(ArtifactPlayer a, ElementPlayer e, Player p) {
			if (a.Time(this) > 0) p.GetDamage(DamageClass.Generic) += 0.12f;
		}

		public override void OnBurst(ArtifactPlayer a) => a.Start(this, 12f);
	}

	public class CourtlyEtiquetteBloom : Artifact<CourtlyEtiquette>
	{
		public override Piece Piece => Piece.Bloom;
	}

	public class CourtlyEtiquettePlume : Artifact<CourtlyEtiquette>
	{
		public override Piece Piece => Piece.Plume;
	}

	public class CourtlyEtiquetteHourglass : Artifact<CourtlyEtiquette>
	{
		public override Piece Piece => Piece.Hourglass;
	}

	public class CourtlyEtiquetteChalice : Artifact<CourtlyEtiquette>
	{
		public override Piece Piece => Piece.Chalice;
	}

	public class CourtlyEtiquetteCrown : Artifact<CourtlyEtiquette>
	{
		public override Piece Piece => Piece.Crown;
	}
}
