using System;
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
	/// <summary>Arrows become glyphs; every fifth is a heavy full stop that explodes.</summary>
	public class Typesetter : W5Gun
	{
		public override void SetDefaults() => Gun(66, 10, AmmoID.Arrow, 11f, ItemRarityID.Lime, Item.sellPrice(gold: 7), SoundID.Item5, 48, 26);

		public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback) {
			Wave5Player w5 = player.GetModPlayer<Wave5Player>();
			w5.typeCount++;
			if (w5.typeCount % 5 == 0) {
				Projectile.NewProjectile(source, position, velocity * 0.8f, ModContent.ProjectileType<FullStop>(), (int)(damage * 2.5f), knockback * 2f, player.whoAmI);
				SoundEngine.PlaySound(SoundID.Item38 with { Volume = 0.6f }, position);
			}
			else {
				Projectile.NewProjectile(source, position, velocity, ModContent.ProjectileType<TypeGlyph>(), damage, knockback, player.whoAmI, w5.typeCount % 3);
			}
			return false;
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<ArchiveFragment>(12).AddIngredient(ItemID.ChlorophyteBar, 8).AddTile(TileID.MythrilAnvil).Register();
		}
	}

	/// <summary>Typesetter glyph. ai[0] picks one of three letters.</summary>
	public class TypeGlyph : ModProjectile
	{
		public override void SetStaticDefaults() {
			Main.projFrames[Type] = 3;
		}

		public override void SetDefaults() {
			Projectile.width = 12;
			Projectile.height = 12;
			Projectile.friendly = true;
			Projectile.DamageType = DamageClass.Ranged;
			Projectile.penetrate = 1;
			Projectile.timeLeft = 120;
			Projectile.extraUpdates = 1;
		}

		public override void AI() {
			Projectile.frame = (int)Projectile.ai[0] % 3;
			Projectile.rotation = Projectile.velocity.X * 0.02f;
		}

		public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone) {
			for (int i = 0; i < 4; i++) {
				Dust.NewDustDirect(Projectile.position, Projectile.width, Projectile.height, DustID.Shadowflame).noGravity = true;
			}
		}
	}

	/// <summary>Typesetter's full stop: heavy, explodes on impact.</summary>
	public class FullStop : ModProjectile
	{
		public override void SetDefaults() {
			Projectile.width = 16;
			Projectile.height = 16;
			Projectile.friendly = true;
			Projectile.DamageType = DamageClass.Ranged;
			Projectile.penetrate = 1;
			Projectile.timeLeft = 120;
		}

		public override void AI() {
			Projectile.velocity.Y += 0.1f;
		}

		public override void OnKill(int timeLeft) {
			if (Projectile.owner == Main.myPlayer) {
				W5.Burst(Projectile.GetSource_FromThis(), Projectile.Center, 90f, Projectile.damage, 4f, Projectile.owner, W5Style.Ink, DamageClass.Ranged);
			}
		}
	}
}
