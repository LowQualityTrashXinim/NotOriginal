using System;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Common.Elements;
using Players = NotOriginal.Common.Players;

namespace NotOriginal.Content.Items.Artifacts
{
	/// <summary>2 pieces: +50 max mana and faster mana regeneration. 4 pieces: Using a skill gives +20% damage of its element for 20s, and +20% of the element of the weapon in your hand if that is another one.</summary>
	public class WitchsKeepsake : ArtifactSet
	{
		public override int Stage => 3;

		public override void Two(ArtifactPlayer a, ElementPlayer e, Player p) => Mana(p);

		// The stack count is the element of the skill.
		public override void Four(ArtifactPlayer a, ElementPlayer e, Player p) {
			if (a.Time(this) <= 0) return;
			e.element[a.Stacks(this)] += 0.2f;
			if (e.Held is { } held && held.Element != Element.None && (int)held.Element != a.Stacks(this)) e.element[(int)held.Element] += 0.2f;
		}

		public override void OnSkill(ArtifactPlayer a) {
			if (a.Player.GetModPlayer<ElementPlayer>().Held is { } held) a.Mark(this, 20f, (int)held.Element);
		}

		static void Mana(Player p) {
			p.statManaMax2 += 50;
			p.manaRegenBonus += 20;
		}
	}

	public class WitchsKeepsakeBloom : Artifact<WitchsKeepsake>
	{
		public override Piece Piece => Piece.Bloom;
	}

	public class WitchsKeepsakePlume : Artifact<WitchsKeepsake>
	{
		public override Piece Piece => Piece.Plume;
	}

	public class WitchsKeepsakeHourglass : Artifact<WitchsKeepsake>
	{
		public override Piece Piece => Piece.Hourglass;
	}

	public class WitchsKeepsakeChalice : Artifact<WitchsKeepsake>
	{
		public override Piece Piece => Piece.Chalice;
	}

	public class WitchsKeepsakeCrown : Artifact<WitchsKeepsake>
	{
		public override Piece Piece => Piece.Crown;
	}
}
