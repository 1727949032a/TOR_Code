using System;
using TaleWorlds.TwoDimension;

namespace TOR_Core.CampaignMechanics.Religion
{
	// Token: 0x020001D9 RID: 473
	public static class ReligionObjectHelper
	{
		// Token: 0x06000F0C RID: 3852 RVA: 0x0008B9D4 File Offset: 0x00089BD4
		public static float CalculateReligionCompatibility(ReligionObject x, ReligionObject y)
		{
			bool flag = x == null || y == null;
			float num;
			if (flag)
			{
				num = 0f;
			}
			else
			{
				bool flag2 = x == y;
				if (flag2)
				{
					num = 1f;
				}
				else
				{
					float num2 = ReligionObjectHelper.GetPantheonCompatibility(x.Pantheon, y.Pantheon);
					num2 += x.GetHostilityFactor(y);
					num = Mathf.Clamp(num2, -1f, 1f);
				}
			}
			return num;
		}

		// Token: 0x06000F0D RID: 3853 RVA: 0x0008BA38 File Offset: 0x00089C38
		public static Pantheon GetPantheon(string cultureId)
		{
			bool flag = string.IsNullOrEmpty(cultureId);
			Pantheon pantheon;
			if (flag)
			{
				pantheon = Pantheon.Human;
			}
			else
			{
				if (!true)
				{
				}
				uint num = <PrivateImplementationDetails>.ComputeStringHash(cultureId);
				Pantheon pantheon2;
				if (num <= 2848701557U)
				{
					if (num <= 868434258U)
					{
						if (num != 744444005U)
						{
							if (num == 868434258U)
							{
								if (cultureId == "chaos_culture")
								{
									pantheon2 = Pantheon.Chaos;
									goto IL_01B4;
								}
							}
						}
						else if (cultureId == "empire")
						{
							pantheon2 = Pantheon.Human;
							goto IL_01B4;
						}
					}
					else if (num != 1759932477U)
					{
						if (num != 2588509192U)
						{
							if (num == 2848701557U)
							{
								if (cultureId == "khuzait")
								{
									pantheon2 = Pantheon.Undead;
									goto IL_01B4;
								}
							}
						}
						else if (cultureId == "steppe_bandits")
						{
							pantheon2 = Pantheon.Chaos;
							goto IL_01B4;
						}
					}
					else if (cultureId == "battania")
					{
						pantheon2 = Pantheon.Elven;
						goto IL_01B4;
					}
				}
				else if (num <= 3311783860U)
				{
					if (num != 3015521580U)
					{
						if (num != 3158024214U)
						{
							if (num == 3311783860U)
							{
								if (cultureId == "sturgia")
								{
									pantheon2 = Pantheon.Dwarven;
									goto IL_01B4;
								}
							}
						}
						else if (cultureId == "eonir")
						{
							pantheon2 = Pantheon.Elven;
							goto IL_01B4;
						}
					}
					else if (cultureId == "aserai")
					{
						pantheon2 = Pantheon.Greenskin;
						goto IL_01B4;
					}
				}
				else if (num != 3619923809U)
				{
					if (num != 4160567507U)
					{
						if (num == 4214512470U)
						{
							if (cultureId == "vlandia")
							{
								pantheon2 = Pantheon.Human;
								goto IL_01B4;
							}
						}
					}
					else if (cultureId == "druchii")
					{
						pantheon2 = Pantheon.Elven;
						goto IL_01B4;
					}
				}
				else if (cultureId == "mousillon")
				{
					pantheon2 = Pantheon.Undead;
					goto IL_01B4;
				}
				pantheon2 = Pantheon.Human;
				IL_01B4:
				if (!true)
				{
				}
				pantheon = pantheon2;
			}
			return pantheon;
		}

		// Token: 0x06000F0E RID: 3854 RVA: 0x0008BC04 File Offset: 0x00089E04
		public static float GetPantheonCompatibility(Pantheon p1, Pantheon p2)
		{
			bool flag = p1 == p2;
			float num2;
			if (flag)
			{
				if (!true)
				{
				}
				float num;
				switch (p1)
				{
				case Pantheon.Human:
					num = 0.5f;
					break;
				case Pantheon.Elven:
					num = 0.5f;
					break;
				case Pantheon.Dwarven:
					num = 1f;
					break;
				case Pantheon.Undead:
					num = 0.3f;
					break;
				case Pantheon.Greenskin:
					num = 0.1f;
					break;
				case Pantheon.Chaos:
					num = 0.1f;
					break;
				default:
					num = 0.5f;
					break;
				}
				if (!true)
				{
				}
				num2 = num;
			}
			else
			{
				Pantheon pantheon;
				Pantheon pantheon2;
				if (p1 >= p2)
				{
					pantheon = p1;
					pantheon2 = p2;
				}
				else
				{
					pantheon = p2;
					pantheon2 = p1;
				}
				if (!true)
				{
				}
				float num;
				switch (pantheon2)
				{
				case Pantheon.Human:
					switch (pantheon)
					{
					case Pantheon.Elven:
						num = 0.1f;
						goto IL_01A0;
					case Pantheon.Dwarven:
						num = 0.4f;
						goto IL_01A0;
					case Pantheon.Undead:
						num = -0.8f;
						goto IL_01A0;
					case Pantheon.Greenskin:
						num = -0.8f;
						goto IL_01A0;
					case Pantheon.Chaos:
						num = -1f;
						goto IL_01A0;
					}
					break;
				case Pantheon.Elven:
					switch (pantheon)
					{
					case Pantheon.Undead:
						num = -0.8f;
						goto IL_01A0;
					case Pantheon.Greenskin:
						num = -0.8f;
						goto IL_01A0;
					case Pantheon.Chaos:
						num = -1f;
						goto IL_01A0;
					}
					break;
				case Pantheon.Dwarven:
					switch (pantheon)
					{
					case Pantheon.Elven:
						num = -0.1f;
						goto IL_01A0;
					case Pantheon.Undead:
						num = -0.8f;
						goto IL_01A0;
					case Pantheon.Greenskin:
						num = -1f;
						goto IL_01A0;
					case Pantheon.Chaos:
						num = -1f;
						goto IL_01A0;
					}
					break;
				case Pantheon.Greenskin:
					if (pantheon == Pantheon.Undead)
					{
						num = -0.4f;
						goto IL_01A0;
					}
					break;
				case Pantheon.Chaos:
					if (pantheon == Pantheon.Undead)
					{
						num = -0.8f;
						goto IL_01A0;
					}
					if (pantheon == Pantheon.Greenskin)
					{
						num = -0.4f;
						goto IL_01A0;
					}
					break;
				}
				num = 0f;
				IL_01A0:
				if (!true)
				{
				}
				num2 = num;
			}
			return num2;
		}

		// Token: 0x06000F0F RID: 3855 RVA: 0x0008BDBC File Offset: 0x00089FBC
		public static float CalculateCultureCompatibility(string culture1Id, string culture2Id)
		{
			bool flag = string.IsNullOrEmpty(culture1Id) || string.IsNullOrEmpty(culture2Id);
			float num;
			if (flag)
			{
				num = 0f;
			}
			else
			{
				bool flag2 = culture1Id == culture2Id;
				if (flag2)
				{
					num = 1f;
				}
				else
				{
					num = ReligionObjectHelper.GetPantheonCompatibility(ReligionObjectHelper.GetPantheon(culture1Id), ReligionObjectHelper.GetPantheon(culture2Id));
				}
			}
			return num;
		}
	}
}
