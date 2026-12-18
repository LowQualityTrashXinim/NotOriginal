using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Content.Items.Materials;
using NotOriginal.Content.Projectiles;

namespace NotOriginal.Content.Items.Weapons.Melee
{
	public class LexiconGlaive : ModItem
	{
		public override void SetDefaults() {
			Item.width = 32;
			Item.height = 32;
			Item.damage = 80;
			Item.DamageType = DamageClass.Melee;
			Item.useTime = 15;
			Item.useAnimation = 15;
			Item.useStyle = ItemUseStyleID.Swing;
			Item.noMelee = true;
			Item.noUseGraphic = true;
			Item.knockBack = 6f;
			Item.value = Item.sellPrice(gold: 6);
			Item.rare = ItemRarityID.Yellow;
			Item.UseSound = SoundID.Item1;
			Item.autoReuse = true;
			Item.shoot = ModContent.ProjectileType<LexiconGlaiveProjectile>();
			Item.shootSpeed = 14f;
		}

		public override bool CanUseItem(Player player) => player.ownedProjectileCounts[Item.shoot] < 2;

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<ArchiveFragment>(14).AddTile(TileID.MythrilAnvil).Register();
		}
	}

	/// <summary>Lexicon Glaive: a boomerang whose hits echo.</summary>
	public class LexiconGlaiveProjectile : ModProjectile
	{
		public override void SetDefaults() {
			Projectile.CloneDefaults(ProjectileID.WoodenBoomerang);
			AIType = ProjectileID.WoodenBoomerang;
			Projectile.width = 30;
			Projectile.height = 30;
		}

		public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone) {
			if (Projectile.owner == Main.myPlayer) {
				Projectile.NewProjectile(Projectile.GetSource_FromThis(), target.Center, Vector2.Zero, ModContent.ProjectileType<EchoStrike>(),
					(int)(hit.SourceDamage * 0.4f), 0f, Projectile.owner, target.whoAmI);
			}
		}

		public override void PostAI() {
			Lighting.AddLight(Projectile.Center, 0.35f, 0.3f, 0.15f);
		}
	}
}
