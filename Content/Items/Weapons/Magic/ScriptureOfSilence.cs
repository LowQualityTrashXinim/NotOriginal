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
using NotOriginal.Common.Utilities;
using NotOriginal.Content.Items.Materials;

namespace NotOriginal.Content.Items.Weapons.Magic
{
	/// <summary>Writes a sigil at the cursor. Casting on a sigil adds a verse (up to five) instead; it goes off 1.5 s after its last verse, stronger with each.</summary>
	public class ScriptureOfSilence : SimpleMagicWeapon
	{
		public override void SetDefaults() {
			Defaults(300, 20, 24, ModContent.ProjectileType<ScriptureSigil>(), 1f, ItemRarityID.Purple, Item.sellPrice(gold: 40), SoundID.Item29);
			Item.width = 30;
			Item.height = 34;
		}

		public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback) {
			Vector2 at = Main.MouseWorld;
			foreach (Projectile p in Main.ActiveProjectiles) {
				if (p.type == type && p.owner == player.whoAmI && Vector2.Distance(p.Center, at) < 70f && p.ModProjectile is ScriptureSigil s && s.Verses < 5) {
					s.AddVerse();
					return false;
				}
			}
			Projectile.NewProjectile(source, at, Vector2.Zero, type, damage, knockback, player.whoAmI);
			return false;
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<Godspark>(16).AddIngredient(ItemID.Book).AddTile(TileID.LunarCraftingStation).Register();
		}
	}

	/// <summary>
	/// Scripture of Silence sigil. Casting on an existing sigil adds a verse (ai[0], up to 5) instead of writing a new one.
	/// The sigil goes off 1.5 s after its last verse; each verse widens and strengthens it.
	/// </summary>
	public class ScriptureSigil : ModProjectile
	{
		public const int Fuse = 90;

		public override void SetDefaults() {
			Projectile.width = 80;
			Projectile.height = 80;
			Projectile.friendly = false;
			Projectile.DamageType = DamageClass.Magic;
			Projectile.penetrate = -1;
			Projectile.tileCollide = false;
			Projectile.timeLeft = Fuse;
		}

		public override bool ShouldUpdatePosition() => false;

		public int Verses => (int)Projectile.ai[0] + 1;

		public void AddVerse() {
			if (Verses >= 5) {
				return;
			}
			Projectile.ai[0]++;
			Projectile.timeLeft = Fuse;
			Projectile.netUpdate = true;
		}

		public override void AI() {
			Projectile.rotation += 0.02f * Verses;
			Projectile.scale = 0.7f + Verses * 0.15f;
			Lighting.AddLight(Projectile.Center, 0.9f, 0.85f, 0.6f);
			if (Main.rand.NextBool(3)) {
				Dust.NewDustPerfect(Projectile.Center + Main.rand.NextVector2CircularEdge(40f * Projectile.scale, 40f * Projectile.scale), DustID.GoldFlame, Vector2.Zero, 100, default, 1f).noGravity = true;
			}
		}

		public override void OnKill(int timeLeft) {
			SoundEngine.PlaySound(SoundID.Item29, Projectile.Center);
			if (Projectile.owner == Main.myPlayer) {
				float mult = 1f + (Verses - 1) * 0.6f;
				W5.Burst(Projectile.GetSource_FromThis(), Projectile.Center, 70f + Verses * 30f, (int)(Projectile.damage * mult), 5f, Projectile.owner, W5Style.Light, DamageClass.Magic);
				if (Verses >= 5) {
					W5.Beam(Projectile.GetSource_FromThis(), Projectile.Center - new Vector2(0, 900f), Projectile.Center + new Vector2(0, 200f), Projectile.damage * 2, Projectile.owner,
						W5Style.Light, DamageClass.Magic, 30);
				}
			}
		}

		public override bool PreDraw(ref Color lightColor) {
			Texture2D tex = TextureAssets.Projectile[Type].Value;
			float pulse = 1f + (Projectile.timeLeft < 30 ? (30 - Projectile.timeLeft) / 60f : 0f);
			Main.EntitySpriteDraw(tex, Projectile.Center - Main.screenPosition, null, new Color(255, 245, 200, 0) * 0.9f, Projectile.rotation, tex.Size() / 2f,
				Projectile.scale * pulse, SpriteEffects.None, 0);
			return false;
		}
	}
}
