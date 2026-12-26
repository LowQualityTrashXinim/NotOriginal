using Terraria;
using Terraria.ModLoader;

namespace NotOriginal.Common.Templates
{
	/// <summary>
	/// Something the player wears, holds, drank or switched on that reacts to hits. <see cref="Players.GearPlayer"/> calls
	/// these for everything added to its list this tick (accessories, held tools, potion buffs, empowerments).
	/// </summary>
	public interface IGear
	{
		void Late(Player p);
		void ModifyHit(Player p, NPC target, ref NPC.HitModifiers m, Projectile proj);
		void OnHit(Player p, NPC target, NPC.HitInfo hit, int dmg, Projectile proj);
		void OnKill(Player p, NPC target, NPC.HitInfo hit, Projectile proj);
		/// <summary>Any kill of yours, including those by passive attacks and afflictions.</summary>
		void OnSlay(Player p, NPC target);
		void ModifyHurt(Player p, ref Player.HurtModifiers m);
		void OnHurt(Player p, Player.HurtInfo info);
		bool Dodge(Player p, Player.HurtInfo info);
		bool PreKill(Player p);
		/// <summary>After drinking a healing potion.</summary>
		void OnDrink(Player p);
		void OnMana(Player p, Item item, int spent);
		void ModifyPotion(Player p, ref int heal);
	}
}
