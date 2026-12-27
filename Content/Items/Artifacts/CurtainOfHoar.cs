using System;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Common.Elements;
using Players = NotOriginal.Common.Players;

namespace NotOriginal.Content.Items.Artifacts
{
	/// <summary>2 pieces: +12% Ice damage. 4 pieces: While your weapon's burst is on cooldown: normal hits give +40% normal damage for 6s, and burst hits +40% burst damage. Only the last of the two counts.</summary>
	public class CurtainOfHoar : ArtifactSet
	{
		public override int Stage => 3;

		public override void Two(ArtifactPlayer a, ElementPlayer e, Player p) => e.element[(int)Element.Ice] += 0.12f;

		// 1 stack: normal damage. 2: burst damage.
		public override void Four(ArtifactPlayer a, ElementPlayer e, Player p) {
			if (a.Time(this) <= 0 || e.Held is not { } held || e.State(held.Type).burst <= 0) return;
			e.attack[(int)(a.Stacks(this) == 1 ? Attack.Normal : Attack.Burst)] += 0.4f;
		}

		public override void OnHit(ArtifactPlayer a, NPC n, ElementShot s, bool killed) {
			if (s.kind is Attack.Normal or Attack.Burst) a.Mark(this, 6f, s.kind == Attack.Normal ? 1 : 2);
		}
	}

	public class CurtainOfHoarBloom : Artifact<CurtainOfHoar>
	{
		public override Piece Piece => Piece.Bloom;
	}

	public class CurtainOfHoarPlume : Artifact<CurtainOfHoar>
	{
		public override Piece Piece => Piece.Plume;
	}

	public class CurtainOfHoarHourglass : Artifact<CurtainOfHoar>
	{
		public override Piece Piece => Piece.Hourglass;
	}

	public class CurtainOfHoarChalice : Artifact<CurtainOfHoar>
	{
		public override Piece Piece => Piece.Chalice;
	}

	public class CurtainOfHoarCrown : Artifact<CurtainOfHoar>
	{
		public override Piece Piece => Piece.Crown;
	}
}
