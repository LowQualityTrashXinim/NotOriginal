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

namespace NotOriginal.Content.Items.Empowerments.Tier1
{
	/// <summary>Every 10th bullet you fire also fires a hot round that deals x2 the shot's damage and sets enemies on fire</summary>
	public class HotBrass : Empowerment
	{
		int shots;

		public override void OnShoot(Player player, Item item, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback) {
			if (item.useAmmo != AmmoID.Bullet || ++shots % 10 != 0) return;
			Projectile p = Bolt(player, position, position + velocity, damage * 2, W5Style.Fire, 0, System.Math.Max(10f, velocity.Length()));
			p.DamageType = DamageClass.Ranged;
		}

		public override void OnHit(Player player, NPC target, NPC.HitInfo hit, int damageDone, Item item, Projectile proj) {
			if (Proc(proj) && proj.DamageType == DamageClass.Ranged) target.AddBuff(BuffID.OnFire, 240);
		}
	}
}
