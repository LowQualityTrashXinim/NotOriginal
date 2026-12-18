using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Common.Players;
using NotOriginal.Common.Templates;
using NotOriginal.Content.Items.Materials;
using NotOriginal.Content.Projectiles;

namespace NotOriginal.Content.Items.Weapons.Melee
{
	/// <summary>Coda: every swing releases a fan of five notes.</summary>
	public class Coda : ModItem
	{
		public override void SetDefaults() {
			Item.width = 64;
			Item.height = 64;
			Item.damage = 210;
			Item.DamageType = DamageClass.Melee;
			Item.useTime = 18;
			Item.useAnimation = 18;
			Item.useStyle = ItemUseStyleID.Swing;
			Item.knockBack = 6f;
			Item.value = Item.sellPrice(gold: 15);
			Item.rare = ItemRarityID.Red;
			Item.UseSound = SoundID.Item1;
			Item.autoReuse = true;
			Item.useTurn = true;
			Item.shoot = ModContent.ProjectileType<SonicNote>();
			Item.shootSpeed = 13f;
		}

		public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback) {
			// Four swings without a break build to the finale: nine piercing notes.
			Wave6WeaponPlayer w = player.GetModPlayer<Wave6WeaponPlayer>();
			w.codaChain++;
			w.codaTime = Item.useAnimation + 20;
			bool finale = w.codaChain % 4 == 0;
			int half = finale ? 4 : 2;
			for (int i = -half; i <= half; i++) {
				Projectile p = Projectile.NewProjectileDirect(source, position, velocity.RotatedBy(i * (finale ? 0.09f : 0.12f)), type, (int)(damage * 0.4f), knockback * 0.5f, player.whoAmI);
				p.DamageType = DamageClass.Melee;
				if (finale) {
					p.penetrate = 3;
				}
			}
			if (finale) {
				SoundEngine.PlaySound(SoundID.Item29 with { Pitch = 0.2f }, position);
			}
			return false;
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient(ItemID.LunarBar, 12).AddIngredient(ItemID.FragmentSolar, 10).AddIngredient<StarlitPlume>(10)
				.AddTile(TileID.LunarCraftingStation).Register();
		}
	}

	/// <summary>Coda's Terra Blade style slash (see <see cref="SwordSlash"/>).</summary>
	public class CodaSlash : SwordSlash
	{
		public override int Sword => ModContent.ItemType<Coda>();

		protected override Color BackColor => new Color(60, 40, 120);
		protected override Color MiddleColor => new Color(200, 120, 255);
		protected override Color FrontColor => new Color(255, 220, 255);
		protected override float ScaleAdder => 1.2f;
		protected override float ScaleMulti => 1f;
		protected override int MaxHits => 6;
	}
}
