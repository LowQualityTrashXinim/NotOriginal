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
	/// <summary>Hits sometimes knock off a slime glob that bounces toward the nearest other enemy; kills always drop two.</summary>
	public class Slimesplitter : W5Sword
	{
		public override void SetDefaults() => Sword(22, 22, 4.5f, ItemRarityID.Blue, Item.sellPrice(silver: 60), 42);

		public override void OnHitNPC(Player player, NPC target, NPC.HitInfo hit, int damageDone) {
			int n = target.life <= 0 ? 2 : Main.rand.NextBool() ? 1 : 0;
			for (int i = 0; i < n; i++) {
				Vector2 v = new Vector2(Main.rand.NextFloat(-3f, 3f), Main.rand.NextFloat(-7f, -5f));
				Projectile.NewProjectile(player.GetSource_ItemUse(Item), target.Center, v, ModContent.ProjectileType<SlimeGlob>(), player.GetWeaponDamage(Item) / 2, 2f, player.whoAmI, target.whoAmI);
			}
		}

		public override void MeleeEffects(Player player, Rectangle hitbox) {
			if (Main.rand.NextBool(4)) {
				Dust.NewDustDirect(hitbox.TopLeft(), hitbox.Width, hitbox.Height, DustID.t_Slime, 0, 0, 150, new Color(80, 160, 255), 1f).noGravity = true;
			}
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<CrownedGel>(6).AddIngredient(ItemID.Gel, 40).AddIngredient(ItemID.SilverBar, 8).AddTile(TileID.Anvils).Register();
			CreateRecipe().AddIngredient<CrownedGel>(6).AddIngredient(ItemID.Gel, 40).AddIngredient(ItemID.TungstenBar, 8).AddTile(TileID.Anvils).Register();
		}
	}

	/// <summary>Slimesplitter: a bouncing glob. Each bounce hops toward the nearest enemy other than the one it came from (ai[0]).</summary>
	public class SlimeGlob : ModProjectile
	{
		public override void SetDefaults() {
			Projectile.width = 14;
			Projectile.height = 12;
			Projectile.friendly = true;
			Projectile.DamageType = DamageClass.Melee;
			Projectile.penetrate = 2;
			Projectile.timeLeft = 200;
			Projectile.usesLocalNPCImmunity = true;
			Projectile.localNPCHitCooldown = 20;
		}

		public override void AI() {
			Projectile.velocity.Y = Math.Min(Projectile.velocity.Y + 0.3f, 12f);
			Projectile.spriteDirection = Projectile.velocity.X >= 0 ? 1 : -1;
		}

		public override bool OnTileCollide(Vector2 oldVelocity) {
			if (Projectile.velocity.X != oldVelocity.X) {
				Projectile.velocity.X = -oldVelocity.X;
			}
			if (Projectile.velocity.Y != oldVelocity.Y && oldVelocity.Y > 0f) {
				NPC t = W5.ClosestExcept(Projectile.Center, 360f, (int)Projectile.ai[0]);
				float dx = t != null ? Math.Clamp((t.Center.X - Projectile.Center.X) / 30f, -6f, 6f) : Projectile.velocity.X;
				Projectile.velocity = new Vector2(dx, -7f);
				Projectile.netUpdate = true;
			}
			return false;
		}

		public override void OnKill(int timeLeft) {
			for (int i = 0; i < 8; i++) {
				Dust.NewDustDirect(Projectile.position, Projectile.width, Projectile.height, DustID.t_Slime, 0, 0, 150, new Color(80, 160, 255), 1f);
			}
		}
	}
}
