using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Common.Players;
using NotOriginal.Common.Systems;
using NotOriginal.Common.Utilities;
using NotOriginal.Content.Buffs;
using NotOriginal.Content.Items.SpellCards;
using NotOriginal.Content.Projectiles;
using M = NotOriginal.Content.Items.Weapons.Melee;
using R = NotOriginal.Content.Items.Weapons.Ranged;

namespace NotOriginal.Content.Items.Empowerments.Tier3
{
	/// <summary>Killing an enemy that was below 30% life when you hit it: Heals you 5% of your max life Gives +10% damage for 5s</summary>
	public class Predator : Empowerment
	{
		public override int Cost => 3;

		int timer;

		public override void UpdateEmpowered(Player player) {
			if (timer > 0) player.GetDamage(DamageClass.Generic) += 0.1f;
		}

		public override void PostUpdate(Player player) {
			if (timer > 0) timer--;
		}

		public override void OnHit(Player player, NPC target, NPC.HitInfo hit, int damageDone, Item item, Projectile proj) {
			if (target.life > 0 || target.life + damageDone > target.lifeMax * 0.3f) return;
			player.Heal(System.Math.Max(1, player.statLifeMax2 / 20));
			timer = 300;
		}
	}
}
