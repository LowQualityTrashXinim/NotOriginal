using System;
using System.Collections.Generic;
using System.IO;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using Terraria.ModLoader.IO;
using NotOriginal.Common.Players;
using NotOriginal.Common.Systems;

namespace NotOriginal.Common.GlobalItems
{
	public class ResonanceGlobalItem : GlobalItem
	{
		public override bool AppliesToEntity(Item entity, bool lateInstantiation) => lateInstantiation && Resonance.Table.ContainsKey(entity.type);

		public override void ModifyTooltips(Item item, List<TooltipLine> tooltips) {
			Player player = Main.LocalPlayer;
			int i = 0;
			foreach (var (partner, perk) in Resonance.Table[item.type]) {
				bool on = Resonance.Owns(player, partner);
				string text = $"[i:{partner}] " + Language.GetTextValue("Mods.NotOriginal.Resonance.Label") + " " + Language.GetTextValue("Mods.NotOriginal.Resonance." + perk);
				tooltips.Add(new TooltipLine(Mod, "Resonance" + i++, Utilities.TextWrap.Wrap(text)) { OverrideColor = on ? new Color(255, 210, 120) : new Color(130, 130, 140) });
			}
		}

		public override bool Shoot(Item item, Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback) {
			// Charged (channel) shots and right-click uses fire no extra volley shot.
			if (!item.channel && player.altFunctionUse != 2 && Resonance.Active(player, item.type, ResonancePerk.Volley)) {
				ResonancePlayer rp = player.GetModPlayer<ResonancePlayer>();
				if (++rp.volleyCounter % 4 == 0) {
					Projectile.NewProjectile(source, position, velocity.RotatedBy(Main.rand.NextBool() ? 0.14f : -0.14f), type, (int)(damage * 0.6f), knockback, player.whoAmI);
				}
			}
			// Mirror: every 5th shot also fires from the other side of you, aimed at the cursor.
			if (player.altFunctionUse != 2 && Resonance.Active(player, item.type, ResonancePerk.Mirror)) {
				ResonancePlayer rp = player.GetModPlayer<ResonancePlayer>();
				if (++rp.mirrorCounter % 5 == 0) {
					Vector2 from = player.Center * 2f - position;
					Vector2 aim = (Main.MouseWorld - from).SafeNormalize(velocity.SafeNormalize(Vector2.UnitX)) * velocity.Length();
					Projectile.NewProjectile(source, from, aim, type, (int)(damage * 0.6f), knockback, player.whoAmI);
				}
			}
			return true;
		}
	}
}
