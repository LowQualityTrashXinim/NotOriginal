using System;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Common.Elements;
using Players = NotOriginal.Common.Players;

namespace NotOriginal.Content.Items.Artifacts
{
	/// <summary>2 pieces: +8% damage. 4 pieces: Using a skill also spends 20 mana, if you have it: +40% normal, charged and plunge damage for 10s.</summary>
	public class ShrineCord : ArtifactSet
	{
		public override int Stage => 4;

		public override void Two(ArtifactPlayer a, ElementPlayer e, Player p) => p.GetDamage(DamageClass.Generic) += 0.08f;

		public override void Four(ArtifactPlayer a, ElementPlayer e, Player p) {
			if (a.Time(this) <= 0) return;
			e.attack[(int)Attack.Normal] += 0.4f;
			e.attack[(int)Attack.Charged] += 0.4f;
			e.attack[(int)Attack.Plunge] += 0.4f;
		}

		public override void OnSkill(ArtifactPlayer a) {
			if (a.Player.CheckMana(20, true)) a.Start(this, 10f);
		}
	}

	public class ShrineCordBloom : Artifact<ShrineCord>
	{
		public override Piece Piece => Piece.Bloom;
	}

	public class ShrineCordPlume : Artifact<ShrineCord>
	{
		public override Piece Piece => Piece.Plume;
	}

	public class ShrineCordHourglass : Artifact<ShrineCord>
	{
		public override Piece Piece => Piece.Hourglass;
	}

	public class ShrineCordChalice : Artifact<ShrineCord>
	{
		public override Piece Piece => Piece.Chalice;
	}

	public class ShrineCordCrown : Artifact<ShrineCord>
	{
		public override Piece Piece => Piece.Crown;
	}
}
