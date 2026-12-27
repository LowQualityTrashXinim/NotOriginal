using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Common.Elements;

namespace NotOriginal.Content.Projectiles.Elements
{
	/// <summary>Pickpocket's Bow: a mouse made of scrap. It takes on an element it finds.</summary>
	public class ScrapMouse : Familiar
	{
		protected override int Life => 780;
		protected override Way Way => Way.Chase;
		protected override int Every => 75;
		protected override float Tiles => 3f;
		protected override float Mult => 0.45f;

		protected override void Act(Player p, NPC n) {
			if (Projectile.Distance(n.Center) > 170f) return;
			if (Mine) Arms.Blast(p, n.Center, Tiles, Tag.power, Tag.arm, Mult, ElementNPC.Of(n).aura is Element.Fire or Element.Water or Element.Ice or Element.Lightning ? ElementNPC.Of(n).aura : Element.Wind, Attack.Burst, 1f);
		}

		protected override void Tick(Player p, int t) {
			if (t % 120 == 0) Holder.Heal(p.statLifeMax2 * 0.015f);
		}
	}
}
