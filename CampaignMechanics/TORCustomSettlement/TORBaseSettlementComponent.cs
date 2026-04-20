using System;
using System.Linq;
using System.Xml;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Settlements;
using TaleWorlds.Core;
using TaleWorlds.ObjectSystem;
using TOR_Core.CampaignMechanics.Religion;

namespace TOR_Core.CampaignMechanics.TORCustomSettlement
{
	// Token: 0x020001B9 RID: 441
	public abstract class TORBaseSettlementComponent : SettlementComponent
	{
		// Token: 0x170001B5 RID: 437
		// (get) Token: 0x06000D40 RID: 3392 RVA: 0x0007C11F File Offset: 0x0007A31F
		// (set) Token: 0x06000D41 RID: 3393 RVA: 0x0007C127 File Offset: 0x0007A327
		public Clan OwnerClan { get; set; }

		// Token: 0x170001B6 RID: 438
		// (get) Token: 0x06000D42 RID: 3394 RVA: 0x0007C130 File Offset: 0x0007A330
		// (set) Token: 0x06000D43 RID: 3395 RVA: 0x0007C138 File Offset: 0x0007A338
		public ReligionObject Religion { get; protected set; }

		// Token: 0x170001B7 RID: 439
		// (get) Token: 0x06000D44 RID: 3396 RVA: 0x0007C141 File Offset: 0x0007A341
		// (set) Token: 0x06000D45 RID: 3397 RVA: 0x0007C149 File Offset: 0x0007A349
		public bool IsActive { get; set; }

		// Token: 0x06000D46 RID: 3398 RVA: 0x0007C152 File Offset: 0x0007A352
		public override void OnInit()
		{
			base.OnInit();
			this.Religion = ReligionObject.All.FirstOrDefault((ReligionObject x) => x.StringId == this._religionId);
		}

		// Token: 0x06000D47 RID: 3399 RVA: 0x0007C179 File Offset: 0x0007A379
		protected override void AfterLoad()
		{
			this.OnInit();
		}

		// Token: 0x06000D48 RID: 3400 RVA: 0x0007C184 File Offset: 0x0007A384
		public override void Deserialize(MBObjectManager objectManager, XmlNode node)
		{
			base.Deserialize(objectManager, node);
			bool flag = node.Attributes["background_crop_position"] != null;
			if (flag)
			{
				base.BackgroundCropPosition = float.Parse(node.Attributes["background_crop_position"].Value);
			}
			bool flag2 = node.Attributes["background_mesh"] != null;
			if (flag2)
			{
				base.BackgroundMeshName = node.Attributes["background_mesh"].Value;
			}
			bool flag3 = node.Attributes["wait_mesh"] != null;
			if (flag3)
			{
				base.WaitMeshName = node.Attributes["wait_mesh"].Value;
			}
			bool flag4 = node.Attributes["religion"] != null;
			if (flag4)
			{
				this._religionId = node.Attributes["religion"].Value;
			}
		}

		// Token: 0x06000D49 RID: 3401 RVA: 0x0007C273 File Offset: 0x0007A473
		protected override void OnInventoryUpdated(ItemRosterElement item, int count)
		{
		}

		// Token: 0x040008CD RID: 2253
		private string _religionId;
	}
}
