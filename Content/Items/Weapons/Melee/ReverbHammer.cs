using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Content.Items.Materials;
using NotOriginal.Content.Projectiles;

namespace NotOriginal.Content.Items.Weapons.Melee
{
	public class ReverbHammer : ModItem
	{
		public override void SetDefaults() {
			Item.width = 60;
			Item.height = 60;
			Item.damage = 105;
			Item.DamageType = DamageClass.Melee;
			Item.useTime = 28;
			Item.useAnimation = 28;
			Item.useStyle = ItemUseStyleID.Swing;
			Item.knockBack = 9f;
			Item.value = Item.sellPrice(gold: 9);
			Item.rare = ItemRarityID.Yellow;
			Item.UseSound = SoundID.Item1;
			Item.autoReuse = true;
			Item.useTurn = true;
			Item.scale = 1.25f;
		}

		public override void OnHitNPC(Player player, NPC target, NPC.HitInfo hit, int damageDone) {
			if (player.whoAmI == Main.myPlayer && player.ownedProjectileCounts[ModContent.ProjectileType<ReverbShockwave>()] < 2) {
				Projectile.NewProjectile(player.GetSource_ItemUse(Item), target.Center, Vector2.Zero, ModContent.ProjectileType<ReverbShockwave>(),
					(int)(hit.SourceDamage * 0.5f), 4f, player.whoAmI);
				Terraria.Audio.SoundEngine.PlaySound(SoundID.Item14 with { Volume = 0.5f, Pitch = -0.4f }, target.Center);
			}
		}

		public override void AddRecipes() {
			CreateRecipe()
				.AddIngredient<EchoCrystal>(15)
				.AddIngredient(ItemID.BeetleHusk, 8)
				.AddIngredient<ArchiveFragment>(8)
				.AddTile(TileID.MythrilAnvil)
				.Register();
		}
	}
}
