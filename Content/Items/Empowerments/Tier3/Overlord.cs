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
	/// <summary>Whip hits order every minion to strike the whipped enemy at once, each dealing 50% of the whip hit's damage (CD: 1s)</summary>
	public class Overlord : Empowerment
	{
		public override int Cost => 3;

		int cooldown;

		public override void PostUpdate(Player player) {
			if (cooldown > 0) cooldown--;
		}

		public override void OnHit(Player player, NPC target, NPC.HitInfo hit, int damageDone, Item item, Projectile proj) {
			if (cooldown > 0 || proj == null || !ProjectileID.Sets.IsAWhip[proj.type]) return;
			cooldown = 60;
			foreach (Projectile m in Main.ActiveProjectiles) {
				if (m.owner == player.whoAmI && m.minion) {
					Projectile b = Beam(player, m.Center, target.Center, System.Math.Max(1, damageDone / 2), W5Style.Lunar);
					b.DamageType = DamageClass.Summon;
				}
			}
		}
	}
}
