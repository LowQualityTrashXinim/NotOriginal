using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Content.Projectiles;

namespace NotOriginal.Content.Items.Weapons.Ranged
{
	/// <summary>Every shot fires a random earlier arrow from the mod.</summary>
	public class PrimordialBow : ModItem
	{
		public override void SetDefaults() {
			Item.width = 26;
			Item.height = 60;
			Item.damage = 190;
			Item.DamageType = DamageClass.Ranged;
			Item.useTime = 12;
			Item.useAnimation = 12;
			Item.useStyle = ItemUseStyleID.Shoot;
			Item.noMelee = true;
			Item.knockBack = 3f;
			Item.value = Item.sellPrice(gold: 30);
			Item.rare = ItemRarityID.Purple;
			Item.UseSound = SoundID.Item5;
			Item.autoReuse = true;
			Item.shoot = ProjectileID.WoodenArrowFriendly;
			Item.useAmmo = AmmoID.Arrow;
			Item.shootSpeed = 15f;
		}

		public override void ModifyShootStats(Player player, ref Vector2 position, ref Vector2 velocity, ref int type, ref int damage, ref float knockback) {
			int[] arrows = {
				ModContent.ProjectileType<SplinterArrow>(), ModContent.ProjectileType<SonicArrow>(), ModContent.ProjectileType<HailArrow>(),
				ModContent.ProjectileType<InkQuill>(), ModContent.ProjectileType<EchoArrow>(), ModContent.ProjectileType<MirageArrow>(),
			};
			type = arrows[Main.rand.Next(arrows.Length)];
		}

		public override Color? GetAlpha(Color lightColor) => Color.Lerp(lightColor, Color.White, 0.5f);
	}
}
