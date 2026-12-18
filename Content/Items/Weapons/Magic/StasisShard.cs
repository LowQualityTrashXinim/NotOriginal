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
using NotOriginal.Common.Templates;
using NotOriginal.Content.Buffs;
using NotOriginal.Content.Items.Materials;
using NotOriginal.Content.Projectiles;

namespace NotOriginal.Content.Items.Weapons.Magic
{
	public class StasisShard : SimpleMagicWeapon
	{
		public override void SetStaticDefaults() => Item.staff[Type] = true;

		public override void SetDefaults() => Defaults(50, 18, 30, ModContent.ProjectileType<StasisZone>(), 1f, ItemRarityID.Pink, Item.sellPrice(gold: 5), SoundID.Item28);

		public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback) {
			foreach (Projectile p in Main.ActiveProjectiles) {
				if (p.type == type && p.owner == player.whoAmI) {
					p.Kill();
				}
			}
			Vector2 spot = Main.MouseWorld;
			player.LimitPointToPlayerReachableArea(ref spot);
			Projectile.NewProjectile(source, spot, Vector2.Zero, type, damage / 2, knockback, player.whoAmI);
			return false;
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<RimeShard>(14).AddTile(TileID.MythrilAnvil).Register();
		}
	}

	/// <summary>Stasis Shard zone: chills non-boss enemies inside and pulses ice shards.</summary>
	public class StasisZone : ModProjectile
	{
		public const float Radius = 120f;

		public override void SetDefaults() {
			Projectile.width = 30;
			Projectile.height = 30;
			Projectile.friendly = false;
			Projectile.DamageType = DamageClass.Magic;
			Projectile.penetrate = -1;
			Projectile.tileCollide = false;
			Projectile.timeLeft = 180;
		}

		public override void AI() {
			Projectile.rotation += 0.03f;
			Projectile.Opacity = Math.Min(1f, Math.Min(Projectile.timeLeft, 180 - Projectile.timeLeft) / 15f);
			Lighting.AddLight(Projectile.Center, 0.3f, 0.5f, 0.8f);
			for (int i = 0; i < 2; i++) {
				Vector2 off = Main.rand.NextVector2CircularEdge(Radius, Radius);
				Dust.NewDustPerfect(Projectile.Center + off, DustID.IceTorch, -off * 0.01f, 100, default, 0.9f).noGravity = true;
			}
			if (Projectile.owner != Main.myPlayer) {
				return;
			}
			Projectile.ai[0]++;
			if (Projectile.ai[0] % 20 == 0) {
				foreach (NPC npc in Main.ActiveNPCs) {
					if (npc.CanBeChasedBy() && !npc.boss && Vector2.Distance(npc.Center, Projectile.Center) < Radius) {
						npc.AddBuff(ModContent.BuffType<Chilled>(), 60);
					}
				}
			}
			if (Projectile.ai[0] % 30 == 0) {
				for (int i = 0; i < 6; i++) {
					Vector2 v = (MathHelper.TwoPi * i / 6f + Projectile.ai[0] * 0.1f).ToRotationVector2() * 8f;
					Projectile p = Projectile.NewProjectileDirect(Projectile.GetSource_FromThis(), Projectile.Center, v, ModContent.ProjectileType<FriendlyIceShard>(),
						Projectile.damage, 1f, Projectile.owner);
					p.DamageType = DamageClass.Magic;
				}
				SoundEngine.PlaySound(SoundID.Item28 with { Volume = 0.4f }, Projectile.Center);
			}
		}

		public override Color? GetAlpha(Color lightColor) => new Color(220, 240, 255, 150) * Projectile.Opacity;
	}
}
