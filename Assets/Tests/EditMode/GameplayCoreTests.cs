using NUnit.Framework;
using TinyRoadTrip.Gameplay.Core;

namespace TinyRoadTrip.Gameplay.Tests
{
    public class ComboTrackerTests
    {
        [Test]
        public void ConsecutiveNearMisses_IncreaseMultiplierUpToCap()
        {
            var combo = new ComboTracker(basePoints: 25, maxMultiplier: 3, timeout: 3f);

            Assert.AreEqual(25, combo.Register(0f).Points);
            NearMissResult second = combo.Register(1f);
            Assert.AreEqual(2, second.Combo);
            Assert.AreEqual(50, second.Points);
            Assert.AreEqual(75, combo.Register(2f).Points);
            NearMissResult fourth = combo.Register(3f);
            Assert.AreEqual(4, fourth.Combo);
            Assert.AreEqual(3, fourth.Multiplier, "multiplier is capped");
            Assert.AreEqual(75, fourth.Points);
        }

        [Test]
        public void ComboResets_AfterTimeout()
        {
            var combo = new ComboTracker(25, 5, 3f);
            combo.Register(0f);
            combo.Register(1f);

            Assert.IsFalse(combo.Tick(3.9f), "still inside timeout");
            Assert.IsTrue(combo.Tick(4.1f), "expires once");
            Assert.IsFalse(combo.Tick(5f), "only reports expiry once");
            Assert.AreEqual(0, combo.Combo);
            Assert.AreEqual(1, combo.Register(10f).Combo);
        }

        [Test]
        public void RegisterAfterTimeout_StartsNewCombo()
        {
            var combo = new ComboTracker(25, 5, 3f);
            combo.Register(0f);
            NearMissResult late = combo.Register(5f);
            Assert.AreEqual(1, late.Combo);
            Assert.AreEqual(25, late.Points);
        }

        [Test]
        public void Reset_ClearsCombo()
        {
            var combo = new ComboTracker(25, 5, 3f);
            combo.Register(0f);
            combo.Register(0.5f);
            combo.Reset();
            Assert.AreEqual(0, combo.Combo);
            Assert.AreEqual(1, combo.Register(0.6f).Combo);
        }
    }

    public class CoinWalletTests
    {
        private sealed class FakeStorage : ICoinStorage
        {
            public int Stored;
            public int Flushes;
            public FakeStorage(int initial) { Stored = initial; }
            public int Load() => Stored;
            public void Store(int balance) => Stored = balance;
            public void Flush() => Flushes++;
        }

        [Test]
        public void Add_UpdatesRunAndPersistentBalance()
        {
            var storage = new FakeStorage(100);
            var wallet = new CoinWallet(storage);

            wallet.Add(3);
            wallet.Add(2);

            Assert.AreEqual(5, wallet.RunCoins);
            Assert.AreEqual(105, wallet.Balance);
            Assert.AreEqual(105, storage.Stored);
        }

        [Test]
        public void NewWallet_LoadsBalance_ButStartsRunAtZero()
        {
            var storage = new FakeStorage(42);
            var wallet = new CoinWallet(storage);
            Assert.AreEqual(42, wallet.Balance);
            Assert.AreEqual(0, wallet.RunCoins);
        }

        [Test]
        public void Save_FlushesOnlyWhenDirty()
        {
            var storage = new FakeStorage(0);
            var wallet = new CoinWallet(storage);
            wallet.Save();
            Assert.AreEqual(0, storage.Flushes);
            wallet.Add(1);
            wallet.Save();
            wallet.Save();
            Assert.AreEqual(1, storage.Flushes);
        }

        [Test]
        public void IgnoresNonPositiveAmounts_AndNegativeStoredBalance()
        {
            var wallet = new CoinWallet(new FakeStorage(-5));
            Assert.AreEqual(0, wallet.Balance);
            wallet.Add(0);
            wallet.Add(-3);
            Assert.AreEqual(0, wallet.RunCoins);
        }

        [Test]
        public void TrySpend_RequiresSufficientBalance()
        {
            var wallet = new CoinWallet(new FakeStorage(10));
            Assert.IsFalse(wallet.TrySpend(11));
            Assert.IsTrue(wallet.TrySpend(10));
            Assert.AreEqual(0, wallet.Balance);
        }

        [Test]
        public void Add_ClampsAtIntMax()
        {
            var wallet = new CoinWallet(new FakeStorage(int.MaxValue - 1));
            wallet.Add(5);
            Assert.AreEqual(int.MaxValue, wallet.Balance);
        }
    }

    public class EffectTimerTests
    {
        [Test]
        public void ExpiresExactlyOnce()
        {
            var timer = new EffectTimer();
            timer.Start(1f);
            Assert.IsFalse(timer.Tick(0.6f));
            Assert.AreEqual(0.4f, timer.Normalized, 1e-4f);
            Assert.IsTrue(timer.Tick(0.6f));
            Assert.IsFalse(timer.IsRunning);
            Assert.IsFalse(timer.Tick(0.1f));
        }

        [Test]
        public void Restart_RefreshesToFullDuration()
        {
            var timer = new EffectTimer();
            timer.Start(5f);
            timer.Tick(4f);
            timer.Start(5f);
            Assert.AreEqual(5f, timer.Remaining, 1e-4f);
        }
    }

    public class SpeedModifiersTests
    {
        [Test]
        public void SlowTimeAndNitro_Multiply()
        {
            var speed = new SpeedModifiers();
            Assert.AreEqual(1f, speed.Combined);
            speed.Set(SpeedSource.SlowTime, 0.5f);
            speed.Set(SpeedSource.Nitro, 1.5f);
            Assert.AreEqual(0.75f, speed.Combined, 1e-5f);
            speed.Clear(SpeedSource.SlowTime);
            Assert.AreEqual(1.5f, speed.Combined, 1e-5f);
            speed.ClearAll();
            Assert.AreEqual(1f, speed.Combined);
        }

        [Test]
        public void SettingSameSourceTwice_DoesNotStack()
        {
            var speed = new SpeedModifiers();
            speed.Set(SpeedSource.Nitro, 1.5f);
            speed.Set(SpeedSource.Nitro, 1.5f);
            Assert.AreEqual(1.5f, speed.Combined, 1e-5f);
        }
    }

    public class RunDistanceTests
    {
        [Test]
        public void TravelScalesWithSpeedMultiplier_AndBonusAdds()
        {
            var run = new RunDistance();
            run.AddTravel(1f, 100f / 3f, 1f);      // 1 km per 30 s
            Assert.AreEqual(33.333, run.TravelMeters, 1e-3);
            run.AddTravel(1f, 100f / 3f, 0.5f);    // Slow-Time
            Assert.AreEqual(50.0, run.TravelMeters, 1e-3);
            run.AddBonus(25);
            Assert.AreEqual(75.0, run.TotalMeters, 1e-3);
        }

        [Test]
        public void ThirtySecondsAtNormalSpeed_IsOneKilometre()
        {
            var run = new RunDistance();
            for (int i = 0; i < 1800; i++) run.AddTravel(1f / 60f, 100f / 3f, 1f);
            Assert.AreEqual(1000.0, run.TravelMeters, 0.01);
        }

        [Test]
        public void IgnoresInvalidInput()
        {
            var run = new RunDistance();
            run.AddTravel(-1f, 33f, 1f);
            run.AddTravel(1f, 33f, 0f);
            run.AddBonus(-10);
            Assert.AreEqual(0.0, run.TotalMeters);
        }

        [Test]
        public void Kilometres_FloorToTwoDecimals()
        {
            Assert.AreEqual("0.00", DistanceFormat.Kilometers(0));
            Assert.AreEqual("0.00", DistanceFormat.Kilometers(9.99));
            Assert.AreEqual("1.23", DistanceFormat.Kilometers(1239.9));
            Assert.AreEqual("12.50", DistanceFormat.Kilometers(12500));
            Assert.AreEqual(123, DistanceFormat.DisplayStep(1239.9));
        }

        [Test]
        public void BestScore_OnlyBeatenByLongerRun()
        {
            Assert.IsTrue(BestScore.Submit(500, 0).IsNewBest);
            BestResult same = BestScore.Submit(500, 500);
            Assert.IsFalse(same.IsNewBest);
            Assert.AreEqual(500, same.Best);
            BestResult worse = BestScore.Submit(300, 500);
            Assert.IsFalse(worse.IsNewBest);
            Assert.AreEqual(500, worse.Best);
            BestResult better = BestScore.Submit(800, 500);
            Assert.IsTrue(better.IsNewBest);
            Assert.AreEqual(800, better.Best);
            Assert.IsFalse(BestScore.Submit(0, 0).IsNewBest, "standing still is never a best");
        }
    }

    public class SwipeDetectorTests
    {
        [Test]
        public void FiresWhileDragging_OnceThresholdIsPassed()
        {
            var swipe = new SwipeDetector(60f);
            swipe.Begin(100f, 100f);
            Assert.AreEqual(SwipeDirection.None, swipe.Move(130f, 100f), "below threshold");
            Assert.AreEqual(SwipeDirection.Right, swipe.Move(165f, 100f), "fires mid-drag, no release needed");
            Assert.AreEqual(SwipeDirection.None, swipe.Move(400f, 100f), "only one move per touch");
            Assert.AreEqual(SwipeDirection.None, swipe.End(400f, 100f), "release after firing does nothing");
        }

        [Test]
        public void QuickFlick_IsCaughtOnRelease()
        {
            var swipe = new SwipeDetector(60f);
            swipe.Begin(0f, 0f);
            Assert.AreEqual(SwipeDirection.Down, swipe.End(5f, -90f));
        }

        [Test]
        public void Tap_DoesNothing()
        {
            var swipe = new SwipeDetector(60f);
            swipe.Begin(0f, 0f);
            Assert.AreEqual(SwipeDirection.None, swipe.Move(10f, 5f));
            Assert.AreEqual(SwipeDirection.None, swipe.End(12f, 6f));
        }

        [Test]
        public void DominantAxis_PicksDirection()
        {
            var swipe = new SwipeDetector(60f);
            swipe.Begin(0f, 0f); Assert.AreEqual(SwipeDirection.Left, swipe.End(-80f, 30f));
            swipe.Begin(0f, 0f); Assert.AreEqual(SwipeDirection.Up, swipe.End(20f, 70f));
        }

        [Test]
        public void Cancel_IgnoresRestOfTouch_UntilNextBegin()
        {
            var swipe = new SwipeDetector(60f);
            swipe.Cancel();
            Assert.AreEqual(SwipeDirection.None, swipe.Move(500f, 0f));
            Assert.AreEqual(SwipeDirection.None, swipe.End(500f, 0f), "the tap that pressed Resume is not a swipe");
            swipe.Begin(0f, 0f);
            Assert.AreEqual(SwipeDirection.Left, swipe.Move(-70f, 0f));
        }
    }

    public class GameplayMathTests
    {
        [Test]
        public void HorizontalGap_SeparatedOverlappingAndTouching()
        {
            Assert.AreEqual(0.5f, GameplayMath.HorizontalGap(0f, 1f, 1.5f, 2f), 1e-5f);
            Assert.AreEqual(0.5f, GameplayMath.HorizontalGap(1.5f, 2f, 0f, 1f), 1e-5f);
            Assert.AreEqual(0f, GameplayMath.HorizontalGap(0f, 1f, 1f, 2f), 1e-5f);
            Assert.Less(GameplayMath.HorizontalGap(0f, 1f, 0.8f, 2f), 0f);
        }

        [Test]
        public void NearMiss_RequiresNonNegativeGapWithinDistance()
        {
            Assert.IsTrue(GameplayMath.IsNearMiss(0.2f, 0.3f));
            Assert.IsTrue(GameplayMath.IsNearMiss(0f, 0.3f));
            Assert.IsFalse(GameplayMath.IsNearMiss(0.4f, 0.3f), "adjacent-lane cruising is not a near miss");
            Assert.IsFalse(GameplayMath.IsNearMiss(-0.1f, 0.3f), "overlap means a collision, not a miss");
        }

        [Test]
        public void PickWeighted_RespectsWeightsAndZeroes()
        {
            float[] w = { 70f, 0f, 30f };
            Assert.AreEqual(0, GameplayMath.PickWeighted(w, 3, 0f));
            Assert.AreEqual(0, GameplayMath.PickWeighted(w, 3, 0.69f));
            Assert.AreEqual(2, GameplayMath.PickWeighted(w, 3, 0.71f));
            Assert.AreEqual(2, GameplayMath.PickWeighted(w, 3, 0.9999f));
            Assert.AreEqual(-1, GameplayMath.PickWeighted(new[] { 0f, 0f }, 2, 0.5f));
        }
    }

    public class DifficultyCurveTests
    {
        [Test]
        public void Level_ZeroThroughGraceThenEasesInGradually()
        {
            var c = new DifficultyCurve { Grace = 20f, RampTime = 90f };
            Assert.AreEqual(0f, c.Level(0f), 1e-5f);
            Assert.AreEqual(0f, c.Level(19.9f), 1e-5f, "grace period: no ramp at all");
            Assert.AreEqual(0.5f, c.Level(110f), 1e-4f, "half way after one RampTime");
            float firstHalfMinute = c.Level(50f) - c.Level(20f);
            float secondHalfMinute = c.Level(80f) - c.Level(50f);
            Assert.Less(firstHalfMinute, secondHalfMinute, "eases in: the first stretch after grace is the gentlest");
            Assert.Less(c.Level(50f), 0.12f, "half a minute after grace is still easy");
            Assert.Less(c.Level(10000f), 1.0001f);
            Assert.Greater(c.Level(1000f), 0.98f);
        }

        [Test]
        public void Speed_GoesFromStartTowardsMaxAndIgnoresWaves()
        {
            var c = new DifficultyCurve { StartSpeed = 2.5f, MaxSpeed = 5.5f, Grace = 0f, WarmUp = 0f, BusyDuration = 10f, CalmDuration = 5f };
            Assert.AreEqual(2.5f, c.Speed(0f), 1e-4f);
            Assert.Greater(c.Speed(2000f), 5.4f);
            Assert.LessOrEqual(c.Speed(2000f), 5.5f);
            Assert.IsTrue(c.IsCalm(12f));
            Assert.Greater(c.Speed(12f), c.Speed(9f), "speed keeps rising through a calm phase");
        }

        [Test]
        public void Waves_CalmAfterBusyAndRepeat()
        {
            var c = new DifficultyCurve { WarmUp = 12f, BusyDuration = 20f, CalmDuration = 6f };
            Assert.IsFalse(c.IsCalm(5f), "no calm during warm-up");
            Assert.IsFalse(c.IsCalm(20f));
            Assert.IsTrue(c.IsCalm(33f));
            Assert.IsFalse(c.IsCalm(39f), "next busy phase");
            Assert.IsTrue(c.IsCalm(33f + 26f), "cycle repeats");
        }

        [Test]
        public void SpawnInterval_TightensInBusyAndLoosensInCalm()
        {
            var c = new DifficultyCurve { Grace = 1e6f, WarmUp = 0f, BusyDuration = 20f, CalmDuration = 6f,
                                          BusyPeakIntervalMultiplier = 0.8f, CalmIntervalMultiplier = 2f };
            float startOfBusy = c.SpawnInterval(0.01f);
            float endOfBusy = c.SpawnInterval(19.9f);
            float calm = c.SpawnInterval(22f);
            Assert.Less(endOfBusy, startOfBusy, "busy phase builds tension");
            Assert.Greater(calm, startOfBusy * 1.9f, "calm phase sends fewer cars");
        }
    }

    public class TrafficPatternsTests
    {
        [Test]
        public void EveryRowLeavesTwoLanesOpenAndLanesAreDistinct()
        {
            var rng = new System.Random(1234);
            var slots = new System.Collections.Generic.List<CarSlot>();
            foreach (TrafficPatternKind kind in System.Enum.GetValues(typeof(TrafficPatternKind)))
            {
                for (int n = 0; n < 200; n++)
                {
                    int rows = TrafficPatterns.Build(kind, 5, rng, slots);
                    for (int row = 0; row < rows; row++)
                    {
                        var used = new System.Collections.Generic.HashSet<int>();
                        foreach (var s in slots)
                        {
                            if (s.Row != row) continue;
                            Assert.IsTrue(s.Lane >= 0 && s.Lane < 5, kind + " lane in range");
                            Assert.IsTrue(used.Add(s.Lane), kind + " no two cars in one lane of a row");
                        }
                        Assert.LessOrEqual(used.Count, 5 - TrafficPatterns.MinOpenLanes, kind + " leaves a way through");
                    }
                }
            }
        }

        [Test]
        public void HardPatternsUnlockWithDifficulty()
        {
            Assert.AreEqual(0f, TrafficPatterns.Weight(TrafficPatternKind.Wall, 0.1f));
            Assert.AreEqual(0f, TrafficPatterns.Weight(TrafficPatternKind.Zigzag, 0.3f));
            Assert.Greater(TrafficPatterns.Weight(TrafficPatternKind.Wall, 0.8f), 0f);
            Assert.Greater(TrafficPatterns.Weight(TrafficPatternKind.Zigzag, 0.8f), 0f);
            Assert.AreEqual(TrafficPatternKind.Single, TrafficPatterns.Pick(0f, 0.999), "start of a run is single cars only");
            Assert.AreEqual(0f, TrafficPatterns.Weight(TrafficPatternKind.Pair, 0f), "no pairs during grace");
            Assert.Less(TrafficPatterns.Weight(TrafficPatternKind.Wall, 0.4f), 0.05f, "a new pattern starts rare");
        }

        [Test]
        public void ZigzagAlternatesSides()
        {
            var slots = new System.Collections.Generic.List<CarSlot>();
            int rows = TrafficPatterns.Build(TrafficPatternKind.Zigzag, 5, new System.Random(7), slots);
            Assert.AreEqual(3, rows);
            bool row0Left = slots.Find(s => s.Row == 0).Lane < 2;
            bool row1Left = slots.Find(s => s.Row == 1).Lane < 2;
            Assert.AreNotEqual(row0Left, row1Left);
        }
    }

    public class TrafficVarietyTests
    {
        private static System.Collections.Generic.List<LaneCar> Cars(params (int lane, float y)[] cars)
        {
            var list = new System.Collections.Generic.List<LaneCar>();
            foreach (var c in cars) list.Add(new LaneCar(c.lane, c.y));
            return list;
        }

        [Test]
        public void SpeedFactor_OnlyAfterUnlockAndWithinSpread()
        {
            var v = new TrafficVariety { VarietyUnlockLevel = 0.1f, MaxVariedChance = 0.5f, SpeedSpread = 0.2f };
            Assert.AreEqual(1f, v.RollSpeedFactor(0.05f, 0.0, 0.0), "no variety at the start of a run");
            Assert.AreEqual(0.8f, v.RollSpeedFactor(1f, 0.0, 0.0), 1e-5f);
            Assert.AreEqual(1.2f, v.RollSpeedFactor(1f, 0.0, 1.0), 1e-5f);
            Assert.AreEqual(1f, v.RollSpeedFactor(1f, 0.6, 0.0), "chance tops out at MaxVariedChance");
        }

        [Test]
        public void LaneChange_UnlocksLater()
        {
            var v = new TrafficVariety { LaneChangeUnlockLevel = 0.3f, MaxLaneChangeChance = 0.3f };
            Assert.IsFalse(v.RollLaneChange(0.25f, 0.0));
            Assert.IsTrue(v.RollLaneChange(1f, 0.29));
            Assert.IsFalse(v.RollLaneChange(1f, 0.31));
        }

        [Test]
        public void TargetLane_EdgesTurnInwards()
        {
            Assert.AreEqual(1, TrafficVariety.PickTargetLane(0, 5, 0.1));
            Assert.AreEqual(3, TrafficVariety.PickTargetLane(4, 5, 0.9));
            Assert.AreEqual(1, TrafficVariety.PickTargetLane(2, 5, 0.1));
            Assert.AreEqual(3, TrafficVariety.PickTargetLane(2, 5, 0.9));
        }

        [Test]
        public void Follow_FasterCarMatchesCarAheadOnlyWhenClose()
        {
            var v = new TrafficVariety { FollowGap = 1.7f };
            Assert.AreEqual(3f, v.FollowSpeed(4f, 3f, 1.6f));
            Assert.AreEqual(4f, v.FollowSpeed(4f, 3f, 2.5f), "far behind: keeps its speed");
            Assert.AreEqual(3f, v.FollowSpeed(3f, 4f, 1.0f), "slower car never speeds up");
        }

        [Test]
        public void CountBlockedLanes_CountsDistinctLanesInBand()
        {
            var cars = Cars((0, 5f), (0, 5.2f), (2, 5.5f), (3, 9f));
            Assert.AreEqual(2, TrafficVariety.CountBlockedLanes(cars, -1, 5f, 1.4f, -1));
            Assert.AreEqual(3, TrafficVariety.CountBlockedLanes(cars, -1, 5f, 1.4f, 4));
            Assert.AreEqual(2, TrafficVariety.CountBlockedLanes(cars, 2, 5f, 1.4f, 4), "skipped car not counted");
        }

        [Test]
        public void LaneChange_NeedsClearTargetAndAWayThrough()
        {
            var v = new TrafficVariety { LaneClearance = 2.4f, RowBand = 1.4f };
            // Car 0 in lane 2 wants lane 3; lane 3 has a car 2 units above.
            Assert.IsFalse(v.CanChangeLane(Cars((2, 3f), (3, 5f)), 0, 3, 5));
            Assert.IsTrue(v.CanChangeLane(Cars((2, 3f), (3, 6f)), 0, 3, 5));
            // Lanes 0 and 1 blocked in the same row: moving into 3 leaves lanes 2 and 4 open.
            Assert.IsTrue(v.CanChangeLane(Cars((2, 3f), (0, 3f), (1, 3f)), 0, 3, 5));
            // Lanes 0, 1 and 4 blocked: moving into 3 leaves one lane: refused.
            Assert.IsFalse(v.CanChangeLane(Cars((2, 3f), (0, 3f), (1, 3f), (4, 3f)), 0, 3, 5));
        }

        [Test]
        public void RowGuard_StopsVariedCarClosingAWall()
        {
            var v = new TrafficVariety { RowBand = 1.4f, RowGuardMargin = 0.6f };
            // Wall in lanes 0, 1, 2; varied car in lane 3 approaching from 1.8 above.
            var cars = Cars((0, 0f), (1, 0f), (2, 0f), (3, 1.8f));
            Assert.IsTrue(v.WouldCloseRow(cars, 3, 5));
            Assert.IsFalse(v.WouldCloseRow(Cars((0, 0f), (1, 0f), (3, 1.8f)), 2, 5), "two open lanes left");
            Assert.IsFalse(v.WouldCloseRow(Cars((0, 0f), (1, 0f), (2, 0f), (3, 4f)), 3, 5), "still far away");
        }
    }

    public class WeatherScheduleTests
    {
        private static WeatherSchedule Make()
        {
            return new WeatherSchedule { WarmUp = 10f, MinClear = 5f, MaxClear = 5f, MinDuration = 20f, MaxDuration = 20f,
                                         WarningTime = 2f, FadeTime = 4f, MaxCalmWait = 8f, WarningVisual = 0.4f,
                                         SnowWeight = 0f, SpringWeight = 0f, SummerWeight = 0f, FallWeight = 0f };
            // rain only unless a test turns others on
        }

        private static void Run(WeatherSchedule w, float seconds, bool calm, System.Random rng)
        {
            for (float t = 0f; t < seconds - 1e-4f; t += 0.1f) w.Tick(0.1f, calm, rng);
        }

        [Test]
        public void StartsClearThroughWarmUp()
        {
            var w = Make();
            var rng = new System.Random(1);
            Run(w, 9.5f, true, rng);
            Assert.AreEqual(WeatherKind.Clear, w.Kind);
            Assert.AreEqual(0f, w.Visual);
            Assert.AreEqual(0f, w.Rule);
        }

        [Test]
        public void WarningShowsVisualsBeforeRulesApply()
        {
            var w = Make();
            var rng = new System.Random(1);
            Run(w, 11f, true, rng);
            Assert.AreEqual(WeatherSchedule.Phase.Warning, w.State);
            Assert.AreEqual(WeatherKind.Rain, w.Kind);
            Assert.Greater(w.Visual, 0f);
            Assert.AreEqual(0f, w.Rule, "no gameplay effect during the warning");

            Run(w, 1.5f + 2f, true, rng); // into the fade-in
            Assert.AreEqual(WeatherSchedule.Phase.FadeIn, w.State);
            Assert.Greater(w.Rule, 0f);
            Assert.Less(w.Rule, 1f);
            Assert.GreaterOrEqual(w.Visual, 0.4f);
        }

        [Test]
        public void FullCycle_ActiveThenFadesBackToClear()
        {
            var w = Make();
            var rng = new System.Random(1);
            Run(w, 10f + 2f + 4f + 1f, true, rng);
            Assert.AreEqual(WeatherSchedule.Phase.Active, w.State);
            Assert.AreEqual(1f, w.Visual);
            Assert.AreEqual(1f, w.Rule);

            Run(w, 19f + 2f, true, rng);
            Assert.AreEqual(WeatherSchedule.Phase.FadeOut, w.State);
            Assert.Less(w.Rule, 1f);

            Run(w, 3f, true, rng);
            Assert.AreEqual(WeatherSchedule.Phase.Clear, w.State);
            Assert.AreEqual(WeatherKind.Clear, w.Kind);
            Assert.AreEqual(0f, w.Visual);
        }

        [Test]
        public void WaitsForCalmTrafficButNotForever()
        {
            var w = Make();
            var rng = new System.Random(1);
            Run(w, 10f + 7f, false, rng);
            Assert.AreEqual(WeatherKind.Clear, w.Kind, "busy traffic holds the weather back");
            Run(w, 1.5f, false, rng);
            Assert.AreEqual(WeatherSchedule.Phase.Warning, w.State, "starts after MaxCalmWait anyway");
        }

        [Test]
        public void NoWeight_StaysClear()
        {
            var w = Make();
            w.RainWeight = 0f;
            w.SnowWeight = 0f;
            Run(w, 60f, true, new System.Random(1));
            Assert.AreEqual(WeatherKind.Clear, w.Kind);
        }

        [Test]
        public void Reset_StartsANewRunClear()
        {
            var w = Make();
            var rng = new System.Random(1);
            Run(w, 20f, true, rng);
            w.Reset();
            Assert.AreEqual(WeatherSchedule.Phase.Clear, w.State);
            Run(w, 9.5f, true, rng);
            Assert.AreEqual(WeatherKind.Clear, w.Kind, "warm-up applies again");
        }

        [Test]
        public void Begin_StartsWarningRightAway()
        {
            var w = Make();
            var rng = new System.Random(1);
            Run(w, 1f, false, rng);
            w.Begin(WeatherKind.Rain);
            Assert.AreEqual(WeatherSchedule.Phase.Warning, w.State);
            Assert.AreEqual(WeatherKind.Rain, w.Kind);
            Run(w, 2f + 4f + 1f, false, rng);
            Assert.AreEqual(WeatherSchedule.Phase.Active, w.State);
        }

        [Test]
        public void SameWeatherNeverTwiceInARow()
        {
            var w = Make();
            w.SnowWeight = w.SpringWeight = w.SummerWeight = w.FallWeight = 1f;
            var rng = new System.Random(42);
            var spells = new System.Collections.Generic.List<WeatherKind>();
            WeatherKind current = WeatherKind.Clear;
            for (int i = 0; i < 20000; i++)
            {
                w.Tick(0.1f, true, rng);
                if (w.Kind != WeatherKind.Clear && w.Kind != current) spells.Add(w.Kind);
                current = w.Kind;
            }
            Assert.Greater(spells.Count, 20);
            Assert.Contains(WeatherKind.Rain, spells);
            Assert.Contains(WeatherKind.Snow, spells);
            Assert.Contains(WeatherKind.Spring, spells);
            Assert.Contains(WeatherKind.Summer, spells);
            Assert.Contains(WeatherKind.Fall, spells);
            for (int i = 1; i < spells.Count; i++)
                Assert.AreNotEqual(spells[i - 1], spells[i], "spell " + i);
        }

        [Test]
        public void OnlyOneWeightedWeather_RepeatsIt()
        {
            var w = Make();
            w.RainWeight = 0f;
            w.SnowWeight = 1f;
            var rng = new System.Random(3);
            Run(w, 200f, true, rng);
            Assert.AreNotEqual(WeatherKind.Rain, w.Kind);
            bool sawSnow = false;
            for (int i = 0; i < 2000; i++)
            {
                w.Tick(0.1f, true, rng);
                Assert.AreNotEqual(WeatherKind.Rain, w.Kind);
                sawSnow |= w.Kind == WeatherKind.Snow;
            }
            Assert.IsTrue(sawSnow);
        }

        [Test]
        public void SnowRules_SlowTheWorldButPayMore()
        {
            Assert.AreEqual(WeatherRules.SnowWorldSpeed, WeatherRules.WorldSpeedFactor(WeatherKind.Snow, 1f), 1e-5f);
            Assert.AreEqual(1f, WeatherRules.WorldSpeedFactor(WeatherKind.Rain, 1f));
            Assert.AreEqual(1f, WeatherRules.WorldSpeedFactor(WeatherKind.Snow, 0f));
            Assert.Less(WeatherRules.SteerFactor(WeatherKind.Snow, 1f), WeatherRules.SteerFactor(WeatherKind.Rain, 1f), "ice is worse than rain");
            Assert.Greater(WeatherRules.SnowWorldSpeed * WeatherRules.SnowDistanceBonus, 1f, "snow still pays off");
        }

        [Test]
        public void SeasonRules_SpringIsABreatherSummerIsFastFallIsSlippery()
        {
            Assert.AreEqual(1f, WeatherRules.SteerFactor(WeatherKind.Spring, 1f));
            Assert.AreEqual(1f, WeatherRules.WorldSpeedFactor(WeatherKind.Spring, 1f));
            Assert.Greater(WeatherRules.DistanceFactor(WeatherKind.Spring, 1f), 1f);

            Assert.Greater(WeatherRules.WorldSpeedFactor(WeatherKind.Summer, 1f), 1f);
            Assert.AreEqual(1f, WeatherRules.SteerFactor(WeatherKind.Summer, 1f));

            float fallSteer = WeatherRules.SteerFactor(WeatherKind.Fall, 1f);
            Assert.Less(fallSteer, 1f);
            Assert.Greater(fallSteer, WeatherRules.SteerFactor(WeatherKind.Rain, 1f), "leaves are milder than rain");
            Assert.AreEqual(1f, WeatherRules.WorldSpeedFactor(WeatherKind.Fall, 1f));
        }

        [Test]
        public void RainRules_ScaleWithRuleLevel()
        {
            Assert.AreEqual(1f, WeatherRules.SteerFactor(WeatherKind.Clear, 1f));
            Assert.AreEqual(1f, WeatherRules.SteerFactor(WeatherKind.Rain, 0f));
            Assert.AreEqual(WeatherRules.RainSteerFactor, WeatherRules.SteerFactor(WeatherKind.Rain, 1f), 1e-5f);
            Assert.AreEqual(WeatherRules.RainDistanceBonus, WeatherRules.DistanceFactor(WeatherKind.Rain, 1f), 1e-5f);
            Assert.AreEqual(1f, WeatherRules.DistanceFactor(WeatherKind.Clear, 1f));
        }
    }

    public class TrafficGapsTests
    {
        private static readonly System.Collections.Generic.List<GapCar> None = new System.Collections.Generic.List<GapCar>();

        private static System.Collections.Generic.List<GapCar> Cars(params GapCar[] cars)
        {
            return new System.Collections.Generic.List<GapCar>(cars);
        }

        [Test]
        public void MinClearGap_ScalesWithPlayerLengthAndTightensWithDifficulty()
        {
            var g = new TrafficGaps { EasyGapFactor = 1.8f, HardGapFactor = 1.3f };
            Assert.AreEqual(1.8f * 1.66f, g.MinClearGap(1.66f, 0f), 1e-4f);
            Assert.AreEqual(1.3f * 1.66f, g.MinClearGap(1.66f, 1f), 1e-4f);
            Assert.AreEqual(2f * g.MinClearGap(1f, 0.5f), g.MinClearGap(2f, 0.5f), 1e-4f, "a car twice as long gets twice the window");
            Assert.Less(g.MinClearGap(1.66f, 0.6f), g.MinClearGap(1.66f, 0.2f));
        }

        [Test]
        public void CentreDistance_IsHalfOfEachCarPlusTheWindow()
        {
            Assert.AreEqual(0.5f * (1.33f + 2.4f) + 3f, TrafficGaps.CentreDistance(1.33f, 2.4f, 3f), 1e-4f);
        }

        [Test]
        public void SideBySideInARowIsFineButStaggeredSqueezeIsNot()
        {
            var g = new TrafficGaps { AlignTolerance = 0.3f };
            var a = new GapCar(0, 10f, 1.33f);
            Assert.IsFalse(g.TooClose(a, new GapCar(1, 10.1f, 1.33f), 2.5f), "row pair");
            Assert.IsTrue(g.TooClose(a, new GapCar(0, 10.1f, 1.33f), 2.5f), "same lane, same spot");
            Assert.IsTrue(g.TooClose(a, new GapCar(1, 12f, 1.33f), 2.5f), "staggered: window under 2.5");
            Assert.IsFalse(g.TooClose(a, new GapCar(1, 13.9f, 1.33f), 2.5f), "a full window apart");
        }

        [Test]
        public void Lift_IsZeroOnAnEmptyRoadAndRaisesPastCloseCars()
        {
            var g = new TrafficGaps();
            var incoming = Cars(new GapCar(2, 8f, 1.33f));
            Assert.AreEqual(0f, g.Lift(None, incoming, 2.5f, 5));

            var existing = Cars(new GapCar(1, 7f, 1.33f)); // one unit below, other lane
            float lift = g.Lift(existing, incoming, 2.5f, 5);
            Assert.AreEqual(7f + TrafficGaps.CentreDistance(1.33f, 1.33f, 2.5f) - 8f, lift, 1e-4f);
        }

        [Test]
        public void Lift_AllowsJoiningARowOnlyWhileItLeavesAWayThrough()
        {
            var g = new TrafficGaps();
            var pairRow = Cars(new GapCar(0, 8f, 1.33f), new GapCar(1, 8f, 1.33f));
            Assert.AreEqual(0f, g.Lift(pairRow, Cars(new GapCar(3, 8f, 1.33f)), 2.5f, 5), "third car in the row: two lanes still open");

            var wall = Cars(new GapCar(0, 8f, 1.33f), new GapCar(1, 8f, 1.33f), new GapCar(2, 8f, 1.33f));
            float lift = g.Lift(wall, Cars(new GapCar(4, 8f, 1.33f)), 2.5f, 5);
            Assert.GreaterOrEqual(lift, TrafficGaps.CentreDistance(1.33f, 1.33f, 2.5f) - 1e-4f, "a fourth car would close the row");
        }

        [Test]
        public void Lift_KeepsEveryNewCarClearOfEveryOldCar()
        {
            var g = new TrafficGaps();
            var rng = new System.Random(11);
            for (int n = 0; n < 300; n++)
            {
                var existing = new System.Collections.Generic.List<GapCar>();
                for (int i = 0; i < 6; i++) existing.Add(new GapCar(rng.Next(5), 4f + (float)rng.NextDouble() * 8f, 1.33f));
                var incoming = Cars(new GapCar(rng.Next(5), 9f, 1.33f), new GapCar(rng.Next(5), 9f + 4.5f, 1.33f));
                if (incoming[0].Lane == incoming[1].Lane) continue;
                float lift = g.Lift(existing, incoming, 2.5f, 5);
                foreach (var c in incoming)
                {
                    var moved = new GapCar(c.Lane, c.Y + lift, c.Length);
                    foreach (var e in existing)
                        Assert.IsFalse(g.TooClose(moved, e, 2.5f) && System.Math.Abs(moved.Y - e.Y) > g.AlignTolerance,
                            "new car at " + moved.Y + " too close to " + e.Y);
                }
            }
        }
    }

    public class SceneryRouteTests
    {
        [Test]
        public void Biomes_FollowInOrderAndStartOver()
        {
            Assert.AreEqual(0, SceneryRoute.BiomeIndex(0, 1000, 3));
            Assert.AreEqual(0, SceneryRoute.BiomeIndex(999.9, 1000, 3));
            Assert.AreEqual(1, SceneryRoute.BiomeIndex(1000, 1000, 3));
            Assert.AreEqual(2, SceneryRoute.BiomeIndex(2500, 1000, 3));
            Assert.AreEqual(0, SceneryRoute.BiomeIndex(3000, 1000, 3));
        }

        [Test]
        public void BiomeIndex_IsSafeWithBadSettings()
        {
            Assert.AreEqual(0, SceneryRoute.BiomeIndex(5000, 0, 3));
            Assert.AreEqual(0, SceneryRoute.BiomeIndex(5000, 1000, 0));
            Assert.AreEqual(0, SceneryRoute.BiomeIndex(-10, 1000, 3));
        }

        [Test]
        public void Density_RisesWithDistanceThenHolds()
        {
            Assert.AreEqual(0.4f, SceneryRoute.Density(0, 3000, 0.4f), 1e-4f);
            Assert.AreEqual(0.7f, SceneryRoute.Density(1500, 3000, 0.4f), 1e-4f);
            Assert.AreEqual(1f, SceneryRoute.Density(3000, 3000, 0.4f), 1e-4f);
            Assert.AreEqual(1f, SceneryRoute.Density(9000, 3000, 0.4f), 1e-4f);
            Assert.AreEqual(1f, SceneryRoute.Density(0, 0, 0.4f), 1e-4f);
        }
    }
}
