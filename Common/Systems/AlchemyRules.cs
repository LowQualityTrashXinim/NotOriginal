using Terraria;
using Terraria.ID;
using NotOriginal.Common.Global;

namespace NotOriginal.Common.Systems
{
	// Buff rules for the alchemy accessories, written on the stat system's On_AddBuff_Type.
	// An accessory switches a rule on for a tick by adding its instance to PlayerStatsHandle.list_AddBuff.
	// NPC overloads run for buffs on enemies the player last hit; Player overloads for buffs on the player.

	/// <summary>Ember Alembic: On Fire! you inflict becomes Hellfire.</summary>
	public class AlchemyRule_Ember : On_AddBuff_Type
	{
		public override void Modify_OnAdded(NPC npc, ref int type, ref int time) {
			if (type == BuffID.OnFire) type = BuffID.OnFire3;
		}
	}

	/// <summary>Rime Alembic: Frostburn you inflict becomes Frostbite.</summary>
	public class AlchemyRule_Rime : On_AddBuff_Type
	{
		public override void Modify_OnAdded(NPC npc, ref int type, ref int time) {
			if (type == BuffID.Frostburn) type = BuffID.Frostburn2;
		}
	}

	/// <summary>Venom Alembic: Poisoned you inflict becomes Venom.</summary>
	public class AlchemyRule_Venom : On_AddBuff_Type
	{
		public override void Modify_OnAdded(NPC npc, ref int type, ref int time) {
			if (type == BuffID.Poisoned) type = BuffID.Venom;
		}
	}

	/// <summary>Blight Alembic: Cursed Inferno and Ichor you inflict last twice as long.</summary>
	public class AlchemyRule_Blight : On_AddBuff_Type
	{
		public override void Modify_OnAdded(NPC npc, ref int type, ref int time) {
			if (type == BuffID.CursedInferno || type == BuffID.Ichor) time *= 2;
		}
	}

	/// <summary>Antidote Vial: poison on you turns into Regeneration for half as long.</summary>
	public class AlchemyRule_Antidote : On_AddBuff_Type
	{
		public override void Modify_OnAdded(Player player, ref int type, ref int time) {
			if (type == BuffID.Poisoned || type == BuffID.Venom) {
				type = BuffID.Regeneration;
				time /= 2;
			}
		}
	}

	/// <summary>Salamander Charm: fire debuffs can't be put on you.</summary>
	public class AlchemyRule_Fireproof : On_AddBuff_Type
	{
		public override bool DenyAdding(Player player, int type, int time) =>
			type == BuffID.OnFire || type == BuffID.OnFire3 || type == BuffID.Burning || type == BuffID.CursedInferno || type == BuffID.ShadowFlame;
	}

	/// <summary>Hearthstone Charm: cold debuffs can't be put on you.</summary>
	public class AlchemyRule_Coldproof : On_AddBuff_Type
	{
		public override bool DenyAdding(Player player, int type, int time) =>
			type == BuffID.Chilled || type == BuffID.Frozen || type == BuffID.Frostburn || type == BuffID.Frostburn2;
	}
}
