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

namespace NotOriginal.Content.Items.Weapons.Magic
{
	/// <summary>Alternating light/dark orbs (ai[0] 0/1). Opposite orbs within 30 px fuse: a 300% burst, both orbs consumed.</summary>
	public class TwilightDuality : SimpleMagicWeapon
	{
		public override void SetDefaults() => Defaults(44, 8, 18, ModContent.ProjectileType<DualityOrb>(), 7f, ItemRarityID.LightRed, Item.sellPrice(gold: 3), SoundID.Item8, false);

		public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback) {
			Wave7Player w = player.GetModPlayer<Wave7Player>();
			w.duality = !w.duality;
			Projectile.NewProjectile(source, position, velocity.RotatedBy(w.duality ? 0.12f : -0.12f), type, damage, knockback, player.whoAmI, w.duality ? 1f : 0f);
			return false;
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<FleshboundSinew>(6).AddIngredient(ItemID.SpellTome).AddIngredient(ItemID.SoulofLight, 8).AddIngredient(ItemID.SoulofNight, 8).AddTile(TileID.Bookcases).Register();
		}
	}

	public class DualityOrb : ModProjectile
	{
		public override string Texture => "NotOriginal/Content/Projectiles/HOrb";

		public override void SetDefaults() {
			Projectile.width = 16;
			Projectile.height = 16;
			Projectile.friendly = true;
			Projectile.DamageType = DamageClass.Magic;
			Projectile.timeLeft = 150;
		}

		public override void AI() {
			Projectile.velocity *= 0.99f;
			Projectile.rotation += 0.1f;
			if (Projectile.owner != Main.myPlayer) {
				return;
			}
			foreach (Projectile o in Main.ActiveProjectiles) {
				if (o.type == Type && o.owner == Projectile.owner && o.ai[0] != Projectile.ai[0] && o.Distance(Projectile.Center) < 30f) {
					Vector2 mid = (o.Center + Projectile.Center) / 2f;
					W5.Burst(Projectile.GetSource_FromThis(), mid, 110f, Projectile.damage * 3, 6f, Projectile.owner, W5Style.Void, DamageClass.Magic);
					SoundEngine.PlaySound(SoundID.Item74, mid);
					o.Kill();
					Projectile.Kill();
					return;
				}
			}
		}

		public override bool PreDraw(ref Color lightColor) {
			R2.Glow(Projectile, Projectile.ai[0] == 1f ? new Color(255, 240, 190) : new Color(120, 60, 200));
			return false;
		}
	}
}
