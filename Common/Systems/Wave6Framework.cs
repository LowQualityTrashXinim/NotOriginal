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
using NotOriginal.Content.Buffs;
using NotOriginal.Common.Players;
using NotOriginal.Content.Projectiles.Friendly;

namespace NotOriginal.Common.Systems
{
	// ====================================================================== wave 6 boss flags
	public enum W6Boss
	{
		Burrowmother, Lanternkeeper, Colossus, Mirrin, Clockwork, Heartbloom, Sovereign, Penumbra, Cartographer, Unwritten, Count
	}

	/// <summary>Defeated flags for the ten wave 6 bosses.</summary>
	public class Wave6Downed : ModSystem
	{
		public static bool[] downed = new bool[(int)W6Boss.Count];

		public static bool Downed(W6Boss boss) => downed[(int)boss];

		public static void Mark(W6Boss boss) => NPC.SetEventFlagCleared(ref downed[(int)boss], -1);

		public override void ClearWorld() => Array.Clear(downed);

		public override void SaveWorldData(TagCompound tag) {
			List<string> names = new List<string>();
			for (int i = 0; i < downed.Length; i++) {
				if (downed[i]) {
					names.Add(((W6Boss)i).ToString());
				}
			}
			tag["w6downed"] = names;
		}

		public override void LoadWorldData(TagCompound tag) {
			Array.Clear(downed);
			foreach (string name in tag.GetList<string>("w6downed")) {
				if (Enum.TryParse(name, out W6Boss boss) && boss < W6Boss.Count) {
					downed[(int)boss] = true;
				}
			}
		}

		public override void NetSend(BinaryWriter writer) {
			BitsByte a = new BitsByte();
			BitsByte b = new BitsByte();
			for (int i = 0; i < downed.Length; i++) {
				if (i < 8) {
					a[i] = downed[i];
				}
				else {
					b[i - 8] = downed[i];
				}
			}
			writer.Write(a);
			writer.Write(b);
		}

		public override void NetReceive(BinaryReader reader) {
			BitsByte a = reader.ReadByte();
			BitsByte b = reader.ReadByte();
			for (int i = 0; i < downed.Length; i++) {
				downed[i] = i < 8 ? a[i] : b[i - 8];
			}
		}
	}

	// ====================================================================== arena enrage
	/// <summary>
	/// Every boss in the mod has a home. Leave it mid-fight and the boss enrages: its projectiles and contact hits deal 50% more,
	/// and it glows red until you return. Arenas are registered in <see cref="ArenaRegistry"/>.
	/// </summary>
	public class BossArena : GlobalNPC
	{
		public static readonly Dictionary<int, Func<Player, bool>> Arenas = new Dictionary<int, Func<Player, bool>>();

		public override bool InstancePerEntity => true;

		public bool enraged;

		public override void PostAI(NPC npc) {
			if (!npc.boss || !Arenas.TryGetValue(npc.type, out Func<Player, bool> inArena) || npc.target < 0 || npc.target >= Main.maxPlayers) {
				return;
			}
			Player player = Main.player[npc.target];
			if (!player.active || player.dead) {
				return;
			}
			bool now = !inArena(player);
			if (now && !enraged && Main.netMode != NetmodeID.Server && player.whoAmI == Main.myPlayer) {
				Main.NewText(Language.GetTextValue("Mods.NotOriginal.Misc.Enraged", npc.GivenOrTypeName), 255, 90, 70);
			}
			enraged = now;
		}

		public override void ModifyHitPlayer(NPC npc, Player target, ref Player.HurtModifiers modifiers) {
			if (enraged) {
				modifiers.SourceDamage *= 1.5f;
			}
		}

		public override void DrawEffects(NPC npc, ref Color drawColor) {
			if (enraged) {
				drawColor = Color.Lerp(drawColor, new Color(255, 70, 50), 0.35f + 0.15f * (float)Math.Sin(Main.GlobalTimeWrappedHourly * 8f));
				if (Main.rand.NextBool(4)) {
					Dust.NewDustDirect(npc.position, npc.width, npc.height, DustID.LifeDrain, 0, -2f, 100, default, 1.1f).noGravity = true;
				}
			}
		}
	}

	public class BossArenaProjectile : GlobalProjectile
	{
		public override void OnSpawn(Projectile projectile, IEntitySource source) {
			if (projectile.hostile && source is EntitySource_Parent { Entity: NPC npc } && npc.TryGetGlobalNPC(out BossArena arena) && arena.enraged) {
				projectile.damage = (int)(projectile.damage * 1.5f);
			}
		}
	}

	// ====================================================================== resonance
	public enum ResonancePerk
	{
		/// <summary>Hits echo for 30% a moment later.</summary>
		Echo,
		/// <summary>Hits set enemies ablaze (Hellfire).</summary>
		Ignite,
		/// <summary>Hits chill non-boss enemies.</summary>
		Frost,
		/// <summary>Hits release two seeking shards (once every third of a second).</summary>
		Shards,
		/// <summary>Every fourth use fires an extra shot.</summary>
		Volley,
		/// <summary>Hits heal 1 life (once every third of a second).</summary>
		Vamp,
		/// <summary>+10% critical strike chance with the weapon.</summary>
		Crit,
		/// <summary>+12% attack speed with the weapon.</summary>
		Haste,
		/// <summary>+1 minion slot while held.</summary>
		Slots,
	}

	/// <summary>
	/// Resonance: a weapon gains an extra effect while a partner item is in your inventory or equipped.
	/// Inspired by the synergy system of the author's other mod; this is an independent implementation.
	/// </summary>
	public static class Resonance
	{
		public static readonly Dictionary<int, List<(int partner, ResonancePerk perk)>> Table = new Dictionary<int, List<(int, ResonancePerk)>>();

		public static void Add(int weapon, int partner, ResonancePerk perk) {
			if (!Table.TryGetValue(weapon, out var list)) {
				Table[weapon] = list = new List<(int, ResonancePerk)>();
			}
			list.Add((partner, perk));
		}

		public static bool Owns(Player player, int type) {
			if (player.HasItem(type)) {
				return true;
			}
			for (int i = 0; i < player.armor.Length; i++) {
				if (player.armor[i].type == type) {
					return true;
				}
			}
			return false;
		}

		public static bool Active(Player player, int weapon, ResonancePerk perk) {
			if (weapon <= 0 || !Table.TryGetValue(weapon, out var list)) {
				return false;
			}
			foreach (var (partner, p) in list) {
				if (p == perk && Owns(player, partner)) {
					return true;
				}
			}
			return false;
		}
	}

	public class ResonanceGlobalItem : GlobalItem
	{
		public override bool AppliesToEntity(Item entity, bool lateInstantiation) => lateInstantiation && Resonance.Table.ContainsKey(entity.type);

		public override void ModifyTooltips(Item item, List<TooltipLine> tooltips) {
			Player player = Main.LocalPlayer;
			int i = 0;
			foreach (var (partner, perk) in Resonance.Table[item.type]) {
				bool on = Resonance.Owns(player, partner);
				string text = $"[i:{partner}] " + Language.GetTextValue("Mods.NotOriginal.Resonance.Label") + " " + Language.GetTextValue("Mods.NotOriginal.Resonance." + perk);
				tooltips.Add(new TooltipLine(Mod, "Resonance" + i++, text) { OverrideColor = on ? new Color(255, 210, 120) : new Color(130, 130, 140) });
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
			return true;
		}
	}

	/// <summary>Remembers which item a projectile came from, so its hits can use that item's Resonance.</summary>
	public class ResonanceGlobalProjectile : GlobalProjectile
	{
		public override bool InstancePerEntity => true;

		public int sourceItem;

		public override void OnSpawn(Projectile projectile, IEntitySource source) {
			if (source is EntitySource_ItemUse use && use.Item != null) {
				sourceItem = use.Item.type;
			}
			else if (source is EntitySource_Parent { Entity: Projectile parent } && parent.TryGetGlobalProjectile(out ResonanceGlobalProjectile g)) {
				sourceItem = g.sourceItem;
			}
		}
	}

	public class ResonancePlayer : ModPlayer
	{
		public int volleyCounter;
		private int hitCooldown;
		private int echoCooldown;

		public override void PostUpdateEquips() {
			Item held = Player.HeldItem;
			if (held == null || held.IsAir || !Resonance.Table.ContainsKey(held.type)) {
				return;
			}
			if (Resonance.Active(Player, held.type, ResonancePerk.Crit)) {
				Player.GetCritChance(held.DamageType) += 10;
			}
			if (Resonance.Active(Player, held.type, ResonancePerk.Haste)) {
				Player.GetAttackSpeed(held.DamageType) += 0.12f;
			}
			if (Resonance.Active(Player, held.type, ResonancePerk.Slots)) {
				Player.maxMinions += 1;
			}
		}

		public override void PostUpdate() {
			if (hitCooldown > 0) hitCooldown--;
			if (echoCooldown > 0) echoCooldown--;
		}

		public override void OnHitNPCWithItem(Item item, NPC target, NPC.HitInfo hit, int damageDone) => OnHit(item.type, target, hit, item.DamageType, Player.GetSource_ItemUse(item));

		public override void OnHitNPCWithProj(Projectile proj, NPC target, NPC.HitInfo hit, int damageDone) {
			if (proj.TryGetGlobalProjectile(out ResonanceGlobalProjectile g) && g.sourceItem > 0 && !Wave5Player.IsEffectProjectile(proj)
				&& proj.type != ModContent.ProjectileType<SeekerShard>()) {
				OnHit(g.sourceItem, target, hit, proj.DamageType, proj.GetSource_FromThis());
			}
		}

		private void OnHit(int weapon, NPC target, NPC.HitInfo hit, DamageClass damageClass, IEntitySource src) {
			if (Player.whoAmI != Main.myPlayer || !Resonance.Table.ContainsKey(weapon)) {
				return;
			}
			if (Resonance.Active(Player, weapon, ResonancePerk.Ignite)) {
				target.AddBuff(BuffID.OnFire3, 180);
			}
			if (Resonance.Active(Player, weapon, ResonancePerk.Frost) && !target.boss) {
				target.AddBuff(ModContent.BuffType<Chilled>(), 120);
			}
			if (echoCooldown <= 0 && Resonance.Active(Player, weapon, ResonancePerk.Echo)) {
				echoCooldown = 10;
				Projectile p = Projectile.NewProjectileDirect(src, target.Center, Vector2.Zero, ModContent.ProjectileType<EchoStrike>(),
					Math.Max(1, (int)(hit.Damage * 0.3f)), 0f, Player.whoAmI, target.whoAmI);
				p.DamageType = damageClass;
			}
			if (hitCooldown <= 0) {
				bool any = false;
				if (Resonance.Active(Player, weapon, ResonancePerk.Shards)) {
					any = true;
					for (int i = 0; i < 2; i++) {
						Projectile p = Projectile.NewProjectileDirect(src, target.Center, Main.rand.NextVector2CircularEdge(7f, 7f), ModContent.ProjectileType<SeekerShard>(),
							Math.Max(1, (int)(hit.Damage * 0.35f)), 0f, Player.whoAmI);
						p.DamageType = damageClass;
					}
				}
				if (Resonance.Active(Player, weapon, ResonancePerk.Vamp) && Player.statLife < Player.statLifeMax2) {
					any = true;
					Player.statLife++;
					Player.HealEffect(1);
				}
				if (any) {
					hitCooldown = 20;
				}
			}
		}
	}
}
