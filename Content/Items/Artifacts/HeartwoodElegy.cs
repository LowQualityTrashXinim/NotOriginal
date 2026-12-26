using System;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Common.Elements;
using Players = NotOriginal.Common.Players;

namespace NotOriginal.Content.Items.Artifacts
{
	/// <summary>2 pieces: +12% Grass damage. 4 pieces: Skill and burst hits make enemies take x1.25 Grass damage for 8s.</summary>
	public class HeartwoodElegy : ArtifactSet
	{
		public override int Stage => 1;

		public override void Two(ArtifactPlayer a, ElementPlayer e, Player p) => e.element[(int)Element.Grass] += 0.12f;

		public override void OnHit(ArtifactPlayer a, NPC n, ElementShot s, bool killed) {
			if (s.kind is not (Attack.Skill or Attack.Burst)) return;
			ElementNPC e = ElementNPC.Of(n);
			e.weak = Element.Grass;
			e.weakTime = 480;
		}
	}

	public class HeartwoodElegyBloom : Artifact<HeartwoodElegy>
	{
		public override Piece Piece => Piece.Bloom;
	}

	public class HeartwoodElegyPlume : Artifact<HeartwoodElegy>
	{
		public override Piece Piece => Piece.Plume;
	}

	public class HeartwoodElegyHourglass : Artifact<HeartwoodElegy>
	{
		public override Piece Piece => Piece.Hourglass;
	}

	public class HeartwoodElegyChalice : Artifact<HeartwoodElegy>
	{
		public override Piece Piece => Piece.Chalice;
	}

	public class HeartwoodElegyCrown : Artifact<HeartwoodElegy>
	{
		public override Piece Piece => Piece.Crown;
	}
}
