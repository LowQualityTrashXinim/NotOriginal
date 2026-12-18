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
	/// <summary>Bow. Wooden arrows become fire arrows; any arrow hitting a floor leaves a magma pool (cap 4).</summary>
	public class MagmaRepeater : W5Gun, IAmmoHooks
	{
		public override void SetDefaults() => Gun(30, 22, AmmoID.Arrow, 9f, ItemRarityID.Orange, Item.sellPrice(gold: 1, silver: 50), SoundID.Item5, 22, 44);

		public override void ModifyShootStats(Player player, ref Vector2 position, ref Vector2 velocity, ref int type, ref int damage, ref float knockback) {
			if (type == ProjectileID.WoodenArrowFriendly) {
				type = ProjectileID.FireArrow;
			}
		}

		public bool AmmoTileCollide(Projectile p, Vector2 oldVelocity) {
			if (p.owner == Main.myPlayer && WorldHelper.TryFindGround(p.Center.X, p.Center.Y - 8f, out float gy) && Math.Abs(gy - p.Center.Y) < 40f) {
				int type = ModContent.ProjectileType<MagmaPool>();
				R2.Cap(p.owner, type, 4);
				Projectile.NewProjectile(p.GetSource_FromThis(), new Vector2(p.Center.X, gy - 6f), Vector2.Zero, type, p.damage / 3, 0f, p.owner);
			}
			return true;
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient(ItemID.HellstoneBar, 15).AddTile(TileID.Anvils).Register();
		}
	}

	public class MagmaPool : ModProjectile
	{
		public override string Texture => "NotOriginal/Content/Items/Weapons/Ranged/SapPuddle";

		public override void SetDefaults() {
			Projectile.width = 60;
			Projectile.height = 12;
			Projectile.friendly = true;
			Projectile.DamageType = DamageClass.Ranged;
			Projectile.penetrate = -1;
			Projectile.timeLeft = 120;
			Projectile.tileCollide = false;
			Projectile.usesLocalNPCImmunity = true;
			Projectile.localNPCHitCooldown = 20;
		}

		public override void AI() {
			Projectile.Opacity = Math.Min(1f, Projectile.timeLeft / 20f);
			if (Main.rand.NextBool(4)) {
				Dust.NewDustDirect(Projectile.position, Projectile.width, 4, DustID.Torch, 0, -2f, 100, default, 1.1f).noGravity = true;
			}
			Lighting.AddLight(Projectile.Center, 0.6f, 0.25f, 0f);
		}

		public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone) => target.AddBuff(BuffID.OnFire3, 120);

		public override Color? GetAlpha(Color lightColor) => new Color(255, 120, 40, 160) * Projectile.Opacity;
	}
}
