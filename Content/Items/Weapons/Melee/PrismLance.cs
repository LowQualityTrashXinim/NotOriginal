using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Common.Players;
using NotOriginal.Common.Utilities;
using NotOriginal.Content.Items.Materials;
using NotOriginal.Content.Projectiles;

namespace NotOriginal.Content.Items.Weapons.Melee
{
	public class PrismLance : ModItem
	{
		public override void SetStaticDefaults() {
			ItemID.Sets.SkipsInitialUseSound[Type] = true;
			ItemID.Sets.Spears[Type] = true;
		}

		public override void SetDefaults() {
			Item.width = 48;
			Item.height = 48;
			Item.rare = ItemRarityID.LightRed;
			Item.value = Item.sellPrice(gold: 3);
			Item.useStyle = ItemUseStyleID.Shoot;
			Item.useAnimation = 20;
			Item.useTime = 22;
			Item.UseSound = SoundID.Item1;
			Item.autoReuse = true;
			Item.damage = 44;
			Item.knockBack = 5f;
			Item.noUseGraphic = true;
			Item.DamageType = DamageClass.Melee;
			Item.noMelee = true;
			Item.shootSpeed = 4f;
			Item.shoot = ModContent.ProjectileType<PrismLanceProjectile>();
		}

		public override bool CanUseItem(Player player) => player.ownedProjectileCounts[Item.shoot] < 1;

		/// <summary>Every fourth thrust also fires a long prism ray along the thrust.</summary>
		public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback) {
			Wave6WeaponPlayer w = player.GetModPlayer<Wave6WeaponPlayer>();
			if (++w.lanceThrusts % 4 == 0) {
				Vector2 dir = velocity.SafeNormalize(Vector2.UnitX);
				W5.Beam(source, player.Center + dir * 40f, player.Center + dir * 520f, damage, player.whoAmI, W5Style.Light, DamageClass.Melee, 16);
				SoundEngine.PlaySound(SoundID.Item72 with { Volume = 0.6f }, player.Center);
			}
			return true;
		}

		public override bool? UseItem(Player player) {
			if (!Main.dedServ && Item.UseSound.HasValue) {
				SoundEngine.PlaySound(Item.UseSound.Value, player.Center);
			}
			return null;
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<PrismShard>(14).AddTile(TileID.Anvils).Register();
		}
	}

	/// <summary>Prism Lance thrust. Hits split into three coloured bolts.</summary>
	public class PrismLanceProjectile : ModProjectile
	{
		public override void SetDefaults() {
			Projectile.CloneDefaults(ProjectileID.Spear);
		}

		public override bool PreAI() {
			Player player = Main.player[Projectile.owner];
			int duration = player.itemAnimationMax;
			player.heldProj = Projectile.whoAmI;
			if (Projectile.timeLeft > duration) {
				Projectile.timeLeft = duration;
			}
			Projectile.velocity = Vector2.Normalize(Projectile.velocity);
			float half = duration * 0.5f;
			float progress = Projectile.timeLeft < half ? Projectile.timeLeft / half : (duration - Projectile.timeLeft) / half;
			Projectile.Center = player.MountedCenter + Vector2.SmoothStep(Projectile.velocity * 28f, Projectile.velocity * 110f, progress);
			Projectile.rotation = Projectile.velocity.ToRotation() + (Projectile.spriteDirection == -1 ? MathHelper.ToRadians(45f) : MathHelper.ToRadians(135f));
			Lighting.AddLight(Projectile.Center, Main.hslToRgb(Main.GlobalTimeWrappedHourly % 1f, 0.7f, 0.6f).ToVector3() * 0.5f);
			return false;
		}

		public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone) {
			if (Projectile.owner != Main.myPlayer) {
				return;
			}
			for (int i = -1; i <= 1; i++) {
				Projectile p = Projectile.NewProjectileDirect(Projectile.GetSource_FromThis(), target.Center, Projectile.velocity.RotatedBy(i * 0.35f) * 11f,
					ModContent.ProjectileType<FriendlyPrismBolt>(), (int)(Projectile.damage * 0.35f), 1f, Projectile.owner, 0f, i + 1);
				p.DamageType = DamageClass.Melee;
			}
		}
	}
}
