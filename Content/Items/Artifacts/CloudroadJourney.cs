using System;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Common.Elements;
using Players = NotOriginal.Common.Players;

namespace NotOriginal.Content.Items.Artifacts
{
	/// <summary>2 pieces: +50 max mana and faster mana regeneration. 4 pieces: +25% skill and burst damage.</summary>
	public class CloudroadJourney : ArtifactSet
	{
		public override int Stage => 1;

		public override void Two(ArtifactPlayer a, ElementPlayer e, Player p) => Mana(p);

		public override void Four(ArtifactPlayer a, ElementPlayer e, Player p) {
			e.attack[(int)Attack.Skill] += 0.25f;
			e.attack[(int)Attack.Burst] += 0.25f;
		}

		static void Mana(Player p) {
			p.statManaMax2 += 50;
			p.manaRegenBonus += 20;
		}
	}

	public class CloudroadJourneyBloom : Artifact<CloudroadJourney>
	{
		public override Piece Piece => Piece.Bloom;
	}

	public class CloudroadJourneyPlume : Artifact<CloudroadJourney>
	{
		public override Piece Piece => Piece.Plume;
	}

	public class CloudroadJourneyHourglass : Artifact<CloudroadJourney>
	{
		public override Piece Piece => Piece.Hourglass;
	}

	public class CloudroadJourneyChalice : Artifact<CloudroadJourney>
	{
		public override Piece Piece => Piece.Chalice;
	}

	public class CloudroadJourneyCrown : Artifact<CloudroadJourney>
	{
		public override Piece Piece => Piece.Crown;
	}
}
