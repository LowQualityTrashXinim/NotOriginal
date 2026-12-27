using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Common.Elements;

namespace NotOriginal.Content.Projectiles.Elements
{
	/// <summary>Nightshift Lance: a lance of ice in the ground. You find weak spots more easily while it stands.</summary>
	public class FrostLance : Familiar
	{
		protected override int Life => 480;
		protected override Way Way => Way.Stay;
		protected override int Every => 120;
		protected override float Tiles => 6f;
		protected override float Mult => 1f;
		protected override float See => 7f;

		protected override void Act(Player p, NPC n) => Blast(Tiles, Mult, 2f);

		public override void Support(Player p, ElementPlayer e) {
			p.GetCritChance(DamageClass.Generic) += 10f;
		}
	}
}
