using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Common.Players;
using NotOriginal.Common.Templates;
using NotOriginal.Common.Utilities;
using NotOriginal.Content.Items.Materials;

namespace NotOriginal.Content.Items.Weapons.Melee
{
	/// <summary>Hits write chapters; at five, the next swing releases a giant wave.</summary>
	public class Epilogue : ModItem
	{
		public override void SetDefaults() {
			Item.width = 70;
			Item.height = 70;
			Item.damage = 240;
			Item.DamageType = DamageClass.Melee;
			Item.useTime = 22;
			Item.useAnimation = 22;
			Item.useStyle = ItemUseStyleID.Swing;
			Item.knockBack = 7f;
			Item.value = Item.sellPrice(gold: 15);
			Item.rare = ItemRarityID.Red;
			Item.UseSound = SoundID.Item1;
			Item.autoReuse = true;
			Item.useTurn = true;
			Item.scale = 1.25f;
			Item.shoot = ModContent.ProjectileType<EpilogueWave>();
			Item.shootSpeed = 14f;
		}

		public override void OnHitNPC(Player player, NPC target, NPC.HitInfo hit, int damageDone) {
			var state = player.GetModPlayer<WeaponStatePlayer>();
			if (state.epilogueChapters < 5) {
				state.epilogueChapters++;
				CombatText.NewText(player.getRect(), new Color(255, 240, 210), state.epilogueChapters.ToString(), false, true);
			}
		}

		public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback) {
			var state = player.GetModPlayer<WeaponStatePlayer>();
			if (state.epilogueChapters < 5) {
				return false;
			}
			state.epilogueChapters = 0;
			SoundEngine.PlaySound(SoundID.Item71 with { Pitch = -0.4f }, player.Center);
			Projectile.NewProjectile(source, position, velocity, type, damage * 3, knockback * 2f, player.whoAmI);
			return false;
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient(ItemID.LunarBar, 14).AddIngredient(ItemID.FragmentSolar, 12).AddIngredient<PrismShard>(10)
				.AddTile(TileID.LunarCraftingStation).Register();
		}
	}

	/// <summary>Epilogue's final-chapter wave: a huge piercing crescent.</summary>
	public class EpilogueWave : ModProjectile
	{
		public override string Texture => "NotOriginal/Content/Projectiles/MirrorbreakerBlade";

		public override void SetStaticDefaults() {
			ProjectileID.Sets.TrailCacheLength[Type] = 10;
			ProjectileID.Sets.TrailingMode[Type] = 2;
		}

		public override void SetDefaults() {
			Projectile.width = 90;
			Projectile.height = 90;
			Projectile.friendly = true;
			Projectile.DamageType = DamageClass.Melee;
			Projectile.penetrate = -1;
			Projectile.tileCollide = false;
			Projectile.timeLeft = 50;
			Projectile.scale = 2.2f;
			Projectile.usesLocalNPCImmunity = true;
			Projectile.localNPCHitCooldown = -1;
		}

		public override void AI() {
			Projectile.rotation = Projectile.velocity.ToRotation() + MathHelper.PiOver4;
			Projectile.Opacity = Projectile.timeLeft < 12 ? Projectile.timeLeft / 12f : 1f;
			Lighting.AddLight(Projectile.Center, 0.8f, 0.8f, 0.9f);
		}

		public override bool PreDraw(ref Color lightColor) {
			DrawHelper.DrawTrailAndSelf(Projectile, new Color(255, 240, 220, 120), 0.35f, 0.02f);
			return false;
		}
	}

	/// <summary>Epilogue's Terra Blade style slash (see <see cref="SwordSlash"/>).</summary>
	public class EpilogueSlash : SwordSlash
	{
		public override int Sword => ModContent.ItemType<Epilogue>();

		protected override Color BackColor => new Color(120, 100, 70);
		protected override Color MiddleColor => new Color(240, 220, 170);
		protected override Color FrontColor => new Color(255, 255, 235);
		protected override float ScaleAdder => 1.2f;
		protected override float ScaleMulti => 1f;
		protected override int MaxHits => 6;
	}
}
