using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Common.Players;
using NotOriginal.Common.Templates;
using NotOriginal.Content.Items.Materials;
using NotOriginal.Content.Projectiles;

namespace NotOriginal.Content.Items.Weapons.Melee
{
	public class EchoCleaver : ModItem
	{
		public override void SetDefaults() {
			Item.width = 54;
			Item.height = 54;
			Item.damage = 62;
			Item.DamageType = DamageClass.Melee;
			Item.useTime = 20;
			Item.useAnimation = 20;
			Item.useStyle = ItemUseStyleID.Swing;
			Item.knockBack = 6f;
			Item.value = Item.sellPrice(gold: 5);
			Item.rare = ItemRarityID.Pink;
			Item.UseSound = SoundID.Item1;
			Item.autoReuse = true;
			Item.useTurn = true;
			Item.scale = 1.15f;
		}

		public override void OnHitNPC(Player player, NPC target, NPC.HitInfo hit, int damageDone) {
			if (player.whoAmI != Main.myPlayer) {
				return;
			}
			Projectile.NewProjectile(player.GetSource_ItemUse(Item), target.Center, Microsoft.Xna.Framework.Vector2.Zero,
				ModContent.ProjectileType<EchoStrike>(), (int)(hit.SourceDamage * 0.5f), 0f, player.whoAmI, target.whoAmI);
		}

		public override void MeleeEffects(Player player, Microsoft.Xna.Framework.Rectangle hitbox) {
			if (Main.rand.NextBool(3)) {
				Dust d = Dust.NewDustDirect(hitbox.TopLeft(), hitbox.Width, hitbox.Height, DustID.PurpleCrystalShard);
				d.noGravity = true;
			}
		}

		public override void AddRecipes() {
			CreateRecipe()
				.AddIngredient<EchoCrystal>(12)
				.AddIngredient(ItemID.HallowedBar, 10)
				.AddTile(TileID.MythrilAnvil)
				.Register();
		}
	}

	/// <summary>EchoCleaver's Terra Blade style slash (see <see cref="SwordSlash"/>).</summary>
	public class EchoCleaverSlash : SwordSlash
	{
		public override int Sword => ModContent.ItemType<EchoCleaver>();

		protected override Color BackColor => new Color(70, 40, 140);
		protected override Color MiddleColor => new Color(150, 110, 255);
		protected override Color FrontColor => new Color(220, 200, 255);
	}
}
