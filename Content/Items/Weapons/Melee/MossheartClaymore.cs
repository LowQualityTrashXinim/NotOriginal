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
	/// <summary>Swings lob two seeds; each roots into a bramble (4 s, hits every 20 ticks). Cap 6 brambles.</summary>
	public class MossheartClaymore : W5Sword
	{
		public override void SetDefaults() {
			Sword(80, 26, 6f, ItemRarityID.Lime, Item.sellPrice(gold: 6), 56);
			Item.shoot = ModContent.ProjectileType<MossSeed>();
			Item.shootSpeed = 8f;
		}

		public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback) {
			for (int i = 0; i < 2; i++) {
				Projectile.NewProjectile(source, position, velocity.RotatedBy(-0.35f + i * 0.25f) - new Vector2(0, 3f), type, damage / 2, 0f, player.whoAmI);
			}
			return false;
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<BulbPetal>(6).AddIngredient(ItemID.ChlorophyteBar, 14).AddTile(TileID.MythrilAnvil).Register();
		}
	}

	public class MossSeed : ModProjectile
	{
		public override string Texture => "NotOriginal/Content/Projectiles/SproutSeed";

		public override void SetDefaults() {
			Projectile.width = 10;
			Projectile.height = 10;
			Projectile.friendly = true;
			Projectile.DamageType = DamageClass.Melee;
			Projectile.timeLeft = 120;
		}

		public override void AI() {
			Projectile.velocity.Y = Math.Min(Projectile.velocity.Y + 0.3f, 12f);
			Projectile.rotation += 0.2f;
		}

		public override void OnKill(int timeLeft) {
			if (Projectile.owner == Main.myPlayer && WorldHelper.TryFindGround(Projectile.Center.X, Projectile.Center.Y, out float gy)) {
				int type = ModContent.ProjectileType<MossBramble>();
				R2.Cap(Projectile.owner, type, 6);
				Projectile.NewProjectile(Projectile.GetSource_FromThis(), new Vector2(Projectile.Center.X, gy - 14f), Vector2.Zero, type, Projectile.damage, 0f, Projectile.owner);
			}
		}
	}

	public class MossBramble : ModProjectile
	{
		public override string Texture => "NotOriginal/Content/Items/Weapons/Ranged/ThornBush";

		public override void SetDefaults() {
			Projectile.width = 36;
			Projectile.height = 28;
			Projectile.friendly = true;
			Projectile.DamageType = DamageClass.Melee;
			Projectile.penetrate = -1;
			Projectile.timeLeft = 240;
			Projectile.tileCollide = false;
			Projectile.usesLocalNPCImmunity = true;
			Projectile.localNPCHitCooldown = 20;
		}

		public override void AI() {
			Projectile.scale = Math.Min(1f, Projectile.localAI[0]++ / 12f);
			Projectile.Opacity = Math.Min(1f, Projectile.timeLeft / 20f);
		}

		public override Color? GetAlpha(Color lightColor) => lightColor.MultiplyRGB(new Color(170, 255, 150)) * Projectile.Opacity;
	}

	/// <summary>MossheartClaymore's Terra Blade style slash (see <see cref="SwordSlash"/>).</summary>
	public class MossheartClaymoreSlash : SwordSlash
	{
		public override int Sword => ModContent.ItemType<MossheartClaymore>();

		protected override Color BackColor => new Color(30, 100, 30);
		protected override Color MiddleColor => new Color(110, 220, 70);
		protected override Color FrontColor => new Color(210, 255, 170);
		protected override float ScaleAdder => 1.05f;
	}
}
