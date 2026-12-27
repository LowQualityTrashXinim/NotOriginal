using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using NotOriginal.Common.GlobalNPCs;
using NotOriginal.Common.Players;
using NotOriginal.Common.Utilities;
using NotOriginal.Content.Buffs.Gear;
using NotOriginal.Content.Items.Empowerments;

namespace NotOriginal.Common.Templates
{
	/// <summary>The three builds the playstyle items are made for. Any of them can be mixed.</summary>
	public enum Playstyle { Tank, LivingWeapon, Debuffer }

	/// <summary>Tooltip lines every playstyle item shares: its style, and what its keywords mean while Shift is held.</summary>
	public static class StyleTip
	{
		static readonly string[] Words = { "Thorns", "Barrier", "Might", "Tempo", "Reach", "Amount", "Potency", "Lasting" };

		public static Color ColorOf(Playstyle s) => s switch {
			Playstyle.Tank => new Color(150, 190, 235), Playstyle.LivingWeapon => new Color(255, 200, 110), _ => new Color(200, 140, 255),
		};

		public static string Text(string key, params object[] args) => Language.GetTextValue("Mods.NotOriginal.Style." + key, args);

		public static void Add(Mod mod, List<TooltipLine> lines, Playstyle style, int tier) {
			string all = "";
			foreach (TooltipLine l in lines) if (l.Mod == "Terraria" && l.Name.StartsWith("Tooltip")) all += l.Text + "\n";
			all = System.Text.RegularExpressions.Regex.Replace(all, @"\s+", " "); // a phrase may go on in the next line
			lines.Insert(1, new TooltipLine(mod, "Playstyle", Text(style.ToString())) { OverrideColor = ColorOf(style) });
			if (all.Contains("of your defense)")) lines.Add(new TooltipLine(mod, "StyleGrows", Text("ThornGrows")) { OverrideColor = Color.Gray });
			else if (all.Contains(" damage") && all.Contains("dealing ")) lines.Add(new TooltipLine(mod, "StyleGrows", Text("PowerGrows")) { OverrideColor = Color.Gray });
			if (all.Contains("nflict")) lines.Add(new TooltipLine(mod, "StyleDose", Text("Dose", Kit.Dose(Main.LocalPlayer, tier).ToString("0.#"))) { OverrideColor = Color.Gray });
			if (all.Contains("damage reduction")) lines.Add(new TooltipLine(mod, "StyleCap", Text("ResistCap")) { OverrideColor = Color.Gray });
			List<string> found = new();
			foreach (string w in Words) if (all.Contains(w)) found.Add(w);
			for (int i = 0; i < (int)Affliction.Count; i++) if (all.Contains(((Affliction)i).ToString())) found.Add(((Affliction)i).ToString());
			if (found.Count == 0) return;
			bool shift = Main.keyState.IsKeyDown(Microsoft.Xna.Framework.Input.Keys.LeftShift);
			if (!shift) lines.Add(new TooltipLine(mod, "StyleHint", Text("Hint")) { OverrideColor = Color.Gray });
			else foreach (string w in found) lines.Add(new TooltipLine(mod, "Style" + w, Text("Word." + w)) { OverrideColor = Color.Gray });
		}

		/// <summary>Rarity for a tier of 1 to 5.</summary>
		public static int Rarity(int tier) => tier switch { 1 => ItemRarityID.Green, 2 => ItemRarityID.Orange, 3 => ItemRarityID.Pink, 4 => ItemRarityID.Lime, _ => ItemRarityID.Red };
		public static int Silver(int tier) => tier switch { 1 => 40, 2 => 150, 3 => 400, 4 => 900, _ => 1800 };
	}

	/// <summary>An accessory for one of the playstyles. Built from <see cref="Utilities.Kit"/>; see <see cref="GearAccessory"/> for the hooks and upgrades.</summary>
	public abstract class StyleAccessory : GearAccessory
	{
		protected abstract Playstyle Style { get; }
		/// <summary>1 to 5: early, late pre-Hardmode, early Hardmode, after the mechanical bosses, endgame.</summary>
		protected abstract int Tier { get; }
		protected override int Rarity => StyleTip.Rarity(Tier);
		protected override int Silver => StyleTip.Silver(Tier);

		public override void ModifyTooltips(List<TooltipLine> tooltips) {
			StyleTip.Add(Mod, tooltips, Style, Tier);
			base.ModifyTooltips(tooltips);
		}
	}

	/// <summary>
	/// A held item: works while you hold it and for <see cref="Linger"/> ticks after you switch away, so you can weave it with a weapon.
	/// Using it sets off its active effect; all held items share one cooldown.
	/// </summary>
	public abstract class HeldTool : ModItem, IGear
	{
		public const int Linger = 300;

		protected abstract Playstyle Style { get; }
		protected abstract int Tier { get; }
		/// <summary>Seconds until any held item can be used again.</summary>
		protected abstract int Cooldown { get; }

		public override void SetDefaults() {
			Item.width = 32;
			Item.height = 32;
			Item.useStyle = ItemUseStyleID.HoldUp;
			Item.holdStyle = ItemHoldStyleID.HoldFront;
			Item.useTime = Item.useAnimation = 25;
			Item.noMelee = true;
			Item.UseSound = SoundID.Item4;
			Item.rare = StyleTip.Rarity(Tier);
			Item.value = Item.sellPrice(silver: StyleTip.Silver(Tier));
		}

		public override bool CanUseItem(Player player) => !player.HasBuff(ModContent.BuffType<ToolCooldown>());

		public override bool? UseItem(Player player) {
			if (player.whoAmI != Main.myPlayer || !player.ItemAnimationJustStarted) return true;
			if (Use(player)) player.AddBuff(ModContent.BuffType<ToolCooldown>(), Cooldown * 60);
			return true;
		}

		public override void ModifyTooltips(List<TooltipLine> tooltips) {
			StyleTip.Add(Mod, tooltips, Style, Tier);
			tooltips.Add(new TooltipLine(Mod, "ToolLinger", StyleTip.Text("Linger", Linger / 60)) { OverrideColor = Color.Gray });
		}

		/// <summary>The active effect. False if there was nothing to do, which costs no cooldown.</summary>
		protected abstract bool Use(Player p);

		// ------------------------------------------------------------------ hooks (while held)

		/// <summary>Stats, every tick.</summary>
		public virtual void UpdateHeld(Player p) { }
		public virtual void Late(Player p) { }
		public virtual void ModifyHit(Player p, NPC target, ref NPC.HitModifiers m, Projectile proj) { }
		public virtual void OnHit(Player p, NPC target, NPC.HitInfo hit, int dmg, Projectile proj) { }
		public virtual void OnKill(Player p, NPC target, NPC.HitInfo hit, Projectile proj) { }
		public virtual void OnSlay(Player p, NPC target) { }
		public virtual void ModifyHurt(Player p, ref Player.HurtModifiers m) { }
		public virtual void OnHurt(Player p, Player.HurtInfo info) { }
		public virtual bool Dodge(Player p, Player.HurtInfo info) => false;
		public virtual bool PreKill(Player p) => true;
		public virtual void OnDrink(Player p) { }
		public virtual void OnMana(Player p, Item item, int spent) { }
		public virtual void ModifyPotion(Player p, ref int heal) { }
	}

	/// <summary>A combat potion for one of the playstyles.</summary>
	public abstract class StylePotion : CombatPotion
	{
		protected abstract Playstyle Style { get; }
		protected abstract int Tier { get; }
		protected override int Rarity => StyleTip.Rarity(Tier);
		public override void ModifyTooltips(List<TooltipLine> tooltips) => StyleTip.Add(Mod, tooltips, Style, Tier);
	}

	/// <summary>The buff of a <see cref="StylePotion"/>.</summary>
	public abstract class StylePotionBuff : ModBuff, IGear
	{
		public sealed override void Update(Player player, ref int buffIndex) {
			player.GetModPlayer<GearPlayer>().active.Add(this);
			Apply(player);
		}

		/// <summary>Stats, every tick.</summary>
		protected virtual void Apply(Player p) { }
		public virtual void Late(Player p) { }
		public virtual void ModifyHit(Player p, NPC target, ref NPC.HitModifiers m, Projectile proj) { }
		public virtual void OnHit(Player p, NPC target, NPC.HitInfo hit, int dmg, Projectile proj) { }
		public virtual void OnKill(Player p, NPC target, NPC.HitInfo hit, Projectile proj) { }
		public virtual void OnSlay(Player p, NPC target) { }
		public virtual void ModifyHurt(Player p, ref Player.HurtModifiers m) { }
		public virtual void OnHurt(Player p, Player.HurtInfo info) { }
		public virtual bool Dodge(Player p, Player.HurtInfo info) => false;
		public virtual bool PreKill(Player p) => true;
		public virtual void OnDrink(Player p) { }
		public virtual void OnMana(Player p, Item item, int spent) { }
		public virtual void ModifyPotion(Player p, ref int heal) { }
	}

	/// <summary>
	/// An Empowerment for one of the playstyles, with the same hooks as <see cref="GearAccessory"/>. Its damage follows the
	/// world's progress (<see cref="Utilities.Kit.WorldTier"/>), so it never goes stale.
	/// </summary>
	public abstract class StyleEmpowerment : Empowerment, IGear
	{
		protected abstract Playstyle Style { get; }

		public sealed override void UpdateEmpowered(Player player) {
			player.GetModPlayer<GearPlayer>().active.Add(this);
			Update(player);
		}

		/// <summary>Damage shares shown in the tooltip as {0}, {1}...</summary>
		protected virtual float[] Shares => Array.Empty<float>();

		public override void ModifyTooltips(List<TooltipLine> tooltips) {
			object[] args = Array.ConvertAll(Shares, m => (object)Math.Max(1, (int)(Kit.Base(Kit.WorldTier()) * m)));
			foreach (TooltipLine line in tooltips) {
				if (args.Length > 0 && line.Mod == "Terraria" && line.Name.StartsWith("Tooltip")) line.Text = string.Format(line.Text, args);
			}
			base.ModifyTooltips(tooltips);
			StyleTip.Add(Mod, tooltips, Style, Kit.WorldTier());
		}

		/// <summary>Stats, every tick.</summary>
		protected virtual void Update(Player p) { }
		public virtual void Late(Player p) { }
		public virtual void ModifyHit(Player p, NPC target, ref NPC.HitModifiers m, Projectile proj) { }
		public virtual void OnHit(Player p, NPC target, NPC.HitInfo hit, int dmg, Projectile proj) { }
		public virtual void OnKill(Player p, NPC target, NPC.HitInfo hit, Projectile proj) { }
		public virtual void OnSlay(Player p, NPC target) { }
		public virtual bool Dodge(Player p, Player.HurtInfo info) => false;
		public virtual void OnDrink(Player p) { }
		public virtual void OnMana(Player p, Item item, int spent) { }
		public virtual void ModifyPotion(Player p, ref int heal) { }

		// Empowerment already has these three and EmpowermentPlayer calls them, so GearPlayer must not call them again.
		void IGear.ModifyHurt(Player p, ref Player.HurtModifiers m) { }
		void IGear.OnHurt(Player p, Player.HurtInfo info) { }
		bool IGear.PreKill(Player p) => true;
	}
}
