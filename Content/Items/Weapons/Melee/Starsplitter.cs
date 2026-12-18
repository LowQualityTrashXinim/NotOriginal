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
	public class Starsplitter : ModItem
	{
		public override void SetDefaults() {
			Item.width = 60;
			Item.height = 60;
			Item.damage = 115;
			Item.DamageType = DamageClass.Melee;
			Item.useTime = 20;
			Item.useAnimation = 20;
			Item.useStyle = ItemUseStyleID.Swing;
			Item.knockBack = 6f;
			Item.value = Item.sellPrice(gold: 10);
			Item.rare = ItemRarityID.Yellow;
			Item.UseSound = SoundID.Item1;
			Item.autoReuse = true;
			Item.useTurn = true;
			Item.shoot = ModContent.ProjectileType<FriendlyFallingStar>();
			Item.shootSpeed = 1f;
		}

		public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback) {
			for (int i = 0; i < 3; i++) {
				FriendlyFallingStar.CallOn(source, Main.MouseWorld + new Vector2(Main.rand.NextFloat(-60f, 60f), 0f), (int)(damage * 0.5f), player.whoAmI, DamageClass.Melee);
			}
			// Every fourth swing calls a star down on every enemy near the cursor (up to eight).
			Wave6WeaponPlayer w = player.GetModPlayer<Wave6WeaponPlayer>();
			if (++w.starSwings % 4 == 0) {
				int called = 0;
				foreach (NPC npc in Main.ActiveNPCs) {
					if (npc.CanBeChasedBy() && Vector2.Distance(npc.Center, Main.MouseWorld) < 400f && called++ < 8) {
						FriendlyFallingStar.CallOn(source, npc.Center, (int)(damage * 0.6f), player.whoAmI, DamageClass.Melee);
					}
				}
			}
			return false;
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<StarlitPlume>(14).AddTile(TileID.MythrilAnvil).Register();
		}
	}

	/// <summary>Starsplitter's Terra Blade style slash (see <see cref="SwordSlash"/>).</summary>
	public class StarsplitterSlash : SwordSlash
	{
		public override int Sword => ModContent.ItemType<Starsplitter>();

		protected override Color BackColor => new Color(120, 90, 30);
		protected override Color MiddleColor => new Color(255, 220, 110);
		protected override Color FrontColor => new Color(255, 250, 220);
		protected override int MaxHits => 5;
	}
}
