using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Common.Players;
using NotOriginal.Common.Templates;
using NotOriginal.Content.Buffs;
using NotOriginal.Content.Items.Materials;
using NotOriginal.Content.Projectiles;

namespace NotOriginal.Content.Items.Weapons.Melee
{
	/// <summary>Chills on hit; hitting an already chilled enemy shatters the chill for 50% bonus damage and shards.</summary>
	public class Rimecleaver : ModItem
	{
		public override void SetDefaults() {
			Item.width = 56;
			Item.height = 56;
			Item.damage = 66;
			Item.DamageType = DamageClass.Melee;
			Item.useTime = 22;
			Item.useAnimation = 22;
			Item.useStyle = ItemUseStyleID.Swing;
			Item.knockBack = 6f;
			Item.value = Item.sellPrice(gold: 5);
			Item.rare = ItemRarityID.Pink;
			Item.UseSound = SoundID.Item1;
			Item.autoReuse = true;
			Item.useTurn = true;
			Item.scale = 1.15f;
		}

		public override void ModifyHitNPC(Player player, NPC target, ref NPC.HitModifiers modifiers) {
			if (target.HasBuff<Chilled>()) {
				modifiers.SourceDamage *= 1.5f;
			}
		}

		public override void OnHitNPC(Player player, NPC target, NPC.HitInfo hit, int damageDone) {
			int chilled = ModContent.BuffType<Chilled>();
			if (target.HasBuff(chilled)) {
				target.RequestBuffRemoval(chilled);
				SoundEngine.PlaySound(SoundID.Item27, target.Center);
				if (player.whoAmI == Main.myPlayer) {
					for (int i = 0; i < 4; i++) {
						Vector2 vel = new Vector2(Main.rand.NextFloat(-5f, 5f), Main.rand.NextFloat(-6f, -2f));
						Projectile p = Projectile.NewProjectileDirect(player.GetSource_ItemUse(Item), target.Center, vel, ModContent.ProjectileType<FriendlyIceShard>(),
							(int)(hit.SourceDamage * 0.25f), 0f, player.whoAmI);
						p.DamageType = DamageClass.Melee;
					}
				}
			}
			else {
				target.AddBuff(chilled, 180);
			}
		}

		public override void MeleeEffects(Player player, Rectangle hitbox) {
			if (Main.rand.NextBool(3)) {
				Dust.NewDustDirect(hitbox.TopLeft(), hitbox.Width, hitbox.Height, DustID.IceTorch, 0, 0, 100, default, 1.1f).noGravity = true;
			}
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<RimeShard>(14).AddTile(TileID.MythrilAnvil).Register();
		}
	}

	/// <summary>Rimecleaver's Terra Blade style slash (see <see cref="SwordSlash"/>).</summary>
	public class RimecleaverSlash : SwordSlash
	{
		public override int Sword => ModContent.ItemType<Rimecleaver>();

		protected override Color BackColor => new Color(40, 110, 170);
		protected override Color MiddleColor => new Color(130, 210, 255);
		protected override Color FrontColor => new Color(230, 250, 255);
	}
}
