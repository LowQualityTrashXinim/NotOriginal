using System;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Common.Elements;
using Players = NotOriginal.Common.Players;

namespace NotOriginal.Content.Items.Artifacts
{
	/// <summary>2 pieces: +15% healing from elemental weapons. 4 pieces: Healing from elemental weapons fills a song, up to 100 life; Hits with elemental weapons sing it: each uses up to 20 and deals 3 damage more for each.</summary>
	public class BalladOfYore : ArtifactSet
	{
		public override int Stage => 1;

		public override void Two(ArtifactPlayer a, ElementPlayer e, Player p) => e.healing += 0.15f;

		public override void OnHeal(ArtifactPlayer a, int life) => a.Mark(this, 20f, Math.Min(100, a.Stacks(this) + life));

		public override void ModifyHit(ArtifactPlayer a, NPC n, ElementShot s, ref NPC.HitModifiers m) {
			int sung = Math.Min(20, a.Stacks(this));
			if (sung <= 0 || s.kind == Attack.Reaction) return;
			m.SourceDamage.Flat += 3 * sung;
			a.Mark(this, 20f, a.Stacks(this) - sung);
		}
	}

	public class BalladOfYoreBloom : Artifact<BalladOfYore>
	{
		public override Piece Piece => Piece.Bloom;
	}

	public class BalladOfYorePlume : Artifact<BalladOfYore>
	{
		public override Piece Piece => Piece.Plume;
	}

	public class BalladOfYoreHourglass : Artifact<BalladOfYore>
	{
		public override Piece Piece => Piece.Hourglass;
	}

	public class BalladOfYoreChalice : Artifact<BalladOfYore>
	{
		public override Piece Piece => Piece.Chalice;
	}

	public class BalladOfYoreCrown : Artifact<BalladOfYore>
	{
		public override Piece Piece => Piece.Crown;
	}
}
