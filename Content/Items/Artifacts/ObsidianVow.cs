using System;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Common.Elements;
using Players = NotOriginal.Common.Players;

namespace NotOriginal.Content.Items.Artifacts
{
	/// <summary>2 pieces: +15% damage while your elemental weapon is in its stance. 4 pieces: Using a skill or burst gives +20% critical strike chance for 6s.</summary>
	public class ObsidianVow : ArtifactSet
	{
		public override int Stage => 4;

		public override void Two(ArtifactPlayer a, ElementPlayer e, Player p) => Stance(e, p);

		public override void Four(ArtifactPlayer a, ElementPlayer e, Player p) {
			if (a.Time(this) > 0) p.GetCritChance(DamageClass.Generic) += 20f;
		}

		static void Stance(ElementPlayer e, Player p) {
			if (e.Held is { } held && e.State(held.Type).stance > 0) p.GetDamage(DamageClass.Generic) += 0.15f;
		}

		public override void OnSkill(ArtifactPlayer a) => a.Start(this, 6f);
		public override void OnBurst(ArtifactPlayer a) => a.Start(this, 6f);
	}

	public class ObsidianVowBloom : Artifact<ObsidianVow>
	{
		public override Piece Piece => Piece.Bloom;
	}

	public class ObsidianVowPlume : Artifact<ObsidianVow>
	{
		public override Piece Piece => Piece.Plume;
	}

	public class ObsidianVowHourglass : Artifact<ObsidianVow>
	{
		public override Piece Piece => Piece.Hourglass;
	}

	public class ObsidianVowChalice : Artifact<ObsidianVow>
	{
		public override Piece Piece => Piece.Chalice;
	}

	public class ObsidianVowCrown : Artifact<ObsidianVow>
	{
		public override Piece Piece => Piece.Crown;
	}
}
