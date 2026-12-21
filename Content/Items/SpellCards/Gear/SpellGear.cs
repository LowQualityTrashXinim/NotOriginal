using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using NotOriginal.Common.Players;

namespace NotOriginal.Content.Items.SpellCards.Gear
{
	/// <summary>
	/// One spell card accessory. Tier 1 is made from 2 spell cards and materials; tier 2 from tier-1 parts and tier 3
	/// from tier-2 parts (at the Tinkerer's Workshop). A higher tier has all of its parts' effects plus its own.
	/// Mats: (item id, amount, name) where id -1 is a mod item and -2 a vanilla recipe group, both found by name.
	/// </summary>
	public sealed class GearDef
	{
		public string Name;
		public Gear Id;
		public int Tier;
		public int Rarity;
		public string[] Parts;
		public (int item, int stack, string name)[] Mats;
		/// <summary>Base damage numbers shown in the tooltip as {0}, {1}...; they scale with world progress.</summary>
		public float[] Damage;
		public int ItemType;
		public GearDef[] PartDefs;
	}

	[Autoload(false)]
	public class SpellGear : ModItem
	{
		readonly GearDef def;

		public SpellGear(GearDef def) {
			this.def = def;
		}

		public GearDef Def => def;
		public override string Name => def.Name;
		public override string Texture => "NotOriginal/Content/Items/SpellCards/Gear/" + def.Name;
		protected override bool CloneNewInstances => true;

		public override void SetStaticDefaults() {
			Item.ResearchUnlockCount = 1;
		}

		public override void SetDefaults() {
			Item.width = 28;
			Item.height = 28;
			Item.accessory = true;
			Item.rare = def.Rarity;
			Item.value = Item.sellPrice(gold: def.Tier == 1 ? 1 : def.Tier == 2 ? 3 : 8);
		}

		public override void UpdateAccessory(Player player, bool hideVisual) => player.GetModPlayer<SpellGearPlayer>().Enable(def);

		public override bool CanAccessoryBeEquippedWith(Item equippedItem, Item incomingItem, Player player) {
			// The same accessory twice does nothing, so it isn't allowed.
			return equippedItem.type != incomingItem.type;
		}

		public override void ModifyTooltips(List<TooltipLine> tooltips) {
			object[] dmg = new object[def.Damage.Length];
			for (int i = 0; i < dmg.Length; i++) {
				dmg[i] = SpellCardLoader.Scaled(def.Damage[i]);
			}
			int last = -1;
			for (int i = 0; i < tooltips.Count; i++) {
				TooltipLine line = tooltips[i];
				if (line.Mod == "Terraria" && line.Name.StartsWith("Tooltip")) {
					if (dmg.Length > 0) {
						line.Text = string.Format(line.Text, dmg);
					}
					last = i;
				}
			}
			if (last < 0) {
				return;
			}
			List<TooltipLine> add = new List<TooltipLine>();
			if (def.Damage.Length > 0) {
				add.Add(new TooltipLine(Mod, "GearScale", Language.GetTextValue("Mods.NotOriginal.Misc.CardScale")) { OverrideColor = Color.Gray });
			}
			if (def.Tier > 1) {
				if (Main.keyState.PressingShift()) {
					foreach (GearDef part in def.PartDefs) {
						AddPart(add, part, 1);
					}
				}
				else {
					add.Add(new TooltipLine(Mod, "GearShift", Language.GetTextValue("Mods.NotOriginal.Misc.GearShift")) { OverrideColor = Color.Gray });
				}
			}
			add.Insert(0, new TooltipLine(Mod, "GearTier", Language.GetTextValue("Mods.NotOriginal.Misc.GearTier", def.Tier)) { OverrideColor = new Color(255, 220, 120) });
			tooltips.InsertRange(last + 1, add);
		}

		void AddPart(List<TooltipLine> add, GearDef part, int depth) {
			string pad = new string(' ', depth * 3);
			add.Add(new TooltipLine(Mod, "GearPart" + part.Name, pad + "[i:" + part.ItemType + "] " + Lang.GetItemNameValue(part.ItemType)) { OverrideColor = new Color(255, 220, 120) });
			object[] dmg = new object[part.Damage.Length];
			for (int i = 0; i < dmg.Length; i++) {
				dmg[i] = SpellCardLoader.Scaled(part.Damage[i]);
			}
			string text = Language.GetTextValue("Mods.NotOriginal.Items." + part.Name + ".Tooltip");
			if (dmg.Length > 0) {
				text = string.Format(text, dmg);
			}
			foreach (string l in text.Split('\n')) {
				add.Add(new TooltipLine(Mod, "GearPart" + part.Name + add.Count, pad + "   " + l));
			}
			foreach (GearDef sub in part.PartDefs) {
				AddPart(add, sub, depth + 1);
			}
		}

		public override void AddRecipes() {
			Recipe r = CreateRecipe();
			if (def.Tier == 1) {
				r.AddRecipeGroup(SpellGearLoader.AnyCardGroup, 2);
				foreach (var (item, stack, name) in def.Mats) {
					if (item == -1) {
						r.AddIngredient(Mod.Find<ModItem>(name).Type, stack);
					}
					else if (item == -2) {
						r.AddRecipeGroup(name switch {
							"Wood" => RecipeGroupID.Wood,
							"IronBar" => RecipeGroupID.IronBar,
							_ => RecipeGroupID.Wood,
						}, stack);
					}
					else {
						r.AddIngredient(item, stack);
					}
				}
				r.AddTile(TileID.Anvils);
			}
			else {
				foreach (GearDef part in def.PartDefs) {
					r.AddIngredient(part.ItemType);
				}
				r.AddTile(TileID.TinkerersWorkbench);
			}
			r.Register();
		}
	}

	/// <summary>Adds one <see cref="SpellGear"/> per <see cref="GearDef"/>, and the "Any Spell Card" recipe group.</summary>
	public class SpellGearLoader : ModSystem
	{
		public static readonly GearDef[] Defs = new GearDef[(int)Gear.Count];
		public static int AnyCardGroup;

		public override void Load() {
			Dictionary<string, GearDef> byName = new Dictionary<string, GearDef>();
			foreach (GearDef d in SpellGearList.All) {
				Defs[(int)d.Id] = d;
				byName[d.Name] = d;
				SpellGear item = new SpellGear(d);
				Mod.AddContent(item);
				d.ItemType = item.Type;
			}
			foreach (GearDef d in SpellGearList.All) {
				d.PartDefs = System.Array.ConvertAll(d.Parts, p => byName[p]);
			}
		}

		public override void AddRecipeGroups() {
			List<int> cards = SpellCardLoader.Cards.ConvertAll(c => c.ItemType);
			RecipeGroup g = new RecipeGroup(() => Language.GetTextValue("Mods.NotOriginal.Misc.AnySpellCard"), cards.ToArray());
			AnyCardGroup = RecipeGroup.RegisterGroup("NotOriginal:AnySpellCard", g);
		}
	}
}
