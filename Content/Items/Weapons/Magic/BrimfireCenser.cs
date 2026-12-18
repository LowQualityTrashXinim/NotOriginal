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
	/// <summary>Lingering fire clouds (cap 6). Each deals +50% per other cloud within 60 px.</summary>
	public class BrimfireCenser : SimpleMagicWeapon
	{
		public override void SetDefaults() => Defaults(28, 9, 26, ModContent.ProjectileType<BrimfireCloud>(), 6f, ItemRarityID.Orange, Item.sellPrice(gold: 1, silver: 60), SoundID.Item45);

		public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback) {
			R2.Cap(player.whoAmI, type, 6);
			return true;
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient(ItemID.HellstoneBar, 15).AddTile(TileID.Anvils).Register();
		}
	}

	public class BrimfireCloud : ModProjectile
	{
		public override string Texture => "NotOriginal/Content/NPCs/Gloomcap/SporeCloud";

		public override void SetDefaults() {
			Projectile.width = 50;
			Projectile.height = 50;
			Projectile.friendly = true;
			Projectile.DamageType = DamageClass.Magic;
			Projectile.penetrate = -1;
			Projectile.timeLeft = 180;
			Projectile.tileCollide = false;
			Projectile.usesLocalNPCImmunity = true;
			Projectile.localNPCHitCooldown = 20;
		}

		private int Neighbours {
			get {
				int n = 0;
				foreach (Projectile p in Main.ActiveProjectiles) {
					if (p.whoAmI != Projectile.whoAmI && p.type == Type && p.owner == Projectile.owner && p.Distance(Projectile.Center) < 60f) {
						n++;
					}
				}
				return n;
			}
		}

		public override void AI() {
			Projectile.velocity *= 0.92f;
			Projectile.Opacity = Math.Min(1f, Projectile.timeLeft / 30f) * 0.8f;
			Projectile.rotation += 0.02f;
			int n = Neighbours;
			if (Main.rand.Next(4) < 1 + n) {
				Dust.NewDustDirect(Projectile.position, Projectile.width, Projectile.height, n > 0 ? DustID.SolarFlare : DustID.Torch, 0, -1f, 100, default, 1.1f).noGravity = true;
			}
			Lighting.AddLight(Projectile.Center, 0.5f + n * 0.1f, 0.2f, 0f);
		}

		public override void ModifyHitNPC(NPC target, ref NPC.HitModifiers modifiers) => modifiers.SourceDamage *= 1f + 0.5f * Neighbours;

		public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone) => target.AddBuff(BuffID.OnFire, 120);

		public override Color? GetAlpha(Color lightColor) => new Color(255, 120, 50, 80) * Projectile.Opacity;
	}
}
