using System;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Common.Elements;
using Players = NotOriginal.Common.Players;

namespace NotOriginal.Content.Items.Artifacts
{
	/// <summary>2 pieces: +10% max life. 4 pieces: +10% skill and burst damage, and +8% more for 5s each time you get hit, up to 5 times.</summary>
	public class SimurghNectar : ArtifactSet
	{
		public override int Stage => 3;

		public override void Two(ArtifactPlayer a, ElementPlayer e, Player p) => p.statLifeMax2 += p.statLifeMax / 10;

		public override void Four(ArtifactPlayer a, ElementPlayer e, Player p) {
			float more = 0.1f + 0.08f * a.Stacks(this);
			e.attack[(int)Attack.Skill] += more;
			e.attack[(int)Attack.Burst] += more;
		}

		public override void OnHurt(ArtifactPlayer a) => a.Start(this, 5f, 5);
	}

	public class SimurghNectarBloom : Artifact<SimurghNectar>
	{
		public override Piece Piece => Piece.Bloom;
	}

	public class SimurghNectarPlume : Artifact<SimurghNectar>
	{
		public override Piece Piece => Piece.Plume;
	}

	public class SimurghNectarHourglass : Artifact<SimurghNectar>
	{
		public override Piece Piece => Piece.Hourglass;
	}

	public class SimurghNectarChalice : Artifact<SimurghNectar>
	{
		public override Piece Piece => Piece.Chalice;
	}

	public class SimurghNectarCrown : Artifact<SimurghNectar>
	{
		public override Piece Piece => Piece.Crown;
	}
}
