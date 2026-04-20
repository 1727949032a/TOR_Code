using System;
using System.Collections.Generic;
using System.Linq;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.Core;
using TaleWorlds.LinQuick;
using TaleWorlds.Localization;
using TaleWorlds.SaveSystem;
using TOR_Core.Extensions;
using TOR_Core.Utilities;

namespace TOR_Core.Items.InventoryUseScripts
{
	// Token: 0x020000E8 RID: 232
	public class SkillBookScript : BaseInventoryUseScript
	{
		// Token: 0x060005ED RID: 1517 RVA: 0x0002F3A8 File Offset: 0x0002D5A8
		public SkillBookScript(string[] arguments)
			: base(arguments)
		{
			bool flag = arguments.Count<string>() >= 3;
			if (!flag)
			{
				throw new ArgumentException("SkillBookScript requires at least 3 arguments: SkillId, XP amount, and learning time in hours.");
			}
			this._skillId = arguments[0];
			bool flag2 = Campaign.Current.ObjectManager.GetObject<SkillObject>(this._skillId) == null;
			if (flag2)
			{
				throw new ArgumentException("SkillBookScript failed to find skill with ID: " + this._skillId + ".");
			}
			bool flag3 = !int.TryParse(arguments[1], out this._xpAmount);
			if (flag3)
			{
				throw new ArgumentException("SkillBookScript failed to parse XP amount from argument: " + arguments[1] + ".");
			}
			bool flag4 = !int.TryParse(arguments[2], out this._learningTime);
			if (flag4)
			{
				throw new ArgumentException("SkillBookScript failed to parse learning time from argument: " + arguments[2] + ".");
			}
			this._elapsedHours = 0;
		}

		// Token: 0x060005EE RID: 1518 RVA: 0x0002F485 File Offset: 0x0002D685
		public override void OnDailyTick(MobileParty party)
		{
		}

		// Token: 0x060005EF RID: 1519 RVA: 0x0002F488 File Offset: 0x0002D688
		public override void OnHourlyTick(MobileParty party)
		{
			this._elapsedHours++;
			bool flag = this._elapsedHours > this._learningTime;
			if (flag)
			{
				InventoryUseScriptsCampaignBehavior.Instance.RemoveScriptFromParty(party, this);
				TORCommon.Say(string.Format("Finished reading skill book for {0}. Gained {1} XP in total.", this._skillId, this._xpAmount));
			}
			else
			{
				SkillObject @object = Campaign.Current.ObjectManager.GetObject<SkillObject>(this._skillId);
				bool flag2 = @object != null;
				if (flag2)
				{
					Hero leaderHero = party.LeaderHero;
					if (leaderHero != null)
					{
						leaderHero.AddSkillXp(@object, (float)(this._xpAmount / this._learningTime));
					}
					TORCommon.Say(string.Format("Gained {0} XP in {1}.", this._xpAmount / this._learningTime, @object.Name));
				}
			}
		}

		// Token: 0x060005F0 RID: 1520 RVA: 0x0002F554 File Offset: 0x0002D754
		public override void OnUse(MobileParty userParty, ItemObject item)
		{
			List<ItemTrait> traits = item.GetTraits();
			int num = ((traits != null) ? traits.Count : 1);
			int num2 = ((num > 1) ? num : 1);
			ScriptUseData scriptUseData = InventoryUseScriptsCampaignBehavior.Instance._usages.WhereQ((ScriptUseData x) => x.heroId == userParty.LeaderHero.StringId && x.itemId == item.StringId).FirstOrDefault<ScriptUseData>();
			bool flag = scriptUseData != null && scriptUseData.usages >= num2;
			if (flag)
			{
				string[] array = new string[6];
				int num3 = 0;
				TextObject name = item.Name;
				array[num3] = ((name != null) ? name.ToString() : null);
				array[1] = " has already been used ";
				array[2] = num2.ToString();
				array[3] = " time(s) by ";
				int num4 = 4;
				TextObject name2 = userParty.LeaderHero.Name;
				array[num4] = ((name2 != null) ? name2.ToString() : null);
				array[5] = ".";
				TORCommon.Say(string.Concat(array));
			}
			else
			{
				bool flag2 = InventoryUseScriptsCampaignBehavior.Instance.TryAddScriptToParty(userParty, this);
				if (flag2)
				{
					TORCommon.Say("Started reading skill book for " + this._skillId + ".");
				}
				else
				{
					TORCommon.Say("Already reading a skill book. Finish it before starting a new one.");
				}
			}
		}

		// Token: 0x04000296 RID: 662
		[SaveableField(1)]
		private string _skillId;

		// Token: 0x04000297 RID: 663
		[SaveableField(2)]
		private int _xpAmount;

		// Token: 0x04000298 RID: 664
		[SaveableField(3)]
		private int _learningTime;

		// Token: 0x04000299 RID: 665
		[SaveableField(4)]
		private int _elapsedHours;
	}
}
