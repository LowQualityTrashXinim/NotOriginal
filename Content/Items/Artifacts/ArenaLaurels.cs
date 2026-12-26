using System;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Common.Elements;
using Players = NotOriginal.Common.Players;

namespace NotOriginal.Content.Items.Artifacts
{
	/// <summary>2 pieces: +8% damage. 4 pieces: +25% normal attack damage with elemental swords, greatswords and spears.</summary>
	public class ArenaLaurels : ArtifactSet
	{
		public override int Stage => 0;

		public override void Two(ArtifactPlayer a, ElementPlayer e, Player p) => p.GetDamage(DamageClass.Generic) += 0.08f;

		public override void Four(ArtifactPlayer a, ElementPlayer e, Player p) {
			if (e.Held is { Melee: true }) e.attack[(int)Attack.Normal] += 0.25f;
		}
	}

	public class ArenaLaurelsBloom : Artifact<ArenaLaurels>
	{
		public override Piece Piece => Piece.Bloom;
	}

	public class ArenaLaurelsPlume : Artifact<ArenaLaurels>
	{
		public override Piece Piece => Piece.Plume;
	}

	public class ArenaLaurelsHourglass : Artifact<ArenaLaurels>
	{
		public override Piece Piece => Piece.Hourglass;
	}

	public class ArenaLaurelsChalice : Artifact<ArenaLaurels>
	{
		public override Piece Piece => Piece.Chalice;
	}

	public class ArenaLaurelsCrown : Artifact<ArenaLaurels>
	{
		public override Piece Piece => Piece.Crown;
	}
}
