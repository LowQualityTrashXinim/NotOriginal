using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.ModLoader;
using Terraria.ModLoader.IO;
using NotOriginal.Content.Buffs;
using NotOriginal.Content.Items.Empowerments;
using NotOriginal.Content.Items.SpellCards;
using NotOriginal.Common.Effects;

namespace NotOriginal.Common.Players
{
	/// <summary>
	/// Runs Empowerments: every tick, favorited Empowerment items in the inventory (hotbar first, then left to right) are
	/// switched on while there is power left for them. A second copy of the same empowerment does nothing.
	/// Power starts at 1 and goes up to 12 with Empowerment Orbs; at 12, an orb gives +1 for 10 minutes instead.
	/// </summary>
	public class EmpowermentPlayer : ModPlayer
	{
		public const int MaxPower = 12;

		/// <summary>Permanent power (1 to 12), saved with the player.</summary>
		public int power = 1;

		/// <summary>Bosses this player has helped defeat (saved). Power can only be raised to 1 + this count.</summary>
		public readonly HashSet<string> bossesBeaten = new HashSet<string>();

		/// <summary>The most power Empowerment Orbs can raise you to right now.</summary>
		public int PowerLimit => System.Math.Min(MaxPower, 1 + bossesBeaten.Count);

		readonly List<Empowerment> active = new List<Empowerment>();
		readonly HashSet<int> activeTypes = new HashSet<int>();

		public IReadOnlyList<Empowerment> Active => active;
		public int Used { get; private set; }
		public int Capacity => power + (Player.HasBuff(ModContent.BuffType<Overempowered>()) ? 1 : 0);
		public int Free => Capacity - Used;

		public bool IsActive(Item item) => item.ModItem is Empowerment e && active.Contains(e);
		public bool HasActiveType(int type) => activeTypes.Contains(type);
		public bool Has<T>() where T : Empowerment => activeTypes.Contains(ModContent.ItemType<T>());

		public override void ResetEffects() {
			active.Clear();
			activeTypes.Clear();
			Used = 0;
			int capacity = Capacity;
			for (int i = 0; i < 50; i++) {
				Item it = Player.inventory[i];
				if (!it.favorited || it.ModItem is not Empowerment e || activeTypes.Contains(it.type) || Used + e.Cost > capacity) {
					continue;
				}
				active.Add(e);
				activeTypes.Add(it.type);
				Used += e.Cost;
			}
		}

		public override void SaveData(TagCompound tag) {
			tag["power"] = power;
			tag["bosses"] = new List<string>(bossesBeaten);
		}

		public override void LoadData(TagCompound tag) {
			power = Terraria.Utils.Clamp(tag.GetInt("power"), 1, MaxPower);
			bossesBeaten.Clear();
			foreach (string b in tag.GetList<string>("bosses")) bossesBeaten.Add(b);
		}

		/// <summary>A name for each boss: segments and twins count as one boss.</summary>
		public static string BossKey(NPC npc) {
			int type = npc.type switch {
				Terraria.ID.NPCID.EaterofWorldsBody or Terraria.ID.NPCID.EaterofWorldsTail => Terraria.ID.NPCID.EaterofWorldsHead,
				Terraria.ID.NPCID.Spazmatism => Terraria.ID.NPCID.Retinazer,
				_ => npc.realLife >= 0 && npc.realLife != npc.whoAmI ? Main.npc[npc.realLife].type : npc.type,
			};
			return type < Terraria.ID.NPCID.Count ? "Terraria/" + Terraria.ID.NPCID.Search.GetName(type) : NPCLoader.GetNPC(type).FullName;
		}

		// ------------------------------------------------------------------ forwarding

		public override void PostUpdateEquips() {
			foreach (Empowerment e in active) using (Fx.As(Player, e.Type)) e.UpdateEmpowered(Player);
		}

		public override void PostUpdate() {
			foreach (Empowerment e in active) using (Fx.As(Player, e.Type)) e.PostUpdate(Player);
		}

		public override void ModifyHitNPCWithItem(Item item, NPC target, ref NPC.HitModifiers modifiers) {
			foreach (Empowerment e in active) e.ModifyHit(Player, target, ref modifiers, item, null);
		}

		public override void ModifyHitNPCWithProj(Projectile proj, NPC target, ref NPC.HitModifiers modifiers) {
			foreach (Empowerment e in active) e.ModifyHit(Player, target, ref modifiers, null, proj);
		}

		public override void OnHitNPCWithItem(Item item, NPC target, NPC.HitInfo hit, int damageDone) => OnHit(target, hit, damageDone, item, null);

		public override void OnHitNPCWithProj(Projectile proj, NPC target, NPC.HitInfo hit, int damageDone) => OnHit(target, hit, damageDone, null, proj);

		void OnHit(NPC target, NPC.HitInfo hit, int damageDone, Item item, Projectile proj) {
			if (Player.whoAmI != Main.myPlayer) {
				return;
			}
			// Copy: an effect may spawn projectiles whose hits come back here, but never change the list.
			foreach (Empowerment e in active) using (Fx.As(Player, e.Type, true, target)) e.OnHit(Player, target, hit, damageDone, item, proj);
			if (target.life <= 0) {
				foreach (Empowerment e in active) using (Fx.As(Player, e.Type, true, target)) e.OnKill(Player, target);
			}
		}

		public override void ModifyHurt(ref Player.HurtModifiers modifiers) {
			foreach (Empowerment e in active) e.ModifyHurt(Player, ref modifiers);
		}

		public override void OnHurt(Player.HurtInfo info) {
			foreach (Empowerment e in active) using (Fx.As(Player, e.Type, true)) e.OnHurt(Player, info);
		}

		public override bool FreeDodge(Player.HurtInfo info) {
			foreach (Empowerment e in active) {
				bool dodged;
				using (Fx.As(Player, e.Type)) dodged = e.FreeDodge(Player, info);
				if (!dodged) continue;
				Fx.Trigger(Player, e.Type);
				return true;
			}
			return false;
		}

		public override bool PreKill(double damage, int hitDirection, bool pvp, ref bool playSound, ref bool genDust, ref PlayerDeathReason damageSource) {
			foreach (Empowerment e in active) {
				bool dies;
				using (Fx.As(Player, e.Type, true)) dies = e.PreKill(Player);
				if (!dies) return false;
			}
			return true;
		}

		public override void ModifyWeaponDamage(Item item, ref StatModifier damage) {
			foreach (Empowerment e in active) e.ModifyWeaponDamage(Player, item, ref damage);
		}

		public override void GetHealLife(Item item, bool quickHeal, ref int healValue) {
			foreach (Empowerment e in active) e.ModifyHealLife(Player, item, ref healValue);
		}

		public override bool Shoot(Item item, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback) {
			if (Player.whoAmI == Main.myPlayer && item.ModItem is not SpellCard) {
				foreach (Empowerment e in active) using (Fx.As(Player, e.Type)) e.OnShoot(Player, item, source, position, velocity, type, damage, knockback);
			}
			return true;
		}

		public override bool CanConsumeAmmo(Item weapon, Item ammo) {
			foreach (Empowerment e in active) {
				if (!e.CanConsumeAmmo(Player, weapon, ammo)) return false;
			}
			return true;
		}

		public override void OnRespawn() {
			foreach (Empowerment e in active) using (Fx.As(Player, e.Type, true)) e.OnRespawn(Player);
		}

		// Spell cards (called from SpellGearPlayer.UseCard).
		public void CardCast(CardDef card) {
			foreach (Empowerment e in active) using (Fx.As(Player, e.Type, true)) e.OnCardCast(Player, card);
		}

		public float CardCooldown(CardDef card, float seconds) {
			foreach (Empowerment e in active) e.ModifyCardCooldown(Player, card, ref seconds);
			return seconds;
		}

		public float CardDamage(CardDef card) {
			float mult = 1f;
			foreach (Empowerment e in active) e.ModifyCardDamage(Player, card, ref mult);
			return mult;
		}
	}
}
