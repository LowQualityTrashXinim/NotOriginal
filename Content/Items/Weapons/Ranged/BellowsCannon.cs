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

namespace NotOriginal.Content.Items.Weapons.Ranged
{
	/// <summary>No ammo. Right-click pumps (max 5); the next shot spends the pressure: +30% damage per pump, a fire burst at 3+.</summary>
	public class BellowsCannon : ModItem
	{
		public override void SetDefaults() {
			Item.width = 50;
			Item.height = 26;
			Item.damage = 34;
			Item.DamageType = DamageClass.Ranged;
			Item.useTime = 30;
			Item.useAnimation = 30;
			Item.useStyle = ItemUseStyleID.Shoot;
			Item.noMelee = true;
			Item.knockBack = 5f;
			Item.UseSound = SoundID.Item61;
			Item.autoReuse = true;
			Item.shoot = ModContent.ProjectileType<EmberSlug>();
			Item.shootSpeed = 12f;
			Item.rare = ItemRarityID.Orange;
			Item.value = Item.sellPrice(gold: 1, silver: 50);
		}

		public override bool AltFunctionUse(Player player) => true;

		public override float UseTimeMultiplier(Player player) => player.altFunctionUse == 2 ? 0.5f : 1f;

		public override float UseAnimationMultiplier(Player player) => UseTimeMultiplier(player);

		public override bool CanUseItem(Player player) => player.altFunctionUse != 2 || player.GetModPlayer<Wave7Player>().pressure < 5;

		public override bool CanShoot(Player player) => player.altFunctionUse != 2;

		public override bool? UseItem(Player player) {
			if (player.altFunctionUse == 2 && player.ItemAnimationJustStarted) {
				Wave7Player w = player.GetModPlayer<Wave7Player>();
				w.pressure++;
				SoundEngine.PlaySound(SoundID.Item34 with { Pitch = -0.6f + w.pressure * 0.15f, Volume = 0.5f }, player.Center);
				CombatText.NewText(player.Hitbox, new Color(255, 170, 80), w.pressure.ToString(), false, true);
			}
			return null;
		}

		public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback) {
			Wave7Player w = player.GetModPlayer<Wave7Player>();
			Projectile.NewProjectile(source, position, velocity, type, (int)(damage * (1f + 0.3f * w.pressure)), knockback, player.whoAmI, w.pressure);
			w.pressure = 0;
			return false;
		}

		public override Vector2? HoldoutOffset() => new Vector2(-6f, 0f);

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<EmberBronze>(12).AddTile(TileID.Anvils).Register();
		}
	}

	/// <summary>Bellows Cannon slug. ai[0] = pumps; 3+ bursts into flame on death.</summary>
	public class EmberSlug : ModProjectile
	{
		public override string Texture => "NotOriginal/Content/Projectiles/HOrb";

		public override void SetDefaults() {
			Projectile.width = 14;
			Projectile.height = 14;
			Projectile.friendly = true;
			Projectile.DamageType = DamageClass.Ranged;
			Projectile.timeLeft = 120;
		}

		public override void AI() {
			Projectile.velocity.Y = Math.Min(Projectile.velocity.Y + 0.1f, 12f);
			Projectile.scale = 0.8f + Projectile.ai[0] * 0.12f;
			Dust.NewDustPerfect(Projectile.Center, DustID.Torch, -Projectile.velocity * 0.2f, 100, default, 1f + Projectile.ai[0] * 0.15f).noGravity = true;
		}

		public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone) => target.AddBuff(BuffID.OnFire, 180);

		public override void OnKill(int timeLeft) {
			if (Projectile.ai[0] >= 3 && Projectile.owner == Main.myPlayer) {
				W5.Burst(Projectile.GetSource_FromThis(), Projectile.Center, 50f + Projectile.ai[0] * 10f, Projectile.damage / 2, 4f, Projectile.owner, W5Style.Fire, DamageClass.Ranged);
			}
		}

		public override bool PreDraw(ref Color lightColor) {
			R2.Glow(Projectile, new Color(255, 150, 60));
			return false;
		}
	}
}
