using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Content.Items.Materials;
using NotOriginal.Content.Projectiles.Friendly;

namespace NotOriginal.Content.Items.Weapons.Melee
{
	public class Thornlash : ModItem
	{
		public override void SetDefaults() {
			Item.width = 40;
			Item.height = 40;
			Item.damage = 16;
			Item.DamageType = DamageClass.Melee;
			Item.useTime = 22;
			Item.useAnimation = 22;
			Item.useStyle = ItemUseStyleID.Swing;
			Item.knockBack = 4.5f;
			Item.value = Item.sellPrice(silver: 50);
			Item.rare = ItemRarityID.Blue;
			Item.UseSound = SoundID.Item1;
			Item.autoReuse = true;
			Item.shoot = ModContent.ProjectileType<ThornSeed>();
			Item.shootSpeed = 8f;
		}

		public override void ModifyShootStats(Player player, ref Microsoft.Xna.Framework.Vector2 position, ref Microsoft.Xna.Framework.Vector2 velocity, ref int type, ref int damage, ref float knockback) {
			damage = (int)(damage * 0.6f);
			knockback = 2f;
		}

		public override void MeleeEffects(Player player, Microsoft.Xna.Framework.Rectangle hitbox) {
			if (Main.rand.NextBool(4)) {
				Dust.NewDust(hitbox.TopLeft(), hitbox.Width, hitbox.Height, DustID.Grass);
			}
		}

		// A way to get it again if the drop didn't go your way.
		public override void AddRecipes() {
			CreateRecipe()
				.AddIngredient<Heartwood>(14)
				.AddTile(TileID.WorkBenches)
				.Register();
		}
	}
}
