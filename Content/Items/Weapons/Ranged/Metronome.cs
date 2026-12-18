using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Content.Items.Materials;

namespace NotOriginal.Content.Items.Weapons.Ranged
{
	/// <summary>Fires faster the longer you hold it (up to 4x), and winds down when you stop.</summary>
	public class Metronome : ModItem
	{
		private float tempo; // 0..3

		public override void SetDefaults() {
			Item.width = 56;
			Item.height = 24;
			Item.damage = 70;
			Item.DamageType = DamageClass.Ranged;
			Item.useTime = 20;
			Item.useAnimation = 20;
			Item.useStyle = ItemUseStyleID.Shoot;
			Item.noMelee = true;
			Item.knockBack = 2f;
			Item.value = Item.sellPrice(gold: 15);
			Item.rare = ItemRarityID.Red;
			Item.UseSound = SoundID.Item11;
			Item.autoReuse = true;
			Item.shoot = ProjectileID.Bullet;
			Item.useAmmo = AmmoID.Bullet;
			Item.shootSpeed = 14f;
		}

		public override float UseSpeedMultiplier(Player player) => 1f + tempo;

		public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback) {
			tempo = System.Math.Min(3f, tempo + 0.2f);
			return true;
		}

		public override void HoldItem(Player player) {
			if (player.itemAnimation == 0) {
				tempo = System.Math.Max(0f, tempo - 0.05f);
			}
		}

		public override bool CanConsumeAmmo(Item ammo, Player player) => !Main.rand.NextBool(4);

		public override Vector2? HoldoutOffset() => new Vector2(-6f, 0f);

		public override void AddRecipes() {
			CreateRecipe().AddIngredient(ItemID.LunarBar, 12).AddIngredient(ItemID.FragmentVortex, 10).AddIngredient<StarlitPlume>(10)
				.AddTile(TileID.LunarCraftingStation).Register();
		}
	}
}
