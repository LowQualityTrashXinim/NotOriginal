using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Common.Players;
using NotOriginal.Common.Templates;
using NotOriginal.Content.Projectiles;

namespace NotOriginal.Content.Items.Weapons.Melee
{
	public class Mirrorbreaker : ModItem
	{
		public override void SetDefaults() {
			Item.width = 70;
			Item.height = 70;
			Item.damage = 255;
			Item.DamageType = DamageClass.Melee;
			Item.useTime = 18;
			Item.useAnimation = 18;
			Item.useStyle = ItemUseStyleID.Swing;
			Item.knockBack = 7f;
			Item.value = Item.sellPrice(gold: 20);
			Item.rare = ItemRarityID.Purple;
			Item.UseSound = SoundID.Item71;
			Item.autoReuse = true;
			Item.useTurn = true;
			Item.shoot = ModContent.ProjectileType<MirrorbreakerBlade>();
			Item.shootSpeed = 15f;
			Item.scale = 1.2f;
		}

		public override void ModifyShootStats(Player player, ref Vector2 position, ref Vector2 velocity, ref int type, ref int damage, ref float knockback) {
			damage = (int)(damage * 0.7f);
		}

		public override void OnHitNPC(Player player, NPC target, NPC.HitInfo hit, int damageDone) {
			MirrorShard.CallDown(player.GetSource_ItemUse(Item), target, (int)(hit.SourceDamage * 0.3f), player.whoAmI, DamageClass.Melee);
		}

		public override void MeleeEffects(Player player, Rectangle hitbox) {
			if (Main.rand.NextBool(2)) {
				Dust.NewDustDirect(hitbox.TopLeft(), hitbox.Width, hitbox.Height, DustID.GemDiamond, 0, 0, 100, default, 1.1f).noGravity = true;
			}
		}

		public override Color? GetAlpha(Color lightColor) => Color.Lerp(lightColor, Color.White, 0.4f);
	}

	/// <summary>Mirrorbreaker's Terra Blade style slash (see <see cref="SwordSlash"/>).</summary>
	public class MirrorbreakerSlash : SwordSlash
	{
		public override int Sword => ModContent.ItemType<Mirrorbreaker>();

		protected override Color BackColor => new Color(90, 100, 140);
		protected override Color MiddleColor => new Color(200, 215, 255);
		protected override Color FrontColor => new Color(255, 255, 255);
		protected override float ScaleAdder => 1.2f;
		protected override float ScaleMulti => 1f;
		protected override int MaxHits => 6;
	}
}
