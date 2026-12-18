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
using NotOriginal.Content.Items.Materials;
using NotOriginal.Content.Projectiles;

namespace NotOriginal.Content.Items.Weapons.Melee
{
	/// <summary>Swings scatter spiralling petals; each petal hit adds bloom. At full bloom, the next swing releases a petal vortex.</summary>
	public class Petalstorm : W5Sword
	{
		public override void SetDefaults() {
			Sword(82, 20, 5f, ItemRarityID.Lime, Item.sellPrice(gold: 7), 50);
			Item.shoot = ModContent.ProjectileType<StormPetal>();
			Item.shootSpeed = 9f;
		}

		public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback) {
			Wave6WeaponPlayer w = player.GetModPlayer<Wave6WeaponPlayer>();
			if (w.petalBloom >= Wave6WeaponPlayer.BloomMax) {
				w.petalBloom = 0;
				Projectile.NewProjectile(source, position, velocity * 0.6f, ModContent.ProjectileType<PetalVortex>(), damage / 2, 0f, player.whoAmI);
				SoundEngine.PlaySound(SoundID.Item105, position);
				return false;
			}
			for (int i = 0; i < 5; i++) {
				Projectile.NewProjectile(source, position, velocity.RotatedBy((i - 2) * 0.25f), type, (int)(damage * 0.35f), 1f, player.whoAmI, i % 2 == 0 ? 1 : -1);
			}
			return false;
		}

		public override void HoldItem(Player player) {
			if (player.GetModPlayer<Wave6WeaponPlayer>().petalBloom >= Wave6WeaponPlayer.BloomMax && Main.rand.NextBool(3)) {
				Dust.NewDustDirect(player.position, player.width, player.height, DustID.PinkTorch, 0, -1f, 100, default, 1.2f).noGravity = true;
			}
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<BloomCore>(12).AddTile(TileID.MythrilAnvil).Register();
		}
	}

	/// <summary>Petalstorm's full-bloom finisher: a vortex of petals that drags enemies in and shreds them.</summary>
	public class PetalVortex : ModProjectile
	{
		public override void SetDefaults() {
			Projectile.width = 160;
			Projectile.height = 160;
			Projectile.friendly = true;
			Projectile.DamageType = DamageClass.Melee;
			Projectile.penetrate = -1;
			Projectile.tileCollide = false;
			Projectile.timeLeft = 150;
			Projectile.usesLocalNPCImmunity = true;
			Projectile.localNPCHitCooldown = 12;
		}

		public override void AI() {
			Projectile.velocity *= 0.94f;
			Projectile.rotation -= 0.15f;
			Projectile.Opacity = Math.Min(1f, Math.Min(Projectile.timeLeft, 150 - Projectile.timeLeft) / 15f);
			Lighting.AddLight(Projectile.Center, 0.8f, 0.3f, 0.6f);
			if (Main.netMode != NetmodeID.MultiplayerClient) {
				foreach (NPC npc in Main.ActiveNPCs) {
					if (npc.CanBeChasedBy() && !npc.boss && npc.knockBackResist > 0f && Vector2.Distance(npc.Center, Projectile.Center) < 260f) {
						npc.velocity = Vector2.Lerp(npc.velocity, (Projectile.Center - npc.Center).SafeNormalize(Vector2.Zero) * 5f, 0.08f * npc.knockBackResist);
					}
				}
			}
			for (int i = 0; i < 2; i++) {
				Vector2 off = Main.rand.NextVector2CircularEdge(80f, 80f);
				Dust.NewDustPerfect(Projectile.Center + off, DustID.PinkTorch, off.RotatedBy(MathHelper.PiOver2) * 0.06f - off * 0.03f, 100, default, 1.2f).noGravity = true;
			}
		}

		public override bool PreDraw(ref Color lightColor) {
			Texture2D tex = TextureAssets.Projectile[Type].Value;
			Vector2 pos = Projectile.Center - Main.screenPosition;
			Color c = new Color(255, 170, 215, 0) * Projectile.Opacity;
			Main.EntitySpriteDraw(tex, pos, null, c * 0.8f, Projectile.rotation, tex.Size() / 2f, 1f, SpriteEffects.None, 0);
			Main.EntitySpriteDraw(tex, pos, null, c * 0.5f, -Projectile.rotation * 1.4f, tex.Size() / 2f, 0.65f, SpriteEffects.None, 0);
			return false;
		}
	}

	/// <summary>Petalstorm's Terra Blade style slash (see <see cref="SwordSlash"/>).</summary>
	public class PetalstormSlash : SwordSlash
	{
		public override int Sword => ModContent.ItemType<Petalstorm>();

		protected override Color BackColor => new Color(150, 40, 90);
		protected override Color MiddleColor => new Color(250, 120, 180);
		protected override Color FrontColor => new Color(255, 210, 235);
	}
}
