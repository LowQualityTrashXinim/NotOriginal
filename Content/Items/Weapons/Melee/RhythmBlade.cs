using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Common.Players;
using NotOriginal.Common.Templates;
using NotOriginal.Content.Items.Materials;

namespace NotOriginal.Content.Items.Weapons.Melee
{
	/// <summary>Swing again right as the previous swing ends to build up to 5 rhythm stacks (+6% damage each).</summary>
	public class RhythmBlade : ModItem
	{
		public const int MaxStacks = 5;
		public const int Window = 12;
		private int stacks;
		private uint lastSwingEnd;

		public override void SetDefaults() {
			Item.width = 46;
			Item.height = 46;
			Item.damage = 26;
			Item.DamageType = DamageClass.Melee;
			Item.useTime = 24;
			Item.useAnimation = 24;
			Item.useStyle = ItemUseStyleID.Swing;
			Item.knockBack = 5f;
			Item.value = Item.sellPrice(gold: 1, silver: 50);
			Item.rare = ItemRarityID.Orange;
			Item.UseSound = SoundID.Item1;
			Item.autoReuse = false; // timing your clicks is the whole point
			Item.useTurn = true;
		}

		public override bool? UseItem(Player player) {
			if (player.whoAmI != Main.myPlayer) {
				return null;
			}
			uint now = Main.GameUpdateCount;
			long gap = (long)now - lastSwingEnd;
			if (lastSwingEnd != 0 && gap >= 0 && gap <= Window) {
				if (stacks < MaxStacks) {
					stacks++;
					SoundEngine.PlaySound(SoundID.Item26 with { Volume = 0.4f, Pitch = -0.3f + stacks * 0.15f }, player.Center);
					CombatText.NewText(player.getRect(), new Color(255, 200, 120), new string('♪', stacks));
				}
			}
			else {
				stacks = 0;
			}
			lastSwingEnd = now + (uint)player.itemAnimationMax;
			return null;
		}

		public override void ModifyWeaponDamage(Player player, ref StatModifier damage) {
			damage += 0.06f * stacks;
		}

		public override void MeleeEffects(Player player, Rectangle hitbox) {
			if (stacks > 0 && Main.rand.NextBool(4 - System.Math.Min(3, stacks / 2))) {
				Dust.NewDustDirect(hitbox.TopLeft(), hitbox.Width, hitbox.Height, DustID.Torch, 0, 0, 100, default, 1f + stacks * 0.15f).noGravity = true;
			}
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<EmberBronze>(10).AddIngredient(ItemID.Bone, 20).AddTile(TileID.Anvils).Register();
		}
	}

	/// <summary>RhythmBlade's Terra Blade style slash (see <see cref="SwordSlash"/>).</summary>
	public class RhythmBladeSlash : SwordSlash
	{
		public override int Sword => ModContent.ItemType<RhythmBlade>();

		protected override Color BackColor => new Color(150, 50, 110);
		protected override Color MiddleColor => new Color(255, 120, 200);
		protected override Color FrontColor => new Color(255, 200, 240);
		protected override float ScaleAdder => 0.85f;
		protected override float ScaleMulti => 0.4f;
		protected override int MaxHits => 3;
	}
}
