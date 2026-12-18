using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Common.Templates;
using NotOriginal.Content.Items.Materials;

namespace NotOriginal.Content.Items.Weapons.Magic
{
	public class DuneTome : SimpleMagicWeapon
	{
		public override void SetDefaults() {
			Defaults(15, 14, 30, ModContent.ProjectileType<SandTornado>(), 1f, ItemRarityID.Green, Item.sellPrice(gold: 1), SoundID.Item34);
			Item.width = 28;
			Item.height = 30;
		}

		public override bool CanUseItem(Player player) => player.ownedProjectileCounts[Item.shoot] < 2;

		public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback) {
			Vector2 target = Main.MouseWorld;
			Vector2 offset = target - player.Center;
			if (offset.Length() > 480f) {
				target = player.Center + offset.SafeNormalize(Vector2.UnitX) * 480f;
			}
			Projectile.NewProjectile(source, target, Vector2.Zero, type, damage, knockback, player.whoAmI);
			return false;
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<MirageSilk>(12).AddIngredient(ItemID.Book).AddTile(TileID.Bookcases).Register();
		}
	}

	/// <summary>Dune Tome tornado: pulls non-boss enemies in (on the server, so it syncs) and grinds them.</summary>
	public class SandTornado : ModProjectile
	{
		public override void SetStaticDefaults() {
			Main.projFrames[Type] = 3;
		}

		public override void SetDefaults() {
			Projectile.width = 50;
			Projectile.height = 80;
			Projectile.friendly = true;
			Projectile.DamageType = DamageClass.Magic;
			Projectile.penetrate = -1;
			Projectile.tileCollide = false;
			Projectile.timeLeft = 150;
			Projectile.usesLocalNPCImmunity = true;
			Projectile.localNPCHitCooldown = 15;
		}

		public override void AI() {
			Projectile.velocity = Vector2.Zero;
			// Growth: ai[0] = distinct enemies ground so far (synced); the tornado widens and pulls harder.
			float grow = 1f + Math.Min(6f, Projectile.ai[0]) * 0.1f;
			if (Math.Abs(Projectile.scale - grow) > 0.01f) {
				Vector2 bottom = Projectile.Bottom;
				Projectile.scale = grow;
				Projectile.width = (int)(50 * grow);
				Projectile.height = (int)(80 * grow);
				Projectile.Bottom = bottom;
			}
			if (Main.netMode != NetmodeID.MultiplayerClient) {
				foreach (NPC npc in Main.ActiveNPCs) {
					if (npc.boss || npc.friendly || npc.knockBackResist == 0f) {
						continue;
					}
					Vector2 to = Projectile.Center - npc.Center;
					if (to.Length() < 240f * Projectile.scale && to.Length() > 10f) {
						npc.velocity += to.SafeNormalize(Vector2.Zero) * 0.35f;
						npc.netUpdate = true;
					}
				}
			}
			if (++Projectile.frameCounter >= 4) {
				Projectile.frameCounter = 0;
				Projectile.frame = (Projectile.frame + 1) % 3;
			}
			Projectile.Opacity = Projectile.timeLeft < 20 ? Projectile.timeLeft / 20f : 0.85f;
		}

		public override Color? GetAlpha(Color lightColor) => Color.Lerp(lightColor, new Color(240, 220, 160), 0.4f) * Projectile.Opacity;

		private readonly System.Collections.Generic.HashSet<int> ground = new();

		public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone) {
			if (Projectile.owner == Main.myPlayer && ground.Add(target.whoAmI) && Projectile.ai[0] < 6) {
				Projectile.ai[0]++;
				Projectile.damage = (int)(Projectile.damage * 1.08f);
				Projectile.netUpdate = true;
			}
		}
	}
}
