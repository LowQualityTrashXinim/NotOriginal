using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using NotOriginal.Common.GlobalItems;
using NotOriginal.Common.Players;

namespace NotOriginal.Common.Templates
{
    /// <summary>
    /// An accessory made of two others. Each tick it runs every part's own accessory code (flags, stats, defense,
    /// <see cref="AccessoryBonuses"/>), so the parts' effects never drift from the originals, then adds its own synergy.
    /// Holding Shift shows the parts' tooltips under its own.
    /// </summary>
    public abstract class ComboAccessory : ModItem
    {
        protected abstract int[] Parts { get; }
        protected abstract int Rarity { get; }
        /// <summary>Extra ingredient besides the parts (item id, amount).</summary>
        protected abstract (int item, int stack) Extra { get; }
        protected abstract void Synergy(Player player, ComboPlayer c);

        public override void SetDefaults()
        {
            Item.width = 28;
            Item.height = 28;
            Item.accessory = true;
            Item.rare = Rarity;
            int value = 0;
            foreach (int t in Parts)
            {
                //This most likely mean the item is a mod item
                //We are only doing this because it is in SetDefaults code loading zone so ContentSamples
                //may has not yet included the mod item in to the sample pool.
                if (t >= ContentSamples.ItemsByType.Count)
                {
                    value += ItemLoader.GetItem(t).Item.value;
                }
                else
                {
                    value += ContentSamples.ItemsByType[t].value;
                }
            }
            Item.value = value;
        }

        public override void UpdateAccessory(Player player, bool hideVisual)
        {
            AccessoryBonuses bonuses = ModContent.GetInstance<AccessoryBonuses>();
            foreach (int t in Parts)
            {
                Item part = ContentSamples.ItemsByType[t];
                part.ModItem?.UpdateAccessory(player, hideVisual);
                bonuses.UpdateAccessory(part, player, hideVisual);
                player.statDefense += part.defense;
            }
            Synergy(player, player.GetModPlayer<ComboPlayer>());
        }

        public override void ModifyTooltips(List<TooltipLine> tooltips)
        {
            int at = tooltips.FindLastIndex(l => l.Mod == "Terraria" && l.Name.StartsWith("Tooltip"));
            if (at < 0)
            {
                return;
            }
            List<TooltipLine> add = new List<TooltipLine>();
            if (Main.keyState.PressingShift())
            {
                foreach (int t in Parts)
                {
                    add.Add(new TooltipLine(Mod, "ComboPart" + t, "[i:" + t + "] " + Lang.GetItemNameValue(t)) { OverrideColor = new Color(255, 220, 120) });
                    var tip = Lang.GetTooltip(t);
                    for (int i = 0; i < tip.Lines; i++)
                    {
                        add.Add(new TooltipLine(Mod, "ComboPart" + t + "_" + i, "   " + tip.GetLine(i)));
                    }
                }
            }
            else
            {
                add.Add(new TooltipLine(Mod, "ComboShift", Language.GetTextValue("Mods.NotOriginal.Misc.ComboShift")) { OverrideColor = Color.Gray });
            }
            tooltips.InsertRange(at + 1, add);
        }

        public override void AddRecipes()
        {
            Recipe r = CreateRecipe();
            foreach (int t in Parts)
            {
                r.AddIngredient(t);
            }
            r.AddIngredient(Extra.item, Extra.stack).AddTile(TileID.TinkerersWorkbench).Register();
        }
    }
}
