using System;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Common.Elements;
using Players = NotOriginal.Common.Players;

namespace NotOriginal.Content.Items.Artifacts
{
	/// <summary>2 pieces: +50 max mana and faster mana regeneration. 4 pieces: Hits with an element give +100 Mastery for 8s; Moonlit reactions deal 10% more.</summary>
	public class GossamerNocturne : ArtifactSet
	{
		public override int Stage => 2;

		public override void Two(ArtifactPlayer a, ElementPlayer e, Player p) => Mana(p);

		public override void Four(ArtifactPlayer a, ElementPlayer e, Player p) {
			e.moonBoost += 0.1f;
			if (a.Time(this) > 0) e.mastery += 100f;
		}

		public override void OnHit(ArtifactPlayer a, NPC n, ElementShot s, bool killed) {
			if (s.element != Element.None && s.kind != Attack.Reaction) a.Start(this, 8f);
		}

		static void Mana(Player p) {
			p.statManaMax2 += 50;
			p.manaRegenBonus += 20;
		}
	}

	public class GossamerNocturneBloom : Artifact<GossamerNocturne>
	{
		public override Piece Piece => Piece.Bloom;
	}

	public class GossamerNocturnePlume : Artifact<GossamerNocturne>
	{
		public override Piece Piece => Piece.Plume;
	}

	public class GossamerNocturneHourglass : Artifact<GossamerNocturne>
	{
		public override Piece Piece => Piece.Hourglass;
	}

	public class GossamerNocturneChalice : Artifact<GossamerNocturne>
	{
		public override Piece Piece => Piece.Chalice;
	}

	public class GossamerNocturneCrown : Artifact<GossamerNocturne>
	{
		public override Piece Piece => Piece.Crown;
	}
}
