using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Common.Players;
using NotOriginal.Common.Templates;
using NotOriginal.Content.Items.Materials;

namespace NotOriginal.Content.Items.Weapons.Melee
{
	/// <summary>Hits heat the blade; at 6 heat the next swing hurls a molten arc.</summary>
	public class Forgebrand : W5Sword
	{
		public override void SetDefaults() {
			Sword(30, 24, 5f, ItemRarityID.Orange, Item.sellPrice(gold: 2), 46);
			Item.shoot = ModContent.ProjectileType<MoltenArc>();
			Item.shootSpeed = 9f;
		}

		public override void OnHitNPC(Player player, NPC target, NPC.HitInfo hit, int damageDone) {
			Wave5Player w5 = player.GetModPlayer<Wave5Player>();
			w5.forgeHeat = Math.Min(6, w5.forgeHeat + 1);
			target.AddBuff(BuffID.OnFire, 120);
		}

		public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback) {
			Wave5Player w5 = player.GetModPlayer<Wave5Player>();
			if (w5.forgeHeat < 6) {
				return false;
			}
			w5.forgeHeat = 0;
			Projectile.NewProjectile(source, position, velocity, type, (int)(damage * 1.5f), knockback, player.whoAmI);
			SoundEngine.PlaySound(SoundID.Item45, player.Center);
			return false;
		}

		public override void MeleeEffects(Player player, Rectangle hitbox) {
			int heat = player.GetModPlayer<Wave5Player>().forgeHeat;
			if (Main.rand.Next(8) < heat) {
				Dust.NewDustDirect(hitbox.TopLeft(), hitbox.Width, hitbox.Height, DustID.Torch, 0, 0, 100, default, 1.3f).noGravity = true;
			}
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<EmberBronze>(12).AddIngredient(ItemID.HellstoneBar, 5).AddTile(TileID.Anvils).Register();
		}
	}

	/// <summary>Forgebrand's molten arc.</summary>
	public class MoltenArc : ModProjectile
	{
		public override void SetDefaults() {
			Projectile.width = 40;
			Projectile.height = 40;
			Projectile.friendly = true;
			Projectile.DamageType = DamageClass.Melee;
			Projectile.penetrate = 5;
			Projectile.timeLeft = 40;
			Projectile.tileCollide = false;
			Projectile.usesLocalNPCImmunity = true;
			Projectile.localNPCHitCooldown = -1;
		}

		public override void AI() {
			Projectile.velocity *= 0.96f;
			Projectile.rotation = Projectile.velocity.ToRotation();
			Projectile.Opacity = Math.Min(1f, Projectile.timeLeft / 15f);
			Lighting.AddLight(Projectile.Center, 1f, 0.5f, 0.1f);
			if (Main.rand.NextBool(2)) {
				Dust.NewDustDirect(Projectile.position, Projectile.width, Projectile.height, DustID.Torch, 0, 0, 100, default, 1.4f).noGravity = true;
			}
		}

		public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone) => target.AddBuff(BuffID.OnFire3, 240);

		public override Color? GetAlpha(Color lightColor) => new Color(255, 220, 160, 120) * Projectile.Opacity;
	}

	/// <summary>Forgebrand's Terra Blade style slash (see <see cref="SwordSlash"/>).</summary>
	public class ForgebrandSlash : SwordSlash
	{
		public override int Sword => ModContent.ItemType<Forgebrand>();

		protected override Color BackColor => new Color(150, 50, 10);
		protected override Color MiddleColor => new Color(255, 130, 40);
		protected override Color FrontColor => new Color(255, 210, 140);
		protected override float ScaleAdder => 0.85f;
		protected override float ScaleMulti => 0.4f;
		protected override int MaxHits => 3;
	}
}
