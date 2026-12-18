using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Common.Players;
using NotOriginal.Content.Items.Materials;

namespace NotOriginal.Content.Items.Weapons.Ranged
{
	/// <summary>Consecutive hits build up to +50% damage; a bullet that misses resets the build-up.</summary>
	public class Crescendo : ModItem
	{
		public override void SetDefaults() {
			Item.width = 60;
			Item.height = 26;
			Item.damage = 64;
			Item.DamageType = DamageClass.Ranged;
			Item.useTime = 6;
			Item.useAnimation = 6;
			Item.useStyle = ItemUseStyleID.Shoot;
			Item.noMelee = true;
			Item.knockBack = 1.5f;
			Item.value = Item.sellPrice(gold: 15);
			Item.rare = ItemRarityID.Red;
			Item.UseSound = SoundID.Item11;
			Item.autoReuse = true;
			Item.shoot = ProjectileID.Bullet;
			Item.useAmmo = AmmoID.Bullet;
			Item.shootSpeed = 14f;
		}

		public override void ModifyShootStats(Player player, ref Vector2 position, ref Vector2 velocity, ref int type, ref int damage, ref float knockback) {
			type = ModContent.ProjectileType<CrescendoBullet>();
			velocity = velocity.RotatedByRandom(0.05f);
		}

		public override void ModifyWeaponDamage(Player player, ref StatModifier damage) {
			damage += 0.05f * player.GetModPlayer<WeaponStatePlayer>().crescendoStacks;
		}

		public override bool CanConsumeAmmo(Item ammo, Player player) => !Main.rand.NextBool(3);

		public override Vector2? HoldoutOffset() => new Vector2(-8f, 0f);

		public override void AddRecipes() {
			CreateRecipe().AddIngredient(ItemID.LunarBar, 14).AddIngredient(ItemID.FragmentVortex, 12).AddIngredient<PrismShard>(10)
				.AddTile(TileID.LunarCraftingStation).Register();
		}
	}

	/// <summary>Crescendo bullet: hits build the owner's crescendo, a bullet that hits nothing resets it.</summary>
	public class CrescendoBullet : ModProjectile
	{
		public override string Texture => "NotOriginal/Content/Items/Weapons/Ranged/EchoBullet";
		private bool hitSomething;

		public override void SetDefaults() {
			Projectile.width = 8;
			Projectile.height = 8;
			Projectile.friendly = true;
			Projectile.DamageType = DamageClass.Ranged;
			Projectile.penetrate = 1;
			Projectile.timeLeft = 180;
			Projectile.extraUpdates = 2;
		}

		public override void AI() {
			Projectile.rotation = Projectile.velocity.ToRotation() + MathHelper.PiOver2;
		}

		public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone) {
			hitSomething = true;
			var state = Main.player[Projectile.owner].GetModPlayer<WeaponStatePlayer>();
			state.crescendoStacks = System.Math.Min(10, state.crescendoStacks + 1);
		}

		public override void OnKill(int timeLeft) {
			if (!hitSomething && Projectile.owner == Main.myPlayer) {
				Main.player[Projectile.owner].GetModPlayer<WeaponStatePlayer>().crescendoStacks = 0;
			}
		}

		public override Color? GetAlpha(Color lightColor) {
			int stacks = Main.player[Projectile.owner].GetModPlayer<WeaponStatePlayer>().crescendoStacks;
			return Color.Lerp(new Color(200, 180, 255), new Color(255, 120, 200), stacks / 10f);
		}
	}
}
