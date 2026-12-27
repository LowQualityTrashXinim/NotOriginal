using System;
using System.Collections.Generic;
using System.IO;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using Terraria.ModLoader.IO;
using NotOriginal.Common.Templates;
using NotOriginal.Common.Utils;
using NotOriginal.Content.Items.SpellCards;
using NotOriginal.Common.Effects;

namespace NotOriginal.Common.Systems
{
	/// <summary>The runes etched into one weapon (item types, 0 = empty slot). Saved by name so it survives mod updates.</summary>
	public class RuneGlobalItem : GlobalItem
	{
		public const int Slots = 3;
		public int[] runes = new int[Slots];

		public override bool InstancePerEntity => true;

		public static bool Etchable(Item item) =>
			item.damage > 0 && !item.consumable && !item.accessory && item.ammo == AmmoID.None && item.useStyle != ItemUseStyleID.None
			&& item.pick == 0 && item.axe == 0 && item.hammer == 0 && item.ModItem is not SpellCard && item.ModItem is not Rune;

		public override bool AppliesToEntity(Item entity, bool lateInstantiation) => lateInstantiation && Etchable(entity);

		public override GlobalItem Clone(Item from, Item to) {
			RuneGlobalItem c = (RuneGlobalItem)base.Clone(from, to);
			c.runes = (int[])runes.Clone();
			return c;
		}

		public int Count {
			get {
				int n = 0;
				foreach (int r in runes) if (r > 0) n++;
				return n;
			}
		}

		public IEnumerable<Rune> Etched() {
			foreach (int r in runes) {
				if (r > 0 && ItemLoader.GetItem(r) is Rune rune) yield return rune;
			}
		}

		public override void ModifyTooltips(Item item, List<TooltipLine> tooltips) {
			if (Count == 0) return;
			tooltips.Add(new TooltipLine(Mod, "RuneHeader", Language.GetTextValue("Mods.NotOriginal.Rune.Header", Count, Slots)) { OverrideColor = new Color(170, 200, 255) });
			int i = 0;
			foreach (Rune r in Etched()) {
				string effect = Language.GetTextValue("Mods.NotOriginal.Items." + r.Name + ".Tooltip");
				tooltips.Add(new TooltipLine(Mod, "Rune" + i++, Utilities.TextWrap.Wrap($"[i:{r.Type}] {Lang.GetItemNameValue(r.Type)}: {Utilities.TextWrap.Join(effect)}")) { OverrideColor = new Color(200, 215, 255) });
			}
		}

		public override void SaveData(Item item, TagCompound tag) {
			var names = new List<string>();
			foreach (int r in runes) {
				if (r > 0 && ItemLoader.GetItem(r) is ModItem m) names.Add(m.FullName);
			}
			if (names.Count > 0) tag["runes"] = names;
		}

		public override void LoadData(Item item, TagCompound tag) {
			runes = new int[Slots];
			int i = 0;
			foreach (string name in tag.GetList<string>("runes")) {
				if (i < Slots && ModContent.TryFind(name, out ModItem m)) runes[i++] = m.Type;
			}
		}

		public override void NetSend(Item item, BinaryWriter writer) {
			foreach (int r in runes) writer.Write(r);
		}

		public override void NetReceive(Item item, BinaryReader reader) {
			for (int i = 0; i < Slots; i++) runes[i] = reader.ReadInt32();
		}
	}

	/// <summary>Etching and removing runes (right-click a rune / the Runebreaker Chisel; it acts on the selected hotbar weapon).</summary>
	public static class RuneEtching
	{
		public static Item Target(Player p) => p.inventory[p.selectedItem];

		public static bool CanEtch(Player p, int rune, out string why) {
			Item w = Target(p);
			if (w == null || w.IsAir || !w.TryGetGlobalItem(out RuneGlobalItem g)) {
				why = Language.GetTextValue("Mods.NotOriginal.Rune.NoWeapon");
				return false;
			}
			string name = w.Name;
			if (Array.IndexOf(g.runes, rune) >= 0) {
				why = Language.GetTextValue("Mods.NotOriginal.Rune.Already", name);
				return false;
			}
			if (g.Count >= RuneGlobalItem.Slots) {
				why = Language.GetTextValue("Mods.NotOriginal.Rune.Full", name);
				return false;
			}
			why = Language.GetTextValue("Mods.NotOriginal.Rune.Etch", name, g.Count, RuneGlobalItem.Slots);
			return true;
		}

		public static void Etch(Player p, int rune) {
			if (!CanEtch(p, rune, out _)) return;
			RuneGlobalItem g = Target(p).GetGlobalItem<RuneGlobalItem>();
			int slot = Array.IndexOf(g.runes, 0);
			g.runes[slot] = rune;
			SoundEngine.PlaySound(SoundID.Item37, p.Center);
			SoundEngine.PlaySound(SoundID.Item4 with { Pitch = 0.4f, Volume = 0.6f }, p.Center);
			for (int i = 0; i < 20; i++) Dust.NewDustPerfect(p.Center, DustID.BlueCrystalShard, Main.rand.NextVector2Circular(4f, 4f), 0, default, 1.3f).noGravity = true;
			p.GetModPlayer<RunePlayer>().Refresh();
		}

		/// <summary>Takes every rune out of the selected weapon and gives them back.</summary>
		public static bool Strip(Player p) {
			Item w = Target(p);
			if (w == null || w.IsAir || !w.TryGetGlobalItem(out RuneGlobalItem g) || g.Count == 0) return false;
			for (int i = 0; i < RuneGlobalItem.Slots; i++) {
				if (g.runes[i] > 0) p.QuickSpawnItem(p.GetSource_Misc("RuneChisel"), g.runes[i]);
				g.runes[i] = 0;
			}
			SoundEngine.PlaySound(SoundID.Item52, p.Center);
			p.GetModPlayer<RunePlayer>().Refresh();
			return true;
		}
	}

	/// <summary>Runs the held weapon's runes.</summary>
	public class RunePlayer : ModPlayer
	{
		readonly Rune[] active = new Rune[RuneGlobalItem.Slots];
		readonly RuneState[] states = new RuneState[RuneGlobalItem.Slots];
		Item lastItem;
		int lastType;

		public void Refresh() {
			lastItem = null;
		}

		void Sync() {
			Item held = Player.HeldItem;
			if (held == lastItem && held.type == lastType) return;
			lastItem = held;
			lastType = held.type;
			Array.Clear(active);
			for (int i = 0; i < states.Length; i++) states[i] = new RuneState();
			if (held.IsAir || !held.TryGetGlobalItem(out RuneGlobalItem g)) return;
			for (int i = 0; i < RuneGlobalItem.Slots; i++) {
				active[i] = g.runes[i] > 0 ? ItemLoader.GetItem(g.runes[i]) as Rune : null;
			}
		}

		bool Held(Item item) => item != null && item == Player.HeldItem;

		bool FromHeld(Projectile proj) => proj != null && proj.owner == Player.whoAmI && Player.HeldItem.type > ItemID.None && proj.Check_ItemTypeSource(Player.HeldItem.type);

		public override void PostUpdateEquips() {
			Sync();
			for (int i = 0; i < active.Length; i++) {
				if (states[i] != null && states[i].CD > 0) states[i].CD--;
				using (Fx.As(Player, active[i])) active[i]?.UpdateHeld(Player, Player.HeldItem, states[i]);
			}
		}

		public override void ModifyWeaponDamage(Item item, ref StatModifier damage) {
			if (!Held(item)) return;
			for (int i = 0; i < active.Length; i++) active[i]?.ModifyDamage(Player, item, ref damage, states[i]);
		}

		public override void ModifyWeaponCrit(Item item, ref float crit) {
			if (!Held(item)) return;
			for (int i = 0; i < active.Length; i++) active[i]?.ModifyCrit(Player, item, ref crit, states[i]);
		}

		public override float UseSpeedMultiplier(Item item) {
			if (!Held(item)) return 1f;
			float mult = 1f;
			for (int i = 0; i < active.Length; i++) active[i]?.UseSpeed(Player, item, ref mult, states[i]);
			return mult;
		}

		public override void ModifyManaCost(Item item, ref float reduce, ref float mult) {
			if (!Held(item)) return;
			for (int i = 0; i < active.Length; i++) active[i]?.ManaCost(Player, item, ref reduce, ref mult, states[i]);
		}

		public override bool CanConsumeAmmo(Item weapon, Item ammo) {
			if (!Held(weapon)) return true;
			for (int i = 0; i < active.Length; i++) {
				if (active[i] != null && active[i].SaveAmmo(Player, weapon, states[i])) return false;
			}
			return true;
		}

		public override void ModifyHitNPCWithItem(Item item, NPC target, ref NPC.HitModifiers modifiers) {
			if (!Held(item)) return;
			for (int i = 0; i < active.Length; i++) active[i]?.ModifyHit(Player, target, null, ref modifiers, states[i]);
		}

		public override void ModifyHitNPCWithProj(Projectile proj, NPC target, ref NPC.HitModifiers modifiers) {
			if (!FromHeld(proj)) return;
			for (int i = 0; i < active.Length; i++) active[i]?.ModifyHit(Player, target, proj, ref modifiers, states[i]);
		}

		void Hit(NPC target, Projectile proj, NPC.HitInfo hit, int dmg) {
			for (int i = 0; i < active.Length; i++) using (Fx.As(Player, active[i], true, target)) active[i]?.OnHit(Player, target, proj, hit, dmg, states[i]);
			if (target.life <= 0 && !target.SpawnedFromStatue && target.lifeMax > 5) {
				for (int i = 0; i < active.Length; i++) using (Fx.As(Player, active[i], true, target)) active[i]?.OnKill(Player, target, proj, dmg, states[i]);
			}
		}

		public override void OnHitNPCWithItem(Item item, NPC target, NPC.HitInfo hit, int damageDone) {
			if (Held(item)) Hit(target, null, hit, damageDone);
		}

		public override void OnHitNPCWithProj(Projectile proj, NPC target, NPC.HitInfo hit, int damageDone) {
			if (FromHeld(proj)) Hit(target, proj, hit, damageDone);
		}

		public override bool Shoot(Item item, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback) {
			if (Held(item)) {
				for (int i = 0; i < active.Length; i++) using (Fx.As(Player, active[i])) active[i]?.Shoot(Player, item, source, position, velocity, type, damage, knockback, states[i]);
			}
			return true;
		}

		public override void ModifyHurt(ref Player.HurtModifiers modifiers) {
			for (int i = 0; i < active.Length; i++) active[i]?.ModifyHurt(Player, ref modifiers, states[i]);
		}

		public override void PostHurt(Player.HurtInfo info) {
			for (int i = 0; i < active.Length; i++) using (Fx.As(Player, active[i], true)) active[i]?.OnHurt(Player, info, states[i]);
		}
	}
}

namespace NotOriginal.Common.Systems
{
	/// <summary>"Any" bar groups for the ores that have a world alternative (used by rune recipes).</summary>
	public class RuneRecipeGroups : ModSystem
	{
		public override void AddRecipeGroups() {
			Register("CopperBar", ItemID.CopperBar, ItemID.TinBar);
			Register("GoldBar", ItemID.GoldBar, ItemID.PlatinumBar);
			Register("AdamantiteBar", ItemID.AdamantiteBar, ItemID.TitaniumBar);
		}

		static void Register(string name, params int[] items) {
			RecipeGroup.RegisterGroup("NotOriginal:" + name, new RecipeGroup(() => Language.GetTextValue("LegacyMisc.37") + " " + Lang.GetItemNameValue(items[0]), items));
		}
	}
}

namespace NotOriginal.Common.Systems
{
	/// <summary>Evil-biome groups so no rune is locked to one world evil.</summary>
	public class RuneEvilGroups : ModSystem
	{
		public override void AddRecipeGroups() {
			RecipeGroup.RegisterGroup("NotOriginal:EvilBar", new RecipeGroup(() => Language.GetTextValue("LegacyMisc.37") + " " + Lang.GetItemNameValue(ItemID.DemoniteBar), ItemID.DemoniteBar, ItemID.CrimtaneBar));
			RecipeGroup.RegisterGroup("NotOriginal:EvilChunk", new RecipeGroup(() => Language.GetTextValue("LegacyMisc.37") + " " + Lang.GetItemNameValue(ItemID.RottenChunk), ItemID.RottenChunk, ItemID.Vertebrae));
		}
	}
}
