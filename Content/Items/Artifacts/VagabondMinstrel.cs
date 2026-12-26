using System;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Common.Elements;
using Players = NotOriginal.Common.Players;

namespace NotOriginal.Content.Items.Artifacts
{
	/// <summary>2 pieces: +80 Mastery. 4 pieces: +30% charged attack damage with elemental bows and tomes.</summary>
	public class VagabondMinstrel : ArtifactSet
	{
		public override int Stage => 0;

		public override void Two(ArtifactPlayer a, ElementPlayer e, Player p) => e.mastery += 80f;

		public override void Four(ArtifactPlayer a, ElementPlayer e, Player p) {
			if (e.Held is { Melee: false }) e.attack[(int)Attack.Charged] += 0.3f;
		}
	}

	public class VagabondMinstrelBloom : Artifact<VagabondMinstrel>
	{
		public override Piece Piece => Piece.Bloom;
	}

	public class VagabondMinstrelPlume : Artifact<VagabondMinstrel>
	{
		public override Piece Piece => Piece.Plume;
	}

	public class VagabondMinstrelHourglass : Artifact<VagabondMinstrel>
	{
		public override Piece Piece => Piece.Hourglass;
	}

	public class VagabondMinstrelChalice : Artifact<VagabondMinstrel>
	{
		public override Piece Piece => Piece.Chalice;
	}

	public class VagabondMinstrelCrown : Artifact<VagabondMinstrel>
	{
		public override Piece Piece => Piece.Crown;
	}
}
