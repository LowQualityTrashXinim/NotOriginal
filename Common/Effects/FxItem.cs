using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Common.Configs;
using NotOriginal.Common.Templates;
using NotOriginal.Content.Items.SpellCards;

namespace NotOriginal.Common.Effects
{
	/// <summary>Effects of the mod's items themselves: wearing, using, swinging and dropping them.</summary>
	public class FxItem : GlobalItem
	{
		public override bool AppliesToEntity(Item entity, bool lateInstantiation) => lateInstantiation && entity.ModItem?.Mod is NotOriginal;

		static void Look(Item item, out Color color, out Motif motif) {
			color = Palette.OfItem(item.type);
			motif = Palette.ShapeOf(item.type);
		}

		// The eye next to an accessory hides this too.
		public override void UpdateAccessory(Item item, Player player, bool hideVisual) {
			if (!hideVisual) player.GetModPlayer<FxPlayer>().Wear(item.type);
		}

		public override void UpdateEquip(Item item, Player player) {
			if (!item.accessory) player.GetModPlayer<FxPlayer>().Wear(item.type);
		}

		public override bool? UseItem(Item item, Player player) {
			if (Main.dedServ || !player.ItemAnimationJustStarted || player.whoAmI != Main.myPlayer) return null;
			if (item.ModItem is SpellCard) return null; // see SpellCard.Cast
			if (item.ModItem is HeldTool) {
				Look(item, out Color c, out Motif m);
				Fx.Cast(player, c, m, false, item.type);
			}
			else if (item.consumable && item.createTile < 0 && item.damage <= 0) {
				Look(item, out Color c, out Motif m);
				if (item.buffType > 0 || item.healLife > 0 || item.healMana > 0) {
					Fx.Rise(player, c, m, 12);
					DustArt.Rise(player, c, m, 3);
				}
				else Fx.Cast(player, c, m, true, item.type);
			}
			return null;
		}

		public override void MeleeEffects(Item item, Player player, Rectangle hitbox) {
			if (Main.dedServ || item.noMelee || item.damage <= 0 || !Main.rand.NextBool(5)) return;
			Look(item, out Color c, out Motif m);
			Fx.Shed(new Vector2(hitbox.X + Main.rand.Next(Math.Max(1, hitbox.Width)), hitbox.Y + Main.rand.Next(Math.Max(1, hitbox.Height))), new Vector2(player.direction * 1.5f, -0.5f), c, m);
		}

		public override void OnHitNPC(Item item, Player player, NPC target, NPC.HitInfo hit, int damageDone) {
			if (Main.dedServ) return;
			Look(item, out Color c, out Motif m);
			Fx.Impact(target.Hitbox.ClosestPointInRect(player.Center), (target.Center - player.Center).SafeNormalize(Vector2.UnitX), c, m, hit.Crit, target, item.type);
		}

		/// <summary>A soft light under dropped items, with a ring for the rare ones, so they are easy to find.</summary>
		public override bool PreDrawInWorld(Item item, SpriteBatch spriteBatch, Color lightColor, Color alphaColor, ref float rotation, ref float scale, int whoAmI) {
			if (Fx.Strength <= 0f || !VisualConfig.Instance.Drops || item.createTile >= 0) return true;
			Color c = Palette.OfItem(item.type);
			float beat = 0.5f + 0.5f * (float)Math.Sin(Main.GameUpdateCount * 0.05f + whoAmI);
			Fx.DrawGlow(spriteBatch, item.Center, 24f + 4f * beat, c, 0.4f + 0.2f * beat);
			if (item.rare >= ItemRarityID.LightPurple || item.rare < ItemRarityID.Gray) Fx.DrawRing(spriteBatch, item.Center, 22f + 3f * beat, c, 0.6f, Main.GameUpdateCount * 0.02f);
			return true;
		}
	}
}
