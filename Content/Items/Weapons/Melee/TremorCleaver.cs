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
	/// <summary>On hit (at most twice a second), two ripples run along the ground away from the target, following slopes and steps.</summary>
	public class TremorCleaver : W5Sword
	{
		public override void SetDefaults() => Sword(22, 28, 6.5f, ItemRarityID.Green, Item.sellPrice(silver: 80), 46);

		public override void OnHitNPC(Player player, NPC target, NPC.HitInfo hit, int damageDone) {
			Wave7Player w = player.GetModPlayer<Wave7Player>();
			if (w.quakeCooldown > 0 || !WorldHelper.TryFindGround(target.Center.X, target.Center.Y, out float gy)) {
				return;
			}
			w.quakeCooldown = 30;
			SoundEngine.PlaySound(SoundID.Item14 with { Volume = 0.5f, Pitch = -0.4f }, target.Center);
			for (int s = -1; s <= 1; s += 2) {
				Projectile.NewProjectile(player.GetSource_ItemUse(Item), new Vector2(target.Center.X, gy - 12f), new Vector2(7f * s, 0f),
					ModContent.ProjectileType<QuakeRipple>(), player.GetWeaponDamage(Item) * 2 / 3, 3f, player.whoAmI);
			}
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<Loamhide>(12).AddTile(TileID.Anvils).Register();
		}
	}

	/// <summary>Tremor Cleaver: a ripple that hugs the ground; dies at a wall taller than 3 tiles or a drop.</summary>
	public class QuakeRipple : ModProjectile
	{
		public override string Texture => "NotOriginal/Content/Projectiles/HOrb";

		public override void SetDefaults() {
			Projectile.width = 24;
			Projectile.height = 24;
			Projectile.friendly = true;
			Projectile.DamageType = DamageClass.Melee;
			Projectile.penetrate = -1;
			Projectile.timeLeft = 45;
			Projectile.tileCollide = false;
			Projectile.usesLocalNPCImmunity = true;
			Projectile.localNPCHitCooldown = -1;
		}

		public override void AI() {
			if (!WorldHelper.TryFindGround(Projectile.Center.X + Projectile.velocity.X, Projectile.Center.Y - 40f, out float gy)
				|| Math.Abs(gy - 12f - Projectile.Center.Y) > 48f) {
				Projectile.Kill();
				return;
			}
			Projectile.Center = new Vector2(Projectile.Center.X, gy - 12f);
			for (int i = 0; i < 3; i++) {
				Dust.NewDustDirect(new Vector2(Projectile.position.X, gy - 4f), Projectile.width, 4, DustID.Dirt, 0, -2.5f).noGravity = false;
			}
		}

		public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone) {
			if (!target.boss && target.knockBackResist > 0f) {
				target.velocity.Y = -7f * target.knockBackResist;
				target.netUpdate = true;
			}
		}

		public override bool PreDraw(ref Color lightColor) => false;
	}
}
