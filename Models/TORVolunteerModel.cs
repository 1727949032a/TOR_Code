using System;
using System.Linq;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.GameComponents;
using TaleWorlds.CampaignSystem.Settlements;
using TaleWorlds.ObjectSystem;
using TOR_Core.CampaignMechanics.RegimentsOfRenown;
using TOR_Core.Extensions;

namespace TOR_Core.Models
{
	// Token: 0x0200009F RID: 159
	public class TORVolunteerModel : DefaultVolunteerModel
	{
		// Token: 0x170000C7 RID: 199
		// (get) Token: 0x0600042A RID: 1066 RVA: 0x00023376 File Offset: 0x00021576
		public override int MaxVolunteerTier
		{
			get
			{
				return 6;
			}
		}

		// Token: 0x0600042B RID: 1067 RVA: 0x0002337C File Offset: 0x0002157C
		public override CharacterObject GetBasicVolunteer(Hero sellerHero)
		{
			Settlement currentSettlement = sellerHero.CurrentSettlement;
			bool flag = ((currentSettlement != null) ? new bool?(currentSettlement.IsRoRSettlement()) : null).Value && this.IsHeroRoRCapable(sellerHero);
			if (flag)
			{
				RORSettlementTemplate templateFor = RORManager.GetTemplateFor(currentSettlement.StringId);
				bool flag2 = templateFor != null;
				if (flag2)
				{
					CharacterObject @object = MBObjectManager.Instance.GetObject<CharacterObject>(templateFor.BaseTroopId);
					bool flag3 = @object != null;
					if (flag3)
					{
						bool flag4 = @object.IsUndead();
						if (flag4)
						{
							int num = 0;
							int num2 = 3;
							bool isVillage = currentSettlement.IsVillage;
							if (isVillage)
							{
								num2 = 1;
							}
							int i = 0;
							while (i < currentSettlement.Notables.Count)
							{
								num++;
								bool flag5 = currentSettlement.Notables[i] == sellerHero;
								if (flag5)
								{
									bool flag6 = num <= num2;
									if (flag6)
									{
										return @object;
									}
									return base.GetBasicVolunteer(sellerHero);
								}
								else
								{
									i++;
								}
							}
						}
						return @object;
					}
				}
			}
			bool flag7 = currentSettlement.Culture.StringId == "eonir";
			if (flag7)
			{
				bool flag8 = currentSettlement.IsTown && currentSettlement.IsTorLithanel();
				if (flag8)
				{
					return currentSettlement.Culture.EliteBasicTroop;
				}
				bool isVillage2 = currentSettlement.IsVillage;
				if (isVillage2)
				{
					return currentSettlement.Culture.BasicTroop;
				}
			}
			return base.GetBasicVolunteer(sellerHero);
		}

		// Token: 0x0600042C RID: 1068 RVA: 0x00023504 File Offset: 0x00021704
		private bool IsHeroRoRCapable(Hero sellerHero)
		{
			return sellerHero.Occupation == Occupation.Artisan || sellerHero.Occupation == Occupation.Merchant || sellerHero.Occupation == Occupation.Headman || sellerHero.Occupation == Occupation.RuralNotable;
		}

		// Token: 0x0600042D RID: 1069 RVA: 0x00023544 File Offset: 0x00021744
		public override float GetDailyVolunteerProductionProbability(Hero hero, int index, Settlement settlement)
		{
			float num = base.GetDailyVolunteerProductionProbability(hero, index, settlement);
			bool flag = settlement.Owner.Clan != null && settlement.Owner.Clan.Kingdom != null && settlement.Owner.Clan.Kingdom.FactionsAtWarWith.Count > 0;
			if (flag)
			{
				num *= 2f;
			}
			return num;
		}

		// Token: 0x0600042E RID: 1070 RVA: 0x000235B0 File Offset: 0x000217B0
		public override int MaximumIndexHeroCanRecruitFromHero(Hero buyerHero, Hero sellerHero, int useValueAsRelation = -101)
		{
			bool flag = this.GetBasicVolunteer(sellerHero).IsUndead();
			if (flag)
			{
				bool flag2;
				if (buyerHero.IsNecromancer())
				{
					flag2 = !buyerHero.PartyBelongedTo.GetMemberHeroes().Any((Hero x) => x.IsNecromancer());
				}
				else
				{
					flag2 = true;
				}
				bool flag3 = flag2;
				if (flag3)
				{
					return -1;
				}
			}
			int num = base.MaximumIndexHeroCanRecruitFromHero(buyerHero, sellerHero, useValueAsRelation);
			bool flag4 = buyerHero.IsEnlisted();
			int num2;
			if (flag4)
			{
				num2 = -1;
			}
			else
			{
				bool flag5 = buyerHero == Hero.MainHero;
				if (flag5)
				{
					TORHiringCompatibilityModel hiringCompatibilityModel = Campaign.Current.Models.GetHiringCompatibilityModel();
					bool flag6 = hiringCompatibilityModel == null;
					if (flag6)
					{
						return num;
					}
					bool flag7 = !hiringCompatibilityModel.CanPlayerHireTroopFromSeller(buyerHero, sellerHero);
					if (flag7)
					{
						return -1;
					}
				}
				num2 = num;
			}
			return num2;
		}
	}
}
