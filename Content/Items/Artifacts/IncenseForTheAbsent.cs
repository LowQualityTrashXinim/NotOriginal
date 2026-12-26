using System;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Common.Elements;
using Players = NotOriginal.Common.Players;

namespace NotOriginal.Content.Items.Artifacts
{
	/// <summary>2 pieces: +8% damage. 4 pieces: Normal hits with elemental weapons have a 36% chance to deal +70% damage. Each one that doesn't raises the chance by 20%.</summary>
	public class IncenseForTheAbsent : ArtifactSet
	{
		public override int Stage => 3;

		public override void Two(ArtifactPlayer a, ElementPlayer e, Player p) => p.GetDamage(DamageClass.Generic) += 0.08f;

		public override void ModifyHit(ArtifactPlayer a, NPC n, ElementShot s, ref NPC.HitModifiers m) {
			if (s.kind != Attack.Normal) return;
			if (Main.rand.NextFloat() < 0.36f + 0.2f * a.Stacks(this)) {
				m.SourceDamage += 0.7f;
				a.Mark(this, 10f, 0);
			}
			else a.Start(this, 10f, 4);
		}
	}

	public class IncenseForTheAbsentBloom : Artifact<IncenseForTheAbsent>
	{
		public override Piece Piece => Piece.Bloom;
	}

	public class IncenseForTheAbsentPlume : Artifact<IncenseForTheAbsent>
	{
		public override Piece Piece => Piece.Plume;
	}

	public class IncenseForTheAbsentHourglass : Artifact<IncenseForTheAbsent>
	{
		public override Piece Piece => Piece.Hourglass;
	}

	public class IncenseForTheAbsentChalice : Artifact<IncenseForTheAbsent>
	{
		public override Piece Piece => Piece.Chalice;
	}

	public class IncenseForTheAbsentCrown : Artifact<IncenseForTheAbsent>
	{
		public override Piece Piece => Piece.Crown;
	}
}
