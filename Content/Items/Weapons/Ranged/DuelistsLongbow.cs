using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Common.Players;
using NotOriginal.Common.Templates;
using NotOriginal.Common.Utilities;
using NotOriginal.Content.Items.Materials;

namespace NotOriginal.Content.Items.Weapons.Ranged
{
	/// <summary>Stand still to focus. A focused shot fires a piercing duel arrow that always crits.</summary>
	public class DuelistsLongbow : W5Gun
	{
		public override void SetDefaults() => Gun(44, 22, AmmoID.Arrow, 11f, ItemRarityID.LightRed, Item.sellPrice(gold: 3), SoundID.Item5, 24, 52);

		public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback) {
			Wave6WeaponPlayer w = player.GetModPlayer<Wave6WeaponPlayer>();
			if (w.duelFocus < Wave6WeaponPlayer.DuelFocusTime) {
				return true;
			}
			w.duelFocus = 0;
			Projectile.NewProjectile(source, position, velocity * 1.3f, ModContent.ProjectileType<DuelArrow>(), damage * 2, knockback * 2f, player.whoAmI);
			SoundEngine.PlaySound(SoundID.Item102, position);
			return false;
		}

		public override void HoldItem(Player player) {
			Wave6WeaponPlayer w = player.GetModPlayer<Wave6WeaponPlayer>();
			if (w.duelFocus >= Wave6WeaponPlayer.DuelFocusTime && Main.rand.NextBool(3)) {
				Dust.NewDustPerfect(player.Center + Main.rand.NextVector2CircularEdge(24f, 24f), DustID.Silver, Vector2.Zero, 100, default, 1f).noGravity = true;
			}
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<ValorShard>(12).AddTile(TileID.MythrilAnvil).Register();
		}
	}

	/// <summary>Duelist's Longbow focused shot: always crits, pierces, and leaves a steel glint on whatever it passes.</summary>
	public class DuelArrow : ModProjectile
	{
		public override void SetStaticDefaults() {
			ProjectileID.Sets.TrailCacheLength[Type] = 10;
			ProjectileID.Sets.TrailingMode[Type] = 2;
		}

		public override void SetDefaults() {
			Projectile.width = 10;
			Projectile.height = 10;
			Projectile.friendly = true;
			Projectile.DamageType = DamageClass.Ranged;
			Projectile.penetrate = 5;
			Projectile.timeLeft = 120;
			Projectile.extraUpdates = 2;
			Projectile.usesLocalNPCImmunity = true;
			Projectile.localNPCHitCooldown = -1;
		}

		public override void AI() => Projectile.rotation = Projectile.velocity.ToRotation() + MathHelper.PiOver2;

		public override void ModifyHitNPC(NPC target, ref NPC.HitModifiers modifiers) => modifiers.SetCrit();

		public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone) {
			for (int i = 0; i < 8; i++) {
				Dust.NewDustPerfect(target.Center, DustID.Silver, Main.rand.NextVector2Circular(4f, 4f), 100, default, 1.2f).noGravity = true;
			}
		}

		public override bool PreDraw(ref Color lightColor) {
			DrawHelper.DrawTrailAndSelf(Projectile, new Color(230, 235, 255, 200), 0.5f, 0.06f);
			return false;
		}
	}
}
