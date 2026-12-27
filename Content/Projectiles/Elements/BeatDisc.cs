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
	/// <summary>Forgebeat Blade: a stone record that plays for 15 seconds. Enemies near you take more of the element that is on them.</summary>
	public class BeatDisc : ArmEntity
	{
		protected override int Life => 900;
		public void Replay() => Projectile.timeLeft = Life;

		protected override void Step(Player p, int t) {
			Follow(p, 40f, -44f);
			Projectile.rotation += 0.12f;
			if (t % 30 == 0) foreach (NPC n in Near(p.Center, 14f)) if (ElementNPC.Of(n).aura != Element.None) Weaken(n, ElementNPC.Of(n).aura, 60);
			if (t % 120 == 0) Holder.Heal(p.statLifeMax2 * 0.015f);
		}

		public override void Support(Player p, ElementPlayer e) {
			if (Star(2)) p.GetDamage(DamageClass.Generic) += 0.15f;
		}
	}
}
