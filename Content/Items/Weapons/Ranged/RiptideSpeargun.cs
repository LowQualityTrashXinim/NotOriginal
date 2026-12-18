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
	/// <summary>One tethered harpoon. Right-click reels: non-bosses are dragged in and hit for 200%; bosses pull you to them.</summary>
	public class RiptideSpeargun : ModItem
	{
		public override void SetDefaults() {
			Item.width = 52;
			Item.height = 22;
			Item.damage = 44;
			Item.DamageType = DamageClass.Ranged;
			Item.useTime = 26;
			Item.useAnimation = 26;
			Item.useStyle = ItemUseStyleID.Shoot;
			Item.noMelee = true;
			Item.knockBack = 4f;
			Item.UseSound = SoundID.Item10;
			Item.shoot = ModContent.ProjectileType<TetherHarpoon>();
			Item.shootSpeed = 16f;
			Item.rare = ItemRarityID.Pink;
			Item.value = Item.sellPrice(gold: 4);
		}

		public override bool AltFunctionUse(Player player) => true;

		public override bool CanUseItem(Player player) {
			int type = ModContent.ProjectileType<TetherHarpoon>();
			if (player.altFunctionUse == 2) {
				foreach (Projectile p in Main.ActiveProjectiles) {
					if (p.owner == player.whoAmI && p.type == type && p.ai[0] == 1f) {
						p.ai[0] = 2f;
						p.netUpdate = true;
						SoundEngine.PlaySound(SoundID.Item52, player.Center);
					}
				}
				return false;
			}
			return player.ownedProjectileCounts[type] < 1;
		}

		public override Vector2? HoldoutOffset() => new Vector2(-6f, 0f);

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<SirenScale>(12).AddTile(TileID.MythrilAnvil).Register();
		}
	}

	/// <summary>Riptide harpoon. ai[0]: 0 flying, 1 stuck (ai[1] = NPC), 2 reeling, 3 retracting.</summary>
	public class TetherHarpoon : ModProjectile
	{
		public override void SetDefaults() {
			Projectile.width = 14;
			Projectile.height = 14;
			Projectile.friendly = true;
			Projectile.DamageType = DamageClass.Ranged;
			Projectile.penetrate = -1;
			Projectile.timeLeft = 900;
			Projectile.usesLocalNPCImmunity = true;
			Projectile.localNPCHitCooldown = -1;
		}

		private NPC Target => Main.npc[(int)Projectile.ai[1]];

		public override void AI() {
			Player owner = Main.player[Projectile.owner];
			if (owner.dead || owner.HeldItem.type != ModContent.ItemType<RiptideSpeargun>() || Projectile.Distance(owner.Center) > 1400f) {
				Projectile.Kill();
				return;
			}
			switch ((int)Projectile.ai[0]) {
				case 0:
					Projectile.rotation = Projectile.velocity.ToRotation();
					if (Projectile.localAI[0]++ > 40) {
						Projectile.ai[0] = 3f;
					}
					break;
				case 1:
					if (!Target.active) {
						Projectile.ai[0] = 3f;
						break;
					}
					Projectile.Center = Target.Center;
					Projectile.velocity = Vector2.Zero;
					break;
				case 2: {
					if (!Target.active) {
						Projectile.ai[0] = 3f;
						break;
					}
					Vector2 to = owner.Center - Target.Center;
					bool heavy = Target.boss || Target.knockBackResist < 0.2f;
					if (heavy) {
						owner.velocity = (-to).SafeNormalize(Vector2.Zero) * 15f;
						owner.fallStart = (int)(owner.position.Y / 16f);
					}
					else {
						Target.velocity = to.SafeNormalize(Vector2.Zero) * 14f;
						Target.netUpdate = true;
					}
					Projectile.Center = Target.Center;
					if (to.Length() < 70f) {
						if (!heavy && Projectile.owner == Main.myPlayer) {
							owner.ApplyDamageToNPC(Target, Projectile.damage * 2, 6f, owner.direction, false, DamageClass.Ranged);
						}
						Projectile.Kill();
					}
					break;
				}
				default: {
					Projectile.tileCollide = false;
					Vector2 to = owner.Center - Projectile.Center;
					if (to.Length() < 30f) {
						Projectile.Kill();
					}
					Projectile.velocity = to.SafeNormalize(Vector2.Zero) * 20f;
					Projectile.rotation = (-to).ToRotation();
					break;
				}
			}
		}

		public override bool? CanDamage() => Projectile.ai[0] == 0f ? null : false;

		public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone) {
			Projectile.ai[0] = 1f;
			Projectile.ai[1] = target.whoAmI;
			Projectile.tileCollide = false;
			Projectile.timeLeft = 600;
			Projectile.netUpdate = true;
		}

		public override bool OnTileCollide(Vector2 oldVelocity) {
			Projectile.ai[0] = 3f;
			return false;
		}

		public override bool PreDraw(ref Color lightColor) {
			W5.DrawLine(Main.player[Projectile.owner].Center, Projectile.Center, new Color(120, 200, 220) * 0.8f, 2f);
			return true;
		}
	}
}
