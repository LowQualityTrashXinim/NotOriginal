using System;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Common.Elements;
using Players = NotOriginal.Common.Players;

namespace NotOriginal.Content.Items.Artifacts
{
	/// <summary>2 pieces: +8% damage. 4 pieces: Skills, bursts and normal hits (CD: 1s) light a spark for 3s, and more add to its time, up to 6s; While it burns: Ice hits get +20% critical strike chance, and starlit reactions deal 30% more.</summary>
	public class HeraldOfWinter : ArtifactSet
	{
		public override int Stage => 4;

		public override void Two(ArtifactPlayer a, ElementPlayer e, Player p) => p.GetDamage(DamageClass.Generic) += 0.08f;

		public override void Four(ArtifactPlayer a, ElementPlayer e, Player p) {
			if (a.Time(this) > 0) e.starBoost += 0.3f;
		}

		public override void ModifyHit(ArtifactPlayer a, NPC n, ElementShot s, ref NPC.HitModifiers m) {
			if (s.element == Element.Ice && a.Time(this) > 0 && Main.rand.NextFloat() < 0.2f) m.SetCrit();
		}

		void Spark(ArtifactPlayer a) => a.Mark(this, Math.Min(6f, a.Time(this) / 60f + 3f), 1);

		public override void OnSkill(ArtifactPlayer a) => Spark(a);
		public override void OnBurst(ArtifactPlayer a) => Spark(a);

		public override void OnHit(ArtifactPlayer a, NPC n, ElementShot s, bool killed) {
			if (s.kind == Attack.Normal && a.Rested(this, 1f)) Spark(a);
		}
	}

	public class HeraldOfWinterBloom : Artifact<HeraldOfWinter>
	{
		public override Piece Piece => Piece.Bloom;
	}

	public class HeraldOfWinterPlume : Artifact<HeraldOfWinter>
	{
		public override Piece Piece => Piece.Plume;
	}

	public class HeraldOfWinterHourglass : Artifact<HeraldOfWinter>
	{
		public override Piece Piece => Piece.Hourglass;
	}

	public class HeraldOfWinterChalice : Artifact<HeraldOfWinter>
	{
		public override Piece Piece => Piece.Chalice;
	}

	public class HeraldOfWinterCrown : Artifact<HeraldOfWinter>
	{
		public override Piece Piece => Piece.Crown;
	}
}
