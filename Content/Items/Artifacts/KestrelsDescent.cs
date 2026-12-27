using System;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Common.Elements;
using Players = NotOriginal.Common.Players;

namespace NotOriginal.Content.Items.Artifacts
{
	/// <summary>2 pieces: +25% plunge damage. 4 pieces: +15% plunge damage for 6s, up to 5 times. Plunge hits add 1, charged and skill hits 2 (CD: 1s).</summary>
	public class KestrelsDescent : ArtifactSet
	{
		public override int Stage => 1;

		public override void Two(ArtifactPlayer a, ElementPlayer e, Player p) => e.attack[(int)Attack.Plunge] += 0.25f;

		public override void Four(ArtifactPlayer a, ElementPlayer e, Player p) {
			e.attack[(int)Attack.Plunge] += 0.15f * a.Stacks(this);
		}

		public override void OnHit(ArtifactPlayer a, NPC n, ElementShot s, bool killed) {
			if (s.kind is Attack.Plunge or Attack.Charged or Attack.Skill && a.Rested(this, 1f)) a.Mark(this, 6f, Math.Min(5, a.Stacks(this) + (s.kind == Attack.Plunge ? 1 : 2)));
		}
	}

	public class KestrelsDescentBloom : Artifact<KestrelsDescent>
	{
		public override Piece Piece => Piece.Bloom;
	}

	public class KestrelsDescentPlume : Artifact<KestrelsDescent>
	{
		public override Piece Piece => Piece.Plume;
	}

	public class KestrelsDescentHourglass : Artifact<KestrelsDescent>
	{
		public override Piece Piece => Piece.Hourglass;
	}

	public class KestrelsDescentChalice : Artifact<KestrelsDescent>
	{
		public override Piece Piece => Piece.Chalice;
	}

	public class KestrelsDescentCrown : Artifact<KestrelsDescent>
	{
		public override Piece Piece => Piece.Crown;
	}
}
