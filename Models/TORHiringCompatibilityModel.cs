using System;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Settlements;
using TaleWorlds.Core;
using TOR_Core.Extensions;

namespace TOR_Core.Models
{
	// Token: 0x02000077 RID: 119
	public class TORHiringCompatibilityModel : GameModel
	{
		// Token: 0x06000332 RID: 818 RVA: 0x000165C4 File Offset: 0x000147C4
		public virtual bool CanPlayerHireWanderer(Hero player, Hero wanderer)
		{
			bool flag = player == null || wanderer == null;
			bool flag2;
			if (flag)
			{
				flag2 = false;
			}
			else
			{
				CultureObject culture = player.Culture;
				string text = ((culture != null) ? culture.StringId : null);
				CultureObject culture2 = wanderer.Culture;
				string text2 = ((culture2 != null) ? culture2.StringId : null);
				bool flag3 = string.IsNullOrEmpty(text) || string.IsNullOrEmpty(text2);
				if (flag3)
				{
					flag2 = false;
				}
				else
				{
					bool flag4 = text == "aserai";
					if (flag4)
					{
						flag2 = text2 == "aserai";
					}
					else
					{
						bool flag5 = text == "sturgia";
						if (flag5)
						{
							bool flag6 = wanderer.IsSpellCaster();
							flag2 = !flag6 && (text2 == "sturgia" || this.IsHumanCulture(text2));
						}
						else
						{
							bool flag7 = this.IsHumanCulture(text);
							if (flag7)
							{
								bool flag8 = wanderer.HasAttribute("Runesmith");
								flag2 = !flag8 && (text2 == "sturgia" || this.IsHumanCulture(text2) || text2 == "eonir");
							}
							else
							{
								bool flag9 = this.IsVampireCulture(text);
								if (flag9)
								{
									flag2 = this.IsVampireCulture(text2);
								}
								else
								{
									bool flag10 = text == "battania";
									if (flag10)
									{
										flag2 = text2 == "eonir" || text2 == "battania";
									}
									else
									{
										bool flag11 = text == "eonir";
										if (flag11)
										{
											flag2 = this.IsHumanCulture(text2) || text2 == "eonir" || text2 == "battania";
										}
										else
										{
											bool flag12 = text == "chaos_culture";
											flag2 = flag12 && (this.IsVampireCulture(text2) || this.IsHumanCulture(text2));
										}
									}
								}
							}
						}
					}
				}
			}
			return flag2;
		}

		// Token: 0x06000333 RID: 819 RVA: 0x00016794 File Offset: 0x00014994
		private bool IsHumanCulture(string cultureId)
		{
			return cultureId == "empire" || cultureId == "vlandia";
		}

		// Token: 0x06000334 RID: 820 RVA: 0x000167C4 File Offset: 0x000149C4
		private bool IsVampireCulture(string cultureId)
		{
			return cultureId == "mousillon" || cultureId == "khuzait";
		}

		// Token: 0x06000335 RID: 821 RVA: 0x000167F4 File Offset: 0x000149F4
		private bool IsCastleBoundVillage(Settlement settlement)
		{
			return settlement.IsVillage && settlement.Village.Bound.IsCastle;
		}

		// Token: 0x06000336 RID: 822 RVA: 0x00016824 File Offset: 0x00014A24
		private bool IsRoRVolunteer(Hero seller)
		{
			Settlement settlement = ((seller != null) ? seller.CurrentSettlement : null);
			bool flag = settlement == null || !settlement.IsRoRSettlement();
			return !flag && (seller.Occupation == Occupation.Artisan || seller.Occupation == Occupation.Merchant || seller.Occupation == Occupation.Headman || seller.Occupation == Occupation.RuralNotable);
		}

		// Token: 0x06000337 RID: 823 RVA: 0x00016888 File Offset: 0x00014A88
		public virtual bool CanPlayerHireTroopFromSeller(Hero player, Hero seller)
		{
			bool flag = player == null || seller == null;
			bool flag2;
			if (flag)
			{
				flag2 = false;
			}
			else
			{
				CultureObject culture = player.Culture;
				string text = ((culture != null) ? culture.StringId : null);
				CultureObject culture2 = seller.Culture;
				string text2 = ((culture2 != null) ? culture2.StringId : null);
				Settlement currentSettlement = seller.CurrentSettlement;
				bool flag3 = this.IsCastleBoundVillage(currentSettlement) || this.IsRoRVolunteer(seller);
				bool flag4 = string.IsNullOrEmpty(text) || string.IsNullOrEmpty(text2);
				if (flag4)
				{
					flag2 = false;
				}
				else
				{
					bool flag5 = text != text2;
					bool flag6 = flag5;
					if (flag6)
					{
						bool flag7 = flag3;
						if (flag7)
						{
							bool flag8 = text == "mousillon" && (text2 == "vlandia" || text2 == "khuzait");
							bool flag9 = text == "vlandia" && text2 == "mousillon";
							bool flag10 = !flag8 && !flag9;
							if (flag10)
							{
								return false;
							}
						}
					}
					bool flag11 = text == "aserai";
					if (flag11)
					{
						flag2 = text2 == "aserai";
					}
					else
					{
						bool flag12 = text == "sturgia";
						if (flag12)
						{
							bool flag13 = this.IsHumanCulture(text2) && flag3;
							flag2 = !flag13 && (text2 == "sturgia" || this.IsHumanCulture(text2));
						}
						else
						{
							bool flag14 = text == "empire";
							if (flag14)
							{
								bool flag15 = (text2 == "eonir" || text2 == "sturgia" || text2 == "khuzait") && flag3;
								flag2 = !flag15 && (text2 == "sturgia" || this.IsHumanCulture(text2) || text2 == "eonir");
							}
							else
							{
								bool flag16 = text == "vlandia";
								if (flag16)
								{
									bool flag17 = (text2 == "khuzait" || text2 == "eonir" || text2 == "sturgia") && flag3;
									flag2 = !flag17 && (text2 == "vlandia" || text2 == "mousillon" || text2 == "empire" || text2 == "sturgia");
								}
								else
								{
									bool flag18 = text == "mousillon";
									if (flag18)
									{
										bool flag19 = text2 == "empire" && flag3;
										flag2 = !flag19 && (text2 == "vlandia" || text2 == "empire" || this.IsVampireCulture(text2));
									}
									else
									{
										bool flag20 = text == "khuzait";
										if (flag20)
										{
											bool flag21 = (text2 == "empire" || text2 == "vlandia") && flag3;
											flag2 = !flag21 && (this.IsVampireCulture(text2) || text2 == "empire" || text2 == "mousillon" || text2 == "vlandia");
										}
										else
										{
											bool flag22 = text == "battania";
											if (flag22)
											{
												flag2 = text2 == "eonir" || text2 == "battania";
											}
											else
											{
												bool flag23 = text == "eonir";
												if (flag23)
												{
													flag2 = this.IsHumanCulture(text2) || text2 == "eonir" || text2 == "battania";
												}
												else
												{
													bool flag24 = text == "chaos_culture";
													flag2 = flag24 && (this.IsVampireCulture(text2) || this.IsHumanCulture(text2));
												}
											}
										}
									}
								}
							}
						}
					}
				}
			}
			return flag2;
		}
	}
}
