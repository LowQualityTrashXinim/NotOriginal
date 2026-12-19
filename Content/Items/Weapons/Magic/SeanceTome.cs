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
	/// <summary>Wall-passing bolts. While held, kills by your magic release a homing spirit (100%).</summary>
	public class SeanceTome : SimpleMagicWeapon
	{
		public override void SetDefaults() => Defaults(100, 10, 18, ModContent.ProjectileType<SeanceBolt>(), 9f, ItemRarityID.Cyan, Item.sellPrice(gold: 6), SoundID.Item8, false);

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<EldritchSigil>(4).AddIngredient(ItemID.Ectoplasm, 10).AddIngredient(ItemID.SpellTome).AddTile(TileID.LunarCraftingStation).Register();
		}
	}

	public class SeanceBolt : ModProjectile
	{
		public override string Texture => "NotOriginal/Content/Projectiles/HOrb";

		public override void SetDefaults() {
			Projectile.width = 14;
			Projectile.height = 14;
			Projectile.friendly = true;
			Projectile.DamageType = DamageClass.Magic;
			Projectile.timeLeft = 120;
			Projectile.tileCollide = false;
			Projectile.alpha = 80;
		}

		public override void AI() {
			if (Projectile.ai[0] == 1f) {
				NPC t = TargetingHelper.ClosestTarget(Projectile.Center, 700f);
				if (t != null) {
					Projectile.velocity = Vector2.Lerp(Projectile.velocity, (t.Center - Projectile.Center).SafeNormalize(Vector2.Zero) * 12f, 0.12f);
				}
			}
			Dust.NewDustPerfect(Projectile.Center, DustID.DungeonSpirit, Vector2.Zero, 100, default, 1f).noGravity = true;
		}

		public override bool PreDraw(ref Color lightColor) {
			R2.Glow(Projectile, new Color(150, 210, 255));
			return false;
		}
	}
}
