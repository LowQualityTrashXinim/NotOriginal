using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using Terraria.ModLoader.IO;
using NotOriginal.Common.GlobalNPCs;
using NotOriginal.Common.Players;
using NotOriginal.Common.Templates;
using NotOriginal.Common.Utilities;
using NotOriginal.Content.Buffs;
using NotOriginal.Content.Items.Materials;
using NotOriginal.Content.Projectiles;

namespace NotOriginal.Content.Items.Weapons.Melee
{
	/// <summary>Fast dirk. Three wicks on one enemy ignite it and release four homing wisp flames.</summary>
	public class WaxwickDirk : W5Sword
	{
		public override void SetDefaults() => Sword(20, 12, 3f, ItemRarityID.Green, Item.sellPrice(silver: 90), 32);

		public override void OnHitNPC(Player player, NPC target, NPC.HitInfo hit, int damageDone) {
			Wave7NPC m = Wave7NPC.Of(target);
			if (++m.wicks < 3) {
				Dust.NewDustPerfect(target.Top + new Vector2(m.wicks * 8 - 8, -6), DustID.GreenTorch, Vector2.Zero, 100, default, 1.4f).noGravity = true;
				return;
			}
			m.wicks = 0;
			target.AddBuff(BuffID.OnFire, 240);
			SoundEngine.PlaySound(SoundID.Item20, target.Center);
			for (int i = 0; i < 4; i++) {
				Vector2 v = (MathHelper.PiOver2 * i + MathHelper.PiOver4).ToRotationVector2() * 6f;
				W6Shoot.Bolt(player.GetSource_ItemUse(Item), target.Center, v, player.GetWeaponDamage(Item) * 3 / 4, 1f, player.whoAmI, 1, 1);
			}
		}

		public override void MeleeEffects(Player player, Rectangle hitbox) {
			if (Main.rand.NextBool(3)) {
				Dust.NewDustDirect(hitbox.TopLeft(), hitbox.Width, hitbox.Height, DustID.GreenTorch, 0, 0, 100, default, 1.1f).noGravity = true;
			}
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<WispWax>(10).AddTile(TileID.Anvils).Register();
		}
	}
}
