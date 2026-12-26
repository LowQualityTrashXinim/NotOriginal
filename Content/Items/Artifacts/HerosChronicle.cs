using System;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Common.Elements;
using Players = NotOriginal.Common.Players;

namespace NotOriginal.Content.Items.Artifacts
{
	/// <summary>2 pieces: +50 max mana and faster mana regeneration. 4 pieces: A reaction gives +22% damage for 12s, to the element that was on the enemy and to the one of the weapon you hold.</summary>
	public class HerosChronicle : ArtifactSet
	{
		public override int Stage => 4;

		public override void Two(ArtifactPlayer a, ElementPlayer e, Player p) => Mana(p);

		// The stack count is a bit for each element.
		public override void Four(ArtifactPlayer a, ElementPlayer e, Player p) {
			for (int i = 0; i < e.element.Length; i++) if ((a.Stacks(this) & 1 << i) != 0) e.element[i] += 0.22f;
		}

		static void Mana(Player p) {
			p.statManaMax2 += 50;
			p.manaRegenBonus += 20;
		}

		public override void OnReaction(ArtifactPlayer a, Reaction r, Element with, NPC n) {
			int bits = 1 << (int)with;
			if (a.Player.GetModPlayer<ElementPlayer>().Held is { } held) bits |= 1 << (int)held.Element;
			a.Mark(this, 12f, bits);
		}
	}

	public class HerosChronicleBloom : Artifact<HerosChronicle>
	{
		public override Piece Piece => Piece.Bloom;
	}

	public class HerosChroniclePlume : Artifact<HerosChronicle>
	{
		public override Piece Piece => Piece.Plume;
	}

	public class HerosChronicleHourglass : Artifact<HerosChronicle>
	{
		public override Piece Piece => Piece.Hourglass;
	}

	public class HerosChronicleChalice : Artifact<HerosChronicle>
	{
		public override Piece Piece => Piece.Chalice;
	}

	public class HerosChronicleCrown : Artifact<HerosChronicle>
	{
		public override Piece Piece => Piece.Crown;
	}
}
