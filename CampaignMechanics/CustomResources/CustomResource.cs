using System;
using System.Collections.Generic;
using System.Linq;
using TaleWorlds.CampaignSystem;
using TaleWorlds.Core;
using TaleWorlds.Core.ViewModelCollection.Information;
using TaleWorlds.Localization;
using TOR_Core.Extensions;
using TOR_Core.Models;

namespace TOR_Core.CampaignMechanics.CustomResources
{
	// Token: 0x020001ED RID: 493
	public class CustomResource
	{
		// Token: 0x1700020B RID: 523
		// (get) Token: 0x06000FAB RID: 4011 RVA: 0x0008F0A4 File Offset: 0x0008D2A4
		// (set) Token: 0x06000FAC RID: 4012 RVA: 0x0008F0AC File Offset: 0x0008D2AC
		public string StringId { get; private set; }

		// Token: 0x1700020C RID: 524
		// (get) Token: 0x06000FAD RID: 4013 RVA: 0x0008F0B5 File Offset: 0x0008D2B5
		// (set) Token: 0x06000FAE RID: 4014 RVA: 0x0008F0BD File Offset: 0x0008D2BD
		public TextObject Name { get; private set; }

		// Token: 0x1700020D RID: 525
		// (get) Token: 0x06000FAF RID: 4015 RVA: 0x0008F0C6 File Offset: 0x0008D2C6
		// (set) Token: 0x06000FB0 RID: 4016 RVA: 0x0008F0CE File Offset: 0x0008D2CE
		public TextObject Description { get; private set; }

		// Token: 0x1700020E RID: 526
		// (get) Token: 0x06000FB1 RID: 4017 RVA: 0x0008F0D7 File Offset: 0x0008D2D7
		// (set) Token: 0x06000FB2 RID: 4018 RVA: 0x0008F0DF File Offset: 0x0008D2DF
		public string SmallIconName { get; private set; }

		// Token: 0x1700020F RID: 527
		// (get) Token: 0x06000FB3 RID: 4019 RVA: 0x0008F0E8 File Offset: 0x0008D2E8
		// (set) Token: 0x06000FB4 RID: 4020 RVA: 0x0008F0F0 File Offset: 0x0008D2F0
		public string LargeIconName { get; private set; }

		// Token: 0x17000210 RID: 528
		// (get) Token: 0x06000FB5 RID: 4021 RVA: 0x0008F0F9 File Offset: 0x0008D2F9
		// (set) Token: 0x06000FB6 RID: 4022 RVA: 0x0008F101 File Offset: 0x0008D301
		public List<string> Cultures { get; private set; }

		// Token: 0x06000FB7 RID: 4023 RVA: 0x0008F10C File Offset: 0x0008D30C
		public CustomResource(string id, string icon, string associatedCulturesId = null, CustomResource.TextToolTipFunction function = null)
		{
			if (associatedCulturesId == null)
			{
				associatedCulturesId = "neutral_culture";
			}
			this.StringId = id;
			this.Name = GameTexts.FindText("tor_custom_resource_name", id);
			this.Description = GameTexts.FindText("tor_custom_resource_description", id);
			this.SmallIconName = icon;
			this.LargeIconName = icon.Replace("_45", "_100");
			bool flag = function != null;
			if (flag)
			{
				this._toolTipFunction = function;
			}
			this.Cultures = new List<string>(1) { associatedCulturesId };
		}

		// Token: 0x06000FB8 RID: 4024 RVA: 0x0008F1A0 File Offset: 0x0008D3A0
		public CustomResource(string id, string icon, string[] associatedCulturesIds)
		{
			if (associatedCulturesIds == null)
			{
				associatedCulturesIds = new string[] { "neutral_culture" };
			}
			this.StringId = id;
			this.Name = GameTexts.FindText("tor_custom_resource_name", id);
			this.Description = GameTexts.FindText("tor_custom_resource_description", id);
			this.SmallIconName = icon;
			this.LargeIconName = icon.Replace("_45", "_100");
			this.Cultures = associatedCulturesIds.ToList<string>();
		}

		// Token: 0x06000FB9 RID: 4025 RVA: 0x0008F220 File Offset: 0x0008D420
		public List<TooltipProperty> GetCustomTooltipDescription()
		{
			return (this._toolTipFunction != null) ? this._toolTipFunction() : new List<TooltipProperty>();
		}

		// Token: 0x06000FBA RID: 4026 RVA: 0x0008F24C File Offset: 0x0008D44C
		public string GetCustomResourceIconAsText(bool useLarge = false)
		{
			return string.Format("<img src=\"{0}\"/>", useLarge ? this.LargeIconName : this.SmallIconName);
		}

		// Token: 0x06000FBB RID: 4027 RVA: 0x0008F27C File Offset: 0x0008D47C
		public float GetCustomResourceGeneralizedFactor()
		{
			TORCustomResourceModel customResourceModel = Campaign.Current.Models.GetCustomResourceModel();
			bool flag = customResourceModel == null;
			float num;
			if (flag)
			{
				num = 1f;
			}
			else
			{
				num = customResourceModel.GetFactorForGeneralizedCosts(this);
			}
			return num;
		}

		// Token: 0x040009A4 RID: 2468
		private CustomResource.TextToolTipFunction _toolTipFunction;

		// Token: 0x020004C8 RID: 1224
		// (Invoke) Token: 0x0600226E RID: 8814
		public delegate List<TooltipProperty> TextToolTipFunction();
	}
}
