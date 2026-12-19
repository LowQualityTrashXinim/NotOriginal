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
	/// <summary>Throws a crystal that lodges where it lands (or at the cursor) and fires shards every 30 ticks for 5 s. Cap 3.</summary>
	public class GeomancersPrism : SimpleMagicWeapon
	{
		public override void SetStaticDefaults() => Item.staff[Type] = true;

		public override void SetDefaults() => Defaults(46, 14, 30, ModContent.ProjectileType<GeoCrystal>(), 1f, ItemRarityID.Pink, Item.sellPrice(gold: 4), SoundID.Item101);

		public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback) {
			R2.Cap(player.whoAmI, type, 3);
			Projectile.NewProjectile(source, Main.MouseWorld, Vector2.Zero, type, damage, knockback, player.whoAmI);
			return false;
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<RoyalGelatin>(6).AddIngredient(ItemID.CrystalShard, 20).AddIngredient(ItemID.MythrilBar, 10).AddTile(TileID.MythrilAnvil).Register();
			CreateRecipe().AddIngredient<RoyalGelatin>(6).AddIngredient(ItemID.CrystalShard, 20).AddIngredient(ItemID.OrichalcumBar, 10).AddTile(TileID.MythrilAnvil).Register();
		}
	}

	public class GeoCrystal : ModProjectile
	{
		public override string Texture => "NotOriginal/Content/Projectiles/HShard";

		public override void SetDefaults() {
			Projectile.width = 20;
			Projectile.height = 20;
			Projectile.timeLeft = 300;
			Projectile.tileCollide = false;
			Projectile.penetrate = -1;
			Projectile.scale = 1.5f;
		}

		public override bool? CanDamage() => false;

		public override void AI() {
			Projectile.Opacity = Math.Min(1f, Projectile.timeLeft / 20f);
			Lighting.AddLight(Projectile.Center, 0.4f, 0.3f, 0.6f);
			if (++Projectile.localAI[0] % 30 == 0 && Projectile.owner == Main.myPlayer) {
				NPC t = TargetingHelper.ClosestTarget(Projectile.Center, 520f, true);
				if (t != null) {
					Projectile s = Projectile.NewProjectileDirect(Projectile.GetSource_FromThis(), Projectile.Center, (t.Center - Projectile.Center).SafeNormalize(Vector2.UnitX) * 13f,
						ProjectileID.CrystalShard, Projectile.damage, 2f, Projectile.owner);
					s.DamageType = DamageClass.Magic;
					SoundEngine.PlaySound(SoundID.Item27 with { Volume = 0.4f }, Projectile.Center);
				}
			}
		}

		public override bool PreDraw(ref Color lightColor) {
			R2.Glow(Projectile, new Color(220, 150, 255), 1.5f);
			return false;
		}
	}
}
