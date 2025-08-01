using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace BetterTrophyChance.NPCs
{
    public class Everscream : GlobalNPC
    {
        public override bool AppliesToEntity(NPC entity, bool lateInstantiation)
        {
            if (entity.type == NPCID.Everscream)
            {
                return true;
            }
            else return false;
        }

        public override void OnKill(NPC npc)
        {
            //Increment kills counter
            DownedBossSystem.EverscreamKills += 1;

            //If it matches 3 kills exactly, drop a guaranteed trophy
            if (DownedBossSystem.EverscreamKills == ModContent.GetInstance<Config>().KillsBeforeGuaranteedDrop)
            {
                Item.NewItem(npc.GetSource_Death(), npc.position, ItemID.EverscreamTrophy);
            }
        }
    }
}