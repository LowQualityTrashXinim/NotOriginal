using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Common.Elements;
using NotOriginal.Common.Utilities;
using NotOriginal.Content.Buffs;

namespace NotOriginal.Content.Projectiles.Elements
{
	/// <summary>Thunder's Repose's skill: an eye at your shoulder for 25 seconds. Any elemental hit of yours calls a strike, once every 0.9 seconds.</summary>
	public class StormEye : ArmEntity
	{
		protected override int Life => 1500;
		int rest;

		protected override void Step(Player p, int t) {
			if (rest > 0) rest--;
			Projectile.Center = p.Center + new Vector2(-p.direction * 28f, -44f);
			if (Main.rand.NextBool(6)) Dust.NewDustPerfect(Projectile.Center + Main.rand.NextVector2Circular(14f, 10f), DustID.WitherLightning, Vector2.Zero, 0, default, 0.5f).noGravity = true;
		}

		public override void Struck(NPC n, ElementShot s) {
			ArmState own = Owner.GetModPlayer<ElementPlayer>().State(Tag.arm);
			if (s.arm != Tag.arm || own.stance <= 0) own.stacks = Math.Min(60, own.stacks + (Star(1) ? 2 : 1));
			if (rest > 0) return;
			rest = 54;
			BlastAt(n.Center, 4f, 0.5f, 1f);
		}
	}
}
