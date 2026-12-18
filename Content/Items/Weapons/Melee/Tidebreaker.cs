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
	public class Tidebreaker : ModItem
	{
		public override void SetDefaults() {
			Item.width = 52;
			Item.height = 52;
			Item.damage = 48;
			Item.DamageType = DamageClass.Melee;
			Item.useTime = 22;
			Item.useAnimation = 22;
			Item.useStyle = ItemUseStyleID.Swing;
			Item.knockBack = 5.5f;
			Item.value = Item.sellPrice(gold: 3);
			Item.rare = ItemRarityID.LightRed;
			Item.UseSound = SoundID.Item1;
			Item.autoReuse = true;
			Item.shoot = ModContent.ProjectileType<WaterWave>();
			Item.shootSpeed = 11f;
		}

		public override void ModifyShootStats(Player player, ref Vector2 position, ref Vector2 velocity, ref int type, ref int damage, ref float knockback) {
			damage = (int)(damage * 0.7f);
		}

		public override void MeleeEffects(Player player, Rectangle hitbox) {
			if (Main.rand.NextBool(2)) {
				Dust.NewDustDirect(hitbox.TopLeft(), hitbox.Width, hitbox.Height, DustID.Water, 0, 0, 100, default, 1.2f).noGravity = true;
			}
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<SirenScale>(14).AddTile(TileID.Anvils).Register();
		}

		/// <summary>Every third swing is a tidal crash: two more waves fan out with the first.</summary>
		public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback) {
			Wave6WeaponPlayer w = player.GetModPlayer<Wave6WeaponPlayer>();
			if (++w.tideSwings % 3 == 0) {
				for (int k = -1; k <= 1; k += 2) {
					Projectile.NewProjectile(source, position, velocity.RotatedBy(k * 0.3f), type, damage, knockback, player.whoAmI);
				}
				SoundEngine.PlaySound(SoundID.Item84 with { Volume = 0.5f }, position);
			}
			return true;
		}
	}

	/// <summary>Tidebreaker's Terra Blade style slash (see <see cref="SwordSlash"/>).</summary>
	public class TidebreakerSlash : SwordSlash
	{
		public override int Sword => ModContent.ItemType<Tidebreaker>();

		protected override Color BackColor => new Color(10, 60, 110);
		protected override Color MiddleColor => new Color(40, 140, 220);
		protected override Color FrontColor => new Color(160, 220, 255);
	}
}
