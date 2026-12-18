using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Common.Players;
using NotOriginal.Common.Templates;
using NotOriginal.Content.Buffs;
using NotOriginal.Content.Items.Materials;

namespace NotOriginal.Content.Items.Weapons.Melee
{
	/// <summary>Kills ink the blade; the next 3 swings send out ink waves.</summary>
	public class Palimpsest : W5Sword
	{
		public override void SetDefaults() {
			Sword(88, 20, 5f, ItemRarityID.Lime, Item.sellPrice(gold: 7), 50);
			Item.shoot = ModContent.ProjectileType<InkWave>();
			Item.shootSpeed = 11f;
		}

		public override void OnHitNPC(Player player, NPC target, NPC.HitInfo hit, int damageDone) {
			if (target.life <= 0) {
				player.GetModPlayer<Wave5Player>().inkSwings = 3;
			}
		}

		public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback) {
			Wave5Player w5 = player.GetModPlayer<Wave5Player>();
			if (w5.inkSwings <= 0) {
				return false;
			}
			w5.inkSwings--;
			Projectile.NewProjectile(source, position, velocity, type, (int)(damage * 0.8f), knockback, player.whoAmI);
			return false;
		}

		public override void MeleeEffects(Player player, Rectangle hitbox) {
			if (player.GetModPlayer<Wave5Player>().inkSwings > 0 && Main.rand.NextBool(2)) {
				Dust.NewDustDirect(hitbox.TopLeft(), hitbox.Width, hitbox.Height, DustID.Shadowflame).noGravity = true;
			}
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<ArchiveFragment>(10).AddIngredient(ItemID.ChlorophyteBar, 8).AddTile(TileID.MythrilAnvil).Register();
		}
	}

	/// <summary>Palimpsest ink wave.</summary>
	public class InkWave : ModProjectile
	{
		public override void SetDefaults() {
			Projectile.width = 36;
			Projectile.height = 36;
			Projectile.friendly = true;
			Projectile.DamageType = DamageClass.Melee;
			Projectile.penetrate = 3;
			Projectile.timeLeft = 50;
			Projectile.usesLocalNPCImmunity = true;
			Projectile.localNPCHitCooldown = -1;
		}

		public override void AI() {
			Projectile.rotation = Projectile.velocity.ToRotation();
			Projectile.Opacity = Math.Min(1f, Projectile.timeLeft / 12f);
			if (Main.rand.NextBool(2)) {
				Dust.NewDustDirect(Projectile.position, Projectile.width, Projectile.height, DustID.Shadowflame, 0, 0, 100, default, 1.1f).noGravity = true;
			}
		}

		public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone) => target.AddBuff(ModContent.BuffType<Inked>(), 120);

		public override Color? GetAlpha(Color lightColor) => Color.Lerp(lightColor, Color.White, 0.3f) * Projectile.Opacity;
	}

	/// <summary>Palimpsest's Terra Blade style slash (see <see cref="SwordSlash"/>).</summary>
	public class PalimpsestSlash : SwordSlash
	{
		public override int Sword => ModContent.ItemType<Palimpsest>();

		protected override Color BackColor => new Color(60, 40, 30);
		protected override Color MiddleColor => new Color(200, 170, 120);
		protected override Color FrontColor => new Color(255, 245, 210);
	}
}
