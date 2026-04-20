using System;
using System.Collections.Generic;
using System.Linq;
using Helpers;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.Core;
using TOR_Core.CampaignMechanics.CustomResources;
using TOR_Core.Extensions;
using TOR_Core.Utilities;

namespace TOR_Core.Items.InventoryUseScripts
{
	// Token: 0x020000E2 RID: 226
	public class CustomResourceContainerScript : BaseInventoryUseScript
	{
		// Token: 0x060005D6 RID: 1494 RVA: 0x0002EC04 File Offset: 0x0002CE04
		public CustomResourceContainerScript(string[] arguments)
			: base(arguments)
		{
			int num = 0;
			int num2 = arguments.Length;
			int num3 = num2;
			if (num3 < 2)
			{
				throw new TORUseScriptArgumentException("Invalid Script argument setup. Requires at least 2 argument.");
			}
			bool flag = !int.TryParse(arguments[0], out num);
			if (flag)
			{
				throw new TORUseScriptArgumentException("Amount is not of type int");
			}
			bool flag2 = !CustomResourceManager.DoesResourceObjectExist(arguments[1]);
			if (flag2)
			{
				throw new TORUseScriptArgumentException("Custom Resource does not exist");
			}
		}

		// Token: 0x060005D7 RID: 1495 RVA: 0x0002EC78 File Offset: 0x0002CE78
		public override void OnUse(MobileParty userParty, ItemObject item)
		{
			ItemTrait itemTrait = item.GetTraits().FirstOrDefault((ItemTrait x) => x.OnInventoryUseScript.InventoryScriptName == base.GetType().FullName);
			bool flag = itemTrait == null;
			if (!flag)
			{
				List<string> inventoryScriptArguments = itemTrait.OnInventoryUseScript.InventoryScriptArguments;
				int num;
				bool flag2 = !int.TryParse(inventoryScriptArguments[0], out num);
				if (flag2)
				{
					throw new TORUseScriptArgumentException("Amount is not of type int");
				}
				string text = inventoryScriptArguments[1];
				bool flag3 = Hero.MainHero.GetCultureSpecificCustomResourceValue() + (float)num > (float)TORConfig.MaximumCustomResourceValue;
				if (!flag3)
				{
					userParty.ItemRoster.AddToCounts(item, -1);
					InventoryScreenHelper.CloseScreen(true);
					InventoryScreenHelper.OpenScreenAsInventory(null);
					userParty.LeaderHero.AddCustomResource(text, (float)num);
				}
			}
		}
	}
}
