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
	/// <summary>Boomerang. Heat (ai[1]) rises per hit, +15% damage each; at 5 it erupts (fire burst) and returns.</summary>
	public class BrimstoneDisc : ModItem
	{
		public override void SetDefaults() {
			Item.width = 30;
			Item.height = 30;
			Item.damage = 30;
			Item.DamageType = DamageClass.Melee;
			Item.useStyle = ItemUseStyleID.Swing;
			Item.useTime = 18;
			Item.useAnimation = 18;
			Item.noMelee = true;
			Item.noUseGraphic = true;
			Item.knockBack = 5f;
			Item.UseSound = SoundID.Item1;
			Item.shoot = ModContent.ProjectileType<BrimstoneDiscProj>();
			Item.shootSpeed = 14f;
			Item.rare = ItemRarityID.Orange;
			Item.value = Item.sellPrice(gold: 1, silver: 60);
		}

		public override bool CanUseItem(Player player) => player.ownedProjectileCounts[Item.shoot] < 1;

		public override void AddRecipes() {
			CreateRecipe().AddIngredient(ItemID.HellstoneBar, 14).AddTile(TileID.Anvils).Register();
		}
	}

	public class BrimstoneDiscProj : ModProjectile
	{
		private int Heat => (int)Projectile.ai[1];

		public override void SetDefaults() {
			Projectile.width = 26;
			Projectile.height = 26;
			Projectile.friendly = true;
			Projectile.DamageType = DamageClass.Melee;
			Projectile.penetrate = -1;
			Projectile.timeLeft = 600;
			Projectile.usesLocalNPCImmunity = true;
			Projectile.localNPCHitCooldown = 12;
		}

		public override void AI() {
			Player owner = Main.player[Projectile.owner];
			Projectile.rotation += 0.4f * Math.Sign(Projectile.velocity.X == 0 ? 1 : Projectile.velocity.X);
			if (Projectile.ai[0] == 0f) {
				if (++Projectile.localAI[0] > 26) {
					Projectile.ai[0] = 1f;
					Projectile.netUpdate = true;
				}
			}
			else {
				Projectile.tileCollide = false;
				Vector2 to = owner.Center - Projectile.Center;
				if (to.Length() < 24f) {
					Projectile.Kill();
					return;
				}
				Projectile.velocity = Vector2.Lerp(Projectile.velocity, to.SafeNormalize(Vector2.Zero) * 17f, 0.12f);
			}
			if (Heat > 0 && Main.rand.Next(6) < Heat + 1) {
				Dust.NewDustDirect(Projectile.position, Projectile.width, Projectile.height, DustID.Torch, 0, 0, 100, default, 1f + Heat * 0.2f).noGravity = true;
			}
			Lighting.AddLight(Projectile.Center, new Vector3(0.2f + Heat * 0.15f, 0.1f + Heat * 0.05f, 0f));
		}

		public override void ModifyHitNPC(NPC target, ref NPC.HitModifiers modifiers) => modifiers.SourceDamage *= 1f + 0.15f * Heat;

		public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone) {
			target.AddBuff(BuffID.OnFire, 60 + Heat * 40);
			if (Heat >= 5) {
				return;
			}
			Projectile.ai[1]++;
			if (Heat >= 5) {
				SoundEngine.PlaySound(SoundID.Item74, Projectile.Center);
				if (Projectile.owner == Main.myPlayer) {
					W5.Burst(Projectile.GetSource_FromThis(), Projectile.Center, 80f, Projectile.damage * 2, 6f, Projectile.owner, W5Style.Fire, DamageClass.Melee, target.whoAmI);
				}
				Projectile.ai[0] = 1f;
			}
			Projectile.netUpdate = true;
		}

		public override bool OnTileCollide(Vector2 oldVelocity) {
			Projectile.ai[0] = 1f;
			Projectile.velocity = -oldVelocity;
			return false;
		}

		public override Color? GetAlpha(Color lightColor) => Color.Lerp(lightColor, new Color(255, 160, 80), Heat / 5f);
	}
}
