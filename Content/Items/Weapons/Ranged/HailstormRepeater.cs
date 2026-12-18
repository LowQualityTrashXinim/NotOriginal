using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Common.Players;
using NotOriginal.Content.Items.Materials;
using NotOriginal.Content.Projectiles;

namespace NotOriginal.Content.Items.Weapons.Ranged
{
	public class HailstormRepeater : ModItem
	{
		public override void SetDefaults() {
			Item.width = 24;
			Item.height = 50;
			Item.damage = 50;
			Item.DamageType = DamageClass.Ranged;
			Item.useTime = 17;
			Item.useAnimation = 17;
			Item.useStyle = ItemUseStyleID.Shoot;
			Item.noMelee = true;
			Item.knockBack = 2.5f;
			Item.value = Item.sellPrice(gold: 5);
			Item.rare = ItemRarityID.Pink;
			Item.UseSound = SoundID.Item5;
			Item.autoReuse = true;
			Item.shoot = ProjectileID.WoodenArrowFriendly;
			Item.useAmmo = AmmoID.Arrow;
			Item.shootSpeed = 11f;
		}

		public override void ModifyShootStats(Player player, ref Vector2 position, ref Vector2 velocity, ref int type, ref int damage, ref float knockback) {
			type = ModContent.ProjectileType<HailArrow>();
		}

		/// <summary>Every sixth arrow also calls a column of hail down on the cursor.</summary>
		public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback) {
			Wave6WeaponPlayer w = player.GetModPlayer<Wave6WeaponPlayer>();
			if (++w.hailShots % 6 == 0) {
				Vector2 at = Main.MouseWorld;
				for (int i = 0; i < 6; i++) {
					Vector2 from = at + new Vector2(Main.rand.NextFloat(-50f, 50f), -520f - i * 40f);
					Projectile s = Projectile.NewProjectileDirect(source, from, new Vector2(0, 14f), ModContent.ProjectileType<FriendlyIceShard>(), damage / 2, 1f, player.whoAmI);
					s.DamageType = DamageClass.Ranged;
				}
				SoundEngine.PlaySound(SoundID.Item120 with { Volume = 0.5f }, at);
			}
			return true;
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<RimeShard>(14).AddTile(TileID.MythrilAnvil).Register();
		}
	}
}
