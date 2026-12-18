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
	/// <summary>Yoyo. Every 24 ticks it drops a caltrop that falls to the ground and pricks enemies that walk over it (cap 6).</summary>
	public class Bramblespin : ModItem
	{
		public override void SetStaticDefaults() {
			ItemID.Sets.Yoyo[Type] = true;
			ItemID.Sets.GamepadExtraRange[Type] = 15;
			ItemID.Sets.GamepadSmartQuickReach[Type] = true;
		}

		public override void SetDefaults() {
			Item.width = 26;
			Item.height = 26;
			Item.useStyle = ItemUseStyleID.Shoot;
			Item.useTime = 25;
			Item.useAnimation = 25;
			Item.noMelee = true;
			Item.noUseGraphic = true;
			Item.channel = true;
			Item.UseSound = SoundID.Item1;
			Item.damage = 30;
			Item.knockBack = 3f;
			Item.DamageType = DamageClass.MeleeNoSpeed;
			Item.shoot = ModContent.ProjectileType<BramblespinYoyo>();
			Item.shootSpeed = 16f;
			Item.rare = ItemRarityID.Orange;
			Item.value = Item.sellPrice(gold: 1, silver: 50);
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<Thornhide>(10).AddIngredient(ItemID.WhiteString).AddTile(TileID.Anvils).Register();
		}
	}

	/// <summary>Bramblespin yoyo projectile (vanilla yoyo AI).</summary>
	public class BramblespinYoyo : ModProjectile
	{
		public override void SetStaticDefaults() {
			ProjectileID.Sets.YoyosLifeTimeMultiplier[Type] = 11f;
			ProjectileID.Sets.YoyosMaximumRange[Type] = 230f;
			ProjectileID.Sets.YoyosTopSpeed[Type] = 13f;
		}

		public override void SetDefaults() {
			Projectile.width = 16;
			Projectile.height = 16;
			Projectile.aiStyle = ProjAIStyleID.Yoyo;
			Projectile.friendly = true;
			Projectile.DamageType = DamageClass.MeleeNoSpeed;
			Projectile.penetrate = -1;
		}

		public override void PostAI() {
			if (Projectile.owner == Main.myPlayer && ++Projectile.localAI[1] % 24 == 0) {
				int type = ModContent.ProjectileType<ThornCaltrop>();
				R2.Cap(Projectile.owner, type, 6);
				Projectile.NewProjectile(Projectile.GetSource_FromThis(), Projectile.Center, new Vector2(0, 2f), type, Projectile.damage / 2, 0f, Projectile.owner);
			}
		}
	}

	/// <summary>Bramblespin: a caltrop. Falls, then sits on the ground for 3 s, pricking whatever touches it twice a second.</summary>
	public class ThornCaltrop : ModProjectile
	{
		public override void SetDefaults() {
			Projectile.width = 12;
			Projectile.height = 12;
			Projectile.friendly = true;
			Projectile.DamageType = DamageClass.MeleeNoSpeed;
			Projectile.penetrate = -1;
			Projectile.timeLeft = 200;
			Projectile.usesLocalNPCImmunity = true;
			Projectile.localNPCHitCooldown = 30;
		}

		public override void AI() {
			Projectile.velocity.Y = Math.Min(Projectile.velocity.Y + 0.3f, 10f);
			Projectile.velocity.X *= 0.9f;
			Projectile.Opacity = Math.Min(1f, Projectile.timeLeft / 20f);
		}

		public override bool OnTileCollide(Vector2 oldVelocity) {
			Projectile.velocity = Vector2.Zero;
			return false;
		}
	}
}
