using System;
using System.Collections.Generic;
using System.Linq;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.SceneInformationPopupTypes;
using TaleWorlds.Core;
using TaleWorlds.Localization;
using TOR_Core.Extensions;

namespace TOR_Core.CampaignMechanics.CustomDialogs
{
	// Token: 0x020001FF RID: 511
	public class BloodKissSceneNotificationItem : SceneNotificationData
	{
		// Token: 0x1700021E RID: 542
		// (get) Token: 0x06001144 RID: 4420 RVA: 0x0009ED7C File Offset: 0x0009CF7C
		public override SceneNotificationData.RelevantContextType RelevantContext
		{
			get
			{
				return SceneNotificationData.RelevantContextType.Map;
			}
		}

		// Token: 0x1700021F RID: 543
		// (get) Token: 0x06001145 RID: 4421 RVA: 0x0009ED7F File Offset: 0x0009CF7F
		public override TextObject TitleText
		{
			get
			{
				return TORTextHelper.GetTextObject("tor_bloodkiss_player_notification", "Player recieves the Blood Kiss.", false);
			}
		}

		// Token: 0x17000220 RID: 544
		// (get) Token: 0x06001146 RID: 4422 RVA: 0x0009ED91 File Offset: 0x0009CF91
		public override string SceneID
		{
			get
			{
				return "scn_cutscene_bloodkiss";
			}
		}

		// Token: 0x06001147 RID: 4423 RVA: 0x0009ED98 File Offset: 0x0009CF98
		public override Banner[] GetBanners()
		{
			return new Banner[]
			{
				this._sylvania.Banner,
				this._sylvania.Banner
			};
		}

		// Token: 0x06001148 RID: 4424 RVA: 0x0009EDCC File Offset: 0x0009CFCC
		public override SceneNotificationData.SceneNotificationCharacter[] GetSceneNotificationCharacters()
		{
			List<SceneNotificationData.SceneNotificationCharacter> list = new List<SceneNotificationData.SceneNotificationCharacter>();
			Hero mainHero = Hero.MainHero;
			Equipment equipment = mainHero.CivilianEquipment.Clone(false);
			CampaignSceneNotificationHelper.RemoveWeaponsFromEquipment(ref equipment, true, false);
			list.Add(CampaignSceneNotificationHelper.CreateNotificationCharacterFromHero(mainHero, equipment, false, default(BodyProperties), uint.MaxValue, uint.MaxValue, false));
			foreach (Hero hero in CampaignSceneNotificationHelper.GetMilitaryAudienceForKingdom(this._sylvania, true).Take(5))
			{
				Equipment equipment2 = hero.CivilianEquipment.Clone(false);
				CampaignSceneNotificationHelper.RemoveWeaponsFromEquipment(ref equipment2, true, false);
				list.Add(CampaignSceneNotificationHelper.CreateNotificationCharacterFromHero(hero, equipment2, false, default(BodyProperties), uint.MaxValue, uint.MaxValue, false));
			}
			return list.ToArray();
		}

		// Token: 0x06001149 RID: 4425 RVA: 0x0009EEAC File Offset: 0x0009D0AC
		public BloodKissSceneNotificationItem()
		{
			this._sylvania = Kingdom.All.FirstOrDefault((Kingdom x) => x.StringId == "sylvania");
		}

		// Token: 0x04000A1B RID: 2587
		private Kingdom _sylvania;
	}
}
