using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Common.Players;
using NotOriginal.Common.Templates;
using NotOriginal.Common.Utilities;
using NotOriginal.Content.Buffs;

namespace NotOriginal.Content.Items.Weapons.Melee
{
	/// <summary>Sun discs by day, crescent moons by night.</summary>
	public class Eventide : W5Sword
	{
		public override void SetDefaults() {
			Sword(175, 16, 5f, ItemRarityID.Red, Item.sellPrice(gold: 15), 60);
			Item.shoot = ModContent.ProjectileType<SunDisc>();
			Item.shootSpeed = 12f;
		}

		public override void ModifyShootStats(Player player, ref Vector2 position, ref Vector2 velocity, ref int type, ref int damage, ref float knockback) {
			if (!Main.dayTime) {
				type = ModContent.ProjectileType<CrescentMoon>();
				velocity *= 1.2f;
			}
			damage = (int)(damage * 0.8f);
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient(ItemID.LunarBar, 12).AddIngredient(ItemID.FragmentSolar, 10).AddTile(TileID.LunarCraftingStation).Register();
		}
	}

	/// <summary>Eventide by day: a spinning sun disc that burns.</summary>
	public class SunDisc : ModProjectile
	{
		public override void SetDefaults() {
			Projectile.width = 30;
			Projectile.height = 30;
			Projectile.friendly = true;
			Projectile.DamageType = DamageClass.Melee;
			Projectile.penetrate = 3;
			Projectile.timeLeft = 70;
			Projectile.usesLocalNPCImmunity = true;
			Projectile.localNPCHitCooldown = -1;
		}

		public override void AI() {
			Projectile.rotation += 0.35f;
			Lighting.AddLight(Projectile.Center, 1f, 0.8f, 0.3f);
			NPC target = TargetingHelper.ClosestTarget(Projectile.Center, 260f);
			if (target != null) {
				Projectile.velocity = Vector2.Lerp(Projectile.velocity, (target.Center - Projectile.Center).SafeNormalize(Vector2.Zero) * Projectile.velocity.Length(), 0.05f);
			}
		}

		public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone) => target.AddBuff(BuffID.Daybreak, 180);

		public override Color? GetAlpha(Color lightColor) => new Color(255, 240, 200, 150);
	}

	/// <summary>Eventide by night: a fast crescent moon that passes through walls and many enemies.</summary>
	public class CrescentMoon : ModProjectile
	{
		public override void SetStaticDefaults() {
			ProjectileID.Sets.TrailCacheLength[Type] = 6;
			ProjectileID.Sets.TrailingMode[Type] = 2;
		}

		public override void SetDefaults() {
			Projectile.width = 30;
			Projectile.height = 30;
			Projectile.friendly = true;
			Projectile.DamageType = DamageClass.Melee;
			Projectile.penetrate = 6;
			Projectile.timeLeft = 50;
			Projectile.tileCollide = false;
			Projectile.extraUpdates = 1;
			Projectile.usesLocalNPCImmunity = true;
			Projectile.localNPCHitCooldown = -1;
		}

		public override void AI() {
			Projectile.rotation = Projectile.velocity.ToRotation();
			Lighting.AddLight(Projectile.Center, 0.4f, 0.5f, 0.9f);
		}

		public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone) => target.AddBuff(ModContent.BuffType<Chilled>(), 120);

		public override bool PreDraw(ref Color lightColor) {
			DrawHelper.DrawTrailAndSelf(Projectile, new Color(200, 220, 255, 140), 0.5f, 0.06f);
			return false;
		}
	}

	/// <summary>Eventide's Terra Blade style slash (see <see cref="SwordSlash"/>).</summary>
	public class EventideSlash : SwordSlash
	{
		public override int Sword => ModContent.ItemType<Eventide>();

		protected override Color BackColor => Main.dayTime ? new Color(170, 90, 20) : new Color(40, 50, 110);
		protected override Color MiddleColor => Main.dayTime ? new Color(255, 190, 70) : new Color(150, 170, 255);
		protected override Color FrontColor => Main.dayTime ? new Color(255, 240, 180) : new Color(225, 235, 255);
		protected override float ScaleAdder => 1.05f;
		protected override float ScaleMulti => 0.7f;
		protected override int MaxHits => 5;
	}
}
