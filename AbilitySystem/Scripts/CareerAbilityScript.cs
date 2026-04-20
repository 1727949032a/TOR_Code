using System;
using System.Collections.Generic;
using NLog;
using TaleWorlds.Library;
using TOR_Core.BattleMechanics.TriggeredEffect;
using TOR_Core.CharacterDevelopment.CareerSystem;
using TOR_Core.Extensions;
using TOR_Core.Extensions.ExtendedInfoSystem;
using TOR_Core.Utilities;

namespace TOR_Core.AbilitySystem.Scripts
{
	// Token: 0x0200030C RID: 780
	public class CareerAbilityScript : AbilityScript
	{
		// Token: 0x170003B9 RID: 953
		// (get) Token: 0x06001A17 RID: 6679 RVA: 0x000D99D4 File Offset: 0x000D7BD4
		public List<TriggeredEffect> EffectsToTrigger
		{
			get
			{
				return this.GetEffectsToTrigger();
			}
		}

		// Token: 0x06001A18 RID: 6680 RVA: 0x000D99DC File Offset: 0x000D7BDC
		protected override List<TriggeredEffect> GetEffectsToTrigger()
		{
			List<TriggeredEffect> list = new List<TriggeredEffect>();
			Ability ability = base.Ability;
			List<string> list2 = ((ability != null) ? ability.Template.TriggeredEffects : null);
			bool flag = list2 == null;
			List<TriggeredEffect> list3;
			if (flag)
			{
				list3 = list;
			}
			else
			{
				foreach (string text in list2)
				{
					bool flag2 = text == null || string.IsNullOrEmpty(text);
					if (!flag2)
					{
						bool flag3 = base.CasterAgent.GetHero() == null;
						if (!flag3)
						{
							HeroExtendedInfo extendedInfo = base.CasterAgent.GetHero().GetExtendedInfo();
							bool flag4 = extendedInfo != null && !string.IsNullOrEmpty(extendedInfo.CareerID);
							if (flag4)
							{
								CareerObject career = base.CasterAgent.GetHero().GetCareer();
								bool flag5 = career != null;
								if (flag5)
								{
									TriggeredEffectTemplate triggeredEffectTemplate = (TriggeredEffectTemplate)TriggeredEffectManager.GetTemplateWithId(text).Clone(text + "*cloned*" + base.CasterAgent.Index.ToString());
									career.MutateTriggeredEffect(triggeredEffectTemplate, base.CasterAgent);
									list.Add(new TriggeredEffect(triggeredEffectTemplate, true));
								}
							}
						}
					}
				}
				list3 = list;
			}
			return list3;
		}

		// Token: 0x06001A19 RID: 6681 RVA: 0x000D9B38 File Offset: 0x000D7D38
		protected override void OnBeforeTick(float dt)
		{
			bool flag = base.CasterAgent == null;
			if (flag)
			{
				TORCommon.Log("CareerAbilityScript : CasterAgent null - that's not good", LogLevel.Info);
				bool flag2 = base.Ability != null;
				if (flag2)
				{
					TORCommon.Log("CareerAbilityScript : " + base.Ability.StringID, LogLevel.Info);
				}
			}
			bool flag3 = !base.CasterAgent.IsActive();
			if (flag3)
			{
				base.Stop();
			}
		}

		// Token: 0x06001A1A RID: 6682 RVA: 0x000D9BAD File Offset: 0x000D7DAD
		protected override bool ShouldMove()
		{
			return true;
		}

		// Token: 0x06001A1B RID: 6683 RVA: 0x000D9BB0 File Offset: 0x000D7DB0
		protected override MatrixFrame GetNextGlobalFrame(MatrixFrame oldFrame, float dt)
		{
			Mat3 lookRotation = base.CasterAgent.LookRotation;
			Vec3 chestGlobalPosition = base.CasterAgent.GetChestGlobalPosition();
			return new MatrixFrame(in lookRotation, in chestGlobalPosition);
		}
	}
}
