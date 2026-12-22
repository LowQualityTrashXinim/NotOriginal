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
	/// <summary>Your hits have a 1 in 6 chance to call lightning on the enemy, dealing X damage and chaining to 2 more enemies</summary>
	public class AvatarOfStorms : Empowerment
	{
		public override int Cost => 3;

		public override float[] ScaledDamage => new[] { 70f };

		public override void OnHit(Player player, NPC target, NPC.HitInfo hit, int damageDone, Item item, Projectile proj) {
			if (Proc(proj) || !Main.rand.NextBool(6)) return;
			int damage = Scaled(70f);
			Beam(player, target.Center + new Vector2(Main.rand.NextFloat(-40f, 40f), -500f), target.Center, damage, W5Style.Electric);
			Vector2 from = target.Center;
			List<NPC> next = Near(target.Center, 15f, target.whoAmI);
			for (int i = 0; i < System.Math.Min(2, next.Count); i++) {
				Beam(player, from, next[i].Center, damage, W5Style.Electric);
				from = next[i].Center;
			}
		}
	}
}
