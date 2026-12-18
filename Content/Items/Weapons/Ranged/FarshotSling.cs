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
	/// <summary>No ammo. The stone gains 10% damage per 8 tiles flown (max +100%).</summary>
	public class FarshotSling : ModItem
	{
		public override void SetDefaults() {
			Item.width = 24;
			Item.height = 28;
			Item.damage = 11;
			Item.DamageType = DamageClass.Ranged;
			Item.useTime = 28;
			Item.useAnimation = 28;
			Item.useStyle = ItemUseStyleID.Swing;
			Item.noMelee = true;
			Item.knockBack = 3f;
			Item.UseSound = SoundID.Item19;
			Item.autoReuse = true;
			Item.shoot = ModContent.ProjectileType<FarshotStone>();
			Item.shootSpeed = 13f;
			Item.rare = ItemRarityID.White;
			Item.value = Item.sellPrice(silver: 15);
		}

		public override void AddRecipes() {
			CreateRecipe().AddRecipeGroup(RecipeGroupID.Wood, 10).AddIngredient(ItemID.Cobweb, 8).AddTile(TileID.WorkBenches).Register();
		}
	}

	public class FarshotStone : ModProjectile
	{
		public override string Texture => "NotOriginal/Content/Items/Weapons/Melee/ClawPebble";

		public override void SetDefaults() {
			Projectile.width = 10;
			Projectile.height = 10;
			Projectile.friendly = true;
			Projectile.DamageType = DamageClass.Ranged;
			Projectile.timeLeft = 240;
		}

		public override void AI() {
			Projectile.localAI[0] += Projectile.velocity.Length();
			if (Projectile.localAI[1]++ > 20) {
				Projectile.velocity.Y = Math.Min(Projectile.velocity.Y + 0.12f, 12f);
			}
			Projectile.rotation += 0.25f;
			if (Projectile.localAI[0] > 16 * 40 && Main.rand.NextBool(3)) {
				Dust.NewDustPerfect(Projectile.Center, DustID.Smoke, Vector2.Zero, 150, default, 0.8f).noGravity = true;
			}
		}

		public override void ModifyHitNPC(NPC target, ref NPC.HitModifiers modifiers) =>
			modifiers.SourceDamage *= 1f + Math.Min(1f, 0.1f * (int)(Projectile.localAI[0] / (16f * 8f)));
	}
}
