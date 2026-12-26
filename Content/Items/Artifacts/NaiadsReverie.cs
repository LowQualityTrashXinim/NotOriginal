using System;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Common.Elements;
using Players = NotOriginal.Common.Players;

namespace NotOriginal.Content.Items.Artifacts
{
	/// <summary>2 pieces: +12% Water damage. 4 pieces: Hits of 1, 2 or 3 different kinds (normal, charged, plunge, skill, burst) within 8s of each other give +7%, +15% or +25% damage.</summary>
	public class NaiadsReverie : ArtifactSet
	{
		public override int Stage => 3;

		public override void Two(ArtifactPlayer a, ElementPlayer e, Player p) => e.element[(int)Element.Water] += 0.12f;

		// The stack count is a bit for each kind of attack that hit.
		public override void Four(ArtifactPlayer a, ElementPlayer e, Player p) {
			int kinds = System.Numerics.BitOperations.PopCount((uint)a.Stacks(this));
			p.GetDamage(DamageClass.Generic) += kinds switch { 0 => 0f, 1 => 0.07f, 2 => 0.15f, _ => 0.25f };
		}

		public override void OnHit(ArtifactPlayer a, NPC n, ElementShot s, bool killed) {
			if (s.kind is not (Attack.None or Attack.Reaction)) a.Mark(this, 8f, a.Stacks(this) | 1 << (int)s.kind);
		}
	}

	public class NaiadsReverieBloom : Artifact<NaiadsReverie>
	{
		public override Piece Piece => Piece.Bloom;
	}

	public class NaiadsReveriePlume : Artifact<NaiadsReverie>
	{
		public override Piece Piece => Piece.Plume;
	}

	public class NaiadsReverieHourglass : Artifact<NaiadsReverie>
	{
		public override Piece Piece => Piece.Hourglass;
	}

	public class NaiadsReverieChalice : Artifact<NaiadsReverie>
	{
		public override Piece Piece => Piece.Chalice;
	}

	public class NaiadsReverieCrown : Artifact<NaiadsReverie>
	{
		public override Piece Piece => Piece.Crown;
	}
}
