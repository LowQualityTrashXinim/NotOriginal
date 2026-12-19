using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Common.Templates;
using NotOriginal.Common.Utilities;
using NotOriginal.Content.Items.Materials;

namespace NotOriginal.Content.Items.Weapons.Ranged
{
	public class LeviathanHarpoon : W5Gun
	{
		public override void SetDefaults() {
			Gun(78, 30, AmmoID.None, 16f, ItemRarityID.Yellow, Item.sellPrice(gold: 3), SoundID.Item10, 52, 22);
			Item.useAmmo = AmmoID.None;
			Item.shoot = ModContent.ProjectileType<LeviathanHarpoonProj>();
			Item.autoReuse = false;
		}

		public override bool CanUseItem(Player player) => player.ownedProjectileCounts[Item.shoot] < 1;

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<TempestFin>(6).AddIngredient<SirenScale>(14).AddIngredient(ItemID.Chain, 10).AddTile(TileID.MythrilAnvil).Register();
		}
	}

	/// <summary>
	/// Leviathan Harpoon. ai[0] = stuck NPC + 1, ai[1] = mode (0 flying, 1 stuck, 2 ripping back).
	/// </summary>
	public class LeviathanHarpoonProj : ModProjectile
	{
		private int StuckNPC => (int)Projectile.ai[0] - 1;

		public override void SetDefaults() {
			Projectile.width = 14;
			Projectile.height = 14;
			Projectile.friendly = true;
			Projectile.DamageType = DamageClass.Ranged;
			Projectile.penetrate = -1;
			Projectile.timeLeft = 300;
			Projectile.usesLocalNPCImmunity = true;
			Projectile.localNPCHitCooldown = -1;
		}

		public override bool? CanHitNPC(NPC target) {
			if (Projectile.ai[1] == 1f) {
				return false;
			}
			if (Projectile.ai[1] == 2f) {
				return target.whoAmI == StuckNPC ? null : false;
			}
			return null;
		}

		public override void AI() {
			Player owner = Main.player[Projectile.owner];
			if (owner.dead || !owner.active || Vector2.Distance(owner.Center, Projectile.Center) > 1400f) {
				Projectile.Kill();
				return;
			}
			switch ((int)Projectile.ai[1]) {
				case 0:
					Projectile.rotation = Projectile.velocity.ToRotation();
					Projectile.velocity.Y += 0.08f;
					break;
				case 1: {
					Projectile.tileCollide = false;
					int i = StuckNPC;
					if (i < 0 || !Main.npc[i].active) {
						Projectile.ai[1] = 2f;
						break;
					}
					Projectile.Center = Main.npc[i].Center + Projectile.velocity;
					Projectile.localAI[0]++;
					if (Projectile.localAI[0] >= 60 && Projectile.owner == Main.myPlayer) {
						Projectile.ai[1] = 2f;
						Projectile.localNPCImmunity[i] = 0;
						Projectile.netUpdate = true;
					}
					break;
				}
				case 2: {
					Projectile.tileCollide = false;
					Vector2 to = owner.Center - Projectile.Center;
					if (to.Length() < 24f) {
						Projectile.Kill();
						return;
					}
					Projectile.Center += to.SafeNormalize(Vector2.Zero) * 22f;
					Projectile.rotation = (-to).ToRotation();
					break;
				}
			}
		}

		public override bool ShouldUpdatePosition() => Projectile.ai[1] == 0f;

		public override void ModifyHitNPC(NPC target, ref NPC.HitModifiers modifiers) {
			if (Projectile.ai[1] == 2f) {
				Player owner = Main.player[Projectile.owner];
				modifiers.HitDirectionOverride = owner.Center.X < target.Center.X ? -1 : 1;
				modifiers.Knockback.Base = 10f;
				modifiers.SourceDamage *= 1.25f;
			}
		}

		public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone) {
			if (Projectile.ai[1] == 0f) {
				Projectile.ai[0] = target.whoAmI + 1;
				Projectile.ai[1] = 1f;
				Projectile.velocity = Projectile.Center - target.Center; // remembered offset while stuck
				Projectile.netUpdate = true;
			}
		}

		public override bool OnTileCollide(Vector2 oldVelocity) {
			Projectile.ai[1] = 2f;
			Projectile.netUpdate = true;
			return false;
		}

		public override bool PreDraw(ref Color lightColor) {
			Player owner = Main.player[Projectile.owner];
			W5.DrawLine(owner.MountedCenter, Projectile.Center, Lighting.GetColor(Projectile.Center.ToTileCoordinates(), new Color(200, 190, 160)), 2f);
			Texture2D tex = TextureAssets.Projectile[Type].Value;
			Main.EntitySpriteDraw(tex, Projectile.Center - Main.screenPosition, null, lightColor, Projectile.rotation, tex.Size() / 2f, 1f, SpriteEffects.None, 0);
			return false;
		}
	}
}
