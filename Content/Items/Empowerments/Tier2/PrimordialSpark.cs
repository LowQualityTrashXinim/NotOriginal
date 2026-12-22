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

namespace NotOriginal.Content.Items.Empowerments.Tier2
{
	/// <summary>While wearing the full Primordial set: Your first hit after switching weapons deals x1.5 damage and fires a primordial bolt at another enemy, dealing X damage</summary>
	public class PrimordialSpark : Empowerment
	{
		public override int Cost => 2;

		public override float[] ScaledDamage => new[] { 60f };

		int lastWeapon;
		bool primed;

		public override void PostUpdate(Player player) {
			int held = player.HeldItem.type;
			if (held != lastWeapon && player.HeldItem.damage > 0) {
				if (lastWeapon != 0) primed = true;
				lastWeapon = held;
			}
		}

		public override void ModifyHit(Player player, NPC target, ref NPC.HitModifiers modifiers, Item item, Projectile proj) {
			if (primed && player.GetModPlayer<ArmorSetPlayer>().primordialSet && WeaponHit(item, proj)) modifiers.FinalDamage *= 1.5f;
		}

		public override void OnHit(Player player, NPC target, NPC.HitInfo hit, int damageDone, Item item, Projectile proj) {
			if (!primed || !player.GetModPlayer<ArmorSetPlayer>().primordialSet || !WeaponHit(item, proj)) return;
			primed = false;
			List<NPC> other = Near(target.Center, 25f, target.whoAmI);
			Bolt(player, player.Center, other.Count > 0 ? other[0].Center : target.Center, Scaled(60f), W5Style.Fire, 1);
		}
	}
}
