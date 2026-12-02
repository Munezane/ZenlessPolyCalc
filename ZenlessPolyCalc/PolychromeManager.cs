using System;
using System.Collections.Generic;
using System.Text;
using ZenlessPolyCalc.Config;

namespace ZenlessPolyCalc
{
    internal class PolychromeManager
    {
        private const short ShiyuCyclesPerPatch = 3;
        private const short ShiyuPolychromesPerCycle = 780;
        private const short DeadlyAssaultCyclesPerPatch = 3;
        private const short DeadlyAssaultPolychromesPerCycle = 300;
        private const short DailyPolychromes = 60;
        private const short WeeklyPolychromes = 240;//160 from hollow zero + 60 from weekly errands
        private ConfigManager configManager;
        public PolychromeManager(ConfigManager ConfigManager)
        {
            configManager = ConfigManager;
        }

        public PolychromeResultDTO CalculateResults()
        {
            PolychromeResultDTO results = new PolychromeResultDTO();
            //get what we currently have
            results.TotalPolychromes = configManager.CurrentPolychromes + (configManager.CurrentTapes * 160); //converting any tapes we have back to polys for calculation
            TimeSpan dateDiff = configManager.PatchEndDate.Subtract(DateTime.Now.Date);
            int daysLeft = dateDiff.Days;
            //dailies
            results.TotalPolychromes += (daysLeft - 1) * DailyPolychromes; //we assume we already got today's dailies
            //weeklies
            results.TotalPolychromes += WeeklyPolychromes * ((int)Math.Round((decimal)(daysLeft / 7), MidpointRounding.AwayFromZero)); //rounding up because should be able to get weeklies on final day!

            //events! this also contains all endgame polys (shiyu and deadly assault) so no need to calculate anything else!
            results.TotalPolychromes += configManager.RemainingEventPolychromes;

            return results;
        }
        private int CalculateRemainingEndgamePolys()
        {
            //note, this is not 100% accurate, but a decent guess
            TimeSpan dateDiff = configManager.PatchEndDate.Subtract(DateTime.Now.Date);
            int weeksLeft = (int)(Math.Round((decimal)(dateDiff.Days) / 7));
            int deadlyAssaultsLeft = 0;
            int shiyusLeft = 0;
            //if no weeks left, we'll assume we don't even have time for final endgame mode
            if (weeksLeft > 0)
            {
                deadlyAssaultsLeft = (int)(Math.Round((decimal)(weeksLeft / 2), MidpointRounding.ToZero));
                shiyusLeft = (int)(Math.Round((decimal)(weeksLeft / 2), MidpointRounding.ToZero));
                //if we have an odd number of weeks, we'll assume last one is deadly assault (as it has lowest polychromes)
                if (weeksLeft % 2 > 0)
                {
                    //odd number of weeks!
                    deadlyAssaultsLeft += 1;
                }
            }
            return deadlyAssaultsLeft * DeadlyAssaultPolychromesPerCycle;
        }

        public int PullsNeededForWishlistItem(WishlistItem wishlist)
        {
            int pullsNeeded = 0;
            if (wishlist.NormalBanner)
            {
                if (wishlist.IsWeapon)
                {
                    pullsNeeded = 160;
                    if (!configManager.WonLastWeaponRateUp) //if you lost the pity then you're guarranteed on next S rank
                    {
                        pullsNeeded = pullsNeeded / 2;
                    }
                    pullsNeeded -= configManager.CurrentWeaponPity;
                }
                else
                {
                    pullsNeeded = 180;
                    if (!configManager.WonLastCharacterRateUp) //if you lost the pity then you're guarranteed on next S rank
                    {
                        pullsNeeded = pullsNeeded / 2;
                    }
                    pullsNeeded -= configManager.CurrentCharacterPity;
                }

            }
            else if (wishlist.DiscountBanner)
            {
                //pity doesn't matter
                //discount gives you 10 pull for cost of 8, so 2 free extra pulls essentially
                if (wishlist.IsWeapon)
                {
                    pullsNeeded = 78;
                }
                else
                {
                    pullsNeeded = 88;
                }
            }
           
            return pullsNeeded;
        }
    }
}
