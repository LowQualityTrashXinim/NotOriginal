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
using NotOriginal.Common.GlobalProjectiles;
using NotOriginal.Common.Players;
using NotOriginal.Common.Templates;
using NotOriginal.Common.Utilities;
using NotOriginal.Content.Buffs;
using NotOriginal.Content.Items.Materials;
using NotOriginal.Content.Projectiles;

namespace NotOriginal.Content.Items.Weapons.Magic
{
	/// <summary>Remembers the last three cast directions; each cast fires the new bolt plus an echo (50%) along each remembered direction.</summary>
	public class RepeatingHymn : SimpleMagicWeapon
	{
		public override void SetDefaults() => Defaults(48, 9, 22, ModContent.ProjectileType<HymnEcho>(), 10f, ItemRarityID.LightPurple, Item.sellPrice(gold: 5), SoundID.Item26, false);

		public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback) {
			Wave7Player w = player.GetModPlayer<Wave7Player>();
			foreach (Vector2 v in w.hymn) {
				Projectile.NewProjectile(source, position, v, type, damage / 2, knockback, player.whoAmI, 1f);
			}
			w.hymn.Add(velocity);
			if (w.hymn.Count > 3) {
				w.hymn.RemoveAt(0);
			}
			Projectile.NewProjectile(source, position, velocity, type, damage, knockback, player.whoAmI);
			return false;
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<EchoCrystal>(12).AddIngredient(ItemID.SpellTome).AddTile(TileID.Bookcases).Register();
		}
	}

	public class HymnEcho : ModProjectile
	{
		public override string Texture => "NotOriginal/Content/Projectiles/SonicNote";

		public override void SetDefaults() {
			Projectile.width = 14;
			Projectile.height = 14;
			Projectile.friendly = true;
			Projectile.DamageType = DamageClass.Magic;
			Projectile.timeLeft = 100;
			Projectile.penetrate = 2;
			Projectile.usesLocalNPCImmunity = true;
			Projectile.localNPCHitCooldown = -1;
		}

		public override void AI() {
			Projectile.rotation = (float)Math.Sin(Projectile.localAI[0]++ * 0.2f) * 0.3f;
			Projectile.Opacity = Projectile.ai[0] == 1f ? 0.6f : 1f;
		}

		public override Color? GetAlpha(Color lightColor) => (Projectile.ai[0] == 1f ? new Color(190, 170, 255) : new Color(255, 220, 255)) * Projectile.Opacity;
	}
}
